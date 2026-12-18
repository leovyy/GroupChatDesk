"""Small synthetic export and document checks. Never open a chat client."""
import json
import sys
import tempfile
import unittest
import zipfile
from pathlib import Path
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / 'tools'))
import history
import library


class ToolTests(unittest.TestCase):
    def setUp(self):
        work = tempfile.TemporaryDirectory()
        self.addCleanup(work.cleanup)
        self.root = Path(work.name)
        history.configure()

    def export(self, rows, name='data.zip'):
        target = self.root / name
        with zipfile.ZipFile(target, 'w') as z:
            z.writestr('chunks/c000001.js', 'window.__wxChunk=' + json.dumps(rows) + ';')
        return target

    def row(self, seq, body='synthetic?', speaker='a', room='sample'):
        return dict(session=room+'@chatroom', sender_wxid=speaker, kind='text',
                    create_time=1000+seq, local_id=seq, server_id=str(seq), text=body)

    def test_delta(self):
        old = history.load_export(self.export([self.row(1)]))
        latest = history.load_export(self.export([self.row(2), self.row(1)], 'next.zip'))
        self.assertEqual(list(map(len,history.diff(old,latest))), [1,1,0,0])
        history.analyse(latest)
        self.assertEqual(history.metric(latest,latest)['ask'],2)

    def test_changed_row(self):
        a = history.load_export(self.export([self.row(1)]))
        b = history.load_export(self.export([self.row(1,'revised')],'b.zip'))
        self.assertEqual(list(map(len,history.diff(a,b))), [1,0,0,1])

    def test_repeated_text_is_not_duplicate(self):
        rows = [self.row(1),self.row(2)]
        for r in rows:
            r['server_id'] = ''
            r['create_time'] = 1000
        left = history.load_export(self.export(rows[:1]))
        right = history.load_export(self.export(rows,'next.zip'))
        self.assertEqual(list(map(len,history.diff(left,right))),[1,1,0,0])

    def test_mixed_group_rejected(self):
        with self.assertRaises(ValueError):
            history.load_export(self.export([self.row(1),self.row(2,room='other')]))

    def test_script_rejected(self):
        path = self.root / 'unexpected.zip'
        with zipfile.ZipFile(path,'w') as z:
            z.writestr('c000001.js','window.__wxChunk=[];unexpected();')
        with self.assertRaises(ValueError):
            history.load_export(path)

    def test_no_transcript_in_reports(self):
        path = self.export([self.row(1,'hello distinctivePhrase?',speaker='syntheticSender')])
        out = self.root/'reports'
        with patch.object(sys,'argv',['history.py',str(path),'--output',str(out)]):
            history.main()
        text = ''.join(p.read_text('utf-8') for p in out.iterdir())
        for mark in ['distinctivePhrase','syntheticSender','@chatroom']:
            self.assertNotIn(mark,text)

    def test_masked_trace(self):
        rows = history.load_export(self.export([self.row(1, '验证码?'),self.row(2,'@other')]))
        history.analyse(rows)
        trace,hidden = history.anonymized_trace(rows)
        self.assertEqual(hidden,2)
        self.assertNotIn('@other',str(trace))
        self.assertNotIn('验证码',str(trace))

    def test_no_git_output(self):
        (self.root/'.git').mkdir()
        for guard in [library.external,history.private_path]:
            with self.assertRaises(ValueError):
                guard(self.root/'out')

    def parts(self,body='sample content'):
        full,chapters,index = (self.root / p for p in ['source.txt','segments.zip','index.jsonl'])
        full.write_text(body, encoding='utf-8')
        with zipfile.ZipFile(chapters,'w') as archive:
            archive.writestr('01.txt', body)
        index.write_text(json.dumps({'标题':'01 · sample','正文':body})+'\n',encoding='utf-8')
        return full,chapters,index

    def test_consistent_library(self):
        rows,report = library.verify(*self.parts())
        self.assertEqual(len(rows),1)
        self.assertEqual(report['per_chapter'],[1])

    def test_changed_index(self):
        parts = self.parts()
        parts[0].write_text('replaced',encoding='utf-8')
        with self.assertRaises(ValueError):
            library.verify(*parts)

    def test_html_escape(self):
        rows,_ = library.verify(*self.parts('<script>unexpected()</script>'))
        page = library.reader(rows)
        self.assertIn('&lt;script&gt;unexpected()',page)
        self.assertNotIn('<script>unexpected()',page)


if __name__ == '__main__':
    unittest.main()

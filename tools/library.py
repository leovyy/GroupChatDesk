"""Compare three operator-supplied views of a library and optionally build an offline reader."""
import argparse
import hashlib
import html
import json
import re
import sys
import zipfile
from pathlib import Path


def external(path):
    item = Path(path).resolve()
    if any((p / '.git').exists() for p in (item, *item.parents)):
        raise ValueError('Use a directory outside version control')
    return item


def clean(value):
    return re.sub(r'\s+', '', value)


def verify(full, chapters, index, heading='标题', body='正文'):
    full, chapters, index = map(external, (full, chapters, index))
    files = [full, chapters, index]
    if any(not f.is_file() or f.stat().st_size > 64 * 1024 * 1024 for f in files):
        raise ValueError('File limit exceeded')
    source = full.read_text(encoding='utf-8-sig')
    rows = []
    for line in index.read_text(encoding='utf-8-sig').splitlines():
        if line.strip():
            obj = json.loads(line)
            if not all(isinstance(obj.get(key), str) and obj[key].strip() for key in (heading, body)):
                raise ValueError('Missing title or body')
            rows.append({'title': obj[heading], 'text': obj[body]})
    if not rows:
        raise ValueError('No source entries')
    canonical = []
    sections = []
    with zipfile.ZipFile(chapters) as archive:
        members = sorted((m for m in archive.infolist() if not m.is_dir()),key=lambda m: m.filename)
        if not 0 < len(members) <= 4096 or sum(m.file_size for m in members) > 64 * 1024 * 1024:
            raise ValueError('Chapter package exceeds limit')
        labels = set()
        for member in members:
            name = Path(member.filename)
            if name.suffix.lower() != '.txt' or name.stem in labels:
                raise ValueError('Duplicate or unsupported chapter')
            labels.add(name.stem)
            content = clean(archive.read(member).decode('utf-8-sig'))
            subset = [r for r in rows if r['title'].startswith(name.stem + ' · ')]
            joined = clean(''.join(r['text'] for r in subset))
            if not subset or content not in (joined, clean(name.stem) + joined):
                raise ValueError('Chapter content mismatch')
            canonical.append(content)
            sections.append(len(subset))
    if sum(sections) != len(rows) or not clean(source).endswith(''.join(canonical)):
        raise ValueError('Full text and chapter package disagree')
    last = -1
    for row in rows:
        last = source.find(row['text'], last + 1)
        if last < 0:
            raise ValueError('Source order mismatch')
    digests = [hashlib.sha256(p.read_bytes()).hexdigest() for p in files]
    return rows, {'chapters':len(sections), 'entries':len(rows), 'per_chapter':sections, 'sha256':digests}


def reader(rows):
    # HTML text is escaped. Only a fixed search handler runs, with no external dependencies.
    intro = """<!doctype html><html lang="zh-CN"><meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<meta http-equiv="Content-Security-Policy" content="default-src 'none'; style-src 'unsafe-inline'; script-src 'unsafe-inline'; base-uri 'none'; form-action 'none'">
<title>本机资料检索</title>
<style>body{margin:auto;max-width:56rem;background:#fafaf7;color:#23332e;font-family:system-ui,sans-serif;line-height:1.7}
header{position:sticky;top:0;padding:1.2rem;background:#f2f6f3;border-bottom:1px solid #abb}
input{font:inherit;min-width:60%;padding:.5rem;border:1px solid #acbeba;border-radius:.3rem}
details{padding:.9rem 1.3rem;border-bottom:1px solid #ddd}summary{cursor:pointer;color:#07584b}
p{white-space:pre-wrap;overflow-wrap:anywhere}output{padding-left:1rem}</style>
<header><input id="term" type="search" placeholder="查找标题和正文" aria-label="查找标题和正文" autocomplete="off"><output id="found"></output></header>"""
    cards = ''.join('<details><summary>'+html.escape(row['title'])+'</summary><p>'+
                    html.escape(row['text'])+'</p></details>' for row in rows)
    tail = r"""<script>const input=document.querySelector('input'), cards=[...document.querySelectorAll('details')];
const full=cards.map(c=>c.textContent.toLowerCase());
function find(){let n=0;const q=input.value.trim().toLowerCase().split(/\s+/);
cards.forEach((card,i)=>{card.hidden=!q.every(k=>full[i].includes(k));if(!card.hidden)n++});
document.querySelector('output').textContent=n+' / '+cards.length}
input.addEventListener('input',find);find();</script></html>"""
    return intro+cards+tail


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('full')
    parser.add_argument('chapters')
    parser.add_argument('index')
    parser.add_argument('--heading', default='标题')
    parser.add_argument('--body', default='正文')
    parser.add_argument('--reader', help='New private HTML output path')
    parser.add_argument('--report', help='New local JSON report')
    options = parser.parse_args()
    rows, summary = verify(options.full, options.chapters, options.index, options.heading, options.body)
    for name, content in ((options.reader,lambda: reader(rows)),
                          (options.report,lambda: json.dumps(summary, indent=2))):
        if name:
            path = external(name)
            with path.open('x', encoding='utf-8') as f:
                f.write(content())
    print('PASS', summary['chapters'], 'chapters,', summary['entries'], 'entries')


if __name__ == '__main__':
    try:
        main()
    except Exception as exc:
        print('Library check failed.', type(exc).__name__, 'Check the three input versions and output paths.', file=sys.stderr)
        sys.exit(1)

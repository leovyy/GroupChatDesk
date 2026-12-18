"""Analyze local HTML-export chunks as JSON. No browser, network, or script evaluation."""
import argparse
import hashlib
import json
import re
import subprocess
import sys
import zipfile
from collections import Counter, defaultdict
from datetime import datetime, timezone
from pathlib import Path


def private_path(path):
    root = Path(path).resolve()
    if any((p / '.git').exists() for p in (root, *root.parents)):
        raise ValueError('Choose a directory outside version control')
    return root


def load_export(path):
    rows = []
    with zipfile.ZipFile(path) as archive:
        chunks = sorted((info for info in archive.infolist()
                         if re.search(r'(^|/)c[0-9]{6}\.js$', info.filename)),
                        key=lambda info: info.filename)
        if not 0 < len(chunks) < 2000 or sum(i.file_size for i in chunks) > 128 * 1024 * 1024:
            raise ValueError('Archive size or structure')
        if len({c.filename for c in chunks}) != len(chunks):
            raise ValueError('Repeated chunks')
        for info in chunks:
            if info.file_size > 32 * 1024 * 1024:
                raise ValueError('Large chunk')
            raw = archive.read(info).decode('utf-8-sig').strip()
            prefix = 'window.__wxChunk='
            if not (raw.startswith(prefix) and raw.endswith('];')):
                raise ValueError('Not a data chunk')
            block = json.loads(raw[len(prefix):-1])
            if not isinstance(block, list):
                raise ValueError('Unexpected chunk shape')
            rows.extend(block)
            if len(rows) > 400000:
                raise ValueError('Row limit')
    if not rows or len({r['session'] for r in rows}) != 1 or not rows[0]['session'].endswith('@chatroom'):
        raise ValueError('Expected one group')
    rows.sort(key=lambda row: (int(row['create_time']), int(row['local_id'])))
    kinds = {'text', 'quote', 'image', 'video', 'audio', 'voice', 'file', 'sticker', 'system', 'link'}
    for i, r in enumerate(rows, 1):
        r['i'] = i
        r['t'] = int(r['create_time'])
        # Keep the time of day when a canonical export date is available.
        if not re.fullmatch(r'\d{4}-\d\d-\d\d \d\d:\d\d:\d\d', str(r.get('time_str', ''))):
            r['time_str'] = datetime.fromtimestamp(r['t'], timezone.utc).strftime('%Y-%m-%d %H:%M:%S')
        if r['kind'] not in kinds:
            r['kind'] = 'other'
        r['p'] = str(r.get('sender_wxid') or '') if r['kind'] != 'system' else ''
        r['s'] = ' '.join((r.get('text') or '').split()) if r['kind'] in ('text', 'quote') else ''
        if len(r['s']) > 65536:
            r['s'] = ''
    return rows


def configure(path=None):
    global topics, holds, signals, promotion, question
    cfg = {}
    if path:
        rules = private_path(path)
        if rules.stat().st_size > 256 * 1024:
            raise ValueError('Rule file too large')
        cfg = json.loads(rules.read_text('utf-8-sig'))
    topics = {k: re.compile(v, re.I) for k, v in cfg.get('topics', {}).items()}
    holds = cfg.get('holds', {'可能涉及个人业务':r'密码|验证码|电话|身份证|订单|[@＠]|[0-9]{6,}'})
    signals = cfg.get('signals', {})
    promotion = re.compile(cfg.get('promo',r'https?://|广告|推广'), re.I)
    question = re.compile(cfg.get('q',r'[?？]|哪里|怎么|为什么|吗$'), re.I)


def promo(text):
    return len(text) > 150 or bool(promotion.search(text))


def q(text):
    return bool(question.search(text))


configure()


def sid(r):
    v=str(r.get('server_id') or '')
    return v if v.isdigit() and int(v)>0 else ''
def fold(r):
    return r['t'],r['p'],r['kind'],r['s']
def key(r):
    return ('s',sid(r)) if sid(r) else ('f',*fold(r))
def diff(left,right):
    if left[0]['session']!=right[0]['session']:raise ValueError('两份导出群不同')
    extra=[];matched=[];stale=[];changed=[]
    before=defaultdict(list)
    for r in left:before[key(r)].append(r)
    for r in right:
        a=before.get(key(r))
        if not a:extra.append(r);continue
        m=next((j for j,k in enumerate(a) if fold(k)==fold(r)),0)
        old=a.pop(m);matched.append((old,r))
        if fold(old)!=fold(r):changed.append((old,r))
    for a in before.values():stale+=a
    if len(matched)+len(extra)!=len(right) or len(matched)+len(stale)!=len(left):raise ValueError('Invalid join')
    return matched,extra,stale,changed

def questions(rows):
    return [r for r in rows if r['s'] and not promo(r['s']) and q(r['s'])]
def member(rows):
    return {r['p'] for r in rows if r['p']}

def hits(table,t):
    return [k for k,v in table.items() if re.search(v,t,re.I)]
def analyse(rows):
    ix={sid(r):r for r in rows if sid(r)}
    for r in rows:
        text=r['s']
        r['ask']=bool(text and not promo(text) and q(text))
        r['skip']=bool(text and promo(text))
        r['risk']=hits(holds,text)
        r['tags']=[k for k,v in topics.items() if v.search(text)] if text and not r['skip'] else []
        r['cues']=hits(signals,text) if text and not r['skip'] else []
        if '短句指代' in r['cues'] and len(text)>13:r['cues'].remove('短句指代')
        z=ix.get(str((r.get('quote') or {}).get('server_id',''))) if r['kind']=='quote' else None
        r['reply']=z['i'] if z and z['i']<r['i'] else 0
        r['peer']=bool(r['reply'] and r['p'] and z['p'] and r['p']!=z['p'])
def metric(rows,diff):
    qs=[r for r in diff if r['ask']]
    others=[r for r in diff if r['peer']]
    qids={r['i'] for r in qs}
    tied=[r for r in others if r['reply'] in qids]
    def span(xs,secs):
        i=0;start=0;n=0;peak=0
        for j,r in enumerate(xs):
            while r['t']-xs[i]['t']>=secs:i+=1
            if j-i+1>peak:peak=j-i+1;start=xs[i]['i'];n=r['i']
        return (peak,start,n)
    def nearby(r,s,before,after,select=lambda y:True):
        i=r['i']-1
        out=[]
        if before:
            k=i-1
            while k>=0 and r['t']-rows[k]['t']<=s:
                if select(rows[k]):out.append(rows[k])
                k-=1
        if after:
            k=i+1
            while k<len(rows) and rows[k]['t']-r['t']<=s:
                if select(rows[k]):out.append(rows[k])
                k+=1
        return out
    def peerask(r,t):
        return bool(nearby(r,t,True,True,lambda y:y['ask'] and y['p']!=r['p'] and y['i'] in qids))
    near=lambda r:nearby(r,45,True,True,lambda u:u['kind'] in ('image','video') and u['p'])
    media=[[any(y['p']==r['p'] for y in z),any(y['p']!=r['p'] for y in z)] for r in qs for z in [near(r)]]
    n_same=sum(i for i,j in media);n_other=sum(j and not i for i,j in media)
    if len(media)!=len(qs):raise ValueError('Invalid count')
    pointers=[r for r in qs if '短句指代' in r['cues']]
    following=[r for r in qs if nearby(r,8,False,True,lambda y:y['p']==r['p'] and y['s'])]
    return dict(count=len(diff),speaker=len(member(diff)),texts=sum(bool(r['s']) for r in diff),ask=len(qs),askers=len(member(qs)),days=Counter(r['time_str'][:10] for r in diff),kinds=Counter(r['kind'] for r in diff),peers=len(others),quoted=len(tied),qtargets=len(set(r['reply'] for r in tied)),
      overlap=sum(peerask(r,10) for r in qs),overlap30=sum(peerask(r,30) for r in qs),complement=len(following),pointer=len(pointers),mediaSame=n_same,mediaOnlyOther=n_other,mediaBoth=sum(i and j for i,j in media),peaks=[span([r for r in diff if r['s']],t) for t in [10,60,300]],topics={t:[len(c),len(member(c))] for t in topics for c in [[r for r in qs if t in r['tags']]]},risks=Counter(g for r in qs for g in r['risk']),riskUnique=sum(bool(r['risk']) for r in qs),cues=Counter(g for r in qs for g in r['cues']),dev=sum('招募或买卖' in r['cues'] for r in qs),hours=Counter(r['time_str'][11:13] for r in diff),isolated=sum(not r['tags'] for r in qs))


def records(xs):
    """Aggregate only approved labels and counts. Never save a transcript."""
    people=defaultdict(list)
    for r in xs:
        if not r['p']:continue
        h=hashlib.sha256(('archive-v1:'+r['session']+'|'+r['p']).encode()).hexdigest().upper()[:24]
        people[h].append(r)
    data=[]
    def note(h,k,v,rr):
        data.append(dict(person=h,field=k,value=v,count=len(rr),start=rr[0]['t'],latest=rr[-1]['t']))
    for h,rr in people.items():
        note(h,'参与','记录',rr)
        for tag in topics:
            mentions=[r for r in rr if r['ask'] and not r['risk'] and tag in r['tags'] and '招募或买卖' not in r['cues']]
            if mentions:note(h,'疑问线索',tag,mentions)
    return data

def anonymized_trace(rows):
    # Preserve the observed arrival intervals. Drop commercial messages and identifiers
    # in this process. Only ephemeral labels are passed to the offline test harness. No file of chat texts.
    codes={};trace=[];hidden=0
    for r in rows:
        if not (r['s'] and r['p']):continue
        text=r['s']
        if r['skip'] or '可能涉及个人业务' in r['risk'] or re.search(r'@|＠|https?://|[a-zA-Z0-9_-]{10,}|[0-9]{6,}',text,re.I):
            text='已隐去的句子';hidden+=1
        if text in {'I','V'}:text+='。'
        person=codes.setdefault(r['p'],len(codes)+1)
        trace.append([r['i'],r['t']-rows[0]['t'],person,1 if r['ask'] else 0,text])
    return trace,hidden

def save_report(destination, rows, extra, stats):
    destination.mkdir(exist_ok=False)
    (destination / 'statistics.json').write_text(json.dumps(stats, ensure_ascii=False, indent=2), 'utf-8')
    added = {r['i'] for r in extra}
    # Keep only numeric positions, accepted categories and boolean flags.
    with (destination / 'index.tsv').open('x', encoding='utf-8', newline='') as output:
        output.write('index\tkind\tnew\tquestion\treply\tflagged\ttopics\n')
        for row in rows:
            labels = ','.join(t for t in row['tags'] if re.fullmatch(r'[\w -]{1,48}', t))
            output.write('\t'.join(map(str, (row['i'], row['kind'], int(row['i'] in added), int(row['ask']),
                                               row['reply'], int(bool(row['risk'])), labels))) + '\n')


def run_probe(executable, mode, payload, directory):
    path = private_path(executable)
    if path.name.lower() != 'offlinechecks.exe' or mode not in {'archive-traffic', 'archive-arrivals', 'aggregate'}:
        raise ValueError('Use the locally built offline harness')
    ret = subprocess.run([str(path), mode], cwd=directory, timeout=240, capture_output=True,
                         input=json.dumps(payload, ensure_ascii=False).encode('utf-8'), check=False)
    if ret.returncode:
        raise ValueError('Offline profile or fixture mismatch')
    if mode != 'aggregate':
        return json.loads(ret.stdout.decode('utf-8-sig'))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('latest', type=Path)
    parser.add_argument('--previous', type=Path)
    parser.add_argument('--rules', type=Path, help='Local, trusted classification rules')
    parser.add_argument('--output', required=True, type=Path)
    parser.add_argument('--replay', type=Path, help='Local OfflineChecks.exe built with the matching fixture profile')
    parser.add_argument('--aggregate', type=Path, help='Save label aggregates through the local user-protected journal writer')
    args = parser.parse_args()
    destination = private_path(args.output)
    if destination.exists():
        raise ValueError('Output directory must be new')
    configure(args.rules)
    latest = load_export(private_path(args.latest))
    old = load_export(private_path(args.previous)) if args.previous else []
    matched, extra, missing, changed = diff(old, latest) if old else ([], latest, [], [])
    analyse(latest)
    stats = metric(latest, extra)
    stats.update(total=len(latest), matched=len(matched), missing=len(missing), changed=len(changed))
    if (args.replay or args.aggregate) and (missing or changed or not extra):
        raise ValueError('Review changes before replay or aggregation')
    save_report(destination, latest, extra, stats)
    if args.replay:
        trace, hidden = anonymized_trace(extra)
        reports = {'filtered': hidden}
        for mode in ('archive-traffic', 'archive-arrivals'):
            reports[mode] = run_probe(args.replay, mode, trace, destination)
        (destination / 'replay.json').write_text(json.dumps(reports, indent=2), 'utf-8')
    if args.aggregate:
        if not args.rules:
            raise ValueError('A matching local rule profile is required')
        run_probe(args.aggregate, 'aggregate', records(extra), destination)
    print('Local analysis complete', len(latest), 'rows,', len(extra), 'additions')


if __name__ == '__main__':
    try:
        main()
    except Exception as exc:
        print('Analysis failed.', type(exc).__name__, 'Check input format, local profile and output path.', file=sys.stderr)
        sys.exit(1)

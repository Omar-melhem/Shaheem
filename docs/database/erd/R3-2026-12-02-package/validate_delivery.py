from pathlib import Path
from collections import Counter, defaultdict
import base64, hashlib, html, json, re, urllib.parse, zlib
import xml.etree.ElementTree as ET

HERE = Path(__file__).resolve().parent
data = json.loads((HERE/'schema.json').read_text())
tables = {t['name']:t for t in data['tables']}
physical = {n:t for n,t in tables.items() if not n.startswith('readmodels.')}
reads = {n:t for n,t in tables.items() if n.startswith('readmodels.')}
diagram = HERE/'SHAHM_DATABASE_ERD_2026-12-02_R3.drawio'
root = ET.parse(diagram).getroot()
pages = root.findall('diagram')
page_ids = {p.get('id') for p in pages}
definitions = defaultdict(list)

assert len(physical)==32 and len(reads)==6 and len(pages)==11
assert sum(len(t['columns']) for t in physical.values())==250
assert sum(len(t['columns']) for t in reads.values())==52
assert 'accounts.merchant_users' not in tables and 'reference.cities' not in tables
assert not any('bundle' in n for n in tables)

for p in pages:
    rr=p.find('mxGraphModel/root')
    ids=[e.get('id') for e in rr if e.get('id')]
    assert len(ids)==len(set(ids)), (p.get('id'),'duplicate ID')
    for c in rr.iter('mxCell'):
        for attr in ('source','target','parent'):
            if c.get(attr): assert c.get(attr) in ids, (p.get('id'),attr,c.get(attr))
    for o in rr.findall('object'):
        if o.get('link','').startswith('data:page/id,'):
            assert o.get('link').split(',')[-1] in page_ids
        if not o.get('entity') or o.get('representation')=='reference': continue
        name=o.get('entity'); expected=tables[name]
        fields=[f for f in rr.findall('object') if f.get('attribute') and f.find('mxCell').get('parent')==o.get('id')]
        actual=[(f.get('attribute'),f.get('datatype'),f.get('nullable')) for f in fields]
        exp=[(c[0],c[1],str(c[2]=='نعم').lower()) for c in expected['columns']]
        assert actual==exp, (p.get('id'),name,actual,exp)
        assert o.get('tooltip')==expected['notes'], (name,'notes out of sync')
        definitions[name].append(p.get('id'))
        box=o.find('mxCell/mxGeometry')
        for f in fields:
            g=f.find('mxCell/mxGeometry')
            assert float(g.get('y'))+float(g.get('height'))<=float(box.get('height'))

for n in physical: assert len(definitions[n])==2, (n,definitions[n])
for n in reads: assert len(definitions[n])==1
master=next(p for p in pages if p.get('id')=='p01')
edges=master.findall('.//mxCell[@edge="1"]')
assert len(edges)==len(data['relationships'])==63
safe=lambda s:re.sub(r'[^a-zA-Z0-9_-]','_',s)
expected_edges=Counter(('entity_'+safe(r['child'])+'__'+r['fk'], 'entity_'+safe(r['parent'])+'__'+r['pk']) for r in data['relationships'])
assert Counter((e.get('source'),e.get('target')) for e in edges)==expected_edges
for r in data['relationships']:
    assert r['fk'] in {c[0] for c in tables[r['child']]['columns']}
    assert r['pk'] in {c[0] for c in tables[r['parent']]['columns']}

dictionary=(HERE/'DATA_DICTIONARY_R3.md').read_text()
for n,t in tables.items():
    block=dictionary.split('## '+n+'\n',1)[1].split('\n## ',1)[0]
    for c in t['columns']: assert f'| `{c[0]}` | `{c[1]}` |' in block, (n,c[0])
prompt=(HERE/'PROMPT_FOR_CLAUDE_AREAS_AND_CAPTAINS.md').read_text()
for phrase in ['إضافة حزمة مناطق','إضافة تفرع من هذه المنطقة','إضافة منطقة جديدة','تأكيد الإنشاء','رجوع للتعديل']:
    assert phrase in prompt
assert len(list((HERE/'references').glob('*.png')))==7
for name in re.findall(r'`(\d\d-[^`]+\.png)`',prompt): assert (HERE/'references'/name).is_file()

# A portable launcher, generated from this exact revision; never reuse an old #R payload.
encoded=urllib.parse.quote(diagram.read_text(),safe="~()*!.'-").encode()
compress=zlib.compressobj(9,zlib.DEFLATED,-15)
payload=base64.b64encode(compress.compress(encoded)+compress.flush()).decode()
url='https://app.diagrams.net/?title='+diagram.name+'&dark=0#R'+payload
assert urllib.parse.unquote(zlib.decompress(base64.b64decode(payload),-15).decode())==diagram.read_text()
launcher='''<!doctype html><html lang="ar" dir="rtl"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>شهم ERD — R3</title><style>body{font:20px Arial;max-width:800px;margin:70px auto;padding:24px;line-height:1.9;color:#172554;background:#f8fafc}a{display:block;padding:18px;margin:24px 0;background:#8c2335;color:white;border-radius:12px;text-align:center;text-decoration:none}p{margin:12px 0}</style><h1>شهم — مخطط قاعدة البيانات R3</h1><p>32 جدولاً · 63 علاقة · 302 حقلاً · 6 نماذج قراءة · 11 صفحة</p><p>نسخة 2 ديسمبر 2026: تحديث حقول المناطق والكابتن وتوثيق إضافة حزمة مناطق.</p><a href="'''+html.escape(url,quote=True)+'''">فتح الرسم القابل للتعديل في draw.io</a><p>يفتح الرابط نسخة هذا الملف مباشرة. لحفظ تعديلاتك استخدم File → Save As. يمكنك أيضاً فتح ملف .drawio مباشرة من التطبيق.</p><p>مسودة تصميم؛ لم تُنفّذ قاعدة بيانات أو migrations.</p></html>'''
(HERE/'OPEN_IN_DRAWIO.html').write_text(launcher)

report=json.loads((HERE/'verification.json').read_text())
report.update(schema_field_match='passed on every full table occurrence',table_notes_match='passed',cross_page_consistency='passed',exact_fk_endpoint_set='passed',page_links='passed',field_container_bounds='passed',dictionary_field_match='passed',screenshot_count=7,launcher_roundtrip='passed',diagram_sha256=hashlib.sha256(diagram.read_bytes()).hexdigest(),stored_columns=250,read_fields=52,visual_review='Not recorded by structural validator; see visual_review.json if present.',product_runtime_checks='Not run: this task creates a Claude handoff and ERD, not frontend changes.')
(HERE/'verification.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n')
print(json.dumps({k:report[k] for k in ['physical_tables','foreign_keys','stored_columns','read_fields','schema_field_match','exact_fk_endpoint_set','dictionary_field_match','launcher_roundtrip']},ensure_ascii=False))

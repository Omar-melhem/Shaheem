from pathlib import Path
import html
import json
import math
import re
import xml.etree.ElementTree as ET

HERE = Path(__file__).resolve().parent
DATA = json.loads((HERE/'schema.json').read_text(encoding='utf-8'))
TABLES = {t['name']:t for t in DATA['tables']}
PHYSICAL = {k:v for k,v in TABLES.items() if not k.startswith('readmodels.')}
RELS = DATA['relationships']
WIDTH, ROW, HEADER = 610, 29, 56
COLORS = {
 'auth':('#1E40AF','#EFF6FF'), 'accounts':('#0F766E','#F0FDFA'),
 'reference':('#475569','#F8FAFC'), 'pricing':('#0E7490','#ECFEFF'),
 'tracking':('#047857','#ECFDF5'), 'orders':('#B45309','#FFFBEB'),
 'dispatch':('#6D28D9','#F5F3FF'), 'finance':('#BE123C','#FFF1F2'),
 'system':('#334155','#F1F5F9'), 'readmodels':('#7C3AED','#FAF5FF'),
}
PAGES = [
 ('p00','00 START — دليل الرسم'),
 ('p01','01 MASTER — جميع الجداول'),
 ('p02','02 AUTH — الدخول والأدوار'),
 ('p03','03 MERCHANT — التاجر والأسعار'),
 ('p04','04 CAPTAIN — الكابتن والموقع'),
 ('p05','05 ORDERS — الطلب وسجلاته'),
 ('p06','06 DISPATCH — توزيع الطلبات'),
 ('p07','07 WALLET — المحفظة والعمولة'),
 ('p08','08 PLATFORM — الموثوقية والتدقيق'),
 ('p09','09 READ MODELS — قراءات مشتقة'),
 ('p10','10 RULES — القرارات المعتمدة'),
]
OWNER_PAGE = {}
GROUPS = {
 'p02':['auth.users','auth.roles','auth.user_roles','accounts.user_profiles',
        'auth.user_sessions','auth.refresh_tokens','auth.push_registrations'],
 'p03':['accounts.merchants','accounts.merchant_pickup_locations',
        'reference.governorates','reference.areas','reference.merchant_categories',
        'pricing.merchant_area_prices','pricing.merchant_area_coverage'],
 'p04':['accounts.captains','tracking.captain_availability','tracking.captain_latest_locations'],
 'p05':['orders.orders','orders.order_assignments','orders.order_events','orders.scheduled_commitments'],
 'p06':['dispatch.settings','dispatch.attempts','dispatch.batches','dispatch.order_offers'],
 'p07':['finance.commission_settings','finance.wallets','finance.wallet_recharges','finance.wallet_entries'],
 'p08':['system.idempotency_records','system.outbox_messages','system.audit_events'],
 'p09':[n for n in TABLES if n.startswith('readmodels.')],
}
for page,names in GROUPS.items():
    for name in names: OWNER_PAGE[name]=page
assert set(OWNER_PAGE)==set(TABLES)

MX = ET.Element('mxfile', host='app.diagrams.net', modified='2026-12-02T00:00:00.000Z',
                agent='Codex — native editable ERD', version='26.0.0', type='device')
PAGE_OBJECTS=[]

def safe(s): return re.sub(r'[^a-zA-Z0-9_-]','_',s)
def esc(s): return html.escape(str(s),quote=True)
def geom(parent,x,y,w,h):
    return ET.SubElement(parent,'mxGeometry',x=str(x),y=str(y),width=str(w),height=str(h), **{'as':'geometry'})

class Page:
    def __init__(self,id,name,width=2600,height=2400):
        self.id,self.name,self.width,self.height=id,name,width,height
        diagram=ET.SubElement(MX,'diagram',id=id,name=name)
        self.model=ET.SubElement(diagram,'mxGraphModel',dx='1400',dy='850',grid='1',gridSize='10',guides='1',
            tooltips='1',connect='1',arrows='1',fold='1',page='0',pageScale='1',pageWidth=str(width),pageHeight=str(height),
            math='0',shadow='0',background='#FFFFFF')
        self.root=ET.SubElement(self.model,'root')
        ET.SubElement(self.root,'mxCell',id='0')
        for lid,label,visible in [('links','Business foreign keys','1'),('audit','Audit foreign keys — enable in Layers','0'),('1','Entities and notes','1')]:
            ET.SubElement(self.root,'mxCell',id=lid,value=label,parent='0',visible=visible)
        self.nodes={}
        self.boxes=[]
        self.edge_count=0
        self.counter=0
        PAGE_OBJECTS.append(self)
    def text(self,value,x,y,w,h,size=18,color='#334155',bold=False,align='left',fill='none',stroke='none',link=None,tooltip=None):
        self.counter+=1
        attrs=dict(id=f'text{self.counter}',label=value)
        if link: attrs['link']=link
        if tooltip: attrs['tooltip']=tooltip
        obj=ET.SubElement(self.root,'object',attrs)
        style=f'rounded=0;whiteSpace=wrap;html=1;align={align};verticalAlign=middle;spacing=10;fontFamily=Arial;fontSize={size};fontColor={color};fillColor={fill};strokeColor={stroke};'
        if bold: style+='fontStyle=1;'
        cell=ET.SubElement(obj,'mxCell',vertex='1',parent='1',style=style)
        geom(cell,x,y,w,h)
        return attrs['id']
    def heading(self,title,subtitle):
        self.text('SHAHM  /  DATABASE DESIGN',60,22,self.width-120,30,15,'#BE123C',True)
        self.text(title,60,62,self.width-120,54,32,'#0F172A',True)
        self.text(subtitle,60,122,self.width-120,53,15,'#475569')
        self.text('R3 • 2026-12-02   |   FK: Crow’s Foot   |   ? = NULL   |   PK / FK / UQ   |   Double-click to edit',60,182,self.width-340,34,13,'#475569',fill='#F8FAFC')
        self.text('← الدليل / START',self.width-265,182,200,34,13,'#1D4ED8',True,link='data:page/id,p00')
    def entity(self,name,x,y,reference=False,selected=None):
        t=TABLES[name]
        color,bg=COLORS[name.split('.')[0]]
        cols=t['columns']
        if selected is not None: cols=[c for c in cols if c[0] in selected]
        if reference:
            required={r['pk'] for r in RELS if r['parent']==name}
            cols=[c for c in cols if 'PK' in c[3] or c[0] in required]
        eid='entity_'+safe(name)
        assert name not in self.nodes
        self.nodes[name]=dict(id=eid,x=x,y=y,w=WIDTH,h=HEADER+len(cols)*ROW+8,cols={})
        h=self.nodes[name]['h']
        self.boxes.append((name,x,y,WIDTH,h))
        suffix=' <font color="#94A3B8">[REF]</font>' if reference else ''
        label=f'<div style="text-align:left"><b>{esc(name)}</b>{suffix}<br/><font style="font-size:12px">{esc(t["title"])}</font></div>'
        attr=dict(id=eid,label=label,tooltip=t['notes'],link='data:page/id,'+OWNER_PAGE[name],
                  entity=name,representation='reference' if reference else ('readmodel' if name.startswith('readmodels.') else 'physical'))
        obj=ET.SubElement(self.root,'object',attr)
        border='#94A3B8' if reference else color
        style=f'swimlane;html=1;startSize={HEADER};horizontal=1;rounded=0;collapsible=0;container=1;childLayout=none;resizeParent=0;resizeLast=0;swimlaneFillColor=#FFFFFF;fillColor={bg};strokeColor={border};strokeWidth=1.4;fontColor={color};fontFamily=Arial;fontSize=16;align=left;spacingLeft=12;spacingTop=2;'
        if name.startswith('readmodels.') or name=='pricing.merchant_area_coverage': style+='dashed=1;dashPattern=5 3;'
        cell=ET.SubElement(obj,'mxCell',vertex='1',parent='1',style=style)
        geom(cell,x,y,WIDTH,h)
        for i,c in enumerate(cols):
            key=[]
            if 'PK' in c[3]: key.append('PK')
            if 'FK ->' in c[3]: key.append('FK')
            if 'UNIQUE' in c[3]: key.append('UQ')
            cid=eid+'__'+c[0]
            self.nodes[name]['cols'][c[0]]=dict(id=cid,y=y+HEADER+ROW*(i+.5))
            keystr='/'.join(key) or '·'
            nullable=' ?' if c[2]=='نعم' else ''
            value=f'<table style="width:100%;border-collapse:collapse;font-family:Arial;font-size:12px" cellpadding="0" cellspacing="0"><tr><td style="width:72px;color:{color};font-weight:bold">{keystr}</td><td style="width:322px;font-family:Courier New">{esc(c[0])}</td><td style="color:#64748B;font-family:Courier New">{esc(c[1])}{nullable}</td></tr></table>'
            obj=ET.SubElement(self.root,'object',id=cid,label=value,tooltip=c[4]+'\n'+c[3]+'\nNULL: '+c[2],attribute=c[0],datatype=c[1],nullable=str(c[2]=='نعم').lower())
            style='text;html=1;whiteSpace=wrap;overflow=hidden;align=left;verticalAlign=middle;spacingLeft=10;spacingRight=7;fontColor=#0F172A;strokeColor=#E2E8F0;strokeWidth=0.5;fillColor=#FFFFFF;portConstraint=eastwest;resizable=0;movable=0;'
            if key: style+='fontStyle=1;'
            cell=ET.SubElement(obj,'mxCell',vertex='1',parent=eid,style=style)
            geom(cell,0,HEADER+i*ROW,WIDTH,ROW)
        if reference:
            self.text('REF: نفس الجدول في صفحة أخرى؛ ليس نسخة تخزين',x,y+h+3,WIDTH,28,11,'#64748B')
        return h
    def fk(self,r,index):
        if r['child'] not in self.nodes or r['parent'] not in self.nodes: return
        child,parent=self.nodes[r['child']],self.nodes[r['parent']]
        if r['fk'] not in child['cols'] or r['pk'] not in parent['cols']: return
        cid=child['cols'][r['fk']]['id']; pid=parent['cols'][r['pk']]['id']
        audit=r['audit']
        color='#94A3B8' if audit else COLORS[r['child'].split('.')[0]][0]
        many='ERzeroToOne' if r['unique'] else 'ERzeroToMany'
        one='ERzeroToOne' if r['optional'] else 'ERmandOne'
        right=parent['x']>child['x']
        style=f'edgeStyle=orthogonalEdgeStyle;rounded=0;html=1;strokeColor={color};strokeWidth=1.2;startArrow={many};startFill=0;endArrow={one};endFill=0;startSize=11;endSize=11;fontSize=11;jettySize=25;orthogonalLoop=1;opacity=65;'
        style+=f'exitX={1 if right else 0};exitY=0.5;exitDx=0;exitDy=0;entryX={0 if right else 1};entryY=0.5;entryDx=0;entryDy=0;'
        if r['child']==r['parent']: style+='elbow=vertical;'
        layer='audit' if audit else 'links'
        cell=ET.SubElement(self.root,'mxCell',id=f'fk{index}',value='',edge='1',parent=layer,source=cid,target=pid,style=style)
        g=ET.SubElement(cell,'mxGeometry',relative='1',**{'as':'geometry'})
        if child['x']==parent['x']:
            lane=child['x']+WIDTH+35+(index%4)*14
            a=ET.SubElement(g,'Array',**{'as':'points'})
            ET.SubElement(a,'mxPoint',x=str(lane),y=str(child['cols'][r['fk']]['y']))
            ET.SubElement(a,'mxPoint',x=str(lane),y=str(parent['cols'][r['pk']]['y']))
            cell.set('style',style+'exitX=1;entryX=1;')
        self.edge_count+=1
    def relations(self):
        for i,r in enumerate(RELS): self.fk(r,i)
    def source_edge(self,source,target,index):
        cell=ET.SubElement(self.root,'mxCell',id='derivation'+str(index),value='DERIVED • ليس FK',edge='1',parent='links',source=source,target=target,
            style='edgeStyle=orthogonalEdgeStyle;rounded=0;html=1;dashed=1;strokeColor=#7C3AED;strokeWidth=1.2;endArrow=open;startArrow=none;fontColor=#7C3AED;fontSize=12;labelBackgroundColor=#FFFFFF;')
        ET.SubElement(cell,'mxGeometry',relative='1',**{'as':'geometry'})

def height(name): return HEADER+ROW*len(TABLES[name]['columns'])+8

# Start page: human-readable entry point; clickable page navigation.
p=Page(*PAGES[0],width=2200,height=1680)
p.heading('شهم — مخطط قاعدة البيانات', 'R3 • Owner decisions • PostgreSQL • ASP.NET Identity • ERD موحد للتطبيق ولوحتي التاجر والأدمن')
p.text(str(len(PHYSICAL)),70,265,260,100,66,'#0F766E',True,fill='#F0FDFA')
p.text('جداول تخزين مقترحة',70,365,260,42,17,'#0F766E',True,fill='#F0FDFA')
p.text(str(len(RELS)),355,265,260,100,66,'#1E40AF',True,fill='#EFF6FF')
p.text('علاقات Foreign Key',355,365,260,42,17,'#1E40AF',True,fill='#EFF6FF')
p.text(str(sum(len(t['columns']) for t in TABLES.values())),640,265,260,100,66,'#B45309',True,fill='#FFFBEB')
p.text('حقول موصوفة مع القراءات',640,365,260,42,16,'#B45309',True,fill='#FFFBEB')
p.text(str(len(TABLES)-len(PHYSICAL)),925,265,260,100,66,'#7C3AED',True,fill='#FAF5FF')
p.text('نماذج قراءة وليست جداول',925,365,260,42,16,'#7C3AED',True,fill='#FAF5FF')
p.text('<b>كيف نكمل التحليل؟</b><br/>افتح صفحة القسم من الروابط، كبّر إلى 100%، وراجع الجداول والعلاقات معنا. كل جدول وحقل وخط عنصر قابل للتعديل. مرّر على الحقل لرؤية القيود والشرح. اضغط عنوان الجدول للانتقال لصفحة قسمه.',1250,265,860,142,18,'#334155',fill='#F8FAFC')
for i,(pid,label) in enumerate(PAGES[1:]):
    col=i%2; row=i//2
    p.text(esc(label),70+col*1040,460+row*92,1000,70,20,'#0F172A',True,fill='#F8FAFC',stroke='#CBD5E1',link='data:page/id,'+pid)
p.text('<b>مفتاح الرسم</b><br/>PK = مفتاح أساسي؛ FK = مرجع؛ UQ = فريد؛ ? = يسمح NULL. علامتا | = واحد، و○ = اختياري، والشُعب = متعدد. العلاقة 0..* لا تفرض وجود صف ابن. قراءات DERIVED بخط متقطع بنفسجي لا تنشئ FK أو جدولاً.<br/><br/>العلاقات التقنية للمُنشئ/المعدِّل محفوظة في Layer منفصل ومخفية افتراضياً لتسهيل القراءة. أظهرها من View → Layers. كل علاقات FK محفوظة في صفحة MASTER، بما فيها علاقات التدقيق المخفية.',70,970,1000,260,18,'#334155',fill='#EFF6FF')
p.text('<b>التصحيحات المعتمدة في هذه النسخة</b><br/>السعر حسب (التاجر، المنطقة)؛ التغطية مستقلة عن السعر؛ تسجيل موقع المتجر غير محصور داخل حدود مناطق التوصيل.<br/><br/><b>قيودك المستمرة</b><br/>لا حجز عمولة ولا PIN استلام؛ الخصم من المحفظة عند التسليم؛ الشحن لا يتجاوز بالرصيد 5 دنانير؛ توزيع يبدأ 3km وينتهي 10km ثم الأدمن. لا تنسخ قواعد Demo المتعارضة.',1110,970,1000,260,18,'#334155',fill='#FFF1F2')
p.text('المستطيل المرجعي REF هو نفس الجدول على صفحة أخرى؛ لا يضيف جدولاً في قاعدة البيانات. لكل فرع حساب مستقل بلا ربط فروع؛ لا جدول merchant_users. التقييم الحالي يحدده الأدمن؛ الأرباح صافي بعد العمولة. الملف مسودة مراجعة، وليس مخطط SQL منفذاً.',70,1260,2040,90,17,'#92400E',fill='#FFFBEB')
p.text('R3: تحديث حقول المناطق والكباتن ومسار إضافة حزمة مناطق. القرارات والمصادر في الصفحة 10؛ الفرق التفصيلي في CHANGELOG_R3.md. تاريخ النسخة: 2026-12-02.',70,1385,2040,55,15,'#64748B')

# All 32 physical entities and all FK edges; only the audit layer starts hidden.
p=Page(*PAGES[1],width=5580,height=3300)
p.heading('MASTER — جميع جداول التخزين وعلاقاتها', 'الخريطة الشاملة للمراجعة؛ استخدم صفحات الأقسام للعمل التفصيلي. جميع الحقول الفعلية هنا، وقراءات API في صفحة مستقلة.')
columns=[GROUPS['p02'],GROUPS['p03'],GROUPS['p04'],GROUPS['p05'],GROUPS['p06'],GROUPS['p07'],GROUPS['p08']]
labels=['AUTH / الدخول','MERCHANT / التاجر','CAPTAIN / الكابتن','ORDERS / الطلبات','DISPATCH / التوزيع','FINANCE / المحفظة','PLATFORM / النظام']
for j,names in enumerate(columns):
    x=70+j*785; y=310
    p.text(labels[j],x,250,WIDTH,42,21,'#0F172A',True,fill='#F1F5F9')
    for name in names:
        h=p.entity(name,x,y); y+=h+68
    p.height=max(p.height,y+90)
p.model.set('pageHeight',str(p.height))
p.relations()
assert p.edge_count==len(RELS)

# Focused domain pages, three columns, with compact references to external tables.
SUBTITLES={
 'p02':('الدخول والأدوار والجلسات','حساب دخول واحد، لا كلمة مرور في جدول التاجر أو الكابتن. UserId ثابت؛ PK المركب في user_roles يحل علاقة الأدوار المتعددة.'),
 'p03':('التاجر والمراجع والأسعار','حساب مستقل لكل فرع؛ المحافظة ثم المنطقة والتقسيم؛ GPS للمتجر. السعر والتغطية حقيقتان منفصلتان لكل فرع ومنطقة.'),
 'p04':('الكابتن والإتاحة وآخر موقع','الإتاحة مستقلة عن تفعيل الحساب. صف موقع واحد لكل كابتن؛ تحديث العينة ليس انتقال حالة طلب أو أرشيف مسار.'),
 'p05':('الطلب ومسؤولية التنفيذ والتاريخ','الطلب مصدر الحقيقة؛ الإسنادات تحفظ المسؤولية عبر النقل؛ المؤجل يبدأ بزر الكابتن؛ الوصول يسبق الاستلام ويغلق إلغاء التاجر؛ لا سجل طلبات مكرر.'),
 'p06':('دفعات التوزيع والعروض','البداية 3km والحد الأقصى 10km ثم الأدمن؛ قبول واحد ذري؛ نطاقات الجولات الوسيطة ومهل العروض تحتاج إغلاق التحليل.'),
 'p07':('المحفظة والعمولة والحركات','الأموال BIGINT بالفلس؛ لا حجز عمولة؛ الخصم مرة عند التسليم. سقف 5000 فلس شرط للرصيد الناتج عن شحن جديد، وليس لكل حوالة.'),
 'p08':('منع التكرار والأحداث والتدقيق','أوامر idempotent، وOutbox لأحداث الأعمال بعد المعاملة، وسجل تدقيق بلا أسرار. لا تمرر عينات GPS عالية التكرار عبر Outbox الأعمال.'),
}
NOTES={
 'p02':'<b>قواعد مهمة</b><br/>Admin فقط ينشئ الحسابات. وجود UserId لا يمنح وصولاً؛ افحص الدور وملكية المورد. Username فريد عالمياً. Access JWT ليس جدول سجل لكل توكن؛ refresh_tokens يحتفظ ببصمة توكن التجديد. حجز الأسماء للأبد محسوم وآليته مفتوحة؛ سياسة الشهر ثابت أم متجدد في صفحة RULES.',
 'p03':'<b>Orderable =</b> حساب وفرع فعالان + وجهة وأصولها فعالة + تغطية وسعر موجب + نقطة استلام صالحة.<br/>لا تستنتج التغطية من وجود السعر أو من نقطة المتجر. نسخ السعر على الطلب snapshot تاريخي. merchants.user_id فريد: حساب واحد لكل فرع بلا ترابط فروع. المناطق وتفرعاتها في areas مع parent_area_id ضمن المحافظة نفسها. الحزمة: إدخال منظم ثم مراجعة وتأكيد؛ لا جدول حزم ولا وراثة سعر أو تغطية. aliases والملاحظات الداخلية محفوظة.',
 'p04':'<b>بيانات الكابتن</b><br/>admin_rating مع المنفذ والوقت؛ admin_notes داخلية. الاسم في user_profiles والدخول والتفعيل في users؛ لا كلمة مرور أو رصيد مكرر هنا.<br/><b>آخر موقع ≠ تتبع عام</b><br/>التاجر يتتبع طلبه عبر إسناده الجاري فقط. لا موقع لالتزام مؤجل قبل زر البداية؛ GPS للتاجر أثناء الاستلام فقط، ويحجب بعده وبعد الإلغاء/النقل. هاتف الكابتن مخفي للتاجر. captured_at وreceived_at مختلفان. عينة متأخرة لا تستبدل الأحدث. وتيرة الخلفية هدف وليست ضماناً.',
 'p05':'<b>قيود عابرة للصفوف</b><br/>إسناد جارٍ واحد للطلب، ورحلة نشطة واحدة للكابتن، مع بقاء تاريخ الإسنادات. الإتمام: الطلب + نهاية الإسناد + الحدث + خصم المحفظة + Outbox في معاملة واحدة.<br/>وصلت للمتجر يحفظ pickup_arrived_at بمعاملة تتسابق بأمان مع إلغاء التاجر. لا إلغاء للكابتن؛ Admin عبر المراحل، وعكس عمولة عملية مكتملة ما زال يحتاج قراراً.',
 'p06':'<b>قبول العرض</b><br/>أهلية السيرفر + منع قبولين متزامنين + سحب العروض المتعارضة في إجراء متسق. OFF يمنع توزيعاً عاماً جديداً ويسحب العروض العامة المفتوحة حسب العقد، ولا يلغي رحلة مقبولة. التزام المجدول ليس عرضاً عاماً فورياً. لا تعِد زر رفض الكابتن المحذوف.',
 'p07':'<b>دفتر القيود مصدر تاريخ المال</b><br/>رصيد wallets ملخص يحافظ على اتساقه مع wallet_entries. لا UNIQUE غير مشروط على order_id إذا احتجنا أنواع حركة أخرى؛ فريد جزئي للأثر commission_debit لكل طلب. الشحن والخصم ومنع التكرار يحتاجون معاملات وقفل تزامن؛ لا CHECK(balance≤5000) عام يمحو/يرفض التاريخ.',
 'p08':'<b>حدود العلاقات</b><br/>aggregate_id وresource_id مراجع منطقية متعددة الأنواع، وليست FK مخترعة إلى جدول واحد. الحمولة محدودة ولا تحفظ Password/Token. تسليم Outbox مرة أو أكثر يحتاج مستهلكاً يمنع أثر التكرار؛ لا وعد Exactly Once للنقل الشبكي.',
}
for pid in ['p02','p03','p04','p05','p06','p07','p08']:
    p=Page(pid,dict(PAGES)[pid],width=2520,height=2450)
    title,sub=SUBTITLES[pid]
    p.heading(title,sub)
    names=GROUPS[pid]
    # Assign tall entities first to keep columns balanced, preserving a deterministic layout.
    ys=[280,280,280]
    for name in sorted(names,key=lambda n:-height(n)):
        j=min(range(3),key=lambda j:ys[j]); x=70+j*815
        h=p.entity(name,x,ys[j]); ys[j]+=h+85
    # Show FK targets from other domains; all are references, never duplicated physical tables.
    external=sorted({r['parent'] for r in RELS if r['child'] in names and r['parent'] not in names})
    for name in external:
        j=min(range(3),key=lambda j:ys[j]); x=70+j*815
        h=p.entity(name,x,ys[j],reference=True); ys[j]+=h+92
    bottom=max(ys)+20
    p.text(NOTES[pid],70,bottom,2370,200,17,'#334155',fill='#F8FAFC',stroke='#CBD5E1')
    p.height=bottom+280
    p.model.set('pageHeight',str(p.height))
    p.relations()

# Derived models are explicitly separated from persisted entity diagrams.
p=Page(*PAGES[9],width=2520,height=2300)
p.heading('نماذج القراءة — ليست جداول تخزين إضافية','قراءات الشاشة تجمع بيانات مصرحاً بها. الخط المتقطع اعتماد اشتقاق، لا FK ولا INSERT. التقييم الحالي للأدمن، والأرباح صافي بعد العمولة. رقم العميل الغائب يؤخذ من المتجر خارج النظام في V1.')
SOURCES={
 'readmodels.captain_rating_summary':'accounts.captains.admin_rating + rated_at. الأدمن يحدد التقييم الحالي من صفحة الكباتن؛ سجل تغييره في audit_events. لا متوسط آراء أو عدد تقييمات رحلات.',
 'readmodels.captain_delivery_statistics':'orders.orders + إسناد الكابتن الذي أتم التسليم. صافي منذ بدء العمل = أجرة التوصيل ناقص عمولتها المثبتة؛ لا شحن أو ثمن وجبة.',
 'readmodels.captain_completed_deliveries':'orders.orders + الإسناد النهائي للمسلّم + أحداث التسليم. حقول العميل وفق الاحتفاظ والتفويض.',
 'readmodels.merchant_account_status':'accounts.merchants.user_id + auth.users + user_roles. حساب واحد لكل فرع؛ تفعيل الحساب مستقل عن تفعيل الفرع.',
 'readmodels.merchant_order_history':'orders.orders + الإسناد الجاري/النهائي + أحداث عامة مصرح بها. فلترة MerchantId من التفويض، وترقيم السجل.',
 'readmodels.merchant_current_order_tracking':'merchants.user_id → orders → الإسناد الجاري → captain_latest_locations. GPS للاستلام فقط؛ يحجب بعده؛ الاسم الأول فقط، والهاتف مخفي.',
}
ys=[280,280,280]
for i,name in enumerate(GROUPS['p09']):
    j=min(range(3),key=lambda j:ys[j]); x=70+j*815
    h=p.entity(name,x,ys[j]); source=p.text(SOURCES[name],x,ys[j]+h+50,WIDTH,115,16,'#6D28D9',fill='#FAF5FF',stroke='#C4B5FD')
    p.source_edge(source,p.nodes[name]['id'],i)
    ys[j]+=h+220
p.height=max(ys)+100; p.model.set('pageHeight',str(p.height))

# Decisions, citations and invariants are editable cards on the diagram itself.
p=Page(*PAGES[10],width=2520,height=2350)
p.heading('قرارات R3 المعتمدة وما بقي مفتوحاً','لا تحوّل مسودة الجداول أو كود Demo إلى اعتماد عمل نهائي. البطاقات R قرارات معتمدة أو سياسة مفوضة، وO نقاط مفتوحة؛ التحصيل النقدي وCliQ خارج V1.')
for i,(code,title,body) in enumerate(DATA['decisions']):
    x=70+(i%2)*1220; y=280+(i//2)*220
    p.text(f'<b>{esc(code)} — {esc(title)}</b><br/><br/>{esc(body)}',x,y,1170,190,17,'#92400E',fill='#FFFBEB',stroke='#FCD34D')
y=280+math.ceil(len(DATA['decisions'])/2)*220+20
p.text('<b>قراءة العلاقات</b><br/>علاقة الجداول تمثل عدد الصفوف الممكنة، لا تسلسل الشاشات. FK غير NULL يعني أن الصف الابن يشير إلى أب واحد؛ PK/FK أو UQ/FK يقيدان عدد الأبناء إلى 0..1. علاقة 1:1 في المخطط لا تفرض أن كل أب أنشأ صفه الابن؛ يتم ذلك في عملية الإنشاء عند اللزوم. M:N للأدوار تحل بجدول user_roles. علاقة الحساب والفرع أصبحت 1:1 عبر UNIQUE(user_id)، ولا جدول ربط متعدد مستخدمين.',70,y,1170,170,17,'#334155',fill='#EFF6FF')
p.text('<b>حدود المسودة</b><br/>كل مال BIGINT بالفلس، وكل لحظة timestamptz، وكلمة المرور Hash. مفاتيح الحسابات والطلب UUID؛ بعض singleton IDs صغيرة. حذف الحساب لا يمسح Ledger أو تاريخ الطلبات. الرسم لا يفرض المعاملات والقيود المركبة والفهارس الجزئية وحده؛ تراجع هذه عند Migrations.',1290,y,1170,170,17,'#334155',fill='#F1F5F9')
y+=205
for i,(title,url) in enumerate(DATA['sources']):
    p.text(esc(title)+'<br/><font style="font-size:12px">'+esc(url)+'</font>',70+(i%2)*1220,y+(i//2)*80,1170,65,16,'#1D4ED8',fill='#F8FAFC',link=url)
p.height=y+math.ceil(len(DATA['sources'])/2)*80+90; p.model.set('pageHeight',str(p.height))

# Integrity checks: valid XML, editable fields, exactly all source FKs in MASTER, and no overlapping entity rectangles.
master=next(p for p in PAGE_OBJECTS if p.id=='p01')
assert len(master.nodes)==len(PHYSICAL)==32
for p in PAGE_OBJECTS:
    ids=[]
    for child in p.root:
        if 'id' in child.attrib: ids.append(child.attrib['id'])
        if child.tag=='object':
            cell=child.find('mxCell')
            if cell is not None and 'id' in cell.attrib: ids.append(cell.attrib['id'])
    assert len(ids)==len(set(ids)),p.id
    for a in p.boxes:
        for b in p.boxes:
            if a[0]>=b[0]: continue
            overlap=max(a[1],b[1])<min(a[1]+a[3],b[1]+b[3]) and max(a[2],b[2])<min(a[2]+a[4],b[2]+b[4])
            assert not overlap,(p.id,a,b)
    for cell in p.root.findall('mxCell'):
        if cell.get('edge')=='1':
            assert cell.get('source') in ids and cell.get('target') in ids,(p.id,cell.attrib)
out=HERE/'SHAHM_DATABASE_ERD_2026-12-02_R3.drawio'
ET.ElementTree(MX).write(out,encoding='utf-8',xml_declaration=True)
ET.parse(out)
report=dict(file=str(out),pages=len(PAGES),physical_tables=len(PHYSICAL),read_models=len(TABLES)-len(PHYSICAL),
     attributes=sum(len(t['columns']) for t in TABLES.values()),foreign_keys=len(RELS),master_fk_edges=master.edge_count,
     editable_master_field_cells=sum(len(n['cols']) for n in master.nodes.values()),
     pages_detail=[dict(id=p.id,name=p.name,entities=len(p.nodes),foreign_key_edges=p.edge_count,width=p.width,height=p.height) for p in PAGE_OBJECTS],
     entity_overlap_check='passed',edge_endpoint_check='passed',xml_parse='passed')
(HERE/'verification.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps({k:v for k,v in report.items() if k!='pages_detail'},ensure_ascii=False))

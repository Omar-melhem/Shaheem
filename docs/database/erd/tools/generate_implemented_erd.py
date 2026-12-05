"""Generate an editable draw.io ERD from the PostgreSQL catalog of a migrated SHAHM database.

Usage: PGHOST=… PGPORT=… PGUSER=… PGDATABASE=<migrated db> python3 -I generate_implemented_erd.py <out.drawio>
Reads only information_schema/pg_catalog. Update `order` and `grid` when a migration adds tables.
"""
import subprocess, sys, html
def q(sql):
    out = subprocess.run(["psql","-X","-AtF","\t","-c",sql],capture_output=True,text=True,check=True).stdout
    return [l.split("\t") for l in out.splitlines() if l]
schemas="('auth','accounts','finance','tracking','system')"
cols=q(f"""select c.table_schema||'.'||c.table_name, c.column_name,
  case when c.data_type='character varying' then 'varchar('||c.character_maximum_length||')' when c.data_type like 'timestamp%' then 'timestamptz' else c.data_type end,
  c.is_nullable from information_schema.columns c where c.table_schema in {schemas} and c.table_name<>'__ef_migrations_history' order by c.table_schema, c.table_name, c.ordinal_position""")
pk=set((r[0],r[1]) for r in q(f"""select conrelid::regclass::text, a.attname from pg_constraint k join pg_attribute a on a.attrelid=k.conrelid and a.attnum=any(k.conkey) where k.contype='p' and connamespace::regnamespace::text in {schemas}"""))
fks=q(f"""select k.conname, conrelid::regclass::text, a.attname, confrelid::regclass::text from pg_constraint k join pg_attribute a on a.attrelid=k.conrelid and a.attnum=k.conkey[1] where k.contype='f' and connamespace::regnamespace::text in {schemas} order by 1""")
fkcols=set((r[1],r[2]) for r in fks)
tables={}
for t,c,ty,n in cols: tables.setdefault(t,[]).append((c,ty,n))
order=["auth.users","auth.roles","auth.user_roles","auth.username_reservations","auth.user_sessions","auth.refresh_tokens",
       "auth.user_claims","auth.user_logins","auth.user_tokens","auth.role_claims",
       "accounts.user_profiles","accounts.captains","finance.wallets","tracking.captain_availability",
       "system.idempotency_records","system.audit_events"]
assert set(order)==set(tables), set(tables)^set(order)
colors={"auth":"#dae8fc","accounts":"#d5e8d4","finance":"#fff2cc","tracking":"#e1d5e7","system":"#f5f5f5"}
W,RH,HDR=300,22,28; cells=[]; ids={}
positions={}
grid=[["auth.users","auth.user_sessions","auth.refresh_tokens","system.audit_events"],
      ["auth.roles","auth.user_roles","auth.username_reservations","system.idempotency_records"],
      ["accounts.user_profiles","accounts.captains","finance.wallets","tracking.captain_availability"],
      ["auth.user_claims","auth.user_logins","auth.user_tokens","auth.role_claims"]]
y=40
for row in grid:
    h=max(HDR+RH*len(tables[t]) for t in row)
    for i,t in enumerate(row): positions[t]=(40+i*(W+120),y)
    y+=h+90
n=2
for t in order:
    tid=f"t{n}"; n+=1; ids[t]=tid; x,yy=positions[t]; schema=t.split(".")[0]
    cells.append(f'<mxCell id="{tid}" value="{html.escape(t)}" style="swimlane;fontStyle=1;childLayout=stackLayout;horizontal=1;startSize={HDR};horizontalStack=0;resizeParent=1;resizeLast=0;collapsible=1;marginBottom=0;fillColor={colors[schema]};strokeColor=#666666;rounded=0;" vertex="1" parent="1"><mxGeometry x="{x}" y="{yy}" width="{W}" height="{HDR+RH*len(tables[t])}" as="geometry"/></mxCell>')
    for j,(c,ty,nl) in enumerate(tables[t]):
        tag=("PK " if (t,c) in pk else "")+("FK " if (t,c) in fkcols else "")
        label=f"{tag}{c} : {ty}{'' if nl=='YES' else ' NOT NULL'}"
        style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacingLeft=6;overflow=hidden;rotatable=0;"+("fontStyle=1;" if (t,c) in pk else "")
        cells.append(f'<mxCell id="{tid}c{j}" value="{html.escape(label)}" style="{style}" vertex="1" parent="{tid}"><mxGeometry y="{HDR+RH*j}" width="{W}" height="{RH}" as="geometry"/></mxCell>')
for k,(name,src,col,dst) in enumerate(fks):
    cells.append(f'<mxCell id="e{k}" value="{html.escape(name)}" style="edgeStyle=orthogonalEdgeStyle;rounded=0;html=1;endArrow=ERmandOne;startArrow=ERmany;fontSize=9;labelBackgroundColor=#ffffff;" edge="1" parent="1" source="{ids[src]}" target="{ids[dst]}"><mxGeometry relative="1" as="geometry"/></mxCell>')
xml=f'''<mxfile host="generated" version="24.0.0"><diagram id="r1" name="R1 implemented (AuthIdentityR1)"><mxGraphModel dx="1600" dy="1000" grid="1" gridSize="10" guides="1" tooltips="1" connect="1" arrows="1" fold="1" page="0" pageScale="1" math="0" shadow="0"><root><mxCell id="0"/><mxCell id="1" parent="0"/>{''.join(cells)}</root></mxGraphModel></diagram></mxfile>
'''
open(sys.argv[1],"w").write(xml)
print(len(tables),"tables",sum(len(v) for v in tables.values()),"columns",len(fks),"fks")

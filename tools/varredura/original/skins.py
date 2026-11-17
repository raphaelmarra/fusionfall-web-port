import sys,re,json
f=sys.argv[1]
objs=[];cur=None
for line in open(f,encoding='utf-8',errors='replace'):
    if line.startswith('--- !u!'):
        m=re.match(r'--- !u!(\d+) &(-?\d+)',line); cur={'cls':m.group(1),'id':m.group(2),'lines':[]}; objs.append(cur); continue
    if cur is not None and cur['cls'] in('114','128'): cur['lines'].append(line.rstrip('\n'))
res={}
fonts={}
for o in objs:
    if o['cls']=='128':
        name=next((l.split(':',1)[1].strip() for l in o['lines'] if l.startswith('  m_Name:')),'?')
        fonts[o['id']]={'name':name,'chars':sum(1 for l in o['lines'] if re.match(r'\s+- serializedVersion|\s+- index:',l)),'hasData':any('m_FontData:' in l and l.strip()!='m_FontData: []' for l in o['lines'])}
        fonts[o['id']]['fontdata']=[l.strip()[:40] for l in o['lines'] if 'm_FontData' in l]
        continue
    L=o['lines']
    if not any('UnityEngine.GUISkin' in l for l in L): continue
    name=next(l.split(':',1)[1].strip() for l in L if l.startswith('  m_Name:'))
    builtin=[];custom=[];incustom=False
    for l in L:
        if re.match(r'^  m_CustomStyles:',l): incustom=True; 
        elif re.match(r'^  m_\w+:',l) : incustom=False
        if incustom:
            m=re.match(r'^  - m_Name: ?(.*)$',l)
            if m: custom.append(m.group(1))
        else:
            m=re.match(r'^    m_Name: ?(.*)$',l)
            if m: builtin.append(m.group(1))
    font=next((l.split('fileID:')[1].split(',')[0].strip(' }') for l in L if l.startswith('  m_Font:')),None)
    res[name]={'builtin':len(builtin),'custom':custom,'font':font}
json.dump({'skins':res,'fonts':fonts},open(sys.argv[2],'w'),indent=1)
for k,v in sorted(res.items()):
    named=[c for c in v['custom'] if c]
    print(f"{k}\tbuiltin={v['builtin']}\tcustom={len(v['custom'])}\tnamed={len(named)}\tfont={fonts.get(v['font'],{}).get('name')}\t{named[:8]}")
print('fonts:',len(fonts))
for k,v in fonts.items(): print(v)

import sys,struct,json,re
exec(open(sys.argv[3]).read().split('out={}')[0])  # reuse reader (rd, tipos, objs, sf, dataoff, end)
byid={pid:(ini,tam,tid,cid) for pid,ini,tam,tid,cid in objs}
def name_of(pid):
    if pid not in byid: return None
    ini,tam,tid,cid=byid[pid]; b=sf[dataoff+ini:]
    n=struct.unpack(end+'i',b[:4])[0]; return b[4:4+n].decode('latin1'),cid
fonts=set();texs=set();nstyles=0
for pid,ini,tam,tid,cid in objs:
    if cid!=114: continue
    node=tipos.get(tid)
    if node is None or 'm_box' not in [c['nome'] for c in node['filhos']]: continue
    v,_=rd(node,sf[dataoff+ini:dataoff+ini+tam],0)
    for st in v.get('customStyles',[]):
        nstyles+=1
        f=st.get('m_Font',{}); 
        if isinstance(f,dict) and f.get('m_PathID'): fonts.add((f['m_FileID'],f['m_PathID']))
        for k,s in st.items():
            if isinstance(s,dict) and 'm_Background' in s:
                bg=s['m_Background']
                if bg.get('m_PathID'): texs.add((bg['m_FileID'],bg['m_PathID']))
print('custom styles',nstyles,'fontes distintas',len(fonts),'texturas de fundo distintas',len(texs))
print('fontes:',sorted(set(str(name_of(p)[0]) if f==0 and name_of(p) else f'ext{f}:{p}' for f,p in fonts)))
tn=[name_of(p)[0] if f==0 and name_of(p) else f'ext{f}' for f,p in texs]
conv=set(x.split('#')[0] for x in re.findall(r'^  m_Name: (.*)$',open(sys.argv[4],encoding='utf-8',errors='replace').read(),re.M))
miss=[t for t in tn if t not in conv]
print('texturas de estilo customizado presentes no convertido:',len(tn)-len(miss),'ausentes:',len(miss),miss[:12])
print('Texture2D no original:',sum(1 for o in objs if o[4]==28))

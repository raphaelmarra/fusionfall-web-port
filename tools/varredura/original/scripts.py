import sys,collections
sys.path.insert(0,sys.argv[1]); import le25
c=collections.Counter(); tiles=collections.defaultdict(set); falha=collections.Counter()
nomecache={}
for b,f in le25.todos():
    if not b.startswith('Map_'): continue
    for pid,(ini,tam,tid,cid) in f['objs'].items():
        if cid!=114: continue
        t=f['tipos'].get(tid) or f['tipos'].get(114)
        # lê só m_GameObject, m_Enabled, m_Script
        import struct
        d=f['data']; e='>' if f['be'] else '<'
        go=struct.unpack(e+'ii',d[ini:ini+8]); p=ini+8+4  # bool+align
        fid,spid=struct.unpack(e+'ii',d[p:p+8])
        st,alvo,sp=le25.resolve(f,{'m_FileID':fid,'m_PathID':spid})
        if st!='ok': falha[st]+=1; continue
        k=(alvo['nome'],sp)
        if k not in nomecache:
            try: nomecache[k]=le25.le(alvo,sp).get('m_ClassName','?')
            except Exception as x: nomecache[k]='erro'
        c[nomecache[k]]+=1; tiles[nomecache[k]].add(b)
print('falhas',falha)
for k,v in c.most_common(): print(v,len(tiles[k]),k)

import os,sys,struct
R='/Users/rm/Projects/fusionfall'
sys.path.insert(0,R+'/scripts'); import unity25
P=R+'/game-assets/beta-20100104'
class N:
    __slots__=('t','n','size','meta','c')
def node(b,p,be):
    def cs(p):
        e=b.index(b'\0',p); return b[p:e].decode('latin1'),e+1
    f='>' if be else '<'
    x=N(); x.t,p=cs(p); x.n,p=cs(p)
    x.size,_,_,_,x.meta=struct.unpack(f+'5i',b[p:p+20]); p+=20
    nc=struct.unpack(f+'i',b[p:p+4])[0]; p+=4
    x.c=[]
    for _ in range(nc):
        ch,p=node(b,p,be); x.c.append(ch)
    return x,p
def parse(sf):
    meta,total,ver,doff=struct.unpack('>4I',sf[:16])
    p=total-meta; be=sf[p]!=0; p+=1; f='>' if be else '<'
    nt=struct.unpack(f+'i',sf[p:p+4])[0]; p+=4
    tipos={}
    for _ in range(nt):
        cid=struct.unpack(f+'i',sf[p:p+4])[0]; p+=4
        t,p=node(sf,p,be); tipos.setdefault(cid,t)
    no=struct.unpack(f+'i',sf[p:p+4])[0]; p+=4
    objs={}
    for _ in range(no):
        pid,ini,tam,tid=struct.unpack(f+'iIIi',sf[p:p+16]); p+=16
        cid=struct.unpack(f+'H',sf[p:p+2])[0]; p+=4
        objs[pid]=(ini+doff,tam,tid,cid)
    ne=struct.unpack(f+'i',sf[p:p+4])[0]; p+=4
    ext=[]
    for _ in range(ne):
        e=sf.index(b'\0',p); p=e+1+20; e=sf.index(b'\0',p); ext.append(sf[p:e].decode('latin1')); p=e+1
    return {'data':sf,'be':be,'tipos':tipos,'objs':objs,'ext':ext}
FMT={'SInt8':'b','UInt8':'B','char':'B','bool':'?','short':'h','SInt16':'h','unsigned short':'H','UInt16':'H','int':'i','SInt32':'i','unsigned int':'I','UInt32':'I','long long':'q','SInt64':'q','unsigned long long':'Q','UInt64':'Q','float':'f','double':'d'}
def rd(d,pos,n,be):
    f='>' if be else '<'
    if n.t in FMT:
        k=FMT[n.t]; s=struct.calcsize(k); v=struct.unpack(f+k,d[pos:pos+s])[0]; pos+=s
    elif n.t=='string':
        l=struct.unpack(f+'i',d[pos:pos+4])[0]; pos+=4; v=d[pos:pos+l].decode('utf8','replace'); pos+=l; pos=(pos+3)&~3
    elif n.t=='TypelessData':
        l=struct.unpack(f+'i',d[pos:pos+4])[0]; pos+=4; v=('bytes',l); pos+=l
    elif n.c and n.c[0].t=='Array':
        a=n.c[0]; l=struct.unpack(f+'i',d[pos:pos+4])[0]; pos+=4; sub=a.c[1]
        if sub.t in ('UInt8','char','SInt8'): v=('bytes',l); pos+=l
        else:
            v=[]
            for _ in range(l):
                x,pos=rd(d,pos,sub,be); v.append(x)
        if a.meta&0x4000: pos=(pos+3)&~3
    else:
        v={}
        for c in n.c:
            v[c.n],pos=rd(d,pos,c,be)
    if n.meta&0x4000: pos=(pos+3)&~3
    return v,pos
def le(f,pid):
    ini,tam,tid,cid=f['objs'][pid]
    t=f['tipos'].get(tid) or f['tipos'].get(cid)
    if t is None:
        t=DOADOR.get(cid)
        if t is None: return None
        f['doado']=True
    else: DOADOR.setdefault(cid,t)
    return rd(f['data'],ini,t,f['be'])[0]
indice={}
for l in open(R+'/derived/beta-20100104/indice-bundles.tsv'):
    p=l.rstrip('\n').split('\t')
    if len(p)==2: indice[p[0].lower()]=p[1]
_cache={}
DOADOR={}
def arquivo(interno):
    interno=interno.lower()
    if interno in _cache: return _cache[interno]
    b=indice.get(interno)
    if not b: _cache[interno]=None; return None
    for n,sf in unity25.ler_unityweb(open(os.path.join(P,b),'rb').read()):
        if n.endswith('.dll'): continue
        try: x=parse(sf); x['nome']=n.lower(); x['bundle']=b
        except Exception: x=None
        _cache[n.lower()]=x
    return _cache.get(interno)
def resolve(dono,pp):
    fid,pid=pp['m_FileID'],pp['m_PathID']
    if pid==0: return 'nulo',None,None
    if fid==0: alvo=dono
    else:
        if fid-1>=len(dono['ext']): return 'ext_indice',None,None
        nm=os.path.basename(dono['ext'][fid-1]); alvo=arquivo(nm)
        if alvo is None: return 'arquivo_ausente:'+nm,None,None
    if pid not in alvo['objs']: return 'objeto_ausente',None,None
    return 'ok',alvo,pid
def todos():
    for f in sorted(os.listdir(P)):
        try: internos=unity25.ler_unityweb(open(os.path.join(P,f),'rb').read())
        except Exception: continue
        for n,_ in internos:
            if n.endswith('.dll'): continue
            x=arquivo(n)
            if x: yield f,x

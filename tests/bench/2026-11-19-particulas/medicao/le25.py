"""Leitor mínimo de valores do arquivo serializado v6 (só leitura)."""
import struct, sys
sys.path.insert(0,'/Users/rm/Projects/fusionfall/scripts')
import unity25
class SF:
    def __init__(s, d):
        s.d=d; p=0
        meta,total,ver,doff=struct.unpack('>IIII',d[:16]); s.doff=doff
        p=total-meta; s.be=d[p]!=0; p+=1; s.e='>' if s.be else '<'
        s.p=p; nt=s.i32(); s.tipos={}
        for _ in range(nt):
            cid=s.i32(); n=s.no()
            s.tipos.setdefault(cid,n)
        no=s.i32(); s.obj=[]
        for _ in range(no):
            pid=s.i32(); off=s.u32()+doff; tam=s.u32(); tid=s.i32(); cid=struct.unpack(s.e+'H',d[s.p:s.p+2])[0]; s.p+=4
            s.obj.append((pid,off,tam,tid,cid))
        ne=s.i32(); s.ext=[]
        for _ in range(ne):
            s.cstr(); s.p+=20; s.ext.append(s.cstr())
    def u32(s): v=struct.unpack(s.e+'I',s.d[s.p:s.p+4])[0]; s.p+=4; return v
    def i32(s): v=struct.unpack(s.e+'i',s.d[s.p:s.p+4])[0]; s.p+=4; return v
    def cstr(s):
        f=s.d.index(b'\0',s.p); v=s.d[s.p:f].decode('latin1'); s.p=f+1; return v
    def no(s):
        t=s.cstr(); n=s.cstr(); sz,idx,fl,ver,meta=[s.i32() for _ in range(5)]
        k=s.i32(); return {'tipo':t,'nome':n,'meta':meta,'filhos':[s.no() for _ in range(k)]}
    def tipo(s,o):
        return s.tipos.get(o[3]) or s.tipos.get(o[4])
    def le(s,o):
        s.q=o[1]; return s.val(s.tipo(o))
    def val(s,n):
        t=n['tipo']; d=s.d; e=s.e
        fm={'SInt8':'b','UInt8':'B','char':'B','bool':'?','short':'h','SInt16':'h','unsigned short':'H','UInt16':'H','int':'i','SInt32':'i','unsigned int':'I','UInt32':'I','long long':'q','SInt64':'q','unsigned long long':'Q','UInt64':'Q','float':'f','double':'d'}
        if t in fm:
            k=struct.calcsize(fm[t]); v=struct.unpack(e+fm[t],d[s.q:s.q+k])[0]; s.q+=k
        elif t=='string':
            L=struct.unpack(e+'i',d[s.q:s.q+4])[0]; s.q+=4; v=d[s.q:s.q+L].decode('utf8','replace'); s.q+=L; s.q=(s.q+3)&~3
        elif n['filhos'] and n['filhos'][0]['tipo']=='Array':
            a=n['filhos'][0]; L=struct.unpack(e+'i',d[s.q:s.q+4])[0]; s.q+=4; sub=a['filhos'][1]
            if sub['tipo'] in('UInt8','char','SInt8'): v=d[s.q:s.q+L]; s.q+=L
            else: v=[s.val(sub) for _ in range(L)]
            if a['meta']&0x4000: s.q=(s.q+3)&~3
        else:
            v={c['nome']:s.val(c) for c in n['filhos']}
        if n['meta']&0x4000: s.q=(s.q+3)&~3
        return v
def abre(caminho):
    d=open(caminho,'rb').read()
    if d.startswith(b'UnityWeb'):
        return [(nm,SF(b)) for nm,b in unity25.ler_unityweb(d)]
    return [('x',SF(d))]

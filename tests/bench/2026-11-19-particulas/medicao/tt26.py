import sys; sys.path.insert(0,'/Users/rm/Projects/fusionfall/scripts')
import unity25
d=open('/Users/rm/Projects/fusionfall/game-assets/beta-20100104/Effects.resourceFile','rb').read()
if d.startswith(b"UnityWeb"):
    itens=unity25.ler_unityweb(d)
else: itens=[('x',d)]
def pr(n,ind=0):
    print('  '*ind+f"{n['tipo']} {n['nome']} ({n['tamanho']}, meta {n['meta']:x})")
    for f in n['filhos']: pr(f,ind+1)
for nome,b in itens:
    try: v,t,o=unity25.ler_serializado(b)
    except Exception as e: print(nome,e); continue
    print(nome, len(o))
    for c in (26,12,15):
        if c in t: pr(t[c])

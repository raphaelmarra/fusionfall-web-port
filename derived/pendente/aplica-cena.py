"""Volta 1 do laço: instala a auditoria da árvore dos tiles (fase "cena", portão P1b) no comando único.
Rodar com o Unity fechado, da raiz: python3 -I derived/pendente/aplica-cena.py"""
import shutil
import sys

M = "client/Assets/Editor/Migracao/Migracao.cs"
s = open(M, encoding="utf-8").read()
a = '''    static readonly string[] Ordem = { "tiles", "bundles", "auditoria", "hash", "amostra", "build" };'''
b = '''    static readonly string[] Ordem = { "tiles", "bundles", "auditoria", "hash", "cena", "amostra", "build" };'''
c = '''            case "amostra":'''
d = '''            case "cena":
                {
                    int dv = AuditoriaCena.Audita(pasta);
                    return dv == 0 ? "ok" : $"FALHOU (P1b, cena): {dv} registros diferentes do original (cena-resumo.txt)";
                }
            case "amostra":'''
if s.count(a) != 1 or s.count(c) != 1:
    sys.exit("Migracao.cs mudou; não apliquei")
s = s.replace(a, b).replace(c, d)
open(M, "w", encoding="utf-8").write(s)
shutil.copy("derived/pendente/AuditoriaCena.cs", "client/Assets/Editor/Migracao/AuditoriaCena.cs")
p = "scripts/migrar.sh"
t = open(p, encoding="utf-8").read().replace("tiles,bundles,auditoria,hash,amostra,build", "tiles,bundles,auditoria,hash,cena,amostra,build")
open(p, "w", encoding="utf-8").write(t)
print("fase cena instalada")

"""Baixa os arquivos originais de uma versão do FusionFall do CDN do OpenFusion
e confere o SHA-256 de cada um contra o manifesto oficial do launcher.
Uso: python3 scripts/baixar-assets.py [versao]   (padrão: beta-20100104)"""
import json, hashlib, os, sys, urllib.request
from concurrent.futures import ThreadPoolExecutor
raiz = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ver = sys.argv[1] if len(sys.argv) > 1 else "beta-20100104"
m = json.load(open(f"{raiz}/vendor/OpenFusionLauncher/resources/defaults/versions/{ver}.json"))
dest = f"{raiz}/game-assets/{ver}"; os.makedirs(dest, exist_ok=True)
alvos = {"main.unity3d": (m["main_file_url"], m["main_file_info"]["hash"])}
for k, v in m["bundles"].items(): alvos[k] = (f'{m["asset_url"]}/{k}', v["compressed_info"]["hash"])
def baixa(item):
    nome, (url, h) = item; p = f"{dest}/{nome}"
    for _ in range(3):
        if not (os.path.exists(p) and hashlib.sha256(open(p,"rb").read()).hexdigest() == h):
            urllib.request.urlretrieve(url, p + ".part"); os.replace(p + ".part", p)
        if hashlib.sha256(open(p,"rb").read()).hexdigest() == h: return nome, True
    return nome, False
with ThreadPoolExecutor(8) as ex: res = list(ex.map(baixa, alvos.items()))
ruins = [n for n, ok in res if not ok]
print(f"{ver}: {len(res)-len(ruins)}/{len(res)} com hash oficial; falhas: {ruins}")
sys.exit(1 if ruins else 0)

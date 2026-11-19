#!/bin/bash
# Testa o patch derived/pendente/portoes/aplica.py numa cópia do migrar.sh, com Unity e Python trocados por stubs.
S="$(dirname "$0")/teste-portao-$(date +%H%M%S)"
P=/Users/rm/Projects/fusionfall
mkdir -p "$S/raiz/scripts/migracao" "$S/raiz/.venv/bin"
cp "$P/scripts/migrar.sh" "$S/raiz/scripts/"; cp "$P/scripts/migracao/zona-livre.env" "$S/raiz/scripts/migracao/"
cd "$S/raiz" || exit 9
echo "=== aplica (verifica, aplica, reaplica)"
python3 -I "$P/derived/pendente/portoes/aplica.py" --verifica
python3 -I "$P/derived/pendente/portoes/aplica.py"
python3 -I "$P/derived/pendente/portoes/aplica.py"
bash -n scripts/migrar.sh && echo "bash -n ok"
cp scripts/migrar.sh "$S/migrar-aplicado.sh"

cat > "$S/unity-stub.sh" <<'EOF'
#!/bin/bash
echo "UNITY FF_FASES=$FF_FASES $*" | sed 's/-batchmode.*-logFile/log/; s/ -quit//' >> "$STUB_LOG"
p="$PWD/$FF_RODADA"
printf 'fase\tsegundos\tresultado\n' > "$p/fases.tsv"; c=0
for f in ${FF_FASES//,/ }; do
  if [ "$f" = "${STUB_ERRO:-}" ]; then printf '%s\t1\tERRO: stub\n' $f >> "$p/fases.tsv"; exit 2; fi
  if [ "$f" = "${STUB_FALHA:-}" ]; then printf '%s\t1\tFALHOU: stub\n' $f >> "$p/fases.tsv"; c=1; continue; fi
  if [ "$f" = build ] && [ $c = 1 ]; then printf 'build\t0\tpulada: portão P1 falhou\n' >> "$p/fases.tsv"; continue; fi
  printf '%s\t1\tok\n' $f >> "$p/fases.tsv"
done; exit $c
EOF
cat > "$S/raiz/.venv/bin/python" <<'EOF'
#!/bin/bash
echo "PYTHON $*" | sed "s#$PWD/##g" >> "$STUB_LOG"; out="${@: -1}"
echo "tiles no perfil 38; conferidos 38; passam 35; divergem ${STUB_DIV:-0}; erros de leitura 0" > "$out/terreno-resumo.txt"
exit ${STUB_TERRENO:-0}
EOF
chmod +x "$S/unity-stub.sh" "$S/raiz/.venv/bin/python"
# Só na cópia: Unity = stub; sem pgrep (há um Unity real aberto); sem caffeinate.
python3 -I - "$S" <<'EOF'
import sys,re
S=sys.argv[1]; p='scripts/migrar.sh'; s=open(p).read()
s=re.sub(r'^UNITY=.*$', f'UNITY="{S}/unity-stub.sh"', s, flags=re.M)
s=s.replace('if pgrep -f "Unity.app/Contents/MacOS/Unity" >/dev/null; then','if false; then').replace('caffeinate -i ','')
open(p,'w').write(s)
EOF
bash -n scripts/migrar.sh && echo "stub ok"
caso() {
  local nome="$1" fases="$2"; shift 2
  echo; echo "=== $nome"; : > "$S/stub.log"
  env STUB_LOG="$S/stub.log" "$@" bash scripts/migrar.sh zona-livre $fases > "$S/out.txt" 2>&1; local c=$?
  cat "$S/stub.log"; sed -n '/--- fases/,$p' "$S/out.txt"
}
caso "padrão, tudo passa" ""
caso "terreno falha: build pulado" "" STUB_TERRENO=1 STUB_DIV=3
caso "terreno com erro: para" "" STUB_TERRENO=2
caso "bundles falha (1): terreno roda, build pulado" "" STUB_FALHA=bundles
caso "bundles erro (2): para" "" STUB_ERRO=bundles
caso "só terreno" terreno
caso "sem terreno" auditoria,build
caso "fase desconhecida" tiles,xyz

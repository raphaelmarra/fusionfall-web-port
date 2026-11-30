#!/bin/bash
# Comando único da migração (pacote U01 de docs/CONTRATO.md).
# Uso: scripts/migrar.sh [perfil] [fases]
#   perfil: arquivo scripts/migracao/<perfil>.env com FF_BUNDLES e FF_TILES (padrão: zona-livre)
#   fases:  lista separada por vírgula entre tiles,bundles,shaders,terreno,auditoria,hash,cena,amostra,build (padrão: todas)
#   shaders: refaz só os bundles mudados (em geral o "shaders") na pasta de saída, sem converter; depois use build.
#   terreno: tools/terreno/confere.py fora do Unity (portão P1c); o Unity roda antes e depois dela.
#   FF_DEV=0 gera build de produção (padrão 1, desenvolvimento).
# Saída: 0 passou; 1 portão falhou; 2 erro de execução; 3 outro Unity aberto.
set -u
RAIZ="$(cd "$(dirname "$0")/.." && pwd)"
UNITY="/Applications/Unity/Hub/Editor/6000.3.28f1/Unity.app/Contents/MacOS/Unity"
PERFIL="${1:-zona-livre}"
FASES="${2:-tiles,bundles,terreno,auditoria,hash,cena,amostra,build}"

# Regra 1 do contrato: um Unity por vez.
if pgrep -f "Unity.app/Contents/MacOS/Unity" >/dev/null; then
  echo "outro Unity está aberto; a rodada não começa (CONTRATO, regra 1)" >&2
  exit 3
fi
ARQ="$RAIZ/scripts/migracao/$PERFIL.env"
[ -f "$ARQ" ] || { echo "perfil inexistente: $ARQ" >&2; exit 2; }
set -a; . "$ARQ"; set +a

CARIMBO="$(date +%Y-%m-%d)-rodada-$(date +%H%M%S)"
export FF_RODADA="tests/bench/$CARIMBO"
export FF_FASES="$FASES"
export FF_DEV="${FF_DEV:-1}"
mkdir -p "$RAIZ/$FF_RODADA" "$RAIZ/derived/logs"
LOG="$RAIZ/derived/logs/$CARIMBO.log"
echo "rodada $FF_RODADA; perfil $PERFIL; fases $FASES; log $LOG"

# caffeinate: o Mac não entra em repouso durante a rodada (uma rodada de 45 min durou 11 h com repouso)
# Fase terreno (portão P1c): roda fora do Unity, entre bundles e auditoria. O Migracao.cs regrava o
# fases.tsv a cada chamada; as linhas das chamadas são juntadas aqui com um só cabeçalho.
TODAS=",tiles,bundles,shaders,terreno,auditoria,hash,cena,amostra,build,"
TSV="$RAIZ/$FF_RODADA/fases.tsv"
LINHAS=""; CODIGO=0; BLOQUEIO=""; T=$'\t'
so() { local r="" f; for f in ${FASES//,/ }; do case ",$1," in *",$f,"*) r="$r,$f";; esac; done; echo "${r#,}"; }
junta() { [ -f "$TSV" ] && LINHAS="$LINHAS$(tail -n +2 "$TSV")"$'\n'; }
grava() { printf 'fase\tsegundos\tresultado\n%s' "$LINHAS" > "$TSV"; }
pior() { [ "$1" -gt "$CODIGO" ] && CODIGO=$1; }
unity() {
  rm -f "$TSV"
WORKERS=$(( $(sysctl -n hw.ncpu) / 2 ))
  FF_FASES="$1" caffeinate -i "$UNITY" -batchmode -job-worker-count "$WORKERS" -projectPath "$RAIZ/client" -executeMethod Migracao.Rodada -logFile "$2" -quit
  local c=$?; junta; pior $c; return $c
}
for f in ${FASES//,/ }; do
  case "$TODAS" in *",$f,"*) ;; *) LINHAS="-${T}0${T}ERRO: fase desconhecida: $f"$'\n'; grava; echo "--- fases"; cat "$TSV"; echo "--- código de saída: 2"; exit 2;; esac
done
ANTES="$(so tiles,bundles,shaders)"; DEPOIS="$(so auditoria,hash,cena,amostra,build)"
[ -n "$ANTES" ] && { unity "$ANTES" "$LOG"; [ $? -eq 1 ] && BLOQUEIO="portão P1 falhou"; }
if [ $CODIGO -lt 2 ] && [ -n "$(so terreno)" ]; then
  T0=$(date +%s); SAIDA="${FF_SAIDA:-derived/webgl-trabalho}"; case "$SAIDA" in /*) ;; *) SAIDA="$RAIZ/$SAIDA";; esac
  env -u FF_CONFERE_TILES "$RAIZ/.venv/bin/python" -I "$RAIZ/tools/terreno/confere.py" "$PERFIL" "$SAIDA/bundles" "$RAIZ/$FF_RODADA" > "$RAIZ/$FF_RODADA/terreno.txt" 2>&1
  CT=$?
  case $CT in
    0) R="ok";;
    1) R="FALHOU (P1c, terreno): $(sed -n 's/.*divergem \([0-9]*\);.*/\1/p' "$RAIZ/$FF_RODADA/terreno-resumo.txt") tiles com terreno diferente do original (terreno-resumo.txt)"; BLOQUEIO="portão terreno falhou";;
    *) R="ERRO: confere.py saiu com $CT (terreno.txt)"; CT=2;;
  esac
  pior $CT
  LINHAS="${LINHAS}terreno${T}$(( $(date +%s) - T0 ))${T}$R"$'\n'; grava
fi
if [ $CODIGO -lt 2 ] && [ -n "$DEPOIS" ]; then
  if [ -n "$BLOQUEIO" ] && [ "$(so build)" = "build" ]; then
    DEPOIS="$(so auditoria,hash,cena,amostra)"; PULA="build${T}0${T}pulada: $BLOQUEIO"$'\n'
  fi
  [ -n "$DEPOIS" ] && unity "$DEPOIS" "${LOG%.log}-depois.log"
  LINHAS="$LINHAS${PULA:-}"
fi
grava

echo "--- fases"; cat "$TSV" 2>/dev/null || echo "(sem fases.tsv: veja $LOG)"
[ -f "$RAIZ/$FF_RODADA/terreno-resumo.txt" ] && { echo "--- terreno"; sed -n '1,6p' "$RAIZ/$FF_RODADA/terreno-resumo.txt"; }
[ -f "$RAIZ/$FF_RODADA/auditoria-resumo.txt" ] && { echo "--- auditoria"; sed -n '1,20p' "$RAIZ/$FF_RODADA/auditoria-resumo.txt"; }
echo "--- código de saída: $CODIGO"
exit $CODIGO

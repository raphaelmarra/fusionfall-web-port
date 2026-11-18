#!/bin/bash
# Comando único da migração (pacote U01 de docs/CONTRATO.md).
# Uso: scripts/migrar.sh [perfil] [fases]
#   perfil: arquivo scripts/migracao/<perfil>.env com FF_BUNDLES e FF_TILES (padrão: zona-livre)
#   fases:  lista separada por vírgula entre tiles,bundles,auditoria,hash,cena,amostra,build (padrão: todas)
#   FF_DEV=0 gera build de produção (padrão 1, desenvolvimento).
# Saída: 0 passou; 1 portão falhou; 2 erro de execução; 3 outro Unity aberto.
set -u
RAIZ="$(cd "$(dirname "$0")/.." && pwd)"
UNITY="/Applications/Unity/Hub/Editor/6000.3.28f1/Unity.app/Contents/MacOS/Unity"
PERFIL="${1:-zona-livre}"
FASES="${2:-tiles,bundles,auditoria,hash,cena,amostra,build}"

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
caffeinate -i "$UNITY" -batchmode -projectPath "$RAIZ/client" -executeMethod Migracao.Rodada -logFile "$LOG" -quit
CODIGO=$?

echo "--- fases"; cat "$RAIZ/$FF_RODADA/fases.tsv" 2>/dev/null || echo "(sem fases.tsv: veja $LOG)"
[ -f "$RAIZ/$FF_RODADA/auditoria-resumo.txt" ] && { echo "--- auditoria"; sed -n '1,20p' "$RAIZ/$FF_RODADA/auditoria-resumo.txt"; }
echo "--- código de saída: $CODIGO"
exit $CODIGO

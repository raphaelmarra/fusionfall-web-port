#!/bin/bash
# Publica o build que o RM joga (regra 3 do contrato): a partir do build de trabalho que passou nos portões,
# clona os bundles (APFS, instantâneo) para derived/webgl-rm e gera o build sem console de desenvolvimento.
# O build lê o manifesto dos bundles na própria pasta; sem ele o Unity remove classes que só os bundles usam.
# Uso: scripts/publica-rm.sh [perfil, padrão zona-livre]   (serve em 23311: python3 -I tools/infra/infra.py subir --so paginas --pagina derived/webgl-rm:23311)
set -eu
RAIZ="$(cd "$(dirname "$0")/.." && pwd)"
TRAB="$RAIZ/derived/webgl-trabalho"
RM="$RAIZ/derived/webgl-rm"
[ -f "$TRAB/bundles/bundles.manifest" ] || { echo "build de trabalho sem bundles: rode scripts/migrar.sh antes" >&2; exit 2; }
mkdir -p "$RM"
if [ -e "$RM/bundles" ]; then mv "$RM/bundles" "$RM/bundles.velho.$$"; fi
cp -cR "$TRAB/bundles" "$RM/bundles"
[ -e "$RM/bundles.velho.$$" ] && mv "$RM/bundles.velho.$$" "$RAIZ/derived/lixo-bundles-$(date +%H%M%S)" || true
FF_DEV=0 FF_SAIDA=derived/webgl-rm "$RAIZ/scripts/migrar.sh" "${1:-zona-livre}" build

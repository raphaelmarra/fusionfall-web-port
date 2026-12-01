#!/bin/bash
# Executa a sequência aprovada (sequencia.md) de forma encadeada.
# Fase 0 (leitura paralela) é feita antes, por subagentes.
# Este script cobre Fases 1-5.
set -eu
RAIZ="$(cd "$(dirname "$0")/.." && pwd)"
cd "$RAIZ"

echo "=== FASE 1: aplicar patches pendentes ==="
for p in derived/pendente/grupo1/aplica.py derived/pendente/qualidade/aplica.py derived/pendente/nevoa/aplica.py derived/pendente/particulas/aplica.py derived/pendente/shaders/aplica.py derived/pendente/clipes/aplica.py derived/pendente/rotacao-e-fatfactor/aplica.py derived/pendente/camada-azul/aplica.py derived/pendente/holograma-e-padrao/aplica.py derived/pendente/portoes/aplica.py derived/pendente/riscos/aplica.py; do
  if [ -f "$p" ]; then python3 -I "$p" | tail -1; fi
done
echo "patches aplicados"

echo "=== FASE 2: rodada completa (Unity, serial) ==="
./scripts/migrar.sh completo tiles,bundles,shaders,terreno,auditoria,hash,cena,amostra,build

echo "=== FASE 3: publicação ==="
./scripts/publica-rm.sh completo

echo "=== FASE 4: status ==="
cat tests/bench/$(ls -t tests/bench | grep rodada | head -1)/fases.tsv

echo "=== FASE 5: PR (manual) ==="
echo "Rode: git add -A && git commit -m 'feat: rodada completa' && gh pr create --fill"
echo "SEQUENCIA CONCLUIDA"

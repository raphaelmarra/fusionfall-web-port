#!/bin/bash
# Aplica os 3 patches nas 6 ordens, cada um numa cópia nova; depois roda os 3 de novo (idempotência).
S=$1; B=$S/copia-base; OUT=$S/ordem; mkdir -p $OUT
perm=("clipes rotacao-e-fatfactor particulas" "clipes particulas rotacao-e-fatfactor" "rotacao-e-fatfactor clipes particulas" "rotacao-e-fatfactor particulas clipes" "particulas clipes rotacao-e-fatfactor" "particulas rotacao-e-fatfactor clipes")
roda() { # $1 copia, $2 patch
  if [ "$2" = particulas ]; then (cd $1 && python3 -I derived/pendente/particulas/aplica.py); else python3 -I $1/derived/pendente/$2/aplica.py $1; fi
}
i=0
for p in "${perm[@]}"; do
  i=$((i+1)); C=$OUT/c$i; cp -R $B $C
  echo "== ordem $i: $p" 
  for x in $p; do roda $C $x > $OUT/c$i-1-$x.log 2>&1 || { echo "FALHOU $x"; cat $OUT/c$i-1-$x.log; }; done
  h1=$(cd $C && find client tools derived/shaders -type f ! -path "*__pycache__*" | sort | xargs shasum -a 256 | shasum -a 256 | cut -c1-16)
  for x in $p; do roda $C $x > $OUT/c$i-2-$x.log 2>&1 || { echo "FALHOU 2a $x"; cat $OUT/c$i-2-$x.log; }; done
  h2=$(cd $C && find client tools derived/shaders -type f ! -path "*__pycache__*" | sort | xargs shasum -a 256 | shasum -a 256 | cut -c1-16)
  echo "   árvore depois da 1a: $h1; depois da 2a: $h2"
  grep -h "^troca\|^aplicada\|^gravado\|^copia" $OUT/c$i-2-*.log | head -3 | sed 's/^/   ESCREVEU NA 2a: /'
done

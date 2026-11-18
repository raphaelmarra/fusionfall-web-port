# Cenário — grama de detalhe (2026-11-18)

Escrito antes da rodada `scripts/migrar.sh zona-livre`.

## Mudança

`S5Tile.Terreno` converte o DetailDatabase do 2.5: protótipos (todos GrassBillboard sem malha), contagens por amostra em `InstanceCountMode` e ondulação.

A orientação foi medida no 13_02:
- patch `i = a*P + b`, com `a` no eixo z e `b` no eixo x;
- amostras na ordem [z][x];
- com essa ordem, a grama sobre a estrada fica 0,017 vezes a grama fora dela.

As outras três ordens ficam entre 0,25 e 1,4.

## Critérios (todos precisam passar)

1. O contador «terrenos com grama de detalhe» é maior que zero na rodada da zona livre.
2. Hash e cena sem piora: só os 57 clipes conhecidos divergem; dependências fora do original continuam em 0.
3. `tools/terreno/alfas-nos-bundles.py` continua com 20 tiles pintados.
4. O robô entra no mundo sem erro novo, e a captura de Peach Creek mostra tufos de grama no gramado, sem tufos sobre a estrada.

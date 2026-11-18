# Cenário — correção do chão (2026-11-18)

Escrito antes da rodada `scripts/migrar.sh zona-livre` (todas as fases).

## Mudanças

- **a)** Os mapas de alfa são gravados duas vezes, com os pixels reescritos entre as gravações (`ConverteMundo.Salva`).
- **b)** O peso segue o modo da camada: o modo 0 é aditivo e soma 1; os grupos de modo 1 são pintados por cima, como o BlendPass (`S5Tile.Terreno`).
- **c)** O componente Terrain recebe os ajustes do original: `basemapDistance`, `heightmapPixelError`, `detailObjectDistance` e os ajustes de árvore.

## Critérios (todos precisam passar)

1. `tools/terreno/alfas-nos-bundles.py derived/webgl-trabalho/bundles/mundo` mostra 0 tiles com alfa no padrão. Antes: 38 de 38.
2. Hash e cena sem piora: textura, malha, material e som com 0 divergências e cena com 0 divergências. Só ficam os 57 clipes conhecidos.
3. O robô entra no mundo sem erro novo.
4. A captura de Peach Creek mostra estrada, calçada ou caminho de terra onde o mapa esperado tem essas camadas.

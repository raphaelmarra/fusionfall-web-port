# Fase 1 — Mundo inteiro em AssetBundles, com carga por distância

Escrito antes da execução. Baseline: S6a (9 tiles numa cena só, texturas duplicadas por tile: 1.788 texturas nos 9).

## Montagem

- Conversor com recursos compartilhados: malha, material e textura vão para um contêiner do arquivo de origem do jogo (um asset por objeto original). Terreno e prefab ficam no contêiner do tile.
- Todos os tiles com descrição de tipos (170 de 202) convertidos; os 32 sem conteúdo ficam fora (pendência do RM).
- AssetBundles para WebGL: um por tile (`tile/map_xx_yy`) e um por arquivo de origem (`rec/...`), com dependências pelo manifesto. Índice `indice-tiles.json` com os limites de cada tile.
- Carregador no build Web: mantém carregados os tiles a até 1 tile de distância da câmera (3 × 3) e descarrega os demais; um tile por vez, assíncrono.
- Teste: câmera em linha reta cruzando pelo menos 6 tiles em 60 s, a 1600 × 900.

## Passa quando

1. Os 170 tiles convertem sem exceção; relatório com contagens por tile.
2. Sem duplicatas: cada textura original vira um asset só (número de texturas únicas registrado e comparado com a soma por tile).
3. AssetBundles gerados; tamanho total registrado.
4. No navegador, a câmera cruza ≥ 6 tiles; o carregador carrega e descarrega (log); a memória não cresce sem limite (alocada no fim ≤ 1,5 × a do meio do percurso).
5. Nenhum quadro acima de 100 ms ao cruzar tiles depois do primeiro (critério 5 do plano); média ≥ 55 FPS.

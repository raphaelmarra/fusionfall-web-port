# Terreno — medições (2026-11-18)

Sintoma relatado pelo RM: «ainda tá sem textura no chão». No navegador, o chão aparece só como grama.

## Medido nos originais (UnityPy, DongResources_13_02.resourceFile)

- O tile tem 15 camadas de splat e 4 texturas de alfa de 256×256. O terreno mede 512 × 600 × 512.
- As camadas 12 a 14 são estrada e calçada de pedra (`Tile_Road_Basic_02D`, `Tile_block_stone1_01`, `Tile_block_stone1_01D`), com `mode: 1`. As outras têm `mode: 0`.
- Com a regra de peso da conversão, 57% do peso médio está nas camadas 4 a 14. A estrada e a calçada cobrem 8,7% do tile.
- Mapa esperado das camadas dominantes: `esperado-13_02-camadas.png`. Ele mostra a grade de ruas, os caminhos de terra, a pedra e uma praça redonda.
- O componente Terrain original tem `m_SplatMapDistance` 150, `m_HeightmapPixelError` 20, `m_DetailObjectDistance` 80 e `m_TreeDistance` 5000. A conversão não copia esses valores.
- Grama de detalhe: 88 de 161 terrenos têm protótipos de detalhe (1.656 no total) e 66.111 patches com objetos. A conversão não copia detalhes. Nenhum terreno tem árvores de terreno.

## Hipóteses descartadas

- **A (textura de camada nula):** descartada. A captura ampliada mostra textura de grama perto da câmera.
- **D (distância do basemap):** descartada. O Unity 6 usa 1.000 por padrão, mais que os 150 do original.
- **E (AddPass fora do build):** descartada. O AddPass está nos bundles `mundo/` (UnityPy).

## Em aberto

Por que as camadas de estrada (modo 1) e os caminhos não aparecem. Análise delegada a um agente só de leitura.

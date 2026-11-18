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

## Grama de detalhe e sombra (2026-11-18, noite)

- **Grama:** a conversão do DetailDatabase confere com o original: 98.182 tufos em 12 de 12 tiles da zona livre. O teste no editor (`teste-grama-editor/com-grama.png`) mostra a grama desenhada, com diferença de 176.013 pixels entre as imagens com e sem grama.
- **Shader da grama:** o Unity 2.5 passava a extrusão do billboard em `texcoord1`, e o Unity 6 passa em `tangent` (`CGIncludes/TerrainEngine.cginc`). O shader foi adaptado. A prova no navegador está pendente: o envio do `/warp` pelo chat do robô falhou nestas rodadas, e o servidor não recebeu `PC_GOTO`.
- **Quadrado preto embaixo do personagem (relatado pelo RM):** o tradutor de shaders tirou o `TexGen` («o Unity 5 ignora»). A sombra `shadow.shader` usa `TexGen ObjectLinear` com `matrix [_TexGen]`, e ficava sem a coordenada da textura. O shader foi reescrito à mão com a mesma conta, e no navegador o quadrado sumiu.
- **Outros 36 shaders perderam o `TexGen`:** 35 shaders `normal_*_fade` (`_FogTex` com `TexGen EyeLinear`, esmaecimento pela distância) e `ffWater` (`TexGen CubeReflect`, reflexo). Estão pendentes.

## Shaders que perderam o TexGen (2026-11-18, noite)

- **35 shaders `normal_*_fade`:** medido nos originais, nenhum material define `_FogTex`, e o código também não a define. Assim, o 2.5 usava a textura padrão «white», com alfa 1. O esmaecimento nunca teve efeito visível, e a perda do TexGen não muda a imagem. Nada a corrigir.
- **`ffWater`:** o problema real era outro. O atualizador de API do Unity comentou o subshader principal (ondas com bump, cor de reflexo e fresnel), porque o tradutor declarava `_ObjectSpaceCameraPos`. O tradutor agora calcula o valor por `unity_WorldToObject × _WorldSpaceCameraPos`, e o shader compila para gles3 sem erro. O 2º subshader é ATIfs, para placas de 2005, e continua fora. A prova visual da água está pendente.
- **Pendência sem efeito no jogo:** os shaders `Hidden/TerrainEngine/Splatmap/Realtime-*` não compilam (`UNITY_LIGHTMODEL_AMBIENT` declarado de novo pelo tradutor), mas nenhum terreno os usa.

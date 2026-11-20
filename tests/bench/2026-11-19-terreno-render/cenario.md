# Cenário — rua e calçada sem textura (2026-11-19)

Escrito antes da rodada no navegador. Build da zona livre na 23310 (bundles 17:15, build 19:30). Só leitura em `client/`.

## Sintoma

O RM relata rua e calçada em cinza liso em Peach Creek Commons (tile 13_02). A grama tem textura. O portão `terreno` da rodada 163310 passa em 38 de 38 tiles.

## Fatos medidos antes (UnityPy, `mede_bundle.py`, `texturas_camadas.py`, `estado_shader.py`, `pontos_alfa.py`)

- O 13_02 tem 15 camadas. A rua (`Tile_Road_Basic_02D`) é a camada 12. A calçada (`Tile_block_stone1_01` e `…01D`) é a 13 e a 14. As três têm tileSize 4. No Unity 6, elas caem no 4º passe (camadas 12–15), desenhado pelo AddPass.
- A textura da rua é asfalto escuro e pouco variado: média (60, 57, 57), desvio 6. A da calçada é bege com lajotas: média (157, 135, 100), desvio 25–29. A calçada é o discriminador: cinza nela é defeito.
- No bundle `shaders`, o FirstPass declara `AddPassShader` → Lightmap-AddPass. O AddPass compilado tem `Blend One One`, `ZWrite Off`, `ZTest LEqual`. O FirstPass não declara `BaseMapShader` nem `BaseMapGenShader`. A cena leva `Hidden/TerrainEngine/Splatmap/Standard-BaseGen`.
- O material do terreno usa o FirstPass traduzido e tem `_LightMap`. `basemapDistance` = 150.

## Hipóteses

- **H1:** o AddPass não desenha o 4º passe (ou desenha com peso zero). A rua e a calçada ficam com a cor do FirstPass (preto × luz) mais a névoa.
- **H2:** o AddPass desenha, mas com a textura errada nas camadas 12–14 (branca, placeholder ou tiling errado).
- **H3:** perto da câmera, o terreno sai pelo basemap (512² para 512 m), e a calçada vira uma cor média.
- **H4:** a rua está certa (a textura é lisa), e só a calçada importa.

## Testes e critérios de refutação

1. **Censo de uma imagem:** agrupar os desenhos com `_Control` por textura de controle e por framebuffer. Esperado: 1 grupo FirstPass e 3 grupos AddPass por câmera, com `_SplatN_ST` = 512 / tileSize. Se o 4º grupo falta, H1 ganha força.
2. **Conteúdo das texturas ligadas:** amostrar cada textura ligada aos `_SplatN` do AddPass e comparar com a tabela de médias. Se a rua e a calçada não aparecem com a média certa, H2 ganha força.
3. **Esconder o AddPass** (gancho → captura → remove): se a rua e a calçada não mudam, H1 está provada.
4. **Trocar as texturas do AddPass por magenta:** se a rua e a calçada viram magenta, o AddPass cobre esses pixels.
5. **Basemap:** desenhos sem `_Control` que usam o mesmo buffer de índices do terreno são do basemap. Se perto da câmera há desenho do basemap, H3 ganha força.

A causa só é «provada» se um teste inverter o sintoma.

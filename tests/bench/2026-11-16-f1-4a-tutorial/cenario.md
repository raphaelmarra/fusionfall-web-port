# Fase 1, passo 4a (continuação) — grupo Tutorial no servidor e página em 1024×768

Escrito antes da execução, depois do estudo abaixo. Componente determinístico, N = 1.

## Estudo (só leitura e medição)

1. **O grupo Tutorial do manifesto tem 12 arquivos:** Effects, Tutorial, NpcTexture e os tiles de `Map_00_00` a `Map_02_02`. Nenhum desses tiles tem `DongResources` próprio.
2. **Caminhos medidos:**
   - **Effects:** 867 caminhos. São 832 prefabs de efeito, 28 áudios, a `bullettable` e 6 caminhos externos. As partículas legadas (classes 12, 15 e 26, com 675 de cada) ainda não têm conversão e ficam para a Fase 2, como no plano.
   - **Tutorial:** 1.114 caminhos. Além de texturas, modelos, áudios e tabelas, traz 194 materiais por caminho, 9 `TerrainData`, 22 shaders e 7 scripts.
   - **NpcTexture:** 498 caminhos: 484 texturas e 14 externos.
3. **Tipos fora deste passo:**
   - MonoScript (115): é código, já compilado no projeto.
   - Shader (48): fica para o passo 5.
   - TerrainData (156): o terreno já vem dentro do prefab do tile, e o código não carrega `TerrainData` por caminho. Medido: nenhum uso de `GeneratedDongs` ou `TerrainData_` no código.
   - Esses tipos são contados à parte, e não como "sem asset".
4. **Tiles como cena (D3):** o `DongLoader` carrega a cena pelo nome `Map_XX_YY`, com `SceneManager.LoadSceneAsync` no Compat. O tile original tem a raiz `Map_XX_YY`. Os prefabs convertidos têm a raiz com o mesmo nome. Cada tile vira uma cena com o prefab, num bundle `map_xx_yy.unity3d`. As referências dos prefabs de tile apontam para arquivos existentes (medido em 5 tiles, 0 GUIDs sem arquivo). O `DongLoader` procura `Map_XX_YY/Terrain_XX_YY` só para ligar vizinhos, e o conversor chama o objeto de `Terrain`. Isso fica registrado para o 4c.
5. **Página:** o modelo fixa o canvas em 1600×900 (`defaultWebScreenWidth`, gravado no S6). O jogo pede 1024×768. A página passa a 1024×768.

## Passa quando

1. O motor conta os caminhos dos 9 bundles de recursos (os 6 do login, mais Effects, Tutorial e NpcTexture), com 0 sem asset fora das classes 115, 48 e 156. Essas três aparecem em linha própria.
2. Os 9 bundles de cena `map_0x_0y.unity3d` são gerados, cada um com a cena `Map_XX_YY`.
3. No navegador, os 12 arquivos do grupo Tutorial respondem 200, segundo o log do servidor.
4. A janela "Could not load all assets." não aparece. A captura mostra a tela de login limpa, com o canvas em 1024×768.
5. No console, o único erro repetido é o conhecido do `GlowEffect` (`ArgumentNullException: shader`, passo 5). Qualquer outro erro é anotado.

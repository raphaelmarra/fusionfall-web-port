# Resultados — holograma do Dexter, shaders Realtime e recursos padrão (2026-11-19)

Critérios em `cenario.md`. Scripts em `scripts/`, saídas em `saidas/`. Nada em `client/`, `vendor/`, `game-assets/` ou `derived/webgl-*` foi alterado.

## Item 1 — holograma

| Critério | Veredito | Evidência |
|---|---|---|
| 1. `case 20` liga `targetTexture` só com PathID ≠ 0 | PASSOU (código) | `derived/pendente/holograma-e-padrao/S5Tile.cs.diff` |
| 2. Campo `Texture` lê RenderTexture | PASSOU (código) | mesmo diff |
| 3. `aplica.py` idempotente | PASSOU | 2ª execução: 5 «já aplicada», bytes iguais |
| Aceite depois da reconversão | NÃO RODOU | Unity ocupado em `client/` |

PROVADO (originais, UnityPy):
- 1 RenderTexture: `sharedassets0#571` «Dexter_Hologram», 512×512, `m_DepthFormat` 2.
- 26 câmeras, todas em `main.unity3d`. Só `#1363` («DexterScene/Camera») tem `m_TargetTexture` = #571.
- Varredura de todos os arquivos e classes (`saidas/referentes-571.txt`): 3 referentes. São a câmera #1363, o material #899 «Hologram» (`_MainTex`) e o MonoBehaviour #1455 `cnDexterShipEventScene.DexterRT`.
- O jogo desenha com `Graphics.DrawTexture(rect, DexterRT, Hologram)` (`cnDexterShipEventScene.cs:1029-1044`).
- Hoje, em `Inicio.unity`, `DexterRT` e `m_TargetTexture` valem `{fileID: 0}`. O `_MainTex` do material Hologram convertido já aponta para a RenderTexture.
- Causa do `DexterRT` nulo: o campo do tipo `Texture` ia para `TexturaDe`, que não lê a classe 84. O campo não passa pelo segundo passe (`ReferenciaDeCena` só vale para Component e GameObject).
- Compilação: os scripts de `client/Assets/Editor` compilam com o `S5Tile.cs` novo (`dotnet build` com as DLLs do Unity 6000.3.28f1). Resultado: 0 erros, igual ao controle sem patch. Essa compilação é fora do editor.

HIPÓTESE:
- A câmera #1363 tem `m_Enabled: False`. O código instancia esse GameObject (`OtherUserCameraPrefab`) e não o liga. `AvatarUtil.DrawCamera` (`cam.Render()`) não é chamado pelo Dexter. Quem faz essa câmera desenhar no original não foi identificado.

AuditoriaCena: não precisa do campo novo. Ela percorre só tiles (`buildplayer-*`), e nenhum tile tem câmera. Lacuna: nenhuma auditoria cobre `Inicio.unity`, e a classe 20 só conta como «presente».

## Item 2 — `Hidden/TerrainEngine/Splatmap/Realtime-*`

| Critério | Veredito | Evidência |
|---|---|---|
| 1. `_PPLAmbient` sem declaração | PASSOU | `saidas/diff-4-shaders.txt` |
| 2. Só os 4 Realtime mudam (188 gerados) | PASSOU | `saidas/diff-tradutor-188-shaders.txt` |
| 3. Compilam para WebGL e Metal | PASSOU | bundles WebGL e StandaloneOSX; 0 «Shader error» |
| 4. Controle negativo falha | PASSOU | 11 «Shader error» (gles3 e metal) |
| 5. Import sem reescrita | FALHOU em 1 de 4 | FirstPass: `Blend AppSrcAdd AppDstAdd` comentado |

- Causa provada: o original tem `Local 0, [_PPLAmbient]`. O tradutor declarava `float4 _PPLAmbient;`, e o atualizador do Unity trocava o nome pela macro interna. A macro é `(glstate_lightmodel_ambient * 2)` (`CGIncludes/UnityShaderVariables.cginc:33`), por isso o erro `unexpected token '('`.
- Critério 5: a mesma linha já está comentada em `client/` hoje. A causa não vem deste patch.
- O comando de regeneração gera arquivos iguais a `derived/pendente/holograma-e-padrao/shaders/`.

HIPÓTESE: `_PPLAmbient` do 2.5 vale `UNITY_LIGHTMODEL_AMBIENT` (ambiente × 2). É a troca do próprio atualizador do Unity, sem medição. Um fator diferente muda o brilho do terreno. Também não foi provado que o terreno renderiza igual: o FirstPass perde o `Blend`, e o tradutor usa a 1ª de 17 variantes.

## Item 3 — recursos padrão (só leitura)

PROVADO:
- Não há fonte local fiel. `game-assets/beta-20100104` não tem o arquivo. O launcher tira o web player do submódulo `resources/ffrunner` (`tauri.conf.json`: `ffrunner/loader/*`), e esse submódulo está vazio.
- O Plane #10209 tem 2 usuários. A instância viva é `mainData` `MainCamera/FusionStar/Plane`, com material nulo. O outro é `tutorialassets/fusionstar.prefab`; nenhum código o carrega pelo nome.
- O script `FusionStar` esconde, mostra (`TurnOn`/`TurnOff` de `cnPlayerCamera`) e escala o plano. `cnPlayerCamera.cs:333` põe `fusionStar.mat` quando o nome do material começa com «Default».
- Texturas 11001-11026: 537 referências em 25 GUISkins de `main.unity3d` (`saidas/padrao.json`). Os estilos são box, button, toggle, window, textField, textArea, sliders e scrollbars. Nenhum material usa essas texturas.
- Unity 6 (`saidas/padrao-unity6.txt`): `unity default resources` tem os mesmos IDs com papel compatível. 10209 é «Plane» (121 vértices, 200 triângulos, 10×10). 10208 é «Capsule». 11001-11026 são as texturas do GameSkin.
- Mapa estado de estilo → ID: 34 estados no 2.5, 0 divergências contra o GameSkin do Unity 6 (`saidas/mapa-estilos-2.5-vs-6.txt`).
- Amostra «o jogo desenha?» (não é censo):
  - EULA (`CnSkin01`): `GUILayout.TextArea` usa o fundo padrão 11024. Desenha.
  - Opções (`FusionFallOptionSkin`): o slider de sensibilidade tem fundo nulo e thumb próprio. Não desenha.
  - Chat (`FusionFallChatSkin`): as scrollbars são próprias.

HIPÓTESE: os pixels e os vértices do 2.5 são iguais aos do Unity 6; o original não está disponível. Também é hipótese que, no Unity 6, um material nulo tenha nome que começa com «Default».

Fora da lista pedida: 10208 (Capsule, `UnknownNPCPrefab`), 10102 (fonte, 6 skins) e 200 (shader de 1 material). O conversor mapeia hoje só 104 e 10101.

### Opções para o item 3 (decisão do dono)

1. Recurso interno do Unity 6 pelo mesmo ID. Fidelidade: ID e papel iguais, conteúdo não comparado com o 2.5.
2. Extrair do web player 2.5 (`ffrunner/loader`). Fidelidade: fonte fiel. Exige baixar o submódulo e precisa de aprovação.
3. Deixar nulo, como hoje. Fidelidade: diverge (estilos sem fundo, estrela da fusão sem malha).

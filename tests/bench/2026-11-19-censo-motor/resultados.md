# Censo do motor — Unity 2.5 (web player) → Unity 6.3 WebGL (2026-11-19)

Pedido do RM: para cada sistema do motor que o jogo original usa, dizer o estado no porte e o efeito provável na tela. Este censo trata de comportamento do motor. Ele não repete a auditoria de dados por hash (camada A).

Trabalho só de leitura. Nada foi editado em `client/`, `vendor/` ou `game-assets/`. O Unity e o robô não rodaram.

## 1. Método e fontes

- **Contagem no original (medido):** `scripts/campos.py` lê cada objeto dos 384 arquivos de `game-assets/beta-20100104` e conta os valores de cada campo. Saída: `campos-original.json`. Tempo: 23 s.
- **Classes sem cobertura (medido):** `scripts/classes.py` dá o tipo de cada classe que o `por-classe.tsv` não nomeia. Saída: `classes-sem-cobertura.txt`.
- **Uso no código:** `tests/bench/2026-11-19-auditoria-e1/inventario.tsv` (usos no IL original).
- **Configuração e shaders:** auditorias C1 e D1 de 19/11.
- **Porte:** `client/Assets/Editor/S5/S5Tile.cs` (conversor) e `client/Assets/Plugins/FusionFall/Compat/` (camada de compatibilidade), lidos hoje.
- **Provas:** `tests/bench/2026-11-19-*`. Cada prova foi datada contra o commit 692e856 (19/11, 06:49), que aplicou os patches de partículas, rotação, céu e holograma.

### Estados

| Estado | Significado |
|---|---|
| NATIVO | o Unity 6 tem o mesmo sistema; o código original chama a API direto |
| CONVERTIDO | o dado do 2.5 foi traduzido para o componente do Unity 6 |
| EMULADO | código nosso imita o comportamento do 2.5 |
| ESBOÇO | classe ou função nossa que só guarda valores e não faz nada |
| AUSENTE | o porte não tem o sistema |

- **(suposto):** sem medição do comportamento. A E1 mostra que 639 de 672 membros «iguais» são supostos.
- **Uso vivo:** o caminho roda no jogo. «Efeito nulo» significa que o sistema existe no original, mas nenhum caminho vivo o usa.

## 2. Veredito sobre a tese «classes inteiras não foram migradas»

Medido nos dados: nenhuma classe de componente com objeto no original ficou sem destino.

| Grupo | Classes | Situação no porte |
|---|---|---|
| Componentes com objeto no original | 22 | 20 com `case` no `S5Tile.Nativo` ou no `LigaComponentes` |
| TerrainCollider (154, 202 objetos) | 1 | sem `case`; recriado pelo terreno (`S5Tile.cs:1580`) |
| GUILayer (92, 1 objeto) | 1 | descartado (`S5Tile.cs:719`); efeito nulo, porque não há GUIText nem GUITexture nos dados |
| Assets (malha, textura, som, material, clipe, shader, fonte, terreno, RenderTexture) | 9 | convertidos; conteúdo na auditoria por hash |
| Managers do `mainData` (Time, Audio, Input, Quality, Physics e outros) | 14 | auditoria C1: 297 de 357 itens iguais |
| Não identificadas antes | 2 | 109 = `CGProgram` (2 includes de shader do terreno); 1029 = `NamedObject` (43 entradas `nano/*.nif` do `Nano.resourceFile`, só nomes, o código carrega os `.kfm`) |

Conclusão: a perda não está em classes de dados inteiras. Ela está no **comportamento** que o motor 2.5 dava a esses dados. Há quatro tipos de falha:

1. Sistema emulado e ainda sem prova no navegador (partículas, névoa, brilho, áudio 3D).
2. Função da API própria do Unity do FusionFall que virou esboço (`TerrainData.lightmap`).
3. Diferença de regra entre os motores (ordem do `OnGUI` com o mesmo `GUI.depth`, coordenadas de textura na função fixa, mistura de animações na mesma camada).
4. Campo do componente que o conversor não copia (luz, animação, pele).

## 3. Tabela por impacto visível

Ordem: primeiro os sistemas com falta e efeito provável na tela; depois os sistemas iguais ou com efeito nulo.

| # | Sistema | Uso no original | Estado | Uso vivo | Falta (arquivo:linha) | Prova | Grau |
|---|---|---|---|---|---|---|---|
| 1 | Partículas legadas | 682 trios emissor, animador e renderizador; `Emit` por código | EMULADO | sim: `ParticleEmitterController` → `ParticleEmitter.Emit(pos, …)` | prova no navegador depois do patch; mudanças em execução ignoradas (`ParticleEmitter.cs:24-43`, `ParticleAnimator.cs:6-12`) | spike no Unity 6 passou; a r17 (04:16) não mostrou efeito, mas é **anterior** ao patch | medido no spike; suposto na tela |
| 2 | Névoa | 65 shaders e 3.848 objetos nos bundles; cor por posição (`cnPlayerCamera.cs:325-327`) | NATIVO (função fixa) e EMULADO (CG) | sim | bundles do perfil completo com a variante (FILA 8 e 9) | D1 na zona livre: 178 de 178 com `FOG_EXP2`; falta a captura | medido no bundle; suposto na tela |
| 3 | Brilho (Glow) | `GlowEffect` na câmera, cor por posição (`cnPlayerCamera.cs:330`) | EMULADO, incompleto | sim | o desfoque de 4 amostras pode virar 1 amostra (seção 4.3) | só o viewport 1/4 visto (provas-visuais, anterior ao patch) | suposto |
| 4 | Terreno: mapa base além de 150 m | 170 terrenos; `m_SplatMapDistance` 150 | CONVERTIDO, incompleto | sim | o FirstPass só declara `AddPassShader` (`Hidden_TerrainEngine_Splatmap_Lightmap-FirstPass.shader:123`); falta `BaseMapShader` | nenhuma | suposto |
| 5 | Luz do chão no personagem | `ActorShadowCaster` lê `TerrainData.lightmap` | ESBOÇO | sim | `Compat25.LightmapsDeTerreno` sem escritor (`Compat25.cs:273-276`); a cor fica branca (`ActorShadowCaster.cs:342-347`) | nenhuma | medido no código |
| 6 | Interface (`OnGUI`) | 54 scripts `OnGUI`; 4.024 usos de `GUI`; 80 linhas `GUI.depth` | NATIVO e EMULADO (fontes) | sim | ordem de desenho com `GUI.depth` igual (FILA 3); fontes pelo TextCore; retângulo rosa, mini mapa e mancha (FILA 21, 22, 34) | MY STUFF coberto: diferença medida | medido em parte |
| 7 | Animação legada | 24.169 `Animation`, 8.291 clipes, 12.827 eventos | NATIVO e CONVERTIDO | sim | curvas por índice de material juntadas; peso dividido na mesma camada (C4b); `AlwaysAnimate` (`S5Tile.cs:481`) | spike de rotação e `_FatFactor` passou; tela sem prova (FILA 12, 13) | medido no spike |
| 8 | Shaders de função fixa e ARB | 188 originais | NATIVO (8) e EMULADO (180) | sim | `TexGen` e matriz de textura removidos; estágios leem só UV0 | 168 compilam; rotação provada no spike | medido em parte |
| 9 | Sombra dos personagens | `ActorShadowCaster` e `shadow.shader` | EMULADO | sim | `GetSubMesh` aproximado (`Compat25.cs:172`) | sem quadrado preto (provas-navegador, item 2) | medido em parte |
| 10 | Áudio 3D | 17 `rolloffFactor`, 3 `maxVolume`, 7 fontes nos dados | EMULADO | sim | fórmula de atenuação diferente (`Compat25.cs:299-306`); 32 vozes | `AudioContext` em execução depois do clique (r7) | suposto |
| 11 | Carga de mundo | `DongLoader`, `WWWCached`, 38 cenas `map_*` | EMULADO | sim | carga síncrona (`Compat25.cs:124-138`); atraso do `LateAwake` descartado (`Compat25.cs:287`) | travadas de ~36 s medidas (C09) | medido |
| 12 | Luz | 1 luz direcional | CONVERTIDO, incompleto | sim | `m_RenderMode` 2 e `m_Shadows` tipo 1 não copiados (`S5Tile.cs:668-674`) | luz chega aos shaders (`unity_LightPosition`) | efeito suposto |
| 13 | Pele (skinning) | 8.007 `SkinnedMeshRenderer` | CONVERTIDO | sim | `updateWhenOffscreen` forçado a verdadeiro (`S5Tile.cs:377`); original falso em 8.007 | personagem visível | medido |
| 14 | Câmera | 26 câmeras; distâncias por camada (`cnPlayerCamera.cs:143-155`) | NATIVO e CONVERTIDO | sim | holograma: câmera desligada nos dados | distância de visão provada (FILA 1) | medido |
| 15 | Entrada e cursor | 89 `Screen.lockCursor`; 40 usos de tecla | NATIVO | sim | trava do cursor só depois de clique (FILA 26) | giro de câmera com arrasto passou | medido em parte |
| 16 | Céu | 1 `Skybox`; material por código | EMULADO | sim | prova do céu com rotação por face | céu em 2 zonas (provas-visuais, anterior ao patch) | medido |
| 17 | Água | malha `ffWater` | EMULADO | sim | — | FILA 7 provado | medido |
| 18 | Física | 64.878 `MeshCollider`, 4.776 `SphereCollider`, 1.984 `Rigidbody`, 3 `CharacterController`, 17 `Raycast` | CONVERTIDO e NATIVO | sim | PhysX 2.8 → 4: detalhe de contato (suposto) | movimento no servidor (M1) | campos medidos iguais |
| 19 | Efeitos de imagem | 11 classes com `OnRenderImage` | NATIVO | 2 de 11 (Glow e Grayscale) | 7 materiais `Blit*` sem shader (latente) | — | medido |
| 20 | Vídeo (`MovieTexture`) | 2 chamadas a `cnMoviePlayer.Play` | ESBOÇO | **efeito nulo** | — | `bPlay` nunca ligado (`cnMoviePlayer.cs:151,168`) | medido no código |
| 21 | `GUIText` e `GUITexture` | 0 objetos nos dados; 8 usos no código | ESBOÇO | **efeito nulo** | — | só `FrameRateCounter` (0 cenas) e `cnMoviePlayer` (nunca criado) | medido |
| 22 | `GUILayer`, `FlareLayer`, halo, projetor, linha, rastro | 1, 1, 0, 0, 0, 0 | descartado ou NATIVO | **efeito nulo** | — | contagem nos dados | medido |

## 4. Detalhe por sistema

### 4.1 Partículas legadas

- **(a) Uso:** 682 emissores elipsoides, 682 animadores e 682 renderizadores. Medido em `campos-original.json`:
  - os 682 emissores têm `m_Emit` falso e valores padrão; quem emite é o `ParticleEmitterController`;
  - os animadores têm `Does Animate Color?` verdadeiro em 682, `sizeGrow` 0, `damping` 1, `rndForce` 0, eixos de rotação 0 e `autodestruct` falso;
  - `force` difere de zero em 192;
  - modo de render: 550 billboard, 63 no modo 4 e 69 no modo 5.
- **(b) Estado:** EMULADO. O conversor cria um `ParticleSystem` (`S5Tile.cs:505-640`). As classes da `Compat` repassam a API antiga ao `ParticleSystem`.
- **(c) Falta:**
  - prova no navegador depois do patch (FILA 12);
  - `ParticleEmitter` ignora em execução as mudanças de tamanho, velocidade e emissão (`ParticleEmitter.cs:24-43`; E1, C20);
  - `ParticleAnimator` só guarda os campos (`ParticleAnimator.cs:6-12`); mudança em execução não chega ao `ParticleSystem`;
  - herança de velocidade 0,05 no modo `Initial`: hipótese (bench de partículas);
  - teto de partículas calculado pelo emissor, não pela emissão real: 11 efeitos;
  - ordem dos quadros de UV e cor animada: não comparadas com o 2.5.
- **(d) Prova:** spike no Unity 6 com tamanho, ângulo e quadros iguais às curvas (`tests/bench/2026-11-19-particulas`). A r17 de `2026-11-19-provas-navegador` (04:16) não mostrou efeito em 9 capturas, mas é anterior ao patch. **Sem prova na tela depois do patch.**

### 4.2 Névoa

- **(a) Uso:** o código liga a névoa por posição (`cnPlayerCamera.cs:325-327`, `DongLoader.GetPositionColor`). Nos dados, as 203 cenas têm `m_Fog` falso.
- **(b) Estado:** NATIVO nos shaders de função fixa. EMULADO nos programas traduzidos (`multi_compile_fog`).
- **(c) Falta:** os bundles das 06:31 não tinham a variante (D1: 65 shaders, 3.848 objetos). A causa está provada. O perfil completo está rodando (FILA 8 e 9).
- **(d) Prova:** D1 na zona livre com 178 de 178 shaders com `FOG_EXP2`. Falta a captura do horizonte e o A/B de densidade.

### 4.3 Brilho (Glow)

- **(a) Uso:** `GlowEffect` está na câmera de `Inicio.unity` (1 componente). A cor de filtro muda por posição (`cnPlayerCamera.cs:330`).
- **(b) Estado:** EMULADO. Os 3 shaders vêm do texto do próprio `GlowEffect.cs` (`Resources/ShadersPortados`). O `Hidden/Glow Downsample` foi portado do ARB.
- **(c) Falta, suposto forte:** o `GlowConeTap` tem 4 estágios `SetTexture` da mesma textura. O C# manda 4 coordenadas por `GL.MultiTexCoord2` (`GlowEffect.cs:273-276`). No código que o Unity 6 gera para a função fixa, todo estágio lê `TEXCOORD0` (lido em `derived/shaders/funcao-fixa-gerada/normal_glow_blendSrcalphaInvsrcalpha.shader:137-138`). Se o mesmo vale para o `GlowConeTap`, as 4 amostras caem no mesmo ponto e o desfoque some.
- **Teste:** gerar o código do `GlowConeTap` com `tools/shaders/FuncaoFixaGerada.cs` e conferir se os estágios 1 a 3 leem `TEXCOORD1` a `TEXCOORD3`. Se não leem, portar o shader para CG com 4 coordenadas, como o `GlowDownsample`.
- **(d) Prova:** só o viewport de 256×192 por quadro (provas-visuais, r1). O A/B ligado e desligado está pendente (FILA 23).

### 4.4 Terreno

- **(a) Uso, medido:** 170 `TerrainData` e 202 `TerrainCollider`.
  - Splat: até 15 camadas; as camadas de modo 1 são pintadas por cima pelo `BlendPass` do 2.5.
  - Lightmap: 170 de 170 terrenos têm.
  - Grama de detalhe: 88 terrenos (bench do terreno de 18/11).
  - Árvores: 0 instâncias em 170 terrenos (medido de novo hoje).
- **(b) Estado:**
  - camadas: CONVERTIDO, com os pesos do modo 1 recalculados (`S5Tile.cs:1482-1530`);
  - lightmap: EMULADO no shader traduzido (`_LightMap`, `S5Tile.cs:1586-1590`);
  - grama: CONVERTIDO (`S5Tile.cs:1533-1574`);
  - ajustes do componente: copiados (`S5Tile.cs:1288-1295`);
  - árvores: sem dado; nada a migrar.
- **(c) Falta:**
  - **Mapa base (suposto):** em 18/11 a hipótese caiu porque o Unity 6 usava 1.000 m. Hoje o conversor copia 150 m. O FirstPass traduzido só declara `AddPassShader` (linha 123) e cita o `Lightmap-BaseMap` só como `Fallback` (linha 121). Sem `BaseMapShader`, o Unity 6 usa o mapa base padrão dele, provavelmente sem o lightmap. Efeito provável: o chão além de 150 m muda de cor ou de luz. **Teste:** captura do mesmo chão a 100 m e a 200 m da câmera.
  - `TerrainData.GetSubMesh` reescrito por aproximação (`Compat25.cs:172-200`), usado na sombra e no `MegaAttackMark`.
  - Grama: o shader foi adaptado (extrusão em `tangent`). A 23311 falhou com bundle antigo; a 23310 mostrou os tufos.
- **(d) Prova:** grama na 23310 (provas-navegador). Estrada e calçada corrigidas no commit f0882cc. Mapa base sem prova.

### 4.5 Luz do chão no personagem (`TerrainData.lightmap`)

- **(a) Uso:** o `ActorShadowCaster` lê o texel do lightmap do terreno sob os pés e multiplica a cor dos materiais do personagem (`ActorShadowCaster.cs:342-367`). No original, avatar, NPC e nano escurecem em áreas de sombra do terreno.
- **(b) Estado:** ESBOÇO. `Compat25.GetTerrainLightmap` lê um dicionário que nenhum código preenche (grep em `client/Assets`: só a declaração e a leitura).
- **(c) Falta:**
  - registrar o lightmap de cada terreno em execução (o conversor já tem a textura em `S5Tile.cs:1587`);
  - a leitura por `GetPixelBilinear` exige textura legível; nos bundles do Unity 6 a textura não é legível por padrão (suposto).
- **Efeito provável:** personagens sempre com a cor cheia, mais claros que no original em chão sombreado.
- **(d) Prova:** sem prova. O defeito está medido no código.

### 4.6 Interface (`OnGUI`, `GUIStyle`, `GUISkin`, fontes)

- **(a) Uso:** 54 definições de `OnGUI`; 4.024 usos de `GUI`, 801 de `GUISkin`, 787 de `GUIStyle` e 588 de `GUILayout` (E1). 24 fontes de bitmap nos dados.
- **(b) Estado:** NATIVO (IMGUI). EMULADO nas fontes: o `FontesBitmap` monta um `FontAsset` do TextCore com o atlas original (aproximação, FILA 16).
- **(c) Falta:**
  - **Ordem de desenho com `GUI.depth` igual (diferença medida):** os três painéis do MY STUFF usam depth 9; no Unity 6 o fundo do `Panel_UserClothes` cobre os outros (`tests/bench/2026-11-19-camada-azul`). A 1ª tentativa (`executionOrder`) falhou; a 2ª está no próximo lote (FILA 3). `Panel_BankScript` e `Panel_Trade` usam o mesmo padrão e não foram testados.
  - O `FontesBitmap` tem um `OnGUI` próprio (`FontesBitmap.cs:43`). É um script de interface a mais na ordem de desenho.
  - `GUIClip.Unclip` aproximado pela matriz da GUI (`Compat25.cs:316-320`, 1 uso).
  - Defeitos sem causa: retângulo rosa (FILA 21), mini mapa (FILA 22), mancha sob o mouse (FILA 34).
- **(d) Prova:** 0 «Unable to find style» (J). Ordem de desenho: diferença medida. Fontes: sem gabarito.

### 4.7 Animação legada

- **(a) Uso, medido:**
  - 24.169 componentes `Animation`, todos com `m_AnimateIfVisible` verdadeiro;
  - 8.291 clipes, todos comprimidos, a 30 quadros por segundo;
  - eventos: `end` 7.385, `sound` 4.746, `particle` 318, `tag_p` 127, `attacksound` 21, emotes 31;
  - 199 eventos têm como nome de função um texto do exportador (`-GlobalRatio 100 …`); sem receptor nos dois motores (suposto);
  - curvas de material: `_Emission` 2.126, `_Color` 2.103, `_AmbColor` 1.600, `_SpecColor` 1.317, offset de textura 876, rotação de textura 166, `_FatFactor` 40.
- **(b) Estado:** NATIVO (o `Animation` legado existe no Unity 6). CONVERTIDO nos clipes (`S5Tile.cs:385-470`).
- **(c) Falta:**
  - `[n]._X` vira curva do renderer inteiro; índices com curvas diferentes perdem dado (contador «perda» no conversor);
  - **mistura na mesma camada:** com `height` e `shape` ligados na camada 100, o Unity 6 divide o peso e o `_FatFactor` cai à metade (C4b, medido no Unity 6). Se o 2.5 somava, o corpo do personagem na criação sai diferente. Hipótese sem gabarito;
  - `cullingType = AlwaysAnimate` (`S5Tile.cs:481`) contra «só se visível» no original: muda custo de CPU, não a imagem (suposto);
  - curvas repetidas em 8 clipes (decisão R3 do RM).
- **(d) Prova:** spike de rotação e `_FatFactor` passou (`tests/bench/2026-11-19-rotacao-e-fatfactor`). Na tela: sem prova depois do patch (FILA 12 e 13).

### 4.8 Shaders de função fixa e ARB

- **(a) Uso:** 188 shaders originais; 9.090 materiais.
- **(b) Estado:** 8 passes sem programa ficam como função fixa e o Unity 6 gera o código (NATIVO). Os programas ARB viram CG pelo `tools/shaders/traduz.py` (EMULADO).
- **(c) Falta (avisos do tradutor, contados nos cabeçalhos de `ShadersOriginais`):**
  - `TexGen` removido em 36: os 35 `normal_*_fade` não têm efeito visível (medido em 18/11); o `ffWater` foi resolvido;
  - matriz de rotação de textura: corrigida por `GIRA` e `DECLARA` (166 curvas e 10 rotações fixas); falta a prova na tela;
  - **coordenada por estágio:** a função fixa gerada pelo Unity 6 lê `TEXCOORD0` em todo estágio (ver 4.3). Shader com estágios em coordenadas diferentes perde efeito;
  - `unity_LightAtten` aproximado em 8: só muda luz pontual e spot; os dados não têm essas luzes (latente);
  - `program.local` sem cabeçalho vira zero em 19 shaders: no `ToonShading` o `c[0]` não é lido (leitura); nos outros não foi conferido;
  - modo `Pixel` → `Vertex` em 4 e `_AddFog` em 1: só nos `Splatmap/Realtime-*`, que nenhum terreno usa (latente);
  - `new Material(texto)`: 12 de 23 usos passam pela `Compat25.MaterialFromSource`; os 7 `Blit*` do `ImageEffects.cs` caem em `Hidden/Internal-Colored` (latente: só Blur e MotionBlur, fora das cenas).
- **(d) Prova:** 168 compilam; rotação e céu provados no spike; D1 para variantes.

### 4.9 Sombra dos personagens

- **(a) Uso:** `ActorShadowCaster` em avatar, NPC e nano. Ele projeta um quadrado com `shadow.shader` sobre a malha do chão (raio de 30 m da câmera).
- **(b) Estado:** EMULADO. O `shadow.shader` foi reescrito à mão (o `TexGen ObjectLinear` virou conta no programa). A malha do terreno vem do `GetSubMesh` aproximado.
- **(c) Falta:** névoa no `shadow` (FILA 8); gabarito (FILA 15).
- **Sombra em tempo real:** a luz original tem `m_Shadows` tipo 1, mas `m_RenderMode` 2 (só vértice). No 2.x, luz de vértice não projeta sombra (suposto). O porte não liga sombra. Efeito provável: igual.
- **(d) Prova:** sem quadrado preto nas capturas (provas-navegador, item 2).

### 4.10 Áudio

- **(a) Uso:** 199 usos de `AudioSource` no IL; 17 `rolloffFactor`; 3 `maxVolume`; 7 fontes nos dados (rolloff 0,1 em 6 e 0,5 em 1); 12.716 clipes Ogg, 92 com `m_DecompressOnLoad` falso.
- **(b) Estado:** EMULADO. `SetRolloffFactor` usa atenuação logarítmica com distância mínima 1/fator (`Compat25.cs:299-306`). `SetMaxVolume` grava o volume (`Compat25.cs:309-312`).
- **(c) Falta:**
  - a fórmula do 2.x (OpenAL, inverso da distância com teto) difere: com fator 0,1 a 20 m, o OpenAL dá 0,34 e o porte dá 0,5 (cálculo, suposto);
  - `maxVolume`: nos 3 usos o volume e o teto recebem o mesmo valor (`SoundUtil.cs:259-260`); efeito nulo (leitura);
  - 32 vozes reais no Unity 6; o limite do 2.5 não está no `mainData` (C1);
  - música por zona sem prova; o navegador só libera o som depois do primeiro gesto (C35).
- **(d) Prova:** `AudioContext` em execução depois do clique (provas-navegador, r7). Atenuação sem prova (FILA 17).

### 4.11 Carga de mundo

- **(a) Uso:** o `DongLoader` original carrega as cenas `map_*` por `LoadLevelAdditiveAsynchronous`; `WWWCached` baixa os bundles; 3 `LoadAsynchronous`; `Caching` 0 usos.
- **(b) Estado:** EMULADO.
  - `WWWCached` sobre `UnityWebRequestAssetBundle`, com o manifesto de dependências (`Compat25.cs:39-118`);
  - `PedidoDeAsset` termina a carga na hora (`Compat25.cs:124-138`);
  - o atraso do `LateAwake` (5 quadros no `DongLoader`) é descartado (`Compat25.cs:285-292`).
- **(c) Falta:** carga de fundo real; semântica do `LateAwake` (sem fonte; `tests/bench/2026-11-19-riscos`, seção 4).
- **Efeito provável:** travadas na entrada de tile; `Awake` e `OnEnable` das cenas rodam antes do `DongLoader` marcar a carga.
- **(d) Prova:** travadas de ~36 s (C09). Ordem do `Awake`: hipótese.

### 4.12 Luz e ambiente

- **(a) Uso, medido:** 1 luz direcional, branca, intensidade 1, `m_RenderMode` 2, `m_Shadows` tipo 1 com força 0,8, máscara com todas as camadas. O código não chama nenhum membro de `Light`. Ambiente 0,2 nas 203 cenas.
- **(b) Estado:** CONVERTIDO em parte (`S5Tile.cs:668-674`): tipo, cor, intensidade, alcance e ângulo. O ambiente vem do `QualidadeOriginal.cs:28-30`.
- **(c) Falta:** `m_RenderMode`, `m_Shadows` e `m_CullingMask` não copiados. Os shaders do jogo são de vértice, então o efeito provável é nulo (suposto).
- **(d) Prova:** a luz chega aos programas (`unity_LightPosition`); o ambiente lido (0,1) é metade de 0,2, a convenção do Unity (provas-visuais, item 6).

### 4.13 Pele (skinning)

- **(a) Uso, medido:** 8.007 `SkinnedMeshRenderer`; `m_Quality` 0 (automático) em todos; `m_UpdateWhenOffscreen` falso em todos; `m_SkinNormals` verdadeiro.
- **(b) Estado:** CONVERTIDO (`S5Tile.cs:349-381`): pesos, poses e ossos. A qualidade segue o nível «Good» (2 ossos, `QualidadeOriginal.cs:19`).
- **(c) Falta:** `updateWhenOffscreen` forçado a verdadeiro (`S5Tile.cs:377`). Muda o custo e evita corte errado; a imagem fica igual (suposto). Nível «WebPlayer» do original sem prova (C1).
- **(d) Prova:** personagem visível e criação de personagem (provas-sistemas, item 2).

### 4.14 Câmera

- **(a) Uso:** 26 câmeras nos dados (6 ligadas); 162 usos no IL; `farClipPlane` e `layerCullDistances` por opção gráfica (`cnPlayerCamera.cs:143-155`).
- **(b) Estado:** CONVERTIDO (`S5Tile.cs:650-666`) e NATIVO.
- **(c) Falta:**
  - regra do corte por camada no 2.5 (plano ou esfera): suposta igual;
  - holograma: a câmera #1363 tem `m_Enabled` falso; quem a fazia desenhar no original não foi achado (holograma-e-padrao).
- **(d) Prova:** distância de visão do original para esta máquina (FILA 1).

### 4.15 Entrada e cursor

- **(a) Uso:** 89 `Screen.lockCursor`; 40 usos de tecla; 15 `Input.GetAxis`; 13 `mousePosition`.
- **(b) Estado:** NATIVO. O InputManager é igual em 184 de 184 itens (C1).
- **(c) Falta:** a trava do cursor exige clique e o Esc solta (FILA 26); teclas reservadas do navegador.
- **(d) Prova:** giro com arrasto e zoom pela roda passaram (provas-visuais, item 4).

### 4.16 Céu

- **(a) Uso:** 1 `Skybox` sem material nos dados; o código põe o material e o `_Tint` pela névoa (`cnPlayerCamera.cs:310-330`).
- **(b) Estado:** EMULADO. O `RenderFX/Skybox` do 2.x foi reconstruído, com rotação por face.
- **(d) Prova:** céu desenhado em 2 zonas (provas-visuais, anterior ao patch). Rotação por face: spike C6 passou.

### 4.17 Água

- EMULADO: subshader `WATER_SIMPLE` traduzido. **Provado** (FILA 7): ondas mudam 58% a 64% dos pixels em 2 s.

### 4.18 Física

- **(a) Uso, medido:**
  - 64.878 `MeshCollider`: todos côncavos, sem gatilho e sem material;
  - 4.776 `SphereCollider`: todos gatilho;
  - 1.984 `Rigidbody`: todos cinemáticos, massa 1, `m_Drag` 0, `m_AngularDrag` 0,05;
  - 3 `CharacterController`; 202 `TerrainCollider`;
  - código: 17 `Physics.Raycast`, 91 usos de `CharacterController`, 3 `SpringJoint`.
- **(b) Estado:** CONVERTIDO. Os campos que mudam o resultado são iguais. `m_RaycastsHitTriggers` 0 nos dois (C1).
- **(c) Falta:** PhysX 2.8 → 4 (contato, degrau e deslize do `CharacterController`): suposto.
- **(d) Prova:** movimento aceito pelo servidor (M1).

### 4.19 Efeitos de imagem (`OnRenderImage`)

- 11 classes no código; só `GlowEffect` e `GrayscaleEffect` estão na cena. O `GrayscaleEffect` liga na morte (`ResurrectMode.cs:311`). O projeto usa o pipeline embutido (`m_CustomRenderPipeline` 0), então o `OnRenderImage` roda. As outras 9 classes têm efeito nulo.
- Prova do cinza na morte: sem prova.

### 4.20 Esboços com efeito nulo

- **`MovieTexture`:** `cnMoviePlayer.Play` volta nulo sem `bPlay`, e nenhum código liga `bPlay` (`cnMoviePlayer.cs:151,168`). O original também não tocava vídeo.
- **`GUIText`:** 0 objetos; só o `FrameRateCounter`, em 0 cenas (C1).
- **`GUITexture`:** 0 objetos; só o `cnMoviePlayer`, que nunca é criado.
- **`GUILayer`:** descartado; desenhava só `GUIText` e `GUITexture`.
- **`FlareLayer` e halo:** 0 objetos `Flare`; `m_DrawHalo` falso.
- **Projetor, `LineRenderer`, `TrailRenderer`:** 0 nos dados e 0 no IL.

## 5. Próximos testes (convertem «suposto» em «medido»)

1. Partículas: captura de golpe e de nano no build do perfil completo (FILA 12).
2. Brilho: gerar o código do `GlowConeTap` e conferir as coordenadas por estágio; depois o A/B (FILA 23).
3. Mapa base: captura do mesmo chão a 100 m e a 200 m da câmera.
4. Luz do chão no personagem: registrar o lightmap em execução e medir a cor do material sob uma sombra do terreno.
5. Ordem do `OnGUI`: 2ª tentativa do MY STUFF (FILA 3); repetir no banco e na troca.
6. Mistura na mesma camada: comparar o `_FatFactor` da criação com o gabarito (R1).
7. Áudio: medir o ganho a 5, 10 e 20 m e comparar com a fórmula do OpenAL (FILA 17).
8. Carga de mundo: medir a travada por tile com o painel visível.

## 6. Arquivos desta pasta

- `scripts/campos.py`: censo de campos dos componentes no original. Comando: `python3 -I tests/bench/2026-11-19-censo-motor/scripts/campos.py <saida.json>`.
- `scripts/classes.py`: tipo das classes sem cobertura. Comando: `python3 -I tests/bench/2026-11-19-censo-motor/scripts/classes.py`.
- `campos-original.json` e `classes-sem-cobertura.txt`: saídas de 19/11.

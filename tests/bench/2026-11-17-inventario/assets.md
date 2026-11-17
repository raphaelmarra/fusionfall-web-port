# Inventário — conversão de assets (subagente, 2026-11-17)

Só leitura. Leitores copiados para `tools/varredura/original/` (le25.py e os scripts de medição).

## Causa medida dos materiais e malhas nulos

A rodada de 17/11 11:41 converteu só o Map_12_03 (`derived/logs/materiais-12_03.log`: "conversão: 1 tiles"). `Conteiner()` (`ConverteMundo.cs:93-104`) faz `DeleteAsset` no primeiro uso de cada contêiner em cada processo; a rodada recriou dois contêineres compartilhados (Tutorial `customassetbundle-b4f5…` e Freearea_shared `74b5…`) só com o que o 12_03 usa. Os 44.989 materiais e 44.651 malhas nulos dos outros 169 tiles são referências (guid certo, fileID ausente) a objetos apagados desses dois contêineres.

| ID | Problema ou migração faltante | Evidência | Estado | Como resolver | Esf. |
|---|---|---|---|---|---|
| A01 | 44.989 materiais e 44.651 malhas nulos: alvo apagado por conversão parcial | refs.py; `.meta` de 17/11 11:41:07; `ConverteMundo.cs:93-104` | MEDIDO | converter os 170 numa rodada; `Conteiner()` reabre em vez de apagar | P |
| A01b | Área rosa vem dos slots nulos de A01 | slot nulo desenha shader de erro | HIPÓTESE | A01 | – |
| A02 | `Salva` não grava malha de MeshCollider (823/825 nulos no 12_03), malha de pele (28/28) nem clipes (256/256); 0 `!u!74` | `ConverteMundo.cs:110-112` | MEDIDO | percorrer `S5.Mundo.Origem` como `ConversorDeBundles.cs:227` | P |
| A03 | Texturas secundárias (`_ShaderMap` 1.999, `_BumpMap` 141) perdidas nos tiles | `ConverteMundo.cs:112` grava só `mainTexture` | HIPÓTESE | A02 | – |
| A04 | 169 prefabs antigos sem componentes: MeshCollider 59.530/825, SphereCollider 4.367/21, Animation 17.801/256, Skinned 5.940/28, Rigidbody 1.533/1 | comp.py | MEDIDO | reconverter os 170 depois de A01 e A02 | M |
| A05 | 0 de 35.879 scripts de jogo nos tiles (os outros 170 são o Terrain do 2.x) | `ConverteMundo.cs:48` | MEDIDO | `LigarScripts = true` nos tiles | M |
| A06 | Sem DongColorSetup: cores de neblina, céu e luz da zona vazias | `DongColorSetup.cs:17`; `DongLoader.cs:1174` | HIPÓTESE | A05 | – |
| A07 | Sem MapAttributeTable: altura de NPC errada, cura e veneno parados | `MapAttributeTable.cs:83-118` | HIPÓTESE | A05 | – |
| A08 | Percurso parado: EpRing 2.918, EpPlatform 1.533, EpJumppad 1.067, EpZipline 277, EpLauncher 68, EpSlope 34, outros 7, EpSynchronizer 170, Waypoint 545 | scripts.py | HIPÓTESE | A02 + A04 + A05 | – |
| A09 | Efeitos do mundo parados: EPElementController 6.141, EffectEmitterController 2.609 | `EffectEmitterController.cs:379` | HIPÓTESE | A05 | – |
| A10 | Billboards fixos: BillboardNode 9.518, VisibleSwitch 9.518 | `BillboardNode.cs:45` | HIPÓTESE | A05 | – |
| A11 | Sem Combiner (680) e CombineChildren (284): mais draw calls | Map_05_05 | HIPÓTESE | A05 | – |
| A12 | TerrainDetailManager (170) e opções do Terrain do 2.x não aplicados | `TerrainDetailManager.cs:98-110` | HIPÓTESE | A05 + ler o script Terrain | P |
| A13 | Grama do terreno não convertida: 89 terrenos, 1.672 protótipos de detalhe | ter.py; `TypedScene.cs:33-42` já lê | MEDIDO | `detailPrototypes` + `SetDetailLayer` | M |
| A14 | Lightmap do terreno não aplicado (170/170 com lightmap 1024² DXT1) | `S5Tile.cs:1220-1230` | MEDIDO | shader de terreno próprio que multiplica o lightmap | M |
| A15 | Cenas originais: neblina desligada, ambiente 0,2, céu nulo, 0 lightmaps; Inicio.unity usa modo skybox com céu padrão | cena.py 203/203 | MEDIDO | Inicio com ambiente Flat 0,2 e céu nulo | P |
| A16 | Skybox (classe 45) ausente na câmera da Inicio → NRE em `cnPlayerCamera.cs:310` | original: 1 Skybox na MainCamera | MEDIDO (ausência) | `case 45` → `AddComponent<Skybox>` | P |
| A17 | 27 materiais com shader embutido do 2.x (Skybox, Skybox_FreeZone, 24 "font material", SwordTrail) perdem faces e `_Tint` | misc.py | MEDIDO | mapear para `Skybox/6 Sided` e `GUI/Text Shader` | P |
| A18 | GUILayer e FlareLayer na MainCamera | Compat/GUITexture.cs | NÃO MEDIDO | ignorar GUILayer; recriar FlareLayer | P |
| A19 | RenderTexture "Dexter_Hologram" 512² sem conversor | câmeras do sharedassets0 | NÃO MEDIDO | criar e ligar | P |
| A20 | Eventos de animação perdidos: 0 em 1.915 clipes; nos 8.291 clipes do original inteiro: `end` 7.385, `sound` 4.746, `particle` 318 (P01 conta só os 1.915 clipes convertidos) | `ClipeDe` (`S5Tile.cs:362-380`); `AnimationEventHandler.cs:651` | MEDIDO | `AnimationUtility.SetAnimationEvents` com `Clip25.Events` | P |
| A21 | Curvas de material da animação perdidas (593 clipes) | `m_FloatCurves: []`; `ClipCurves.BuildFloats` sem chamador | MEDIDO | chamar `BuildFloats` | P |
| A22 | "Textura não resolvida 3313" conta slot vazio, não falta de dado (0 com arquivo ausente) | tex.py; `S5Tile.cs:138` | MEDIDO | separar o contador | P |
| A23 | 3 malhas apontam para "unity default resources" | misc.py | MEDIDO | mapear as 3 malhas embutidas | P |
| A24 | 82.868 MeshFilter sem renderizador descartados | 2 tiles | NÃO MEDIDO | conferir depois de A02 | P |
| A25 | Sensibilidade do mouse 0,03 x 0,1 | InputManager | MEDIDO | igualar | P |
| A26 | 42 de 181 resourceFiles convertidos; faltam 132 DongResources, World_shared_part1–5, Nano, PastMusic | comm | MEDIDO | `FF_BUNDLES` completa | G |
| A27 | 38 de 170 cenas-tile em bundle; 32 tiles dependem de 36 bundles ausentes | ls; misc.py | MEDIDO | `FF_TILES` com os 170; 32 dependem do RM | M |
| A28 | Áudio Ogg completo nos 42 bundles; falta o dos 139 restantes | misc.py | MEDIDO | A26 | – |
| A29 | Classes 7, 29, 31, 35, 46, 63, 127: objetos de 0 bytes | — | MEDIDO | nada a migrar | – |
| A30 | Nome da textura convertida segue o caminho do arquivo (minúsculas e sufixo `.asset`), não o `m_Name` original: 27 de 30 materiais da amostra divergem. O jogo usa o nome em `AnimationEventHandler.cs:582` (`Contains("face")`) | `tests/bench/2026-11-17-rodada-145544/amostra.txt` | MEDIDO (achado do U01, 2026-11-17) | arquivo da textura com o nome original; o caminho original continua como nome de carga | P |

Ordem: A01 e A02 → A05, A20, A21 → A16, A17 → reconversão dos 170 (A04) → A26, A27 → A13, A14.

## Provado

Configurações de tempo, física, tags e camadas. Caminho por bundle (42): 21.613 assets, 0 sem asset; texturas 9.518/9.518; áudio 4.467/4.467; scripts 4.288/4.288; peles 1.069; materiais com shader original 3.673/3.675; partículas 682/682. Map_12_03: 1.545/1.545 malhas e 1.573 slots de material, 0 nulos. 170 TerrainData e TerrainCollider. 168 de 188 shaders. 0 referências para arquivo ausente nos 170 tiles.

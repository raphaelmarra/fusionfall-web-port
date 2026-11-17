# Inventário — personagens, conteúdo animado, tutorial e tabelas (subagente, 2026-11-17)

Só leitura.

| ID | Item | Falta ou está errado | Evidência | Estado | Como resolver | Esf. |
|---|---|---|---|---|---|---|
| P01 | Eventos de animação | `ClipeDe` grava só curvas de Transform; nos 1.915 clipes convertidos (42 bundles), 1.522 perdem 2.556 eventos (`end` 1.523, `sound` 781, `particle` 56, `tag_p` 55, `attacksound` 21, `emote_face_*` 31). `end` chama `pEndAnimation`, que encadeia animações de avatar, NPC e nano | `S5Tile.cs:362-381`; `AnimationEventHandler.cs:592-656` | MEDIDO | copiar `Clip25.Events` com `AnimationUtility.SetAnimationEvents` | P |
| P02 | Curvas de material (277 clipes) | `ClipeDe` não chama `BuildFloats` | `ClipCurves.cs:30` | MEDIDO | chamar `BuildFloats` em `typeof(Renderer)` | P |
| P03 | Avatar por peças | estático provado no 12_03; animação andando e aditivas `height`/`shape` não vistas | `no-mundo.jpg` | MEDIDO (estático) | provar o movimento | P |
| P04 | Troca de roupa | 7 malhas e 15 texturas de item ausentes também no original | itens.py | MEDIDO | não precisa | P |
| P05 | `actor/*.kfm` e `wear/*.nif` | 4 atores, 1.120 peças, ossos preenchidos, malhas legíveis | PorCaminho | MEDIDO | já está | – |
| P06 | Mobs da zona livre | 68 tipos com prefab, 1.261 instâncias; nenhum visto no navegador | zonalivre.py | MEDIDO (existência) | provar | M |
| P07 | NPCs da zona livre | 156 tipos com prefab; 58 humanos montados por `HNPCLook` | `NpcMoveController.cs:186-333` | MEDIDO / HIPÓTESE | provar | M |
| P08 | Nanos | 4 de 40 modelos convertidos; 36 em `Nano.resourceFile` | `ResourceLocator.cs:76-160` | MEDIDO | converter Nano | M |
| P09 | Veículos | 11 convertidos | cat.py | MEDIDO (existência) | provar | P |
| P10 | Shaders toon e skin no build | caem em Legacy/Transparent/Diffuse | m1-mundo | MEDIDO | ver C03/C04 | M |
| P11 | "pele sem malha 4" e "malha não resolvida 14" | vazios no original ou preenchidos em execução | malhas.py | MEDIDO | não é defeito | – |
| P12 | 22 materiais sem textura já no original | `mob_bat`, `Skybox_FreeZone`, `ffWater` | main_vazio.py | MEDIDO | conferir se aparecer branco | P |
| P13 | Tabelas xdt | linhas conferem com o xdt.json do servidor; campos não conferidos | YAML | MEDIDO (parcial) | conferir campos por script | P |
| P14 | guixdtdatas e CachingManifest | 556 entradas; 351 nomes | f1-4a | MEDIDO | já está | – |
| P15 | Tutorial ponta a ponta | nunca rodou | — | NÃO MEDIDO | provar | G |

## "Textura não resolvida 3313"

Não é defeito. São slots já nulos no original (2.406) mais o `_MainTex` contado duas vezes em `MaterialDe` (910). 2.261 são da CharacterSelection (peças de roupa), cujas texturas o código põe em execução (`ActorSkinCombiner.cs:112-126`). Correção só do contador (P).

## Tutorial

Entra com `TutorialFlag == 0` → `cnDexterShipEventScene` → `InitTutorial`; servidor virtual do cliente (`cnVirtualServer.cs:181-665`) responde localmente; jogador na posição (547, −105,4, 655); o tile Map_01_01 é dedução, sem o nome no código (HIPÓTESE, conferência de 17/11). Capítulos: movimento e pulo, combate (mobs 2674, 2897, 2675), minimapa, conversa e missão 2250, infecção e nano 1, warp e missão 2254, poder do nano, `ExitTutorial` (`REQ_SAVE_CHAR_TUTOR` + `CHAR_SELECT`; servidor grava `TutorialFlag=1`).

Convertido (existência): sons 102/102, músicas 10/10, figuras 13/13, prefabs de NPC e mob 29/29, efeitos 5/5, tile Map_01_01, missões, armas e nano 1 no xdt.

Falta ou não medido: eventos de animação (P01) — cinemáticas que esperam `end` param; janelas do HUD procuradas por `FindObjectOfType`; textos do `TextManager`; sessão de login viva durante o tutorial (`REP_LIVE_CHECK` a cada 32 s, `CNLoginServer.cpp:635`) — primeiro risco a provar.

## Provado

Avatar vestido e andando no 12_03; tela de login; criação e shard pelo arnês; peles e clipes convertidos (ressalva P01, P02).

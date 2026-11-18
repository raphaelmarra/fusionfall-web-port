# Sistemas e efeitos sem prova (2026-11-18)

Lista gerada por um agente só de leitura a partir do código (client/Assets/Scripts, Plugins e Compat), dos contadores da rodada 130544 e dos arquivos de resultado. Estados:

- **provado:** captura ou pacote registrado num arquivo de resultado.
- **sem prova:** o item ainda não tem nenhuma prova.
- **stub:** o código só guarda o valor e não tem efeito.
- **trocado:** o comportamento difere do original.

## Visível ao jogador, por impacto

| # | Item | Estado | Evidência |
|---|---|---|---|
| 1 | Estrada e calçada do terreno (`mode 1`) | sem prova (defeito aberto) | `tests/bench/2026-11-18-terreno/medicoes.md` |
| 2 | Grama de detalhe (88 terrenos) | removido | `S5Tile.cs`, `Terreno`: sem `detailPrototypes` |
| 3 | Ajustes do Terrain (150, 20, 80) | trocado | `medicoes.md` |
| 4 | Brilho (`GlowEffect` na câmera) | sem prova visual | `cnPlayerCamera.cs:156,330` |
| 5 | 682 partículas | sem prova | convertidas 682/682; nunca vistas |
| 6 | `ParticleRenderer.widthCurve`/`heightCurve`/`uvTiles` | stub | `Compat/ParticleRenderer.cs` |
| 7 | Rotação de textura e `_FatFactor` | removido | `naoresolvidos.md` |
| 8 | Eventos de animação (som, partícula, fim): 12.827 | sem prova | `AnimationEventHandler.cs:592,609,651` |
| 9 | Rastro da espada (shader interno 200) | trocado | `progress.md` |
| 10 | Céu (Skybox com shader embutido do 2.x) | sem prova visual | `S5Tile.cs:666-669` |
| 11 | Holograma do Dexter (`RenderTexture` da câmera) | sem prova; `m_TargetTexture` não é lido | `S5Tile.cs:609-620` |
| 12 | Sombra dos personagens | trocado (`GetSubMesh` aproximado, `LightmapsDeTerreno` sem escritor) | `Compat25.cs:171,226` |
| 13 | Câmera: órbita e zoom | sem prova | o robô não arrasta |
| 14 | Música por zona e som de ambiente | sem prova | `MusicController.cs:185-189` |
| 15 | Som 3D e volume | trocado (aproximação) | `Compat25.cs:252,262` |
| 16 | Carga síncrona de asset | trocado (aproximação) | `Compat25.cs:123` |
| 17 | `Thread.Sleep` não espera no WebGL | trocado | `cnGUINanocom.cs:2230…`, `CnLoginMode.cs:916`, `GameFrame.cs:1034` |
| 18 | Mapa grande | sem prova | — |
| 19 | `ExternalCall` (página inicial, saída, pagamento) | trocado (só registra no console) | J22 |
| 20 | `link.xml` ausente; `SendMessage("SetAvatar", null)` | risco aberto | C32 |
| 21 | Modelos da zona paga | sem prova | aguarda o perfil completo |

## Sistemas da jornada

**Provados:** login, entrada no mundo, movimento, combate, morte, ressurreição, aquisição e escolha de nano, comandos pelo chat e aviso de e-mail.

**Sem prova:**
- criação de personagem pela tela;
- tutorial;
- pulo, jumppad e zipline;
- invocar nano e usar poder;
- missões e fala com NPC;
- vendedor;
- inventário (o painel aparece vazio);
- combinação de itens;
- troca, grupo e amigos;
- envio de e-mail;
- emotes;
- Skyway e SCAMPER;
- warp por NPC;
- corridas;
- ovos e buffs;
- veículos;
- saída e reconexão.

**Aviso:** o servidor não trata `REQ_PC_MISSION_COMPLETE` nem `REQ_PC_TASK_COMPLETE`. Por isso, os comandos `/mission` e `/task` não provam missão. A prova é clicar no NPC e aceitar a missão (`REQ_PC_TASK_START`).

**Sem efeito, sem nada a provar:** efeitos de tela sem uso no jogo (Blur, MotionBlur e outros), `MovieTexture` (o original também não toca vídeo), os 129 `NotSupportedException` de `Reset()` de iterador.

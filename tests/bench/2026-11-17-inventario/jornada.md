# Inventário — jornada do jogador, conteúdo e rede (subagente, 2026-11-17)

Só leitura. Scripts de medição no scratchpad da sessão (ck.py, ck2.py, pk2.py, man.py).

## Achados que mudam o plano

- **Tiles sem scripts:** 0 de 36.049 (`ConverteMundo.cs:48` `LigarScripts = false`; cenas servidas saem desse prefab, `ConversorDeBundles.cs:313-320`). Sem eles: gatilhos Ep* (jumppad 1.067, zipline 277, launcher 68, slope 34, plataforma 1.533), corridas (EpRingTrigger 2.918, EPElementController 6.141, EpSynchronizer 170), EffectEmitterController 2.609, MapAttributeTable 170 (altura de mob, veneno, cura).
- **O tutorial roda para personagem novo:** `TutorialFlag` nasce 0 (`vendor/OpenFusion/sql/tables.sql:31`); `disablefirstuseflag` só afeta avisos (`PlayerManager.cpp:298-304`). `docs/MAPA-DO-CLIENTE.md:102` está errado.
- **"Provados" pelo arnês, não pelas telas:** CHAR_CREATE, SAVE_CHAR_NAME, SAVE_CHAR_TUTOR, PC_ENTER saíram de `client/Assets/S6/F1Mundo.cs:37-78` (tutorial pulado com `iTutorialFlag = 1`).
- **Lista de portabilidade desatualizada:** LOADING_COMPLETE, PC_MOVE, PC_STOP já exercitados no M1 e marcados pendentes.
- **Defeito no gerador:** regex de `scripts/gerar-checklist.py:83-92` corta o "s" final (`ATTACK_NPCs` → `ATTACK_NPC`).

## Sistemas da jornada

| ID | Falta migrar ou provar | Evidência | Estado | Esforço |
|---|---|---|---|---|
| J01 | Login digitado, LOGIN_FAIL, PC_EXIT_DUPLICATE | m1-mundo/cenario.md | MEDIDO | P |
| J02 | Criação e seleção pelas telas originais | F1Mundo.cs:55-69 | MEDIDO | M |
| J03 | Tutorial (cnVirtualServer, cntutorialscript; tiles 00_00–02_02); passo 4e nunca rodou | f1-4a-tutorial sem resultados.md | MEDIDO | G |
| J04 | 132 de 170 tiles faltam no caminho do jogo; tiles sem scripts; 44.989 materiais nulos; UnloadDong não provado | auditoria; DongLoader.cs:1362 | MEDIDO | G |
| J05 | Pulo, jumppad, launcher, zipline, slope, plataforma (7 de 9 pedidos de PlayerMovement.cpp) | contagem dos gatilhos | MEDIDO | M |
| J06 | Combate e mobs (15 pacotes de Combat.cpp); NPC e mob nunca vistos; MapAttributeTable ausente | mobs.json 1.239 livre / 8.577 paga | NÃO MEDIDO | G |
| J07 | Nanos (20 + 3 pacotes) | checklist | MEDIDO | M |
| J08 | Missões (13); `REP_PC_SET_CURRENT_MISSION_ID` sem `case` no cliente | Missions.cpp:455 | MEDIDO | M |
| J09 | Itens, inventário, banco (12) | checklist | MEDIDO | M |
| J10 | Vendedores e combinação (19) | checklist | MEDIDO | M |
| J11 | Troca (22) | checklist | MEDIDO | M |
| J12 | Grupo (13) | checklist | MEDIDO | P |
| J13 | Amigos (21); id 0x7fffffff desconhecido na beta | Defines.hpp:713; Buddies.cpp:116 | MEDIDO | M |
| J14 | Email (18) | checklist | MEDIDO | P |
| J15 | Chat (19); fontes; digitação no WebGL | m1-mundo/resultados.md | MEDIDO | M |
| J16 | Transporte: skyway 35 pontos (4 livre), SCAMPER 10 (2 livre), sliders 64, veículo, warp 294 (38 livre) | xdt.json | MEDIDO | G |
| J17 | Corridas: 8 pacotes; ranking sem resposta do servidor; 32 corridas (5 livre) | m_pInstanceData | MEDIDO | G |
| J18 | Ovos e buffs; 5 ovos na livre, 332 na paga; DOT_HEAL não tratado | eggs.json | MEDIDO | P |
| J19 | Música e som: 3 aproximações; PastMusic falta; desbloqueio de áudio por clique | Compat25.cs:250-268 | MEDIDO | M |
| J20 | Interface: 54 janelas pendentes; minimapa sem `_DecalTex`; NRE da câmera | m1-mundo/resultados.md | MEDIDO | G |
| J21 | Comandos de GM (19) pelo chat; conta é GM | config.ini | MEDIDO | P |
| J22 | Saída e reconexão; PageOut/HomePage/PayPage só no console | webgl-login/index.html:12 | MEDIDO | P |

## Cobertura de conteúdo

| Fase | Grupos | Arquivos | Servidos |
|---|---|---|---|
| Login, criação e seleção | CharacterCreation, CharacterSelection | 6 | 6 |
| Tutorial | Tutorial (+ 9 tiles 00_00–02_02) | 12 | 12 |
| Zona livre | FreeZone, FreeZoneComplete (29 tiles) | 62 | 62 |
| Zona paga | PaidZone (PastMusic, Nano, World_shared_part1–5), PaidZoneComplete (132 tiles) | 271 | 0 |
| Fora do manifesto | main.unity3d, 32 tiles Map_16_12–Map_23_15 | 33 | 0 |

80 de 351 arquivos do manifesto (23%). Os 32 tiles excluídos (`ConverteMundo.cs:28`) são os mesmos que dependem de 36 bundles ausentes; o cliente nunca os pede; 4 warps do xdt (282, 283, 286, 287) apontam para eles (HIPÓTESE: inalcançáveis na beta). Lista diz "pendente", `docs/PENDENCIAS.md` diz "fora do teto": alinhar.

Conteúdo: NPCs 24 / 292 / 2.491; mobs 0 / 1.239 / 8.577; instâncias 18 / 87 e corridas 5 / 27 (livre / paga).

## Rede

503 pacotes; 313 no teto (299 pendentes, 14 provados); 190 fora. O cliente envia 125/125 pedidos e trata 186/188 respostas no teto. 30 pacotes que o cliente envia e o servidor ignora (barraca de rua, canal, NPC_INTERACTION, quick slot, enchant, etc.): provar que a interface não trava (NÃO MEDIDO).

## Provado ponta a ponta

M1 pelas telas: login automático, seleção do personagem existente, shard pela ponte, PC_ENTER_SUCC, LOADING_COMPLETE, avatar no 12_03, PC_MOVE/PC_STOP. Tela de login original completa (f1-4a-login). Pelo arnês: criação, nome, tutor, cifra em 20.000 pacotes. Infra: ponte WebSocket, OpenFusion oficial `a83e331`. Só em dados: partículas, shaders, colisores.

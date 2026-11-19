# Provas no navegador — 2026-11-19

Alvo: porta 23311 (`derived/webgl-rm`, perfil zona livre). Comando base de cada rodada:

```
node robo/robo.mjs --saida tests/bench/2026-11-19-provas-navegador/<rN> --log-servidor run/infra/openfusion.log \
  --acoes tests/bench/2026-11-19-provas-navegador/<acoes>.json --depois 3 --url 'http://127.0.0.1:23311/?auto=1'
```

Prova = captura PNG da rodada ou linha do log do servidor contada no `resumo.txt` da rodada.

## Critérios

Os critérios dos itens 0, 1 e 2 foram escritos depois das rodadas r1 a r5. Os critérios dos itens 3 a 6 foram escritos antes das rodadas deles.

- **0. `/warp` pelo chat:** o `resumo.txt` conta `P_CL2FE_REQ_PC_GOTO` ≥ 1, com X = 588800 e Y = 76800 no log (tile 11_01).
- **1. Grama de detalhe:** com o personagem no gramado do tile 11_01 (496 tufos num raio de 30 m), a captura mostra tufos sobre o gramado.
- **2. Sombra:** nenhuma captura mostra o quadrado preto sob o personagem, e uma captura mostra a mancha escura sob os pés, separada dos pés durante um pulo.
- **3. Partículas e golpe:** depois de `/summon 59 1` (monstro nativo do tile 11_01, `tdata/mobs.json`) e do ataque (tecla Z), o servidor conta `P_CL2FE_REQ_PC_ATTACK_NPCs` ou `PC_COMBAT_BEGIN`, e uma captura mostra um efeito de golpe ou de nano.
- **4. Som:** depois de um clique na página, todo `AudioContext` criado pela página tem `state` = `running`.
- **5. NPC e missão:** depois do clique num NPC, o servidor conta `P_CL2FE_REQ_PC_TASK_START`.
- **6. Inventário:** depois de `/itemN 0 2 1`, o servidor conta `P_CL2FE_REQ_PC_GIVE_ITEM`, e a captura do painel My Stuff mostra o item.

## Resultados

| Item | Resultado | Evidência | Causa provável se falhou |
|---|---|---|---|
| 0. `/warp` pelo chat | passou | r1, r2, r4 e r6: `P_CL2FE_REQ_PC_GOTO` 1 em cada; log com `X: 588800`, `Y: 76800`. r3 (Enter no lugar do SEND): 0 GOTO | Causa medida das falhas anteriores, abaixo |
| 1. Grama de detalhe (23311) | falhou | r4 e r5: gramado do 11_01 sem tufos (`r4-grama/captura-04-vira-a1.png`, `r5-sombra/captura-04-andando.png`). Na 23310, mesmo ponto e mesma câmera, os tufos aparecem (`r6-diag-23310/captura-04-texto.png`; `comparacao-grama-23311-vs-23310.png`) | Bundle `mundo/map_11_01` da 23311 gerado às 19:56, antes do commit f7a20c1 (20:19, extrusão em `tangent`). O shader `BillboardWavingDoublePass` dentro do bundle difere entre as portas: 8.064 bytes (sha256 1a0b74ef…) na 23311 e 8.072 bytes (bfd3a6e4…) na 23310 |
| 2. Sombra ao andar | em parte | Sem quadrado preto nas capturas de r1 a r16. No piso de pedra liso (`r10-npc/captura-03-dialogo-1.png`), o chão entre os pés tem luminância média 55, contra 92 a 100 no chão ao redor (pixels do piso, sem calça, tênis e contorno) | A separação da mancha durante o pulo não foi provada: a câmera sobe com o personagem e muda o enquadramento (`r7-combate-som/captura-02-parado.png` × `captura-03-pulo.png`) |
| 3. Partículas e golpe | falhou (efeito) / passou (protocolo) | r7: `P_CL2FE_REQ_NPC_SUMMON` 1, `P_CL2FE_REQ_PC_ATTACK_NPC` 3, `PC_COMBAT_BEGIN`/`END` 1; monstro "Tech Queen" visível (`r7-combate-som/captura-04-summon.png`) e morto ("You earned 13 Taros", `captura-08-nano-chamado.png`). Tecla 1 chama o nano: `P_CL2FE_REQ_NANO_ACTIVE` 1, Buttercup na tela | Nenhuma captura mostra faísca, rastro de tiro ou efeito de nano. A tecla X (poder do nano) não gerou pacote em r7 nem em r16. Hipóteses: efeito curto demais para capturas a cada 0,1 a 0,4 s; poder do nano precisa de alvo travado; partículas não desenhadas. Na r16 a Computress tapou a câmera |
| 4. Som | passou | r7, ação `avalia`: `window.__roboAudio.map(c=>c.state)` = `["suspended"]` aos 8,7 s (no clique), `["running"]` aos 13,5 s e aos 29,9 s | — |
| 5. NPC e missão | passou | r15: `P_CL2FE_REQ_PC_TASK_START` 1 e `P_CL2FE_REQ_PC_SET_CURRENT_MISSION_ID` 1; log "Mission requested task: 449" (missão 501, Spawn Spree, NPC 2555 Computress). Capturas: diálogo (`r13-npc/captura-12-q5-z.png`), oferta (`r14-missao/captura-03-missao.png`), resposta depois do aceite (`r15-aceita/captura-04-aceitou.png`) | — |
| 6. Inventário (My Stuff) | falhou | r8: `P_CL2FE_REQ_PC_GIVE_ITEM` 1. O painel Equipment aparece esmaecido: dois ícones de item existem, mas ficam sob uma camada azul quase opaca (`r8-item-npc/captura-02-inventario-tecla-i.png`) | Hipótese: o fundo azul da tela de menu é desenhado por cima do painel. O mesmo fundo vazio aparece no SETTINGS (`r5-sombra/captura-05-settings.png`). Não medido no código |

## Item 0 — causa medida do `/warp` que não chegava

Três causas, uma por rodada antiga (`tests/bench/2026-11-18-terreno/`):

1. **Tela "Select a power" aberta** (`robo-centro`, `robo-rm`). Depois de `/nano N`, a tela de escolha de poder fica na frente e o chat não envia. Captura: `robo-centro/captura-03-centro-13-02.png`. Correção do roteiro: clicar em SELECT [829,256] antes do chat, como fez a `robo-centro2`, que passou.
2. **Enter no lugar do SEND** (`robo-grama-11-01b`). Medido hoje na r3: o Enter não envia o texto do chat (0 GOTO; o texto fica na caixa, `r3-grama/captura-02-enviou.png`). O clique em SEND [307,625] envia (r1, r2, r4).
3. **Rodadas na 23310 com SEND** (`robo-correcao`, `robo-grama`, `robo-grama2`, `robo-grama-11-01`): falharam à noite. Hoje o mesmo roteiro passa na 23310 (r6: 1 GOTO). As capturas antigas mostram uma janela "Clear / Close" no centro da tela, que não aparece hoje. Hipótese, não provada: o build da 23310 daquela hora (outra versão) abria essa janela e ela tomava o clique.

Roteiro corrigido (sem mudança no robô): `Enter` → `texto` → clique em SEND → clique no X do menu [912,137]. Sem o X, o menu fica aberto e as teclas W, A e S vão para a caixa do chat (r2: o chat mostra "aaaw" e o servidor não recebe `PC_MOVE`). Com o X, a r4 tem 18 `P_CL2FE_REQ_PC_MOVE`.

## Como cada prova foi feita

- **Teclas do jogo** (`client/Assets/Plugins/FusionFall/ConfigurableInput.cs`): Z = atacar e usar alvo, X = poder do nano, 1 = chamar o nano 1, I = inventário, Q e E = girar, Espaço = pular.
- **Mira:** o ponteiro fica travado no centro. Para falar com um NPC ou atacar, o NPC fica sob a mira e o robô aperta Z. O clique do mouse no NPC não abre o diálogo (r10).
- **Ida ao NPC:** `/goto 6304 1883 -50` leva a 3,7 m da Computress (NPC 2555, `run/openfusion/tdata/NPCs.json`). A posição sai de `vendor/OpenFusion/tdata/xdt.json`: tarefa inicial de nível 1 sem pré-requisito.
- **Som:** o robô ganhou a ação `{"avalia":"<expressão>"}` e o gancho `window.__roboAudio`, que guarda cada `AudioContext` criado pela página (`robo/robo.mjs`).
- **Monstro:** o tipo 59 vem de `run/openfusion/tdata/mobs.json`; ele tem 3 pontos de nascimento a menos de 30 m do centro do tile 11_01.

## Observações fora do escopo

- O painel SETTINGS abre vazio, só com o fundo azul (`r5-sombra/captura-05-settings.png`).

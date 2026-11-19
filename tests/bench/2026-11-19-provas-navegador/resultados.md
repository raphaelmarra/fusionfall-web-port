# Provas no navegador — 2026-11-19

Alvo: porta 23311 (`derived/webgl-rm`, build de lançamento, perfil zona livre). As rodadas r6 e r18 a r21 usam a porta 23310 (`derived/webgl-trabalho`, Development Build) só para isolar causas.

Comando base de cada rodada:

```
node robo/robo.mjs --saida tests/bench/2026-11-19-provas-navegador/<rN> --log-servidor run/infra/openfusion.log \
  --acoes tests/bench/2026-11-19-provas-navegador/<acoes>.json --depois 3 --url 'http://127.0.0.1:23311/?auto=1'
```

Prova = captura PNG da rodada ou linha do log do servidor contada no `resumo.txt` da rodada. A saída do robô de cada rodada está em `<rN>.txt`.

## Critérios

Os critérios dos itens 0, 1 e 2 foram escritos depois das rodadas r1 a r5. Os critérios dos itens 3 a 6 foram escritos antes das rodadas deles.

- **0. `/warp` pelo chat:** o `resumo.txt` conta `P_CL2FE_REQ_PC_GOTO` ≥ 1, com X = 588800 e Y = 76800 no log (tile 11_01).
- **1. Grama de detalhe:** com o personagem no gramado do tile 11_01 (496 tufos num raio de 30 m), a captura mostra tufos sobre o gramado.
- **2. Sombra:** nenhuma captura mostra o quadrado preto sob o personagem, e uma captura mostra a mancha escura sob os pés, separada dos pés durante um pulo.
- **3. Partículas e golpe:** depois de `/summon 59 1` (monstro nativo do tile 11_01) e do ataque (tecla Z), o servidor conta `P_CL2FE_REQ_PC_ATTACK_NPC` ou `PC_COMBAT_BEGIN`, e uma captura mostra um efeito de golpe ou de nano.
- **4. Som:** depois de um clique na página, todo `AudioContext` criado pela página tem `state` = `running`.
- **5. NPC e missão:** depois de falar com um NPC, o servidor conta `P_CL2FE_REQ_PC_TASK_START`.
- **6. Inventário:** depois de `/itemN 0 2 1`, o servidor conta `P_CL2FE_REQ_PC_GIVE_ITEM`, e a captura do painel My Stuff mostra o item.

## Resultados

| Item | Resultado | Evidência | Causa provável se falhou |
|---|---|---|---|
| 0. `/warp` pelo chat | passou | 23311: r1, r2, r4 e r17 com `P_CL2FE_REQ_PC_GOTO` 1 e `X: 588800`, `Y: 76800` no log. 23310 sem a janela de erros: r6 com 1 GOTO | Causa medida das falhas, abaixo |
| 1. Grama de detalhe (23311) | falhou | r4 e r5: gramado do 11_01 sem tufos (`r4-grama/captura-04-vira-a1.png`, `r5-sombra/captura-04-andando.png`). Na 23310, no mesmo ponto e com a mesma câmera, os tufos aparecem (`r6-diag-23310/captura-04-texto.png`; `comparacao-grama-23311-vs-23310.png`) | O bundle `mundo/map_11_01` da 23311 é das 19:56, antes do commit f7a20c1 (20:19, extrusão do billboard em `tangent`). O shader `BillboardWavingDoublePass` dentro do bundle difere entre as portas: 8.064 bytes (sha256 1a0b74ef…) na 23311 e 8.072 bytes (bfd3a6e4…) na 23310. Os dados da grama são iguais ao original nas duas: 12.384 tufos no tile |
| 2. Sombra ao andar | em parte | Sem quadrado preto nas capturas lidas em tamanho real logo depois de andar ou pular: `r4-grama` 03, 04 e 06; `r5-sombra` 02, 03 e 04; `r7-combate-som` 02 e 03 (recorte dos pés); `r10-npc` 03. No piso de pedra liso (`r10-npc/captura-03-dialogo-1.png`), o chão entre os pés tem luminância média 55, contra 92 a 100 no chão ao redor (só pixels do piso, sem calça, tênis e contorno) | A separação da mancha durante o pulo não foi provada: a câmera sobe com o personagem e muda o enquadramento (`r7-combate-som/captura-02-parado.png` × `captura-03-pulo.png`) |
| 3. Partículas e golpe | falhou no efeito; passou no protocolo | r17: `NPC_SUMMON` 1, `PC_ATTACK_NPC` 4, `PC_COMBAT_BEGIN` 1, `NANO_ACTIVE` 1 e `NANO_SKILL_USE` 1 (poder Miss Fire). Monstro Tech Queen visível (`r17-particulas/captura-03-summon.png`). r7: monstro morto ("You earned 13 Taros", `r7-combate-som/captura-08-nano-chamado.png`) | Nenhuma das 9 capturas tiradas de 0,1 a 0,4 s depois de X e de Z mostra faísca, tiro ou efeito de atordoamento (`r17-particulas/captura-04` a `captura-12`). Causa não medida. Hipóteses: o efeito acaba antes da captura; as partículas não são desenhadas |
| 4. Som | passou | r7, ação `avalia` (`r7-combate-som.txt` e `r7-combate-som/relatorio.json` → `meta.acoes`): `window.__roboAudio.map(c=>c.state)` = `["suspended"]` aos 8,7 s, no instante do clique; `["running"]` aos 13,5 s e aos 29,9 s | — |
| 5. NPC e missão | passou | r15: `P_CL2FE_REQ_PC_TASK_START` 1 e `P_CL2FE_REQ_PC_SET_CURRENT_MISSION_ID` 1; log "Mission requested task: 449" (missão 501, Spawn Spree, NPC 2555 Computress). Capturas: diálogo (`r13-npc/captura-12-q5-z.png`), oferta (`r14-missao/captura-03-missao.png`), resposta depois do aceite (`r15-aceita/captura-04-aceitou.png`) | — |
| 6. Inventário (My Stuff) | falhou | r8: `P_CL2FE_REQ_PC_GIVE_ITEM` 1. O painel Equipment aparece esmaecido: dois ícones de item existem, mas ficam sob uma camada azul quase opaca (`r8-item-npc/captura-02-inventario-tecla-i.png`) | Hipótese, não medida no código: o fundo azul da tela de menu é desenhado por cima do painel. O mesmo fundo vazio aparece no SETTINGS (`r5-sombra/captura-05-settings.png`) |

## Item 0 — causa medida do `/warp` que não chegava

As rodadas antigas estão em `tests/bench/2026-11-18-terreno/`. Três bloqueios param o chat; cada um foi visto em captura.

1. **Janela de erros do Development Build (só na 23310).** As rodadas da noite com SEND (`robo-correcao`, `robo-grama`, `robo-grama2`, `robo-grama-11-01`, das 20:07 às 20:14) rodaram na 23310. Todas as capturas delas mostram a janela "Clear / Close" e o erro `Mob/fusion_eduardo.kfm`.
   - Reprodução hoje na 23310: com a janela na tela, o SEND não gera GOTO (r18, segundo `/warp`; r20; r21). Capturas: `r18-23310-dois-warps/captura-03-texto-2.png`, `r20-23310-go/captura-04-antes-send.png`.
   - Sem a janela, o mesmo roteiro gera GOTO na 23310 (r6 e o primeiro `/warp` da r18).
   - A 23311 é build de lançamento e não mostra essa janela. Na 23311, com o mesmo erro do `fusion_eduardo.kfm`, o SEND passa (r1).
   - Não medido: por que a janela toma o clique. O clique em Close fechou a janela uma vez (r19), mas o erro voltou e a janela reabriu (r21).
2. **Tela "Select a power"** (`robo-centro`, `robo-rm`, na 23311). Depois de `/nano N`, a tela de escolha de poder fica na frente e o chat não envia (`robo-centro/captura-03-centro-13-02.png`). Correção do roteiro: clicar em SELECT [829,256] antes do chat, como fez a `robo-centro2`, que passou.
3. **Tela "You have been defeated"** (r19, na 23310): o personagem morreu no 13_02 e a tela bloqueou o chat. Correção do roteiro: clicar em GO [649,364] (r20: `P_CL2FE_REQ_PC_REGEN` 1).

**Enter no lugar do SEND:** na r3 (23311, sem janela de erros), o Enter não enviou o texto: 0 GOTO, e o texto ficou na caixa (`r3-grama/captura-02-enviou.png`). Isso contradiz o comentário do robô e o commit 9df9fee, que dizem que o Enter com `\r` envia. Fica em aberto: evento de tecla do robô ou mudança no jogo. A `robo-grama-11-01b` usou Enter na 23310 com a janela de erros aberta, então a causa dela fica confundida.

**Roteiro que funciona:** `Enter` → `texto` → clique em SEND [307,625] → espera do pouso → clique no X do menu [912,137].

- Sem o X, o menu fica aberto e as teclas W, A e S vão para a caixa do chat (r2: o chat mostra "aaaw" e o servidor não recebe `PC_MOVE`). Com o X, a r4 tem 18 `P_CL2FE_REQ_PC_MOVE`.
- Depois de um `/warp` ou `/goto`, o X precisa vir depois do pouso. Na r9, o X 1 s depois do SEND não fechou o menu; na r13, o X 8 s depois fechou.
- Não houve mudança no robô para o `/warp`.

## Como cada prova foi feita

- **Teclas do jogo** (`client/Assets/Plugins/FusionFall/ConfigurableInput.cs`): Z = atacar e usar alvo, X = poder do nano, 1 = chamar o nano 1, I = inventário, Q e E = girar, Espaço = pular.
- **Falar com NPC:** o alvo é o que está na mira, no centro da tela. Com a Computress na mira, Z abriu o diálogo (r13). O clique do robô sobre o NPC não abriu o diálogo (r10); não foi medido se isso é limite do robô, porque a trava do ponteiro é recusada nas rodadas ("trava do ponteiro recusada: WrongDocumentError").
- **Ida ao NPC:** `/goto 6304 1883 -50` leva a 3,7 m da Computress (NPC 2555, `run/openfusion/tdata/NPCs.json`). A missão vem de `vendor/OpenFusion/tdata/xdt.json`: tarefa inicial de nível 1 sem pré-requisito.
- **Som:** o robô ganhou a ação `{"avalia":"<expressão>"}` e o gancho `window.__roboAudio`, que guarda cada `AudioContext` criado pela página (`robo/robo.mjs`).
- **Monstro:** o tipo 59 vem de `run/openfusion/tdata/mobs.json`; ele tem 3 pontos de nascimento a menos de 30 m do centro do tile 11_01.

## Efeitos colaterais no personagem de teste

As rodadas mudaram o personagem pelo próprio jogo, sem escrita direta no banco:

- missão 501 (Spawn Spree) aceita;
- 2 itens no inventário (`/itemN`), nano Buttercup ativo, Taros e Fusion Matter ganhos;
- posição salva em Peach Creek, depois da ressurreição na r20.

## Observações fora do escopo

- O painel SETTINGS abre vazio, só com o fundo azul (`r5-sombra/captura-05-settings.png`).
- Não foi medido se a correção da água (f91bb9a, 20:23) também falta nos bundles da 23311.

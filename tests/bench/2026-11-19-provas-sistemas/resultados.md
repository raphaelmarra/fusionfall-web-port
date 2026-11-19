# Provas de sistemas no navegador — 2026-11-19

Alvo: porta 23311 (`derived/webgl-rm`, build de lançamento). Conta nova, só deste trabalho: credencial em `~/.credentials/fusionfall-teste2.env` (criada por `node robo/cria-conta.mjs --arquivo ...`; nunca impressa).

Comando base (sessão interativa; cada passo é um `.json` na pasta da fila):

```
node robo/robo.mjs --credencial ~/.credentials/fusionfall-teste2.env --rascunho <pasta própria> \
  --url 'http://127.0.0.1:23311/?auto=1' --log-servidor run/infra/openfusion.log \
  --ate 'console:login aceito' --fila tests/bench/2026-11-19-provas-sistemas/<rN>/fila --saida tests/bench/2026-11-19-provas-sistemas/<rN> --tempo 1500
```

Mudanças no robô (aditivas; sem as opções novas o comportamento fica igual):

- `--credencial <arq.env>`: o robô responde ao pedido de `autologin.json` pelo DevTools (`Fetch.fulfillRequest`), sem mudar `derived/`. A senha nova é apagada do que for gravado. Trava própria; não recusa a rodada por jogador de outra conta.
- `--fila <pasta>`: sessão interativa; cada `*.json` novo é uma lista de ações; o resultado vai para `<nome>.feito`.
- `cria-conta.mjs --arquivo <caminho>`: grava a credencial noutro arquivo e não imprime o login.

Regra de evidência: o log do servidor não identifica o jogador nas linhas de pacote, e outro agente joga ao mesmo tempo. Cada prova junta a linha do log no instante da ação (offset da fila) e uma captura do efeito.

## Critérios (escritos antes de cada item)

- **1. Tutorial:** depois da criação, a captura mostra o cenário do tutorial (tiles `Map_00_0x`) e ao menos uma fala; no fim, o log tem `completed tutorial` para o personagem novo. Se o jogo pular o tutorial, o resultado é "não começa", com a causa medida.
- **2. Criação de personagem:** o log tem `P_CL2LS_REQ_SAVE_CHAR_NAME` (ou `CHECK_CHAR_NAME`) e `P_CL2LS_REQ_CHAR_CREATE` com "Character creation completed"; as capturas mostram a tela de aparência, o nome e o personagem no mundo (`P_CL2FE_REQ_PC_LOADING_COMPLETE` depois da criação).

Critérios dos itens 3 a 9, escritos depois dos itens 1 e 2 e antes das rodadas deles. Dados de `run/openfusion/tdata` (só leitura): nascimento padrão (632032, 187177); vendedores a cerca de 13 m (Power Shopkeeper, tipo 1982, em 642747, 179856); Numbuh 599 (tipo 967, transporte) a 5 m; NPC de warp Time Lab (tipo 1134) a 11 m; veículo Tempest Jetbike = `/itemN 10 4 1` (nível mínimo 10; tipo 10 = tabela de veículos no OpenFusion); ovos de tipo 60 a 64 em `eggs.json`.

- **3. Vendedor:** depois de `/taros 100000` e do clique no vendedor, o log tem `P_CL2FE_REQ_PC_VENDOR_START` e, depois da compra, `P_CL2FE_REQ_PC_VENDOR_ITEM_BUY`; a captura mostra a janela da loja.
- **4. Transporte:** depois de `/registerall`, o log tem `P_CL2FE_REQ_PC_WARP_USE_TRANSPORTATION` ou `P_CL2FE_REQ_PC_WARP_USE_NPC`, e a captura mostra o personagem noutro lugar.
- **5. Emote:** o log tem `P_CL2FE_REQ_PC_AVATAR_EMOTES_CHAT` depois da escolha no menu EMOTE; a captura mostra a animação ou o texto do emote.
- **6. Ovo e buff:** depois de `/egg <tipo>` e do toque no ovo, o log tem `P_CL2FE_REQ_SHINY_PICKUP`; depois de `/buff`, o log tem a resposta do comando e a captura mostra o ícone do efeito.
- **7. Veículo:** depois de `/level 10`, `/itemN 10 4 1` e de equipar, o log tem `P_CL2FE_REQ_PC_VEHICLE_ON`; a captura mostra o personagem no veículo.
- **8. E-mail:** o log tem `P_CL2FE_REQ_PC_SEND_EMAIL` depois do envio pela tela de e-mail.
- **9. Corrida:** o log tem `P_CL2FE_REQ_EP_RACE_START`, se o ponto de largada for achado.

## Resultados

| Item | Resultado | Evidência | Causa provável se falhou |
|---|---|---|---|
| 1. Tutorial | passou em parte | r1: a conta nova começa no tutorial. Cena de abertura com falas do Dexter, da Computress e da Numbuh Five (`r1/captura-06`, `09` a `14`); primeiro passo em Tech Square com a instrução "Move your mouse to the right and find the marker." (`r1/captura-14-intro-f.png`). O tutorial é do cliente: o servidor só recebe `LIVE_CHECK` nesse tempo | O robô não passou do passo do marcador: o passo exige mover a câmera com o mouse (`cntutorialscript.cs`, `CheckPositionScreenCenter`), E não gira (entrada travada pelo passo) e a trava do ponteiro é recusada no headless (`WrongDocumentError`). Esc não abriu a caixa "ExitTutorial" (causa não medida). Na r2 (novo login, tutorial de novo) a tela ficou preta aos 58 s, com 27 `NullReferenceException` e 7.145 `DrawGUITexture: texture is null`; causa não medida |
| 2. Criação de personagem | passou | r1: nome por RANDOM (`captura-03`), aparência mudada para GIRL, cabelo e camisa (`captura-04` e `05`). Log: `P_CL2LS_REQ_CHECK_CHAR_NAME`, `P_CL2LS_REQ_SAVE_CHAR_NAME`, `P_CL2LS_REQ_CHAR_CREATE`, "Character creation completed", PC_UID 3, Gender 2. No mundo: r3, "(GM) Funny Benoitangel [3] has joined!" e `P_CL2FE_REQ_PC_LOADING_COMPLETE` (`r3/captura-02-inicio.png`) | — |
| 3. Vendedor | passou | r3: `P_CL2FE_GM_REQ_PC_SET_VALUE` com PC_ID 3 e SetValue 100000; `P_CL2FE_REQ_PC_VENDOR_START` e `VENDOR_TABLE_UPDATE` (loja do Power Shopkeeper, `captura-06-loja.png`); `P_CL2FE_REQ_PC_VENDOR_ITEM_BUY` depois de BUY; o item aparece no inventário e os Taros caem de 100.000 para 99.000 (`captura-09-comprou.png`) | Arrastar o item para o inventário não compra; a compra é pelo clique no item, quantidade e BUY |
| 4. Transporte | passou | r3: depois de `/registerall`, Numbuh 599 → WARP → Peach Creek Commons → GO NOW: `P_CL2FE_REQ_PC_WARP_USE_TRANSPORTATION`; minimapa "Peach Creek Commons" (`captura-39-warp-lista.png`, `captura-40-apos-transporte.png`). Warp por NPC: KND Training Area → WARP: `P_CL2FE_REQ_PC_WARP_USE_NPC` (`captura-50-iz-dialogo2.png`, `captura-52-warp-npc-b.png`) | — |
| 5. Emote | passou no protocolo | r3: menu EMOTE → Dance → Dance 1, duas vezes: `P_CL2FE_REQ_PC_AVATAR_EMOTES_CHAT` 2 (`captura-21-emote-lista.png`, `captura-26` a `28`) | A animação não fica clara nas capturas: na primeira o ovo tapa o personagem; na segunda a pose muda pouco. Não medido se a dança toca |
| 6. Ovo e buff | passou | r3: `/egg 61` → `P_CL2FE_REQ_SHINY_PICKUP`; o chat mostra "You receive <Run> from Coco's Egg" e o ícone de corrida (`captura-17-ovo2.png`). `/buff 156 60` → o ícone muda para o efeito 156 (`captura-19-buff.png`; o "Run" de 30 s já tinha acabado). O `/buff` não tem pacote próprio no log, só `SEND_FREECHAT_MESSAGE` | O `/egg 60` saiu na posição antiga do servidor (depois do `/goto`) e só foi pego mais tarde, ao andar |
| 7. Veículo | falhou | r3: `/level 10` (HUD mostra LVL 10), `/itemN 10 4 1` → `P_CL2FE_REQ_PC_GIVE_ITEM`; o Tempest Jetbike aparece no inventário (`captura-11-loja2.png`, ficha em `captura-13`). Nenhum `ITEM_MOVE` nem `VEHICLE_ON`; "HOP ON VEHICLE" fica apagado (`captura-37-equipitem.png`) | Arrastar o item (na loja e no MY STUFF, `captura-36`) não gera `ITEM_MOVE`; no MY STUFF o inventário fica sob a camada azul já conhecida. `/equipitem 1` (comando do cliente original) também não gerou pacote. Hipóteses: o arrasto do IMGUI precisa de outro ritmo de eventos do mouse; a camada azul toma o clique |
| 8. E-mail | falhou na entrega; passou no protocolo | r3: SEND MAIL → SEND: `P_CL2FE_REQ_PC_SEND_EMAIL` chega; o servidor responde "Failed to load character [0]" e "FOREIGN KEY constraint failed"; o jogo mostra "Mail Error. 1" (`captura-32-email-enviado.png`) | Causa medida no código: o destinatário vem só da lista de amigos (`EmailMode.cs`, `GetBuddyID`); o texto digitado no campo TO não entra e o `iTo_PCUID` vai 0. Precisa de um amigo; o único outro jogador é o do outro agente, e não o usei |
| 9. Corrida | não achado | r3: entrada na zona KND Training Area (EP 1) pelo warp do NPC; dentro, uma volta de 360° não mostrou o NPC de largada (`captura-54` a `57`). 0 `EP_RACE_START` | O cliente envia `EP_RACE_START` ao falar com o NPC StartEcom (`cnRaceMode.cs`). No `NPCs.json` do servidor, a zona 15 tem 2 "SACT Agent" (tipos 1030 e 1031, em 633297,164903 e 626274,157867); hipótese: um deles é a largada. Nenhum NPC "Secom" está no `NPCs.json` |

## Como chegar ao mundo com a conta nova

O tutorial não terminou pelo robô. O personagem entrou no mundo depois de `node robo/termina-tutorial.mjs --credencial ~/.credentials/fusionfall-teste2.env --pc 3`. O script envia o mesmo `P_CL2LS_REQ_SAVE_CHAR_TUTOR` que o `ExitTutorial` do cliente envia (`cntutorialscript.cs`). Log: "Login Server: Character [3] completed tutorial". O servidor gravou a mudança pelo caminho normal; o banco não foi tocado direto.

## Sessões

- r1: criação e tutorial (sessão interativa, 300 s). r2: novo login, tutorial de novo, tela preta. r3: mundo, itens 3 a 9.
- Saída de cada sessão: `<rN>.txt`; ações e resultados: `<rN>/fila/*.json` e `*.feito`; log da rodada: `<rN>/relatorio.json`.
- A senha não está em nenhum arquivo da pasta (busca no texto e nos `bruto.json.gz`: 0).
- O log do servidor mostra o login da conta nova (o OpenFusion escreve "Welcome <login>"); isso não é editável sem mudar o servidor.

## Medições do coordenador (2026-11-19, manhã)

- **NavMeshSettings (ID 196) removida do build:** sem efeito visto. No build de trabalho (Development Build), que registra as classes que não carregam, as 38 cenas de tile carregaram sem nenhuma mensagem (`2026-11-19-completo/robo-23310` e `2026-11-19-patches/paineis`).
- **Senha recusada no `robo/cria-conta.mjs`:** o OpenFusion exige `[a-zA-Z0-9!@#$%^&*()_+]{8,32}` (`CNLoginServer.cpp:678`), e o `base64url` gerava «-». O gerador passou a usar hexadecimal com 18 caracteres.
- **Tela preta no 2º login do tutorial (r2):** `DrawGUITexture: texture is null` desde 6,4 s, repetido 7.145 vezes, e 27 `NullReferenceException` a partir de 58,5 s. O build de lançamento não traz a pilha. Próximo passo: repetir no build de trabalho com o perfil completo novo e uma conta ainda no tutorial.

## Largada da corrida (medido pelo coordenador, 2026-11-19)

- **Cliente:** `NpcIconMode.cs:1732` abre a largada (`StartSECom` → `cnRaceMode.Type.StartEcom` → `REQ_EP_RACE_START`) quando o NPC tem `m_iNpcType == 13` na tabela de NPCs do xdt. São 43 tipos de NPC, e 32 deles estão no `NPCs.json`.
- **Servidor:** `Racing.cpp:30-34` aceita qualquer NPC que esteja numa instância com `EPData` (instância de corrida).
- **KND Training Area (instância 15):** o tipo 1030 («SACT Agent») tem tipo 13 e fica em (633297, 164903, −5515). O 1031 não é largada.
- **Roteiro para a próxima prova:**
  1. Entrar na KND Training Area pelo NPC de warp.
  2. Usar `/goto 6332 1649 -55`. O cliente multiplica as coordenadas por 100 (`CnGuiChat.cs:2290`).
  3. Clicar no SACT Agent e conferir `REQ_EP_RACE_START` no log do servidor.

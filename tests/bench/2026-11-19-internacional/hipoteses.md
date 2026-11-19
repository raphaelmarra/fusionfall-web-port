# Internacional — por que a conexão do shard cai (2026-11-19)

Servidor: OpenFusion Public - Original (`play.dexlabs.systems`), versão beta-20100104. Registrador de pacotes: `robo/tap-internacional.mjs`. Ele grava só hora, sentido, tipo e tamanho de cada pacote. Do pacote de ataque grava também os ids dos alvos. Ele nunca grava usuário, senha nem chat.

## Fatos medidos

| # | Fato | Fonte |
|---|---|---|
| F1 | Sessão 1: o jogo estourou o teto de memória de 2 GB aos 27 s (`abort("OOM")`). Corrigido com 4 GB. | console do navegador |
| F2 | Sessão 2: o servidor resetou a conexão do shard 24 s depois da entrada. O último ataque do cliente fora ~1,5 s antes. | `tap-internacional-sessao2.jsonl` |
| F3 | Sessão 3: o servidor resetou a conexão 8,2 s depois da entrada. Sequência: ataque (+4,8 s), ataque (+5,8 s), recompensa de item e morte do monstro (+5,9 s), corpo some (+8,0 s), reset (+8,2 s). | `tap-internacional-sessao3.jsonl` |
| F4 | Entre o último pacote do cliente (+5,8 s) e o reset passaram 2,4 s sem nenhum pacote do cliente. O gatilho foi do servidor. | idem |
| F5 | O erro é `ECONNRESET` no lado do servidor (upstream), e o navegador não fechou antes. | idem |
| F6 | Antes de um login duplicado, o OpenFusion manda `REP_PC_EXIT_DUPLICATE` e só depois fecha. Esse pacote não apareceu. | `PlayerManager.cpp:651`, sessão 3 |
| F7 | O tempo limite do OpenFusion é 60 s sem pacote do cliente. A sessão 3 caiu com 2,4 s de silêncio. | `CNShardServer.cpp:68` |
| F8 | O cliente nunca tinha recebido, num teste local, a morte de um monstro com recompensa (`REP_REWARD_ITEM`, evento de item de missão). | `openfusion.log` local |
| F9 | O servidor público e o local têm o mesmo tamanho de pacote de entrada (2.704 bytes), logo falam a mesma versão do protocolo. | registro |

## Hipóteses

| # | Hipótese | A favor | Contra | Teste que a derruba |
|---|---|---|---|---|
| H1 | **Defeito do servidor público no combate ou na morte de monstro** (queda, exceção ou regra de segurança que fecha a conexão). Pode depender do monstro (missão «Defend the Defenders»), dos dados da conta (nível 30, asas, nanos) ou do item de missão. | F2 e F3: os dois resets vieram logo após ataque. F4: o servidor agiu sozinho. | Só 2 amostras. | Lutar com um monstro fora da missão. Jogar a mesma conta no launcher oficial. A sonda mostra se o servidor recusou conexões depois (queda) ou aceitou na hora (só fechou a conexão). |
| H2 | **O nosso cliente manda algo diferente do original no ataque** (por exemplo, tamanho de struct montado diferente no IL2CPP), e uma versão mais nova do servidor derruba por isso. | O porte já teve diferença de `Marshal.SizeOf` (aviso de e-mail). | O servidor respondeu aos dois ataques com sucesso. Entre o último pacote e o reset não houve pacote novo. | O registrador agora decifra os pacotes do cliente e mostra tipo, tamanho e alvos de cada ataque. Comparar com o servidor local. |
| H3 | **Falha do nosso cliente ao processar a recompensa** (inventário e missão têm defeitos conhecidos) deixa o estado inconsistente. | F8: caminho nunca testado. Painéis do inventário têm defeitos abertos. | Não explica o reset do servidor, só um problema paralelo. | Teste local: matar um monstro que dá item e ver o console. |
| H4 | **Rede ou firewall do host público** reseta conexões (limite por IP, proteção contra abuso). | O OpenFusion normal não reseta assim. | Os resets vieram logo após combate, não em tempos aleatórios. | Ficar 2 minutos sem lutar. Se cair, não é combate. Repetir de outra rede. |
| H5 | Instabilidade do servidor (reinício, deploy). | Qualquer queda gera `ECONNRESET`. | Duas quedas seguidas no mesmo ponto. | Mesma sonda e o teste de silêncio. |
| ✗ | Login duplicado | | F6: faltou `EXIT_DUPLICATE`. | — |
| ✗ | Tempo limite de 60 s | | F7. | — |
| ✗ | Memória | | F1 foi outro defeito, já corrigido. | — |

## O que o registrador faz agora

- Decifra os dois sentidos. O cliente cifra com uma chave que recupero do primeiro pacote depois da entrada (texto conhecido, `REQ_PC_LOADING_COMPLETE`). A recuperação acertou 200 de 200 num teste com chaves sorteadas.
- Nos 30 s depois de um reset do servidor, testa as portas 23000 e 23001 a cada 0,4 s e lê o número de jogadores na API pública. Assim se sabe se o servidor caiu.

## Teste A/B para o RM

1. **Silêncio:** entrar, andar um pouco, sem lutar, por 2 minutos. Anotar se cai.
2. **Combate:** depois, lutar com um monstro que não seja da missão. Anotar quando cai.

## Sessão 4 (13h16, já com os dois lados decifrados)

Conexão do shard: aberta às 16:17:01 UTC, fechada pelo servidor 21,3 s depois (`ECONNRESET`).

| Tempo | Evento |
|---|---|
| +0,4 s | `REP_PC_ENTER_SUCC` |
| +13,4 s | `REQ_PC_LOADING_COMPLETE` (o cliente levou 13 s para carregar; 7 `REP_PC_TICK` do servidor nesse tempo, sem problema) |
| +15,7 s | ataque ao NPC 10624 |
| +16,8 s | ataque ao NPC 10624 |
| +17,2 s | `REP_REWARD_ITEM` + `ATTACK_NPCs_SUCC` (1º abate) |
| +19,1 s e +20,1 s | ataques ao NPC 10622; 4 `REQ_PC_MOVE` entre +19,1 s e +20,9 s |
| +20,3 s | `REP_REWARD_ITEM` + `ATTACK_NPCs_SUCC` (2º abate) |
| +21,3 s | reset |

### Fatos novos

- **F10:** o servidor **não caiu**. A API pública contava 2 jogadores 0,8 s depois do reset, e as portas 23000 e 23001 voltaram a aceitar conexão em cerca de 1 s. O servidor fechou só esta conexão. Isso derruba a hipótese de queda ou reinício (H1 em versão queda, H5).
- **F11:** o pacote de 40 bytes `REP_REWARD_ITEM` tem o tamanho da estrutura sem itens (36 bytes + tipo): é só a recompensa de taros e Fusion Matter do abate. O abate em si é normal.
- **F12:** a conexão sobreviveu ao 1º abate e caiu ~1 s depois do 2º. Nas sessões 3 e 4 o reset veio de 1,0 a 2,3 s depois de uma recompensa de abate.
- **F13:** nas sessões 2 e 4 o reset veio ~0,4 s depois de um `REQ_PC_MOVE` do cliente. Na sessão 3 não houve movimento. A correlação com o movimento é fraca.
- **F14:** o anti-cheat de tiro rápido do OpenFusion (`checkRapidFire`, ligado por padrão) fecha a conexão **dentro do tratamento do pacote de ataque**, sem responder. Nenhum reset caiu junto de um ataque, e todos os ataques receberam resposta. Portanto não é ele, a não ser que o servidor público tenha outra regra.
- **F15:** todos os pontos do código do OpenFusion que fecham uma conexão do shard: tempo limite de 60 s, login duplicado, pedido de saída do cliente, erro de leitura ou envio, pacote de entrada inválido, comandos de GM e o anti-cheat acima. Nenhum bate com o horário dos resets.

### Hipóteses agora

| # | Hipótese | Estado |
|---|---|---|
| H1 | Regra ou defeito do **servidor público** ligado ao combate ou à conta (missão «Defend the Defenders», dados da conta de nível 30). O servidor público pode ter código ou configuração que o clone local não tem. | principal |
| H4 | Equipamento de rede no caminho (proteção contra abuso do host, firewall, NAT da rede local). | possível |
| H2 | O nosso cliente manda algo diferente do original. | improvável: os ataques foram aceitos |
| H3 | Falha do nosso cliente na recompensa. | paralela: não explica o reset |
| ✗ | Queda do servidor, login duplicado, tempo limite, memória, anti-cheat de tiro rápido do clone local | descartadas |

### Controles que separam as hipóteses

| Teste | Se não cair | Se cair |
|---|---|---|
| C1: a mesma conta, o mesmo cliente, **em outra rede** (roteador do celular) | rede ou IP (H4) | conta, servidor ou cliente |
| C2: uma **conta nova** (nível 1), o mesmo cliente, a mesma rede | dados da conta ou da missão (H1) | cliente ou servidor (H2, H3, H4) |
| C3: a **mesma conta no launcher oficial** | o nosso cliente (H2, H3) | servidor ou conta (H1) |

O registrador agora também anota a recompensa (taros, Fusion Matter, NPC e tarefa) e cada movimento (hora do cliente, posição, velocidade).

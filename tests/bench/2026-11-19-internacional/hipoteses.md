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

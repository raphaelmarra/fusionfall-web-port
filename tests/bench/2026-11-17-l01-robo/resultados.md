# L01 — resultados do robô de navegador

Cenário: `cenario.md` (escrito antes da primeira rodada). Robô: `robo/robo.mjs`, `robo/cdp.mjs`, `robo/relatorio.mjs`. Sem npm e sem instalação: Chrome 157 do sistema em `--headless=new`, CDP pelo WebSocket nativo do Node v24.21.0.

**Estado: L01 ABERTO.** Nove critérios de dez passaram. O critério 6, a estabilidade do portão com duas rodadas no mundo, não foi provado. O defeito é do jogo: o login cai quando a travada síncrona do carregamento passa da janela de vida do servidor. Ver "Achado".

## Como rodar

```
node robo/robo.mjs --saida tests/bench/<pasta> \
  --log-servidor /private/tmp/claude-501/-Users-rm-Projects-fusionfall/8ec70699-31c5-4ea6-9638-dd214f02ab1f/tasks/b8n031uw7.output \
  [--base <relatorio.json>] [--capturas 30,evento,fim] [--tempo 240] [--depois 20] [URL]
node robo/robo.mjs --comparar <relatorio.json> --base <base.json>     # só compara
node robo/robo.mjs --reagrupar <pasta> [--base <base.json>]            # refaz o relatório do bruto.json.gz
node robo/robo.mjs --ajuda
```

- O veredito do P3 fica em `relatorio.json` → `p3`: `evento_alcancado`, `captura_nao_preta`, `erros_novos`, `passou` e `aviso_conta`.
- Código de saída: 0 quando a rodada termina, 3 quando o robô recusa (jogador no servidor ou outra rodada em curso) e 1 em falha do robô.

## Rodadas

| Rodada | Base | Evento `LOADING_COMPLETE` | Maior travada | Login | Captura não preta | Erros (grupos) | Erros novos |
|---|---|---|---|---|---|---|---|
| sonda | — | — | — | — | WebGL2 `ANGLE Metal Renderer: Apple M5 Pro`, pixel lido 255,128,0 | — | — |
| 1 | — | **sim, aos 50,8 s** | 41,3 s (depois do evento) e 41,0 s (aos 4,1 s) | ficou | sim (claros 0,978; 40.439 cores) | 147 (2) | sem base |
| 2 | rodada 1 | não | perdida | segundo login recusado (código 3) | sim | perdido | perdido |
| 3 | rodada 1 | não | 55,3 s (aos 4,9 s) | caiu | sim (claros 0,529; 44.086 cores) | 0 (0) | 0 |
| 4 | rodada 1 | não | 87,9 s (aos 14,8 s) | caiu; o jogo repetiu o login e caiu de novo | sim (claros 0,529) | 0 (0) | 0 |
| 5 | rodada 1 | não | 65,7 s (aos 4,9 s) | caiu | sim (claros 0,529) | 0 (0) | 0 |
| fluxo-evento | — | evento `console:[pagina] login aceito` aos 5,7 s | 45,2 s (aos 5,7 s) | caiu | sim (3 capturas) | 0 (0) | sem base |
| sem-login | — | `--ate nada`, URL sem `?auto=1`, sem log do servidor | 0,3 s | — | sim (claros 0,936) | 0 (0) | sem base |

Todas as rodadas terminaram com o Chrome fechado, 0 processos do perfil e o perfil apagado. A rodada 2 também, apesar da falha do robô.

### WebGL em headless

A sonda passou na primeira rodada, com o baseline: `--headless=new` sem flag de GPU já usa ANGLE sobre Metal na GPU do Mac. As flags `--use-angle=metal` e `--enable-unsafe-swiftshader` não foram necessárias. Elas ficam no robô como `--gpu metal|swiftshader`.

### Rodada 1 (build atual, sem base): a única que chegou ao mundo

```
Espera: servidor:P_CL2FE_REQ_PC_LOADING_COMPLETE  →  alcançado aos 50.8 s
FPS na rodada inteira: 353 quadros em 92.7 s, FPS mediano 59.9, médio 3.8, máx 41348.4 ms, travadas (>100 ms) 9 somando 84.6 s
Maiores travadas: 41348.4 ms aos 51 s; 40965 ms aos 4.1 s; 633.3 ms aos 50.4 s; 566.7 ms aos 45.5 s; 400 ms aos 2.5 s
Servidor (linhas novas: 21): P_CL2LS 4, P_CL2FE 6, entradas 1, pedidos de login 1 (página enviou 1), recusas de login 0
   P_CL2LS_REP_LIVE_CHECK 2, P_CL2LS_REQ_LOGIN 1, P_CL2LS_REQ_CHAR_SELECT 1
   P_CL2FE_REP_LIVE_CHECK 3, P_CL2FE_REQ_PC_ENTER 1, P_CL2FE_REQ_PC_LOADING_COMPLETE 1, P_CL2FE_REQ_PC_STOP 1
Console: 147 erros em 2 grupos, 4580 avisos em 81 grupos, 4516 logs em 139 grupos
window.ffLog (contagem da página): log 4516 em 139 chaves, warn 4548 em 79 chaves, error 147 em 2 chaves
ERROS:
   146  [46 s] NullReferenceException: Object reference not set to an instance of an object.
          ↳ at cnPlayerCamera.LateUpdate ()
     1  [46 s] Failed preloading shadow texture or shader
          ↳ _003C_003Ec__CompilerGenerated0_MoveNext
AVISOS (os maiores): 3959 fonte ChaletBook-Regular Small; 388 fonte JEFFE___14; 26 AudioContext sem gesto;
   24 fonte JEFFE___16; 15 "Can't Generate Mesh"; dezenas de estilos ausentes em FusionFallCharCreation, HUD e Chat;
   6 WebGL INVALID_ENUM em getInternalformatParameter
Capturas: captura-01-30.png (tela "...LOADING..."); captura "evento" FALHOU (a página travou 41 s logo depois do evento);
   captura-02-fim.png (avatar no 12_03, HUD, minimapa, área magenta e "Development Console")
```

- A contagem do CDP bate com a do `window.ffLog`: 147 erros, 4.548 + 26 + 6 = 4.580 avisos e 4.516 logs. Nada sai duplicado entre `Runtime` e `Log`.
- **O FPS no mundo não foi medido.** A rodada 1 usou o fluxo antigo, e a janela de 20 s caiu dentro da travada de 41 s. O número "na janela" (8 quadros) não vale. O fluxo novo (janela depois de 30 quadros estáveis) nunca chegou ao evento nas rodadas 3 a 5.
- O `rodada-1/saida-comando.txt` mostra a pilha antiga do filtro. O `resumo.txt` e o `relatorio.json` foram refeitos do bruto com o filtro final (`--reagrupar`).

### Rodada 2: falha do robô, corrigida

A página ficou numa caixa de alerta da tela de login (captura dos 30 s) e escreveu cerca de 1.000 mensagens por segundo. Em 240 s foram 232.801 mensagens. O robô guardava cada mensagem como objeto, e o `JSON.stringify` passou do limite de texto do V8. O Chrome fechou e o perfil foi apagado, mas o relatório se perdeu.

Correção: o bruto guarda cada texto distinto uma vez (`textos`), e cada evento vira `[t, fonte, tipo, iTexto, iPilha]`. O relatório é gravado antes do bruto. Prova sintética: 300 mil eventos agrupados em 118 ms, com bruto de 10,1 MB antes do gzip. Rodada 3: 45.494 eventos, 236 textos distintos, 300 KB em gzip.

A rodada 2 é um **segundo modo de falha, sem dados**. A página não estava travada (4.754 mensagens aos 10 s), e o alerta apareceu aos 30 s, antes de 32 s de silêncio serem possíveis. No servidor houve um segundo `P_CL2LS_REQ_LOGIN`, recusado com `Login fail. Error code 3` (`ID_ALREADY_IN_USE`). O log não diz se o segundo login veio do jogo ou de outro cliente. A rodada 4 mostra que o jogo repete o login sozinho.

### Rodadas 3, 4 e 5 (com o robô corrigido, base na rodada 1)

```
rodada 3: NÃO alcançado; P3 passou=false; maior travada 55297.8 ms aos 4.9 s; servidor: REQ_LOGIN 1, Login success, Account [4] disconnected
rodada 4: NÃO alcançado; P3 passou=false; maior travada 87929.8 ms aos 14.8 s; servidor: REQ_LOGIN 2 (página enviou 1), 2 quedas do login
          AVISO: suspeita de outro cliente ou nova tentativa de login do jogo; 1 aviso novo (fonte ChaletBook-Regular, 199x)
rodada 5: NÃO alcançado; P3 passou=false; maior travada 65730.7 ms aos 4.9 s; servidor: REQ_LOGIN 1, Account [4] disconnected
Comparação com a base rodada-1 (3, 4 e 5): 0 erros novos; 2 erros que sumiram (o jogo não chegou ao mundo)
FPS nos últimos 20 s (caixa de alerta): mediano 59.9 nas três rodadas
```

O portão respondeu certo nas três: `passou=false`, porque o evento não chegou.

Na rodada 3, a captura pedida aos 30 s só saiu perto dos 60 s, no fim da travada (mesmos 568.527 bytes da captura "fim"). Nas rodadas 4 e 5, ela se perdeu: o limite de 30 s era menor que a travada. Correção: o limite passou a ser o tempo que resta da rodada, e o relatório grava `pronta_s` além de `aos_s`.

Comparação cruzada (`comparacoes-cruzadas.txt`): rodada 5 contra a 3 e a 3 contra a 5 dão 0 erros novos, 0 avisos novos e 0 erros que sumiram. A rodada 4 contra a 3 dá 1 aviso novo (fonte `ChaletBook-Regular`, da tela a que o jogo chegou depois de repetir o login). A normalização é estável entre rodadas do mesmo caminho. Para o caminho que chega ao mundo, com os 147 erros, só existe a rodada 1.

### Prova do fluxo depois do evento (`rodada-fluxo-evento/`)

Como nenhuma rodada chegou ao mundo depois da correção, o fluxo novo foi provado com um evento de console no início da travada: `--ate "console:[pagina] login aceito" --tempo 180`.

```
[   6.0 s] evento alcançado: console:[pagina] login aceito
[  51.1 s] captura 30 (pedida aos 30.1 s): captura-01-30.png (não preta=true)
[  51.4 s] página estável 45.7 s depois do evento; medindo 20 s
[  51.7 s] captura evento (pedida aos 51.4 s): captura-02-evento.png (não preta=true)
[  71.9 s] captura fim (pedida aos 71.6 s): captura-03-fim.png (não preta=true)
FPS na janela 51.4–71.6 s (depois que a página ficou estável): 1181 quadros em 20.2 s, FPS mediano 59.9, médio 58.3, p95 16.8 ms, máx 66.7 ms, travadas 0
Maiores travadas: 45164.8 ms aos 5.7 s; ...
```

O resultado passa nos quatro pontos. A página ficou estável depois da travada (45,2 s de travada e 45,7 s até ficar estável). A captura "evento" foi gravada. A janela tem 20,2 s de quadros, sem a travada dentro. A captura dos 30 s não se perdeu. A janela mede a caixa de alerta, não o mundo.

### Caminhos sem login (`testes-recusa/saida.txt`, `rodada-sem-login/`)

- Log com `1 players`: o robô recusa com código 3 e não abre o Chrome.
- Trava com pid vivo: o robô recusa com código 3.
- Sem `--saida`: código 1 com a ajuda.
- URL por argumento (`http://127.0.0.1:23305/`, sem login), `--ate nada --tempo 20 --depois 10`, sem `--log-servidor`: código 0, 2 capturas não pretas, FPS mediano 29,9 na janela, Chrome fechado e perfil apagado.

## Achado para a fila de defeitos (não é do L01)

O login cai quando a travada síncrona do carregamento passa da janela de vida do servidor de login.

- **Fonte:** `CNLoginServer::onStep` confere a cada 16 s e derruba a sessão sem resposta por mais de 32 s (`vendor/OpenFusion/src/servers/CNLoginServer.cpp:625-641`). A sessão cai entre 32 e 48 s de silêncio.
- **Rodada 1:** travada de 41,0 s (dos 4,1 s aos 45 s), dentro da faixa. A sessão sobreviveu. `Play` aos 45,2 s e shard aberto aos 45,3 s.
- **Rodada fluxo-evento:** travada de 45,2 s, dentro da faixa de 32 a 48 s. O login caiu também.
- **Rodadas 3, 4 e 5:** travadas de 55,3 s, 87,9 s e 65,7 s, acima de 48 s. O servidor registrou `Account [4] disconnected` durante a travada, sem `CHAR_SELECT`.
- **Rodada 3, o que o cliente disse no fim da travada (60,2 s):** a página entrou na seleção de personagem (estilos de `FusionFallCharCreation`) e mandou `[pagina] Play` a cada 3 s até os 231,8 s. O servidor nunca recebeu `CHAR_SELECT`, porque a sessão de login já tinha caído.
- **Carga da máquina:** carga média de 4,8 a 11 nas rodadas 3 a 5, com um Unity de outra sessão a cerca de 100% de CPU. A travada mais longa (87,9 s) veio com a menor carga medida (4,84). A carga sozinha não explica a variação.

Estado: hipótese apoiada por cinco rodadas, sem prova de causa da variação. A travada é a carga síncrona já registrada no M1 (M5). Falta a refutação: uma rodada com travada abaixo de 32 s, ou a carga assíncrona.

## Critérios do cenário

| # | Critério | Resultado | Evidência |
|---|---|---|---|
| 1 | `--ajuda` e sem npm | PASSOU | `node robo/robo.mjs --ajuda`; só módulos `node:` nos imports |
| 2 | Chega ao mundo (`LOADING_COMPLETE`) | PASSOU na rodada 1 | aos 50,8 s; rodadas 3 a 5 não chegaram (achado acima) |
| 3 | Captura gravada e não preta | PASSOU | rodada 1: claros 0,978, 40.439 cores; rodadas 3 a 5: 0,529, 44.086 cores |
| 4 | Relatório com erros agrupados, avisos, pacotes, FPS, travadas e capturas | PASSOU | `rodada-1/relatorio.json`, `rodada-1/resumo.txt` |
| 5 | Contagem de pacotes bate com a independente | PASSOU | `tail -c +6654 \| head -n 21` + `grep -c`: P_CL2LS 4, P_CL2FE 6, LOADING_COMPLETE 1, joined 1 |
| 6 | Duas rodadas no mundo dão 0 erro novo | **NÃO PROVADO** | rodada 2 perdida (defeito do robô); rodadas 3, 4 e 5 não chegaram ao mundo (defeito do login). Limite de duas tentativas depois da correção atingido. Evidência parcial: rodadas 3 e 5, no mesmo caminho, dão 0 erro novo e 0 aviso novo nos dois sentidos |
| 7 | Base sem um grupo acusa só esse grupo | PASSOU | `--comparar` contra a base sem "Failed preloading": `1 erros novos ... NOVO 1x Failed preloading shadow texture or shader`; contra si mesma: 0 |
| 8 | Chrome fechado e perfil apagado | PASSOU | `pgrep -f robo-perfil`: nada; 0 pastas `robo-perfil-*` no rascunho; `perfilApagado: true` em todas as rodadas |
| 9 | Serviços escutando depois das rodadas | PASSOU | `lsof`: 23100, 23101, 23200, 23201 e 23305 |
| 10 | Senha 0 vezes na saída | PASSOU | 0 em toda a pasta, com os brutos descompactados. O jogo imprime a senha no console 2 vezes por rodada; o robô troca o valor por `[senha]` antes de guardar |

## Mudanças no robô durante o pacote

1. **Pilha útil:** o filtro pula os quadros do motor (`DebugLogHandler`, `dynCall_`, `invoke_`, `il2cpp::`, `SetupCoroutine`) e tira o hash IL2CPP do nome.
2. **Janela de FPS depois do evento:** o robô espera 30 quadros seguidos abaixo de 100 ms. Só então tira a captura "evento" e mede a janela. Um simples "responder" não basta: na rodada 1 há um quadro aos 51,00 s, entre o evento (50,82 s) e a travada (51,03 s).
3. **Capturas por tempo numa fila:** elas não seguram a leitura do log do servidor.
4. **Bruto compacto:** o relatório é gravado antes do bruto (rodada 2).
5. **Captura por tempo:** o limite é o tempo que resta da rodada, e o relatório grava quando a imagem saiu (`pronta_s`).
6. **Suspeita de outro cliente é só aviso** (`p3.aviso_conta`), fora do `passou`. O jogo repete o login sozinho depois de uma queda (rodada 4), e o log sozinho não separa os dois casos. Para impedir duas rodadas ao mesmo tempo, o robô usa uma trava no rascunho e recusa a rodada se a última linha `N players` do log não for 0.

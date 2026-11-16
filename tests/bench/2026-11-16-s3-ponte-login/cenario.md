# S3 — Login pelo navegador através da ponte

Escrito antes da execução (scenario-testbench, componente determinístico, N = 1).

## Pergunta

Uma página no navegador faz login no OpenFusion local (sem alteração) através de uma ponte WebSocket→TCP?

## Montagem

- Servidor: `run/openfusion`, login na porta 23100, `verbosity=3` (log de todos os pacotes).
- Ponte: websockify em `127.0.0.1:23200` → `127.0.0.1:23100`, com `--record` e servindo a página de `robo/`.
- Página: `robo/s3-login.html` com `robo/protocolo.js`. Ela cria uma conta de teste com nome e senha aleatórios (o servidor cria a conta no primeiro login).

## Passa quando (todos)

1. A página recebe `P_LS2CL_REP_LOGIN_SUCC` e mostra o `szID` decifrado igual ao login enviado. Isso só acontece se nenhum byte mudar na ponte, porque a cifra é XOR com troca de bytes.
2. Na mesma sessão, o log do servidor mostra o `P_CL2LS_REQ_LOGIN` recebido, e o arquivo do `--record` mostra os mesmos quadros que a página enviou e recebeu.
3. Depois do login, a página troca para a chave nova (`createNewKey`) e decifra pelo menos um pacote seguinte (ex.: o `LIVE_CHECK` do servidor, a cada 16 s) com tipo válido.
4. `vendor/OpenFusion` continua sem mudança.

## Se falhar

Trocar o websockify pelo websocat ou por uma ponte mínima própria.

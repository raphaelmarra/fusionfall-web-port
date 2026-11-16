# S3 — Resultados (2026-11-16)

**Veredito: PASSOU.** O websockify serve de ponte sem alteração no OpenFusion.

| Critério | Resultado | Evidência |
|---|---|---|
| 1. Login decifrado na página | Passou | Página: `← LS2CL_REP_LOGIN_SUCC (88 bytes)`, `szID igual ao enviado; personagens=0`. Servidor: `received P_CL2LS_REQ_LOGIN`, `New account. Welcome s3… [1]` |
| 2. Mesmos bytes nas duas pontas, na mesma sessão | Passou | O primeiro quadro gravado pela ponte (`captura/sessao.3`) começa com `d8 01 00 00 51 40 72 43 1d 7e 64 23…`, igual ao que a página enviou. `robo/py/ler-gravacao.py` decifra a gravação e lista: `REQ_LOGIN 472`, `LOGIN_SUCC 88` e três pares `REQ_LIVE_CHECK`/`REP_LIVE_CHECK`. Os tipos batem com o log da página e com o do servidor (3 `REP_LIVE_CHECK` recebidos) |
| 3. Chave nova nos dois sentidos | Passou | A página decifrou os `REQ_LIVE_CHECK` com `createNewKey(uiSvrTime, 1, 1)`, e o servidor decifrou as respostas da página com a mesma chave |
| 4. `vendor/OpenFusion` intacto | Passou | `git status --porcelain --ignored` → 0 linhas |

## Montagem usada

- Servidor: `run/openfusion`, login em 23100, `verbosity=3`.
- Ponte: `.venv/bin/websockify --web robo --record <captura> 127.0.0.1:23200 127.0.0.1:23100`.
- Página: `http://127.0.0.1:23200/s3-login.html`, no navegador embutido. Conta de teste com nome e senha aleatórios, criada pelo servidor local no primeiro login. **Correção:** a gravação `captura/sessao.3` contém esse login e essa senha de teste, porque o primeiro pacote usa a chave padrão, que é pública. A conta só existe no banco local de `run/openfusion`. Capturas novas ficam fora do git (`.gitignore`).

## Notas

- Um pacote do cliente sai numa mensagem WebSocket e chega ao TCP numa escrita só. No outro sentido, a página remonta os pacotes pelo prefixo de tamanho (`Remontador` em `robo/protocolo.js`).
- `robo/protocolo.js` roda no navegador e no Node. Ele é a base do robô de protocolo dos testes automáticos.
- Falta o caminho do shard (`/shard`, porta 23101), que entra no Marco 1.

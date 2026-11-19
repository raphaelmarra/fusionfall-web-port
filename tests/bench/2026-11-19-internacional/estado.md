# Servidor internacional — OpenFusion Public - Original (2026-11-19)

Pedido do RM: «eu qro q conecte no internacional».

## Medido

- **Launcher oficial** (`vendor/OpenFusionLauncher/resources/defaults/servers.json`): o servidor «OpenFusion Public - Original» tem a API em `api.dexlabs.systems`.
- **`GET https://api.dexlabs.systems/`** (rota pública, sem conta): `login_address: play.dexlabs.systems:23000`, `game_versions: [ec8063b2-…]`, `secure_apis_enabled: true`, `email_required: false`. A rota `/status` devolveu `player_count: 1`.
- O UUID `ec8063b2-54d4-4ee1-8d9e-381f5babd420` é a **beta-20100104** (`versions/beta-20100104.json`), a mesma versão migrada.
- As portas TCP 23000 e 23001 de `play.dexlabs.systems` aceitam conexão (`nc -z`).
- **Login no OpenFusion** (`CNLoginServer.cpp`): o servidor aceita cookie (campos `szCookie_TEGid`/`szCookie_authid`, se o método COOKIE estiver ligado) ou senha em texto (se o método PASSWORD estiver ligado). Não se sabe quais métodos o servidor público liga.

## Montado

- Pontes websockify só em 127.0.0.1:
  - 23300 → `play.dexlabs.systems:23000`;
  - 23301 → `play.dexlabs.systems:23001`.
  O aperto de mão WebSocket responde 101. Os logs ficam em `run/infra/ponte-int-*.log`.
- Patch `derived/pendente/internacional/aplica.py`: o `FFWebSocket.jslib` lê `window.ffPortas` (porta TCP → porta WebSocket). Sem o mapa, vale a regra antiga (+100). Aplicar com o Unity fechado.

## Falta

1. Aplicar o patch, gerar o build e montar a página `derived/webgl-int` na porta 23312, com `loginInfo.php` = `127.0.0.1:23000`, `ffPortas` = {23000: 23300, 23001: 23301} e sem `autologin`.
2. **O login é do RM**, com a conta dele no servidor público. O agente não digita senha nem cria conta em serviço de terceiros.
3. Conferir a porta do shard que o servidor manda depois do login. A suposição é 23001.

## Página no ar (2026-11-19, 10h25)

- `derived/webgl-int` é uma cópia (APFS) do build publicado na 23311 (perfil completo) com três mudanças:
  - o `framework.js` lê `window.ffPortas`, a mesma regra do patch do jslib;
  - o `index.html` define `ffPortas = {23000: 23300, 23001: 23301}`, sem o `autologin.js`;
  - o `loginInfo.php` vale `127.0.0.1:23000`.
  O `autologin.json` (credencial de teste) foi removido da cópia.
- Servida em http://127.0.0.1:23312/ (`infra.py subir --so paginas --pagina derived/webgl-int:23312`).
- O navegador chega à **tela de login original do jogo** (User Name, Password, Log In).
- Nenhum login de teste foi feito no servidor público: ele pode criar conta automaticamente, e conta em serviço de terceiros é decisão do RM.
- **Próximo:** o RM entra com a conta dele. Os logs `run/infra/ponte-int-login.log` e `ponte-int-shard.log` mostram a conexão. Se o servidor recusar senha direta, a alternativa é o cookie pela API (`/auth`, depois `/cookie`), com os campos TEGid/authid.

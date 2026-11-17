# L02 — resultados

Execução: 2026-11-17, 14:56 a 15:08 (duas rodadas no script). Critérios em `cenario.md`. Saídas completas nos arquivos `saida-*.txt` e `retrato-*.txt` desta pasta.

## Resumo

- **Servidor HTTP** (`tools/infra/servidor.py`): passa nos critérios 1 a 11. Um defeito apareceu e foi corrigido durante o teste (critério 7).
- **Script** (`tools/infra/infra.py`): passa nos critérios 12 a 17 na segunda rodada. Na primeira rodada, o critério 12 falhou e foi corrigido (veja a linha 12).
- **Banco**: `dbsaveinterval=60` gravado. O valor só vale depois de reiniciar o OpenFusion (critérios 18 e 19).
- **Serviços protegidos**: os mesmos PIDs e o mesmo `lstart` antes e depois. O build não mudou (critério 20).
- **Provado:** a ferramenta, na 23310 (servidor direto) e na 23311 (pelo `infra.py`). **Não provado:** subir e parar do OpenFusion e das pontes, o caminho do SIGINT e a troca das páginas em uso para o servidor novo.

## Uso

```sh
# servidor sozinho (porta livre; cache gzip em run/infra/cache-gzip)
python3 -I tools/infra/servidor.py --pasta derived/webgl-login --porta 23310 [--max-age 31536000]

# infraestrutura completa (OpenFusion, 2 pontes e as páginas pedidas)
python3 -I tools/infra/infra.py subir --pagina derived/webgl-login:23305
python3 -I tools/infra/infra.py conferir --pagina 23305
python3 -I tools/infra/infra.py parar

# só uma parte
python3 -I tools/infra/infra.py subir --so paginas --pagina derived/webgl-login:23311 --max-age 0
python3 -I tools/infra/infra.py parar --pagina 23311
python3 -I tools/infra/infra.py conferir --so openfusion,pontes
```

- `subir` não cria processo em porta ocupada. Ele informa "no ar, não gerenciado".
- `parar` só sinaliza um PID que o próprio script gravou em `run/infra/<nome>.json`, e só se a linha de comando conferir. O OpenFusion recebe SIGINT, que fecha o banco (`src/main.cpp:94`), e nunca recebe SIGKILL automático.
- `conferir` testa o OpenFusion por TCP e as pontes por aperto de mão WebSocket (101). Nas páginas, ele faz GET do `index.html` e HEAD de cada arquivo citado, mais `loginInfo.php` e `assetInfo.php`. Ele mostra o dono de cada porta pelo `lsof` e sai com código 1 se houver FALHA.

## Critérios

| # | Critério | Resultado | Prova |
|---|---|---|---|
| 1 | HTTP/1.1, Content-Length, reuso de conexão | PASSA | `saida-servidor-1.txt`: "Re-using existing connection". Exceção: o 304 sai sem Content-Length, como a RFC 9110 permite; o 304 não tem corpo |
| 2 | Tipos | PASSA | wasm `application/wasm`; js `text/javascript`; data, unity3d, resourcefile e sem extensão `application/octet-stream`; json `application/json`; php, txt, manifest `text/plain` |
| 3 | gzip negociado | PASSA | wasm com `gzip, deflate, br`: CE gzip, CL 16.724.823; sem cabeçalho, `gzip;q=0` ou `identity`: CL 88.557.646 sem CE; `fusound` (razão 1,00) sai sem CE |
| 4 | Integridade | PASSA | sha256 igual ao do disco nos 8 arquivos, com e sem `--compressed` (`saida-servidor-2.txt`) |
| 5 | ETag e 304 | PASSA | 304 com ETag e Cache-Control para gzip, identidade, `W/` e lista; ETag da outra variante dá 200; If-Modified-Since dá 304 |
| 6 | Cache-Control | PASSA | `no-cache` em `.html`, `.php`, `.json` e `.txt`; `public, max-age=31536000` no resto |
| 7 | Range | PASSA depois de correção | 206 com `bytes 0-99/88557646` e os mesmos 100 bytes; `-10` dá os 10 últimos. **Defeito:** `bytes=999999999-` deu 200. A causa era a ordem dos testes em `intervalo()`. Depois da correção, a resposta é 416 com `bytes */88557646` (`saida-servidor-3b.txt`) |
| 8 | Caminhos | PASSA | `/bundles/mundo` 301; `/bundles/mundo/` 404; `%2e%2e` e `..` 404; ausente 404; POST 501 |
| 9 | Build intacto | PASSA | listagem do build com o mesmo sha256 (`eace3151…`) antes e depois; cache em `run/infra/cache-gzip/` (171 arquivos, 148 MB) |
| 10 | ETag segue o arquivo | PASSA | cópia no scratchpad: o ETag muda de `e3e7-…-gz` para `e3fc-…-gz`; o ETag antigo dá 200; o arquivo é comprimido de novo (`saida-etag.txt`) |
| 11 | Medição | PASSA | tabela abaixo; Build com gzip 28.630.190 contra o gabarito de 28.630.142 (+48 bytes, 12 de cabeçalho gzip por arquivo) |
| 12 | conferir nos serviços atuais | PASSA na 2ª rodada | **1ª rodada falhou** (`saida-conferir.txt`): código 1, porque o script exigia `loginInfo.php` e `assetInfo.php`, e as páginas 23304 e 23306 (`derived/spike-4a/web`, `derived/webgl-inicio`) não têm esses arquivos. Correção: a ausência vira aviso, e o componente fica OK. **2ª rodada** (`saida-conferir-2.txt`), com o comando exato do critério: OpenFusion 23100 e 23101, pontes 23200 e 23201 (101) e as 3 páginas OK; código 0 |
| 13 | conferir com falha | PASSA | 23312 livre: "Connection refused", código 1 (nas duas rodadas) |
| 14 | subir página 23311 | PASSA | 2ª rodada (`saida-subir-parar-2.txt`), com `--max-age 0`: pid 13586; registro e log em `run/infra/`; `curl -I` mostra `Cache-Control: no-cache` no wasm, o que prova o repasse do `--max-age`; `conferir` OK `[gerenciado]`; o segundo `subir` diz "já rodando" (1 processo antes e depois). 1ª rodada (`saida-subir.txt`): igual, e a pasta inexistente dá FALHA, código 1 |
| 15 | subir em porta ocupada | PASSA | 23305: "no ar, não gerenciado … nada criado"; nenhum registro criado (nas duas rodadas) |
| 16 | parar | PASSA | 23311 parada com SIGTERM ao grupo; a porta fica livre e o registro sai; o log do servidor termina com "parado" (nas duas rodadas) |
| 17 | PID que não confere | PASSA | registro falso apontando para `sleep 300`: FALHA "comando não confere", sem sinal; o `sleep` continua vivo (nas duas rodadas) |
| 18 | config.ini | PASSA | só a linha 28 muda (`240` → `60`); backup `run/infra/config.ini.antes-l02` com o sha256 do retrato inicial (`8a4d30d1…`) |
| 19 | Processo mantido | PASSA | PID 15559 com o `lstart` de 2026-11-16 23:28:43; o `conferir` avisa que o valor só vale depois de reiniciar |
| 20 | Retrato final | PASSA | `retrato-depois.txt` refeito depois da 2ª rodada. O `diff` com o `retrato-antes.txt` mostra só a data e o config.ini. As portas 23310 a 23313 estão livres e nenhum processo de teste está vivo |

## Medição: carga da página (`curl`, `size_download`)

| Arquivo | Sem gzip | Com gzip |
|---|---:|---:|
| index.html | 8.178 | 3.000 |
| TemplateData/style.css | 1.448 | 466 |
| TemplateData/profiler.js | 1.573 | 571 |
| autologin.js | 2.360 | 1.066 |
| Build/webgl-login.loader.js | 58.343 | 15.301 |
| Build/webgl-login.framework.js | 861.525 | 180.099 |
| Build/webgl-login.data | 19.071.285 | 11.709.967 |
| Build/webgl-login.wasm | 88.557.646 | 16.724.823 |
| loginInfo.php, assetInfo.php | 23 | 23 |
| **Total** | **108.562.381** | **28.635.316** |

O ganho é de 73,6 % (3,79 vezes menos bytes). Na carga completa no navegador, com 203 pedidos e os bundles da tela de login, o ganho é de 16,4 %: de 645.016.975 para 538.915.005 bytes. Os bundles `UnityFS` já vêm comprimidos e ganham pouco.

## Navegador (fora dos critérios; mede o B41)

Fonte: `saida-navegador.txt`. Teste no painel de navegador do app (Chromium), em `http://127.0.0.1:23310/`, sem `?auto=1`.

- O navegador manda `Accept-Encoding: gzip, deflate, br, zstd` em http://127.0.0.1. A hipótese do B41 ("Brotli não vem em http local") é falsa para este navegador. Safari e Firefox não foram medidos.
- Os 203 pedidos deram 200: 171 com gzip e 32 sem.
- O Resource Timing confirma o gzip: wasm com 16.724.823 bytes codificados e 88.557.646 decodificados.
- O loader do Unity aceitou o wasm com gzip: `window.ffUnity` foi criado, a barra de carga sumiu e o console teve 0 erros.
- O console teve 18.917 avisos ("Unable to find style …" e outros) da fila N03. Não comparei esses avisos com a página da 23305.

## Pendências

1. **B13 e B14 ainda não valem de ponta a ponta.** Nenhuma página em uso sai do servidor novo: a 23305 continua no `http.server`. A troca exige parar um serviço protegido. Ela entra na mesma janela do item 2: `infra.py subir --pagina derived/webgl-login:23305` depois de parar o `http.server` 94487.
2. **Reiniciar o OpenFusion** para o `dbsaveinterval=60` valer. O processo 15559 não é gerenciado, então o `parar` não age sobre ele. Passos:
   1. Faça backup do `database.db` (regra 4 do contrato).
   2. Mande `kill -INT 15559` e espere a linha "OpenFusion: terminating."
   3. Pare as pontes 15633 e 15712.
   4. Rode `infra.py subir`.
   5. Rode `infra.py conferir`.
   Isso pede uma janela aprovada pelo RM.
3. **subir e parar do OpenFusion e das pontes** não foram testados de verdade, por ordem do pedido. O caminho do SIGINT e a espera de 30 s também não foram testados.
4. **Decisão: max-age longo e nomes sem hash (B16).** Com `max-age=31536000`, o navegador não pede de novo, até o prazo vencer, um wasm, data ou bundle regravado com o mesmo nome. Um F5 comum pode então misturar o build velho com o novo. O ETag não protege nesse caso, porque o navegador não pergunta. Há duas opções:
   - `--max-age 0`: o navegador sempre revalida, e um arquivo igual custa só um 304.
   - Manter o max-age longo só quando a página (U09) puser versão ou hash na URL.

   O `infra.py subir` repassa a escolha com `--max-age N`. O B16 já acontece num caso: o perfil do painel de navegador do app é persistente e guarda o build da origem `127.0.0.1:23310` com prazo de 1 ano. Um teste futuro nessa porta e nesse painel pode receber um arquivo velho.
5. **Brotli e zstd:** o navegador anuncia `br` e `zstd`. A biblioteca padrão não tem Brotli. O Python 3.14 tem `compression.zstd`, um ganho possível depois; não foi medido.
6. **Cache gzip** em `run/infra/cache-gzip/`: 148 MB hoje. Ele cresce com cada build novo e não tem limpeza automática.
7. As páginas da 23304 e da 23306 não têm `loginInfo.php` nem `assetInfo.php`. O `conferir` dá aviso nelas. Não medi se o jogo dessas páginas precisa desses arquivos.
8. **Arquivo fora das pastas permitidas:** o teste de Range gravou `/tmp/h` (cabeçalhos do curl, 352 bytes, 15:00). Eu removi esse arquivo às 15:07.

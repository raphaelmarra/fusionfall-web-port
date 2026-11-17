# L02 — servidor HTTP, script de infraestrutura e gravação do banco

Escrito antes da execução. Pacote determinístico (D) da trilha L. Itens: B13, B14, B41, B42, B46.

## Estudo (medido)

- Hoje as páginas saem do `python3 -m http.server`: HTTP/1.0, sem `Content-Encoding`, sem ETag e sem `Cache-Control` (`curl -I` na 23305). `loginInfo.php` sai como `application/x-httpd-php`.
- Os 4 arquivos de `derived/webgl-login/Build/` somam 108.548.799 bytes: wasm 88.557.646, data 19.071.285, framework 861.525, loader 58.343. Com zlib nível 6 dão 16.724.811 + 11.709.955 + 180.087 + 15.289 = 28.630.142 bytes. Isso confere com o B13 (108,5 MB crus, ≈ 28,6 MB com gzip).
- Bundles `UnityFS` ganham pouco (razão 0,67 a 0,80); `fusound.resourcefile` não ganha nada (razão 1,00).
- O build tem 396 arquivos e 618 MB. `bundles/mundo` é diretório; `bundles/bundles` e os bundles de `bundles/mundo/` não têm extensão.
- O OpenFusion trata só o SIGINT (`src/main.cpp:94`); é o SIGINT que fecha o banco (`Database::close()`). O SIGTERM mata sem fechar o banco.
- `dbsaveinterval` é lido uma vez na partida (`src/settings.cpp:110`) e vira o timer do shard (`src/servers/CNShardServer.cpp:26`). A mudança só vale depois de reiniciar o servidor.
- Retrato inicial dos serviços e do build: `retrato-antes.txt`.

## Serviços protegidos

Ninguém para, reinicia ou recebe sinal: OpenFusion 15559 (23100/23101), pontes 15633 (23200) e 15712 (23201), `http.server` 66747 (23304), 94487 (23305), 95502 (23306), servidor antigo 49743 (23000/23001). Os testes usam só as portas 23310 a 23313.

## Lista fixa da carga da página

`index.html`, `TemplateData/style.css`, `TemplateData/profiler.js`, `autologin.js`, `Build/webgl-login.loader.js`, `Build/webgl-login.framework.js`, `Build/webgl-login.data`, `Build/webgl-login.wasm`, `loginInfo.php`, `assetInfo.php`.

## Passa quando

### Servidor (`tools/infra/servidor.py` na 23310, pasta `derived/webgl-login`)

1. **Protocolo:** toda resposta é `HTTP/1.1` e leva `Content-Length`. Dois pedidos seguidos no mesmo `curl` reusam a conexão.
2. **Tipos:** `.wasm` → `application/wasm`; `.js` → `text/javascript`; `.data`, `.unity3d`, `.resourcefile` e arquivo sem extensão → `application/octet-stream`; `.json` → `application/json`; `.html` → `text/html`; `.php`, `.txt`, `.manifest` → `text/plain`.
3. **Compressão:** com `Accept-Encoding: gzip`, o wasm sai com `Content-Encoding: gzip` e `Vary: Accept-Encoding`. Sem esse cabeçalho, ou com `gzip;q=0`, sai sem `Content-Encoding`. `fusound.resourcefile` sai sem `Content-Encoding` mesmo com gzip aceito.
4. **Integridade:** o sha256 do corpo baixado com `--compressed` é igual ao sha256 do arquivo em disco, para os 4 arquivos de `Build/`, `index.html` e `bundles/bundles`.
5. **ETag e 304:** `If-None-Match` com o ETag recebido dá 304, com ETag e `Cache-Control`, nas variantes gzip e identidade. A variante gzip tem ETag diferente da identidade.
6. **Cache-Control:** `no-cache` para `index.html`, `loginInfo.php`, `assetInfo.php`, `local.php`, `rankurl.txt` e `autologin.json`; `max-age` longo para o resto.
7. **Range:** `bytes=0-99` no wasm dá 206, `Content-Range: bytes 0-99/88557646` e os mesmos 100 bytes do disco. `bytes=-10` dá os 10 últimos bytes. Um início além do fim dá 416.
8. **Caminhos:** `/bundles/mundo` dá 301 para `/bundles/mundo/`; `/bundles/mundo/` dá 404 (sem listagem); `..` codificado não sai da pasta (404 ou 400); arquivo ausente dá 404.
9. **Build intacto:** o cache gzip fica em `run/infra/cache-gzip/`. A listagem do build (caminho, tamanho, mtime) tem o mesmo sha256 antes e depois.
10. **ETag segue o arquivo:** numa cópia no scratchpad, mudar o arquivo muda o ETag e a resposta.
11. **Medição:** a soma do `size_download` da lista fixa, com e sem `--compressed`. Gabarito: Build cru = 108.548.799 bytes; Build com gzip = 28.630.142 bytes (±1 %). O `size_download` com gzip é igual ao `Content-Length` da resposta gzip.

### Script (`tools/infra/infra.py`)

12. **conferir nos serviços atuais:** `conferir --pagina 23304 --pagina 23305 --pagina 23306` dá OK para OpenFusion login e shard, pontes 23200 e 23201 (aperto de mão WebSocket 101) e as 3 páginas (index, arquivos de `Build/` e `loginInfo.php` com 200). Código de saída 0. Cada linha mostra o PID dono da porta.
13. **conferir com falha:** uma página numa porta livre (23312) dá FALHA e código de saída diferente de 0.
14. **subir só a página na 23311:** cria o processo, grava PID e log em `run/infra/`, e o `conferir` dá OK. Um segundo `subir` diz "já rodando" e não cria processo.
15. **subir em porta ocupada:** `subir --so paginas --pagina derived/webgl-login:23305` diz "no ar, não gerenciado" e não cria processo.
16. **parar:** para só o processo da 23311. A porta 23311 fica livre.
17. **parar com PID que não confere:** um arquivo de PID que aponta para um processo com outro comando (um `sleep` do teste) não recebe sinal.

### Banco

18. `run/openfusion/config.ini` tem `dbsaveinterval=60`. O `git -C run/openfusion diff` mostra só essa linha nova em relação ao diff anterior. A cópia `run/infra/config.ini.antes-l02` tem o sha256 do retrato inicial.
19. O OpenFusion 15559 mantém o mesmo `lstart`. O `conferir` avisa que o `config.ini` é mais novo que o processo (reinício pendente).

### Fim

20. `retrato-depois.txt` igual ao `retrato-antes.txt` nos ouvintes, PIDs, `lstart` e listagem do build. As portas 23310 a 23313 ficam livres.

## Fora do teste

- Subir e parar OpenFusion e pontes de verdade. O código existe; o teste fica para uma janela com aprovação do RM.
- Carga completa no navegador. Se feita, só sem `?auto=1`, para ler o `Accept-Encoding` real (B41) e ver o loader aceitar o wasm com gzip.

# Ponteiro com sinal no envio pelo WebSocket (2026-11-19)

## Hipótese

`_FFWS_Envia` (plugin `FFWebSocket.jslib`) recebe o endereço do array como int32 com sinal. Acima de 2 GB de heap o endereço fica negativo. `HEAPU8.slice(ptr, ptr+n)` com início negativo conta a partir do fim do heap e copia bytes de outro lugar. O servidor recebe um tamanho de pacote errado, fecha a conexão sem log e, com o corpo não lido, o fechamento vira RST (`ECONNRESET`). Isso gera o «Network Close».

## Fatos que levaram à hipótese

- Build compilado: `_FFWS_Envia` usa `HEAPU8.slice(ptr,ptr+n)` sem `>>>0`. `_FFWS_Le` já tem `>>>0` (posto pelo compilador).
- Sessão do RM que caiu às 16:50 UTC: heap de 2.711 MB.
- Na mesma página: para o endereço 2.176 MB, o `slice` com o ponteiro negativo começa em 791 MB e devolve outros bytes.
- `CNSocket::step` mata a conexão sem log quando o tamanho declarado passa de 8192.

## Critério (escrito antes de rodar)

Escuta: `WebSocket.prototype.send` confere se o u32 dos 4 primeiros bytes + 4 é igual ao tamanho da mensagem.

| Rodada | Build | Confirma a hipótese se | Derruba a hipótese se |
|---|---|---|---|
| base | atual (`webgl-mem`) | heap > 2 GB e ≥ 1 mensagem com tamanho errado | heap > 2 GB, ≥ 300 envios e 0 mensagens erradas |
| correção | com `ptr >>>= 0` | heap > 2 GB, ≥ 300 envios, 0 mensagens erradas, sem «Network Close», sem `UNKNOWN PACKET` no servidor local | qualquer mensagem errada ou queda |

## Resultados

### Rodada base (build antigo, 23314, conta local de nível 1)

- `base` e `base-warp`: o chat do robô não chegou ao servidor e o heap ficou em 1.189 MB. Não servem para o critério.
- `base-fila` (sessão interativa): warp para `8 9`, heap em 3.156 → 3.252 MB, **301 envios, 0 com tamanho errado**, sem queda e sem `UNKNOWN PACKET` novo no servidor local.
- Veredito pelo critério escrito antes: **nesta condição a hipótese não se confirma.** O heap passou de 2 GB, mas os arrays de envio continuaram abaixo de 2 GB: o coletor de lixo reaproveita as seções antigas.
- O defeito do código continua real: no build antigo, um array acima de 2 GB é copiado do lugar errado, como foi medido na página da sessão que caiu. Falta saber se, na sessão do RM, os arrays de envio chegaram acima de 2 GB.

### Teste que decide (sessão do RM no internacional, 23312)

A página 23312 tem o build corrigido (`webgl-ptr`) e dois contadores:
- `window.__ffPtrNeg`: quantos envios chegaram com endereço negativo (acima de 2 GB) e foram corrigidos. O console mostra «[envio] endereço acima de 2 GB corrigido».
- `window.__ffEnvio`: quantas mensagens saíram e quantas tinham tamanho errado.

O registrador agora mostra os bytes pendentes, o tamanho declarado do pedaço pendente e se o servidor fechou com FIN ou RST.

| Resultado da sessão | Conclusão |
|---|---|
| sem queda e `__ffPtrNeg` > 0 | causa confirmada e corrigida |
| sem queda e `__ffPtrNeg` = 0 | inconclusivo: a falha não apareceu |
| queda e `__ffPtrNeg` = 0 | hipótese derrubada; ler `pendente_cs` e FIN/RST no registrador |
| queda e `__ffPtrNeg` > 0 | a correção não basta; ler o registrador |

### Rodada corrigida (build webgl-ptr, 23314)

- Warp, heap em 3.213 MB, 266 envios até a leitura, 0 com tamanho errado, sem queda. Login, warp e caminhada funcionam com o build corrigido (sem regressão). Os 2 erros do console já existiam na base.

### Sessão do RM na 23312 (build corrigido)

- O RM jogou, matou monstros e o servidor não fechou a conexão.
- Contadores aos 130 s: 150 envios, **141 com endereço negativo corrigido** (`__ffPtrNeg`), 0 com tamanho errado, heap 3.321 MB.
- Veredito pela tabela: **sem queda e `__ffPtrNeg` > 0 → causa confirmada e corrigida.** Sem a correção, 141 de 150 pacotes teriam saído com bytes de outro lugar da memória.

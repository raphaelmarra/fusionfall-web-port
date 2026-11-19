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

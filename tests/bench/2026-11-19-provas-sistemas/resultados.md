# Provas de sistemas no navegador — 2026-11-19

Alvo: porta 23311 (`derived/webgl-rm`, build de lançamento). Conta nova, só deste trabalho: credencial em `~/.credentials/fusionfall-teste2.env` (criada por `node robo/cria-conta.mjs --arquivo ...`; nunca impressa).

Comando base (sessão interativa; cada passo é um `.json` na pasta da fila):

```
node robo/robo.mjs --credencial ~/.credentials/fusionfall-teste2.env --rascunho <pasta própria> \
  --url 'http://127.0.0.1:23311/?auto=1' --log-servidor run/infra/openfusion.log \
  --ate 'console:login aceito' --fila tests/bench/2026-11-19-provas-sistemas/<rN>/fila --saida tests/bench/2026-11-19-provas-sistemas/<rN> --tempo 1500
```

Mudanças no robô (aditivas; sem as opções novas o comportamento fica igual):

- `--credencial <arq.env>`: o robô responde ao pedido de `autologin.json` pelo DevTools (`Fetch.fulfillRequest`), sem mudar `derived/`. A senha nova é apagada do que for gravado. Trava própria; não recusa a rodada por jogador de outra conta.
- `--fila <pasta>`: sessão interativa; cada `*.json` novo é uma lista de ações; o resultado vai para `<nome>.feito`.
- `cria-conta.mjs --arquivo <caminho>`: grava a credencial noutro arquivo e não imprime o login.

Regra de evidência: o log do servidor não identifica o jogador nas linhas de pacote, e outro agente joga ao mesmo tempo. Cada prova junta a linha do log no instante da ação (offset da fila) e uma captura do efeito.

## Critérios (escritos antes de cada item)

- **1. Tutorial:** depois da criação, a captura mostra o cenário do tutorial (tiles `Map_00_0x`) e ao menos uma fala; no fim, o log tem `completed tutorial` para o personagem novo. Se o jogo pular o tutorial, o resultado é "não começa", com a causa medida.
- **2. Criação de personagem:** o log tem `P_CL2LS_REQ_SAVE_CHAR_NAME` (ou `CHECK_CHAR_NAME`) e `P_CL2LS_REQ_CHAR_CREATE` com "Character creation completed"; as capturas mostram a tela de aparência, o nome e o personagem no mundo (`P_CL2FE_REQ_PC_LOADING_COMPLETE` depois da criação).

## Resultados

| Item | Resultado | Evidência | Causa provável se falhou |
|---|---|---|---|

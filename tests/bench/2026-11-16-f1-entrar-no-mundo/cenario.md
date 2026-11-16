# Fase 1 — Entrar no mundo pelo navegador (shard via WebSocket)

Escrito antes da execução (componente determinístico, N = 1).

## Montagem

- Componente de teste `F1Mundo` no build Web, só com a rede e as estruturas do cliente original: login → `SAVE_CHAR_NAME` → `CHAR_CREATE` (camisa 18, calça 13, sapato 3, nível 1) → `SAVE_CHAR_TUTOR` → `CHAR_SELECT` → `SHARD_SELECT_SUCC` → segunda conexão (porta do shard) → `REQ_PC_ENTER` com a chave de série → `ENTER_SUCC` → chave nova como no `GameFrame` original (`Creat_64Bit_Key(uiSvrTime, iID + 1, iFusionMatter + 1)`).
- O build também valida a cifra nova (critério 3 do teste da cifra).
- OpenFusion local (23100/23101); websockify 23200 → 23100 e 23201 → 23101.

## Passa quando

1. O personagem é criado (`CHAR_CREATE_SUCC`) e o servidor registra a criação.
2. `SHARD_SELECT_SUCC` chega, e o cliente conecta no shard pela ponte (porta + 100).
3. `ENTER_SUCC` decifrado pelo código original, com posição e nome válidos, e o servidor registra a entrada.
4. Depois da chave nova, pelo menos 5 pacotes seguintes do shard (ex.: NPCs e jogadores em volta) são decifrados com tipos conhecidos em `csDefines`.
5. `vendor/OpenFusion` sem mudança.

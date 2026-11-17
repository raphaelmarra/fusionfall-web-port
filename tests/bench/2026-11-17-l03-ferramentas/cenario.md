# L03 — ferramentas corrigidas

Escrito antes das correções. Contrato: `docs/CONTRATO.md`, pacote L03 (trilha L, tipo D). Item do inventário: C31 (`tests/bench/2026-11-17-inventario/motor.md`), mais os defeitos do gerador apontados em `jornada.md` e `interface.md`, e o conjunto velho do `inventario_dados.py` (`motor.md`, nota; `assets.md`, A29).

Regras: todos os comandos rodam com `python3 -I`. Não roda o Unity. Só lê `client/`, `vendor/` e `game-assets/`. As saídas "antes" ficam em `antes/`; as saídas "depois" ficam em `depois/`.

## Linha de base (medida antes de qualquer edição)

| Ferramenta | Medida antes |
|---|---|
| `tools/varredura/riscos.py`, R20 | 0 ocorrências em 0 arquivos (1.083 arquivos varridos). O código tem 1 chamada: `csSocketData.cs:68`, `Marshal.StructureToPtr(o, m_pBuff, fDeleteOld: true)` |
| `scripts/gerar-checklist.py`, pacotes | 503 itens de pacote. 11 nomes do `Defines.hpp` têm `s` minúsculo e viram 9 ids truncados (`..._ATTACK_NPCs` e `..._ATTACK_NPCs_SUCC` viram `..._ATTACK_NPC`). Itens não citados no cliente: 0 |
| `scripts/gerar-checklist.py`, bloco D | 54 itens, só arquivos com `void OnGUI` |
| `scripts/gerar-checklist.py`, provados | 15 provados; `LOADING_COMPLETE`, `PC_MOVE` e `PC_STOP` pendentes, embora exercitados no M1 |
| `tools/varredura/inventario_dados.py` | 12, 15 e 26 "SEM CONVERSOR"; 64 já "converte"; 7, 29, 31, 35, 46, 63 e 127 "SEM CONVERSOR"; 127 com o nome `HaloLayer` |

## Pronto quando

1. **R20:** a regra aceita o argumento nomeado (`fDeleteOld: true`) e o posicional (`, true)`). A contagem vai de 0 para 1 e aponta `csSocketData.cs:68`. As outras regras mantêm a contagem de antes.
2. **Nomes de pacote (2a):** o conjunto de ids `pacote:` é igual ao conjunto de nomes `P_(CL2LS|LS2CL|CL2FE|FE2CL)_*` do `Defines.hpp`, lido por um comando independente. Os 11 nomes com `s` aparecem inteiros. Esperado: 503 → 505 itens de pacote.
3. **Interface (2b):** o bloco D entra por regra, não por lista fixa. Cada item grava a regra que o incluiu. Os 18 nomes de `interface.md` estão no bloco D. Os extras saem listados por nome, sem decisão de teto.
4. **Provas do M1 (2c):** o mesmo mecanismo de hoje marca as provas: `estado` = `provado` e `evidencia` no `checklist.json`, preservados pelo gerador (commit `adc31b3`). A evidência aponta `tests/bench/2026-11-17-m1-mundo/resultados.md`. Entram as 3 REQ (`LOADING_COMPLETE`, `PC_MOVE`, `PC_STOP`) e a resposta `P_FE2CL_REP_PC_LOADING_COMPLETE_SUCC`, esta marcada como inferida pelo código. `P_FE2CL_PC_MOVE` e `P_FE2CL_PC_STOP` não entram: o servidor manda esses pacotes só aos outros jogadores (`sendToViewable`), e o M1 teve um jogador.
5. **Resumo (2d):** o gerador roda antes e depois. Total depois = total antes + 2 (pacotes) + itens novos do bloco D. Provados depois = 15 + 4. Todo id é único.
6. **Inventário de dados (3):** o conjunto `CONVERTE` sai da leitura do `S5Tile.cs`, com a linha de cada classe. A classe com todos os objetos de 0 bytes, medida pelo próprio script, vira "fora: sem conteúdo". As 7 classes do A29 aparecem assim. Os extras saem listados em separado. O nome de classe vem da árvore de tipos dos arquivos quando existe.

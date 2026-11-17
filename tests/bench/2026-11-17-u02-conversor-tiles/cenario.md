# U02 — conversor dos tiles idempotente (cenário)

Pacote U02 de `docs/CONTRATO.md`. Itens: A01, A02, A03, A24, B31. Tipo: determinístico. Portão: P1 (duas rodadas iguais).

## O que muda

- **A01:** a conversão de tiles só roda completa (170 tiles numa rodada). O método antigo `ConverteMundo.Converte` também recusa `S5_TILES`. Cada contêiner é apagado uma vez por rodada, como hoje (emenda E2: "reabrir" faria cada rodada somar cópias).
- **A02, A03:** o `Salva` grava tudo o que o conversor registrou com origem (`S5.Mundo.Origem`): malhas de colisor e de pele, clipes, texturas secundárias, além do que já gravava.
- **A24:** o conversor cria o `MeshFilter` também em objeto sem renderizador; a auditoria ganha a métrica `MeshFilter`.
- **B31:** a rodada grava `Assets/Convertido/versao-tiles.txt` com o SHA-256 do código do conversor; a auditoria acusa divergência quando o conversor mudou depois da última conversão.

## Critérios de pronto

| # | Critério | Prova |
|---|---|---|
| 1 | Na auditoria: slots nulos, malhas nulas, malha de colisor nula e malha de pele nula = 0 | `auditoria-resumo.txt` da rodada `tiles,auditoria` |
| 2 | Componentes iguais ao original: MeshCollider, SphereCollider, Rigidbody, Animation, SkinnedMeshRenderer, MeshFilter; clipes = 17.801 | idem |
| 3 | Duas rodadas `tiles,auditoria` seguidas dão a mesma auditoria (todas as métricas) | `diff` dos dois `auditoria-resumo.txt` |
| 4 | `versao-tiles.txt` existe e a métrica de versão dá 0 logo depois da rodada | idem |
| 5 | `ConverteMundo.Converte` com `S5_TILES` falha sem converter | código de saída e data do prefab |

Fora deste pacote: scripts nos tiles (U04) continuam com divergência; a rodada ainda falha no portão por causa deles.

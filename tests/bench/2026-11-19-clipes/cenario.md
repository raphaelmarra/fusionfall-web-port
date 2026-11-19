# Cenário: 8 clipes «clipe: t» no hash canônico

Escrito antes da correção (2026-11-19). Fonte: `tests/bench/2026-11-18-rodada-202341/hash-divergencias.tsv`.

## Falha

A rodada 202341 tem 8 clipes com o motivo `t`. Em todos, o convertido tem mais chaves que o original:
12/16, 20/28 (4 clipes), 40/44, 32/64 e 8/12 bytes (4 bytes por chave).

## Hipótese (antes do spike)

H1. O clipe do 2.5 tem a mesma ligação (`path|propriedade`) duas vezes, com tempos diferentes.
A auditoria fica com a última curva (`co[chave] = ...`). O `ClipeDe` chama `SetCurve` duas vezes.
O Unity 6 junta as duas no mesmo vetor e a curva final tem a união dos tempos.
Indício: `melee1upper` tem duas curvas de posição do `Ponytail1` com 5 chaves cada; a união tem 7 (20/28).
`skill3`: 2 e 2 chaves, união 3 (8/12).

H2. Arredondamento de float na decodificação comprimida (tempos a 1 ulp) gera chaves extras.

H3. Chave fora do intervalo ou duplicada no próprio original.

## Testes que refutam

1. Para os 8 clipes, listar as duplicatas por `path|propriedade`, os tempos de cada uma, a união e as chaves depois do `SetCurve`. H1 cai se a união não der o número do TSV.
2. Reproduzir no spike, com o `ClipeDe` atual e a regra da auditoria, os mesmos pares de bytes do TSV.
3. Contagem fechada nos 8.750 clipes: quantos têm duplicata com tempos diferentes. Esperado: 8.

## Pronto quando

- O patch `derived/pendente/clipes/aplica.py` (idempotente, contagem exata) aplica sobre uma cópia.
- No spike, com os arquivos que saem do patch, os 8 clipes dão hash canônico igual ao original, salvo e relido do disco.
- Nenhum clipe que batia passa a divergir (regressão nos resourceFiles do spike).
- Os três `aplica.py` (clipes, rotacao-e-fatfactor, particulas) rodam nas 6 ordens numa cópia, e uma segunda vez sem mudar nada.
- A auditoria não muda.

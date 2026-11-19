# Resultados: 8 clipes «clipe: t»

Data: 2026-11-19. Cenário: `cenario.md`. Patch: `derived/pendente/clipes/aplica.py`. Evidência: `spike/`.
Spike: projeto Unity 6.3 descartável, com os arquivos atuais de `client/` copiados e depois os arquivos que saem do patch.

## Veredito

- **Provado (PASSOU):** com o patch, os 8 clipes dão o mesmo hash canônico do original, salvos e relidos do disco numa segunda execução do Unity.
- **Não provado:** a fidelidade ao 2.5 nesses 8 clipes. A regra «fica a última curva» vem da auditoria e não foi conferida contra o 2.5. Ver «Hipótese e risco aberto».

## Causa (provada)

H1 é a causa. Cada um dos 8 clipes do 2.5 traz a mesma ligação (`path|propriedade`) duas vezes, com tempos diferentes.
Exemplo: `melee1upper` tem dois `m_PositionCurves` do `Ponytail1` com 5 chaves cada; só 3 tempos coincidem.

- O `ClipeDe` chama `SetCurve` para as duas curvas. O Unity 6 guarda a curva final com a união dos tempos.
- A `AuditoriaHash` fica com a última curva (`co[chave] = ...`). Por isso o convertido tem mais chaves.
- Medida: nas 1.020 curvas escalares repetidas dos 8 clipes (286 ligações de vetor ou quatérnion), as chaves depois do `SetCurve` são iguais ao tamanho da união em 1.020 de 1.020 (`spike/duplicatas-antes.txt`).
- `riflestand2` (4 contra 3): duas curvas comprimidas do mesmo osso, com tempos {0; 0,03} e {0; 1,66; 1,93}.
- `dodgeupper` (8 contra 16): curvas de 14 e 8 chaves, com união de 16.

H2 (float a 1 ulp) e H3 (chave fora do intervalo ou duplicada dentro de uma curva) estão refutadas. A união por igualdade exata de float explica todos os números.

## Provas

| Prova | Resultado | Arquivo |
|---|---|---|
| Reprodução sem o patch | Os 8 divergem com os mesmos pares de bytes do TSV: 12/16, 20/28, 40/44, 32/64 e 8/12 | `spike/audita-antes.txt` |
| Com o patch | 8 de 8 IGUAL; 3.302 clipes dos 6 arquivos: de 3.285 iguais para 3.293 | `spike/audita-depois.txt` |
| Regressão | Os 9 que ainda divergem são os mesmos de antes, todos `curvas_de_material` (domínio do rotacao-e-fatfactor) | idem |
| Três patches juntos | 3.302 de 3.302 iguais (com `ParticleEmitterController` e `EffectController` substitutos, do spike de partículas) | `spike/audita-combinado.txt` |
| Censo | 8.291 clipes únicos nos arquivos com árvore de tipos (os sem árvore foram pulados e não contados); 8 com ligação duplicada, os mesmos 8 da rodada | `spike/censo.txt` |
| Fechamento pela rodada | Na `Canon`, as curvas de Transform vêm antes de `curvas_de_material`; os 75 clipes com esse motivo têm Transform igual. Só 8 dos 8.750 pares divergem em Transform | `../2026-11-18-rodada-202341/hash-divergencias.tsv` |
| Ordem dos patches | 6 ordens de clipes, rotacao-e-fatfactor e particulas dão a mesma árvore; a 2ª execução não muda nada. Cópia parcial: `client/Assets/Editor`, `ShadersOriginais`, `Compat`, `Leitor25`, `tools`, `derived/shaders` | `spike/ordem.txt` |

A auditoria não mudou: o `AuditoriaHash.cs` do spike "depois" é byte a byte o atual.

## Correção

Uma troca no `S5Tile.cs`, no laço das curvas de Transform do `ClipeDe`. O conversor passa só a última curva de cada ligação, a mesma regra da auditoria, e conta as descartadas em `Soma`. O trecho fica acima de `// curvas de material`, onde começa a troca do rotacao-e-fatfactor.

## Hipótese e risco aberto

- **Hipótese:** o Unity 2.5 aplicava a última curva repetida. O hash igual prova só que o conversor e a auditoria usam a mesma regra.
- **Risco:** a escolha aparece na tela. Entre a última curva e a outra, a maior diferença de rotação é 161,6 graus (`dodge`, braço direito, t = 0,26 s; sinal do quatérnion fora da conta). A maior diferença de posição é 0,28 (`dodge`, pélvis). Em várias ligações, uma das duas curvas é um trecho de 2 chaves (0 a 0,033 s). Às vezes esse trecho é a primeira curva, às vezes a última.
- Contagem por ligação (`spike/curto-ou-completo.txt`, 286 ligações): em 154 as duas curvas são completas; em 128 a regra fica com o trecho de 2 chaves e descarta a curva completa; em 4, o contrário.
- Os 128 casos estão em `dodge` (62), `dodgeupper` (60) e `riflestand2` (6). Neles, a regra congela o osso na pose de 0 a 0,033 s durante o golpe. Isto é forte indício contra a regra, mas não é prova.
- Os dois casos extremos (`dodge`, braço direito e pélvis) são de duas curvas completas e diferentes (14 contra 15 e 14 contra 11 chaves).
- Trocar a regra (primeira, última ou outra) na auditoria e no conversor é decisão do RM. A auditoria não mudou.
- Para decidir, compare o original rodando no 2.5 (gabarito visual) nos 8 clipes. Nomes: riflestand2, melee1upper (3), dodge, dodgeupper, stand1, skill3.

## Fora do escopo e avisos

- `S5.cs` (`ClipeDe` do spike S5 antigo) tem o mesmo laço. Ele não grava assets do mapa auditado, por isso não mudou.
- `Editor/S5` entra no hash do `VersaoConversor`. Depois de aplicar, os tiles convertidos ficam marcados velhos.
- Aplicar com o Unity fechado em `client/`. O patch para se `client/Temp/UnityLockfile` existe.

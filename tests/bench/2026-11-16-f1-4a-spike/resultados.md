# Resultados — spike do passo 4a

Três rodadas, o limite da regra 13. Navegador: painel do app, `http://127.0.0.1:23304/`. Registro do conversor: `conversao.txt`.

## Veredito por critério

| # | Critério | Resultado | Evidência |
|---|---|---|---|
| 1 | 599 caminhos no `m_Container` | PASSOU | `c1 caminhos no m_Container: 599` |
| 2 | `CachingManifest` lido do disco com 7 grupos e 351 arquivos | PASSOU | `c2 ... 7 grupos com itens, 351 arquivos` |
| 3 | `CharacterCreation.resourceFile` responde 200 | PASSOU | log do servidor: `GET /bundles/CharacterCreation.resourceFile 200` |
| 4 | `Contains` com caminho em caixa mista | PASSOU | `c4 Contains("CharacterCreationAssets/login_screen_bg_16x10.png") = True` |
| 5 | Textura com o tamanho original | PASSOU | `c5 textura: 1020x638 (original 1020x638)` |
| 6 | Som com a duração original | PASSOU | `c6 som: 1,200 s, Loaded (original 1,200 s)` |
| 7 | Prefab instancia com material e textura | PARCIAL | Rodada 2, pedido como `GameObject`: 2 renderizadores, 2 com textura, dependência carregada. Rodada 3, pedido como `Transform` (como o código original): nulo |
| 8 | Captura mostra o fundo e a Computress | FALHOU | O fundo aparece. O modelo não aparece em nenhuma rodada (causas abaixo) |
| 9 | `Thread.Sleep(1000)` entre 0,9 e 1,5 s | FALHOU como escrito | `0,000 s (Stopwatch 0 ms)`, sem exceção: no WebGL a chamada volta na hora |
| 10 | Segunda carga sai do cache | PASSOU, por outro método | A classe `Caching` não existe no WebGL. Na recarga sem build novo, o servidor recebeu 0 pedidos de bundle e o bundle carregou |
| 11 | 0 exceções no console | PASSOU | `c11 exceções e erros no console: 0` |

**Veredito geral:** o mecanismo de D1, D2 e D4 funciona no navegador:

- nome de arquivo original;
- caminho original como nome de carga, em caixa mista;
- dependência carregada pelo manifesto;
- textura e áudio iguais ao original;
- manifesto do jogo salvo.

O caminho dos modelos ainda não passou. Por isso o spike fica INCONCLUSIVO para escalar o 4a.

## O que cada rodada mostrou

1. **Rodada 1:** o modelo carregou só com uma peça pequena. O conversor geral não tratava `SkinnedMeshRenderer` (classe 137) nem `Animation` (classe 111). Esse código só existia no teste do esqueleto do S5.
2. **Rodada 2:** com pele e animação, a Computress ganhou o corpo com ossos e 9 clipes. Mas todos os objetos ficaram inativos. No original, **todo** GameObject de bundle de recursos é salvo inativo: 88.765 de 88.765 em 6 bundles medidos. Nas cenas de tile, 9.439 de 9.439 estão ativos. No Unity 2.5, o `Instantiate` ativava a cópia. Regra nova do conversor: asset de bundle de recursos é gravado ativo.
3. **Rodada 3:** com a regra nova, o teste pediu o modelo como o código original pede: `Load("Mob/npc_computress.kfm", typeof(Transform))`. No Unity 6, `LoadAsset` com tipo de componente devolve nulo. No Unity 2.5, devolvia o componente da raiz do prefab. O código original faz isso em 10 chamadas a `Load` com `typeof(Transform)`, e as chamadas a `RequestLoad` não foram contadas.

## Achados que mudam o plano do 4a

1. O conversor precisa de pele, animação e da regra "asset de bundle gravado ativo". As três entraram no código (commit `f094fc0`), mas ainda sem prova visual.
2. O Compat precisa tratar `Load` e `LoadAsynchronous` com tipo de componente: carregar o `GameObject` e devolver o componente da raiz. O `LoadAsynchronous` devolve um `AssetBundleRequest`, então o Compat precisa de um invólucro.
3. A classe `Caching` não existe no WebGL. O cache funciona sem ela.
4. `Thread.Sleep` não espera no WebGL. No `GameFrame.Awake`, o efeito é perder 1 s de espera. Ainda não se sabe se o código depende dessa espera.
5. O conversor anula em silêncio os campos de `ScriptableObject` e `AudioClip` (achado do estudo, ainda sem correção).

## Próxima rodada (pede aprovação do RM, porque o limite de 3 rodadas acabou)

- **Muda uma variável:** o Compat devolve o componente da raiz quando o tipo pedido é um componente.
- **Passa quando:**
  - `Load(..., typeof(Transform))` devolve o Transform;
  - a captura mostra a Computress animada ao lado do fundo;
  - o console mostra 0 exceções.

## Rodada 4 (aprovada pelo RM)

Variável única: o `Load` do Compat devolve o componente da raiz quando o tipo pedido é um componente (commit `3a32395`). Bundles iguais aos da rodada 3; só a cena de teste foi recompilada.

| Critério | Resultado | Evidência |
|---|---|---|
| `Load(..., typeof(Transform))` devolve o Transform | PASSOU | `c7 Load("Mob/npc_computress.kfm", typeof(Transform)): Transform da raiz 'npc_computress'` |
| A captura mostra a Computress ao lado do fundo | PASSOU | `rodada4-captura.jpg`: fundo original à esquerda; Computress com textura e pele com ossos à direita. Os 2 renderizadores estão ativos, sem `SetActive` no teste |
| A Computress está animada | NÃO PROVADO | O clipe padrão é `nif-default` (9 clipes no total). Duas capturas com 2 s de intervalo mostram a mesma pose de bind. O jogo toca `stand1` pelo `NpcAnimation`, e o teste não toca. Fica para o 4b |
| 0 exceções no console | PASSOU | `c11 exceções e erros no console: 0`; filtro de erros vazio |

**Veredito do spike, depois da rodada 4:** PASSOU para escalar o 4a. Carregar por caminho original funciona no navegador para textura, áudio, modelo com ossos e dependência, com a API do código original. A animação dos modelos não está provada e entra como critério do 4b.

Pendências levadas para o 4a:

- `LoadAsynchronous` com tipo de componente ainda devolve nulo. Esse caminho precisa de um invólucro do `AssetBundleRequest` (troca em `tools/compat/trocas.py`).
- O conversor anula em silêncio os campos de `ScriptableObject` e `AudioClip`.

## Correção posterior (passo 4a, 2026-11-16)

O critério 2 deu **falso positivo**. A leitura de volta contou 351 linhas `fileName:`, mas todos os valores estavam vazios. O conversor não tratava classe serializável aninhada (`CachingManifest.Data`): cada item virava nulo, e o Unity gravava um item vazio. O mesmo defeito esvaziou o `guixdtdatas` e as tabelas de `TableData`. A correção e a conferência dos valores estão no passo 4a (`tests/bench/2026-11-16-f1-4a-login/`).

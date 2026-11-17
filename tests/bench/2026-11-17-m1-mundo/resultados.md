# Resultados — M1 (entrar no tile 12_03 e andar)

Build de desenvolvimento em `derived/webgl-login`, `?auto=1`. Servidor OpenFusion local, pontes 23200 e 23201.

## Veredito por critério

| # | Critério | Resultado | Evidência |
|---|---|---|---|
| 1 | Login aceito e conexão ao shard aberta | PASSOU | Página: `[pagina] login aceito` (7,9 s) e `[pagina] conexão ao shard aberta` (44,5 s) |
| 2 | Personagem entra no shard | PASSOU | Servidor: `Selected character [1]`, `has joined!`, `P_CL2FE_REQ_PC_LOADING_COMPLETE` |
| 3 | Bundles do FreeZone e `map_12_03.unity3d` com 200 | PASSOU | Log HTTP: `map_12_03.unity3d`, `mundo/map_12_03`, `freearea_shared`, `futuremusic`, `fusound`, `futurenano` com 200 |
| 4 | Captura com o avatar no 12_03 | PASSOU, com defeitos visuais | `no-mundo.jpg`: avatar, gramado e bancos, HUD do jogo. Área rosa (shader ausente, M3) e a "Development Console" da build de desenvolvimento por cima |
| 5 | O avatar anda com o teclado | PASSOU no servidor | Servidor: `P_CL2FE_REQ_PC_MOVE` seguido de `PC_STOP`, e a câmera mudou de posição. A posição no banco só grava na saída ou no salvamento periódico. Isso não foi conferido, porque o painel não conseguiu sair da página |
| 6 | Erros distintos registrados | FEITO | Lista abaixo |

**Marco A atingido:** o jogo original entra no mundo pelo navegador, e o servidor recebe o movimento.

## Correções feitas nesta execução

1. **Cookie do login web:** o original cria `szCookie_authid` com 64 bytes, e a estrutura declara 255. O IL2CPP recusa o empacotamento. A varredura de todas as estruturas achou só esses 2 casos, corrigidos por regra em `trocas.py`.
2. **Conta de teste:** a senha da conta antiga era aleatória e não foi guardada. O script `robo/cria-conta.mjs` cria uma conta pelo próprio servidor e grava a credencial em `~/.credentials`. O personagem 1 passou para a conta nova, com backup do banco em `derived/backup/`.
3. **Nome do objeto da seleção:** é `CharSelectionMode(Clone)`, porque o `Instantiate` acrescenta `(Clone)`.
4. **IP do shard:** chega num array fixo de 16 bytes, com zeros no fim, e o IL2CPP recusa esse texto. A regra em `trocas.py` remove os zeros no único ponto de conversão (`csSocketManager.cs:83`).

## Erros e problemas abertos (para M3, M5 e M8)

- **Travadas longas:** uns 36 s parados entre o `LOGIN_SUCC` e a tela de seleção, e outros trechos de vários segundos. Causa provável: a carga síncrona do `PedidoDeAsset` (M5).
- **Materiais toon:** caem no `Legacy Shaders/Transparent/Diffuse`, sem `_Emission` (`SkinnedToonShading_*`). Faltam o porte do shader (M3) e a área rosa.
- **`NullReferenceException`:** 163 vezes depois da entrada no shard, com origem ainda não estudada.
- **Shader de sombra e minimapa:** `Failed preloading shadow texture or shader`, e o material do minimapa sem `_DecalTex` (M3).
- **Interface:** milhares de avisos de fonte ("Unable to load font face") e estilos ausentes nas skins (M5).

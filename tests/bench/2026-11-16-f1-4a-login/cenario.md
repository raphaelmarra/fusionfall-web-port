# Fase 1, passo 4a — tela de login original no navegador

Escrito antes da execução. Componente determinístico, N = 1. Base: o spike `2026-11-16-f1-4a-spike` passou na rodada 4. Decisões D1, D2, D4 e D5 em `docs/MAPA-DO-CLIENTE.md`.

## Montagem

1. **Conversor:**
   - campos de `ScriptableObject` e `AudioClip` deixam de ficar nulos em silêncio;
   - um tipo de campo não suportado passa a ser contado no relatório.
2. **Compat:** `LoadAsynchronous` devolve `PedidoDeAsset`. O pedido termina na hora e devolve o componente da raiz quando o tipo pedido é componente. Uma regra nova em `tools/compat/trocas.py` troca `AssetBundleRequest` por `PedidoDeAsset` no código original. O `WWWCached` reaproveita um bundle já baixado como dependência.
3. **Bundles:** os 6 bundles dos grupos CharacterCreation e CharacterSelection do manifesto: LobbyMusic, CharacterCreation, TableData, CharTexture, CharacterSelection e Icons.
   - Cada caminho do `m_Container` vira um arquivo no projeto: textura em PNG, áudio em `.ogg`, modelo em prefab gravado ativo, tabela em `.asset`.
   - O nome de carga de cada arquivo é o caminho original.
   - Os recursos internos dos modelos (malhas, materiais e clipes) vão para `rec/<arquivo de origem>`.
4. **Cena inicial:** reconvertida com o manifesto ligado. `Assets/Resources` recebe `guixdtdatas` e `GameTips`.
5. **Página:**
   - `loginInfo.php` devolve `127.0.0.1:23100`;
   - `assetInfo.php` devolve `bundles/`;
   - `rankurl.txt` existe.
6. **Teste:** build WebGL da cena `Inicio`, servido por HTTP local, com o painel do navegador visível.

## Passa quando

1. O relatório do conversor conta 8.149 caminhos nos 6 bundles, com 0 sem asset.
2. No navegador, os 6 bundles respondem 200, com o nome original.
3. A captura mostra o fundo `login_screen_bg_16x10` e os campos do formulário de login.
4. O console mostra 0 exceções até o formulário aparecer.
5. O `Inicio.unity` salvo aponta `m_AssetBundleManifest` para um asset com 351 arquivos.

## Fora deste passo

- O login com o servidor fica para o 4b.
- Os 168 shaders do `Resources` ficam para o passo 5.
- A memória do navegador é medida e registrada, sem limite de aprovação.

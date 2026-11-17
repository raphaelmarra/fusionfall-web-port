# M1 — entrar no tile 12_03 e andar

Escrito antes da execução. Plano: `docs/PLANO.md`, Parte 1.

## Estudo (leitura já feita, com a fonte)

1. **Login sem formulário:** a página chama `GlobalManager.SetTEGid`, `SetAuthid` e `DoAuth` (GlobalManager.cs:268-341). O `CnLoginMode` manda o login com `iLoginType = 2` (CnLoginMode.cs:687-699). O OpenFusion aceita a senha como token para conta existente (`CNLoginServer::checkToken`, linhas 790-806).
2. **Seleção:** o `LOGIN_SUCC` com 1 personagem abre o modo 2 (CnLoginMode.cs:772-789). A página chama `CharSelectionMode.Play`. O `Play` espera `IsReadyFor(Tutorial)`, depois manda `CHAR_SELECT` e `SHARD_SELECT` e conecta no shard: porta 23101, WebSocket 23201.
3. **Mundo:** o `PC_ENTER_SUCC` leva ao modo 5. O `CreateOwnClone` carrega `Actor/m.kfm` e chama `DongLoader.LoadPosition`. O tile 12_03 fica na zona livre, então o `AssetLoader` baixa os grupos FreeZone e FreeZoneComplete. O `DongLoader` só carrega um tile depois que os vizinhos 3×3 estão baixados, e carrega a cena `Map_12_03` pelo nome (DongLoader.cs:168-260, 1334-1350). Com os tiles prontos, o cliente envia `LOADING_COMPLETE`. Sem a resposta, o avatar não anda (GameFrame.cs:4639).
4. **Erro de shader a cada quadro:** continuou depois do porte do brilho e do cinza. A origem não está provada. A página passa a contar cada mensagem distinta do console desde o carregamento (`window.ffLog`), e não depende do buffer do painel.

## Passa quando

1. O log da página mostra o login aceito e a conexão ao shard aberta.
2. O log do servidor mostra o personagem entrando no shard.
3. O log do servidor de arquivos mostra os bundles do FreeZone e o `map_12_03.unity3d` com resposta 200.
4. A captura mostra o avatar no tile 12_03.
5. Com as setas do teclado, o avatar anda. O servidor registra a posição nova, e a posição no banco muda depois da saída.
6. As mensagens distintas de erro ficam registradas, com contagem, em `resultados.md`.

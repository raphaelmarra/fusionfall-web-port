# Progress — Linha do tempo

> Registro cronológico de tudo que aconteceu: sucessos, fracassos, versões, decisões.
> Novas entradas NO TOPO. Nunca apagar entradas — a história é o ativo.

## 2026-11-17

- **[decisão]** Plano revisto a pedido do RM ("estamos perdidos"): três partes separadas (migração, catálogo de melhorias, plano de melhoramento), com regra de foco: melhorias só depois do Marco B. Medido: 188 shaders em 18 famílias; 2 portados.
- **[fracasso]** A prévia do Melhorado (tile 05_05) mostrou principalmente clareamento; o RM percebeu. Lição: A/B com a mesma exposição e cor de zona nos dois lados.

## 2026-11-16

- **[sucesso]** Zona livre convertida pelo motor: 22.234 caminhos, 0 sem asset (621 fora do passo), 185 bundles, 520 MB; build de 65 MB.
- **[medição]** Tempo por fase (rodada de ~25 min): texturas 0,5 min; importação de 4.463 áudios 6,5 min; bundles 6,3 min. Paralelizar texturas ganha pouco; o ganho está na conversão incremental (pular o que não mudou e manter a pasta de bundles).
- **[decisão]** RM pediu a prévia do modo Melhorado antes da entrada no mundo: um tile (Map_05_05) com o Dexter, original contra melhorado nos mesmos pontos (código pronto em `derived/pendente/Fase3`, roda quando o Unity terminar).
- **[medição]** O motor usa 1 de 18 núcleos (Unity em batch, código sequencial) e reconverte tudo a cada rodada (zona livre: cerca de 20 min). Próximo: conversão incremental e importação paralela.
- **[fracasso]** Primeira conversão da zona livre: build dos bundles falhou porque o mesmo objeto original (ex.: `mob/npc_dexter.kfm`) é listado no índice de mais de um bundle e o Unity 6 não aceita um asset em dois bundles. Regra nova: cópia própria por bundle (prefab, material, tabela).
- **[decisão]** RM: pular a tela de login e focar no mundo. Login automático usa o caminho do site original (cookie login, `iLoginType = 2`), que o OpenFusion aceita com a senha como token para conta existente.
- **[medição]** Validador por amostragem (semente 1): modelos 30/30, texturas 30/30 (pixels iguais; o primeiro 0/30 era erro do validador, ordem de canais), áudio 30/30, tabelas 14/14; materiais com validador ainda em ajuste.
- **[sucesso]** Tela de login original completa no navegador (`tests/bench/2026-11-16-f1-4a-login/tela-de-login.jpg`); o "zoom" era o CSS do canvas (1600×900 do S6), não o jogo.
- **[medição]** Motor em 9 bundles + 9 tiles como cena: 10.628 caminhos, 0 sem asset real (66 entradas repetidas no `m_Container` original; 39 fora do passo: scripts, shaders, TerrainData); 41 bundles, 208 MB.
- **[decisão]** Shaders do brilho e do cinza portados dos programas ARB originais (`Assets/Resources/ShadersPortados`); conversor liga campos `Shader` pelo nome. Validador por amostragem (`ValidaAmostra`) a pedido do RM.
- **[fracasso]** Gravei um `.cs` em `client/` com o Unity em batch (lição já registrada); movi a tempo, sem recompilação no meio (conferido no log).
- **[marco]** O cliente original roda no navegador: inicia, lê o manifesto, baixa os bundles convertidos e desenha a arte original da tela de login (`tests/bench/2026-11-16-f1-4a-login/primeira-tela.jpg`). Falta: escala da tela, formulário, grupo Tutorial (404) e shaders.
- **[sucesso]** Causa da queda `null function` provada pela build de desenvolvimento: o prefab do `GameFrame` nascia inativo (os 90 GameObjects do `sharedassets0` são salvos inativos), o `Awake` não rodava e a tabela de eventos ficava vazia. Regra no conversor: só arquivo de cena usa o flag; arquivo de assets nasce ativo.
- **[sucesso]** Achado por leitura do Unity 6 decompilado: `WebRequestUtils.MakeInitialUrl` trata `nome.ext` como domínio; os 5 literais de URL do original passaram a `./nome.ext`.
- **[fracasso]** Falso positivo no critério 2 do spike 4a: a leitura de volta do manifesto contou chaves (`fileName:`), não valores, e os 351 itens estavam vazios. O conversor não tratava classe serializável aninhada; o mesmo defeito esvaziou `guixdtdatas` e `TableData` (6 MB → 26 KB). Lição: leitura de volta confere valores, nunca só a presença das chaves.
- **[medição]** 4a, primeira execução do motor: 8.149 de 8.149 caminhos com asset (6.321 texturas, 697 áudios, 1.127 modelos, 4 tabelas); 10 bundles, 115 MB; build de 46 MB.
- **[decisão]** Motor genérico de conversão por caminho (`ConversorDeBundles`, lista de bundles por variável): roda nos 6 bundles do login e depois nos 351 do manifesto, com o mesmo código. `LoadAsynchronous` devolve `PedidoDeAsset` (pronto na hora, componente da raiz), porque o `AssetLoader.Load` síncrono do original confere `isDone` logo depois de pedir. Bundles pedidos sempre em minúsculas.
- **[sucesso]** Spike 4a passou na rodada 4: com o `Load` do Compat devolvendo o componente da raiz, a Computress aparece no navegador com textura e pele com ossos, ao lado do fundo original, 0 exceções. Animação ainda não provada.
- **[decisão]** RM liberou a rodada 4 do spike 4a: o `Load` do Compat devolve o componente da raiz quando o tipo pedido é componente.
- **[medição]** Spike 4a fechado no limite de 3 rodadas: 7 de 11 critérios passaram; o caminho dos modelos não (Unity 6 devolve nulo em `LoadAsset` com tipo de componente; o original pede `typeof(Transform)`). `Thread.Sleep` não espera no WebGL; a classe `Caching` não existe no WebGL, mas o cache funciona (0 pedidos na recarga).
- **[medição]** Spike 4a, rodadas 2 e 3: o conversor geral não tratava `SkinnedMeshRenderer` (137) nem `Animation` (111); trazidos do S5 (Computress: 1 pele com ossos, 9 clipes). Todo GameObject de bundle de recursos é salvo inativo no original (88.765 de 88.765); nas cenas de tile, todos ativos. Regra: asset convertido de bundle de recursos é gravado ativo. O código original pede modelos com `typeof(Transform)`.
- **[medição]** Spike 4a, primeira rodada no navegador: bundle `CharacterCreation.resourceFile` (nome original) com dependência `rec/charactercreation` carregada pelo `WWWCached`; `Contains` e `Load` em caixa mista funcionam; textura 1020×638 e som de 1,2 s iguais ao original; `CachingManifest` gravado com 351 arquivos. Pendentes: modelo invisível na captura (diagnóstico em curso), `Thread.Sleep` mediu 0 s, e a classe `Caching` não existe no WebGL.
- **[fracasso]** A causa da perda do manifesto no mapa estava errada (culpava o registro `Origem`). A leitura do conversor mostrou a real: `Converte` devolve nulo sem contar para campos de `ScriptableObject` e `AudioClip`. Mapa corrigido. Lição: hipótese só vira causa depois de ler o código que a confirma (regra 13).
- **[decisão]** RM pediu um spike pequeno antes de escalar o 4a. Cenário escrito e commitado antes de rodar.
- **[decisão]** Pausa a pedido do RM para estudar antes do passo 4. Resultado: `docs/MAPA-DO-CLIENTE.md` (inicialização, carregamento, fluxo do login ao mundo, decisões D1–D5 e plano 4a–4e com critérios). Aguarda aprovação do RM.
- **[fracasso]** A conversão da cena inicial perdeu os 31 ScriptableObjects soltos do `sharedassets0` (entre eles o `CachingManifest` e o `guixdtdatas`): `Inicio.unity` salvou `fileID: 0`. O relatório "0 sem alvo" só media a ligação em memória. Lição: conferir referências no arquivo salvo, não só em memória.
- **[medição]** Manifesto original: 351 arquivos em 7 grupos; os 32 tiles sem conteúdo não estão nele. Os 6 bundles do login têm 8.149 caminhos originais; os 692 áudios são Ogg Vorbis.
- **[sucesso]** Mundo inteiro em AssetBundles: 170 tiles, deduplicação de texturas (10.957 → 4.114), 443 bundles de 287 MB, carregador por distância funcionando no navegador.
- **[fracasso]** Medição de travadas ao cruzar tiles inválida: o painel do navegador estava escondido (página em segundo plano) e o RM clicou durante o teste. Lição: conferir a visibilidade do painel antes de medir desempenho.
- **[sucesso]** Fase 1: cifra sem vazamento de memória (0 diferenças em 20.000 pacotes contra a original); entrada no mundo pelo navegador (criação de personagem, shard pela 2ª ponte, `PC_ENTER_SUCC` e `PC_TICK` decifrados). Lista: 15 provados.
- **[marco]** Fase 0 concluída. S6a: 9 tiles convertidos rodam a 60 FPS em 1600×900 no navegador (193 MB). S6b: o cliente original faz login no OpenFusion pelo navegador, com `csSocketManager` e estruturas originais sobre WebSocket (IL2CPP). Lista de portabilidade: 5 provados, 1 portado.
- **[decisão]** ADR-0001 aceita pelo RM: converter os assets no editor.
- **[fracasso]** 1º build WebGL do S6 falhou: o código original chama `UnityEditor.AssetDatabase.LoadAssetAtPath` (10 pontos), que não existe no player. Corrigido por troca para `Compat25.EditorLoadAssetAtPath`. Lição: compilar no editor não prova o build do player; o S4 só mediu o editor.
- **[marco]** S5 fechado: 740/741 scripts ligados com campos; 40/40 texturas com hash idêntico a implementação independente; cena inicial com 8/8 scripts. Descoberta: os 32 tiles sem descrição de tipos dependem de 36 bundles ausentes da beta-20100104. ADR-0001 proposta (converter no editor).
- **[sucesso]** Terreno com cor natural: shader difuso legado no lugar do padrão (que lia o alfa como brilho). Lightmap do terreno estourou pelo caminho nativo (codificação WebGL); vai para shader próprio.
- **[fracasso]** Chão azul no tile: resolvi a referência da camada duas vezes (a segunda a partir do arquivo de destino) e usei alfas crus. Achado por controle (nome do objeto em cada externo). Lição: uma referência PPtr se resolve uma vez, sempre a partir do arquivo que a contém.
- **[sucesso]** S5: primeiras imagens do jogo no Unity 6 — roupas em bind pose (12/12 vértices iguais ao arquivo), esqueleto com animação (45/45 ossos), tile `Map_11_09` com terreno e objetos.
- **[fracasso]** Primeiro print do tile só com silhueta: usei `fogDepth` como distância. A fórmula real (densidade × 0,01, neblina exponencial) estava no `cnPlayerCamera` decompilado. Lição: valor de dado sem unidade se procura no código original antes de usar.
- **[decisão]** RM aprovou duas versões do cliente com um código só: perfil Original (estável) e perfil Melhorado (em desenvolvimento), cada um com seu endereço, mesmo servidor. Registrado em `docs/PLANO.md`.
- **[sucesso]** S4: o código inteiro do cliente compila no Unity 6.3 com 0 erros (1.101 na etapa A). O atualizador de API resolveu os atalhos; `Compat25.cs` e 17 trocas resolveram o resto; `AnonymousMethods=false` no ilspycmd dispensou o FFSpy.
- **[decisão]** Licença Unity Personal ativada com login do RM; termos aceitos com autorização dele.
- **[sucesso]** S3: login pelo navegador através do websockify, com a chave nova nos dois sentidos; a gravação da ponte, decifrada à parte, bate com os logs (`tests/bench/2026-11-16-s3-ponte-login/`).
- **[sucesso]** S1: OpenFusion compila em 5,6 s numa cópia local; escuta em 23100/23101.
- **[fracasso]** A primeira checagem do S1 deu falso positivo: as portas 23000/23001 eram de um servidor antigo (PID 49743, de uma pasta apagada). Lição: confira o dono da porta e o log do processo, não só a porta.
- **[fracasso]** O gerador da lista contou todos os pacotes servidor→cliente como enviados, porque `core/Packets.cpp` é uma tabela de nomes; e o `\b` não pegava `sP_..._` do `INITSTRUCT`. Corrigido e conferido contra `grep`: 188 enviados.
- **[medição]** S0: decompilação com ilspycmd 11.2; com a referência do Unity 6, os tipos desconhecidos caem de 16.929 para 1.034. Corrotinas (129) saem como máquinas de estado, sem `yield`.

- **[decisão]** Plano aprovado pelo RM (`docs/PLANO.md`): portar o cliente original para Unity 6 Web, sem reescrever; ponte WebSocket→TCP na frente do OpenFusion intacto; só servidor próprio; arte do modo melhorado = original realçado.
- **[medição]** Cliente: `Assembly - CSharp.dll` 1,7 MB, sem ofuscação, interface OnGUI. Protocolo: 505 tipos de pacote; o servidor trata 10 no login e 115 no shard. Assets: 587 arquivos serializados (versão 6) lidos sem falha; 563.811 objetos, 188 shaders em cerca de 18 famílias, 1 luz em tempo real, 44.708 componentes de script de 147 classes. Detalhe em `docs/PLANO.md`.
- **[pesquisa]** Não existe cliente de FusionFall no navegador. AssetRipper declara suporte só a partir do Unity 3.5. Candidatos a reaproveitar: OpenFusion-Pocket, UnityPackFF, ff-unpack, FFSpy, ffproto.

- **[marco]** Projeto aberto do zero. O projeto anterior (`fusionfall-web`) e todos os derivados foram apagados por decisão do RM. Clones limpos do OpenFusion (`a83e331`) e do OpenFusionLauncher (`efffc01`) em `vendor/`. Arquivos originais da versão `beta-20100104` baixados de novo do CDN por `scripts/baixar-assets.py`, com o SHA-256 conferido contra o manifesto oficial.

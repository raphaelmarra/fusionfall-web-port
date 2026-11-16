# S6a — Resultados (2026-11-16)

**Veredito: PASSOU** (aceito pelo RM em 2026-11-16).

## Montagem

- 9 tiles (`Map_04_04` a `Map_06_06`) convertidos em prefabs nativos por `S6Converte.Converte`: 24 s; 2.669 malhas, 2.276 materiais, 1.788 texturas (DXT), 9 terrenos; 216 MB de assets (`conversao.tsv`). Texturas compartilhadas entre tiles ficaram duplicadas (uma cópia por tile): a corrigir na etapa dos AssetBundles.
- Cena de teste com os 9 prefabs, neblina da zona e a câmera `S6Voo` num percurso fixo de 60 s; sem scripts do jogo.
- Build WebGL (IL2CPP) por `S6Converte.MontaECompila`: 1,0 min, 0 erros, 115 MB (91 MB de dados, 29 MB de WASM, sem compressão). O 1º build falhou por `UnityEditor.AssetDatabase` no código do jogo; corrigido por troca.
- Servido por HTTP local, aberto no navegador embutido (Chromium) no M5 Pro.

## Medições (rodadas com uma variável por vez)

| Rodada | Resolução | Cache | Média | Pior segundo | Pior quadro | Memória | 1º quadro |
|---|---|---|---|---|---|---|---|
| 1 (base) | 3200×1800 (Retina) | frio | 52,8 FPS | 9,0 FPS | 450 ms | 193 MB alocados / 215 reservados | 2,53 s |
| 2 | 1600×900 | quente | **60,0 FPS** | **60,0 FPS** | **25 ms** | 193 / 215 MB | 2,32 s |
| 3 | 3200×1800 (Retina) | quente | 48,6 FPS | 20,6 FPS | 51 ms | 193 / 215 MB | — |

Carga: 18.085 renderizadores e 9 terrenos, sem agrupamento de desenho. 60 FPS é o teto da sincronia de tela.

| Critério | Resultado |
|---|---|
| 1. Build e página sem erro | Passou (só avisos `getInternalformatParameter` do WebGL) |
| 2. ≥ 60 FPS em 1600×900 | Passou na rodada 2 |
| 3. Memória < 2 GB | Passou: 215 MB reservados |
| 4. Tempo até o 1º quadro | 2,3 a 2,5 s (servidor local) |
| 5. Tamanho do build | 115 MB sem compressão |

**Leitura das rodadas:** a rodada 3 separa as causas. As travadas longas da rodada 1 (pior quadro 450 ms) eram de primeira carga (compilação de shader e envio de textura) e caem para 51 ms com o cache quente. A resolução Retina sozinha custa cerca de 20% (4× mais pixels, sem agrupamento de desenho). Para 60 FPS em Retina e sem travada na primeira carga: agrupamento de desenho, aquecimento de shaders e AssetBundles sem texturas duplicadas — trabalho da Fase 1.

# S6b — Resultados (2026-11-16)

**Veredito: PASSOU.** O cliente original faz login no OpenFusion de dentro do navegador.

## O que mudou no código original

- `csSocket.cs` reescrito sobre `ITransporte` (`Scripts/FusionFall/Rede/Transporte.cs`): `TransporteTcp` (editor e desktop, leitura no laço principal, sem thread) e `TransporteWebSocket` (build Web, plugin `Plugins/WebGL/FFWebSocket.jslib`). Mantidos: interface pública, cifra no envio, prefixo de tamanho, remontagem dos pacotes e reação à queda (evento 18, mensagem 216). A versão decompilada original segue no commit `10def0e`.
- `csSocketManager.Shutdown`: fecha pelo transporte (antes usava o `NetworkStream` do TCP).
- Regra de endereço no build Web (local): mesma máquina da página, porta TCP + 100.

## Evidência

| Critério | Resultado | Evidência |
|---|---|---|
| 1. Build e página | Passou | Build WebGL de 35 MB em 0,5 min, 0 erros |
| 2. `LOGIN_SUCC` decifrado pelo código original | Passou | Console: `REQ_LOGIN enviado (468 bytes)`; `LOGIN_SUCC: szID igual ao enviado; personagens 0` |
| 3. Troca de chave e `LIVE_CHECK` | Passou | Console: `LIVE_CHECK decifrado com a chave nova; resposta 1 enviada`. Servidor: `received P_CL2LS_REQ_LOGIN`, `New account. Welcome s6b511137 [2]`, `received P_CL2LS_REP_LIVE_CHECK` |
| 4. `Marshal` no IL2CPP | Passou | `SetStruct` e `GetStructT` com texto Unicode (`szID`) e `ulong` funcionaram |
| 5. `vendor/OpenFusion` intacto | Passou | 0 linhas no `git status` |

## Riscos registrados

- `csSocketManager.Encrypt_xor_64bit` (original) aloca 8 bytes com `Marshal.AllocHGlobal` a cada 8 bytes de pacote e nunca libera: vazamento de memória que cresce com a sessão no navegador. Corrigir na Fase 1.
- O shard (porta 23101) ainda não foi exercitado.

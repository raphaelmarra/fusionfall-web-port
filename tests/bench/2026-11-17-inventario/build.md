# Inventário — build, página, configurações, infraestrutura e pipeline (subagente, 2026-11-17)

Só leitura. Leitores do original copiados para `tools/varredura/original/` (maindata.py, tile_rs.py, le_valor.py).

## Página e escala

- Original (mainData, PlayerSettings 129): tamanho Web padrão **1020×638**; janela 1024×768; `runInBackground` true. A interface usa 1020 como referência e só reduz (`cnOptionMode.cs:769`).
- Hoje: `Compila` fixa 1024×768 (`ConversorDeBundles.cs:341`); CSS fixo (`index.html:110-111`); contêiner centrado com `translate(-50%,-50%)` (`style.css:3`). Numa janela de 352×652 isso dá x≈−336, y≈−77 (medido no navegador: −345, −79). Buffer = CSS × DPR.
- Correção (perfil Original): buffer lógico 1020×638 (`matchWebGLToCanvasSize=false`), CSS escalado por `min(L/1020, A/638)` com faixas pretas; `SetResolution` sem efeito em janela no WebGL.

| ID | Problema ou falta | Evidência | Estado | Como resolver | Esf. |
|---|---|---|---|---|---|
| B01 | Canvas 1024×768 fixo e contêiner centrado sai da janela | `index.html:110-111`; `style.css:3` | MEDIDO | modelo próprio com faixas e proporção fixa | M |
| B02 | Resolução lógica 1024×768; original 1020×638 | `ConversorDeBundles.cs:341`; mainData | MEDIDO | 1020×638 no perfil Original | P |
| B03 | DPR 2 dobra o buffer; interface parece menor; custo sobe | `framework.js:7669`; S6 | MEDIDO (mecanismo) | `devicePixelRatio=1` | P |
| B04 | `SetResolution(1024,768)` na carga disputa com a página | `cnOption.cs:256`; `GlobalManager.cs:227` | HIPÓTESE | desviar no WebGL | P |
| B05 | Modelo padrão do Unity, alterado por troca de texto | `index.html`; `ConversorDeBundles.cs:368-370` | MEDIDO | `Assets/WebGLTemplates` versionado | P |
| B06 | Tela cheia e trava do cursor pedem gesto | riscos.py U32 | NÃO MEDIDO | testar no robô | M |
| B07 | Build dev: console sobre o jogo, wasm 88,6 MB | `ProjectSettings.asset:563,567` | MEDIDO | dois alvos: dev e produção | P |
| B08 | Build de produção nunca medida | — | NÃO MEDIDO | compilar e medir | P |
| B09 | Exceções completas custam tamanho e velocidade | RISCOS §4 | HIPÓTESE | medir; reduzir NRE | M |
| B10 | `autologin.json` com login e senha de teste servido por HTTP | `ConversorDeBundles.cs:379` | MEDIDO | só no dev, fora da pasta pública | P |
| B11 | Perfis Original e Melhorado não existem | `find` | MEDIDO | dois perfis, mesmo código | M |
| B12 | `companyName`/`productName` "DefaultCompany"/"client"; original "Grigon"/"FusionFall" | `ProjectSettings.asset:15-16` | MEDIDO | copiar | P |
| B13 | Compressão desligada: 108,5 MB crus; gzip ≈ 28,6 MB | `Compila:339` | MEDIDO | Brotli ou gzip com `Content-Encoding` | P |
| B14 | `http.server`: HTTP/1.0, sem compressão, cache nem ETag | `curl -I` | MEDIDO | servidor pequeno com cabeçalhos | P |
| B15 | Bundles crescem ≈3,7× (137 → 511 MB); versão inteira passaria de 1,6 GB | soma; gzip | MEDIDO (parte) | medir LZMA x LZ4 e duplicação | G |
| B16 | Nomes sem hash podem servir bundle velho | `Compat25.cs:105` | HIPÓTESE | hash do manifesto em todo pedido | P |
| B17 | `runInBackground` 0 (original 1); servidor derruba após 60 s | `ProjectSettings.asset:89`; config.ini | MEDIDO (divergência) | pôr 1 | P |
| B18 | Doppler 1 (original 0) | `AudioManager.asset` | MEDIDO | pôr 0 | P |
| B19 | Eixos do Input divergentes (sensibilidade 0,1 x 0,03; zona morta; eixos extras) | `InputManager.asset:105-130` | MEDIDO | copiar os 13 eixos do mainData | P |
| B20 | Qualidade: original "Good"; projeto "High" | `QualitySettings.asset` | MEDIDO | copiar o nível Good | P |
| B21 | Ambiente: original Flat 0,2 sem skybox nos 170 tiles; convertido modo Skybox com céu padrão | tile_rs.py 170/170 | MEDIDO (dado) | RenderSettings Flat 0,2 em cada cena | P |
| B22 | Sono da física diferente | `DynamicsManager.asset:11` | HIPÓTESE (efeito) | calibrar | P |
| B23 | Camada 5 "UI" no projeto, vazia no original | TagManager | MEDIDO | registrar, não mudar | P |
| B24 | Memória no jogo real nunca medida | `ProjectSettings.asset:578-583` | NÃO MEDIDO | medir pico em 20 tiles | M |
| B25 | Bundles nunca descarregam | `Compat25.cs:44,116`; DongLoader | HIPÓTESE (vazamento) | UnloadSceneAsync + Unload | M |
| B26 | Texturas DXT sem S3TC no navegador sobem memória | `ConversorDeBundles.cs:232` | HIPÓTESE | medir no Safari | M |
| B27 | Carga síncrona; 36 s parados depois do LOGIN_SUCC | `Compat25.cs:133` | MEDIDO (travada) | carga assíncrona real | G |
| B28 | Compilação de shader e LZ4 no thread principal | `webGLThreadsSupport: 0` | HIPÓTESE | ShaderVariantCollection | M |
| B29 | Travada ao cruzar tile inconclusiva | f1-mundo-em-bundles | NÃO MEDIDO | medir pelo robô | P |
| B30 | Sem comando único: 6+ métodos; 42 de 181 resourceFiles e 38 de 170 tiles | `ConversorDeBundles.cs:20-23` | MEDIDO | script único: tiles → bundles → auditoria → amostra → build | M |
| B31 | 169 de 170 prefabs de tile são de 16/11; correções de 17/11 não chegaram | `ls -T`; git log | MEDIDO | versão do conversor em cada prefab | M |
| B32 | Sem conversão incremental; rodada de 80 arquivos ≈ 18 min (335 s num só bundle) | log | MEDIDO | cache por hash + versão | G |
| B33 | Conservação: 44.989 slots nulos, 44.651 sem malha, 36.049 scripts → 0 | conservacao-tiles.tsv | MEDIDO | ligar scripts nos tiles e auditar depois do B31 | G |
| B34 | Auditoria não bloqueia a rodada | `ConversorDeBundles.cs:66-79` | MEDIDO | falhar com divergência > 0 | P |
| B35 | `ValidaAmostra` cobre 5 classes; material 0/30 por erro do validador | `ValidaAmostra.cs:101-180` | MEDIDO | corrigir e cobrir tiles, shaders, partículas | M |
| B36 | Relatórios sobrescrevem bancadas antigas | git status | MEDIDO | pasta datada por rodada | P |
| B37 | Tempo por fase não registrado | logs | MEDIDO | gravar fase e segundos | P |
| B38 | Sem robô de navegador | grep | MEDIDO | robô sem janela: eventos, FPS, travadas, ffLog | M |
| B39 | NullReferenceException abertas | M1 | MEDIDO | fila de erros pelo robô | G |
| B40 | Safari e Firefox sem prova | grep: 0 | NÃO MEDIDO | robô nos três | M |
| B41 | Brotli em http://127.0.0.1 | — | HIPÓTESE | gzip no local | P |
| B42 | Subida manual (servidor, 2 pontes, 3 http.server) | ps; lsof | MEDIDO | script de iniciar, parar e conferir | P |
| B43 | Tudo em 127.0.0.1; `loginInfo.php` fixo; outro aparelho não joga | `ConversorDeBundles.cs:363` | MEDIDO | endereço relativo; pontes em 0.0.0.0 ou proxy wss | M |
| B44 | Servidor antigo nas portas 23000/23001 | PENDENCIAS.md | MEDIDO | decisão do RM | P |
| B45 | Login manual sem `?auto=1` nunca testado; contas automáticas com nível 1 | config.ini | MEDIDO (config) | testar; decidir nível da conta do RM | P |
| B46 | Banco grava a cada 240 s | config.ini | MEDIDO | 30–60 s | P |

## Provado

Servidor local (S1); ponte (S3); cifra; compilação (S4) e build WebGL sem erro; login, shard e mundo (M1); tempo e física iguais ao original (passo 0,0334, gravidade, quique, solver, velocidade angular 7, raycast sem trigger); 25 tags e camadas principais iguais; espaço Gamma; transporte pronto para wss e outro host; manifesto dos bundles no build; cache de dados ligado; 60 FPS a 1600×900 numa cena de teste.

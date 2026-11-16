# S0 — Resultados (2026-11-16)

**Veredito: PASSOU EM PARTE.** Os critérios 2 e 4 passaram. O critério 1 tem escolha provisória, porque a decisão depende de medição no S5 e no S6. O critério 3 passou com duas falhas de qualidade, que têm causa conhecida.

## 1. Projetos existentes (lidos como dado)

Leitura feita por um agente só de leitura; os pontos centrais foram conferidos no arquivo.

| Projeto | O que serve | Limite |
|---|---|---|
| OpenFusion-Pocket (MIT; 306 arquivos C#, 49 mil linhas) | Leitor em C# do formato v6: `Unity25/SerializedFile.cs:38` aceita só a versão 6, que é a nossa. Reconstrói malha com skin, clipes, terreno, partículas e neblina. Tem a cripto do protocolo, e a rede usa um `Stream` trocável (`Net/GameSession.cs:45`) | Reescreveu a lógica do jogo em vez de usar o C# original. Trata cerca de 10 tipos de script à mão, não os 147. A rede usa `TcpClient` e `Task.Run` (`GameSession.cs:59`), o que não roda no navegador. Shaders aproximados. UI e fontes originais embutidas ficam fora da MIT: não copiar |
| UnityPackFF (Python, MIT) | Lê typetrees v6, malha com bind pose e skin, animação, terreno; scripts saem como dicionários | Python: serve de referência e de gabarito, não de importador no editor |
| ff-unpack (MIT) | Exporta tiles com scripts e campos, ajustes de cena, terreno e lightmap em JSON e glTF; cobre a build 104 | Rota por glTF; partículas dos efeitos não saem. Serve de gabarito offline |
| ffproto (MIT) | Descrição em JSON de todos os pacotes da 104, com gerador de C# | — |
| FFSpy | CLI `ICSharpCode.Decompiler.Console` (net6.0) | O clone raso não mostra o que mudou em relação ao ILSpy |
| ffrunner (MIT) | Responde `loginInfo.php` e `assetInfo.php` com argumentos da linha de comando (`requests.c:47-50`) | — |

**Escolha em aberto até o S5.** O leitor v6 do OpenFusion-Pocket é reaproveitável nas duas opções. Mas o Pocket trata só cerca de 10 tipos de script e ignora o resto, e o critério do plano exige preservar os componentes de script com os campos. O código original pede assets por `AssetBundle` (145 ocorrências) e `LoadLevel` (8). A restrição que decide: qual opção faz essas chamadas devolverem objetos com os scripts ligados. Isso só se mede no S5.

**Risco novo:** 32 tiles (`Map_16_12` a `Map_23_15`) não trazem a descrição de tipos; o ff-unpack não lê esses tiles. A minha leitura abriu a tabela de objetos deles sem falha. Hipótese a provar no S5: os mesmos tipos e scripts têm a descrição nos outros 170 tiles, e essa descrição serve para ler os 32.

## 2. Extração do `main.unity3d`

`scripts/extrair-main.py` grava 17 arquivos em `derived/beta-20100104/main/` e confere o hash da origem com o manifesto oficial. Duas rodadas deram o mesmo `manifesto.json`.

## 3. Decompilação (ilspycmd 11.2)

- `Assembly-CSharp`: 847 arquivos, 149.583 linhas. `Assembly-CSharp-firstpass`: 230 arquivos, 28.227 linhas. Sem erro fatal.
- **Falha 1, corrotinas:** 129 métodos `IEnumerator`; nenhum saiu com `yield return`. Eles devolvem a classe gerada pelo compilador do Mono (`_003C_003Ec__CompilerGenerated11`), com a máquina de estados à mão. O código é C# válido, mas difícil de manter. O FFSpy deve resolver isso; o S4 compara.
- **Falha 2, tipos desconhecidos:** 16.929 comentários `Unknown result type (might be due to invalid IL or missing references)`. Causa: falta a `UnityEngine.dll` como referência; ela fica no Web Player, não no bundle. Próximo passo: decompilar de novo com a `UnityEngine.dll` do Unity 6 como referência.
- APIs antigas a substituir, em ocorrências no código: `Marshal` 475; atalhos como `.renderer` e `.animation` 406; `AssetBundle` 145; `void OnGUI` 55; partículas legadas 44; `PlayerPrefs` 44; `.active` 33; `WWW` 30; `Resources.Load` 18; `ExternalCall` 15; `Thread` 11; `LoadLevel` 8; `MovieTexture` 4; `GUIText` ou `GUITexture` 1. Nenhum uso direto de `Socket` com esse nome.

## 4. Originais intactos

`python3 -I scripts/baixar-assets.py` → `beta-20100104: 384/384 com hash oficial; falhas: []`.

## Falta no S0

- ~~`scripts/gerar-checklist.py`~~ feito: `docs/paridade/` com 981 itens.
- Medir as corrotinas com o FFSpy (no S4).

## Atualização: decompilação com a referência do Unity 6 (2026-11-16)

Com a `UnityEngine.dll` do Unity 6.3 (`6000.3.28f1`) como referência (`derived/beta-20100104/src-u6/`):

| Medida | Sem referência | Com referência do Unity 6 |
|---|---|---|
| Linhas | 177.810 | 159.866 |
| `Unknown result type` | 16.929 | 1.034 (−94%) |
| `goto IL_` | 313 | 309 |

Os 1.034 restantes devem ser APIs que saíram do Unity moderno; o S4 mede esses casos como erros de compilação. A falha 1 (corrotinas) não muda com a referência.

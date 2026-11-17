# L03 — resultados

Critérios em `cenario.md`. Todos os comandos rodaram com `python3 -I`, sem Unity. As saídas completas ficam em `antes/` e `depois/`.

## Veredito

| # | Critério | Resultado | Antes → depois |
|---|---|---|---|
| 1 | R20 acha o argumento nomeado | PASSOU | 0 → 1 ocorrência (`csSocketData.cs:68`); nenhuma outra regra mudou |
| 2 | Ids de pacote iguais ao `Defines.hpp` | PASSOU | 503 → 505 itens; 9 ids truncados → 11 nomes inteiros; conjunto igual ao `Defines.hpp` (505 = 505) |
| 3 | Bloco D por regra, com os 18 nomes | PASSOU | 54 → 79 itens; os 18 presentes; 7 extras listados |
| 4 | Provas do M1 pelo mecanismo de hoje | PASSOU | 15 → 19 provados |
| 5 | Resumo antes e depois, ids únicos | PASSOU | 981 → 1.008 itens (981 + 2 + 25); 1.008 ids únicos; terceira rodada com itens idênticos |
| 6 | Inventário de dados lido do conversor | PASSOU | converte 24 → 27; SEM CONVERSOR 31 → 16; "fora: sem conteúdo" 0 → 12 |

## 1. `tools/varredura/riscos.py`, regra R20

A regex aceita agora `, true)` e `, fDeleteOld: true)`.

```
antes:  R20   médio     0 ocorr. em   0 arq.  StructureToPtr com fDeleteOld verdadeiro
depois: R20   médio     1 ocorr. em   1 arq.  StructureToPtr com fDeleteOld verdadeiro  [csSocketData.cs:1]
regras que mudaram: {'R20': (0, 1)}
R20 exemplos: [['client/Assets/Scripts/FusionFall/csSocketData.cs', 68, 'Marshal.StructureToPtr(o, m_pBuff, fDeleteOld: true);']]
teste da regex: ", true)" casa; ", fDeleteOld: true)" casa; ", false)" e ", fDeleteOld: false)" não casam
```

## 2. `scripts/gerar-checklist.py`

### 2a. Nomes de pacote com "s" minúsculo

A classe `[A-Z0-9_]+` virou `[A-Za-z0-9_]+` nos 5 pontos (Defines, `REGISTER_SHARD_PACKET`, `case P_CL2LS`, envio no `.cpp` e nomes citados no cliente). O lookbehind da linha de envio não mudou: ele aceita o `s` de `sP_`.

```
pacotes: 505 Defines: 505 iguais: True só lista: [] só Defines: []
  pacote:P_CL2FE_REQ_PC_ATTACK_CHARs pendente Combat.cpp citado
  pacote:P_CL2FE_REQ_PC_ATTACK_NPCs pendente Combat.cpp citado
  pacote:P_CL2FE_REQ_PC_KILL_QUEST_NPCs fora-do-teto não trata citado
  pacote:P_FE2CL_CHARACTER_ATTACK_CHARACTERs fora-do-teto não trata citado
  pacote:P_FE2CL_NPC_ATTACK_CHARs fora-do-teto não trata citado
  pacote:P_FE2CL_NPC_ATTACK_PCs pendente Combat.cpp citado
  pacote:P_FE2CL_PC_ATTACK_CHARs pendente Combat.cpp citado
  pacote:P_FE2CL_PC_ATTACK_CHARs_SUCC pendente Combat.cpp citado
  pacote:P_FE2CL_PC_ATTACK_NPCs pendente Combat.cpp citado
  pacote:P_FE2CL_PC_ATTACK_NPCs_SUCC pendente Combat.cpp citado
  pacote:P_FE2CL_REP_PC_KILL_QUEST_NPCs_SUCC pendente Missions.cpp citado
não citados no cliente: 0
```

Antes, os pares `ATTACK_CHARs`/`ATTACK_CHARs_SUCC` e `ATTACK_NPCs`/`ATTACK_NPCs_SUCC` viravam um id só cada. Por isso 11 nomes davam 9 ids. Os "4 pacotes sem uso no cliente" não se reproduzem: antes e depois, 0 pacote aparece como não citado.

### 2b. Janelas desenhadas por outro script

O bloco D entra por três regras, na ordem, e cada item grava a sua no campo `regra`:

1. `declara OnGUI`: o arquivo declara `void OnGUI`.
2. `desenhada por outro script`: o arquivo chama desenho do `GUI`/`GUILayout` sem `OnGUI` próprio. Essas funções só valem dentro de um `OnGUI`.
3. `prefixo CnGui`: a classe segue a convenção de nome da interface do original. Só o `CnGuiLoadingScreenTips` entra por ela: ele não desenha, entrega o texto das dicas ao `AssetLoader` (`AssetLoader.cs:2164-2168`).

```
bloco D por regra: Counter({'declara OnGUI': 54, 'desenhada por outro script': 24, 'prefixo CnGui': 1})
dos 18 pedidos, ausentes: []
extras (fora dos 18 e sem OnGUI): ['CnGuiGroup_info', 'CnGuiMonster_info', 'CnGuiNano_info', 'FloatingPoint', 'GameCondition', 'HUDFPS', 'cnGuiFirstUse']
```

Os 7 extras não têm decisão de teto. O `HUDFPS` pode ser ferramenta de teste (item I26 de `interface.md`).

O gerador agora para com erro se dois itens tiverem o mesmo id: o estado é preservado pelo id.

### 2c. Provas do M1

O mecanismo de hoje vem do commit `adc31b3`: `estado` = `provado` e `evidencia` gravados no `checklist.json`, e o gerador preserva os dois. O script `marca_m1.py` (nesta pasta) aplica esse mecanismo e falha se um id não existir.

```
$ python3 -I tests/bench/2026-11-17-l03-ferramentas/marca_m1.py
pacote:P_CL2FE_REQ_PC_LOADING_COMPLETE: pendente -> provado
pacote:P_CL2FE_REQ_PC_MOVE: pendente -> provado
pacote:P_CL2FE_REQ_PC_STOP: pendente -> provado
pacote:P_FE2CL_REP_PC_LOADING_COMPLETE_SUCC: pendente -> provado
```

- As 3 REQ estão no log do servidor do M1 (critérios 2 e 5 de `tests/bench/2026-11-17-m1-mundo/resultados.md`).
- A resposta `P_FE2CL_REP_PC_LOADING_COMPLETE_SUCC` é inferida pelo código, e a evidência diz isso. O servidor sempre responde (`PlayerManager.cpp:371`). O cliente só manda `PC_MOVE` com `IsReadyForPlay()` verdadeiro (`cnAvatarThirdPersonMove.cs:816-820`, `MovePacket` na 1028, decompilado). O `bDongReadySucc` só vira verdadeiro nessa resposta (`GameFrame.cs:4641`) ou no `WARP_USE_NPC_FAIL` (2628), que o M1 não usou.
- A outra origem da mesma resposta é o servidor virtual do tutorial (`cnVirtualServer.cs:666`). Ela fica excluída: com `bVirtualServer` ligado, o cliente não manda nada ao servidor real (`cnNetworkManager.ReceiveSendPacket`). O servidor real recebeu `LOADING_COMPLETE` e `PC_MOVE`, então o servidor virtual estava desligado. A evidência gravada diz isso.
- `P_FE2CL_PC_MOVE` e `P_FE2CL_PC_STOP` ficaram pendentes: o servidor manda esses pacotes só aos outros jogadores (`PlayerManager::sendToViewable` pula o próprio socket), e o M1 teve um jogador.

Depois da marcação, o gerador rodou duas vezes. A segunda rodada deu itens idênticos à primeira: as provas ficam preservadas.

**Regressão de estado:** nos 972 ids comuns a `antes/checklist.json` e `depois/checklist.json`, só 4 itens mudaram algum campo (fora o campo novo `regra`). São as 4 provas acima. Saíram os 9 ids truncados; entraram 36 ids (11 pacotes inteiros e 25 janelas).

```
ids comuns: 972 | só antes: 9 | só depois: 36
ids comuns com campo mudado (fora 'regra'): 4
  pacote:P_CL2FE_REQ_PC_LOADING_COMPLETE ['evidencia', 'estado']
  pacote:P_CL2FE_REQ_PC_MOVE ['evidencia', 'estado']
  pacote:P_CL2FE_REQ_PC_STOP ['evidencia', 'estado']
  pacote:P_FE2CL_REP_PC_LOADING_COMPLETE_SUCC ['evidencia', 'estado']
```

### 2d. Resumo da lista de portabilidade

Antes (código sem correção, mesmo resultado do `RESUMO.md` commitado):

| Bloco | pendente | portado | provado | fora-do-teto | Total |
|---|---|---|---|---|---|
| A. Rede e sessão | 12 | 0 | 11 | 15 | 38 |
| B. Sistemas de jogo | 287 | 0 | 3 | 175 | 465 |
| C. Sistemas só do cliente | 8 | 0 | 0 | 0 | 8 |
| D. Interface | 54 | 0 | 0 | 0 | 54 |
| E. Assets | 399 | 0 | 0 | 0 | 399 |
| F. Recursos do motor | 12 | 1 | 0 | 0 | 13 |
| G. Infraestrutura | 3 | 0 | 1 | 0 | 4 |
| **Total** | **775** | **1** | **15** | **190** | **981** |

Provado no navegador: 15 de 791 itens dentro do teto.

Depois:

| Bloco | pendente | portado | provado | fora-do-teto | Total |
|---|---|---|---|---|---|
| A. Rede e sessão | 12 | 0 | 11 | 15 | 38 |
| B. Sistemas de jogo | 285 | 0 | 7 | 175 | 467 |
| C. Sistemas só do cliente | 8 | 0 | 0 | 0 | 8 |
| D. Interface | 79 | 0 | 0 | 0 | 79 |
| E. Assets | 399 | 0 | 0 | 0 | 399 |
| F. Recursos do motor | 12 | 1 | 0 | 0 | 13 |
| G. Infraestrutura | 3 | 0 | 1 | 0 | 4 |
| **Total** | **798** | **1** | **19** | **190** | **1.008** |

Provado no navegador: 19 de 818 itens dentro do teto.

## 3. `tools/varredura/inventario_dados.py`

- **CONVERTE:** sai da leitura do `S5Tile.cs`, com a função de cada classe no comentário. A mudança real é 12, 15 e 26 (partículas: `Animador`, `Emissor`, `Renderizador`, no `Nativo`). A classe 64 já estava no conjunto: o "SEM CONVERSOR" do 64 no `motor.md` não se reproduz.
- **Checagem contra o conversor:** o script lê os `case N:` só nos corpos de `Nativo` e `LigaComponentes`. O switch de tags do mesmo arquivo usa `case 1..7` e fica fora. Com o conjunto velho, a checagem acusaria `[12, 15, 26]`; com o novo, "nenhum".
- **Sem conteúdo:** o script soma os bytes de cada classe, lidos por `scripts/unity25.py`. A classe com 0 bytes em todos os objetos vira "fora: sem conteúdo".
  - As 7 do A29 (7, 29, 31, 35, 46, 63 e 127): 203 objetos cada, 0 bytes. Confirmado.
  - Extras pela mesma regra: 30, 52, 71, 98 e 155, com 1 objeto de 0 bytes cada.
- **Nome da 127:** saiu `HaloLayer`. A árvore de tipos diz `GameManager`; um `HaloLayer` seria `Behaviour`, como a 124. Classe sem nome conhecido mostra o tipo-raiz da árvore, por exemplo `classe 127 (GameManager)`.

```
antes:  {'converte': 24, 'SEM CONVERSOR': 31, 'fora': 8}
depois: {'converte': 27, 'fora': 8, 'fora: sem conteúdo': 12, 'SEM CONVERSOR': 16}
mudaram: 12, 15, 26: SEM CONVERSOR -> converte
         7, 29, 30, 31, 35, 46, 52, 63, 71, 98, 127, 155: SEM CONVERSOR -> fora: sem conteúdo
case lidos: [4, 12, 15, 20, 23, 26, 33, 54, 64, 65, 81, 82, 108, 111, 114, 131, 132, 135, 136, 137, 143]
case do conversor (Nativo, LigaComponentes) fora do CONVERTE e presentes nos dados: nenhum
```

Continuam "SEM CONVERSOR" (16): 1029, 109, 129, 13, 11, 94, 116, 5, 55, 141, 47, 149, 92 (GUILayer), 124 (FlareLayer), 45 (Skybox) e 84 (RenderTexture). As 4 últimas são do pacote U05.

## Observações para quem chamou

1. O `S5Tile.cs` mudou durante a leitura (outra trilha edita o arquivo). Por isso o comentário do `CONVERTE` cita funções, não linhas. Exemplo: o `case 64` passou da linha 588 para a 601.
2. O rótulo da classe 48 diz "tradutor ARB→HLSL (a escrever)", mas o `ShaderDe` já liga o shader pelo nome a um porte. O rótulo parece velho. Não mudei: a classificação do shader cabe ao pacote dos shaders.
3. `docs/RISCOS-DO-PORTE.md`, `motor.md` (nota do 64) e `memory_bank/` estão fora do meu limite de escrita. A atualização fica pendente para quem chamou.

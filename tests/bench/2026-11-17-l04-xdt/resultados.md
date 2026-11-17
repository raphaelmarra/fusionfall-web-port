# L04 — resultados

Critérios em `cenario.md`. Comando:

```
python3 -I tools/varredura/xdt_confere.py --saida tests/bench/2026-11-17-l04-xdt
```

Saída completa em `saida.txt`; contagem por lista de cada tabela (148 listas) em `por_tabela.tsv`.

## Veredito

| # | Critério | Resultado | Evidência |
|---|---|---|---|
| 1 | O script roda e grava a saída aqui | PASSOU | `saida.txt`, `por_tabela.tsv`; 1,5 s |
| 2 | Fechamento por tabela | PASSOU | 148 de 148 listas fecham; folhas do JSON 772.069, contadas também por uma caminhada separada (pilha) com o mesmo número |
| 3 | Prova do leitor | PASSOU | `m_iCSUEnemyID` da missão 1 = `740a00000000000000000000` → `[2676, 0, 0]`, igual ao JSON. As diferenças de texto não vêm de defeito do leitor (ver abaixo) |
| 4 | Contagem por tabela, com exemplos | PASSOU | Tabelas abaixo |

## Totais

```
TOTAL: 59644 linhas nos dois lados (0 só no JSON, 0 só no convertido); campos: 772025 iguais, 0 iguais só por
tolerância, 44 diferentes, 0 só no JSON, 0 só no convertido; folhas do JSON 772069; fechamento sim
tabelas só no convertido: nenhuma
folhas por tipo no JSON (iguais/total): {'float': '18548/18548', 'int': '618271/618271', 'lista': '51114/51114', 'str': '84092/84136'}
textos por forma no YAML (iguais/total): {'aspas duplas': '405/405', 'aspas duplas multilinha': '315/318',
  'aspas simples': '15654/15654', 'aspas simples multilinha': '424/424', 'simples': '57850/57850', 'simples multilinha': '9444/9485'}
diferenças por classe: {'texto: espaço duplo na quebra de linha do YAML': 44}
```

- Os nomes de campo são iguais nos dois lados: 0 campo só no JSON e 0 só no convertido.
- Todo float confere no float32, sem precisar de tolerância.
- Todo inteiro e toda lista de inteiros conferem.

## Por tabela (41 tabelas; iguais, diferentes, só no JSON, só no convertido)

| Tabela | Iguais | Diferentes | Só JSON | Só conv. |
|---|---|---|---|---|
| m_pMissionTable | 222.566 | 41 | 0 | 0 |
| m_pHelpTable | 5.697 | 2 | 0 | 0 |
| m_pRulesTable | 126 | 1 | 0 | 0 |
| m_pNpcTable | 276.437 | 0 | 0 | 0 |
| m_pWeaponItemTable | 45.246 | 0 | 0 | 0 |
| m_pChestItemTable | 33.953 | 0 | 0 | 0 |
| m_pShirtsItemTable | 33.659 | 0 | 0 | 0 |
| m_pShoesItemTable | 33.087 | 0 | 0 | 0 |
| m_pPantsItemTable | 32.579 | 0 | 0 | 0 |
| m_pVendorTable | 15.605 | 0 | 0 | 0 |
| m_pHatItemTable | 12.298 | 0 | 0 | 0 |
| m_pChatTable | 7.691 | 0 | 0 | 0 |
| m_pSkillTable | 7.040 | 0 | 0 | 0 |
| m_pQuestItemTable | 6.345 | 0 | 0 | 0 |
| m_pInstanceTable | 5.670 | 0 | 0 | 0 |
| m_pBackItemTable | 4.658 | 0 | 0 | 0 |
| m_pGlassItemTable | 4.298 | 0 | 0 | 0 |
| m_pNanoTable | 3.060 | 0 | 0 | 0 |
| m_pGeneralItemTable | 3.063 | 0 | 0 | 0 |
| m_pHeadItemTable | 2.965 | 0 | 0 | 0 |
| m_pXComTable | 2.160 | 0 | 0 | 0 |
| m_pShinyTable | 1.945 | 0 | 0 | 0 |
| m_pNameTable | 1.804 | 0 | 0 | 0 |
| m_pVehicleItemTable | 1.604 | 0 | 0 | 0 |
| m_pTransportationTable | 1.470 | 0 | 0 | 0 |
| m_pAnimationTable | 1.080 | 0 | 0 | 0 |
| m_pClassSkillTable | 1.064 | 0 | 0 | 0 |
| m_pFaceItemTable | 778 | 0 | 0 | 0 |
| m_pFirstUseTable | 755 | 0 | 0 | 0 |
| m_pAvatarTable | 595 | 0 | 0 | 0 |
| m_pMessageTable | 528 | 0 | 0 | 0 |
| m_pCreationItemTable | 352 | 0 | 0 | 0 |
| m_pFilterTable | 335 | 0 | 0 | 0 |
| m_pEmoteTable | 312 | 0 | 0 | 0 |
| m_pCombiningTable | 304 | 0 | 0 | 0 |
| m_pSkillBookTable | 286 | 0 | 0 | 0 |
| m_pCutSceneTable | 206 | 0 | 0 | 0 |
| m_pEnchantTable | 154 | 0 | 0 | 0 |
| m_pClassTable | 146 | 0 | 0 | 0 |
| m_pGuideTable | 86 | 0 | 0 | 0 |
| m_pConditionTable | 18 | 0 | 0 | 0 |

As 44 diferenças ficam em 3 listas: `m_pMissionStringData` (41), `m_pHelpPageString` (2) e `m_pRulesString` (1).

## As 44 diferenças: espaço duplo na quebra de linha do YAML

Todas têm a mesma forma. O original tem dois espaços ou mais num ponto em que o Unity quebrou a linha. O Unity gravou o primeiro espaço no fim da linha e trocou o último pela quebra:

```
····-·m_pstrNameString:·You·need·to·use·a·Temporal·Stone·to·locate·the·Vortex,·but·
········it·was·stolen·by·the·Verminators·in·Peach·Creek·Estates.
```

- **JSON:** `...the Vortex, but  it was stolen...` (dois espaços).
- **Leitura pela especificação do YAML:** o espaço antes da quebra não é conteúdo. O resultado é `but it` (um espaço).
- **Leitura que mantém o espaço antes da quebra:** `but  it`, igual ao JSON.

O arquivo tem exatamente 44 linhas com espaço no fim antes de uma quebra, fora as chaves vazias. São as 44 diferenças. Com a leitura que mantém o espaço, as 44 ficam iguais e o total vai a 0 diferença.

Mais exemplos (caminho | JSON | convertido pela especificação):

```
m_pMissionTable.m_pMissionStringData[13243].m_pstrNameString | '...since Stickybeard himself!  I want to be just like him!' | '...since Stickybeard himself! I want to be just like him!'
m_pMissionTable.m_pMissionStringData[13247].m_pstrNameString | '...in the Monkey Foothills.  You should probably...' | '...in the Monkey Foothills. You should probably...'
m_pHelpTable.m_pHelpPageString[246].m_strName | '...its efficiency starts to decline.  Eventually...' | '...its efficiency starts to decline. Eventually...'
m_pRulesTable.m_pRulesString[17].m_strName | '...cannot go in   \n       the STYLE slot.' | '...cannot go in   \n the STYLE slot.'
```

No último, o Unity gravou `\n` e 6 espaços antes da quebra, entre aspas duplas. Pela especificação, os 6 espaços somem.

**O que não está provado:** o texto que o jogo recebe depende do leitor de YAML do próprio Unity ao carregar o asset. Se ele seguir a especificação, 44 textos perdem espaço; se ele mantiver o espaço antes da quebra, não há perda. Duas leituras sem rodar o Unity não decidiram:

1. O binário do Unity 6.3 não tem as mensagens do libyaml.
2. O texto `Temporal Stone to locate` não aparece em claro em nenhum arquivo de `client/Library` (busca com `grep -rlaF`, com um e com dois espaços).

A prova pede o Unity: ler `m_pMissionStringData[3157]` no asset carregado e contar os espaços (trilha U, uma linha num script de editor). O efeito máximo é de espaçamento em 44 textos de missão, ajuda e regras. Inteiros, floats e listas não têm diferença: as 44 dependem só da leitura da quebra de linha, não do conversor.

## Controle negativo

Para provar que o comparador acusa diferença, 4 valores do JSON foram alterados em memória (`controle-negativo.txt`):

```
diferenças por classe: {'texto: outra': 1, 'lista de inteiros': 1, 'texto: espaço duplo na quebra de linha do YAML': 44, 'inteiro': 1, 'float': 1}
  texto: outra ('m_pAnimationTable.m_pAvatarData[1].m_szSequenceName', 'deat', 'death')
  lista de inteiros ('m_pMissionTable.m_pMissionData[1].m_iCSUEnemyID', [2677, 0, 0], '740a00000000000000000000')
  inteiro ('m_pNpcTable.m_pNpcData[1].m_iHP', 1261, '1260')
  float ('m_pNpcTable.m_pNpcData[1].m_fScale', 1.8017999522686003, '1.8')
```

As 4 alterações aparecem, cada uma na sua classe.

## Limites do método

- Ficam fora os metadados do objeto (`m_GameObject`, `m_Enabled`, `m_Script`, `m_Name`). O JSON e o YAML usam formas diferentes de referência.
- As linhas casam por índice. Como as listas têm o mesmo tamanho nos dois lados (0 linha sobrando), não há deslocamento.
- O xdt do servidor é o `xdt.json` (build sem `ACADEMY`, `settings.cpp:58`), igual byte a byte ao de `run/openfusion/tdata/`.

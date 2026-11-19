# Camada azul no MY STUFF e no SETTINGS — 2026-11-19

São dois defeitos com causas diferentes. O patch está em `derived/pendente/camada-azul/aplica.py`, preparado e não aplicado.

## MY STUFF — provado: o fundo do Panel_UserClothes cobre os outros painéis

- O GameObject `UserEquip` tem, nesta ordem: CnEquip, Panel_UserClothes, Panel_PCStuffScript, Panel_Equip (`client/Assets/Convertido/Inicio.unity`).
- Os três painéis usam `GUI.depth = 9`: `Panel_UserClothes.cs:741`, `Panel_PCStuffScript.cs:302`, `Panel_Equip.cs:300`. `DrawBack` (depth 10) nunca é chamado.
- O Panel_UserClothes desenha o `panelback` em tela cheia e o `colthback` (`Panel_UserClothes.cs:743-753`).
- Teste r2 (23311): com o inventário aberto, `SendMessage('UserEquip(Clone)','FreeAssets')` anula as três texturas de fundo (`backFillImage`, `backImage`, `backImage2`). Antes: `r2-inventario-sem-fundo/captura-02-inventario-antes.png` (painel esmaecido). Depois: `captura-03-inventario-sem-panelback.png`: a grade, os dois itens, Taros e a coluna EQUIPPED do Panel_Equip aparecem nítidos.
- (b) refutada: o alfa do `panelback`, do `colthback` e do `userequipback` é igual no original e no convertido (`alfa-texturas.py`; centro do panelback: média 243,8 nos dois).
- (c) e (d) refutadas pelo mesmo teste: só tirar as texturas do Panel_UserClothes já revela o painel.
- Hipótese, não medida: a regra exata de desempate do Unity 6 entre scripts de mesmo depth.
- A rodada r1 é inválida: o nome `UserEquip` não existe no jogo ("object UserEquip not found"); o objeto é `UserEquip(Clone)`.
- Correção: `Panel_UserClothes` passa a depth 10, como `Panel_Vendor.cs:658`, `Panel_UserStore.cs:659` e `Panel_Cashmall.cs:601`.

- Desvio: `Panel_UserClothes.cs:741` deixa de ser igual ao original. Risco não medido: o fundo empata em depth 10 com o `cnMainGame` (`cnMainGame.cs:328`, chat e nome do mapa).

## SETTINGS — provado: LPDownFlag vazio na cena convertida

- r5 antiga: `IndexOutOfRangeException` 552 vezes a partir do clique em SETTINGS. r3 (23310, Development Build), mesmo painel vazio: pilha `at cnOptionMode.OnGUI ()`, 260 vezes (`r3.txt`).
- `cnOptionMode.cs:778` lê `LPDownFlag[0..3]` antes de desenhar a janela. Na cena: `LPDownFlag: ` vazio (`Inicio.unity:4046`). No original: tamanho 4 (`lpdownflag-original.py`).
- Causa no conversor: o 2.5 grava `bool[]` como `vector<UInt8>`; `SerializedFile.cs:125` devolve `byte[]`; `S5Tile.cs:1197` só aceita `byte[]` para campo `byte[]` e devolve null; `S5Tile.cs:706` grava null.
- `arrays-cnoptionmode.py`: dos 23 campos array do cnOptionMode, só o `LPDownFlag` difere do original.
- A auditoria não acusou: `S5Tile.cs:706` conta o campo nulo como `ok`.
- Outro campo atingido: `CnGuiChat.bAlert` (3 no original, vazio em `Inicio.unity:13938`). Os demais `public bool[]` de `Scripts/` são vazios no original (`bool-arrays-original.py`, só `main.unity3d`). `Plugins/` não tem `public bool[]`. Campos `bool[]` privados com `[SerializeField]` não foram procurados.
- Correção: o conversor converte `byte[]` em `bool[]`. Depois, a cena precisa ser refeita pela fase `tiles` do `scripts/migrar.sh` (`Migracao.cs:83` chama `ConverteMundo.MontaInicio`, que grava `Inicio.unity` em `ConverteMundo.cs:307`).
- O `aplica.py` foi rodado duas vezes sobre cópias no rascunho: a 2ª rodada diz "já aplicado", e o diff tem só as 3 linhas esperadas.

## Não provado

- O efeito do patch no jogo: falta aplicar, reconverter a cena e fazer o build.
- Panel_BankScript e Panel_Trade também desenham o `panelback` com depth 9 (`Panel_BankScript.cs:333`, `Panel_Trade.cs:822`). Pode ser o mesmo defeito, sem teste.

## Decisão do coordenador (2026-11-19)

- **Não aplicar** a troca `GUI.depth = 9` → `10` no `Panel_UserClothes.cs`: ela muda uma linha do código original.
- Ordem dos componentes do `UserEquip`:
  - original (`main.unity3d`): `CnEquip`, `Panel_UserClothes`, `Panel_PCStuffScript`, `Panel_Equip`;
  - convertido (`Inicio.unity`): a mesma ordem.
  A diferença vem do desempate do motor para o mesmo `GUI.depth`. No 2.5, o `Panel_UserClothes` desenhava primeiro e ficava atrás.
- **Adaptação planejada:** ordem de execução dos scripts (`executionOrder` no `.meta`) para o `Panel_UserClothes` desenhar antes dos outros dois painéis. O sentido do desempate do Unity 6 ainda não foi medido. As duas direções serão testadas no jogo com o Unity livre, com captura do inventário.
- A parte do `bool[]` do `aplica.py` entra como está.

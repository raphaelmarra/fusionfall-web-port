# Grupo 3 — veículo, MY STUFF coberto, tela preta no 2º login do tutorial (2026-11-19)

Estudo só de leitura. Nada em `client/`, `vendor/` ou `game-assets/` foi alterado. Nenhum Unity nem build foi rodado.

Legenda: **[medido]** = lido no código, no log ou na captura. **[cálculo]** = conta feita sobre dado medido, com premissa dita. **[suposição]** = hipótese sem prova.

## 1. Veículo: arrastar o Tempest Jetbike não gera ITEM_MOVE

### O que o código diz

- **[medido]** O botão "HOP ON VEHICLE" do menu acende só com o veículo equipado: `GUI.enabled = cnAvatarStatus2.iEquipSlot[8] > 0` (`MenuChatScript.cs:1454`). No MY STUFF, o botão "HOP ON" depende de `strVehicleName != null` (`Panel_UserClothes.cs:1009`), que vem do mesmo `iEquipSlot[8]` (`Panel_UserClothes.cs:1111-1120`). O botão apagado é efeito: sem `ITEM_MOVE` para o slot 8, ele fica apagado.
- **[medido]** Caminho do arrasto (`InventoryManagerScript.DragButton`, `InventoryManagerScript.cs:3908`):
  1. `MouseDown` no item: `hotControl` = controle do item.
  2. `MouseDrag` no mesmo controle, com `mIsDraggable` = true: `mActiveDragItem` = item e `hotControl` = 0.
  3. `MouseUp` sobre um controle com `mIsDropTarget` = true: `PutItemInEquipSlot` (`InventoryManagerScript.cs:3564`). Para veículo, o slot vira 8 (`:3585-3588`). O evento `(2,3,1)` chega em `CnEquip.ReceiveItemMove` (`CnEquip.cs:325`), que chama `EquipItem` (`CnEquip.cs:371`). `EquipItem` envia `ITEM_MOVE` com `iToSlotNum` = 8 (`CnEquip.cs:473-485`).
- **[medido] A loja não aceita soltura no EQUIPPED.** No `Panel_Equip`, `flag = false` nos modos Vendor, Trade, Bank e Enchant (`Panel_Equip.cs:437-441`), e `flag` é o `mIsDropTarget` dos slots (`:444`, `:462`). É regra do jogo original.
- **[medido] O `/equipitem 1` não cobre veículo.** `UserSlot.ItemEquip` só aceita tipo 0 a 6 (`UserSlot.cs:400-403`). O veículo é tipo 10. O argumento é o tipo do item, não o slot.
- **[medido] A caixa "VEHICLE / EMPTY" do Panel_UserClothes não é alvo.** `DrawVehicle` só desenha rótulos (`Panel_UserClothes.cs:824-839`). No Panel_UserClothes, o único alvo é a área do avatar: `Rect(0.2·512, 0.2·649, 0.6·512, 0.6·649)` no grupo `UserClothesRect` (`Panel_UserClothes.cs:1076-1078`; grupo em `:951`; posição em `:705-732`).
- **[cálculo]** Premissa: canvas interno 1024×768 (log "Setting resolution 1024 768" na r2), mostrado em 850×638 a partir de x = 85 na página. Então, o alvo do avatar fica na página em x 171–427 e y 162–485. O robô soltou em (155, 390) (`r3/fila/p27.json`), 16 px à esquerda do alvo, sobre a caixa VEHICLE. A margem é pequena; a conta não é medição.
- **[medido]** `captura-36` (depois do arrasto) é igual à `captura-35` (antes): VEHICLE "EMPTY", grade sob a camada azul. A faixa entre x 505 e 565, onde a loja mostra a coluna EQUIPPED, está preta no MY STUFF.
- **[medido]** No MY STUFF, o slot VEHICLE da coluna EQUIPPED (`Panel_Equip`) também é alvo, porque o modo não é Vendor, Trade, Bank nem Enchant (`Panel_Equip.cs:437-444`).

### Causa provável

- **[medido]** Nenhum dos três testes do item 7 exercitou um caminho que equipa: a loja recusa a soltura, o `/equipitem` recusa o veículo e a soltura no MY STUFF caiu sobre um rótulo (pelo cálculo).
- **[suposição]** O arrasto do IMGUI funciona no Unity 6. Não há prova a favor nem contra.

### O que confirma no navegador

1. Abra o MY STUFF. Arraste de (662, 112) para o centro do avatar, (300, 330) na página. Use 30 passos de 25 ms, como no `p27`.
2. Repita com o segundo alvo: o slot VEHICLE da coluna EQUIPPED. Na loja, esse slot fica em (530, 490); confira a posição no MY STUFF antes, porque a coluna está escondida.
3. Critério: o log do servidor tem `P_CL2FE_REQ_ITEM_MOVE` e o HUD mostra "HOP ON VEHICLE" aceso. Depois, clique no botão e confira `P_CL2FE_REQ_PC_VEHICLE_ON`.
4. Se falhar, faça uma captura no meio do arrasto, antes do `mouseReleased`. O robô precisa de um `move` sem soltar (opção nova). Se o ícone ampliado segue o cursor (`DoDragControls`, `InventoryManagerScript.cs:2472-2497`), o `MouseDrag` chega e a falha está na soltura. Sem o ícone, o `MouseDrag` não chega.
5. O `Logger.Log` do jogo escreve `Icon is clicked!`, `PutItemInEquipSlot`, `iSlot 8`, `Equip succ` e `Equip fail` só com `PlayerPrefs` "DebugLogging" = 2 (`Logger.cs:19`). Nenhum código chama `Logger.SetMode`. No WebGL, com o perfil apagado a cada rodada, não há caminho pronto para ligar. Use esse diagnóstico só no Play Mode do editor.

### Menor correção

- Corrija o roteiro do robô: soltar sobre o avatar ou sobre o slot VEHICLE do EQUIPPED, no MY STUFF. Nenhuma linha do jogo muda.
- Se o passo 4 mostrar que o `MouseDrag` não chega, o próximo estudo é o evento de mouse no WebGL.

## 2. MY STUFF coberto: desempate de OnGUI com o mesmo GUI.depth

### O que o código diz

- **[medido]** Ao abrir o MY STUFF, `CreateGameMode` desliga todos os modos e liga o `GameModes[6]` (`GameFrame.cs:1555-1564`). `ActiveObjects` chama `EnAbleComponent` (`GameFrame.cs:1545-1547`), que percorre `GetComponents(typeof(Behaviour))` e faz `enabled = true` um a um (`GameFrame.cs:1525-1534`). Então, os painéis são ligados na ordem dos componentes a cada abertura.
- **[medido]** A ordem no `UserEquip` é CnEquip, Panel_UserClothes, Panel_PCStuffScript, Panel_Equip, no original e no convertido (`tests/bench/2026-11-19-camada-azul/resultados.md`). O Panel_UserClothes é o primeiro dos três painéis ligado, nas duas versões.
- **[medido]** No Unity 6, com essa ordem e sem `executionOrder`, o Panel_UserClothes fica na frente.
- **[medido] O -1 não foi medido.** O `executionOrder: -1` entrou no commit 692e856 (19/11, 06:49). A r3 rodou às 04:53. Depois do commit, as únicas rodadas com inventário são `tests/bench/2026-11-19-patches/paineis` e `paineis2` (07:36). Nas duas, a captura do inventário não mostra o inventário: `paineis` mostra "You have been defeated" e `paineis2` mostra "Could not load all assets". Então, "o -1 não bastou" ainda não tem prova.

### Como o motor desempata

- **[suposição]** A regra do desempate não está documentada, nem no 2.5 nem no Unity 6. Há duas regras prováveis:
  - (a) a ordem em que o script entra na lista de GUI ao ser ligado;
  - (b) a ordem de execução do script.
- **[dedução]** O Panel_UserClothes já é o primeiro dos três nas duas regras. Pela regra (a), a ligação segue a ordem dos componentes (medido acima). Pela regra (b), o -1 o adianta ainda mais. No Unity 6, "primeiro" = "na frente" (medido). Então, o -1 não muda nada ou reforça o defeito. **O sentido certo é o contrário: o Panel_UserClothes deve ser o último.**
- **[dedução]** O `executionOrder` não muda a regra (a). Ele ordena Awake, OnEnable e Update na carga e no Instantiate. Ele não muda a ordem das chamadas `enabled = true` que o `GameFrame` faz em sequência.
- **[suposição]** No 2.5, o primeiro da lista ficava atrás. A diferença entre o 2.5 e o Unity 6 é o sentido do desempate.

### Menor correção (fora do código original)

1. No `.meta`, troque `executionOrder: -1` por `executionOrder: 1` no `Panel_UserClothes`. Cobre a regra (b).
2. Se a regra (b) não resolver, o conversor põe o `Panel_UserClothes` depois do `Panel_Equip` no `UserEquip` (`Inicio.unity`). A ordem nova fica: CnEquip, Panel_PCStuffScript, Panel_Equip, Panel_UserClothes. Cobre a regra (a).
   - O `CnEquip` busca os painéis por tipo (`CnEquip.cs:66-68`). **[suposição]** Nenhum outro código depende da ordem; procure `GetComponents` sobre o `UserEquip` antes de aplicar.
   - **Desvio a registrar:** a cena convertida deixa de ter a ordem do original. A auditoria original→convertido acusa essa diferença; registre a exceção junto da mudança.
3. Faça uma mudança de cada vez, com captura do inventário. O Play Mode do editor usa o mesmo IMGUI e é mais rápido que o build WebGL.

### O que confirma

- Com o Unity livre, abra o MY STUFF. Critério: a grade, os itens e a coluna EQUIPPED aparecem nítidos, como em `2026-11-19-camada-azul/r2-inventario-sem-fundo/captura-03-inventario-sem-panelback.png`.
- Panel_BankScript e Panel_Trade também usam depth 9 com `panelback`. A mesma correção pode valer para eles, sem teste.

## 3. Tela preta no 2º login do tutorial (r2), NullReferenceException

### Causa provável: o login automático da página chama Play a cada 3 s

- **[medido]** `autologin.js` chama `SendMessage('CharSelectionMode(Clone)', 'Play')` a cada 3 s. O laço só para quando o jogo abre o WebSocket do shard (porta 23201) ou depois de 60 chamadas (`derived/webgl-rm/autologin.js:45-48`; fonte `client/Assets/Editor/Fase1/autologin.js.txt`, igual).
- **[medido]** O tutorial não conecta ao shard: o servidor só recebe `LIVE_CHECK` (`provas-sistemas/resultados.md`, item 1). Na r2 e na r1, a página registrou 59 "[pagina] Play", de 6,3 s a 180 s, e nenhuma conexão ao shard (`r1/bruto.json.gz`, `r2/bruto.json.gz`).
- **[medido]** `Play` sai cedo se não há personagem: `iCurCharacterIndex < 0` (`CnCharSelectionMode.cs:541-545`).
  - Na r1, a conta não tinha personagem quando a página carregou, e o personagem nasceu pela tela de criação. Os Play não tiveram efeito, e o tutorial começou uma vez (um só `LoadPosition`, aos 107,6 s).
  - Na r2, a conta tinha 1 personagem com `iTutorialFlag` = 0. Cada Play refaz a entrada no tutorial: muda para o modo 21 e chama `InitMode` da cena do Dexter de novo, com `arrMyAvatars[...]` como `userObject` (`CnCharSelectionMode.cs:582-595`).
- **[medido]** Na r2, o tutorial cria o jogador 10 vezes. O log `LoadPosition :(547.00, -105.40, 655.00)` (`DongLoader.cs:1402`, chamado por `UserContainer.CreateOwnClone`, `UserContainer.cs:1419`) aparece aos 24,1, 47,1, 50,1, 93,7, 96,6, 99,7, 141,7, 144,7, 147,8 e 189,7 s. Os três primeiros coincidem com os SPACE do robô (24,2, 47,3 e 50,3 s), que pulam a cena e iniciam o tutorial (`cnDexterShipEventScene.cs:921-930`, `EndMode`, `StartTutorial`).
- **[medido]** Os NRE vêm logo depois dessas criações: 58,5 s; 93,69 s e 93,91 s; 141,77 s e 141,98 s; 189,75 s. Todos têm a pilha `ThrowHelper.ThrowNullReferenceException(Object)`. **[suposição]** É chamada nativa sobre um objeto destruído. `UserContainer.ReceiveCreatePlayer` destrói o jogador anterior (`UserContainer.cs:683-691`), e outro código ainda guarda a referência antiga.
- **[medido]** As capturas aos 36 s e 65 s mostram de novo a cena do Dexter, depois dos SPACE. O `DrawGUITexture: texture is null` cresce até o fim na r2 (9.491), mas para na r1 quando a cena acaba. Então, a cena do Dexter volta a ser ligada pelos Play repetidos.
- **[suposição]** A tela preta vem da cena do Dexter religada sem câmera: `EndMode` e `StartTutorial` destroem a câmera da cena (`cnDexterShipEventScene.cs:1340-1366`), e o próximo Play troca o modo de novo.

Conclusão: **defeito do arnês de teste, não do jogo.** O laço do `autologin.js` repete o PLAY durante o tutorial, porque o tutorial não abre o shard. Hipótese descartada: o `userObject` da tela de seleção destruído (H1 da versão anterior deste arquivo). Ela não explica a repetição dos NRE nem a cena do Dexter de volta aos 65 s.

### O que confirma no navegador

1. Rode a r2 com o laço do Play parado depois do primeiro Play aceito (ver correção). Use a mesma conta no tutorial e as mesmas ações.
2. Critério: um só `LoadPosition`, nenhum NRE e nenhuma tela preta até o passo do marcador.
3. A/B de uma variável: a mesma rodada com o `autologin.js` atual deve repetir os NRE depois de cada `LoadPosition`.

### Menor correção

- No `client/Assets/Editor/Fase1/autologin.js.txt` (arnês de teste, não é código do jogo): pare o laço quando o tutorial começa. Um sinal simples que já existe no log é a primeira linha `LoadPosition`, ou o próprio modo 21. Exemplo: além de `shard`, marcar `jogou = true` quando `console.log` recebe `LoadPosition`, e parar o laço com `shard || jogou`. Com o Unity livre, copie para os `derived/webgl-*/autologin.js` pelo caminho normal de build.
- Para ver a causa exata de cada NRE, rode o build de trabalho (Development Build), que traz a pilha. Isso não é preciso para a correção acima.

## Resumo

| Item | Causa provável | Status | Correção mínima |
|---|---|---|---|
| 1. Veículo | Testes inválidos: a loja recusa soltura no EQUIPPED (`Panel_Equip.cs:437-441`); `/equipitem` só aceita tipo 0–6 (`UserSlot.cs:400`); no MY STUFF, a soltura caiu sobre o rótulo VEHICLE, fora do alvo do avatar (`Panel_UserClothes.cs:1077`) | código medido; posição da soltura por cálculo | Novo roteiro: soltar sobre o avatar (300, 330) ou no slot VEHICLE do EQUIPPED no MY STUFF |
| 2. MY STUFF | Empate no depth 9; o Panel_UserClothes é o primeiro ligado (`GameFrame.cs:1525-1564`) e fica na frente no Unity 6; o -1 vai no sentido errado e nunca foi medido | ordem de ligação medida; regra do motor não medida | `executionOrder: 1`; se não bastar, Panel_UserClothes por último no `UserEquip` (desvio registrado) |
| 3. Tela preta | `autologin.js` chama Play a cada 3 s até abrir o shard; o tutorial não abre o shard; na r2 cada Play refaz o tutorial (10 `LoadPosition`), e os NRE seguem as recriações | log medido; objeto nulo exato sem pilha | Parar o laço do Play quando o tutorial começa (`autologin.js.txt`) |

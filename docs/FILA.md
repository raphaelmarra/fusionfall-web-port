# Fila de migração

## Plano simples (RM, 2026-11-19 21h)

1. **Investigar o motor, não os dados.** Os dados já batem com o original por hash. O que falta está no motor: o que o Unity 2.5 fazia e o nosso porte não faz. Três frentes: desenho do terreno (estrada e calçada sem textura), carga do mundo (só carrega andando) e censo do motor (classes vazias, emuladas ou ausentes). Resultados em `tests/bench/2026-11-19-terreno-render`, `-carga-mundo` e `-censo-motor`.
2. **Corrigir por lote.** As correções do motor entram juntas, provadas na zona livre pela fase rápida (`scripts/migrar.sh zona-livre shaders,build`, 32 s) ou por uma rodada só.
3. **Publicar na 23312** o perfil completo com tudo, e o RM joga.

A tabela abaixo é o registro de cada item. Ela não muda a ordem acima.

Fonte: `docs/AUDITORIA.md` (seção 5) em 2026-11-19. O agente executa um item por volta e atualiza esta tabela no mesmo commit da correção.

## Regras

- **Estados:** `pendente`, `em andamento`, `provado`, `bloqueado`, `decisão do RM`.
- **Uma volta:**
  1. Pegue o primeiro item `pendente` que não depende do RM e marque `em andamento`.
  2. Escreva o critério de pronto em `tests/bench/<data>-<item>/cenario.md` antes de executar.
  3. Corrija e prove pelo caminho real: build, página e robô ou captura.
  4. Marque `provado` com o commit e a evidência, ou `bloqueado` com a causa.
- **Unity rodando:** não edite `client/`. Prepare a correção em `derived/pendente/` e siga para outro item.
- **Itens com rodada de bundles (cerca de 3,5 h):** junte todos num só build.
- **Item que depende do RM:** vai para `docs/PENDENCIAS.md`, e a fila segue.
- **Fim:** a fila acaba quando todo item está `provado` ou `decisão do RM`.

## Critérios de velocidade

- **Limite de 2 tentativas:** cada item tem no máximo 2 tentativas, com soluções diferentes. Se as duas falharem, marque `bloqueado`, registre as duas tentativas e a falha de cada uma na coluna «Evidência» e passe ao próximo item. Não tente uma 3ª vez na mesma volta.
- **Prova só determinística:** a prova é um comando que dá sempre o mesmo resultado: script, contagem, hash, log do servidor ou medição de pixels com limiar fixo. Opinião ou olho não contam. Item sem prova determinística possível fica `decisão do RM`.
- **Ordem:** primeiro os itens com patch pronto, depois os de causa conhecida, por fim os de medir. Junte os itens que pedem build e faça um build por lote, não um por item.
- **Tempo:** se um item passar de 1 h sem avanço medido, conta como uma tentativa falha.
- **Sem retrabalho:** item `bloqueado` só volta para a fila quando o RM pedir ou quando outro item mudar a causa dele.

## Fila

| # | Classe | Item | Estado | Prova exigida | Evidência |
|---|---|---|---|---|---|
| 1 | A | Distância de visão: núcleos reais da máquina (`derived/pendente/qualidade`) | provado | linha `[sistema]` no console; câmera com a distância do original para esta máquina | r6 e r7 (`tests/bench/2026-11-19-lote-zl`): `[sistema] nucleos unity=1 entregue=18 memoriaVideo=512 memoria unity=251 entregue=32768`; SETTINGS com DetailLevel BestQuality e Visibility no máximo (`r7-settings/captura-03-settings.png`), a escolha do original para esta máquina (`cnOption.cs:425`). Perfil de navegador novo a cada rodada (sem opção salva). 1ª tentativa (só núcleos) parou em GoodQuality. Commits fbacfa6 e 5f5522f |
| 2 | A | `runInBackground` igual ao original (`derived/pendente/grupo1`) | provado | `ProjectSettings` = 1; jogo segue com a aba sem foco | `tests/bench/2026-11-19-itens-2-3-5`: depois de `blur` na janela e no canvas (simulado pela página), o servidor local registrou 2 `P_CL2FE_REP_LIVE_CHECK` em 95 s e nenhum «has left». `PlayerSettings.runInBackground = true` no build (`ConversorDeBundles.Compila`, commit fbacfa6) |
| 3 | A | MY STUFF coberto: `executionOrder` 1 (`derived/pendente/grupo1`) | em andamento | captura do inventário com os três painéis visíveis | 1ª tentativa (executionOrder 1, commit fbacfa6) falhou: `tests/bench/2026-11-19-itens-2-3-5/r1/captura-04-mystuff.png` igual à captura do defeito (painel direito coberto); o executionOrder não muda a ordem do OnGUI. 2ª tentativa: `MontaInicio` põe o Panel_UserClothes por último no UserEquip (desvio da ordem do original registrado); entra no próximo lote de bundles |
| 4 | A | 3 `Thread.Sleep` → `Compat25.Dorme` (`derived/pendente/grupo1`) | provado | `trocas.py` OK; 0 `Thread.Sleep` no código | 0 `Thread.Sleep(` no código (grep); `trocas.py` OK com a regra; commit fbacfa6 |
| 5 | A | Opções gravadas a cada mudança (`derived/pendente/grupo1`) | provado | mudar opção, recarregar a página, opção mantida | `tests/bench/2026-11-19-itens-2-3-5/r1`: Visibility levada a Near e SAVE AND EXIT (`captura-06-settings-near.png`); depois de `location.reload()`, o SETTINGS abre com Custom e Visibility em Near (`captura-07-settings-apos-recarga.png`). Sem a correção, a escolha automática voltaria a BestQuality (r7). Commit fbacfa6 |
| 6 | A | Roteiro do robô: laço de `Play` no tutorial (`derived/pendente/grupo1`) | provado | robô no tutorial sem tela preta e sem NRE repetido | 2ª tentativa (um `Play`, repete só depois de 60 s; commit 56cd6a4): r4 em `tests/bench/2026-11-19-item6` com a conta teste4 no tutorial: 1 `[pagina] Play`, laço parado aos 49,6 s, 0 `NullReferenceException`, captura final não preta (média 63,8). 1ª tentativa (parar no `LoadPosition`): 15 `Play` e 12 NRE (r2, r3) |
| 7 | B | Água: subshader `WATER_SIMPLE` traduzido (`derived/pendente/shaders`) | provado | D1 sem falta de `WATER_*`; captura com ondas mudando em 2 s | r5 (`tests/bench/2026-11-19-lote-zl/r5`, zona livre, 23310): no lago, 58% e 64% dos pixels mudam em 2 s com a câmera parada, contra 5,7% no controle (> 10×). D1: `WATER_SIMPLE` compilado. Commit fbacfa6 |
| 8 | B | Névoa nos 7 shaders com código próprio, incluindo `shadow` | em andamento | D1 sem falta; A/B de densidade muda a cor | D1 (`tests/bench/2026-11-19-pipeline/d1-zl.json`): `shadow` no bundle `shaders` com FOG_EXP, FOG_EXP2 e FOG_LINEAR compilados. Falta o A/B de densidade |
| 9 | C | Névoa em 65 shaders dos bundles | em andamento | D1 nos bundles novos: 0 falta de `FOG_EXP2`; captura com horizonte esbranquiçado | D1 na zona livre: 178 de 178 shaders com `FOG_EXP2` nos bundles; 0 falta. Falta o perfil completo e a captura |
| 10 | C | Painel SETTINGS vazio e travado | provado | captura do SETTINGS com as opções; 0 `IndexOutOfRangeException` | r5: captura `captura-03-settings.png` com as abas e opções; 0 `IndexOutOfRangeException` no console. Zona livre (build 172159) |
| 11 | C | Zona paga, nanos e músicas (perfil completo) | pendente | auditoria `hash` 0 divergências; robô na zona paga | |
| 12 | C | Holograma, partículas, rotação e céu (patches aplicados) | pendente | captura de cada um | |
| 13 | D | 57 animações: rotação de textura e `_FatFactor` | pendente | fase `hash` sem as 57 divergências | |
| 14 | D | Rastro da espada (shader interno 200) | pendente | shader portado; captura do golpe | |
| 15 | D | Sombra dos personagens (aproximação) | pendente | igual ao original pelo gabarito (item 30) | |
| 16 | D | Fontes (aproximação) | pendente | igual ao original pelo gabarito (item 30) | |
| 17 | D | Som 3D e volume (aproximação) | pendente | fórmula do 2.5 aplicada e medida | |
| 18 | D | Botões de sair e de voltar ao site | pendente | comportamento definido e provado | |
| 19 | D | E-mail recusado pelo servidor local | pendente | e-mail entregue entre duas contas | |
| 20 | D | Corrida: NPC da largada | pendente | `EP_RACE_START` no log do servidor | |
| 21 | E | Retângulo rosa | pendente | causa provada; 0 pixels magenta na varredura | |
| 22 | E | Mini mapa | pendente | causa provada; captura com o mapa desenhado | |
| 23 | E | Brilho (Glow) | pendente | A/B ligado e desligado acima do ruído | |
| 24 | E | Memória que o Unity informa no navegador | provado | linha `[sistema]`; decisão se precisar de estimativa | Medido: o Unity informa memória = heap do wasm (251 MB) e vídeo 512 MB. Correção: memória por `navigator.deviceMemory` (32.768 MB entregue); sem estimativa inventada. Mesma evidência do item 1 |
| 25 | E | Objetos ligados e desligados (regra do Unity 6, 36 usos) | pendente | cada uso classificado; defeito reproduzido ou descartado | |
| 26 | E | Trava do cursor só depois de clique (87 usos) | pendente | giro de câmera igual ao original | |
| 27 | E | Veículo: refazer o teste soltando no avatar | pendente | `VEHICLE_ON` no log; HOP ON VEHICLE aceso | |
| 28 | E | 22 APIs supostas (E1) e 27 configurações sem razão (C1) | pendente | cada uma medida ou com razão escrita | |
| 29 | E | Jornada: 799 itens da lista de portabilidade | pendente | robô por item; evento no log do servidor | |
| 30 | F | R1: fonte da referência visual do original | decisão do RM | | |
| 31 | F | R2: testes no Safari e no Firefox | decisão do RM | | |
| 32 | F | R3 e R4: curvas repetidas e 32 tiles ausentes | decisão do RM | | |
| 33 | E | Login intermitente lento no lote (shard aos 107, 110, 10 e 151 s; antes 7 a 19 s) e queda por tempo limite numa das rodadas | pendente | causa provada; 5 rodadas seguidas com shard em < 20 s | r2, r3-1nucleo, r4-perfil e r5 em `tests/bench/2026-11-19-lote-zl` |
| 34 | E | Mancha vermelha e branca sobre o painel de som do SETTINGS | pendente | causa provada; captura sem a mancha | A mancha acompanha o mouse: fica no painel sob o cursor (`tests/bench/2026-11-19-itens-2-3-5/r1/captura-06` e `07`). É o destaque de passagem do mouse com textura errada; causa a medir |
| 35 | E | `NullReferenceException` na cena de abertura do tutorial (`cnDexterShipEventScene.EventAni` e a corrotina dela), 12 por entrada | provado | causa provada; 0 NRE na entrada do tutorial | Causa provada por A/B: com 15 `Play` (r2, r3) a cena de abertura deu 12 NRE por entrada; com 1 `Play` (r4) deu 0. Os `Play` repetidos reiniciavam a cena durante a carga; corrigido junto com o item 6 |

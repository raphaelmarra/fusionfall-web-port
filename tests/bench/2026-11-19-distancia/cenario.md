# Distância de visão curta (2026-11-19)

Relato do RM: em Peach Creek Commons, o forte de caixas de papelão devia aparecer no horizonte e não aparece.

## Fatos

- O original escolhe a qualidade pela máquina, no primeiro uso (`cnOption.cs:425-445`):
  - `BestQuality`: memória de vídeo ≥ 512 MB, memória ≥ 2000 MB e ≥ 2 núcleos;
  - `GoodQuality`: memória de vídeo ≥ 512 MB e ≥ 2 núcleos;
  - `Balanced`: ≥ 2 núcleos (ou memória de vídeo ≥ 512 e memória ≥ 2000);
  - `GoodPerformance`: memória de vídeo ≥ 256 MB;
  - `BestPerformance`: o resto.
- A qualidade define `fVisibility` (1; 0,75; 0,5; 0,25; 0) e, por ela, as distâncias (`cnOption.cs:83-89`, índice `round(fVisibility × 4)`):
  - câmera e terreno: 100, 200, 300, 450 e 600 m;
  - objetos grandes: 100, 200, 300, 450 e 600 m;
  - objetos comuns: 50, 100, 175, 265 e 350 m.
- Medido no jogo local (`tests/bench/2026-11-19-nevoa/rodada-nevoa.txt`): câmera a 200 m → `fVisibility` 0,25 → `GoodPerformance`. Os objetos comuns somem a 100 m.
- Num PC de 2009 com 2 núcleos e 512 MB de vídeo, o original escolhia `BestQuality`: câmera e objetos grandes a 600 m, objetos comuns a 350 m.
- O build não tem função JavaScript para o número de núcleos (`_JS_SystemInfo_*` no framework.js). No WebGL sem threads, o valor vem do nativo.

## Hipótese (falta medir)

No navegador o Unity informa 1 núcleo (e talvez pouca memória de vídeo). Por isso o jogo escolhe `GoodPerformance` e vê 3 vezes menos longe que o original.

## Teste que decide

Registrar `SystemInfo.processorCount`, `graphicsMemorySize`, `systemMemorySize`, a qualidade escolhida e `fVisibility` no início do jogo.

## Correção proposta (depois da rodada completa, Unity livre)

Informar ao jogo a máquina real, como fazia o web player 2.5: núcleos por `navigator.hardwareConcurrency` e memória de vídeo pela placa. A troca fica na camada de compatibilidade, sem mudar a lógica do `cnOption`. Exige só build do player.

## Patch preparado (aprovado pelo RM, «promove»)

- `derived/pendente/qualidade/aplica.py`: 3 regras em `tools/compat/trocas.py` trocam `SystemInfo.processorCount`, `graphicsMemorySize` e `systemMemorySize` por funções da `Compat25`; plugin `FFSistema.jslib` lê `navigator.hardwareConcurrency`. A lógica do `cnOption` fica igual ao original.
- Memórias: o patch entrega o valor do Unity sem mudança. A linha `[sistema]` no console mostra os valores brutos; se a memória de vídeo vier abaixo de 512, a escolha ainda não fica igual e o caso volta ao RM.
- Teste numa cópia no rascunho: 9 trocas em `cnOption.cs` (3 + 4 + 2); a 2ª rodada não troca nada.
- Aplicar com o Unity parado, depois da rodada completa; depois, build só do player.

# ADR-0001 — Converter os assets fora do jogo, no editor do Unity

- **Status:** proposto (aguarda aprovação do RM)
- **Data:** 2026-11-16
- **Origem:** S0 e S5 da Fase 0 (`tests/bench/2026-11-16-s0-existente-e-decompilacao/`, `tests/bench/2026-11-16-s5-assets-reconstruidos/`)

## Contexto

O cliente precisa dos 384 arquivos originais (1,9 GB descomprimidos, formato do Unity 2.5). O Unity 6 não carrega esse formato. Há duas opções: (a) converter tudo antes, no editor, para assets nativos do Unity 6; (b) ler os originais no navegador, em tempo de execução, como o OpenFusion-Pocket faz no celular.

O S5 provou que a leitura funciona: malhas, esqueletos, animações, texturas (hash idêntico a uma implementação independente), terreno, cor da zona e 740 de 741 scripts ligados às classes recompiladas com os campos salvos.

## Decisão

Opção (a): o importador roda no editor e grava cenas, prefabs, malhas, materiais e texturas nativos do Unity 6, empacotados em AssetBundles para o navegador. O leitor do Unity 2.5 (`Plugins/Leitor25`) passa a ser só ferramenta de editor.

## Motivos

1. **Scripts:** a ligação dos 44.708 componentes usa reflexão sobre os campos. No editor isso roda uma vez; no navegador, o IL2CPP remove código não referenciado e a reflexão vira risco a cada carga.
2. **Custo no navegador:** a opção (b) descomprime LZMA (bundles de até 65 MB) e decodifica DXT na CPU, numa thread só, a cada carga de tile. A opção (a) entrega texturas já no formato da GPU e deixa o streaming para o Unity.
3. **Prova e fidelidade:** com a conversão, os hashes e as contagens do S5 viram passos do processo de build, conferidos uma vez, e não a cada partida.
4. **Melhorado:** texturas ampliadas e shaders novos são trabalho de editor; a opção (a) já os coloca no mesmo processo.

## Alternativas descartadas

- **(b) Ler em execução:** provado no celular pelo OpenFusion-Pocket, mas com os riscos 1 e 2 acima no WebGL e sem ganho para o modo Melhorado.
- **Híbrido:** ler cenas em execução e converter só texturas. Mantém o risco da reflexão, que é o maior.

## Consequências

- O importador do S5 vira o conversor de produção, com os mesmos controles (contagens, hash).
- O `WWWCached` da camada de compatibilidade carrega os AssetBundles convertidos.
- Fica para decidir: Addressables ou AssetBundles simples; a medição vem no S6.
- 32 tiles dependem de 36 bundles ausentes da beta-20100104; a conversão não resolve isso (pendência do RM).

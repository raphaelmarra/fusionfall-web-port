# S5 — Assets originais reconstruídos no Unity 6

Escrito antes da execução (scenario-testbench). Baseline: nenhum asset reconstruído.

## Pergunta

Um personagem, um tile e a cena de login, lidos dos arquivos originais, aparecem no Unity 6 com fidelidade e com os scripts ligados?

## Montagem

- Leitor: código `Unity25/` e `Convert/` do OpenFusion-Pocket (MIT), copiado para `client/Assets/Plugins/Leitor25/` com licença e commit de origem.
- Importador de teste no editor (`client/Assets/Editor/S5/`), rodado em modo batch com GPU (sem `-nographics`), gravando prints em `tests/bench/2026-11-16-s5-assets-reconstruidos/prints/`.

## Passa quando, na ordem de execução

1. **Controle positivo:** uma malha de personagem em bind pose (sem skinning) aparece sólida, sem buracos nem triângulos esticados. Contagem de vértices e triângulos igual à do arquivo original.
2. **Skinning e animação:** o mesmo personagem com esqueleto aparece igual ao controle no quadro 0, e um clipe de animação toca sem rasgar a malha.
3. **Scripts ligados:** pelo menos um componente de script de um tile aparece ligado à classe recompilada, com os campos salvos preenchidos.
4. **Tile:** um tile com terreno, objetos, texturas, lightmaps, luz ambiente e neblina iguais aos valores salvos.
5. **Tile sem descrição de tipos:** um dos 32 tiles `Map_16_12` a `Map_23_15` abre com as descrições emprestadas dos outros tiles.
6. **Cena de login:** `mainData` e `sharedassets0` carregam.
7. **Hash:** vértices, ossos, curvas e pixels lidos de volta no editor, sem compressão nem otimização de malha, iguais aos originais. Calibrado antes no controle positivo.

Os shaders reescritos e o terreno precisam de prova visual; o gabarito vem do RM quando chegar a vez deles.

## Decisão que sai daqui

Converter os assets fora do jogo ou ler os originais em execução: a opção que atende os itens 2 a 4 com menos risco no navegador.

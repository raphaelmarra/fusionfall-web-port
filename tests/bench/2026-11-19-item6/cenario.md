# Item 6: laço de Play no tutorial (2026-11-19)

Conta `fusionfall-teste2` (personagem criado no tutorial nas provas de sistemas). Build `derived/webgl-trabalho`.

Critério (antes de rodar): console com 1 só `[pagina] Play`, a linha `[pagina] jogo entrou: Play parado`, 0 `NullReferenceException` e menos de 10 `DrawGUITexture: texture is null` em 60 s; captura não preta. Se a conta não estiver no tutorial, o teste não vale.

## Conta válida

r1 (teste2) não vale: personagem de nível 10 no Sector V, fora do tutorial. Conta nova `fusionfall-teste4` com personagem no tutorial (`cria-personagem.mjs --sem-tutorial`). r2 = 1º login, r3 = 2º login, mesmo critério.

## Resultado da 1ª tentativa (parar no LoadPosition)

r2 e r3 (teste4, 1º e 2º login): 15 `[pagina] Play` antes da parada aos 50,2 s; 12 `NullReferenceException`. Falhou pelo critério.
As exceções vêm da cena de abertura do tutorial (`cnDexterShipEventScene.EventAni` e a corrotina dela), não do laço: viram o item 35.

## 2ª tentativa

Um `Play` só; repete apenas depois de 60 s sem o jogo entrar, até 3 vezes. Critério do laço: 1 `[pagina] Play` no console.

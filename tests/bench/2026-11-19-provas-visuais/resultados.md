# Provas visuais no navegador — 2026-11-19

Alvo: porta 23311 (`derived/webgl-rm`, build de lançamento, perfil zona livre). Conta própria deste trabalho: credencial em `~/.credentials/fusionfall-teste3.env` (nunca impressa). Personagem criado por protocolo (`scripts/cria-personagem.mjs`), com o tutorial marcado como feito.

Comando base (sessão interativa; cada passo é um `.json` na pasta da fila):

```
node robo/robo.mjs --credencial ~/.credentials/fusionfall-teste3.env --rascunho <rascunho>/robo3 \
  --url 'http://127.0.0.1:23311/?auto=1' --ate 'console:conexão ao shard aberta' \
  --fila tests/bench/2026-11-19-provas-visuais/<rN>/fila --saida tests/bench/2026-11-19-provas-visuais/<rN> --tempo 1500
```

Regra de evidência: dois outros agentes jogam ao mesmo tempo, e o log do servidor não identifica o jogador. Por isso a prova é a captura PNG e a medição dela, não a contagem de pacotes do `resumo.txt`.

Regra de ruído: a cena se mexe sozinha (NPCs, partículas, animação do personagem). Toda comparação A/B mede também A1 × A2, duas capturas no mesmo estado. A diferença A × B só conta quando é bem maior que A1 × A2 (critério: pelo menos 3 vezes a fração de pixels alterados de A1 × A2).

Mudança no robô feita por este trabalho: ação `{"roda":[x,y],"dy":-120,"vezes":N,"ms":50}` (roda do mouse por `Input.dispatchMouseEvent` tipo `mouseWheel`). O arrasto (`move`) foi acrescentado por outro agente.

## Critérios (escritos antes das rodadas)

1. **Brilho (Glow):** o SETTINGS abre e tem a opção de brilho. Com a câmera parada no mesmo ponto, as capturas com o brilho ligado e desligado diferem acima da regra de ruído, e a diferença fica nas áreas claras. Se a camada azul impedir o uso do SETTINGS, o item fica "bloqueado" com a captura.
2. **Céu:** em 2 zonas distantes (`/warp 13 2` e `/warp 15 12`), a captura mostra céu desenhado (não preto, não rosa de shader quebrado, não cor única de fundo) na faixa de cima da tela, e a cor média do céu difere entre as zonas.
3. **Água:** no lago do tile 13_02 (malha `ffWater` em x 312–340, z 216–248, y −53,5 do tile; ponto de jogo `/goto 6982 1256`), a captura mostra a água. Duas capturas com 2 s de intervalo e a câmera parada diferem na região da água acima da regra de ruído medida numa região de controle (chão ou céu sem água).
4. **Câmera:** depois do arrasto, a vista gira (a captura muda acima do ruído, e o cenário se desloca na horizontal). Depois da roda do mouse, a distância muda (o personagem fica maior ou menor na tela).
5. **Mapa grande (MAP):** pelo menu, o painel do mapa abre e a captura mostra o desenho do mapa (não vazio, não só a camada azul).
6. **Névoa e luz por zona:** em 2 pontos de zonas diferentes, a cor da névoa lida pela `avalia` (uniforme `unity_FogColor` dos programas WebGL) difere. Se a leitura não for possível, o critério passa a ser: a cor do horizonte nas capturas difere entre os pontos.

## Resultados

| Item | Resultado | Evidência | Causa provável se falhou |
|---|---|---|---|

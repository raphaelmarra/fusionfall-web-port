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
| 1. Brilho (Glow) | bloqueado (A/B); em parte provado | O SETTINGS abre coberto pela camada azul (`r1/captura-13-settings.png`). Cliques às cegas no rádio Off do brilho, no X e no SAVE (posições calculadas de `cnOptionMode.cs`) não mudam nenhum pixel (`r1/captura-18` a `22`: alterados 0,0000). Sem o A/B. Prova parcial: em 3 quadros, o jogo desenha um viewport 256×192 por quadro (1/4 do canvas 1024×768), que é a redução do `GlowEffect` (`r1/fila/09-passes.json.feito`). O console não tem erro do `GlowEffect` (`r1/fila/08-glow-log.json.feito`) | Camada azul (defeito conhecido, outro agente investiga). O jogo fica preso no SETTINGS: Escape e o X não fecham |
| 2. Céu | passou | Sector V: céu verde-azulado com aurora (`r1/captura-05-cam-orbita-direita.png`, média RGB 34,92,88, 7.638 cores). 13_02: `r2/captura-03-ceu-13-02.png` (48,87,96). 15_12 (Peach Creek Commons): nuvens cinza (`r2/captura-15-ceu-15-12-alto.png`, 126,134,136, 2.952 cores). Os 6 programas do skybox (`_FrontTex` … `_DownTex`, com `_Tint`) são desenhados (`r1/fila/09-passes.json.feito`) | — |
| 3. Água | falhou nas ondas; passou no desenho (15_12) | 15_12: com o programa `_ReflectiveColorCube` escondido por 3 s, só o plano no nível dos pés some (`folha-reflexivo.png`, diferença ampliada à direita). Esse plano fica onde a malha `ffWater` do original está (`agua-malha.txt`). Três capturas com 2 s de intervalo e câmera parada: 0,0000 de pixels alterados na água e no controle (`r2/captura-19` a `21`). Nenhum programa desenhado tem `_WaveScale` (`r2/fila/06` e `07`). 13_02: no ponto calculado (`/goto 6982 1256`) a captura mostra um fosso de terra, sem água (`r2/captura-12-lago-de-cima.png`) | Bundles da 23311 de 19:56–20:00 (18/11), antes do commit f91bb9a (20:23, subshader principal do `ffWater` de volta). Só a passada de reserva, sem onda, roda. 13_02: hipótese de ponto errado (rotação da malha não lida) ou água sob o terreno; não medido |
| 4. Câmera | passou | Ruído A1×A2 = 0,031. Arrasto com o botão direito: 0,489, a vista gira cerca de 90° (`r1/captura-05`). Arrasto com o esquerdo também gira (0,513, `captura-06`). Roda `dy` +120 ×8: aproxima, o personagem fica maior (0,391, `captura-07`); `dy` −120 ×16: afasta (0,449, `captura-08`). Folha: `folha-camera.png` | — |
| 5. Mapa grande (MAP) | passou | MENU → MAP: mapa desenhado em WORLD VIEW, com marcador e "CURRENT LOCATION: Sector V" (`r1/captura-11-map-2.png`). O X fecha o mapa (`r1/captura-12-map-fechado.png`) | Observação: faixa clara horizontal na altura y ≈ 385 que muda entre capturas (0,064); pode ser a varredura animada do original; não comparado |
| 6. Névoa e luz por zona | em parte | Lido pela `avalia` nos uniformes WebGL (`scripts/tint.js`). `_Tint` do skybox (o código põe nele a cor da névoa, `cnPlayerCamera.cs:330`): Sector V 0,510/0,790/0,651; 13_02 0,541/0,841/0,700; 15_12 0,500/0,500/0,500. Direção da luz: `unity_LightPosition[0]` −0,325/0,309/−0,894 no Sector V e no 13_02; −0,773/0,031/0,633 no 15_12. Cor da luz 1/1/1 e ambiente 0,1 nas 3 zonas. Nenhum programa desenhado tem `unity_FogColor` ou `unity_FogParams` (54 programas no Sector V) | A cor e a luz por zona mudam. A névoa não chega aos shaders. Hipóteses não medidas: (a) shaders sem variante de névoa no build; (b) `fogDepth` = 0 nessas zonas, e então `RenderSettings.fog` fica desligado |

## Notas

- **Água no original:** a malha `ffWater` legível só existe em 13_02 (x 312–340, z 216–248, y −53,5 locais) e 15_12 (x 400–428, z 272–296, y −75,5 a −68,5). Nos outros tiles da zona livre, o UnityPy não leu vértices da malha do renderer de água (vazia ou ilegível; não distinguido) (`agua-malha.txt`, `scripts/agua-malha.py`).
- **Personagem morto no 13_02:** um monstro derrotou o personagem no primeiro `/goto` (`r2/captura-05-agua-a.png`). Correção do roteiro: GO [649,364] e `/invulnerable` antes do `/goto`.
- **15_12 demora:** a primeira captura depois do `/warp 15 12` mostra o chão preto; 15 s depois o tile está carregado (`r2/captura-18`).
- **`cria-conta.mjs`:** a senha aleatória em base64url pode ter `-`, que a regra de senha do OpenFusion recusa (`[a-zA-Z0-9!@#$%^&*()_+]{8,32}`): 2 de 3 tentativas deram "login recusado, código 4". Não corrigido.
- **Personagem por protocolo:** `scripts/cria-personagem.mjs` (saída em `cria-personagem.txt`): `SAVE_CHAR_NAME_SUCC`, `CHAR_CREATE_SUCC` e, no login de conferência, 1 personagem; o log do servidor tem "Character creation completed" e "completed tutorial".

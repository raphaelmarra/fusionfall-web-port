# O que ainda falta — lista única (2026-11-18)

Fontes:
- `naoresolvidos.md` e `sistemas-e-efeitos.md` desta pasta;
- `tests/bench/2026-11-18-terreno/medicoes.md`;
- o relatório do agente do terreno.

A ordem segue o que o jogador vê. Estados:
- **causa provada:** a causa está provada, e a correção está aplicada ou em teste.
- **falta:** o original tem o item e a migração não tem.
- **sem prova:** o item está migrado, mas ninguém viu funcionar no navegador.

## Chão e mundo

| # | Item | Estado | Próximo passo |
|---|---|---|---|
| 1 | Estrada, calçada e caminho de terra (os 38 tiles saíam só com a camada 0) | causa provada: o Unity 6.3 perde os alfas na 1ª gravação. Corrigido no commit f0882cc | Spike na zona livre (em andamento) |
| 2 | Peso das camadas de modo 1 (grupo pintado por cima) | corrigido no commit f0882cc | Mesmo spike |
| 3 | Ajustes do Terrain original (150, 20, 80) | corrigido no commit f0882cc | Mesmo spike |
| 4 | Grama de detalhe (88 terrenos, 1.656 protótipos) | falta | Converter `DetailPrototype` e `SetDetailLayer` (o leitor já lê os dados) |
| 5 | Modelos da zona paga (monstro invisível) | falta: o perfil completo dá OOM | Rodada completa com a regra do bundle dono |
| 6 | Céu (Skybox com shader embutido do 2.x) | sem prova | Captura em 2 zonas |

## Efeitos e luz

| # | Item | Estado | Próximo passo |
|---|---|---|---|
| 7 | 682 partículas | sem prova | Captura de golpe e de nano |
| 8 | Largura, altura e quadros de UV da partícula (API do Unity do FusionFall) | falta: o código só guarda os valores | Repassar ao `ParticleSystem` |
| 9 | Brilho (Glow) | sem prova | Captura A/B com a opção gráfica |
| 10 | Rotação de textura (150 curvas e 10 rotações fixas) | falta | Propriedade e shader com rotação em volta do pivô |
| 11 | `_FatFactor` na criação de personagem | falta | Mapear as curvas por índice |
| 12 | Rastro da espada (shader interno 200) | trocado | Portar o shader |
| 13 | Holograma do Dexter (câmera com `RenderTexture`) | falta: `m_TargetTexture` não é lido | Ligar a textura de destino |
| 14 | Sombra dos personagens | trocado (aproximação) | Registrar o lightmap do terreno |
| 15 | Plano do Tutorial e fundos de GUI dos recursos padrão do 2.5 | falta: o arquivo de recursos padrão não existe | Decidir a fonte fiel |

## Som

| # | Item | Estado | Próximo passo |
|---|---|---|---|
| 16 | Música por zona e som de ambiente | sem prova | Robô com clique antes; `AudioContext` rodando |
| 17 | Som 3D e volume | trocado (aproximação) | Gabarito de áudio |

## Sistemas de jogo sem prova

- tutorial;
- missões e fala com NPC (prova: clicar no NPC e aceitar; `/mission` não serve);
- vendedor;
- inventário (o painel aparece vazio);
- combinação de itens;
- invocar nano e usar poder;
- pulo e jumppad;
- Skyway, SCAMPER e warp por NPC;
- corridas;
- ovos e buffs;
- veículos;
- emotes;
- troca, grupo e amigos;
- envio de e-mail;
- saída e reconexão.

## Riscos técnicos

- carga síncrona de asset (aproximação);
- `Thread.Sleep` não espera no WebGL;
- `link.xml` ausente;
- `SendMessage("SetAvatar", null)`;
- `ExternalCall` só registra no console.

## Fechado: não é perda

- **4.054 «texturas não resolvidas»:** PPtr nulos do original.
- **13 malhas e 4 peles nulas:** também vazias no original.
- **Efeitos de tela sem uso no jogo:** Blur, MotionBlur e outros.

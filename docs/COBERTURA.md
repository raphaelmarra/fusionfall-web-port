# Cobertura da migração — inventário fechado do original

Gerado por `python3 -I tools/cobertura/cobertura.py` (saída em `tests/bench/2026-11-18-cobertura/`). A lista vem dos 384 arquivos
originais: 1.791.372 objetos em 63 classes. Ela não depende de memória nem de inspeção humana.

## Regra de "pronto" (decisão de processo, 2026-11-18)

A migração só é declarada pronta quando, ao mesmo tempo:
1. `cobertura.py` mostra **SEM COBERTURA = 0** e toda exclusão com razão escrita;
2. nenhuma classe fica só em "CONTAGEM": todo objeto tem verificação por conteúdo (hash canônico);
3. o robô percorre **todos os 170 tiles** e todo erro do console é zero ou tem causa explicada;
4. toda requisição de asset do código do jogo (caminhos literais) resolve num asset convertido.
Descoberta é do script, não do RM. O RM não precisa apontar defeito para a lista crescer.

## Estado medido em 2026-11-18 (rodada da zona livre)

| Buraco | Objetos | O que falta |
|---|---|---|
| Conteúdo fora do perfil da zona livre | Mesh 4.893, AudioClip 9.790, Texture2D 1.283, Material 699, AnimationClip 6.020 | Rodar o perfil `completo` (zona paga, nanos, músicas) |
| Clipe de animação: o hash de hoje só confere o tipo | 8.291 | Hash real de curvas, eventos e curvas de material |
| Objetos de cena só por contagem | GameObject 563.811, Transform 563.811, MeshFilter 271.793, MeshRenderer 144.986, MeshCollider 64.878, MonoBehaviour 44.708 (campos), Animation, SkinnedMeshRenderer, colisores, Rigidbody, partículas, terreno | Hash canônico da árvore de cada tile: nome, ativo, camada, tag, posição, rotação, escala e propriedades de cada componente, campo a campo dos scripts |
| Objetos de configuração do projeto sem verificação | 11 AudioManager, 13 InputManager, 5 TimeManager, 55 PhysicsManager, 47 QualitySettings, 141, 149, 94, 116, 109, 1029 NamedObject (Nano) | Script que lê cada manager do original e confere o valor em `ProjectSettings` (inclui B17 a B21) |
| Shaders | 274 objetos (188 nomes) | Traduzir e provar compilação de todos; o terreno (18) já tem o original |
| RenderTexture | 1 | Hash (largura e altura) já no P1b |

## Varredura de execução (descoberta sem o RM)

O robô visita cada tile por teleporte de GM (`/instance`, warp) e registra erros, avisos e capturas. Todo achado entra na lista
com ID novo. A varredura roda a cada rodada, antes de qualquer "pronto".

## Laço de migração (decisão do RM, 2026-11-18: "fechar os 1.7 milhões de itens primeiro antes de declarar concluído")

Cada volta: (1) `cobertura.py` mede; (2) a maior lacuna ganha verificação por conteúdo; (3) rodada completa; (4) cada divergência é corrigida até zero; (5) registro da volta abaixo. O laço só termina com 100% verificado ou excluído com razão.

| Volta | Data | Objetos com conteúdo verificado | Lacuna atacada | Resultado |
|---|---|---|---|---|
| 0 | 2026-11-18 | 70.400 de 1.791.372 (3,9%) | — | medição inicial |

### Volta 2 (2026-11-18, rodada `tests/bench/2026-11-18-rodada-112958`)

- P1b de assets: 74.491 de 74.548 iguais. Divergem 57 clipes: 56 por curvas de material sem equivalente direto no Unity 6 (`_MainTex.rotation`, `[n]._FatFactor` e curvas que a ligação descarta) e 1 no tempo (`t`).
- Hash da árvore dos tiles (fase cena): 0 divergências em 1.596.274 registros.
- Build pulado porque o P1b falhou. O `/warp` (C37) ainda não foi provado no navegador.
- Próximo passo: ler cada um dos 57 clipes, criar o componente de compatibilidade para rotação de textura e material por índice, e repetir a rodada.

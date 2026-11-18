# Contrato de execução da migração

Aprovação do RM: 2026-11-17 ("Legal, então agora a próxima etapa seria montar todos os códigos que são determinísticos"). Versão 1, 2026-11-17.

Este contrato manda na execução da migração (Parte 1 do `docs/PLANO.md`). Ele diz o que fazer, em que ordem, o que pode rodar ao mesmo tempo e como cada pacote fecha. Os itens vêm dos seis inventários em `tests/bench/2026-11-17-inventario/`. O script `tools/contrato/confere.py` prova que cada item do inventário está em exatamente um pacote deste contrato.

## 1. Objetivo e limite

- **Objetivo:** o FusionFall beta-20100104 inteiro jogável no navegador, com o visual do original, contra o OpenFusion sem alteração.
- **Fora do contrato:** melhorias gráficas (Partes 2 e 3 do plano), mudança no OpenFusion, mudança nos arquivos originais, publicação fora deste Mac.
- **Limite da mudança:** escrevo só em `/Users/rm/Projects/fusionfall`, fora de `vendor/` e `game-assets/`. Instalação, ação externa e mudança de contrato pedem aprovação do RM.

## 2. Tipos de trabalho

| Tipo | Definição | Como fecha |
|---|---|---|
| **Determinístico (D)** | Código converte ou corrige por regra fixa. O resultado tem uma resposta certa que um comando mede: contagem, hash, valor lido do original, evento no log do servidor | O comando de prova passa. Ninguém julga |
| **Heurístico (H)** | A resposta certa não sai de uma conta: aparência, sensação, causa de um defeito sem prova, calibração sem gabarito | Precisa de um **oráculo** (o que serve de gabarito) e de um **juiz** (quem decide), escritos no `cenario.md` antes da primeira rodada |

Regras do trabalho heurístico:

1. Spike com no máximo 3 rodadas, baseline congelado antes da primeira e uma variável por rodada (regra 13 da Constituição).
2. Diagnóstico: até 3 hipóteses; a causa só é declarada quando um teste prova uma e refuta as outras.
3. Sem oráculo, o pacote não fecha: ele volta ao RM.
4. Juiz da aparência: o RM, em A/B com a mesma exposição e a mesma posição.

## 3. Portões

Cada pacote declara quais portões precisa passar.

| Portão | Pergunta | Prova |
|---|---|---|
| **P1 Conservação** | O convertido tem tudo o que o original tem? | Auditoria de conservação: original = convertido, por contagem e por referência. Divergência acima de zero falha o comando |
| **P2 Build** | O build contém tudo o que o código pede em execução? | Shaders pedidos por nome, cenas e bundles presentes; cada pedido do navegador responde 200 |
| **P3 Navegador** | Funciona no navegador? | Robô: 0 erro novo no console, eventos esperados no log do servidor, captura de tela gravada |

## 4. Trilhas e regras de sequência

O Unity abre um projeto por vez. Por isso, quase tudo que mexe no jogo anda numa fila só.

| Trilha | O que entra | Paralelismo |
|---|---|---|
| **U — Unity** | Tudo que roda o Unity ou escreve em `client/` | **Sequencial.** Um pacote por vez, na ordem da seção 5 |
| **L — Livre** | Ferramentas fora de `client/`: robô, servidor HTTP, scripts, geradores, leitura do original | Paralela à trilha U |
| **N — Navegador** | Provas no navegador contra o build de trabalho | Paralela à trilha U, depois do U10 |
| **Subagentes** | Estudo só de leitura, `cenario.md` do próximo pacote, conferência de fatos | Paralelos a tudo. Não rodam o Unity e não escrevem em `client/` |

Regras obrigatórias:

1. **Um Unity por vez, um projeto só.** Ninguém escreve em `client/` com o Unity rodando. Arquivo para `client/` é preparado em `derived/pendente/` e instalado entre duas rodadas.
2. **Nenhuma conversão parcial** no projeto antes do U02 provar idempotência: duas rodadas seguidas dão a mesma auditoria.
3. **O build que o RM joga** fica numa pasta própria e só muda depois de P1, P2 e P3. O build de trabalho fica em outra pasta.
4. **Backup do banco** do OpenFusion antes de teste que muda personagem.
5. **Um pacote aberto por trilha.**

## 5. Pacotes

Esforço: P pequeno, M médio, G grande. "Depende" lista o que precisa fechar antes.

### Trilha U (sequencial, nesta ordem)

| Pacote | O que faz | Tipo | Itens | Depende | Portões |
|---|---|---|---|---|---|
| U01 | Comando único (tiles → bundles → auditoria → amostragem → build), auditoria bloqueante, pasta datada por rodada, tempo por fase, validador corrigido | D | B30, B34, B35, B36, B37 | — | P1 |
| U02 | Conversor dos tiles idempotente: `Conteiner()` reabre em vez de apagar; `Salva` grava tudo o que o conversor criou; versão do conversor em cada prefab | D | A01, A02, A03, A24, B31 | U01 | P1 (duas rodadas iguais) |
| U03 | Diagnóstico do rosa e da câmera no 12_03: teste no editor e no build, desligando uma coisa por vez (terreno, shaders do terreno, água) | H — oráculo: contagem de pixels magenta; juiz: o teste | A01b, C01b | U01 | — |
| U04 | Scripts nos tiles: spike em 1 tile, depois todos | D | A05–A12 | U02 | P1 |
| U05 | Componentes e animação no conversor: Skybox, FlareLayer, RenderTexture, eventos e curvas de animação, shaders e malhas embutidos do 2.x, nome original das texturas, contadores limpos | D | C01, A16, A17, A18, A19, C23, P01, A20, A21, P02, A22, A23, A30 | U02 | P1 |
| U06 | Interface no conversor: estilos `customStyles` e as 293 texturas de fundo; campos da fonte | D | C06, C07 | U02 | P1 |
| U07 | Shaders pedidos por nome entram no build | D | C03, C04, C15, P10 | U01 | P2 |
| U08 | Configurações do projeto iguais ao original, lidas do `mainData` por script | D | A15, A25, B12, B17, B18, B19, B20, B21 | — | valor = original |
| U09 | Página: modelo próprio 1020×638 com faixas, DPR 1, `autoSyncPersistentDataPath`, senha de teste fora da pasta pública | D | B01, B02, B03, B04, B05, B10, C08 | L02 | P3 |
| U10 | Reconversão completa da zona livre e do tutorial; build de trabalho | D | A04, B33, C18 | U02–U09, L01, L02 | P1, P2, P3 → **Marco A2** |
| U11 | Spike das fontes pelo TextCore | H — oráculo: texto legível com a forma da fonte original; juiz: o RM | C05 | U10 | P3 |
| U12 | Carga assíncrona real | D — métrica: nenhuma trava acima de 100 ms | B27, B28, C09, C19 | U10 | P3 |
| U13 | Terreno: lightmap, grama e malha do terreno | H — oráculo: gabarito visual; juiz: o RM | A13, A14, C12, C13 | U10 | P1, P3 |
| U14 | Zona paga: 139 resourceFiles e 132 tiles | D | A26, A27, A28, J04, P08 | U10 com P3 passado | P1, P2, P3 |
| U15 | Tamanho dos bundles e descarga de cena e bundle | D — métricas: tamanho e memória ao cruzar 20 tiles | B15, B16, B25, B26, C17 | U14 | P3 → **Marco B** |
| U16 | Compatibilidade com resposta certa | D | C20, C21, C22, C24, C25, C27, C28, C29, C30, C32, C33 | U10 | P3 |
| U17 | Compatibilidade sem gabarito | H — oráculo: fórmula do Unity 2.x ou gabarito; juiz: o teste ou o RM | B22, C10, C11, C14, C16, C34 | U10 | P3 |
| U18 | Build de produção e perfis Original e Melhorado | D | B07, B08, B09, B11 | U10 | P2, P3 |
| U19 | Conversão incremental | D — métrica: uma rodada de um bundle em poucos minutos | B32 | U15 | P1 |

### Trilha L (paralela)

| Pacote | O que faz | Tipo | Itens | Depende |
|---|---|---|---|---|
| L01 | Robô de navegador sem instalação: Chrome do sistema por DevTools e WebSocket nativo do Node 24. Conta erros, lê eventos, mede FPS e travadas, tira captura | D | B38 | — |
| L02 | Servidor HTTP com compressão e cabeçalhos; script que sobe, para e confere servidor, pontes e páginas; gravação do banco a cada 60 s | D | B13, B14, B41, B42, B46 | — |
| L03 | Ferramentas corrigidas: regex do `riscos.py`, gerador da lista de portabilidade (nomes com "s", janelas desenhadas por outros scripts, provas do M1), inventário de classes | D | C31 | — |
| L04 | Tabelas xdt conferidas campo a campo | D | P13 | — |

### Trilha N (paralela, depois do U10)

| Pacote | O que faz | Tipo | Itens | Depende |
|---|---|---|---|---|
| N01 | Fila de erros do console: contar, agrupar, achar a causa de cada grupo | D na contagem, H na causa | B39, C02 | U10, L01 |
| N02 | Jornada: login digitado, criação, tutorial, combate, nanos, missões, itens, vendedores, troca, grupo, amigos, email, chat, transporte, corridas, ovos, música, GM, saída | D na evidência (evento no log do servidor); H na aparência (juiz: o RM) | J01–J03, J05–J22, P03, P06, P07, P09, P12, P15 | U10, L01; zona paga depois do U14 |
| N03 | Interface: cada janela aberta, usada e fechada; digitação, cursor, tela cheia, áudio | D na evidência (0 "Unable to find style", 0 exceção); H na aparência (juiz: o RM) | I01–I26, B06, C26, C35, C36 | U10, U11, L01 |
| N04 | Desempenho, memória e navegadores | D — métricas: 60 FPS, carga ≤ 30 s, memória, Chrome, Safari e Firefox | B24, B29, B40 | U10, L01 → **Marco C** com N02 e N03 |

### Fechados sem ação

| Itens | Motivo |
|---|---|
| A29 | Classes vazias no original (0 bytes) |
| P04, P11 | Ausência que também existe no original |
| P05, P14 | Já migrado e medido |
| B23 | Diferença sem efeito; fica registrada |

### Decisões do RM

| Item | Pergunta | Padrão proposto | Bloqueia |
|---|---|---|---|
| — | Gabarito visual dos pacotes heurísticos | O RM julga A/B; a conta do programa original serve de referência | U11, U13, U17 e a aparência em N02 e N03 |
| B43 | Jogar de outro aparelho da rede | Não, até o Marco A2 | Nada antes do F7 |
| B44 | Servidor antigo nas portas 23000 e 23001 | Manter parado o que não usamos | Nada |
| B45 | Nível da conta do RM | Conta comum para jogar; conta GM só para testes | N02 |
| — | 32 tiles (x 16–23, y 12–15) dependem de 36 bundles ausentes da versão; o cliente nunca os pede | Fora do teto | Nada |

## 6. Marcos

| Marco | Pronto quando |
|---|---|
| **A2** | U10 passa P1, P2 e P3: o RM joga a zona livre e o tutorial sem área magenta, com câmera, interface e efeitos |
| **B** | U14 e U15 passam: os 170 tiles carregam no navegador, auditoria zero, memória medida |
| **C** | Toda a trilha U, N02, N03 e N04 passam: os critérios de sucesso do `docs/PLANO.md` |

## 7. Controle de mudança

1. Defeito novo ganha um ID e entra na fila do pacote certo. Ele só interrompe o pacote aberto se bloquear o portão desse pacote.
2. O estado de um pacote sai da saída dos portões, nunca de edição manual.
3. Mudança neste contrato entra como emenda datada na seção 9. O texto aprovado não é reescrito.
4. Sair do contrato (arquivo fora do limite, ação externa, instalação, decisão do RM) pede aprovação.
5. Rodar `python3 -I tools/contrato/confere.py` depois de cada emenda.

## 8. Relato

Em cada ponto de controle, o relato tem três linhas: o objetivo original, o que funciona de ponta a ponta (com a prova) e o próximo pacote. Um pacote fecha com `resultados.md` na sua pasta datada em `tests/bench/`.

## 9. Emendas

- **2026-11-18, E6 (processo):** novo portão **P0 Cobertura**, definido em `docs/COBERTURA.md`: a migração só é declarada pronta com SEM COBERTURA = 0 no inventário fechado do original, hash canônico em todas as classes, robô em todos os tiles e toda requisição de asset do código resolvida. O RM não aponta defeitos para a lista crescer: a lista vem do original por script.
- **2026-11-17, E5 (decisão do RM):** "o padrão de aceite é conteúdo bater byte a byte". Novo portão **P1b Hash canônico**: para cada asset convertido (malha, textura, clipe, som, material, campos de script), o SHA-256 da representação canônica do conteúdo lido de volta do Unity é igual ao do original decodificado. Divergência acima de zero falha a rodada. O formato de arquivo do Unity 6 difere do 2.5, então o hash é do conteúdo, não do arquivo. Shaders traduzidos e comportamento em execução continuam no P3. Consequência imediata: as texturas deixam de ser descomprimidas e recomprimidas; os blocos originais são copiados.
- **2026-11-17, E4:** U12 (carga assíncrona) sobe para antes da prova P3 do U10. Motivo medido pelo robô (L01): a carga síncrona trava a página 41 a 88 s depois do login; o servidor de login derruba a sessão depois de 32 a 48 s sem resposta (`CNLoginServer.cpp:625-641`); 4 de 5 rodadas não chegaram ao mundo.
- **2026-11-17, E3:** ordem da trilha U: U04 antes do U03. Motivo: o U03 compara editor e build, e o portão P1 bloqueia o build até os scripts dos tiles estarem ligados (U04).
- **2026-11-17, E2:** U02, item A01: em vez de "o contêiner reabre", a conversão de tiles só roda completa (guarda contra `S5_TILES` no comando único e no método antigo) e cada contêiner é apagado uma vez por rodada. Motivo: reabrir somaria cópias a cada rodada e quebraria a idempotência.
- **2026-11-17, E1:** item novo A30 (nome da textura convertida difere do original), achado pela amostragem na prova do U01; entra no U05.

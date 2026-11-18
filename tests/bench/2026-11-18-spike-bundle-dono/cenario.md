# Spike — bundle dono (2026-11-18)

Escrito antes do resultado da rodada `scripts/migrar.sh zona-livre bundles,auditoria,hash,cena,amostra,build`.

## Hipótese

O OOM do perfil completo vem da regra "o primeiro bundle que lista um caminho fica com o asset". Com a regra "o asset referenciado fica no bundle dono do arquivo original; os outros bundles recebem cópia", cada resourceFile convertido depende só do que o original dependia.

## Baseline

- Zona livre antes da mudança: o fecho de `characterselection` tem 32 bundles e 405 MB (manifesto das 12h03).
- Perfil completo antes da mudança: 178 bundles e 1.569 MB, com 1.368 arestas entre resourceFiles.
- Original: `CharacterSelection` depende de CharTexture, CharacterCreation, Effects, NpcTexture e Tutorial.

## Critérios (todos precisam passar)

1. O conversor registra 0 dependências fora do original (`conversao-bundles.txt`).
2. O fecho de `characterselection.resourcefile` fica abaixo de 405 MB.
3. Os portões de hash (P1b) e de cena não pioram: textura, malha, material e som com 0 divergências, e cena com 0 divergências. Só ficam os clipes já conhecidos.
4. O robô (`acoes-gm.json`) chega a `PC_LOADING_COMPLETE` sem erro novo no console.

## Veredito

- PASSOU: os 4 critérios passam. O próximo passo é a rodada completa.
- FALHOU: algum critério falha. A falha vai para `resultados.md` com a causa medida.

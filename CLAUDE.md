# FusionFall

FusionFall jogável no navegador, ligado a um servidor OpenFusion e montado sobre os arquivos originais do jogo. Projeto recomeçado do zero em 2026-11-16; o projeto anterior (`fusionfall-web`) foi apagado e não serve de referência.

## Stack e sistemas que toca

- Stack do cliente: a confirmar (não herdar as escolhas do projeto anterior sem decisão nova).
- `vendor/OpenFusion`: servidor C++ oficial, clone limpo de `github.com/OpenFusionProject/OpenFusion`.
- `vendor/OpenFusionLauncher`: launcher oficial, clone limpo; fonte dos manifestos de versão com o hash de cada arquivo.
- `game-assets/<versao>/`: arquivos originais do jogo, baixados de `cdn.dexlabs.systems` por `scripts/baixar-assets.py`, que confere o SHA-256 contra o manifesto.

## Convenções

- Commits em Conventional Commits (o hook do hub impõe).
- `vendor/` e `game-assets/` ficam fora do git e nunca são editados. Dado derivado vai para outra pasta.

## Regras

- Arquivo original nunca é alterado. Se o hash diverge do manifesto, baixe de novo.
- Mudança no servidor OpenFusion só com decisão registrada; o clone fica igual ao oficial.
- Segredos ficam fora do repositório, em `~/.credentials/`.

## Memória

Leia `memory_bank/activeContext.md` no início de toda sessão e atualize-o no fim; o histórico está em `progress.md`. A Constituição e as skills do hub chegam pelo `~/.claude/CLAUDE.md` global, então este arquivo não as repete.

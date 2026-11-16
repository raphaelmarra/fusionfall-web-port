# S1 — OpenFusion local no Mac

Escrito antes da execução (scenario-testbench, componente determinístico, N = 1).

## Pergunta

O OpenFusion oficial compila e roda no Mac (Apple Silicon) a partir de uma cópia local, sem tocar em `vendor/OpenFusion`?

## Passa quando (todos)

1. `run/openfusion` está no mesmo commit de `vendor/OpenFusion` (`a83e331`).
2. O build com CMake (`PROTOCOL_VERSION=104`) termina e gera `bin/fusion`.
3. Com o servidor rodando, as portas 23000 (login) e 23001 (shard) estão em escuta (`lsof`).
4. `git -C vendor/OpenFusion status --porcelain --ignored` sai vazio antes e depois.

## Se falhar

Usar o `Dockerfile` do próprio clone e repetir os critérios 3 e 4.

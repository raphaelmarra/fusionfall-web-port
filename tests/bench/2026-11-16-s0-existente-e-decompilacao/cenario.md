# S0 — O que já existe e decompilação do cliente

Escrito antes da execução (scenario-testbench, componente determinístico, N = 1).

## Perguntas

1. Converter os assets fora do jogo ou ler os originais em execução? Algum projeto existente serve de base?
2. O código do cliente sai do `main.unity3d` e decompila em C# legível?

## Passa quando (todos)

1. Os 6 projetos de terceiros foram lidos como dado, com resposta citando arquivo e linha, e a escolha (a) ou (b) fica registrada pelo critério do plano: carrega um tile com fidelidade, preserva os componentes de script com os campos e cabe na memória do navegador.
2. `scripts/extrair-main.py` grava os arquivos internos do `main.unity3d` em `derived/beta-20100104/main/`, com o SHA-256 da origem e de cada arquivo num manifesto. Rodar duas vezes dá os mesmos hashes.
3. O `ilspycmd` decompila `Assembly - CSharp.dll` e `Assembly - CSharp - first pass.dll` para um projeto C#, sem erro fatal. Medidos: número de arquivos e de linhas, e quantos métodos têm corrotina (`IEnumerator`).
4. `game-assets/` continua com os hashes do manifesto oficial.

## Se falhar

- Decompilação com erro: compilar o FFSpy e repetir.
- Nenhum projeto serve de base: construir o nosso, com uma frase de motivo.

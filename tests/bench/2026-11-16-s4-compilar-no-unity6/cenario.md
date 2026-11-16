# S4 — O C# decompilado compila no Unity 6?

Escrito antes da execução (scenario-testbench, componente determinístico, N = 1).

## Etapa A (sem licença): `dotnet build` contra as DLLs do editor

O projeto gerado pelo ilspycmd (`derived/beta-20100104/src-u6/`) compila com o .NET SDK, referenciando `Unity.app/Contents/Resources/Scripting/Managed` (Unity 6.3, `6000.3.28f1`).

### Passa quando

1. O build roda até o fim e devolve a lista de erros (o build pode falhar; o que importa é a contagem).
2. Os erros saem contados por código (CS…) e por API, e cada categoria tem uma correção mapeada na camada de compatibilidade ou numa mudança local no código.
3. Nenhuma categoria fica sem caminho de correção. Se uma ficar, vira ADR e reavaliação com o RM.

### Limite

A etapa A não prova o comportamento dentro do Unity: as regras de compilação do editor e do IL2CPP para Web diferem do `dotnet`. A etapa B, no editor, precisa da licença.

## Etapa B (com licença): compilar dentro de um projeto Unity 6

Escrito antes de rodar a etapa B, em 2026-11-16, depois da ativação da licença.

### Montagem

- Projeto `client/` criado pelo editor em modo batch (`-createProject`), com o URP da Fase 1 ainda fora.
- First pass em `client/Assets/Plugins/FusionFall/` (o Unity compila `Plugins/` como first pass), com `Compat25.cs` e a `mysql.data.dll` original. Código principal em `client/Assets/Scripts/FusionFall/`. Fonte: `derived/beta-20100104/src-cs9b/`.
- Editor em modo batch com `-accept-apiupdate`, para o atualizador de API reescrever os atalhos `UnityUpgradable`.

### Passa quando

1. O editor abre o projeto e grava no log a lista de erros de compilação.
2. Os grupos "atalhos `UnityUpgradable`" e "cascata" da etapa A (800 erros) caem pelo menos 90% depois do atualizador.
3. Cada erro restante cai num dos grupos da etapa A ou ganha um grupo novo com correção mapeada.

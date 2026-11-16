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

Fica para depois da ativação da licença pelo RM.

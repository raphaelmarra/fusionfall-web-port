#!/usr/bin/env bash
# Decompila o código do cliente original para derived/<versao>/decompilado/.
# Pré-requisitos: scripts/extrair-main.py rodado; ilspycmd e Unity 6.3 instalados.
# Configurações medidas no S4 (tests/bench/2026-11-16-s4-compilar-no-unity6/):
#   - C# 9 (-lv CSharp9_0): o Unity 6 compila C# 9.
#   - Referência do Unity 6: tira 94% dos tipos desconhecidos.
#   - First pass referenciado pelo nome real do assembly (a5f19caa...), para qualificar tipos aninhados.
#   - Código principal com AnonymousMethods=false: o Mono antigo gerou métodos anônimos
#     genéricos que o ILSpy usava sem gerar a definição (122 erros).
# O resultado NÃO é copiado para client/ por este script: a cópia apaga as trocas e o
# trabalho do atualizador de API, então ela é um passo manual e commitado à parte.
set -euo pipefail
raiz="$(cd "$(dirname "$0")/.." && pwd)"
ver="${1:-beta-20100104}"
d="$raiz/derived/$ver"
unity="${UNITY_MANAGED:-/Applications/Unity/Hub/Editor/6000.3.28f1/Unity.app/Contents/Resources/Scripting/Managed}"
export DOTNET_ROOT="${DOTNET_ROOT:-/opt/homebrew/opt/dotnet/libexec}" PATH="$PATH:$HOME/.dotnet/tools"

mkdir -p "$d/refs" "$d/decompilado/Assembly-CSharp-firstpass" "$d/decompilado/Assembly-CSharp"
cp "$d/main/Assembly - CSharp - first pass.dll" "$d/refs/a5f19caa4f35a471ba29c7d29c97150b.dll"
comum=(-p -lv CSharp9_0 -r "$d/refs" -r "$d/main" -r "$unity" -r "$unity/UnityEngine")
ilspycmd "${comum[@]}" -o "$d/decompilado/Assembly-CSharp-firstpass" "$d/main/Assembly - CSharp - first pass.dll"
ilspycmd "${comum[@]}" -ds AnonymousMethods=false -o "$d/decompilado/Assembly-CSharp" "$d/main/Assembly - CSharp.dll"
# Terceiro assembly do jogo: 7 scripts dos Standard Assets do Unity, em UnityScript (runtime Boo).
mkdir -p "$d/decompilado/Assembly-UnityScript-firstpass"
ilspycmd "${comum[@]}" -o "$d/decompilado/Assembly-UnityScript-firstpass" "$d/main/Assembly - UnityScript - first pass.dll"
echo "arquivos .cs: $(find "$d/decompilado" -name '*.cs' | wc -l)"

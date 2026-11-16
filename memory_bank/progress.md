# Progress — Linha do tempo

> Registro cronológico de tudo que aconteceu: sucessos, fracassos, versões, decisões.
> Novas entradas NO TOPO. Nunca apagar entradas — a história é o ativo.

## 2026-11-16

- **[decisão]** Plano aprovado pelo RM (`docs/PLANO.md`): portar o cliente original para Unity 6 Web, sem reescrever; ponte WebSocket→TCP na frente do OpenFusion intacto; só servidor próprio; arte do modo melhorado = original realçado.
- **[medição]** Cliente: `Assembly - CSharp.dll` 1,7 MB, sem ofuscação, interface OnGUI. Protocolo: 505 tipos de pacote; o servidor trata 10 no login e 115 no shard. Assets: 587 arquivos serializados (versão 6) lidos sem falha; 563.811 objetos, 188 shaders em cerca de 18 famílias, 1 luz em tempo real, 44.708 componentes de script de 147 classes. Detalhe em `docs/PLANO.md`.
- **[pesquisa]** Não existe cliente de FusionFall no navegador. AssetRipper declara suporte só a partir do Unity 3.5. Candidatos a reaproveitar: OpenFusion-Pocket, UnityPackFF, ff-unpack, FFSpy, ffproto.

- **[marco]** Projeto aberto do zero. O projeto anterior (`fusionfall-web`) e todos os derivados foram apagados por decisão do RM. Clones limpos do OpenFusion (`a83e331`) e do OpenFusionLauncher (`efffc01`) em `vendor/`. Arquivos originais da versão `beta-20100104` baixados de novo do CDN por `scripts/baixar-assets.py`, com o SHA-256 conferido contra o manifesto oficial.

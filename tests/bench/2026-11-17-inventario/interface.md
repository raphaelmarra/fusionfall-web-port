# Inventário — interface (subagente, 2026-11-17)

Só leitura. Medição: árvore de tipos do `sharedassets0.assets` original (tt.py) contra `client/Assets/Convertido/Recursos/sharedassets0.assets.asset` (skins.py).

## Defeito comum

- **Estilos:** original 498 estilos customizados (399 com nome) em 26 skins; convertido 0 com nome (20 vazios por skin). O conversor lê `m_CustomStyles` (`S5Tile.cs:905`); o 2.5 usa `customStyles`. Código cita até 368 dos 399 nomes, em 53 arquivos. MEDIDO.
- **Texturas de fundo dos estilos:** 328 distintas, **293 ausentes** no convertido (original 680 Texture2D, convertido 375). MEDIDO. Corrigir só a leitura dos estilos não basta.
- **Fontes:** 13 usadas, as 13 convertidas, mas todas com `m_Texture` nulo, `m_FontSize 0` e `m_FontData` vazio; o atlas fica só no material (`GUI/Text Shader`). MEDIDO.
- 31 pedidos diferem só na caixa (`BigFont14` x `BIGFont14`); a busca provavelmente ignora caixa. HIPÓTESE.

## Janelas e telas (N est. = nomes de estilo citados no arquivo, teto)

| ID | Tela | Falta ou está errado | Estado | Esf. |
|---|---|---|---|---|
| I01 | Carga (AssetLoader 6, LoadingScreenTips) | 9 estilos; ExternalCall MarkProgress | MEDIDO | P |
| I02 | Launcher, EULA, servidor | estilos; OpenURL para site morto | MEDIDO | P |
| I03 | Login (CnLoginMode) | campos pretos, fonte genérica; digitação | MEDIDO / NÃO MEDIDO | M |
| I04 | Seleção de personagem (25) | estilos; ExternalCall HomePage | MEDIDO | P |
| I05 | Criação, nome, envio (32+18+2) | 61 estilos, texturas dos botões | MEDIDO | P |
| I06 | HUD e minimapa (cnGUINanocom 19) | material do minimapa sem `_DecalTex`; ExternalCall PageOut/HomePage/PayPage | MEDIDO (sintoma) | M |
| I07 | Barra rápida, nano wheel, buffs, overheat, info, nome do mapa | estilos | MEDIDO | P |
| I08 | Chat (26 + 14) | estilos; digitação e Enter | MEDIDO / NÃO MEDIDO | M |
| I09 | Nomes e balões (9) | estilos | MEDIDO | P |
| I10 | Mensagens do sistema (5) | estilos | MEDIDO | P |
| I11 | Interação com NPC (11) | estilos | MEDIDO | P |
| I12 | Missões (28) | estilos; textura mission_body | MEDIDO | P |
| I13 | Mapa do mundo (15) | estilos; DrawTexture com sourceRect | MEDIDO | M |
| I14 | Transporte (10) | estilos | MEDIDO | P |
| I15 | Inventário e equipamento (9 arquivos) | 72 estilos (maior skin), texturas | MEDIDO | M |
| I16 | Troca, loja, banco | estilos | MEDIDO | P |
| I17 | E-mail | estilos; `emailsubdataback` não existe no original (defeito do original) | MEDIDO | P |
| I18 | Loja paga, upsell | estilos; ExternalCall PayPage | MEDIDO | P |
| I19 | Combinação, encantamento | estilos; textura CombiStatItemBG | MEDIDO | P |
| I20 | Nanos | estilos | MEDIDO | P |
| I21 | Opções (18) | estilos; resolução e tela cheia no navegador | MEDIDO / HIPÓTESE | M |
| I22 | Guia, ajuda | estilos | MEDIDO | P |
| I23 | Corrida, ranking (9+29) | estilos | MEDIDO | P |
| I24 | Sair, ressurreição, regras, eventos | estilos; ExternalCall HomePage | MEDIDO | P |
| I25 | GUIText (FPS), cnMoviePlayer | substitutos não desenham | MEDIDO | P |
| I26 | 7 ferramentas de teste no bloco D | candidatas a fora do teto | HIPÓTESE | P |

**Lacuna na lista da paridade:** o bloco D só lista os 54 arquivos com `void OnGUI`; faltam as janelas desenhadas por outro script (cnGUINanocom, CnGuiChat, MenuChatScript, cnQuickSlot, cnSystemMessageManager, PrintName, 5 Popups, CnGuiCharacter_info, CnGuiWpnOverheat, cnDisplayMapName, cnNanoWheel, CnGuiSkillBuffIcon, cnGuiHelp, CnGuiLoadingScreenTips).

## Dependências do navegador

ExternalCall 15 chamadas (página só registra no console); OpenURL 7 para sites mortos; `Screen.lockCursor` 87 em 25 arquivos (exige gesto, Esc solta); tela cheia e `SetResolution`; digitação em 9 arquivos de interface, FocusControl 14, teclas Return, Tab, BackQuote, F9 — nada disso testado.

## Provado

Tela de login desenha (arte, logo, caixa, campos, botões), com fonte genérica e campos pretos. HUD no mundo mostra o texto do chat. Nenhuma digitação nem clique provado; nenhum dos 54 itens do bloco D provado.

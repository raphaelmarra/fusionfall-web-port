# D1 — derived/webgl-mem/bundles

```json
{
 "cobertura": {
  "pasta": "derived/webgl-mem/bundles",
  "arquivos": 964,
  "lidos": 964,
  "com_shader": 756,
  "erros": [],
  "dados_player": [
   {
    "arquivo": "derived/webgl-ptr/Build/webgl-mem.data",
    "lido": true,
    "shaders": 307
   },
   {
    "arquivo": "derived/webgl-ptr/Build/webgl-ptr.data",
    "lido": true,
    "shaders": 307
   }
  ]
 },
 "objetos_shader": 6771,
 "objetos_bundle": 6157,
 "objetos_player": 614,
 "nomes_unicos": 314,
 "nomes_unicos_bundle": 84,
 "objetos_com_FALTA": 3850,
 "nomes_com_FALTA": 65,
 "objetos_com_SUSPEITA": 3940,
 "nomes_com_SUSPEITA": 106,
 "nomes_com_conteudo_diferente_bundle_vs_player": [],
 "nomes_com_dois_objetos_no_mesmo_player": [
  "Hidden/TerrainEngine/Details/BillboardWavingDoublePass",
  "Hidden/TerrainEngine/Details/Vertexlit",
  "Hidden/TerrainEngine/Details/WavingDoublePass",
  "Particles/Additive"
 ],
 "por_origem": {
  "bundle": {
   "objetos": 6157,
   "nomes": 84,
   "nomes_que_declaram_FOG_EXP2": 65,
   "nomes_com_variante_FOG_EXP2": 0,
   "objetos_com_FALTA": 3848,
   "nomes_com_FALTA": 65,
   "objetos_com_SUSPEITA": 3848,
   "nomes_com_SUSPEITA": 65,
   "nomes_por_grupo": {
    "F1 FOG_EXP2 declarada sem variante (modo usado em execução)": 65,
    "F2 FOG_LINEAR/FOG_EXP declarada sem variante": 65,
    "K2 palavra do fonte ausente no bundle": 1,
    "K3 palavra de variante do 2.5 sem equivalente no bundle": 2
   }
  },
  "player": {
   "objetos": 614,
   "nomes": 303,
   "nomes_que_declaram_FOG_EXP2": 229,
   "nomes_com_variante_FOG_EXP2": 229,
   "objetos_com_FALTA": 2,
   "nomes_com_FALTA": 1,
   "objetos_com_SUSPEITA": 92,
   "nomes_com_SUSPEITA": 44,
   "nomes_por_grupo": {
    "F5 fonte com programa sem multi_compile_fog (no 2.5 a névoa era automática)": 1,
    "K2 palavra do fonte ausente no bundle": 1,
    "K3 palavra de variante do 2.5 sem equivalente no bundle": 6,
    "L lightmap declarada sem variante": 39
   }
  }
 },
 "grupos": {
  "F1 FOG_EXP2 declarada sem variante (modo usado em execução)": {
   "classe": "FALTA",
   "nomes": 65,
   "objetos": 3848
  },
  "F2 FOG_LINEAR/FOG_EXP declarada sem variante": {
   "classe": "SUSPEITA",
   "nomes": 65,
   "objetos": 3848
  },
  "F5 fonte com programa sem multi_compile_fog (no 2.5 a névoa era automática)": {
   "classe": "SUSPEITA",
   "nomes": 1,
   "objetos": 2
  },
  "K2 palavra do fonte ausente no bundle": {
   "classe": "FALTA",
   "nomes": 1,
   "objetos": 171
  },
  "K3 palavra de variante do 2.5 sem equivalente no bundle": {
   "classe": "SUSPEITA",
   "nomes": 6,
   "objetos": 352
  },
  "L lightmap declarada sem variante": {
   "classe": "SUSPEITA",
   "nomes": 39,
   "objetos": 78
  },
  "W palavra ligada pelo código (EnableKeyword) sem shader lido que a declare": {
   "classe": "FALTA",
   "nomes": 3,
   "objetos": 3
  }
 },
 "duplicados": {
  "nomes": 74,
  "copias_extras": 6073,
  "nomes_com_versoes_diferentes": []
 },
 "palavras_do_codigo": [
  "WATER_REFLECTIVE",
  "WATER_REFRACTIVE",
  "WATER_SIMPLE"
 ],
 "palavras_do_codigo_sem_shader_que_declare": [
  "WATER_REFLECTIVE",
  "WATER_REFRACTIVE",
  "WATER_SIMPLE"
 ],
 "palavras_do_codigo_sem_pragma_no_fonte": [
  "WATER_REFLECTIVE",
  "WATER_REFRACTIVE",
  "WATER_SIMPLE"
 ],
 "shaders_que_declaram_lightmap": [
  "Hidden/Internal-DeferredShading",
  "Hidden/TerrainEngine/Details/BillboardWavingDoublePass",
  "Hidden/TerrainEngine/Details/Vertexlit",
  "Hidden/TerrainEngine/Details/WavingDoublePass",
  "Hidden/TerrainEngine/Splatmap/Diffuse-AddPass",
  "Hidden/TerrainEngine/Splatmap/Diffuse-Base",
  "Legacy Shaders/Bumped Diffuse",
  "Legacy Shaders/Bumped Specular",
  "Legacy Shaders/Decal",
  "Legacy Shaders/Diffuse",
  "Legacy Shaders/Diffuse Detail",
  "Legacy Shaders/Lightmapped/Bumped Diffuse",
  "Legacy Shaders/Lightmapped/Bumped Specular",
  "Legacy Shaders/Lightmapped/Diffuse",
  "Legacy Shaders/Lightmapped/Specular",
  "Legacy Shaders/Parallax Diffuse",
  "Legacy Shaders/Parallax Specular",
  "Legacy Shaders/Reflective/Bumped Diffuse",
  "Legacy Shaders/Reflective/Bumped Specular",
  "Legacy Shaders/Reflective/Diffuse",
  "Legacy Shaders/Reflective/Parallax Diffuse",
  "Legacy Shaders/Reflective/Parallax Specular",
  "Legacy Shaders/Reflective/Specular",
  "Legacy Shaders/Self-Illumin/Bumped Diffuse",
  "Legacy Shaders/Self-Illumin/Bumped Specular",
  "Legacy Shaders/Self-Illumin/Diffuse",
  "Legacy Shaders/Self-Illumin/Parallax Diffuse",
  "Legacy Shaders/Self-Illumin/Parallax Specular",
  "Legacy Shaders/Self-Illumin/Specular",
  "Legacy Shaders/Specular",
  "Legacy Shaders/Transparent/Bumped Diffuse",
  "Legacy Shaders/Transparent/Bumped Specular",
  "Legacy Shaders/Transparent/Cutout/Bumped Diffuse",
  "Legacy Shaders/Transparent/Cutout/Bumped Specular",
  "Legacy Shaders/Transparent/Cutout/Diffuse",
  "Legacy Shaders/Transparent/Cutout/Specular",
  "Legacy Shaders/Transparent/Diffuse",
  "Legacy Shaders/Transparent/Parallax Diffuse",
  "Legacy Shaders/Transparent/Parallax Specular",
  "Legacy Shaders/Transparent/Specular",
  "Nature/Terrain/Diffuse",
  "Skin_FusionEffect",
  "Skin_FusionEffect_blendOneOne",
  "Skin_FusionEffect_blendSrcalphaInvsrcalpha"
 ]
}
```

## FALTA F1 FOG_EXP2 declarada sem variante (modo usado em execução) — 65 nomes, 3848 objetos

- `Hidden/TerrainEngine/CameraFacingBillboardTree` em 170 arquivo(s) (mundo/map_00_00, mundo/map_00_01, mundo/map_00_02…): ss0/p0 FOG_EXP2 falta sobre [[]]
- `Hidden/TerrainEngine/Details/BillboardWavingDoublePass` em 170 arquivo(s) (mundo/map_00_00, mundo/map_00_01, mundo/map_00_02…): ss0/p0 FOG_EXP2 falta sobre [[]]; ss0/p1 FOG_EXP2 falta sobre [[]]
- `Hidden/TerrainEngine/Details/Vertexlit` em 170 arquivo(s) (mundo/map_00_00, mundo/map_00_01, mundo/map_00_02…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `Hidden/TerrainEngine/Details/WavingDoublePass` em 170 arquivo(s) (mundo/map_00_00, mundo/map_00_01, mundo/map_00_02…): ss0/p0 FOG_EXP2 falta sobre [[]]; ss0/p1 FOG_EXP2 falta sobre [[]]; ss1/p0 FOG_EXP2 falta sobre [[]]
- `Hidden/TerrainEngine/Splatmap/Lightmap-AddPass` em 162 arquivo(s) (mundo/customassetbundle-014f46a5965354584bdde44da095cafb, mundo/customassetbundle-018461e1073cc4327b64ea7fed87ffb0, mundo/customassetbundle-02d66e9453fa04a7699bc34b313202c5…): ss0/p0 FOG_EXP2 falta sobre [[]]; ss1/p0 FOG_EXP2 falta sobre [[]]
- `Hidden/TerrainEngine/Splatmap/Lightmap-BaseMap` em 162 arquivo(s) (mundo/customassetbundle-014f46a5965354584bdde44da095cafb, mundo/customassetbundle-018461e1073cc4327b64ea7fed87ffb0, mundo/customassetbundle-02d66e9453fa04a7699bc34b313202c5…): ss0/p0 FOG_EXP2 falta sobre [[]]; ss1/p0 FOG_EXP2 falta sobre [[]]; ss1/p1 FOG_EXP2 falta sobre [[]]; ss2/p0 FOG_EXP2 falta sobre [[]]
- `Hidden/TerrainEngine/Splatmap/Lightmap-FirstPass` em 162 arquivo(s) (mundo/customassetbundle-014f46a5965354584bdde44da095cafb, mundo/customassetbundle-018461e1073cc4327b64ea7fed87ffb0, mundo/customassetbundle-02d66e9453fa04a7699bc34b313202c5…): ss0/p0 FOG_EXP2 falta sobre [[]]; ss1/p0 FOG_EXP2 falta sobre [[]]
- `MiniMapRender` em 1 arquivo(s) (tutorial.resourcefile): ss0/p0 FOG_EXP2 falta sobre [[]]
- `Skin_DirLight_AmbLight_blendSrcalphaInvsrcalpha` em 78 arquivo(s) (rec/customassetbundle-014f46a5965354584bdde44da095cafb, rec/customassetbundle-018461e1073cc4327b64ea7fed87ffb0, rec/customassetbundle-02d66e9453fa04a7699bc34b313202c5…): ss0/p0 FOG_EXP2 falta sobre [[]]
- `Skin_DirLight_AmbLight_blendSrcalphaInvsrcalpha_cullOff` em 14 arquivo(s) (rec/customassetbundle-22545ba66565848a08e39c0346cfbb08, rec/customassetbundle-24d05a331a0e046ee827276ebb90b5bb, rec/customassetbundle-38e84128471c24a7d8de2ccdcae93ad7…): ss0/p0 FOG_EXP2 falta sobre [[]]
- `Skin_FusionEffect_blendSrcalphaInvsrcalpha` em 33 arquivo(s) (rec/customassetbundle-014f46a5965354584bdde44da095cafb, rec/customassetbundle-018461e1073cc4327b64ea7fed87ffb0, rec/customassetbundle-209386cd2079d430eb135729c0662d5d…): ss0/p0 FOG_EXP2 falta sobre [[]]
- `SkinnedToonShading_blendSrcalphaInvsrcalpha` em 78 arquivo(s) (rec/customassetbundle-014f46a5965354584bdde44da095cafb, rec/customassetbundle-018461e1073cc4327b64ea7fed87ffb0, rec/customassetbundle-02d66e9453fa04a7699bc34b313202c5…): ss0/p0 FOG_EXP2 falta sobre [[]]; ss0/p1 FOG_EXP2 falta sobre [[]]
- `SkinnedToonShading_blendSrcalphaInvsrcalpha_cullOff` em 14 arquivo(s) (rec/customassetbundle-22545ba66565848a08e39c0346cfbb08, rec/customassetbundle-24d05a331a0e046ee827276ebb90b5bb, rec/customassetbundle-38e84128471c24a7d8de2ccdcae93ad7…): ss0/p0 FOG_EXP2 falta sobre [[]]; ss0/p1 FOG_EXP2 falta sobre [[]]
- `ToonShading_blendSrcalphaInvsrcalpha` em 17 arquivo(s) (rec/customassetbundle-014f46a5965354584bdde44da095cafb, rec/customassetbundle-22545ba66565848a08e39c0346cfbb08, rec/customassetbundle-38e84128471c24a7d8de2ccdcae93ad7…): ss0/p0 FOG_EXP2 falta sobre [[]]; ss0/p1 FOG_EXP2 falta sobre [[]]
- `ffWater` em 169 arquivo(s) (dongresources_00_09.resourcefile, dongresources_01_03.resourcefile, dongresources_01_04.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[]]; ss1/p0 FOG_EXP2 falta sobre [[]]; ss2/p0 FOG_EXP2 falta sobre [[]]; ss3/p0 FOG_EXP2 falta sobre [[]]
- `fusionStar` em 1 arquivo(s) (tutorial.resourcefile): ss0/p0 FOG_EXP2 falta sobre [[]]
- `normal` em 75 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_11.resourcefile, dongresources_02_12.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendOneOneTest` em 8 arquivo(s) (dongresources_02_12.resourcefile, dongresources_05_02.resourcefile, dongresources_05_10.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendOneOneTest_cullOff` em 9 arquivo(s) (dongresources_02_11.resourcefile, dongresources_02_12.resourcefile, dongresources_02_13.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendOneOneTest_zwriteOff_cullOff` em 5 arquivo(s) (dongresources_03_05.resourcefile, dongresources_13_02.resourcefile, mundo/customassetbundle-496e07f10dcdc49089a4dc02e763eb82…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaInvsrcalpha` em 216 arquivo(s) (dongresources_02_03.resourcefile, dongresources_02_04.resourcefile, dongresources_02_05.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaInvsrcalphaTest` em 160 arquivo(s) (dongresources_01_11.resourcefile, dongresources_01_12.resourcefile, dongresources_01_13.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]; ss0/p1 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]; ss1/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaInvsrcalphaTest_cullOff` em 176 arquivo(s) (dongresources_02_03.resourcefile, dongresources_02_04.resourcefile, dongresources_02_05.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]; ss0/p1 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]; ss1/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaInvsrcalphaTest_cullOff_vertexColorAD` em 76 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_11.resourcefile, dongresources_02_12.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]; ss0/p1 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]; ss1/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaInvsrcalphaTest_vertexColorAD` em 4 arquivo(s) (dongresources_03_06.resourcefile, dongresources_05_02.resourcefile, mundo/customassetbundle-489330be222c44a45915ae0bd90095c8…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]; ss0/p1 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]; ss1/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaInvsrcalphaTest_zwriteOff` em 3 arquivo(s) (dongresources_04_05.resourcefile, mundo/customassetbundle-bf04bb43a097344ed86b62b943d0d65b, rec/customassetbundle-fa9dbcf4604f64024b06ff1d5e375918): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaInvsrcalphaTest_zwriteOff_cullOff` em 36 arquivo(s) (dongresources_02_11.resourcefile, dongresources_02_12.resourcefile, dongresources_02_13.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaInvsrcalpha_cullOff` em 159 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_12.resourcefile, dongresources_02_13.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaInvsrcalpha_cullOff_vertexColorAD` em 95 arquivo(s) (dongresources_02_03.resourcefile, dongresources_02_04.resourcefile, dongresources_02_12.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaInvsrcalpha_vertexColorAD` em 185 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_05.resourcefile, dongresources_02_11.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaInvsrcalpha_zwriteOff` em 115 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_12.resourcefile, dongresources_02_13.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaInvsrcalpha_zwriteOff_cullOff` em 71 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_13.resourcefile, dongresources_03_04.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaInvsrcalpha_zwriteOff_cullOff_vertexColorAD` em 22 arquivo(s) (dongresources_04_07.resourcefile, dongresources_05_05.resourcefile, dongresources_05_06.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaInvsrccolor` em 17 arquivo(s) (dongresources_03_04.resourcefile, dongresources_03_05.resourcefile, dongresources_04_02.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaOne` em 41 arquivo(s) (dongresources_02_11.resourcefile, dongresources_02_12.resourcefile, dongresources_02_13.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaOneTest` em 3 arquivo(s) (dongresources_12_15.resourcefile, mundo/customassetbundle-fa9dbcf4604f64024b06ff1d5e375918, rec/customassetbundle-fa9dbcf4604f64024b06ff1d5e375918): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaOneTest_cullOff` em 1 arquivo(s) (rec/customassetbundle-fa9dbcf4604f64024b06ff1d5e375918): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaOne_cullOff` em 5 arquivo(s) (dongresources_05_06.resourcefile, dongresources_05_07.resourcefile, mundo/customassetbundle-b7afc5c36d0034850882d2aa88361576…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaOne_vertexColorAD` em 4 arquivo(s) (dongresources_05_11.resourcefile, dongresources_05_12.resourcefile, mundo/customassetbundle-550746e028f2a4f2dabf3eaf1d4a1c72…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaOne_zwriteOff` em 105 arquivo(s) (dongresources_01_03.resourcefile, dongresources_01_11.resourcefile, dongresources_01_12.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaOne_zwriteOff_cullOff` em 88 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_11.resourcefile, dongresources_02_12.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaOne_zwriteOff_cullOff_vertexColorAD` em 30 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_12.resourcefile, dongresources_02_13.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaOne_zwriteOff_vertexColorAD` em 28 arquivo(s) (dongresources_02_13.resourcefile, dongresources_04_02.resourcefile, dongresources_05_02.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaZero` em 4 arquivo(s) (dongresources_07_06.resourcefile, dongresources_12_01.resourcefile, mundo/customassetbundle-02d66e9453fa04a7699bc34b313202c5…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrccolorInvsrcalpha_zwriteOff_cullOff` em 2 arquivo(s) (dongresources_12_10.resourcefile, mundo/customassetbundle-b35a71b799a32429bbe08591cf8fa254): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrccolorOne_zwriteOff_cullOff` em 1 arquivo(s) (rec/customassetbundle-fa9dbcf4604f64024b06ff1d5e375918): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_glow_blendOneOne_zwriteOff_vertexColorAD` em 2 arquivo(s) (dongresources_02_13.resourcefile, mundo/customassetbundle-5669d21d9b1ff46b1b074e34bb4d8402): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_glow_blendSrcalphaInvsrcalpha` em 57 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_11.resourcefile, dongresources_02_12.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_glow_blendSrcalphaInvsrcalphaTest_cullOff` em 6 arquivo(s) (dongresources_03_05.resourcefile, dongresources_06_06.resourcefile, dongresources_11_01.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `normal_glow_blendSrcalphaInvsrcalphaTest_cullOff_vertexColorAD` em 2 arquivo(s) (dongresources_02_13.resourcefile, mundo/customassetbundle-5669d21d9b1ff46b1b074e34bb4d8402): ss0/p0 FOG_EXP2 falta sobre [[], ['POINT'], ['SPOT']]
- `particle_blendDestalphaInvsrccolor_zwriteOff_cullOff` em 79 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_12.resourcefile, dongresources_02_13.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[]]; ss1/p0 FOG_EXP2 falta sobre [[]]
- `particle_blendInvdestcolorOne_zwriteOff_cullOff` em 31 arquivo(s) (dongresources_02_11.resourcefile, dongresources_02_13.resourcefile, dongresources_03_11.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[]]; ss1/p0 FOG_EXP2 falta sobre [[]]
- `particle_blendInvsrcalphaOne_zwriteOff_cullOff` em 1 arquivo(s) (rec/customassetbundle-fa9dbcf4604f64024b06ff1d5e375918): ss0/p0 FOG_EXP2 falta sobre [[]]; ss1/p0 FOG_EXP2 falta sobre [[]]
- `particle_blendInvsrccolorDestalpha_zwriteOff_cullOff` em 5 arquivo(s) (dongresources_10_10.resourcefile, dongresources_15_11.resourcefile, mundo/customassetbundle-fa9dbcf4604f64024b06ff1d5e375918…): ss0/p0 FOG_EXP2 falta sobre [[]]; ss1/p0 FOG_EXP2 falta sobre [[]]
- `particle_blendInvsrccolorInvsrccolor_zwriteOff_cullOff` em 17 arquivo(s) (dongresources_02_12.resourcefile, dongresources_02_13.resourcefile, dongresources_05_04.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[]]; ss1/p0 FOG_EXP2 falta sobre [[]]
- `particle_blendOneInvsrccolor_zwriteOff_cullOff` em 73 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_12.resourcefile, dongresources_02_13.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[]]; ss1/p0 FOG_EXP2 falta sobre [[]]
- `particle_blendOneOne_zwriteOff_cullOff` em 81 arquivo(s) (dongresources_01_11.resourcefile, dongresources_02_04.resourcefile, dongresources_02_11.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[]]; ss1/p0 FOG_EXP2 falta sobre [[]]
- `particle_blendSrcalphaDestalpha_zwriteOff_cullOff` em 1 arquivo(s) (rec/customassetbundle-fa9dbcf4604f64024b06ff1d5e375918): ss0/p0 FOG_EXP2 falta sobre [[]]; ss1/p0 FOG_EXP2 falta sobre [[]]
- `particle_blendSrcalphaInvsrcalpha_zwriteOff_cullOff` em 1 arquivo(s) (rec/customassetbundle-fa9dbcf4604f64024b06ff1d5e375918): ss0/p0 FOG_EXP2 falta sobre [[]]; ss1/p0 FOG_EXP2 falta sobre [[]]
- `particle_blendSrcalphaInvsrccolor_zwriteOff_cullOff` em 16 arquivo(s) (dongresources_02_04.resourcefile, dongresources_03_12.resourcefile, dongresources_06_06.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[]]; ss1/p0 FOG_EXP2 falta sobre [[]]
- `particle_blendSrcalphaOne_zwriteOff_cullOff` em 78 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_12.resourcefile, dongresources_02_13.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[]]; ss1/p0 FOG_EXP2 falta sobre [[]]
- `particle_blendSrcalphaZero_zwriteOff_cullOff` em 1 arquivo(s) (rec/customassetbundle-fa9dbcf4604f64024b06ff1d5e375918): ss0/p0 FOG_EXP2 falta sobre [[]]; ss1/p0 FOG_EXP2 falta sobre [[]]
- `particle_blendSrccolorInvsrcalpha_zwriteOff_cullOff` em 1 arquivo(s) (rec/customassetbundle-fa9dbcf4604f64024b06ff1d5e375918): ss0/p0 FOG_EXP2 falta sobre [[]]; ss1/p0 FOG_EXP2 falta sobre [[]]
- `particle_blendSrccolorOne_zwriteOff_cullOff` em 80 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_12.resourcefile, dongresources_02_13.resourcefile…): ss0/p0 FOG_EXP2 falta sobre [[]]; ss1/p0 FOG_EXP2 falta sobre [[]]
- `particle_blendZeroInvsrcalpha_zwriteOff_cullOff` em 1 arquivo(s) (rec/customassetbundle-fa9dbcf4604f64024b06ff1d5e375918): ss0/p0 FOG_EXP2 falta sobre [[]]; ss1/p0 FOG_EXP2 falta sobre [[]]

## SUSPEITA F2 FOG_LINEAR/FOG_EXP declarada sem variante — 65 nomes, 3848 objetos

- `Hidden/TerrainEngine/CameraFacingBillboardTree` em 170 arquivo(s) (mundo/map_00_00, mundo/map_00_01, mundo/map_00_02…): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]
- `Hidden/TerrainEngine/Details/BillboardWavingDoublePass` em 170 arquivo(s) (mundo/map_00_00, mundo/map_00_01, mundo/map_00_02…): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]; ss0/p1 FOG_EXP falta sobre [[]]; ss0/p1 FOG_LINEAR falta sobre [[]]
- `Hidden/TerrainEngine/Details/Vertexlit` em 170 arquivo(s) (mundo/map_00_00, mundo/map_00_01, mundo/map_00_02…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `Hidden/TerrainEngine/Details/WavingDoublePass` em 170 arquivo(s) (mundo/map_00_00, mundo/map_00_01, mundo/map_00_02…): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]; ss0/p1 FOG_EXP falta sobre [[]]; ss0/p1 FOG_LINEAR falta sobre [[]] …
- `Hidden/TerrainEngine/Splatmap/Lightmap-AddPass` em 162 arquivo(s) (mundo/customassetbundle-014f46a5965354584bdde44da095cafb, mundo/customassetbundle-018461e1073cc4327b64ea7fed87ffb0, mundo/customassetbundle-02d66e9453fa04a7699bc34b313202c5…): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]; ss1/p0 FOG_EXP falta sobre [[]]; ss1/p0 FOG_LINEAR falta sobre [[]]
- `Hidden/TerrainEngine/Splatmap/Lightmap-BaseMap` em 162 arquivo(s) (mundo/customassetbundle-014f46a5965354584bdde44da095cafb, mundo/customassetbundle-018461e1073cc4327b64ea7fed87ffb0, mundo/customassetbundle-02d66e9453fa04a7699bc34b313202c5…): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]; ss1/p0 FOG_EXP falta sobre [[]]; ss1/p0 FOG_LINEAR falta sobre [[]] …
- `Hidden/TerrainEngine/Splatmap/Lightmap-FirstPass` em 162 arquivo(s) (mundo/customassetbundle-014f46a5965354584bdde44da095cafb, mundo/customassetbundle-018461e1073cc4327b64ea7fed87ffb0, mundo/customassetbundle-02d66e9453fa04a7699bc34b313202c5…): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]; ss1/p0 FOG_EXP falta sobre [[]]; ss1/p0 FOG_LINEAR falta sobre [[]]
- `MiniMapRender` em 1 arquivo(s) (tutorial.resourcefile): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]
- `Skin_DirLight_AmbLight_blendSrcalphaInvsrcalpha` em 78 arquivo(s) (rec/customassetbundle-014f46a5965354584bdde44da095cafb, rec/customassetbundle-018461e1073cc4327b64ea7fed87ffb0, rec/customassetbundle-02d66e9453fa04a7699bc34b313202c5…): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]
- `Skin_DirLight_AmbLight_blendSrcalphaInvsrcalpha_cullOff` em 14 arquivo(s) (rec/customassetbundle-22545ba66565848a08e39c0346cfbb08, rec/customassetbundle-24d05a331a0e046ee827276ebb90b5bb, rec/customassetbundle-38e84128471c24a7d8de2ccdcae93ad7…): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]
- `Skin_FusionEffect_blendSrcalphaInvsrcalpha` em 33 arquivo(s) (rec/customassetbundle-014f46a5965354584bdde44da095cafb, rec/customassetbundle-018461e1073cc4327b64ea7fed87ffb0, rec/customassetbundle-209386cd2079d430eb135729c0662d5d…): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]
- `SkinnedToonShading_blendSrcalphaInvsrcalpha` em 78 arquivo(s) (rec/customassetbundle-014f46a5965354584bdde44da095cafb, rec/customassetbundle-018461e1073cc4327b64ea7fed87ffb0, rec/customassetbundle-02d66e9453fa04a7699bc34b313202c5…): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]; ss0/p1 FOG_EXP falta sobre [[]]; ss0/p1 FOG_LINEAR falta sobre [[]]
- `SkinnedToonShading_blendSrcalphaInvsrcalpha_cullOff` em 14 arquivo(s) (rec/customassetbundle-22545ba66565848a08e39c0346cfbb08, rec/customassetbundle-24d05a331a0e046ee827276ebb90b5bb, rec/customassetbundle-38e84128471c24a7d8de2ccdcae93ad7…): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]; ss0/p1 FOG_EXP falta sobre [[]]; ss0/p1 FOG_LINEAR falta sobre [[]]
- `ToonShading_blendSrcalphaInvsrcalpha` em 17 arquivo(s) (rec/customassetbundle-014f46a5965354584bdde44da095cafb, rec/customassetbundle-22545ba66565848a08e39c0346cfbb08, rec/customassetbundle-38e84128471c24a7d8de2ccdcae93ad7…): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]; ss0/p1 FOG_EXP falta sobre [[]]; ss0/p1 FOG_LINEAR falta sobre [[]]
- `ffWater` em 169 arquivo(s) (dongresources_00_09.resourcefile, dongresources_01_03.resourcefile, dongresources_01_04.resourcefile…): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]; ss1/p0 FOG_EXP falta sobre [[]]; ss1/p0 FOG_LINEAR falta sobre [[]] …
- `fusionStar` em 1 arquivo(s) (tutorial.resourcefile): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]
- `normal` em 75 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_11.resourcefile, dongresources_02_12.resourcefile…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendOneOneTest` em 8 arquivo(s) (dongresources_02_12.resourcefile, dongresources_05_02.resourcefile, dongresources_05_10.resourcefile…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendOneOneTest_cullOff` em 9 arquivo(s) (dongresources_02_11.resourcefile, dongresources_02_12.resourcefile, dongresources_02_13.resourcefile…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendOneOneTest_zwriteOff_cullOff` em 5 arquivo(s) (dongresources_03_05.resourcefile, dongresources_13_02.resourcefile, mundo/customassetbundle-496e07f10dcdc49089a4dc02e763eb82…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaInvsrcalpha` em 216 arquivo(s) (dongresources_02_03.resourcefile, dongresources_02_04.resourcefile, dongresources_02_05.resourcefile…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaInvsrcalphaTest` em 160 arquivo(s) (dongresources_01_11.resourcefile, dongresources_01_12.resourcefile, dongresources_01_13.resourcefile…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]; ss0/p1 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p1 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']] …
- `normal_blendSrcalphaInvsrcalphaTest_cullOff` em 176 arquivo(s) (dongresources_02_03.resourcefile, dongresources_02_04.resourcefile, dongresources_02_05.resourcefile…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]; ss0/p1 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p1 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']] …
- `normal_blendSrcalphaInvsrcalphaTest_cullOff_vertexColorAD` em 76 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_11.resourcefile, dongresources_02_12.resourcefile…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]; ss0/p1 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p1 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']] …
- `normal_blendSrcalphaInvsrcalphaTest_vertexColorAD` em 4 arquivo(s) (dongresources_03_06.resourcefile, dongresources_05_02.resourcefile, mundo/customassetbundle-489330be222c44a45915ae0bd90095c8…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]; ss0/p1 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p1 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']] …
- `normal_blendSrcalphaInvsrcalphaTest_zwriteOff` em 3 arquivo(s) (dongresources_04_05.resourcefile, mundo/customassetbundle-bf04bb43a097344ed86b62b943d0d65b, rec/customassetbundle-fa9dbcf4604f64024b06ff1d5e375918): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaInvsrcalphaTest_zwriteOff_cullOff` em 36 arquivo(s) (dongresources_02_11.resourcefile, dongresources_02_12.resourcefile, dongresources_02_13.resourcefile…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaInvsrcalpha_cullOff` em 159 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_12.resourcefile, dongresources_02_13.resourcefile…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaInvsrcalpha_cullOff_vertexColorAD` em 95 arquivo(s) (dongresources_02_03.resourcefile, dongresources_02_04.resourcefile, dongresources_02_12.resourcefile…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaInvsrcalpha_vertexColorAD` em 185 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_05.resourcefile, dongresources_02_11.resourcefile…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaInvsrcalpha_zwriteOff` em 115 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_12.resourcefile, dongresources_02_13.resourcefile…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaInvsrcalpha_zwriteOff_cullOff` em 71 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_13.resourcefile, dongresources_03_04.resourcefile…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaInvsrcalpha_zwriteOff_cullOff_vertexColorAD` em 22 arquivo(s) (dongresources_04_07.resourcefile, dongresources_05_05.resourcefile, dongresources_05_06.resourcefile…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaInvsrccolor` em 17 arquivo(s) (dongresources_03_04.resourcefile, dongresources_03_05.resourcefile, dongresources_04_02.resourcefile…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaOne` em 41 arquivo(s) (dongresources_02_11.resourcefile, dongresources_02_12.resourcefile, dongresources_02_13.resourcefile…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaOneTest` em 3 arquivo(s) (dongresources_12_15.resourcefile, mundo/customassetbundle-fa9dbcf4604f64024b06ff1d5e375918, rec/customassetbundle-fa9dbcf4604f64024b06ff1d5e375918): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaOneTest_cullOff` em 1 arquivo(s) (rec/customassetbundle-fa9dbcf4604f64024b06ff1d5e375918): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaOne_cullOff` em 5 arquivo(s) (dongresources_05_06.resourcefile, dongresources_05_07.resourcefile, mundo/customassetbundle-b7afc5c36d0034850882d2aa88361576…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaOne_vertexColorAD` em 4 arquivo(s) (dongresources_05_11.resourcefile, dongresources_05_12.resourcefile, mundo/customassetbundle-550746e028f2a4f2dabf3eaf1d4a1c72…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaOne_zwriteOff` em 105 arquivo(s) (dongresources_01_03.resourcefile, dongresources_01_11.resourcefile, dongresources_01_12.resourcefile…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaOne_zwriteOff_cullOff` em 88 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_11.resourcefile, dongresources_02_12.resourcefile…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaOne_zwriteOff_cullOff_vertexColorAD` em 30 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_12.resourcefile, dongresources_02_13.resourcefile…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaOne_zwriteOff_vertexColorAD` em 28 arquivo(s) (dongresources_02_13.resourcefile, dongresources_04_02.resourcefile, dongresources_05_02.resourcefile…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrcalphaZero` em 4 arquivo(s) (dongresources_07_06.resourcefile, dongresources_12_01.resourcefile, mundo/customassetbundle-02d66e9453fa04a7699bc34b313202c5…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrccolorInvsrcalpha_zwriteOff_cullOff` em 2 arquivo(s) (dongresources_12_10.resourcefile, mundo/customassetbundle-b35a71b799a32429bbe08591cf8fa254): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_blendSrccolorOne_zwriteOff_cullOff` em 1 arquivo(s) (rec/customassetbundle-fa9dbcf4604f64024b06ff1d5e375918): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_glow_blendOneOne_zwriteOff_vertexColorAD` em 2 arquivo(s) (dongresources_02_13.resourcefile, mundo/customassetbundle-5669d21d9b1ff46b1b074e34bb4d8402): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_glow_blendSrcalphaInvsrcalpha` em 57 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_11.resourcefile, dongresources_02_12.resourcefile…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_glow_blendSrcalphaInvsrcalphaTest_cullOff` em 6 arquivo(s) (dongresources_03_05.resourcefile, dongresources_06_06.resourcefile, dongresources_11_01.resourcefile…): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `normal_glow_blendSrcalphaInvsrcalphaTest_cullOff_vertexColorAD` em 2 arquivo(s) (dongresources_02_13.resourcefile, mundo/customassetbundle-5669d21d9b1ff46b1b074e34bb4d8402): ss0/p0 FOG_EXP falta sobre [[], ['POINT'], ['SPOT']]; ss0/p0 FOG_LINEAR falta sobre [[], ['POINT'], ['SPOT']]
- `particle_blendDestalphaInvsrccolor_zwriteOff_cullOff` em 79 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_12.resourcefile, dongresources_02_13.resourcefile…): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]; ss1/p0 FOG_EXP falta sobre [[]]; ss1/p0 FOG_LINEAR falta sobre [[]]
- `particle_blendInvdestcolorOne_zwriteOff_cullOff` em 31 arquivo(s) (dongresources_02_11.resourcefile, dongresources_02_13.resourcefile, dongresources_03_11.resourcefile…): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]; ss1/p0 FOG_EXP falta sobre [[]]; ss1/p0 FOG_LINEAR falta sobre [[]]
- `particle_blendInvsrcalphaOne_zwriteOff_cullOff` em 1 arquivo(s) (rec/customassetbundle-fa9dbcf4604f64024b06ff1d5e375918): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]; ss1/p0 FOG_EXP falta sobre [[]]; ss1/p0 FOG_LINEAR falta sobre [[]]
- `particle_blendInvsrccolorDestalpha_zwriteOff_cullOff` em 5 arquivo(s) (dongresources_10_10.resourcefile, dongresources_15_11.resourcefile, mundo/customassetbundle-fa9dbcf4604f64024b06ff1d5e375918…): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]; ss1/p0 FOG_EXP falta sobre [[]]; ss1/p0 FOG_LINEAR falta sobre [[]]
- `particle_blendInvsrccolorInvsrccolor_zwriteOff_cullOff` em 17 arquivo(s) (dongresources_02_12.resourcefile, dongresources_02_13.resourcefile, dongresources_05_04.resourcefile…): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]; ss1/p0 FOG_EXP falta sobre [[]]; ss1/p0 FOG_LINEAR falta sobre [[]]
- `particle_blendOneInvsrccolor_zwriteOff_cullOff` em 73 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_12.resourcefile, dongresources_02_13.resourcefile…): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]; ss1/p0 FOG_EXP falta sobre [[]]; ss1/p0 FOG_LINEAR falta sobre [[]]
- `particle_blendOneOne_zwriteOff_cullOff` em 81 arquivo(s) (dongresources_01_11.resourcefile, dongresources_02_04.resourcefile, dongresources_02_11.resourcefile…): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]; ss1/p0 FOG_EXP falta sobre [[]]; ss1/p0 FOG_LINEAR falta sobre [[]]
- `particle_blendSrcalphaDestalpha_zwriteOff_cullOff` em 1 arquivo(s) (rec/customassetbundle-fa9dbcf4604f64024b06ff1d5e375918): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]; ss1/p0 FOG_EXP falta sobre [[]]; ss1/p0 FOG_LINEAR falta sobre [[]]
- `particle_blendSrcalphaInvsrcalpha_zwriteOff_cullOff` em 1 arquivo(s) (rec/customassetbundle-fa9dbcf4604f64024b06ff1d5e375918): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]; ss1/p0 FOG_EXP falta sobre [[]]; ss1/p0 FOG_LINEAR falta sobre [[]]
- `particle_blendSrcalphaInvsrccolor_zwriteOff_cullOff` em 16 arquivo(s) (dongresources_02_04.resourcefile, dongresources_03_12.resourcefile, dongresources_06_06.resourcefile…): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]; ss1/p0 FOG_EXP falta sobre [[]]; ss1/p0 FOG_LINEAR falta sobre [[]]
- `particle_blendSrcalphaOne_zwriteOff_cullOff` em 78 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_12.resourcefile, dongresources_02_13.resourcefile…): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]; ss1/p0 FOG_EXP falta sobre [[]]; ss1/p0 FOG_LINEAR falta sobre [[]]
- `particle_blendSrcalphaZero_zwriteOff_cullOff` em 1 arquivo(s) (rec/customassetbundle-fa9dbcf4604f64024b06ff1d5e375918): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]; ss1/p0 FOG_EXP falta sobre [[]]; ss1/p0 FOG_LINEAR falta sobre [[]]
- `particle_blendSrccolorInvsrcalpha_zwriteOff_cullOff` em 1 arquivo(s) (rec/customassetbundle-fa9dbcf4604f64024b06ff1d5e375918): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]; ss1/p0 FOG_EXP falta sobre [[]]; ss1/p0 FOG_LINEAR falta sobre [[]]
- `particle_blendSrccolorOne_zwriteOff_cullOff` em 80 arquivo(s) (dongresources_02_04.resourcefile, dongresources_02_12.resourcefile, dongresources_02_13.resourcefile…): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]; ss1/p0 FOG_EXP falta sobre [[]]; ss1/p0 FOG_LINEAR falta sobre [[]]
- `particle_blendZeroInvsrcalpha_zwriteOff_cullOff` em 1 arquivo(s) (rec/customassetbundle-fa9dbcf4604f64024b06ff1d5e375918): ss0/p0 FOG_EXP falta sobre [[]]; ss0/p0 FOG_LINEAR falta sobre [[]]; ss1/p0 FOG_EXP falta sobre [[]]; ss1/p0 FOG_LINEAR falta sobre [[]]

## SUSPEITA F5 fonte com programa sem multi_compile_fog (no 2.5 a névoa era automática) — 1 nomes, 2 objetos

- `shadow` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): client/Assets/ShadersOriginais/shadow.shader

## FALTA K2 palavra do fonte ausente no bundle — 1 nomes, 171 objetos

- `ffWater` em 171 arquivo(s) (dongresources_00_09.resourcefile, dongresources_01_03.resourcefile, dongresources_01_04.resourcefile…): WATER_SIMPLE (derived/shaders/originais/ffWater.shader)

## SUSPEITA K3 palavra de variante do 2.5 sem equivalente no bundle — 6 nomes, 352 objetos

- `Hidden/TerrainEngine/Details/BillboardWavingDoublePass` em 172 arquivo(s) (mundo/map_00_00, mundo/map_00_01, mundo/map_00_02…): INTEL_GMA_X3100_WORKAROUND (derived/shaders/originais/Hidden_TerrainEngine_Details_BillboardWavingDoublePass.shader); NO_INTEL_GMA_X3100_WORKAROUND (derived/shaders/originais/Hidden_TerrainEngine_Details_BillboardWavingDoublePass.shader)
- `Hidden/TerrainEngine/Details/WavingDoublePass` em 172 arquivo(s) (mundo/map_00_00, mundo/map_00_01, mundo/map_00_02…): INTEL_GMA_X3100_WORKAROUND (derived/shaders/originais/Hidden_TerrainEngine_Details_WavingDoublePass.shader); NO_INTEL_GMA_X3100_WORKAROUND (derived/shaders/originais/Hidden_TerrainEngine_Details_WavingDoublePass.shader)
- `Hidden/TerrainEngine/Splatmap/Realtime-AddPass` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): DIRECTIONAL (derived/shaders/originais/Hidden_TerrainEngine_Splatmap_Realtime-AddPass.shader); DIRECTIONAL_COOKIE (derived/shaders/originais/Hidden_TerrainEngine_Splatmap_Realtime-AddPass.shader); POINT (derived/shaders/originais/Hidden_TerrainEngine_Splatmap_Realtime-AddPass.shader); POINT_COOKIE (derived/shaders/originais/Hidden_TerrainEngine_Splatmap_Realtime-AddPass.shader) …
- `Hidden/TerrainEngine/Splatmap/Realtime-BlendPass` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): DIRECTIONAL (derived/shaders/originais/Hidden_TerrainEngine_Splatmap_Realtime-BlendPass.shader); DIRECTIONAL_COOKIE (derived/shaders/originais/Hidden_TerrainEngine_Splatmap_Realtime-BlendPass.shader); POINT (derived/shaders/originais/Hidden_TerrainEngine_Splatmap_Realtime-BlendPass.shader); POINT_COOKIE (derived/shaders/originais/Hidden_TerrainEngine_Splatmap_Realtime-BlendPass.shader) …
- `Hidden/TerrainEngine/Splatmap/Realtime-FirstPass` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): DIRECTIONAL (derived/shaders/originais/Hidden_TerrainEngine_Splatmap_Realtime-FirstPass.shader); DIRECTIONAL_COOKIE (derived/shaders/originais/Hidden_TerrainEngine_Splatmap_Realtime-FirstPass.shader); POINT (derived/shaders/originais/Hidden_TerrainEngine_Splatmap_Realtime-FirstPass.shader); POINT_COOKIE (derived/shaders/originais/Hidden_TerrainEngine_Splatmap_Realtime-FirstPass.shader) …
- `Hidden/TerrainEngine/Splatmap/Realtime-UnfilteredPass` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): DIRECTIONAL (derived/shaders/originais/Hidden_TerrainEngine_Splatmap_Realtime-UnfilteredPass.shader); DIRECTIONAL_COOKIE (derived/shaders/originais/Hidden_TerrainEngine_Splatmap_Realtime-UnfilteredPass.shader); POINT (derived/shaders/originais/Hidden_TerrainEngine_Splatmap_Realtime-UnfilteredPass.shader); POINT_COOKIE (derived/shaders/originais/Hidden_TerrainEngine_Splatmap_Realtime-UnfilteredPass.shader) …

## SUSPEITA L lightmap declarada sem variante — 39 nomes, 78 objetos

- `Hidden/Internal-DeferredShading` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 LIGHTMAP_SHADOW_MIXING; ss0/p0 SHADOWS_SHADOWMASK
- `Hidden/TerrainEngine/Details/BillboardWavingDoublePass` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Hidden/TerrainEngine/Details/Vertexlit` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Hidden/TerrainEngine/Details/WavingDoublePass` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Hidden/TerrainEngine/Splatmap/Diffuse-AddPass` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Hidden/TerrainEngine/Splatmap/Diffuse-Base` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Bumped Diffuse` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Bumped Specular` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Decal` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Diffuse` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Diffuse Detail` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Lightmapped/Bumped Diffuse` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING; ss0/p0 SHADOWS_SHADOWMASK …
- `Legacy Shaders/Lightmapped/Diffuse` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING; ss0/p0 SHADOWS_SHADOWMASK …
- `Legacy Shaders/Parallax Diffuse` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Parallax Specular` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Reflective/Bumped Diffuse` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Reflective/Bumped Specular` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Reflective/Diffuse` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Reflective/Parallax Diffuse` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Reflective/Parallax Specular` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Reflective/Specular` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Self-Illumin/Bumped Diffuse` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Self-Illumin/Bumped Specular` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Self-Illumin/Diffuse` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Self-Illumin/Parallax Diffuse` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Self-Illumin/Parallax Specular` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Self-Illumin/Specular` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Specular` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Transparent/Bumped Diffuse` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING
- `Legacy Shaders/Transparent/Bumped Specular` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING
- `Legacy Shaders/Transparent/Cutout/Bumped Diffuse` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Transparent/Cutout/Bumped Specular` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Transparent/Cutout/Diffuse` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Transparent/Cutout/Specular` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …
- `Legacy Shaders/Transparent/Diffuse` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING
- `Legacy Shaders/Transparent/Parallax Diffuse` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING
- `Legacy Shaders/Transparent/Parallax Specular` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING
- `Legacy Shaders/Transparent/Specular` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING
- `Nature/Terrain/Diffuse` em 2 arquivo(s) (player:webgl-mem.data, player:webgl-ptr.data): ss0/p0 DIRLIGHTMAP_COMBINED; ss0/p0 DYNAMICLIGHTMAP_ON; ss0/p0 LIGHTMAP_ON; ss0/p0 LIGHTMAP_SHADOW_MIXING …

## FALTA W palavra ligada pelo código (EnableKeyword) sem shader lido que a declare — 3 nomes, 3 objetos

- `WATER_REFLECTIVE` em 1 arquivo(s) ((global)): nenhum shader lido declara
- `WATER_REFRACTIVE` em 1 arquivo(s) ((global)): nenhum shader lido declara
- `WATER_SIMPLE` em 1 arquivo(s) ((global)): nenhum shader lido declara

## Lidos sem fonte em client/Assets

- `FX/Flare`
- `GUI/Text Shader`
- `Hidden/BlitCopy`
- `Hidden/BlitCopyDepth`
- `Hidden/BlitCopyHDRTonemap`
- `Hidden/BlitCopyWithDepth`
- `Hidden/BlitToDepth`
- `Hidden/BlitToDepth_MSAA`
- `Hidden/ConvertTexture`
- `Hidden/CubeBlend`
- `Hidden/CubeBlur`
- `Hidden/CubeCopy`
- `Hidden/FrameDebuggerRenderTargetDisplay`
- `Hidden/Internal-Colored`
- `Hidden/Internal-CombineDepthNormals`
- `Hidden/Internal-CubemapToEquirect`
- `Hidden/Internal-DebugPattern`
- `Hidden/Internal-DeferredReflections`
- `Hidden/Internal-DeferredShading`
- `Hidden/Internal-DepthNormalsTexture`
- `Hidden/Internal-Flare`
- `Hidden/Internal-GUIRoundedRect`
- `Hidden/Internal-GUIRoundedRectWithColorPerBorder`
- `Hidden/Internal-GUITexture`
- `Hidden/Internal-GUITextureBlit`
- `Hidden/Internal-GUITextureClip`
- `Hidden/Internal-GUITextureClipText`
- `Hidden/Internal-Halo`
- `Hidden/Internal-Loading`
- `Hidden/Internal-MotionVectors`
- `Hidden/Internal-ODSWorldTexture`
- `Hidden/Internal-ScreenSpaceShadows`
- `Hidden/Internal-StencilWrite`
- `Hidden/Internal-UIRAtlasBlitCopy`
- `Hidden/Internal-UIRDefault`
- `Hidden/InternalClear`
- `Hidden/InternalErrorShader`
- `Hidden/Nature/Terrain/Utilities`
- `Hidden/Nature/Tree Creator Albedo Rendertex`
- `Hidden/Nature/Tree Creator Normal Rendertex`
- `Hidden/Nature/Tree Soft Occlusion Bark Rendertex`
- `Hidden/Nature/Tree Soft Occlusion Leaves Rendertex`
- `Hidden/Physics2D/SDF_CapsuleGeometry`
- `Hidden/Physics2D/SDF_CircleGeometry`
- `Hidden/Physics2D/SDF_Line`
- `Hidden/Physics2D/SDF_Point`
- `Hidden/Physics2D/SDF_PolygonGeometry`
- `Hidden/TerrainEngine/BillboardTree`
- `Hidden/TerrainEngine/CameraFacingBillboardTree`
- `Hidden/TerrainEngine/CrossBlendNeighbors`
- `Hidden/TerrainEngine/GenerateNormalmap`
- `Hidden/TerrainEngine/HeightBlitCopy`
- `Hidden/TerrainEngine/PaintHeight`
- `Hidden/TerrainEngine/Splatmap/Diffuse-AddPass`
- `Hidden/TerrainEngine/Splatmap/Diffuse-Base`
- `Hidden/TerrainEngine/Splatmap/Diffuse-BaseGen`
- `Hidden/TerrainEngine/Splatmap/Standard-BaseGen`
- `Hidden/TerrainEngine/TerrainLayerUtils`
- `Hidden/TextCore/Distance Field SSD`
- `Hidden/VR/BlitFromTex2DToTexArraySlice`
- `Hidden/VR/BlitTexArraySlice`
- `Hidden/VideoComposite`
- `Legacy Shaders/Bumped Diffuse`
- `Legacy Shaders/Bumped Specular`
- `Legacy Shaders/Decal`
- `Legacy Shaders/Diffuse`
- `Legacy Shaders/Diffuse Detail`
- `Legacy Shaders/Diffuse Fast`
- `Legacy Shaders/Lightmapped/Bumped Diffuse`
- `Legacy Shaders/Lightmapped/Bumped Specular`
- `Legacy Shaders/Lightmapped/Diffuse`
- `Legacy Shaders/Lightmapped/Specular`
- `Legacy Shaders/Lightmapped/VertexLit`
- `Legacy Shaders/Parallax Diffuse`
- `Legacy Shaders/Parallax Specular`
- `Legacy Shaders/Particles/Additive`
- `Legacy Shaders/Particles/Additive (Soft)`
- `Legacy Shaders/Particles/Alpha Blended`
- `Legacy Shaders/Particles/Alpha Blended Premultiply`
- `Legacy Shaders/Particles/Multiply`
- `Legacy Shaders/Particles/Multiply (Double)`
- `Legacy Shaders/Particles/VertexLit Blended`
- `Legacy Shaders/Particles/~Additive-Multiply`
- `Legacy Shaders/Reflective/Bumped Diffuse`
- `Legacy Shaders/Reflective/Bumped Specular`
- `Legacy Shaders/Reflective/Bumped Unlit`
- `Legacy Shaders/Reflective/Bumped VertexLit`
- `Legacy Shaders/Reflective/Diffuse`
- `Legacy Shaders/Reflective/Parallax Diffuse`
- `Legacy Shaders/Reflective/Parallax Specular`
- `Legacy Shaders/Reflective/Specular`
- `Legacy Shaders/Reflective/VertexLit`
- `Legacy Shaders/Self-Illumin/Bumped Diffuse`
- `Legacy Shaders/Self-Illumin/Bumped Specular`
- `Legacy Shaders/Self-Illumin/Diffuse`
- `Legacy Shaders/Self-Illumin/Parallax Diffuse`
- `Legacy Shaders/Self-Illumin/Parallax Specular`
- `Legacy Shaders/Self-Illumin/Specular`
- `Legacy Shaders/Self-Illumin/VertexLit`
- `Legacy Shaders/Specular`
- `Legacy Shaders/Transparent/Bumped Diffuse`
- `Legacy Shaders/Transparent/Bumped Specular`
- `Legacy Shaders/Transparent/Cutout/Bumped Diffuse`
- `Legacy Shaders/Transparent/Cutout/Bumped Specular`
- `Legacy Shaders/Transparent/Cutout/Diffuse`
- `Legacy Shaders/Transparent/Cutout/Specular`
- `Legacy Shaders/Transparent/Cutout/VertexLit`
- `Legacy Shaders/Transparent/Diffuse`
- `Legacy Shaders/Transparent/Parallax Diffuse`
- `Legacy Shaders/Transparent/Parallax Specular`
- `Legacy Shaders/Transparent/Specular`
- `Legacy Shaders/Transparent/VertexLit`
- `Legacy Shaders/VertexLit`
- `Nature/Terrain/Diffuse`
- `Skybox/6 Sided`
- `Skybox/Cubemap`
- `Skybox/Procedural`
- `Sprites/Default`
- `Sprites/Mask`
- `UI/Default`
- `UI/DefaultETC1`

## Fonte em client/Assets sem objeto lido

- `Hidden/RealcePrevia`

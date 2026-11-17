// Traduzido de SkinnedToonShadingWithOutline.shader por tools/shaders/traduz.py
Shader "SkinnedToonShadingWithOutline" {
	Properties {
		_Color ("Main Color", Color) = (1,1,1,1)
		_AmbColor ("Ambient Color", Color) = (1,1,1,1)
		_Emission ("Emmisive Color", Color) = (0,0,0,0)
		_OutlineColor ("Outline Color", Color) = (0,0,0,1)
		_Outline ("Outline width", Range (.002, 0.03)) = .005
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_ShaderMap ("ToonRamp (RGB)", 2D) = "white" {}
		_FatFactor ("Fat Factor", Range (-0.01,0.01)) = 0
		_SpecMap ("SpecRamp (RGB)", 2D) = "black" {}
	}
		
	SubShader {
		LOD 300
		UsePass "ToonShading/BASE"
		UsePass "ToonShading/OUTLINE"
	} 
	
 	FallBack "Skin_DirLight_AmbLight", 1
}
// Traduzido de normal_blendSrcalphaInvsrcalpha_cullOff_vertexColorAD_fade.shader por tools/shaders/traduz.py
// Avisos: TexGen removido (o Unity 5 ignora)
Shader "normal_blendSrcalphaInvsrcalpha_cullOff_vertexColorAD_fade" {
Properties {
	_Color ("Main Color", Color) = (1,1,1,1)
	_SpecColor ("Spec Color", Color) = (1,1,1,1)
	_AmbColor ("Ambient Color", Color) = (1,1,1,1)
	_Emission ("Emmisive Color", Color) = (0,0,0,0)
	_Shininess ("Shininess", Range (0.01, 1)) = 0.7
	_MainTex ("Base (RGB)", 2D) = "white" {}
	_FogTex ("Fog", 2D) = "white" {  }
}

Category {
	Tags {"Queue"="Transparent-100"}	
	Blend SrcAlpha OneMinusSrcAlpha 
	ColorMask RGBA
	Cull Off
	ColorMaterial AmbientAndDiffuse
	

	SubShader {
		Pass {
			Material {
				Diffuse (1,1,1,1)
				Ambient (1,1,1,1)
				Shininess [_Shininess]
				//	Specular [_SpecColor]
				Emission [_Emission]
			} 
			Lighting On
			SetTexture [_MainTex] {
				Combine texture * primary DOUBLE , texture
			} 
			SetTexture [_FogTex] {
				Matrix [_FogMatrix]
				Combine previous , texture * previous 
			}
		}
	}
}
}
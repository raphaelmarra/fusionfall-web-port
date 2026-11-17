// Traduzido de normal_blendSrcalphaInvsrcalpha_cullOff_fade_normal.shader por tools/shaders/traduz.py
// Avisos: TexGen removido (o Unity 5 ignora)
Shader "normal_blendSrcalphaInvsrcalpha_cullOff_fade_normal" {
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
	Material {
		Diffuse [_Color]
		Ambient [_AmbColor]
		Shininess [_Shininess]
		//	Specular [_SpecColor]
		Emission [_Emission]
	} 
	Lighting On
	
	SubShader {
		LOD 200
		Pass {
			SetTexture [_MainTex] {
				Combine texture * primary DOUBLE , texture
			} 
			SetTexture [_FogTex] {
				Matrix [_FogMatrixNormal]
				Combine previous , texture * previous 
			}
		}
	}
	SubShader {
		Pass {
			Material {
				Diffuse [_Color]
				Ambient [_AmbColor]
				Shininess [_Shininess]
				//	Specular [_SpecColor]
				Emission [_Emission]
			} 
			Lighting On
			SetTexture [_MainTex] {
				Combine texture * primary DOUBLE , texture
			} 
		}
	}
}
}
// Traduzido de normal_blendSrcalphaInvsrcalphaTest_cullOff_vertexColorAD_fade_normal.shader por tools/shaders/traduz.py
// Avisos: TexGen removido (o Unity 5 ignora)
Shader "normal_blendSrcalphaInvsrcalphaTest_cullOff_vertexColorAD_fade_normal" {
Properties {
	_Color ("Main Color", Color) = (1,1,1,1)
	_SpecColor ("Spec Color", Color) = (1,1,1,1)
	_AmbColor ("Ambient Color", Color) = (1,1,1,1)
	_Emission ("Emmisive Color", Color) = (0,0,0,0)
	_Shininess ("Shininess", Range (0.01, 1)) = 0.7
	_MainTex ("Base (RGB)", 2D) = "white" {}
	_Cutoff ("Cutoff", Range (0, 1)) = 0.0
	_FogTex ("Fog", 2D) = "white" {  }
}

Category {
	Tags {"Queue"="Transparent-100"}
	ColorMaterial AmbientAndDiffuse
	Cull Off

	Material {
		Shininess [_Shininess]
		//	Specular [_SpecColor]
		Emission [_Emission]
	} 
	Lighting On


	SubShader {
		LOD 300
		Pass {
			AlphaTest GEqual 0.9
			ColorMask RGBA
			SetTexture [_MainTex] {
				Combine texture * primary DOUBLE, texture
			} 
			SetTexture [_FogTex] {
				Matrix [_FogMatrixNormal]
				Combine previous , texture * previous 
			}
		}
		Pass {
			Blend SrcAlpha OneMinusSrcAlpha 
			ColorMask RGB
			ZWrite Off
			SetTexture [_MainTex] {
				Combine texture * primary DOUBLE, texture
			} 
			SetTexture [_FogTex] {
				Matrix [_FogMatrixNormal]
				Combine previous , texture * previous 
			}
		}
	}
	
	Subshader {
		LOD 200
		Pass {
			AlphaTest Greater [_Cutoff]
			ColorMask RGBA
			SetTexture [_MainTex] {
				Combine texture * primary DOUBLE, texture
			} 
			SetTexture [_FogTex] {
				Matrix [_FogMatrixNormal]
				Combine previous , texture * previous 
			}
		}	
	}

	SubShader {
		LOD 100
		Pass {
			AlphaTest GEqual 0.9
			ColorMask RGBA
			SetTexture [_MainTex] {
				Combine texture * primary DOUBLE, texture
			} 
		}
		Pass {
			Blend SrcAlpha OneMinusSrcAlpha 
			ColorMask RGB
			ZWrite Off
			SetTexture [_MainTex] {
				Combine texture * primary DOUBLE, texture
			} 
		}
	}
	
	Subshader {
		Pass {
			AlphaTest Greater [_Cutoff]
			ColorMask RGBA
			SetTexture [_MainTex] {
				Combine texture * primary DOUBLE, texture
			} 
		}	
	}
}
}
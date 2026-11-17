// Traduzido de shadow.shader por tools/shaders/traduz.py
// Avisos: TexGen removido (o Unity 5 ignora)
Shader "shadow" {
Properties {
	_Color ("Main Color", Color) = (1,1,1,1)
	_MainTex ("Base (RGB)", 2D) = "black" {  }
}

Category {
	Tags {"Queue"="Transparent+3"}
	Blend SrcAlpha OneMinusSrcAlpha 
	ColorMask RGB
	Cull Off
	ZWrite Off
		
	SubShader {
		Pass {
			SeparateSpecular On
			SetTexture [_MainTex] {
				
				constantColor [_Color]
				Combine texture * constant
			} 
		}
	}
}
}
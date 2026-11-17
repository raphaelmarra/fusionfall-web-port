// Código ShaderLab do próprio GlowEffect.cs (filterMatString); só RECT virou 2D.
Shader "FilterCompose" {
	Properties {
		_Color ("Glow Amount", Color) = (1,1,1,1)
		_MainTex ("", 2D) = "white" {}
	}
	SubShader {
		Pass {
			ZTest Always Cull Off ZWrite Off Fog { Mode Off }
			SetTexture [_MainTex] {constantColor [_Color] combine constant * texture}
		}
	}
	Fallback off
}

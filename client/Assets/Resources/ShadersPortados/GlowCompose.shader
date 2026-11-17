// Código ShaderLab do próprio GlowEffect.cs (compositeMatString); só RECT virou 2D.
Shader "GlowCompose" {
	Properties {
		_Color ("Glow Amount", Color) = (1,1,1,1)
		_MainTex ("", 2D) = "white" {}
	}
	SubShader {
		Pass {
			ZTest Always Cull Off ZWrite Off Fog { Mode Off }
			Blend One One
			SetTexture [_MainTex] {constantColor [_Color] combine constant * texture DOUBLE}
		}
	}
	Fallback off
}

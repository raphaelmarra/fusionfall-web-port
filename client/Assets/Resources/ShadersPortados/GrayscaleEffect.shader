// Porte de "Hidden/Grayscale Effect" (sharedassets0, objeto 696), a partir do programa ARB original:
// luminância (0,22; 0,707; 0,071) + _RampOffset consulta a rampa em (lum, 0,5); alfa da imagem.
Shader "Hidden/Grayscale Effect" {
Properties {
	_MainTex ("Base (RGB)", 2D) = "white" {}
	_RampTex ("Base (RGB)", 2D) = "grayscaleRamp" {}
}
SubShader {
	Pass {
		ZTest Always Cull Off ZWrite Off Fog { Mode off }
		CGPROGRAM
		#pragma vertex vert_img
		#pragma fragment frag
		#include "UnityCG.cginc"
		sampler2D _MainTex; sampler2D _RampTex; float _RampOffset;
		fixed4 frag (v2f_img i) : SV_Target {
			fixed4 c = tex2D(_MainTex, i.uv);
			float lum = dot(c.rgb, float3(0.2199707, 0.70703125, 0.070983887)) + _RampOffset;
			return fixed4(tex2D(_RampTex, float2(lum, 0.5)).rgb, c.a);
		}
		ENDCG
	}
}
Fallback off
}

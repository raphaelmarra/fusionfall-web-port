// Pós-processamento da prévia do modo Melhorado (Fase 3): brilho (bloom), mapeamento de tons ACES,
// saturação e vinheta. Só para a prévia no editor; o modo Melhorado de verdade decide o pipeline depois.
Shader "Hidden/RealcePrevia" {
Properties { _MainTex ("", 2D) = "white" {} _Bloom ("", 2D) = "black" {} }
CGINCLUDE
#include "UnityCG.cginc"
sampler2D _MainTex; float4 _MainTex_TexelSize; sampler2D _Bloom;
float _Limiar, _Intensidade, _Exposicao, _Saturacao, _Vinheta; float2 _Dir;
ENDCG
SubShader {
	ZTest Always Cull Off ZWrite Off
	// 0: só o que passa do limiar
	Pass { CGPROGRAM #pragma vertex vert_img
	#pragma fragment f
	fixed4 f (v2f_img i) : SV_Target { float3 c = tex2D(_MainTex, i.uv).rgb; return float4(max(c - _Limiar, 0) / max(1 - _Limiar, 1e-3), 1); }
	ENDCG }
	// 1: desfoque gaussiano de 9 amostras na direção _Dir
	Pass { CGPROGRAM #pragma vertex vert_img
	#pragma fragment f
	fixed4 f (v2f_img i) : SV_Target {
		float2 d = _Dir * _MainTex_TexelSize.xy;
		float w[5] = { 0.227027, 0.1945946, 0.1216216, 0.054054, 0.016216 };
		float3 c = tex2D(_MainTex, i.uv).rgb * w[0];
		for (int k = 1; k < 5; k++) c += (tex2D(_MainTex, i.uv + d * k).rgb + tex2D(_MainTex, i.uv - d * k).rgb) * w[k];
		return float4(c, 1); }
	ENDCG }
	// 2: composição: imagem + brilho, exposição, ACES, saturação e vinheta
	Pass { CGPROGRAM #pragma vertex vert_img
	#pragma fragment f
	fixed4 f (v2f_img i) : SV_Target {
		float3 c = tex2D(_MainTex, i.uv).rgb + tex2D(_Bloom, i.uv).rgb * _Intensidade;
		c *= _Exposicao;
		c = saturate((c * (2.51 * c + 0.03)) / (c * (2.43 * c + 0.59) + 0.14));
		float l = dot(c, float3(0.2126, 0.7152, 0.0722));
		c = lerp(l.xxx, c, _Saturacao);
		float2 v = i.uv - 0.5; c *= 1 - _Vinheta * dot(v, v) * 2;
		return float4(c, 1); }
	ENDCG }
}
Fallback off
}

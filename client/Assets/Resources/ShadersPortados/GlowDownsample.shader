// Porte de "Hidden/Glow Downsample" (sharedassets0, objeto 836), a partir do programa ARB original:
// média de 4 amostras a ±1 texel; cor = média × _Color × (1 − alfa médio); alfa = 0.
Shader "Hidden/Glow Downsample" {
Properties {
	_Color ("Color", color) = (1,1,1,0)
	_MainTex ("", 2D) = "white" {}
}
SubShader {
	ZTest Always Cull Off ZWrite Off Fog { Mode Off }
	Pass {
		CGPROGRAM
		#pragma vertex vert
		#pragma fragment frag
		#include "UnityCG.cginc"
		sampler2D _MainTex; float4 _MainTex_TexelSize; fixed4 _Color;
		struct v2f { float4 pos : SV_POSITION; float2 uv[4] : TEXCOORD0; };
		v2f vert (appdata_img v) {
			v2f o; o.pos = UnityObjectToClipPos(v.vertex);
			float2 t = _MainTex_TexelSize.xy;
			o.uv[0] = v.texcoord + float2(-t.x, -t.y);
			o.uv[1] = v.texcoord + float2( t.x, -t.y);
			o.uv[2] = v.texcoord + float2( t.x,  t.y);
			o.uv[3] = v.texcoord + float2(-t.x,  t.y);
			return o;
		}
		fixed4 frag (v2f i) : SV_Target {
			fixed4 c = (tex2D(_MainTex, i.uv[0]) + tex2D(_MainTex, i.uv[1]) + tex2D(_MainTex, i.uv[2]) + tex2D(_MainTex, i.uv[3])) * 0.25;
			return fixed4(c.rgb * _Color.rgb * (1 - c.a), 0);
		}
		ENDCG
	}
}
Fallback off
}

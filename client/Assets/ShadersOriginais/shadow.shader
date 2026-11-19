// Traduzido de shadow.shader (Unity 2.5) — à mão em 2026-11-18.
// O original gera a coordenada da textura com "TexGen ObjectLinear" + "matrix [_TexGen]": uv = _TexGen × posição do
// vértice no espaço do objeto (o ActorShadowCaster monta a matriz). O tradutor automático tirou o TexGen, e a
// sombra virava um quadrado preto que seguia o personagem. Aqui a mesma conta vai no programa de vértice;
// combinação, mistura, fila e estados são os do original.
// Névoa (2026-11-19): o original não tem Fog { Mode Off }; no 2.5 a função fixa aplicava a névoa da cena (cor da cena,
// só no RGB). No Unity 6 o programa precisa pedir a névoa (multi_compile_fog e as macros UNITY_*_FOG).
Shader "shadow" {
Properties {
	_Color ("Main Color", Color) = (1,1,1,1)
	_MainTex ("Base (RGB)", 2D) = "black" {}
}

Category {
	Tags {"Queue"="Transparent+3"}
	Blend SrcAlpha OneMinusSrcAlpha
	ColorMask RGB
	Cull Off
	ZWrite Off

	SubShader {
		Pass {
		CGPROGRAM
		#pragma vertex vert
		#pragma fragment frag
		#pragma multi_compile_fog
		#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _Color;
			float4x4 _TexGen;
			struct v2f { float4 pos : SV_POSITION; float4 uv : TEXCOORD0; UNITY_FOG_COORDS(1) };
			v2f vert (float4 vertex : POSITION)
			{
				v2f o;
				o.pos = UnityObjectToClipPos(vertex);
				o.uv = mul(_TexGen, float4(vertex.xyz, 1));   // TexGen ObjectLinear + matrix [_TexGen]
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}
			float4 frag (v2f i) : SV_Target
			{
				float4 col = tex2D(_MainTex, i.uv.xy) * _Color;     // Combine texture * constant
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
			}
		ENDCG
		}
	}
}
}

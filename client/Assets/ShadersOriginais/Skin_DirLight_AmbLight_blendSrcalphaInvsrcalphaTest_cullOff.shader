// Traduzido de Skin_DirLight_AmbLight_blendSrcalphaInvsrcalphaTest_cullOff.shader por tools/shaders/traduz.py
// Avisos: passe lê luzes: LightMode Vertex
Shader "Skin_DirLight_AmbLight_blendSrcalphaInvsrcalphaTest_cullOff" {
Properties {
	_Color ("Main Color", Color) = (1,1,1,1)
	_SpecColor ("Spec Color", Color) = (1,1,1,1)
	_AmbColor ("Ambient Color", Color) = (1,1,1,1)
	_Emission ("Emmisive Color", Color) = (0,0,0,0)
	_Shininess ("Shininess", Range (0.01, 1)) = 0.7
	_MainTex ("Base (RGB)", 2D) = "white" {}
	_FatFactor ("Fat Factor", Range (-0.01,0.01)) = 0
	_Cutoff ("Cutoff", Range (0, 1)) = 0.0
	_SpecMap ("SpecRamp (RGB)", 2D) = "black" {}
}

Category {
	Tags {"Queue"="Transparent-100"}
	Blend SrcAlpha OneMinusSrcAlpha 
	ColorMask RGBA
	Cull Off
	Alphatest Greater [_Cutoff]
	
	SubShader {
		Pass {Tags { "LightMode" = "Vertex" }

			Name "BASE"

		CGPROGRAM
		#pragma vertex vert
		#pragma fragment frag
		#pragma multi_compile_fog
		#include "UnityCG.cginc"
			float4 _AmbColor;
			float4 _Color;
			float _FatFactor;
			sampler2D _MainTex;
			float4 _MainTex_ST;
		struct entrada { float4 vertex : POSITION; float3 normal : NORMAL; float4 texcoord : TEXCOORD0; float4 texcoord1 : TEXCOORD1; float4 color : COLOR; float4 tangent : TANGENT; };
		struct v2f {
				float4 pos : SV_POSITION;
				float4 t0 : TEXCOORD0;
				float4 col : COLOR0;
				UNITY_FOG_COORDS(1)
		};
		v2f vert (entrada v) {
				v2f o; o.pos = 0; o.t0 = 0; o.col = float4(1,1,1,1); float4 R0 = 0; float4 R1 = 0;
				float4 c[14];
				c[0] = float4(0, 1, 0.1, 1);
				c[1] = _MainTex_ST;
				c[2] = _Color;
				c[3] = _AmbColor;
				c[4] = float4(_FatFactor, 0, 0, 0);
				c[5] = unity_LightPosition[0];
				c[6] = UNITY_MATRIX_MV[0];
				c[7] = UNITY_MATRIX_MV[1];
				c[8] = UNITY_MATRIX_MV[2];
				c[9] = UNITY_MATRIX_MV[3];
				c[10] = UNITY_MATRIX_MVP[0];
				c[11] = UNITY_MATRIX_MVP[1];
				c[12] = UNITY_MATRIX_MVP[2];
				c[13] = UNITY_MATRIX_MVP[3];
				R1.xyz = (float4(v.normal, 1)).xyz;
				R1.w = ((c[0]).xxxx).w;
				R0.z = (dot(R1, c[8]).xxxx).z;
				R0.y = (dot(R1, c[7]).xxxx).y;
				R0.x = (dot(R1, c[6]).xxxx).x;
				R0.x = (dot((R0).xyz, (c[5]).xyz).xxxx).x;
				R0.x = (min(R0, (c[0]).yyyy)).x;
				R0.x = (max(R0, c[0])).x;
				R0 = ((R0).xxxx * c[2]);
				R0 = (R0 + c[3]);
				o.col = (R0 + (c[0]).zzzx);
				R0.xyz = ((float4(v.normal, 1) * (c[4]).xxxx)).xyz;
				R0.w = (v.vertex).w;
				R0.xyz = ((R0 + v.vertex)).xyz;
				R1.x = (dot(R0, c[12]).xxxx).x;
				o.pos.w = (dot(R0, c[13]).xxxx).w;
				o.pos.z = ((R1).xxxx).z;
				o.pos.y = (dot(R0, c[11]).xxxx).y;
				o.pos.x = (dot(R0, c[10]).xxxx).x;
				o.t0.zw = ((c[0]).yyyy).zw;
				o.t0.xy = ((v.texcoord * c[1] + (c[1]).zwzw)).xy;
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
		}
		float4 frag (v2f i) : SV_Target {
				float4 primary = i.col; float4 col = 0;
				float4 c[1];

				float4 previous = primary;
				float4 tex0 = tex2D(_MainTex, i.t0.xy);
				float4 const0 = float4(1,1,1,1);
				float4 r0 = saturate((tex0* primary) * 2);
				r0.a = saturate(tex0).a;
				previous = r0;
				col = previous;
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
		}
		ENDCG
}
	}
}
}
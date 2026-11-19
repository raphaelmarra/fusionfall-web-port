// Traduzido de Skin_FusionEffect_blendSrcalphaInvsrcalpha.shader por tools/shaders/traduz.py
// Avisos: passe lê luzes: LightMode Vertex; rotação de _MainTex declarada sem efeito (o programa do 2.5 só lia _MainTex_ST)
Shader "Skin_FusionEffect_blendSrcalphaInvsrcalpha" {
	Properties {
		_Color ("Main Color", Color) = (1,1,1,1)
		_SpecColor ("Spec Color", Color) = (1,1,1,1)
		_AmbColor ("Ambient Color", Color) = (1,1,1,1)
		_Emission ("Emmisive Color", Color) = (0,0,0,0)
		_Shininess ("Shininess", Range (0.01, 1)) = 0.7
		_MainTex ("Tex0", 2D) = "black" {}
	_MainTex_Rot ("Rotacao de _MainTex (graus, 2.5)", Float) = 0
	_MainTex_Pivot ("Pivo de _MainTex (2.5)", Vector) = (0.5,0.5,0,0)
		_BumpMap ("Tex1", 2D) = "black" {}
		_ShaderMap ("Tex2", 2D) = "black" {}	
		_SpecMap ("SpecRamp (RGB)", 2D) = "black" {}		
		_Speed ("Speed", Range (-10.0,10.0)) = 7.0
	}
Category
{
	Tags {"Queue"="Transparent-100"}
	Blend SrcAlpha OneMinusSrcAlpha
	ColorMask RGB

	SubShader {
		Pass {Tags { "LightMode" = "Vertex" }

			Name "BASE"

		CGPROGRAM
		#pragma vertex vert
		#pragma fragment frag
		#pragma multi_compile_fog
		#include "UnityCG.cginc"
			sampler2D _BumpMap;
			float4 _Color;
			float4 _Emission;
			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D _ShaderMap;
			float _Speed;
		struct entrada { float4 vertex : POSITION; float3 normal : NORMAL; float4 texcoord : TEXCOORD0; float4 texcoord1 : TEXCOORD1; float4 color : COLOR; float4 tangent : TANGENT; };
		struct v2f {
				float4 pos : SV_POSITION;
				float4 t0 : TEXCOORD0;
				float4 t1 : TEXCOORD1;
				float4 t2 : TEXCOORD2;
				float4 col : COLOR0;
				UNITY_FOG_COORDS(3)
		};
		v2f vert (entrada v) {
				v2f o; o.pos = 0; o.t0 = 0; o.t1 = 0; o.t2 = 0; o.col = float4(1,1,1,1); float4 R0 = 0; float4 R1 = 0; float4 R2 = 0;
				float4 c[15];
				c[0] = float4(1, 0, 0, 1);
				c[1] = _Time;
				c[2] = _MainTex_ST;
				c[3] = float4(_Speed, 0, 0, 0);
				c[4] = _Color;
				c[5] = _Emission;
				c[6] = unity_LightPosition[0];
				c[7] = UNITY_MATRIX_MV[0];
				c[8] = UNITY_MATRIX_MV[1];
				c[9] = UNITY_MATRIX_MV[2];
				c[10] = UNITY_MATRIX_MV[3];
				c[11] = UNITY_MATRIX_MVP[0];
				c[12] = UNITY_MATRIX_MVP[1];
				c[13] = UNITY_MATRIX_MVP[2];
				c[14] = UNITY_MATRIX_MVP[3];
				R2.xy = ((v.texcoord * c[2] + (c[2]).zwzw)).xy;
				R0.z = (dot((float4(v.normal, 1)).xyz, (c[9]).xyz).xxxx).z;
				R0.y = (dot((float4(v.normal, 1)).xyz, (c[8]).xyz).xxxx).y;
				R0.x = (dot((float4(v.normal, 1)).xyz, (c[7]).xyz).xxxx).x;
				R0.x = (dot((R0).xyz, (c[6]).xyz).xxxx).x;
				R1.x = (max(R0, (c[0]).yyyy)).x;
				R0.xyz = (c[5]).xyz;
				R0.w = (c[4]).w;
				o.col = ((R1).xxxx * c[4] + R0);
				R1.x = (c[3]).x;
				R2.z = (((R1).xxxx * (c[1]).xxxx)).z;
				R0.xyz = (float4(v.normal, 1)).xyz;
				R0.w = ((c[0]).xxxx).w;
				R2.w = (dot(R0, c[11]).xxxx).w;
				o.t2.y = (dot(R0, c[12]).xxxx).y;
				R0.x = (dot(v.vertex, c[13]).xxxx).x;
				R1.x = (R2).x;
				R1.zw = ((c[0]).xxxx).zw;
				R1.y = ((R2 + (-(R2).zzzz))).y;
				o.t1 = R1;
				o.t2.x = (((R2).zzzz + (R2).wwww)).x;
				o.t0.xzw = (R1).xzw;
				o.t0.y = ((R2 + (R2).zzzz)).y;
				o.t2.zw = ((c[0]).xxxx).zw;
				o.pos.w = (dot(v.vertex, c[14]).xxxx).w;
				o.pos.z = ((R0).xxxx).z;
				o.pos.y = (dot(v.vertex, c[12]).xxxx).y;
				o.pos.x = (dot(v.vertex, c[11]).xxxx).x;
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
				previous = r0;
				float4 tex1 = tex2D(_BumpMap, i.t1.xy);
				float4 const1 = float4(1,1,1,1);
				float4 r1 = saturate(tex1+ previous);
				r1.a = saturate(previous).a;
				previous = r1;
				float4 tex2 = tex2D(_ShaderMap, i.t2.xy);
				float4 const2 = float4(1,1,1,1);
				float4 r2 = saturate(tex2+ previous);
				r2.a = saturate(previous).a;
				previous = r2;
				col = previous;
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
		}
		ENDCG
}
	} 
	FallBack "Diffuse", 1
}
}
// Traduzido de SkinnedToonShading_blendSrcalphaInvsrcalphaTest_cullOff.shader por tools/shaders/traduz.py
// Avisos: passe lê luzes: LightMode Vertex; program.local[0] sem Local no cabeçalho
Shader "SkinnedToonShading_blendSrcalphaInvsrcalphaTest_cullOff" {
	Properties {
		_Color ("Main Color", Color) = (1,1,1,1)
		_AmbColor ("Ambient Color", Color) = (1,1,1,1)
		_Emission ("Emmisive Color", Color) = (0,0,0,0)
		_OutlineColor ("Outline Color", Color) = (0,0,0,1)
		_Outline ("Outline width", Range (.002, 0.03)) = .005
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_ShaderMap ("ToonRamp (RGB)", 2D) = "white" {}
		_SpecMap ("SpecRamp (RGB)", 2D) = "black" {}
		_Cutoff ("Cutoff", Range (0, 1)) = 0.0
	}
		
Category {
	Tags {"Queue"="Transparent-100"}
	Blend SrcAlpha OneMinusSrcAlpha 
	ColorMask RGBA
	Alphatest Greater [_Cutoff]
	Cull Off
	
	SubShader {
		LOD 300
		Pass {Tags { "LightMode" = "Vertex" }

			Name "BASE"

		CGPROGRAM
		#pragma vertex vert
		#pragma fragment frag
		#pragma multi_compile_fog
		#include "UnityCG.cginc"
			float4 _Color;
			float _FatFactor;
			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D _ShaderMap;
		struct entrada { float4 vertex : POSITION; float3 normal : NORMAL; float4 texcoord : TEXCOORD0; float4 texcoord1 : TEXCOORD1; float4 color : COLOR; float4 tangent : TANGENT; };
		struct v2f {
				float4 pos : SV_POSITION;
				float4 t0 : TEXCOORD0;
				float4 t1 : TEXCOORD1;
				float4 col : COLOR0;
				UNITY_FOG_COORDS(2)
		};
		v2f vert (entrada v) {
				v2f o; o.pos = 0; o.t0 = 0; o.t1 = 0; o.col = float4(1,1,1,1); float4 R0 = 0; float4 R1 = 0; float4 R2 = 0;
				float4 c[16];
				c[0] = float4(1, 0, 0.99000001, 0.0099999998);
				c[1] = _MainTex_ST;
				c[2] = float4(_FatFactor, 0, 0, 0);
				c[3] = unity_LightPosition[0];
				c[4] = UNITY_MATRIX_MV[0];
				c[5] = UNITY_MATRIX_MV[1];
				c[6] = UNITY_MATRIX_MV[2];
				c[7] = UNITY_MATRIX_MV[3];
				c[8] = UNITY_MATRIX_MVP[0];
				c[9] = UNITY_MATRIX_MVP[1];
				c[10] = UNITY_MATRIX_MVP[2];
				c[11] = UNITY_MATRIX_MVP[3];
				c[12] = UNITY_MATRIX_IT_MV[0];
				c[13] = UNITY_MATRIX_IT_MV[1];
				c[14] = UNITY_MATRIX_IT_MV[2];
				c[15] = UNITY_MATRIX_IT_MV[3];
				R0.xyz = ((float4(v.normal, 1) * (c[2]).xxxx)).xyz;
				R2.xyz = ((R0 + v.vertex)).xyz;
				R2.w = (v.vertex).w;
				R1.w = (c[15]).w;
				R1.z = ((c[14]).wwww).z;
				R1.y = ((c[13]).wwww).y;
				R1.x = ((c[12]).wwww).x;
				R0.w = (dot(R2, c[7]).xxxx).w;
				R0.z = (dot(R2, c[6]).xxxx).z;
				R0.y = (dot(R2, c[5]).xxxx).y;
				R0.x = (dot(R2, c[4]).xxxx).x;
				R0 = (R1 + (-R0));
				R1.w = (dot(R0, R0).xxxx).w;
				R1.w = (rsqrt(abs(((R1).wwww).x)).xxxx).w;
				R1.z = (dot((float4(v.normal, 1)).xyz, (c[6]).xyz).xxxx).z;
				R1.x = (dot((float4(v.normal, 1)).xyz, (c[4]).xyz).xxxx).x;
				R1.y = (dot((float4(v.normal, 1)).xyz, (c[5]).xyz).xxxx).y;
				R0.w = (dot((R1).xyz, (R1).xyz).xxxx).w;
				R0.w = (rsqrt(abs(((R0).wwww).x)).xxxx).w;
				R1.xyz = (((R0).wwww * R1)).xyz;
				R0.xyz = (((R1).wwww * R0)).xyz;
				R0.w = (dot((R1).xyz, (R0).xyz).xxxx).w;
				R1.x = (dot((R1).xyz, (c[3]).xyz).xxxx).x;
				R0.w = (((-R0) + (c[0]).xxxx)).w;
				R0.x = (dot((R0).xyz, ((-c[3])).xyz).xxxx).x;
				R0.x = (((R0).wwww * R0 + R1)).x;
				R0.x = (min(R0, c[0])).x;
				R0.x = (max(R0, (c[0]).yyyy)).x;
				R0.x = ((R1 + R0)).x;
				R0.x = (max(R0, (c[0]).wwww)).x;
				o.t1.x = (min(R0, (c[0]).zzzz)).x;
				R0.x = (dot(R2, c[10]).xxxx).x;
				o.pos.w = (dot(R2, c[11]).xxxx).w;
				o.pos.z = ((R0).xxxx).z;
				o.pos.y = (dot(R2, c[9]).xxxx).y;
				o.pos.x = (dot(R2, c[8]).xxxx).x;
				o.t1.yzw = ((c[0]).xxxx).yzw;
				o.t0.zw = ((c[0]).xxxx).zw;
				o.t0.xy = ((v.texcoord * c[1] + (c[1]).zwzw)).xy;
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
		}
		float4 frag (v2f i) : SV_Target {
				float4 primary = i.col; float4 col = 0;
				float4 c[1];

				float4 previous = primary;
				float4 tex0 = tex2D(_MainTex, i.t0.xy);
				float4 const0 = _Color;
				float4 r0 = saturate((tex0* const0) * 2);
				r0.a = saturate(tex0).a;
				previous = r0;
				float4 tex1 = tex2D(_ShaderMap, i.t1.xy);
				float4 const1 = float4(1,1,1,1);
				float4 r1 = saturate(tex1* previous);
				r1.a = saturate(previous).a;
				previous = r1;
				col = previous;
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
		}
		ENDCG
}
		

		Pass {
			Name "OUTLINE"
			Tags { "LightMode" = "Always" }


			
			Cull Front
			ZWrite On
			ColorMask RGBA
			Blend SrcAlpha OneMinusSrcAlpha

		CGPROGRAM
		#pragma vertex vert
		#pragma fragment frag
		#pragma multi_compile_fog
		#include "UnityCG.cginc"
			float _FatFactor;
			sampler2D _MainTex;
			float _Outline;
			float4 _OutlineColor;
		struct entrada { float4 vertex : POSITION; float3 normal : NORMAL; float4 texcoord : TEXCOORD0; float4 texcoord1 : TEXCOORD1; float4 color : COLOR; float4 tangent : TANGENT; };
		struct v2f {
				float4 pos : SV_POSITION;
				float4 t0 : TEXCOORD0;
				float4 col : COLOR0;
				UNITY_FOG_COORDS(1)
		};
		v2f vert (entrada v) {
				v2f o; o.pos = 0; o.t0 = 0; o.col = float4(1,1,1,1); float4 R0 = 0; float4 R1 = 0;
				float4 c[8];
				c[0] = float4(0,0,0,0);
				c[1] = float4(_Outline, 0, 0, 0);
				c[2] = _OutlineColor;
				c[3] = float4(_FatFactor, 0, 0, 0);
				c[4] = UNITY_MATRIX_MVP[0];
				c[5] = UNITY_MATRIX_MVP[1];
				c[6] = UNITY_MATRIX_MVP[2];
				c[7] = UNITY_MATRIX_MVP[3];
				R0.x = (c[3]).x;
				R0.x = ((R0 + c[1])).x;
				R0.xyz = ((float4(v.normal, 1) * (R0).xxxx)).xyz;
				R0.w = (v.vertex).w;
				R0.xyz = ((R0 + v.vertex)).xyz;
				R1.x = (dot(R0, c[6]).xxxx).x;
				o.pos.w = (dot(R0, c[7]).xxxx).w;
				o.pos.z = ((R1).xxxx).z;
				o.pos.y = (dot(R0, c[5]).xxxx).y;
				o.pos.x = (dot(R0, c[4]).xxxx).x;
				o.col = c[2];
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
		}
		float4 frag (v2f i) : SV_Target {
				float4 primary = i.col; float4 col = 0;
				float4 c[1];

				float4 previous = primary;
				float4 tex0 = tex2D(_MainTex, i.t0.xy);
				float4 const0 = float4(1,1,1,1);
				float4 r0 = saturate(primary);
				previous = r0;
				col = previous;
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
		}
		ENDCG
}
	} 

 	FallBack "Skin_DirLight_AmbLight_blendSrcalphaInvsrcalphaTest_cullOff", 1
}}
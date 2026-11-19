// Traduzido de Hidden_TerrainEngine_Splatmap_Vertexlit-AddPass.shader por tools/shaders/traduz.py
// Avisos: atenuação de luz aproximada (unity_LightAtten); névoa com a cor do original (0,0,0,0); passe sem programa de vértice ARB: mantido como função fixa
Shader "Hidden/TerrainEngine/Splatmap/Vertexlit-AddPass" {
Properties {
	_Control ("Control (RGBA)", 2D) = "black" {}
	_LightMap ("LightMap (RGB)", 2D) = "white" {}
	_Splat3 ("Layer 3 (A)", 2D) = "white" {}
	_Splat2 ("Layer 2 (B)", 2D) = "white" {}
	_Splat1 ("Layer 1 (G)", 2D) = "white" {}
	_Splat0 ("Layer 0 (R)", 2D) = "white" {}
}

Category {
	Blend One One
	ZWrite Off
	ColorMask RGB
	Fog { Color (0,0,0,0) }
	
	// Fragment program, 4 splats per pass
	SubShader {		
		Tags {
			"SplatCount" = "4"
			"Queue" = "Geometry-99"
			"IgnoreProjector"="True"
		}
		Pass {
			Tags { "LightMode" = "Always" }

		CGPROGRAM
		#pragma vertex vert
		#pragma fragment frag
		#pragma multi_compile_fog
		#include "UnityCG.cginc"
			sampler2D _Control;
			sampler2D _Splat0;
			float4 _Splat0_ST;
			sampler2D _Splat1;
			float4 _Splat1_ST;
			sampler2D _Splat2;
			float4 _Splat2_ST;
			sampler2D _Splat3;
			float4 _Splat3_ST;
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
				v2f o; o.pos = 0; o.t0 = 0; o.t1 = 0; o.t2 = 0; o.col = float4(1,1,1,1); float4 R0 = 0; float4 R1 = 0; float4 R2 = 0; float4 R3 = 0;
				float4 c[30];
				c[0] = float4(1, 0, 0, 1);
				c[1] = _Splat0_ST;
				c[2] = _Splat1_ST;
				c[3] = _Splat2_ST;
				c[4] = _Splat3_ST;
				c[5] = unity_LightColor[0];
				c[6] = unity_LightPosition[0];
				c[7] = float4(1, 0, unity_LightAtten[0].w, 0);
				c[8] = unity_LightColor[1];
				c[9] = unity_LightPosition[1];
				c[10] = float4(1, 0, unity_LightAtten[1].w, 0);
				c[11] = unity_LightColor[2];
				c[12] = unity_LightPosition[2];
				c[13] = float4(1, 0, unity_LightAtten[2].w, 0);
				c[14] = unity_LightColor[3];
				c[15] = unity_LightPosition[3];
				c[16] = float4(1, 0, unity_LightAtten[3].w, 0);
				c[17] = UNITY_LIGHTMODEL_AMBIENT;
				c[18] = UNITY_MATRIX_MV[0];
				c[19] = UNITY_MATRIX_MV[1];
				c[20] = UNITY_MATRIX_MV[2];
				c[21] = UNITY_MATRIX_MV[3];
				c[22] = UNITY_MATRIX_MVP[0];
				c[23] = UNITY_MATRIX_MVP[1];
				c[24] = UNITY_MATRIX_MVP[2];
				c[25] = UNITY_MATRIX_MVP[3];
				c[26] = transpose(UNITY_MATRIX_MV)[0];
				c[27] = transpose(UNITY_MATRIX_MV)[1];
				c[28] = transpose(UNITY_MATRIX_MV)[2];
				c[29] = transpose(UNITY_MATRIX_MV)[3];
				R2.xyz = (((float4(v.normal, 1)).yyyy * c[27])).xyz;
				R2.xyz = (((float4(v.normal, 1)).xxxx * c[26] + R2)).xyz;
				R0.z = (dot(v.vertex, c[20]).xxxx).z;
				R0.x = (dot(v.vertex, c[18]).xxxx).x;
				R0.y = (dot(v.vertex, c[19]).xxxx).y;
				R1.xyz = (((-R0) * (c[9]).wwww + c[9])).xyz;
				R0.w = (dot((R1).xyz, (R1).xyz).xxxx).w;
				R1.w = (rsqrt(abs(((R0).wwww).x)).xxxx).w;
				R0.w = ((R0 * (c[10]).zzzz)).w;
				R0.w = ((R0 + (c[0]).xxxx)).w;
				R2.xyz = (((float4(v.normal, 1)).zzzz * c[28] + R2)).xyz;
				R1.xyz = (((R1).wwww * R1)).xyz;
				R1.w = (dot((R2).xyz, (R1).xyz).xxxx).w;
				R1.xyz = (((-R0) * (c[6]).wwww + c[6])).xyz;
				R3.xyz = (((-R0) * (c[12]).wwww + c[12])).xyz;
				R0.w = ((1.0 / ((R0).wwww).x).xxxx).w;
				R0.w = ((R1 * R0)).w;
				R2.w = (dot((R1).xyz, (R1).xyz).xxxx).w;
				R1.w = ((R2 * (c[7]).zzzz)).w;
				R2.w = (rsqrt(abs(((R2).wwww).x)).xxxx).w;
				R1.xyz = (((R2).wwww * R1)).xyz;
				R1.w = ((R1 + (c[0]).xxxx)).w;
				R1.x = (dot((R2).xyz, (R1).xyz).xxxx).x;
				R1.w = ((1.0 / ((R1).wwww).x).xxxx).w;
				R1.x = ((R1 * (R1).wwww)).x;
				R3.w = (max(R0, (c[0]).yyyy)).w;
				R0.w = (max((R1).xxxx, (c[0]).yyyy)).w;
				R1 = ((R0).wwww * c[5]);
				R0.w = (dot((R3).xyz, (R3).xyz).xxxx).w;
				R2.w = (rsqrt(abs(((R0).wwww).x)).xxxx).w;
				R3.xyz = (((R2).wwww * R3)).xyz;
				R2.w = ((R0 * (c[13]).zzzz)).w;
				R1 = (R1 + c[17]);
				R2.w = ((R2 + (c[0]).xxxx)).w;
				R0.w = (dot((R2).xyz, (R3).xyz).xxxx).w;
				R0.xyz = (((-R0) * (c[15]).wwww + c[15])).xyz;
				R2.w = ((1.0 / ((R2).wwww).x).xxxx).w;
				R3.x = (dot((R0).xyz, (R0).xyz).xxxx).x;
				R2.w = ((R0 * R2)).w;
				R0.w = (((R3).xxxx * (c[16]).zzzz)).w;
				R3.x = (rsqrt(abs(((R3).xxxx).x)).xxxx).x;
				R0.xyz = (((R3).xxxx * R0)).xyz;
				R0.x = (dot((R2).xyz, (R0).xyz).xxxx).x;
				R0.w = ((R0 + (c[0]).xxxx)).w;
				R0.w = ((1.0 / ((R0).wwww).x).xxxx).w;
				R0.x = ((R0 * (R0).wwww)).x;
				R0.x = (max(R0, (c[0]).yyyy)).x;
				R1 = ((R3).wwww * c[8] + R1);
				R0.y = (max((R2).wwww, c[0])).y;
				R1 = ((R0).yyyy * c[11] + R1);
				o.col = ((R0).xxxx * c[14] + R1);
				R0.x = (dot(v.vertex, c[24]).xxxx).x;
				o.t0.xy = (v.texcoord).xy;
				o.t1.zw = (((v.texcoord).xyxy * (c[2]).xyxy + c[2])).zw;
				o.t1.xy = ((v.texcoord * c[1] + (c[1]).zwzw)).xy;
				o.t2.zw = (((v.texcoord).xyxy * (c[4]).xyxy + c[4])).zw;
				o.t2.xy = ((v.texcoord * c[3] + (c[3]).zwzw)).xy;
				o.pos.w = (dot(v.vertex, c[25]).xxxx).w;
				o.pos.z = ((R0).xxxx).z;
				o.pos.y = (dot(v.vertex, c[23]).xxxx).y;
				o.pos.x = (dot(v.vertex, c[22]).xxxx).x;
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
		}
		float4 frag (v2f i) : SV_Target {
				float4 primary = i.col; float4 R0 = 0; float4 R1 = 0; float4 R2 = 0; float4 R3 = 0; float4 R4 = 0; float4 col = 0;
				float4 c[1];

				R0 = tex2D(_Control, (i.t0).xy);
				R1 = tex2D(_Splat0, (i.t1).xy);
				R2 = tex2D(_Splat1, ((i.t1).zwzw).xy);
				R4 = tex2D(_Splat3, ((i.t2).zwzw).xy);
				R3 = tex2D(_Splat2, (i.t2).xy);
				R2 = ((R0).yyyy * R2);
				R1 = ((R0).xxxx * R1);
				R1 = (R1 + R2);
				R2 = ((R0).zzzz * R3);
				R0 = ((R0).wwww * R4);
				R1 = (R1 + R2);
				R0 = (R1 + R0);
				col = (R0 * i.col);
				UNITY_APPLY_FOG_COLOR(i.fogCoord, col, fixed4(0,0,0,0));   // Fog { Color (0,0,0,0) } do 2.5
				return col;
		}
		ENDCG
}
 	}
 	
 	// ATI texture shader, 4 splats per pass
	SubShader {
		Tags {
			"SplatCount" = "4"
			"Queue" = "Geometry-99"
			"IgnoreProjector"="True"
		}
		Pass {
			Tags { "LightMode" = "Always" }
			Material {
				Diffuse (1, 1, 1, 1)
				Ambient (1, 1, 1, 1)
			}
			Lighting On
			
			
			SetTexture [_Splat0]
			SetTexture [_Splat1]
			SetTexture [_Splat2]
			SetTexture [_Splat3]
			SetTexture [_Control]
		}
 	}
}

Fallback Off

}
// Upgrade NOTE: replaced '_PPLAmbient' with 'UNITY_LIGHTMODEL_AMBIENT'

// Traduzido de Hidden_TerrainEngine_Splatmap_Realtime-FirstPass.shader por tools/shaders/traduz.py
// Avisos: 17 variantes de vértice e 17 de fragmento: usada a primeira; LightMode "Pixel" → "Vertex" (modo removido no Unity 3); LightMode "PixelOrNone" → "Vertex" (modo removido no Unity 3); atenuação de luz aproximada (unity_LightAtten); program.local[0] sem Local no cabeçalho; program.local[1] sem Local no cabeçalho; program.local[2] sem Local no cabeçalho; program.local[3] sem Local no cabeçalho; program.local[4] sem Local no cabeçalho
Shader "Hidden/TerrainEngine/Splatmap/Realtime-FirstPass" {
Properties {
	_Control ("Control (RGBA)", 2D) = "red" {}
	_LightMap ("LightMap (RGB)", 2D) = "white" {}
	_Splat3 ("Layer 3 (A)", 2D) = "white" {}
	_Splat2 ("Layer 2 (B)", 2D) = "white" {}
	_Splat1 ("Layer 1 (G)", 2D) = "white" {}
	_Splat0 ("Layer 0 (R)", 2D) = "white" {}
	_BaseMap ("BaseMap (RGB)", 2D) = "white" {}
}
	
SubShader {		
	Tags {
		"SplatCount" = "4"
		"Queue" = "Geometry-100"
	}
	
	/* Upgrade NOTE: commented out, possibly part of old style per-pixel lighting: Blend AppSrcAdd AppDstAdd */
	Fog { Color [_AddFog] }
	
	// Ambient pass
	Pass {
		Tags { "LightMode" = "Vertex" }

		CGPROGRAM
		#pragma vertex vert
		#pragma fragment frag
		#pragma multi_compile_fog
		#include "UnityCG.cginc"
			sampler2D _Control;
			sampler2D _LightMap;
			float4 UNITY_LIGHTMODEL_AMBIENT;
			float4 _RealtimeFade;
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
				float4 t3 : TEXCOORD3;
				float4 col : COLOR0;
				UNITY_FOG_COORDS(4)
		};
		v2f vert (entrada v) {
				v2f o; o.pos = 0; o.t0 = 0; o.t1 = 0; o.t2 = 0; o.t3 = 0; o.col = float4(1,1,1,1); float4 R0 = 0;
				float4 c[10];
				c[0] = float4(0,0,0,0);
				c[1] = _Splat0_ST;
				c[2] = _Splat1_ST;
				c[3] = _Splat2_ST;
				c[4] = _Splat3_ST;
				c[5] = _RealtimeFade;
				c[6] = UNITY_MATRIX_MVP[0];
				c[7] = UNITY_MATRIX_MVP[1];
				c[8] = UNITY_MATRIX_MVP[2];
				c[9] = UNITY_MATRIX_MVP[3];
				R0.x = (dot(v.vertex, c[8]).xxxx).x;
				o.t0.xy = (v.texcoord).xy;
				o.t1.zw = (((v.texcoord).xyxy * (c[2]).xyxy + c[2])).zw;
				o.t1.xy = ((v.texcoord * c[1] + (c[1]).zwzw)).xy;
				o.t2.zw = (((v.texcoord).xyxy * (c[4]).xyxy + c[4])).zw;
				o.t2.xy = ((v.texcoord * c[3] + (c[3]).zwzw)).xy;
				o.pos.w = (dot(v.vertex, c[9]).xxxx).w;
				o.pos.z = ((R0).xxxx).z;
				o.pos.y = (dot(v.vertex, c[7]).xxxx).y;
				o.pos.x = (dot(v.vertex, c[6]).xxxx).x;
				o.t3.x = ((R0 * (c[5]).zzzz + (c[5]).wwww)).x;
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
		}
		float4 frag (v2f i) : SV_Target {
				float4 primary = i.col; float4 R0 = 0; float4 R1 = 0; float4 R2 = 0; float4 R3 = 0; float4 R4 = 0; float4 R5 = 0; float4 col = 0;
				float4 c[2];
				c[0] = UNITY_LIGHTMODEL_AMBIENT;
				c[1] = float4(2, 0, 0, 1);
				R0 = tex2D(_Control, (i.t0).xy);
				R1 = tex2D(_Splat0, (i.t1).xy);
				R2 = tex2D(_Splat1, ((i.t1).zwzw).xy);
				R3 = tex2D(_Splat2, (i.t2).xy);
				R5 = tex2D(_LightMap, (i.t0).xy);
				R4 = tex2D(_Splat3, ((i.t2).zwzw).xy);
				R3 = ((R0).zzzz * R3);
				R2 = ((R0).yyyy * R2);
				R1 = ((R0).xxxx * R1);
				R1 = (R1 + R2);
				R1 = (R1 + R3);
				R0 = ((R0).wwww * R4);
				R2 = (R5 + (-c[0]));
				R3.x = (saturate(i.t3)).x;
				R2 = ((R3).xxxx * R2 + c[0]);
				R0 = (R1 + R0);
				R0 = (R0 * R2);
				col = (R0 * (c[1]).xxxy);
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
		}
		ENDCG
}
	// Vertex lights
	Pass {
		Tags { "LightMode" = "Vertex" }

		CGPROGRAM
		#pragma vertex vert
		#pragma fragment frag
		#pragma multi_compile_fog
		#include "UnityCG.cginc"
			sampler2D _Control;
			sampler2D _LightMap;
			float4 _RealtimeFade;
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
				float4 t3 : TEXCOORD3;
				float4 col : COLOR0;
				UNITY_FOG_COORDS(4)
		};
		v2f vert (entrada v) {
				v2f o; o.pos = 0; o.t0 = 0; o.t1 = 0; o.t2 = 0; o.t3 = 0; o.col = float4(1,1,1,1); float4 R0 = 0; float4 R1 = 0; float4 R2 = 0; float4 R3 = 0;
				float4 c[31];
				c[0] = float4(1, 0, 0, 1);
				c[1] = _Splat0_ST;
				c[2] = _Splat1_ST;
				c[3] = _Splat2_ST;
				c[4] = _Splat3_ST;
				c[5] = _RealtimeFade;
				c[6] = unity_LightColor[0];
				c[7] = unity_LightPosition[0];
				c[8] = float4(1, 0, unity_LightAtten[0].w, 0);
				c[9] = unity_LightColor[1];
				c[10] = unity_LightPosition[1];
				c[11] = float4(1, 0, unity_LightAtten[1].w, 0);
				c[12] = unity_LightColor[2];
				c[13] = unity_LightPosition[2];
				c[14] = float4(1, 0, unity_LightAtten[2].w, 0);
				c[15] = unity_LightColor[3];
				c[16] = unity_LightPosition[3];
				c[17] = float4(1, 0, unity_LightAtten[3].w, 0);
				c[18] = UNITY_LIGHTMODEL_AMBIENT;
				c[19] = UNITY_MATRIX_MV[0];
				c[20] = UNITY_MATRIX_MV[1];
				c[21] = UNITY_MATRIX_MV[2];
				c[22] = UNITY_MATRIX_MV[3];
				c[23] = UNITY_MATRIX_MVP[0];
				c[24] = UNITY_MATRIX_MVP[1];
				c[25] = UNITY_MATRIX_MVP[2];
				c[26] = UNITY_MATRIX_MVP[3];
				c[27] = transpose(UNITY_MATRIX_MV)[0];
				c[28] = transpose(UNITY_MATRIX_MV)[1];
				c[29] = transpose(UNITY_MATRIX_MV)[2];
				c[30] = transpose(UNITY_MATRIX_MV)[3];
				R2.xyz = (((float4(v.normal, 1)).yyyy * c[28])).xyz;
				R2.xyz = (((float4(v.normal, 1)).xxxx * c[27] + R2)).xyz;
				R0.z = (dot(v.vertex, c[21]).xxxx).z;
				R0.x = (dot(v.vertex, c[19]).xxxx).x;
				R0.y = (dot(v.vertex, c[20]).xxxx).y;
				R1.xyz = (((-R0) * (c[10]).wwww + c[10])).xyz;
				R0.w = (dot((R1).xyz, (R1).xyz).xxxx).w;
				R1.w = (rsqrt(abs(((R0).wwww).x)).xxxx).w;
				R0.w = ((R0 * (c[11]).zzzz)).w;
				R0.w = ((R0 + (c[0]).xxxx)).w;
				R2.xyz = (((float4(v.normal, 1)).zzzz * c[29] + R2)).xyz;
				R1.xyz = (((R1).wwww * R1)).xyz;
				R1.w = (dot((R2).xyz, (R1).xyz).xxxx).w;
				R1.xyz = (((-R0) * (c[7]).wwww + c[7])).xyz;
				R3.xyz = (((-R0) * (c[13]).wwww + c[13])).xyz;
				R0.w = ((1.0 / ((R0).wwww).x).xxxx).w;
				R0.w = ((R1 * R0)).w;
				R2.w = (dot((R1).xyz, (R1).xyz).xxxx).w;
				R1.w = ((R2 * (c[8]).zzzz)).w;
				R2.w = (rsqrt(abs(((R2).wwww).x)).xxxx).w;
				R1.xyz = (((R2).wwww * R1)).xyz;
				R1.w = ((R1 + (c[0]).xxxx)).w;
				R1.x = (dot((R2).xyz, (R1).xyz).xxxx).x;
				R1.w = ((1.0 / ((R1).wwww).x).xxxx).w;
				R1.x = ((R1 * (R1).wwww)).x;
				R3.w = (max(R0, (c[0]).yyyy)).w;
				R0.w = (max((R1).xxxx, (c[0]).yyyy)).w;
				R1 = ((R0).wwww * c[6]);
				R0.w = (dot((R3).xyz, (R3).xyz).xxxx).w;
				R2.w = (rsqrt(abs(((R0).wwww).x)).xxxx).w;
				R3.xyz = (((R2).wwww * R3)).xyz;
				R2.w = ((R0 * (c[14]).zzzz)).w;
				R1 = (R1 + c[18]);
				R2.w = ((R2 + (c[0]).xxxx)).w;
				R0.w = (dot((R2).xyz, (R3).xyz).xxxx).w;
				R0.xyz = (((-R0) * (c[16]).wwww + c[16])).xyz;
				R2.w = ((1.0 / ((R2).wwww).x).xxxx).w;
				R3.x = (dot((R0).xyz, (R0).xyz).xxxx).x;
				R2.w = ((R0 * R2)).w;
				R0.w = (((R3).xxxx * (c[17]).zzzz)).w;
				R3.x = (rsqrt(abs(((R3).xxxx).x)).xxxx).x;
				R0.xyz = (((R3).xxxx * R0)).xyz;
				R0.x = (dot((R2).xyz, (R0).xyz).xxxx).x;
				R0.w = ((R0 + (c[0]).xxxx)).w;
				R0.w = ((1.0 / ((R0).wwww).x).xxxx).w;
				R0.x = ((R0 * (R0).wwww)).x;
				R0.y = (max((R2).wwww, c[0])).y;
				R1 = ((R3).wwww * c[9] + R1);
				R1 = ((R0).yyyy * c[12] + R1);
				R0.x = (max(R0, (c[0]).yyyy)).x;
				o.col = ((R0).xxxx * c[15] + R1);
				R0.x = (dot(v.vertex, c[25]).xxxx).x;
				R0.y = (((R0).xxxx * (c[5]).zzzz + (c[5]).wwww)).y;
				o.t0.xy = (v.texcoord).xy;
				o.t1.zw = (((v.texcoord).xyxy * (c[2]).xyxy + c[2])).zw;
				o.t1.xy = ((v.texcoord * c[1] + (c[1]).zwzw)).xy;
				o.t2.zw = (((v.texcoord).xyxy * (c[4]).xyxy + c[4])).zw;
				o.t2.xy = ((v.texcoord * c[3] + (c[3]).zwzw)).xy;
				o.pos.w = (dot(v.vertex, c[26]).xxxx).w;
				o.pos.z = ((R0).xxxx).z;
				o.pos.y = (dot(v.vertex, c[24]).xxxx).y;
				o.pos.x = (dot(v.vertex, c[23]).xxxx).x;
				o.t3.x = (((-(R0).yyyy) + c[0])).x;
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
		}
		float4 frag (v2f i) : SV_Target {
				float4 primary = i.col; float4 R0 = 0; float4 R1 = 0; float4 R2 = 0; float4 R3 = 0; float4 R4 = 0; float4 R5 = 0; float4 R6 = 0; float4 R7 = 0; float4 col = 0;
				float4 c[1];

				R5 = tex2D(_LightMap, (i.t0).xy);
				R0 = tex2D(_Control, (i.t0).xy);
				R1 = tex2D(_Splat0, (i.t1).xy);
				R2 = tex2D(_Splat1, ((i.t1).zwzw).xy);
				R4 = tex2D(_Splat3, ((i.t2).zwzw).xy);
				R3 = tex2D(_Splat2, (i.t2).xy);
				R2 = ((R0).yyyy * R2);
				R1 = ((R0).xxxx * R1);
				R1 = (R1 + R2);
				R2 = ((R0).zzzz * R3);
				R6 = (i.col + (-R5));
				R7.x = (saturate(i.t3)).x;
				R5 = ((R7).xxxx * R6 + R5);
				R0 = ((R0).wwww * R4);
				R1 = (R1 + R2);
				R0 = (R1 + R0);
				col = (R0 * R5);
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
		}
		ENDCG
}
	// Pixel lights
	Pass {
		Tags { "LightMode" = "Vertex" }

		CGPROGRAM
		#pragma vertex vert
		#pragma fragment frag
		#pragma multi_compile_fog
		#include "UnityCG.cginc"
			sampler2D _Control;
			sampler3D _LightTexture0;
			float4 _ModelLightColor0;
			float4 _ObjectSpaceLightPos0;
			float4 _RealtimeFade;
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
				float4 t3 : TEXCOORD3;
				float4 t4 : TEXCOORD4;
				float4 t5 : TEXCOORD5;
				float4 col : COLOR0;
				UNITY_FOG_COORDS(6)
		};
		v2f vert (entrada v) {
				v2f o; o.pos = 0; o.t0 = 0; o.t1 = 0; o.t2 = 0; o.t3 = 0; o.t4 = 0; o.t5 = 0; o.col = float4(1,1,1,1); float4 R0 = 0;
				float4 c[15];
				c[0] = float4(1, 0, 0, 1);
				c[1] = float4(0,0,0,0);
				c[2] = float4(0,0,0,0);
				c[3] = float4(0,0,0,0);
				c[4] = float4(0,0,0,0);
				c[5] = _ObjectSpaceLightPos0;
				c[6] = _Splat0_ST;
				c[7] = _Splat1_ST;
				c[8] = _Splat2_ST;
				c[9] = _Splat3_ST;
				c[10] = _RealtimeFade;
				c[11] = UNITY_MATRIX_MVP[0];
				c[12] = UNITY_MATRIX_MVP[1];
				c[13] = UNITY_MATRIX_MVP[2];
				c[14] = UNITY_MATRIX_MVP[3];
				R0.xyz = (((-v.vertex) + c[5])).xyz;
				o.t2.xyz = ((R0 * (c[5]).wwww)).xyz;
				R0.x = (dot(v.vertex, c[13]).xxxx).x;
				o.pos.z = ((R0).xxxx).z;
				R0.x = ((R0 * (c[10]).zzzz + (c[10]).wwww)).x;
				o.t1.xyz = (float4(v.normal, 1)).xyz;
				o.t3.xy = (v.texcoord).xy;
				o.t4.zw = (((v.texcoord).xyxy * (c[7]).xyxy + c[7])).zw;
				o.t4.xy = ((v.texcoord * c[6] + (c[6]).zwzw)).xy;
				o.t5.zw = (((v.texcoord).xyxy * (c[9]).xyxy + c[9])).zw;
				o.t5.xy = ((v.texcoord * c[8] + (c[8]).zwzw)).xy;
				o.pos.w = (dot(v.vertex, c[14]).xxxx).w;
				o.pos.y = (dot(v.vertex, c[12]).xxxx).y;
				o.pos.x = (dot(v.vertex, c[11]).xxxx).x;
				o.t0.z = (dot(v.vertex, c[3]).xxxx).z;
				o.t0.y = (dot(v.vertex, c[2]).xxxx).y;
				o.t0.x = (dot(v.vertex, c[1]).xxxx).x;
				o.t2.w = (((-(R0).xxxx) + (c[0]).xxxx)).w;
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
		}
		float4 frag (v2f i) : SV_Target {
				float4 primary = i.col; float4 R0 = 0; float4 R1 = 0; float4 R2 = 0; float4 R3 = 0; float4 R4 = 0; float4 col = 0;
				float4 c[2];
				c[0] = _ModelLightColor0;
				c[1] = float4(0, 2, 0, 1);
				R0 = tex2D(_Control, (i.t3).xy);
				R2.xyz = (tex2D(_Splat1, ((i.t4).zwzw).xy)).xyz;
				R3.xyz = (tex2D(_Splat2, (i.t5).xy)).xyz;
				R1.xyz = (tex2D(_Splat0, (i.t4).xy)).xyz;
				R1.w = (tex3D(_LightTexture0, (i.t0).xyz)).w;
				R4.xyz = (tex2D(_Splat3, ((i.t5).zwzw).xy)).xyz;
				R2.xyz = (((R0).yyyy * R2)).xyz;
				R3.xyz = (((R0).zzzz * R3)).xyz;
				R0.xyz = (((R0).xxxx * R1)).xyz;
				R0.xyz = ((R0 + R2)).xyz;
				R1.xyz = (((R0).wwww * R4)).xyz;
				R0.xyz = ((R0 + R3)).xyz;
				R2.x = (dot((i.t2).xyz, (i.t2).xyz).xxxx).x;
				R2.x = (rsqrt(abs(((R2).xxxx).x)).xxxx).x;
				R0.w = (saturate(i.t2)).w;
				R0.xyz = ((R0 + R1)).xyz;
				R0.w = ((R1 * R0)).w;
				R2.xyz = (((R2).xxxx * i.t2)).xyz;
				R1.w = (dot((i.t1).xyz, (R2).xyz).xxxx).w;
				R0.w = ((R1 * R0)).w;
				R0.w = ((R0 * (c[1]).yyyy)).w;
				R0.xyz = ((R0 * c[0])).xyz;
				col.xyz = ((R0 * (R0).wwww)).xyz;
				col.w = ((c[1]).xxxx).w;
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
		}
		ENDCG
}
	
	UsePass "VertexLit/SHADOWCOLLECTOR"
}
 	
// Fallback to Lightmap
Fallback "Hidden/TerrainEngine/Splatmap/Lightmap-FirstPass"
}
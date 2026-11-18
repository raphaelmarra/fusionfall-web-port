// Traduzido de Hidden_TerrainEngine_Splatmap_Lightmap-BlendPass.shader por tools/shaders/traduz.py
// Avisos: passe sem programa de vértice ARB: mantido como função fixa; program.local[0] sem Local no cabeçalho
Shader "Hidden/TerrainEngine/Splatmap/Lightmap-BlendPass" {
Properties {
	_Control ("Control (RGBA)", 2D) = "black" {}
	_LightMap ("LightMap (RGB)", 2D) = "white" {}
	_Splat3 ("Layer 3 (A)", 2D) = "white" {}
	_Splat2 ("Layer 2 (B)", 2D) = "white" {}
	_Splat1 ("Layer 1 (G)", 2D) = "white" {}
	_Splat0 ("Layer 0 (R)", 2D) = "white" {}
}

Category {
	Blend SrcAlpha OneMinusSrcAlpha
	ZWrite Off
	ColorMask RGBA

	// Fragment program, 4 splats per pass
	SubShader {
		Tags {
			"SplatCount" = "4"
			"Queue" = "Geometry-98"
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
			sampler2D _LightMap;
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
				v2f o; o.pos = 0; o.t0 = 0; o.t1 = 0; o.t2 = 0; o.col = float4(1,1,1,1); float4 R0 = 0;
				float4 c[9];
				c[0] = float4(0,0,0,0);
				c[1] = _Splat0_ST;
				c[2] = _Splat1_ST;
				c[3] = _Splat2_ST;
				c[4] = _Splat3_ST;
				c[5] = UNITY_MATRIX_MVP[0];
				c[6] = UNITY_MATRIX_MVP[1];
				c[7] = UNITY_MATRIX_MVP[2];
				c[8] = UNITY_MATRIX_MVP[3];
				R0.x = (dot(v.vertex, c[7]).xxxx).x;
				o.t0.xy = (v.texcoord).xy;
				o.t1.zw = (((v.texcoord).xyxy * (c[2]).xyxy + c[2])).zw;
				o.t1.xy = ((v.texcoord * c[1] + (c[1]).zwzw)).xy;
				o.t2.zw = (((v.texcoord).xyxy * (c[4]).xyxy + c[4])).zw;
				o.t2.xy = ((v.texcoord * c[3] + (c[3]).zwzw)).xy;
				o.pos.w = (dot(v.vertex, c[8]).xxxx).w;
				o.pos.z = ((R0).xxxx).z;
				o.pos.y = (dot(v.vertex, c[6]).xxxx).y;
				o.pos.x = (dot(v.vertex, c[5]).xxxx).x;
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
		}
		float4 frag (v2f i) : SV_Target {
				float4 primary = i.col; float4 R0 = 0; float4 R1 = 0; float4 R2 = 0; float4 R3 = 0; float4 R4 = 0; float4 R5 = 0; float4 col = 0;
				float4 c[1];
				c[0] = float4(1, 0, 0, 1);
				R0 = tex2D(_Control, (i.t0).xy);
				R5.xyz = (tex2D(_LightMap, (i.t0).xy)).xyz;
				R1.xyz = (tex2D(_Splat3, ((i.t2).zwzw).xy)).xyz;
				R2.xyz = (tex2D(_Splat2, (i.t2).xy)).xyz;
				R3.xyz = (tex2D(_Splat1, ((i.t1).zwzw).xy)).xyz;
				R4.xyz = (tex2D(_Splat0, (i.t1).xy)).xyz;
				R1.w = (((-(R0).yyyy) + (c[0]).xxxx)).w;
				R4.xyz = (((R1).wwww * R4)).xyz;
				R0.x = ((R0 + (R0).yyyy)).x;
				R0.x = ((R0 + (R0).zzzz)).x;
				R1.w = (((-(R0).zzzz) + (c[0]).xxxx)).w;
				R3.xyz = (((R0).yyyy * R3 + R4)).xyz;
				R3.xyz = (((R1).wwww * R3)).xyz;
				R2.xyz = (((R0).zzzz * R2 + R3)).xyz;
				R1.w = (((-R0) + (c[0]).xxxx)).w;
				R2.xyz = (((R1).wwww * R2)).xyz;
				R1.xyz = (((R0).wwww * R1 + R2)).xyz;
				col.xyz = ((R1 * R5)).xyz;
				col.w = (((R0).xxxx + R0)).w;
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
		}
		ENDCG
}
 	}

	// Fallback version, which uses splatting instead of blending internally
	SubShader {
		Tags {
			"SplatCount" = "4"
			"Queue" = "Geometry-98"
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
			sampler2D _LightMap;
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
				v2f o; o.pos = 0; o.t0 = 0; o.t1 = 0; o.t2 = 0; o.col = float4(1,1,1,1); float4 R0 = 0;
				float4 c[9];
				c[0] = float4(0,0,0,0);
				c[1] = _Splat0_ST;
				c[2] = _Splat1_ST;
				c[3] = _Splat2_ST;
				c[4] = _Splat3_ST;
				c[5] = UNITY_MATRIX_MVP[0];
				c[6] = UNITY_MATRIX_MVP[1];
				c[7] = UNITY_MATRIX_MVP[2];
				c[8] = UNITY_MATRIX_MVP[3];
				R0.x = (dot(v.vertex, c[7]).xxxx).x;
				o.t0.xy = (v.texcoord).xy;
				o.t1.zw = (((v.texcoord).xyxy * (c[2]).xyxy + c[2])).zw;
				o.t1.xy = ((v.texcoord * c[1] + (c[1]).zwzw)).xy;
				o.t2.zw = (((v.texcoord).xyxy * (c[4]).xyxy + c[4])).zw;
				o.t2.xy = ((v.texcoord * c[3] + (c[3]).zwzw)).xy;
				o.pos.w = (dot(v.vertex, c[8]).xxxx).w;
				o.pos.z = ((R0).xxxx).z;
				o.pos.y = (dot(v.vertex, c[6]).xxxx).y;
				o.pos.x = (dot(v.vertex, c[5]).xxxx).x;
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
		}
		float4 frag (v2f i) : SV_Target {
				float4 primary = i.col; float4 R0 = 0; float4 R1 = 0; float4 R2 = 0; float4 R3 = 0; float4 R4 = 0; float4 R5 = 0; float4 col = 0;
				float4 c[1];

				R0 = tex2D(_Control, (i.t0).xy);
				R1.xyz = (tex2D(_Splat0, (i.t1).xy)).xyz;
				R3.xyz = (tex2D(_Splat2, (i.t2).xy)).xyz;
				R2.xyz = (tex2D(_Splat1, ((i.t1).zwzw).xy)).xyz;
				R5.xyz = (tex2D(_LightMap, (i.t0).xy)).xyz;
				R4.xyz = (tex2D(_Splat3, ((i.t2).zwzw).xy)).xyz;
				R1.xyz = (((R0).xxxx * R1)).xyz;
				R2.xyz = (((R0).yyyy * R2)).xyz;
				R1.xyz = ((R1 + R2)).xyz;
				R3.xyz = (((R0).zzzz * R3)).xyz;
				R0.x = ((R0 + (R0).yyyy)).x;
				R0.x = ((R0 + (R0).zzzz)).x;
				R1.xyz = ((R1 + R3)).xyz;
				R2.xyz = (((R0).wwww * R4)).xyz;
				R1.xyz = ((R1 + R2)).xyz;
				col.xyz = ((R1 * R5)).xyz;
				col.w = (((R0).xxxx + R0)).w;
				UNITY_APPLY_FOG(i.fogCoord, col);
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
			
			
			SetTexture [_Splat0]
			SetTexture [_Splat1]
			SetTexture [_Splat2]
			SetTexture [_Splat3]
			SetTexture [_Control]
			SetTexture [_LightMap]
		}
	}
}

Fallback Off

}
// Traduzido de Hidden_TerrainEngine_Details_WavingDoublePass.shader por tools/shaders/traduz.py
// Avisos: 2 variantes de vértice e 0 de fragmento: usada a primeira
Shader "Hidden/TerrainEngine/Details/WavingDoublePass" {
	Properties {
		_WavingTint ("Fade Color", Color) = (.7,.6,.5, 0)
		_MainTex ("Base (RGB) Alpha (A)", 2D) = "white" {}
		_WaveAndDistance ("Wave and distance", Vector) = (12, 3.6, 1, 1)
		_Cutoff ("Cutoff", float) = 0.5
	}
	SubShader {
		Tags {
			"Queue" = "Transparent-101"
			"IgnoreProjector"="True"
			"RenderType"="Grass"
		}

		ColorMask RGB
		Cull Off
		
		Pass {

		CGPROGRAM
		#pragma vertex vert
		#pragma fragment frag
		#pragma multi_compile_fog
		#include "UnityCG.cginc"
			float4 _CameraPosition;
			sampler2D _MainTex;
			float4 _WaveAndDistance;
			float4 _WavingTint;
			float _Cutoff;
		struct entrada { float4 vertex : POSITION; float3 normal : NORMAL; float4 texcoord : TEXCOORD0; float4 texcoord1 : TEXCOORD1; float4 color : COLOR; float4 tangent : TANGENT; };
		struct v2f {
				float4 pos : SV_POSITION;
				float4 t0 : TEXCOORD0;
				float4 col : COLOR0;
				UNITY_FOG_COORDS(1)
		};
		v2f vert (entrada v) {
				v2f o; o.pos = 0; o.t0 = 0; o.col = float4(1,1,1,1); float4 R0 = 0; float4 R1 = 0; float4 R2 = 0;
				float4 c[15];
				c[0] = float4(1.2, 2, 1.6, 4.8000002);
				c[1] = _WavingTint;
				c[2] = _WaveAndDistance;
				c[3] = _CameraPosition;
				c[4] = UNITY_MATRIX_MVP[0];
				c[5] = UNITY_MATRIX_MVP[1];
				c[6] = UNITY_MATRIX_MVP[2];
				c[7] = UNITY_MATRIX_MVP[3];
				c[8] = float4(0.012, 0.02, 0.059999999, 0.024);
				c[9] = float4(0.0060000001, 0.02, 0.050000001, 6.4088488);
				c[10] = float4(3.1415927, -0.00019840999, 0.0083333002, -0.16161616);
				c[11] = float4(0.0060000001, 0.02, -0.02, 0.1);
				c[12] = float4(0.024, 0.039999999, -0.12, 0.096000001);
				c[13] = float4(1, 0, 0.5, 1);
				c[14] = float4(0.47193992, 0.18877597, 0.094387986, 1);
				R0.x = (((v.vertex).zzzz * (c[2]).yyyy)).x;
				R1.xyz = (((R0).xxxx * c[9])).xyz;
				R0.x = ((v.vertex * (c[2]).yyyy)).x;
				R1 = ((R0).xxxx * c[8] + (R1).xyyz);
				R0 = c[0];
				R0 = (R0 * (c[2]).xxxx + R1);
				R0 = frac(R0);
				R0 = (R0 * (c[9]).wwww);
				R0 = (R0 + (-(c[10]).xxxx));
				R1 = (R0 * R0);
				R2 = (R1 * R0);
				R0 = (R2 * (c[10]).wwww + R0);
				R2 = (R2 * R1);
				R1 = (R2 * R1);
				R0 = (R2 * (c[10]).zzzz + R0);
				R0 = (R1 * (c[10]).yyyy + R0);
				R1 = (R0 * R0);
				R1 = (R1 * R1);
				R0.x = (((v.color).wwww * (c[2]).zzzz)).x;
				R0 = (R1 * (R0).xxxx);
				R2.y = (dot(R0, c[11]).xxxx).y;
				R2.x = (dot(R0, c[12]).xxxx).x;
				R0.xz = (((-(R2).xyyw) * (c[2]).zzzz + v.vertex)).xz;
				R0.yw = (v.vertex).yw;
				R2.w = (dot(R0, c[6]).xxxx).w;
				R2.xyz = ((R0 + (-c[3]))).xyz;
				o.pos.w = (dot(R0, c[7]).xxxx).w;
				o.pos.y = (dot(R0, c[5]).xxxx).y;
				o.pos.x = (dot(R0, c[4]).xxxx).x;
				R2.x = (dot((R2).xyz, (R2).xyz).xxxx).x;
				R0.y = (((-(R2).xxxx) + (c[2]).wwww)).y;
				R0.w = (min((R0).yyyy, (c[13]).xxxx)).w;
				R0.x = ((c[13]).zzzz).x;
				R0.xyz = (((-(R0).xxxx) + c[1])).xyz;
				R1.x = (dot(R1, (c[14]).xxyz).xxxx).x;
				R0.xyz = (((R1).xxxx * R0 + (c[13]).zzzz)).xyz;
				R0.xyz = ((v.color * R0)).xyz;
				o.pos.z = ((R2).wwww).z;
				o.col.w = (max(R0, (c[13]).yyyy)).w;
				o.col.xyz = ((R0 * (c[0]).yyyy)).xyz;
				o.t0 = v.texcoord;
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
		}
		float4 frag (v2f i) : SV_Target {
				float4 primary = i.col; float4 col = 0;
				float4 c[1];

				float4 previous = primary;
				float4 tex0 = tex2D(_MainTex, i.t0.xy);
				float4 const0 = float4(1,1,1,1);
				float4 r0 = saturate(tex0* primary);
				r0.a = saturate(tex0* primary).a;
				previous = r0;
				col = previous;
				clip(col.a - _Cutoff - 0.0001);
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
		}
		ENDCG
}
		Pass {
			Tags { "RequireOptions" = "SoftVegetation" }
			
			

			
			ZWrite off
			
			
			AlphaTest LEqual [_Cutoff]
			
			
			Blend SrcAlpha OneMinusSrcAlpha

		CGPROGRAM
		#pragma vertex vert
		#pragma fragment frag
		#pragma multi_compile_fog
		#include "UnityCG.cginc"
			float4 _CameraPosition;
			sampler2D _MainTex;
			float4 _WaveAndDistance;
			float4 _WavingTint;
		struct entrada { float4 vertex : POSITION; float3 normal : NORMAL; float4 texcoord : TEXCOORD0; float4 texcoord1 : TEXCOORD1; float4 color : COLOR; float4 tangent : TANGENT; };
		struct v2f {
				float4 pos : SV_POSITION;
				float4 t0 : TEXCOORD0;
				float4 col : COLOR0;
				UNITY_FOG_COORDS(1)
		};
		v2f vert (entrada v) {
				v2f o; o.pos = 0; o.t0 = 0; o.col = float4(1,1,1,1); float4 R0 = 0; float4 R1 = 0; float4 R2 = 0;
				float4 c[15];
				c[0] = float4(1.2, 2, 1.6, 4.8000002);
				c[1] = _WavingTint;
				c[2] = _WaveAndDistance;
				c[3] = _CameraPosition;
				c[4] = UNITY_MATRIX_MVP[0];
				c[5] = UNITY_MATRIX_MVP[1];
				c[6] = UNITY_MATRIX_MVP[2];
				c[7] = UNITY_MATRIX_MVP[3];
				c[8] = float4(0.012, 0.02, 0.059999999, 0.024);
				c[9] = float4(0.0060000001, 0.02, 0.050000001, 6.4088488);
				c[10] = float4(3.1415927, -0.00019840999, 0.0083333002, -0.16161616);
				c[11] = float4(0.0060000001, 0.02, -0.02, 0.1);
				c[12] = float4(0.024, 0.039999999, -0.12, 0.096000001);
				c[13] = float4(1, 0, 0.5, 1);
				c[14] = float4(0.47193992, 0.18877597, 0.094387986, 1);
				R0.x = (((v.vertex).zzzz * (c[2]).yyyy)).x;
				R1.xyz = (((R0).xxxx * c[9])).xyz;
				R0.x = ((v.vertex * (c[2]).yyyy)).x;
				R1 = ((R0).xxxx * c[8] + (R1).xyyz);
				R0 = c[0];
				R0 = (R0 * (c[2]).xxxx + R1);
				R0 = frac(R0);
				R0 = (R0 * (c[9]).wwww);
				R0 = (R0 + (-(c[10]).xxxx));
				R1 = (R0 * R0);
				R2 = (R1 * R0);
				R0 = (R2 * (c[10]).wwww + R0);
				R2 = (R2 * R1);
				R1 = (R2 * R1);
				R0 = (R2 * (c[10]).zzzz + R0);
				R0 = (R1 * (c[10]).yyyy + R0);
				R1 = (R0 * R0);
				R1 = (R1 * R1);
				R0.x = (((v.color).wwww * (c[2]).zzzz)).x;
				R0 = (R1 * (R0).xxxx);
				R2.y = (dot(R0, c[11]).xxxx).y;
				R2.x = (dot(R0, c[12]).xxxx).x;
				R0.xz = (((-(R2).xyyw) * (c[2]).zzzz + v.vertex)).xz;
				R0.yw = (v.vertex).yw;
				R2.w = (dot(R0, c[6]).xxxx).w;
				R2.xyz = ((R0 + (-c[3]))).xyz;
				o.pos.w = (dot(R0, c[7]).xxxx).w;
				o.pos.y = (dot(R0, c[5]).xxxx).y;
				o.pos.x = (dot(R0, c[4]).xxxx).x;
				R2.x = (dot((R2).xyz, (R2).xyz).xxxx).x;
				R0.y = (((-(R2).xxxx) + (c[2]).wwww)).y;
				R0.w = (min((R0).yyyy, (c[13]).xxxx)).w;
				R0.x = ((c[13]).zzzz).x;
				R0.xyz = (((-(R0).xxxx) + c[1])).xyz;
				R1.x = (dot(R1, (c[14]).xxyz).xxxx).x;
				R0.xyz = (((R1).xxxx * R0 + (c[13]).zzzz)).xyz;
				R0.xyz = ((v.color * R0)).xyz;
				o.pos.z = ((R2).wwww).z;
				o.col.w = (max(R0, (c[13]).yyyy)).w;
				o.col.xyz = ((R0 * (c[0]).yyyy)).xyz;
				o.t0 = v.texcoord;
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
		}
		float4 frag (v2f i) : SV_Target {
				float4 primary = i.col; float4 col = 0;
				float4 c[1];

				float4 previous = primary;
				float4 tex0 = tex2D(_MainTex, i.t0.xy);
				float4 const0 = float4(1,1,1,1);
				float4 r0 = saturate(tex0* primary);
				r0.a = saturate(tex0* primary).a;
				previous = r0;
				col = previous;
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
		}
		ENDCG
}
	}
	SubShader {
		Tags {
			"Queue" = "Transparent-101"
			"IgnoreProjector"="True"
			"RenderType"="Grass"
		}

		ColorMask RGB
		Cull Off
		
		Pass {
			BindChannels {
				Bind "vertex", vertex
				Bind "color", color
				Bind "texcoord", texcoord
			}
			AlphaTest Greater [_Cutoff]
			SetTexture [_MainTex] { combine texture * primary, texture }
		}
	}
	
	Fallback Off
	
}
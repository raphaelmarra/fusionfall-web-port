// Traduzido de ffWater.shader por tools/shaders/traduz.py
// Avisos: TexGen removido (o Unity 5 ignora)
Shader "ffWater" { 
Properties {
	_WaveScale ("Wave scale", Range (0.001,0.15)) = 0.063
	_ReflDistort ("Reflection distort", Range (0,1.5)) = 0.44
	_RefrDistort ("Refraction distort", Range (0,1.5)) = 0.40
	_RefrColor ("Refraction color", COLOR)  = ( .34, .85, .92, 1)
	_Fresnel ("Fresnel (A) ", 2D) = "" {}
	_BumpMap ("Bumpmap (RGB) ", 2D) = "" {}
	WaveSpeed ("Wave speed (map1 x,y; map2 x,y)", Vector) = (19,9,-16,-7)
	_ReflectiveColor ("Reflective color (RGB) fresnel (A) ", 2D) = "" {}
	_ReflectiveColorCube ("Reflective color cube (RGB) fresnel (A)", Cube) = "" {  }
	_HorizonColor ("Simple water horizon color", COLOR)  = ( .172, .463, .435, 1)
	_FoamColor ("foam color", COLOR)  = ( 1, 1, 1, 1)
	_MainTex ("Fallback texture", 2D) = "" {}
	_ReflectionTex ("Internal Reflection", 2D) = "" {}
	_RefractionTex ("Internal Refraction", 2D) = "" {}
}


// -----------------------------------------------------------
// Fragment program cards

#warning Upgrade NOTE: SubShader commented out; uses _ObjectSpaceCameraPos which was removed. You can try computing that from _WorldSpaceCameraPos.
/*Subshader {
	Tags {
		"WaterMode" = "Reflective"
		"Queue" = "Transparent+2" // foam uses -110
	}
	Pass {
		
		ColorMask RGB
		Blend SrcAlpha OneMinusSrcAlpha

		CGPROGRAM
		#pragma vertex vert
		#pragma fragment frag
		#pragma multi_compile_fog
		#include "UnityCG.cginc"
			float4 WaveSpeed;
			sampler2D _BumpMap;
			float4 _FoamColor;
			float4 _HorizonColor;
			float4 _ObjectSpaceCameraPos;
			sampler2D _ReflectiveColor;
			float _WaveScale;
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
				float4 c[9];
				c[0] = float4(0.40000001, 0.44999999, 0, 1);
				c[1] = _Time;
				c[2] = _ObjectSpaceCameraPos;
				c[3] = WaveSpeed;
				c[4] = float4(_WaveScale, 0, 0, 0);
				c[5] = UNITY_MATRIX_MVP[0];
				c[6] = UNITY_MATRIX_MVP[1];
				c[7] = UNITY_MATRIX_MVP[2];
				c[8] = UNITY_MATRIX_MVP[3];
				R0 = c[3];
				R0 = (R0 * (c[1]).xxxx + (v.vertex).xzxz);
				R0 = (R0 * (c[4]).xxxx);
				o.t0.xy = ((R0 * c[0])).xy;
				R0.x = (dot(v.vertex, c[7]).xxxx).x;
				o.t1.xy = ((R0).wzzw).xy;
				o.t2.xyz = (((-(v.vertex).xzyw) + (c[2]).xzyw)).xyz;
				o.pos.w = (dot(v.vertex, c[8]).xxxx).w;
				o.pos.z = ((R0).xxxx).z;
				o.pos.y = (dot(v.vertex, c[6]).xxxx).y;
				o.pos.x = (dot(v.vertex, c[5]).xxxx).x;
				o.t2.w = ((c[0]).zzzz).w;
				o.t3.x = ((float4(v.normal, 1)).yyyy).x;
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
		}
		float4 frag (v2f i) : SV_Target {
				float4 primary = i.col; float4 R0 = 0; float4 R1 = 0; float4 col = 0;
				float4 c[3];
				c[0] = _HorizonColor;
				c[1] = _FoamColor;
				c[2] = float4(1, 2, 0, 1);
				R0.xyz = (tex2D(_BumpMap, (i.t0).xy)).xyz;
				R1.xyz = (tex2D(_BumpMap, (i.t1).xy)).xyz;
				R1.xyz = ((R0 + R1)).xyz;
				R0.w = (dot((i.t2).xyz, (i.t2).xyz).xxxx).w;
				R0.x = (rsqrt(abs(((R0).wwww).x)).xxxx).x;
				R0.xyz = (((R0).xxxx * i.t2)).xyz;
				R1.xyz = ((R1 + (-(c[2]).xxxx))).xyz;
				R0.x = (dot((R0).xyz, (R1).xyz).xxxx).x;
				R0 = tex2D(_ReflectiveColor, ((R0).xxxx).xy);
				R1.xyz = (((-R0) + c[0])).xyz;
				R0.xyz = (((R0).wwww * R1 + R0)).xyz;
				R0.xyz = ((R0 + (-c[1]))).xyz;
				R0.w = ((R0 * c[0])).w;
				col.xyz = (((i.t3).xxxx * R0 + c[1])).xyz;
				col.w = ((R0 * (c[2]).yyyy)).w;
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
		}
		ENDCG
}
}*/

// -----------------------------------------------------------
// Radeon 9000 cards

#warning Upgrade NOTE: SubShader commented out because of manual shader assembly
/*Subshader {
	Tags {
		"WaterMode" = "Reflective"
		"Queue" = "Transparent+2" // foam uses -110
	}
	Pass {
		
		ColorMask RGB
		Blend SrcAlpha OneMinusSrcAlpha
	



Program "" {
SubProgram {
	Keywords { "WATER_SIMPLE" }
	
	
	
	Local 0, [_HorizonColor]

"!!ATIfs1.0
StartConstants;
	CONSTANT c0 = program.local[0];
EndConstants;

StartPrelimPass;
	SampleMap r0, t0.str;
	SampleMap r1, t1.str;
	PassTexCoord r2, t2.str;
	
	ADD r1, r0.bias, r1.bias;	# bump = bump1 + bump2 - 1
	DOT3 r2, r1, r2;			# fresnel: dot (bump, viewer-pos)
EndPass;

StartOutputPass;
 	SampleMap r2, r2.str;

	#MOV r0.rgb, r2;
	LERP r0.rgb, r2.a, c0, r2;	# fade in reflection
	MOV r0.a, c0.a;
EndPass;
"
 
}
}

		CGPROGRAM
		#pragma vertex vert
		#pragma fragment frag
		#pragma multi_compile_fog
		#include "UnityCG.cginc"
			float4 WaveSpeed;
			sampler2D _BumpMap;
			float4 _ObjectSpaceCameraPos;
			sampler2D _ReflectiveColor;
			float _WaveScale;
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
				float4 c[10];
				c[0] = float4(0, 0.5, 0.40000001, 0.44999999);
				c[1] = _Time;
				c[2] = _ProjectionParams;
				c[3] = _ObjectSpaceCameraPos;
				c[4] = WaveSpeed;
				c[5] = float4(_WaveScale, 0, 0, 0);
				c[6] = UNITY_MATRIX_MVP[0];
				c[7] = UNITY_MATRIX_MVP[1];
				c[8] = UNITY_MATRIX_MVP[2];
				c[9] = UNITY_MATRIX_MVP[3];
				R2.w = (dot(v.vertex, c[9]).xxxx).w;
				R3.x = (dot(v.vertex, c[8]).xxxx).x;
				R2.xyz = (((-v.vertex) + c[3])).xyz;
				R1.y = (c[0]).y;
				R0.w = (R2).w;
				R0.z = ((R3).xxxx).z;
				R0.y = (dot(v.vertex, c[7]).xxxx).y;
				R0.x = (dot(v.vertex, c[6]).xxxx).x;
				R1.xzw = ((c[0]).xyxy).xzw;
				R1.y = ((R1 * (c[2]).xxxx)).y;
				o.t3.y = (dot(R0, R1).xxxx).y;
				R1 = c[4];
				R1 = (R1 * (c[1]).xxxx + (v.vertex).xzxz);
				R1 = (R1 * (c[5]).xxxx);
				R3.y = (dot((R2).xyz, (R2).xyz).xxxx).y;
				o.t0.xy = ((R1 * (c[0]).zwzw)).xy;
				R1.x = (rsqrt(abs(((R3).yyyy).x)).xxxx).x;
				o.pos = R0;
				o.t1.xy = ((R1).wzzw).xy;
				o.t2.xyz = (((R1).xxxx * (R2).xzyw)).xyz;
				o.t3.z = (dot(R0, (c[0]).xxyy).xxxx).z;
				o.t3.x = (dot(R0, (c[0]).yxxy).xxxx).x;
				o.t3.w = (R2).w;
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
		}
		float4 frag (v2f i) : SV_Target {
				float4 primary = i.col; float4 col = 0;
				float4 c[1];

				float4 previous = primary;
				col = previous;
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
		}
		ENDCG
}
}*/

// -----------------------------------------------------------
//  Old cards

// three texture, cubemaps
Subshader {
	Tags {
		"WaterMode" = "Simple"
		"Queue" = "Transparent+2" // foam uses -110
	}
	Pass {
		//ZWrite Off
		ColorMask RGB
		Blend SrcAlpha OneMinusSrcAlpha
		Color (0.5,0.5,0.5,0.3)
		SetTexture [_MainTex] {
			Matrix [_WaveMatrix]
			combine texture * primary
		}
		SetTexture [_MainTex] {
			Matrix [_WaveMatrix2]
			combine texture * primary + previous
		}
		SetTexture [_ReflectiveColorCube] {
			combine texture * previous, primary
			Matrix [_Reflection]
		}
	}
}

// single texture, cubemaps
Subshader {
	Tags {
		"WaterMode" = "Simple"
		"Queue" = "Transparent+2" // foam uses -110
	}
	Pass {
		//ZWrite Off
		ColorMask RGB
		Blend SrcAlpha OneMinusSrcAlpha
		Color [_HorizonColor]
		SetTexture [_ReflectiveColorCube] {
			combine texture, primary
			Matrix [_Reflection]
		}
	}
}

// single texture
Subshader {
	Tags {
		"WaterMode" = "Simple"
		"Queue" = "Transparent+2" // foam uses -110
	}
	Pass {
		//ZWrite Off
		ColorMask RGB
		Blend SrcAlpha OneMinusSrcAlpha
		Color [_HorizonColor]
		SetTexture [_MainTex] {
			Matrix [_WaveMatrix]
			combine texture, primary
		}
	}
}


}
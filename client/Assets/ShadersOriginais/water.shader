// Traduzido de water.shader por tools/shaders/traduz.py
Shader "water" {
	Properties {
		_Color ("Main Color", Color) = (1,1,1,1)
		_MainTex ("Base (RGB)", 2D) = "white"
	}
		
Category {
	//Tags {Queue=Transparent}
	Blend SrcAlpha OneMinusSrcAlpha 
	ColorMask RGB
	Cull Off
	ZWrite Off
	
	SubShader {
		Pass {
			Name "BASE"

		CGPROGRAM
		#pragma vertex vert
		#pragma fragment frag
		#pragma multi_compile_fog
		#include "UnityCG.cginc"
			float4 _Color;
			sampler2D _MainTex;
		struct entrada { float4 vertex : POSITION; float3 normal : NORMAL; float4 texcoord : TEXCOORD0; float4 texcoord1 : TEXCOORD1; float4 color : COLOR; float4 tangent : TANGENT; };
		struct v2f {
				float4 pos : SV_POSITION;
				float4 t0 : TEXCOORD0;
				float4 col : COLOR0;
				UNITY_FOG_COORDS(1)
		};
		v2f vert (entrada v) {
				v2f o; o.pos = 0; o.t0 = 0; o.col = float4(1,1,1,1); float4 R0 = 0; float4 R1 = 0; float4 R2 = 0; float4 R3 = 0; float4 R4 = 0;
				float4 c[11];
				c[0] = float4(8, 24.980804, -24.980804, 0.15915494);
				c[1] = _Time;
				c[2] = UNITY_MATRIX_MVP[0];
				c[3] = UNITY_MATRIX_MVP[1];
				c[4] = UNITY_MATRIX_MVP[2];
				c[5] = UNITY_MATRIX_MVP[3];
				c[6] = float4(0, 0.5, 1, 0.25);
				c[7] = float4(-60.145809, 60.145809, 85.453789, -85.453789);
				c[8] = float4(-64.939354, 64.939354, 19.739208, -19.739208);
				c[9] = float4(-1, 1, -9, 0.75);
				c[10] = float4(0.1, 0.050000001, 0, 1);
				R0.x = (c[0]).x;
				R0.y = (((R0).xxxx * (c[1]).xxxx + (v.vertex).zzzz)).y;
				R0.y = (((v.vertex).xxxx + R0)).y;
				R0.y = ((R0 * (c[0]).wwww)).y;
				R1.w = (frac((R0).yyyy)).w;
				R0.x = ((R0 * c[1] + v.vertex)).x;
				R0.x = (((v.vertex).zzzz + R0)).x;
				R0.w = (((R0).xxxx * c[0])).w;
				R0.xyz = (((-(R1).wwww) + c[6])).xyz;
				R0.xyz = ((R0 * R0)).xyz;
				R2.xyz = ((R0 * (c[0]).yzyw)).xyz;
				R2.xyz = ((R2 + (c[7]).xyxw)).xyz;
				R3.xyz = ((R2 * R0 + (c[7]).zwzw)).xyz;
				R3.xyz = ((R3 * R0 + (c[8]).xyxw)).xyz;
				R3.xyz = ((R3 * R0 + (c[8]).zwzw)).xyz;
				R0.w = ((R0 + (-c[6]))).w;
				R0.w = (frac(R0)).w;
				R1.xyz = (((-(R0).wwww) + c[6])).xyz;
				R1.xyz = ((R1 * R1)).xyz;
				R2.xyz = ((R1 * (c[0]).yzyw)).xyz;
				R2.xyz = ((R2 + (c[7]).xyxw)).xyz;
				R2.xyz = ((R2 * R1 + (c[7]).zwzw)).xyz;
				R3.xyz = ((R3 * R0 + (c[9]).xyxw)).xyz;
				R4.x = ((float4)((R1).wwww < (c[6]).wwww)).x;
				R4.yz = ((float4)((R1).wwww >= (c[9]).xzww)).yz;
				R0.xz = (R4).xz;
				R0.y = (dot((R4).xyz, ((c[9]).xyxw).xyz).xxxx).y;
				R1.w = (dot((R3).xyz, ((-R0)).xyz).xxxx).w;
				R0.xyz = ((R2 * R1 + (c[8]).xyxw)).xyz;
				R0.xyz = ((R0 * R1 + (c[8]).zwzw)).xyz;
				R0.xyz = ((R0 * R1 + (c[9]).xyxw)).xyz;
				R2.x = (((v.vertex).zzzz * c[10])).x;
				R1.w = ((R1 * (c[10]).yyyy + (R2).xxxx)).w;
				R1.x = ((float4)((R0).wwww < (c[6]).wwww)).x;
				R1.yz = ((float4)((R0).wwww >= (c[9]).xzww)).yz;
				R1.y = (dot((R1).xyz, ((c[9]).xyxw).xyz).xxxx).y;
				R0.w = (((v.vertex).xxxx * (c[10]).xxxx)).w;
				R0.x = (dot((R0).xyz, ((-R1)).xyz).xxxx).x;
				R0.x = ((R0 * (c[10]).yyyy + (R0).wwww)).x;
				o.t0.x = ((R0 + (c[10]).yyyy)).x;
				R0.x = (dot(v.vertex, c[4]).xxxx).x;
				o.t0.y = (((R1).wwww + c[10])).y;
				o.t0.zw = ((c[6]).zzzz).zw;
				o.pos.w = (dot(v.vertex, c[5]).xxxx).w;
				o.pos.z = ((R0).xxxx).z;
				o.pos.y = (dot(v.vertex, c[3]).xxxx).y;
				o.pos.x = (dot(v.vertex, c[2]).xxxx).x;
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
		}
		float4 frag (v2f i) : SV_Target {
				float4 primary = i.col; float4 col = 0;
				float4 c[1];

				float4 previous = primary;
				float4 tex0 = tex2D(_MainTex, i.t0.xy);
				float4 const0 = _Color;
				float4 r0 = saturate(tex0* const0);
				previous = r0;
				col = previous;
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
		}
		ENDCG
}

	} 

 	FallBack "normal", 1
}
}
// Traduzido de RenderFX_Skybox.shader por tools/shaders/traduz.py
// Avisos: combine +- como soma com sinal em 6 passe(s); função fixa gerada pelo Unity 6, com rotação de _FrontTex, _BackTex, _LeftTex, _RightTex, _UpTex, _DownTex em 6 passe(s)
Shader "RenderFX/Skybox" {
Properties {
 _Tint ("Tint Color", Color) = (0.500000,0.500000,0.500000,0.500000)
 _FrontTex ("Front (+Z)", 2D) = "white" { }
	_FrontTex_Rot ("Rotacao de _FrontTex (graus, 2.5)", Float) = 0
	_FrontTex_Pivot ("Pivo de _FrontTex (2.5)", Vector) = (0.5,0.5,0,0)
 _BackTex ("Back (-Z)", 2D) = "white" { }
	_BackTex_Rot ("Rotacao de _BackTex (graus, 2.5)", Float) = 0
	_BackTex_Pivot ("Pivo de _BackTex (2.5)", Vector) = (0.5,0.5,0,0)
 _LeftTex ("Left (+X)", 2D) = "white" { }
	_LeftTex_Rot ("Rotacao de _LeftTex (graus, 2.5)", Float) = 0
	_LeftTex_Pivot ("Pivo de _LeftTex (2.5)", Vector) = (0.5,0.5,0,0)
 _RightTex ("Right (-X)", 2D) = "white" { }
	_RightTex_Rot ("Rotacao de _RightTex (graus, 2.5)", Float) = 0
	_RightTex_Pivot ("Pivo de _RightTex (2.5)", Vector) = (0.5,0.5,0,0)
 _UpTex ("Up (+Y)", 2D) = "white" { }
	_UpTex_Rot ("Rotacao de _UpTex (graus, 2.5)", Float) = 0
	_UpTex_Pivot ("Pivo de _UpTex (2.5)", Vector) = (0.5,0.5,0,0)
 _DownTex ("down (-Y)", 2D) = "white" { }
	_DownTex_Rot ("Rotacao de _DownTex (graus, 2.5)", Float) = 0
	_DownTex_Pivot ("Pivo de _DownTex (2.5)", Vector) = (0.5,0.5,0,0)
}
SubShader { 
 Tags { "QUEUE"="Background" }
 Pass {
  Tags { "QUEUE"="Background" }
  Cull Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 2.0
#include "UnityCG.cginc"
#include "RotacaoUV25.cginc"

// uniforms
half4 _Tint;
float4 _FrontTex_ST;
float _FrontTex_Rot;
float4 _FrontTex_Pivot;

// vertex shader input data
struct appdata {
  float3 pos : POSITION;
  float3 uv0 : TEXCOORD0;
  UNITY_VERTEX_INPUT_INSTANCE_ID
};

// vertex-to-fragment interpolators
struct v2f {
  fixed4 color : COLOR0;
  float2 uv0 : TEXCOORD0;
  float4 pos : SV_POSITION;
  UNITY_VERTEX_OUTPUT_STEREO
};

// vertex shader
v2f vert (appdata IN) {
  v2f o;
  UNITY_SETUP_INSTANCE_ID(IN);
  UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
  half4 color = _Tint;
  half3 viewDir = 0.0;
  o.color = saturate(color);
  // compute texture coordinates
  o.uv0 = GiraUV25(IN.uv0.xy, _FrontTex_ST, _FrontTex_Rot, _FrontTex_Pivot.xy);
  // transform position
  o.pos = UnityObjectToClipPos(IN.pos);
  return o;
}

// textures
sampler2D _FrontTex;

// fragment shader
fixed4 frag (v2f IN) : SV_Target {
  fixed4 col;
  fixed4 tex, tmp0, tmp1, tmp2;
  // SetTexture #0
  tex = tex2D (_FrontTex, IN.uv0.xy);
  col.rgb = tex + IN.color - 0.5;   // combine +- (soma com sinal do 2.5)
  col.a = tex.a * IN.color.a;
  return col;
}

// texenvs
//! TexEnv0: 01010203 01050107 [_FrontTex]
ENDCG
 }
 Pass {
  Tags { "QUEUE"="Background" }
  Cull Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 2.0
#include "UnityCG.cginc"
#include "RotacaoUV25.cginc"

// uniforms
half4 _Tint;
float4 _BackTex_ST;
float _BackTex_Rot;
float4 _BackTex_Pivot;

// vertex shader input data
struct appdata {
  float3 pos : POSITION;
  float3 uv0 : TEXCOORD0;
  UNITY_VERTEX_INPUT_INSTANCE_ID
};

// vertex-to-fragment interpolators
struct v2f {
  fixed4 color : COLOR0;
  float2 uv0 : TEXCOORD0;
  float4 pos : SV_POSITION;
  UNITY_VERTEX_OUTPUT_STEREO
};

// vertex shader
v2f vert (appdata IN) {
  v2f o;
  UNITY_SETUP_INSTANCE_ID(IN);
  UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
  half4 color = _Tint;
  half3 viewDir = 0.0;
  o.color = saturate(color);
  // compute texture coordinates
  o.uv0 = GiraUV25(IN.uv0.xy, _BackTex_ST, _BackTex_Rot, _BackTex_Pivot.xy);
  // transform position
  o.pos = UnityObjectToClipPos(IN.pos);
  return o;
}

// textures
sampler2D _BackTex;

// fragment shader
fixed4 frag (v2f IN) : SV_Target {
  fixed4 col;
  fixed4 tex, tmp0, tmp1, tmp2;
  // SetTexture #0
  tex = tex2D (_BackTex, IN.uv0.xy);
  col.rgb = tex + IN.color - 0.5;   // combine +- (soma com sinal do 2.5)
  col.a = tex.a * IN.color.a;
  return col;
}

// texenvs
//! TexEnv0: 01010203 01050107 [_BackTex]
ENDCG
 }
 Pass {
  Tags { "QUEUE"="Background" }
  Cull Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 2.0
#include "UnityCG.cginc"
#include "RotacaoUV25.cginc"

// uniforms
half4 _Tint;
float4 _LeftTex_ST;
float _LeftTex_Rot;
float4 _LeftTex_Pivot;

// vertex shader input data
struct appdata {
  float3 pos : POSITION;
  float3 uv0 : TEXCOORD0;
  UNITY_VERTEX_INPUT_INSTANCE_ID
};

// vertex-to-fragment interpolators
struct v2f {
  fixed4 color : COLOR0;
  float2 uv0 : TEXCOORD0;
  float4 pos : SV_POSITION;
  UNITY_VERTEX_OUTPUT_STEREO
};

// vertex shader
v2f vert (appdata IN) {
  v2f o;
  UNITY_SETUP_INSTANCE_ID(IN);
  UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
  half4 color = _Tint;
  half3 viewDir = 0.0;
  o.color = saturate(color);
  // compute texture coordinates
  o.uv0 = GiraUV25(IN.uv0.xy, _LeftTex_ST, _LeftTex_Rot, _LeftTex_Pivot.xy);
  // transform position
  o.pos = UnityObjectToClipPos(IN.pos);
  return o;
}

// textures
sampler2D _LeftTex;

// fragment shader
fixed4 frag (v2f IN) : SV_Target {
  fixed4 col;
  fixed4 tex, tmp0, tmp1, tmp2;
  // SetTexture #0
  tex = tex2D (_LeftTex, IN.uv0.xy);
  col.rgb = tex + IN.color - 0.5;   // combine +- (soma com sinal do 2.5)
  col.a = tex.a * IN.color.a;
  return col;
}

// texenvs
//! TexEnv0: 01010203 01050107 [_LeftTex]
ENDCG
 }
 Pass {
  Tags { "QUEUE"="Background" }
  Cull Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 2.0
#include "UnityCG.cginc"
#include "RotacaoUV25.cginc"

// uniforms
half4 _Tint;
float4 _RightTex_ST;
float _RightTex_Rot;
float4 _RightTex_Pivot;

// vertex shader input data
struct appdata {
  float3 pos : POSITION;
  float3 uv0 : TEXCOORD0;
  UNITY_VERTEX_INPUT_INSTANCE_ID
};

// vertex-to-fragment interpolators
struct v2f {
  fixed4 color : COLOR0;
  float2 uv0 : TEXCOORD0;
  float4 pos : SV_POSITION;
  UNITY_VERTEX_OUTPUT_STEREO
};

// vertex shader
v2f vert (appdata IN) {
  v2f o;
  UNITY_SETUP_INSTANCE_ID(IN);
  UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
  half4 color = _Tint;
  half3 viewDir = 0.0;
  o.color = saturate(color);
  // compute texture coordinates
  o.uv0 = GiraUV25(IN.uv0.xy, _RightTex_ST, _RightTex_Rot, _RightTex_Pivot.xy);
  // transform position
  o.pos = UnityObjectToClipPos(IN.pos);
  return o;
}

// textures
sampler2D _RightTex;

// fragment shader
fixed4 frag (v2f IN) : SV_Target {
  fixed4 col;
  fixed4 tex, tmp0, tmp1, tmp2;
  // SetTexture #0
  tex = tex2D (_RightTex, IN.uv0.xy);
  col.rgb = tex + IN.color - 0.5;   // combine +- (soma com sinal do 2.5)
  col.a = tex.a * IN.color.a;
  return col;
}

// texenvs
//! TexEnv0: 01010203 01050107 [_RightTex]
ENDCG
 }
 Pass {
  Tags { "QUEUE"="Background" }
  Cull Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 2.0
#include "UnityCG.cginc"
#include "RotacaoUV25.cginc"

// uniforms
half4 _Tint;
float4 _UpTex_ST;
float _UpTex_Rot;
float4 _UpTex_Pivot;

// vertex shader input data
struct appdata {
  float3 pos : POSITION;
  float3 uv0 : TEXCOORD0;
  UNITY_VERTEX_INPUT_INSTANCE_ID
};

// vertex-to-fragment interpolators
struct v2f {
  fixed4 color : COLOR0;
  float2 uv0 : TEXCOORD0;
  float4 pos : SV_POSITION;
  UNITY_VERTEX_OUTPUT_STEREO
};

// vertex shader
v2f vert (appdata IN) {
  v2f o;
  UNITY_SETUP_INSTANCE_ID(IN);
  UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
  half4 color = _Tint;
  half3 viewDir = 0.0;
  o.color = saturate(color);
  // compute texture coordinates
  o.uv0 = GiraUV25(IN.uv0.xy, _UpTex_ST, _UpTex_Rot, _UpTex_Pivot.xy);
  // transform position
  o.pos = UnityObjectToClipPos(IN.pos);
  return o;
}

// textures
sampler2D _UpTex;

// fragment shader
fixed4 frag (v2f IN) : SV_Target {
  fixed4 col;
  fixed4 tex, tmp0, tmp1, tmp2;
  // SetTexture #0
  tex = tex2D (_UpTex, IN.uv0.xy);
  col.rgb = tex + IN.color - 0.5;   // combine +- (soma com sinal do 2.5)
  col.a = tex.a * IN.color.a;
  return col;
}

// texenvs
//! TexEnv0: 01010203 01050107 [_UpTex]
ENDCG
 }
 Pass {
  Tags { "QUEUE"="Background" }
  Cull Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 2.0
#include "UnityCG.cginc"
#include "RotacaoUV25.cginc"

// uniforms
half4 _Tint;
float4 _DownTex_ST;
float _DownTex_Rot;
float4 _DownTex_Pivot;

// vertex shader input data
struct appdata {
  float3 pos : POSITION;
  float3 uv0 : TEXCOORD0;
  UNITY_VERTEX_INPUT_INSTANCE_ID
};

// vertex-to-fragment interpolators
struct v2f {
  fixed4 color : COLOR0;
  float2 uv0 : TEXCOORD0;
  float4 pos : SV_POSITION;
  UNITY_VERTEX_OUTPUT_STEREO
};

// vertex shader
v2f vert (appdata IN) {
  v2f o;
  UNITY_SETUP_INSTANCE_ID(IN);
  UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
  half4 color = _Tint;
  half3 viewDir = 0.0;
  o.color = saturate(color);
  // compute texture coordinates
  o.uv0 = GiraUV25(IN.uv0.xy, _DownTex_ST, _DownTex_Rot, _DownTex_Pivot.xy);
  // transform position
  o.pos = UnityObjectToClipPos(IN.pos);
  return o;
}

// textures
sampler2D _DownTex;

// fragment shader
fixed4 frag (v2f IN) : SV_Target {
  fixed4 col;
  fixed4 tex, tmp0, tmp1, tmp2;
  // SetTexture #0
  tex = tex2D (_DownTex, IN.uv0.xy);
  col.rgb = tex + IN.color - 0.5;   // combine +- (soma com sinal do 2.5)
  col.a = tex.a * IN.color.a;
  return col;
}

// texenvs
//! TexEnv0: 01010203 01050107 [_DownTex]
ENDCG
 }
}
}
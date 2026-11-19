// Rotação de textura do Unity 2.5 (UnityTexEnv.m_Rotation em graus, m_Pivot), que o Unity 5 tirou da função fixa.
// Único ponto com o sentido e a ordem. Os dois são HIPÓTESE sobre o 2.5 (tests/bench/2026-11-19-rotacao-e-fatfactor):
// se o gabarito visual do RM mostrar o contrário, troque aqui e gere os shaders de novo.
#ifndef ROTACAO_UV25_INCLUIDO
#define ROTACAO_UV25_INCLUIDO
#define ROT25_SINAL 1.0          // 1: R(θ) = [[cos, -sen], [sen, cos]] sobre o UV (glRotatef); -1: sentido contrário
#define ROT25_DEPOIS_DO_ST 1     // 1: gira depois de escala e offset; 0: gira antes
float2 GiraUV25(float2 uv, float4 st, float graus, float2 pivo)
{
	if (graus == 0.0) return uv * st.xy + st.zw;   // sem rotação: a mesma conta da função fixa do Unity 6
	float s, c; sincos(radians(graus) * ROT25_SINAL, s, c);
#if ROT25_DEPOIS_DO_ST
	float2 d = uv * st.xy + st.zw - pivo;
	return pivo + float2(c * d.x - s * d.y, s * d.x + c * d.y);
#else
	float2 d = uv - pivo;
	return (pivo + float2(c * d.x - s * d.y, s * d.x + c * d.y)) * st.xy + st.zw;
#endif
}
#endif

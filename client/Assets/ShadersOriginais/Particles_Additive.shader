// Shader interno do Unity 2.5 "Particles/Additive" ("library/unity default resources", pathID 200),
// usado pelo SwordTrailMaterial (rastro da espada). Texto reconstruído: igual ao particle_blendSrcalphaOne
// do jogo (mesma mistura, combinadores e BindChannels), com a fila Transparent no lugar de Transparent+3.
// Cor = textura × _TintColor × cor do vértice × 2; mistura SrcAlpha One. Ver tests/bench/2026-11-19-particulas.
Shader "Particles/Additive" {
Properties {
	_TintColor ("Tint Color", Color) = (0.5,0.5,0.5,0.5)
	_MainTex ("Particle Texture", 2D) = "white" {}
}

Category {
	Tags { "Queue" = "Transparent" }
	Blend SrcAlpha One
	AlphaTest Greater .01
	ColorMask RGB
	Cull Off Lighting Off ZWrite Off Fog { Color (0,0,0,0) }
	BindChannels {
		Bind "Color", color
		Bind "Vertex", vertex
		Bind "TexCoord", texcoord
	}

	// ---- Dual texture cards
	SubShader {
		Pass {
			SetTexture [_MainTex] {
				constantColor [_TintColor]
				combine constant * primary
			}
			SetTexture [_MainTex] {
				combine texture * previous DOUBLE
			}
		}
	}

	// ---- Single texture cards (does not do color tint)
	SubShader {
		Pass {
			SetTexture [_MainTex] {
				combine texture * primary
			}
		}
	}
}
}

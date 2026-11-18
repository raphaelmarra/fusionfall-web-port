// Itens B20 e B21 de docs/CONTRATO.md: as configurações de qualidade e de cena que o jogo original usava e que o
// código do jogo não define sozinho. Valores lidos do mainData original (QualitySettings classe 47, nível padrão
// do Web Player = 3 = "Good"; RenderSettings classe 104) por tools/varredura/original/maindata.py.
// Roda antes da primeira cena; o cnOption.Apply do jogo (opções do usuário) vem depois e sobrescreve o que é dele.
using UnityEngine;
using UnityEngine.Rendering;

public static class QualidadeOriginal
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Aplica()
    {
        // QualitySettings "Good" do original
        QualitySettings.pixelLightCount = 2;
        QualitySettings.shadows = ShadowQuality.HardOnly;
        QualitySettings.shadowResolution = ShadowResolution.Medium;
        QualitySettings.shadowCascades = 1;
        QualitySettings.shadowDistance = 100f;
        QualitySettings.skinWeights = SkinWeights.TwoBones;
        QualitySettings.globalTextureMipmapLimit = 0;   // textureQuality 0 = resolução total
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
        QualitySettings.antiAliasing = 0;
        QualitySettings.softVegetation = false;
        QualitySettings.vSyncCount = 0;
        QualitySettings.lodBias = 1f;
        QualitySettings.maximumLODLevel = 0;
        // RenderSettings do mainData original (a cena ativa é a Inicio; os tiles entram em modo aditivo)
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.2f, 0.2f, 0.2f, 1f);
        RenderSettings.ambientIntensity = 1f;
        RenderSettings.skybox = null;
        RenderSettings.fog = false;
        RenderSettings.fogMode = FogMode.ExponentialSquared;   // o shader original declara ARB_fog_exp2
        RenderSettings.fogColor = new Color(0.5f, 0.5f, 0.5f, 1f);
        RenderSettings.fogDensity = 0.01f;
        RenderSettings.haloStrength = 0.5f;
        RenderSettings.flareStrength = 1f;
        RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
        RenderSettings.reflectionIntensity = 0f;
    }
}

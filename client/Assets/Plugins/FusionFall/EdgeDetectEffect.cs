using UnityEngine;

[AddComponentMenu("Image Effects/Edge Detection")]
[ExecuteInEditMode]
public class EdgeDetectEffect : ImageEffectBase
{
	public float threshold = 0.2f;

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		material.SetFloat("_Treshold", threshold * threshold);
		ImageEffects.BlitWithMaterial(material, source, destination);
	}
}

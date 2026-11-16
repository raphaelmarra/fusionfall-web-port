using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Glow")]
public class GlowEffect : MonoBehaviour
{
	public float glowIntensity = 1.5f;

	public int blurIterations = 3;

	public float blurSpread = 0.7f;

	public Color glowTint;

	public Color filterColor;

	private static string compositeMatString = "Shader \"GlowCompose\" {\n\tProperties {\n\t\t_Color (\"Glow Amount\", Color) = (1,1,1,1)\n\t\t_MainTex (\"\", RECT) = \"white\" {}\n\t}\n\tSubShader {\n\t\tPass {\n\t\t\tZTest Always Cull Off ZWrite Off Fog { Mode Off }\n\t\t\tBlend One One\n\t\t\tSetTexture [_MainTex] {constantColor [_Color] combine constant * texture DOUBLE}\n\t\t}\n\t}\n\tFallback off\n}";

	private static Material m_CompositeMaterial;

	private static string filterMatString = "Shader \"FilterCompose\" {\n\tProperties {\n\t\t_Color (\"Glow Amount\", Color) = (1,1,1,1)\n\t\t_MainTex (\"\", RECT) = \"white\" {}\n\t}\n\tSubShader {\n\t\tPass {\n\t\t\tZTest Always Cull Off ZWrite Off Fog { Mode Off }\n\t\t\tSetTexture [_MainTex] {constantColor [_Color] combine constant * texture}\n\t\t}\n\t}\n\tFallback off\n}";

	private static Material m_FilterMaterial;

	private static string blurMatString = "Shader \"GlowConeTap\" {\n\tProperties {\n\t\t_Color (\"Blur Boost\", Color) = (0,0,0,0.25)\n\t\t_MainTex (\"\", RECT) = \"white\" {}\n\t}\n\tSubShader {\n\t\tPass {\n\t\t\tZTest Always Cull Off ZWrite Off Fog { Mode Off }\n\t\t\tSetTexture [_MainTex] {constantColor [_Color] combine texture * constant alpha}\n\t\t\tSetTexture [_MainTex] {constantColor [_Color] combine texture * constant + previous}\n\t\t\tSetTexture [_MainTex] {constantColor [_Color] combine texture * constant + previous}\n\t\t\tSetTexture [_MainTex] {constantColor [_Color] combine texture * constant + previous}\n\t\t}\n\t}\n\tFallback off\n}";

	private static Material m_BlurMaterial;

	public Shader downsampleShader;

	private Material m_DownsampleMaterial;

	protected static Material compositeMaterial
	{
		get
		{
			if (m_CompositeMaterial == null)
			{
				m_CompositeMaterial = Compat25.MaterialFromSource(compositeMatString);
				m_CompositeMaterial.hideFlags = HideFlags.HideInHierarchy | HideFlags.DontSaveInEditor | HideFlags.NotEditable;
				m_CompositeMaterial.shader.hideFlags = HideFlags.HideInHierarchy | HideFlags.DontSaveInEditor | HideFlags.NotEditable;
			}
			return m_CompositeMaterial;
		}
	}

	protected static Material filterMaterial
	{
		get
		{
			if (m_FilterMaterial == null)
			{
				m_FilterMaterial = Compat25.MaterialFromSource(filterMatString);
				m_FilterMaterial.hideFlags = HideFlags.HideInHierarchy | HideFlags.DontSaveInEditor | HideFlags.NotEditable;
				m_FilterMaterial.shader.hideFlags = HideFlags.HideInHierarchy | HideFlags.DontSaveInEditor | HideFlags.NotEditable;
			}
			return m_FilterMaterial;
		}
	}

	protected static Material blurMaterial
	{
		get
		{
			if (m_BlurMaterial == null)
			{
				m_BlurMaterial = Compat25.MaterialFromSource(blurMatString);
				m_BlurMaterial.hideFlags = HideFlags.HideInHierarchy | HideFlags.DontSaveInEditor | HideFlags.NotEditable;
				m_BlurMaterial.shader.hideFlags = HideFlags.HideInHierarchy | HideFlags.DontSaveInEditor | HideFlags.NotEditable;
			}
			return m_BlurMaterial;
		}
	}

	protected Material downsampleMaterial
	{
		get
		{
			if (m_DownsampleMaterial == null)
			{
				m_DownsampleMaterial = new Material(downsampleShader);
				m_DownsampleMaterial.hideFlags = HideFlags.HideInHierarchy | HideFlags.DontSaveInEditor | HideFlags.NotEditable;
			}
			return m_DownsampleMaterial;
		}
	}

	public GlowEffect()
	{
		ref Color reference = ref glowTint;
		reference = new Color(1f, 1f, 1f, 0f);
		glowTint = glowTint;
		ref Color reference2 = ref filterColor;
		reference2 = new Color(1f, 1f, 1f, 0f);
		filterColor = filterColor;
	}

	protected void OnDisable()
	{
		if ((bool)m_CompositeMaterial)
		{
			Object.DestroyImmediate(m_CompositeMaterial.shader);
			Object.DestroyImmediate(m_CompositeMaterial);
		}
		if ((bool)m_BlurMaterial)
		{
			Object.DestroyImmediate(m_BlurMaterial.shader);
			Object.DestroyImmediate(m_BlurMaterial);
		}
		if ((bool)m_DownsampleMaterial)
		{
			Object.DestroyImmediate(m_DownsampleMaterial);
		}
		if ((bool)m_FilterMaterial)
		{
			Object.DestroyImmediate(m_FilterMaterial.shader);
			Object.DestroyImmediate(m_FilterMaterial);
		}
	}

	protected void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			enabled = false;
			return;
		}
		if (downsampleShader == null)
		{
			Debug.Log("No downsample shader assigned! Disabling glow.");
			enabled = false;
			return;
		}
		if (!blurMaterial.shader.isSupported)
		{
			enabled = false;
		}
		if (!compositeMaterial.shader.isSupported)
		{
			enabled = false;
		}
		if (!downsampleMaterial.shader.isSupported)
		{
			enabled = false;
		}
		if (!filterMaterial.shader.isSupported)
		{
			enabled = false;
		}
	}

	public void SetEnable(bool bEnable)
	{
		enabled = bEnable;
		if (!blurMaterial.shader.isSupported)
		{
			enabled = false;
		}
		if (!compositeMaterial.shader.isSupported)
		{
			enabled = false;
		}
		if (!downsampleMaterial.shader.isSupported)
		{
			enabled = false;
		}
		if (!filterMaterial.shader.isSupported)
		{
			enabled = false;
		}
	}

	public void FourTapCone(RenderTexture source, RenderTexture dest, int iteration)
	{
		RenderTexture.active = dest;
		blurMaterial.SetTexture("_MainTex", source);
		float offsetX = (0.5f + (float)iteration * blurSpread) / (float)source.width;
		float offsetY = (0.5f + (float)iteration * blurSpread) / (float)source.height;
		GL.PushMatrix();
		GL.LoadOrtho();
		for (int i = 0; i < blurMaterial.passCount; i++)
		{
			blurMaterial.SetPass(i);
			Render4TapQuad(dest, offsetX, offsetY);
		}
		GL.PopMatrix();
	}

	private void DownSample4x(RenderTexture source, RenderTexture dest)
	{
		Material material = downsampleMaterial;
		Color color = new Color(glowTint.r, glowTint.g, glowTint.b, glowTint.a / 4f);
		material.color = color;
		ImageEffects.BlitWithMaterial(downsampleMaterial, source, dest);
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		glowIntensity = Mathf.Clamp(glowIntensity, 0f, 10f);
		blurIterations = Mathf.Clamp(blurIterations, 0, 30);
		blurSpread = Mathf.Clamp(blurSpread, 0.5f, 1f);
		RenderTexture temporary = RenderTexture.GetTemporary(source.width / 4, source.height / 4, 0);
		RenderTexture temporary2 = RenderTexture.GetTemporary(source.width / 4, source.height / 4, 0);
		DownSample4x(source, temporary);
		float num = Mathf.Clamp01((glowIntensity - 1f) / 4f);
		Material material = blurMaterial;
		Color color = new Color(1f, 1f, 1f, 0.25f + num);
		material.color = color;
		bool flag = true;
		for (int i = 0; i < blurIterations; i++)
		{
			if (flag)
			{
				FourTapCone(temporary, temporary2, i);
			}
			else
			{
				FourTapCone(temporary2, temporary, i);
			}
			flag = !flag;
		}
		BlitBase(source, destination);
		if (flag)
		{
			BlitGlow(temporary, destination);
		}
		else
		{
			BlitGlow(temporary2, destination);
		}
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
	}

	public void BlitBase(RenderTexture source, RenderTexture dest)
	{
		Color color = filterColor;
		color.a = Mathf.Clamp01(glowIntensity);
		filterMaterial.color = color;
		ImageEffects.BlitWithMaterial(filterMaterial, source, dest);
	}

	public void BlitGlow(RenderTexture source, RenderTexture dest)
	{
		Material material = compositeMaterial;
		Color color = new Color(1f, 1f, 1f, Mathf.Clamp01(glowIntensity));
		material.color = color;
		ImageEffects.BlitWithMaterial(compositeMaterial, source, dest);
	}

	private static void Render4TapQuad(RenderTexture dest, float offsetX, float offsetY)
	{
		GL.Begin(7);
		Vector2 vector = Vector2.zero;
		if (dest != null)
		{
			vector = dest.GetTexelOffset() * 0.75f;
		}
		Set4TexCoords(vector.x, vector.y, offsetX, offsetY);
		GL.Vertex3(0f, 0f, 0.1f);
		Set4TexCoords(1f + vector.x, vector.y, offsetX, offsetY);
		GL.Vertex3(1f, 0f, 0.1f);
		Set4TexCoords(1f + vector.x, 1f + vector.y, offsetX, offsetY);
		GL.Vertex3(1f, 1f, 0.1f);
		Set4TexCoords(vector.x, 1f + vector.y, offsetX, offsetY);
		GL.Vertex3(0f, 1f, 0.1f);
		GL.End();
	}

	private static void Set4TexCoords(float x, float y, float offsetX, float offsetY)
	{
		GL.MultiTexCoord2(0, x - offsetX, y - offsetY);
		GL.MultiTexCoord2(1, x + offsetX, y - offsetY);
		GL.MultiTexCoord2(2, x + offsetX, y + offsetY);
		GL.MultiTexCoord2(3, x - offsetX, y + offsetY);
	}
}

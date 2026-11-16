using System;
using UnityEngine;

[AddComponentMenu("")]
public class ImageEffects
{
	private static Material[] m_BlitMaterials = new Material[7];

	private static string blurMatString = "Shader \"BlurConeTap\" {\n\tSubShader {\n\t\tPass {\n\t\t\tZTest Always Cull Off ZWrite Off Fog { Mode Off }\n\t\t\tSetTexture [__RenderTex] {constantColor (0,0,0,.25) combine texture * constant alpha}\n\t\t\tSetTexture [__RenderTex] {constantColor (0,0,0,.25) combine texture * constant + previous}\n\t\t\tSetTexture [__RenderTex] {constantColor (0,0,0,.25) combine texture * constant + previous}\n\t\t\tSetTexture [__RenderTex] {constantColor (0,0,0,.25) combine texture * constant + previous}\n\t\t}\n\t}\n\tFallback off\n}";

	private static Material m_Material = null;

	protected static Material downSampleMat
	{
		get
		{
			if (m_Material == null)
			{
				m_Material = Compat25.MaterialFromSource(blurMatString);
				m_Material.hideFlags = HideFlags.HideInHierarchy | HideFlags.DontSaveInEditor | HideFlags.NotEditable;
				m_Material.shader.hideFlags = HideFlags.HideInHierarchy | HideFlags.DontSaveInEditor | HideFlags.NotEditable;
			}
			return m_Material;
		}
	}

	public static Material GetBlitMaterial(BlendMode mode)
	{
		if (m_BlitMaterials[(int)mode] != null)
		{
			return m_BlitMaterials[(int)mode];
		}
		m_BlitMaterials[0] = Compat25.MaterialFromSource("Shader \"BlitCopy\" {\n\tSubShader { Pass {\n \t\tZTest Always Cull Off ZWrite Off Fog { Mode Off }\n\t\tSetTexture [__RenderTex] { combine texture}\t}}\nFallback Off }");
		m_BlitMaterials[1] = Compat25.MaterialFromSource("Shader \"BlitMultiply\" {\n\tSubShader { Pass {\n\t\tBlend DstColor Zero\n \t\tZTest Always Cull Off ZWrite Off Fog { Mode Off }\n\t\tSetTexture [__RenderTex] { combine texture }\t}}\nFallback Off }");
		m_BlitMaterials[2] = Compat25.MaterialFromSource("Shader \"BlitMultiplyDouble\" {\n\tSubShader { Pass {\n\t\tBlend DstColor SrcColor\n \t\tZTest Always Cull Off ZWrite Off Fog { Mode Off }\n\t\tSetTexture [__RenderTex] { combine texture }\t}}\nFallback Off }");
		m_BlitMaterials[3] = Compat25.MaterialFromSource("Shader \"BlitAdd\" {\n\tSubShader { Pass {\n\t\tBlend One One\n \t\tZTest Always Cull Off ZWrite Off Fog { Mode Off }\n\t\tSetTexture [__RenderTex] { combine texture }\t}}\nFallback Off }");
		m_BlitMaterials[4] = Compat25.MaterialFromSource("Shader \"BlitAddSmooth\" {\n\tSubShader { Pass {\n\t\tBlend OneMinusDstColor One\n \t\tZTest Always Cull Off ZWrite Off Fog { Mode Off }\n\t\tSetTexture [__RenderTex] { combine texture }\t}}\nFallback Off }");
		m_BlitMaterials[5] = Compat25.MaterialFromSource("Shader \"BlitBlend\" {\n\tSubShader { Pass {\n\t\tBlend SrcAlpha OneMinusSrcAlpha\n \t\tZTest Always Cull Off ZWrite Off Fog { Mode Off }\n\t\tSetTexture [__RenderTex] { combine texture }\t}}\nFallback Off }");
		m_BlitMaterials[6] = Compat25.MaterialFromSource("Shader \"BlitAlphaTest\" {\n\tSubShader { Pass {\n \t\tZTest Always Cull Off ZWrite Off Fog { Mode Off }\n\t\talphaTest greater .5\n\t\tSetTexture [__RenderTex] { combine texture }\t}}\nFallback Off }");
		for (int i = 0; i < m_BlitMaterials.Length; i++)
		{
			m_BlitMaterials[i].hideFlags = HideFlags.HideInHierarchy | HideFlags.DontSaveInEditor | HideFlags.NotEditable;
			m_BlitMaterials[i].shader.hideFlags = HideFlags.HideInHierarchy | HideFlags.DontSaveInEditor | HideFlags.NotEditable;
		}
		return m_BlitMaterials[(int)mode];
	}

	public static void Blit(RenderTexture source, RenderTexture dest, BlendMode blendMode)
	{
		Rect srcRect = new Rect(0f, 0f, 1f, 1f);
		Rect destRect = new Rect(0f, 0f, 1f, 1f);
		Blit(source, srcRect, dest, destRect, blendMode);
	}

	public static void Blit(RenderTexture source, RenderTexture dest)
	{
		Blit(source, dest, BlendMode.Copy);
	}

	public static void Blit(RenderTexture source, Rect srcRect, RenderTexture dest, Rect destRect, BlendMode blendMode)
	{
		RenderTexture.active = dest;
		source.SetGlobalShaderProperty("__RenderTex");
		GL.PushMatrix();
		GL.LoadOrtho();
		Material blitMaterial = GetBlitMaterial(blendMode);
		for (int i = 0; i < blitMaterial.passCount; i++)
		{
			blitMaterial.SetPass(i);
			GL.Begin(7);
			GL.TexCoord2(srcRect.xMin, srcRect.yMin);
			GL.Vertex3(destRect.xMin, destRect.yMin, 0.1f);
			GL.TexCoord2(srcRect.xMax, srcRect.yMin);
			GL.Vertex3(destRect.xMax, destRect.yMin, 0.1f);
			GL.TexCoord2(srcRect.xMax, srcRect.yMax);
			GL.Vertex3(destRect.xMax, destRect.yMax, 0.1f);
			GL.TexCoord2(srcRect.xMin, srcRect.yMax);
			GL.Vertex3(destRect.xMin, destRect.yMax, 0.1f);
			GL.End();
		}
		GL.PopMatrix();
	}

	public static void BlitWithMaterial(Material material, RenderTexture source, RenderTexture destination)
	{
		RenderTexture.active = destination;
		material.SetTexture("_MainTex", source);
		GL.PushMatrix();
		GL.LoadOrtho();
		for (int i = 0; i < material.passCount; i++)
		{
			material.SetPass(i);
			DrawQuad();
		}
		GL.PopMatrix();
	}

	public static void RenderDistortion(Material material, RenderTexture source, RenderTexture destination, float angle, Vector2 center, Vector2 radius)
	{
		Matrix4x4 value = Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0f, 0f, angle), Vector3.one);
		material.SetMatrix("_RotationMatrix", value);
		Vector4 value2 = new Vector4(center.x, center.y, radius.x, radius.y);
		material.SetVector("_CenterRadius", value2);
		material.SetFloat("_Angle", angle * ((float)Math.PI / 180f));
		BlitWithMaterial(material, source, destination);
	}

	public static void DrawQuad()
	{
		GL.Begin(7);
		GL.TexCoord2(0f, 0f);
		GL.Vertex3(0f, 0f, 0.1f);
		GL.TexCoord2(1f, 0f);
		GL.Vertex3(1f, 0f, 0.1f);
		GL.TexCoord2(1f, 1f);
		GL.Vertex3(1f, 1f, 0.1f);
		GL.TexCoord2(0f, 1f);
		GL.Vertex3(0f, 1f, 0.1f);
		GL.End();
	}

	public static void DrawGrid(int xSize, int ySize)
	{
		GL.Begin(7);
		float num = 1f / (float)xSize;
		float num2 = 1f / (float)ySize;
		for (int i = 0; i < xSize; i++)
		{
			for (int j = 0; j < ySize; j++)
			{
				GL.TexCoord2((float)(j + 0) * num, (float)(i + 0) * num2);
				GL.Vertex3((float)(j + 0) * num, (float)(i + 0) * num2, 0.1f);
				GL.TexCoord2((float)(j + 1) * num, (float)(i + 0) * num2);
				GL.Vertex3((float)(j + 1) * num, (float)(i + 0) * num2, 0.1f);
				GL.TexCoord2((float)(j + 1) * num, (float)(i + 1) * num2);
				GL.Vertex3((float)(j + 1) * num, (float)(i + 1) * num2, 0.1f);
				GL.TexCoord2((float)(j + 0) * num, (float)(i + 1) * num2);
				GL.Vertex3((float)(j + 0) * num, (float)(i + 1) * num2, 0.1f);
			}
		}
		GL.End();
	}

	private static void Set4TexCoords(float x, float y, float offsetX, float offsetY)
	{
		GL.MultiTexCoord2(0, x - offsetX, y - offsetY);
		GL.MultiTexCoord2(1, x + offsetX, y - offsetY);
		GL.MultiTexCoord2(2, x + offsetX, y + offsetY);
		GL.MultiTexCoord2(3, x - offsetX, y + offsetY);
	}

	private static void DownSample4x(RenderTexture source, RenderTexture dest)
	{
		RenderTexture.active = dest;
		source.SetGlobalShaderProperty("__RenderTex");
		float offsetX = 1f / (float)source.width;
		float offsetY = 1f / (float)source.height;
		GL.PushMatrix();
		GL.LoadOrtho();
		for (int i = 0; i < downSampleMat.passCount; i++)
		{
			downSampleMat.SetPass(i);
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
		GL.PopMatrix();
	}

	public static void DownSample(RenderTexture source, RenderTexture dest)
	{
		RenderTexture renderTexture = source;
		while (renderTexture.width >= dest.width * 4)
		{
			RenderTexture temporary = RenderTexture.GetTemporary(renderTexture.width / 4, renderTexture.height / 4, 0);
			DownSample4x(renderTexture, temporary);
			RenderTexture.ReleaseTemporary(renderTexture);
			renderTexture = temporary;
		}
		while (renderTexture.width > dest.width * 2)
		{
			RenderTexture temporary2 = RenderTexture.GetTemporary(renderTexture.width / 2, renderTexture.height / 2, 0);
			Blit(renderTexture, temporary2);
			RenderTexture.ReleaseTemporary(renderTexture);
			renderTexture = temporary2;
		}
		Blit(renderTexture, dest);
		RenderTexture.ReleaseTemporary(renderTexture);
	}
}

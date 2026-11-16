using System;
using UnityEngine;

public class AmbientOcclusion : MonoBehaviour
{
	public struct WeightedRay
	{
		public float weight;

		public Vector3 direction;
	}

	private static WeightedRay[] GetRays(int numDivisions)
	{
		Vector3[] array = new Vector3[numDivisions * numDivisions * 4 + 5];
		float num = numDivisions + 1;
		int num2 = 0;
		for (int i = 0; i < numDivisions; i++)
		{
			float num3 = (float)(i + 1) / num;
			float f = Mathf.Asin(num3);
			for (int j = 0; j < numDivisions; j++)
			{
				float f2 = (float)(j + 1) / num * ((float)Math.PI / 2f);
				array[num2].x = Mathf.Cos(f) * Mathf.Cos(f2);
				array[num2].y = Mathf.Cos(f) * Mathf.Sin(f2);
				array[num2].z = num3;
				num2++;
			}
		}
		int num4 = num2;
		for (int k = 0; k < num4; k++)
		{
			array[num2].x = array[k].x;
			array[num2].y = 0f - array[k].y;
			array[num2].z = array[k].z;
			num2++;
		}
		for (int l = 0; l < num4; l++)
		{
			array[num2].x = 0f - array[l].x;
			array[num2].y = array[l].y;
			array[num2].z = array[l].z;
			num2++;
		}
		for (int m = 0; m < num4; m++)
		{
			array[num2].x = 0f - array[m].x;
			array[num2].y = 0f - array[m].y;
			array[num2].z = array[m].z;
			num2++;
		}
		array[num2].x = 1f;
		array[num2].y = 0f;
		array[num2].z = 0f;
		num2++;
		array[num2].x = -1f;
		array[num2].y = 0f;
		array[num2].z = 0f;
		num2++;
		array[num2].x = 0f;
		array[num2].y = 1f;
		array[num2].z = 0f;
		num2++;
		array[num2].x = 0f;
		array[num2].y = -1f;
		array[num2].z = 0f;
		num2++;
		array[num2].x = 0f;
		array[num2].y = 0f;
		array[num2].z = 1f;
		num2++;
		WeightedRay[] array2 = new WeightedRay[num2];
		for (int n = 0; n < num2; n++)
		{
			array2[n].direction = array[n];
			array2[n].weight = Vector3.Dot(Vector3.forward, array[n]);
		}
		return array2;
	}

	public static void CalculateAmbientOcclusion(Renderer[] renderers, Rect[] rects, Texture2D ambient, int sampleCount, float rayLength)
	{
		RasterizedPixel[] array = RasterizeWorldPosition.ComputePixels(renderers, rects, ambient.width, ambient.height);
		WeightedRay[] rays = GetRays(sampleCount);
		for (int i = 0; i < ambient.height; i++)
		{
			for (int j = 0; j < ambient.width; j++)
			{
				RasterizedPixel rasterizedPixel = array[i * ambient.width + j];
				float num = 0f;
				float num2 = 0f;
				for (int k = 0; k < rays.Length; k++)
				{
					Vector3 direction = Quaternion.FromToRotation(Vector3.forward, rasterizedPixel.normal) * rays[k].direction;
					if (!Physics.Raycast(rasterizedPixel.position, direction, rayLength))
					{
						num += rays[k].weight;
					}
					num2 += rays[k].weight;
				}
				ambient.SetPixel(j, i, Color.white * (num / num2));
			}
		}
		ambient.Apply();
	}
}

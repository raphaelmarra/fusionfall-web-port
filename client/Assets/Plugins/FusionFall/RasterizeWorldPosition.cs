using UnityEngine;

public class RasterizeWorldPosition
{
	public struct Triangle2D
	{
		private Vector2 vert0;

		private Vector2 vert1;

		private Vector2 vert2;

		public Triangle2D(Vector2 vert0, Vector2 vert1, Vector2 vert2)
		{
			this.vert0 = vert0;
			this.vert1 = vert1;
			this.vert2 = vert2;
		}

		public Vector3 PointToBaryCentric(Vector2 point)
		{
			float num = vert0.x - vert2.x;
			float num2 = vert1.x - vert2.x;
			float num3 = vert2.x - point.x;
			float num4 = vert0.y - vert2.y;
			float num5 = vert1.y - vert2.y;
			float num6 = vert2.y - point.y;
			float num7 = (num2 * num6 - num3 * num5) / (num * num5 - num2 * num4);
			float num8 = (num * num6 - num3 * num4) / (num2 * num4 - num * num5);
			float z = 1f - num7 - num8;
			return new Vector3(num7, num8, z);
		}

		public bool IsPointInside(Vector2 point)
		{
			Vector3 vector = PointToBaryCentric(point);
			return vector.x >= 0f && vector.y >= 0f && vector.z >= 0f;
		}
	}

	public static RasterizedPixel[] ComputePixels(Renderer[] renderers, Rect[] rects, int width, int height)
	{
		RasterizedPixel[] array = new RasterizedPixel[width * height];
		for (int i = 0; i < renderers.Length; i++)
		{
			Renderer renderer = renderers[i];
			Mesh sharedMesh = ((MeshFilter)renderer.GetComponent(typeof(MeshFilter))).sharedMesh;
			int[] triangles = sharedMesh.triangles;
			Vector3[] vertices = sharedMesh.vertices;
			Vector3[] normals = sharedMesh.normals;
			Vector2[] array2 = ((sharedMesh.uv2.Length <= 0) ? sharedMesh.uv : sharedMesh.uv2);
			Transform transform = renderer.transform;
			for (int j = 0; j < vertices.Length; j++)
			{
				ref Vector3 reference = ref vertices[j];
				reference = transform.TransformPoint(vertices[j]);
			}
			for (int k = 0; k < normals.Length; k++)
			{
				ref Vector3 reference2 = ref normals[k];
				reference2 = transform.TransformDirection(normals[k]);
			}
			for (int l = 0; l < triangles.Length; l += 3)
			{
				int num = triangles[l];
				int num2 = triangles[l + 1];
				int num3 = triangles[l + 2];
				Vector2 vector = array2[num];
				Vector2 vector2 = array2[num2];
				Vector2 vector3 = array2[num3];
				array2[num].x = rects[i].width * array2[num].x + rects[i].x;
				array2[num].y = rects[i].height * array2[num].y + rects[i].y;
				array2[num2].x = rects[i].width * array2[num2].x + rects[i].x;
				array2[num2].y = rects[i].height * array2[num2].y + rects[i].y;
				array2[num3].x = rects[i].width * array2[num3].x + rects[i].x;
				array2[num3].y = rects[i].height * array2[num3].y + rects[i].y;
				Vector2 vert = new Vector2(vector.x * (float)width, vector.y * (float)height);
				Vector2 vert2 = new Vector2(vector2.x * (float)width, vector2.y * (float)height);
				Vector2 vert3 = new Vector2(vector3.x * (float)width, vector3.y * (float)height);
				Triangle2D triangle2D = new Triangle2D(vert, vert2, vert3);
				Vector4 vector4 = new Vector4(Mathf.Floor(Mathf.Min(Mathf.Min(vert.x, vert2.x), vert3.x)), Mathf.Ceil(Mathf.Max(Mathf.Max(vert.x, vert2.x), vert3.x)), Mathf.Floor(Mathf.Min(Mathf.Min(vert.y, vert2.y), vert3.y)), Mathf.Ceil(Mathf.Max(Mathf.Max(vert.y, vert2.y), vert3.y)));
				for (float num4 = vector4.x; !(num4 >= vector4.y); num4++)
				{
					for (float num5 = vector4.z; !(num5 >= vector4.w); num5++)
					{
						int num6 = (int)num4;
						int num7 = (int)num5;
						Vector2 vector5 = new Vector2(num4 + 0.5f, num5 + 0.5f);
						bool flag = true;
						if (num6 < 0 || num6 >= width || num7 < 0 || num7 >= height)
						{
							continue;
						}
						if (!triangle2D.IsPointInside(vector5))
						{
							if (!flag)
							{
								continue;
							}
							Vector2 vector6 = new Vector2(-0.5f, -0.5f);
							if (!triangle2D.IsPointInside(vector5 + vector6))
							{
								Vector2 vector7 = new Vector2(-0.5f, 0.5f);
								if (!triangle2D.IsPointInside(vector5 + vector7))
								{
									Vector2 vector8 = new Vector2(0.5f, -0.5f);
									if (!triangle2D.IsPointInside(vector5 + vector8))
									{
										Vector2 vector9 = new Vector2(0.5f, 0.5f);
										if (!triangle2D.IsPointInside(vector5 + vector9))
										{
											continue;
										}
									}
								}
							}
						}
						Vector3 vector10 = triangle2D.PointToBaryCentric(vector5);
						Vector3 position = vertices[num] * vector10.x + vertices[num2] * vector10.y + vertices[num3] * vector10.z;
						Vector3 normal = normals[num] * vector10.x + normals[num2] * vector10.y + normals[num3] * vector10.z;
						RasterizedPixel rasterizedPixel = new RasterizedPixel
						{
							position = position,
							normal = normal,
							triangle = l / 3,
							renderer = renderer
						};
						array[num7 * width + num6] = rasterizedPixel;
					}
				}
			}
		}
		return array;
	}
}

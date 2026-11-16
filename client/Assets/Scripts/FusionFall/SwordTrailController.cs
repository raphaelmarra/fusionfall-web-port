using UnityEngine;

public class SwordTrailController : MonoBehaviour
{
	public class MeshInfo
	{
		public Vector3 top = Vector3.up;

		public Vector3 bottom = Vector3.zero;
	}

	public Transform topPoint;

	public Transform bottomPoint;

	public int trailLength = 30;

	private Mesh mesh;

	private Color[] colors;

	private Vector2[] uvs;

	private float[] offsets;

	private float[] uvFactors;

	public MeshInfo[] MeshData;

	public Transform target;

	private Vector3[] vertices;

	private int[] triangles;

	public float mod = 1.5f;

	public void Init(bool emitFromStart)
	{
		GameObject gameObject = SwordTrailManager.CreateSwordTrailObject();
		gameObject.transform.parent = transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		mesh = (gameObject.GetComponent(typeof(MeshFilter)) as MeshFilter).mesh;
		MeshData = new MeshInfo[trailLength];
		uvFactors = new float[trailLength];
		uvs = new Vector2[trailLength * 2];
		offsets = new float[trailLength];
		vertices = new Vector3[trailLength * 2];
		colors = new Color[trailLength * 2];
		triangles = new int[trailLength * 6];
		for (int i = 0; i < MeshData.Length; i++)
		{
			MeshData[i] = new MeshInfo();
		}
		for (int j = 0; j < MeshData.Length; j++)
		{
			offsets[j] = 1f - (float)(j + 1) / ((float)MeshData.Length * 1f);
		}
		for (int k = 0; k < MeshData.Length; k++)
		{
			SetNewEdgeLine(Vector3.up, Vector3.zero);
		}
		for (int l = 0; l < MeshData.Length; l++)
		{
			uvFactors[l] = ((float)l + 1f) / (float)MeshData.Length;
		}
		for (int m = 0; m < MeshData.Length - 1; m++)
		{
			ref Color reference = ref colors[m * 2 + 0];
			reference = new Color(0.5f, 0.5f, 0.5f, 0.5f);
			ref Color reference2 = ref colors[m * 2 + 1];
			reference2 = new Color(0f, 0f, 0f, 0f);
			ref Color reference3 = ref colors[m * 2 + 2];
			reference3 = new Color(1f, 1f, 1f, 1f);
			ref Color reference4 = ref colors[m * 2 + 3];
			reference4 = new Color(0f, 0f, 0f, 0f);
			ref Vector2 reference5 = ref uvs[m * 2 + 0];
			reference5 = new Vector2(uvFactors[m], 0f);
			ref Vector2 reference6 = ref uvs[m * 2 + 1];
			reference6 = new Vector2(uvFactors[m], 1f);
			ref Vector2 reference7 = ref uvs[m * 2 + 2];
			reference7 = new Vector2(1f, 0f);
			ref Vector2 reference8 = ref uvs[m * 2 + 3];
			reference8 = new Vector2(1f, 1f);
			triangles[m * 6 + 0] = m * 2 + 0;
			triangles[m * 6 + 1] = m * 2 + 1;
			triangles[m * 6 + 2] = m * 2 + 2;
			triangles[m * 6 + 3] = m * 2 + 2;
			triangles[m * 6 + 4] = m * 2 + 1;
			triangles[m * 6 + 5] = m * 2 + 3;
		}
		enabled = emitFromStart;
	}

	private void SetNewEdgeLine(Vector3 topPoint, Vector3 bottomPoint)
	{
		if (MeshData.Length == trailLength)
		{
			for (int i = 0; i < MeshData.Length - 1; i++)
			{
				MeshData[i].top = MeshData[i + 1].top;
				MeshData[i].bottom = MeshData[i + 1].bottom;
			}
			MeshData[MeshData.Length - 1].top = topPoint;
			MeshData[MeshData.Length - 1].bottom = bottomPoint;
		}
	}

	public void StartAnimating()
	{
		if (topPoint == null || bottomPoint == null)
		{
			Object.DestroyImmediate(gameObject);
		}
		else if (!enabled)
		{
			for (int i = 0; i < MeshData.Length; i++)
			{
				MeshData[i].top = transform.InverseTransformPoint(topPoint.position);
				MeshData[i].bottom = transform.InverseTransformPoint(bottomPoint.position);
			}
			enabled = true;
		}
	}

	public void StopAnimating()
	{
		if (enabled)
		{
			if ((bool)mesh)
			{
				mesh.Clear();
			}
			enabled = false;
		}
	}

	private void LateUpdate()
	{
		if (topPoint == null || bottomPoint == null || transform == null)
		{
			Object.Destroy(gameObject);
			return;
		}
		Vector3 vector = transform.InverseTransformPoint(topPoint.position);
		Vector3 vector2 = transform.InverseTransformPoint(bottomPoint.position);
		float num = Vector3.Dot(vector - MeshData[MeshData.Length - 1].top, MeshData[MeshData.Length - 1].top - MeshData[MeshData.Length - 2].top);
		for (float num2 = 0.2f; !(num2 >= 1f); num2 += 0.2f)
		{
			Vector3 vector3 = (MeshData[MeshData.Length - 1].top + vector) * 0.5f;
			vector3 -= (mod - num) * (MeshData[MeshData.Length - 1].top - MeshData[MeshData.Length - 1].bottom);
			Vector3 a = MeshData[MeshData.Length - 1].top - vector3;
			Vector3 b = vector - vector3;
			Vector3 vector4 = Vector3.Slerp(a, b, num2);
			vector4 += vector3;
			Vector3 vector5 = (MeshData[MeshData.Length - 1].bottom + vector2) * 0.5f;
			vector5 -= (2f - num) * (MeshData[MeshData.Length - 1].top - MeshData[MeshData.Length - 1].bottom);
			a = MeshData[MeshData.Length - 1].bottom - vector5;
			b = vector2 - vector5;
			Vector3 vector6 = Vector3.Slerp(a, b, num2);
			vector6 += vector5;
			SetNewEdgeLine(vector4, vector6);
		}
		SetNewEdgeLine(vector, vector2);
		mesh.Clear();
		for (int i = 0; i < MeshData.Length - 1; i++)
		{
			ref Vector3 reference = ref vertices[i * 2 + 0];
			reference = MeshData[i].top;
			ref Vector3 reference2 = ref vertices[i * 2 + 1];
			reference2 = MeshData[i].bottom;
			if (i == MeshData.Length - 2)
			{
				ref Vector3 reference3 = ref vertices[i * 2 + 2];
				reference3 = MeshData[i + 1].top;
				ref Vector3 reference4 = ref vertices[i * 2 + 3];
				reference4 = MeshData[i + 1].bottom;
			}
		}
		mesh.vertices = vertices;
		mesh.triangles = triangles;
		mesh.colors = colors;
		mesh.uv = uvs;
	}
}

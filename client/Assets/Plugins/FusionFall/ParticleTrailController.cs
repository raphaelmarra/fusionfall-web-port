using UnityEngine;

public class ParticleTrailController : MonoBehaviour
{
	public float fHeight = 1f;

	public int trailLength = 30;

	private Mesh mesh;

	private Color[] colors;

	private Vector2[] uvs;

	private Vector3[] vertices;

	private int[] triangles;

	private Vector3[] MeshData;

	private float[] uvFactors;

	public float fTimes = 0.25f;

	public bool bUVScroll;

	private float dTime;

	public void Init()
	{
		mesh = new Mesh();
		(GetComponent(typeof(MeshFilter)) as MeshFilter).mesh = mesh;
		MeshData = new Vector3[trailLength];
		uvFactors = new float[trailLength];
		uvs = new Vector2[trailLength * 2];
		vertices = new Vector3[trailLength * 2];
		colors = new Color[trailLength * 2];
		triangles = new int[trailLength * 6];
		for (int i = 0; i < MeshData.Length; i++)
		{
			SetNewEdgeLine(transform.position);
		}
		for (int j = 0; j < MeshData.Length; j++)
		{
			uvFactors[j] = 1f - ((float)j + 1f) / (float)MeshData.Length;
		}
		for (int k = 0; k < MeshData.Length - 1; k++)
		{
			float num = (float)k / ((float)MeshData.Length - 1f);
			ref Color reference = ref colors[k * 2 + 0];
			reference = new Color(num, num, num, num);
			ref Color reference2 = ref colors[k * 2 + 1];
			reference2 = new Color(num, num, num, num);
			ref Color reference3 = ref colors[k * 2 + 2];
			reference3 = new Color(num, num, num, num);
			ref Color reference4 = ref colors[k * 2 + 3];
			reference4 = new Color(num, num, num, num);
			ref Vector2 reference5 = ref uvs[k * 2 + 0];
			reference5 = new Vector2(uvFactors[k], 0f);
			ref Vector2 reference6 = ref uvs[k * 2 + 1];
			reference6 = new Vector2(uvFactors[k], 1f);
			ref Vector2 reference7 = ref uvs[k * 2 + 2];
			reference7 = new Vector2(0f, 0f);
			ref Vector2 reference8 = ref uvs[k * 2 + 3];
			reference8 = new Vector2(0f, 1f);
			triangles[k * 6 + 0] = k * 2 + 0;
			triangles[k * 6 + 1] = k * 2 + 1;
			triangles[k * 6 + 2] = k * 2 + 2;
			triangles[k * 6 + 3] = k * 2 + 2;
			triangles[k * 6 + 4] = k * 2 + 1;
			triangles[k * 6 + 5] = k * 2 + 3;
		}
		dTime = 0f;
	}

	private void SetNewEdgeLine(Vector3 Pt)
	{
		Vector2 vector = uvs[0];
		Vector2 vector2 = uvs[1];
		if (MeshData.Length == trailLength)
		{
			for (int i = 0; i < MeshData.Length - 1; i++)
			{
				ref Vector3 reference = ref MeshData[i];
				reference = MeshData[i + 1];
				if (bUVScroll)
				{
					ref Vector2 reference2 = ref uvs[i * 2 + 0];
					reference2 = uvs[i * 2 + 2];
					ref Vector2 reference3 = ref uvs[i * 2 + 1];
					reference3 = uvs[i * 2 + 3];
				}
			}
			MeshData[MeshData.Length - 1] = Pt;
		}
		if (bUVScroll)
		{
			uvs[(MeshData.Length - 1) * 2] = vector;
			uvs[(MeshData.Length - 1) * 2 + 1] = vector2;
		}
	}

	private void Start()
	{
	}

	private void LateUpdate()
	{
		transform.rotation = Quaternion.identity;
		if (transform == null)
		{
			Object.Destroy(gameObject);
			return;
		}
		Vector3 position = transform.position;
		Vector3 vector = MeshData[MeshData.Length - 1];
		for (float num = fTimes; !(num >= 1f); num += fTimes)
		{
			Vector3 newEdgeLine = Vector3.Lerp(vector, position, num);
			SetNewEdgeLine(newEdgeLine);
		}
		SetNewEdgeLine(position);
		Vector3 axis = position - vector;
		axis.Normalize();
		Vector3[] array = new Vector3[MeshData.Length];
		dTime += Time.deltaTime;
		for (int i = 0; i < MeshData.Length; i++)
		{
			float num2 = (float)i / ((float)MeshData.Length - 1f);
			Quaternion quaternion = Quaternion.AngleAxis(num2 * 360f + dTime * 720f, axis);
			ref Vector3 reference = ref array[i];
			reference = quaternion * Camera.mainCamera.transform.right;
		}
		mesh.Clear();
		for (int j = 0; j < MeshData.Length - 1; j++)
		{
			int num3 = j;
			ref Vector3 reference2 = ref vertices[j * 2 + 0];
			reference2 = MeshData[j] + array[num3] * (fHeight * 0.5f) - position;
			ref Vector3 reference3 = ref vertices[j * 2 + 1];
			reference3 = MeshData[j] - array[num3] * (fHeight * 0.5f) - position;
			if (j == MeshData.Length - 2)
			{
				num3 = j + 1;
				ref Vector3 reference4 = ref vertices[j * 2 + 2];
				reference4 = MeshData[j + 1] + array[num3] * (fHeight * 0.5f) - position;
				ref Vector3 reference5 = ref vertices[j * 2 + 3];
				reference5 = MeshData[j + 1] + array[num3] * (fHeight * 0.5f) - position;
			}
		}
		mesh.vertices = vertices;
		mesh.triangles = triangles;
		mesh.colors = colors;
		mesh.uv = uvs;
	}
}

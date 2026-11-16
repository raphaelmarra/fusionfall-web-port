using UnityEngine;

public class SwordTrailManager : MonoBehaviour
{
	public Material mat;

	private static SwordTrailManager stm;

	private void Awake()
	{
		if (stm == null)
		{
			stm = this;
		}
		else
		{
			Object.Destroy(gameObject);
		}
	}

	public static GameObject CreateSwordTrailObject()
	{
		GameObject gameObject = new GameObject("SwordTrailMesh");
		gameObject.AddComponent<MeshFilter>();
		gameObject.AddComponent<MeshRenderer>();
		if (stm != null)
		{
			gameObject.GetComponent<Renderer>().sharedMaterial = stm.mat;
		}
		return gameObject;
	}
}

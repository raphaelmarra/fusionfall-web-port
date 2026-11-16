using System;
using UnityEngine;

public class EPController : MonoBehaviour
{
	private GameObject prefab;

	private int selection = 295;

	public static GameObject LoadEPElementPrefab(int index)
	{
		return UnityEditor.AssetDatabase.LoadAssetAtPath("Assets/_BuildProducts/Prefabs/EPs/EPElements/epe[" + index + "].prefab", typeof(GameObject)) as GameObject;
	}

	public static GameObject InstantiateEPELement(int index, Vector3 _position, Quaternion _rotation)
	{
		GameObject gameObject = AssetLoader.Load("Prefabs/EPs/EPElements/epe[" + index + "].prefab", typeof(GameObject)) as GameObject;
		if (gameObject != null)
		{
			return UnityEngine.Object.Instantiate((UnityEngine.Object)gameObject, _position, _rotation) as GameObject;
		}
		return null;
	}

	private void OnGUI()
	{
		Rect position = new Rect(0f, 25f, 200f, 20f);
		selection = Convert.ToInt32("0" + GUI.TextField(position, "" + selection));
		Rect position2 = new Rect(200f, 25f, 200f, 20f);
		if (GUI.Button(position2, "Emit Again"))
		{
			if (prefab != null)
			{
				UnityEngine.Object.DestroyImmediate(prefab);
			}
			prefab = InstantiateEPELement(selection, transform.position, transform.rotation);
		}
	}
}

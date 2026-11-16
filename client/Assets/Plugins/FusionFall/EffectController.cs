using System;
using UnityEngine;

public class EffectController : MonoBehaviour
{
	private const string baseEffectScriptPath = "Prefabs/Particle/EffectScripts/";

	private const string baseParticleSystemPath = "Prefabs/Particle/ParticleSystems/";

	public static float currentParticleCount;

	private int selection = 31;

	private GameObject prefab;

	public static bool AllowParticleEffect(int priority)
	{
		return cnOption.graphicOption.iParticleEffect >= priority;
	}

	public static GameObject LoadEffectPrefab(int index)
	{
		return UnityEditor.AssetDatabase.LoadAssetAtPath("Assets/_BuildProducts/Prefabs/Particle/EffectScripts/ES[" + index + "].prefab", typeof(GameObject)) as GameObject;
	}

	public static GameObject InstantiateEffect(int index, Vector3 _position, Quaternion _rotation)
	{
		return InstantiateEffect(index, _position, _rotation, 0);
	}

	public static GameObject InstantiateEffectPriority(int index, Vector3 _position, Quaternion _rotation, int priority)
	{
		return InstantiateEffect(index, _position, _rotation, priority);
	}

	public static AssetBundleRequest PreloadEffect(int index)
	{
		return AssetLoader.RequestPreload("Prefabs/Particle/EffectScripts/ES[" + index + "].prefab", typeof(GameObject));
	}

	public static GameObject InstantiateEffect(int index, Vector3 _position, Quaternion _rotation, int priority)
	{
		GameObject gameObject = AssetLoader.RequestImmediateLoad("Prefabs/Particle/EffectScripts/ES[" + index + "].prefab", typeof(GameObject)) as GameObject;
		if (gameObject != null && AllowParticleEffect(priority))
		{
			EffectEmitterController effectEmitterController = gameObject.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController;
			if ((bool)effectEmitterController)
			{
				effectEmitterController.priority = priority;
			}
			return UnityEngine.Object.Instantiate((UnityEngine.Object)gameObject, _position, _rotation) as GameObject;
		}
		return null;
	}

	public static GameObject InstantiateParticle(int index, Vector3 _position, Quaternion _rotation)
	{
		return InstantiateEffect(index, _position, _rotation, 0);
	}

	public static GameObject InstantiateParticle(int index, Vector3 _position, Quaternion _rotation, int priority)
	{
		GameObject gameObject = AssetLoader.RequestImmediateLoad("Prefabs/Particle/ParticleSystems/PS[" + index + "].prefab", typeof(GameObject)) as GameObject;
		if (gameObject != null && AllowParticleEffect(priority))
		{
			return UnityEngine.Object.Instantiate((UnityEngine.Object)gameObject, _position, _rotation) as GameObject;
		}
		return null;
	}

	private void OnGUI()
	{
		Rect position = new Rect(0f, 0f, 200f, 20f);
		selection = Convert.ToInt32("0" + GUI.TextField(position, "" + selection));
		Rect position2 = new Rect(600f, 0f, 200f, 20f);
		if (GUI.Button(position2, "Emit Next"))
		{
			selection++;
			if (prefab != null)
			{
				UnityEngine.Object.DestroyImmediate(prefab);
			}
			prefab = InstantiateEffect(selection, transform.position, transform.rotation);
		}
		Rect position3 = new Rect(400f, 0f, 200f, 20f);
		if (GUI.Button(position3, "Emit Last"))
		{
			selection--;
			if (prefab != null)
			{
				UnityEngine.Object.DestroyImmediate(prefab);
			}
			prefab = InstantiateEffect(selection, transform.position, transform.rotation);
		}
		Rect position4 = new Rect(200f, 0f, 200f, 20f);
		if (GUI.Button(position4, "Emit Again"))
		{
			if (prefab != null)
			{
				UnityEngine.Object.DestroyImmediate(prefab);
			}
			prefab = InstantiateEffect(selection, transform.position, transform.rotation);
		}
	}
}

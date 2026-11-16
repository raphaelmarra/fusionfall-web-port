using System;
using UnityEngine;

public class SwordTrailUtility
{
	private static Transform[] hits = new Transform[0];

	public static Transform[] FindTransfomrByNameInChildren(string name, Transform t)
	{
		hits = new Transform[0];
		FindTransformsByNameRecursively(name, t);
		return hits;
	}

	private static void FindTransformsByNameRecursively(string name, Transform t)
	{
		SwordTrailController swordTrailController = t.GetComponent(typeof(SwordTrailController)) as SwordTrailController;
		if ((bool)swordTrailController)
		{
			UnityEngine.Object.Destroy(swordTrailController.gameObject);
			return;
		}
		if (t.name.Contains(name))
		{
			AddTransformTohits(t);
		}
		foreach (Transform item in t)
		{
			FindTransformsByNameRecursively(name, item);
		}
	}

	private static void AddTransformTohits(Transform t)
	{
		Transform[] array = new Transform[hits.Length + 1];
		for (int i = 0; i < hits.Length; i++)
		{
			array[i] = hits[i];
		}
		array[hits.Length] = t;
		hits = array;
	}

	public static void SetSwordTrails(Transform rootObjectToSearch, string hitCriteria, bool emitFromStart)
	{
		cnAvatarAnimation cnAvatarAnimation2 = rootObjectToSearch.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
		Transform[] array = FindTransfomrByNameInChildren(hitCriteria, rootObjectToSearch);
		if (array.Length <= 0)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			Transform transform = null;
			Transform transform2 = null;
			int num = -1;
			num = Convert.ToInt32(array[i].name.Substring(array[i].name.Length - 2, 2));
			if (num % 2 != 1)
			{
				continue;
			}
			transform = array[i];
			Transform[] array2 = array;
			int num2 = array2.Length;
			for (int j = 0; j < num2; j++)
			{
				Transform transform3 = array2[j];
				int num3 = Convert.ToInt32(transform3.name.Substring(transform3.name.Length - 2, 2));
				if (num3 == num + 1)
				{
					transform2 = transform3;
				}
			}
			if (transform2 == null)
			{
				Debug.LogError("No Sequential Stag found to Top Stag " + num);
				continue;
			}
			GameObject gameObject = new GameObject("SwordTrail " + ((float)i / 2f + 1f));
			SwordTrailController swordTrailController = gameObject.AddComponent(typeof(SwordTrailController)) as SwordTrailController;
			if (cnAvatarAnimation2 != null)
			{
				cnAvatarAnimation2.swordTrail = swordTrailController;
			}
			gameObject.transform.parent = rootObjectToSearch;
			swordTrailController.topPoint = transform;
			swordTrailController.bottomPoint = transform2;
			swordTrailController.Init(emitFromStart);
		}
	}
}

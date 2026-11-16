using System.Collections;
using UnityEngine;

public class OptionObserver
{
	private static ArrayList interestedInChanges = new ArrayList();

	private static int notifyCount = 0;

	public static void RegisterForNotifications(GameObject addGO)
	{
		interestedInChanges.Add(addGO);
		TerrainDetailManager terrainDetailManager = addGO.GetComponent(typeof(TerrainDetailManager)) as TerrainDetailManager;
		if ((bool)terrainDetailManager)
		{
			terrainDetailManager.SetupRenderOptions();
		}
		else
		{
			ActorShadowCaster actorShadowCaster = addGO.GetComponent(typeof(ActorShadowCaster)) as ActorShadowCaster;
			if ((bool)actorShadowCaster)
			{
				actorShadowCaster.SetupRenderOptions();
			}
			else
			{
				addGO.SendMessage("SetupRenderOptions", SendMessageOptions.DontRequireReceiver);
			}
		}
		notifyCount++;
		if (notifyCount % 1000 != 0)
		{
			return;
		}
		Logger.Log("OptionObserver Garbage Collect");
		for (int num = interestedInChanges.Count - 1; num >= 0; num--)
		{
			GameObject gameObject = (GameObject)interestedInChanges[num];
			if (gameObject == null)
			{
				interestedInChanges.RemoveAt(num);
			}
		}
	}

	public static void NotifySettingChange()
	{
		ArrayList arrayList = new ArrayList();
		int count = interestedInChanges.Count;
		for (int i = 0; i < count && i < interestedInChanges.Count; i++)
		{
			GameObject gameObject = (GameObject)interestedInChanges[i];
			if (gameObject == null)
			{
				arrayList.Add(gameObject);
				continue;
			}
			TerrainDetailManager terrainDetailManager = gameObject.GetComponent(typeof(TerrainDetailManager)) as TerrainDetailManager;
			if ((bool)terrainDetailManager)
			{
				terrainDetailManager.SetupRenderOptions();
				continue;
			}
			ActorShadowCaster actorShadowCaster = gameObject.GetComponent(typeof(ActorShadowCaster)) as ActorShadowCaster;
			if ((bool)actorShadowCaster)
			{
				actorShadowCaster.SetupRenderOptions();
			}
			else
			{
				gameObject.SendMessage("SetupRenderOptions", SendMessageOptions.DontRequireReceiver);
			}
		}
		foreach (GameObject item in arrayList)
		{
			interestedInChanges.Remove(item);
		}
	}
}

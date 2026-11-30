using UnityEngine;

public class ResourceLocator
{
	public static int m_CurrentPosX;

	public static int m_CurrentPosY;

	public static void SetPosition(Vector3 position)
	{
		m_CurrentPosX = Mathf.FloorToInt(position.x / DongLoader.GridSize);
		m_CurrentPosY = Mathf.FloorToInt(position.z / DongLoader.GridSize);
	}

	public static bool CheckSurroundingArea(string input, out string wwwName)
	{
		string text = $"DongResources_{m_CurrentPosX,2:00}_{m_CurrentPosY,2:00}.resourceFile";
		if (localized.local != eLocal.US)
		{
			string localMapWWWName = AssetLoader.GetLocalMapWWWName(text);
			if (localMapWWWName != null)
			{
				text = localMapWWWName;
			}
		}
		AssetBundle assetBundle = (AssetBundle)AssetLoader.m_LoadWWWClasses[text];
		if (assetBundle != null && assetBundle.Contains(input))
		{
			wwwName = text;
			return true;
		}
		for (int i = m_CurrentPosX - 1; i <= m_CurrentPosX + 1; i++)
		{
			for (int j = m_CurrentPosY - 1; j <= m_CurrentPosY + 1; j++)
			{
				text = $"DongResources_{i,2:00}_{j,2:00}.resourceFile";
				if (localized.local != eLocal.US)
				{
					string localMapWWWName2 = AssetLoader.GetLocalMapWWWName(text);
					if (localMapWWWName2 != null)
					{
						text = localMapWWWName2;
					}
				}
				assetBundle = (AssetBundle)AssetLoader.m_LoadWWWClasses[text];
				if (assetBundle != null && assetBundle.Contains(input))
				{
					wwwName = text;
					return true;
				}
			}
		}
		wwwName = null;
		return false;
	}

	public static bool CheckWorldShared(string input, out string wwwName)
	{
		CachingManifest.Data[] paidZone = AssetLoader.m_Singleton.m_AssetBundleManifest.m_PaidZone;
		int num = paidZone.Length;
		for (int i = 0; i < num; i++)
		{
			CachingManifest.Data data = paidZone[i];
			AssetBundle assetBundle = (AssetBundle)AssetLoader.m_LoadWWWClasses[data.fileName];
			if (assetBundle != null && assetBundle.Contains(input))
			{
				wwwName = data.fileName;
				return true;
			}
		}
		wwwName = null;
		return false;
	}

	public static bool LocateWWWResource(string input, out string wwwName, out string resourceName)
	{
		AssetBundle assetBundle = (AssetBundle)AssetLoader.m_LoadWWWClasses["CharacterCreation.resourceFile"];
		AssetBundle assetBundle2 = (AssetBundle)AssetLoader.m_LoadWWWClasses["CharacterSelection.resourceFile"];
		AssetBundle assetBundle3 = (AssetBundle)AssetLoader.m_LoadWWWClasses["Effects.resourceFile"];
		AssetBundle assetBundle4 = (AssetBundle)AssetLoader.m_LoadWWWClasses["Nano.resourceFile"];
		AssetBundle assetBundle5 = (AssetBundle)AssetLoader.m_LoadWWWClasses["Tutorial.resourceFile"];
		AssetBundle assetBundle6 = (AssetBundle)AssetLoader.m_LoadWWWClasses["CharTexture.resourceFile"];
		AssetBundle assetBundle7 = (AssetBundle)AssetLoader.m_LoadWWWClasses["NpcTexture.resourceFile"];
		AssetBundle assetBundle8 = (AssetBundle)AssetLoader.m_LoadWWWClasses["FutureNano.resourceFile"];
		resourceName = input;
		if (input.StartsWith("TutorialAssets/", StringComparison.OrdinalIgnoreCase))
		{
			resourceName = input.ToLowerInvariant();
		}
		if (resourceName.StartsWith("bgm/"))
		{
			AssetBundle assetBundle9 = (AssetBundle)AssetLoader.m_LoadWWWClasses["LobbyMusic.resourceFile"];
			AssetBundle assetBundle10 = (AssetBundle)AssetLoader.m_LoadWWWClasses["FutureMusic.resourceFile"];
			AssetBundle assetBundle11 = (AssetBundle)AssetLoader.m_LoadWWWClasses["PastMusic.resourceFile"];
			if ((bool)assetBundle9 && assetBundle9.Contains(resourceName))
			{
				wwwName = "LobbyMusic.resourceFile";
			}
			else if ((bool)assetBundle10 && assetBundle10.Contains(resourceName))
			{
				wwwName = "FutureMusic.resourceFile";
			}
			else
			{
				if (!assetBundle11 || !assetBundle11.Contains(resourceName))
				{
					wwwName = "invalid.resourceFile";
					return false;
				}
				wwwName = "PastMusic.resourceFile";
			}
		}
		else if (input.IndexOf("FU Sound/") == 0)
		{
			wwwName = "FUSound.resourceFile";
		}
		else if (input.IndexOf("CharacterCreationAssets/Font/") == 0)
		{
			if (localized.local != eLocal.US)
			{
				wwwName = "Font" + localized.attachStr[(int)localized.local] + ".resourceFile";
			}
			else
			{
				wwwName = "";
			}
		}
		else if (input.IndexOf("CC Sound/") == 0 || input.IndexOf("ui sound") == 0 || input.IndexOf("CharacterCreationAssets") == 0 || (assetBundle != null && assetBundle.Contains(resourceName)))
		{
			wwwName = "CharacterCreation.resourceFile";
		}
		else if (input.IndexOf("Prefabs/Particle/EffectScripts") == 0 || input.IndexOf("bullettable.asset") != -1 || (assetBundle3 != null && assetBundle3.Contains(resourceName)))
		{
			wwwName = "Effects.resourceFile";
		}
		else if (input.IndexOf("TutorialAssets/Shaders/") == 0 || (assetBundle2 != null && assetBundle2.Contains(resourceName)))
		{
			wwwName = "CharacterSelection.resourceFile";
		}
		else if (input.IndexOf("TutorialAssets/") == 0 || input.IndexOf("Tut Sound/") == 0 || (assetBundle5 != null && assetBundle5.Contains(resourceName)))
		{
			wwwName = "Tutorial.resourceFile";
		}
		else if (input.IndexOf("Texture") == 0 || input.IndexOf("texture") == 0 || input.IndexOf(".dds") != -1)
		{
			if ((bool)assetBundle6 && assetBundle6.Contains(resourceName))
			{
				wwwName = "CharTexture.resourceFile";
			}
			else
			{
				wwwName = "NpcTexture.resourceFile";
			}
		}
		else if (input.IndexOf("Nano") == 0 || input.IndexOf("nano") == 0 || (assetBundle8 != null && assetBundle8.Contains(resourceName)) || (assetBundle8 != null && assetBundle8.Contains(resourceName)))
		{
			if (assetBundle8 != null && assetBundle8.Contains(resourceName))
			{
				wwwName = "FutureNano.resourceFile";
			}
			else
			{
				wwwName = "Nano.resourceFile";
			}
		}
		else if (input.IndexOf("Icons") == 0 || input.IndexOf("Help") == 0)
		{
			wwwName = "Icons.resourceFile";
		}
		else if (input.IndexOf("xdtdatas") == 0 || input.IndexOf("all_hnpc") == 0 || input.IndexOf("clientnpc") == 0 || input.IndexOf("worldname") == 0)
		{
			wwwName = "TableData.resourceFile";
		}
		else
		{
			string text = "Freearea_shared.resourceFile";
			AssetBundle assetBundle12 = (AssetBundle)AssetLoader.m_LoadWWWClasses[text];
			if (assetBundle12 != null && assetBundle12.Contains(resourceName))
			{
				Logger.Log("Using free zone shared file");
				wwwName = text;
			}
			else if (CheckWorldShared(resourceName, out wwwName))
			{
				Logger.Log("Using world zone shared file");
			}
			else
			{
				if (!CheckSurroundingArea(resourceName, out wwwName))
				{
					wwwName = "invalid.resourceFile";
					return false;
				}
				Logger.Log("Loading from neighbour dong " + wwwName);
			}
		}
		return true;
	}
}

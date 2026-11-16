using System.Collections;
using UnityEngine;

public class AvatarUtil
{
	public enum DirNum
	{
		NONE,
		UP,
		LEFTUP,
		LEFT,
		LEFTDOWN,
		DOWN,
		RIGHTDOWN,
		RIGHT,
		RIGHTUP
	}

	private class DistanceCompare : IComparer
	{
		public int Compare(object x, object y)
		{
			Transform transform = (Transform)x;
			Transform transform2 = (Transform)y;
			Status status = transform.GetComponent(typeof(Status)) as Status;
			Status status2 = transform2.GetComponent(typeof(Status)) as Status;
			return status.fDistance.CompareTo(status2.fDistance);
		}
	}

	private static int[,] g_KeyToDirNum = new int[3, 3]
	{
		{ 6, 5, 4 },
		{ 7, 0, 3 },
		{ 8, 1, 2 }
	};

	private static float[] g_DirToVertical = new float[9] { 0f, -1f, -1f, 0f, 1f, 1f, 1f, 0f, -1f };

	private static float[] g_DirToHorizontal = new float[9] { 0f, 0f, 1f, 1f, 1f, 0f, -1f, -1f, -1f };

	private static DistanceCompare mycompare = new DistanceCompare();

	public static int GetDirNum(int x, int y)
	{
		int num = Mathf.Max(-1, Mathf.Min(1, x)) + 1;
		int num2 = Mathf.Max(-1, Mathf.Min(1, y)) + 1;
		return g_KeyToDirNum[num2, num];
	}

	public static Vector3 GetDirToVector(int iDir)
	{
		return new Vector3(0f - g_DirToHorizontal[iDir], 0f, 0f - g_DirToVertical[iDir]);
	}

	public static void SortAvatar(ArrayList sort)
	{
		sort.Sort(mycompare);
	}

	public static void SortAvatar(Transform[] sort, int max)
	{
		for (int i = 0; i < max - 1; i++)
		{
			Transform transform = sort[i];
			Status status = transform.GetComponent(typeof(Status)) as Status;
			for (int j = i + 1; j < max; j++)
			{
				Transform transform2 = sort[j];
				Status status2 = transform2.GetComponent(typeof(Status)) as Status;
				if (status.fDistance > status2.fDistance)
				{
					Transform transform3 = sort[i];
					sort[i] = sort[j];
					sort[j] = transform3;
				}
			}
		}
	}

	public static void SetChildLayer(Transform tr, int layer)
	{
		tr.gameObject.layer = layer;
		for (int i = 0; i < tr.GetChildCount(); i++)
		{
			SetChildLayer(tr.GetChild(i), layer);
		}
	}

	public static void SetChildTag(Transform tr, string tag)
	{
		tr.gameObject.tag = tag;
		for (int i = 0; i < tr.GetChildCount(); i++)
		{
			SetChildTag(tr.GetChild(i), tag);
		}
	}

	public static string GetIconName(IconElement pIconTable)
	{
		if (pIconTable == null)
		{
			Debug.Log("GetIconTexture IconElement Null");
			return "";
		}
		int iIconNumber = pIconTable.m_iIconNumber;
		string text = "";
		switch (pIconTable.m_iIconType)
		{
		case 0:
			return "wpnicon_" + iIconNumber.ToString("00");
		case 1:
			return "nanoicon_" + iIconNumber.ToString("00");
		case 2:
			return "skillicon_" + iIconNumber.ToString("00");
		case 3:
			return "cosicon_" + iIconNumber.ToString("00");
		case 4:
			return "npcicon_" + iIconNumber.ToString("00");
		case 5:
			return "nanoready_" + iIconNumber.ToString("00");
		case 6:
			return "questitemicon_" + iIconNumber.ToString("00");
		case 7:
			return "generalitemicon_" + iIconNumber.ToString("00");
		case 8:
			return "mobicon_" + iIconNumber.ToString("00");
		case 9:
			return "fusionicon_" + iIconNumber.ToString("00");
		case 10:
			return "hnpcicon_" + iIconNumber.ToString("00");
		case 11:
			return "transport_" + iIconNumber.ToString("00");
		case 12:
			return "vehicle_" + iIconNumber.ToString("00");
		default:
			Debug.Log("icon name not " + pIconTable.m_iIconType);
			return "";
		}
	}

	public static Texture GetIconTexture(IconElement pIconTable)
	{
		if (pIconTable == null)
		{
			Debug.Log("GetIconTexture IconElement Null");
			return null;
		}
		int iIconNumber = pIconTable.m_iIconNumber;
		string text = "";
		switch (pIconTable.m_iIconType)
		{
		case 0:
			text = "wpnicon_" + iIconNumber.ToString("00");
			break;
		case 1:
			text = "nanoicon_" + iIconNumber.ToString("00");
			break;
		case 2:
			text = "skillicon_" + iIconNumber.ToString("00");
			break;
		case 3:
			text = "cosicon_" + iIconNumber.ToString("00");
			break;
		case 4:
			text = "npcicon_" + iIconNumber.ToString("00");
			break;
		case 5:
			text = "nanoready_" + iIconNumber.ToString("00");
			break;
		case 6:
			text = "questitemicon_" + iIconNumber.ToString("00");
			break;
		case 7:
			text = "generalitemicon_" + iIconNumber.ToString("00");
			break;
		case 8:
			text = "mobicon_" + iIconNumber.ToString("00");
			break;
		case 9:
			text = "fusionicon_" + iIconNumber.ToString("00");
			break;
		case 10:
			text = "hnpcicon_" + iIconNumber.ToString("00");
			break;
		case 11:
			text = "transport_" + iIconNumber.ToString("00");
			break;
		case 12:
			text = "vehicle_" + iIconNumber.ToString("00");
			break;
		default:
			Debug.Log("icon name not " + pIconTable.m_iIconType);
			return null;
		}
		return (Texture)AssetLoader.Load("Icons/" + text + ".png", typeof(Texture));
	}

	public static void PreLoadIcon(IconElement pIconTable)
	{
		int iIconNumber = pIconTable.m_iIconNumber;
		string text = "";
		switch (pIconTable.m_iIconType)
		{
		case 0:
			text = "wpnicon_" + iIconNumber.ToString("00");
			break;
		case 1:
			text = "nanoicon_" + iIconNumber.ToString("00");
			break;
		case 2:
			text = "skillicon_" + iIconNumber.ToString("00");
			break;
		case 3:
			text = "cosicon_" + iIconNumber.ToString("00");
			break;
		case 4:
			text = "npcicon_" + iIconNumber.ToString("00");
			break;
		case 5:
			text = "nanoready_" + iIconNumber.ToString("00");
			break;
		case 6:
			text = "questitemicon_" + iIconNumber.ToString("00");
			break;
		case 7:
			text = "generalitemicon_" + iIconNumber.ToString("00");
			break;
		case 8:
			text = "mobicon_" + iIconNumber.ToString("00");
			break;
		case 9:
			text = "fusionicon_" + iIconNumber.ToString("00");
			break;
		case 10:
			text = "hnpcicon_" + iIconNumber.ToString("00");
			break;
		case 11:
			text = "transport_" + iIconNumber.ToString("00");
			break;
		case 12:
			text = "vehicle_" + iIconNumber.ToString("00");
			break;
		}
		AssetLoader.RequestPreload("Icons/" + text + ".png", typeof(Texture));
	}

	public static IconElement GetEquipIconElement(int iItemType, int iID, int iOpt)
	{
		cnEvent cnEvent2 = null;
		IconElement iconElement = null;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (iItemType <= 6 || iItemType == 10)
		{
			int num4 = 0;
			switch (iItemType)
			{
			case 0:
				num4 = 25;
				break;
			case 1:
				num4 = 23;
				break;
			case 2:
				num4 = 22;
				break;
			case 3:
				num4 = 24;
				break;
			case 4:
				num4 = 20;
				break;
			case 5:
				num4 = 19;
				break;
			case 6:
				num4 = 17;
				break;
			case 10:
				num4 = 26;
				break;
			}
			int num5 = (iOpt >> 16) & 0xFFFF;
			if (localized.combine != eCombine.eUse || num5 <= 0)
			{
				num5 = iID;
			}
			ItemElement itemElement = (ItemElement)TableContainer.GetTableData(num4, 0, num5);
			num = num4;
			num2 = 2;
			num3 = itemElement.m_iIcon;
		}
		else
		{
			switch (iItemType)
			{
			case 19:
			{
				NanoElement nanoElement2 = (NanoElement)TableContainer.GetTableData(9, 0, iID);
				num = 9;
				num2 = 3;
				num3 = nanoElement2.m_iIcon1;
				break;
			}
			case 8:
			{
				QuestItemElement questItemElement = (QuestItemElement)TableContainer.GetTableData(29, 0, iID);
				num = 29;
				num2 = 2;
				num3 = questItemElement.m_iIcon;
				return null;
			}
			case 9:
			{
				ChestItemElement chestItemElement = (ChestItemElement)TableContainer.GetTableData(28, 0, iID);
				num = 28;
				num2 = 2;
				num3 = chestItemElement.m_iIcon;
				break;
			}
			case 24:
			{
				NanoElement nanoElement = (NanoElement)TableContainer.GetTableData(9, 0, iID);
				num = 9;
				num2 = 6;
				num3 = nanoElement.m_iIcon1;
				break;
			}
			case 30:
			{
				NpcTableElement npcTableElement = (NpcTableElement)TableContainer.GetTableData(10, 0, iID);
				num = 10;
				num2 = 3;
				num3 = npcTableElement.m_iIcon1;
				break;
			}
			case 27:
			{
				SkillElement skillElement = (SkillElement)TableContainer.GetTableData(12, 0, iID);
				num = 12;
				num2 = 2;
				num3 = skillElement.m_iIcon;
				break;
			}
			case 138:
			{
				SkillBuffElement skillBuffElement = (SkillBuffElement)TableContainer.GetTableData(12, 1, iID);
				num = 12;
				num2 = 2;
				num3 = skillBuffElement.m_iBuffIcon;
				break;
			}
			default:
			{
				GeneralItemElement generalItemElement = (GeneralItemElement)TableContainer.GetTableData(27, 0, iID);
				num = 27;
				num2 = 2;
				num3 = generalItemElement.m_iIcon;
				break;
			}
			}
		}
		return (IconElement)TableContainer.GetTableData(num, num2, num3);
	}

	public static int GetItemTypeToSlotNumber(int iItemType)
	{
		if (iItemType == 10)
		{
			return 8;
		}
		return iItemType;
	}

	public static void MakeBullet(Transform pSrc, Transform pTarget, int iBulletType, int priority)
	{
		if (pSrc == null || pTarget == null)
		{
			return;
		}
		BulletGenData bulletGenData = new BulletGenData();
		bulletGenData.iBulletType = iBulletType;
		bulletGenData.pSrcObject = pSrc;
		bulletGenData.pDstObject = pTarget;
		bulletGenData.m_bDamageNumber = false;
		bulletGenData.m_iPriority = priority;
		if ((bool)pSrc)
		{
			Status status = pSrc.GetComponent(typeof(Status)) as Status;
			if ((bool)status)
			{
				bulletGenData.m_iSrcStyle = status.iStyle;
			}
		}
		if ((bool)pTarget)
		{
			Status status2 = pTarget.GetComponent(typeof(Status)) as Status;
			if ((bool)status2)
			{
				bulletGenData.m_iTargetStyle = status2.iStyle;
			}
		}
		BulletContainer.Add(bulletGenData);
	}

	public static void MakeBullet(Transform pSrc, Vector3 kTarget, int iBulletType, int priority)
	{
		if (!(pSrc == null))
		{
			BulletGenData bulletGenData = new BulletGenData();
			bulletGenData.iBulletType = iBulletType;
			bulletGenData.pSrcObject = pSrc;
			bulletGenData.kTargetPos = kTarget;
			bulletGenData.m_bDamageNumber = false;
			bulletGenData.m_iPriority = priority;
			BulletContainer.Add(bulletGenData);
		}
	}

	public static void MakeBullet(Transform pSrc, Vector3 kTarget, int iBulletType, int iDamageType, int priority)
	{
		if (!(pSrc == null))
		{
			BulletGenData bulletGenData = new BulletGenData();
			bulletGenData.iBulletType = iBulletType;
			bulletGenData.pSrcObject = pSrc;
			bulletGenData.kTargetPos = kTarget;
			bulletGenData.m_bDamageNumber = false;
			bulletGenData.m_iPriority = priority;
			bulletGenData.m_iDamageType = iDamageType;
			BulletContainer.Add(bulletGenData);
		}
	}

	public static void MakeBullet(Transform pSrc, Transform pTarget, int iBulletType, int iDamageType, int iDamageValue, int priority)
	{
		if (!(pSrc == null) && !(pTarget == null))
		{
			BulletGenData bulletGenData = new BulletGenData();
			bulletGenData.iBulletType = iBulletType;
			bulletGenData.pSrcObject = pSrc;
			bulletGenData.pDstObject = pTarget;
			bulletGenData.m_bDamageNumber = true;
			bulletGenData.m_iDamageType = iDamageType;
			bulletGenData.m_iDamageValue = iDamageValue;
			bulletGenData.m_iPriority = priority;
			BulletContainer.Add(bulletGenData);
		}
	}

	public static Transform FindObjectByName(Transform pRoot, string name)
	{
		if (pRoot == null)
		{
			return null;
		}
		if (string.Compare(pRoot.name, name, ignoreCase: true) == 0)
		{
			return pRoot;
		}
		for (int i = 0; i < pRoot.GetChildCount(); i++)
		{
			Transform transform = FindObjectByName(pRoot.GetChild(i), name);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	public static void CallVoicePlay(Transform tr, string npcName, eVoice type)
	{
		if (!cnOption.soundOption.bVOVolume || npcName.Length <= 1)
		{
			return;
		}
		string text = "";
		string[] array = npcName.Split(new char[1] { '_' });
		string text2 = npcName;
		if (array.Length >= 3)
		{
			text2 = array[0] + "_" + array[1];
		}
		switch (type)
		{
		case eVoice.Tutorial:
			text = npcName + "_tut";
			break;
		case eVoice.NpcClick:
			text = npcName + "_greeting0" + Random.Range(1, 3);
			break;
		case eVoice.NpcClick1:
			text = text2 + "_qgreeting";
			break;
		case eVoice.CloseNpcUI:
			text = text2 + "_farewell0" + Random.Range(1, 4);
			break;
		case eVoice.QuestAcce:
			text = text2 + "_goodluck0" + Random.Range(1, 4);
			break;
		case eVoice.QuestEnd:
			text = text2 + "_nicejob0" + Random.Range(1, 4);
			break;
		case eVoice.NanoComMessage:
			text = text2 + "_CommOut0" + Random.Range(1, 4);
			SoundUtil.Playsound(text);
			return;
		case eVoice.QuestStartEscort:
			text = npcName + "_laugh0" + Random.Range(1, 4);
			break;
		case eVoice.WarpOK:
			text = npcName + "_clickwarp0" + Random.Range(1, 4);
			break;
		case eVoice.MoveOK:
			text = npcName + "_clickmove0" + Random.Range(1, 4);
			break;
		case eVoice.RaceStart:
			text = npcName + "_clickstart0" + Random.Range(1, 4);
			break;
		case eVoice.RaceEnd:
			text = npcName + "_racefinished0" + Random.Range(1, 4);
			break;
		default:
			text = "error";
			return;
		}
		if ((bool)tr)
		{
			NpcMoveController npcMoveController = tr.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if ((bool)npcMoveController)
			{
				npcMoveController.StartCoroutine(npcMoveController.PlayVO("VO/" + text + ".wav"));
			}
			else
			{
				SoundUtil.PlaySoundAtPoint("VO/" + text + ".wav", tr.position, "VoiceSound", loop: false, cnOption.soundOption.GetVOVolume());
			}
		}
		else
		{
			SoundUtil.PlaySoundAtPoint("VO/" + text + ".wav", Camera.main.transform.position, "VoiceSound", loop: false, cnOption.soundOption.GetVOVolume());
		}
	}

	public static string PrintF(string outstr, string[] strlist)
	{
		if (strlist != null)
		{
			foreach (string text in strlist)
			{
				int num = outstr.IndexOf("%d");
				int num2 = outstr.IndexOf("%s");
				if (num > num2)
				{
					if (num2 >= 0)
					{
						string text2 = outstr.Substring(0, num2);
						string text3 = outstr.Substring(num2 + 2, outstr.Length - (num2 + 2));
						outstr = text2 + text + text3;
					}
					else if (num >= 0)
					{
						string text4 = outstr.Substring(0, num);
						string text5 = outstr.Substring(num + 2, outstr.Length - (num + 2));
						outstr = text4 + text + text5;
					}
				}
				else if (num2 > num)
				{
					if (num >= 0)
					{
						string text6 = outstr.Substring(0, num);
						string text7 = outstr.Substring(num + 2, outstr.Length - (num + 2));
						outstr = text6 + text + text7;
					}
					else if (num2 >= 0)
					{
						string text8 = outstr.Substring(0, num2);
						string text9 = outstr.Substring(num2 + 2, outstr.Length - (num2 + 2));
						outstr = text8 + text + text9;
					}
				}
			}
		}
		return outstr;
	}

	public static int ItemTypeToTableType(int itemType)
	{
		return itemType switch
		{
			0 => 25, 
			1 => 23, 
			2 => 22, 
			3 => 24, 
			4 => 20, 
			5 => 19, 
			6 => 17, 
			7 => 27, 
			10 => 26, 
			_ => -1, 
		};
	}

	public static string[] GetItemString(int iItemType, int iID, int iOpt)
	{
		string[] array = new string[20];
		cnEvent cnEvent2;
		if (iItemType >= 7)
		{
			cnEvent2 = new cnEvent(1, 0);
			cnEvent.SendEvent(cnEvent2, 27);
			GeneralItemTableScript generalItemTableScript = (GeneralItemTableScript)cnEvent2[0];
			GeneralItemElement generalItemElement = (GeneralItemElement)generalItemTableScript.GetAt(0, iID);
			StringTableElement stringTableElement = (StringTableElement)generalItemTableScript.GetAt(1, generalItemElement.m_iItemName);
			array[0] = stringTableElement.m_strName;
			array[1] = stringTableElement.m_strComment + stringTableElement.m_strComment1 + stringTableElement.m_strComment2;
			array[2] = $"cost {generalItemElement.m_iItemPrice} ";
			return array;
		}
		int num = 0;
		switch (iItemType)
		{
		case 0:
			num = 25;
			break;
		case 1:
			num = 23;
			break;
		case 2:
			num = 22;
			break;
		case 3:
			num = 24;
			break;
		case 4:
			num = 20;
			break;
		case 5:
			num = 19;
			break;
		case 6:
			num = 17;
			break;
		case 10:
			num = 26;
			break;
		}
		cnEvent2 = new cnEvent(1, 0);
		cnEvent.SendEvent(cnEvent2, num);
		EquipmentItemTableScript equipmentItemTableScript = (EquipmentItemTableScript)cnEvent2[0];
		int num2 = (iOpt >> 16) & 0xFFFF;
		if (localized.combine == eCombine.eUse && num2 > 0)
		{
			ItemElement itemElement = (ItemElement)equipmentItemTableScript.GetAt(0, num2);
			ItemElement itemElement2 = (ItemElement)equipmentItemTableScript.GetAt(0, iID);
			StringTableElement stringTableElement2 = (StringTableElement)equipmentItemTableScript.GetAt(1, itemElement.m_iItemName);
			if (stringTableElement2 != null)
			{
				int num3 = 0;
				array[num3++] = stringTableElement2.m_strName;
				array[num3++] = stringTableElement2.m_strComment + stringTableElement2.m_strComment1 + stringTableElement2.m_strComment2;
				array[num3++] = $"cost {0} ";
				array[num3++] = $"Minimum Level {itemElement2.m_iMinReqLev}";
				array[num3++] = $"UpPower {itemElement2.m_iUp_power}";
				array[num3++] = $"UpProtection {itemElement2.m_iUp_protection}";
				array[num3++] = $"UpDodge {itemElement2.m_iUp_dodge}";
				array[num3++] = $"UpAccuracy {itemElement2.m_iUp_accuracy}";
				return array;
			}
			Logger.Log("null parts " + num + " iID " + iID);
		}
		else
		{
			ItemElement itemElement3 = (ItemElement)equipmentItemTableScript.GetAt(0, iID);
			StringTableElement stringTableElement3 = (StringTableElement)equipmentItemTableScript.GetAt(1, itemElement3.m_iItemName);
			if (stringTableElement3 != null)
			{
				int num4 = 0;
				array[num4++] = stringTableElement3.m_strName;
				array[num4++] = stringTableElement3.m_strComment + stringTableElement3.m_strComment1 + stringTableElement3.m_strComment2;
				array[num4++] = $"cost {itemElement3.m_iItemPrice} ";
				array[num4++] = $"Minimum Level {itemElement3.m_iMinReqLev}";
				array[num4++] = $"UpPower {itemElement3.m_iUp_power}";
				array[num4++] = $"UpProtection {itemElement3.m_iUp_protection}";
				array[num4++] = $"UpDodge {itemElement3.m_iUp_dodge}";
				array[num4++] = $"UpAccuracy {itemElement3.m_iUp_accuracy}";
				return array;
			}
			Logger.Log("null parts " + num + " iID " + iID);
		}
		return array;
	}

	public static void DrawCamera(Rect position, Camera cam)
	{
		if (Event.current.type == EventType.Repaint)
		{
			Rect rect = UnityEngine.GUIClip.Unclip(position);
			Rect pixelRect = new Rect(rect.xMin, (float)Screen.height - rect.yMax, rect.width, rect.height);
			cam.pixelRect = pixelRect;
			cam.Render();
		}
	}
}

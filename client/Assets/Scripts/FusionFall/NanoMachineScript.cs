using System.Runtime.InteropServices;
using UnityEngine;

public class NanoMachineScript : MonoBehaviour
{
	public enum FuncType
	{
		SetNanoMachineNPC,
		Max
	}

	public enum NanoPopupMode
	{
		eNanoPopupMode_Inven,
		eNanoPopupMode_NanoMachine,
		eNanoPopupMode_Max
	}

	public cnNanoDisplayInfo curNanoInfo = new cnNanoDisplayInfo();

	public Texture texNanoPopupBG;

	public Texture texNanoPupupEquippedBG;

	public GUISkin NanoSkin;

	public Texture texNextNanoPopupBG;

	public Texture texGaugeFM;

	public Texture texGaugeItem;

	private string[] strFMRatio = new string[3];

	private string[] strItemRatio = new string[3];

	private float[] fFMRatio = new float[3];

	private float[] fItemRatio = new float[3];

	public InventoryManagerScript.PlayerInventoryItem mClickItem;

	public bool bShowPopupWindow;

	public InventoryManagerScript.sWindowType PopupWindowType;

	public GUIMode InvenMode;

	public bool bGUIEnabled = true;

	public Status basestatus;

	public cnOwnAvatarStatus ownstatus;

	public cnAvatarStatus avatarstatus;

	public Transform myuser;

	private NanoPopupMode eMode;

	private void Awake()
	{
		myuser = UserContainer.GetPlayer();
		if ((bool)myuser)
		{
			ownstatus = myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			basestatus = myuser.GetComponent(typeof(Status)) as Status;
			avatarstatus = myuser.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		}
		bGUIEnabled = true;
	}

	private void Update()
	{
		if (myuser == null)
		{
			myuser = UserContainer.GetPlayer();
			if ((bool)myuser)
			{
				ownstatus = myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
				basestatus = myuser.GetComponent(typeof(Status)) as Status;
				avatarstatus = myuser.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
			}
		}
	}

	private void OnGUI()
	{
		if (!bShowPopupWindow)
		{
			return;
		}
		GUI.depth = 7;
		switch (PopupWindowType)
		{
		case InventoryManagerScript.sWindowType.eWindowType_Nano:
			if (bGUIEnabled)
			{
				GUI.enabled = true;
			}
			else
			{
				GUI.enabled = false;
			}
			DoNanoPopup();
			break;
		case InventoryManagerScript.sWindowType.eWindowType_NextNano:
			DoNextNanoPopup();
			break;
		}
	}

	public void OnNanoIconClicked(InventoryManagerScript.PlayerInventoryItem ClickItem, GUIMode mode)
	{
		SoundUtil.Playsound("Open_Screen");
		mClickItem = ClickItem;
		InvenMode = mode;
		if (InvenMode == GUIMode.eGui_NanoMachine)
		{
			cnFirstUseSysManager.CheckCondition(22);
		}
		for (int i = 0; i < 3; i++)
		{
			strItemRatio[i] = "";
			strFMRatio[i] = "";
		}
		cnEvent cnEvent2 = new cnEvent();
		for (int j = 0; j < 3; j++)
		{
			fFMRatio[j] = 0f;
			fItemRatio[j] = 0f;
		}
		bool flag = false;
		if (mClickItem.iOpt == -1)
		{
			flag = true;
		}
		curNanoInfo.SetData(19, mClickItem.iID, ownstatus.aNanoBank[mClickItem.iID].iSkillID, basestatus.iLevel, flag);
		if (flag)
		{
			cnEvent2.Clear();
			cnEvent2.iManager = 1;
			cnEvent2.FuncNumber = 1;
			cnEvent2[0] = 1;
			cnEvent2[1] = 1;
			cnEvent2[2] = basestatus.iLevel;
			cnEvent.SendEvent(cnEvent2);
			AvatarGrowElement avatarGrowElement = (AvatarGrowElement)cnEvent2[0];
			fFMRatio[0] = (float)ownstatus.iFusionMatter / (float)avatarGrowElement.m_iReqBlob_NanoCreate;
			strFMRatio[0] = $"{ownstatus.iFusionMatter} / {avatarGrowElement.m_iReqBlob_NanoCreate}";
			if (localized.LevelExpansion != eLevelExpansion.eNone)
			{
				return;
			}
			GameObject manager = GlobalManager.GetManager(12);
			cnMissionManager cnMissionManager2 = manager.GetComponent(typeof(cnMissionManager)) as cnMissionManager;
			for (int k = 0; k < cnMissionManager2.m_ActivateMissionList.Count; k++)
			{
				cnMissionNode cnMissionNode2 = (cnMissionNode)cnMissionManager2.m_ActivateMissionList[k];
				if (null != cnMissionNode2 && null != cnMissionNode2.GetMe() && cnMissionNode2.GetMe().m_iHMissionType == 2)
				{
					fFMRatio[0] = 1f;
					strFMRatio[0] = $"{avatarGrowElement.m_iReqBlob_NanoCreate} / {avatarGrowElement.m_iReqBlob_NanoCreate}";
				}
			}
			return;
		}
		fFMRatio[1] = (float)ownstatus.iFusionMatter / curNanoInfo.arrTuneInfo[1].iFusionMatter;
		strFMRatio[1] = $"{ownstatus.iFusionMatter} / {curNanoInfo.arrTuneInfo[1].iFusionMatter}";
		fFMRatio[2] = (float)ownstatus.iFusionMatter / curNanoInfo.arrTuneInfo[2].iFusionMatter;
		strFMRatio[2] = $"{ownstatus.iFusionMatter} / {curNanoInfo.arrTuneInfo[2].iFusionMatter}";
		int num = 0;
		cnEvent2.Clear();
		cnEvent2 = new cnEvent(5, 16, 7);
		cnEvent2[0] = 1;
		cnEvent2[1] = 0;
		cnEvent2[2] = curNanoInfo.arrTuneInfo[1].iTuneItem;
		cnEvent2[3] = 7;
		cnEvent.SendEvent(cnEvent2);
		int num2 = (int)cnEvent2[0];
		while (num2 > -1)
		{
			cnEvent2.Clear();
			cnEvent2 = new cnEvent(5, 16, 0);
			cnEvent2[0] = 1;
			cnEvent2[1] = 0;
			cnEvent2[2] = num2;
			cnEvent.SendEvent(cnEvent2);
			OCSlotEntity oCSlotEntity = (OCSlotEntity)cnEvent2[0];
			if (oCSlotEntity != null)
			{
				num += oCSlotEntity.Item.iItemOpt;
				Logger.Log("item number :" + num);
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(5, 16, 8);
				cnEvent2[0] = 1;
				cnEvent2[1] = 0;
				cnEvent2[2] = curNanoInfo.arrTuneInfo[1].iTuneItem;
				cnEvent2[3] = 7;
				cnEvent.SendEvent(cnEvent2);
				num2 = (int)cnEvent2[0];
			}
			else
			{
				num2 = -1;
			}
		}
		fItemRatio[1] = (float)num / (float)curNanoInfo.arrTuneInfo[1].iTuneItemCnt;
		strItemRatio[1] = $"{num} / {curNanoInfo.arrTuneInfo[1].iTuneItemCnt}";
		num = 0;
		cnEvent2.Clear();
		cnEvent2 = new cnEvent(5, 16, 7);
		cnEvent2[0] = 1;
		cnEvent2[1] = 0;
		cnEvent2[2] = curNanoInfo.arrTuneInfo[2].iTuneItem;
		cnEvent2[3] = 7;
		cnEvent.SendEvent(cnEvent2);
		num2 = (int)cnEvent2[0];
		while (num2 > -1)
		{
			cnEvent2.Clear();
			cnEvent2 = new cnEvent(5, 16, 0);
			cnEvent2[0] = 1;
			cnEvent2[1] = 0;
			cnEvent2[2] = num2;
			cnEvent.SendEvent(cnEvent2);
			OCSlotEntity oCSlotEntity2 = (OCSlotEntity)cnEvent2[0];
			if (oCSlotEntity2 != null)
			{
				num += oCSlotEntity2.Item.iItemOpt;
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(5, 16, 8);
				cnEvent2[0] = 1;
				cnEvent2[1] = 0;
				cnEvent2[2] = curNanoInfo.arrTuneInfo[2].iTuneItem;
				cnEvent2[3] = 7;
				cnEvent.SendEvent(cnEvent2);
				num2 = (int)cnEvent2[0];
			}
			else
			{
				num2 = -1;
			}
		}
		fItemRatio[2] = (float)num / (float)curNanoInfo.arrTuneInfo[2].iTuneItemCnt;
		strItemRatio[2] = $"{num} / {curNanoInfo.arrTuneInfo[2].iTuneItemCnt}";
	}

	private void DoNanoPopup()
	{
		GUISkin skin = GUI.skin;
		GUI.skin = NanoSkin;
		GUIStyle gUIStyle = new GUIStyle("TransparentBlue");
		GUIStyleState normal = gUIStyle.normal;
		Color textColor = new Color(0f, 0.2f, 0.4f);
		normal.textColor = textColor;
		gUIStyle.alignment = TextAnchor.MiddleCenter;
		if (mClickItem.IsEquipped)
		{
			Rect position = new Rect((float)(Screen.width / 2) - 402.5f, Screen.height / 2 - 315, 370f, 640f);
			GUI.Label(position, texNanoPupupEquippedBG);
			Rect position2 = new Rect((float)(Screen.width / 2) - 402.5f + 13.5f, Screen.height / 2 - 315 + 3, 100f, 30f);
			GUI.Label(position2, TextManager.GetStr("equipped"), "popupTitle");
			Rect position3 = new Rect(Screen.width / 2 - 400, Screen.height / 2 - 297, 360f, 620f);
			GUI.BeginGroup(position3, texNanoPopupBG);
		}
		else
		{
			Rect position4 = new Rect(Screen.width / 2 + 100, Screen.height / 2 - 310, 360f, 620f);
			GUI.BeginGroup(position4, texNanoPopupBG);
		}
		Rect position5 = new Rect(20f, 120f, 100f, 10f);
		GUI.Label(position5, TextManager.GetStr("current power"), gUIStyle);
		Rect position6 = new Rect(327f, 0f, 32f, 32f);
		if (GUI.Button(position6, "", "exitbutton"))
		{
			cnEvent sendevent = new cnEvent(11, 13);
			cnEvent.SendEvent(sendevent);
		}
		Rect position7 = new Rect(17f, 15f, 62f, 62f);
		GUI.Label(position7, curNanoInfo.Icon);
		Rect position8 = new Rect(88f, 15f, 200f, 15f);
		GUI.Label(position8, curNanoInfo.Name, "TransparentLightBlue");
		Rect position9 = new Rect(88f, 47f, 100f, 15f);
		GUI.Label(position9, curNanoInfo.TypeName, "TransparentYellow");
		Rect position10 = new Rect(17f, 85f, 335f, 27f);
		GUI.Label(position10, curNanoInfo.Description, "TransparentBlue");
		Rect position11 = new Rect(18f, 133f, 35f, 35f);
		GUI.Label(position11, curNanoInfo.arrTuneInfo[0].texTuneIcon);
		Rect position12 = new Rect(53f, 135f, 200f, 15f);
		GUI.Label(position12, curNanoInfo.arrTuneInfo[0].strTuneName, "TransparentLightBlue");
		Rect position13 = new Rect(53f, 151f, 150f, 12f);
		GUI.Label(position13, curNanoInfo.arrTuneInfo[0].strTuneType, "TransparentYellowSmall");
		Rect position14 = new Rect(20f, 173f, 317f, 27f);
		GUI.Label(position14, curNanoInfo.arrTuneInfo[0].strTuneDesc, "TransparentBlue");
		Rect position15 = new Rect(16f, 222f, 35f, 35f);
		GUI.Label(position15, curNanoInfo.arrTuneInfo[1].texTuneIcon);
		Rect position16 = new Rect(53f, 227f, 200f, 15f);
		GUI.Label(position16, curNanoInfo.arrTuneInfo[1].strTuneName, "TransparentLightBlue");
		Rect position17 = new Rect(53f, 243f, 150f, 12f);
		GUI.Label(position17, curNanoInfo.arrTuneInfo[1].strTuneType, "TransparentYellowSmall");
		if (InvenMode == GUIMode.eGui_NanoMachine)
		{
			Rect position18 = new Rect(20f, 261f, 213f, 40f);
			GUI.Label(position18, curNanoInfo.arrTuneInfo[1].strTuneDesc, "TransparentBlue");
			if (fFMRatio[1] >= 1f && fItemRatio[1] >= 1f && bGUIEnabled)
			{
				Rect position19 = new Rect(236f, 267f, 100f, 26f);
				if (GUI.Button(position19, TextManager.GetStr("ACTIVATE")))
				{
					TuneNano(1);
				}
			}
			else
			{
				GUI.enabled = false;
				Rect position20 = new Rect(236f, 267f, 100f, 26f);
				GUI.Button(position20, TextManager.GetStr("ACTIVATE"));
				if (bGUIEnabled)
				{
					GUI.enabled = true;
				}
			}
		}
		else
		{
			Rect position21 = new Rect(20f, 268f, 310f, 40f);
			GUI.Label(position21, curNanoInfo.arrTuneInfo[1].strTuneDesc, "TransparentBlue");
		}
		Rect position22 = new Rect(70f, 310f, 250f, 13f);
		GUI.Label(position22, TextManager.GetStr("To activate this power you need") + ":", "TransparentBlue");
		GUIStyle gUIStyle2 = new GUIStyle("TransparentBlue");
		gUIStyle2.alignment = TextAnchor.UpperRight;
		Rect position23 = new Rect(20f, 328f, 140f, 13f);
		GUI.Label(position23, TextManager.GetStr("FUSION MATTER"), gUIStyle2);
		Rect position24 = new Rect(20f, 345f, 140f, 13f);
		GUI.Label(position24, curNanoInfo.arrTuneInfo[1].strTuneItem, gUIStyle2);
		if (fFMRatio[1] < 1f)
		{
			Rect position25 = new Rect(177f, 331f, 126f * fFMRatio[1], 9f);
			GUI.DrawTexture(position25, texGaugeFM);
		}
		else
		{
			Rect position26 = new Rect(177f, 331f, 126f, 9f);
			GUI.DrawTexture(position26, texGaugeFM);
		}
		if (fItemRatio[1] < 1f)
		{
			Rect position27 = new Rect(177f, 348f, 126f * fItemRatio[1], 9f);
			GUI.DrawTexture(position27, texGaugeItem);
		}
		else
		{
			Rect position28 = new Rect(177f, 348f, 126f, 9f);
			GUI.DrawTexture(position28, texGaugeItem);
		}
		GUIStyle gUIStyle3 = new GUIStyle("TransparentBlue");
		gUIStyle3.alignment = TextAnchor.MiddleCenter;
		Rect position29 = new Rect(177f, 329f, 129f, 13f);
		GUI.Label(position29, strFMRatio[1], gUIStyle3);
		Rect position30 = new Rect(177f, 346f, 129f, 13f);
		GUI.Label(position30, strItemRatio[1], gUIStyle3);
		Rect position31 = new Rect(15f, 383f, 35f, 35f);
		GUI.Label(position31, curNanoInfo.arrTuneInfo[2].texTuneIcon);
		Rect position32 = new Rect(53f, 387f, 200f, 15f);
		GUI.Label(position32, curNanoInfo.arrTuneInfo[2].strTuneName, "TransparentLightBlue");
		Rect position33 = new Rect(53f, 403f, 150f, 12f);
		GUI.Label(position33, curNanoInfo.arrTuneInfo[2].strTuneType, "TransparentYellowSmall");
		if (InvenMode == GUIMode.eGui_NanoMachine)
		{
			Rect position34 = new Rect(20f, 423f, 213f, 40f);
			GUI.Label(position34, curNanoInfo.arrTuneInfo[2].strTuneDesc, "TransparentBlue");
			if (fFMRatio[2] >= 1f && fItemRatio[2] >= 1f && bGUIEnabled)
			{
				Rect position35 = new Rect(236f, 427f, 100f, 26f);
				if (GUI.Button(position35, TextManager.GetStr("ACTIVATE")))
				{
					TuneNano(2);
				}
			}
			else
			{
				GUI.enabled = false;
				Rect position36 = new Rect(236f, 427f, 100f, 26f);
				GUI.Button(position36, TextManager.GetStr("ACTIVATE"));
				if (bGUIEnabled)
				{
					GUI.enabled = true;
				}
			}
		}
		else
		{
			Rect position37 = new Rect(20f, 430f, 310f, 40f);
			GUI.Label(position37, curNanoInfo.arrTuneInfo[2].strTuneDesc, "TransparentBlue");
		}
		Rect position38 = new Rect(70f, 474f, 250f, 13f);
		GUI.Label(position38, TextManager.GetStr("TO ACTIVATE THIS POWER YOU NEED") + ":", "TransparentBlue");
		Rect position39 = new Rect(20f, 493f, 140f, 13f);
		GUI.Label(position39, TextManager.GetStr("FUSION MATTER"), gUIStyle2);
		Rect position40 = new Rect(20f, 509f, 140f, 13f);
		GUI.Label(position40, curNanoInfo.arrTuneInfo[2].strTuneItem, gUIStyle2);
		if (fFMRatio[2] < 1f)
		{
			Rect position41 = new Rect(176f, 492f, 126f * fFMRatio[2], 9f);
			GUI.DrawTexture(position41, texGaugeFM);
		}
		else
		{
			Rect position42 = new Rect(176f, 492f, 126f, 9f);
			GUI.DrawTexture(position42, texGaugeFM);
		}
		if (fItemRatio[2] < 1f)
		{
			Rect position43 = new Rect(176f, 509f, 126f * fItemRatio[2], 9f);
			GUI.DrawTexture(position43, texGaugeItem);
		}
		else
		{
			Rect position44 = new Rect(176f, 509f, 126f, 9f);
			GUI.DrawTexture(position44, texGaugeItem);
		}
		Rect position45 = new Rect(177f, 490f, 129f, 13f);
		GUI.Label(position45, strFMRatio[2], gUIStyle3);
		Rect position46 = new Rect(177f, 508f, 129f, 13f);
		GUI.Label(position46, strItemRatio[2], gUIStyle3);
		if (InvenMode == GUIMode.eGui_NanoMachine)
		{
			if (!mClickItem.IsEquipped)
			{
				Rect position47 = new Rect(155f, 556f, 55f, 14f);
				GUI.Label(position47, TextManager.GetStr("EQUIP"), "TransparentLightBlue");
				if (avatarstatus.iCurActiveNanoSlot != 0)
				{
					Rect position48 = new Rect(25f, 574f, 101f, 26f);
					if (GUI.Button(position48, TextManager.GetStr("NANO") + " 1"))
					{
						EquipNano(1);
					}
				}
				else
				{
					GUI.enabled = false;
					Rect position49 = new Rect(25f, 574f, 101f, 26f);
					GUI.Button(position49, TextManager.GetStr("NANO") + " 1");
					if (bGUIEnabled)
					{
						GUI.enabled = true;
					}
				}
				if (avatarstatus.iCurActiveNanoSlot != 1)
				{
					Rect position50 = new Rect(130f, 574f, 101f, 26f);
					if (GUI.Button(position50, TextManager.GetStr("NANO") + " 2"))
					{
						EquipNano(2);
					}
				}
				else
				{
					GUI.enabled = false;
					Rect position51 = new Rect(130f, 574f, 101f, 26f);
					GUI.Button(position51, TextManager.GetStr("NANO") + " 2");
					if (bGUIEnabled)
					{
						GUI.enabled = true;
					}
				}
				if (avatarstatus.iCurActiveNanoSlot != 2)
				{
					Rect position52 = new Rect(235f, 574f, 101f, 26f);
					if (GUI.Button(position52, TextManager.GetStr("NANO") + " 3"))
					{
						EquipNano(3);
					}
				}
				else
				{
					GUI.enabled = false;
					Rect position53 = new Rect(235f, 574f, 101f, 26f);
					GUI.Button(position53, TextManager.GetStr("NANO") + " 3");
					if (bGUIEnabled)
					{
						GUI.enabled = true;
					}
				}
			}
			else
			{
				Rect position54 = new Rect(220f, 574f, 120f, 26f);
				if (GUI.Button(position54, TextManager.GetStr("UNEQUIP")))
				{
					EquipNano(0);
				}
			}
		}
		else
		{
			Rect position55 = new Rect(37f, 565f, 280f, 33f);
			GUI.Label(position55, TextManager.GetStr("To equip this Nano or change its current power, you must use a Nano Station."), "TransparentLightBlueSmall");
		}
		GUI.EndGroup();
		GUI.skin = skin;
	}

	private void DoNextNanoPopup()
	{
		GUISkin skin = GUI.skin;
		GUI.skin = NanoSkin;
		Rect position = new Rect(Screen.width / 2 + 100, Screen.height / 2 - 230, 356f, 460f);
		GUI.BeginGroup(position, texNextNanoPopupBG);
		Rect position2 = new Rect(323f, 0f, 32f, 32f);
		if (GUI.Button(position2, "", "exitbutton"))
		{
			cnEvent sendevent = new cnEvent(11, 13);
			cnEvent.SendEvent(sendevent);
		}
		Rect position3 = new Rect(17f, 15f, 62f, 62f);
		GUI.Label(position3, curNanoInfo.Icon);
		Rect position4 = new Rect(86f, 13f, 200f, 15f);
		GUI.Label(position4, curNanoInfo.Name, "TransparentLightBlue");
		Rect position5 = new Rect(86f, 48f, 100f, 15f);
		GUI.Label(position5, curNanoInfo.TypeName, "TransparentYellow");
		Rect position6 = new Rect(12f, 94f, 335f, 27f);
		GUI.Label(position6, curNanoInfo.Description, "TransparentBlue");
		Rect position7 = new Rect(18f, 139f, 35f, 35f);
		GUI.Label(position7, curNanoInfo.arrTuneInfo[0].texTuneIcon);
		Rect position8 = new Rect(50f, 143f, 200f, 15f);
		GUI.Label(position8, curNanoInfo.arrTuneInfo[0].strTuneName, "TransparentLightBlue");
		Rect position9 = new Rect(50f, 158f, 150f, 12f);
		GUI.Label(position9, curNanoInfo.arrTuneInfo[0].strTuneType, "TransparentYellowSmall");
		Rect position10 = new Rect(20f, 180f, 317f, 25f);
		GUI.Label(position10, curNanoInfo.arrTuneInfo[0].strTuneDesc, "TransparentBlue");
		Rect position11 = new Rect(18f, 221f, 35f, 35f);
		GUI.Label(position11, curNanoInfo.arrTuneInfo[1].texTuneIcon);
		Rect position12 = new Rect(51f, 226f, 200f, 15f);
		GUI.Label(position12, curNanoInfo.arrTuneInfo[1].strTuneName, "TransparentLightBlue");
		Rect position13 = new Rect(51f, 241f, 150f, 12f);
		GUI.Label(position13, curNanoInfo.arrTuneInfo[1].strTuneType, "TransparentYellowSmall");
		Rect position14 = new Rect(20f, 261f, 315f, 25f);
		GUI.Label(position14, curNanoInfo.arrTuneInfo[1].strTuneDesc, "TransparentBlue");
		Rect position15 = new Rect(18f, 304f, 35f, 35f);
		GUI.Label(position15, curNanoInfo.arrTuneInfo[2].texTuneIcon);
		Rect position16 = new Rect(51f, 309f, 200f, 15f);
		GUI.Label(position16, curNanoInfo.arrTuneInfo[2].strTuneName, "TransparentLightBlue");
		Rect position17 = new Rect(51f, 324f, 150f, 12f);
		GUI.Label(position17, curNanoInfo.arrTuneInfo[2].strTuneType, "TransparentYellowSmall");
		Rect position18 = new Rect(20f, 345f, 315f, 25f);
		GUI.Label(position18, curNanoInfo.arrTuneInfo[2].strTuneDesc, "TransparentBlue");
		Rect position19 = new Rect(21f, 398f, 330f, 13f);
		GUI.Label(position19, TextManager.GetStr("TO GET THE MISSION FOR THIS NANO, YOU NEED") + " :", "TransparentBlue");
		GUIStyle gUIStyle = new GUIStyle("TransparentBlue");
		gUIStyle.alignment = TextAnchor.UpperRight;
		Rect position20 = new Rect(15f, 418f, 110f, 13f);
		GUI.Label(position20, TextManager.GetStr("FUSION MATTER"), gUIStyle);
		if (fFMRatio[0] < 0f)
		{
			Rect position21 = new Rect(138f, 420f, 0f, 9f);
			GUI.DrawTexture(position21, texGaugeFM);
		}
		else if (fFMRatio[0] < 1f)
		{
			Rect position22 = new Rect(138f, 420f, 175f * fFMRatio[0], 9f);
			GUI.DrawTexture(position22, texGaugeFM);
		}
		else
		{
			Rect position23 = new Rect(138f, 420f, 175f, 9f);
			GUI.DrawTexture(position23, texGaugeFM);
		}
		GUIStyle gUIStyle2 = new GUIStyle("TransparentBlue");
		gUIStyle2.alignment = TextAnchor.MiddleCenter;
		Rect position24 = new Rect(137f, 418f, 178f, 12f);
		GUI.Label(position24, strFMRatio[0], gUIStyle2);
		GUI.skin = skin;
		GUI.EndGroup();
	}

	private void EquipNano(int iSlotNum)
	{
		cnEvent cnEvent2 = new cnEvent(3, 2);
		if (iSlotNum == 0)
		{
			if (curNanoInfo.iSlotNum >= 0)
			{
				sP_CL2FE_REQ_NANO_UNEQUIP sP_CL2FE_REQ_NANO_UNEQUIP2 = new sP_CL2FE_REQ_NANO_UNEQUIP
				{
					iNanoSlotNum = (short)curNanoInfo.iSlotNum
				};
				csSocketData csSocketData2 = new csSocketData();
				csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_NANO_UNEQUIP)), 318767118);
				csSocketData2.SetStruct(sP_CL2FE_REQ_NANO_UNEQUIP2, 0);
				cnEvent2[0] = csSocketData2;
				Logger.Log("sP_CL2FE_REQ_NANO_UNEQUIP");
				cnEvent.SendEvent(cnEvent2);
				bGUIEnabled = false;
			}
		}
		else
		{
			sP_CL2FE_REQ_NANO_EQUIP sP_CL2FE_REQ_NANO_EQUIP2 = new sP_CL2FE_REQ_NANO_EQUIP
			{
				iNanoID = (short)curNanoInfo.iID,
				iNanoSlotNum = (short)(iSlotNum - 1)
			};
			csSocketData csSocketData3 = new csSocketData();
			csSocketData3.InitPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_NANO_EQUIP)), 318767117);
			csSocketData3.SetStruct(sP_CL2FE_REQ_NANO_EQUIP2, 0);
			cnEvent2[0] = csSocketData3;
			Logger.Log("sP_CL2FE_REQ_NANO_EQUIP");
			cnEvent.SendEvent(cnEvent2);
			bGUIEnabled = false;
		}
	}

	private void TuneNano(int iWhichTune)
	{
		SoundUtil.Playsound("Add_Attribute");
		sP_CL2FE_REQ_NANO_TUNE sP_CL2FE_REQ_NANO_TUNE2 = new sP_CL2FE_REQ_NANO_TUNE
		{
			aiNeedItemSlotNum = new int[10],
			iNanoID = (short)curNanoInfo.iID,
			iTuneID = (short)curNanoInfo.arrTuneInfo[iWhichTune].iTuneNum
		};
		int num = 0;
		int num2 = 0;
		cnEvent cnEvent2 = new cnEvent(5, 16, 7);
		cnEvent2[0] = 1;
		cnEvent2[1] = 0;
		cnEvent2[2] = curNanoInfo.arrTuneInfo[iWhichTune].iTuneItem;
		cnEvent2[3] = 7;
		cnEvent.SendEvent(cnEvent2);
		int num3 = (int)cnEvent2[0];
		while (num3 > -1)
		{
			cnEvent2.Clear();
			cnEvent2 = new cnEvent(5, 16, 0);
			cnEvent2[0] = 1;
			cnEvent2[1] = 0;
			cnEvent2[2] = num3;
			cnEvent.SendEvent(cnEvent2);
			OCSlotEntity oCSlotEntity = (OCSlotEntity)cnEvent2[0];
			if (oCSlotEntity != null)
			{
				num += oCSlotEntity.Item.iItemOpt;
				sP_CL2FE_REQ_NANO_TUNE2.aiNeedItemSlotNum[num2] = num3;
				num2++;
				if (num >= curNanoInfo.arrTuneInfo[iWhichTune].iTuneItemCnt)
				{
					break;
				}
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(5, 16, 8);
				cnEvent2[0] = 1;
				cnEvent2[1] = 0;
				cnEvent2[2] = curNanoInfo.arrTuneInfo[iWhichTune].iTuneItem;
				cnEvent2[3] = 7;
				cnEvent.SendEvent(cnEvent2);
				num3 = (int)cnEvent2[0];
			}
			else
			{
				num3 = -1;
			}
		}
		cnEvent2 = new cnEvent(3, 2);
		csSocketData csSocketData2 = new csSocketData();
		csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_NANO_TUNE)), 318767120);
		csSocketData2.SetStruct(sP_CL2FE_REQ_NANO_TUNE2, 0);
		cnEvent2[0] = csSocketData2;
		Logger.Log("sP_CL2FE_REQ_NANO_TUNE");
		cnEvent.SendEvent(cnEvent2);
		bGUIEnabled = false;
	}
}

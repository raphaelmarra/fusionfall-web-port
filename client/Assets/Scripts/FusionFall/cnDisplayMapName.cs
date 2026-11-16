using System;
using System.Collections;
using UnityEngine;

public class cnDisplayMapName : MonoBehaviour
{
	private float fStartTime;

	private string mapName;

	public GUISkin pMenuSkin;

	public float fMaxtime = 2f;

	private int iMovetype;

	public Texture CrateTexture;

	public Texture BoostTexture;

	public Texture PotionTexture;

	public Texture ShinyTexture;

	public Texture FullInvenTex;

	public Texture TarosTexture;

	public Texture FMTexture;

	public Rect RaceRingRect;

	public Rect RaceTimeRect;

	public float fRewardIconTime;

	private cnOwnAvatarStatus ownstatus;

	private int iCurTaros;

	private int iCurFM;

	private int iTargetTaros;

	private int iTargetFM;

	private float fLastUpTime;

	private bool bFullInven;

	private float fFullTimer;

	private float fcheckTimer;

	private ArrayList RewardCrate;

	private ArrayList RewardBoost;

	private ArrayList RewardPotion;

	private ArrayList ShinyBuffIcon;

	private ArrayList QuestItemList;

	private bool bRenderName;

	private UserSlot pUserSlot;

	private cnMissionManager missionManager;

	private float fFM_Timer;

	private float fTaros_Timer;

	private GUIStyle MenuCenterBox3;

	private GUIStyle MenuBigFont16;

	public cnDisplayMapName()
	{
		ref Rect raceRingRect = ref RaceRingRect;
		raceRingRect = new Rect(0f, 0f, 200f, 50f);
		RaceRingRect = RaceRingRect;
		ref Rect raceTimeRect = ref RaceTimeRect;
		raceTimeRect = new Rect(0f, 0f, 200f, 50f);
		RaceTimeRect = RaceTimeRect;
		fRewardIconTime = 2f;
		RewardCrate = new ArrayList();
		RewardBoost = new ArrayList();
		RewardPotion = new ArrayList();
		ShinyBuffIcon = new ArrayList();
		QuestItemList = new ArrayList();
		base._002Ector();
	}

	private void Start()
	{
		MenuCenterBox3 = pMenuSkin.GetStyle("centerbox3");
		MenuBigFont16 = pMenuSkin.GetStyle("BigFont16");
		pUserSlot = UnityEngine.Object.FindObjectOfType(typeof(UserSlot)) as UserSlot;
		fcheckTimer = Time.time;
		GameObject manager = GlobalManager.GetManager(12);
		missionManager = manager.GetComponent(typeof(cnMissionManager)) as cnMissionManager;
	}

	private void Update()
	{
		if (Time.time - fStartTime > fMaxtime)
		{
			bRenderName = false;
		}
		if (bFullInven && fFullTimer > 0f)
		{
			fFullTimer -= Time.deltaTime;
		}
		if (RewardCrate.Count > 0)
		{
			((RewardDisplay)RewardCrate[0]).fDisplayTime -= Time.deltaTime;
			if (((RewardDisplay)RewardCrate[0]).fDisplayTime < 0f - fRewardIconTime)
			{
				RewardCrate.RemoveAt(0);
			}
		}
		else if ((bool)pUserSlot && Time.time - fcheckTimer > 1f)
		{
			fcheckTimer = Time.time;
			bool emptyInventory = pUserSlot.GetEmptyInventory();
			if (emptyInventory == bFullInven && !bFullInven)
			{
				fFullTimer = fRewardIconTime;
			}
			bFullInven = !emptyInventory;
		}
		if (RewardBoost.Count > 0)
		{
			((RewardDisplay)RewardBoost[0]).fDisplayTime -= Time.deltaTime;
			if (((RewardDisplay)RewardBoost[0]).fDisplayTime < 0f - fRewardIconTime)
			{
				RewardBoost.RemoveAt(0);
			}
		}
		if (RewardPotion.Count > 0)
		{
			((RewardDisplay)RewardPotion[0]).fDisplayTime -= Time.deltaTime;
			if (((RewardDisplay)RewardPotion[0]).fDisplayTime < 0f - fRewardIconTime)
			{
				RewardPotion.RemoveAt(0);
			}
		}
		if (ShinyBuffIcon.Count > 0)
		{
			((RewardDisplay)ShinyBuffIcon[0]).fDisplayTime -= Time.deltaTime;
			if (((RewardDisplay)ShinyBuffIcon[0]).fDisplayTime < 0f - fRewardIconTime)
			{
				ShinyBuffIcon.RemoveAt(0);
			}
		}
		if (QuestItemList.Count > 0)
		{
			((RewardDisplay)QuestItemList[0]).fDisplayTime -= Time.deltaTime;
			if (((RewardDisplay)QuestItemList[0]).fDisplayTime <= 0f)
			{
				QuestItemList.RemoveAt(0);
			}
		}
		bool flag = false;
		if (Time.time - fLastUpTime > 0.1f)
		{
			if (iCurFM != iTargetFM)
			{
				if (iCurFM < iTargetFM)
				{
					int num = Mathf.Clamp((iTargetFM - iCurFM) / 5, 1, 10);
					iCurFM += num;
				}
				else
				{
					int num2 = Mathf.Clamp((iCurFM - iTargetFM) / 5, 1, 10);
					iCurFM -= num2;
				}
				flag = true;
			}
			else if (fFM_Timer > 0f)
			{
				fFM_Timer -= Time.deltaTime;
			}
			if (iCurTaros != iTargetTaros)
			{
				if (iCurTaros < iTargetTaros)
				{
					int num3 = Mathf.Clamp((iTargetTaros - iCurTaros) / 5, 1, 10);
					iCurTaros += num3;
				}
				else
				{
					int num4 = Mathf.Clamp((iCurTaros - iTargetTaros) / 5, 1, 10);
					iCurTaros -= num4;
				}
				flag = true;
			}
			else if (fTaros_Timer > 0f)
			{
				fTaros_Timer -= Time.deltaTime;
			}
		}
		if (flag)
		{
			fLastUpTime = Time.time;
		}
	}

	public void SetAvatar(Transform user)
	{
		ownstatus = user.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		iCurTaros = ownstatus.iTaros;
		iCurFM = ownstatus.iFusionMatter;
		iTargetFM = iCurFM;
		iTargetTaros = iCurTaros;
		ClearRewardIcon();
	}

	public void ClearRewardIcon()
	{
		RewardCrate.Clear();
		RewardBoost.Clear();
		RewardPotion.Clear();
		ShinyBuffIcon.Clear();
	}

	public void QuestItem(int iMobType, int iQuestItemID, int iTaskID)
	{
		if (iQuestItemID > 0)
		{
			RewardDisplay rewardDisplay = new RewardDisplay();
			rewardDisplay.iCount = 1;
			rewardDisplay.fDisplayTime = fRewardIconTime * 1.5f;
			QuestItemElement questItemElement = (QuestItemElement)TableContainer.GetTableData(29, 0, iQuestItemID);
			StringTableElement stringTableElement = (StringTableElement)TableContainer.GetTableData(29, 1, questItemElement.m_iItemName);
			NpcTableElement npcTableElement = (NpcTableElement)TableContainer.GetTableData(10, 0, iMobType);
			StringTableElement stringTableElement2 = (StringTableElement)TableContainer.GetTableData(10, 1, npcTableElement.m_iNpcName);
			string str = TextManager.GetStr("the %s had: %s!", stringTableElement2.m_strName, stringTableElement.m_strName);
			rewardDisplay.title = str.ToUpper();
			QuestItemList.Add(rewardDisplay);
			return;
		}
		int count = missionManager.m_ActivateMissionList.Count;
		for (int i = 0; i < count; i++)
		{
			cnMissionNode cnMissionNode2 = (cnMissionNode)missionManager.m_ActivateMissionList[i];
			MissionElement me = cnMissionNode2.GetMe();
			if (null == me || me.m_iHTaskID != iTaskID)
			{
				continue;
			}
			for (int j = 0; j < 3; j++)
			{
				if (me.m_iCSUEnemyID[j] == iMobType && me.m_iCSUNumToKill[j] == 0)
				{
					iQuestItemID = me.m_iSTItemID[j];
					RewardDisplay rewardDisplay2 = new RewardDisplay();
					rewardDisplay2.iCount = -1;
					rewardDisplay2.fDisplayTime = fRewardIconTime * 1.5f;
					QuestItemElement questItemElement2 = (QuestItemElement)TableContainer.GetTableData(29, 0, iQuestItemID);
					StringTableElement stringTableElement3 = (StringTableElement)TableContainer.GetTableData(29, 1, questItemElement2.m_iItemName);
					NpcTableElement npcTableElement2 = (NpcTableElement)TableContainer.GetTableData(10, 0, iMobType);
					StringTableElement stringTableElement4 = (StringTableElement)TableContainer.GetTableData(10, 1, npcTableElement2.m_iNpcName);
					string str2 = TextManager.GetStr("the %s did not have: %s.", stringTableElement4.m_strName, stringTableElement3.m_strName);
					rewardDisplay2.title = str2.ToUpper();
					QuestItemList.Add(rewardDisplay2);
					return;
				}
			}
		}
	}

	public void ShinyIcon(sP_FE2CL_REP_SHINY_PICKUP_SUCC succ)
	{
		SkillTableScript skillTableScript = (SkillTableScript)TableContainer.GetTable(12);
		RewardDisplay rewardDisplay = new RewardDisplay();
		rewardDisplay.title = skillTableScript.m_pSkillStringData[succ.iSkillID].m_strName;
		CnGuiChat.AddEventString(5, TextManager.GetStr("You receive <%s> from Coco's Egg", rewardDisplay.title));
		if (succ.eCSTB == 0)
		{
			SkillElement skillElement = skillTableScript.m_pSkillData[succ.iSkillID];
			IconElement pIconTable = skillTableScript.m_pSkillIconData[skillElement.m_iIcon];
			rewardDisplay.Icon = AvatarUtil.GetIconTexture(pIconTable);
			rewardDisplay.fDisplayTime = fRewardIconTime;
			ShinyBuffIcon.Add(rewardDisplay);
		}
		else
		{
			IconElement pIconTable2 = skillTableScript.m_pSkillIconData[skillTableScript.m_pSkillBuffData[succ.eCSTB].m_iBuffIcon];
			rewardDisplay.Icon = AvatarUtil.GetIconTexture(pIconTable2);
			rewardDisplay.fDisplayTime = fRewardIconTime;
			ShinyBuffIcon.Add(rewardDisplay);
		}
	}

	public void RewardItem(sItemReward item)
	{
		if (!cntutorialscript.bTutorial && item.eIL == 1 && item.sItem.iType == 9)
		{
			cnEvent cnEvent2 = new cnEvent(1, 1);
			cnEvent2[0] = 28;
			cnEvent2[1] = 0;
			cnEvent2[2] = (int)item.sItem.iID;
			Logger.Log("item.sitem.iid " + item.sItem.iID);
			cnEvent.SendEvent(cnEvent2);
			ChestItemElement chestItemElement = (ChestItemElement)cnEvent2[0];
			RewardDisplay rewardDisplay = new RewardDisplay();
			rewardDisplay.fDisplayTime = fRewardIconTime;
			rewardDisplay.iCount = 1;
			if (chestItemElement.m_iChestCheck == 0)
			{
				rewardDisplay.title = TextManager.GetStr("+1 C.R.A.T.E");
				CnGuiChat.AddEventString(5, TextManager.GetStr("You receive 1 C.R.A.T.E"));
				RewardCrate.Add(rewardDisplay);
			}
			else if (chestItemElement.m_iChestCheck == 1)
			{
				rewardDisplay.title = TextManager.GetStr("+1 E.G.G");
				CnGuiChat.AddEventString(5, TextManager.GetStr("You receive 1 E.G.G"));
				cnFirstUseSysManager.CheckCondition(68);
			}
		}
	}

	public void RewardFull()
	{
		if (!cntutorialscript.bTutorial)
		{
			fFullTimer = fRewardIconTime;
			bFullInven = true;
			CnGuiChat.AddEventString(5, TextManager.GetStr("Inventory Full") + ".");
		}
	}

	public void RewardFM(sP_FE2CL_REP_REWARD_ITEM reward)
	{
		if (!cntutorialscript.bTutorial)
		{
			Transform player = UserContainer.GetPlayer();
			cnOwnAvatarStatus cnOwnAvatarStatus2 = player.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			if (cnOwnAvatarStatus2.iBatteryNano < reward.m_iBatteryN)
			{
				RewardDisplay rewardDisplay = new RewardDisplay();
				rewardDisplay.fDisplayTime = fRewardIconTime;
				rewardDisplay.iCount = Mathf.Max(0, reward.m_iBatteryN - cnOwnAvatarStatus2.iBatteryNano);
				rewardDisplay.title = "+" + rewardDisplay.iCount + " " + TextManager.GetStr("POTIONS");
				RewardPotion.Add(rewardDisplay);
			}
			if (cnOwnAvatarStatus2.iBatteryWpn < reward.m_iBatteryW)
			{
				RewardDisplay rewardDisplay2 = new RewardDisplay();
				rewardDisplay2.fDisplayTime = fRewardIconTime;
				rewardDisplay2.iCount = Mathf.Max(0, reward.m_iBatteryW - cnOwnAvatarStatus2.iBatteryWpn);
				rewardDisplay2.title = "+" + rewardDisplay2.iCount + " " + TextManager.GetStr("BOOSTS");
				RewardBoost.Add(rewardDisplay2);
			}
			if (iCurFM > ownstatus.iFusionMatter)
			{
				iCurFM = ownstatus.iFusionMatter;
			}
			if (iCurTaros > ownstatus.iTaros)
			{
				iCurTaros = ownstatus.iTaros;
			}
			iTargetFM = reward.m_iFusionMatter;
			iTargetTaros = reward.m_iCandy;
			if (ownstatus.iTaros < iTargetTaros)
			{
				CnGuiChat.AddEventString(5, TextManager.GetStr("You earned %s Taros for a total %s taros.", (iTargetTaros - ownstatus.iTaros).ToString(), iTargetTaros.ToString()));
				SoundUtil.Playsound("Taros");
				fTaros_Timer = 2f;
			}
			if (ownstatus.iFusionMatter < iTargetFM)
			{
				CnGuiChat.AddEventString(5, TextManager.GetStr("You collected %s Fusion Matter for a total %s Fusion Matter.", (iTargetFM - ownstatus.iFusionMatter).ToString(), iTargetFM.ToString()));
				SoundUtil.Playsound("FusionMatter");
				fFM_Timer = 2f;
			}
		}
	}

	public void ReceiveNewMapName(cnEvent myevent)
	{
		if (!cntutorialscript.bTutorial)
		{
			cnEvent cnEvent2 = new cnEvent(2, 2);
			cnEvent.SendEvent(cnEvent2);
			int num = (int)cnEvent2[0];
			if (num == 5 || cnEvent2.GetCount() > 1)
			{
				bRenderName = true;
				mapName = (string)myevent[0];
				fStartTime = Time.time;
				iMovetype = UnityEngine.Random.Range(0, 8);
			}
		}
	}

	public void OnOwnGUI()
	{
		if (cnSystemMessageManager.IsSysPopUp())
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		float num = 0f;
		if (localized.quickSlot == eQuickSlot.eQuick)
		{
			num = 40f;
		}
		GUI.depth = 12;
		GUI.skin = pMenuSkin;
		Color white = Color.white;
		if (Event.current.type != EventType.Repaint)
		{
			return;
		}
		if (RewardCrate.Count > 0)
		{
			Rect rect = new Rect(0f, 0f, CrateTexture.width, CrateTexture.height);
			RewardDisplay rewardDisplay = (RewardDisplay)RewardCrate[0];
			Rect position = rect;
			float num2 = rewardDisplay.fDisplayTime / fRewardIconTime;
			float num3 = 2f - num2;
			position.x = Screen.width / 2 - 150 - 75;
			if (rewardDisplay.fDisplayTime > 0f)
			{
				position.y = Mathf.Abs(Mathf.Sin((float)Math.PI / 2f + (float)Math.PI * num3 * num3 * num3)) * num2 * num2 * (170f + num);
			}
			else
			{
				position.y = 0f;
				white.a = Mathf.Min(1f, (1f + rewardDisplay.fDisplayTime / fRewardIconTime) * 2f);
			}
			GUI.color = white;
			position.y += (float)Screen.height - (170f + num);
			GUI.BeginGroup(position);
			GUI.Label(rect, CrateTexture);
			GUI.color = Color.black;
			Rect position2 = new Rect(1f, 111f, rect.width, 30f);
			GUI.Label(position2, rewardDisplay.title, MenuCenterBox3);
			GUI.color = Color.white;
			Rect position3 = new Rect(0f, 110f, rect.width, 30f);
			GUI.Label(position3, rewardDisplay.title, MenuCenterBox3);
			GUI.EndGroup();
		}
		else if (bFullInven)
		{
			Rect rect2 = new Rect(0f, 0f, CrateTexture.width, CrateTexture.height);
			Rect position4 = rect2;
			float num4 = fFullTimer / fRewardIconTime;
			float num5 = 2f - num4;
			position4.x = Screen.width / 2 - 150 - 75;
			if (fFullTimer > 0f)
			{
				position4.y = Mathf.Abs(Mathf.Sin((float)Math.PI / 2f + (float)Math.PI * num5 * num5 * num5)) * num4 * num4 * (170f + num);
			}
			else
			{
				position4.y = 0f;
			}
			GUI.color = Color.white;
			position4.y += (float)Screen.height - (170f + num);
			GUI.BeginGroup(position4);
			GUI.Label(rect2, CrateTexture);
			Rect position5 = new Rect(rect2.width / 2f - (float)(FullInvenTex.width / 2) - 5f, rect2.height / 2f - (float)(FullInvenTex.height / 2) + 15f, FullInvenTex.width, FullInvenTex.height);
			GUI.Label(position5, FullInvenTex);
			GUI.EndGroup();
		}
		if (RewardPotion.Count > 0)
		{
			Rect rect3 = new Rect(0f, 0f, PotionTexture.width, PotionTexture.height);
			RewardDisplay rewardDisplay2 = (RewardDisplay)RewardPotion[0];
			Rect position6 = rect3;
			float num6 = rewardDisplay2.fDisplayTime / fRewardIconTime;
			float num7 = 2f - num6;
			position6.x = Screen.width / 2 - 75;
			if (rewardDisplay2.fDisplayTime > 0f)
			{
				position6.y = Mathf.Abs(Mathf.Sin((float)Math.PI / 2f + (float)Math.PI * num7 * num7 * num7)) * num6 * num6 * (170f + num);
			}
			else
			{
				position6.y = 0f;
				white.a = Mathf.Min(1f, (1f + rewardDisplay2.fDisplayTime / fRewardIconTime) * 2f);
			}
			GUI.color = white;
			position6.y += (float)Screen.height - (170f + num);
			GUI.BeginGroup(position6);
			GUI.Label(rect3, PotionTexture);
			GUI.color = Color.black;
			Rect position7 = new Rect(1f, 111f, rect3.width, 30f);
			GUI.Label(position7, rewardDisplay2.title, GUI.skin.GetStyle("centerbox3"));
			GUI.color = Color.white;
			Rect position8 = new Rect(0f, 110f, rect3.width, 30f);
			GUI.Label(position8, rewardDisplay2.title, GUI.skin.GetStyle("centerbox3"));
			GUI.EndGroup();
		}
		if (RewardBoost.Count > 0)
		{
			Rect rect4 = new Rect(0f, 0f, BoostTexture.width, BoostTexture.height);
			RewardDisplay rewardDisplay3 = (RewardDisplay)RewardBoost[0];
			Rect position9 = rect4;
			float num8 = rewardDisplay3.fDisplayTime / fRewardIconTime;
			float num9 = 2f - num8;
			position9.x = Screen.width / 2 + 75;
			if (rewardDisplay3.fDisplayTime > 0f)
			{
				position9.y = Mathf.Abs(Mathf.Sin((float)Math.PI / 2f + (float)Math.PI * num9 * num9 * num9)) * num8 * num8 * (170f + num);
			}
			else
			{
				position9.y = 0f;
				white.a = Mathf.Min(1f, (1f + rewardDisplay3.fDisplayTime / fRewardIconTime) * 2f);
			}
			GUI.color = white;
			position9.y += (float)Screen.height - (170f + num);
			GUI.BeginGroup(position9);
			GUI.Label(rect4, BoostTexture);
			GUI.color = Color.black;
			Rect position10 = new Rect(1f, 111f, rect4.width, 30f);
			GUI.Label(position10, rewardDisplay3.title, MenuCenterBox3);
			GUI.color = Color.white;
			Rect position11 = new Rect(0f, 110f, rect4.width, 30f);
			GUI.Label(position11, rewardDisplay3.title, MenuCenterBox3);
			GUI.EndGroup();
		}
		if (ShinyBuffIcon.Count > 0)
		{
			Rect rect5 = new Rect(0f, 0f, ShinyTexture.width, ShinyTexture.height);
			RewardDisplay rewardDisplay4 = (RewardDisplay)ShinyBuffIcon[0];
			Rect position12 = rect5;
			float num10 = rewardDisplay4.fDisplayTime / fRewardIconTime;
			float num11 = 2f - num10;
			position12.x = Screen.width / 2 - ShinyTexture.width / 2;
			if (rewardDisplay4.fDisplayTime > 0f)
			{
				position12.y = Mathf.Abs(Mathf.Sin((float)Math.PI / 2f + (float)Math.PI * num11 * num11 * num11)) * num10 * num10 * (position12.height + num);
			}
			else
			{
				position12.y = 0f;
				white.a = Mathf.Min(1f, (1f + rewardDisplay4.fDisplayTime / fRewardIconTime) * 2f);
			}
			GUI.color = white;
			position12.y += (float)Screen.height - (position12.height + num);
			GUI.BeginGroup(position12);
			GUI.Label(rect5, ShinyTexture);
			if ((bool)rewardDisplay4.Icon)
			{
				Rect position13 = new Rect(71f, 72f, 22f, 22f);
				GUI.Label(position13, rewardDisplay4.Icon);
			}
			GUI.color = Color.black;
			Rect position14 = new Rect(1f, position12.height - 25f + 1f, rect5.width, 25f);
			GUI.Label(position14, rewardDisplay4.title, MenuCenterBox3);
			GUI.color = Color.white;
			Rect position15 = new Rect(0f, position12.height - 25f, rect5.width, 25f);
			GUI.Label(position15, rewardDisplay4.title, MenuCenterBox3);
			GUI.EndGroup();
		}
		if (QuestItemList.Count > 0)
		{
			RewardDisplay rewardDisplay5 = (RewardDisplay)QuestItemList[0];
			if (rewardDisplay5.iCount > 0)
			{
				Rect rect6 = new Rect(0f, 0f, rewardDisplay5.title.Length * 16 + 20, 40f);
				Color color = new Color(166f / 255f, 176f / 255f, 1f);
				rect6.x = Screen.width / 2 - rewardDisplay5.title.Length * 8;
				rect6.y = (float)Screen.height * 0.25f;
				if (rewardDisplay5.fDisplayTime < 1f)
				{
					float num12 = 1f - rewardDisplay5.fDisplayTime;
					color.a = rewardDisplay5.fDisplayTime;
					rect6.x += 100f * num12;
					rect6.y += (280f - (float)Screen.height * 0.25f) * num12;
				}
				Rect position16 = rect6;
				position16.x++;
				position16.y++;
				Color color2 = new Color(0f, 0f, 0f, color.a);
				GUI.color = color2;
				GUI.Label(position16, rewardDisplay5.title, MenuBigFont16);
				GUI.color = color;
				GUI.Label(rect6, rewardDisplay5.title, MenuBigFont16);
			}
			else
			{
				Rect rect7 = new Rect(0f, 0f, rewardDisplay5.title.Length * 16 + 20, 40f);
				Color color3 = new Color(234f / 255f, 52f / 255f, 36f / 255f);
				rect7.x = (float)Screen.width * 0.5f - (float)(rewardDisplay5.title.Length * 8);
				rect7.y = (float)Screen.height * 0.25f;
				if (rewardDisplay5.fDisplayTime < 1f)
				{
					float num13 = 1f - rewardDisplay5.fDisplayTime;
					color3.a = rewardDisplay5.fDisplayTime;
					rect7.y += 150f * num13;
				}
				Rect position17 = rect7;
				position17.x++;
				position17.y++;
				Color color4 = new Color(0f, 0f, 0f, color3.a);
				GUI.color = color4;
				GUI.Label(position17, rewardDisplay5.title, MenuBigFont16);
				GUI.color = color3;
				GUI.Label(rect7, rewardDisplay5.title, MenuBigFont16);
			}
		}
		if (iCurFM != iTargetFM || fFM_Timer > 0f)
		{
			Color white2 = Color.white;
			if (fFM_Timer < 1f)
			{
				white2.a = fFM_Timer;
			}
			GUI.color = white2;
			Rect position18 = new Rect(0f, 0f, 172f, 63f);
			position18.x = Screen.width / 2 - 172;
			position18.y = (float)(Screen.height - 63) - num;
			GUI.BeginGroup(position18);
			Rect position19 = new Rect(0f, 0f, 172f, 63f);
			GUI.Label(position19, FMTexture);
			int num14 = iCurFM;
			int num15 = 100000000;
			for (int i = 0; i < 9; i++)
			{
				int num16 = num14 / num15;
				if (localized.local == eLocal.US)
				{
					Rect position20 = new Rect(6 + 12 * i, 31f, 10f, 20f);
					GUI.Label(position20, num16.ToString(), MenuCenterBox3);
				}
				else
				{
					Rect position21 = new Rect(5 + 12 * i, 31f, 10f, 20f);
					GUI.Label(position21, num16.ToString(), MenuCenterBox3);
				}
				num14 -= num16 * num15;
				num15 /= 10;
			}
			GUI.EndGroup();
		}
		if (iCurTaros != iTargetTaros || fTaros_Timer > 0f)
		{
			Color white3 = Color.white;
			if (fFM_Timer < 1f)
			{
				white3.a = fTaros_Timer;
			}
			GUI.color = white3;
			Rect position22 = new Rect(0f, 0f, 170f, 64f);
			position22.x = Screen.width / 2;
			position22.y = (float)(Screen.height - 64) - num;
			GUI.BeginGroup(position22);
			Rect position23 = new Rect(0f, 0f, 170f, 64f);
			GUI.Label(position23, TarosTexture);
			int num17 = iCurTaros;
			int num18 = 100000000;
			for (int j = 0; j < 9; j++)
			{
				int num19 = num17 / num18;
				if (localized.local == eLocal.US)
				{
					Rect position24 = new Rect(6 + 12 * j, 31f, 10f, 20f);
					GUI.Label(position24, num19.ToString(), MenuCenterBox3);
				}
				else
				{
					Rect position25 = new Rect(5 + 12 * j, 31f, 10f, 20f);
					GUI.Label(position25, num19.ToString(), MenuCenterBox3);
				}
				num17 -= num19 * num18;
				num18 /= 10;
			}
			GUI.EndGroup();
		}
		if (bRenderName)
		{
			Rect rect8 = new Rect(0f, 0f, mapName.Length * 16 + 20, 40f);
			float num20 = (Time.time - fStartTime) / fMaxtime;
			num20 += Mathf.Sin(num20 * 2f * 3.14f) * 0.1f;
			white = Color.white;
			white.a = Mathf.Min(1f, (1f - num20) * 2f);
			iMovetype = 2;
			switch (iMovetype)
			{
			case 0:
				rect8.x = (num20 + Mathf.Sin(num20 * 2f * 3.14f) * 0.15f) * (float)Screen.width - (float)(mapName.Length * 8);
				rect8.y = (float)Screen.height * 0.25f;
				break;
			case 1:
				rect8.x = (1f - (num20 + Mathf.Sin(num20 * 2f * 3.14f) * 0.15f)) * (float)Screen.width - (float)(mapName.Length * 8);
				rect8.y = (float)Screen.height * 0.25f;
				break;
			case 2:
				rect8.x = (float)Screen.width * 0.5f - (float)(mapName.Length * 8);
				rect8.y = (num20 + Mathf.Sin(num20 * 2f * 3.14f) * 0.15f) * (float)Screen.height;
				break;
			case 3:
				rect8.x = (float)Screen.width * 0.5f - (float)(mapName.Length * 8);
				rect8.y = (1f - (num20 + Mathf.Sin(num20 * 2f * 3.14f) * 0.15f)) * (float)Screen.height;
				break;
			case 4:
				rect8.x = (num20 + Mathf.Sin(num20 * 2f * 3.14f) * 0.15f) * (float)Screen.width - (float)(mapName.Length * 8);
				rect8.y = (0.25f + Mathf.Sin(num20 * 6f * 3.14f) * Mathf.Abs(Mathf.Cos(num20 * 3.14f)) * 0.1f) * (float)Screen.height;
				break;
			case 5:
				rect8.x = (1f - (num20 + Mathf.Sin(num20 * 2f * 3.14f) * 0.15f)) * (float)Screen.width - (float)(mapName.Length * 8);
				rect8.y = (0.25f + Mathf.Sin(num20 * 6f * 3.14f) * Mathf.Abs(Mathf.Cos(num20 * 3.14f)) * 0.1f) * (float)Screen.height;
				break;
			case 6:
				rect8.x = (0.5f + Mathf.Sin(num20 * 6f * 3.14f) * Mathf.Abs(Mathf.Cos(num20 * 3.14f)) * 0.1f) * (float)Screen.width - (float)(mapName.Length * 8);
				rect8.y = (num20 + Mathf.Sin(num20 * 2f * 3.14f) * 0.15f) * (float)Screen.height;
				break;
			case 7:
				rect8.x = (0.5f + Mathf.Sin(num20 * 6f * 3.14f) * Mathf.Abs(Mathf.Cos(num20 * 3.14f)) * 0.1f) * (float)Screen.width - (float)(mapName.Length * 8);
				rect8.y = (1f - (num20 + Mathf.Sin(num20 * 2f * 3.14f) * 0.15f)) * (float)Screen.height;
				break;
			}
			Rect position26 = rect8;
			position26.x++;
			position26.y++;
			Color color5 = new Color(0f, 0f, 0f, white.a);
			GUI.color = color5;
			GUI.Label(position26, mapName, MenuBigFont16);
			GUI.color = white;
			GUI.Label(rect8, mapName, MenuBigFont16);
		}
	}
}

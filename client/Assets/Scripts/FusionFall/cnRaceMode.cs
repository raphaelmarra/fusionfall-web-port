using System.Globalization;
using System.Runtime.InteropServices;
using UnityEngine;

public class cnRaceMode : MonoBehaviour
{
	public enum Type
	{
		StartEcom,
		EndEcom,
		FailEcom,
		RankEcom,
		Max
	}

	private class RaceScore
	{
		public int iEpRaceTime;

		public int iEpRewardFusionMatter;

		public int iEpRing;

		public int iEpScore;

		public int iEpRank;

		public sItemBase rewarditem;
	}

	public enum FuncType
	{
		InitMode,
		ReceivePacket,
		Max
	}

	public delegate void ManagerFunc(cnEvent myevent);

	private RaceScore endScore = new RaceScore();

	public Rect StartWindowRect;

	public Rect StartButton;

	public Rect RankingRect;

	public Rect EndWindowRect;

	public Rect ResultRect;

	public Rect OkButton;

	private Status npcStatus;

	public static string OwnName = "RaceMode";

	private ManagerFunc[] arrayCallFunc;

	public GUISkin pMenuSkin;

	public Type EcomType;

	private bool bSend;

	private bool bCursor;

	private bool bInvenFull;

	public Texture BlackTextue;

	public Texture fmIcon;

	private cnOwnAvatarStatus owstatus;

	private GUIStyle backStyle;

	private GUIStyle backStarStyle;

	private GUIStyle StarStyle;

	private GUIStyle font1Style;

	private GUIStyle font2Style;

	private GUIStyle font3Style;

	private GUIStyle fontSmall;

	private GUIStyle bar;

	public Rect starRect;

	public Rect perfectRect;

	public Rect mybestRect;

	public Rect timeRect;

	public Rect timeDataRect;

	public Rect timePoosRect;

	public Rect timeScoreRect;

	public Rect timebestRect;

	public Rect timebestDataRect;

	public Rect timebestPoosRect;

	public Rect timebestScoreRect;

	public Rect allRect;

	public Rect allDataRect;

	public Rect rewardRect;

	public Rect itemBarRect;

	public Rect itemRect;

	public Rect ependButRect;

	public cnRaceMode()
	{
		ref Rect startWindowRect = ref StartWindowRect;
		startWindowRect = new Rect(0f, 0f, 800f, 600f);
		StartWindowRect = StartWindowRect;
		ref Rect startButton = ref StartButton;
		startButton = new Rect(50f, 560f, 200f, 30f);
		StartButton = StartButton;
		ref Rect rankingRect = ref RankingRect;
		rankingRect = new Rect(10f, 10f, 780f, 500f);
		RankingRect = RankingRect;
		ref Rect endWindowRect = ref EndWindowRect;
		endWindowRect = new Rect(0f, 0f, 398f, 434f);
		EndWindowRect = EndWindowRect;
		ref Rect resultRect = ref ResultRect;
		resultRect = new Rect(10f, 10f, 480f, 240f);
		ResultRect = ResultRect;
		ref Rect okButton = ref OkButton;
		okButton = new Rect(300f, 260f, 100f, 30f);
		OkButton = OkButton;
		arrayCallFunc = new ManagerFunc[2];
		ref Rect reference = ref starRect;
		reference = new Rect(158f, 14f, 19f, 17f);
		starRect = starRect;
		ref Rect reference2 = ref perfectRect;
		reference2 = new Rect(202f, 14f, 120f, 20f);
		perfectRect = perfectRect;
		ref Rect reference3 = ref mybestRect;
		reference3 = new Rect(205f, 50f, 100f, 10f);
		mybestRect = mybestRect;
		ref Rect reference4 = ref timeRect;
		reference4 = new Rect(20f, 83f, 62f, 12f);
		timeRect = timeRect;
		ref Rect reference5 = ref timeDataRect;
		reference5 = new Rect(100f, 78f, 65f, 16f);
		timeDataRect = timeDataRect;
		ref Rect reference6 = ref timePoosRect;
		reference6 = new Rect(100f, 98f, 65f, 16f);
		timePoosRect = timePoosRect;
		ref Rect reference7 = ref timeScoreRect;
		reference7 = new Rect(100f, 128f, 80f, 16f);
		timeScoreRect = timeScoreRect;
		ref Rect reference8 = ref timebestRect;
		reference8 = new Rect(210f, 70f, 62f, 12f);
		timebestRect = timebestRect;
		ref Rect reference9 = ref timebestDataRect;
		reference9 = new Rect(295f, 65f, 65f, 16f);
		timebestDataRect = timebestDataRect;
		ref Rect reference10 = ref timebestPoosRect;
		reference10 = new Rect(295f, 85f, 65f, 16f);
		timebestPoosRect = timebestPoosRect;
		ref Rect reference11 = ref timebestScoreRect;
		reference11 = new Rect(295f, 117f, 80f, 16f);
		timebestScoreRect = timebestScoreRect;
		ref Rect reference12 = ref allRect;
		reference12 = new Rect(224f, 146f, 135f, 20f);
		allRect = allRect;
		ref Rect reference13 = ref allDataRect;
		reference13 = new Rect(224f, 166f, 135f, 20f);
		allDataRect = allDataRect;
		ref Rect reference14 = ref rewardRect;
		reference14 = new Rect(10f, 195f, 80f, 20f);
		rewardRect = rewardRect;
		ref Rect reference15 = ref itemBarRect;
		reference15 = new Rect(13f, 216f, 367f, 76f);
		itemBarRect = itemBarRect;
		ref Rect reference16 = ref itemRect;
		reference16 = new Rect(20f, 224f, 62f, 62f);
		itemRect = itemRect;
		ref Rect reference17 = ref ependButRect;
		reference17 = new Rect(230f, 393f, 154f, 26f);
		ependButRect = ependButRect;
		base._002Ector();
	}

	private void Awake()
	{
		transform.name = OwnName;
		arrayCallFunc[0] = InitMode;
		arrayCallFunc[1] = ReceivePacket;
	}

	private void Start()
	{
		backStyle = pMenuSkin.GetStyle("EndRaceBack");
		backStarStyle = pMenuSkin.GetStyle("StarBack");
		StarStyle = pMenuSkin.GetStyle("Star");
		font1Style = pMenuSkin.GetStyle("font1");
		font2Style = pMenuSkin.GetStyle("font2");
		font3Style = pMenuSkin.GetStyle("font3");
		fontSmall = pMenuSkin.GetStyle("SmallFont");
		bar = pMenuSkin.GetStyle("bar");
	}

	private void Update()
	{
		if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Esc) && !bSend && !cnSystemMessageManager.IsSysPopUp())
		{
			cnEvent cnEvent2 = new cnEvent(2, 24);
			cnEvent.SendEvent(cnEvent2);
			if (cnEvent2.iReturn == 1)
			{
				EndMode();
			}
		}
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
	}

	public void ReceivePacket(cnEvent myevent)
	{
		csSocketData csSocketData2 = (csSocketData)myevent[0];
		if (csSocketData2 == null)
		{
			return;
		}
		switch (csSocketData2.GetPacketType())
		{
		case 822083748u:
		case 822083749u:
			Send(send: false);
			myevent.iReturn = 1;
			SoundUtil.Playsound("RaceStart");
			DeleteStartECom();
			MakeEndECom();
			EndMode();
			if ((bool)npcStatus)
			{
				NpcMoveController npcMoveController = npcStatus.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
				if ((bool)npcMoveController && npcMoveController.pStringTable != null)
				{
					AvatarUtil.CallVoicePlay(npcStatus.transform, npcMoveController.pStringTable.m_strComment2, eVoice.RaceStart);
				}
			}
			break;
		case 822083752u:
		case 822083753u:
			Send(send: false);
			myevent.iReturn = 1;
			DeleteEndECom();
			MakeStrtECom();
			EndMode();
			break;
		case 822083750u:
		{
			sP_FE2CL_REP_EP_RACE_END_SUCC structT2 = csSocketData2.GetStructT<sP_FE2CL_REP_EP_RACE_END_SUCC>(0);
			Send(send: false);
			myevent.iReturn = 1;
			endScore.iEpRaceTime = structT2.iEPRaceTime;
			endScore.iEpRewardFusionMatter = structT2.iEPRewardFM;
			endScore.iEpRing = structT2.iEPRingCnt;
			endScore.iEpScore = structT2.iEPScore;
			endScore.iEpRank = structT2.iEPRank;
			endScore.rewarditem = structT2.RewardItem.sItem;
			DeleteEndECom();
			MakeStrtECom();
			SoundUtil.Playsound("RaceFinish");
			if (owstatus.iFatigureLevel != structT2.iFatigue_Level && structT2.iFatigue_Level == 2)
			{
				cnGUINanocom.SendMessageBox(gameObject, 730, "Warning: your NanoCom is low on energy. You will begin to collect less Fusion Matter and fewer Taros. Take d break from playing to recharge your NanoCom.", 9, (object)null, "", "", (string[])null);
			}
			if (owstatus.iFatigureValue > 0 && structT2.iFatigue == 0)
			{
				cnGUINanocom.SendMessageBox(gameObject, 730, "Warning: your NanoCom is about to lose its charge. You will no longer be able to collect Fusion Matter and Taros. Take abreak from playing to recharge your NanoCom.", 9, (object)null, "", "", (string[])null);
			}
			owstatus.iFatigureLevel = structT2.iFatigue_Level;
			owstatus.iFatigureValue = structT2.iFatigue;
			owstatus.iFusionMatter = structT2.iFusionMatter;
			if (owstatus.iFatigureLevel == 2)
			{
				cnFirstUseSysManager.CheckCondition(13);
			}
			owstatus.iEpTopRecord_Rank = structT2.iEPTopRank;
			owstatus.iEpTopRecord_RingCount = structT2.iEPTopRingCount;
			owstatus.iEpTopRecord_Score = structT2.iEPTopScore;
			owstatus.iEpTopRecord_Time = structT2.iEPTopTime;
			if (structT2.RewardItem.eIL != 4)
			{
				cnEvent cnEvent2 = new cnEvent(5, 16, 2);
				cnEvent2[0] = structT2.RewardItem.eIL;
				cnEvent2[1] = 0;
				cnEvent2[2] = structT2.RewardItem.iSlotNum;
				cnEvent2[3] = structT2.RewardItem.sItem;
				if (structT2.RewardItem.iSlotNum >= 0)
				{
					cnEvent.SendEvent(cnEvent2);
					cnEvent2 = new cnEvent(11, 2);
					cnEvent.SendEvent(cnEvent2);
				}
				cnFirstUseSysManager.CheckCondition(2);
			}
			break;
		}
		case 822083751u:
			Send(send: false);
			myevent.iReturn = 1;
			break;
		case 822083791u:
		{
			sP_FE2CL_PC_INVEN_FULL_MSG structT = csSocketData2.GetStructT<sP_FE2CL_PC_INVEN_FULL_MSG>(0);
			int num = 12;
			if (structT.iType == 1)
			{
				num = 88;
			}
			bInvenFull = true;
			break;
		}
		}
	}

	private void DeleteEndECom()
	{
		cnEvent cnEvent2 = new cnEvent(4, 13);
		cnEvent2[0] = 14;
		cnEvent.SendEvent(cnEvent2);
	}

	private void MakeEndECom()
	{
		cnEvent cnEvent2 = new cnEvent(4, 12);
		cnEvent2[0] = 14;
		cnEvent.SendEvent(cnEvent2);
	}

	private void DeleteStartECom()
	{
		cnEvent cnEvent2 = new cnEvent(4, 13);
		cnEvent2[0] = 13;
		cnEvent.SendEvent(cnEvent2);
	}

	private void MakeStrtECom()
	{
		cnEvent cnEvent2 = new cnEvent(4, 12);
		cnEvent2[0] = 13;
		cnEvent.SendEvent(cnEvent2);
	}

	private void InitMode(cnEvent myevent)
	{
		Transform player = UserContainer.GetPlayer();
		owstatus = player.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		EcomType = (Type)myevent[0];
		Send(send: false);
		bCursor = Screen.lockCursor;
		if (myevent[1] != null)
		{
			Transform transform = (Transform)myevent[1];
			if ((bool)transform)
			{
				npcStatus = transform.GetComponent(typeof(Status)) as Status;
			}
		}
		if (EcomType == Type.EndEcom)
		{
			bInvenFull = false;
			if (!owstatus.bRingRace)
			{
				EndMode();
				return;
			}
			endScore = new RaceScore();
			EndRace();
		}
		if (EcomType == Type.FailEcom)
		{
			cnAvatarThirdPersonMove cnAvatarThirdPersonMove2 = player.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
			cnAvatarThirdPersonMove2.bEnableSendPacket = false;
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 159, "StartRace", "", (string[])null);
		}
		if (EcomType == Type.StartEcom)
		{
			cnOwnAvatarStatus cnOwnAvatarStatus2 = player.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			if (cnOwnAvatarStatus2.bRingRace)
			{
				StartRace();
			}
			else
			{
				StartRace();
			}
		}
		Screen.lockCursor = false;
	}

	private void EndMode()
	{
		cnPlayerCamera cnPlayerCamera2 = Camera.main.GetComponent(typeof(cnPlayerCamera)) as cnPlayerCamera;
		cnPlayerCamera2.EndSubTarget();
		Screen.lockCursor = bCursor;
		cnEvent sendevent = new cnEvent(2, 1);
		cnEvent.SendEvent(sendevent);
	}

	private void OnGUI()
	{
		if (EcomType != Type.StartEcom)
		{
			if (cnSystemMessageManager.IsSysPopUp() || bSend)
			{
				GUI.enabled = false;
			}
			else
			{
				GUI.enabled = true;
			}
			GUI.depth = 12;
			GUI.skin = pMenuSkin;
			if (EcomType == Type.StartEcom)
			{
				OnStartGUI();
			}
			else if (EcomType == Type.EndEcom)
			{
				OnEndGUI();
			}
		}
	}

	private void StartRace()
	{
		Transform player = UserContainer.GetPlayer();
		cnOwnAvatarStatus cnOwnAvatarStatus2 = player.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		if (!cnOwnAvatarStatus2.bRingRace)
		{
			cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_EP_RACE_START
			{
				iEPRaceMode = 1,
				iEPTicketItemSlotNum = 0,
				iStartEcomID = npcStatus.iID
			}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_EP_RACE_START)), iPackID: 318767195);
		}
		else
		{
			sP_CL2FE_REQ_EP_RACE_CANCEL sP_CL2FE_REQ_EP_RACE_CANCEL2 = default;
			if ((bool)npcStatus)
			{
				sP_CL2FE_REQ_EP_RACE_CANCEL2.iStartEcomID = npcStatus.iID;
			}
			else
			{
				sP_CL2FE_REQ_EP_RACE_CANCEL2.iStartEcomID = 0;
			}
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_EP_RACE_CANCEL)), 318767197, sP_CL2FE_REQ_EP_RACE_CANCEL2);
		}
		Send(send: true);
	}

	private void EndRace()
	{
		Send(send: true);
		cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_EP_RACE_END
		{
			iEndEcomID = npcStatus.iID,
			iEPTicketItemSlotNum = 0
		}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_EP_RACE_END)), iPackID: 318767196);
	}

	private void OnStartGUI()
	{
		Rect startWindowRect = StartWindowRect;
		startWindowRect.x = ((float)Screen.width - startWindowRect.width) / 2f;
		startWindowRect.y = ((float)Screen.height - startWindowRect.height) / 2f;
		GUI.BeginGroup(startWindowRect);
		GUI.Box(StartWindowRect, "");
		startWindowRect = StartWindowRect;
		startWindowRect.x = startWindowRect.width - 40f;
		startWindowRect.width = 30f;
		startWindowRect.height = 30f;
		startWindowRect.y = 10f;
		if (GUI.Button(startWindowRect, "X"))
		{
			SoundUtil.ButtonSound();
			EndMode();
		}
		GUI.BeginGroup(RankingRect);
		Rect position = new Rect(0f, 0f, 700f, 20f);
		GUI.Label(position, TextManager.GetStr("Rank"));
		GUI.EndGroup();
		if (GUI.Button(StartButton, TextManager.GetStr("Start")))
		{
			StartRace();
		}
		GUI.EndGroup();
	}

	private void OnEndGUI()
	{
		Rect position = new Rect(0f, 0f, Screen.width, ((float)Screen.height - EndWindowRect.height) / 2f);
		GUI.DrawTexture(position, BlackTextue);
		Rect position2 = new Rect(0f, (float)Screen.height - ((float)Screen.height - EndWindowRect.height) / 2f, Screen.width, ((float)Screen.height - EndWindowRect.height) / 2f);
		GUI.DrawTexture(position2, BlackTextue);
		Rect endWindowRect = EndWindowRect;
		endWindowRect.x = (float)Screen.width - EndWindowRect.width;
		endWindowRect.y = ((float)Screen.height - endWindowRect.height) / 2f;
		GUI.BeginGroup(endWindowRect, backStyle);
		Color color = GUI.color;
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent2[0] = 5;
		cnEvent.SendEvent(cnEvent2);
		InstanceTableScript instanceTableScript = (InstanceTableScript)cnEvent2[0];
		InstanceElement instanceElement = instanceTableScript.m_pInstanceData[owstatus.iEp_ID];
		if (instanceElement != null)
		{
			int num = 6 - endScore.iEpRank;
			for (int i = 0; i < 5; i++)
			{
				Rect position3 = new Rect(starRect.x - (float)(i * 22), starRect.y, starRect.width, starRect.height);
				GUI.Label(position3, "", backStarStyle);
			}
			for (int j = 0; j < num; j++)
			{
				Rect position4 = new Rect(starRect.x - (float)(j * 22), starRect.y, starRect.width, starRect.height);
				GUI.Label(position4, "", StarStyle);
			}
			Color color2 = new Color(0.8f, 1f, 1f);
			GUI.color = color2;
			if (num == 5)
			{
				GUI.Label(perfectRect, TextManager.GetStr("Genius") + "!", font3Style);
			}
			if (num == 4)
			{
				GUI.Label(perfectRect, TextManager.GetStr("Awesome") + "!", font3Style);
			}
			if (num == 3)
			{
				GUI.Label(perfectRect, TextManager.GetStr("Good"), font3Style);
			}
			if (num == 2)
			{
				GUI.Label(perfectRect, TextManager.GetStr("Not Bad"), font3Style);
			}
			if (num == 1)
			{
				GUI.Label(perfectRect, TextManager.GetStr("Bleh") + "!", font3Style);
			}
		}
		Color color3 = new Color(0.8f, 1f, 1f);
		GUI.color = color3;
		GUI.Label(timeRect, TextManager.GetStr("TIME"), font1Style);
		Rect position5 = new Rect(timeRect.x, timeRect.y + 20f, timeRect.width, timeRect.height);
		GUI.Label(position5, TextManager.GetStr("PODS"), font1Style);
		Rect position6 = new Rect(timeRect.x, timeRect.y + 50f, timeRect.width, timeRect.height);
		GUI.Label(position6, TextManager.GetStr("SCORE"), font1Style);
		Color color4 = new Color(1f, 1f, 0f);
		GUI.color = color4;
		int num2 = endScore.iEpRaceTime / 3600;
		int num3 = endScore.iEpRaceTime % 60;
		int num4 = endScore.iEpRaceTime / 60 % 60;
		string text = num2.ToString("0") + ":" + num4.ToString("00") + ":" + num3.ToString("00");
		GUI.Label(timeDataRect, text, fontSmall);
		GUI.Label(timePoosRect, endScore.iEpRing.ToString(), fontSmall);
		text = string.Format(CultureInfo.InvariantCulture.DateTimeFormat, "{0:N}", new object[1] { endScore.iEpScore });
		GUI.Label(timeScoreRect, text, fontSmall);
		Color color5 = new Color(0f, 0.2f, 0.4f);
		GUI.color = color5;
		GUI.Label(mybestRect, TextManager.GetStr("MY BEST RECORD"), pMenuSkin.GetStyle("font4"));
		Color color6 = new Color(0f, 0.8f, 1f);
		GUI.color = color6;
		GUI.Label(timebestRect, TextManager.GetStr("TIME"), font1Style);
		Rect position7 = new Rect(timebestRect.x, timebestRect.y + 20f, timebestRect.width, timebestRect.height);
		GUI.Label(position7, TextManager.GetStr("PODS"), font1Style);
		Rect position8 = new Rect(timebestRect.x, timebestRect.y + 50f, timebestRect.width, timebestRect.height);
		GUI.Label(position8, TextManager.GetStr("SCORE"), font1Style);
		Color color7 = new Color(0.8f, 1f, 1f);
		GUI.color = color7;
		num2 = owstatus.iEpTopRecord_Time / 3600;
		num3 = owstatus.iEpTopRecord_Time % 60;
		num4 = owstatus.iEpTopRecord_Time / 60 % 60;
		text = num2.ToString("0") + ":" + num4.ToString("00") + ":" + num3.ToString("00");
		GUI.Label(timebestDataRect, text, fontSmall);
		GUI.Label(timebestPoosRect, owstatus.iEpTopRecord_RingCount.ToString(), fontSmall);
		text = string.Format(CultureInfo.InvariantCulture.DateTimeFormat, "{0:N}", new object[1] { owstatus.iEpTopRecord_Score });
		GUI.Label(timebestScoreRect, text, fontSmall);
		Color color8 = new Color(0f, 0.2f, 0.4f);
		GUI.color = color8;
		GUI.Label(rewardRect, TextManager.GetStr("REWARD") + ":", font3Style);
		int num5 = 0;
		GUI.color = Color.white;
		Color color9 = new Color(0.8f, 1f, 1f);
		GUI.color = color9;
		if (endScore.rewarditem.iID > 0)
		{
			cnItemDisplayInfo cnItemDisplayInfo2 = new cnItemDisplayInfo();
			cnItemDisplayInfo2.SetData(endScore.rewarditem.iType, endScore.rewarditem.iID, endScore.rewarditem.iOpt);
			Rect position9 = new Rect(itemBarRect.x, itemBarRect.y + (float)(num5 * 85), itemBarRect.width, itemBarRect.height);
			GUI.Label(position9, "", bar);
			Rect position10 = new Rect(itemRect.x, itemRect.y + (float)(num5 * 85), itemRect.width, itemRect.height);
			GUI.Label(position10, cnItemDisplayInfo2.Icon);
			Rect position11 = new Rect(itemRect.x + 80f, itemRect.y + (float)(num5 * 85), 200f, 20f);
			GUI.Label(position11, cnItemDisplayInfo2.Name, font3Style);
			GUI.color = Color.yellow;
			if (endScore.rewarditem.iType < 7)
			{
				Rect position12 = new Rect(itemRect.x + 80f, itemRect.y + (float)(num5 * 85), 200f, 20f);
				GUI.Label(position12, TextManager.GetStr("LEVEL") + " " + cnItemDisplayInfo2.iLevel, font3Style);
			}
			if (bInvenFull)
			{
				GUI.color = Color.red;
				Rect position13 = new Rect(itemRect.x + 100f, itemRect.y + 30f, itemRect.width - 100f, 20f);
				GUI.Label(position13, TextManager.GetStr("INVENTORY FULL") + "!");
			}
			num5++;
		}
		Color color10 = new Color(0.8f, 1f, 1f);
		GUI.color = color10;
		Rect position14 = new Rect(itemBarRect.x, itemBarRect.y + (float)(num5 * 85), itemBarRect.width, itemBarRect.height);
		GUI.Label(position14, "", bar);
		Rect position15 = new Rect(itemRect.x, itemRect.y + (float)(num5 * 85), itemRect.width, itemRect.height);
		GUI.Label(position15, fmIcon);
		text = string.Format(CultureInfo.InvariantCulture.DateTimeFormat, "{0:N}\n" + TextManager.GetStr("FUSION MATTER"), new object[1] { endScore.iEpRewardFusionMatter });
		Rect position16 = new Rect(itemRect.x + 80f, itemRect.y + (float)(num5 * 85), 200f, 40f);
		GUI.Label(position16, text, font3Style);
		GUI.color = color;
		if (GUI.Button(ependButRect, TextManager.GetStr("ACCEPT")))
		{
			SoundUtil.ButtonSound();
			EndMode();
		}
		GUI.EndGroup();
	}

	private void OnFailGUI()
	{
		Rect endWindowRect = EndWindowRect;
		endWindowRect.x = ((float)Screen.width - endWindowRect.width) / 2f;
		endWindowRect.y = ((float)Screen.height - endWindowRect.height) / 2f;
		GUI.BeginGroup(endWindowRect);
		endWindowRect = EndWindowRect;
		endWindowRect.x = endWindowRect.width - 40f;
		endWindowRect.width = 30f;
		endWindowRect.height = 30f;
		endWindowRect.y = 10f;
		GUI.Box(EndWindowRect, "");
		GUI.BeginGroup(ResultRect);
		Rect position = new Rect(0f, 0f, 700f, 20f);
		GUI.Label(position, TextManager.GetStr("Race Fail"));
		Rect position2 = new Rect(0f, 30f, 350f, 10f);
		GUI.Label(position2, TextManager.GetStr("press [OK] and restart race."));
		GUI.EndGroup();
		if (GUI.Button(OkButton, TextManager.GetStr("OK")))
		{
			SoundUtil.ButtonSound();
			StartRace();
		}
		GUI.EndGroup();
	}

	private void Send(bool send)
	{
		bSend = send;
	}
}

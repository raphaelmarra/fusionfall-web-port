using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class cnMissionJournal : MonoBehaviour
{
	public enum FuncType
	{
		InitMode,
		ReceivePacket,
		Max
	}

	private class MissionJournalElement
	{
		public Texture pIcon;

		public Texture pGuideIcon;

		public string MissionName;

		public string MissionDescription;

		public cnMissionNode mission;
	}

	public delegate void ManagerFunc(cnEvent myevent);

	private ArrayList GuideArray = new ArrayList();

	private ArrayList NanoArray = new ArrayList();

	private ArrayList NormalArray = new ArrayList();

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[2];

	public Texture[] pMissionIcon = new Texture[7];

	public Texture[] GuideBannerTex = new Texture[7];

	public Texture SkillIconBack;

	private float fSlideTime;

	private bool bSlideFlag;

	private int sortedCompleteMissionCount;

	public bool bAcceptMode;

	public GUISkin pMenuSkin;

	public GUISkin pMenuRSkin;

	private MissionElement currentMission;

	private MissionElement finalMission;

	private RewardElement currentReward;

	private NpcTableElement MissionNpc;

	private NpcTableScript NpcTable;

	private MessageTableScript sysMessage;

	public Texture TarosIcon;

	public Texture FMIcon;

	private GameObject Nano;

	public Camera cmNano;

	private string MissionNpcName;

	public Texture NpcTexture;

	public Texture[] pRewardIcon = new Texture[4];

	public Texture[] pSelectRewadIcon = new Texture[4];

	public Texture NanoTexture;

	public Texture[] SkillTexture = new Texture[3];

	private string[] SkillName = new string[3];

	private string[] SkillTypeName = new string[3];

	private string[] SkillDescription = new string[3];

	private int iSendTaskID;

	private Texture backFillImage;

	private string[] RewardItemNames1 = new string[4];

	private string[] RewardItemNames2 = new string[4];

	private string NanoName;

	private string NanoAttrib;

	private string NanoDescription;

	private Transform pTarget;

	public eJournalMode CurrentMode;

	private MissionTableScript missionTableScript;

	private bool[] bReward1 = new bool[4];

	private bool[] bReward2 = new bool[4];

	public Rect WindowRect;

	public Rect LeftBox;

	public Rect RightBox;

	public Rect rectStatusLabel;

	private Rect rectOneLabel;

	private Rect rectGroupLabel;

	private Rect rectDefenseLabel;

	private bool bCursor;

	private bool[] bActiveMode;

	private int iSelectTab;

	public string OwnName;

	private bool bSendPacket;

	private bool bGuideExpand;

	private bool bNanoExpand;

	private bool bNormalExpand;

	private string Description;

	private string TaskDescription;

	private string MissionName;

	private string MissionDifficulty;

	private string NpcADongName;

	private cnMissionNode SelectMission;

	private Vector2 vSubScrollPos;

	private cnOwnAvatarStatus ownStatus;

	public Vector2 offerskipvec;

	public Rect rectactivedlg;

	public Rect rectactivebarrer;

	public Rect rectofferdlg;

	public Rect rectofferbarrer;

	public Rect rectenddlg;

	public Rect rectmissionbar;

	public Rect rectmissionname;

	public Rect rectmissionlavel;

	public Rect rectNpcBox;

	public Rect rectNpcicon;

	public Rect rectNpcName;

	public Rect rectNpcPos;

	public Rect rectmissionDet;

	public Rect rectmissionsub;

	public Rect rectrewards;

	public Rect rectrewardswin;

	public Rect rectrewarscrollbox;

	public Rect rectdelMissionBut;

	public Rect rectMakeCurBut;

	public Rect rectmynote;

	public Rect rectnotesub;

	public Rect rectendreward;

	public Rect rectendrewardwin;

	public Rect rectoffrewarwin;

	public Texture tarosIcon;

	public Texture fmIcon;

	private bool bPopMenu;

	private Vector2 SlidePivot;

	private float fAngle;

	private float fScale;

	private Vector2 pointReward;

	private Vector2 pointScroll;

	public Texture CurrentMissionTex;

	public Texture currectPointTex;

	private cnItemDisplayInfo rewardItem;

	private cnItemDisplayInfo equipItem;

	private cnItemDisplayInfo backupItem;

	public Texture PopupBackTexture;

	public Texture PopupSmallBack;

	public Texture equipTexture;

	public Rect ItemPopRect;

	public Rect ItemPopRectSmall;

	public Rect exitButtonRect;

	public Rect TitleRect;

	public Rect IconRect;

	public Rect NameRect;

	public Rect DescriptRect;

	public Rect InfoRect;

	public cnMissionJournal()
	{
		ref Rect windowRect = ref WindowRect;
		windowRect = new Rect(0f, 0f, 1036f, 654f);
		WindowRect = WindowRect;
		ref Rect leftBox = ref LeftBox;
		leftBox = new Rect(16f, 30f, 565f, 612f);
		LeftBox = LeftBox;
		ref Rect rightBox = ref RightBox;
		rightBox = new Rect(597f, 11f, 382f, 633f);
		RightBox = RightBox;
		ref Rect reference = ref rectStatusLabel;
		reference = new Rect(10f, 252f, 180f, 20f);
		rectStatusLabel = rectStatusLabel;
		ref Rect reference2 = ref rectOneLabel;
		reference2 = new Rect(26f, 233f, 80f, 20f);
		rectOneLabel = rectOneLabel;
		ref Rect reference3 = ref rectGroupLabel;
		reference3 = new Rect(115f, 233f, 80f, 20f);
		rectGroupLabel = rectGroupLabel;
		ref Rect reference4 = ref rectDefenseLabel;
		reference4 = new Rect(204f, 233f, 80f, 20f);
		rectDefenseLabel = rectDefenseLabel;
		bActiveMode = new bool[2];
		OwnName = "Journal";
		bGuideExpand = true;
		bNanoExpand = true;
		bNormalExpand = true;
		vSubScrollPos = Vector2.zero;
		ref Vector2 reference5 = ref offerskipvec;
		reference5 = new Vector2(0f, 10f);
		offerskipvec = offerskipvec;
		ref Rect reference6 = ref rectactivedlg;
		reference6 = new Rect(0f, 0f, 565f, 612f);
		rectactivedlg = rectactivedlg;
		ref Rect reference7 = ref rectactivebarrer;
		reference7 = new Rect(1f, 1f, 549f, 74f);
		rectactivebarrer = rectactivebarrer;
		ref Rect reference8 = ref rectofferdlg;
		reference8 = new Rect(0f, 0f, 566f, 636f);
		rectofferdlg = rectofferdlg;
		ref Rect reference9 = ref rectofferbarrer;
		reference9 = new Rect(1f, 10f, 549f, 74f);
		rectofferbarrer = rectofferbarrer;
		ref Rect reference10 = ref rectenddlg;
		reference10 = new Rect(0f, 0f, 565f, 612f);
		rectenddlg = rectenddlg;
		ref Rect reference11 = ref rectmissionbar;
		reference11 = new Rect(1f, 1f, 547f, 74f);
		rectmissionbar = rectmissionbar;
		ref Rect reference12 = ref rectmissionname;
		reference12 = new Rect(36f, 12f, 317f, 47f);
		rectmissionname = rectmissionname;
		ref Rect reference13 = ref rectmissionlavel;
		reference13 = new Rect(36f, 61f, 317f, 15f);
		rectmissionlavel = rectmissionlavel;
		ref Rect reference14 = ref rectNpcBox;
		reference14 = new Rect(14f, 92f, 68f, 68f);
		rectNpcBox = rectNpcBox;
		ref Rect reference15 = ref rectNpcicon;
		reference15 = new Rect(16f, 94f, 64f, 64f);
		rectNpcicon = rectNpcicon;
		ref Rect reference16 = ref rectNpcName;
		reference16 = new Rect(90f, 96f, 300f, 20f);
		rectNpcName = rectNpcName;
		ref Rect reference17 = ref rectNpcPos;
		reference17 = new Rect(90f, 112f, 300f, 20f);
		rectNpcPos = rectNpcPos;
		ref Rect reference18 = ref rectmissionDet;
		reference18 = new Rect(90f, 145f, 300f, 20f);
		rectmissionDet = rectmissionDet;
		ref Rect reference19 = ref rectmissionsub;
		reference19 = new Rect(50f, 164f, 475f, 100f);
		rectmissionsub = rectmissionsub;
		ref Rect reference20 = ref rectrewards;
		reference20 = new Rect(13f, 288f, 300f, 20f);
		rectrewards = rectrewards;
		ref Rect reference21 = ref rectrewardswin;
		reference21 = new Rect(12f, 315f, 577f, 245f);
		rectrewardswin = rectrewardswin;
		ref Rect reference22 = ref rectrewarscrollbox;
		reference22 = new Rect(0f, 0f, 577f, 245f);
		rectrewarscrollbox = rectrewarscrollbox;
		ref Rect reference23 = ref rectdelMissionBut;
		reference23 = new Rect(15f, 574f, 190f, 25f);
		rectdelMissionBut = rectdelMissionBut;
		ref Rect reference24 = ref rectMakeCurBut;
		reference24 = new Rect(312f, 574f, 243f, 25f);
		rectMakeCurBut = rectMakeCurBut;
		ref Rect reference25 = ref rectmynote;
		reference25 = new Rect(26f, 193f, 500f, 18f);
		rectmynote = rectmynote;
		ref Rect reference26 = ref rectnotesub;
		reference26 = new Rect(26f, 208f, 500f, 100f);
		rectnotesub = rectnotesub;
		ref Rect reference27 = ref rectendreward;
		reference27 = new Rect(13f, 337f, 300f, 20f);
		rectendreward = rectendreward;
		ref Rect reference28 = ref rectendrewardwin;
		reference28 = new Rect(12f, 355f, 577f, 245f);
		rectendrewardwin = rectendrewardwin;
		ref Rect reference29 = ref rectoffrewarwin;
		reference29 = new Rect(12f, 315f, 577f, 225f);
		rectoffrewarwin = rectoffrewarwin;
		rewardItem = new cnItemDisplayInfo();
		equipItem = new cnItemDisplayInfo();
		backupItem = new cnItemDisplayInfo();
		ref Rect itemPopRect = ref ItemPopRect;
		itemPopRect = new Rect(0f, 0f, 310f, 448f);
		ItemPopRect = ItemPopRect;
		ref Rect itemPopRectSmall = ref ItemPopRectSmall;
		itemPopRectSmall = new Rect(0f, 0f, 310f, 250f);
		ItemPopRectSmall = ItemPopRectSmall;
		ref Rect reference30 = ref exitButtonRect;
		reference30 = new Rect(278f, 14f, 32f, 32f);
		exitButtonRect = exitButtonRect;
		ref Rect titleRect = ref TitleRect;
		titleRect = new Rect(10f, 0f, 100f, 30f);
		TitleRect = TitleRect;
		ref Rect iconRect = ref IconRect;
		iconRect = new Rect(17f, 29f, 64f, 64f);
		IconRect = IconRect;
		ref Rect nameRect = ref NameRect;
		nameRect = new Rect(90f, 29f, 190f, 64f);
		NameRect = NameRect;
		ref Rect descriptRect = ref DescriptRect;
		descriptRect = new Rect(10f, 60f, 290f, 100f);
		DescriptRect = DescriptRect;
		ref Rect infoRect = ref InfoRect;
		infoRect = new Rect(10f, 200f, 290f, 197f);
		InfoRect = InfoRect;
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
		ref Vector2 reference = ref offerskipvec;
		reference = new Vector2(0f, 10f);
		ref Rect reference2 = ref rectactivedlg;
		reference2 = new Rect(9f, 28f, 565f, 612f);
		ref Rect reference3 = ref rectactivebarrer;
		reference3 = new Rect(12f, 3f, 549f, 74f);
		ref Rect reference4 = ref rectofferdlg;
		reference4 = new Rect(8f, 11f, 566f, 636f);
		ref Rect reference5 = ref rectofferbarrer;
		reference5 = new Rect(13f, 18f, 549f, 74f);
		ref Rect reference6 = ref rectenddlg;
		reference6 = new Rect(0f, 0f, 565f, 612f);
		ref Rect reference7 = ref rectmissionbar;
		reference7 = new Rect(1f, 1f, 547f, 74f);
		ref Rect reference8 = ref rectmissionname;
		reference8 = new Rect(36f, 12f, 317f, 47f);
		ref Rect reference9 = ref rectmissionlavel;
		reference9 = new Rect(36f, 58f, 317f, 20f);
		ref Rect reference10 = ref rectNpcBox;
		reference10 = new Rect(14f, 92f, 68f, 68f);
		ref Rect reference11 = ref rectNpcicon;
		reference11 = new Rect(16f, 94f, 64f, 64f);
		ref Rect reference12 = ref rectNpcName;
		reference12 = new Rect(90f, 90f, 300f, 20f);
		ref Rect reference13 = ref rectNpcPos;
		reference13 = new Rect(90f, 108f, 300f, 20f);
		ref Rect reference14 = ref rectmissionDet;
		reference14 = new Rect(90f, 145f, 300f, 20f);
		ref Rect reference15 = ref rectmissionsub;
		reference15 = new Rect(50f, 164f, 475f, 100f);
		ref Rect reference16 = ref rectrewards;
		reference16 = new Rect(13f, 288f, 300f, 20f);
		ref Rect reference17 = ref rectrewardswin;
		reference17 = new Rect(12f, 315f, 577f, 245f);
		ref Rect reference18 = ref rectrewarscrollbox;
		reference18 = new Rect(0f, 0f, 577f, 245f);
		ref Rect reference19 = ref rectdelMissionBut;
		reference19 = new Rect(15f, 574f, 190f, 25f);
		ref Rect reference20 = ref rectMakeCurBut;
		reference20 = new Rect(312f, 574f, 243f, 25f);
		ref Rect reference21 = ref rectmynote;
		reference21 = new Rect(26f, 170f, 500f, 18f);
		ref Rect reference22 = ref rectnotesub;
		reference22 = new Rect(26f, 190f, 500f, 100f);
		ref Rect reference23 = ref rectendreward;
		reference23 = new Rect(13f, 315f, 300f, 20f);
		ref Rect reference24 = ref rectendrewardwin;
		reference24 = new Rect(12f, 340f, 577f, 245f);
		ref Rect reference25 = ref rectoffrewarwin;
		reference25 = new Rect(12f, 315f, 577f, 225f);
	}

	private void Update()
	{
		if ((ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Esc) || ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Journal)) && !bSendPacket && !bSlideFlag && !cnSystemMessageManager.IsSysPopUp())
		{
			if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Esc))
			{
				cnEvent cnEvent2 = new cnEvent(2, 24);
				cnEvent.SendEvent(cnEvent2);
				if (cnEvent2.iReturn == 1)
				{
					if (bPopMenu)
					{
						bPopMenu = false;
					}
					else
					{
						EndMode();
					}
				}
			}
			else if (bPopMenu)
			{
				bPopMenu = false;
			}
			else
			{
				EndMode();
			}
		}
		if (bSlideFlag)
		{
			fSlideTime -= Time.deltaTime;
			if (fSlideTime < 0f)
			{
				bSlideFlag = false;
			}
			fAngle = fSlideTime * 360f * 2f;
			fScale += Time.deltaTime * 2f;
			SlidePivot.x = Screen.width / 2;
			SlidePivot.y = Screen.height / 2;
		}
		pointScroll.y -= Mathf.Clamp(ConfigurableInput.GetAxis(ConfigurableInput.Axis.CameraZoom), -1f, 1f) * 75f;
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
	}

	private void SetActiveMode(int idx)
	{
		for (int i = 0; i < 2; i++)
		{
			bActiveMode[i] = false;
		}
		bActiveMode[idx] = true;
		iSelectTab = idx;
		SetActive(bForce: false);
	}

	public void ReceivePacket(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		switch (csSocketData2.GetPacketType())
		{
		case 822083612u:
			if (csSocketData2.GetStructT<sP_FE2CL_REP_PC_TASK_START_SUCC>(0).iTaskNum == iSendTaskID)
			{
				Send(send: false, 0);
				EndModeToTarget();
			}
			break;
		case 822083613u:
			if (csSocketData2.GetStructT<sP_FE2CL_REP_PC_TASK_START_FAIL>(0).iTaskNum == iSendTaskID && bSendPacket)
			{
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 158, "EndModeToTarget", "", (string[])null);
			}
			break;
		case 822083614u:
			if (csSocketData2.GetStructT<sP_FE2CL_REP_PC_TASK_END_SUCC>(0).iTaskNum == iSendTaskID)
			{
				Send(send: false, 0);
				EndModeToTarget();
			}
			break;
		case 822083615u:
			if (csSocketData2.GetStructT<sP_FE2CL_REP_PC_TASK_END_FAIL>(0).iTaskNum == iSendTaskID && bSendPacket)
			{
				EndModeToTarget();
			}
			break;
		case 822083629u:
		{
			sP_FE2CL_REP_PC_TASK_STOP_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_REP_PC_TASK_STOP_SUCC>(0);
			Send(send: false, 0);
			CurrentMode = eJournalMode.eJM_ActiveMission;
			if (currentMission.m_iHTaskID == structT.iTaskNum)
			{
				SetCurrentMission(null);
			}
			else
			{
				GetSelectMission();
			}
			SetActiveMode(0);
			SetActive(bForce: true);
			break;
		}
		case 822083630u:
			if (bSendPacket)
			{
				Logger.Log("task stop fail");
			}
			Send(send: false, 0);
			break;
		}
	}

	private void InitTables()
	{
		if (missionTableScript == null)
		{
			cnEvent cnEvent2 = new cnEvent(1, 0);
			cnEvent2[0] = 7;
			cnEvent.SendEvent(cnEvent2);
			missionTableScript = (MissionTableScript)cnEvent2[0];
			cnEvent2 = new cnEvent(1, 0);
			cnEvent2[0] = 10;
			cnEvent.SendEvent(cnEvent2);
			NpcTable = (NpcTableScript)cnEvent2[0];
			cnEvent2 = new cnEvent(1, 0);
			cnEvent2[0] = 6;
			cnEvent.SendEvent(cnEvent2);
			sysMessage = (MessageTableScript)cnEvent2[0];
		}
	}

	private void InitMode(cnEvent myevent)
	{
		Transform player = UserContainer.GetPlayer();
		ownStatus = player.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		if (backFillImage == null)
		{
			backFillImage = AssetLoader.Load("TutorialAssets/panelback.png", typeof(Texture)) as Texture;
		}
		bCursor = Screen.lockCursor;
		Screen.lockCursor = false;
		InitTables();
		for (int i = 0; i < 4; i++)
		{
			bReward1[i] = false;
			bReward2[i] = false;
		}
		bPopMenu = false;
		Send(send: false, 0);
		pTarget = null;
		InitTables();
		CurrentMode = (eJournalMode)myevent[0];
		SetCurrentMission((MissionElement)myevent[1]);
		if (myevent.GetCount() > 2)
		{
			pTarget = (Transform)myevent[2];
		}
		if (currentMission == null)
		{
		}
		if (CurrentMode == eJournalMode.eJM_CompletedMission)
		{
			SetActiveMode(1);
		}
		else
		{
			SetActiveMode(0);
		}
		SetActive(bForce: true);
	}

	public void FreeAssets()
	{
		if (backFillImage != null)
		{
			backFillImage = null;
		}
		DongLoader.GabageCollect();
	}

	private void SetDefaultMission()
	{
		cnEvent cnEvent2 = new cnEvent(12, 17);
		cnEvent.SendEvent(cnEvent2);
		if (cnEvent2[0] != null)
		{
			cnMissionNode cnMissionNode2 = (SelectMission = (cnMissionNode)cnEvent2[0]);
			currentMission = cnMissionNode2.GetMe();
			if (cnMissionNode2 != null)
			{
				finalMission = cnMissionNode2.GetFinalTask().GetMe();
				if (localized.LevelExpansion == eLevelExpansion.eUse)
				{
					currentReward = missionTableScript.m_pRewardData[finalMission.m_iKorSuccRewardID];
				}
				else
				{
					currentReward = missionTableScript.m_pRewardData[finalMission.m_iSUReward];
				}
			}
			else
			{
				Logger.LogError("can not found mission" + currentMission.m_iHMissionID);
			}
			return;
		}
		Logger.Log("default mission set#2");
		cnEvent2 = new cnEvent(12, 0);
		cnEvent.SendEvent(cnEvent2);
		ArrayList arrayList = (ArrayList)cnEvent2[0];
		if (arrayList.Count <= 0)
		{
			return;
		}
		currentMission = ((cnMissionNode)arrayList[arrayList.Count - 1]).GetMe();
		cnEvent2 = new cnEvent(12, 16);
		cnEvent2[0] = currentMission.m_iHMissionID;
		cnEvent.SendEvent(cnEvent2);
		cnMissionNode cnMissionNode3 = (cnMissionNode)cnEvent2[0];
		if (cnMissionNode3 != null)
		{
			finalMission = cnMissionNode3.GetFinalTask().GetMe();
			if (localized.LevelExpansion == eLevelExpansion.eUse)
			{
				currentReward = missionTableScript.m_pRewardData[finalMission.m_iKorSuccRewardID];
			}
			else
			{
				currentReward = missionTableScript.m_pRewardData[finalMission.m_iSUReward];
			}
		}
		else
		{
			Logger.LogError("can not found mission" + currentMission.m_iHMissionID);
		}
	}

	private void GetSelectMission()
	{
		cnEvent cnEvent2 = new cnEvent(12, 17);
		cnEvent.SendEvent(cnEvent2);
		if (cnEvent2[0] != null)
		{
			cnMissionNode selectMission = (cnMissionNode)cnEvent2[0];
			SelectMission = selectMission;
		}
		else
		{
			SelectMission = null;
		}
	}

	private void SetCurrentMission(MissionElement me)
	{
		cnEvent cnEvent2 = new cnEvent(12, 17);
		cnEvent.SendEvent(cnEvent2);
		if (cnEvent2[0] != null)
		{
			cnMissionNode selectMission = (cnMissionNode)cnEvent2[0];
			SelectMission = selectMission;
		}
		else
		{
			SelectMission = null;
		}
		currentMission = null;
		currentReward = null;
		Description = "";
		if (me != null)
		{
			currentMission = me;
			cnEvent2 = new cnEvent(12, 16);
			cnEvent2[0] = currentMission.m_iHMissionID;
			cnEvent.SendEvent(cnEvent2);
			cnMissionNode cnMissionNode2 = (cnMissionNode)cnEvent2[0];
			if (cnMissionNode2 != null)
			{
				finalMission = cnMissionNode2.GetFinalTask().GetMe();
				if (localized.LevelExpansion == eLevelExpansion.eUse)
				{
					currentReward = missionTableScript.m_pRewardData[finalMission.m_iKorSuccRewardID];
				}
				else
				{
					currentReward = missionTableScript.m_pRewardData[finalMission.m_iSUReward];
				}
			}
			else
			{
				Logger.LogError("can not found mission" + currentMission.m_iHMissionID);
			}
		}
		else
		{
			SetDefaultMission();
		}
		NpcTexture = null;
		MissionNpcName = "";
		NanoTexture = null;
		NanoName = "";
		NanoDescription = "";
		if (currentMission != null)
		{
			switch (currentMission.m_iHMissionType)
			{
			case 1:
				MissionName = sysMessage.m_pMessageData[6].m_szString;
				break;
			case 2:
				MissionName = sysMessage.m_pMessageData[7].m_szString;
				break;
			case 3:
				MissionName = sysMessage.m_pMessageData[8].m_szString;
				break;
			}
			if (localized.LevelExpansion == eLevelExpansion.eUse)
			{
				MissionDifficulty = TextManager.GetStr("Level") + " " + currentMission.m_iKorStReqLvlMin;
			}
			else
			{
				MissionDifficulty = TextManager.GetStr("Level") + " " + currentMission.m_iCTRReqLvMin;
			}
			switch (currentMission.m_iHDifficultyType)
			{
			case 0:
				MissionDifficulty += " " + sysMessage.m_pMessageData[13].m_szString;
				break;
			case 1:
				MissionDifficulty += " " + sysMessage.m_pMessageData[14].m_szString;
				break;
			case 2:
				MissionDifficulty += " " + sysMessage.m_pMessageData[15].m_szString;
				break;
			}
			MissionName += " : " + missionTableScript.m_pMissionStringData[currentMission.m_iHMissionName].m_pstrNameString;
			if (currentMission.m_iHJournalNPCID > 0)
			{
				NpcTableElement npcTableElement = NpcTable.m_pNpcData[currentMission.m_iHJournalNPCID];
				NpcTexture = AvatarUtil.GetIconTexture(NpcTable.m_pNpcIconData[npcTableElement.m_iIcon1]);
				MissionNpcName = NpcTable.m_pNpcStringData[npcTableElement.m_iNpcName].m_strName;
			}
			if (currentMission.m_iSTJournalIDAdd > 0)
			{
				JournalElement journalElement = missionTableScript.m_pJournalData[currentMission.m_iSTJournalIDAdd];
				if (CurrentMode == eJournalMode.eJM_CompletedMission)
				{
					Description = missionTableScript.m_pMissionStringData[journalElement.m_iDetaileMissionCompleteSummary].m_pstrNameString;
					TaskDescription = missionTableScript.m_pMissionStringData[journalElement.m_iMissionCompleteSummary].m_pstrNameString;
				}
				else
				{
					if (CurrentMode == eJournalMode.eJM_Reward)
					{
						Description = missionTableScript.m_pMissionStringData[journalElement.m_iDetaileMissionCompleteSummary].m_pstrNameString;
					}
					else
					{
						Description = missionTableScript.m_pMissionStringData[journalElement.m_iDetaileMissionDesc].m_pstrNameString;
					}
					if (CurrentMode == eJournalMode.eJM_Allow)
					{
						TaskDescription = missionTableScript.m_pMissionStringData[journalElement.m_iDetaileMissionDesc].m_pstrNameString;
					}
					else
					{
						TaskDescription = missionTableScript.m_pMissionStringData[journalElement.m_iDetailedTaskDesc].m_pstrNameString;
					}
				}
			}
			cnEvent2 = new cnEvent(12, 16);
			cnEvent2[0] = currentMission.m_iHMissionID;
			cnEvent.SendEvent(cnEvent2);
			cnMissionNode cnMissionNode3 = (cnMissionNode)cnEvent2[0];
			if (cnMissionNode3 != null)
			{
				cnMissionNode childByIndex = cnMissionNode3.GetChildByIndex(0);
				cnEvent2 = new cnEvent(9, 2);
				if (childByIndex.GetMe().m_iHNPCID > 0)
				{
					cnEvent2[0] = childByIndex.GetMe().m_iHNPCID;
				}
				else
				{
					cnEvent2[0] = currentMission.m_iHJournalNPCID;
				}
				cnEvent.SendEvent(cnEvent2);
				NpcADongName = (string)cnEvent2[0];
				NpcADongName += " - " + (string)cnEvent2[1];
				if (NpcADongName.Contains("unknown"))
				{
					NpcADongName = " ";
				}
			}
		}
		if (currentReward == null)
		{
			return;
		}
		for (int i = 0; i < 4; i++)
		{
			pRewardIcon[i] = GetItemIcon(currentReward.m_iMissionRewarItemType[i], currentReward.m_iMissionRewardItemID[i], ref RewardItemNames1[i]);
			pSelectRewadIcon[i] = GetItemIcon(currentReward.m_iMissionRewardItemType2[i], currentReward.m_iMissionRewardItemID2[i], ref RewardItemNames2[i]);
		}
		if (currentMission.m_iHMissionType == 2)
		{
			cnEvent2 = new cnEvent(1, 0);
			cnEvent2[0] = 9;
			cnEvent.SendEvent(cnEvent2);
			NanoTableScript nanoTableScript = (NanoTableScript)cnEvent2[0];
			cnEvent2 = new cnEvent(1, 0);
			cnEvent2[0] = 12;
			cnEvent.SendEvent(cnEvent2);
			SkillTableScript skillTableScript = (SkillTableScript)cnEvent2[0];
			NanoElement nanoElement = nanoTableScript.m_pNanoData[currentMission.m_iSTNanoID];
			string text = "";
			NanoTexture = GetItemIcon(19, currentMission.m_iSTNanoID, ref text);
			sNanoInfo type = new sNanoInfo
			{
				iNanoID = currentMission.m_iSTNanoID
			};
			if (Nano == null)
			{
				Nano = new GameObject("ownNano");
				Nano.AddComponent(typeof(NanoAnimation));
				Nano.AddComponent(typeof(NanoMoveControllerClone));
			}
			NanoAnimation nanoAnimation = Nano.GetComponent(typeof(NanoAnimation)) as NanoAnimation;
			NanoMoveControllerClone nanoMoveControllerClone = Nano.GetComponent(typeof(NanoMoveControllerClone)) as NanoMoveControllerClone;
			nanoMoveControllerClone.SetType(type);
			Transform transform = Nano.transform;
			Vector3 position = new Vector3(0f, 0f, -3000f);
			transform.position = position;
			nanoAnimation.SetStandMotion();
			cnSimpleCharRenderCamera cnSimpleCharRenderCamera2 = cmNano.GetComponent(typeof(cnSimpleCharRenderCamera)) as cnSimpleCharRenderCamera;
			cmNano.gameObject.active = true;
			cnSimpleCharRenderCamera2.Distance = 0.8f;
			cnSimpleCharRenderCamera2.fHeight = 0.3f;
			cnSimpleCharRenderCamera2.SetAvatar(Nano.transform);
			cmNano.enabled = false;
			string[] array = text.Split(new char[1] { '/' });
			NanoName = nanoTableScript.m_pNanoStringData[nanoElement.m_iNanoName].m_strName;
			NanoAttrib = nanoTableScript.m_pNanoStringData[nanoElement.m_iNanoName].m_strComment1;
			NanoDescription = nanoTableScript.m_pNanoStringData[nanoElement.m_iNanoName].m_strComment;
			NanoTexture = AvatarUtil.GetIconTexture(nanoTableScript.m_pNanoIconData[nanoElement.m_iIcon1]);
			for (int j = 0; j < 3; j++)
			{
				NanoTuneElement nanoTuneElement = nanoTableScript.m_pNanoTuneData[nanoElement.m_iTune[j]];
				SkillElement skillElement = skillTableScript.m_pSkillData[nanoTuneElement.m_iSkillID];
				SkillTexture[j] = AvatarUtil.GetIconTexture(skillTableScript.m_pSkillIconData[skillElement.m_iIcon]);
				SkillName[j] = nanoTableScript.m_pNanoTuneStringData[nanoTuneElement.m_iTuneName].m_strName;
				SkillTypeName[j] = nanoTableScript.m_pNanoTuneStringData[nanoTuneElement.m_iTuneName].m_strComment1;
				SkillDescription[j] = nanoTableScript.m_pNanoTuneStringData[nanoTuneElement.m_iTuneName].m_strComment;
			}
		}
	}

	private Texture GetItemIcon(int iType, int iID, ref string name)
	{
		if (iID <= 0)
		{
			return null;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		cnEvent cnEvent2;
		if (iType <= 6 || iType == 10)
		{
			int num4 = 0;
			switch (iType)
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
			cnEvent2 = new cnEvent(1, 1);
			cnEvent.SendEvent(cnEvent2, num4, 0, iID);
			ItemElement itemElement = (ItemElement)cnEvent2[0];
			cnEvent2 = new cnEvent(1, 1);
			cnEvent.SendEvent(cnEvent2, num4, 1, itemElement.m_iItemName);
			StringTableElement stringTableElement = (StringTableElement)cnEvent2[0];
			name = stringTableElement.m_strName + "\n" + TextManager.GetStr("Level") + " " + itemElement.m_iMinReqLev;
			num = num4;
			num2 = 2;
			num3 = itemElement.m_iIcon;
		}
		else
		{
			switch (iType)
			{
			case 8:
			{
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 29;
				cnEvent2[1] = 0;
				cnEvent2[2] = iID;
				cnEvent.SendEvent(cnEvent2);
				QuestItemElement questItemElement = (QuestItemElement)cnEvent2[0];
				cnEvent2 = new cnEvent(1, 1);
				cnEvent.SendEvent(cnEvent2, 29, 1, questItemElement.m_iItemName);
				StringTableElement stringTableElement5 = (StringTableElement)cnEvent2[0];
				name = stringTableElement5.m_strName + "\n";
				num = 29;
				num2 = 2;
				num3 = questItemElement.m_iIcon;
				return null;
			}
			case 9:
			{
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 28;
				cnEvent2[1] = 0;
				cnEvent2[2] = iID;
				cnEvent.SendEvent(cnEvent2);
				ChestItemElement chestItemElement = (ChestItemElement)cnEvent2[0];
				cnEvent2 = new cnEvent(1, 1);
				cnEvent.SendEvent(cnEvent2, 28, 1, chestItemElement.m_iItemName);
				StringTableElement stringTableElement4 = (StringTableElement)cnEvent2[0];
				name = stringTableElement4.m_strName + "\n";
				num = 28;
				num2 = 2;
				num3 = chestItemElement.m_iIcon;
				break;
			}
			case 19:
			{
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 9;
				cnEvent2[1] = 0;
				cnEvent2[2] = iID;
				cnEvent.SendEvent(cnEvent2);
				NanoElement nanoElement = (NanoElement)cnEvent2[0];
				cnEvent2 = new cnEvent(1, 1);
				cnEvent.SendEvent(cnEvent2, 9, 1, nanoElement.m_iNanoName);
				StringTableElement stringTableElement3 = (StringTableElement)cnEvent2[0];
				name = stringTableElement3.m_strName;
				name += "/" + stringTableElement3.m_strComment + ":" + stringTableElement3.m_strComment1;
				num = 9;
				num2 = 3;
				num3 = nanoElement.m_iIcon1;
				break;
			}
			case 30:
			{
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 10;
				cnEvent2[1] = 0;
				cnEvent2[2] = iID;
				cnEvent.SendEvent(cnEvent2);
				NpcTableElement npcTableElement = (NpcTableElement)cnEvent2[0];
				num = 10;
				num2 = 3;
				num3 = npcTableElement.m_iIcon1;
				break;
			}
			default:
			{
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 27;
				cnEvent2[1] = 0;
				cnEvent2[2] = iID;
				cnEvent.SendEvent(cnEvent2);
				GeneralItemElement generalItemElement = (GeneralItemElement)cnEvent2[0];
				cnEvent2 = new cnEvent(1, 1);
				cnEvent.SendEvent(cnEvent2, 27, 1, generalItemElement.m_iItemName);
				StringTableElement stringTableElement2 = (StringTableElement)cnEvent2[0];
				name = stringTableElement2.m_strName + "\n";
				num = 27;
				num2 = 2;
				num3 = generalItemElement.m_iIcon;
				break;
			}
			}
		}
		cnEvent2 = new cnEvent(1, 1);
		cnEvent2[0] = num;
		cnEvent2[1] = num2;
		cnEvent2[2] = num3;
		cnEvent.SendEvent(cnEvent2);
		IconElement iconElement = (IconElement)cnEvent2[0];
		if (iconElement != null)
		{
			return AvatarUtil.GetIconTexture(iconElement);
		}
		return null;
	}

	private void EndMode()
	{
		if (!cntutorialscript.IsLock(cntutorialscript.eLock.ModeChange))
		{
			if ((bool)pTarget)
			{
				EndModeToTarget();
			}
			else
			{
				cnPlayerCamera cnPlayerCamera2 = Camera.main.GetComponent(typeof(cnPlayerCamera)) as cnPlayerCamera;
				cnPlayerCamera2.EndSubTarget();
				Screen.lockCursor = bCursor;
				cnEvent sendevent = new cnEvent(2, 1);
				cnEvent.SendEvent(sendevent);
			}
			FreeAssets();
		}
	}

	private void EndModeToTarget()
	{
		if (!cntutorialscript.IsLock(cntutorialscript.eLock.ModeChange))
		{
			Screen.lockCursor = bCursor;
			if ((bool)pTarget)
			{
				cnEvent cnEvent2 = new cnEvent(2, 0);
				cnEvent2[0] = 10;
				cnEvent.SendEvent(cnEvent2);
				cnEvent2 = new cnEvent(2, 3, 0);
				cnEvent2[0] = pTarget;
				cnEvent2[1] = false;
				cnEvent.SendEvent(cnEvent2);
			}
			else
			{
				cnPlayerCamera cnPlayerCamera2 = Camera.main.GetComponent(typeof(cnPlayerCamera)) as cnPlayerCamera;
				cnPlayerCamera2.EndSubTarget();
				Screen.lockCursor = bCursor;
				cnEvent sendevent = new cnEvent(2, 1);
				cnEvent.SendEvent(sendevent);
			}
		}
	}

	private void OnGUI()
	{
		GUI.skin = pMenuSkin;
		GUI.depth = 9;
		Rect position = new Rect((Screen.width - 1920) / 2, (Screen.height - 1440) / 2, 1920f, 1440f);
		if ((bool)backFillImage)
		{
			GUI.DrawTexture(position, backFillImage, ScaleMode.ScaleToFit);
		}
		if (cnSystemMessageManager.IsSysPopUp() || bSendPacket || bSlideFlag || GameFrame.bHelp)
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		Rect windowRect = WindowRect;
		windowRect.x = ((float)Screen.width - WindowRect.width) / 2f;
		windowRect.y = ((float)Screen.height - WindowRect.height) / 2f;
		if (CurrentMode == eJournalMode.eJM_Allow || CurrentMode == eJournalMode.eJM_Reward)
		{
			GUI.Box(windowRect, "");
		}
		else
		{
			GUI.Box(windowRect, TextManager.GetStr("Mission Journal"));
		}
		if (bSlideFlag)
		{
			Vector2 scale = new Vector2(fScale, fScale);
			GUIUtility.ScaleAroundPivot(scale, SlidePivot);
			GUIUtility.RotateAroundPivot(fAngle, SlidePivot);
		}
		GUI.BeginGroup(windowRect);
		if (bPopMenu)
		{
			GUI.enabled = false;
		}
		DoWindowLeft();
		DoWindowRight();
		if (cnSystemMessageManager.IsSysPopUp() || bSendPacket)
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		DoWindowPopUP();
		GUI.EndGroup();
	}

	private bool GetSelectedReward1()
	{
		if (currentReward.m_iBox1Choice == 0)
		{
			return true;
		}
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			if (bReward1[i])
			{
				num++;
			}
		}
		if (num <= currentReward.m_iBox1Choice)
		{
			return true;
		}
		return false;
	}

	private bool GetSelectedReward2()
	{
		if (currentReward.m_iBox2Choice == 0)
		{
			return true;
		}
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			if (bReward2[i])
			{
				num++;
			}
		}
		if (num <= currentReward.m_iBox2Choice)
		{
			return true;
		}
		return false;
	}

	private void DoWindowLeft()
	{
		GUI.skin = pMenuSkin;
		Rect leftBox = LeftBox;
		if (currentMission == null)
		{
			GUI.Box(leftBox, TextManager.GetStr("No mission selected"), GUI.skin.GetStyle("EmptyBox"));
			return;
		}
		if (CurrentMode == eJournalMode.eJM_Allow)
		{
			GUI.BeginGroup(rectofferdlg, pMenuSkin.GetStyle("offerdlg"));
			if (currentMission.m_iHMissionType == 3)
			{
				Rect position = new Rect(16f, 2f, 567f, 630f);
				GUI.Box(position, TextManager.GetStr("WORLD MISSION OFFER"), GUI.skin.GetStyle("OfferBack"));
			}
			else
			{
				Rect position2 = new Rect(16f, 2f, 567f, 630f);
				GUI.Box(position2, TextManager.GetStr("GUIDE MISSION OFFER"), GUI.skin.GetStyle("OfferBack"));
			}
		}
		else if (CurrentMode == eJournalMode.eJM_Reward)
		{
			GUI.BeginGroup(rectofferdlg, pMenuSkin.GetStyle("offerdlg"));
			if (currentMission.m_iHMissionType == 3)
			{
				Rect position3 = new Rect(16f, 2f, 567f, 630f);
				GUI.Box(position3, TextManager.GetStr("WORLD MISSION COMPLETION"), GUI.skin.GetStyle("OfferBack"));
			}
			else
			{
				Rect position4 = new Rect(16f, 2f, 567f, 630f);
				GUI.Box(position4, TextManager.GetStr("GUIDE MISSION COMPLETION"), GUI.skin.GetStyle("OfferBack"));
			}
		}
		else if (CurrentMode == eJournalMode.eJM_CompletedMission)
		{
			GUI.BeginGroup(rectactivedlg, pMenuSkin.GetStyle("enddlg"));
		}
		else
		{
			GUI.BeginGroup(rectactivedlg, pMenuSkin.GetStyle("activedlg"));
		}
		Rect position5;
		Rect position6;
		Rect position7;
		Rect position8;
		Rect position9;
		Rect position10;
		Rect position11;
		Rect screenRect;
		Rect position12;
		Rect position13;
		if (CurrentMode == eJournalMode.eJM_Allow || CurrentMode == eJournalMode.eJM_Reward)
		{
			position5 = rectofferbarrer;
			position6 = new Rect(rectmissionname.x + offerskipvec.x, rectmissionname.y + offerskipvec.y, rectmissionname.width, rectmissionname.height);
			position7 = new Rect(rectmissionlavel.x + offerskipvec.x, rectmissionlavel.y + offerskipvec.y, rectmissionlavel.width, rectmissionlavel.height);
			position8 = new Rect(rectNpcBox.x + offerskipvec.x, rectNpcBox.y + offerskipvec.y, rectNpcBox.width, rectNpcBox.height);
			position9 = new Rect(rectNpcName.x + offerskipvec.x, rectNpcName.y + offerskipvec.y, rectNpcName.width, rectNpcName.height);
			position10 = new Rect(rectNpcPos.x + offerskipvec.x, rectNpcPos.y + offerskipvec.y, rectNpcPos.width, rectNpcPos.height);
			position11 = new Rect(rectmissionDet.x + offerskipvec.x, rectmissionDet.y + offerskipvec.y, rectmissionDet.width, rectmissionDet.height);
			screenRect = new Rect(rectmissionsub.x + offerskipvec.x, rectmissionsub.y + offerskipvec.y, rectmissionsub.width, rectmissionsub.height);
			position12 = new Rect(rectrewards.x + offerskipvec.x, rectrewards.y + offerskipvec.y, rectrewards.width, rectrewards.height);
			position13 = new Rect(rectrewardswin.x + offerskipvec.x, rectrewardswin.y + offerskipvec.y, rectoffrewarwin.width, rectoffrewarwin.height);
		}
		else
		{
			position5 = rectactivebarrer;
			position6 = rectmissionname;
			position7 = rectmissionlavel;
			position8 = rectNpcBox;
			position9 = rectNpcName;
			position10 = rectNpcPos;
			position11 = rectmissionDet;
			screenRect = rectmissionsub;
			if (CurrentMode == eJournalMode.eJM_ActiveMission)
			{
				position12 = rectrewards;
				position13 = rectrewardswin;
			}
			else
			{
				position12 = rectendreward;
				position13 = rectendrewardwin;
			}
		}
		if (currentMission.m_iHMissionType == 1)
		{
			GUI.DrawTexture(position5, GuideBannerTex[currentMission.m_iCSTReqGuide - 1]);
		}
		else if (currentMission.m_iHMissionType == 2)
		{
			GUI.DrawTexture(position5, GuideBannerTex[5]);
		}
		else
		{
			GUI.DrawTexture(position5, GuideBannerTex[6]);
		}
		Color color = GUI.color;
		GUI.color = Color.yellow;
		GUI.Label(position6, MissionName, GUI.skin.GetStyle("BigFont16"));
		Color color2 = new Color(0.8f, 1f, 1f);
		GUI.color = color2;
		GUI.Label(position7, MissionDifficulty, GUI.skin.GetStyle("TextArea"));
		GUIStyle gUIStyle = new GUIStyle(GUI.skin.GetStyle("TextArea"));
		gUIStyle.alignment = TextAnchor.UpperLeft;
		if (CurrentMode == eJournalMode.eJM_CompletedMission)
		{
			Color color3 = new Color(0f, 0.4f, 0.6f);
			GUI.color = color3;
			GUI.Label(rectmynote, TextManager.GetStr("MY NOTES") + ":", gUIStyle);
			GUILayout.BeginArea(rectnotesub);
			Color color4 = new Color(0f, 0.19f, 0.4f);
			GUI.color = color4;
			vSubScrollPos = GUILayout.BeginScrollView(vSubScrollPos, GUILayout.Width(rectnotesub.width), GUILayout.Height(rectnotesub.height));
			string text = TaskDescription + "\n";
			GUILayout.Label(text);
			GUILayout.EndScrollView();
			GUILayout.EndArea();
		}
		else if (CurrentMode == eJournalMode.eJM_ActiveMission)
		{
			Color color5 = new Color(0f, 0.4f, 0.6f);
			GUI.color = color5;
			GUI.Label(position11, TextManager.GetStr("MISSION DETAILS") + ":", gUIStyle);
			GUILayout.BeginArea(screenRect);
			Color color6 = new Color(0f, 0.19f, 0.4f);
			GUI.color = color6;
			vSubScrollPos = GUILayout.BeginScrollView(vSubScrollPos, GUILayout.Width(screenRect.width), GUILayout.Height(screenRect.height));
			string text2;
			if (SelectMission != null && SelectMission.GetMe().m_iHMissionID == currentMission.m_iHMissionID)
			{
				text2 = missionTableScript.m_pMissionStringData[SelectMission.GetMe().m_iHCurrentObjective].m_pstrNameString;
				if (SelectMission.GetMe().m_iSTGrantTimer > 0)
				{
					int num = (int)SelectMission.m_fRemainTime;
					text2 = string.Concat(text2, "\n" + TextManager.GetStr("Remaining time") + ": " + num);
				}
				bool flag = false;
				for (int i = 0; i < 3; i++)
				{
					if (SelectMission.GetMe().m_iCSUEnemyID[i] > 0 && SelectMission.GetMe().m_iCSUNumToKill[i] > 0)
					{
						int iNpcName = NpcTable.m_pNpcData[SelectMission.GetMe().m_iCSUEnemyID[i]].m_iNpcName;
						int num2 = SelectMission.GetMe().m_iCSUNumToKill[i] - SelectMission.m_aiCurrentRemainEnemyNum[i];
						if (num2 > SelectMission.GetMe().m_iCSUNumToKill[i])
						{
							num2 = SelectMission.GetMe().m_iCSUNumToKill[i];
						}
						if (!flag)
						{
							text2 += "\n";
						}
						text2 = string.Concat(text2, NpcTable.m_pNpcStringData[iNpcName].m_strName + " : " + Mathf.Min(num2, SelectMission.GetMe().m_iCSUNumToKill[i]) + "/" + SelectMission.GetMe().m_iCSUNumToKill[i]);
						flag = true;
						text2 += "\n";
					}
				}
				flag = false;
				for (int j = 0; j < 3; j++)
				{
					if (SelectMission.GetMe().m_iCSUItemID[j] > 0 && SelectMission.GetMe().m_iCSUItemNumNeeded[j] > 0)
					{
						cnEvent cnEvent2 = new cnEvent(1, 1);
						cnEvent2[0] = 29;
						cnEvent2[1] = 0;
						cnEvent2[2] = SelectMission.GetMe().m_iCSUItemID[j];
						cnEvent.SendEvent(cnEvent2);
						QuestItemElement questItemElement = (QuestItemElement)cnEvent2[0];
						int iItemName = questItemElement.m_iItemName;
						int num3 = SelectMission.GetMe().m_iCSUItemNumNeeded[j] - SelectMission.m_aiCurrentRemainItemNum[j];
						if (num3 > SelectMission.GetMe().m_iCSUItemNumNeeded[j])
						{
							num3 = SelectMission.GetMe().m_iCSUItemNumNeeded[j];
						}
						if (!flag)
						{
							text2 += "\n";
						}
						cnEvent2 = new cnEvent(1, 1);
						cnEvent2[0] = 29;
						cnEvent2[1] = 1;
						cnEvent2[2] = iItemName;
						cnEvent.SendEvent(cnEvent2);
						StringTableElement stringTableElement = (StringTableElement)cnEvent2[0];
						text2 = string.Concat(text2, stringTableElement.m_strName + " : " + Mathf.Min(num3, SelectMission.GetMe().m_iCSUItemNumNeeded[j]) + "/" + SelectMission.GetMe().m_iCSUItemNumNeeded[j]);
						flag = true;
						text2 += "\n";
					}
				}
				text2 += "\n\n";
				text2 = string.Concat(text2, TaskDescription + "\n");
			}
			else
			{
				text2 = TaskDescription + "\n";
			}
			GUILayout.Label(text2);
			GUILayout.EndScrollView();
			GUILayout.EndArea();
		}
		else
		{
			Color color7 = new Color(0f, 0.4f, 0.6f);
			GUI.color = color7;
			if (CurrentMode == eJournalMode.eJM_Allow)
			{
				GUI.Label(position11, TextManager.GetStr("MISSION OFFER") + ":", gUIStyle);
			}
			else
			{
				GUI.Label(position11, TextManager.GetStr("MISSION SUMMARY") + ":", gUIStyle);
			}
			GUILayout.BeginArea(screenRect);
			Color color8 = new Color(0f, 0.19f, 0.4f);
			GUI.color = color8;
			vSubScrollPos = GUILayout.BeginScrollView(vSubScrollPos, GUILayout.Width(screenRect.width), GUILayout.Height(screenRect.height));
			string text3 = ((CurrentMode != eJournalMode.eJM_Allow) ? (Description + "\n") : (TaskDescription + "\n"));
			GUILayout.Label(text3);
			GUILayout.EndScrollView();
			GUILayout.EndArea();
		}
		GUI.color = Color.white;
		GUI.Label(position8, NpcTexture, GUI.skin.GetStyle("npcicon"));
		GUI.color = Color.yellow;
		GUI.Label(position9, MissionNpcName, GUI.skin.GetStyle("TextArea"));
		Color color9 = new Color(0.8f, 1f, 1f);
		GUI.color = color9;
		GUI.Label(position10, NpcADongName, GUI.skin.GetStyle("BigFont14"));
		if (currentMission.m_iHMissionType == 2)
		{
			if (iSelectTab == 0)
			{
				Color color10 = new Color(0f, 0.19f, 0.4f);
				GUI.color = color10;
				Rect position14 = new Rect(15f, 290f, 200f, 30f);
				GUI.Label(position14, TextManager.GetStr("NANO") + ":", GUI.skin.GetStyle("BigFont14"));
				GUI.color = Color.white;
				Rect position15 = new Rect(5f, 307f, 555f, 245f);
				GUI.BeginGroup(position15);
			}
			else
			{
				Color color11 = new Color(0f, 0.19f, 0.4f);
				GUI.color = color11;
				Rect position16 = new Rect(15f, 317f, 200f, 30f);
				GUI.Label(position16, TextManager.GetStr("NANO") + ":", GUI.skin.GetStyle("BigFont14"));
				GUI.color = Color.white;
				Rect position17 = new Rect(5f, 334f, 555f, 245f);
				GUI.BeginGroup(position17);
			}
			if ((bool)NanoTexture)
			{
				Rect position18 = new Rect(25f, 10f, 128f, 128f);
				AvatarUtil.DrawCamera(position18, cmNano);
			}
			Rect position19 = new Rect(10f, 150f, 160f, 20f);
			GUI.Label(position19, NanoName, GUI.skin.GetStyle("bigfont14"));
			Rect position20 = new Rect(10f, 165f, 160f, 20f);
			GUI.Label(position20, NanoAttrib, GUI.skin.GetStyle("bigfont8"));
			Color color12 = new Color(0f, 1f, 1f);
			GUI.color = color12;
			Rect position21 = new Rect(10f, 175f, 160f, 50f);
			GUI.Label(position21, NanoDescription, GUI.skin.GetStyle("bigfont8"));
			for (int k = 0; k < 3; k++)
			{
				Rect position22 = new Rect(206f, k * 80 + 5, 330f, 75f);
				GUI.Box(position22, "", GUI.skin.GetStyle("NanoBox"));
				Rect position23 = new Rect(210f, k * 80 + 10, 28f, 28f);
				GUI.DrawTexture(position23, SkillIconBack);
				Rect position24 = new Rect(208f, k * 80 + 8, 32f, 32f);
				GUI.DrawTexture(position24, SkillTexture[k]);
				Rect position25 = new Rect(248f, k * 80 + 13, 230f, 20f);
				GUI.Label(position25, SkillName[k], GUI.skin.GetStyle("bigfont14"));
				Rect position26 = new Rect(248f, k * 80 + 27, 230f, 15f);
				GUI.Label(position26, SkillTypeName[k], GUI.skin.GetStyle("bigfont8"));
				Rect position27 = new Rect(216f, k * 80 + 45, 310f, 25f);
				GUI.Label(position27, SkillDescription[k]);
			}
			GUI.EndGroup();
		}
		else
		{
			Color color13 = new Color(0f, 0.19f, 0.4f);
			GUI.color = color13;
			GUI.Label(position12, TextManager.GetStr("Reward") + ":", GUI.skin.GetStyle("BigFont14"));
			Color color14 = new Color(0f, 0.4f, 0.6f);
			GUI.color = color14;
			Rect viewRect = new Rect(0f, 0f, 540f, 0f);
			if (pRewardIcon[0] != null)
			{
				viewRect.height += 110f;
			}
			if (pRewardIcon[2] != null)
			{
				viewRect.height += 80f;
			}
			if (currentReward.m_iCash > 0 && currentReward.m_iFusionMatter > 0)
			{
				viewRect.height += 80f;
			}
			if (pSelectRewadIcon[0] != null)
			{
				viewRect.height += 110f;
			}
			if (pSelectRewadIcon[2] != null)
			{
				viewRect.height += 80f;
			}
			pointReward = GUI.BeginScrollView(position13, pointReward, viewRect);
			int num4 = 0;
			GameObject manager = GlobalManager.GetManager(11);
			InventoryManagerScript inventoryManagerScript = (InventoryManagerScript)manager.GetComponent(typeof(InventoryManagerScript));
			if (pRewardIcon[0] != null)
			{
				if (currentReward.m_iBox1Choice <= 0)
				{
					Rect position28 = new Rect(10f, 5f, 500f, 20f);
					GUI.Label(position28, TextManager.GetStr("You will receive the following items") + ":");
				}
				else
				{
					Rect position29 = new Rect(10f, 5f, 500f, 20f);
					GUI.Label(position29, TextManager.GetStr("You can choose one the following items") + ":");
				}
				GUI.color = Color.white;
				num4 += 30;
				for (int l = 0; l < 4; l++)
				{
					GUI.color = Color.white;
					int num5 = l % 2;
					int num6 = l / 2;
					if (!pRewardIcon[l])
					{
						continue;
					}
					Rect position30 = new Rect(num5 * 260 + 10, num6 * 80 + num4, 250f, 76f);
					Rect position31 = new Rect(num5 * 260 + 20, num6 * 80 + num4 + 6, 64f, 64f);
					if (GUI.Button(position30, "", GUI.skin.GetStyle("TextField")))
					{
						SoundUtil.ButtonSound();
						SetPopupItem(0, l);
					}
					GUI.Label(position31, "", inventoryManagerScript.FFSlot);
					GUI.Label(position31, pRewardIcon[l], GUI.skin.GetStyle("IconButton"));
					string[] array = RewardItemNames1[l].Split(new char[1] { '\n' });
					Rect position32 = new Rect(num5 * 260 + 20 + 70, num6 * 80 + num4 + 6, 170f, 40f);
					GUI.Label(position32, array[0], GUI.skin.GetStyle("BigFont14"));
					GUI.color = Color.yellow;
					Rect position33 = new Rect(num5 * 260 + 20 + 70, num6 * 80 + num4 + 50, 170f, 40f);
					GUI.Label(position33, array[1], GUI.skin.GetStyle("TextArea"));
					if (currentReward.m_iBox1Choice > 0)
					{
						Rect position34 = new Rect(num5 * 260 + 223, num6 * 80 + num4 + 48, 22f, 22f);
						bool flag2 = GUI.Toggle(position34, bReward1[l], "");
						if (flag2 != bReward1[l])
						{
							SoundUtil.ButtonSound();
						}
						if (flag2 && CurrentMode == eJournalMode.eJM_Reward)
						{
							bReward1[l] = GetSelectedReward1();
						}
					}
				}
				if (pRewardIcon[0] != null)
				{
					num4 += 80;
				}
				if (pRewardIcon[2] != null)
				{
					num4 += 80;
				}
			}
			GUI.color = Color.white;
			if (currentReward.m_iCash > 0 || currentReward.m_iFusionMatter > 0)
			{
				int num7 = 0;
				if (currentReward.m_iFusionMatter > 0)
				{
					Rect position35 = new Rect(num7 * 260 + 10, num4, 250f, 76f);
					GUI.Label(position35, "", GUI.skin.GetStyle("TextField"));
					Rect position36 = new Rect(num7 * 260 + 20, num4 + 6, 64f, 64f);
					GUI.Label(position36, "", inventoryManagerScript.FFSlot);
					if (GUI.Button(position36, fmIcon, GUI.skin.GetStyle("IconButton")))
					{
						SoundUtil.ButtonSound();
					}
					Rect position37 = new Rect(num7 * 260 + 20 + 70, num4 + 6, 170f, 40f);
					GUI.Label(position37, currentReward.m_iFusionMatter.ToString(), GUI.skin.GetStyle("BigFont14"));
					Rect position38 = new Rect(num7 * 260 + 20 + 70, num4 + 16, 170f, 40f);
					GUI.Label(position38, TextManager.GetStr("FUSION MATTER"), GUI.skin.GetStyle("TextArea"));
					num7++;
				}
				if (currentReward.m_iCash > 0)
				{
					Rect position39 = new Rect(num7 * 260 + 10, num4, 250f, 76f);
					GUI.Label(position39, "", GUI.skin.GetStyle("TextField"));
					Rect position40 = new Rect(num7 * 260 + 20, num4 + 6, 64f, 64f);
					GUI.Label(position40, "", inventoryManagerScript.FFSlot);
					if (GUI.Button(position40, tarosIcon, GUI.skin.GetStyle("IconButton")))
					{
						SoundUtil.ButtonSound();
					}
					Rect position41 = new Rect(num7 * 260 + 20 + 70, num4 + 6, 170f, 40f);
					GUI.Label(position41, currentReward.m_iCash.ToString(), GUI.skin.GetStyle("BigFont14"));
					Rect position42 = new Rect(num7 * 260 + 20 + 70, num4 + 16, 170f, 40f);
					GUI.Label(position42, TextManager.GetStr("TAROS"), GUI.skin.GetStyle("TextArea"));
				}
				num4 += 80;
			}
			if (pSelectRewadIcon[0] != null)
			{
				if (currentReward.m_iBox2Choice <= 0)
				{
					Rect position43 = new Rect(5f, 5 + num4, 500f, 20f);
					GUI.Label(position43, TextManager.GetStr("You will receive the following items") + ":");
				}
				else
				{
					Rect position44 = new Rect(5f, 5 + num4, 500f, 20f);
					GUI.Label(position44, TextManager.GetStr("You can choose one the following items") + ":");
				}
				num4 += 30;
				for (int m = 0; m < 4; m++)
				{
					int num8 = m % 2;
					int num9 = m / 2;
					if (!pSelectRewadIcon[m])
					{
						continue;
					}
					Rect position45 = new Rect(num8 * 260 + 10, num9 * 80 + num4, 250f, 76f);
					GUI.Label(position45, "", GUI.skin.GetStyle("TextField"));
					Rect position46 = new Rect(num8 * 260 + 20, num9 * 80 + num4 + 6, 64f, 64f);
					GUI.Label(position46, "", inventoryManagerScript.FFSlot);
					if (GUI.Button(position46, pSelectRewadIcon[m], GUI.skin.GetStyle("IconButton")))
					{
						SoundUtil.ButtonSound();
						SetPopupItem(1, m);
					}
					string[] array2 = RewardItemNames2[m].Split(new char[1] { '\n' });
					Rect position47 = new Rect(num8 * 260 + 20 + 70, num9 * 80 + num4 + 6, 170f, 40f);
					GUI.Label(position47, array2[0], GUI.skin.GetStyle("BigFont14"));
					Rect position48 = new Rect(num8 * 260 + 20 + 70, num9 * 80 + num4 + 50, 170f, 40f);
					GUI.Label(position48, array2[1], GUI.skin.GetStyle("TextArea"));
					if (currentReward.m_iBox2Choice > 0)
					{
						Rect position49 = new Rect(num8 * 260 + 223, num9 * 80 + num4 + 48, 22f, 22f);
						bool flag3 = GUI.Toggle(position49, bReward2[m], "");
						if (flag3 != bReward2[m])
						{
							SoundUtil.ButtonSound();
						}
						if (flag3 && CurrentMode == eJournalMode.eJM_Reward)
						{
							bReward2[m] = GetSelectedReward2();
						}
					}
				}
			}
			GUI.EndScrollView();
		}
		switch (CurrentMode)
		{
		case eJournalMode.eJM_Allow:
		{
			Rect position52 = new Rect(16f, 578f, 190f, 25f);
			if (GUI.Button(position52, TextManager.GetStr("DECLINE"), GUI.skin.GetStyle("RedButton")) && !cntutorialscript.bTutorial)
			{
				SoundUtil.Playsound("Mission_Decline");
				EndMode();
			}
			Rect position53 = new Rect(339f, 551f, 218f, 85f);
			if (GUI.Button(position53, TextManager.GetStr("ACCEPT MISSION"), GUI.skin.GetStyle("acceptbut")) && !cntutorialscript.IsLock(cntutorialscript.eLock.Mouse))
			{
				if (!CheckMissionSlot(currentMission.m_iHMissionType))
				{
					cnSystemMessageManager.SendSystemMessageBox(gameObject, 156, "", "", (string[])null);
					return;
				}
				Send(send: true, currentMission.m_iHTaskID);
				cnEvent cnEvent4 = new cnEvent(12, 5);
				cnEvent4[0] = currentMission.m_iHTaskID;
				cnEvent4[1] = currentMission.m_iHNPCID;
				cnEvent.SendEvent(cnEvent4);
				SoundUtil.Playsound("Mission_Accepted");
			}
			break;
		}
		case eJournalMode.eJM_ActiveMission:
			if (iSelectTab == 0)
			{
				if (currentMission.m_iHMissionType != 2 && GUI.Button(rectdelMissionBut, TextManager.GetStr("DELETE MISSION"), GUI.skin.GetStyle("RedButton")) && !cntutorialscript.bTutorial)
				{
					SoundUtil.Playsound("Abandon_Mission");
					cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_DeleteMission, gameObject, "DeleteMission", "", "Delete\n " + MissionName + "\nThis mission will no longer appear in your mission journal,\nbut you can get it again later by visiting the mission giver.");
				}
				if ((SelectMission == null || SelectMission.GetMe().m_iHMissionID != currentMission.m_iHMissionID) && GUI.Button(rectMakeCurBut, TextManager.GetStr("MAKE CURRENT MISSION")))
				{
					SoundUtil.ButtonSound();
					cnEvent cnEvent3 = new cnEvent(12, 18);
					cnEvent3[0] = currentMission.m_iHMissionID;
					cnEvent.SendEvent(cnEvent3);
					GetSelectMission();
				}
			}
			break;
		case eJournalMode.eJM_Reward:
		{
			Rect position50 = new Rect(16f, 578f, 190f, 25f);
			if (GUI.Button(position50, TextManager.GetStr("CANCEL"), pMenuSkin.GetStyle("CancelButton")) && !cntutorialscript.bTutorial)
			{
				SoundUtil.ButtonSound();
				EndMode();
			}
			Rect position51 = new Rect(319f, 551f, 233f, 70f);
			if (GUI.Button(position51, TextManager.GetStr("COMPLETE MISSION"), GUI.skin.GetStyle("acceptbut")) && !cntutorialscript.IsLock(cntutorialscript.eLock.Mouse))
			{
				CheckComplete();
			}
			break;
		}
		}
		GUI.EndGroup();
		GUI.color = color;
	}

	private bool CheckMissionSlot(int iMissionType)
	{
		if (iMissionType < 1 || iMissionType > 3)
		{
			return false;
		}
		cnEvent cnEvent2 = new cnEvent(12, 0);
		cnEvent.SendEvent(cnEvent2);
		ArrayList arrayList = (ArrayList)cnEvent2[0];
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (cnMissionNode item in arrayList)
		{
			if (item != null && item.GetMe() != null)
			{
				switch (item.GetMe().m_iHMissionType)
				{
				case 1:
					num++;
					break;
				case 2:
					num2++;
					break;
				case 3:
					num3++;
					break;
				}
			}
		}
		switch (iMissionType)
		{
		case 1:
			if (1 <= num)
			{
				return false;
			}
			break;
		case 2:
			if (1 <= num2)
			{
				return false;
			}
			break;
		case 3:
			if (4 <= num3)
			{
				return false;
			}
			break;
		default:
			return false;
		}
		return true;
	}

	private void DeleteMission()
	{
		cnEvent cnEvent2 = new cnEvent(12, 0);
		cnEvent.SendEvent(cnEvent2);
		ArrayList arrayList = (ArrayList)cnEvent2[0];
		foreach (cnMissionNode item in arrayList)
		{
			if (item.GetMissionID() == currentMission.m_iHMissionID)
			{
				Send(send: true, currentMission.m_iHTaskID);
				cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_TASK_STOP
				{
					iTaskNum = currentMission.m_iHTaskID
				}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TASK_STOP)), iPackID: 318767122);
			}
		}
	}

	private void CheckComplete()
	{
		if (GetSelectedReward1() && GetSelectedReward2())
		{
			sP_CL2FE_REQ_PC_TASK_END sP_CL2FE_REQ_PC_TASK_END2 = new sP_CL2FE_REQ_PC_TASK_END
			{
				iTaskNum = currentMission.m_iHTaskID
			};
			cnEvent cnEvent2 = new cnEvent(4, 3);
			cnEvent2[0] = currentMission.m_iHTerminatorNPCID;
			cnEvent.SendEvent(cnEvent2);
			if (cnEvent2[0] != null)
			{
				Transform transform = (Transform)cnEvent2[0];
				if ((bool)transform)
				{
					Status status = transform.GetComponent(typeof(Status)) as Status;
					sP_CL2FE_REQ_PC_TASK_END2.iNPC_ID = status.iID;
				}
			}
			if (currentMission.m_iHTaskType == 6 && 0 < currentMission.m_iCSUDEFNPCID)
			{
				cnEvent2 = new cnEvent(4, 3);
				cnEvent2[0] = currentMission.m_iHTerminatorNPCID;
				cnEvent.SendEvent(cnEvent2);
				if (cnEvent2[0] != null)
				{
					Transform transform2 = (Transform)cnEvent2[0];
					Status status2 = transform2.GetComponent(typeof(Status)) as Status;
					if (null != status2)
					{
						sP_CL2FE_REQ_PC_TASK_END2.iEscortNPC_ID = status2.iID;
					}
				}
			}
			for (int i = 0; i < 4; i++)
			{
				if (bReward1[i])
				{
					sP_CL2FE_REQ_PC_TASK_END2.iBox1Choice |= (sbyte)(1 << i);
				}
				if (bReward2[i])
				{
					sP_CL2FE_REQ_PC_TASK_END2.iBox2Choice |= (sbyte)(1 << i);
				}
			}
			Send(send: true, currentMission.m_iHTaskID);
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TASK_END)), 318767116, sP_CL2FE_REQ_PC_TASK_END2);
		}
		else
		{
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 90, "", "", (string[])null);
		}
	}

	private void SortMission(ArrayList mission)
	{
		GuideArray.Clear();
		NanoArray.Clear();
		NormalArray.Clear();
		foreach (cnMissionNode item in mission)
		{
			MissionElement me = item.GetMe();
			MissionJournalElement missionJournalElement = new MissionJournalElement();
			missionJournalElement.mission = item;
			missionJournalElement.MissionName = missionTableScript.m_pMissionStringData[me.m_iHMissionName].m_pstrNameString;
			missionJournalElement.MissionDescription = missionTableScript.m_pMissionStringData[missionTableScript.m_pJournalData[me.m_iSTJournalIDAdd].m_iMissionSummary].m_pstrNameString;
			string text = "";
			if (me.m_iHJournalNPCID > 0)
			{
				missionJournalElement.pIcon = GetItemIcon(30, me.m_iHJournalNPCID, ref text);
			}
			switch (me.m_iHMissionType)
			{
			case 1:
				GuideArray.Add(missionJournalElement);
				break;
			case 2:
				NanoArray.Add(missionJournalElement);
				break;
			case 3:
				NormalArray.Add(missionJournalElement);
				break;
			}
		}
	}

	private void DoWindowRight()
	{
		GUI.skin = pMenuRSkin;
		Rect rightBox = RightBox;
		Rect position = new Rect(WindowRect.width - 40f, rightBox.y, 32f, 32f);
		if (GUI.Button(position, "", GUI.skin.GetStyle("CloseButton")))
		{
			SoundUtil.ButtonSound();
			EndMode();
		}
		Rect position2 = new Rect(WindowRect.width - 50f, 608f, 30f, 30f);
		if (GUI.Button(position2, ""))
		{
			SoundUtil.ButtonSound();
			cnEvent sendevent = new cnEvent(2, 21);
			cnEvent.SendEvent(sendevent, 46);
		}
		if (CurrentMode == eJournalMode.eJM_Allow || CurrentMode == eJournalMode.eJM_Reward)
		{
			GUI.Box(RightBox, TextManager.GetStr("Active Mission List"), GUI.skin.GetStyle("AllowTab"));
		}
		else if (bActiveMode[0])
		{
			Rect position3 = new Rect(680f, 11f, 100f, 30f);
			if (GUI.Toggle(position3, bActiveMode[1], TextManager.GetStr("Completed"), GUI.skin.GetStyle("Tab2")))
			{
				SoundUtil.Playsound("Tab_Click01");
				SetActiveMode(1);
			}
			GUI.Box(RightBox, TextManager.GetStr("Active"), GUI.skin.GetStyle("Active_Tab"));
		}
		else
		{
			Rect position4 = new Rect(597f, 11f, 100f, 30f);
			if (GUI.Toggle(position4, bActiveMode[0], TextManager.GetStr("Active"), GUI.skin.GetStyle("Tab1")))
			{
				SoundUtil.Playsound("Tab_Click01");
				SetActiveMode(0);
			}
			GUI.Box(RightBox, TextManager.GetStr("Completed"), GUI.skin.GetStyle("Compl_Tab"));
		}
		GUI.BeginGroup(RightBox);
		if (iSelectTab == 0)
		{
			Rect viewRect = new Rect(0f, 0f, 350f, 0f);
			viewRect.height += 110f;
			viewRect.height += NanoArray.Count * 71;
			viewRect.height += (1 - NanoArray.Count) * 42;
			viewRect.height += GuideArray.Count * 71;
			viewRect.height += (1 - GuideArray.Count) * 42;
			viewRect.height += NormalArray.Count * 71;
			viewRect.height += (4 - NormalArray.Count) * 42;
			int num = 5;
			Rect position5 = new Rect(11f, 40f, 368f, 558f);
			pointScroll = GUI.BeginScrollView(position5, pointScroll, viewRect);
			Rect position6 = new Rect(5f, num, 300f, 24f);
			GUI.Label(position6, new GUIContent(" " + TextManager.GetStr("NANO MISSION"), pMissionIcon[5]), GUI.skin.GetStyle("BigFont16"));
			Rect position7 = new Rect(290f, num, 100f, 20f);
			GUI.Label(position7, NanoArray.Count + "/" + 1.ToString(), GUI.skin.GetStyle("BigFont16"));
			num += 20;
			num = RenderActive(NanoArray, num, 1);
			if (ownStatus == null || ownStatus.iGuide == 0)
			{
				Rect position8 = new Rect(5f, num, 300f, 24f);
				GUI.Label(position8, new GUIContent(" " + TextManager.GetStr("GUIDE MISSION"), pMissionIcon[4]), GUI.skin.GetStyle("BigFont16"));
			}
			else
			{
				Rect position9 = new Rect(5f, num, 300f, 24f);
				GUI.Label(position9, new GUIContent(" " + TextManager.GetStr("GUIDE MISSION"), pMissionIcon[ownStatus.iGuide - 1]), GUI.skin.GetStyle("BigFont16"));
			}
			Rect position10 = new Rect(290f, num, 100f, 20f);
			GUI.Label(position10, GuideArray.Count + "/" + 1.ToString(), GUI.skin.GetStyle("BigFont16"));
			num += 20;
			num = RenderActive(GuideArray, num, 1);
			Rect position11 = new Rect(5f, num, 300f, 24f);
			GUI.Label(position11, new GUIContent(" " + TextManager.GetStr("WORLD MISSIONS"), pMissionIcon[6]), GUI.skin.GetStyle("BigFont16"));
			Rect position12 = new Rect(290f, num, 100f, 20f);
			GUI.Label(position12, NormalArray.Count + "/" + 4.ToString(), GUI.skin.GetStyle("BigFont16"));
			num += 20;
			num = RenderActive(NormalArray, num, 4);
			GUI.EndScrollView();
		}
		else
		{
			Rect viewRect2 = new Rect(0f, 0f, 350f, 0f);
			viewRect2.height += 140f;
			if (bNanoExpand)
			{
				viewRect2.height += NanoArray.Count * 71;
			}
			if (bGuideExpand)
			{
				viewRect2.height += GuideArray.Count * 71;
			}
			if (bNormalExpand)
			{
				viewRect2.height += NormalArray.Count * 71;
			}
			int num2 = 5;
			Rect position13 = new Rect(11f, 40f, 368f, 558f);
			pointScroll = GUI.BeginScrollView(position13, pointScroll, viewRect2);
			Rect position14 = new Rect(5f, num2, 22f, 22f);
			bool flag = GUI.Toggle(position14, bNanoExpand, "");
			if (flag != bNanoExpand)
			{
				SoundUtil.ButtonSound();
				bNanoExpand = flag;
			}
			Rect position15 = new Rect(30f, num2, 250f, 24f);
			GUI.Label(position15, new GUIContent(" " + TextManager.GetStr("NANO MISSION"), pMissionIcon[5]), GUI.skin.GetStyle("BigFont16"));
			Rect position16 = new Rect(290f, num2, 100f, 20f);
			GUI.Label(position16, NanoArray.Count.ToString(), GUI.skin.GetStyle("BigFont16"));
			num2 += 30;
			if (bNanoExpand)
			{
				num2 = RenderComplete(NanoArray, num2);
			}
			num2 += 10;
			Rect position17 = new Rect(5f, num2, 22f, 22f);
			flag = GUI.Toggle(position17, bGuideExpand, "");
			if (flag != bGuideExpand)
			{
				SoundUtil.ButtonSound();
				bGuideExpand = flag;
			}
			if (ownStatus == null || ownStatus.iGuide == 0)
			{
				Rect position18 = new Rect(30f, num2, 250f, 24f);
				GUI.Label(position18, new GUIContent(" " + TextManager.GetStr("GUIDE MISSION"), pMissionIcon[4]), GUI.skin.GetStyle("BigFont16"));
			}
			else
			{
				Rect position19 = new Rect(30f, num2, 250f, 24f);
				GUI.Label(position19, new GUIContent(" " + TextManager.GetStr("GUIDE MISSION"), pMissionIcon[ownStatus.iGuide - 1]), GUI.skin.GetStyle("BigFont16"));
			}
			Rect position20 = new Rect(290f, num2, 100f, 20f);
			GUI.Label(position20, GuideArray.Count.ToString(), GUI.skin.GetStyle("BigFont16"));
			num2 += 30;
			if (bGuideExpand)
			{
				num2 = RenderComplete(GuideArray, num2);
			}
			num2 += 10;
			Rect position21 = new Rect(5f, num2, 22f, 22f);
			flag = GUI.Toggle(position21, bNormalExpand, "");
			if (flag != bNormalExpand)
			{
				SoundUtil.ButtonSound();
				bNormalExpand = flag;
			}
			Rect position22 = new Rect(30f, num2, 250f, 24f);
			GUI.Label(position22, new GUIContent(" " + TextManager.GetStr("WORLD MISSIONS"), pMissionIcon[6]), GUI.skin.GetStyle("BigFont16"));
			Rect position23 = new Rect(290f, num2, 100f, 20f);
			GUI.Label(position23, NormalArray.Count.ToString(), GUI.skin.GetStyle("BigFont16"));
			num2 += 30;
			if (bNormalExpand)
			{
				num2 = RenderComplete(NormalArray, num2);
			}
			GUI.EndScrollView();
		}
		Rect position24 = new Rect(5f, 32f, 350f, 571f);
		GUI.Box(position24, "", GUI.skin.GetStyle("window"));
		GUI.EndGroup();
	}

	private int RenderActive(ArrayList arList, int y, int max)
	{
		Color color = GUI.color;
		int num = 0;
		foreach (MissionJournalElement ar in arList)
		{
			bool flag = false;
			if (SelectMission != null && SelectMission.GetMe().m_iHMissionID == ar.mission.GetMe().m_iHMissionID)
			{
				flag = true;
				Rect position = new Rect(5f, y, 126f, 19f);
				GUI.DrawTexture(position, CurrentMissionTex);
				y += 10;
			}
			string pstrNameString = missionTableScript.m_pMissionStringData[ar.mission.GetMe().m_iHCurrentObjective].m_pstrNameString;
			if (ar.mission.GetMe().m_iHTaskID == currentMission.m_iHTaskID && (CurrentMode == eJournalMode.eJM_ActiveMission || CurrentMode == eJournalMode.eJM_CompletedMission))
			{
				Rect position2 = new Rect(311f, y + 32, 22f, 22f);
				bool flag2 = GUI.Toggle(position2, flag, "", GUI.skin.GetStyle("IconToggle"));
				Rect position3 = new Rect(6f, y, 330f, 86f);
				if (GUI.Button(position3, "", GUI.skin.GetStyle("MissionBack")))
				{
					SetCurrentMission(ar.mission.GetMe());
					SoundUtil.ButtonSound();
				}
				Rect position4 = new Rect(3f, y - 3, 336f, 92f);
				GUI.Box(position4, "", GUI.skin.GetStyle("TextArea"));
				Rect position5 = new Rect(10f, y + 10, 68f, 68f);
				GUI.Label(position5, NpcTexture, GUI.skin.GetStyle("npcicon"));
				Rect position6 = new Rect(85f, y + 5, 200f, 35f);
				GUI.Label(position6, ar.MissionName, GUI.skin.GetStyle("Box"));
				Rect position7 = new Rect(85f, y + 35, 200f, 50f);
				GUI.Label(position7, pstrNameString);
				Rect position8 = new Rect(311f, y + 32, 22f, 22f);
				GUI.Toggle(position8, flag, "", GUI.skin.GetStyle("IconToggle"));
				if (flag2 != flag)
				{
					SoundUtil.ButtonSound();
					if (flag2 && !flag)
					{
						SelectMission = ar.mission;
						cnEvent cnEvent2 = new cnEvent(12, 18);
						cnEvent2[0] = ar.mission.GetMe().m_iHMissionID;
						cnEvent.SendEvent(cnEvent2);
					}
				}
				if ((float)(y + 30) - pointScroll.y < 528f && (float)(y + 30) - pointScroll.y > 0f)
				{
					Rect position9 = new Rect(-23f, 30 + y, 30f, 22f);
					GUI.DrawTexture(position9, currectPointTex);
				}
				y += 101;
			}
			else
			{
				Rect position10 = new Rect(311f, y + 20, 22f, 22f);
				bool flag3 = GUI.Toggle(position10, flag, "", GUI.skin.GetStyle("IconToggle"));
				Rect position11 = new Rect(6f, y, 330f, 56f);
				if (GUI.Button(position11, "", GUI.skin.GetStyle("MissionBack")))
				{
					if (CurrentMode == eJournalMode.eJM_ActiveMission || CurrentMode == eJournalMode.eJM_CompletedMission)
					{
						SetCurrentMission(ar.mission.GetMe());
					}
					SoundUtil.ButtonSound();
				}
				if (flag)
				{
					Rect position12 = new Rect(3f, y - 3, 336f, 62f);
					GUI.Box(position12, "", GUI.skin.GetStyle("TextField"));
				}
				Rect position13 = new Rect(15f, y + 5, 280f, 25f);
				GUI.Label(position13, ar.MissionName, GUI.skin.GetStyle("BigFont14"));
				Rect position14 = new Rect(15f, y + 25, 280f, 30f);
				GUI.Label(position14, pstrNameString);
				Rect position15 = new Rect(311f, y + 20, 22f, 22f);
				GUI.Toggle(position15, flag, "", GUI.skin.GetStyle("IconToggle"));
				if (flag3 != flag && (CurrentMode == eJournalMode.eJM_ActiveMission || CurrentMode == eJournalMode.eJM_CompletedMission))
				{
					SoundUtil.ButtonSound();
					if (flag3 && !flag)
					{
						SelectMission = ar.mission;
						cnEvent cnEvent3 = new cnEvent(12, 18);
						cnEvent3[0] = ar.mission.GetMe().m_iHMissionID;
						cnEvent.SendEvent(cnEvent3);
					}
				}
				y += 71;
			}
			num++;
		}
		for (int i = num; i < max; i++)
		{
			Color white = Color.white;
			white.a = 0.5f;
			GUI.color = white;
			Rect position16 = new Rect(6f, y, 330f, 27f);
			GUI.Box(position16, "", GUI.skin.GetStyle("MissionBack"));
			GUI.color = Color.white;
			y += 42;
		}
		return y;
	}

	private void SortCompleteMissionArrayList(ref ArrayList missionList)
	{
		if (sortedCompleteMissionCount == missionList.Count)
		{
			return;
		}
		SortedList<int, SortedList<string, MissionJournalElement>> sortedList = new SortedList<int, SortedList<string, MissionJournalElement>>();
		int num = 0;
		foreach (MissionJournalElement mission in missionList)
		{
			num = mission.mission.GetMe().m_iCTRReqLvMin;
			if (sortedList.ContainsKey(num))
			{
				sortedList[num].Add(mission.MissionName, mission);
				continue;
			}
			SortedList<string, MissionJournalElement> sortedList2 = new SortedList<string, MissionJournalElement>();
			sortedList2.Add(mission.MissionName, mission);
			sortedList.Add(num, sortedList2);
		}
		missionList.Clear();
		int num2 = num;
		IEnumerator enumerator2 = sortedList.Values.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			IEnumerator enumerator3 = ((SortedList<string, MissionJournalElement>)enumerator2.Current).Values.GetEnumerator();
			while (enumerator3.MoveNext())
			{
				missionList.Add((MissionJournalElement)enumerator3.Current);
			}
		}
		sortedCompleteMissionCount = missionList.Count;
	}

	private int RenderComplete(ArrayList arList, int y)
	{
		SortCompleteMissionArrayList(ref arList);
		foreach (MissionJournalElement ar in arList)
		{
			if (ar.mission.GetMe().m_iHTaskID == currentMission.m_iHTaskID && (CurrentMode == eJournalMode.eJM_ActiveMission || CurrentMode == eJournalMode.eJM_CompletedMission))
			{
				Rect position = new Rect(6f, y, 330f, 86f);
				if (GUI.Button(position, "", GUI.skin.GetStyle("MissionBack")))
				{
					SetCurrentMission(ar.mission.GetMe());
					SoundUtil.ButtonSound();
				}
				Rect position2 = new Rect(3f, y - 3, 336f, 92f);
				GUI.Box(position2, "", GUI.skin.GetStyle("TextArea"));
				Rect position3 = new Rect(10f, y + 10, 68f, 68f);
				GUI.Label(position3, NpcTexture, GUI.skin.GetStyle("npcicon"));
				Rect position4 = new Rect(85f, y + 5, 200f, 30f);
				GUI.Label(position4, " " + ar.MissionName, GUI.skin.GetStyle("BigFont14"));
				Rect position5 = new Rect(85f, y + 35, 200f, 50f);
				GUI.Label(position5, ar.MissionDescription);
				if ((float)(y + 30) - pointScroll.y < 528f && (float)(y + 30) - pointScroll.y > 0f)
				{
					Rect position6 = new Rect(-23f, 30 + y, 30f, 22f);
					GUI.DrawTexture(position6, currectPointTex);
				}
				y += 101;
				continue;
			}
			Rect position7 = new Rect(6f, y, 330f, 56f);
			if (GUI.Button(position7, "", GUI.skin.GetStyle("MissionBack")))
			{
				if (CurrentMode == eJournalMode.eJM_ActiveMission || CurrentMode == eJournalMode.eJM_CompletedMission)
				{
					SetCurrentMission(ar.mission.GetMe());
				}
				SoundUtil.ButtonSound();
			}
			Rect position8 = new Rect(15f, y + 5, 280f, 30f);
			GUI.Label(position8, " " + ar.MissionName, GUI.skin.GetStyle("BigFont14"));
			Rect position9 = new Rect(15f, y + 25, 280f, 30f);
			GUI.Label(position9, ar.MissionDescription);
			y += 71;
		}
		return y;
	}

	private void SetActive(bool bForce)
	{
		eJournalMode eJournalMode2 = eJournalMode.eJM_ActiveMission;
		if (iSelectTab == 1)
		{
			eJournalMode2 = eJournalMode.eJM_CompletedMission;
		}
		if (eJournalMode2 == CurrentMode && !bForce)
		{
			return;
		}
		if ((CurrentMode == eJournalMode.eJM_ActiveMission || CurrentMode == eJournalMode.eJM_CompletedMission) && !bForce)
		{
			CurrentMode = eJournalMode2;
		}
		if (iSelectTab == 0)
		{
			cnEvent cnEvent2 = new cnEvent(12, 0);
			cnEvent.SendEvent(cnEvent2);
			ArrayList mission = (ArrayList)cnEvent2[0];
			SortMission(mission);
			if (CurrentMode == eJournalMode.eJM_ActiveMission)
			{
				Logger.Log("active");
				SetCurrentMission(null);
			}
		}
		else
		{
			cnEvent cnEvent3 = new cnEvent(12, 1);
			cnEvent.SendEvent(cnEvent3);
			ArrayList arrayList = (ArrayList)cnEvent3[0];
			SortMission(arrayList);
			if (CurrentMode == eJournalMode.eJM_CompletedMission)
			{
				if (arrayList.Count > 0)
				{
					cnMissionNode cnMissionNode2 = (cnMissionNode)arrayList[0];
					SetCurrentMission(cnMissionNode2.GetMe());
				}
				else
				{
					currentReward = null;
					currentMission = null;
				}
			}
		}
		bNormalExpand = true;
		bNanoExpand = true;
		bGuideExpand = true;
	}

	private void DoWindowPopUP()
	{
		GUI.skin = pMenuSkin;
		if (!bPopMenu)
		{
			return;
		}
		Rect wRect = ItemPopRect;
		if (rewardItem.iType <= 6 || rewardItem.iType == 10)
		{
			wRect.y = (WindowRect.height - ItemPopRect.height) / 2f;
			if ((bool)rewardItem.Icon && (bool)equipItem.Icon && (bool)backupItem.Icon)
			{
				wRect.x = (WindowRect.width - (ItemPopRect.width * 3f + 30f)) / 2f;
			}
			else if ((bool)rewardItem.Icon && ((bool)equipItem.Icon || (bool)backupItem.Icon))
			{
				wRect.x = (WindowRect.width - (ItemPopRect.width * 2f + 15f)) / 2f;
			}
			else
			{
				wRect.x = (WindowRect.width - ItemPopRect.width) / 2f;
			}
		}
		else
		{
			wRect = ItemPopRectSmall;
			wRect.y = (WindowRect.height - ItemPopRectSmall.height) / 2f;
			if ((bool)rewardItem.Icon && (bool)equipItem.Icon && (bool)backupItem.Icon)
			{
				wRect.x = (WindowRect.width - (ItemPopRectSmall.width * 3f + 30f)) / 2f;
			}
			else if ((bool)rewardItem.Icon && ((bool)equipItem.Icon || (bool)backupItem.Icon))
			{
				wRect.x = (WindowRect.width - (ItemPopRectSmall.width * 2f + 15f)) / 2f;
			}
			else
			{
				wRect.x = (WindowRect.width - ItemPopRectSmall.width) / 2f;
			}
		}
		DoInfo(rewardItem, equipItem, wRect, TextManager.GetStr("Reward"));
		if ((bool)equipItem.Icon)
		{
			wRect.x += wRect.width + 15f;
			DoInfo(equipItem, null, wRect, TextManager.GetStr("Equipped"));
		}
		if ((bool)backupItem.Icon)
		{
			wRect.x += wRect.width + 15f;
			DoInfo(backupItem, null, wRect, TextManager.GetStr("Backup"));
		}
	}

	private void DoInfo(cnItemDisplayInfo item, cnItemDisplayInfo tempitem, Rect wRect, string title)
	{
		if (item.Icon == null)
		{
			return;
		}
		if (item.iType <= 6 || item.iType == 10)
		{
			Rect position = new Rect(wRect.x + 2f, wRect.y + 170f, 305f, 84f);
			GUI.DrawTexture(wRect, PopupBackTexture);
			if (item.iType != 10)
			{
				GUI.DrawTexture(position, equipTexture);
			}
		}
		else
		{
			GUI.DrawTexture(wRect, PopupSmallBack);
		}
		GUI.BeginGroup(wRect);
		if (GUI.Button(exitButtonRect, "", GUI.skin.GetStyle("CloseButton")))
		{
			SoundUtil.ButtonSound();
			bPopMenu = false;
		}
		GameObject manager = GlobalManager.GetManager(11);
		InventoryManagerScript inventoryManagerScript = (InventoryManagerScript)manager.GetComponent(typeof(InventoryManagerScript));
		GUI.color = Color.black;
		GUI.Label(TitleRect, title, GUI.skin.GetStyle("bigfont14"));
		GUI.color = Color.white;
		GUI.Label(IconRect, "", inventoryManagerScript.FFSlot);
		GUI.Label(IconRect, item.Icon);
		if (item.iType <= 3)
		{
			short num = (short)((item.iOpt >> 16) & 0xFFFF);
			if (localized.combine == eCombine.eUse && num > 0)
			{
				Rect position2 = new Rect(IconRect.x + 36f, IconRect.y + 36f, 26f, 26f);
				GUI.Label(position2, "", "combi");
			}
			if (localized.korEnchant == eKorEnchant.eUse && (item.iOpt & 0xFFFF) > 1)
			{
				int num2 = item.iOpt & 0xFFFF;
				num2--;
				Rect position3 = new Rect(IconRect.x, IconRect.y + 52f, 25f, 12f);
				GUI.Label(position3, "+" + num2, "enchantlevel");
			}
		}
		GUILayout.BeginArea(NameRect);
		GUILayout.Label(item.Name, GUI.skin.GetStyle("bigfont14"));
		if (item.iType <= 6 || item.iType == 10)
		{
			GUI.color = Color.yellow;
			GUILayout.Label(TextManager.GetStr("level") + " " + item.iLevel, GUI.skin.GetStyle("bigfont14"));
			GUI.color = Color.white;
		}
		GUILayout.FlexibleSpace();
		GUILayout.EndArea();
		GUI.Label(DescriptRect, item.Description);
		if (item.iType <= 6 || item.iType == 10)
		{
			GUIStyle gUIStyle = new GUIStyle(GUI.skin.GetStyle("bigfont14"));
			gUIStyle.alignment = TextAnchor.MiddleCenter;
			if (tempitem != null && tempitem.Icon != null)
			{
				SetColor(tempitem.iPointRat, item.iPointRat);
			}
			else
			{
				SetColor(-1000, item.iPointRat);
			}
			GUI.Label(rectOneLabel, item.iPointRat.ToString(), gUIStyle);
			if (tempitem != null && tempitem.Icon != null)
			{
				SetColor(tempitem.iGroupRat, item.iGroupRat);
			}
			else
			{
				SetColor(-1000, item.iGroupRat);
			}
			GUI.Label(rectGroupLabel, item.iGroupRat.ToString(), gUIStyle);
			if (tempitem != null && tempitem.Icon != null)
			{
				SetColor(tempitem.iDefenseRat, item.iDefenseRat);
			}
			else
			{
				SetColor(-1000, item.iDefenseRat);
			}
			GUI.Label(rectDefenseLabel, item.iDefenseRat.ToString(), gUIStyle);
			GUI.color = Color.white;
			GUI.Label(rectStatusLabel, TextManager.GetStr("Info"), GUI.skin.GetStyle("bigfont14"));
			GUILayout.BeginArea(InfoRect);
			GUILayout.Label(TextManager.GetStr("STATS"), GUI.skin.GetStyle("bigfont14"));
			DrawInfo(TextManager.GetStr("Type"), item.TypeName);
			DrawInfo(TextManager.GetStr("Range"), item.RateOfFire);
			DrawInfo(TextManager.GetStr("Rarity"), item.Rarity);
			DrawInfo(TextManager.GetStr("Trade availability"), item.Trade);
			GUILayout.EndArea();
		}
		GUI.EndGroup();
	}

	private void SetColor(int iTempNum, int iNum)
	{
		if (iTempNum > -1000)
		{
			if (iTempNum > iNum)
			{
				GUI.color = Color.red;
			}
			else if (iTempNum == iNum)
			{
				GUI.color = Color.white;
			}
			else
			{
				GUI.color = Color.green;
			}
		}
		else
		{
			GUI.color = Color.white;
		}
	}

	private void DrawStat(string name, int iTempNum, int iNum)
	{
		GUILayout.BeginHorizontal();
		GUILayout.Label(name, GUI.skin.GetStyle("RightLabel"), GUILayout.Width(130f), GUILayout.Height(20f));
		if (iTempNum > -1000)
		{
			if (iTempNum > iNum)
			{
				GUI.color = Color.red;
			}
			else if (iTempNum == iNum)
			{
				GUI.color = Color.white;
			}
			else
			{
				GUI.color = Color.green;
			}
		}
		else
		{
			GUI.color = Color.white;
		}
		GUILayout.Label(iNum.ToString(), GUI.skin.GetStyle("CenterLabel"), GUILayout.Width(160f), GUILayout.Height(20f));
		GUI.color = Color.white;
		GUILayout.EndHorizontal();
	}

	private void DrawInfo(string name, string info)
	{
		GUILayout.BeginHorizontal();
		GUILayout.Label(name, GUI.skin.GetStyle("RightLabel"), GUILayout.Width(130f), GUILayout.Height(20f));
		if (info == TextManager.GetStr("N/A"))
		{
			GUI.color = Color.blue;
		}
		GUILayout.Label(info, GUI.skin.GetStyle("CenterLabel"), GUILayout.Width(160f), GUILayout.Height(20f));
		GUI.color = Color.white;
		GUILayout.EndHorizontal();
	}

	private void SetPopupItem(int iRewardType, int iSlot)
	{
		if (currentReward == null)
		{
			return;
		}
		bPopMenu = true;
		int iItemID;
		int num;
		if (iRewardType == 0)
		{
			iItemID = currentReward.m_iMissionRewardItemID[iSlot];
			num = currentReward.m_iMissionRewarItemType[iSlot];
		}
		else
		{
			iItemID = currentReward.m_iMissionRewardItemID2[iSlot];
			num = currentReward.m_iMissionRewardItemType2[iSlot];
		}
		equipItem.Icon = null;
		backupItem.Icon = null;
		rewardItem.SetData(num, iItemID, 1);
		Transform player = UserContainer.GetPlayer();
		cnAvatarStatus cnAvatarStatus2 = player.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		if (num > 6 && num != 10)
		{
			return;
		}
		int num2 = cnAvatarStatus2.iEquipAttri[AvatarUtil.GetItemTypeToSlotNumber(num)];
		if (num2 > 0)
		{
			cnEvent cnEvent2 = new cnEvent(5, 16, 0);
			cnEvent.SendEvent(cnEvent2, 0, 0, num);
			OCSlotEntity oCSlotEntity = (OCSlotEntity)cnEvent2[0];
			equipItem.SetData(num, num2, oCSlotEntity.Item.iItemOpt);
		}
		if (num == 0)
		{
			num2 = cnAvatarStatus2.iEquipAttri[7];
			cnEvent cnEvent3 = new cnEvent(5, 16, 0);
			cnEvent.SendEvent(cnEvent3, 0, 0, 7);
			OCSlotEntity oCSlotEntity2 = (OCSlotEntity)cnEvent3[0];
			if (num2 > 0)
			{
				backupItem.SetData(num, num2, 1);
			}
		}
	}

	private void Send(bool send, int iTaskID)
	{
		iSendTaskID = iTaskID;
		bSendPacket = send;
	}
}

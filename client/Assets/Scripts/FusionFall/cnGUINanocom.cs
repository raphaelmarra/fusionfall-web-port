using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Threading;
using UnityEngine;

public class cnGUINanocom : MonoBehaviour
{
	private ArrayList ButtonName = new ArrayList();

	public Texture[] mapIcons = new Texture[33];

	public GUISkin pMenuSkin;

	public Texture rtBackImage;

	public Texture rtBackImage2Left;

	public Texture rtBackImage2Right;

	public Texture rtNewBackImage;

	public Texture rtAlarmImage;

	public Texture FMBar;

	public Texture FMBarRight;

	public Texture bonusFMBar;

	public Texture bonusFMBarRight;

	public Texture restFMBar;

	public Texture restFMBarRight;

	public Texture backMenuTexture;

	public Texture LineEffect;

	public Material minimapMaterial;

	private Material minimapMat;

	public Texture plusTexture;

	public Texture minusTexture;

	public Texture mailTexture;

	public Texture NanoComNPCBg;

	public Texture NanoComNanoBg;

	public Texture NanoComUserBg;

	public Texture NanoComEtcBg;

	public Texture MinimapAlpha;

	public Texture RingTexture;

	public Texture blackBack;

	public Texture EmailNoticeTexture;

	public Texture EmailNoticeTextureOver;

	public Texture TaskBustTexture;

	public Texture BoxAlpha;

	private float fRingEffectTime;

	public Texture BonusTexture;

	private bool bNewMail;

	public float fEMailAlarmTime;

	public bool bViewMenu;

	public float fSlideMenu;

	public bool bViewWayPoint;

	public bool bViewShiny;

	public bool bViewMob;

	public Vector3 WayPointpt;

	public float fNanoMessageTime = 20f;

	public Rect minimapRect;

	public Rect WindowRect;

	public Rect MenuRect;

	public Rect FMRect;

	public Rect plusRect;

	public Rect minusRect;

	public Rect mailRect;

	public string dongName;

	public Rect dongRect;

	public Rect NanoComNpcBox;

	public Rect NanoComNanoBox;

	public Rect NanoComUserBox;

	public Rect NanoMessageRect;

	public Rect NanoTitleRect;

	public Rect NanoTextRect;

	public Rect NpcIconRect;

	public Rect NanoIconRect;

	public Rect NanoPopupRect;

	public Rect NanoPopupTextRect;

	public Rect NanoYesRect;

	public Rect NanoNoRect;

	public Rect NanoOkRect;

	public Rect timeMachineRect;

	public Rect timeMachineBut;

	public Rect timeMachineInBoxRect;

	public Rect edRect;

	private Rect RenderEDRect;

	private Rect ButtonRect;

	private Rect EMailRect;

	public GUISkin timeSkin;

	public Texture[] IconTexture;

	public Texture[] MapTexture;

	private GameObject myUser;

	private cnOwnAvatarStatus myOwnStatus;

	private Status myStatus;

	private cnAvatarThirdPersonMove myATP;

	public static string OwnName = "GameHUD";

	public float fMiniMapRatio;

	public float fRotateAngleDegrees;

	public Vector2 fPivotPoint;

	private MiniMapNpc ClientNPCs;

	private float fCheckTime;

	public float fCheckInterval;

	private NpcContainer pNpcContainer;

	private cnShinyContainer pShinyContainer;

	private ArrayList MsgboxList;

	private float fNewMessagetime;

	private cnMissionManager missionManager;

	private cnGroupManager GroupManager;

	private NpcTableScript npcTables;

	private QuestItemTableScript questitemTables;

	private static cnGUINanocom pNanocom;

	private bool bPopflag;

	private bool bTimeWarp;

	private float fNewUserMailTime;

	private bool bTaskEnd;

	private float fTaskEndTimer;

	private bool bNewMailSelect;

	private Color FMFatigureColor;

	private float fDegree;

	private bool bPlaySoundFlag;

	private bool bPlayVO;

	private GUIStyle TimePremBut;

	private GUIStyle TimePremButBack;

	private GUIStyle TimeTimeBut;

	private GUIStyle TimeTimebutBack;

	private GUIStyle TimeIcon;

	public Rect rectTimeIcon;

	private GUIStyle MenuImageWindow;

	private GUIStyle MenuImageWindow2;

	private GUIStyle MenuCenterBox;

	private GUIStyle MenuCenterBox2;

	private GUIStyle MenuBigFont70;

	private GUIStyle MenuBigFont14;

	private GUIStyle MenuMessageText;

	private GUIStyle MenuRedButton;

	private GUIStyle MenuButton;

	private GUIStyle MenuCloseButton;

	private GUIStyle MenuFullscreenToggleF;

	private GUIStyle MenuFullscreenToggleW;

	private GUIStyle MenuSmallFont;

	private bool bPlayRaceTimeOutSound;

	private string MissionTitle;

	private string MissionBody;

	private bool bFutureZone;

	private int iFusionMatter;

	private Rect FusionMatterRect;

	private int iFusionMatterIdx;

	private Vector2 FusionMatterPivot;

	private Vector2 FusionMatterRot;

	public float ddd;

	public bool bNanoComMsg;

	private Rect NanoRect;

	private Rect timeRect;

	private int top;

	private int bottom;

	private int left;

	private int right;

	private float fnRatio;

	private Rect tnRect;

	private float xxx;

	private float yyy;

	private Rect nnRect;

	private Rect mnRect;

	private Rect nnRect2;

	private float xskip;

	private float yskip;

	private Rect mapRect;

	private Vector3 UserPosition;

	private Rect tempRect;

	private Vector2 vCenter;

	private Vector2 retPos;

	private Rect npcRect;

	public Rect bkRect;

	public cnGUINanocom()
	{
		ref Rect reference = ref minimapRect;
		reference = new Rect(14f, 12f, 148f, 148f);
		minimapRect = minimapRect;
		ref Rect windowRect = ref WindowRect;
		windowRect = new Rect(0f, 0f, 174f, 174f);
		WindowRect = WindowRect;
		ref Rect menuRect = ref MenuRect;
		menuRect = new Rect(0f, 0f, 178f, 294f);
		MenuRect = MenuRect;
		ref Rect fMRect = ref FMRect;
		fMRect = new Rect(2f, 0f, 172f, 170f);
		FMRect = FMRect;
		ref Rect reference2 = ref plusRect;
		reference2 = new Rect(130f, 68f, 18f, 18f);
		plusRect = plusRect;
		ref Rect reference3 = ref minusRect;
		reference3 = new Rect(130f, 92f, 18f, 18f);
		minusRect = minusRect;
		ref Rect reference4 = ref mailRect;
		reference4 = new Rect(140f, 150f, 30f, 30f);
		mailRect = mailRect;
		dongName = "map name";
		ref Rect reference5 = ref dongRect;
		reference5 = new Rect(30f, 120f, 120f, 60f);
		dongRect = dongRect;
		ref Rect nanoComNpcBox = ref NanoComNpcBox;
		nanoComNpcBox = new Rect(51f, 3f, 321f, 119f);
		NanoComNpcBox = NanoComNpcBox;
		ref Rect nanoComNanoBox = ref NanoComNanoBox;
		nanoComNanoBox = new Rect(0f, 0f, 372f, 122f);
		NanoComNanoBox = NanoComNanoBox;
		ref Rect nanoComUserBox = ref NanoComUserBox;
		nanoComUserBox = new Rect(101f, 3f, 271f, 119f);
		NanoComUserBox = NanoComUserBox;
		ref Rect nanoMessageRect = ref NanoMessageRect;
		nanoMessageRect = new Rect(0f, 0f, 372f, 122f);
		NanoMessageRect = NanoMessageRect;
		ref Rect nanoTitleRect = ref NanoTitleRect;
		nanoTitleRect = new Rect(130f, 2f, 200f, 30f);
		NanoTitleRect = NanoTitleRect;
		ref Rect nanoTextRect = ref NanoTextRect;
		nanoTextRect = new Rect(120f, 25f, 180f, 70f);
		NanoTextRect = NanoTextRect;
		ref Rect npcIconRect = ref NpcIconRect;
		npcIconRect = new Rect(60f, 15f, 64f, 64f);
		NpcIconRect = NpcIconRect;
		ref Rect nanoIconRect = ref NanoIconRect;
		nanoIconRect = new Rect(55f, 10f, 64f, 64f);
		NanoIconRect = NanoIconRect;
		ref Rect nanoPopupRect = ref NanoPopupRect;
		nanoPopupRect = new Rect(0f, 0f, 520f, 164f);
		NanoPopupRect = NanoPopupRect;
		ref Rect nanoPopupTextRect = ref NanoPopupTextRect;
		nanoPopupTextRect = new Rect(90f, 30f, 340f, 104f);
		NanoPopupTextRect = NanoPopupTextRect;
		ref Rect nanoYesRect = ref NanoYesRect;
		nanoYesRect = new Rect(334f, 124f, 150f, 25f);
		NanoYesRect = NanoYesRect;
		ref Rect nanoNoRect = ref NanoNoRect;
		nanoNoRect = new Rect(44f, 124f, 150f, 25f);
		NanoNoRect = NanoNoRect;
		ref Rect nanoOkRect = ref NanoOkRect;
		nanoOkRect = new Rect(374f, 124f, 110f, 25f);
		NanoOkRect = NanoOkRect;
		ref Rect reference6 = ref timeMachineRect;
		reference6 = new Rect(0f, 0f, 410f, 95f);
		timeMachineRect = timeMachineRect;
		ref Rect reference7 = ref timeMachineBut;
		reference7 = new Rect(0f, 0f, 270f, 95f);
		timeMachineBut = timeMachineBut;
		ref Rect reference8 = ref timeMachineInBoxRect;
		reference8 = new Rect(43f, 15f, 187f, 38f);
		timeMachineInBoxRect = timeMachineInBoxRect;
		ref Rect reference9 = ref edRect;
		reference9 = new Rect(1f, 21f, 187f, 26f);
		edRect = edRect;
		ref Rect renderEDRect = ref RenderEDRect;
		renderEDRect = new Rect(1f, 21f, 187f, 26f);
		RenderEDRect = RenderEDRect;
		ButtonRect = default;
		ButtonRect = ButtonRect;
		ref Rect eMailRect = ref EMailRect;
		eMailRect = new Rect(20f, 0f, 15f, 15f);
		EMailRect = EMailRect;
		IconTexture = new Texture[10];
		MapTexture = new Texture[16];
		fMiniMapRatio = 8f;
		fCheckInterval = 0.5f;
		MsgboxList = new ArrayList();
		fNewUserMailTime = 60f;
		bNewMailSelect = true;
		ref Rect reference10 = ref rectTimeIcon;
		reference10 = new Rect(52f, 20f, 38f, 33f);
		rectTimeIcon = rectTimeIcon;
		iFusionMatter = -1;
		ref Rect fusionMatterRect = ref FusionMatterRect;
		fusionMatterRect = new Rect(0f, 0f, 0f, 0f);
		FusionMatterRect = FusionMatterRect;
		FusionMatterPivot = default;
		FusionMatterPivot = FusionMatterPivot;
		FusionMatterRot = default;
		FusionMatterRot = FusionMatterRot;
		ddd = 0.5f;
		NanoRect = default;
		NanoRect = NanoRect;
		timeRect = default;
		timeRect = timeRect;
		tnRect = default;
		tnRect = tnRect;
		nnRect = default;
		nnRect = nnRect;
		mnRect = default;
		mnRect = mnRect;
		nnRect2 = default;
		nnRect2 = nnRect2;
		mapRect = default;
		mapRect = mapRect;
		UserPosition = default;
		UserPosition = UserPosition;
		tempRect = default;
		tempRect = tempRect;
		vCenter = default;
		vCenter = vCenter;
		retPos = default;
		retPos = retPos;
		npcRect = default;
		npcRect = npcRect;
		bkRect = default;
		bkRect = bkRect;
		base._002Ector();
	}

	public static cnNanoMessage SendMessageBox(string Title, Texture tex, GameObject pMode, int iNpc, int iStrNum, int iButtonType, object obj, string funcName1, string funcName2, params string[] strlist)
	{
		MessageElement messageElement = (MessageElement)TableContainer.GetTableData(6, 0, iStrNum);
		string szString = messageElement.m_szString;
		return pNanocom.SetMessageBox(pMode, iNpc, 0, AvatarUtil.PrintF(szString, strlist), iButtonType, obj, funcName1, funcName2, tex, Title);
	}

	public static cnNanoMessage SendMessageBox(string Title, Texture tex, GameObject pMode, int iNpc, string outstring, int iButtonType, object obj, string funcName1, string funcName2, params string[] strlist)
	{
		return pNanocom.SetMessageBox(pMode, iNpc, 0, AvatarUtil.PrintF(outstring, strlist), iButtonType, obj, funcName1, funcName2, tex, Title);
	}

	public static cnNanoMessage SendMessageBox(GameObject pMode, int iNpc, int iStrNum, int iButtonType, object obj, string funcName1, string funcName2, params string[] strlist)
	{
		MessageElement messageElement = (MessageElement)TableContainer.GetTableData(6, 0, iStrNum);
		string szString = messageElement.m_szString;
		return pNanocom.SetMessageBox(pMode, iNpc, 0, AvatarUtil.PrintF(szString, strlist), iButtonType, obj, funcName1, funcName2, null, null);
	}

	public static cnNanoMessage SendMessageBox(GameObject pMode, int iNpc, string outstring, int iButtonType, object obj, string funcName1, string funcName2, params string[] strlist)
	{
		return pNanocom.SetMessageBox(pMode, iNpc, 0, AvatarUtil.PrintF(outstring, strlist), iButtonType, obj, funcName1, funcName2, null, null);
	}

	public static cnNanoMessage SendMissionMessageBox(GameObject pMode, int iNpc, int iNano, string outstring, int iButtonType, object obj, string funcName1, string funcName2, params string[] strlist)
	{
		return pNanocom.SetMessageBox(pMode, iNpc, iNano, AvatarUtil.PrintF(outstring, strlist), iButtonType, obj, funcName1, funcName2, null, null);
	}

	public cnNanoMessage SetMessageBox(GameObject pMode, int iNpc, int iNano, string outstring, int iButtonType, object obj, string funcName1, string funcName2, Texture tex, string Gtitle)
	{
		cnNanoMessage cnNanoMessage2 = new cnNanoMessage();
		cnNanoMessage2.OutString = outstring;
		cnNanoMessage2.ButtonType = iButtonType;
		if (iButtonType >= 11)
		{
			cnNanoMessage2.fMaxTimer = fNanoMessageTime;
		}
		else
		{
			cnNanoMessage2.fMaxTimer = fNanoMessageTime * 0.5f;
		}
		cnNanoMessage2.pTargetGame = pMode;
		cnNanoMessage2.CallFuncName[0] = funcName1;
		cnNanoMessage2.CallFuncName[1] = funcName2;
		cnNanoMessage2.IconIndex = 0;
		cnNanoMessage2.IconTexture = tex;
		cnNanoMessage2.TitleString = Gtitle;
		if (iButtonType < 11)
		{
			if (iNpc > 0 && iButtonType == 9)
			{
				NpcTableElement npcTableElement = (NpcTableElement)TableContainer.GetTableData(10, 0, iNpc);
				IconElement pIconTable = (IconElement)TableContainer.GetTableData(10, 3, npcTableElement.m_iIcon1);
				cnNanoMessage2.IconTexture = AvatarUtil.GetIconTexture(pIconTable);
				StringTableElement stringTableElement = (StringTableElement)TableContainer.GetTableData(10, 1, npcTableElement.m_iNpcName);
				cnNanoMessage2.TitleString = stringTableElement.m_strName;
				cnNanoMessage2.soundName = stringTableElement.m_strComment2;
			}
			else if (iNpc > 0 && iButtonType == 10)
			{
				int elementidx = iNano;
				if (cntutorialscript.bTutorial)
				{
					elementidx = 1;
				}
				NanoElement nanoElement = (NanoElement)TableContainer.GetTableData(9, 0, elementidx);
				IconElement pIconTable2 = (IconElement)TableContainer.GetTableData(9, 3, nanoElement.m_iIcon1);
				cnNanoMessage2.IconTexture = AvatarUtil.GetIconTexture(pIconTable2);
				NpcTableElement npcTableElement2 = (NpcTableElement)TableContainer.GetTableData(10, 0, iNpc);
				StringTableElement stringTableElement2 = (StringTableElement)TableContainer.GetTableData(10, 1, npcTableElement2.m_iNpcName);
				cnNanoMessage2.soundName = stringTableElement2.m_strComment2;
				cnNanoMessage2.TitleString = TextManager.GetStr("New Nano Mission!");
			}
			switch (iButtonType)
			{
			case 1:
			case 12:
				cnNanoMessage2.TitleString = TextManager.GetStr("Trade Invitation");
				cnNanoMessage2.IconIndex = 1;
				break;
			case 2:
			case 5:
			case 13:
				cnNanoMessage2.TitleString = TextManager.GetStr("Buddy request");
				cnNanoMessage2.IconIndex = 2;
				break;
			case 3:
			case 14:
				cnNanoMessage2.TitleString = TextManager.GetStr("Group Invitation");
				cnNanoMessage2.IconIndex = 3;
				break;
			case 4:
			case 15:
				cnNanoMessage2.TitleString = TextManager.GetStr("Club request");
				break;
			case 16:
				cnNanoMessage2.TitleString = TextManager.GetStr("Skill Message");
				break;
			case 6:
				cnNanoMessage2.TitleString = TextManager.GetStr("Recall Point");
				break;
			}
			cnNanoMessage2.InputObject = obj;
			if (MsgboxList.Count == 0)
			{
				fNewMessagetime = 1f;
			}
			MsgboxList.Add(cnNanoMessage2);
			CnGuiChat.AddEventString(4, cnNanoMessage2.TitleString + ": " + cnNanoMessage2.OutString);
		}
		else
		{
			switch (iButtonType)
			{
			case 1:
			case 12:
				cnNanoMessage2.TitleString = TextManager.GetStr("Trade Invitation");
				cnNanoMessage2.IconIndex = 1;
				break;
			case 2:
			case 5:
			case 13:
				cnNanoMessage2.TitleString = TextManager.GetStr("Buddy request");
				cnNanoMessage2.IconIndex = 2;
				break;
			case 3:
			case 14:
				cnNanoMessage2.TitleString = TextManager.GetStr("Group Invitation");
				cnNanoMessage2.IconIndex = 3;
				break;
			case 4:
			case 15:
				cnNanoMessage2.TitleString = TextManager.GetStr("Club request");
				break;
			case 16:
				cnNanoMessage2.TitleString = TextManager.GetStr("Skill Message");
				break;
			case 6:
				cnNanoMessage2.TitleString = TextManager.GetStr("Recall Point");
				break;
			}
			cnNanoMessage2.InputObject = obj;
			if (MsgboxList.Count == 0)
			{
				MsgboxList.Add(cnNanoMessage2);
				fNewMessagetime = 1f;
			}
			else
			{
				bool flag = false;
				for (int i = 0; i < MsgboxList.Count; i++)
				{
					cnNanoMessage cnNanoMessage3 = (cnNanoMessage)MsgboxList[i];
					if (cnNanoMessage3.ButtonType < 11)
					{
						MsgboxList.Insert(i, cnNanoMessage2);
						if (i == 0)
						{
							fNewMessagetime = 1f;
						}
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					MsgboxList.Add(cnNanoMessage2);
				}
			}
			CnGuiChat.AddEventString(1, cnNanoMessage2.TitleString + ": " + cnNanoMessage2.OutString);
		}
		if (MsgboxList.Count == 1)
		{
			bPlaySoundFlag = true;
		}
		return cnNanoMessage2;
	}

	private void PlaySound()
	{
		if (MsgboxList.Count <= 0)
		{
			SoundUtil.Playsound("Comm_SlideOut");
			return;
		}
		SoundUtil.Playsound("Comm_SlideIn");
		bPlayVO = false;
	}

	private void PlayVO()
	{
		if (!bPlayVO)
		{
			bPlayVO = true;
			cnNanoMessage cnNanoMessage2 = (cnNanoMessage)MsgboxList[0];
			if (cnNanoMessage2.soundName != null)
			{
				AvatarUtil.CallVoicePlay(Camera.main.transform, cnNanoMessage2.soundName, eVoice.NanoComMessage);
			}
			if (cnNanoMessage2.ButtonType == 10)
			{
				myOwnStatus.StartCoroutine(myOwnStatus.NanoTimeEffect());
			}
		}
	}

	public void SetViewMenu(bool bView)
	{
		bViewMenu = bView;
		fSlideMenu = 1f;
		if (bViewMenu)
		{
			SoundUtil.Playsound("Open_Screen");
		}
		else
		{
			SoundUtil.Playsound("Close_Screen");
		}
	}

	public void ForceSetViewMenu(bool bView)
	{
		bViewMenu = bView;
		fSlideMenu = 0f;
	}

	public void ReceiveTaskEnd()
	{
		bTaskEnd = true;
		fTaskEndTimer = 2f;
	}

	private void Start()
	{
		TimePremBut = timeSkin.GetStyle("premBut");
		TimePremButBack = timeSkin.GetStyle("premButBack");
		TimeTimeBut = timeSkin.GetStyle("timeBut");
		TimeTimebutBack = timeSkin.GetStyle("timeButBack");
		TimeIcon = timeSkin.GetStyle("timeicon");
		MenuImageWindow = pMenuSkin.GetStyle("imagewindow");
		MenuImageWindow2 = pMenuSkin.GetStyle("imagewindow2");
		MenuCenterBox2 = pMenuSkin.GetStyle("centerbox2");
		MenuCenterBox = pMenuSkin.GetStyle("centerbox");
		MenuBigFont70 = pMenuSkin.GetStyle("BigFont70");
		MenuBigFont14 = pMenuSkin.GetStyle("BIGFont14");
		MenuMessageText = pMenuSkin.GetStyle("messagetext");
		MenuRedButton = pMenuSkin.GetStyle("RedButton");
		MenuCloseButton = pMenuSkin.GetStyle("closebutton");
		MenuFullscreenToggleF = pMenuSkin.GetStyle("FullscreenToggleF");
		MenuFullscreenToggleW = pMenuSkin.GetStyle("FullscreenToggleW");
		MenuSmallFont = pMenuSkin.GetStyle("smallfont");
		cnEvent cnEvent2 = new cnEvent(9, 0);
		cnEvent.SendEvent(cnEvent2);
		ClientNPCs = (MiniMapNpc)cnEvent2[0];
		fCheckTime = Time.time;
		GameObject manager = GlobalManager.GetManager(7);
		pShinyContainer = manager.GetComponent(typeof(cnShinyContainer)) as cnShinyContainer;
		manager = GlobalManager.GetManager(4);
		pNpcContainer = manager.GetComponent(typeof(NpcContainer)) as NpcContainer;
		manager = GlobalManager.GetManager(12);
		missionManager = manager.GetComponent(typeof(cnMissionManager)) as cnMissionManager;
		manager = GlobalManager.GetManager(13);
		GroupManager = manager.GetComponent(typeof(cnGroupManager)) as cnGroupManager;
		ref Rect reference = ref edRect;
		reference = new Rect(1f, 21f, 187f, 26f);
	}

	public void LoadAssets()
	{
		if (npcTables == null)
		{
			npcTables = (NpcTableScript)TableContainer.GetTable(10);
		}
		if (questitemTables == null)
		{
			questitemTables = (QuestItemTableScript)TableContainer.GetTable(29);
		}
		for (int i = 0; i < 16; i++)
		{
			if (MapTexture[i] == null)
			{
				MapTexture[i] = AssetLoader.Load("TutorialAssets/all_minimap_" + (i + 1).ToString("00") + ".png", typeof(Texture)) as Texture;
			}
		}
		if (FMBar == null)
		{
			if (localized.expBartype == eExpBar.eCircleType)
			{
				FMBar = AssetLoader.Load("TutorialAssets/fusionmeter_regular.png", typeof(Texture)) as Texture;
				FMBarRight = AssetLoader.Load("TutorialAssets/fusionmeter_regular_right.png", typeof(Texture)) as Texture;
				restFMBar = AssetLoader.Load("TutorialAssets/fusionmeter_fatigued.png", typeof(Texture)) as Texture;
				restFMBarRight = AssetLoader.Load("TutorialAssets/fusionmeter_fatigued_right.png", typeof(Texture)) as Texture;
				bonusFMBar = AssetLoader.Load("TutorialAssets/fusionmeter_bonus.png", typeof(Texture)) as Texture;
				bonusFMBarRight = AssetLoader.Load("TutorialAssets/fusionmeter_bonus_right.png", typeof(Texture)) as Texture;
				InitCycleFMBar();
			}
			else
			{
				FMBar = AssetLoader.Load("TutorialAssets/fusionmeter.psd", typeof(Texture)) as Texture;
			}
		}
		if (minimapMaterial == null)
		{
			minimapMaterial = (Material)AssetLoader.Load("TutorialAssets/MiniMap.mat", typeof(Material));
		}
	}

	private void InitCycleFMBar()
	{
		WindowRect.x = 7f;
		WindowRect.y = -4f;
		WindowRect.width = 187f;
		WindowRect.height = 183f;
		minimapRect.x += 12f;
		minimapRect.y++;
		MenuRect.y -= 7f;
		dongRect.x += 12f;
		dongRect.y++;
		fPivotPoint.x = 99f;
		fPivotPoint.y = 91f;
	}

	private void Awake()
	{
		transform.name = OwnName;
		pNanocom = this;
	}

	private void SetAvatar(Transform tr)
	{
		ButtonName.Clear();
		ButtonName.Add(TextManager.GetStr("MY STUFF"));
		ButtonName.Add(TextManager.GetStr("JOURNAL"));
		ButtonName.Add(TextManager.GetStr("E-MAIL"));
		ButtonName.Add(TextManager.GetStr("MAP"));
		ButtonName.Add(TextManager.GetStr("SETTINGS"));
		ButtonName.Add(TextManager.GetStr("GAME GUIDE"));
		ButtonName.Add(TextManager.GetStr("EXIT GAME"));
		bTimeWarp = false;
		bNewMailSelect = true;
		myUser = tr.gameObject;
		myOwnStatus = myUser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		myStatus = myUser.GetComponent(typeof(Status)) as Status;
		myATP = myUser.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
		MsgboxList.Clear();
	}

	private void SetNewMail(int iType)
	{
		SoundUtil.Playsound("Email_Arrived");
		bNewMail = true;
		fEMailAlarmTime = 2f;
		bNewMailSelect = false;
		if (iType <= 0)
		{
		}
	}

	public void NewRingEvent()
	{
		fRingEffectTime = 1f;
	}

	private void Update()
	{
		if (!GameFrame.IsReadyForPlay() || npcTables == null)
		{
			return;
		}
		if (!bViewMenu && fSlideMenu <= 0f && bTaskEnd)
		{
			fTaskEndTimer -= Time.deltaTime;
			if (fTaskEndTimer < 0f)
			{
				bTaskEnd = false;
			}
		}
		if ((bool)myOwnStatus && myOwnStatus.bRingRace)
		{
			float num = myOwnStatus.fRaceLimitTime - (Time.time - myOwnStatus.fStartTime);
			if (num < 11f && !bPlayRaceTimeOutSound)
			{
				bPlayRaceTimeOutSound = true;
				SoundUtil.Playsound("Timer_Race");
			}
		}
		else
		{
			bPlayRaceTimeOutSound = false;
		}
		if (bNewMail)
		{
			fEMailAlarmTime -= Time.deltaTime;
			if (fEMailAlarmTime < 0f)
			{
				bNewMail = false;
			}
		}
		if (localized.expBartype == eExpBar.eCircleType)
		{
			if ((bool)myOwnStatus && myOwnStatus.iFatigureLevel <= 1)
			{
				FMFatigureColor = Color.white;
				if (myOwnStatus.iFatigureValue < 50)
				{
					FMFatigureColor.a = Mathf.Abs(Mathf.Cos(Time.time * (float)Math.PI * 1f));
				}
				else
				{
					FMFatigureColor.a = Mathf.Abs(Mathf.Cos(Time.time * (float)Math.PI * 0.5f));
				}
			}
			else if ((bool)myOwnStatus && myOwnStatus.iFatigureLevel == 2)
			{
				FMFatigureColor = Color.white;
				if (myOwnStatus.iFatigureValue <= 0)
				{
					FMFatigureColor.a = 0f;
				}
				else if (myOwnStatus.iFatigureValue < 50)
				{
					float num2 = Mathf.Abs(Mathf.Cos(Time.time * (float)Math.PI * 2f));
					FMFatigureColor.a = Mathf.Abs(Mathf.Cos(Time.time * (float)Math.PI * 1f));
				}
				else
				{
					FMFatigureColor.a = 1f;
				}
			}
			if ((bool)myOwnStatus && iFusionMatter != myOwnStatus.iFusionMatter)
			{
				iFusionMatter = myOwnStatus.iFusionMatter;
				fDegree = 360f * Mathf.Min(1f, (float)iFusionMatter / (float)myOwnStatus.iMaxFusionMatter);
			}
		}
		if (!cntutorialscript.IsSceneEvent())
		{
			if (MsgboxList.Count > 0)
			{
				fNewMessagetime -= Time.deltaTime * 2f;
				if (fNewMessagetime < 0f)
				{
					fNewMessagetime = 0f;
				}
			}
			if (fSlideMenu > 0f)
			{
				fSlideMenu -= Time.deltaTime * 2f;
			}
			if (Time.time - fCheckTime > fCheckInterval)
			{
				fCheckTime = Time.time;
				dongName = WorldDataContainer.GetDongName();
				string zoneName = WorldDataContainer.GetZoneName();
				if (zoneName == WorldDataContainer.GetLocalZoneName("The Future"))
				{
					bFutureZone = true;
				}
				else
				{
					bFutureZone = false;
				}
			}
			if (bPlaySoundFlag)
			{
				PlaySound();
				bPlaySoundFlag = false;
			}
			if (MsgboxList.Count > 0)
			{
				if (bPopflag)
				{
					MsgboxList.RemoveAt(0);
					bPopflag = false;
					fNewMessagetime = 1f;
					PlaySound();
				}
				else
				{
					cnNanoMessage cnNanoMessage2 = (cnNanoMessage)MsgboxList[0];
					cnNanoMessage2.fMaxTimer -= Time.deltaTime;
					if (cnNanoMessage2.fMaxTimer < 0f)
					{
						if (cnNanoMessage2.pTargetGame != null && cnNanoMessage2.CallFuncName[1] != null && cnNanoMessage2.CallFuncName[1].Length > 0)
						{
							cnNanoMessage2.pTargetGame.SendMessage(cnNanoMessage2.CallFuncName[1], cnNanoMessage2.InputObject);
						}
						MsgboxList.RemoveAt(0);
						fNewMessagetime = 1f;
						PlaySound();
					}
					else if (fNewMessagetime <= 0f)
					{
						PlayVO();
					}
				}
			}
		}
		if (fRingEffectTime > 0f)
		{
			fRingEffectTime -= Time.deltaTime;
		}
		if (fSlideMenu <= 0f && !bViewMenu && !cnSystemMessageManager.IsSysPopUp() && !cntutorialscript.bTutorial)
		{
			float axisOnly = ConfigurableInput.GetAxisOnly(ConfigurableInput.Axis.Menu1);
			float axisOnly2 = ConfigurableInput.GetAxisOnly(ConfigurableInput.Axis.Menu2);
			if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Inventory) || axisOnly > 0.3f)
			{
				OnStatus();
			}
			else if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Journal) || axisOnly < -0.3f)
			{
				OnJournal();
			}
			else if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.QEmailBox) || axisOnly2 > 0.3f)
			{
				OnEMail();
			}
			else if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.WorldMap))
			{
				OnWorldMap();
			}
			else if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Option))
			{
				OnOption();
			}
			else if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Esc))
			{
				cnEvent cnEvent2 = new cnEvent(2, 24);
				cnEvent.SendEvent(cnEvent2);
				if (cnEvent2.iReturn == 1)
				{
					OnQuitMenu();
				}
			}
		}
		if (missionManager.SelectMissionTask != null && missionManager.m_ActivateMissionList.Count > 0 && cnOption.displayOption.bCurrentObjective && fSlideMenu <= 0f)
		{
			MissionTitle = missionManager.missionscript.m_pMissionStringData[missionManager.SelectMissionTask.GetMe().m_iHMissionName].m_pstrNameString;
			MissionBody = missionManager.missionscript.m_pMissionStringData[missionManager.SelectMissionTask.GetMe().m_iHCurrentObjective].m_pstrNameString;
			if (missionManager.SelectMissionTask.GetMe().m_iSTGrantTimer > 0)
			{
				int num3 = (int)missionManager.SelectMissionTask.m_fRemainTime;
				MissionBody += "\n" + TextManager.GetStr("Remaining time") + ": " + num3;
			}
			bool flag = false;
			for (int i = 0; i < 3; i++)
			{
				if (missionManager.SelectMissionTask.GetMe().m_iCSUEnemyID[i] > 0 && missionManager.SelectMissionTask.GetMe().m_iCSUNumToKill[i] > 0)
				{
					int iNpcName = npcTables.m_pNpcData[missionManager.SelectMissionTask.GetMe().m_iCSUEnemyID[i]].m_iNpcName;
					int num4 = missionManager.SelectMissionTask.GetMe().m_iCSUNumToKill[i] - missionManager.SelectMissionTask.m_aiCurrentRemainEnemyNum[i];
					if (num4 > missionManager.SelectMissionTask.GetMe().m_iCSUNumToKill[i])
					{
						num4 = missionManager.SelectMissionTask.GetMe().m_iCSUNumToKill[i];
					}
					if (!flag)
					{
						MissionBody += "\n";
					}
					MissionBody += npcTables.m_pNpcStringData[iNpcName].m_strName + " : " + Mathf.Min(num4, missionManager.SelectMissionTask.GetMe().m_iCSUNumToKill[i]) + "/" + missionManager.SelectMissionTask.GetMe().m_iCSUNumToKill[i];
					flag = true;
					MissionBody += "\n";
				}
			}
			flag = false;
			for (int j = 0; j < 3; j++)
			{
				if (missionManager.SelectMissionTask.GetMe().m_iCSUItemID[j] > 0 && missionManager.SelectMissionTask.GetMe().m_iCSUItemNumNeeded[j] > 0)
				{
					int iItemName = questitemTables.m_pItemData[missionManager.SelectMissionTask.GetMe().m_iCSUItemID[j]].m_iItemName;
					int num5 = missionManager.SelectMissionTask.GetMe().m_iCSUItemNumNeeded[j] - missionManager.SelectMissionTask.m_aiCurrentRemainItemNum[j];
					if (num5 > missionManager.SelectMissionTask.GetMe().m_iCSUItemNumNeeded[j])
					{
						num5 = missionManager.SelectMissionTask.GetMe().m_iCSUItemNumNeeded[j];
					}
					if (!flag)
					{
						MissionBody += "\n";
					}
					MissionBody += questitemTables.m_pItemStringData[iItemName].m_strName + " : " + Mathf.Min(num5, missionManager.SelectMissionTask.GetMe().m_iCSUItemNumNeeded[j]) + "/" + missionManager.SelectMissionTask.GetMe().m_iCSUItemNumNeeded[j];
					flag = true;
					MissionBody += "\n";
				}
			}
		}
		else
		{
			MissionTitle = "";
			MissionBody = "";
		}
		fNewUserMailTime -= Time.deltaTime;
		if (GameFrame.IsReadyForPlay() && fNewUserMailTime < 0f)
		{
			Logger.Log("fNewUserMailTiem ");
			fNewUserMailTime = 600f;
			cnEvent.SendPacket(0, 318767227, default(sP_CL2FE_REQ_PC_EMAIL_UPDATE_CHECK));
		}
	}

	public void ReceiveWayPoint(cnEvent myevent)
	{
		bViewWayPoint = (bool)myevent[0];
		if (bViewWayPoint)
		{
			WayPointpt = (Vector3)myevent[1];
		}
	}

	public void OnOwnGUI(bool bEnabled)
	{
		if (FMBar == null)
		{
			return;
		}
		if (cnSystemMessageManager.IsSysPopUp() || !bEnabled)
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		GUI.skin = pMenuSkin;
		NanoRect = WindowRect;
		NanoRect.x = (float)Screen.width - WindowRect.width;
		NanoRect.height += MenuRect.height;
		GUI.depth = 8;
		RenderNanoMessage(NanoRect);
		if (MsgboxList.Count == 0)
		{
			if (CnCharSelectionMode.iPaymentFlag == 0 && bFutureZone && !cntutorialscript.bTutorial)
			{
				timeRect = timeMachineRect;
				timeRect.x = (float)Screen.width - timeMachineRect.width;
				GUI.BeginGroup(timeRect);
				if (timeMachineInBoxRect.Contains(Event.current.mousePosition))
				{
					if (GUI.Button(timeMachineBut, "", TimePremBut))
					{
						cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_EXIT
						{
							iID = myStatus.iID
						}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_EXIT)), iPackID: 318767106);
						OnPayPage();
					}
				}
				else
				{
					GUI.Label(timeMachineBut, "", TimePremButBack);
				}
				GUI.EndGroup();
			}
			else if (CnCharSelectionMode.iPaymentFlag != 0 && bFutureZone && ((localized.LevelExpansion == eLevelExpansion.eNone && myStatus.iLevel == 4) || (localized.LevelExpansion == eLevelExpansion.eUse && myStatus.iLevel >= 10)))
			{
				timeRect = timeMachineRect;
				timeRect.x = (float)Screen.width - timeMachineRect.width;
				GUI.BeginGroup(timeRect);
				if (!myOwnStatus.bInsMap && !bTimeWarp)
				{
					if (timeMachineInBoxRect.Contains(Event.current.mousePosition))
					{
						bool flag = GUI.enabled;
						if (myATP.MoveTYPE != cnAvatarStatus.MoveType.None)
						{
							GUI.enabled = false;
						}
						if (GUI.Button(timeMachineBut, "", TimeTimeBut) && !bTimeWarp)
						{
							bTimeWarp = true;
							cnEvent cnEvent2 = new cnEvent(3, 2);
							sP_CL2FE_REQ_PC_TIME_TO_GO_WARP sP_CL2FE_REQ_PC_TIME_TO_GO_WARP2 = default;
							csSocketData csSocketData2 = new csSocketData();
							csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TIME_TO_GO_WARP)), 318767240);
							csSocketData2.SetStruct(sP_CL2FE_REQ_PC_TIME_TO_GO_WARP2, 0);
							cnEvent2[0] = csSocketData2;
							cnEvent.SendEvent(cnEvent2);
							if ((bool)transform.parent)
							{
								transform.parent.SendMessage("ShowNanoMenu", false);
							}
						}
						GUI.enabled = flag;
					}
					else
					{
						GUI.Label(timeMachineBut, "", TimeTimebutBack);
					}
					GUI.Label(rectTimeIcon, "", TimeIcon);
				}
				else
				{
					bool flag2 = GUI.enabled;
					GUI.enabled = false;
					GUI.Button(timeMachineBut, "", TimeTimeBut);
					GUI.Label(rectTimeIcon, "", TimeIcon);
					GUI.enabled = flag2;
					bTimeWarp = false;
				}
				GUI.EndGroup();
			}
		}
		bNanoComMsg = false;
		if (MsgboxList.Count > 0)
		{
			cnNanoMessage cnNanoMessage2 = (cnNanoMessage)MsgboxList[0];
			if (cnNanoMessage2.ButtonType > 11)
			{
				bNanoComMsg = true;
			}
		}
		if (cnSystemMessageManager.IsSysPopUp() || bNanoComMsg || !bEnabled)
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		RenderMenu(NanoRect);
		RenderMinimap();
		GUI.BeginGroup(NanoRect);
		if (bViewMenu)
		{
			if (GUI.Button(plusRect, plusTexture, MenuImageWindow2))
			{
				SoundUtil.ButtonSound();
				fMiniMapRatio--;
				if (fMiniMapRatio < 4f)
				{
					fMiniMapRatio = 4f;
				}
			}
			if (GUI.Button(minusRect, minusTexture, MenuImageWindow2))
			{
				SoundUtil.ButtonSound();
				fMiniMapRatio++;
				if (fMiniMapRatio > 8f)
				{
					fMiniMapRatio = 8f;
				}
			}
		}
		GUI.color = Color.black;
		Rect position = dongRect;
		position.x++;
		position.y++;
		GUI.Label(position, dongName, MenuCenterBox2);
		GUI.color = Color.yellow;
		GUI.Label(dongRect, dongName, MenuCenterBox2);
		GUI.color = Color.white;
		GUI.EndGroup();
		if (myOwnStatus.bRingRace)
		{
			float num = myOwnStatus.fRaceLimitTime - (Time.time - myOwnStatus.fStartTime);
			if (num > 0f && num < 11f)
			{
				int num2 = Mathf.FloorToInt(num);
				float num3 = Mathf.Min(0.5f, num - (float)num2);
				Vector2 scale = new Vector2(1.5f - num3, 1.5f - num3);
				Vector2 pivotPoint = new Vector2(Screen.width / 2, Screen.height / 2);
				GUIUtility.ScaleAroundPivot(scale, pivotPoint);
				Color white = Color.white;
				white.a = num3 * 2f;
				GUI.color = white;
				Rect position2 = new Rect(0f, 0f, Screen.width, Screen.height);
				GUI.Label(position2, num2.ToString(), MenuBigFont70);
				Vector2 scale2 = new Vector2(1f / (1.5f - num3), 1f / (1.5f - num3));
				Vector2 pivotPoint2 = new Vector2(Screen.width / 2, Screen.height / 2);
				GUIUtility.ScaleAroundPivot(scale2, pivotPoint2);
			}
		}
		if (cnSystemMessageManager.IsSysPopUp() || !bEnabled)
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		RenderNanoDialog();
	}

	private void RenderNanoMessage(Rect nRect)
	{
		if (cntutorialscript.IsSceneEvent() || MsgboxList.Count <= 0)
		{
			return;
		}
		float num = fNewMessagetime * fNewMessagetime;
		cnNanoMessage cnNanoMessage2 = (cnNanoMessage)MsgboxList[0];
		Rect nanoMessageRect = NanoMessageRect;
		float num2 = Mathf.Sin(num * (float)Math.PI * 0.5f);
		num2 *= num2;
		nanoMessageRect.x = nRect.x - NanoMessageRect.width + num2 * NanoMessageRect.width + 65f;
		nanoMessageRect.width = (1f - num2) * NanoMessageRect.width;
		GUI.BeginGroup(nanoMessageRect);
		switch (cnNanoMessage2.ButtonType)
		{
		case 9:
			GUI.Label(NanoComNpcBox, NanoComNPCBg);
			GUI.Label(NanoTitleRect, cnNanoMessage2.TitleString, MenuBigFont14);
			GUI.Label(NanoTextRect, cnNanoMessage2.OutString, MenuMessageText);
			if (cnNanoMessage2.IconTexture != null)
			{
				GUI.DrawTexture(NpcIconRect, cnNanoMessage2.IconTexture);
			}
			break;
		case 10:
			GUI.Label(NanoComNanoBox, NanoComNanoBg);
			GUI.Label(NanoTitleRect, cnNanoMessage2.TitleString, MenuBigFont14);
			GUI.Label(NanoTextRect, cnNanoMessage2.OutString, MenuMessageText);
			if (cnNanoMessage2.IconTexture != null)
			{
				GUI.DrawTexture(NanoIconRect, cnNanoMessage2.IconTexture);
			}
			break;
		case 12:
		case 13:
		case 14:
		case 15:
		case 16:
		{
			Rect nanoTitleRect = NanoTitleRect;
			GUI.Label(NanoComNpcBox, NanoComEtcBg);
			GUI.Label(NanoTitleRect, cnNanoMessage2.TitleString, MenuBigFont14);
			if (IconTexture[cnNanoMessage2.IconIndex] != null)
			{
				GUI.DrawTexture(NpcIconRect, IconTexture[cnNanoMessage2.IconIndex]);
			}
			string outString2 = cnNanoMessage2.OutString;
			outString2 = string.Concat(outString2, "\n\n" + TextManager.GetStr("Press Enter to accept or decline.") + "\n");
			outString2 = string.Concat(outString2, cnNanoMessage2.fMaxTimer.ToString("0") + " seconds remaining. ");
			nanoTitleRect = NanoTextRect;
			GUI.Label(nanoTitleRect, outString2, MenuMessageText);
			break;
		}
		case 8:
			GUI.Label(NanoComNpcBox, NanoComEtcBg);
			GUI.Label(NanoTitleRect, cnNanoMessage2.TitleString, MenuBigFont14);
			GUI.Label(NanoTextRect, cnNanoMessage2.OutString, MenuMessageText);
			if (cnNanoMessage2.IconTexture != null)
			{
				GUI.DrawTexture(NpcIconRect, cnNanoMessage2.IconTexture);
			}
			break;
		default:
		{
			GUI.Label(NanoComUserBox, NanoComUserBg);
			GUI.Label(NanoTitleRect, cnNanoMessage2.TitleString, MenuBigFont14);
			string outString = cnNanoMessage2.OutString;
			GUI.Label(NanoTextRect, outString, MenuMessageText);
			break;
		}
		}
		GUI.EndGroup();
	}

	private void RenderNanoDialog()
	{
		if (MsgboxList.Count <= 0)
		{
			return;
		}
		cnNanoMessage cnNanoMessage2 = (cnNanoMessage)MsgboxList[0];
		if (!bViewMenu || cnNanoMessage2.ButtonType <= 11)
		{
			return;
		}
		myATP.SetAutoRun(bRun: false);
		Color white = Color.white;
		white.a = 0.5f;
		GUI.color = white;
		Rect position = new Rect(0f, 0f, Screen.width, Screen.height);
		GUI.DrawTexture(position, blackBack);
		GUI.color = Color.white;
		Rect nanoPopupRect = NanoPopupRect;
		nanoPopupRect.x = ((float)Screen.width - NanoPopupRect.width) * 0.5f;
		nanoPopupRect.y = ((float)Screen.height - NanoPopupRect.height) * 0.5f;
		GUI.BeginGroup(nanoPopupRect);
		GUI.Box(NanoPopupRect, "");
		Rect position2 = new Rect(70f, 30f, 415f, 87f);
		GUI.Label(position2, "", "MessageArea");
		if ((bool)IconTexture[cnNanoMessage2.IconIndex])
		{
			Rect position3 = new Rect(25f, 15f, 62f, 62f);
			GUI.DrawTexture(position3, IconTexture[cnNanoMessage2.IconIndex], ScaleMode.ScaleToFit);
		}
		string text = cnNanoMessage2.OutString;
		if (cnNanoMessage2.ButtonType == 12)
		{
			Rect position4 = new Rect(100f, -5f, 500f, 50f);
			GUI.Label(position4, TextManager.GetStr("TRADE INVITE RECEIVED"), "MessageTitle");
			text = string.Concat(text, "\n" + TextManager.GetStr("Trade will expire") + " :" + cnNanoMessage2.fMaxTimer.ToString("0") + " " + TextManager.GetStr("seconds"));
		}
		else if (cnNanoMessage2.ButtonType == 13)
		{
			Rect position5 = new Rect(100f, -5f, 500f, 50f);
			GUI.Label(position5, TextManager.GetStr("BUDDY INVITE RECEIVED"), "MessageTitle");
			text = string.Concat(text, "\n" + TextManager.GetStr("Buddy will expire") + " :" + cnNanoMessage2.fMaxTimer.ToString("0") + " " + TextManager.GetStr("seconds"));
		}
		else if (cnNanoMessage2.ButtonType == 14)
		{
			Rect position6 = new Rect(100f, -5f, 500f, 50f);
			GUI.Label(position6, TextManager.GetStr("GROUP INVITE RECEIVED"), "MessageTitle");
			text = string.Concat(text, "\n" + TextManager.GetStr("Group will expire") + " :" + cnNanoMessage2.fMaxTimer.ToString("0") + " " + TextManager.GetStr("seconds"));
		}
		else if (cnNanoMessage2.ButtonType == 16)
		{
			text = string.Concat(text, "\n" + TextManager.GetStr("Skill will expire") + " :" + cnNanoMessage2.fMaxTimer.ToString("0") + " " + TextManager.GetStr("seconds"));
		}
		string[] array = text.Split(new char[1] { '\n' });
		if (array.Length > 1)
		{
			GUILayout.BeginArea(NanoPopupTextRect);
			GUILayout.Label(array[0], MenuCenterBox2);
			for (int i = 1; i < array.Length; i++)
			{
				if (i == array.Length - 1)
				{
					GUI.color = Color.gray;
				}
				GUILayout.Label(array[i], MenuCenterBox2);
			}
			GUI.color = Color.white;
			GUILayout.EndArea();
		}
		else
		{
			GUI.Label(NanoPopupTextRect, cnNanoMessage2.OutString, MenuCenterBox);
		}
		switch (cnNanoMessage2.ButtonType)
		{
		case 12:
		case 13:
		case 14:
		case 15:
		case 16:
			SelectButton(TextManager.GetStr("Accept"), GUI.skin.button, TextManager.GetStr("Decline"), MenuRedButton, cnNanoMessage2);
			break;
		default:
			SelectButton(TextManager.GetStr("Yes"), GUI.skin.button, TextManager.GetStr("No"), MenuRedButton, cnNanoMessage2);
			break;
		case 1:
		case 2:
		case 3:
		case 4:
		case 5:
		case 6:
			break;
		}
		GUI.EndGroup();
	}

	private void SelectButton(string Yesstr, GUIStyle YesStyle, string Nostr, GUIStyle NoStyle, cnNanoMessage se)
	{
		if (GUI.Button(NanoYesRect, Yesstr, YesStyle))
		{
			bPopflag = true;
			if (se.pTargetGame != null && se.CallFuncName[0] != null && se.CallFuncName[0].Length > 0)
			{
				SoundUtil.Playsound("Yes_Button");
				se.pTargetGame.SendMessage(se.CallFuncName[0], se.InputObject);
			}
		}
		if (GUI.Button(NanoNoRect, Nostr, NoStyle))
		{
			bPopflag = true;
			if (se.pTargetGame != null && se.CallFuncName[1] != null && se.CallFuncName[1].Length > 0)
			{
				SoundUtil.Playsound("No_Button");
				se.pTargetGame.SendMessage(se.CallFuncName[1], se.InputObject);
			}
		}
	}

	private void RenderMaps(Rect nRect, float fRatio, Rect tRect)
	{
		if (minimapMat == null && (bool)minimapMaterial)
		{
			minimapMat = UnityEngine.Object.Instantiate((UnityEngine.Object)minimapMaterial) as Material;
		}
		if (minimapMat == null)
		{
			return;
		}
		top = Mathf.FloorToInt(tRect.yMin * 4f);
		bottom = Mathf.FloorToInt(tRect.yMax * 4f);
		left = Mathf.FloorToInt(tRect.xMin * 4f);
		right = Mathf.FloorToInt(tRect.xMax * 4f);
		fnRatio = fRatio * 4f;
		tnRect = tRect;
		tnRect.x *= 4f;
		tnRect.y *= 4f;
		tnRect.width *= 4f;
		tnRect.height *= 4f;
		int num = left;
		int num2 = bottom;
		nnRect = tnRect;
		nnRect.x = Mathf.Max(0f, tnRect.xMin - (float)num);
		nnRect.width = Mathf.Min(1f, tnRect.xMax - (float)num) - nnRect.x;
		nnRect.y = Mathf.Max(0f, tnRect.yMin - (float)num2);
		nnRect.height = Mathf.Min(1f, tnRect.yMax - (float)num2) - nnRect.y;
		mnRect = nRect;
		xxx = nnRect.width / tnRect.width;
		mnRect.width -= (1f - xxx) * nRect.width;
		yyy = nnRect.height / tnRect.height;
		mnRect.height -= (1f - yyy) * nRect.height;
		int num3 = (3 - num2) * 4 + num;
		Texture texture = ((num3 >= 0 && num3 < 16 && num < 4 && num >= 0 && (!cntutorialscript.bTutorial || !myOwnStatus.bInsMap || myOwnStatus.iEp_ID != 0)) ? MapTexture[num3] : blackBack);
		Material material = minimapMat;
		Vector2 value = new Vector2(fnRatio * xxx, fnRatio * yyy);
		material.SetTextureScale("_MainTex", value);
		Material material2 = minimapMat;
		Vector2 value2 = new Vector2(nnRect.x, nnRect.y);
		material2.SetTextureOffset("_MainTex", value2);
		minimapMat.SetTexturePivot("_MainTex", Vector2.zero);
		Material material3 = minimapMat;
		Vector2 value3 = new Vector2(xxx, yyy);
		material3.SetTextureScale("_DecalTex", value3);
		Material material4 = minimapMat;
		Vector2 value4 = new Vector2(0f, 1f - yyy);
		material4.SetTextureOffset("_DecalTex", value4);
		minimapMat.SetTexturePivot("_DecalTex", Vector2.zero);
		if (MinimapAlpha != null)
		{
			minimapMat.SetTexture("_DecalTex", MinimapAlpha);
		}
		if (texture != null)
		{
			minimapMat.SetTexture("_MainTex", texture);
			Graphics.DrawTexture(mnRect, texture, minimapMat);
		}
		if (top != bottom)
		{
			num = left;
			num2 = top;
			nnRect2 = tnRect;
			nnRect2.x = Mathf.Max(0f, tnRect.xMin - (float)num);
			nnRect2.width = Mathf.Min(1f, tnRect.xMax - (float)num) - nnRect2.x;
			nnRect2.y = Mathf.Max(0f, tnRect.yMin - (float)num2);
			nnRect2.height = Mathf.Min(1f, tnRect.yMax - (float)num2) - nnRect2.y;
			mnRect = nRect;
			xxx = nnRect2.width / tnRect.width;
			mnRect.width -= (1f - xxx) * nRect.width;
			yyy = nnRect2.height / tnRect.height;
			yskip = nnRect.height / tnRect.height * nRect.height;
			mnRect.y += yskip;
			mnRect.height = nRect.height - yskip;
			num3 = (3 - num2) * 4 + num;
			texture = ((num3 >= 0 && num3 < 16 && num < 4 && num >= 0 && (!cntutorialscript.bTutorial || !myOwnStatus.bInsMap || myOwnStatus.iEp_ID != 0)) ? MapTexture[num3] : blackBack);
			Material material5 = minimapMat;
			Vector2 value5 = new Vector2(fnRatio * xxx, fnRatio * yyy);
			material5.SetTextureScale("_MainTex", value5);
			Material material6 = minimapMat;
			Vector2 value6 = new Vector2(nnRect2.x, nnRect2.y);
			material6.SetTextureOffset("_MainTex", value6);
			minimapMat.SetTexturePivot("_MainTex", Vector2.zero);
			Material material7 = minimapMat;
			Vector2 value7 = new Vector2(xxx, yyy);
			material7.SetTextureScale("_DecalTex", value7);
			Material material8 = minimapMat;
			Vector2 value8 = new Vector2(0f, 0f);
			material8.SetTextureOffset("_DecalTex", value8);
			minimapMat.SetTexturePivot("_DecalTex", Vector2.zero);
			if (texture != null)
			{
				minimapMaterial.SetTexture("_MainTex", texture);
				Graphics.DrawTexture(mnRect, texture, minimapMat);
			}
		}
		if (left == right)
		{
			return;
		}
		num = right;
		num2 = bottom;
		nnRect2 = tnRect;
		nnRect2.x = Mathf.Max(0f, tnRect.xMin - (float)num);
		nnRect2.width = Mathf.Min(1f, tnRect.xMax - (float)num) - nnRect2.x;
		nnRect2.y = Mathf.Max(0f, tnRect.yMin - (float)num2);
		nnRect2.height = Mathf.Min(1f, tnRect.yMax - (float)num2) - nnRect2.y;
		mnRect = nRect;
		xxx = nnRect2.width / tnRect.width;
		xskip = nnRect.width / tnRect.width * nRect.width;
		mnRect.x += xskip;
		mnRect.width = nRect.width - xskip;
		yyy = nnRect2.height / tnRect.height;
		mnRect.height -= (1f - yyy) * nRect.height;
		num3 = (3 - num2) * 4 + num;
		texture = ((num3 >= 0 && num3 < 16 && num < 4 && num >= 0) ? MapTexture[num3] : blackBack);
		Material material9 = minimapMat;
		Vector2 value9 = new Vector2(fnRatio * xxx, fnRatio * yyy);
		material9.SetTextureScale("_MainTex", value9);
		Material material10 = minimapMat;
		Vector2 value10 = new Vector2(nnRect2.x, nnRect2.y);
		material10.SetTextureOffset("_MainTex", value10);
		minimapMat.SetTexturePivot("_MainTex", Vector2.zero);
		Material material11 = minimapMat;
		Vector2 value11 = new Vector2(1f - nnRect.width / tnRect.width, yyy);
		material11.SetTextureScale("_DecalTex", value11);
		Material material12 = minimapMat;
		Vector2 value12 = new Vector2(nnRect.width / tnRect.width, 1f - yyy);
		material12.SetTextureOffset("_DecalTex", value12);
		minimapMat.SetTexturePivot("_DecalTex", Vector2.zero);
		if (texture != null)
		{
			minimapMat.SetTexture("_MainTex", texture);
			Graphics.DrawTexture(mnRect, texture, minimapMat);
		}
		if (top != bottom)
		{
			num = right;
			num2 = top;
			nnRect2 = tnRect;
			nnRect2.x = Mathf.Max(0f, tnRect.xMin - (float)num);
			nnRect2.width = Mathf.Min(1f, tnRect.xMax - (float)num) - nnRect2.x;
			nnRect2.y = Mathf.Max(0f, tnRect.yMin - (float)num2);
			nnRect2.height = Mathf.Min(1f, tnRect.yMax - (float)num2) - nnRect2.y;
			mnRect = nRect;
			xxx = nnRect2.width / tnRect.width;
			mnRect.x += xskip;
			mnRect.width = nRect.width - xskip;
			yyy = nnRect2.height / tnRect.height;
			yskip = nnRect.height / tnRect.height * nRect.height;
			mnRect.y += yskip;
			mnRect.height = nRect.height - yskip;
			num3 = (3 - num2) * 4 + num;
			texture = ((num3 >= 0 && num3 < 16 && num < 4 && num >= 0 && (!cntutorialscript.bTutorial || !myOwnStatus.bInsMap || myOwnStatus.iEp_ID != 0)) ? MapTexture[num3] : blackBack);
			Material material13 = minimapMat;
			Vector2 value13 = new Vector2(fnRatio * xxx, fnRatio * yyy);
			material13.SetTextureScale("_MainTex", value13);
			Material material14 = minimapMat;
			Vector2 value14 = new Vector2(nnRect2.x, nnRect2.y);
			material14.SetTextureOffset("_MainTex", value14);
			minimapMat.SetTexturePivot("_MainTex", Vector2.zero);
			Material material15 = minimapMat;
			Vector2 value15 = new Vector2(1f - nnRect.width / tnRect.width, yyy);
			material15.SetTextureScale("_DecalTex", value15);
			Material material16 = minimapMat;
			Vector2 value16 = new Vector2(nnRect.width / tnRect.width, 0f);
			material16.SetTextureOffset("_DecalTex", value16);
			minimapMat.SetTexturePivot("_DecalTex", Vector2.zero);
			if (texture != null)
			{
				minimapMat.SetTexture("_MainTex", texture);
				Graphics.DrawTexture(mnRect, texture, minimapMat);
			}
		}
	}

	private void RenderMinimap()
	{
		if (Event.current.type != EventType.Repaint)
		{
			return;
		}
		mapRect = minimapRect;
		mapRect.x += (float)Screen.width - WindowRect.width;
		if (myUser != null)
		{
			UserPosition = myUser.transform.position / 8192f;
			UserPosition.y = UserPosition.z;
			float num = 1f / 256f;
			float num2 = num * fMiniMapRatio;
			tempRect.x = UserPosition.x - num2 * 0.5f;
			tempRect.y = UserPosition.z - num2 * 0.5f;
			tempRect.width = num2;
			tempRect.height = num2;
			RenderMaps(mapRect, num2, tempRect);
			vCenter.x = UserPosition.x;
			vCenter.y = UserPosition.z;
			Hashtable member = pNpcContainer.GetMember();
			foreach (object item in member)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
				Transform transform = (Transform)dictionaryEntry.Value;
				NpcMoveController npcMoveController = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
				if (npcMoveController.pTable.m_iNpcType == 0 && npcMoveController.pTable.m_iSound != 2 && !bViewMob)
				{
					continue;
				}
				retPos.x = transform.position.x / 8192f;
				retPos.y = transform.position.z / 8192f;
				if ((retPos - vCenter).magnitude < num2 / 2f)
				{
					npcRect = mapRect;
					npcRect.width = mapIcons[npcMoveController.pTable.m_iMapIcon].width;
					npcRect.height = mapIcons[npcMoveController.pTable.m_iMapIcon].height;
					retPos.x -= tempRect.x;
					retPos.y -= tempRect.y;
					npcRect.x += retPos.x / num2 * mapRect.width - npcRect.width / 2f;
					npcRect.y += mapRect.height - retPos.y / num2 * mapRect.height - npcRect.height / 2f;
					if (npcMoveController.iQuestSymbol == 451)
					{
						Graphics.DrawTexture(npcRect, mapIcons[16]);
					}
					else if (npcMoveController.iQuestSymbol == 452)
					{
						Graphics.DrawTexture(npcRect, mapIcons[15]);
					}
					else if (npcMoveController.pTable.m_iMapIcon > 0)
					{
						Graphics.DrawTexture(npcRect, mapIcons[npcMoveController.pTable.m_iMapIcon]);
					}
				}
			}
			if (bViewShiny)
			{
				Hashtable member2 = pShinyContainer.GetMember();
				foreach (object item2 in member2)
				{
					DictionaryEntry dictionaryEntry2 = (DictionaryEntry)item2;
					Transform transform2 = (Transform)dictionaryEntry2.Value;
					retPos.x = transform2.position.x / 8192f;
					retPos.y = transform2.position.z / 8192f;
					if ((retPos - vCenter).magnitude < num2 / 2f)
					{
						npcRect = mapRect;
						npcRect.width = mapIcons[26].width;
						npcRect.height = mapIcons[26].height;
						retPos.x -= tempRect.x;
						retPos.y -= tempRect.y;
						npcRect.x += retPos.x / num2 * mapRect.width - npcRect.width / 2f;
						npcRect.y += mapRect.height - retPos.y / num2 * mapRect.height - npcRect.height / 2f;
						Graphics.DrawTexture(npcRect, mapIcons[26]);
					}
				}
			}
			if ((bool)GroupManager && GroupManager.m_iGroupSize > 0)
			{
				for (int i = 0; i < GroupManager.m_iGroupSize; i++)
				{
					if (myStatus.iUniqueID != (long)GroupManager.m_sGroupInfo[i].iPCUID)
					{
						float num3 = CoordUtil.Distance_SToC(GroupManager.m_sGroupInfo[i].iX);
						float num4 = CoordUtil.Distance_SToC(GroupManager.m_sGroupInfo[i].iY);
						retPos.x = num3 / 8192f;
						retPos.y = num4 / 8192f;
						if ((retPos - vCenter).magnitude < num2 / 2f)
						{
							npcRect = mapRect;
							npcRect.width = mapIcons[17].width;
							npcRect.height = mapIcons[17].height;
							retPos.x -= tempRect.x;
							retPos.y -= tempRect.y;
							npcRect.x += retPos.x / num2 * mapRect.width - npcRect.width / 2f;
							npcRect.y += mapRect.height - retPos.y / num2 * mapRect.height - npcRect.height / 2f;
							Graphics.DrawTexture(npcRect, mapIcons[17]);
						}
					}
				}
			}
			if (bViewWayPoint && cnOption.displayOption.bWayPoint)
			{
				retPos.x = WayPointpt.x / 8192f;
				retPos.y = WayPointpt.z / 8192f;
				bool flag = false;
				Vector2 vector = retPos - vCenter;
				if (vector.magnitude >= num2 / 2f)
				{
					retPos = vector / vector.magnitude * num2 / 2f + vCenter;
					flag = true;
				}
				npcRect = mapRect;
				npcRect.width = mapIcons[3].width;
				npcRect.height = mapIcons[3].height;
				retPos.x -= tempRect.x;
				retPos.y -= tempRect.y;
				npcRect.x += retPos.x / num2 * mapRect.width - npcRect.width / 2f;
				npcRect.y += mapRect.height - retPos.y / num2 * mapRect.height - npcRect.height / 2f;
				Color gray = Color.gray;
				if (cntutorialscript.bTutorial && cntutorialscript.bWayPointEvent)
				{
					gray.a = Mathf.Abs(Mathf.Sin(Time.time * (float)Math.PI));
					GUI.color = gray;
				}
				if (flag)
				{
					float x = (npcRect.x + npcRect.width / 2f - (mapRect.x + mapRect.width / 2f)) / mapRect.width;
					float y = (npcRect.y + npcRect.height / 2f - (mapRect.y + mapRect.height / 2f)) / mapRect.height;
					float num5 = Mathf.Atan2(y, x) * 180f / 3.14f + 90f;
					Vector2 pivotPoint = new Vector2(npcRect.x + 8f, npcRect.y + 8f);
					GUIUtility.RotateAroundPivot(num5, pivotPoint);
					Rect screenRect = npcRect;
					Texture texture = mapIcons[3];
					Rect sourceRect = new Rect(0f, 0f, 1f, 1f);
					Graphics.DrawTexture(screenRect, texture, sourceRect, 0, 0, 0, 0, gray);
					float angle = 0f - num5;
					Vector2 pivotPoint2 = new Vector2(npcRect.x + 8f, npcRect.y + 8f);
					GUIUtility.RotateAroundPivot(angle, pivotPoint2);
				}
				else if (WayPointpt.y > myUser.transform.position.y + 5f)
				{
					Rect screenRect2 = npcRect;
					Texture texture2 = mapIcons[28];
					Rect sourceRect2 = new Rect(0f, 0f, 1f, 1f);
					Graphics.DrawTexture(screenRect2, texture2, sourceRect2, 0, 0, 0, 0, gray);
				}
				else if (WayPointpt.y < myUser.transform.position.y - 5f)
				{
					Rect screenRect3 = npcRect;
					Texture texture3 = mapIcons[29];
					Rect sourceRect3 = new Rect(0f, 0f, 1f, 1f);
					Graphics.DrawTexture(screenRect3, texture3, sourceRect3, 0, 0, 0, 0, gray);
				}
				else
				{
					Rect screenRect4 = npcRect;
					Texture texture4 = mapIcons[2];
					Rect sourceRect4 = new Rect(0f, 0f, 1f, 1f);
					Graphics.DrawTexture(screenRect4, texture4, sourceRect4, 0, 0, 0, 0, gray);
				}
			}
			npcRect = mapRect;
			UserPosition.x -= tempRect.x;
			UserPosition.z -= tempRect.y;
			Vector3 eulerAngles = Camera.main.transform.rotation.eulerAngles;
			npcRect.x += UserPosition.x / num2 * mapRect.width - (float)(mapIcons[1].width / 2);
			npcRect.y += mapRect.height - UserPosition.z / num2 * mapRect.height - (float)(mapIcons[1].height / 2);
			npcRect.width = mapIcons[1].width;
			npcRect.height = mapIcons[1].height;
			vCenter.x = npcRect.x + (float)(mapIcons[1].width / 2);
			vCenter.y = npcRect.y + (float)(mapIcons[1].height / 2);
			GUIUtility.RotateAroundPivot(eulerAngles.y, vCenter);
			Graphics.DrawTexture(npcRect, mapIcons[1]);
			GUIUtility.RotateAroundPivot(0f - eulerAngles.y, vCenter);
			npcRect = mapRect;
			npcRect.width = mapIcons[0].width;
			npcRect.height = mapIcons[0].height;
			npcRect.x += UserPosition.x / num2 * mapRect.width - npcRect.width / 2f;
			npcRect.y += mapRect.height - UserPosition.z / num2 * mapRect.height - npcRect.height / 2f;
			Color gray2 = Color.gray;
			if (cntutorialscript.bTutorial && cntutorialscript.bMyPointEvent)
			{
				gray2.a = Mathf.Abs(Mathf.Sin(Time.time * (float)Math.PI));
				GUI.color = gray2;
			}
			vCenter.x = npcRect.x + npcRect.width / 2f;
			vCenter.y = npcRect.y + npcRect.height / 2f;
			Vector3 eulerAngles2 = myUser.transform.rotation.eulerAngles;
			GUIUtility.RotateAroundPivot(eulerAngles2.y, vCenter);
			Rect screenRect5 = npcRect;
			Texture texture5 = mapIcons[0];
			Rect sourceRect5 = new Rect(0f, 0f, 1f, 1f);
			Graphics.DrawTexture(screenRect5, texture5, sourceRect5, 0, 0, 0, 0, gray2);
			GUIUtility.RotateAroundPivot(0f - eulerAngles2.y, vCenter);
		}
		Graphics.DrawTexture(mapRect, LineEffect);
	}

	private void RenderMenu(Rect nRect)
	{
		GUI.BeginGroup(nRect);
		bkRect = WindowRect;
		if (localized.expBartype == eExpBar.eCircleType)
		{
			if (Event.current.type == EventType.Repaint)
			{
				Rect position = bkRect;
				position.x += 5f;
				position.y += 7f;
				position.width = bonusFMBar.width;
				position.height = bonusFMBar.height;
				if (myOwnStatus.iFatigureLevel <= 1)
				{
					GUI.DrawTexture(position, FMBar);
					Color color = GUI.color;
					GUI.color = FMFatigureColor;
					GUI.DrawTexture(position, bonusFMBar);
					GUI.color = color;
					GUIUtility.RotateAroundPivot(fDegree, fPivotPoint);
					GUI.DrawTexture(position, rtBackImage2Right);
					GUIUtility.RotateAroundPivot(0f - fDegree, fPivotPoint);
					if (fDegree > 180f)
					{
						GUI.DrawTexture(position, FMBarRight);
						Color color2 = GUI.color;
						GUI.color = FMFatigureColor;
						GUI.DrawTexture(position, bonusFMBarRight);
						GUI.color = color2;
					}
					else
					{
						GUI.DrawTexture(position, rtBackImage2Left);
					}
				}
				else
				{
					GUI.DrawTexture(position, restFMBar);
					Color color3 = GUI.color;
					GUI.color = FMFatigureColor;
					GUI.DrawTexture(position, FMBar);
					GUI.color = color3;
					GUIUtility.RotateAroundPivot(fDegree, fPivotPoint);
					GUI.DrawTexture(position, rtBackImage2Right);
					GUIUtility.RotateAroundPivot(0f - fDegree, fPivotPoint);
					if (fDegree > 180f)
					{
						GUI.DrawTexture(position, restFMBarRight);
						Color color4 = GUI.color;
						GUI.color = FMFatigureColor;
						GUI.DrawTexture(position, FMBarRight);
						GUI.color = color4;
					}
					else
					{
						GUI.DrawTexture(position, rtBackImage2Left);
					}
				}
			}
			GUI.DrawTexture(WindowRect, rtBackImage);
		}
		else
		{
			GUI.DrawTexture(WindowRect, rtNewBackImage);
		}
		if (localized.alarmtype == eAlarm.eMinimap && GameCondition.IsEventCondition(eCondition.eC_Combat) && !cntutorialscript.IsEvent())
		{
			Color white = Color.white;
			float num = (Mathf.Sin(Time.time * (float)Math.PI * 2f) + 1f) * 0.5f;
			white.a *= num;
			GUI.color = white;
			Rect position2 = new Rect(-8f, 0f, 182f, 182f);
			GUI.DrawTexture(position2, rtAlarmImage);
			GUI.color = Color.white;
		}
		if (GUI.enabled && fSlideMenu > 0f)
		{
			GUI.enabled = false;
		}
		if (!bViewMenu && bNewMail && Event.current.type == EventType.Repaint)
		{
			Color white2 = Color.white;
			white2.a = Mathf.Abs(Mathf.Cos(Time.time * (float)Math.PI * 2f));
			GUI.color = white2;
			GUI.Label(mailRect, mailTexture, GUI.skin.GetStyle("imagewindow2"));
			GUI.color = Color.white;
		}
		GUI.EndGroup();
		if (fSlideMenu > 0f)
		{
			float num2 = fSlideMenu * fSlideMenu;
			float num3 = ((!bViewMenu) ? Mathf.Sin((1f - num2) * (float)Math.PI * 0.5f) : Mathf.Sin(num2 * (float)Math.PI * 0.5f));
			num3 *= num3;
			nRect.x += num3 * nRect.width;
			nRect.width -= num3 * nRect.width;
		}
		GUI.BeginGroup(nRect);
		if (bViewMenu || fSlideMenu > 0f)
		{
			bkRect = MenuRect;
			bkRect.y += WindowRect.height - 60f;
			bkRect.x += WindowRect.width - MenuRect.width;
			GUI.DrawTexture(bkRect, backMenuTexture);
			bkRect.x += 10f;
			bkRect.y += 50f;
			bkRect.height -= 50f;
			bkRect.width -= 20f;
			GUI.BeginGroup(bkRect);
			RenderEDRect.width = bkRect.width - (float)((int)edRect.x * 2);
			GUIStyle style = GUI.skin.button;
			int num4 = 0;
			ButtonRect = RenderEDRect;
			foreach (string item in ButtonName)
			{
				if (item.Equals(TextManager.GetStr("EXIT GAME")))
				{
					style = MenuRedButton;
				}
				bool flag = GUI.enabled;
				ButtonRect.y = RenderEDRect.y + (RenderEDRect.height + 3f) * (float)num4;
				if (GUI.Button(ButtonRect, item, style))
				{
					SoundUtil.ButtonSound();
					if (item == TextManager.GetStr("MY STUFF"))
					{
						OnStatus();
					}
					else if (item == TextManager.GetStr("JOURNAL"))
					{
						OnJournal();
					}
					else if (item == TextManager.GetStr("E-MAIL"))
					{
						OnEMail();
					}
					else if (item == TextManager.GetStr("MAP"))
					{
						OnWorldMap();
					}
					else if (item == TextManager.GetStr("SETTINGS"))
					{
						OnOption();
					}
					else if (item == TextManager.GetStr("GAME GUIDE"))
					{
						OnGuide();
					}
					else if (item == TextManager.GetStr("EXIT GAME"))
					{
						OnQuitMenu();
					}
				}
				if (!bNewMailSelect && item == TextManager.GetStr("E-MAIL"))
				{
					ButtonRect.y = RenderEDRect.y + (RenderEDRect.height + 3f) * (float)num4;
					EMailRect.x = RenderEDRect.x + 20f;
					EMailRect.y = RenderEDRect.y + (RenderEDRect.height + 3f) * (float)num4 + 5f;
					if (!ButtonRect.Contains(Event.current.mousePosition))
					{
						GUI.Label(EMailRect, EmailNoticeTexture);
					}
					else
					{
						GUI.Label(EMailRect, EmailNoticeTextureOver);
					}
				}
				num4++;
				GUI.enabled = flag;
			}
			GUI.EndGroup();
			Rect position3 = new Rect(MenuRect.width - 30f, bkRect.y + 12f - 20f, 23f, 23f);
			if (GUI.Button(position3, "", MenuCloseButton))
			{
				SoundUtil.ButtonSound();
				if ((bool)transform.parent)
				{
					transform.parent.SendMessage("ShowNanoMenu", false);
				}
			}
			if (cnOption.graphicOption.bWindow)
			{
				Rect position4 = new Rect(nRect.width - 45f, nRect.height - 55f, 35f, 31f);
				if (GUI.Button(position4, "", MenuFullscreenToggleF))
				{
					goto IL_08c3;
				}
			}
			if (!cnOption.graphicOption.bWindow)
			{
				Rect position5 = new Rect(nRect.width - 45f, nRect.height - 55f, 35f, 31f);
				if (GUI.Button(position5, "", MenuFullscreenToggleW))
				{
					goto IL_08c3;
				}
			}
		}
		else if (fSlideMenu <= 0f)
		{
			float num5 = 0f;
			if (bTaskEnd)
			{
				bkRect = MenuRect;
				bkRect.y += WindowRect.height + 10f;
				bkRect.x = WindowRect.width - 180f;
				bkRect.width = 180f;
				bkRect.height = 111f;
				Color white3 = Color.white;
				if (fTaskEndTimer < 1f)
				{
					white3.a = fTaskEndTimer;
				}
				GUI.color = white3;
				GUI.DrawTexture(bkRect, TaskBustTexture);
				GUI.color = Color.white;
			}
			if (missionManager.SelectMissionTask != null && missionManager.m_ActivateMissionList.Count > 0 && cnOption.displayOption.bCurrentObjective)
			{
				bkRect = MenuRect;
				bkRect.y += WindowRect.height + 10f;
				bkRect.x += WindowRect.width - MenuRect.width + 20f;
				bkRect.height -= 30f;
				bkRect.width -= 30f;
				GUILayout.BeginArea(bkRect);
				GUI.color = Color.black;
				GUILayout.Label(MissionTitle, MenuCenterBox);
				GUILayout.Space(10f);
				GUILayout.Label(MissionBody, MenuImageWindow);
				GUILayout.EndArea();
				bkRect.y--;
				bkRect.x--;
				GUILayout.BeginArea(bkRect);
				GUI.color = Color.yellow;
				GUILayout.Label(MissionTitle, MenuCenterBox);
				GUILayout.Space(10f);
				GUI.color = Color.white;
				GUILayout.Label(MissionBody, MenuImageWindow);
				GUILayout.EndArea();
				num5 = MenuImageWindow.CalcHeight(new GUIContent(MissionBody), bkRect.width - 1f);
				num5 += MenuCenterBox.CalcHeight(new GUIContent(MissionTitle), bkRect.width - 1f) + 10f;
			}
			if (myOwnStatus.bRingRace && Event.current.type == EventType.Repaint)
			{
				bkRect = MenuRect;
				bkRect.y += WindowRect.height + 10f + num5 + 30f;
				bkRect.x += WindowRect.width - MenuRect.width + 10f;
				bkRect.height = 100f;
				bkRect.width -= 20f;
				GUI.BeginGroup(bkRect);
				GUI.color = Color.white;
				float y = 0f;
				if (fRingEffectTime > 0f)
				{
					float num6 = 2f - fRingEffectTime;
					y = Mathf.Abs(Mathf.Sin((float)Math.PI / 2f + (float)Math.PI * num6 * num6 * num6)) * fRingEffectTime * 40f;
				}
				Rect position6 = new Rect(0f, y, RingTexture.width, RingTexture.height);
				GUI.DrawTexture(position6, RingTexture);
				GUI.color = Color.black;
				Rect position7 = new Rect(52f, 12f, bkRect.width - 30f, 30f);
				GUI.Label(position7, "x " + myOwnStatus.iRingNum.ToString("000"), MenuSmallFont);
				GUI.color = Color.yellow;
				Rect position8 = new Rect(50f, 10f, bkRect.width - 30f, 30f);
				GUI.Label(position8, "x " + myOwnStatus.iRingNum.ToString("000"), MenuSmallFont);
				int num7 = (int)((Time.time - myOwnStatus.fStartTime) * 100f);
				int num8 = num7 / 100;
				int num9 = num8 / 60;
				num8 -= num9 * 60;
				num7 -= num8 * 100 + num9 * 60 * 100;
				GUI.color = Color.black;
				Rect position9 = new Rect(52f, 27f, 45f, 30f);
				GUI.Label(position9, TextManager.GetStr("Time") + ":", GUI.skin.GetStyle("messagetext"));
				GUI.color = Color.white;
				Rect position10 = new Rect(50f, 25f, 45f, 30f);
				GUI.Label(position10, TextManager.GetStr("Time") + ":", GUI.skin.GetStyle("messagetext"));
				GUI.color = Color.black;
				Rect position11 = new Rect(82f, 27f, bkRect.width - 70f, 30f);
				GUI.Label(position11, num9.ToString("00") + ":" + num8.ToString("00") + ":" + num7.ToString("00"), MenuSmallFont);
				GUI.color = Color.yellow;
				Rect position12 = new Rect(80f, 25f, bkRect.width - 70f, 30f);
				GUI.Label(position12, num9.ToString("00") + ":" + num8.ToString("00") + ":" + num7.ToString("00"), MenuSmallFont);
				num9 = (int)(myOwnStatus.fRaceLimitTime / 60f);
				num8 = (int)myOwnStatus.fRaceLimitTime - num9 * 60;
				GUI.color = Color.black;
				Rect position13 = new Rect(52f, 42f, bkRect.width - 30f, 15f);
				GUI.Label(position13, TextManager.GetStr("Limit") + " : " + num9.ToString("00") + ":" + num8.ToString("00"), MenuMessageText);
				GUI.color = Color.red;
				Rect position14 = new Rect(50f, 40f, bkRect.width - 30f, 15f);
				GUI.Label(position14, TextManager.GetStr("Limit") + " : " + num9.ToString("00") + ":" + num8.ToString("00"), MenuMessageText);
				GUI.color = Color.white;
				GUI.EndGroup();
			}
		}
		goto IL_10c9;
		IL_08c3:
		cnOption.ToggleScreen();
		goto IL_10c9;
		IL_10c9:
		GUI.EndGroup();
	}

	private void OnWorldMap()
	{
		if (!cntutorialscript.IsLock(cntutorialscript.eLock.WorldMap))
		{
			cnEvent cnEvent2 = new cnEvent(2, 0);
			cnEvent2[0] = 15;
			cnEvent.SendEvent(cnEvent2);
			cnEvent2 = new cnEvent(2, 3, 0);
			cnEvent.SendEvent(cnEvent2);
		}
	}

	private void OnGuide()
	{
		if (!cntutorialscript.IsLock(cntutorialscript.eLock.Inventory))
		{
			cnEvent sendevent = new cnEvent(2, 18);
			cnEvent.SendEvent(sendevent);
		}
	}

	private void OnQuitMenu()
	{
		if (!cntutorialscript.IsLock(cntutorialscript.eLock.Option))
		{
			cnEvent cnEvent2 = new cnEvent(2, 0);
			cnEvent2[0] = 23;
			cnEvent.SendEvent(cnEvent2);
		}
	}

	private void OnOption()
	{
		if (!cntutorialscript.IsLock(cntutorialscript.eLock.Option))
		{
			cnEvent cnEvent2 = new cnEvent(2, 0);
			cnEvent2[0] = 12;
			cnEvent.SendEvent(cnEvent2);
			cnEvent2 = new cnEvent(2, 3, 0);
			cnEvent.SendEvent(cnEvent2);
		}
	}

	private void OnEMail()
	{
		if (!cntutorialscript.IsLock(cntutorialscript.eLock.Inventory))
		{
			cnEvent sendevent = new cnEvent(2, 0);
			cnEvent.SendEvent(sendevent, 18);
			sendevent = new cnEvent(2, 3, 0);
			cnEvent.SendEvent(sendevent);
			bNewMailSelect = true;
		}
	}

	private void OnJournal()
	{
		if (!cntutorialscript.IsLock(cntutorialscript.eLock.Journal))
		{
			cnEvent cnEvent2 = new cnEvent(2, 0);
			cnEvent2[0] = 7;
			cnEvent.SendEvent(cnEvent2);
			cnEvent2 = new cnEvent(2, 4, 0);
			cnEvent2[0] = 7;
			cnEvent2[1] = eJournalMode.eJM_ActiveMission;
			cnEvent2[2] = null;
			cnEvent2[3] = null;
			cnEvent.SendEvent(cnEvent2);
		}
	}

	private void OnStatus()
	{
		if (!cntutorialscript.IsLock(cntutorialscript.eLock.Inventory))
		{
			cnEvent sendevent = new cnEvent(2, 0);
			cnEvent.SendEvent(sendevent, 6);
			sendevent = new cnEvent(2, 3, 0);
			cnEvent.SendEvent(sendevent, 2);
			cnFirstUseSysManager.CheckCondition(3);
			sendevent = new cnEvent(11, 18);
			cnEvent.SendEvent(sendevent);
		}
	}

	private void OnToQuitLogOut()
	{
		if (!cntutorialscript.IsLock(cntutorialscript.eLock.Quit))
		{
			GroupManager.m_iGroupSize = 0;
			GroupManager.m_iNpcGroupSize = 0;
			bViewWayPoint = false;
			bViewShiny = false;
			bViewMob = false;
			cnEvent sendevent = new cnEvent(3, 1);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(5, 7);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(4, 9);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(7, 3);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(6, 3);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(5, 20);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(2, 17);
			cnEvent.SendEvent(sendevent);
			DongLoader.GabageCollect();
			Logger.Log("LogOut Gabage Collect");
			if (!Application.isEditor)
			{
				cnSystemMessageManager.SetFocusOUt(focus: true);
				sendevent = new cnEvent(9, 6);
				cnEvent.SendEvent(sendevent);
				WorldDataContainer.SkipUpdate(bskip: true);
				GameFrame.bSaveResolution = false;
				Application.ExternalCall("PageOut", gameObject);
			}
			else
			{
				Thread.Sleep(2000);
				sendevent = new cnEvent(9, 6);
				cnEvent.SendEvent(sendevent);
				sendevent = new cnEvent(2, 0);
				sendevent[0] = 1;
				cnEvent.SendEvent(sendevent);
				sendevent = new cnEvent(2, 3, 8);
				cnEvent.SendEvent(sendevent);
				sendevent = new cnEvent(2, 3, 12);
				cnEvent.SendEvent(sendevent);
			}
			Screen.lockCursor = false;
		}
	}

	private void OnToQuit()
	{
		GroupManager.m_iGroupSize = 0;
		GroupManager.m_iNpcGroupSize = 0;
		bViewWayPoint = false;
		bViewShiny = false;
		bViewMob = false;
		cnEvent sendevent = new cnEvent(3, 1);
		cnEvent.SendEvent(sendevent);
		sendevent = new cnEvent(5, 7);
		cnEvent.SendEvent(sendevent);
		sendevent = new cnEvent(4, 9);
		cnEvent.SendEvent(sendevent);
		sendevent = new cnEvent(7, 3);
		cnEvent.SendEvent(sendevent);
		sendevent = new cnEvent(6, 3);
		cnEvent.SendEvent(sendevent);
		sendevent = new cnEvent(5, 20);
		cnEvent.SendEvent(sendevent);
		sendevent = new cnEvent(2, 17);
		cnEvent.SendEvent(sendevent);
		DongLoader.GabageCollect();
		Logger.Log("Quit Gabage Collect");
		if (!Application.isEditor)
		{
			cnSystemMessageManager.SetFocusOUt(focus: true);
			sendevent = new cnEvent(9, 6);
			cnEvent.SendEvent(sendevent);
			WorldDataContainer.SkipUpdate(bskip: true);
			GameFrame.bSaveResolution = false;
			Application.ExternalCall("HomePage", gameObject);
		}
		else
		{
			Thread.Sleep(2000);
			sendevent = new cnEvent(9, 6);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(2, 0);
			sendevent[0] = 1;
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(2, 3, 8);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(2, 3, 12);
			cnEvent.SendEvent(sendevent);
		}
		Screen.lockCursor = false;
	}

	private void OnPayPage()
	{
		if (!cntutorialscript.IsLock(cntutorialscript.eLock.Quit))
		{
			GroupManager.m_iGroupSize = 0;
			GroupManager.m_iNpcGroupSize = 0;
			bViewWayPoint = false;
			bViewShiny = false;
			bViewMob = false;
			cnEvent sendevent = new cnEvent(3, 1);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(5, 7);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(4, 9);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(7, 3);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(6, 3);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(5, 20);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(2, 17);
			cnEvent.SendEvent(sendevent);
			DongLoader.GabageCollect();
			Logger.Log("ToPay Gabage Collect");
			if (!Application.isEditor)
			{
				cnSystemMessageManager.SetFocusOUt(focus: true);
				sendevent = new cnEvent(9, 6);
				cnEvent.SendEvent(sendevent);
				WorldDataContainer.SkipUpdate(bskip: true);
				GameFrame.bSaveResolution = false;
				Application.ExternalCall("PayPage", gameObject);
			}
			else
			{
				Thread.Sleep(2000);
				sendevent = new cnEvent(9, 6);
				cnEvent.SendEvent(sendevent);
				sendevent = new cnEvent(2, 0);
				sendevent[0] = 1;
				cnEvent.SendEvent(sendevent);
				sendevent = new cnEvent(2, 3, 8);
				cnEvent.SendEvent(sendevent);
				sendevent = new cnEvent(2, 3, 12);
				cnEvent.SendEvent(sendevent);
			}
			Screen.lockCursor = false;
		}
	}

	private void OnToCharacter()
	{
		if (!cntutorialscript.IsLock(cntutorialscript.eLock.Quit))
		{
			GroupManager.m_iGroupSize = 0;
			GroupManager.m_iNpcGroupSize = 0;
			bViewWayPoint = false;
			bViewShiny = false;
			bViewMob = false;
			cnEvent sendevent = new cnEvent(3, 1);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(5, 7);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(4, 9);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(7, 3);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(6, 3);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(5, 20);
			cnEvent.SendEvent(sendevent);
			Thread.Sleep(2000);
			DongLoader.GabageCollect();
			Logger.Log("Character Select Gabage Collect");
			sendevent = new cnEvent(9, 6);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(2, 0);
			sendevent[0] = 1;
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(2, 3, 8);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(2, 3, 9);
			cnEvent.SendEvent(sendevent);
			Screen.lockCursor = false;
		}
	}
}

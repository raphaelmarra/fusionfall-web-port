using UnityEngine;

internal class cnRule : MonoBehaviour
{
	public enum FuncType
	{
		Init,
		Max
	}

	public delegate void ManagerFunc(cnEvent myevent);

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[1];

	public GUISkin pSkin;

	private Texture BackPannel;

	private Texture RuleBack;

	private Rect WindowRect;

	private Rect FrameRect;

	private Rect ExitButton;

	private Rect BackRect;

	private Rect RuleBackRect;

	private Rect Title;

	private Rect SubTitle1;

	private Rect SubTitle2;

	private Rect Content1;

	private Rect SubTitle3;

	private Rect Content2;

	private Rect LastComment;

	private string[] strRule;

	public Rect[] imgRect;

	private Texture[] imgRule;

	public Rect rPrev;

	public Rect rNext;

	private int iPrev;

	private int iNext;

	private bool bOldLockCursor;

	public Rect rectClose;

	public GameObject mInventoryManager;

	private InventoryManagerScript mInventoryManagerScript;

	public cnRule()
	{
		ref Rect windowRect = ref WindowRect;
		windowRect = new Rect(0f, 0f, 1020f, 638f);
		WindowRect = WindowRect;
		ref Rect frameRect = ref FrameRect;
		frameRect = new Rect(10f, 50f, 980f, 540f);
		FrameRect = FrameRect;
		ref Rect exitButton = ref ExitButton;
		exitButton = new Rect(987f, 0f, 30f, 30f);
		ExitButton = ExitButton;
		ref Rect backRect = ref BackRect;
		backRect = new Rect(500f, 605f, 80f, 25f);
		BackRect = BackRect;
		ref Rect ruleBackRect = ref RuleBackRect;
		ruleBackRect = new Rect(-6f, 42f, 1034f, 551f);
		RuleBackRect = RuleBackRect;
		ref Rect title = ref Title;
		title = new Rect(15f, -10f, 500f, 60f);
		Title = Title;
		ref Rect subTitle = ref SubTitle1;
		subTitle = new Rect(0f, -35f, 500f, 100f);
		SubTitle1 = SubTitle1;
		ref Rect subTitle2 = ref SubTitle2;
		subTitle2 = new Rect(130f, 25f, 100f, 50f);
		SubTitle2 = SubTitle2;
		ref Rect content = ref Content1;
		content = new Rect(130f, 60f, 380f, 300f);
		Content1 = Content1;
		ref Rect subTitle3 = ref SubTitle3;
		subTitle3 = new Rect(560f, 250f, 200f, 100f);
		SubTitle3 = SubTitle3;
		ref Rect content2 = ref Content2;
		content2 = new Rect(560f, 320f, 320f, 320f);
		Content2 = Content2;
		ref Rect lastComment = ref LastComment;
		lastComment = new Rect(0f, 505f, 1000f, 50f);
		LastComment = LastComment;
		strRule = new string[7];
		imgRect = new Rect[4];
		imgRule = new Texture[4];
		ref Rect reference = ref rPrev;
		reference = new Rect(560f, 320f, 320f, 320f);
		rPrev = rPrev;
		ref Rect reference2 = ref rNext;
		reference2 = new Rect(0f, 505f, 1000f, 50f);
		rNext = rNext;
		base._002Ector();
	}

	private void Awake()
	{
		arrayCallFunc[0] = ReceiveInit;
	}

	private void Start()
	{
		mInventoryManager = GlobalManager.GetManager(11);
		mInventoryManagerScript = (InventoryManagerScript)mInventoryManager.GetComponent(typeof(InventoryManagerScript));
		ref Rect reference = ref imgRect[0];
		reference = new Rect(15f, 40f, 104f, 91f);
		ref Rect reference2 = ref imgRect[1];
		reference2 = new Rect(0f, 150f, 542f, 361f);
		ref Rect reference3 = ref imgRect[2];
		reference3 = new Rect(550f, 0f, 452f, 282f);
		ref Rect reference4 = ref imgRect[3];
		reference4 = new Rect(895f, 305f, 103f, 201f);
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
	}

	public void ReceivePacket(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		if (csSocketData2 != null)
		{
			uint packetType = csSocketData2.GetPacketType();
		}
	}

	private void ReceiveInit(cnEvent myevent)
	{
		if (BackPannel == null)
		{
			BackPannel = AssetLoader.Load("TutorialAssets/panelback.png", typeof(Texture)) as Texture;
		}
		if (RuleBack == null)
		{
			RuleBack = AssetLoader.Load("CharacterCreationAssets/RuleBack.png", typeof(Texture)) as Texture;
		}
		int elementidx = (int)myevent[0];
		RulesTableElement rulesTableElement = (RulesTableElement)TableContainer.GetTableData(32, 0, elementidx);
		iPrev = rulesTableElement.m_iPrev;
		iNext = rulesTableElement.m_iNext;
		for (int i = 0; i < 7; i++)
		{
			StringTableElement stringTableElement = (StringTableElement)TableContainer.GetTableData(32, 1, rulesTableElement.m_iString + i);
			strRule[i] = stringTableElement.m_strName;
		}
		for (int j = 0; j < 4; j++)
		{
			StringTableElement stringTableElement2 = (StringTableElement)TableContainer.GetTableData(32, 1, rulesTableElement.m_iImage + j);
			imgRule[j] = (Texture)AssetLoader.Load("Icons/" + stringTableElement2.m_strComment + ".png", typeof(Texture));
		}
	}

	private void Update()
	{
		Screen.lockCursor = false;
		if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Esc) && !cnSystemMessageManager.IsSysPopUp() && ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Esc))
		{
			cnEvent cnEvent2 = new cnEvent(2, 24);
			cnEvent.SendEvent(cnEvent2);
			if (cnEvent2.iReturn == 1)
			{
				Exit();
			}
		}
	}

	private void OnGUI()
	{
		Vector2 scale = new Vector2(Mathf.Clamp01((float)Screen.width / 1020f), Mathf.Clamp01((float)Screen.height / 638f));
		Vector2 vector = new Vector2(Screen.width, Screen.height);
		Vector2 pivotPoint = vector * 0.5f;
		GUIUtility.ScaleAroundPivot(scale, pivotPoint);
		GUI.skin = pSkin;
		GUI.depth = 9;
		Rect position = new Rect((Screen.width - 1920) / 2, (Screen.height - 1440) / 2, 1920f, 1440f);
		GUI.DrawTexture(position, BackPannel, ScaleMode.ScaleToFit);
		if (cnSystemMessageManager.IsSysPopUp() || GameFrame.bHelp)
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		GUI.depth = 12;
		GUI.skin = pSkin;
		Rect windowRect = WindowRect;
		windowRect.x = ((float)Screen.width - windowRect.width) / 2f;
		windowRect.y = ((float)Screen.height - windowRect.height) / 2f;
		GUI.BeginGroup(windowRect);
		GUI.DrawTexture(RuleBackRect, RuleBack);
		windowRect = FrameRect;
		GUI.Label(Title, strRule[0], "CyanTitle");
		GUI.BeginGroup(windowRect);
		GUI.Label(SubTitle1, strRule[1], "BlueTitleMid");
		GUI.Label(SubTitle2, strRule[2], "BlueTitle");
		GUI.TextArea(Content1, strRule[3], 10, "BlueText");
		GUI.Label(SubTitle3, strRule[4], "BlueTitle");
		GUI.TextArea(Content2, strRule[5], 10, "BlueText");
		GUI.Label(LastComment, strRule[6], "BlueTitleMid");
		for (int i = 0; i < 4; i++)
		{
			GUI.DrawTexture(imgRect[i], imgRule[i]);
		}
		GUI.EndGroup();
		if (cnSystemMessageManager.IsSysPopUp() || GameFrame.bHelp)
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		if (GUI.Button(ExitButton, "", mInventoryManagerScript.FFGuiSkin.GetStyle("closebut")))
		{
			Exit();
			SoundUtil.ButtonSound();
		}
		if (GUI.Button(BackRect, TextManager.GetStr("BACK"), "BlueButton"))
		{
			Exit();
			SoundUtil.ButtonSound();
		}
		if (iPrev > 0 && GUI.Button(rPrev, TextManager.GetStr("PREVIOUS")))
		{
			cnEvent cnEvent2 = new cnEvent();
			cnEvent2[0] = iPrev;
			SoundUtil.ButtonSound();
			ReceiveInit(cnEvent2);
		}
		if (iNext > 0 && GUI.Button(rNext, TextManager.GetStr("NEXT")))
		{
			cnEvent cnEvent3 = new cnEvent();
			cnEvent3[0] = iNext;
			SoundUtil.ButtonSound();
			ReceiveInit(cnEvent3);
		}
		GUI.EndGroup();
	}

	private void Exit()
	{
		Screen.lockCursor = bOldLockCursor;
		cnEvent sendevent = new cnEvent(2, 1);
		cnEvent.SendEvent(sendevent);
	}
}

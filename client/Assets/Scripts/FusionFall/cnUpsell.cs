using UnityEngine;

internal class cnUpsell : MonoBehaviour
{
	public enum FuncType
	{
		Init,
		Max
	}

	public delegate void ManagerFunc(cnEvent myevent);

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[1];

	public GUISkin pSkin;

	public Texture backFillImage;

	public Texture backImage;

	private Rect back;

	private Rect rectDlg;

	public Rect rectCloseButton;

	public Rect rectCancelButton;

	public Rect rectUpsellButton;

	public Rect rectUpgradeButton;

	public Rect rectadvertis;

	private bool bOldLockCursor;

	private bool bPlaySound;

	public Texture backText;

	public static bool bUpsellUpdate;

	private int iLevel;

	private int iOldLevel;

	public cnUpsell()
	{
		ref Rect reference = ref rectDlg;
		reference = new Rect(0f, 0f, 1112f, 641f);
		rectDlg = rectDlg;
		ref Rect reference2 = ref rectCloseButton;
		reference2 = new Rect(1018f, 14f, 26f, 26f);
		rectCloseButton = rectCloseButton;
		ref Rect reference3 = ref rectCancelButton;
		reference3 = new Rect(223f, 555f, 288f, 85f);
		rectCancelButton = rectCancelButton;
		ref Rect reference4 = ref rectUpsellButton;
		reference4 = new Rect(700f, 483f, 334f, 105f);
		rectUpsellButton = rectUpsellButton;
		ref Rect reference5 = ref rectUpgradeButton;
		reference5 = new Rect(795f, 596f, 153f, 26f);
		rectUpgradeButton = rectUpgradeButton;
		ref Rect reference6 = ref rectadvertis;
		reference6 = new Rect(300f, 100f, 92f, 18f);
		rectadvertis = rectadvertis;
		base._002Ector();
	}

	private void Awake()
	{
		arrayCallFunc[0] = ReceiveInit;
	}

	private void Start()
	{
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
		bOldLockCursor = Screen.lockCursor;
		Screen.lockCursor = false;
		bPlaySound = false;
		bUpsellUpdate = true;
		iLevel = (int)myevent[0];
		ShowWindow();
	}

	private void Update()
	{
		if (GameFrame.IsReadyForPlay() && !bPlaySound)
		{
			bPlaySound = true;
		}
		Screen.lockCursor = false;
		if (cnSystemMessageManager.IsSysPopUp() || GameFrame.bHelp)
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		if (!ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Esc))
		{
			return;
		}
		cnEvent cnEvent2 = new cnEvent(2, 24);
		cnEvent.SendEvent(cnEvent2);
		if (cnEvent2.iReturn == 1 && !cnSystemMessageManager.IsSysPopUp())
		{
			cnEvent2.Clear();
			cnEvent2 = new cnEvent(11, 13);
			cnEvent.SendEvent(cnEvent2);
			if ((int)cnEvent2[0] == 0)
			{
				Exit();
			}
		}
	}

	private void ScrollWindow()
	{
		int num = 0;
		int num2 = 0;
		ref Rect reference = ref back;
		reference = new Rect(num, num2, Screen.width, Screen.height);
		num = (Screen.width - (int)rectDlg.width) / 2;
		num2 = (Screen.height - (int)rectDlg.height) / 2;
		ref Rect reference2 = ref rectDlg;
		reference2 = new Rect(num, num2, rectDlg.width, rectDlg.height);
	}

	private void OnGUI()
	{
		ScrollWindow();
		GUISkin skin = GUI.skin;
		GUI.skin = pSkin;
		GUI.depth = 9;
		Rect position = new Rect((Screen.width - 1920) / 2, (Screen.height - 1440) / 2, 1920f, 1440f);
		GUI.DrawTexture(position, backFillImage, ScaleMode.ScaleToFit);
		GUI.DrawTexture(rectDlg, backImage, ScaleMode.ScaleToFit);
		GUI.BeginGroup(rectDlg);
		GUI.Label(rectadvertis, "", pSkin.GetStyle("advertis"));
		if (GUI.Button(rectCancelButton, TextManager.GetStr("CONTINUE PLAYING"), pSkin.GetStyle("CancelButton")) || GUI.Button(rectCloseButton, "", pSkin.GetStyle("close")) || GUI.Button(rectUpgradeButton, TextManager.GetStr("NOT RIGHT NOW"), pSkin.GetStyle("notnow")))
		{
			Exit();
		}
		if (GUI.Button(rectUpsellButton, "", pSkin.GetStyle("upsellbut")))
		{
			OnPayPage();
		}
		GUI.EndGroup();
		GUI.skin = skin;
	}

	private void OnPayPage()
	{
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
		sendevent = new cnEvent(9, 6);
		cnEvent.SendEvent(sendevent);
		sendevent = new cnEvent(2, 17);
		cnEvent.SendEvent(sendevent);
		if (!Application.isEditor)
		{
			cnSystemMessageManager.SetFocusOUt(focus: true);
			sendevent = new cnEvent(9, 6);
			cnEvent.SendEvent(sendevent);
			WorldDataContainer.SkipUpdate(bskip: true);
			GameFrame.bSaveResolution = false;
			Application.ExternalCall("PayPage", gameObject);
		}
		Screen.lockCursor = false;
	}

	public void ShowWindow()
	{
		if (backFillImage == null)
		{
			backFillImage = AssetLoader.Load("TutorialAssets/panelback.png", typeof(Texture)) as Texture;
		}
		if (backImage == null)
		{
			string path = $"TutorialAssets/Upsell_Lvl{iLevel:d}.png";
			backImage = AssetLoader.Load(path, typeof(Texture)) as Texture;
			iOldLevel = iLevel;
			Logger.Log("Upsell_lvl1.png");
		}
		if (iOldLevel != iLevel)
		{
			string text = $"TutorialAssets/Upsell_Lvl{iLevel:d}.png";
			backImage = AssetLoader.Load(text, typeof(Texture)) as Texture;
			iOldLevel = iLevel;
			Logger.Log(text);
		}
		if (iOldLevel == 1)
		{
			ref Rect reference = ref rectCancelButton;
			reference = new Rect(223f, 555f, 288f, 85f);
			ref Rect reference2 = ref rectUpsellButton;
			reference2 = new Rect(700f, 483f, 334f, 105f);
			ref Rect reference3 = ref rectUpgradeButton;
			reference3 = new Rect(795f, 596f, 153f, 26f);
			ref Rect reference4 = ref rectadvertis;
			reference4 = new Rect(690f, 9f, 92f, 18f);
			Logger.Log("level " + iOldLevel);
		}
		else
		{
			ref Rect reference5 = ref rectCancelButton;
			reference5 = new Rect(55f, 555f, 288f, 85f);
			ref Rect reference6 = ref rectUpsellButton;
			reference6 = new Rect(544f, 520f, 334f, 105f);
			ref Rect reference7 = ref rectUpgradeButton;
			reference7 = new Rect(883f, 597f, 153f, 26f);
			ref Rect reference8 = ref rectadvertis;
			reference8 = new Rect(351f, 8f, 92f, 18f);
			Logger.Log("level- " + iOldLevel);
		}
	}

	public void FreeAssets()
	{
		if (backFillImage != null)
		{
			backFillImage = null;
		}
		if (backImage != null)
		{
			backImage = null;
		}
		DongLoader.GabageCollect();
		Logger.Log("cnUpsell Gabage Collect");
	}

	private void Exit()
	{
		Screen.lockCursor = bOldLockCursor;
		cnEvent sendevent = new cnEvent(2, 1);
		cnEvent.SendEvent(sendevent);
		FreeAssets();
	}
}

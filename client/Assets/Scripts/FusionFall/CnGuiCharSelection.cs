using UnityEngine;

public class CnGuiCharSelection : MonoBehaviour
{
	public string strCurName;

	public string strLevel;

	public string strLocation;

	public GUISkin skinCurSkin;

	private Rect rectFullScreen;

	public Rect rectCharRT;

	public Rect rectSelButton;

	private Rect[] rectBGFirst = new Rect[10];

	public Rect rectEtcButton;

	public Rect rectButton0;

	public Rect rectButton1;

	public Rect rectButton2;

	public Rect rectButton3;

	public Rect rectLabel2;

	private Texture texBGBG;

	private Texture[] texBGFirst;

	private Texture[] texBG0;

	private Texture[] texBG1;

	private Texture[] texBG2;

	private Texture[] texBG3;

	private Texture[] texBG4;

	public Texture texDelBG;

	public Texture texDelWin;

	public bool bDeletePressed;

	public bool bDeleteButton;

	public bool bDeleteUIEnabled;

	public Rect rectDelWindow;

	public string strFirstName;

	public bool bCreateButtonEnable;

	public bool bEnterButtonEnabled;

	public bool bDeleteButtonEnable;

	private string[] arrNames;

	private string[] arrZoneNames;

	private string[] arrDongNames;

	private int[] arrLevels;

	public bool bGUIEnabled;

	public Camera cam;

	public Camera[] camMyAvatars;

	private CnCharSelectionMode charSelectionMode;

	public bool bMusic;

	public Texture bgTexture;

	public bool bWarpShard;

	public float fSpeed;

	public CnGuiCharSelection()
	{
		ref Rect reference = ref rectButton0;
		reference = new Rect(43f, 43f, 413f, 67f);
		rectButton0 = rectButton0;
		ref Rect reference2 = ref rectButton1;
		reference2 = new Rect(43f, 141f, 413f, 67f);
		rectButton1 = rectButton1;
		ref Rect reference3 = ref rectButton2;
		reference3 = new Rect(43f, 237f, 413f, 67f);
		rectButton2 = rectButton2;
		ref Rect reference4 = ref rectButton3;
		reference4 = new Rect(43f, 334f, 413f, 67f);
		rectButton3 = rectButton3;
		texBGFirst = new Texture[10];
		texBG0 = new Texture[10];
		texBG1 = new Texture[10];
		texBG2 = new Texture[10];
		texBG3 = new Texture[10];
		texBG4 = new Texture[10];
		bDeleteUIEnabled = true;
		strFirstName = "";
		bCreateButtonEnable = true;
		bEnterButtonEnabled = true;
		bDeleteButtonEnable = true;
		arrNames = new string[4];
		arrZoneNames = new string[4];
		arrDongNames = new string[4];
		arrLevels = new int[4];
		bGUIEnabled = true;
		camMyAvatars = new Camera[4];
		bMusic = true;
		fSpeed = 100f;
		base._002Ector();
	}

	private void Awake()
	{
		ref Rect reference = ref rectFullScreen;
		reference = new Rect(0f, 0f, 1920f, 1440f);
		for (int i = 0; i < 10; i++)
		{
			rectBGFirst[i].width = 542f;
			rectBGFirst[i].height = 477f;
			rectBGFirst[i].x = 542 * i;
		}
		ref Rect reference2 = ref rectLabel2;
		reference2 = new Rect(100f, 560f, 300f, 20f);
		ref Rect reference3 = ref rectDelWindow;
		reference3 = new Rect(Screen.width / 2 - 200, Screen.height / 2 - 150, 400f, 150f);
		charSelectionMode = GetComponent(typeof(CnCharSelectionMode)) as CnCharSelectionMode;
	}

	public void LoadAssets()
	{
		if (texBGBG == null)
		{
			texBGBG = AssetLoader.Load("CharacterCreationAssets/CSBG.png", typeof(Texture)) as Texture;
		}
		for (int i = 0; i < 10; i++)
		{
			if (texBG0[i] == null)
			{
				texBG0[i] = AssetLoader.Load("CharacterCreationAssets/CSFutureBG_" + (i + 1) + ".png", typeof(Texture)) as Texture;
			}
			if (texBG1[i] == null)
			{
				texBG1[i] = AssetLoader.Load("CharacterCreationAssets/CSSuburbsBG_" + (i + 1) + ".png", typeof(Texture)) as Texture;
			}
			if (texBG2[i] == null)
			{
				texBG2[i] = AssetLoader.Load("CharacterCreationAssets/CSDowntownBG_" + (i + 1) + ".png", typeof(Texture)) as Texture;
			}
			if (texBG3[i] == null)
			{
				texBG3[i] = AssetLoader.Load("CharacterCreationAssets/CSWildsBG_" + (i + 1) + ".png", typeof(Texture)) as Texture;
			}
			if (texBG4[i] == null)
			{
				texBG4[i] = AssetLoader.Load("CharacterCreationAssets/CSDarklandsBG_" + (i + 1) + ".png", typeof(Texture)) as Texture;
			}
		}
		texBGFirst = texBG0;
	}

	public void FreeAssets()
	{
		texBGBG = null;
		for (int i = 0; i < 10; i++)
		{
			texBG0[i] = null;
			texBG1[i] = null;
			texBG2[i] = null;
			texBG3[i] = null;
			texBG4[i] = null;
		}
		texBGFirst = texBG0;
		DongLoader.GabageCollect();
		Logger.Log("Lobby Gabage Collect");
	}

	private void Update()
	{
		UpdateRotateBackground();
	}

	private void OnGUI()
	{
		if (charSelectionMode.bPlayMovie)
		{
			return;
		}
		rectFullScreen.x = (Screen.width - 1920) / 2;
		rectFullScreen.y = (Screen.height - 1440) / 2;
		ref Rect reference = ref rectCharRT;
		reference = new Rect(Screen.width / 2 - 510, Screen.height / 2 - 315, 600f, 600f);
		ref Rect reference2 = ref rectSelButton;
		reference2 = new Rect(Screen.width / 2 + 30, Screen.height / 2 - 288, 478f, 600f);
		ref Rect reference3 = ref rectEtcButton;
		reference3 = new Rect(Screen.width / 2 + 70, Screen.height / 6 + 320, 330f, 270f);
		GUI.depth = 10;
		GUI.skin = skinCurSkin;
		if (bWarpShard || charSelectionMode.isTutorial)
		{
			if ((bool)bgTexture)
			{
				Rect position = new Rect(0f, 0f, Screen.width, Screen.height);
				GUI.DrawTexture(position, bgTexture, ScaleMode.ScaleToFit);
			}
			return;
		}
		OnGUIRotateBackground();
		if ((bool)texBGBG)
		{
			GUI.DrawTexture(rectFullScreen, texBGBG);
		}
		if (bDeletePressed)
		{
			bGUIEnabled = false;
			if (bDeleteUIEnabled)
			{
				GUI.enabled = true;
			}
			else
			{
				GUI.enabled = false;
			}
			Rect clientRect = new Rect(0f, 0f, Screen.width, Screen.height);
			GUI.Window(99, clientRect, DoDelWindow, "", "Transparent");
			GUI.BringWindowToFront(99);
		}
		GUI.depth = 10;
		if (bGUIEnabled)
		{
			GUI.enabled = true;
		}
		else
		{
			GUI.enabled = false;
		}
		DoAvatarWindow(rectCharRT);
		DoSelWindow(rectSelButton);
		Rect position2 = new Rect(20f, Screen.height - 23 - 15, 90f, 23f);
		if (GUI.Button(position2, TextManager.GetStr("QUIT"), "QuitButton"))
		{
			charSelectionMode.Logout();
		}
		if (cnOption.graphicOption.bWindow)
		{
			Rect position3 = new Rect(Screen.width - 45, Screen.height - 35, 35f, 31f);
			if (GUI.Button(position3, "", "FullscreenToggleF"))
			{
				goto IL_02f5;
			}
		}
		if (!cnOption.graphicOption.bWindow)
		{
			Rect position4 = new Rect(Screen.width - 45, Screen.height - 35, 35f, 31f);
			if (!GUI.Button(position4, "", "FullscreenToggleW"))
			{
				return;
			}
			goto IL_02f5;
		}
		return;
		IL_02f5:
		cnOption.ToggleScreen();
	}

	private void DoSelWindow(Rect rectPos)
	{
		GUI.BeginGroup(rectPos);
		Rect position = new Rect(134f, 2f, 217f, 25f);
		GUI.Label(position, TextManager.GetStr("SELECT A CHARACTER"), "Transparent2");
		if (charSelectionMode.arrCharacterInfo[0].bEmpty)
		{
			GUI.Label(rectButton0, "", "CharButtonEmpty");
			Rect position2 = new Rect(220f, 71f, 63f, 15f);
			GUI.Label(position2, TextManager.GetStr("EMPTY"), "Transparent3");
			Rect position3 = new Rect(23f, 93f, 69f, 23f);
			GUI.Label(position3, "", "DiskBack");
			Rect position4 = new Rect(23f, 106f, 69f, 23f);
			GUI.Label(position4, "", "DiskFront");
		}
		else
		{
			if (charSelectionMode.iCurCharacterIndex == 0)
			{
				GUI.Label(rectButton0, "", "CharButtonOver");
			}
			else if (GUI.Button(rectButton0, "", "CharButton"))
			{
				SoundUtil.ButtonSound();
				charSelectionMode.SetCurCharacter(0);
			}
			Rect position5 = new Rect(23f, 93f, 69f, 23f);
			GUI.Label(position5, "", "DiskBack");
			Rect position6 = new Rect(26f, 31f, 63f, 85f);
			AvatarUtil.DrawCamera(position6, camMyAvatars[0]);
			Rect position7 = new Rect(23f, 106f, 69f, 23f);
			GUI.Label(position7, "", "DiskFront");
			if ((rectButton0.Contains(Event.current.mousePosition) || charSelectionMode.iCurCharacterIndex == 0) && bGUIEnabled)
			{
				Rect position8 = new Rect(85f, 52f, 370f, 16f);
				GUI.Label(position8, arrNames[0], "CharNameDown");
				Rect position9 = new Rect(98f, 70f, 97f, 16f);
				GUI.Label(position9, TextManager.GetStr("LEVEL") + " " + arrLevels[0], "CharNameDown");
				if (arrDongNames[0] == TextManager.GetStr("CHARACTER CREATION"))
				{
					Rect position10 = new Rect(98f, 87f, 250f, 16f);
					GUI.Label(position10, arrDongNames[0] + "  " + arrZoneNames[0], "CharNameDown");
				}
				else
				{
					Rect position11 = new Rect(98f, 87f, 250f, 16f);
					GUI.Label(position11, arrDongNames[0] + " - " + arrZoneNames[0], "CharNameDown");
				}
			}
			else
			{
				Rect position12 = new Rect(85f, 52f, 370f, 16f);
				GUI.Label(position12, arrNames[0], "CharNameUp");
				Rect position13 = new Rect(98f, 70f, 97f, 16f);
				GUI.Label(position13, TextManager.GetStr("LEVEL") + " " + arrLevels[0], "CharLevelUp");
				if (arrDongNames[0] == TextManager.GetStr("CHARACTER CREATION"))
				{
					Rect position14 = new Rect(98f, 87f, 250f, 16f);
					GUI.Label(position14, arrDongNames[0] + " - " + arrZoneNames[0], "CharLevelUp");
				}
				else
				{
					Rect position15 = new Rect(98f, 87f, 250f, 16f);
					GUI.Label(position15, arrDongNames[0] + "  " + arrZoneNames[0], "CharLevelUp");
				}
			}
		}
		if (charSelectionMode.arrCharacterInfo[1].bEmpty)
		{
			if (charSelectionMode.iOpenBeta == 1)
			{
				Rect position16 = new Rect(rectButton1);
				GUI.Label(position16, "", "CharButtonSubscription");
				Rect position17 = new Rect(165f, 162f, 172f, 16f);
				GUI.Label(position17, TextManager.GetStr("UNLIMITED ACCESS ONLY"), "Transparent3");
				Rect position18 = new Rect(42f, 176f, 32f, 36f);
				GUI.Label(position18, "", "CharLock");
			}
			else
			{
				Rect position19 = new Rect(rectButton1);
				GUI.Label(position19, "", "CharButtonEmpty");
				Rect position20 = new Rect(220f, 169f, 63f, 15f);
				GUI.Label(position20, TextManager.GetStr("EMPTY"), "Transparent3");
				Rect position21 = new Rect(23f, 190f, 69f, 23f);
				GUI.Label(position21, "", "DiskBack");
				Rect position22 = new Rect(23f, 203f, 69f, 23f);
				GUI.Label(position22, "", "DiskFront");
			}
		}
		else
		{
			if (charSelectionMode.iOpenBeta == 0)
			{
				if (charSelectionMode.iCurCharacterIndex == 1)
				{
					GUI.Label(rectButton1, "", "CharButtonOver");
				}
				else if (GUI.Button(rectButton1, "", "CharButton"))
				{
					SoundUtil.ButtonSound();
					charSelectionMode.SetCurCharacter(1);
				}
			}
			if ((rectButton1.Contains(Event.current.mousePosition) || charSelectionMode.iCurCharacterIndex == 1) && bGUIEnabled && charSelectionMode.iOpenBeta == 0)
			{
				Rect position23 = new Rect(85f, 148f, 370f, 16f);
				GUI.Label(position23, arrNames[1], "CharNameDown");
				Rect position24 = new Rect(98f, 166f, 97f, 16f);
				GUI.Label(position24, TextManager.GetStr("LEVEL") + " " + arrLevels[1], "CharNameDown");
				if (arrDongNames[1] == TextManager.GetStr("CHARACTER CREATION"))
				{
					Rect position25 = new Rect(98f, 184f, 250f, 16f);
					GUI.Label(position25, arrDongNames[1] + "  " + arrZoneNames[1], "CharNameDown");
				}
				else
				{
					Rect position26 = new Rect(98f, 184f, 250f, 16f);
					GUI.Label(position26, arrDongNames[1] + " - " + arrZoneNames[1], "CharNameDown");
				}
				Rect position27 = new Rect(23f, 190f, 69f, 23f);
				GUI.Label(position27, "", "DiskBack");
				Rect position28 = new Rect(26f, 128f, 63f, 85f);
				AvatarUtil.DrawCamera(position28, camMyAvatars[1]);
				Rect position29 = new Rect(23f, 203f, 69f, 23f);
				GUI.Label(position29, "", "DiskFront");
			}
			else
			{
				Rect position30 = new Rect(85f, 148f, 370f, 16f);
				GUI.Label(position30, arrNames[1], "CharNameUp");
				Rect position31 = new Rect(98f, 166f, 97f, 16f);
				GUI.Label(position31, TextManager.GetStr("LEVEL") + " " + arrLevels[1], "CharLevelUp");
				if (arrDongNames[1] == TextManager.GetStr("CHARACTER CREATION"))
				{
					Rect position32 = new Rect(98f, 184f, 250f, 16f);
					GUI.Label(position32, arrDongNames[1] + "  " + arrZoneNames[1], "CharLevelUp");
				}
				else
				{
					Rect position33 = new Rect(98f, 184f, 250f, 16f);
					GUI.Label(position33, arrDongNames[1] + " - " + arrZoneNames[1], "CharLevelUp");
				}
				Rect position34 = new Rect(23f, 190f, 69f, 23f);
				GUI.Label(position34, "", "DiskBack");
				Rect position35 = new Rect(26f, 128f, 63f, 85f);
				AvatarUtil.DrawCamera(position35, camMyAvatars[1]);
				Rect position36 = new Rect(23f, 203f, 69f, 23f);
				GUI.Label(position36, "", "DiskFront");
			}
			if (charSelectionMode.iOpenBeta == 1)
			{
				Rect position37 = new Rect(rectButton1);
				GUI.Label(position37, "", "CharButtonSubscription");
				Rect position38 = new Rect(165f, 162f, 172f, 16f);
				GUI.Label(position38, TextManager.GetStr("UNLIMITED ACCESS ONLY"), "Transparent3");
				Rect position39 = new Rect(23f, 190f, 69f, 23f);
				GUI.Label(position39, "", "DiskBack");
				Rect position40 = new Rect(26f, 128f, 63f, 85f);
				AvatarUtil.DrawCamera(position40, camMyAvatars[1]);
				Rect position41 = new Rect(23f, 203f, 69f, 23f);
				GUI.Label(position41, "", "DiskFront");
				Rect position42 = new Rect(42f, 176f, 32f, 36f);
				GUI.Label(position42, "", "CharLock");
			}
		}
		if (charSelectionMode.arrCharacterInfo[2].bEmpty)
		{
			if (CnCharSelectionMode.iPaymentFlag == 0 || charSelectionMode.iOpenBeta == 1)
			{
				Rect position43 = new Rect(rectButton2);
				GUI.Label(position43, "", "CharButtonSubscription");
				Rect position44 = new Rect(165f, 264f, 172f, 16f);
				GUI.Label(position44, TextManager.GetStr("UNLIMITED ACCESS ONLY"), "Transparent3");
				Rect position45 = new Rect(42f, 273f, 32f, 36f);
				GUI.Label(position45, "", "CharLock");
			}
			else
			{
				Rect position46 = new Rect(rectButton2);
				GUI.Label(position46, "", "CharButtonEmpty");
				Rect position47 = new Rect(220f, 265f, 63f, 15f);
				GUI.Label(position47, TextManager.GetStr("EMPTY"), "Transparent3");
				Rect position48 = new Rect(23f, 287f, 69f, 23f);
				GUI.Label(position48, "", "DiskBack");
				Rect position49 = new Rect(23f, 300f, 69f, 23f);
				GUI.Label(position49, "", "DiskFront");
			}
		}
		else
		{
			if (CnCharSelectionMode.iPaymentFlag != 0 && charSelectionMode.iOpenBeta == 0)
			{
				if (charSelectionMode.iCurCharacterIndex == 2)
				{
					GUI.Label(rectButton2, "", "CharButtonOver");
				}
				else if (GUI.Button(rectButton2, "", "CharButton"))
				{
					SoundUtil.ButtonSound();
					charSelectionMode.SetCurCharacter(2);
				}
			}
			if ((rectButton2.Contains(Event.current.mousePosition) || charSelectionMode.iCurCharacterIndex == 2) && bGUIEnabled && CnCharSelectionMode.iPaymentFlag != 0 && charSelectionMode.iOpenBeta == 0)
			{
				Rect position50 = new Rect(85f, 244f, 370f, 16f);
				GUI.Label(position50, arrNames[2], "CharNameDown");
				Rect position51 = new Rect(98f, 262f, 97f, 16f);
				GUI.Label(position51, TextManager.GetStr("LEVEL") + " " + arrLevels[2], "CharNameDown");
				if (arrDongNames[2] == TextManager.GetStr("CHARACTER CREATION"))
				{
					Rect position52 = new Rect(98f, 280f, 250f, 16f);
					GUI.Label(position52, arrDongNames[2] + "  " + arrZoneNames[2], "CharNameDown");
				}
				else
				{
					Rect position53 = new Rect(98f, 280f, 250f, 16f);
					GUI.Label(position53, arrDongNames[2] + " - " + arrZoneNames[2], "CharNameDown");
				}
				Rect position54 = new Rect(23f, 287f, 69f, 23f);
				GUI.Label(position54, "", "DiskBack");
				Rect position55 = new Rect(26f, 225f, 63f, 85f);
				AvatarUtil.DrawCamera(position55, camMyAvatars[2]);
				Rect position56 = new Rect(23f, 300f, 69f, 23f);
				GUI.Label(position56, "", "DiskFront");
			}
			else
			{
				Rect position57 = new Rect(85f, 244f, 370f, 16f);
				GUI.Label(position57, arrNames[2], "CharNameUp");
				Rect position58 = new Rect(98f, 262f, 97f, 16f);
				GUI.Label(position58, TextManager.GetStr("LEVEL") + arrLevels[2], "CharLevelUp");
				if (arrDongNames[2] == TextManager.GetStr("CHARACTER CREATION"))
				{
					Rect position59 = new Rect(98f, 280f, 250f, 16f);
					GUI.Label(position59, arrDongNames[2] + "  " + arrZoneNames[2], "CharLevelUp");
				}
				else
				{
					Rect position60 = new Rect(98f, 280f, 250f, 16f);
					GUI.Label(position60, arrDongNames[2] + " - " + arrZoneNames[2], "CharLevelUp");
				}
				Rect position61 = new Rect(23f, 287f, 69f, 23f);
				GUI.Label(position61, "", "DiskBack");
				Rect position62 = new Rect(26f, 225f, 63f, 85f);
				AvatarUtil.DrawCamera(position62, camMyAvatars[2]);
				Rect position63 = new Rect(23f, 300f, 69f, 23f);
				GUI.Label(position63, "", "DiskFront");
			}
			if (CnCharSelectionMode.iPaymentFlag == 0 || charSelectionMode.iOpenBeta == 1)
			{
				Rect position64 = new Rect(rectButton2);
				GUI.Label(position64, "", "CharButtonSubscription");
				Rect position65 = new Rect(165f, 264f, 172f, 16f);
				GUI.Label(position65, TextManager.GetStr("UNLIMITED ACCESS ONLY"), "Transparent3");
				Rect position66 = new Rect(23f, 287f, 69f, 23f);
				GUI.Label(position66, "", "DiskBack");
				Rect position67 = new Rect(26f, 225f, 63f, 85f);
				AvatarUtil.DrawCamera(position67, camMyAvatars[2]);
				Rect position68 = new Rect(23f, 300f, 69f, 23f);
				GUI.Label(position68, "", "DiskFront");
				Rect position69 = new Rect(42f, 273f, 32f, 36f);
				GUI.Label(position69, "", "CharLock");
			}
		}
		if (charSelectionMode.arrCharacterInfo[3].bEmpty)
		{
			if (CnCharSelectionMode.iPaymentFlag == 0 || charSelectionMode.iOpenBeta == 1)
			{
				Rect position70 = new Rect(rectButton3);
				GUI.Label(position70, "", "CharButtonSubscription");
				Rect position71 = new Rect(165f, 361f, 172f, 16f);
				GUI.Label(position71, TextManager.GetStr("UNLIMITED ACCESS ONLY"), "Transparent3");
				Rect position72 = new Rect(42f, 370f, 32f, 36f);
				GUI.Label(position72, "", "CharLock");
			}
			else
			{
				Rect position73 = new Rect(rectButton3);
				GUI.Label(position73, "", "CharButtonEmpty");
				Rect position74 = new Rect(220f, 362f, 63f, 15f);
				GUI.Label(position74, TextManager.GetStr("EMPTY"), "Transparent3");
				Rect position75 = new Rect(23f, 383f, 69f, 23f);
				GUI.Label(position75, "", "DiskBack");
				Rect position76 = new Rect(23f, 396f, 69f, 23f);
				GUI.Label(position76, "", "DiskFront");
			}
		}
		else
		{
			if (CnCharSelectionMode.iPaymentFlag != 0 && charSelectionMode.iOpenBeta == 0)
			{
				if (charSelectionMode.iCurCharacterIndex == 3)
				{
					GUI.Label(rectButton3, "", "CharButtonOver");
				}
				else if (GUI.Button(rectButton3, "", "CharButton"))
				{
					SoundUtil.ButtonSound();
					charSelectionMode.SetCurCharacter(3);
				}
			}
			if ((rectButton3.Contains(Event.current.mousePosition) || charSelectionMode.iCurCharacterIndex == 3) && CnCharSelectionMode.iPaymentFlag != 0 && bGUIEnabled && charSelectionMode.iOpenBeta == 0)
			{
				Rect position77 = new Rect(85f, 341f, 370f, 16f);
				GUI.Label(position77, arrNames[3], "CharNameDown");
				Rect position78 = new Rect(98f, 359f, 97f, 16f);
				GUI.Label(position78, TextManager.GetStr("LEVEL") + " " + arrLevels[3], "CharNameDown");
				if (arrDongNames[3] == TextManager.GetStr("CHARACTER CREATION"))
				{
					Rect position79 = new Rect(98f, 377f, 250f, 16f);
					GUI.Label(position79, arrDongNames[3] + "  " + arrZoneNames[3], "CharNameDown");
				}
				else
				{
					Rect position80 = new Rect(98f, 377f, 250f, 16f);
					GUI.Label(position80, arrDongNames[3] + " - " + arrZoneNames[3], "CharNameDown");
				}
				Rect position81 = new Rect(23f, 383f, 69f, 23f);
				GUI.Label(position81, "", "DiskBack");
				Rect position82 = new Rect(26f, 321f, 63f, 85f);
				AvatarUtil.DrawCamera(position82, camMyAvatars[3]);
				Rect position83 = new Rect(23f, 396f, 69f, 23f);
				GUI.Label(position83, "", "DiskFront");
			}
			else
			{
				Rect position84 = new Rect(85f, 341f, 370f, 16f);
				GUI.Label(position84, arrNames[3], "CharNameUp");
				Rect position85 = new Rect(98f, 359f, 97f, 16f);
				GUI.Label(position85, TextManager.GetStr("LEVEL") + " " + arrLevels[3], "CharLevelUp");
				if (arrDongNames[3] == TextManager.GetStr("CHARACTER CREATION"))
				{
					Rect position86 = new Rect(98f, 377f, 250f, 16f);
					GUI.Label(position86, arrDongNames[3] + "  " + arrZoneNames[3], "CharLevelUp");
				}
				else
				{
					Rect position87 = new Rect(98f, 377f, 250f, 16f);
					GUI.Label(position87, arrDongNames[3] + " - " + arrZoneNames[3], "CharLevelUp");
				}
				Rect position88 = new Rect(23f, 383f, 69f, 23f);
				GUI.Label(position88, "", "DiskBack");
				Rect position89 = new Rect(26f, 321f, 63f, 85f);
				AvatarUtil.DrawCamera(position89, camMyAvatars[3]);
				Rect position90 = new Rect(23f, 396f, 69f, 23f);
				GUI.Label(position90, "", "DiskFront");
			}
			if (CnCharSelectionMode.iPaymentFlag == 0 || charSelectionMode.iOpenBeta == 1)
			{
				Rect position91 = new Rect(rectButton3);
				GUI.Label(position91, "", "CharButtonSubscription");
				Rect position92 = new Rect(165f, 361f, 172f, 16f);
				GUI.Label(position92, TextManager.GetStr("UNLIMITED ACCESS ONLY"), "Transparent3");
				Rect position93 = new Rect(23f, 383f, 69f, 23f);
				GUI.Label(position93, "", "DiskBack");
				Rect position94 = new Rect(26f, 321f, 63f, 85f);
				AvatarUtil.DrawCamera(position94, camMyAvatars[3]);
				Rect position95 = new Rect(23f, 396f, 69f, 23f);
				GUI.Label(position95, "", "DiskFront");
				Rect position96 = new Rect(42f, 370f, 32f, 36f);
				GUI.Label(position96, "", "CharLock");
			}
		}
		if (CnCharSelectionMode.iPaymentFlag == 0 && (rectButton3.Contains(Event.current.mousePosition) || rectButton2.Contains(Event.current.mousePosition)) && Event.current.type == EventType.MouseUp && bGUIEnabled)
		{
			bGUIEnabled = false;
			cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_Ok, gameObject, "SubscriptionOK", "", "Subscription only");
		}
		if (bDeleteButtonEnable)
		{
			Rect position97 = new Rect(47f, 449f, 188f, 25f);
			if (GUI.Button(position97, TextManager.GetStr("DELETE CHARACTER"), "QuitButton"))
			{
				SoundUtil.ButtonSound();
				bDeletePressed = true;
			}
		}
		if (bCreateButtonEnable)
		{
			Rect position98 = new Rect(244f, 449f, 188f, 25f);
			if (GUI.Button(position98, TextManager.GetStr("CREATE CHARACTER"), "CreateButton"))
			{
				SoundUtil.ButtonSound();
				bGUIEnabled = false;
				charSelectionMode.CreateCharacter();
			}
		}
		if (bEnterButtonEnabled)
		{
			Rect position99 = new Rect(83f, 503f, 325f, 57f);
			if (GUI.Button(position99, TextManager.GetStr("ENTER THE GAME"), "EnterGame"))
			{
				SoundUtil.ButtonSound();
				bGUIEnabled = false;
				charSelectionMode.Play();
			}
		}
		Rect position100 = new Rect(225f, 567f, 86f, 30f);
		bool flag = GUI.Toggle(position100, bMusic, "", "MusicToggle");
		if (flag != bMusic)
		{
			bMusic = flag;
			ResetMusicOff();
		}
		GUI.EndGroup();
	}

	private void DoSelWindow2(Rect rectPos)
	{
		GUILayout.BeginArea(rectPos);
		GUILayout.BeginVertical();
		GUILayout.BeginHorizontal();
		GUILayout.FlexibleSpace();
		if (bEnterButtonEnabled && GUILayout.Button(TextManager.GetStr("Enter the Game"), GUILayout.Width(310f), GUILayout.Height(60f)))
		{
			SoundUtil.ButtonSound();
			bGUIEnabled = false;
			charSelectionMode.Play();
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(5f);
		GUILayout.BeginHorizontal();
		GUILayout.FlexibleSpace();
		if (bCreateButtonEnable && GUILayout.Button(TextManager.GetStr("Create Character"), GUILayout.Width(250f), GUILayout.Height(40f)))
		{
			SoundUtil.ButtonSound();
			bGUIEnabled = false;
			charSelectionMode.CreateCharacter();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.FlexibleSpace();
		if (bDeleteButtonEnable && GUILayout.Button(TextManager.GetStr("Delete Character"), GUILayout.Width(250f), GUILayout.Height(40f)))
		{
			SoundUtil.ButtonSound();
			bDeletePressed = true;
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(5f);
		GUILayout.BeginHorizontal();
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.EndVertical();
		GUILayout.EndArea();
	}

	private void DoDelWindow(int WindowID)
	{
		Color color = new Color(0f, 0f, 0f, 0.75f);
		GUI.color = color;
		Rect position = new Rect(0f, 0f, Screen.width, Screen.height);
		GUI.DrawTexture(position, texDelBG);
		Color color2 = new Color(1f, 1f, 1f, 1f);
		GUI.color = color2;
		Rect position2 = new Rect(Screen.width / 2 - 263, Screen.height / 2 - 82, 526f, 164f);
		GUI.BeginGroup(position2, texDelWin);
		Rect position3 = new Rect(176f, 15f, 173f, 17f);
		GUI.Label(position3, TextManager.GetStr("DELETE CHARACTER"), "Transparent3");
		Rect position4 = new Rect(118f, 36f, 288f, 17f);
		GUI.Label(position4, TextManager.GetStr("Please enter your character's first name to delete"), "DeleteText");
		GUI.SetNextControlName("delname");
		Rect position5 = new Rect(75f, 73f, 378f, 24f);
		strFirstName = GUI.TextField(position5, strFirstName, 32, "DeleteText");
		if (GUI.changed)
		{
			strFirstName = CoordUtil.StringSplit(strFirstName, '\n');
		}
		Rect position6 = new Rect(40f, 125f, 152f, 27f);
		if (GUI.Button(position6, TextManager.GetStr("CANCEL"), "cancel"))
		{
			SoundUtil.Playsound("No_Button");
			bGUIEnabled = true;
			bDeletePressed = false;
			bDeleteUIEnabled = true;
		}
		Rect position7 = new Rect(335f, 125f, 152f, 27f);
		if (GUI.Button(position7, TextManager.GetStr("DELETE"), "QuitButton"))
		{
			SoundUtil.Playsound("Yes_Button");
			charSelectionMode.DeleteCharacter(strFirstName);
		}
		GUI.EndGroup();
		GUI.FocusControl("delname");
	}

	public void SetCharNames()
	{
		if (charSelectionMode.iCharsInArrCharacterInfo == 0)
		{
			for (int i = 0; i < 4; i++)
			{
				arrNames[i] = "";
				arrZoneNames[i] = "";
				arrDongNames[i] = "";
				arrLevels[i] = 0;
			}
			strCurName = "";
			strLevel = "";
			return;
		}
		for (int j = 0; j < 4; j++)
		{
			sCharacterInfo sCharacterInfo2 = charSelectionMode.arrCharacterInfo[j];
			if (!sCharacterInfo2.bEmpty)
			{
				string text = ((sCharacterInfo2.sStyle.iNameCheck != 1) ? $"Player {sCharacterInfo2.sStyle.iPC_UID}" : (sCharacterInfo2.sStyle.szFirstName + " " + sCharacterInfo2.sStyle.szLastName));
				arrNames[j] = text;
				if (sCharacterInfo2.sStyle2.iAppearanceFlag == 0)
				{
					arrDongNames[j] = TextManager.GetStr("CHARACTER CREATION");
					arrZoneNames[j] = "";
				}
				else if (sCharacterInfo2.sStyle2.iTutorialFlag == 0)
				{
					arrDongNames[j] = TextManager.GetStr("TECH SQUARE");
					arrZoneNames[j] = WorldDataContainer.GetLocalZoneName("The Future").ToUpper();
				}
				else
				{
					cnEvent cnEvent2 = new cnEvent(9, 4);
					Vector3 kVec = default;
					CoordUtil.ServerToClient(ref sCharacterInfo2.iX, ref sCharacterInfo2.iY, ref sCharacterInfo2.iZ, ref kVec);
					cnEvent2[0] = new Vector2
					{
						x = kVec.x,
						y = kVec.z
					};
					cnEvent.SendEvent(cnEvent2);
					arrDongNames[j] = (string)cnEvent2[0];
					arrZoneNames[j] = (string)cnEvent2[1];
					if (arrDongNames[j].Length > 0)
					{
						char[] array = arrDongNames[j].ToCharArray();
						for (int k = 0; k < array.Length; k++)
						{
							char c = array[k];
							array[k] = char.ToUpper(c);
						}
						arrDongNames[j] = new string(array);
					}
					if (arrZoneNames[j].Length > 0)
					{
						char[] array2 = arrZoneNames[j].ToCharArray();
						for (int l = 0; l < array2.Length; l++)
						{
							char c2 = array2[l];
							array2[l] = char.ToUpper(c2);
						}
						arrZoneNames[j] = new string(array2);
					}
				}
				arrLevels[j] = sCharacterInfo2.iLevel;
			}
			else
			{
				arrNames[j] = "";
				arrZoneNames[j] = "";
				arrDongNames[j] = "";
				arrLevels[j] = 0;
			}
		}
	}

	public void SetCurCharNameNLevel(int iIndex, int iLevel)
	{
		strCurName = arrNames[iIndex];
		strLevel = $"Level {iLevel}";
		if (arrZoneNames[iIndex] == WorldDataContainer.GetLocalZoneName("The Future").ToUpper())
		{
			texBGFirst = texBG0;
		}
		else if (arrZoneNames[iIndex] == WorldDataContainer.GetLocalZoneName("The Suburbs").ToUpper())
		{
			texBGFirst = texBG1;
		}
		else if (arrZoneNames[iIndex] == WorldDataContainer.GetLocalZoneName("Downtown").ToUpper())
		{
			texBGFirst = texBG2;
		}
		else if (arrZoneNames[iIndex] == WorldDataContainer.GetLocalZoneName("The Wilds").ToUpper())
		{
			texBGFirst = texBG3;
		}
		else if (arrZoneNames[iIndex] == WorldDataContainer.GetLocalZoneName("The Darklands").ToUpper())
		{
			texBGFirst = texBG4;
		}
	}

	public void ClearCharNames()
	{
		arrNames = new string[4];
		arrDongNames = new string[4];
		arrLevels = new int[4];
		arrZoneNames = new string[4];
	}

	public void DoAvatarWindow(Rect rectPos)
	{
		GUI.BeginGroup(rectPos);
		Rect position = new Rect(0f, 0f, 550f, 583f);
		AvatarUtil.DrawCamera(position, cam);
		Rect position2 = new Rect(50f, 480f, 66f, 110f);
		if (GUI.RepeatButton(position2, "", "CharacterRotateLeft"))
		{
			charSelectionMode.RotateLeft();
		}
		Rect position3 = new Rect(440f, 480f, 66f, 110f);
		if (GUI.RepeatButton(position3, "", "CharacterRotateRight"))
		{
			charSelectionMode.RotateRight();
		}
		Rect position4 = new Rect(0f, 23f, rectPos.width - 50f, 15f);
		GUI.Label(position4, strCurName, "AvatarName");
		GUI.EndGroup();
	}

	private void OnGUIRotateBackground()
	{
		for (int i = 0; i < 10; i++)
		{
			if ((bool)texBGFirst[i])
			{
				GUI.DrawTexture(rectBGFirst[i], texBGFirst[i]);
			}
		}
	}

	private void UpdateRotateBackground()
	{
		if (rectBGFirst[9].x + 542f >= 0f && rectBGFirst[9].x + 542f <= (float)Screen.width)
		{
			rectBGFirst[0].x = rectBGFirst[9].x + 542f - Time.smoothDeltaTime * fSpeed;
			rectBGFirst[0].y = rectFullScreen.y + 418f;
			for (int i = 1; i < 10; i++)
			{
				rectBGFirst[i].y = rectFullScreen.y + 418f;
				if (rectBGFirst[i].x + 542f >= 0f && rectBGFirst[i].x + 542f < (float)Screen.width)
				{
					rectBGFirst[i].x -= Time.smoothDeltaTime * fSpeed;
				}
				else
				{
					rectBGFirst[i].x = rectBGFirst[0].x + (float)(542 * i);
				}
			}
		}
		else
		{
			rectBGFirst[0].x -= Time.smoothDeltaTime * fSpeed;
			rectBGFirst[0].y = rectFullScreen.y + 418f;
			for (int j = 0; j < 10; j++)
			{
				rectBGFirst[j].x = rectBGFirst[0].x + (float)(542 * j);
				rectBGFirst[j].y = rectFullScreen.y + 418f;
			}
		}
	}

	public void ResetMusicOff()
	{
		if (bMusic)
		{
			MusicController musicController = Object.FindObjectOfType(typeof(MusicController)) as MusicController;
			if ((bool)musicController)
			{
				musicController.SetMusicVolume(0.5f);
				musicController.SetAmbientVolume(0f);
			}
		}
		else
		{
			MusicController musicController2 = Object.FindObjectOfType(typeof(MusicController)) as MusicController;
			if ((bool)musicController2)
			{
				musicController2.SetMusicVolume(0f);
				musicController2.SetAmbientVolume(0f);
			}
		}
	}

	private void SubscriptionOK()
	{
		bGUIEnabled = true;
	}
}

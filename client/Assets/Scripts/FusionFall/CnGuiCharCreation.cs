using UnityEngine;

public class CnGuiCharCreation : MonoBehaviour
{
	public GUISkin skinCurSkin;

	private Rect rectFullWindow;

	public Rect rectBG;

	private Texture texBG;

	public Rect rectGenderWindow;

	public Rect rectButton1;

	public Rect rectButton2;

	public Rect rectButton3;

	public Rect rectButton4;

	public Rect rectButton5;

	public Rect rectButton6;

	public Rect rectButton7;

	public Rect rectLabel1;

	public Rect rectLabel2;

	public Rect rectLabel3;

	public string strName;

	public bool bGUIEnabled = true;

	public bool bBoy = true;

	public bool bGirl;

	public string[] strTest;

	public string[] strTest2;

	public int iSkinSelected;

	public int iHairColorSelected;

	public int iEyeColorSelected;

	public int iBuildSelected;

	public int iHeightSelected;

	public int iShirtSelected;

	public int iPantsSelected;

	public int iShoesSelected;

	public int iHairStyleSelected;

	public int iFaceStyleSelected;

	public GUIStyle style;

	private CnCharCreationMode creationMode;

	public int iGender = 1;

	public string strHeightText = "";

	public string strBuildText = "";

	public string strHairText = "";

	public string strFaceText = "";

	public bsddata bsd;

	public Texture[] arrIconTextureShirts = new Texture[5];

	public Texture[] arrIconTexturePants = new Texture[5];

	public Texture[] arrIconTextureShoes = new Texture[5];

	public int iShirtMMax;

	public int iShirtFMax;

	public int iPantsMMax;

	public int iPantsFMax;

	public int iShoesMMax;

	public int iShoesFMax;

	public int iHairMMax;

	public int iHairFMax;

	public int iFaceMMax;

	public int iFaceFMax;

	public Camera cam;

	public bool bClassSelection;

	public int iClassSelected;

	public string[] arrClassName = new string[3];

	public string[] arrClassDesc = new string[3];

	public GUIStyle classnameStyle;

	public GUIStyle classdescStyle;

	private void Awake()
	{
		ref Rect reference = ref rectFullWindow;
		reference = new Rect(0f, 0f, 1920f, 1440f);
		ref Rect reference2 = ref rectBG;
		reference2 = new Rect(0f, 0f, 1020f, 638f);
		ref Rect reference3 = ref rectButton1;
		reference3 = new Rect(10f, 387f, 60f, 100f);
		ref Rect reference4 = ref rectButton2;
		reference4 = new Rect(242f, 387f, 60f, 100f);
		ref Rect reference5 = ref rectButton3;
		reference5 = new Rect(118f, 454f, 38f, 38f);
		ref Rect reference6 = ref rectButton4;
		reference6 = new Rect(155f, 454f, 38f, 38f);
		ref Rect reference7 = ref rectButton5;
		reference7 = new Rect(50f, Screen.height - 60, 250f, 40f);
		ref Rect reference8 = ref rectButton6;
		reference8 = new Rect(84f, 550f, 295f, 40f);
		ref Rect reference9 = ref rectLabel1;
		reference9 = new Rect(0f, 540f, 300f, 20f);
		ref Rect reference10 = ref rectLabel3;
		reference10 = new Rect(15f, 10f, 150f, 30f);
		style = new GUIStyle(skinCurSkin.GetStyle("Box"));
		style.alignment = TextAnchor.MiddleCenter;
		strName = "Elena Lee";
		strTest = new string[20];
		for (int i = 0; i < strTest.Length; i++)
		{
			strTest[i] = i.ToString();
		}
		strTest2 = new string[5];
		for (int j = 0; j < strTest2.Length; j++)
		{
			strTest2[j] = j.ToString();
		}
		creationMode = GetComponent(typeof(CnCharCreationMode)) as CnCharCreationMode;
	}

	public void LoadAssets()
	{
		if (bsd == null)
		{
			bsd = (bsddata)AssetLoader.Load("male.bsd.asset", typeof(bsddata));
		}
		cnEvent cnEvent2 = new cnEvent(1, 1);
		cnEvent2[0] = 30;
		cnEvent2[1] = 0;
		cnEvent2[2] = 1;
		cnEvent.SendEvent(cnEvent2);
		CreationItemElement creationItemElement = (CreationItemElement)cnEvent2[0];
		iShirtMMax = creationItemElement.m_iShirtM;
		iShirtFMax = creationItemElement.m_iShirtF;
		iPantsMMax = creationItemElement.m_iPantsM;
		iPantsFMax = creationItemElement.m_iPantsF;
		iShoesMMax = creationItemElement.m_iShoesM;
		iShoesFMax = creationItemElement.m_iShoesF;
		iHairMMax = creationItemElement.m_iHairM;
		iHairFMax = creationItemElement.m_iHairF;
		iFaceMMax = creationItemElement.m_iFaceM;
		iFaceFMax = creationItemElement.m_iFaceF;
		if (texBG == null)
		{
			texBG = AssetLoader.Load("CharacterCreationAssets/charcreationBG.png", typeof(Texture)) as Texture;
		}
		cnEvent2 = new cnEvent(1, 0);
		cnEvent.SendEvent(cnEvent2, TableContainer.TableObject.ClassTable);
		ClassTableScript classTableScript = (ClassTableScript)cnEvent2[0];
		for (int i = 0; i < 3; i++)
		{
			ClassTypeElement classTypeElement = classTableScript.m_pClassTypeData[i + 2];
			if (classTypeElement != null)
			{
				StringTableElement stringTableElement = classTableScript.m_pClassString[classTypeElement.m_iClassName];
				arrClassName[i] = stringTableElement.m_strName;
				arrClassDesc[i] = stringTableElement.m_strComment;
			}
		}
		classnameStyle = new GUIStyle(skinCurSkin.GetStyle("Transparent"));
		classnameStyle.alignment = TextAnchor.MiddleLeft;
		classdescStyle = new GUIStyle(skinCurSkin.GetStyle("Transparent4"));
		classdescStyle.alignment = TextAnchor.MiddleLeft;
	}

	private void Update()
	{
	}

	private void OnGUI()
	{
		GUI.depth = 10;
		GUI.skin = skinCurSkin;
		rectFullWindow.x = (Screen.width - 1920) / 2;
		rectFullWindow.y = (Screen.height - 1440) / 2;
		GUI.DrawTexture(rectFullWindow, texBG);
		if (!bGUIEnabled || cnSystemMessageManager.IsSysPopUp())
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		rectBG.x = ((float)Screen.width - rectBG.width) / 2f;
		rectBG.y = ((float)Screen.height - rectBG.height) / 2f;
		GUI.BeginGroup(rectBG);
		Rect position = new Rect(0f, 0f, 1020f, 638f);
		GUI.Box(position, "", "CCBG");
		if (bClassSelection)
		{
			DoClassSelectionWindow();
		}
		else
		{
			Rect position2 = new Rect(10f, 10f, 240f, 20f);
			GUI.Label(position2, TextManager.GetStr("CHARACTER CREATION"), "Transparent");
			Rect rectPos = new Rect(77f, 44f, 307f, 498f);
			DoAvatarWindow(rectPos);
			Rect rectPos2 = new Rect(450f, 0f, 550f, 638f);
			DoCreationWindow(rectPos2);
			if (GUI.Button(rectButton6, TextManager.GetStr("CONTINUE")))
			{
				SoundUtil.Playsound("Continue_01");
				if (localized.weapon == eJobMatchedWeapon.eUseJob)
				{
					bClassSelection = true;
				}
				else
				{
					bGUIEnabled = false;
					creationMode.EnterGame();
				}
			}
		}
		Rect position3 = new Rect(22f, 600f, 68f, 28f);
		if (GUI.Button(position3, TextManager.GetStr("EXIT"), "ExitButton"))
		{
			SoundUtil.ButtonSound();
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 197, "ExitCharacterCreation", "", (string[])null);
		}
		GUI.EndGroup();
		if (cnOption.graphicOption.bWindow)
		{
			Rect position4 = new Rect(Screen.width - 45, Screen.height - 35, 35f, 31f);
			if (GUI.Button(position4, "", "FullscreenToggleF"))
			{
				goto IL_02d3;
			}
		}
		if (!cnOption.graphicOption.bWindow)
		{
			Rect position5 = new Rect(Screen.width - 45, Screen.height - 35, 35f, 31f);
			if (!GUI.Button(position5, "", "FullscreenToggleW"))
			{
				return;
			}
			goto IL_02d3;
		}
		return;
		IL_02d3:
		SoundUtil.ButtonSound();
		cnOption.ToggleScreen();
	}

	private void DoAvatarWindow(Rect rectPos)
	{
		GUI.BeginGroup(rectPos);
		Rect position = new Rect(0f, 0f, rectPos.width, rectPos.height);
		GUI.Box(position, "", "CharacterRT");
		Rect position2 = new Rect(0f, 0f, rectPos.width, rectPos.height);
		AvatarUtil.DrawCamera(position2, cam);
		if (GUI.RepeatButton(rectButton1, "", "CharacterRotateLeft"))
		{
			creationMode.RotateLeft();
		}
		if (GUI.RepeatButton(rectButton2, "", "CharacterRotateRight"))
		{
			creationMode.RotateRight();
		}
		if (GUI.RepeatButton(rectButton3, "", "ZoomIn"))
		{
			creationMode.ZoomIn();
		}
		if (GUI.RepeatButton(rectButton4, "", "ZoomOut"))
		{
			creationMode.ZoomOut();
		}
		GUIStyle gUIStyle = new GUIStyle("Button");
		gUIStyle.font = GUI.skin.GetStyle("TabButton").font;
		Rect position3 = new Rect(210f, 5f, 90f, 20f);
		if (GUI.Button(position3, TextManager.GetStr("RANDOM"), gUIStyle))
		{
			SoundUtil.Playsound("Randomize");
			creationMode.RandomCharacter();
		}
		GUI.EndGroup();
	}

	private void DoCreationWindow(Rect rectPos)
	{
		GUI.BeginGroup(rectPos);
		Rect position = new Rect(0f, 1f, rectPos.width, rectPos.height - 1f);
		GUI.Box(position, "", "CCRightBG");
		GUIStyle gUIStyle = new GUIStyle("Transparent");
		gUIStyle.font = GUI.skin.GetStyle("TabButton").font;
		GUIStyleState normal = gUIStyle.normal;
		Color textColor = new Color(0f, 255f, 255f);
		normal.textColor = textColor;
		Rect position2 = new Rect(53f, 15f, 140f, 15f);
		GUI.Label(position2, "1. " + TextManager.GetStr("CHOOSE BODY"), gUIStyle);
		Rect position3 = new Rect(45f, 33f, 466f, 113f);
		GUI.BeginGroup(position3, "", "CCRight12BG");
		Rect position4 = new Rect(25f, 11f, 72f, 22f);
		if (GUI.Toggle(position4, bBoy, TextManager.GetStr("BOY")))
		{
			bGirl = false;
			if (iGender == 2)
			{
				iGender = 1;
				SoundUtil.ButtonSound();
				creationMode.GenderSelected(iGender);
			}
		}
		else
		{
			bGirl = true;
		}
		Rect position5 = new Rect(108f, 11f, 72f, 22f);
		if (GUI.Toggle(position5, bGirl, TextManager.GetStr("GIRL")))
		{
			bBoy = false;
			if (iGender == 1)
			{
				iGender = 2;
				SoundUtil.ButtonSound();
				creationMode.GenderSelected(iGender);
			}
		}
		else
		{
			bBoy = true;
		}
		Rect position6 = new Rect(26f, 42f, 22f, 22f);
		if (GUI.Button(position6, "", "BodyRightButton"))
		{
			SoundUtil.Playsound("Height_Down");
			ChangeHeight(-1);
		}
		Rect position7 = new Rect(47f, 42f, 114f, 23f);
		GUI.Label(position7, strHeightText, "BodyText");
		Rect position8 = new Rect(160f, 42f, 22f, 22f);
		if (GUI.Button(position8, "", "BodyLeftButton"))
		{
			SoundUtil.Playsound("Height_Up");
			ChangeHeight(1);
		}
		Rect position9 = new Rect(26f, 71f, 22f, 22f);
		if (GUI.Button(position9, "", "BodyRightButton"))
		{
			ChangeBuild(-1);
			SoundUtil.Playsound("Girth_Narrow");
		}
		Rect position10 = new Rect(47f, 71f, 114f, 23f);
		GUI.Label(position10, strBuildText, "BodyText");
		Rect position11 = new Rect(160f, 71f, 22f, 22f);
		if (GUI.Button(position11, "", "BodyLeftButton"))
		{
			SoundUtil.Playsound("Girth_Wide");
			ChangeBuild(1);
		}
		Rect position12 = new Rect(318f, 11f, 41f, 12f);
		GUI.Label(position12, TextManager.GetStr("SKIN"), gUIStyle);
		Rect position13 = new Rect(250f, 27f, 177f, 65f);
		GUI.Box(position13, "", "NameDisplay");
		for (int i = 0; i < 6; i++)
		{
			if (creationMode.sStyle.iSkinColor - 1 == i)
			{
				Rect position14 = new Rect(260 + i * 27, 35f, 22f, 21f);
				GUI.Label(position14, "", "ColorOutline");
				Rect position15 = new Rect(260 + i * 27, 35f, 22f, 21f);
				GUI.Label(position15, "", "ColorSelected");
			}
			else
			{
				Rect position16 = new Rect(260 + i * 27, 35f, 22f, 21f);
				GUI.Label(position16, "", "ColorOutline");
			}
			GUI.color = bsd.cSkinColor.skinColor[i];
			Rect position17 = new Rect(260 + i * 27, 35f, 22f, 20f);
			if (GUI.Button(position17, "", "ColorInside"))
			{
				SoundUtil.Playsound("Select_Color");
				creationMode.SkinColorSelected(i);
			}
			Color color = new Color(1f, 1f, 1f);
			GUI.color = color;
			if (creationMode.sStyle.iSkinColor - 1 == i + 6)
			{
				Rect position18 = new Rect(260 + i * 27, 63f, 22f, 21f);
				GUI.Label(position18, "", "ColorOutline");
				Rect position19 = new Rect(260 + i * 27, 63f, 22f, 21f);
				GUI.Label(position19, "", "ColorSelected");
			}
			else
			{
				Rect position20 = new Rect(260 + i * 27, 63f, 22f, 21f);
				GUI.Label(position20, "", "ColorOutline");
			}
			GUI.color = bsd.cSkinColor.skinColor[i + 6];
			Rect position21 = new Rect(260 + i * 27, 63f, 22f, 20f);
			if (GUI.Button(position21, "", "ColorInside"))
			{
				SoundUtil.Playsound("Select_Color");
				creationMode.SkinColorSelected(i + 6);
			}
			Color color2 = new Color(1f, 1f, 1f);
			GUI.color = color2;
		}
		GUI.EndGroup();
		Rect position22 = new Rect(53f, 159f, 180f, 15f);
		GUI.Label(position22, "2. " + TextManager.GetStr("CHOOSE FEATURES"), gUIStyle);
		Rect position23 = new Rect(45f, 180f, 466f, 148f);
		GUI.BeginGroup(position23, "", "CCRight12BG");
		Rect position24 = new Rect(40f, 14f, 22f, 22f);
		if (GUI.Button(position24, "", "BodyRightButton"))
		{
			SoundUtil.ButtonSound();
			ChangeHair(-1);
		}
		Rect position25 = new Rect(61f, 14f, 125f, 23f);
		GUI.Label(position25, strHairText, "BodyText");
		Rect position26 = new Rect(185f, 14f, 22f, 22f);
		if (GUI.Button(position26, "", "BodyLeftButton"))
		{
			SoundUtil.ButtonSound();
			ChangeHair(1);
		}
		Rect position27 = new Rect(315f, 17f, 48f, 17f);
		GUI.Label(position27, TextManager.GetStr("FACE"), gUIStyle);
		Rect position28 = new Rect(256f, 40f, 22f, 22f);
		if (GUI.Button(position28, "", "BodyRightButton"))
		{
			SoundUtil.ButtonSound();
			ChangeFace(-1);
		}
		Rect position29 = new Rect(277f, 40f, 130f, 23f);
		GUI.Label(position29, strFaceText, "BodyText");
		Rect position30 = new Rect(405f, 40f, 22f, 22f);
		if (GUI.Button(position30, "", "BodyLeftButton"))
		{
			SoundUtil.ButtonSound();
			ChangeFace(1);
		}
		Rect position31 = new Rect(36f, 46f, 177f, 89f);
		GUI.Box(position31, "", "NameDisplay");
		for (int j = 0; j < 6; j++)
		{
			if (creationMode.sStyle.iHairColor - 1 == j)
			{
				Rect position32 = new Rect(45 + j * 27, 52f, 22f, 21f);
				GUI.Label(position32, "", "ColorOutline");
				Rect position33 = new Rect(45 + j * 27, 52f, 22f, 21f);
				GUI.Label(position33, "", "ColorSelected");
			}
			else
			{
				Rect position34 = new Rect(45 + j * 27, 52f, 22f, 21f);
				GUI.Label(position34, "", "ColorOutline");
			}
			GUI.color = bsd.cHairColor.hairColor[j];
			Rect position35 = new Rect(45 + j * 27, 52f, 22f, 20f);
			if (GUI.Button(position35, "", "ColorInside"))
			{
				SoundUtil.Playsound("Select_Color");
				creationMode.HairColorSelected(j);
			}
			Color color3 = new Color(1f, 1f, 1f);
			GUI.color = color3;
			if (creationMode.sStyle.iHairColor - 1 == j + 6)
			{
				Rect position36 = new Rect(45 + j * 27, 79f, 22f, 21f);
				GUI.Label(position36, "", "ColorOutline");
				Rect position37 = new Rect(45 + j * 27, 79f, 22f, 21f);
				GUI.Label(position37, "", "ColorSelected");
			}
			else
			{
				Rect position38 = new Rect(45 + j * 27, 79f, 22f, 21f);
				GUI.Label(position38, "", "ColorOutline");
			}
			GUI.color = bsd.cHairColor.hairColor[j + 6];
			Rect position39 = new Rect(45 + j * 27, 79f, 22f, 20f);
			if (GUI.Button(position39, "", "ColorInside"))
			{
				SoundUtil.Playsound("Select_Color");
				creationMode.HairColorSelected(j + 6);
			}
			Color color4 = new Color(1f, 1f, 1f);
			GUI.color = color4;
			if (creationMode.sStyle.iHairColor - 1 == j + 12)
			{
				Rect position40 = new Rect(45 + j * 27, 106f, 22f, 21f);
				GUI.Label(position40, "", "ColorOutline");
				Rect position41 = new Rect(45 + j * 27, 106f, 22f, 21f);
				GUI.Label(position41, "", "ColorSelected");
			}
			else
			{
				Rect position42 = new Rect(45 + j * 27, 106f, 22f, 21f);
				GUI.Label(position42, "", "ColorOutline");
			}
			GUI.color = bsd.cHairColor.hairColor[j + 12];
			Rect position43 = new Rect(45 + j * 27, 106f, 22f, 20f);
			if (GUI.Button(position43, "", "ColorInside"))
			{
				SoundUtil.Playsound("Select_Color");
				creationMode.HairColorSelected(j + 12);
			}
			Color color5 = new Color(1f, 1f, 1f);
			GUI.color = color5;
		}
		Rect position44 = new Rect(290f, 79f, 98f, 18f);
		GUI.Label(position44, TextManager.GetStr("EYE COLOR"), gUIStyle);
		Rect position45 = new Rect(261f, 99f, 164f, 31f);
		GUI.Box(position45, "", "NameDisplay");
		if (creationMode.sStyle.iEyeColor - 1 == 0)
		{
			Rect position46 = new Rect(271f, 105f, 22f, 21f);
			GUI.Label(position46, "", "ColorOutline");
			Rect position47 = new Rect(271f, 105f, 22f, 21f);
			GUI.Label(position47, "", "ColorSelected");
		}
		else
		{
			Rect position48 = new Rect(271f, 105f, 22f, 21f);
			GUI.Label(position48, "", "ColorOutline");
		}
		Color color6 = new Color(201f / 256f, 221f / 256f, 35f / 128f);
		GUI.color = color6;
		Rect position49 = new Rect(271f, 105f, 22f, 21f);
		if (GUI.Button(position49, "", "ColorInside"))
		{
			SoundUtil.Playsound("Select_Color");
			creationMode.EyeColorSelected(0);
		}
		Color color7 = new Color(1f, 1f, 1f);
		GUI.color = color7;
		if (creationMode.sStyle.iEyeColor - 1 == 1)
		{
			Rect position50 = new Rect(302f, 105f, 22f, 21f);
			GUI.Label(position50, "", "ColorOutline");
			Rect position51 = new Rect(302f, 105f, 22f, 21f);
			GUI.Label(position51, "", "ColorSelected");
		}
		else
		{
			Rect position52 = new Rect(302f, 105f, 22f, 21f);
			GUI.Label(position52, "", "ColorOutline");
		}
		Color color8 = new Color(1f / 32f, 41f / 128f, 203f / 256f);
		GUI.color = color8;
		Rect position53 = new Rect(302f, 105f, 22f, 20f);
		if (GUI.Button(position53, "", "ColorInside"))
		{
			SoundUtil.Playsound("Select_Color");
			creationMode.EyeColorSelected(1);
		}
		Color color9 = new Color(1f, 1f, 1f);
		GUI.color = color9;
		if (creationMode.sStyle.iEyeColor - 1 == 2)
		{
			Rect position54 = new Rect(333f, 105f, 22f, 21f);
			GUI.Label(position54, "", "ColorOutline");
			Rect position55 = new Rect(333f, 105f, 22f, 21f);
			GUI.Label(position55, "", "ColorSelected");
		}
		else
		{
			Rect position56 = new Rect(333f, 105f, 22f, 21f);
			GUI.Label(position56, "", "ColorOutline");
		}
		Color color10 = new Color(13f / 256f, 71f / 128f, 39f / 256f);
		GUI.color = color10;
		Rect position57 = new Rect(333f, 105f, 22f, 20f);
		if (GUI.Button(position57, "", "ColorInside"))
		{
			SoundUtil.Playsound("Select_Color");
			creationMode.EyeColorSelected(2);
		}
		Color color11 = new Color(1f, 1f, 1f);
		GUI.color = color11;
		if (creationMode.sStyle.iEyeColor - 1 == 3)
		{
			Rect position58 = new Rect(364f, 105f, 22f, 21f);
			GUI.Label(position58, "", "ColorOutline");
			Rect position59 = new Rect(364f, 105f, 22f, 21f);
			GUI.Label(position59, "", "ColorSelected");
		}
		else
		{
			Rect position60 = new Rect(364f, 105f, 22f, 21f);
			GUI.Label(position60, "", "ColorOutline");
		}
		Color color12 = new Color(127f / 256f, 9f / 32f, 33f / 256f);
		GUI.color = color12;
		Rect position61 = new Rect(364f, 105f, 22f, 20f);
		if (GUI.Button(position61, "", "ColorInside"))
		{
			SoundUtil.Playsound("Select_Color");
			creationMode.EyeColorSelected(3);
		}
		Color color13 = new Color(1f, 1f, 1f);
		GUI.color = color13;
		if (creationMode.sStyle.iEyeColor - 1 == 4)
		{
			Rect position62 = new Rect(395f, 105f, 22f, 21f);
			GUI.Label(position62, "", "ColorOutline");
			Rect position63 = new Rect(395f, 105f, 22f, 21f);
			GUI.Label(position63, "", "ColorSelected");
		}
		else
		{
			Rect position64 = new Rect(395f, 105f, 22f, 21f);
			GUI.Label(position64, "", "ColorOutline");
		}
		Color color14 = new Color(0f, 0f, 0f);
		GUI.color = color14;
		Rect position65 = new Rect(395f, 105f, 22f, 20f);
		if (GUI.Button(position65, "", "ColorInside"))
		{
			SoundUtil.Playsound("Select_Color");
			creationMode.EyeColorSelected(4);
		}
		Color color15 = new Color(1f, 1f, 1f);
		GUI.color = color15;
		GUI.EndGroup();
		Rect position66 = new Rect(53f, 342f, 170f, 15f);
		GUI.Label(position66, "3. " + TextManager.GetStr("CHOOSE CLOTHES"), gUIStyle);
		Rect position67 = new Rect(45f, 362f, 466f, 267f);
		GUI.BeginGroup(position67, "", "CCRight3BG");
		Rect position68 = new Rect(40f, 15f, 387f, 239f);
		GUI.Box(position68, "", "ClothesBG");
		Rect position69 = new Rect(18f, 16f, 23f, 79f);
		if (GUI.Button(position69, "", "ClothesLeftTopButton"))
		{
			SoundUtil.ButtonSound();
			ChangeShirt(-1);
		}
		Rect position70 = new Rect(425f, 16f, 23f, 79f);
		if (GUI.Button(position70, "", "ClothesRightTopButton"))
		{
			SoundUtil.ButtonSound();
			ChangeShirt(1);
		}
		Rect position71 = new Rect(18f, 95f, 23f, 79f);
		if (GUI.Button(position71, "", "ClothesLeftButton"))
		{
			SoundUtil.ButtonSound();
			ChangePants(-1);
		}
		Rect position72 = new Rect(425f, 95f, 23f, 79f);
		if (GUI.Button(position72, "", "ClothesRightButton"))
		{
			SoundUtil.ButtonSound();
			ChangePants(1);
		}
		Rect position73 = new Rect(18f, 174f, 23f, 79f);
		if (GUI.Button(position73, "", "ClothesLeftBottomButton"))
		{
			SoundUtil.ButtonSound();
			ChangeShoes(-1);
		}
		Rect position74 = new Rect(425f, 174f, 23f, 79f);
		if (GUI.Button(position74, "", "ClothesRightBottomButton"))
		{
			SoundUtil.ButtonSound();
			ChangeShoes(1);
		}
		Color color16 = new Color(1f, 1f, 1f, 0.5f);
		GUI.color = color16;
		if (arrIconTextureShirts[0] != null)
		{
			Rect position75 = new Rect(51f, 25f, 62f, 62f);
			if (GUI.Button(position75, arrIconTextureShirts[0], "ClothesButton"))
			{
				SoundUtil.ButtonSound();
				ChangeShirt(-1);
				ChangeShirt(-1);
			}
		}
		Color color17 = new Color(1f, 1f, 1f, 0.75f);
		GUI.color = color17;
		if (arrIconTextureShirts[1] != null)
		{
			Rect position76 = new Rect(126f, 25f, 62f, 62f);
			if (GUI.Button(position76, arrIconTextureShirts[1], "ClothesButton"))
			{
				SoundUtil.ButtonSound();
				ChangeShirt(-1);
			}
		}
		Color color18 = new Color(1f, 1f, 1f, 1f);
		GUI.color = color18;
		if (arrIconTextureShirts[2] != null)
		{
			Rect position77 = new Rect(202f, 25f, 62f, 62f);
			GUI.Label(position77, arrIconTextureShirts[2]);
		}
		Color color19 = new Color(1f, 1f, 1f, 0.75f);
		GUI.color = color19;
		if (arrIconTextureShirts[3] != null)
		{
			Rect position78 = new Rect(277f, 25f, 62f, 62f);
			if (GUI.Button(position78, arrIconTextureShirts[3], "ClothesButton"))
			{
				SoundUtil.ButtonSound();
				ChangeShirt(1);
			}
		}
		Color color20 = new Color(1f, 1f, 1f, 0.5f);
		GUI.color = color20;
		if (arrIconTextureShirts[4] != null)
		{
			Rect position79 = new Rect(353f, 25f, 62f, 62f);
			if (GUI.Button(position79, arrIconTextureShirts[4], "ClothesButton"))
			{
				SoundUtil.ButtonSound();
				ChangeShirt(1);
				ChangeShirt(1);
			}
		}
		Color color21 = new Color(1f, 1f, 1f, 0.5f);
		GUI.color = color21;
		if (arrIconTexturePants[0] != null)
		{
			Rect position80 = new Rect(51f, 105f, 62f, 62f);
			if (GUI.Button(position80, arrIconTexturePants[0], "ClothesButton"))
			{
				SoundUtil.ButtonSound();
				ChangePants(-1);
				ChangePants(-1);
			}
		}
		Color color22 = new Color(1f, 1f, 1f, 0.75f);
		GUI.color = color22;
		if (arrIconTexturePants[1] != null)
		{
			Rect position81 = new Rect(126f, 105f, 62f, 62f);
			if (GUI.Button(position81, arrIconTexturePants[1], "ClothesButton"))
			{
				SoundUtil.ButtonSound();
				ChangePants(-1);
			}
		}
		Color color23 = new Color(1f, 1f, 1f, 1f);
		GUI.color = color23;
		if (arrIconTexturePants[2] != null)
		{
			Rect position82 = new Rect(202f, 105f, 62f, 62f);
			GUI.Label(position82, arrIconTexturePants[2], "ClothesButton");
		}
		Color color24 = new Color(1f, 1f, 1f, 0.75f);
		GUI.color = color24;
		if (arrIconTexturePants[3] != null)
		{
			Rect position83 = new Rect(277f, 105f, 62f, 62f);
			if (GUI.Button(position83, arrIconTexturePants[3], "ClothesButton"))
			{
				SoundUtil.ButtonSound();
				ChangePants(1);
			}
		}
		Color color25 = new Color(1f, 1f, 1f, 0.5f);
		GUI.color = color25;
		if (arrIconTexturePants[4] != null)
		{
			Rect position84 = new Rect(353f, 105f, 62f, 62f);
			if (GUI.Button(position84, arrIconTexturePants[4], "ClothesButton"))
			{
				SoundUtil.ButtonSound();
				ChangePants(1);
				ChangePants(1);
			}
		}
		Color color26 = new Color(1f, 1f, 1f, 0.5f);
		GUI.color = color26;
		if (arrIconTextureShoes[0] != null)
		{
			Rect position85 = new Rect(51f, 183f, 62f, 62f);
			if (GUI.Button(position85, arrIconTextureShoes[0], "ClothesButton"))
			{
				SoundUtil.ButtonSound();
				ChangeShoes(-1);
				ChangeShoes(-1);
			}
		}
		Color color27 = new Color(1f, 1f, 1f, 0.75f);
		GUI.color = color27;
		if (arrIconTextureShoes[1] != null)
		{
			Rect position86 = new Rect(126f, 183f, 62f, 62f);
			if (GUI.Button(position86, arrIconTextureShoes[1], "ClothesButton"))
			{
				SoundUtil.ButtonSound();
				ChangeShoes(-1);
			}
		}
		Color color28 = new Color(1f, 1f, 1f, 1f);
		GUI.color = color28;
		if (arrIconTextureShoes[2] != null)
		{
			Rect position87 = new Rect(202f, 183f, 62f, 62f);
			GUI.Label(position87, arrIconTextureShoes[2]);
		}
		Color color29 = new Color(1f, 1f, 1f, 0.75f);
		GUI.color = color29;
		if (arrIconTextureShoes[3] != null)
		{
			Rect position88 = new Rect(277f, 183f, 62f, 62f);
			if (GUI.Button(position88, arrIconTextureShoes[3], "ClothesButton"))
			{
				SoundUtil.ButtonSound();
				ChangeShoes(1);
			}
		}
		Color color30 = new Color(1f, 1f, 1f, 0.5f);
		GUI.color = color30;
		if (arrIconTextureShoes[4] != null)
		{
			Rect position89 = new Rect(353f, 183f, 62f, 62f);
			if (GUI.Button(position89, arrIconTextureShoes[4], "ClothesButton"))
			{
				SoundUtil.ButtonSound();
				ChangeShoes(1);
				ChangeShoes(1);
			}
		}
		Color color31 = new Color(1f, 1f, 1f, 1f);
		GUI.color = color31;
		GUI.EndGroup();
		GUI.EndGroup();
	}

	public void SetGender(int iG)
	{
		iGender = iG;
		if (iGender == 1)
		{
			bBoy = true;
		}
		else if (iGender == 2)
		{
			bBoy = false;
		}
	}

	public void SetSkinColor(int iColor)
	{
		iSkinSelected = iColor - 1;
	}

	public void SetHairColor(int iColor)
	{
		iHairColorSelected = iColor - 1;
	}

	public void SetEyeColor(int iColor)
	{
		iEyeColorSelected = iColor - 1;
	}

	public void SetBuild(int iSelected)
	{
		iBuildSelected = iSelected;
		if (iBuildSelected == 0)
		{
			strBuildText = TextManager.GetStr("HEAVY");
		}
		else if (iBuildSelected == 1)
		{
			strBuildText = TextManager.GetStr("MEDIUM");
		}
		else
		{
			strBuildText = TextManager.GetStr("LIGHT");
		}
	}

	public void SetHeight(int iSelected)
	{
		iHeightSelected = iSelected;
		if (iHeightSelected == 0)
		{
			strHeightText = TextManager.GetStr("SHORTEST");
		}
		else if (iHeightSelected == 1)
		{
			strHeightText = TextManager.GetStr("SHORT");
		}
		else if (iHeightSelected == 2)
		{
			strHeightText = TextManager.GetStr("MEDIUM");
		}
		else if (iHeightSelected == 3)
		{
			strHeightText = TextManager.GetStr("TALL");
		}
		else if (iHeightSelected == 4)
		{
			strHeightText = TextManager.GetStr("TALLEST");
		}
	}

	public void SetHairStyle(int iSelected)
	{
		iHairStyleSelected = iSelected;
	}

	public void SetFaceStyle(int iSelected)
	{
		iFaceStyleSelected = iSelected;
	}

	public void SetShirt(int iSelected)
	{
		iShirtSelected = iSelected;
		UpdateIcons(1);
	}

	public void SetPants(int iSelected)
	{
		iPantsSelected = iSelected;
		UpdateIcons(2);
	}

	public void SetShoes(int iSelected)
	{
		iShoesSelected = iSelected;
		UpdateIcons(3);
	}

	public void ChangeBuild(int iChange)
	{
		if (iChange > 0)
		{
			iBuildSelected++;
			if (iBuildSelected >= 3)
			{
				iBuildSelected = 0;
			}
		}
		else if (iChange < 0)
		{
			iBuildSelected--;
			if (iBuildSelected < 0)
			{
				iBuildSelected = 2;
			}
		}
		if (iBuildSelected == 0)
		{
			strBuildText = TextManager.GetStr("HEAVY");
		}
		else if (iBuildSelected == 1)
		{
			strBuildText = TextManager.GetStr("MEDIUM");
		}
		else
		{
			strBuildText = TextManager.GetStr("LIGHT");
		}
		creationMode.BuildSelected(iBuildSelected);
	}

	public void ChangeHeight(int iChange)
	{
		if (iChange > 0)
		{
			iHeightSelected++;
			if (iHeightSelected >= 5)
			{
				iHeightSelected = 0;
			}
		}
		else if (iChange < 0)
		{
			iHeightSelected--;
			if (iHeightSelected < 0)
			{
				iHeightSelected = 4;
			}
		}
		if (iHeightSelected == 0)
		{
			strHeightText = TextManager.GetStr("SHORTEST");
		}
		else if (iHeightSelected == 1)
		{
			strHeightText = TextManager.GetStr("SHORT");
		}
		else if (iHeightSelected == 2)
		{
			strHeightText = TextManager.GetStr("MEDIUM");
		}
		else if (iHeightSelected == 3)
		{
			strHeightText = TextManager.GetStr("TALL");
		}
		else if (iHeightSelected == 4)
		{
			strHeightText = TextManager.GetStr("TALLEST");
		}
		creationMode.HeightSelected(iHeightSelected);
	}

	public void ChangeHair(int iChange)
	{
		if (iChange > 0)
		{
			iHairStyleSelected++;
			if ((iGender == 1 && iHairStyleSelected > iHairMMax + 1) || (iGender == 2 && iHairStyleSelected > iHairFMax + 1))
			{
				iHairStyleSelected = 2;
			}
		}
		else if (iChange < 0)
		{
			iHairStyleSelected--;
			if (iHairStyleSelected <= 1)
			{
				if (iGender == 1)
				{
					iHairStyleSelected = iHairMMax + 1;
				}
				else if (iGender == 2)
				{
					iHairStyleSelected = iHairFMax + 1;
				}
			}
		}
		creationMode.HairStyleSelected(iHairStyleSelected);
	}

	public void ChangeFace(int iChange)
	{
		if (iChange > 0)
		{
			iFaceStyleSelected++;
			if ((iGender == 1 && iFaceStyleSelected > iFaceMMax + 1) || (iGender == 2 && iFaceStyleSelected > iFaceFMax + 1))
			{
				iFaceStyleSelected = 2;
			}
		}
		else if (iChange < 0)
		{
			iFaceStyleSelected--;
			if (iFaceStyleSelected <= 1)
			{
				if (iGender == 1)
				{
					iFaceStyleSelected = iFaceMMax + 1;
				}
				else if (iGender == 2)
				{
					iFaceStyleSelected = iFaceFMax + 1;
				}
			}
		}
		creationMode.FaceStyleSelected(iFaceStyleSelected);
	}

	public void ChangeShirt(int iChange)
	{
		if (iChange > 0)
		{
			iShirtSelected++;
			if ((iGender == 1 && iShirtSelected > iShirtMMax + 1) || (iGender == 2 && iShirtSelected > iShirtFMax + 1))
			{
				iShirtSelected = 2;
			}
		}
		else if (iChange < 0)
		{
			iShirtSelected--;
			if (iShirtSelected <= 1)
			{
				if (iGender == 1)
				{
					iShirtSelected = iShirtMMax + 1;
				}
				else if (iGender == 2)
				{
					iShirtSelected = iShirtFMax + 1;
				}
			}
		}
		creationMode.ShirtSelected(iShirtSelected);
		UpdateIcons(1);
	}

	public void ChangePants(int iChange)
	{
		if (iChange > 0)
		{
			iPantsSelected++;
			if ((iGender == 1 && iPantsSelected > iPantsMMax + 1) || (iGender == 2 && iPantsSelected > iPantsFMax + 1))
			{
				iPantsSelected = 2;
			}
		}
		else if (iChange < 0)
		{
			iPantsSelected--;
			if (iPantsSelected <= 1)
			{
				if (iGender == 1)
				{
					iPantsSelected = iPantsMMax + 1;
				}
				else if (iGender == 2)
				{
					iPantsSelected = iPantsFMax + 1;
				}
			}
		}
		creationMode.PantsSelected(iPantsSelected);
		UpdateIcons(2);
	}

	public void ChangeShoes(int iChange)
	{
		int num = iShoesSelected;
		if (iChange > 0)
		{
			iShoesSelected++;
			if ((iGender == 1 && iShoesSelected > iShoesMMax + 1) || (iGender == 2 && iShoesSelected > iShoesFMax + 1))
			{
				iShoesSelected = 2;
			}
		}
		else if (iChange < 0)
		{
			iShoesSelected--;
			if (iShoesSelected <= 1)
			{
				if (iGender == 1)
				{
					iShoesSelected = iShoesMMax + 1;
				}
				else if (iGender == 2)
				{
					iShoesSelected = iShoesFMax + 1;
				}
			}
		}
		creationMode.ShoesSelected(iShoesSelected);
		UpdateIcons(3);
	}

	private void UpdateIcons(int iType)
	{
		int num = 0;
		cnEvent cnEvent2 = new cnEvent(1, 1);
		switch (iType)
		{
		case 1:
		{
			num = ((iGender != 1) ? iShirtFMax : iShirtMMax);
			if (iShirtSelected == 3)
			{
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num + 1;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement6 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement6.m_iShirtM;
				}
				else
				{
					cnEvent2[2] = creationItemElement6.m_iShirtF;
				}
				cnEvent.SendEvent(cnEvent2);
				ItemElement itemElement6 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement6.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				IconElement pIconTable6 = (IconElement)cnEvent2[0];
				Texture iconTexture6 = AvatarUtil.GetIconTexture(pIconTable6);
				if (iconTexture6 != null)
				{
					arrIconTextureShirts[0] = iconTexture6;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 2;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement6 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement6.m_iShirtM;
				}
				else
				{
					cnEvent2[2] = creationItemElement6.m_iShirtF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement6 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement6.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable6 = (IconElement)cnEvent2[0];
				iconTexture6 = AvatarUtil.GetIconTexture(pIconTable6);
				if (iconTexture6 != null)
				{
					arrIconTextureShirts[1] = iconTexture6;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 3;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement6 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement6.m_iShirtM;
				}
				else
				{
					cnEvent2[2] = creationItemElement6.m_iShirtF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement6 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement6.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable6 = (IconElement)cnEvent2[0];
				iconTexture6 = AvatarUtil.GetIconTexture(pIconTable6);
				if (iconTexture6 != null)
				{
					arrIconTextureShirts[2] = iconTexture6;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 4;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement6 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement6.m_iShirtM;
				}
				else
				{
					cnEvent2[2] = creationItemElement6.m_iShirtF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement6 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement6.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable6 = (IconElement)cnEvent2[0];
				iconTexture6 = AvatarUtil.GetIconTexture(pIconTable6);
				if (iconTexture6 != null)
				{
					arrIconTextureShirts[3] = iconTexture6;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 5;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement6 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement6.m_iShirtM;
				}
				else
				{
					cnEvent2[2] = creationItemElement6.m_iShirtF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement6 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement6.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable6 = (IconElement)cnEvent2[0];
				iconTexture6 = AvatarUtil.GetIconTexture(pIconTable6);
				if (iconTexture6 != null)
				{
					arrIconTextureShirts[4] = iconTexture6;
				}
				break;
			}
			if (iShirtSelected == 2)
			{
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement7 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement7.m_iShirtM;
				}
				else
				{
					cnEvent2[2] = creationItemElement7.m_iShirtF;
				}
				cnEvent.SendEvent(cnEvent2);
				ItemElement itemElement7 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement7.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				IconElement pIconTable7 = (IconElement)cnEvent2[0];
				Texture iconTexture7 = AvatarUtil.GetIconTexture(pIconTable7);
				if (iconTexture7 != null)
				{
					arrIconTextureShirts[0] = iconTexture7;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num + 1;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement7 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement7.m_iShirtM;
				}
				else
				{
					cnEvent2[2] = creationItemElement7.m_iShirtF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement7 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement7.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable7 = (IconElement)cnEvent2[0];
				iconTexture7 = AvatarUtil.GetIconTexture(pIconTable7);
				if (iconTexture7 != null)
				{
					arrIconTextureShirts[1] = iconTexture7;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 2;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement7 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement7.m_iShirtM;
				}
				else
				{
					cnEvent2[2] = creationItemElement7.m_iShirtF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement7 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement7.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable7 = (IconElement)cnEvent2[0];
				iconTexture7 = AvatarUtil.GetIconTexture(pIconTable7);
				if (iconTexture7 != null)
				{
					arrIconTextureShirts[2] = iconTexture7;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 3;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement7 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement7.m_iShirtM;
				}
				else
				{
					cnEvent2[2] = creationItemElement7.m_iShirtF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement7 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement7.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable7 = (IconElement)cnEvent2[0];
				iconTexture7 = AvatarUtil.GetIconTexture(pIconTable7);
				if (iconTexture7 != null)
				{
					arrIconTextureShirts[3] = iconTexture7;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 4;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement7 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement7.m_iShirtM;
				}
				else
				{
					cnEvent2[2] = creationItemElement7.m_iShirtF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement7 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement7.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable7 = (IconElement)cnEvent2[0];
				iconTexture7 = AvatarUtil.GetIconTexture(pIconTable7);
				if (iconTexture7 != null)
				{
					arrIconTextureShirts[4] = iconTexture7;
				}
				break;
			}
			if (iShirtSelected == num + 1)
			{
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num - 1;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement8 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement8.m_iShirtM;
				}
				else
				{
					cnEvent2[2] = creationItemElement8.m_iShirtF;
				}
				cnEvent.SendEvent(cnEvent2);
				ItemElement itemElement8 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement8.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				IconElement pIconTable8 = (IconElement)cnEvent2[0];
				Texture iconTexture8 = AvatarUtil.GetIconTexture(pIconTable8);
				if (iconTexture8 != null)
				{
					arrIconTextureShirts[0] = iconTexture8;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement8 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement8.m_iShirtM;
				}
				else
				{
					cnEvent2[2] = creationItemElement8.m_iShirtF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement8 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement8.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable8 = (IconElement)cnEvent2[0];
				iconTexture8 = AvatarUtil.GetIconTexture(pIconTable8);
				if (iconTexture8 != null)
				{
					arrIconTextureShirts[1] = iconTexture8;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num + 1;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement8 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement8.m_iShirtM;
				}
				else
				{
					cnEvent2[2] = creationItemElement8.m_iShirtF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement8 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement8.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable8 = (IconElement)cnEvent2[0];
				iconTexture8 = AvatarUtil.GetIconTexture(pIconTable8);
				if (iconTexture8 != null)
				{
					arrIconTextureShirts[2] = iconTexture8;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 2;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement8 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement8.m_iShirtM;
				}
				else
				{
					cnEvent2[2] = creationItemElement8.m_iShirtF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement8 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement8.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable8 = (IconElement)cnEvent2[0];
				iconTexture8 = AvatarUtil.GetIconTexture(pIconTable8);
				if (iconTexture8 != null)
				{
					arrIconTextureShirts[3] = iconTexture8;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 3;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement8 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement8.m_iShirtM;
				}
				else
				{
					cnEvent2[2] = creationItemElement8.m_iShirtF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement8 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement8.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable8 = (IconElement)cnEvent2[0];
				iconTexture8 = AvatarUtil.GetIconTexture(pIconTable8);
				if (iconTexture8 != null)
				{
					arrIconTextureShirts[4] = iconTexture8;
				}
				break;
			}
			if (iShirtSelected == num)
			{
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num - 2;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement9 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement9.m_iShirtM;
				}
				else
				{
					cnEvent2[2] = creationItemElement9.m_iShirtF;
				}
				cnEvent.SendEvent(cnEvent2);
				ItemElement itemElement9 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement9.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				IconElement pIconTable9 = (IconElement)cnEvent2[0];
				Texture iconTexture9 = AvatarUtil.GetIconTexture(pIconTable9);
				if (iconTexture9 != null)
				{
					arrIconTextureShirts[0] = iconTexture9;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num - 1;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement9 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement9.m_iShirtM;
				}
				else
				{
					cnEvent2[2] = creationItemElement9.m_iShirtF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement9 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement9.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable9 = (IconElement)cnEvent2[0];
				iconTexture9 = AvatarUtil.GetIconTexture(pIconTable9);
				if (iconTexture9 != null)
				{
					arrIconTextureShirts[1] = iconTexture9;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement9 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement9.m_iShirtM;
				}
				else
				{
					cnEvent2[2] = creationItemElement9.m_iShirtF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement9 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement9.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable9 = (IconElement)cnEvent2[0];
				iconTexture9 = AvatarUtil.GetIconTexture(pIconTable9);
				if (iconTexture9 != null)
				{
					arrIconTextureShirts[2] = iconTexture9;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num + 1;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement9 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement9.m_iShirtM;
				}
				else
				{
					cnEvent2[2] = creationItemElement9.m_iShirtF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement9 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement9.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable9 = (IconElement)cnEvent2[0];
				iconTexture9 = AvatarUtil.GetIconTexture(pIconTable9);
				if (iconTexture9 != null)
				{
					arrIconTextureShirts[3] = iconTexture9;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 2;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement9 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement9.m_iShirtM;
				}
				else
				{
					cnEvent2[2] = creationItemElement9.m_iShirtF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement9 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement9.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable9 = (IconElement)cnEvent2[0];
				iconTexture9 = AvatarUtil.GetIconTexture(pIconTable9);
				if (iconTexture9 != null)
				{
					arrIconTextureShirts[4] = iconTexture9;
				}
				break;
			}
			for (int j = 0; j < 5; j++)
			{
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = iShirtSelected - 2 + j;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement10 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement10.m_iShirtM;
				}
				else
				{
					cnEvent2[2] = creationItemElement10.m_iShirtF;
				}
				cnEvent.SendEvent(cnEvent2);
				ItemElement itemElement10 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 23;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement10.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				IconElement pIconTable10 = (IconElement)cnEvent2[0];
				Texture iconTexture10 = AvatarUtil.GetIconTexture(pIconTable10);
				if (iconTexture10 != null)
				{
					arrIconTextureShirts[j] = iconTexture10;
				}
			}
			break;
		}
		case 2:
		{
			num = ((iGender != 1) ? iPantsFMax : iPantsMMax);
			if (iPantsSelected == 3)
			{
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num + 1;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement11 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement11.m_iPantsM;
				}
				else
				{
					cnEvent2[2] = creationItemElement11.m_iPantsF;
				}
				cnEvent.SendEvent(cnEvent2);
				ItemElement itemElement11 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement11.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				IconElement pIconTable11 = (IconElement)cnEvent2[0];
				Texture iconTexture11 = AvatarUtil.GetIconTexture(pIconTable11);
				if (iconTexture11 != null)
				{
					arrIconTexturePants[0] = iconTexture11;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 2;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement11 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement11.m_iPantsM;
				}
				else
				{
					cnEvent2[2] = creationItemElement11.m_iPantsF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement11 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement11.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable11 = (IconElement)cnEvent2[0];
				iconTexture11 = AvatarUtil.GetIconTexture(pIconTable11);
				if (iconTexture11 != null)
				{
					arrIconTexturePants[1] = iconTexture11;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 3;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement11 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement11.m_iPantsM;
				}
				else
				{
					cnEvent2[2] = creationItemElement11.m_iPantsF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement11 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement11.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable11 = (IconElement)cnEvent2[0];
				iconTexture11 = AvatarUtil.GetIconTexture(pIconTable11);
				if (iconTexture11 != null)
				{
					arrIconTexturePants[2] = iconTexture11;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 4;
				cnEvent2[2] = 4;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement11 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement11.m_iPantsM;
				}
				else
				{
					cnEvent2[2] = creationItemElement11.m_iPantsF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement11 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement11.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable11 = (IconElement)cnEvent2[0];
				iconTexture11 = AvatarUtil.GetIconTexture(pIconTable11);
				if (iconTexture11 != null)
				{
					arrIconTexturePants[3] = iconTexture11;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 5;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement11 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement11.m_iPantsM;
				}
				else
				{
					cnEvent2[2] = creationItemElement11.m_iPantsF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement11 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement11.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable11 = (IconElement)cnEvent2[0];
				iconTexture11 = AvatarUtil.GetIconTexture(pIconTable11);
				if (iconTexture11 != null)
				{
					arrIconTexturePants[4] = iconTexture11;
				}
				break;
			}
			if (iPantsSelected == 2)
			{
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement12 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement12.m_iPantsM;
				}
				else
				{
					cnEvent2[2] = creationItemElement12.m_iPantsF;
				}
				cnEvent.SendEvent(cnEvent2);
				ItemElement itemElement12 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement12.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				IconElement pIconTable12 = (IconElement)cnEvent2[0];
				Texture iconTexture12 = AvatarUtil.GetIconTexture(pIconTable12);
				if (iconTexture12 != null)
				{
					arrIconTexturePants[0] = iconTexture12;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num + 1;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement12 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement12.m_iPantsM;
				}
				else
				{
					cnEvent2[2] = creationItemElement12.m_iPantsF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement12 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement12.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable12 = (IconElement)cnEvent2[0];
				iconTexture12 = AvatarUtil.GetIconTexture(pIconTable12);
				if (iconTexture12 != null)
				{
					arrIconTexturePants[1] = iconTexture12;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 2;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement12 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement12.m_iPantsM;
				}
				else
				{
					cnEvent2[2] = creationItemElement12.m_iPantsF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement12 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement12.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable12 = (IconElement)cnEvent2[0];
				iconTexture12 = AvatarUtil.GetIconTexture(pIconTable12);
				if (iconTexture12 != null)
				{
					arrIconTexturePants[2] = iconTexture12;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 3;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement12 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement12.m_iPantsM;
				}
				else
				{
					cnEvent2[2] = creationItemElement12.m_iPantsF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement12 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement12.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable12 = (IconElement)cnEvent2[0];
				iconTexture12 = AvatarUtil.GetIconTexture(pIconTable12);
				if (iconTexture12 != null)
				{
					arrIconTexturePants[3] = iconTexture12;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 4;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement12 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement12.m_iPantsM;
				}
				else
				{
					cnEvent2[2] = creationItemElement12.m_iPantsF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement12 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement12.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable12 = (IconElement)cnEvent2[0];
				iconTexture12 = AvatarUtil.GetIconTexture(pIconTable12);
				if (iconTexture12 != null)
				{
					arrIconTexturePants[4] = iconTexture12;
				}
				break;
			}
			if (iPantsSelected == num + 1)
			{
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num - 1;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement13 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement13.m_iPantsM;
				}
				else
				{
					cnEvent2[2] = creationItemElement13.m_iPantsF;
				}
				cnEvent.SendEvent(cnEvent2);
				ItemElement itemElement13 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement13.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				IconElement pIconTable13 = (IconElement)cnEvent2[0];
				Texture iconTexture13 = AvatarUtil.GetIconTexture(pIconTable13);
				if (iconTexture13 != null)
				{
					arrIconTexturePants[0] = iconTexture13;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement13 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement13.m_iPantsM;
				}
				else
				{
					cnEvent2[2] = creationItemElement13.m_iPantsF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement13 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement13.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable13 = (IconElement)cnEvent2[0];
				iconTexture13 = AvatarUtil.GetIconTexture(pIconTable13);
				if (iconTexture13 != null)
				{
					arrIconTexturePants[1] = iconTexture13;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num + 1;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement13 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement13.m_iPantsM;
				}
				else
				{
					cnEvent2[2] = creationItemElement13.m_iPantsF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement13 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement13.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable13 = (IconElement)cnEvent2[0];
				iconTexture13 = AvatarUtil.GetIconTexture(pIconTable13);
				if (iconTexture13 != null)
				{
					arrIconTexturePants[2] = iconTexture13;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 2;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement13 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement13.m_iPantsM;
				}
				else
				{
					cnEvent2[2] = creationItemElement13.m_iPantsF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement13 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement13.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable13 = (IconElement)cnEvent2[0];
				iconTexture13 = AvatarUtil.GetIconTexture(pIconTable13);
				if (iconTexture13 != null)
				{
					arrIconTexturePants[3] = iconTexture13;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 3;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement13 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement13.m_iPantsM;
				}
				else
				{
					cnEvent2[2] = creationItemElement13.m_iPantsF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement13 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement13.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable13 = (IconElement)cnEvent2[0];
				iconTexture13 = AvatarUtil.GetIconTexture(pIconTable13);
				if (iconTexture13 != null)
				{
					arrIconTexturePants[4] = iconTexture13;
				}
				break;
			}
			if (iPantsSelected == num)
			{
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num - 2;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement14 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement14.m_iPantsM;
				}
				else
				{
					cnEvent2[2] = creationItemElement14.m_iPantsF;
				}
				cnEvent.SendEvent(cnEvent2);
				ItemElement itemElement14 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement14.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				IconElement pIconTable14 = (IconElement)cnEvent2[0];
				Texture iconTexture14 = AvatarUtil.GetIconTexture(pIconTable14);
				if (iconTexture14 != null)
				{
					arrIconTexturePants[0] = iconTexture14;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num - 1;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement14 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement14.m_iPantsM;
				}
				else
				{
					cnEvent2[2] = creationItemElement14.m_iPantsF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement14 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement14.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable14 = (IconElement)cnEvent2[0];
				iconTexture14 = AvatarUtil.GetIconTexture(pIconTable14);
				if (iconTexture14 != null)
				{
					arrIconTexturePants[1] = iconTexture14;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement14 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement14.m_iPantsM;
				}
				else
				{
					cnEvent2[2] = creationItemElement14.m_iPantsF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement14 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement14.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable14 = (IconElement)cnEvent2[0];
				iconTexture14 = AvatarUtil.GetIconTexture(pIconTable14);
				if (iconTexture14 != null)
				{
					arrIconTexturePants[2] = iconTexture14;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num + 1;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement14 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement14.m_iPantsM;
				}
				else
				{
					cnEvent2[2] = creationItemElement14.m_iPantsF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement14 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement14.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable14 = (IconElement)cnEvent2[0];
				iconTexture14 = AvatarUtil.GetIconTexture(pIconTable14);
				if (iconTexture14 != null)
				{
					arrIconTexturePants[3] = iconTexture14;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 2;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement14 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement14.m_iPantsM;
				}
				else
				{
					cnEvent2[2] = creationItemElement14.m_iPantsF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement14 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement14.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable14 = (IconElement)cnEvent2[0];
				iconTexture14 = AvatarUtil.GetIconTexture(pIconTable14);
				if (iconTexture14 != null)
				{
					arrIconTexturePants[4] = iconTexture14;
				}
				break;
			}
			for (int k = 0; k < 5; k++)
			{
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = iPantsSelected - 2 + k;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement15 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement15.m_iPantsM;
				}
				else
				{
					cnEvent2[2] = creationItemElement15.m_iPantsF;
				}
				cnEvent.SendEvent(cnEvent2);
				ItemElement itemElement15 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 22;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement15.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				IconElement pIconTable15 = (IconElement)cnEvent2[0];
				Texture iconTexture15 = AvatarUtil.GetIconTexture(pIconTable15);
				if (iconTexture15 != null)
				{
					arrIconTexturePants[k] = iconTexture15;
				}
			}
			break;
		}
		case 3:
		{
			num = ((iGender != 1) ? iShoesFMax : iShoesMMax);
			if (iShoesSelected == 3)
			{
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num + 1;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement.m_iShoesM;
				}
				else
				{
					cnEvent2[2] = creationItemElement.m_iShoesF;
				}
				cnEvent.SendEvent(cnEvent2);
				ItemElement itemElement = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				IconElement pIconTable = (IconElement)cnEvent2[0];
				Texture iconTexture = AvatarUtil.GetIconTexture(pIconTable);
				if (iconTexture != null)
				{
					arrIconTextureShoes[0] = iconTexture;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 2;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement.m_iShoesM;
				}
				else
				{
					cnEvent2[2] = creationItemElement.m_iShoesF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable = (IconElement)cnEvent2[0];
				iconTexture = AvatarUtil.GetIconTexture(pIconTable);
				if (iconTexture != null)
				{
					arrIconTextureShoes[1] = iconTexture;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 3;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement.m_iShoesM;
				}
				else
				{
					cnEvent2[2] = creationItemElement.m_iShoesF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable = (IconElement)cnEvent2[0];
				iconTexture = AvatarUtil.GetIconTexture(pIconTable);
				if (iconTexture != null)
				{
					arrIconTextureShoes[2] = iconTexture;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 4;
				cnEvent2[2] = 4;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement.m_iShoesM;
				}
				else
				{
					cnEvent2[2] = creationItemElement.m_iShoesF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable = (IconElement)cnEvent2[0];
				iconTexture = AvatarUtil.GetIconTexture(pIconTable);
				if (iconTexture != null)
				{
					arrIconTextureShoes[3] = iconTexture;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 5;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement.m_iShoesM;
				}
				else
				{
					cnEvent2[2] = creationItemElement.m_iShoesF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable = (IconElement)cnEvent2[0];
				iconTexture = AvatarUtil.GetIconTexture(pIconTable);
				if (iconTexture != null)
				{
					arrIconTextureShoes[4] = iconTexture;
				}
				break;
			}
			if (iShoesSelected == 2)
			{
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement2 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement2.m_iShoesM;
				}
				else
				{
					cnEvent2[2] = creationItemElement2.m_iShoesF;
				}
				cnEvent.SendEvent(cnEvent2);
				ItemElement itemElement2 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement2.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				IconElement pIconTable2 = (IconElement)cnEvent2[0];
				Texture iconTexture2 = AvatarUtil.GetIconTexture(pIconTable2);
				if (iconTexture2 != null)
				{
					arrIconTextureShoes[0] = iconTexture2;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num + 1;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement2 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement2.m_iShoesM;
				}
				else
				{
					cnEvent2[2] = creationItemElement2.m_iShoesF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement2 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement2.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable2 = (IconElement)cnEvent2[0];
				iconTexture2 = AvatarUtil.GetIconTexture(pIconTable2);
				if (iconTexture2 != null)
				{
					arrIconTextureShoes[1] = iconTexture2;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 2;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement2 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement2.m_iShoesM;
				}
				else
				{
					cnEvent2[2] = creationItemElement2.m_iShoesF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement2 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement2.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable2 = (IconElement)cnEvent2[0];
				iconTexture2 = AvatarUtil.GetIconTexture(pIconTable2);
				if (iconTexture2 != null)
				{
					arrIconTextureShoes[2] = iconTexture2;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 3;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement2 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement2.m_iShoesM;
				}
				else
				{
					cnEvent2[2] = creationItemElement2.m_iShoesF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement2 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement2.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable2 = (IconElement)cnEvent2[0];
				iconTexture2 = AvatarUtil.GetIconTexture(pIconTable2);
				if (iconTexture2 != null)
				{
					arrIconTextureShoes[3] = iconTexture2;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 4;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement2 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement2.m_iShoesM;
				}
				else
				{
					cnEvent2[2] = creationItemElement2.m_iShoesF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement2 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement2.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable2 = (IconElement)cnEvent2[0];
				iconTexture2 = AvatarUtil.GetIconTexture(pIconTable2);
				if (iconTexture2 != null)
				{
					arrIconTextureShoes[4] = iconTexture2;
				}
				break;
			}
			if (iShoesSelected == num + 1)
			{
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num - 1;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement3 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement3.m_iShoesM;
				}
				else
				{
					cnEvent2[2] = creationItemElement3.m_iShoesF;
				}
				cnEvent.SendEvent(cnEvent2);
				ItemElement itemElement3 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement3.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				IconElement pIconTable3 = (IconElement)cnEvent2[0];
				Texture iconTexture3 = AvatarUtil.GetIconTexture(pIconTable3);
				if (iconTexture3 != null)
				{
					arrIconTextureShoes[0] = iconTexture3;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement3 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement3.m_iShoesM;
				}
				else
				{
					cnEvent2[2] = creationItemElement3.m_iShoesF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement3 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement3.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable3 = (IconElement)cnEvent2[0];
				iconTexture3 = AvatarUtil.GetIconTexture(pIconTable3);
				if (iconTexture3 != null)
				{
					arrIconTextureShoes[1] = iconTexture3;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num + 1;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement3 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement3.m_iShoesM;
				}
				else
				{
					cnEvent2[2] = creationItemElement3.m_iShoesF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement3 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement3.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable3 = (IconElement)cnEvent2[0];
				iconTexture3 = AvatarUtil.GetIconTexture(pIconTable3);
				if (iconTexture3 != null)
				{
					arrIconTextureShoes[2] = iconTexture3;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 2;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement3 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement3.m_iShoesM;
				}
				else
				{
					cnEvent2[2] = creationItemElement3.m_iShoesF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement3 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement3.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable3 = (IconElement)cnEvent2[0];
				iconTexture3 = AvatarUtil.GetIconTexture(pIconTable3);
				if (iconTexture3 != null)
				{
					arrIconTextureShoes[3] = iconTexture3;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 3;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement3 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement3.m_iShoesM;
				}
				else
				{
					cnEvent2[2] = creationItemElement3.m_iShoesF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement3 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement3.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable3 = (IconElement)cnEvent2[0];
				iconTexture3 = AvatarUtil.GetIconTexture(pIconTable3);
				if (iconTexture3 != null)
				{
					arrIconTextureShoes[4] = iconTexture3;
				}
				break;
			}
			if (iShoesSelected == num)
			{
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num - 2;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement4 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement4.m_iShoesM;
				}
				else
				{
					cnEvent2[2] = creationItemElement4.m_iShoesF;
				}
				cnEvent.SendEvent(cnEvent2);
				ItemElement itemElement4 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement4.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				IconElement pIconTable4 = (IconElement)cnEvent2[0];
				Texture iconTexture4 = AvatarUtil.GetIconTexture(pIconTable4);
				if (iconTexture4 != null)
				{
					arrIconTextureShoes[0] = iconTexture4;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num - 1;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement4 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement4.m_iShoesM;
				}
				else
				{
					cnEvent2[2] = creationItemElement4.m_iShoesF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement4 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement4.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable4 = (IconElement)cnEvent2[0];
				iconTexture4 = AvatarUtil.GetIconTexture(pIconTable4);
				if (iconTexture4 != null)
				{
					arrIconTextureShoes[1] = iconTexture4;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement4 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement4.m_iShoesM;
				}
				else
				{
					cnEvent2[2] = creationItemElement4.m_iShoesF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement4 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement4.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable4 = (IconElement)cnEvent2[0];
				iconTexture4 = AvatarUtil.GetIconTexture(pIconTable4);
				if (iconTexture4 != null)
				{
					arrIconTextureShoes[2] = iconTexture4;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = num + 1;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement4 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement4.m_iShoesM;
				}
				else
				{
					cnEvent2[2] = creationItemElement4.m_iShoesF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement4 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement4.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable4 = (IconElement)cnEvent2[0];
				iconTexture4 = AvatarUtil.GetIconTexture(pIconTable4);
				if (iconTexture4 != null)
				{
					arrIconTextureShoes[3] = iconTexture4;
				}
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = 2;
				cnEvent.SendEvent(cnEvent2);
				creationItemElement4 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement4.m_iShoesM;
				}
				else
				{
					cnEvent2[2] = creationItemElement4.m_iShoesF;
				}
				cnEvent.SendEvent(cnEvent2);
				itemElement4 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement4.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				pIconTable4 = (IconElement)cnEvent2[0];
				iconTexture4 = AvatarUtil.GetIconTexture(pIconTable4);
				if (iconTexture4 != null)
				{
					arrIconTextureShoes[4] = iconTexture4;
				}
				break;
			}
			for (int i = 0; i < 5; i++)
			{
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = iShoesSelected - 2 + i;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement5 = (CreationItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 0;
				if (iGender == 1)
				{
					cnEvent2[2] = creationItemElement5.m_iShoesM;
				}
				else
				{
					cnEvent2[2] = creationItemElement5.m_iShoesF;
				}
				cnEvent.SendEvent(cnEvent2);
				ItemElement itemElement5 = (ItemElement)cnEvent2[0];
				cnEvent2[0] = 24;
				cnEvent2[1] = 2;
				cnEvent2[2] = itemElement5.m_iIcon;
				cnEvent.SendEvent(cnEvent2);
				IconElement pIconTable5 = (IconElement)cnEvent2[0];
				Texture iconTexture5 = AvatarUtil.GetIconTexture(pIconTable5);
				if (iconTexture5 != null)
				{
					arrIconTextureShoes[i] = iconTexture5;
				}
			}
			break;
		}
		}
	}

	private void DoClassSelectionWindow()
	{
		Rect position = new Rect(335f, 92f, 349f, 453f);
		GUI.BeginGroup(position, "", "ClassBG");
		Rect position2 = new Rect(56f, 41f, 110f, 27f);
		GUI.Label(position2, arrClassName[0], classnameStyle);
		Rect position3 = new Rect(19f, 72f, 313f, 53f);
		GUI.Label(position3, arrClassDesc[0], classdescStyle);
		Rect position4 = new Rect(225f, 126f, 111f, 25f);
		if (GUI.Button(position4, TextManager.GetStr("SELECT")))
		{
			SoundUtil.Playsound("Continue_01");
			creationMode.ClassSelected(2);
			creationMode.EnterGame();
		}
		Rect position5 = new Rect(56f, 177f, 110f, 25f);
		GUI.Label(position5, arrClassName[1], classnameStyle);
		Rect position6 = new Rect(19f, 207f, 313f, 53f);
		GUI.Label(position6, arrClassDesc[1], classdescStyle);
		Rect position7 = new Rect(225f, 262f, 111f, 25f);
		if (GUI.Button(position7, TextManager.GetStr("SELECT")))
		{
			SoundUtil.Playsound("Continue_01");
			creationMode.ClassSelected(3);
			creationMode.EnterGame();
		}
		Rect position8 = new Rect(56f, 310f, 110f, 27f);
		GUI.Label(position8, arrClassName[2], classnameStyle);
		Rect position9 = new Rect(19f, 342f, 313f, 53f);
		GUI.Label(position9, arrClassDesc[2], classdescStyle);
		Rect position10 = new Rect(225f, 398f, 111f, 25f);
		if (GUI.Button(position10, TextManager.GetStr("SELECT")))
		{
			SoundUtil.Playsound("Continue_01");
			creationMode.ClassSelected(4);
			creationMode.EnterGame();
		}
		GUI.EndGroup();
	}
}

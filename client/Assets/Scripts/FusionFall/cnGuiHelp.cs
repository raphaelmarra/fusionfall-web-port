using System.Collections;
using UnityEngine;

public class cnGuiHelp : MonoBehaviour
{
	private Texture texBG;

	private Texture texSmallBG;

	public GUISkin skinCurSkin;

	public int iBigTitleHeight;

	public int iNumBigTitle;

	public int iScrollHeight;

	public string[] arrBigTitile;

	public string[] arrSmallTitle;

	public Rect rectBigTitleButton;

	public Rect rectSmallTitleButton;

	public Rect rectContent;

	public Vector2 scrollpos;

	public Vector2 scrollpos2;

	public cnHelpMode helpMode;

	public ArrayList arrHelpPageElement;

	public cnGuiHelp()
	{
		ref Rect reference = ref rectBigTitleButton;
		reference = new Rect(13f, 80f, 135f, 16f);
		rectBigTitleButton = rectBigTitleButton;
		ref Rect reference2 = ref rectSmallTitleButton;
		reference2 = new Rect(200f, 78f, 256f, 16f);
		rectSmallTitleButton = rectSmallTitleButton;
		ref Rect reference3 = ref rectContent;
		reference3 = new Rect(200f, 203f, 790f, 22f);
		rectContent = rectContent;
		ref Vector2 reference4 = ref scrollpos;
		reference4 = new Vector2(0f, 0f);
		scrollpos = scrollpos;
		ref Vector2 reference5 = ref scrollpos2;
		reference5 = new Vector2(0f, 0f);
		scrollpos2 = scrollpos2;
		arrHelpPageElement = new ArrayList();
		base._002Ector();
	}

	private void Awake()
	{
		helpMode = GetComponent(typeof(cnHelpMode)) as cnHelpMode;
	}

	private void Update()
	{
	}

	public void OnHelpGUI()
	{
		Scroll();
		GUI.depth = 6;
		GUI.skin = skinCurSkin;
		if ((bool)texBG)
		{
			Rect position = new Rect((Screen.width - 1920) / 2, (Screen.height - 1440) / 2, 1920f, 1440f);
			GUI.DrawTexture(position, texBG, ScaleMode.ScaleToFit);
		}
		else
		{
			texBG = AssetLoader.Load("TutorialAssets/panelback.png", typeof(Texture)) as Texture;
		}
		if (texSmallBG == null)
		{
			texSmallBG = AssetLoader.Load("CharacterCreationAssets/HelpSmallBG.png", typeof(Texture)) as Texture;
		}
		DoHelpPage();
	}

	public void FreeAssets()
	{
		if (texBG != null)
		{
			texBG = null;
		}
		if (texSmallBG != null)
		{
			texSmallBG = null;
		}
		DongLoader.GabageCollect();
		Logger.Log("cnGuiHelp Garbage Collect");
	}

	private void DoHelpPage()
	{
		Rect position = new Rect((Screen.width - 1036) / 2, (Screen.height - 654) / 2, 1036f, 654f);
		GUI.BeginGroup(position);
		Rect position2 = new Rect(0f, 0f, 1036f, 654f);
		GUI.DrawTexture(position2, texSmallBG);
		Rect position3 = new Rect(18f, 15f, 150f, 20f);
		GUI.Label(position3, TextManager.GetStr("GAME GUIDE"));
		Rect position4 = new Rect(8f, 52f, 90f, 10f);
		GUI.Label(position4, TextManager.GetStr("CHOOSE A TOPIC") + ":", "SmallJeffFont");
		Rect position5 = new Rect(13f, 70f, 158f, 321f);
		Vector2 scrollPosition = scrollpos;
		Rect viewRect = new Rect(10f, 70f, 142f, iBigTitleHeight);
		scrollpos = GUI.BeginScrollView(position5, scrollPosition, viewRect);
		for (int i = 1; i < iNumBigTitle; i++)
		{
			Rect position6 = new Rect(rectBigTitleButton.x, rectBigTitleButton.y + (float)(i - 1) * (rectBigTitleButton.height + 5f), rectBigTitleButton.width, rectBigTitleButton.height);
			if (GUI.Button(position6, arrBigTitile[i], "HelpButton"))
			{
				helpMode.BigTitleSelected(i);
			}
		}
		GUI.EndScrollView();
		Rect position7 = new Rect(195f, 48f, 250f, 20f);
		GUI.Label(position7, arrBigTitile[helpMode.iSelectedBigTitle], "BigChaletBookFont");
		for (int j = 0; j < arrSmallTitle.Length; j++)
		{
			if (j < 5)
			{
				Rect position8 = new Rect(rectSmallTitleButton.x, rectSmallTitleButton.y + (rectSmallTitleButton.height + 5f) * (float)j, rectSmallTitleButton.width, rectSmallTitleButton.height);
				if (GUI.Button(position8, arrSmallTitle[j], "HelpButton"))
				{
					helpMode.SmallTitleSelected(j);
				}
			}
			else if (j < 10)
			{
				Rect position9 = new Rect(rectSmallTitleButton.x + rectSmallTitleButton.width + 10f, rectSmallTitleButton.y + (rectSmallTitleButton.height + 5f) * (float)(j - 5), rectSmallTitleButton.width, rectSmallTitleButton.height);
				if (GUI.Button(position9, arrSmallTitle[j], "HelpButton"))
				{
					helpMode.SmallTitleSelected(j);
				}
			}
			else
			{
				Rect position10 = new Rect(rectSmallTitleButton.x + rectSmallTitleButton.width + 20f + rectSmallTitleButton.width, rectSmallTitleButton.y + (rectSmallTitleButton.height + 5f) * (float)(j - 10), rectSmallTitleButton.width, rectSmallTitleButton.height);
				if (GUI.Button(position10, arrSmallTitle[j], "HelpButton"))
				{
					helpMode.SmallTitleSelected(j);
				}
			}
		}
		Rect position11 = new Rect(199f, 200f, 810f, 380f);
		Vector2 scrollPosition2 = scrollpos2;
		Rect viewRect2 = new Rect(199f, 200f, 790f, iScrollHeight);
		scrollpos2 = GUI.BeginScrollView(position11, scrollPosition2, viewRect2);
		Rect position12 = rectContent;
		for (int k = 0; k < arrHelpPageElement.Count; k++)
		{
			sHelpPageElement sHelpPageElement2 = (sHelpPageElement)arrHelpPageElement[k];
			if (sHelpPageElement2.iType == 3)
			{
				position12 = rectContent;
				GUI.Label(position12, sHelpPageElement2.strDescOrFilename, sHelpPageElement2.strStylename);
				position12.y = position12.y + position12.height + 25f;
			}
			else if (sHelpPageElement2.iType == 4)
			{
				position12.x = rectContent.x;
				position12.width = rectContent.width;
				position12.height = 20f;
				GUI.Label(position12, sHelpPageElement2.strDescOrFilename, sHelpPageElement2.strStylename);
				position12.y = position12.y + position12.height + 25f;
			}
			else if (sHelpPageElement2.iType == 1)
			{
				position12.x = rectContent.x;
				position12.width = rectContent.width;
				position12.height = sHelpPageElement2.iUIHeight;
				GUI.Label(position12, sHelpPageElement2.strDescOrFilename, sHelpPageElement2.strStylename);
				position12.y = position12.y + position12.height + 25f;
			}
			else if (sHelpPageElement2.iType == 2)
			{
				position12.x = 420f;
				position12.width = 350f;
				position12.height = 262f;
				GUI.Box(position12, sHelpPageElement2.texScreenShot);
				position12.y = position12.y + position12.height + 25f;
			}
		}
		GUI.EndScrollView();
		Rect position13 = new Rect(980f, 12f, 30f, 30f);
		if (GUI.Button(position13, "", "ExitButton"))
		{
			helpMode.EndMode(ConfigurableInput.Key.Esc);
		}
		Rect position14 = new Rect(192f, 607f, 187f, 27f);
		if (GUI.Button(position14, "< " + TextManager.GetStr("PREVIOUS SECTION")))
		{
			helpMode.PrevSection();
		}
		Rect position15 = new Rect(815f, 607f, 187f, 27f);
		if (GUI.Button(position15, TextManager.GetStr("NEXT SECTION") + " >"))
		{
			helpMode.NextSection();
		}
		GUI.EndGroup();
	}

	private void Scroll()
	{
		float num = Mathf.Clamp(ConfigurableInput.GetAxis(ConfigurableInput.Axis.CameraZoom), -1f, 1f) * 75f;
		scrollpos2.y -= num;
	}
}

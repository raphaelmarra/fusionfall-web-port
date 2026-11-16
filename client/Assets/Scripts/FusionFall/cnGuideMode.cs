using System.Runtime.InteropServices;
using UnityEngine;

public class cnGuideMode : MonoBehaviour
{
	public enum FuncType
	{
		InitMode,
		ReceivePacket,
		Max
	}

	public delegate void ManagerFunc(cnEvent myevent);

	public Rect WindowRect;

	public GUISkin pMenuSkin;

	public int iGuide;

	private int iOwnGuide;

	private int OwnSelectGuide;

	public Texture[] GuideSelectTexture;

	public Texture[] ConfirmTexture;

	public Texture[] GuideSelectIcon;

	public Rect GWRect;

	public Rect CommentRect;

	private string[] GuideName;

	private int[] GuideNumber;

	public Vector2[] GuidePos;

	private Texture SelectBack;

	private Texture ChangeBack;

	public Texture MemberBack;

	private Texture GuideBack;

	public Texture SelectedEffect;

	public Texture AlertTex;

	public Texture GuideTex;

	public Texture BlackTexture;

	public Texture barTexture;

	public Texture FMIcon;

	public Texture TarosIcon;

	public Texture CompuTexture;

	private bool bSelect;

	public static string OwnName = "GuideMode";

	private bool bCursor;

	private bool bSend;

	private bool bConfirm;

	private int iGuideChangeFM;

	private ManagerFunc[] arrayCallFunc;

	public cnGuideMode()
	{
		ref Rect windowRect = ref WindowRect;
		windowRect = new Rect(0f, 0f, 1036f, 654f);
		WindowRect = WindowRect;
		GuideSelectTexture = new Texture[4];
		ConfirmTexture = new Texture[4];
		GuideSelectIcon = new Texture[4];
		ref Rect gWRect = ref GWRect;
		gWRect = new Rect(0f, 0f, 200f, 124f);
		GWRect = GWRect;
		ref Rect commentRect = ref CommentRect;
		commentRect = new Rect(10f, 35f, 180f, 50f);
		CommentRect = CommentRect;
		GuideName = new string[4] { "BEN TENNYSON", "DEXTER", "MOJO JOJO", "EDD" };
		GuideNumber = new int[4] { 4, 2, 3, 1 };
		GuidePos = new Vector2[4]
		{
			new Vector2(135f, 530f),
			new Vector2(390f, 523f),
			new Vector2(652f, 523f),
			new Vector2(897f, 540f)
		};
		arrayCallFunc = new ManagerFunc[2];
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
		GuideName[0] = TextManager.GetStr("BEN TENNYSON");
		GuideName[1] = TextManager.GetStr("DEXTER");
		GuideName[2] = TextManager.GetStr("MOJO JOJO");
		GuideName[3] = TextManager.GetStr("EDD");
	}

	private void Update()
	{
		if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Esc))
		{
			cnEvent cnEvent2 = new cnEvent(2, 24);
			cnEvent.SendEvent(cnEvent2);
			if (cnEvent2.iReturn == 1 && !bSend && !cnSystemMessageManager.IsSysPopUp())
			{
				Exit();
			}
		}
	}

	private void InitMode(cnEvent myevent)
	{
		bSend = false;
		iGuide = (int)myevent[0];
		GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
		cnOwnAvatarStatus cnOwnAvatarStatus2 = gameObject.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		iOwnGuide = cnOwnAvatarStatus2.iGuide;
		if (iOwnGuide != 5)
		{
			iGuide = iOwnGuide;
		}
		if (iGuide == 0)
		{
			bSelect = false;
		}
		else
		{
			cnEvent cnEvent2 = new cnEvent(12, 9);
			cnEvent2[0] = iGuide;
			cnEvent.SendEvent(cnEvent2);
			iGuideChangeFM = (int)cnEvent2[0];
		}
		if (iOwnGuide == 5)
		{
			iOwnGuide = 0;
			OwnSelectGuide = iOwnGuide;
		}
		else
		{
			for (int i = 0; i < 4; i++)
			{
				if (GuideNumber[i] == iGuide)
				{
					OwnSelectGuide = i + 1;
				}
			}
		}
		bCursor = Screen.lockCursor;
		bConfirm = false;
		if (ChangeBack == null)
		{
			ChangeBack = AssetLoader.Load("TutorialAssets/panelback.png", typeof(Texture)) as Texture;
		}
		if (SelectBack == null)
		{
			SelectBack = AssetLoader.Load("CharacterCreationAssets/charcreationBG.png", typeof(Texture)) as Texture;
		}
		if (GuideBack == null)
		{
			GuideBack = AssetLoader.Load("TutorialAssets/select back.psd", typeof(Texture)) as Texture;
		}
	}

	public void FreeAssets()
	{
		if (ChangeBack != null)
		{
			ChangeBack = null;
		}
		if (SelectBack != null)
		{
			SelectBack = null;
		}
		if (GuideBack != null)
		{
			GuideBack = null;
		}
		DongLoader.GabageCollect();
	}

	public void ReceivePacket(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		if (csSocketData2 == null)
		{
			return;
		}
		switch (csSocketData2.GetPacketType())
		{
		case 822083731u:
			if (csSocketData2.GetStructT<sP_FE2CL_REP_PC_CHANGE_MENTOR_SUCC>(0).iMentorCnt == 1)
			{
				cnEvent sendevent = new cnEvent(2, 1);
				cnEvent.SendEvent(sendevent);
				sendevent = new cnEvent(2, 0);
				sendevent[0] = 10;
				cnEvent.SendEvent(sendevent);
				sendevent = new cnEvent(2, 3, 2);
				sendevent[0] = 1425;
				cnEvent.SendEvent(sendevent);
			}
			else
			{
				cnEvent sendevent2 = new cnEvent(12, 30);
				cnEvent.SendEvent(sendevent2);
				Exit();
			}
			break;
		case 822083732u:
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 154, "Exit", "", (string[])null);
			Exit();
			break;
		}
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
	}

	private void Exit()
	{
		cnPlayerCamera cnPlayerCamera2 = Camera.main.GetComponent(typeof(cnPlayerCamera)) as cnPlayerCamera;
		cnPlayerCamera2.EndSubTarget();
		Screen.lockCursor = bCursor;
		cnEvent sendevent = new cnEvent(2, 1);
		cnEvent.SendEvent(sendevent);
		FreeAssets();
	}

	private void OnGUI()
	{
		if (cnSystemMessageManager.IsSysPopUp() || bSend || GameFrame.bHelp)
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		GUI.skin = pMenuSkin;
		GUI.depth = 9;
		Rect windowRect = WindowRect;
		windowRect.x = ((float)Screen.width - WindowRect.width) / 2f;
		windowRect.y = ((float)Screen.height - WindowRect.height) / 2f;
		if (iGuide == 0 && !bSelect)
		{
			OnSelect(windowRect);
		}
		else
		{
			OnChange(windowRect);
		}
	}

	private void SendSelectGuide(int i)
	{
		if (i == iOwnGuide)
		{
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 155, "", "", (string[])null);
			return;
		}
		bSend = true;
		cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_CHANGE_MENTOR
		{
			iMentor = (short)i
		}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_CHANGE_MENTOR)), iPackID: 318767188);
	}

	private void OnSelect(Rect nRect)
	{
		Rect position = new Rect((Screen.width - 1920) / 2, (Screen.height - 1440) / 2, 1920f, 1440f);
		GUI.DrawTexture(position, SelectBack);
		GUI.BeginGroup(nRect);
		Rect rect = new Rect((nRect.width - 520f) / 2f, (nRect.height - 164f) / 2f, 520f, 164f);
		Rect position2 = new Rect((nRect.width - (float)MemberBack.width) / 2f, rect.y - (float)MemberBack.height, MemberBack.width, MemberBack.height);
		GUI.DrawTexture(position2, MemberBack);
		GUI.BeginGroup(rect);
		Rect position3 = new Rect(0f, 0f, 520f, 164f);
		GUI.Box(position3, "");
		Rect position4 = new Rect(60f, 27f, 62f, 62f);
		GUI.DrawTexture(position4, AlertTex);
		Rect position5 = new Rect(280f, 124f, 200f, 25f);
		if (GUI.Button(position5, TextManager.GetStr("WARP TO THE PAST")))
		{
			SoundUtil.Playsound("Yes_Button");
			bSelect = true;
		}
		Rect position6 = new Rect(44f, 124f, 150f, 25f);
		if (GUI.Button(position6, TextManager.GetStr("CANCEL"), pMenuSkin.GetStyle("CancelButton")))
		{
			SoundUtil.Playsound("No_Button");
			Exit();
		}
		GUI.EndGroup();
		rect.x += 140f;
		rect.y += 20f;
		rect.width -= 180f;
		rect.height -= 60f;
		GUILayout.BeginArea(rect);
		GUILayout.Label(TextManager.GetStr("READY TO FIGHT FUSE?"));
		GUILayout.Space(10f);
		GUILayout.Label(TextManager.GetStr("Once you warp to the past, you will be unable to return to this area. Any active mission you have now will be removed from your journal."), GUI.skin.GetStyle("imagewindow"));
		GUILayout.FlexibleSpace();
		GUILayout.EndArea();
		GUI.EndGroup();
	}

	private void OnChange(Rect nRect)
	{
		Rect position = new Rect((Screen.width - 1920) / 2, (Screen.height - 1440) / 2, 1920f, 1440f);
		GUI.DrawTexture(position, ChangeBack);
		GUI.BeginGroup(nRect);
		GUI.DrawTexture(WindowRect, GuideBack);
		GUI.color = Color.yellow;
		GUI.color = Color.white;
		Rect position2 = new Rect(12f, 12f, 365f, 110f);
		GUI.Box(position2, TextManager.GetStr("COMPUTRESS") + ":", GUI.skin.GetStyle("compubox"));
		Rect position3 = new Rect(22f, 22f, 64f, 64f);
		GUI.Box(position3, CompuTexture, GUI.skin.GetStyle("iconbox"));
		if (iGuide == 0)
		{
			GUI.color = Color.yellow;
			Rect position4 = new Rect(0f, 45f, nRect.width, 30f);
			GUI.Label(position4, TextManager.GetStr("CHOOSE A GUIDE") + ":", GUI.skin.GetStyle("BigFont16"));
			GUI.color = Color.white;
			Rect position5 = new Rect(95f, 35f, 265f, 70f);
			GUI.Label(position5, TextManager.GetStr("Four different guides await your arrival in the past. Each will aid you in your quest to defeat Fuse, as well as offer unique missions and items. So choose wisely."), GUI.skin.GetStyle("imagewindow"));
		}
		else
		{
			GUI.color = Color.yellow;
			Rect position6 = new Rect(0f, 45f, nRect.width, 30f);
			GUI.Label(position6, TextManager.GetStr("CHOOSE A NEW GUIDE") + ":", GUI.skin.GetStyle("BigFont16"));
			GUI.color = Color.white;
			Rect position7 = new Rect(95f, 35f, 265f, 70f);
			GUI.Label(position7, TextManager.GetStr("If you change your guide, you will start receiving new guide missions. Any active guide missions you have now will be removed from your journal. Any guide items that you own can no longer be equipped."), GUI.skin.GetStyle("imagewindow"));
		}
		int[] array = new int[4] { 4, 2, 3, 1 };
		for (int i = 0; i < 4; i++)
		{
			Rect gWRect = GWRect;
			gWRect.x = GuidePos[i].x - 100f;
			gWRect.y = 166f;
			GUI.Box(gWRect, GuideName[i], GUI.skin.GetStyle("window"));
			if (GuideNumber[i] == iOwnGuide && iGuide != 0)
			{
				Rect position8 = gWRect;
				position8.y -= 15f;
				position8.height += 15f;
				GUI.Box(position8, TextManager.GetStr("CURRENT GUIDE"), GUI.skin.GetStyle("FrameWindow"));
			}
			GUI.BeginGroup(gWRect);
			Rect position9 = new Rect(-GuideSelectIcon[i].width / 2, 0f, GuideSelectIcon[i].width, GuideSelectIcon[i].height);
			GUI.DrawTexture(position9, GuideSelectIcon[i]);
			bool flag = i + 1 == OwnSelectGuide;
			Rect position10 = new Rect(GWRect.width - 30f, 5f, 22f, 22f);
			bool flag2 = GUI.Toggle(position10, flag, "");
			cnEvent cnEvent2;
			if (flag != flag2 && flag2 && !bConfirm)
			{
				SoundUtil.ButtonSound();
				OwnSelectGuide = i + 1;
				cnEvent2 = new cnEvent(12, 9);
				cnEvent2[0] = GuideNumber[i];
				cnEvent.SendEvent(cnEvent2);
				iGuideChangeFM = (int)cnEvent2[0];
			}
			cnEvent2 = new cnEvent(1, 0);
			cnEvent.SendEvent(cnEvent2, 4);
			GuideTableScript guideTableScript = (GuideTableScript)cnEvent2[0];
			GuideElement guideElement = (GuideElement)guideTableScript.GetAt(0, array[i]);
			if (guideElement != null)
			{
				GuideStringElement guideStringElement = null;
				guideStringElement = (GuideStringElement)guideTableScript.GetAt(1, guideElement.m_iSelect);
				GUI.Label(CommentRect, guideStringElement.m_pszString, GUI.skin.GetStyle("imagewindow"));
			}
			GUI.EndGroup();
			if (i + 1 == OwnSelectGuide)
			{
				Rect position11 = new Rect(GuidePos[i].x - (float)(SelectedEffect.width / 2), GuidePos[i].y - (float)SelectedEffect.height, SelectedEffect.width, SelectedEffect.height);
				GUI.DrawTexture(position11, SelectedEffect);
			}
			Rect position12 = new Rect(GuidePos[i].x - (float)(GuideSelectTexture[i].width / 2), GuidePos[i].y - (float)GuideSelectTexture[i].height, GuideSelectTexture[i].width, GuideSelectTexture[i].height);
			GUI.DrawTexture(position12, GuideSelectTexture[i]);
		}
		if (iGuide != 0)
		{
			Rect position13 = new Rect(0f, 572f, nRect.width, 20f);
			GUI.DrawTexture(position13, barTexture);
			string text = TextManager.GetStr("cost") + " : " + iGuideChangeFM;
			GUI.color = Color.black;
			Vector2 vector = GUI.skin.label.CalcSize(new GUIContent(text));
			Rect position14 = new Rect(nRect.width / 2f - vector.x / 2f - 15f, 572f, vector.x, 20f);
			GUI.Label(position14, text);
			GUI.color = Color.white;
			Rect position15 = new Rect(nRect.width / 2f + vector.x - 15f, 567f, 31f, 31f);
			GUI.DrawTexture(position15, FMIcon);
			Rect position16 = new Rect(840f, 605f, 180f, 35f);
			if (GUI.Button(position16, TextManager.GetStr("CHANGE GUIDE"), GUI.skin.GetStyle("Bigbutton")) && !bConfirm)
			{
				SoundUtil.Playsound("Yes_Button");
				bConfirm = true;
			}
		}
		else
		{
			Rect position17 = new Rect(840f, 605f, 180f, 35f);
			if (GUI.Button(position17, TextManager.GetStr("CHOOSE GUIDE"), GUI.skin.GetStyle("Bigbutton")) && !bConfirm && OwnSelectGuide > 0)
			{
				SoundUtil.Playsound("Yes_Button");
				bConfirm = true;
			}
		}
		Rect position18 = new Rect(10f, 617f, 150f, 25f);
		if (GUI.Button(position18, TextManager.GetStr("cancel"), pMenuSkin.GetStyle("CancelButton")) && !bConfirm)
		{
			SoundUtil.Playsound("No_Button");
			Exit();
		}
		Rect position19 = new Rect(nRect.width - 42f, 10f, 32f, 32f);
		if (GUI.Button(position19, "", GUI.skin.GetStyle("CloseButton")))
		{
			SoundUtil.ButtonSound();
			Exit();
		}
		Rect position20 = new Rect(987f, 530f, 32f, 32f);
		if (GUI.Button(position20, "", GUI.skin.GetStyle("HelpButton")))
		{
			SoundUtil.ButtonSound();
			ClickHelp();
		}
		GUI.EndGroup();
		if (OwnSelectGuide > 0 && bConfirm)
		{
			Color white = Color.white;
			white.a = 0.5f;
			GUI.color = white;
			Rect position21 = new Rect(0f, 0f, Screen.width, Screen.height);
			GUI.DrawTexture(position21, BlackTexture);
			GUI.color = Color.white;
			GUI.BeginGroup(nRect);
			Rect rect = new Rect((nRect.width - 520f) / 2f, (nRect.height - 164f) / 2f, 520f, 164f);
			Rect position22 = new Rect((nRect.width - (float)ConfirmTexture[OwnSelectGuide - 1].width) / 2f, rect.y - (float)ConfirmTexture[OwnSelectGuide - 1].height, ConfirmTexture[OwnSelectGuide - 1].width, ConfirmTexture[OwnSelectGuide - 1].height);
			GUI.DrawTexture(position22, ConfirmTexture[OwnSelectGuide - 1]);
			GUI.BeginGroup(rect);
			Rect position23 = new Rect(0f, 0f, 520f, 164f);
			GUI.Box(position23, "");
			Rect position24 = new Rect(60f, 27f, 62f, 62f);
			GUI.DrawTexture(position24, GuideTex);
			Rect position25 = new Rect(320f, 124f, 150f, 25f);
			if (GUI.Button(position25, TextManager.GetStr("CONFIRM")))
			{
				SoundUtil.Playsound("Yes_Button");
				bConfirm = false;
				SendSelectGuide(GuideNumber[OwnSelectGuide - 1]);
			}
			Rect position26 = new Rect(44f, 124f, 150f, 25f);
			if (GUI.Button(position26, TextManager.GetStr("CANCEL"), pMenuSkin.GetStyle("CancelButton")))
			{
				SoundUtil.Playsound("No_Button");
				bConfirm = false;
			}
			GUI.EndGroup();
			rect.x += 140f;
			rect.y += 20f;
			rect.width -= 180f;
			rect.height -= 60f;
			GUILayout.BeginArea(rect);
			if (iGuide == 0)
			{
				GUILayout.Label(TextManager.GetStr("GUIDE CONFIRMATION"));
				GUILayout.Space(10f);
				GUILayout.Label(TextManager.GetStr("Are you sure that you want to choose %s as your guide?", GuideName[OwnSelectGuide - 1]), GUI.skin.GetStyle("imagewindow"));
			}
			else
			{
				GUILayout.Label(TextManager.GetStr("ALERT"));
				GUILayout.Space(10f);
				GUILayout.Label(TextManager.GetStr("Are you sure you want to change your guide to %s? Remember, once you change guides, you will no longer be able to equip your current guide items, and any guide items that your currently have equipped will no longer be functional.", GuideName[OwnSelectGuide - 1]), GUI.skin.GetStyle("imagewindow"));
			}
			GUILayout.FlexibleSpace();
			GUILayout.EndArea();
			GUI.EndGroup();
		}
	}

	private void ClickHelp()
	{
		cnEvent sendevent = new cnEvent(2, 21);
		cnEvent.SendEvent(sendevent, 44);
	}
}

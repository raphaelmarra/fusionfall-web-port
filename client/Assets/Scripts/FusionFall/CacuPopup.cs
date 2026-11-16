using UnityEngine;

public class CacuPopup : BagicPopup
{
	private Rect rectWindow;

	private GUIStyle dlgBack;

	private Texture itemIcon;

	private GUISkin skin;

	private GUIStyle close;

	private InventoryManagerScript script;

	private GUIStyle centerLabel;

	private GUIStyle rightLabel;

	public Rect rectTitle;

	public Rect rectInfo;

	public Rect rectClose;

	public Vector2 vecInPos;

	public Vector2 vecOutPos;

	public Rect[] rectCacuBut;

	public Rect rectValueType;

	public Rect rectCacuWindow;

	public Rect rectCacuValRect;

	public Rect rectCacuEnter;

	private Rect rectTarosIcon;

	private GUIStyle cacuTexture;

	private GUIStyle[] butstyle;

	private long iMaxNums;

	private long iCacuNums;

	public CacuPopup()
	{
		ref Rect reference = ref rectWindow;
		reference = new Rect(0f, 0f, 200f, 255f);
		rectWindow = rectWindow;
		rectCacuBut = new Rect[12];
		ref Rect reference2 = ref rectValueType;
		reference2 = new Rect(87f, 140f, 137f, 20f);
		rectValueType = rectValueType;
		ref Rect reference3 = ref rectCacuValRect;
		reference3 = new Rect(1f, 1f, 132f, 20f);
		rectCacuValRect = rectCacuValRect;
		ref Rect reference4 = ref rectCacuEnter;
		reference4 = new Rect(79f, 301f, 150f, 25f);
		rectCacuEnter = rectCacuEnter;
		ref Rect reference5 = ref rectTarosIcon;
		reference5 = new Rect(166f, 58f, 32f, 32f);
		rectTarosIcon = rectTarosIcon;
		butstyle = new GUIStyle[12];
		base._002Ector();
	}

	private void InitStack(object[] arrO)
	{
		iMaxNums = (iCacuNums = 0L);
		ref Rect reference = ref rectCacuWindow;
		reference = new Rect(27f, 63f, 136f, 109f);
		ref Rect reference2 = ref rectCacuBut[1];
		reference2 = new Rect(1f, 29f, 44f, 19f);
		ref Rect reference3 = ref rectCacuBut[2];
		reference3 = new Rect(46f, 29f, 44f, 19f);
		ref Rect reference4 = ref rectCacuBut[3];
		reference4 = new Rect(91f, 29f, 44f, 19f);
		ref Rect reference5 = ref rectCacuBut[4];
		reference5 = new Rect(1f, 49f, 44f, 19f);
		ref Rect reference6 = ref rectCacuBut[5];
		reference6 = new Rect(46f, 49f, 44f, 19f);
		ref Rect reference7 = ref rectCacuBut[6];
		reference7 = new Rect(91f, 49f, 44f, 19f);
		ref Rect reference8 = ref rectCacuBut[7];
		reference8 = new Rect(1f, 69f, 44f, 19f);
		ref Rect reference9 = ref rectCacuBut[8];
		reference9 = new Rect(46f, 69f, 44f, 19f);
		ref Rect reference10 = ref rectCacuBut[9];
		reference10 = new Rect(91f, 69f, 44f, 19f);
		ref Rect reference11 = ref rectCacuBut[10];
		reference11 = new Rect(1f, 89f, 44f, 19f);
		ref Rect reference12 = ref rectCacuBut[0];
		reference12 = new Rect(46f, 89f, 44f, 19f);
		ref Rect reference13 = ref rectCacuBut[11];
		reference13 = new Rect(91f, 89f, 44f, 19f);
		butstyle[0] = skin.GetStyle("cacubut");
		butstyle[1] = skin.GetStyle("cacubut1");
		butstyle[2] = skin.GetStyle("cacubut");
		butstyle[3] = skin.GetStyle("cacubut3");
		butstyle[4] = skin.GetStyle("cacubut");
		butstyle[5] = skin.GetStyle("cacubut");
		butstyle[6] = skin.GetStyle("cacubut");
		butstyle[7] = skin.GetStyle("cacubut");
		butstyle[8] = skin.GetStyle("cacubut");
		butstyle[9] = skin.GetStyle("cacubut");
		butstyle[10] = skin.GetStyle("cacubutc");
		butstyle[11] = skin.GetStyle("cacubutn");
		cacuTexture = skin.GetStyle("cacuback");
		iMaxNums = mClickItem.iOpt;
	}

	public void ShowPopup(int iUiMode, int iPopupType, eInout inout, Rect Pos, int iDepth, object[] arrO)
	{
		SoundUtil.Playsound("Open_Screen");
		script = (InventoryManagerScript)arrO[2];
		mInout = inout;
		skin = script.FFGuiSkin;
		dlgBack = skin.GetStyle("taroscacudlg");
		close = skin.GetStyle("closebut");
		centerLabel = skin.GetStyle("centerLabel");
		rightLabel = skin.GetStyle("rightLabel");
		ref Rect reference = ref rectTitle;
		reference = new Rect(26f, 10f, 130f, 20f);
		ref Rect reference2 = ref rectInfo;
		reference2 = new Rect(4f, 43f, 191f, 15f);
		ref Vector2 reference3 = ref vecInPos;
		reference3 = new Vector2(505f, 40f);
		ref Vector2 reference4 = ref vecOutPos;
		reference4 = new Vector2(200f, 90f);
		uiMode = iUiMode;
		popupType = iPopupType;
		depth = iDepth;
		mClickItem = (InventoryManagerScript.PlayerInventoryItem)arrO[0];
		if (Pos.x == -1f)
		{
			int num = 0;
			int num2 = 0;
			if (Screen.width > InventoryManagerScript.iWidth)
			{
				num = (Screen.width - InventoryManagerScript.iWidth) / 2;
			}
			if (Screen.height > InventoryManagerScript.iHeight)
			{
				num2 = (Screen.height - InventoryManagerScript.iHeight) / 2;
			}
			if (mInout == eInout.eIn)
			{
				ref Rect reference5 = ref rectWindow;
				reference5 = new Rect(vecInPos.x + (float)num, vecInPos.y + (float)num2, rectWindow.width, rectWindow.height);
			}
			else
			{
				ref Rect reference6 = ref rectWindow;
				reference6 = new Rect(vecOutPos.x + (float)num, vecOutPos.y + (float)num2, rectWindow.width, rectWindow.height);
			}
		}
		else
		{
			ref Rect reference7 = ref rectWindow;
			reference7 = new Rect(Pos.x, Pos.y, rectWindow.width, rectWindow.height);
		}
		ref Rect reference8 = ref rectClose;
		reference8 = new Rect(167f, 0f, 32f, 32f);
		ref Rect reference9 = ref rectCacuEnter;
		reference9 = new Rect(18f, 201f, 160f, 25f);
		if (iPopupType == 5)
		{
			InitStack(arrO);
		}
	}

	private void CacuNums(int i)
	{
		if (i == -1)
		{
			iCacuNums = 0L;
			return;
		}
		iCacuNums *= 10L;
		iCacuNums += i;
		if (iCacuNums > iMaxNums)
		{
			iCacuNums = iMaxNums;
		}
	}

	private void DrawStack()
	{
		GUIStyle gUIStyle = new GUIStyle(rightLabel);
		gUIStyle.font = butstyle[0].font;
		GUI.BeginGroup(rectCacuWindow, cacuTexture);
		GUI.color = Color.black;
		GUI.Label(rectCacuValRect, iCacuNums.ToString(), gUIStyle);
		GUI.color = Color.yellow;
		GUI.Label(rectCacuValRect, iCacuNums.ToString(), gUIStyle);
		for (int i = 0; i < 10; i++)
		{
			GUI.color = Color.black;
			Rect position = new Rect(rectCacuBut[i].x + 1f, rectCacuBut[i].y + 1f, rectCacuBut[i].width, rectCacuBut[i].height);
			GUI.Label(position, i.ToString(), butstyle[i]);
			Color color = new Color(0.78f, 1f, 1f);
			GUI.color = color;
			if (GUI.Button(rectCacuBut[i], i.ToString(), butstyle[i]))
			{
				SoundUtil.Playsound("Mouse_Click0" + (Random.Range(0, 5) + 1));
				CacuNums(i);
			}
		}
		GUI.color = Color.black;
		Rect position2 = new Rect(rectCacuBut[10].x + 1f, rectCacuBut[10].y + 1f, rectCacuBut[10].width, rectCacuBut[10].height);
		GUI.Label(position2, "c", butstyle[10]);
		Color color2 = new Color(0.78f, 1f, 1f);
		GUI.color = color2;
		if (GUI.Button(rectCacuBut[10], "c", butstyle[10]))
		{
			CacuNums(-1);
		}
		GUI.Button(rectCacuBut[11], "", butstyle[11]);
		GUI.EndGroup();
	}

	public override void DrawPopup()
	{
		GUI.depth = depth;
		GUISkin gUISkin = GUI.skin;
		GUI.skin = skin;
		Color color = GUI.color;
		GUIStyle gUIStyle = new GUIStyle(GUI.skin.GetStyle("label"));
		gUIStyle.font = butstyle[0].font;
		GUI.BeginGroup(rectWindow, dlgBack);
		GUI.color = Color.black;
		Rect position = new Rect(rectTitle.x + 1f, rectTitle.y + 1f, rectTitle.width, rectTitle.height);
		GUI.Label(position, TextManager.GetStr("ADD TAROS"), gUIStyle);
		Rect position2 = new Rect(rectInfo.x + 1f, rectInfo.y + 1f, rectInfo.width, rectInfo.height);
		GUI.Label(position2, TextManager.GetStr("Amount to Add"), centerLabel);
		Color color2 = new Color(0.78f, 1f, 1f);
		GUI.color = color2;
		GUI.Label(rectTitle, TextManager.GetStr("ADD TAROS"), gUIStyle);
		GUI.Label(rectInfo, TextManager.GetStr("Amount to Add"), centerLabel);
		GUI.DrawTexture(rectTarosIcon, script.TarosIcon);
		DrawStack();
		if (GUI.Button(rectClose, "", close))
		{
			PopupControll.HidePopup(this);
		}
		switch ((ePopupType)popupType)
		{
		case ePopupType.eTrade:
		{
			GUI.color = Color.black;
			Rect position3 = new Rect(rectCacuEnter.x + 1f, rectCacuEnter.y + 1f, rectCacuEnter.width, rectCacuEnter.height);
			GUI.Label(position3, TextManager.GetStr("ADD TO TRADE"));
			Color color3 = new Color(0.78f, 1f, 1f);
			GUI.color = color3;
			if (GUI.Button(rectCacuEnter, TextManager.GetStr("ADD TO TRADE")))
			{
				cnEvent sendevent = new cnEvent(2, 3, 4);
				Logger.Log("iCacuNums " + iCacuNums);
				cnEvent.SendEvent(sendevent, iCacuNums);
				PopupControll.HidePopup(this);
				SoundUtil.ButtonSound();
			}
			break;
		}
		case ePopupType.eVendor:
			if (mInout != eInout.eIn)
			{
			}
			break;
		}
		GUI.EndGroup();
		GUI.skin = gUISkin;
	}
}

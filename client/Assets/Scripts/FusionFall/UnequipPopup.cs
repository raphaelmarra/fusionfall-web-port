using System;
using UnityEngine;

public class UnequipPopup : BagicPopup
{
	public GUISkin skin;

	public Rect rectWindow;

	public Rect rect;

	public Rect rectEquipInfo;

	public Rect rectIcon;

	public Rect rectName;

	public Rect rectLevel;

	public Rect rectComment;

	public Rect rectClose;

	public Rect rectStatus;

	public Rect rectAccuracy;

	public Rect rectPower;

	public Rect rectDefense;

	public Rect rectDodge;

	public Rect rectAccuracyVal;

	public Rect rectPowerVal;

	public Rect rectDefenseVal;

	public Rect rectDodgeVal;

	public Rect rectOneLabel;

	public Rect rectGroupLabel;

	public Rect rectDefenseLabel;

	public Rect rectTimeLabel;

	public Rect rectInfo;

	public Rect rectType;

	public Rect rectRate;

	public Rect rectRarity;

	public Rect rectTrade;

	public Rect rectTypeVal;

	public Rect rectRateVal;

	public Rect rectRarityVal;

	public Rect rectTradeVal;

	public Rect rectTrashBut;

	public Rect rectUnEquipBut;

	public Color colorGreen;

	public Color colorRed;

	public Color colorW;

	private Color colorAcc;

	private Color colorPow;

	private Color colorDef;

	private Color colorDod;

	public GUIStyle window;

	public GUIStyle equipinfo;

	private cnItemDisplayInfo info;

	private GUIStyle close;

	private GUIStyle Trash;

	private GUIStyle centerLabel;

	private GUIStyle rightLabel;

	private GUIStyle leftLabel;

	private GUIStyle redBox;

	private InventoryManagerScript script;

	public Rect rectRent;

	public UnequipPopup()
	{
		ref Rect reference = ref rectWindow;
		reference = new Rect(0f, 0f, 310f, 448f);
		rectWindow = rectWindow;
		ref Rect reference2 = ref rect;
		reference2 = new Rect(0f, 13f, 310f, 435f);
		rect = rect;
		ref Rect reference3 = ref rectEquipInfo;
		reference3 = new Rect(2f, 170f, 305f, 84f);
		rectEquipInfo = rectEquipInfo;
		ref Color reference4 = ref colorGreen;
		reference4 = new Color(0f, 1f, 0f);
		colorGreen = colorGreen;
		ref Color reference5 = ref colorRed;
		reference5 = new Color(0.9f, 0.2f, 0f);
		colorRed = colorRed;
		ref Color reference6 = ref colorW;
		reference6 = new Color(1f, 1f, 1f);
		colorW = colorW;
		base._002Ector();
	}

	private void ValueColor()
	{
		colorAcc = (colorPow = (colorDef = (colorDod = colorW)));
		if (mClickItem.ItemType >= InventoryManagerScript.sItemType.eItemType_Hand || mClickItem.ItemType <= InventoryManagerScript.sItemType.eItemType_Foot)
		{
			cnItemDisplayInfo cnItemDisplayInfo2 = new cnItemDisplayInfo();
			cnItemDisplayInfo2.SetData((int)mClickItem.ItemType, mClickItem.iID, mClickItem.iOpt);
			if (cnItemDisplayInfo2.iPointRat > 0)
			{
				colorAcc = colorGreen;
			}
			else if (cnItemDisplayInfo2.iPointRat < 0)
			{
				colorAcc = colorRed;
			}
			if (cnItemDisplayInfo2.iGroupRat > 0)
			{
				colorPow = colorGreen;
			}
			else if (cnItemDisplayInfo2.iGroupRat < 0)
			{
				colorPow = colorRed;
			}
			if (cnItemDisplayInfo2.iDefenseRat > 0)
			{
				colorDef = colorGreen;
			}
			else if (cnItemDisplayInfo2.iDefenseRat < 0)
			{
				colorDef = colorRed;
			}
		}
	}

	public void ShowPopup(int iUiMode, int iPopupType, eInout inout, Rect Pos, int iDepth, params object[] arrO)
	{
		SoundUtil.Playsound("Open_Screen");
		script = (InventoryManagerScript)arrO[2];
		skin = script.FFGuiSkin;
		mInout = inout;
		redBox = script.redItemBox;
		window = skin.GetStyle("unequipdlg");
		equipinfo = skin.GetStyle("equipinfo");
		close = skin.GetStyle("closebut");
		Trash = skin.GetStyle("trashbut");
		rightLabel = skin.GetStyle("rightLabel");
		centerLabel = skin.GetStyle("centerLabel");
		leftLabel = skin.GetStyle("leftLabel");
		mClickItem = (InventoryManagerScript.PlayerInventoryItem)arrO[0];
		uiMode = iUiMode;
		popupType = iPopupType;
		depth = iDepth;
		info = new cnItemDisplayInfo();
		info.SetData((int)mClickItem.ItemType, mClickItem.iID, mClickItem.iOpt);
		ValueColor();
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
			if (popupType == 8)
			{
				ref Rect reference = ref rectWindow;
				reference = new Rect(610 + num, 60 + num2, 310f, 448f);
			}
			else
			{
				ref Rect reference2 = ref rectWindow;
				reference2 = new Rect(195 + num, 75 + num2, 310f, 448f);
			}
		}
		else
		{
			ref Rect reference3 = ref rectWindow;
			reference3 = new Rect(Pos.x, Pos.y, 310f, 448f);
		}
		ref Rect reference4 = ref rectIcon;
		reference4 = new Rect(16f, 16f, 64f, 64f);
		ref Rect reference5 = ref rectName;
		reference5 = new Rect(82f, 16f, 170f, 40f);
		ref Rect reference6 = ref rectLevel;
		reference6 = new Rect(82f, 50f, 170f, 20f);
		ref Rect reference7 = ref rectComment;
		reference7 = new Rect(12f, 95f, 280f, 40f);
		ref Rect reference8 = ref rectClose;
		reference8 = new Rect(277f, 0f, 32f, 32f);
		ref Rect reference9 = ref rectStatus;
		reference9 = new Rect(5f, 140f, 200f, 20f);
		ref Rect reference10 = ref rectAccuracy;
		reference10 = new Rect(8f, 160f, 130f, 20f);
		ref Rect reference11 = ref rectPower;
		reference11 = new Rect(8f, 180f, 130f, 20f);
		ref Rect reference12 = ref rectDefense;
		reference12 = new Rect(8f, 200f, 130f, 20f);
		ref Rect reference13 = ref rectDodge;
		reference13 = new Rect(8f, 220f, 130f, 20f);
		ref Rect reference14 = ref rectAccuracyVal;
		reference14 = new Rect(150f, 160f, 130f, 20f);
		ref Rect reference15 = ref rectPowerVal;
		reference15 = new Rect(150f, 180f, 130f, 20f);
		ref Rect reference16 = ref rectDefenseVal;
		reference16 = new Rect(150f, 200f, 130f, 20f);
		ref Rect reference17 = ref rectDodgeVal;
		reference17 = new Rect(150f, 220f, 130f, 20f);
		ref Rect reference18 = ref rectTimeLabel;
		reference18 = new Rect(5f, 150f, 300f, 100f);
		ref Rect reference19 = ref rectRent;
		reference19 = new Rect(10f, 138f, 200f, 20f);
		ref Rect reference20 = ref rectInfo;
		reference20 = new Rect(10f, 238f, 200f, 20f);
		ref Rect reference21 = ref rectType;
		reference21 = new Rect(8f, 256f, 130f, 20f);
		ref Rect reference22 = ref rectRate;
		reference22 = new Rect(8f, 276f, 130f, 20f);
		ref Rect reference23 = ref rectRarity;
		reference23 = new Rect(8f, 296f, 130f, 20f);
		ref Rect reference24 = ref rectTrade;
		reference24 = new Rect(8f, 316f, 130f, 20f);
		ref Rect reference25 = ref rectTypeVal;
		reference25 = new Rect(150f, 260f, 130f, 20f);
		ref Rect reference26 = ref rectRateVal;
		reference26 = new Rect(150f, 280f, 130f, 20f);
		ref Rect reference27 = ref rectRarityVal;
		reference27 = new Rect(150f, 300f, 130f, 20f);
		ref Rect reference28 = ref rectTradeVal;
		reference28 = new Rect(150f, 320f, 130f, 20f);
		ref Rect reference29 = ref rectOneLabel;
		reference29 = new Rect(28f, 219f, 80f, 20f);
		ref Rect reference30 = ref rectGroupLabel;
		reference30 = new Rect(110f, 219f, 80f, 20f);
		ref Rect reference31 = ref rectDefenseLabel;
		reference31 = new Rect(192f, 219f, 80f, 20f);
		ref Rect reference32 = ref rectTrashBut;
		reference32 = new Rect(10f, 375f, 32f, 32f);
		ref Rect reference33 = ref rectUnEquipBut;
		reference33 = new Rect(160f, 380f, 130f, 28f);
	}

	private void SendEquip(bool bEquip, int iEquipOpt)
	{
		if (bEquip)
		{
			int num = (int)mClickItem.ItemType;
			if (mClickItem.ItemType == InventoryManagerScript.sItemType.eItemType_Vehicle)
			{
				num = 8;
			}
			if (iEquipOpt > 0)
			{
				num = 7;
			}
			cnEvent sendevent = new cnEvent(2, 3, 1);
			cnEvent.SendEvent(sendevent, 1, mClickItem.SlotID, 0, num, mClickItem);
		}
		else
		{
			cnEvent cnEvent2 = new cnEvent(5, 16, 6);
			cnEvent.SendEvent(cnEvent2, 1, 0);
			int num2 = (int)cnEvent2[0];
			if (num2 > -1)
			{
				cnEvent2 = new cnEvent(2, 3, 1);
				cnEvent.SendEvent(cnEvent2, 0, mClickItem.SlotID, 1, num2, mClickItem);
			}
		}
	}

	private void UpdateBut()
	{
		if (GUI.Button(rectClose, "", close))
		{
			PopupControll.HidePopup(this);
			SoundUtil.ButtonSound();
		}
		if (popupType != 8 && GUI.Button(rectUnEquipBut, TextManager.GetStr("UNEQUIP")))
		{
			SendEquip(bEquip: false, 0);
			PopupControll.HidePopup(this);
			SoundUtil.ButtonSound();
		}
	}

	public override void DrawPopup()
	{
		GUISkin gUISkin = GUI.skin;
		GUI.skin = skin;
		GUIStyle gUIStyle = new GUIStyle(GUI.skin.GetStyle("label"));
		gUIStyle.alignment = TextAnchor.MiddleCenter;
		GUI.depth = depth;
		GUI.BeginGroup(rectWindow, window);
		Color color = GUI.color;
		GUI.color = Color.black;
		Rect position = new Rect(10f, -2f, 100f, 20f);
		GUI.Label(position, TextManager.GetStr("Equipped"));
		GUI.color = color;
		if (mClickItem.ItemType != InventoryManagerScript.sItemType.eItemType_Vehicle)
		{
			GUI.Label(rectEquipInfo, "", equipinfo);
		}
		GUI.BeginGroup(rect);
		if ((mClickItem.ItemType <= InventoryManagerScript.sItemType.eItemType_Back || mClickItem.ItemType == InventoryManagerScript.sItemType.eItemType_Vehicle) && !script.EnableEquip((int)mClickItem.ItemType, mClickItem.iID, mClickItem.iOpt))
		{
			GUI.Label(rectIcon, "", redBox);
		}
		else
		{
			GUI.Label(rectIcon, "", script.FFSlot);
		}
		GUI.DrawTexture(rectIcon, info.Icon);
		if (mClickItem.ItemType <= InventoryManagerScript.sItemType.eItemType_Foot)
		{
			short num = (short)((mClickItem.iOpt >> 16) & 0xFFFF);
			if (localized.combine == eCombine.eUse && num > 0)
			{
				Rect position2 = new Rect(rectIcon.x + 36f, rectIcon.y + 36f, 26f, 26f);
				GUI.Label(position2, "", "combi");
			}
			if (localized.korEnchant == eKorEnchant.eUse && (mClickItem.iOpt & 0xFFFF) > 1)
			{
				int num2 = mClickItem.iOpt & 0xFFFF;
				num2--;
				Rect position3 = new Rect(rectIcon.x, rectIcon.y + 55f, 25f, 12f);
				GUI.Label(position3, "+" + num2, "enchantlevel");
			}
		}
		string text = info.Name;
		if (mClickItem.iTimeLimit > 0)
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0).AddSeconds(mClickItem.iTimeLimit).ToLocalTime();
			if (mClickItem.ItemType != InventoryManagerScript.sItemType.eItemType_Vehicle)
			{
				text = string.Concat(text, "\n" + dateTime);
			}
		}
		else
		{
			Logger.Log("itemtimelimit " + mClickItem.iTimeLimit);
		}
		GUI.Label(rectName, text);
		Color color2 = new Color(1f, 1f, 0f);
		GUI.color = color2;
		GUI.Label(rectLevel, TextManager.GetStr("Level") + " " + info.iLevel);
		Color color3 = new Color(1f, 1f, 1f);
		GUI.color = color3;
		GUI.Label(rectComment, info.Description, leftLabel);
		if (mClickItem.ItemType != InventoryManagerScript.sItemType.eItemType_Vehicle)
		{
			GUI.color = colorAcc;
			GUI.Label(rectOneLabel, info.iPointRat.ToString(), gUIStyle);
			GUI.color = colorPow;
			GUI.Label(rectGroupLabel, info.iGroupRat.ToString(), gUIStyle);
			GUI.color = colorDef;
			GUI.Label(rectDefenseLabel, info.iDefenseRat.ToString(), gUIStyle);
			GUI.color = colorW;
		}
		else if (mClickItem.iTimeLimit > 0)
		{
			GUI.Label(rectRent, TextManager.GetStr("RENTAL PERIOD"));
			DateTime dateTime2 = new DateTime(1970, 1, 1, 0, 0, 0, 0).AddSeconds(mClickItem.iTimeLimit);
			string text2 = "";
			string text3 = "";
			DateTime dt = dateTime2.ToLocalTime();
			text2 = "Expires " + dt.ToString("MMMM d, yyyy");
			text3 = " At " + dt.ToString("hh:mm tt ") + TimeZoneName(dt);
			Rect position4 = rectTimeLabel;
			position4.y -= 10f;
			GUI.Label(position4, text2, new GUIStyle(GUI.skin.GetStyle("ybiglabel")));
			position4 = rectTimeLabel;
			position4.y += 10f;
			GUI.Label(position4, text3, new GUIStyle(GUI.skin.GetStyle("ybiglabel")));
		}
		GUI.Label(rectInfo, TextManager.GetStr("INFO"));
		Color color4 = new Color(0.78f, 1f, 1f);
		GUI.color = color4;
		GUI.Label(rectType, TextManager.GetStr("Type"), rightLabel);
		if (mClickItem.ItemType != InventoryManagerScript.sItemType.eItemType_Vehicle)
		{
			GUI.Label(rectRate, TextManager.GetStr("Range"), rightLabel);
		}
		else
		{
			GUI.Label(rectRate, TextManager.GetStr("Speed"), rightLabel);
		}
		GUI.Label(rectRarity, TextManager.GetStr("Rarity"), rightLabel);
		GUI.Label(rectTrade, TextManager.GetStr("Trade Availability"), rightLabel);
		GUI.color = Color.white;
		GUI.Label(rectTypeVal, info.TypeName, centerLabel);
		if (mClickItem.ItemType == InventoryManagerScript.sItemType.eItemType_Vehicle)
		{
			ItemElement itemElement = (ItemElement)TableContainer.GetTableData(26, 0, info.iID);
			GUI.Label(rectRateVal, itemElement.m_iUp_runSpeed + " Class", centerLabel);
		}
		else if (info.RateOfFire == TextManager.GetStr("N/A"))
		{
			GUI.color = Color.blue;
			GUI.Label(rectRateVal, info.RateOfFire, centerLabel);
			GUI.color = Color.white;
		}
		else
		{
			GUI.Label(rectRateVal, info.RateOfFire, centerLabel);
		}
		GUI.Label(rectRarityVal, info.Rarity, centerLabel);
		if (info.Trade == TextManager.GetStr("Not tradable"))
		{
			GUI.color = Color.red;
			GUI.Label(rectTradeVal, info.Trade, centerLabel);
			GUI.color = Color.white;
		}
		else
		{
			GUI.color = Color.green;
			GUI.Label(rectTradeVal, info.Trade, centerLabel);
			GUI.color = Color.white;
		}
		UpdateBut();
		GUI.EndGroup();
		GUI.EndGroup();
		GUI.skin = gUISkin;
	}
}

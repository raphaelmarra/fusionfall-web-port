using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class EquipPopup : BagicPopup
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated79
	{
		internal EquipPopup _003C80_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated79(EquipPopup parent)
		{
			_003C80_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CValueColor_003Ec__401<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 0 && PII.SlotID == (int)_003C80_003A_003C_003ETHIS_003E.mClickItem.ItemType;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated80
	{
		internal EquipPopup _003C81_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated80(EquipPopup parent)
		{
			_003C81_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CShowPopup_003Ec__404<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 0 && PII.IsEquipped && PII.SlotID == (int)_003C81_003A_003C_003ETHIS_003E.mClickItem.ItemType;
		}

		[CompilerGenerated]
		internal bool _003CShowPopup_003Ec__405<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 0 && PII.IsEquipped && PII.SlotID == 7;
		}

		[CompilerGenerated]
		internal bool _003CShowPopup_003Ec__406<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 0 && PII.IsEquipped && PII.SlotID == (int)_003C81_003A_003C_003ETHIS_003E.mClickItem.ItemType;
		}

		[CompilerGenerated]
		internal bool _003CShowPopup_003Ec__407<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 0 && PII.IsEquipped && PII.SlotID == 7;
		}

		[CompilerGenerated]
		internal bool _003CShowPopup_003Ec__408<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 0 && PII.IsEquipped && PII.SlotID == (int)_003C81_003A_003C_003ETHIS_003E.mClickItem.ItemType;
		}

		[CompilerGenerated]
		internal bool _003CShowPopup_003Ec__411<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 0 && PII.IsEquipped && PII.SlotID == (int)_003C81_003A_003C_003ETHIS_003E.mClickItem.ItemType;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated81
	{
		internal EquipPopup _003C82_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated81(EquipPopup parent)
		{
			_003C82_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated402
	{
		internal int _003C306_003Aslot_003E;

		internal _003C_003Ec__CompilerGenerated80 _003C306_003Ascope81_003E;

		[CompilerGenerated]
		internal bool _003CShowPopup_003Ec__403<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 0 && PII.IsEquipped && PII.SlotID == _003C306_003Aslot_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated409
	{
		internal int _003C307_003Aslot_003E;

		internal _003C_003Ec__CompilerGenerated80 _003C307_003Ascope81_003E;

		[CompilerGenerated]
		internal bool _003CShowPopup_003Ec__410<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 0 && PII.IsEquipped && PII.SlotID == _003C307_003Aslot_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated412
	{
		internal int _003C308_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated81 _003C308_003Ascope82_003E;

		[CompilerGenerated]
		internal bool _003CUpdateBut_003Ec__413<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 8 && PII.SlotID == _003C308_003Ai_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated414
	{
		internal int _003C309_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated81 _003C309_003Ascope82_003E;

		[CompilerGenerated]
		internal bool _003CUpdateBut_003Ec__415<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 17 && PII.BankSlotID == _003C309_003Ai_003E;
		}
	}

	public GUISkin skin;

	public Rect rectWindow;

	public Rect rectPop;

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

	public Rect rectInfo;

	public Rect rectType;

	public Rect rectRate;

	public Rect rectRarity;

	public Rect rectTrade;

	public Rect rectTypeVal;

	public Rect rectRateVal;

	public Rect rectRarityVal;

	public Rect rectTradeVal;

	public Rect rectMoney;

	public Rect rectTrashBut;

	public Rect rectEquipBut;

	public Rect rectWpn1But;

	public Rect rectWpn2But;

	public Rect rectTryonBut;

	public Rect rectBuyBut;

	public Rect rectBankBut;

	public Rect rectOneLabel;

	public Rect rectGroupLabel;

	public Rect rectDefenseLabel;

	public Rect rectTimeLabel;

	public Rect rectTag;

	public Rect rectTagStr;

	public GUIStyle textureTag;

	public Color colorGreen;

	public Color colorRed;

	public Color colorW;

	public Rect rectTryon;

	public Rect rectTryonRender;

	public Rect rectLeftTurn;

	public Rect rectRightTurn;

	public Rect rectTryonClose;

	public Vector2 vecTryonPos;

	private Color colorAcc;

	private Color colorPow;

	private Color colorDef;

	private Color colorDod;

	public GUIStyle window;

	public GUIStyle equipinfo;

	public cnItemDisplayInfo info;

	private GUIStyle close;

	private GUIStyle Trash;

	private GUIStyle centerLabel;

	private GUIStyle rightLabel;

	private GUIStyle leftLabel;

	private GUIStyle rightTurn;

	private GUIStyle leftTurn;

	private GUIStyle tryonback;

	private GUIStyle moneyLabel;

	private GUIStyle redBox;

	public Vector2 vecInvenPos;

	public Vector2 vecClothPos;

	private cnOwnAvatarStatus ownStatue;

	private InventoryManagerScript script;

	private Camera cmOwnAvatar;

	private float fSpeed;

	private bool bTryon;

	public Rect rectRent;

	public EquipPopup()
	{
		ref Rect reference = ref rectWindow;
		reference = new Rect(0f, 0f, 310f, 449f);
		rectWindow = rectWindow;
		ref Rect reference2 = ref rectPop;
		reference2 = new Rect(0f, 14f, 310f, 435f);
		rectPop = rectPop;
		ref Rect reference3 = ref rectEquipInfo;
		reference3 = new Rect(2f, 157f, 305f, 84f);
		rectEquipInfo = rectEquipInfo;
		ref Rect reference4 = ref rectMoney;
		reference4 = new Rect(1f, 348f, 303f, 20f);
		rectMoney = rectMoney;
		ref Rect reference5 = ref rectTag;
		reference5 = new Rect(0f, 2f, 122f, 32f);
		rectTag = rectTag;
		ref Rect reference6 = ref rectTagStr;
		reference6 = new Rect(10f, -2f, 100f, 20f);
		rectTagStr = rectTagStr;
		ref Color reference7 = ref colorGreen;
		reference7 = new Color(0f, 1f, 0f);
		colorGreen = colorGreen;
		ref Color reference8 = ref colorRed;
		reference8 = new Color(0.9f, 0.2f, 0f);
		colorRed = colorRed;
		ref Color reference9 = ref colorW;
		reference9 = new Color(1f, 1f, 1f);
		colorW = colorW;
		ref Vector2 reference10 = ref vecInvenPos;
		reference10 = new Vector2(610f, 60f);
		vecInvenPos = vecInvenPos;
		ref Vector2 reference11 = ref vecClothPos;
		reference11 = new Vector2(200f, 60f);
		vecClothPos = vecClothPos;
		fSpeed = 100f;
	}

	private void ValueColor()
	{
		_ = 227;
		_003C_003Ec__CompilerGenerated79 obj = new _003C_003Ec__CompilerGenerated79(this);
		Color color = obj._003C80_003A_003C_003ETHIS_003E.colorW;
		obj._003C80_003A_003C_003ETHIS_003E.colorDod = color;
		color = color;
		obj._003C80_003A_003C_003ETHIS_003E.colorDef = color;
		color = color;
		obj._003C80_003A_003C_003ETHIS_003E.colorPow = color;
		obj._003C80_003A_003C_003ETHIS_003E.colorAcc = color;
		if ((!obj._003C80_003A_003C_003ETHIS_003E.bSecondPopup || obj._003C80_003A_003C_003ETHIS_003E.mClickItem.ItemType < InventoryManagerScript.sItemType.eItemType_Hand) && obj._003C80_003A_003C_003ETHIS_003E.mClickItem.ItemType > InventoryManagerScript.sItemType.eItemType_Foot)
		{
			return;
		}
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem = null;
		playerInventoryItem = ((!obj._003C80_003A_003C_003ETHIS_003E.bSecondPopup) ? obj._003C80_003A_003C_003ETHIS_003E.script.PlayerInventoryList.Find(obj._003CValueColor_003Ec__401<InventoryManagerScript.PlayerInventoryItem>) : obj._003C80_003A_003C_003ETHIS_003E.script.mClickItem);
		if (playerInventoryItem != null)
		{
			cnItemDisplayInfo cnItemDisplayInfo2 = new cnItemDisplayInfo();
			cnItemDisplayInfo2.SetData((int)obj._003C80_003A_003C_003ETHIS_003E.mClickItem.ItemType, obj._003C80_003A_003C_003ETHIS_003E.mClickItem.iID, obj._003C80_003A_003C_003ETHIS_003E.mClickItem.iOpt);
			cnItemDisplayInfo cnItemDisplayInfo3 = new cnItemDisplayInfo();
			cnItemDisplayInfo3.SetData((int)playerInventoryItem.ItemType, playerInventoryItem.iID, playerInventoryItem.iOpt);
			if (cnItemDisplayInfo2.iPointRat > cnItemDisplayInfo3.iPointRat)
			{
				obj._003C80_003A_003C_003ETHIS_003E.colorAcc = obj._003C80_003A_003C_003ETHIS_003E.colorGreen;
			}
			else if (cnItemDisplayInfo2.iPointRat < cnItemDisplayInfo3.iPointRat)
			{
				obj._003C80_003A_003C_003ETHIS_003E.colorAcc = obj._003C80_003A_003C_003ETHIS_003E.colorRed;
			}
			if (cnItemDisplayInfo2.iGroupRat > cnItemDisplayInfo3.iGroupRat)
			{
				obj._003C80_003A_003C_003ETHIS_003E.colorPow = obj._003C80_003A_003C_003ETHIS_003E.colorGreen;
			}
			else if (cnItemDisplayInfo2.iGroupRat < cnItemDisplayInfo3.iGroupRat)
			{
				obj._003C80_003A_003C_003ETHIS_003E.colorPow = obj._003C80_003A_003C_003ETHIS_003E.colorRed;
			}
			if (cnItemDisplayInfo2.iDefenseRat > cnItemDisplayInfo3.iDefenseRat)
			{
				obj._003C80_003A_003C_003ETHIS_003E.colorDef = obj._003C80_003A_003C_003ETHIS_003E.colorGreen;
			}
			else if (cnItemDisplayInfo2.iDefenseRat < cnItemDisplayInfo3.iDefenseRat)
			{
				obj._003C80_003A_003C_003ETHIS_003E.colorDef = obj._003C80_003A_003C_003ETHIS_003E.colorRed;
			}
			if (cnItemDisplayInfo2.iDodge > cnItemDisplayInfo3.iDodge)
			{
				obj._003C80_003A_003C_003ETHIS_003E.colorDod = obj._003C80_003A_003C_003ETHIS_003E.colorGreen;
			}
			else if (cnItemDisplayInfo2.iDodge < cnItemDisplayInfo3.iDodge)
			{
				obj._003C80_003A_003C_003ETHIS_003E.colorDod = obj._003C80_003A_003C_003ETHIS_003E.colorRed;
			}
		}
		else
		{
			cnItemDisplayInfo cnItemDisplayInfo2 = new cnItemDisplayInfo();
			cnItemDisplayInfo2.SetData((int)obj._003C80_003A_003C_003ETHIS_003E.mClickItem.ItemType, obj._003C80_003A_003C_003ETHIS_003E.mClickItem.iID, obj._003C80_003A_003C_003ETHIS_003E.mClickItem.iOpt);
			if (cnItemDisplayInfo2.iPointRat > 0)
			{
				obj._003C80_003A_003C_003ETHIS_003E.colorAcc = obj._003C80_003A_003C_003ETHIS_003E.colorGreen;
			}
			else if (cnItemDisplayInfo2.iPointRat < 0)
			{
				obj._003C80_003A_003C_003ETHIS_003E.colorAcc = obj._003C80_003A_003C_003ETHIS_003E.colorRed;
			}
			if (cnItemDisplayInfo2.iGroupRat > 0)
			{
				obj._003C80_003A_003C_003ETHIS_003E.colorPow = obj._003C80_003A_003C_003ETHIS_003E.colorGreen;
			}
			else if (cnItemDisplayInfo2.iGroupRat < 0)
			{
				obj._003C80_003A_003C_003ETHIS_003E.colorPow = obj._003C80_003A_003C_003ETHIS_003E.colorRed;
			}
			if (cnItemDisplayInfo2.iDefenseRat > 0)
			{
				obj._003C80_003A_003C_003ETHIS_003E.colorDef = obj._003C80_003A_003C_003ETHIS_003E.colorGreen;
			}
			else if (cnItemDisplayInfo2.iDefenseRat < 0)
			{
				obj._003C80_003A_003C_003ETHIS_003E.colorDef = obj._003C80_003A_003C_003ETHIS_003E.colorRed;
			}
			if (cnItemDisplayInfo2.iDodge > 0)
			{
				obj._003C80_003A_003C_003ETHIS_003E.colorDod = obj._003C80_003A_003C_003ETHIS_003E.colorGreen;
			}
			else if (cnItemDisplayInfo2.iDodge < 0)
			{
				obj._003C80_003A_003C_003ETHIS_003E.colorDod = obj._003C80_003A_003C_003ETHIS_003E.colorRed;
			}
		}
	}

	public void ShowPopup(int iUiMode, int iPopupType, eInout inout, Rect Pos, int iDepth, params object[] arrO)
	{
		_ = 228;
		_003C_003Ec__CompilerGenerated80 obj = new _003C_003Ec__CompilerGenerated80(this);
		SoundUtil.Playsound("Open_Screen");
		obj._003C81_003A_003C_003ETHIS_003E.script = (InventoryManagerScript)arrO[2];
		obj._003C81_003A_003C_003ETHIS_003E.ownStatue = (cnOwnAvatarStatus)arrO[1];
		obj._003C81_003A_003C_003ETHIS_003E.skin = obj._003C81_003A_003C_003ETHIS_003E.script.FFGuiSkin;
		obj._003C81_003A_003C_003ETHIS_003E.mInout = inout;
		obj._003C81_003A_003C_003ETHIS_003E.window = obj._003C81_003A_003C_003ETHIS_003E.skin.GetStyle("equipdlg");
		obj._003C81_003A_003C_003ETHIS_003E.equipinfo = obj._003C81_003A_003C_003ETHIS_003E.skin.GetStyle("equipinfo");
		obj._003C81_003A_003C_003ETHIS_003E.redBox = obj._003C81_003A_003C_003ETHIS_003E.script.redItemBox;
		obj._003C81_003A_003C_003ETHIS_003E.mClickItem = (InventoryManagerScript.PlayerInventoryItem)arrO[0];
		obj._003C81_003A_003C_003ETHIS_003E.close = obj._003C81_003A_003C_003ETHIS_003E.skin.GetStyle("closebut");
		obj._003C81_003A_003C_003ETHIS_003E.Trash = obj._003C81_003A_003C_003ETHIS_003E.skin.GetStyle("trashbut");
		obj._003C81_003A_003C_003ETHIS_003E.rightLabel = obj._003C81_003A_003C_003ETHIS_003E.skin.GetStyle("rightLabel");
		obj._003C81_003A_003C_003ETHIS_003E.centerLabel = obj._003C81_003A_003C_003ETHIS_003E.skin.GetStyle("centerLabel");
		obj._003C81_003A_003C_003ETHIS_003E.leftLabel = obj._003C81_003A_003C_003ETHIS_003E.skin.GetStyle("leftLabel");
		obj._003C81_003A_003C_003ETHIS_003E.textureTag = obj._003C81_003A_003C_003ETHIS_003E.skin.GetStyle("popuptag");
		obj._003C81_003A_003C_003ETHIS_003E.leftTurn = obj._003C81_003A_003C_003ETHIS_003E.skin.GetStyle("leftturn");
		obj._003C81_003A_003C_003ETHIS_003E.rightTurn = obj._003C81_003A_003C_003ETHIS_003E.skin.GetStyle("rightturn");
		obj._003C81_003A_003C_003ETHIS_003E.tryonback = obj._003C81_003A_003C_003ETHIS_003E.skin.GetStyle("tryonback");
		obj._003C81_003A_003C_003ETHIS_003E.moneyLabel = obj._003C81_003A_003C_003ETHIS_003E.skin.GetStyle("moneybar");
		obj._003C81_003A_003C_003ETHIS_003E.uiMode = iUiMode;
		obj._003C81_003A_003C_003ETHIS_003E.popupType = iPopupType;
		obj._003C81_003A_003C_003ETHIS_003E.depth = iDepth;
		obj._003C81_003A_003C_003ETHIS_003E.ValueColor();
		obj._003C81_003A_003C_003ETHIS_003E.info = new cnItemDisplayInfo();
		obj._003C81_003A_003C_003ETHIS_003E.info.SetData((int)obj._003C81_003A_003C_003ETHIS_003E.mClickItem.ItemType, obj._003C81_003A_003C_003ETHIS_003E.mClickItem.iID, obj._003C81_003A_003C_003ETHIS_003E.mClickItem.iOpt);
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
			if (obj._003C81_003A_003C_003ETHIS_003E.mInout == eInout.eIn)
			{
				ref Rect reference = ref obj._003C81_003A_003C_003ETHIS_003E.rectWindow;
				reference = new Rect(obj._003C81_003A_003C_003ETHIS_003E.vecInvenPos.x + (float)num, obj._003C81_003A_003C_003ETHIS_003E.vecInvenPos.y + (float)num2, 310f, 449f);
			}
			else
			{
				ref Rect reference2 = ref obj._003C81_003A_003C_003ETHIS_003E.rectWindow;
				reference2 = new Rect(obj._003C81_003A_003C_003ETHIS_003E.vecClothPos.x + (float)num, obj._003C81_003A_003C_003ETHIS_003E.vecClothPos.y + (float)num2, 310f, 449f);
			}
		}
		else
		{
			ref Rect reference3 = ref obj._003C81_003A_003C_003ETHIS_003E.rectWindow;
			reference3 = new Rect(Pos.x, Pos.y, 310f, 449f);
		}
		ref Rect reference4 = ref obj._003C81_003A_003C_003ETHIS_003E.rectIcon;
		reference4 = new Rect(16f, 16f, 64f, 64f);
		ref Rect reference5 = ref obj._003C81_003A_003C_003ETHIS_003E.rectName;
		reference5 = new Rect(82f, 16f, 170f, 40f);
		ref Rect reference6 = ref obj._003C81_003A_003C_003ETHIS_003E.rectLevel;
		reference6 = new Rect(82f, 50f, 170f, 20f);
		ref Rect reference7 = ref obj._003C81_003A_003C_003ETHIS_003E.rectComment;
		reference7 = new Rect(12f, 95f, 280f, 40f);
		ref Rect reference8 = ref obj._003C81_003A_003C_003ETHIS_003E.rectClose;
		reference8 = new Rect(277f, 0f, 32f, 32f);
		ref Rect reference9 = ref obj._003C81_003A_003C_003ETHIS_003E.rectStatus;
		reference9 = new Rect(5f, 140f, 200f, 20f);
		ref Rect reference10 = ref obj._003C81_003A_003C_003ETHIS_003E.rectAccuracy;
		reference10 = new Rect(8f, 160f, 130f, 20f);
		ref Rect reference11 = ref obj._003C81_003A_003C_003ETHIS_003E.rectPower;
		reference11 = new Rect(8f, 180f, 130f, 20f);
		ref Rect reference12 = ref obj._003C81_003A_003C_003ETHIS_003E.rectDefense;
		reference12 = new Rect(8f, 200f, 130f, 20f);
		ref Rect reference13 = ref obj._003C81_003A_003C_003ETHIS_003E.rectDodge;
		reference13 = new Rect(8f, 220f, 130f, 20f);
		ref Rect reference14 = ref obj._003C81_003A_003C_003ETHIS_003E.rectAccuracyVal;
		reference14 = new Rect(150f, 160f, 130f, 20f);
		ref Rect reference15 = ref obj._003C81_003A_003C_003ETHIS_003E.rectPowerVal;
		reference15 = new Rect(150f, 180f, 130f, 20f);
		ref Rect reference16 = ref obj._003C81_003A_003C_003ETHIS_003E.rectDefenseVal;
		reference16 = new Rect(150f, 200f, 130f, 20f);
		ref Rect reference17 = ref obj._003C81_003A_003C_003ETHIS_003E.rectDodgeVal;
		reference17 = new Rect(150f, 220f, 130f, 20f);
		ref Rect reference18 = ref obj._003C81_003A_003C_003ETHIS_003E.rectOneLabel;
		reference18 = new Rect(28f, 219f, 80f, 20f);
		ref Rect reference19 = ref obj._003C81_003A_003C_003ETHIS_003E.rectGroupLabel;
		reference19 = new Rect(115f, 219f, 80f, 20f);
		ref Rect reference20 = ref obj._003C81_003A_003C_003ETHIS_003E.rectDefenseLabel;
		reference20 = new Rect(207f, 219f, 80f, 20f);
		ref Rect reference21 = ref obj._003C81_003A_003C_003ETHIS_003E.rectTimeLabel;
		reference21 = new Rect(5f, 150f, 300f, 100f);
		ref Rect reference22 = ref obj._003C81_003A_003C_003ETHIS_003E.rectRent;
		reference22 = new Rect(10f, 138f, 200f, 20f);
		ref Rect reference23 = ref obj._003C81_003A_003C_003ETHIS_003E.rectInfo;
		reference23 = new Rect(10f, 238f, 200f, 20f);
		ref Rect reference24 = ref obj._003C81_003A_003C_003ETHIS_003E.rectType;
		reference24 = new Rect(8f, 256f, 130f, 20f);
		ref Rect reference25 = ref obj._003C81_003A_003C_003ETHIS_003E.rectRate;
		reference25 = new Rect(8f, 276f, 130f, 20f);
		ref Rect reference26 = ref obj._003C81_003A_003C_003ETHIS_003E.rectRarity;
		reference26 = new Rect(8f, 296f, 130f, 20f);
		ref Rect reference27 = ref obj._003C81_003A_003C_003ETHIS_003E.rectTrade;
		reference27 = new Rect(8f, 316f, 130f, 20f);
		ref Rect reference28 = ref obj._003C81_003A_003C_003ETHIS_003E.rectTypeVal;
		reference28 = new Rect(150f, 260f, 130f, 20f);
		ref Rect reference29 = ref obj._003C81_003A_003C_003ETHIS_003E.rectRateVal;
		reference29 = new Rect(150f, 280f, 130f, 20f);
		ref Rect reference30 = ref obj._003C81_003A_003C_003ETHIS_003E.rectRarityVal;
		reference30 = new Rect(150f, 300f, 130f, 20f);
		ref Rect reference31 = ref obj._003C81_003A_003C_003ETHIS_003E.rectTradeVal;
		reference31 = new Rect(150f, 320f, 130f, 20f);
		ref Rect reference32 = ref obj._003C81_003A_003C_003ETHIS_003E.rectTrashBut;
		reference32 = new Rect(10f, 375f, 32f, 32f);
		ref Rect reference33 = ref obj._003C81_003A_003C_003ETHIS_003E.rectEquipBut;
		reference33 = new Rect(160f, 380f, 130f, 28f);
		ref Rect reference34 = ref obj._003C81_003A_003C_003ETHIS_003E.rectBankBut;
		reference34 = new Rect(140f, 380f, 150f, 28f);
		ref Rect reference35 = ref obj._003C81_003A_003C_003ETHIS_003E.rectWpn1But;
		reference35 = new Rect(120f, 360f, 170f, 28f);
		ref Rect reference36 = ref obj._003C81_003A_003C_003ETHIS_003E.rectWpn2But;
		reference36 = new Rect(120f, 390f, 170f, 28f);
		ref Rect reference37 = ref obj._003C81_003A_003C_003ETHIS_003E.rectTryonBut;
		reference37 = new Rect(94f, 390f, 100f, 28f);
		ref Rect reference38 = ref obj._003C81_003A_003C_003ETHIS_003E.rectBuyBut;
		reference38 = new Rect(210f, 390f, 85f, 28f);
		ref Vector2 reference39 = ref obj._003C81_003A_003C_003ETHIS_003E.vecTryonPos;
		reference39 = new Vector2(0f, 40f);
		ref Rect reference40 = ref obj._003C81_003A_003C_003ETHIS_003E.rectTryon;
		reference40 = new Rect(0f, 0f, 215f, 375f);
		ref Rect reference41 = ref obj._003C81_003A_003C_003ETHIS_003E.rectTryonRender;
		reference41 = new Rect(0f, 4f, 210f, 375f);
		ref Rect reference42 = ref obj._003C81_003A_003C_003ETHIS_003E.rectLeftTurn;
		reference42 = new Rect(19f, 270f, 43f, 78f);
		ref Rect reference43 = ref obj._003C81_003A_003C_003ETHIS_003E.rectRightTurn;
		reference43 = new Rect(160f, 270f, 43f, 78f);
		ref Rect reference44 = ref obj._003C81_003A_003C_003ETHIS_003E.rectTryonClose;
		reference44 = new Rect(182f, 0f, 32f, 32f);
		ref Rect reference45 = ref obj._003C81_003A_003C_003ETHIS_003E.rectMoney;
		reference45 = new Rect(3f, 348f, 303f, 20f);
		obj._003C81_003A_003C_003ETHIS_003E.fSpeed = 100f;
		if (obj._003C81_003A_003C_003ETHIS_003E.bSecondPopup)
		{
			return;
		}
		if (obj._003C81_003A_003C_003ETHIS_003E.popupType == 3 && obj._003C81_003A_003C_003ETHIS_003E.mInout == eInout.eOut)
		{
			_ = 229;
			_003C_003Ec__CompilerGenerated402 obj2 = new _003C_003Ec__CompilerGenerated402();
			obj2._003C306_003Ascope81_003E = obj;
			obj2._003C306_003Aslot_003E = (int)obj._003C81_003A_003C_003ETHIS_003E.mClickItem.ItemType;
			if (obj2._003C306_003Aslot_003E == 10)
			{
				obj2._003C306_003Aslot_003E = 8;
				cnFirstUseSysManager.CheckCondition(69);
			}
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C81_003A_003C_003ETHIS_003E.script.PlayerInventoryList.Find(obj2._003CShowPopup_003Ec__403<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem != null)
			{
				Rect pos = new Rect(-1f, -1f, 0f, 0f);
				PopupControll.SecondPopup(0, 0, pos, iDepth, eInout.eIn, playerInventoryItem, obj._003C81_003A_003C_003ETHIS_003E.ownStatue, obj._003C81_003A_003C_003ETHIS_003E.script);
			}
		}
		if (obj._003C81_003A_003C_003ETHIS_003E.popupType == 5 && obj._003C81_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 13 && obj._003C81_003A_003C_003ETHIS_003E.mClickItem.ItemType < InventoryManagerScript.sItemType.eItemType_General)
		{
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			if (obj._003C81_003A_003C_003ETHIS_003E.mClickItem.ItemType == InventoryManagerScript.sItemType.eItemType_Hand)
			{
				Rect[] array = new Rect[2]
				{
					new Rect(-1f, -1f, 0f, 0f),
					new Rect(-1f, -1f, 0f, 0f)
				};
				InventoryManagerScript.PlayerInventoryItem playerInventoryItem2 = obj._003C81_003A_003C_003ETHIS_003E.script.PlayerInventoryList.Find(obj._003CShowPopup_003Ec__404<InventoryManagerScript.PlayerInventoryItem>);
				if (playerInventoryItem2 != null)
				{
					num3++;
				}
				InventoryManagerScript.PlayerInventoryItem playerInventoryItem3 = obj._003C81_003A_003C_003ETHIS_003E.script.PlayerInventoryList.Find(obj._003CShowPopup_003Ec__405<InventoryManagerScript.PlayerInventoryItem>);
				if (playerInventoryItem3 != null)
				{
					num3++;
				}
				if (num3 == 2)
				{
					num3 = 1;
					if (Screen.width > InventoryManagerScript.iWidth)
					{
						num4 = (Screen.width - InventoryManagerScript.iWidth) / 2;
					}
					if (Screen.height > InventoryManagerScript.iHeight)
					{
						num5 = (Screen.height - InventoryManagerScript.iHeight) / 2;
					}
					num4 += (InventoryManagerScript.iWidth - 950) / 2;
					ref Rect reference46 = ref obj._003C81_003A_003C_003ETHIS_003E.rectWindow;
					reference46 = new Rect(num4, obj._003C81_003A_003C_003ETHIS_003E.vecInvenPos.y + (float)num5, 310f, 449f);
					ref Rect reference47 = ref array[0];
					reference47 = new Rect(num4 + 320 * num3++, obj._003C81_003A_003C_003ETHIS_003E.vecInvenPos.y + (float)num5, 310f, 449f);
					ref Rect reference48 = ref array[1];
					reference48 = new Rect(num4 + 320 * num3++, obj._003C81_003A_003C_003ETHIS_003E.vecInvenPos.y + (float)num5, 310f, 449f);
				}
				num3 = 0;
				playerInventoryItem2 = obj._003C81_003A_003C_003ETHIS_003E.script.PlayerInventoryList.Find(obj._003CShowPopup_003Ec__406<InventoryManagerScript.PlayerInventoryItem>);
				if (playerInventoryItem2 != null)
				{
					PopupControll.SecondPopup(0, 0, array[num3++], iDepth, eInout.eIn, playerInventoryItem2, obj._003C81_003A_003C_003ETHIS_003E.ownStatue, obj._003C81_003A_003C_003ETHIS_003E.script);
				}
				playerInventoryItem2 = obj._003C81_003A_003C_003ETHIS_003E.script.PlayerInventoryList.Find(obj._003CShowPopup_003Ec__407<InventoryManagerScript.PlayerInventoryItem>);
				if (playerInventoryItem2 != null)
				{
					PopupControll.SecondPopup(0, 0, array[num3++], iDepth, eInout.eIn, playerInventoryItem2, obj._003C81_003A_003C_003ETHIS_003E.ownStatue, obj._003C81_003A_003C_003ETHIS_003E.script);
				}
			}
			else
			{
				InventoryManagerScript.PlayerInventoryItem playerInventoryItem2 = obj._003C81_003A_003C_003ETHIS_003E.script.PlayerInventoryList.Find(obj._003CShowPopup_003Ec__408<InventoryManagerScript.PlayerInventoryItem>);
				if (playerInventoryItem2 != null)
				{
					Rect pos2 = new Rect(-1f, -1f, 0f, 0f);
					PopupControll.SecondPopup(0, 0, pos2, iDepth, eInout.eIn, playerInventoryItem2, obj._003C81_003A_003C_003ETHIS_003E.ownStatue, obj._003C81_003A_003C_003ETHIS_003E.script);
				}
			}
		}
		if (obj._003C81_003A_003C_003ETHIS_003E.popupType == 2 && obj._003C81_003A_003C_003ETHIS_003E.mInout == eInout.eIn)
		{
			_ = 230;
			_003C_003Ec__CompilerGenerated409 obj3 = new _003C_003Ec__CompilerGenerated409();
			obj3._003C307_003Ascope81_003E = obj;
			obj3._003C307_003Aslot_003E = (int)obj._003C81_003A_003C_003ETHIS_003E.mClickItem.ItemType;
			if (obj3._003C307_003Aslot_003E == 10)
			{
				obj3._003C307_003Aslot_003E = 8;
				cnFirstUseSysManager.CheckCondition(69);
			}
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem4 = obj._003C81_003A_003C_003ETHIS_003E.script.PlayerInventoryList.Find(obj3._003CShowPopup_003Ec__410<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem4 != null)
			{
				Rect pos3 = new Rect(-1f, -1f, 0f, 0f);
				PopupControll.SecondPopup(0, 0, pos3, iDepth, eInout.eOut, playerInventoryItem4, obj._003C81_003A_003C_003ETHIS_003E.ownStatue, obj._003C81_003A_003C_003ETHIS_003E.script);
			}
		}
		if (obj._003C81_003A_003C_003ETHIS_003E.popupType == 7)
		{
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem5 = obj._003C81_003A_003C_003ETHIS_003E.script.PlayerInventoryList.Find(obj._003CShowPopup_003Ec__411<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem5 != null && obj._003C81_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 18)
			{
				Rect pos4 = new Rect(-1f, -1f, 0f, 0f);
				PopupControll.SecondPopup(0, 0, pos4, iDepth, eInout.eIn, playerInventoryItem5, obj._003C81_003A_003C_003ETHIS_003E.ownStatue, obj._003C81_003A_003C_003ETHIS_003E.script);
			}
		}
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

	private void SendBank()
	{
		if (mClickItem == null)
		{
			return;
		}
		if (mClickItem.iSlotType == 3)
		{
			cnEvent cnEvent2 = new cnEvent(5, 16, 6);
			cnEvent.SendEvent(cnEvent2, 1, 0);
			int num = (int)cnEvent2[0];
			if (num < 0)
			{
				cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_Ok, null, "", "", "Inventory is full");
				return;
			}
			cnEvent2 = new cnEvent(2, 3, 1);
			Logger.Log("click slot " + mClickItem.SlotID + " inven slot " + num);
			cnEvent.SendEvent(cnEvent2, 3, mClickItem.SlotID, 1, num, mClickItem);
		}
		else
		{
			cnEvent cnEvent3 = new cnEvent(5, 16, 6);
			cnEvent.SendEvent(cnEvent3, 3, 0);
			int num2 = (int)cnEvent3[0];
			if (num2 < 0)
			{
				cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_Ok, null, "", "", "Bank is full!");
				return;
			}
			cnEvent3 = new cnEvent(2, 3, 1);
			Logger.Log("click slot " + mClickItem.SlotID + " bank slot " + num2);
			cnEvent.SendEvent(cnEvent3, 1, mClickItem.SlotID, 3, num2, mClickItem);
		}
	}

	private void SendBuy()
	{
		if (mClickItem == null)
		{
			return;
		}
		if (mClickItem.iSlotType == 9)
		{
			if (mClickItem.ItemType < InventoryManagerScript.sItemType.eItemType_General || mClickItem.ItemType == InventoryManagerScript.sItemType.eItemType_Vehicle)
			{
				cnEvent sendevent = new cnEvent(2, 3, 1);
				cnEvent.SendEvent(sendevent, mClickItem.iID, (int)mClickItem.ItemType, 0, mClickItem.iTimeLimit);
			}
		}
		else if (mClickItem.ItemType < InventoryManagerScript.sItemType.eItemType_General && mClickItem.ItemType == InventoryManagerScript.sItemType.eItemType_Vehicle)
		{
			cnEvent sendevent2 = new cnEvent(2, 3, 3);
			cnEvent.SendEvent(sendevent2, mClickItem.SlotID + 1, mClickItem.iID, (int)mClickItem.ItemType, mClickItem.iOpt, mClickItem.iTimeLimit);
		}
		else
		{
			cnEvent sendevent3 = new cnEvent(2, 3, 3);
			cnEvent.SendEvent(sendevent3, mClickItem.SlotID + 1, mClickItem.iID, (int)mClickItem.ItemType, mClickItem.iOpt, mClickItem.iTimeLimit);
		}
	}

	private void SendDel()
	{
		if (mClickItem != null && mClickItem.iSlotType == 1)
		{
			cnEvent sendevent = new cnEvent(2, 26);
			cnEvent.SendEvent(sendevent, "DeleteItem", mClickItem);
		}
	}

	private void SendSell()
	{
		if (mClickItem != null)
		{
			if (mClickItem.ItemType < InventoryManagerScript.sItemType.eItemType_General)
			{
				cnEvent sendevent = new cnEvent(2, 3, 4);
				cnEvent.SendEvent(sendevent, mClickItem.iID, (int)mClickItem.ItemType, mClickItem.SlotID, 1);
			}
			if (mClickItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
			{
				cnEvent sendevent2 = new cnEvent(2, 3, 4);
				cnEvent.SendEvent(sendevent2, mClickItem.iID, (int)mClickItem.ItemType, mClickItem.SlotID, mClickItem.iOpt);
			}
		}
	}

	private void TryOn()
	{
		sPCStyle style = script.status.GetStyle();
		cnAvatarStatus status = script.status;
		if (OwnAvatar != null)
		{
			UnityEngine.Object.Destroy(OwnAvatar);
			OwnAvatar = null;
		}
		if (OwnAvatar == null)
		{
			OwnAvatar = new GameObject("OwnUserAvatar");
			OwnAvatar.AddComponent(typeof(cnAvatarStatus));
		}
		cnAvatarStatus cnAvatarStatus2 = OwnAvatar.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		cnAvatarStatus2.iEquipSlot[2] = status.iEquipSlot[2];
		cnAvatarStatus2.iEquipSlot[1] = status.iEquipSlot[1];
		cnAvatarStatus2.iEquipSlot[3] = status.iEquipSlot[3];
		cnAvatarStatus2.iEquipSlot[0] = status.iEquipSlot[0];
		cnAvatarStatus2.iEquipSlot[6] = status.iEquipSlot[6];
		cnAvatarStatus2.iEquipSlot[5] = status.iEquipSlot[5];
		cnAvatarStatus2.iEquipSlot[4] = status.iEquipSlot[4];
		if (localized.combine == eCombine.eUse && ((mClickItem.iOpt >> 16) & 0xFFFF) > 0)
		{
			cnAvatarStatus2.iEquipSlot[AvatarUtil.GetItemTypeToSlotNumber((int)mClickItem.ItemType)] = mClickItem.iOpt >> 16;
		}
		else
		{
			cnAvatarStatus2.iEquipSlot[AvatarUtil.GetItemTypeToSlotNumber((int)mClickItem.ItemType)] = mClickItem.iID;
		}
		cnAvatarStatus2.SetLook(style);
		((Component)cnAvatarStatus2.Model).GetComponent<Animation>().wrapMode = WrapMode.Loop;
		Transform transform = OwnAvatar.transform;
		Vector3 position = new Vector3(0f, -2000f, 0f);
		transform.position = position;
		cmOwnAvatar = script.cmTryOn;
		cnSimpleCharRenderCamera cnSimpleCharRenderCamera2 = cmOwnAvatar.GetComponent(typeof(cnSimpleCharRenderCamera)) as cnSimpleCharRenderCamera;
		cnSimpleCharRenderCamera2.Distance = 2.2f;
		cnSimpleCharRenderCamera2.SetAvatar(OwnAvatar.transform);
		cmOwnAvatar.enabled = false;
		ref Rect reference = ref rectWindow;
		reference = new Rect(rectWindow.x - (rectTryon.width - 15f), rectWindow.y, rectWindow.width, rectWindow.height);
		ref Rect reference2 = ref rectTryon;
		reference2 = new Rect(rectWindow.x + rectWindow.width, rectWindow.y + vecTryonPos.y, rectTryon.width, rectTryon.height);
		bTryon = true;
		if (cnAvatarStatus2.iAniStyle == 0)
		{
			((Component)cnAvatarStatus2.Model).GetComponent<Animation>().Play("stand1");
		}
		else if (cnAvatarStatus2.iAniStyle == 1)
		{
			((Component)cnAvatarStatus2.Model).GetComponent<Animation>().Play("stand1");
		}
		else if (cnAvatarStatus2.iAniStyle == 2)
		{
			((Component)cnAvatarStatus2.Model).GetComponent<Animation>().Play("pistolstand1");
		}
		else if (cnAvatarStatus2.iAniStyle == 3)
		{
			((Component)cnAvatarStatus2.Model).GetComponent<Animation>().Play("riflestand1");
		}
		else if (cnAvatarStatus2.iAniStyle == 4)
		{
			((Component)cnAvatarStatus2.Model).GetComponent<Animation>().Play("rocketstand1");
		}
		else
		{
			((Component)cnAvatarStatus2.Model).GetComponent<Animation>().Play("stand1");
		}
	}

	private void UpdateBut()
	{
		_ = 231;
		_003C_003Ec__CompilerGenerated81 obj = new _003C_003Ec__CompilerGenerated81(this);
		if (GUI.Button(obj._003C82_003A_003C_003ETHIS_003E.rectClose, "", obj._003C82_003A_003C_003ETHIS_003E.close))
		{
			PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
			SoundUtil.ButtonSound();
		}
		if (obj._003C82_003A_003C_003ETHIS_003E.bSecondPopup)
		{
			return;
		}
		if (obj._003C82_003A_003C_003ETHIS_003E.popupType == 5)
		{
		}
		if (obj._003C82_003A_003C_003ETHIS_003E.mInout == eInout.eIn && GUI.Button(obj._003C82_003A_003C_003ETHIS_003E.rectTrashBut, "", obj._003C82_003A_003C_003ETHIS_003E.Trash) && (obj._003C82_003A_003C_003ETHIS_003E.uiMode == 0 || obj._003C82_003A_003C_003ETHIS_003E.uiMode == 3 || obj._003C82_003A_003C_003ETHIS_003E.uiMode == 1 || obj._003C82_003A_003C_003ETHIS_003E.uiMode == 2 || obj._003C82_003A_003C_003ETHIS_003E.uiMode == 4 || obj._003C82_003A_003C_003ETHIS_003E.uiMode == 7))
		{
			cnEvent sendevent = new cnEvent(2, 26);
			cnEvent.SendEvent(sendevent, "DeleteItem", obj._003C82_003A_003C_003ETHIS_003E.mClickItem);
			PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
			SoundUtil.ButtonSound();
		}
		if (obj._003C82_003A_003C_003ETHIS_003E.popupType == 2)
		{
			if (obj._003C82_003A_003C_003ETHIS_003E.mClickItem.ItemType == InventoryManagerScript.sItemType.eItemType_Hand)
			{
				if (obj._003C82_003A_003C_003ETHIS_003E.script.EnableEquip((int)obj._003C82_003A_003C_003ETHIS_003E.mClickItem.ItemType, obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iID, obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iOpt))
				{
					if (GUI.Button(obj._003C82_003A_003C_003ETHIS_003E.rectWpn1But, TextManager.GetStr("EQUIP WEAPON") + " 1"))
					{
						obj._003C82_003A_003C_003ETHIS_003E.SendEquip(bEquip: true, 0);
						PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
						SoundUtil.ButtonSound();
					}
					else if (GUI.Button(obj._003C82_003A_003C_003ETHIS_003E.rectWpn2But, TextManager.GetStr("EQUIP WEAPON") + " 2"))
					{
						obj._003C82_003A_003C_003ETHIS_003E.SendEquip(bEquip: true, 1);
						PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
						SoundUtil.ButtonSound();
					}
				}
				else
				{
					bool enabled = GUI.enabled;
					GUI.enabled = false;
					if (GUI.Button(obj._003C82_003A_003C_003ETHIS_003E.rectWpn1But, TextManager.GetStr("EQUIP WEAPON") + " 1") || GUI.Button(obj._003C82_003A_003C_003ETHIS_003E.rectWpn2But, TextManager.GetStr("EQUIP WEAPON") + " 2"))
					{
					}
					GUI.enabled = enabled;
				}
			}
			else if (obj._003C82_003A_003C_003ETHIS_003E.script.EnableEquip((int)obj._003C82_003A_003C_003ETHIS_003E.mClickItem.ItemType, obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iID, obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iOpt))
			{
				if (GUI.Button(obj._003C82_003A_003C_003ETHIS_003E.rectEquipBut, TextManager.GetStr("EQUIP")))
				{
					obj._003C82_003A_003C_003ETHIS_003E.SendEquip(bEquip: true, 0);
					PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
					SoundUtil.ButtonSound();
				}
			}
			else
			{
				bool enabled2 = GUI.enabled;
				GUI.enabled = false;
				if (GUI.Button(obj._003C82_003A_003C_003ETHIS_003E.rectWpn1But, TextManager.GetStr("EQUIP")))
				{
				}
				GUI.enabled = enabled2;
			}
		}
		else if (obj._003C82_003A_003C_003ETHIS_003E.popupType == 1)
		{
			if (obj._003C82_003A_003C_003ETHIS_003E.mInout == eInout.eIn)
			{
				if (GUI.Button(obj._003C82_003A_003C_003ETHIS_003E.rectBankBut, TextManager.GetStr("MOVE TO VAULT")))
				{
					obj._003C82_003A_003C_003ETHIS_003E.SendBank();
					PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
					SoundUtil.ButtonSound();
				}
				return;
			}
			Rect position = obj._003C82_003A_003C_003ETHIS_003E.rectBankBut;
			position.x -= 70f;
			position.width += 70f;
			if (GUI.Button(position, TextManager.GetStr("MOVE TO MY EQUIPMENT")))
			{
				obj._003C82_003A_003C_003ETHIS_003E.SendBank();
				PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
				SoundUtil.ButtonSound();
			}
		}
		else if (obj._003C82_003A_003C_003ETHIS_003E.popupType == 6)
		{
			cnEvent cnEvent2 = new cnEvent(2, 3, 16);
			cnEvent.SendEvent(cnEvent2);
			int num = (int)cnEvent2[0];
			if (obj._003C82_003A_003C_003ETHIS_003E.mInout == eInout.eIn)
			{
				if (num != 0 || !GUI.Button(obj._003C82_003A_003C_003ETHIS_003E.rectEquipBut, TextManager.GetStr("ATTACH")))
				{
					return;
				}
				GameObject manager = GlobalManager.GetManager(11);
				InventoryManagerScript inventoryManagerScript = (InventoryManagerScript)manager.GetComponent(typeof(InventoryManagerScript));
				int num2 = 0;
				cnEvent2 = new cnEvent(1, 1);
				if (obj._003C82_003A_003C_003ETHIS_003E.mClickItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
				{
					cnEvent.SendEvent(cnEvent2, AvatarUtil.ItemTypeToTableType((int)obj._003C82_003A_003C_003ETHIS_003E.mClickItem.ItemType), GeneralItemTableScript.Type.Data, obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iID);
					GeneralItemElement generalItemElement = (GeneralItemElement)cnEvent2[0];
					num2 = generalItemElement.m_iTradeAble;
				}
				else
				{
					cnEvent.SendEvent(cnEvent2, AvatarUtil.ItemTypeToTableType((int)obj._003C82_003A_003C_003ETHIS_003E.mClickItem.ItemType), EquipmentItemTableScript.Type.Data, obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iID);
					ItemElement itemElement = (ItemElement)cnEvent2[0];
					num2 = itemElement.m_iTradeAble;
					if (localized.combine == eCombine.eUse && ((obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iOpt >> 16) & 0xFFFF) > 0)
					{
						num2 = 0;
					}
					if (localized.korEnchant == eKorEnchant.eUse && (obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iOpt & 0xFFFF) > 1)
					{
						num2 = 1;
					}
				}
				if (num2 == 0)
				{
					cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 177, "", "", (string[])null);
				}
				else
				{
					int num3 = 0;
					int num4 = 0;
					List<InventoryManagerScript.PlayerInventoryItem>.Enumerator enumerator = inventoryManagerScript.PlayerInventoryList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							InventoryManagerScript.PlayerInventoryItem current = enumerator.Current;
							if (current.iSlotType == 15)
							{
								num3++;
								num4 += 1 << ((current.BankSlotID + 1) & 0x1F);
							}
						}
					}
					finally
					{
						enumerator.Dispose();
					}
					if (num3 < 4 && obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 1)
					{
						for (int i = 1; i < 5; i++)
						{
							if ((num4 & (1 << i)) == 0)
							{
								Logger.Log("slot num " + (i - 1));
								inventoryManagerScript.AttachMailItem(obj._003C82_003A_003C_003ETHIS_003E.mClickItem, 1, i - 1, bAttach: true);
								break;
							}
						}
					}
				}
				PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
				SoundUtil.ButtonSound();
				return;
			}
			switch (num)
			{
			case 0:
				if (GUI.Button(obj._003C82_003A_003C_003ETHIS_003E.rectEquipBut, TextManager.GetStr("UNATTACH")))
				{
					obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iSlotType = 1;
					obj._003C82_003A_003C_003ETHIS_003E.mClickItem.BankSlotID = 0;
					PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
					SoundUtil.ButtonSound();
				}
				break;
			case 1:
				if (GUI.Button(obj._003C82_003A_003C_003ETHIS_003E.rectEquipBut, TextManager.GetStr("ACCEPT")))
				{
					cnEvent2 = new cnEvent(5, 16, 6);
					cnEvent.SendEvent(cnEvent2, 1, 0);
					int num5 = (int)cnEvent2[0];
					if (num5 >= 0)
					{
						cnEvent2 = new cnEvent(2, 3, 6);
						cnEvent.SendEvent(cnEvent2, obj._003C82_003A_003C_003ETHIS_003E.mClickItem.SlotID, num5, null);
					}
					else
					{
						cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 183, "", "", (string[])null);
					}
					PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
					SoundUtil.ButtonSound();
				}
				break;
			}
		}
		else if (obj._003C82_003A_003C_003ETHIS_003E.popupType == 3)
		{
			if (obj._003C82_003A_003C_003ETHIS_003E.mInout == eInout.eOut)
			{
				if (obj._003C82_003A_003C_003ETHIS_003E.script.EnableTryEquip((int)obj._003C82_003A_003C_003ETHIS_003E.mClickItem.ItemType, obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iID, obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iOpt))
				{
					if (obj._003C82_003A_003C_003ETHIS_003E.mClickItem.ItemType != InventoryManagerScript.sItemType.eItemType_Vehicle && GUI.Button(obj._003C82_003A_003C_003ETHIS_003E.rectTryonBut, TextManager.GetStr("TRY ON")) && !obj._003C82_003A_003C_003ETHIS_003E.bTryon)
					{
						switch ((uint)obj._003C82_003A_003C_003ETHIS_003E.mClickItem.ItemType)
						{
						case 0u:
							SoundUtil.Playsound("Weapon_Equipped");
							break;
						case 1u:
						case 2u:
						case 3u:
						case 4u:
						case 5u:
						case 6u:
							SoundUtil.Playsound("Clothing_Equipped");
							break;
						}
						obj._003C82_003A_003C_003ETHIS_003E.TryOn();
					}
				}
				else
				{
					bool enabled3 = GUI.enabled;
					GUI.enabled = false;
					if (GUI.Button(obj._003C82_003A_003C_003ETHIS_003E.rectTryonBut, TextManager.GetStr("TRY ON")))
					{
					}
					GUI.enabled = enabled3;
				}
				if (GUI.Button(obj._003C82_003A_003C_003ETHIS_003E.rectBuyBut, TextManager.GetStr("BUY")))
				{
					SoundUtil.Playsound("Purchase0" + (UnityEngine.Random.Range(0, 2) + 1));
					obj._003C82_003A_003C_003ETHIS_003E.SendBuy();
					PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
				}
			}
			else if (obj._003C82_003A_003C_003ETHIS_003E.mInout == eInout.eIn && obj._003C82_003A_003C_003ETHIS_003E.mClickItem.ItemType != InventoryManagerScript.sItemType.eItemType_Vehicle && GUI.Button(obj._003C82_003A_003C_003ETHIS_003E.rectEquipBut, TextManager.GetStr("SELL")))
			{
				SoundUtil.MoneySound();
				obj._003C82_003A_003C_003ETHIS_003E.SendSell();
				PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
			}
		}
		else if (obj._003C82_003A_003C_003ETHIS_003E.popupType == 5)
		{
			if (obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 8 || obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 13)
			{
				if (obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iSlotType != 8)
				{
					return;
				}
				Rect position2 = obj._003C82_003A_003C_003ETHIS_003E.rectBankBut;
				position2.x -= 70f;
				position2.width += 70f;
				if (GUI.Button(position2, TextManager.GetStr("REMOVE FROM TRADE")))
				{
					cnEvent cnEvent3 = new cnEvent(5, 16, 6);
					cnEvent.SendEvent(cnEvent3, 1, 0);
					int num6 = (int)cnEvent3[0];
					if (num6 > -1)
					{
						cnEvent3 = new cnEvent(2, 3, 5);
						cnEvent.SendEvent(cnEvent3, (short)obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iID, (short)obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iSlotType, obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iOpt, obj._003C82_003A_003C_003ETHIS_003E.mClickItem.SlotID);
					}
					else
					{
						cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 184, "", "", (string[])null);
					}
					PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
				}
			}
			else
			{
				if (obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 0 || !GUI.Button(obj._003C82_003A_003C_003ETHIS_003E.rectEquipBut, TextManager.GetStr("ADD")))
				{
					return;
				}
				SoundUtil.ButtonSound();
				_ = 232;
				_003C_003Ec__CompilerGenerated412 obj2 = new _003C_003Ec__CompilerGenerated412();
				obj2._003C308_003Ascope82_003E = obj;
				obj2._003C308_003Ai_003E = 0;
				InventoryManagerScript.PlayerInventoryItem playerInventoryItem = null;
				GameObject manager2 = GlobalManager.GetManager(11);
				InventoryManagerScript inventoryManagerScript2 = (InventoryManagerScript)manager2.GetComponent(typeof(InventoryManagerScript));
				obj2._003C308_003Ai_003E = 0;
				while (obj2._003C308_003Ai_003E < 5)
				{
					playerInventoryItem = inventoryManagerScript2.PlayerInventoryList.Find(obj2._003CUpdateBut_003Ec__413<InventoryManagerScript.PlayerInventoryItem>);
					if (playerInventoryItem == null)
					{
						break;
					}
					obj2._003C308_003Ai_003E++;
				}
				cnEvent sendevent2 = new cnEvent(2, 3, 0);
				if (playerInventoryItem == null)
				{
					cnEvent.SendEvent(sendevent2, obj._003C82_003A_003C_003ETHIS_003E.mClickItem.SlotID, obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iID, (int)obj._003C82_003A_003C_003ETHIS_003E.mClickItem.ItemType, 0, obj2._003C308_003Ai_003E);
				}
				PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
			}
		}
		else if (obj._003C82_003A_003C_003ETHIS_003E.popupType == 4)
		{
			if (GUI.Button(obj._003C82_003A_003C_003ETHIS_003E.rectEquipBut, TextManager.GetStr("BUY BACK")))
			{
				SoundUtil.Playsound("Purchase0" + (UnityEngine.Random.Range(0, 2) + 1));
				obj._003C82_003A_003C_003ETHIS_003E.SendBuy();
				PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
			}
		}
		else if (obj._003C82_003A_003C_003ETHIS_003E.popupType == 7)
		{
			if (obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 17)
			{
				Rect position3 = obj._003C82_003A_003C_003ETHIS_003E.rectBankBut;
				position3.x -= 70f;
				position3.width += 70f;
				if (GUI.Button(position3, TextManager.GetStr("REMOVE FROM STORE")))
				{
					cnEvent cnEvent4 = new cnEvent(5, 16, 6);
					cnEvent.SendEvent(cnEvent4, 1, 0);
					int num7 = (int)cnEvent4[0];
					if (num7 > -1)
					{
						cnEvent4 = new cnEvent(2, 3, 3);
						cnEvent.SendEvent(cnEvent4, obj._003C82_003A_003C_003ETHIS_003E.mClickItem.BankSlotID);
					}
					else
					{
						cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 184, "", "", (string[])null);
					}
					PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
				}
			}
			else if (obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 18)
			{
				if (obj._003C82_003A_003C_003ETHIS_003E.mInout == eInout.eOut)
				{
					if (obj._003C82_003A_003C_003ETHIS_003E.script.EnableTryEquip((int)obj._003C82_003A_003C_003ETHIS_003E.mClickItem.ItemType, obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iID, obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iOpt))
					{
						if (obj._003C82_003A_003C_003ETHIS_003E.mClickItem.ItemType != InventoryManagerScript.sItemType.eItemType_Vehicle && GUI.Button(obj._003C82_003A_003C_003ETHIS_003E.rectTryonBut, TextManager.GetStr("TRY ON")) && !obj._003C82_003A_003C_003ETHIS_003E.bTryon)
						{
							switch ((uint)obj._003C82_003A_003C_003ETHIS_003E.mClickItem.ItemType)
							{
							case 0u:
								SoundUtil.Playsound("Weapon_Equipped");
								break;
							case 1u:
							case 2u:
							case 3u:
							case 4u:
							case 5u:
							case 6u:
								SoundUtil.Playsound("Clothing_Equipped");
								break;
							}
							obj._003C82_003A_003C_003ETHIS_003E.TryOn();
						}
					}
					else
					{
						bool enabled4 = GUI.enabled;
						GUI.enabled = false;
						if (GUI.Button(obj._003C82_003A_003C_003ETHIS_003E.rectTryonBut, TextManager.GetStr("TRY ON")))
						{
						}
						GUI.enabled = enabled4;
					}
				}
				if (GUI.Button(obj._003C82_003A_003C_003ETHIS_003E.rectBuyBut, TextManager.GetStr("BUY")))
				{
					cnEvent cnEvent5 = new cnEvent(5, 16, 6);
					cnEvent.SendEvent(cnEvent5, 1, 0);
					int num8 = (int)cnEvent5[0];
					if (num8 > -1)
					{
						cnEvent5 = new cnEvent(2, 3, 4);
						cnEvent.SendEvent(cnEvent5, obj._003C82_003A_003C_003ETHIS_003E.mClickItem.BankSlotID, obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iTaros);
					}
					else
					{
						cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 184, "", "", (string[])null);
					}
					PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
				}
			}
			else
			{
				if (obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iSlotType != 1 || !GUI.Button(obj._003C82_003A_003C_003ETHIS_003E.rectBuyBut, TextManager.GetStr("ADD")))
				{
					return;
				}
				_ = 233;
				_003C_003Ec__CompilerGenerated414 obj3 = new _003C_003Ec__CompilerGenerated414();
				obj3._003C309_003Ascope82_003E = obj;
				obj3._003C309_003Ai_003E = 0;
				InventoryManagerScript.PlayerInventoryItem playerInventoryItem2 = null;
				GameObject manager3 = GlobalManager.GetManager(11);
				InventoryManagerScript inventoryManagerScript3 = (InventoryManagerScript)manager3.GetComponent(typeof(InventoryManagerScript));
				obj3._003C309_003Ai_003E = 0;
				while (obj3._003C309_003Ai_003E < 5)
				{
					playerInventoryItem2 = inventoryManagerScript3.PlayerInventoryList.Find(obj3._003CUpdateBut_003Ec__415<InventoryManagerScript.PlayerInventoryItem>);
					if (playerInventoryItem2 == null)
					{
						break;
					}
					obj3._003C309_003Ai_003E++;
				}
				if (playerInventoryItem2 == null)
				{
					cnEvent sendevent3 = new cnEvent(2, 3, 5);
					cnEvent.SendEvent(sendevent3, obj3._003C309_003Ai_003E, obj._003C82_003A_003C_003ETHIS_003E.mClickItem);
				}
				PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
			}
		}
		else if (obj._003C82_003A_003C_003ETHIS_003E.popupType == 8)
		{
			if (obj._003C82_003A_003C_003ETHIS_003E.mClickItem.ItemType != InventoryManagerScript.sItemType.eItemType_Hand && obj._003C82_003A_003C_003ETHIS_003E.mClickItem.ItemType != InventoryManagerScript.sItemType.eItemType_UpperBody && obj._003C82_003A_003C_003ETHIS_003E.mClickItem.ItemType != InventoryManagerScript.sItemType.eItemType_LowerBody && obj._003C82_003A_003C_003ETHIS_003E.mClickItem.ItemType != InventoryManagerScript.sItemType.eItemType_Foot)
			{
				return;
			}
			GameObject manager4 = GlobalManager.GetManager(11);
			InventoryManagerScript inventoryManagerScript4 = (InventoryManagerScript)manager4.GetComponent(typeof(InventoryManagerScript));
			if (obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 1)
			{
				Rect position4 = new Rect(100f, 360f, 190f, 28f);
				if (GUI.Button(position4, TextManager.GetStr("MOVE TO STYLE SLOT")))
				{
					inventoryManagerScript4.AttachCombiItem(obj._003C82_003A_003C_003ETHIS_003E.mClickItem, 19);
					PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
				}
				Rect position5 = new Rect(100f, 390f, 190f, 28f);
				if (GUI.Button(position5, TextManager.GetStr("MOVE TO STATS SLOT")))
				{
					inventoryManagerScript4.AttachCombiItem(obj._003C82_003A_003C_003ETHIS_003E.mClickItem, 20);
					PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
				}
			}
			else if (obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 19)
			{
				Rect position6 = new Rect(100f, 360f, 190f, 28f);
				if (GUI.Button(position6, TextManager.GetStr("MOVE TO MY STUFF")))
				{
					inventoryManagerScript4.DetachCombiItem(obj._003C82_003A_003C_003ETHIS_003E.mClickItem, 19);
					PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
				}
				Rect position7 = new Rect(100f, 390f, 190f, 28f);
				if (GUI.Button(position7, TextManager.GetStr("MOVE TO STATS SLOT")))
				{
					InventoryManagerScript.PlayerInventoryItem mPlayerInvItem = inventoryManagerScript4.DetachCombiItem(obj._003C82_003A_003C_003ETHIS_003E.mClickItem, 19);
					inventoryManagerScript4.AttachCombiItem(mPlayerInvItem, 20);
					PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
				}
			}
			else if (obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 20)
			{
				Rect position8 = new Rect(100f, 360f, 190f, 28f);
				if (GUI.Button(position8, TextManager.GetStr("MOVE TO MY STUFF")))
				{
					inventoryManagerScript4.DetachCombiItem(obj._003C82_003A_003C_003ETHIS_003E.mClickItem, 20);
					PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
				}
				Rect position9 = new Rect(100f, 390f, 190f, 28f);
				if (GUI.Button(position9, TextManager.GetStr("MOVE TO STYLE SLOT")))
				{
					InventoryManagerScript.PlayerInventoryItem mPlayerInvItem2 = inventoryManagerScript4.DetachCombiItem(obj._003C82_003A_003C_003ETHIS_003E.mClickItem, 20);
					inventoryManagerScript4.AttachCombiItem(mPlayerInvItem2, 19);
					PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
				}
			}
		}
		else if (obj._003C82_003A_003C_003ETHIS_003E.popupType == 9)
		{
			if (obj._003C82_003A_003C_003ETHIS_003E.mClickItem.ItemType != InventoryManagerScript.sItemType.eItemType_Hand && obj._003C82_003A_003C_003ETHIS_003E.mClickItem.ItemType != InventoryManagerScript.sItemType.eItemType_UpperBody && obj._003C82_003A_003C_003ETHIS_003E.mClickItem.ItemType != InventoryManagerScript.sItemType.eItemType_LowerBody && obj._003C82_003A_003C_003ETHIS_003E.mClickItem.ItemType != InventoryManagerScript.sItemType.eItemType_Foot)
			{
				return;
			}
			GameObject manager5 = GlobalManager.GetManager(11);
			InventoryManagerScript inventoryManagerScript5 = (InventoryManagerScript)manager5.GetComponent(typeof(InventoryManagerScript));
			if (obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 1)
			{
				Rect position10 = new Rect(100f, 375f, 190f, 28f);
				if (GUI.Button(position10, TextManager.GetStr("MOVE TO ENCHANT SLOT")))
				{
					inventoryManagerScript5.AttachEnchantItem(obj._003C82_003A_003C_003ETHIS_003E.mClickItem, 21);
					PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
				}
			}
			else if (obj._003C82_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 21)
			{
				Rect position11 = new Rect(100f, 375f, 190f, 28f);
				if (GUI.Button(position11, TextManager.GetStr("MOVE TO MY STUFF")))
				{
					inventoryManagerScript5.DetachEnchantItem(obj._003C82_003A_003C_003ETHIS_003E.mClickItem, 21);
					PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
				}
			}
		}
		else if (obj._003C82_003A_003C_003ETHIS_003E.popupType == 10)
		{
			Rect position12 = new Rect(100f, 375f, 190f, 28f);
			if (GUI.Button(position12, TextManager.GetStr("ENCHANT")))
			{
				cnEvent sendevent4 = new cnEvent(2, 3, 8);
				cnEvent.SendEvent(sendevent4);
				PopupControll.HidePopup(obj._003C82_003A_003C_003ETHIS_003E);
			}
		}
	}

	private void DrawTag()
	{
		Color color = GUI.color;
		if (popupType == 1)
		{
			if (mInout != eInout.eIn)
			{
			}
		}
		else if (popupType == 6)
		{
			if (mInout != eInout.eIn)
			{
			}
		}
		else if (popupType == 3)
		{
			if (mInout == eInout.eOut)
			{
				GUI.Label(rectTag, "", textureTag);
				GUI.color = Color.black;
				GUI.Label(rectTagStr, TextManager.GetStr("For Sale"));
			}
			else if (mInout != eInout.eIn)
			{
			}
		}
		else if (popupType == 5)
		{
			if (mInout == eInout.eOut)
			{
				GUI.Label(rectTag, "", textureTag);
				GUI.color = Color.black;
				GUI.Label(rectTagStr, TextManager.GetStr("Offered"));
			}
		}
		else if (popupType != 4 && popupType == 8)
		{
			if (mClickItem.iSlotType == 19)
			{
				GUI.Label(rectTag, "", textureTag);
				GUI.color = Color.black;
				GUI.Label(rectTagStr, TextManager.GetStr("STYLE"));
			}
			else if (mClickItem.iSlotType == 20)
			{
				GUI.Label(rectTag, "", textureTag);
				GUI.color = Color.black;
				GUI.Label(rectTagStr, TextManager.GetStr("STATS"));
			}
		}
		if (bSecondPopup && popupType == 2)
		{
			if (mInout == eInout.eIn)
			{
				GUI.Label(rectTag, "", textureTag);
				GUI.color = Color.black;
				GUI.Label(rectTagStr, TextManager.GetStr("Equipped"));
			}
			if (mInout == eInout.eOut)
			{
				GUI.Label(rectTag, "", textureTag);
				GUI.color = Color.black;
				GUI.Label(rectTagStr, TextManager.GetStr("Equipped"));
			}
		}
		GUI.color = color;
	}

	private void TryonRender()
	{
		GUI.BeginGroup(rectTryon, tryonback);
		script.RenderTryOn(rectTryonRender);
		if (GUI.Button(rectTryonClose, "", close))
		{
			ref Rect reference = ref rectWindow;
			reference = new Rect(rectWindow.x + (rectTryon.width - 15f), rectWindow.y, rectWindow.width, rectWindow.height);
			bTryon = false;
		}
		if (GUI.RepeatButton(rectLeftTurn, "", rightTurn))
		{
			OwnAvatar.transform.Rotate(0f, Time.smoothDeltaTime * fSpeed, 0f);
		}
		if (GUI.RepeatButton(rectRightTurn, "", leftTurn))
		{
			OwnAvatar.transform.Rotate(0f, Time.smoothDeltaTime * (0f - fSpeed), 0f);
		}
		GUI.EndGroup();
	}

	public override void DrawPopup()
	{
		GUISkin gUISkin = GUI.skin;
		GUI.skin = skin;
		GUI.depth = depth;
		GUIStyle gUIStyle = new GUIStyle(GUI.skin.GetStyle("label"));
		gUIStyle.alignment = TextAnchor.MiddleCenter;
		GUI.BeginGroup(rectWindow);
		DrawTag();
		GUI.BeginGroup(rectPop, window);
		if (mClickItem.ItemType != InventoryManagerScript.sItemType.eItemType_Vehicle)
		{
			GUI.Label(rectEquipInfo, "", equipinfo);
		}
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
				Rect position = new Rect(rectIcon.x + 36f, rectIcon.y + 36f, 26f, 26f);
				GUI.Label(position, "", "combi");
			}
			if (localized.korEnchant == eKorEnchant.eUse && (mClickItem.iOpt & 0xFFFF) > 1)
			{
				int num2 = mClickItem.iOpt & 0xFFFF;
				num2--;
				Rect position2 = new Rect(rectIcon.x, rectIcon.y + 52f, 25f, 12f);
				GUI.Label(position2, "+" + num2, "enchantlevel");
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
		if (popupType == 4)
		{
			Rect position3 = new Rect(rectIcon.left + 5f, rectIcon.top + 5f, 62f, 62f);
			GUI.Label(position3, mClickItem.iOpt.ToString());
		}
		Color color = new Color(1f, 1f, 0f);
		GUI.color = color;
		GUI.Label(rectLevel, TextManager.GetStr("Level") + " " + info.iLevel);
		Color color2 = new Color(1f, 1f, 1f);
		GUI.color = color2;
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
			string text3 = null;
			if (mInout == eInout.eOut && popupType == 3)
			{
				DateTime dateTime3 = dateTime2;
				DateTime dateTime4 = new DateTime(1970, 1, 1, 0, 0, 0, 0);
				TimeSpan timeSpan = dateTime3 - dateTime4;
				if (timeSpan.Days > 0)
				{
					text2 = timeSpan.Days + TextManager.GetStr(" DAYS ");
				}
				if (timeSpan.Hours > 0)
				{
					text2 = string.Concat(text2, timeSpan.Hours + TextManager.GetStr(" HOURS "));
				}
				if (timeSpan.Minutes > 0)
				{
					text2 = string.Concat(text2, timeSpan.Minutes + TextManager.GetStr(" MINUTES "));
				}
				if (timeSpan.Seconds > 0)
				{
					text2 = string.Concat(text2, timeSpan.Seconds + TextManager.GetStr(" SECONDS"));
				}
				text2 += TextManager.GetStr("\nFrom time of purchase");
			}
			else
			{
				DateTime dt = dateTime2.ToLocalTime();
				text2 = "Expires " + dt.ToString("MMMM d, yyyy");
				text3 = " At " + dt.ToString("hh:mm tt ") + TimeZoneName(dt);
			}
			if (text3 != null)
			{
				Rect position4 = rectTimeLabel;
				position4.y -= 10f;
				GUI.Label(position4, text2, new GUIStyle(GUI.skin.GetStyle("ybiglabel")));
				position4 = rectTimeLabel;
				position4.y += 10f;
				GUI.Label(position4, text3, new GUIStyle(GUI.skin.GetStyle("ybiglabel")));
			}
			else
			{
				GUI.Label(rectTimeLabel, text2, new GUIStyle(GUI.skin.GetStyle("ybiglabel")));
			}
		}
		GUI.Label(rectInfo, TextManager.GetStr("INFO"));
		Color color3 = new Color(0.78f, 1f, 1f);
		GUI.color = color3;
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
		if (popupType == 3)
		{
			float minWidth;
			float maxWidth;
			if (mInout == eInout.eOut)
			{
				moneyLabel.CalcMinMaxWidth(new GUIContent(info.iItemPrice.ToString()), out minWidth, out maxWidth);
				GUI.Label(rectMoney, info.iItemPrice.ToString(), moneyLabel);
				Rect position5 = new Rect(rectMoney.x + (float)((int)rectMoney.width / 2 + (int)maxWidth / 2) + 5f, rectMoney.y - 5f, 32f, 32f);
				GUI.DrawTexture(position5, script.TarosIcon);
				rectPrice.x = 20f + rectMoney.x;
				rectTaros.x = 205f + rectMoney.x;
				float y = rectMoney.y;
				rectPrice.y = y;
				rectTaros.y = y;
				Color color4 = new Color(0f, 0.22f, 0.44f);
				GUI.color = color4;
				GUI.Label(rectPrice, TextManager.GetStr("price:"));
				GUI.Label(rectTaros, TextManager.GetStr("taros"));
				GUI.color = Color.white;
			}
			else if (mInout == eInout.eIn && mClickItem.ItemType != InventoryManagerScript.sItemType.eItemType_Vehicle)
			{
				if (bSecondPopup)
				{
					moneyLabel.CalcMinMaxWidth(new GUIContent(info.iItemPrice.ToString()), out minWidth, out maxWidth);
					GUI.Label(rectMoney, info.iItemPrice.ToString(), moneyLabel);
					Rect position6 = new Rect(rectMoney.x + (float)((int)rectMoney.width / 2 + (int)maxWidth / 2) + 5f, rectMoney.y - 5f, 32f, 32f);
					GUI.DrawTexture(position6, script.TarosIcon);
					rectPrice.x = 20f + rectMoney.x;
					rectTaros.x = 205f + rectMoney.x;
					float y = rectMoney.y;
					rectPrice.y = y;
					rectTaros.y = y;
					Color color5 = new Color(0f, 0.22f, 0.44f);
					GUI.color = color5;
					GUI.Label(rectPrice, TextManager.GetStr("price:"));
					GUI.Label(rectTaros, TextManager.GetStr("taros"));
					GUI.color = Color.white;
				}
				else
				{
					moneyLabel.CalcMinMaxWidth(new GUIContent(info.iItemSelePrice.ToString()), out minWidth, out maxWidth);
					GUI.Label(rectMoney, info.iItemSelePrice.ToString(), moneyLabel);
					Rect position7 = new Rect(rectMoney.x + (float)((int)rectMoney.width / 2 + (int)maxWidth / 2) + 5f, rectMoney.y - 5f, 32f, 32f);
					GUI.DrawTexture(position7, script.TarosIcon);
					rectPrice.x = 20f + rectMoney.x;
					rectTaros.x = 205f + rectMoney.x;
					float y = rectMoney.y;
					rectPrice.y = y;
					rectTaros.y = y;
					Color color6 = new Color(0f, 0.22f, 0.44f);
					GUI.color = color6;
					GUI.Label(rectPrice, TextManager.GetStr("price:"));
					GUI.Label(rectTaros, TextManager.GetStr("taros"));
					GUI.color = Color.white;
				}
			}
		}
		else if (popupType == 5)
		{
			moneyLabel.CalcMinMaxWidth(new GUIContent(info.iItemPrice.ToString()), out var minWidth2, out var maxWidth2);
			GUI.Label(rectMoney, info.iItemPrice.ToString(), moneyLabel);
			Rect position8 = new Rect(rectMoney.x + (float)((int)rectMoney.width / 2 + (int)maxWidth2 / 2) + 5f, rectMoney.y - 5f, 32f, 32f);
			GUI.DrawTexture(position8, script.TarosIcon);
			if (mInout == eInout.eOut)
			{
				if (mClickItem.ItemType != InventoryManagerScript.sItemType.eItemType_Vehicle)
				{
					Logger.Log("mClickItem.ItemType != (int)eItemType.eItemType_Vehicle");
					moneyLabel.CalcMinMaxWidth(new GUIContent(info.iItemPrice.ToString()), out minWidth2, out maxWidth2);
					GUI.Label(rectMoney, info.iItemPrice.ToString(), moneyLabel);
					Rect position9 = new Rect(rectMoney.x + (float)((int)rectMoney.width / 2 + (int)maxWidth2 / 2) + 5f, rectMoney.y + 2f, 32f, 32f);
					GUI.DrawTexture(position9, script.TarosIcon);
					rectPrice.x = 20f + rectMoney.x;
					rectTaros.x = 205f + rectMoney.x;
					float y = rectMoney.y;
					rectPrice.y = y;
					rectTaros.y = y;
					Color color7 = new Color(0f, 0.22f, 0.44f);
					GUI.color = color7;
					GUI.Label(rectPrice, TextManager.GetStr("price:"));
					GUI.Label(rectTaros, TextManager.GetStr("taros"));
					GUI.color = Color.white;
				}
			}
			else if (mInout == eInout.eIn)
			{
				moneyLabel.CalcMinMaxWidth(new GUIContent(info.iItemPrice.ToString()), out minWidth2, out maxWidth2);
				GUI.Label(rectMoney, info.iItemPrice.ToString(), moneyLabel);
				Rect position10 = new Rect(rectMoney.x + (float)((int)rectMoney.width / 2 + (int)maxWidth2 / 2) + 5f, rectMoney.y - 5f, 32f, 32f);
				GUI.DrawTexture(position10, script.TarosIcon);
				rectPrice.x = 20f + rectMoney.x;
				rectTaros.x = 205f + rectMoney.x;
				float y = rectMoney.y;
				rectPrice.y = y;
				rectTaros.y = y;
				Color color8 = new Color(0f, 0.22f, 0.44f);
				GUI.color = color8;
				GUI.Label(rectPrice, TextManager.GetStr("price:"));
				GUI.Label(rectTaros, TextManager.GetStr("taros"));
				GUI.color = Color.white;
			}
		}
		else if (bSecondPopup && mClickItem.ItemType != InventoryManagerScript.sItemType.eItemType_Vehicle)
		{
			moneyLabel.CalcMinMaxWidth(new GUIContent(info.iItemPrice.ToString()), out var _, out var maxWidth3);
			GUI.Label(rectMoney, info.iItemPrice.ToString(), moneyLabel);
			Rect position11 = new Rect(rectMoney.x + (float)((int)rectMoney.width / 2 + (int)maxWidth3 / 2) + 5f, rectMoney.y - 5f, 32f, 32f);
			GUI.DrawTexture(position11, script.TarosIcon);
			rectPrice.x = 20f + rectMoney.x;
			rectTaros.x = 205f + rectMoney.x;
			float y = rectMoney.y;
			rectPrice.y = y;
			rectTaros.y = y;
			Color color9 = new Color(0f, 0.22f, 0.44f);
			GUI.color = color9;
			GUI.Label(rectPrice, TextManager.GetStr("price:"));
			GUI.Label(rectTaros, TextManager.GetStr("taros"));
			GUI.color = Color.white;
		}
		UpdateBut();
		GUI.EndGroup();
		GUI.EndGroup();
		if (bTryon)
		{
			TryonRender();
		}
		GUI.skin = gUISkin;
	}
}

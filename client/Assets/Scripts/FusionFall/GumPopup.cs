using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class GumPopup : BagicPopup
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated78
	{
		internal GumPopup _003C79_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated78(GumPopup parent)
		{
			_003C79_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated395
	{
		internal int _003C303_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated78 _003C303_003Ascope79_003E;

		[CompilerGenerated]
		internal bool _003CDrawStack_003Ec__396<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 8 && PII.SlotID == _003C303_003Ai_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated397
	{
		internal int _003C304_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated78 _003C304_003Ascope79_003E;

		[CompilerGenerated]
		internal bool _003CDrawStack_003Ec__398<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 17 && PII.BankSlotID == _003C304_003Ai_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated399
	{
		internal int _003C305_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated78 _003C305_003Ascope79_003E;

		[CompilerGenerated]
		internal bool _003CDrawStack_003Ec__400<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 17 && PII.BankSlotID == _003C305_003Ai_003E;
		}
	}

	private Rect rectWindow;

	private GUIStyle dlgBack;

	private Texture itemIcon;

	private GUISkin skin;

	private GUIStyle close;

	private GUIStyle centerLabel;

	private GUIStyle rightLabel;

	public Rect rectIcon;

	public Rect rectName;

	public Rect rectLevel;

	public Rect rectComment;

	public Rect rectClose;

	private bool bDrawStack;

	public Vector2 vecInPos;

	public Vector2 vecOutPos;

	public Rect rectTrashBut;

	private bool bFirst;

	private GUIStyle Trash;

	private bool bStoreUP;

	private InventoryManagerScript.PlayerInventoryItem StoreItem;

	private int StoreItemNums;

	private int StoreSlot;

	public Rect[] rectNanoIcon;

	public Rect[] rectNanoGumBut;

	private Texture[] nanoIcon;

	private cnItemDisplayInfo info;

	private GUIStyle nanoBoxStyle;

	private cnOwnAvatarStatus ownStatus;

	public Rect[] rectCacuBut;

	public Rect rectValueType;

	public Rect rectCacuWindow;

	public Rect rectCacuValRect;

	public Rect rectCacuEnter;

	public Rect rectUnRegEnter;

	private GUIStyle cacuTexture;

	private GUIStyle[] butstyle;

	private long iMaxNums;

	private long iCacuNums;

	public GumPopup()
	{
		ref Rect reference = ref rectWindow;
		reference = new Rect(0f, 0f, 310f, 355f);
		rectWindow = rectWindow;
		bFirst = true;
		rectNanoIcon = new Rect[3];
		rectNanoGumBut = new Rect[3];
		nanoIcon = new Texture[3];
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
		ref Rect reference5 = ref rectUnRegEnter;
		reference5 = new Rect(59f, 301f, 190f, 25f);
		rectUnRegEnter = rectUnRegEnter;
		butstyle = new GUIStyle[12];
	}

	private void InitGum(object[] arrO)
	{
		bDrawStack = false;
		nanoIcon[0] = null;
		nanoIcon[1] = null;
		nanoIcon[2] = null;
		ref Rect reference = ref rectNanoIcon[0];
		reference = new Rect(33f, 160f, 62f, 62f);
		ref Rect reference2 = ref rectNanoIcon[1];
		reference2 = new Rect(125f, 160f, 62f, 62f);
		ref Rect reference3 = ref rectNanoIcon[2];
		reference3 = new Rect(215f, 160f, 62f, 62f);
		ref Rect reference4 = ref rectNanoGumBut[0];
		reference4 = new Rect(31f, 232f, 66f, 25f);
		ref Rect reference5 = ref rectNanoGumBut[1];
		reference5 = new Rect(125f, 232f, 66f, 25f);
		ref Rect reference6 = ref rectNanoGumBut[2];
		reference6 = new Rect(215f, 232f, 66f, 25f);
		ownStatus = (cnOwnAvatarStatus)arrO[1];
		for (int i = 0; i < 3; i++)
		{
			if (ownStatus.iNanoSlot[i] > 0)
			{
				nanoIcon[i] = AvatarUtil.GetIconTexture(AvatarUtil.GetEquipIconElement(19, ownStatus.iNanoSlot[i], 0));
			}
			else
			{
				nanoIcon[i] = null;
			}
		}
	}

	private void InitStack(object[] arrO)
	{
		bDrawStack = true;
		iMaxNums = (iCacuNums = 0L);
		ref Rect reference = ref rectCacuWindow;
		reference = new Rect(87f, 162f, 136f, 109f);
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
		InventoryManagerScript inventoryManagerScript = (InventoryManagerScript)arrO[2];
		mInout = inout;
		skin = inventoryManagerScript.FFGuiSkin;
		dlgBack = skin.GetStyle("gumdlg");
		close = skin.GetStyle("closebut");
		centerLabel = skin.GetStyle("centerLabel");
		rightLabel = skin.GetStyle("rightLabel");
		nanoBoxStyle = skin.GetStyle("slotbox");
		Trash = skin.GetStyle("trashbut");
		ref Rect reference = ref rectIcon;
		reference = new Rect(16f, 16f, 64f, 64f);
		ref Rect reference2 = ref rectName;
		reference2 = new Rect(82f, 16f, 170f, 40f);
		ref Rect reference3 = ref rectLevel;
		reference3 = new Rect(82f, 50f, 170f, 20f);
		ref Rect reference4 = ref rectComment;
		reference4 = new Rect(12f, 95f, 280f, 40f);
		ref Vector2 reference5 = ref vecInPos;
		reference5 = new Vector2(610f, 90f);
		ref Vector2 reference6 = ref vecOutPos;
		reference6 = new Vector2(200f, 90f);
		ref Rect reference7 = ref rectTrashBut;
		reference7 = new Rect(10f, 302f, 32f, 32f);
		uiMode = iUiMode;
		popupType = iPopupType;
		depth = iDepth;
		mClickItem = (InventoryManagerScript.PlayerInventoryItem)arrO[0];
		info = new cnItemDisplayInfo();
		info.SetData((int)mClickItem.ItemType, mClickItem.iID, 1);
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
				ref Rect reference8 = ref rectWindow;
				reference8 = new Rect(vecInPos.x + (float)num, vecInPos.y + (float)num2, rectWindow.width, rectWindow.height);
			}
			else
			{
				ref Rect reference9 = ref rectWindow;
				reference9 = new Rect(vecOutPos.x + (float)num, vecOutPos.y + (float)num2, rectWindow.width, rectWindow.height);
			}
		}
		else
		{
			ref Rect reference10 = ref rectWindow;
			reference10 = new Rect(Pos.x, Pos.y, rectWindow.width, rectWindow.height);
		}
		ref Rect reference11 = ref rectClose;
		reference11 = new Rect(277f, 0f, 32f, 32f);
		switch (iPopupType)
		{
		case 2:
		{
			cnEvent cnEvent3 = new cnEvent(1, 1);
			cnEvent.SendEvent(cnEvent3, 27, 0, mClickItem.iID);
			GeneralItemElement generalItemElement2 = (GeneralItemElement)cnEvent3[0];
			if (generalItemElement2.m_iItemType == 3)
			{
				Logger.Log("iPop eEquip gum");
				InitGum(arrO);
			}
			else
			{
				Logger.Log("iPop eEquip");
				InitStack(arrO);
			}
			break;
		}
		case 1:
		case 8:
			InitStack(arrO);
			iCacuNums = 0L;
			iMaxNums = mClickItem.iOpt;
			break;
		case 6:
			InitStack(arrO);
			iCacuNums = 0L;
			iMaxNums = mClickItem.iOpt;
			if (inout == eInout.eOut)
			{
				iCacuNums = iMaxNums;
			}
			break;
		default:
			InitStack(arrO);
			if (popupType == 3)
			{
				if (inout == eInout.eIn)
				{
					iMaxNums = mClickItem.iOpt;
				}
				else
				{
					ownStatus = (cnOwnAvatarStatus)arrO[1];
					iMaxNums = info.iStackNumber;
					cnEvent cnEvent2 = new cnEvent(1, 1);
					cnEvent.SendEvent(cnEvent2, 27, 0, mClickItem.iID);
					GeneralItemElement generalItemElement = (GeneralItemElement)cnEvent2[0];
					if (generalItemElement.m_iItemType == 2)
					{
						if (generalItemElement.m_iItemNumber == 3)
						{
							iMaxNums -= inventoryManagerScript.ownstatus.iBatteryWpn;
						}
						else if (generalItemElement.m_iItemNumber == 4)
						{
							iMaxNums -= inventoryManagerScript.ownstatus.iBatteryNano;
						}
					}
					if (iMaxNums > ownStatus.iTaros / info.iItemPrice)
					{
						iMaxNums = ownStatus.iTaros / info.iItemPrice;
					}
				}
			}
			if (popupType == 5)
			{
				iMaxNums = mClickItem.iOpt;
				if (mInout == eInout.eOut)
				{
					iCacuNums = iMaxNums;
				}
			}
			if (popupType != 7)
			{
				break;
			}
			iMaxNums = 0L;
			if (mClickItem.iSlotType == 1)
			{
				if (mClickItem.ItemType < InventoryManagerScript.sItemType.eItemType_General)
				{
					bStoreUP = true;
					iMaxNums = 999999999L;
					StoreItemNums = 1;
				}
				else if (mClickItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
				{
					bStoreUP = false;
					iMaxNums = mClickItem.iOpt;
					StoreItemNums = 0;
				}
				else if (mClickItem.ItemType < InventoryManagerScript.sItemType.eItemType_Chest)
				{
					bStoreUP = true;
					iMaxNums = 999999999L;
					StoreItemNums = 1;
				}
				StoreItem = null;
				StoreSlot = 0;
			}
			else if (mClickItem.iSlotType == 17)
			{
				bStoreUP = true;
				iMaxNums = mClickItem.iOpt;
			}
			else if (mClickItem.iSlotType == 18)
			{
				bStoreUP = false;
				iMaxNums = mClickItem.iOpt;
			}
			break;
		}
		bFirst = true;
		Logger.Log(" stack Max " + iMaxNums + " " + mClickItem.iOpt + info.Name);
	}

	private void CacuNums(int i)
	{
		if (i == -1)
		{
			iCacuNums = 0L;
			return;
		}
		if (bFirst)
		{
			iCacuNums = 0L;
			bFirst = false;
		}
		iCacuNums *= 10L;
		iCacuNums += i;
		if (iCacuNums > iMaxNums)
		{
			iCacuNums = iMaxNums;
		}
	}

	private void SendUse(int iUseOpt, int iNanoSlot)
	{
		Logger.Log("SendUse slot " + mClickItem.SlotID);
		cnEvent sendevent = new cnEvent(2, 3, 2);
		cnEvent.SendEvent(sendevent, mClickItem.SlotID, iUseOpt, iNanoSlot);
	}

	private bool EnableGum(int i)
	{
		cnEvent cnEvent2 = new cnEvent(1, 1);
		cnEvent.SendEvent(cnEvent2, 27, 0, mClickItem.iID);
		GeneralItemElement generalItemElement = (GeneralItemElement)cnEvent2[0];
		cnEvent2 = new cnEvent(1, 1);
		cnEvent.SendEvent(cnEvent2, 9, 0, ownStatus.iNanoSlot[i]);
		NanoElement nanoElement = (NanoElement)cnEvent2[0];
		if (generalItemElement.m_iStimPackAttri == 4 || generalItemElement.m_iStimPackAttri == nanoElement.m_iStyle + 1)
		{
			return true;
		}
		return false;
	}

	private void DrawNanogum()
	{
		for (int i = 0; i < 3; i++)
		{
			GUI.Label(rectNanoIcon[i], "", nanoBoxStyle);
			if (nanoIcon[i] != null)
			{
				GUI.DrawTexture(rectNanoIcon[i], nanoIcon[i]);
			}
		}
		for (int j = 0; j < 3; j++)
		{
			if (!(nanoIcon[j] != null))
			{
				continue;
			}
			if (EnableGum(j))
			{
				if (GUI.Button(rectNanoGumBut[j], TextManager.GetStr("GIVE")))
				{
					cnEvent cnEvent2 = new cnEvent(5, 16, 0);
					cnEvent.SendEvent(cnEvent2, 1, 0, mClickItem.SlotID);
					OCSlotEntity oCSlotEntity = (OCSlotEntity)cnEvent2[0];
					cnEvent2 = new cnEvent(1, 1);
					cnEvent.SendEvent(cnEvent2, 27, 0, oCSlotEntity.Item.iItemTableID);
					GeneralItemElement generalItemElement = (GeneralItemElement)cnEvent2[0];
					SendUse(generalItemElement.m_iStimPackAttri, j);
					PopupControll.HidePopup(this);
					SoundUtil.ButtonSound();
				}
			}
			else
			{
				Color color = new Color(1f, 1f, 1f, 0.3f);
				GUI.color = color;
				GUI.Button(rectNanoGumBut[j], TextManager.GetStr("GIVE"));
				GUI.color = Color.white;
			}
		}
		ePopupType ePopupType2 = (ePopupType)popupType;
		if (ePopupType2 == ePopupType.eEquip && GUI.Button(rectCacuEnter, TextManager.GetStr("DELETE"), skin.GetStyle("RedButton")) && uiMode == 0)
		{
			cnEvent sendevent = new cnEvent(2, 26);
			cnEvent.SendEvent(sendevent, "DeleteItem", mClickItem);
			PopupControll.HidePopup(this);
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
			if (mClickItem.ItemType < InventoryManagerScript.sItemType.eItemType_General)
			{
				cnEvent sendevent = new cnEvent(2, 3, 1);
				cnEvent.SendEvent(sendevent, mClickItem.iID, (int)mClickItem.ItemType, 0, mClickItem.iTimeLimit);
			}
			else if (iCacuNums > 0)
			{
				cnEvent sendevent2 = new cnEvent(2, 3, 1);
				cnEvent.SendEvent(sendevent2, mClickItem.iID, (int)mClickItem.ItemType, (int)iCacuNums, mClickItem.iTimeLimit);
			}
		}
		else if (mClickItem.ItemType < InventoryManagerScript.sItemType.eItemType_General && mClickItem.ItemType == InventoryManagerScript.sItemType.eItemType_Vehicle)
		{
			cnEvent sendevent3 = new cnEvent(2, 3, 3);
			cnEvent.SendEvent(sendevent3, mClickItem.SlotID, mClickItem.iID, (int)mClickItem.ItemType, mClickItem.iTimeLimit, mClickItem.iTimeLimit);
		}
		else
		{
			cnEvent sendevent4 = new cnEvent(2, 3, 3);
			cnEvent.SendEvent(sendevent4, mClickItem.SlotID, mClickItem.iID, (int)mClickItem.ItemType, mClickItem.iOpt, mClickItem.iTimeLimit);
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
			else if (iCacuNums > 0)
			{
				cnEvent sendevent2 = new cnEvent(2, 3, 4);
				cnEvent.SendEvent(sendevent2, mClickItem.iID, (int)mClickItem.ItemType, mClickItem.SlotID, (int)iCacuNums);
			}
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

	private void DrawStack()
	{
		_ = 223;
		_003C_003Ec__CompilerGenerated78 obj = new _003C_003Ec__CompilerGenerated78(this);
		bool enabled = GUI.enabled;
		GUIStyle gUIStyle = new GUIStyle(obj._003C79_003A_003C_003ETHIS_003E.skin.GetStyle("label"));
		gUIStyle.alignment = TextAnchor.MiddleRight;
		if (obj._003C79_003A_003C_003ETHIS_003E.popupType == 7)
		{
			if (obj._003C79_003A_003C_003ETHIS_003E.bStoreUP)
			{
				GUI.Label(obj._003C79_003A_003C_003ETHIS_003E.rectValueType, TextManager.GetStr("Amount Taros"), obj._003C79_003A_003C_003ETHIS_003E.centerLabel);
			}
			else
			{
				GUI.Label(obj._003C79_003A_003C_003ETHIS_003E.rectValueType, TextManager.GetStr("Amount"), obj._003C79_003A_003C_003ETHIS_003E.centerLabel);
			}
		}
		else
		{
			GUI.Label(obj._003C79_003A_003C_003ETHIS_003E.rectValueType, TextManager.GetStr("Amount"), obj._003C79_003A_003C_003ETHIS_003E.centerLabel);
		}
		if (obj._003C79_003A_003C_003ETHIS_003E.popupType == 2 || (obj._003C79_003A_003C_003ETHIS_003E.popupType == 5 && obj._003C79_003A_003C_003ETHIS_003E.mInout == eInout.eOut) || (obj._003C79_003A_003C_003ETHIS_003E.popupType == 7 && (obj._003C79_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 17 || obj._003C79_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 18)))
		{
			GUI.enabled = false;
			obj._003C79_003A_003C_003ETHIS_003E.iCacuNums = obj._003C79_003A_003C_003ETHIS_003E.iMaxNums;
		}
		if (obj._003C79_003A_003C_003ETHIS_003E.popupType == 1)
		{
			GUI.enabled = false;
		}
		if (obj._003C79_003A_003C_003ETHIS_003E.mInout == eInout.eOut && obj._003C79_003A_003C_003ETHIS_003E.popupType == 6)
		{
			GUI.enabled = false;
		}
		GUI.BeginGroup(obj._003C79_003A_003C_003ETHIS_003E.rectCacuWindow, obj._003C79_003A_003C_003ETHIS_003E.cacuTexture);
		Color color = new Color(1f, 1f, 0f);
		GUI.color = color;
		GUI.Label(obj._003C79_003A_003C_003ETHIS_003E.rectCacuValRect, obj._003C79_003A_003C_003ETHIS_003E.iCacuNums.ToString(), gUIStyle);
		Color color2 = new Color(0.8f, 1f, 1f);
		GUI.color = color2;
		for (int i = 0; i < 10; i++)
		{
			if (GUI.Button(obj._003C79_003A_003C_003ETHIS_003E.rectCacuBut[i], i.ToString(), obj._003C79_003A_003C_003ETHIS_003E.butstyle[i]))
			{
				SoundUtil.Playsound("Mouse_Click0" + (Random.Range(0, 5) + 1));
				obj._003C79_003A_003C_003ETHIS_003E.CacuNums(i);
			}
		}
		if (GUI.Button(obj._003C79_003A_003C_003ETHIS_003E.rectCacuBut[10], "C", obj._003C79_003A_003C_003ETHIS_003E.butstyle[10]))
		{
			obj._003C79_003A_003C_003ETHIS_003E.CacuNums(-1);
		}
		GUI.Button(obj._003C79_003A_003C_003ETHIS_003E.rectCacuBut[11], "", obj._003C79_003A_003C_003ETHIS_003E.butstyle[11]);
		GUI.enabled = enabled;
		GUI.EndGroup();
		if (obj._003C79_003A_003C_003ETHIS_003E.popupType == 5 && obj._003C79_003A_003C_003ETHIS_003E.mInout == eInout.eIn)
		{
			GUI.enabled = true;
		}
		if (obj._003C79_003A_003C_003ETHIS_003E.popupType == 1)
		{
			GUI.enabled = false;
		}
		if (obj._003C79_003A_003C_003ETHIS_003E.mInout == eInout.eOut && obj._003C79_003A_003C_003ETHIS_003E.popupType == 6)
		{
			GUI.enabled = true;
		}
		switch ((ePopupType)obj._003C79_003A_003C_003ETHIS_003E.popupType)
		{
		case ePopupType.eEquip:
			if (GUI.Button(obj._003C79_003A_003C_003ETHIS_003E.rectCacuEnter, TextManager.GetStr("DELETE"), obj._003C79_003A_003C_003ETHIS_003E.skin.GetStyle("RedButton")) && obj._003C79_003A_003C_003ETHIS_003E.uiMode == 0 && obj._003C79_003A_003C_003ETHIS_003E.iCacuNums > 0)
			{
				cnEvent sendevent3 = new cnEvent(2, 26);
				cnEvent.SendEvent(sendevent3, "DeleteItem", obj._003C79_003A_003C_003ETHIS_003E.mClickItem);
				PopupControll.HidePopup(obj._003C79_003A_003C_003ETHIS_003E);
			}
			break;
		case ePopupType.eBank:
			break;
		case ePopupType.eEmail:
		{
			cnEvent cnEvent6 = new cnEvent(2, 3, 16);
			cnEvent.SendEvent(cnEvent6);
			int num = (int)cnEvent6[0];
			if (obj._003C79_003A_003C_003ETHIS_003E.mInout == eInout.eIn)
			{
				if (num != 0 || !GUI.Button(obj._003C79_003A_003C_003ETHIS_003E.rectCacuEnter, TextManager.GetStr("ATTACH")))
				{
					break;
				}
				GameObject manager4 = GlobalManager.GetManager(11);
				InventoryManagerScript inventoryManagerScript4 = (InventoryManagerScript)manager4.GetComponent(typeof(InventoryManagerScript));
				int num2 = 0;
				cnEvent6 = new cnEvent(1, 1);
				if (obj._003C79_003A_003C_003ETHIS_003E.mClickItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
				{
					cnEvent.SendEvent(cnEvent6, AvatarUtil.ItemTypeToTableType((int)obj._003C79_003A_003C_003ETHIS_003E.mClickItem.ItemType), GeneralItemTableScript.Type.Data, obj._003C79_003A_003C_003ETHIS_003E.mClickItem.iID);
					GeneralItemElement generalItemElement = (GeneralItemElement)cnEvent6[0];
					num2 = generalItemElement.m_iTradeAble;
				}
				SoundUtil.ButtonSound();
				if (num2 == 0)
				{
					cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 177, "", "", (string[])null);
				}
				else if (obj._003C79_003A_003C_003ETHIS_003E.iCacuNums > 0)
				{
					int num3 = 0;
					int num4 = 0;
					List<InventoryManagerScript.PlayerInventoryItem>.Enumerator enumerator = inventoryManagerScript4.PlayerInventoryList.GetEnumerator();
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
					if (num3 < 4 && obj._003C79_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 1)
					{
						for (int j = 1; j < 5; j++)
						{
							if ((num4 & (1 << j)) == 0)
							{
								Logger.Log("slot num " + (j - 1));
								inventoryManagerScript4.AttachMailItem(obj._003C79_003A_003C_003ETHIS_003E.mClickItem, (int)obj._003C79_003A_003C_003ETHIS_003E.iCacuNums, j - 1, bAttach: true);
								break;
							}
						}
					}
				}
				PopupControll.HidePopup(obj._003C79_003A_003C_003ETHIS_003E);
				break;
			}
			switch (num)
			{
			case 0:
				if (GUI.Button(obj._003C79_003A_003C_003ETHIS_003E.rectCacuEnter, TextManager.GetStr("UNATTACH")))
				{
					GameObject manager5 = GlobalManager.GetManager(11);
					InventoryManagerScript inventoryManagerScript5 = (InventoryManagerScript)manager5.GetComponent(typeof(InventoryManagerScript));
					inventoryManagerScript5.AttachMailItem(obj._003C79_003A_003C_003ETHIS_003E.mClickItem, (int)obj._003C79_003A_003C_003ETHIS_003E.iCacuNums, 0, bAttach: false);
					PopupControll.HidePopup(obj._003C79_003A_003C_003ETHIS_003E);
					SoundUtil.ButtonSound();
				}
				break;
			case 1:
				if (GUI.Button(obj._003C79_003A_003C_003ETHIS_003E.rectCacuEnter, TextManager.GetStr("ACCEPT")))
				{
					cnEvent6 = new cnEvent(5, 16, 6);
					cnEvent.SendEvent(cnEvent6, 1, 0);
					int num5 = (int)cnEvent6[0];
					if (num5 >= 0)
					{
						cnEvent6 = new cnEvent(2, 3, 6);
						cnEvent.SendEvent(cnEvent6, obj._003C79_003A_003C_003ETHIS_003E.mClickItem.SlotID, num5, null);
					}
					else
					{
						cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 183, "", "", (string[])null);
					}
					PopupControll.HidePopup(obj._003C79_003A_003C_003ETHIS_003E);
					SoundUtil.ButtonSound();
				}
				break;
			}
			break;
		}
		case ePopupType.eTrade:
			if (obj._003C79_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 8)
			{
				if (GUI.Button(obj._003C79_003A_003C_003ETHIS_003E.rectUnRegEnter, TextManager.GetStr("REMOVE FROM TRADE")))
				{
					cnEvent cnEvent2 = new cnEvent(2, 3, 5);
					cnEvent cnEvent5 = cnEvent2;
					cnEvent5 = cnEvent2;
					cnEvent.SendEvent(cnEvent5, (short)obj._003C79_003A_003C_003ETHIS_003E.mClickItem.iID, (short)obj._003C79_003A_003C_003ETHIS_003E.mClickItem.iSlotType, (int)obj._003C79_003A_003C_003ETHIS_003E.iMaxNums, obj._003C79_003A_003C_003ETHIS_003E.mClickItem.SlotID);
					PopupControll.HidePopup(obj._003C79_003A_003C_003ETHIS_003E);
				}
			}
			else
			{
				if (obj._003C79_003A_003C_003ETHIS_003E.mInout != eInout.eIn || !GUI.Button(obj._003C79_003A_003C_003ETHIS_003E.rectCacuEnter, TextManager.GetStr("ADD")))
				{
					break;
				}
				GameObject manager3 = GlobalManager.GetManager(11);
				InventoryManagerScript inventoryManagerScript3 = (InventoryManagerScript)manager3.GetComponent(typeof(InventoryManagerScript));
				SoundUtil.ButtonSound();
				_ = 224;
				_003C_003Ec__CompilerGenerated395 obj4 = new _003C_003Ec__CompilerGenerated395();
				obj4._003C303_003Ascope79_003E = obj;
				obj4._003C303_003Ai_003E = 0;
				InventoryManagerScript.PlayerInventoryItem playerInventoryItem2 = null;
				obj4._003C303_003Ai_003E = 0;
				while (obj4._003C303_003Ai_003E < 5)
				{
					playerInventoryItem2 = inventoryManagerScript3.PlayerInventoryList.Find(obj4._003CDrawStack_003Ec__396<InventoryManagerScript.PlayerInventoryItem>);
					if (playerInventoryItem2 == null)
					{
						break;
					}
					obj4._003C303_003Ai_003E++;
				}
				cnEvent sendevent2 = new cnEvent(2, 3, 0);
				if (playerInventoryItem2 == null && obj._003C79_003A_003C_003ETHIS_003E.iCacuNums > 0)
				{
					cnEvent.SendEvent(sendevent2, obj._003C79_003A_003C_003ETHIS_003E.mClickItem.SlotID, obj._003C79_003A_003C_003ETHIS_003E.mClickItem.iID, (int)obj._003C79_003A_003C_003ETHIS_003E.mClickItem.ItemType, (int)obj._003C79_003A_003C_003ETHIS_003E.iCacuNums, obj4._003C303_003Ai_003E);
				}
				PopupControll.HidePopup(obj._003C79_003A_003C_003ETHIS_003E);
			}
			break;
		case ePopupType.eVendor:
			if (obj._003C79_003A_003C_003ETHIS_003E.mInout == eInout.eOut)
			{
				if (GUI.Button(obj._003C79_003A_003C_003ETHIS_003E.rectCacuEnter, TextManager.GetStr("BUY")))
				{
					SoundUtil.Playsound("Purchase0" + (Random.Range(0, 2) + 1));
					obj._003C79_003A_003C_003ETHIS_003E.SendBuy();
					PopupControll.HidePopup(obj._003C79_003A_003C_003ETHIS_003E);
				}
			}
			else if (obj._003C79_003A_003C_003ETHIS_003E.mInout == eInout.eIn && GUI.Button(obj._003C79_003A_003C_003ETHIS_003E.rectCacuEnter, TextManager.GetStr("SELL")))
			{
				SoundUtil.MoneySound();
				obj._003C79_003A_003C_003ETHIS_003E.SendSell();
				PopupControll.HidePopup(obj._003C79_003A_003C_003ETHIS_003E);
			}
			break;
		case ePopupType.eStroe:
			if (obj._003C79_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 17 && GUI.Button(obj._003C79_003A_003C_003ETHIS_003E.rectUnRegEnter, TextManager.GetStr("REMOVE FROM STORE")))
			{
				cnEvent cnEvent2 = new cnEvent(2, 3, 3);
				cnEvent cnEvent3 = cnEvent2;
				cnEvent3 = cnEvent2;
				cnEvent.SendEvent(cnEvent3, (short)obj._003C79_003A_003C_003ETHIS_003E.mClickItem.iID, (short)obj._003C79_003A_003C_003ETHIS_003E.mClickItem.iSlotType, (int)obj._003C79_003A_003C_003ETHIS_003E.iMaxNums, obj._003C79_003A_003C_003ETHIS_003E.mClickItem.SlotID);
				PopupControll.HidePopup(obj._003C79_003A_003C_003ETHIS_003E);
			}
			if (obj._003C79_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 18)
			{
				if (GUI.Button(obj._003C79_003A_003C_003ETHIS_003E.rectCacuEnter, TextManager.GetStr("BUY")))
				{
					cnEvent cnEvent2 = new cnEvent(2, 3, 4);
					cnEvent cnEvent4 = cnEvent2;
					cnEvent4 = cnEvent2;
					cnEvent.SendEvent(cnEvent4, obj._003C79_003A_003C_003ETHIS_003E.mClickItem.BankSlotID, obj._003C79_003A_003C_003ETHIS_003E.mClickItem.iTaros);
					PopupControll.HidePopup(obj._003C79_003A_003C_003ETHIS_003E);
				}
			}
			else
			{
				if (obj._003C79_003A_003C_003ETHIS_003E.mInout != eInout.eIn)
				{
					break;
				}
				if (!obj._003C79_003A_003C_003ETHIS_003E.bStoreUP)
				{
					if (!GUI.Button(obj._003C79_003A_003C_003ETHIS_003E.rectCacuEnter, TextManager.GetStr("ADD")))
					{
						break;
					}
					GameObject manager = GlobalManager.GetManager(11);
					InventoryManagerScript inventoryManagerScript = (InventoryManagerScript)manager.GetComponent(typeof(InventoryManagerScript));
					SoundUtil.ButtonSound();
					_ = 225;
					_003C_003Ec__CompilerGenerated397 obj2 = new _003C_003Ec__CompilerGenerated397();
					obj2._003C304_003Ascope79_003E = obj;
					obj2._003C304_003Ai_003E = 0;
					obj2._003C304_003Ai_003E = 0;
					while (obj2._003C304_003Ai_003E < 5)
					{
						obj._003C79_003A_003C_003ETHIS_003E.StoreItem = inventoryManagerScript.PlayerInventoryList.Find(obj2._003CDrawStack_003Ec__398<InventoryManagerScript.PlayerInventoryItem>);
						if (obj._003C79_003A_003C_003ETHIS_003E.StoreItem == null)
						{
							break;
						}
						obj2._003C304_003Ai_003E++;
					}
					obj._003C79_003A_003C_003ETHIS_003E.StoreItemNums = (int)obj._003C79_003A_003C_003ETHIS_003E.iCacuNums;
					obj._003C79_003A_003C_003ETHIS_003E.StoreSlot = obj2._003C304_003Ai_003E;
					if (obj._003C79_003A_003C_003ETHIS_003E.StoreItem == null && obj._003C79_003A_003C_003ETHIS_003E.iCacuNums > 0)
					{
						obj._003C79_003A_003C_003ETHIS_003E.bStoreUP = true;
						obj._003C79_003A_003C_003ETHIS_003E.iMaxNums = 999999999L;
						obj._003C79_003A_003C_003ETHIS_003E.iCacuNums = 0L;
					}
				}
				else
				{
					if (!GUI.Button(obj._003C79_003A_003C_003ETHIS_003E.rectCacuEnter, TextManager.GetStr("Taros")))
					{
						break;
					}
					GameObject manager2 = GlobalManager.GetManager(11);
					InventoryManagerScript inventoryManagerScript2 = (InventoryManagerScript)manager2.GetComponent(typeof(InventoryManagerScript));
					SoundUtil.ButtonSound();
					_ = 226;
					_003C_003Ec__CompilerGenerated399 obj3 = new _003C_003Ec__CompilerGenerated399();
					obj3._003C305_003Ascope79_003E = obj;
					obj3._003C305_003Ai_003E = 0;
					obj._003C79_003A_003C_003ETHIS_003E.StoreSlot = -1;
					InventoryManagerScript.PlayerInventoryItem playerInventoryItem = null;
					obj3._003C305_003Ai_003E = 0;
					while (obj3._003C305_003Ai_003E < 5)
					{
						playerInventoryItem = inventoryManagerScript2.PlayerInventoryList.Find(obj3._003CDrawStack_003Ec__400<InventoryManagerScript.PlayerInventoryItem>);
						if (playerInventoryItem == null)
						{
							obj._003C79_003A_003C_003ETHIS_003E.StoreSlot = obj3._003C305_003Ai_003E;
							break;
						}
						obj3._003C305_003Ai_003E++;
					}
					cnEvent sendevent = new cnEvent(2, 3, 2);
					Logger.Log(" StoreItem == null && StoreItemNums " + obj._003C79_003A_003C_003ETHIS_003E.StoreItemNums + " iCacuNums " + obj._003C79_003A_003C_003ETHIS_003E.iCacuNums);
					if (obj._003C79_003A_003C_003ETHIS_003E.mClickItem != null && obj._003C79_003A_003C_003ETHIS_003E.StoreItemNums > 0 && obj._003C79_003A_003C_003ETHIS_003E.iCacuNums > 0 && obj._003C79_003A_003C_003ETHIS_003E.StoreSlot > -1)
					{
						cnEvent.SendEvent(sendevent, obj._003C79_003A_003C_003ETHIS_003E.mClickItem.SlotID, obj._003C79_003A_003C_003ETHIS_003E.mClickItem.iID, (int)obj._003C79_003A_003C_003ETHIS_003E.mClickItem.ItemType, obj._003C79_003A_003C_003ETHIS_003E.StoreItemNums, obj._003C79_003A_003C_003ETHIS_003E.StoreSlot, (int)obj._003C79_003A_003C_003ETHIS_003E.iCacuNums);
					}
					PopupControll.HidePopup(obj._003C79_003A_003C_003ETHIS_003E);
				}
			}
			break;
		case ePopupType.eReVendor:
			break;
		}
	}

	public override void DrawPopup()
	{
		GUI.depth = depth;
		GUISkin gUISkin = GUI.skin;
		GUI.skin = skin;
		Color color = GUI.color;
		GUI.BeginGroup(rectWindow, dlgBack);
		GUI.DrawTexture(rectIcon, info.Icon);
		GUI.color = Color.yellow;
		GUI.Label(rectName, info.Name);
		GUI.color = Color.yellow;
		if (popupType == 3)
		{
			if (mInout == eInout.eIn)
			{
				GUI.Label(rectLevel, TextManager.GetStr("COST") + " " + info.iItemSelePrice);
			}
			else
			{
				GUI.Label(rectLevel, TextManager.GetStr("COST") + " " + info.iItemPrice);
			}
		}
		else
		{
			GUI.Label(rectLevel, TextManager.GetStr("COST") + " " + info.iLevel);
		}
		GUI.color = color;
		GUI.Label(rectComment, info.Description);
		if (GUI.Button(rectClose, "", close))
		{
			PopupControll.HidePopup(this);
		}
		if (!bDrawStack)
		{
			DrawNanogum();
		}
		else
		{
			DrawStack();
		}
		GUI.color = Color.white;
		GUI.EndGroup();
		GUI.skin = gUISkin;
	}
}

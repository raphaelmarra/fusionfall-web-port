using UnityEngine;

public class TuringPopup : BagicPopup
{
	public GUISkin skin;

	public Rect rectWindow;

	public Rect rectIcon;

	public Rect rectName;

	public Rect rectLevel;

	public Rect rectComment;

	public Rect rectClose;

	public Rect rectTrashBut;

	public Rect rectEquipBut;

	public Rect rectBankBut;

	public Vector2 vecInPos;

	public Vector2 vecOutPos;

	public GUIStyle window;

	private GUIStyle close;

	private GUIStyle Trash;

	private GUIStyle leftLabel;

	private cnItemDisplayInfo info;

	private InventoryManagerScript script;

	public int iEnchantCode;

	public TuringPopup()
	{
		ref Rect reference = ref rectWindow;
		reference = new Rect(0f, 0f, 310f, 235f);
		rectWindow = rectWindow;
		base._002Ector();
	}

	public void ShowPopup(int iUiMode, int iPopupType, eInout inout, Rect Pos, int iDepth, object[] arrO)
	{
		SoundUtil.Playsound("Open_Screen");
		script = (InventoryManagerScript)arrO[2];
		skin = script.FFGuiSkin;
		window = skin.GetStyle("usedlg");
		close = skin.GetStyle("closebut");
		Trash = skin.GetStyle("trashbut");
		leftLabel = skin.GetStyle("leftLabel");
		uiMode = iUiMode;
		popupType = iPopupType;
		depth = iDepth;
		ref Vector2 reference = ref vecInPos;
		reference = new Vector2(610f, 90f);
		ref Vector2 reference2 = ref vecOutPos;
		reference2 = new Vector2(200f, 90f);
		mClickItem = (InventoryManagerScript.PlayerInventoryItem)arrO[0];
		info = new cnItemDisplayInfo();
		info.SetData((int)mClickItem.ItemType, mClickItem.iID, 0);
		mInout = inout;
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
				ref Rect reference3 = ref rectWindow;
				reference3 = new Rect(vecInPos.x + (float)num, vecInPos.y + (float)num2, rectWindow.width, rectWindow.height);
			}
			else
			{
				ref Rect reference4 = ref rectWindow;
				reference4 = new Rect(vecOutPos.x + (float)num, vecOutPos.y + (float)num2, rectWindow.width, rectWindow.height);
			}
			Logger.Log(string.Concat("mInout ", mInout, " rectWindow ", rectWindow, " mClickItem.ItemType ", mClickItem.ItemType, " popupType ", popupType));
		}
		else
		{
			ref Rect reference5 = ref rectWindow;
			reference5 = new Rect(Pos.x, Pos.y, 310f, 235f);
		}
		ref Rect reference6 = ref rectIcon;
		reference6 = new Rect(16f, 12f, 68f, 68f);
		ref Rect reference7 = ref rectName;
		reference7 = new Rect(82f, 16f, 170f, 40f);
		ref Rect reference8 = ref rectLevel;
		reference8 = new Rect(82f, 50f, 170f, 20f);
		ref Rect reference9 = ref rectComment;
		reference9 = new Rect(12f, 95f, 280f, 40f);
		ref Rect reference10 = ref rectClose;
		reference10 = new Rect(277f, 0f, 32f, 32f);
		ref Rect reference11 = ref rectTrashBut;
		reference11 = new Rect(10f, 180f, 32f, 32f);
		ref Rect reference12 = ref rectEquipBut;
		reference12 = new Rect(160f, 180f, 130f, 28f);
		ref Rect reference13 = ref rectBankBut;
		reference13 = new Rect(140f, 180f, 150f, 28f);
	}

	private void SendUse(int iUseOpt)
	{
		Logger.Log("SendUse slot " + mClickItem.SlotID);
		cnEvent sendevent = new cnEvent(2, 3, 2);
		cnEvent.SendEvent(sendevent, mClickItem.SlotID, iUseOpt);
	}

	private void UpdateBut()
	{
		if (GUI.Button(rectClose, "", close))
		{
			PopupControll.HidePopup(this);
		}
		if (mClickItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
		{
			if (popupType == 2)
			{
				if (GUI.Button(rectEquipBut, TextManager.GetStr("USE ITEM")))
				{
					SendUse(0);
					PopupControll.HidePopup(this);
				}
			}
			else if (popupType == 7)
			{
				if (mClickItem.iSlotType == 17)
				{
					if (GUI.Button(rectEquipBut, TextManager.GetStr("UNREGIST")))
					{
						cnEvent sendevent = new cnEvent(2, 3, 3);
						cnEvent.SendEvent(sendevent, mClickItem.BankSlotID);
						PopupControll.HidePopup(this);
					}
				}
				else if (mClickItem.iSlotType == 18 && GUI.Button(rectEquipBut, TextManager.GetStr("BUY ITEM")))
				{
					cnEvent sendevent2 = new cnEvent(2, 3, 4);
					cnEvent.SendEvent(sendevent2, mClickItem.BankSlotID, mClickItem.iTaros);
					PopupControll.HidePopup(this);
				}
			}
			else if (popupType == 9)
			{
				if (mClickItem.iSlotType == 1)
				{
					if (iEnchantCode == 1)
					{
						bool enabled = GUI.enabled;
						GUI.enabled = false;
						if (GUI.Button(rectEquipBut, TextManager.GetStr("USE ITEM")))
						{
							script.AttachEnchantItem(mClickItem, 22);
							PopupControll.HidePopup(this);
						}
						GUI.enabled = enabled;
					}
					else if (iEnchantCode == 2)
					{
						if (GUI.Button(rectEquipBut, TextManager.GetStr("USE ITEM")))
						{
							script.AttachEnchantItem(mClickItem, 22);
							PopupControll.HidePopup(this);
						}
					}
					else if (iEnchantCode == 3 && GUI.Button(rectEquipBut, TextManager.GetStr("USE ITEM")))
					{
						script.AttachEnchantItem(mClickItem, 23);
						PopupControll.HidePopup(this);
					}
				}
				else if ((mClickItem.iSlotType == 22 || mClickItem.iSlotType == 23) && GUI.Button(rectEquipBut, TextManager.GetStr("MOVE TO MY STUFF")))
				{
					script.DetachEnchantItem(mClickItem, 22);
					PopupControll.HidePopup(this);
				}
			}
			else if (popupType == 8 && (mClickItem.iSlotType == 20 || mClickItem.iSlotType == 19))
			{
				Rect position = new Rect(110f, 180f, 220f, 28f);
				if (GUI.Button(position, TextManager.GetStr("MOVE TO MY STUFF")))
				{
					script.DetachCombiItem(mClickItem, mClickItem.iSlotType);
					PopupControll.HidePopup(this);
				}
			}
			return;
		}
		if (popupType != 2 && GUI.Button(rectTrashBut, "", Trash))
		{
			cnEvent sendevent3 = new cnEvent(2, 26);
			cnEvent.SendEvent(sendevent3, "DeleteItem", mClickItem);
			PopupControll.HidePopup(this);
			SoundUtil.ButtonSound();
		}
		if (uiMode == 4)
		{
			return;
		}
		if (uiMode == 1)
		{
			if (mInout == eInout.eIn)
			{
				if (GUI.Button(rectBankBut, TextManager.GetStr("MOVE TO VAULT")))
				{
					SendBank();
					PopupControll.HidePopup(this);
					SoundUtil.ButtonSound();
				}
				if (GUI.Button(rectTrashBut, "", Trash))
				{
					cnEvent sendevent4 = new cnEvent(2, 26);
					cnEvent.SendEvent(sendevent4, "DeleteItem", mClickItem);
					PopupControll.HidePopup(this);
					SoundUtil.ButtonSound();
				}
			}
			else
			{
				Rect position2 = rectBankBut;
				position2.x -= 70f;
				position2.width += 70f;
				if (GUI.Button(position2, TextManager.GetStr("MOVE TO MY EQUIPMENT")))
				{
					SendBank();
					PopupControll.HidePopup(this);
					SoundUtil.ButtonSound();
				}
			}
		}
		else if (popupType == 2 && mInout == eInout.eIn)
		{
			if (GUI.Button(rectEquipBut, TextManager.GetStr("OPEN")))
			{
				if (mClickItem.ItemType == InventoryManagerScript.sItemType.eItemType_Chest)
				{
					SoundUtil.Playsound("Container_Open01");
				}
				SendUse(0);
				PopupControll.HidePopup(this);
			}
			if (GUI.Button(rectTrashBut, "", Trash))
			{
				cnEvent sendevent5 = new cnEvent(2, 26);
				cnEvent.SendEvent(sendevent5, "DeleteItem", mClickItem);
				PopupControll.HidePopup(this);
				SoundUtil.ButtonSound();
			}
		}
		else if (mInout == eInout.eOut && GUI.Button(rectEquipBut, TextManager.GetStr("BUY")))
		{
			if (mClickItem.ItemType == InventoryManagerScript.sItemType.eItemType_Chest)
			{
				SoundUtil.Playsound("Container_Open01");
			}
			SendBuy();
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
			else if (mClickItem.ItemType == InventoryManagerScript.sItemType.eItemType_Chest)
			{
				cnEvent sendevent2 = new cnEvent(2, 3, 1);
				cnEvent.SendEvent(sendevent2, mClickItem.iID, (int)mClickItem.ItemType, 0, mClickItem.iTimeLimit);
			}
			else
			{
				cnEvent sendevent3 = new cnEvent(2, 3, 1);
				cnEvent.SendEvent(sendevent3, mClickItem.iID, (int)mClickItem.ItemType, 0, mClickItem.iTimeLimit);
			}
		}
		else if (mClickItem.ItemType < InventoryManagerScript.sItemType.eItemType_General && mClickItem.ItemType == InventoryManagerScript.sItemType.eItemType_Vehicle)
		{
			cnEvent sendevent4 = new cnEvent(2, 3, 3);
			cnEvent.SendEvent(sendevent4, mClickItem.SlotID + 1, mClickItem.iID, (int)mClickItem.ItemType, mClickItem.iOpt);
		}
		else
		{
			cnEvent sendevent5 = new cnEvent(2, 3, 3);
			cnEvent.SendEvent(sendevent5, mClickItem.SlotID + 1, mClickItem.iID, (int)mClickItem.ItemType, mClickItem.iOpt);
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

	public override void DrawPopup()
	{
		GUI.depth = depth;
		GUISkin gUISkin = GUI.skin;
		GUI.skin = skin;
		GUI.BeginGroup(rectWindow, window);
		GUI.Label(rectIcon, info.Icon);
		GUI.Label(rectName, info.Name);
		if (mClickItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
		{
			if (popupType == 2)
			{
				GUI.Label(rectLevel, TextManager.GetStr("Level") + " " + info.iLevel);
			}
			else if (popupType == 7)
			{
				GUI.Label(rectLevel, TextManager.GetStr("Taros") + " " + mClickItem.iTaros);
			}
		}
		Color color = new Color(0.21f, 1f, 1f);
		GUI.color = color;
		GUI.Label(rectComment, info.Description, leftLabel);
		GUI.color = Color.white;
		UpdateBut();
		GUI.EndGroup();
		GUI.skin = skin;
	}
}

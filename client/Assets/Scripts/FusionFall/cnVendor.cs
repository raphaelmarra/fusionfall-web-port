using System.Runtime.InteropServices;
using UnityEngine;

internal class cnVendor : MonoBehaviour
{
	private enum eVendorTab
	{
		eWepTab,
		eCloTab,
		eBatTab,
		eResTab,
		eTabMax
	}

	public enum FuncType
	{
		SetVendorNpc,
		Buy,
		UseItem,
		RecentBuy,
		Sell,
		GoToStuff,
		Max
	}

	public delegate void ManagerFunc(cnEvent myevent);

	public delegate void delScroll(float fVal);

	private int iVendorID;

	private int iVendorTab;

	private cnAvatarStatus status;

	private cnOwnAvatarStatus ownstatus;

	private Transform tNpc;

	private bool bSend;

	private bool bOldLockCursor;

	private Panel_Vendor panelVendor;

	private Panel_PCStuffScript panelPC;

	private Panel_Equip panelEq;

	private int iDeleteItem;

	private int iHammerItem;

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[6];

	public delScroll pDelScroll;

	public void Awake()
	{
		arrayCallFunc[0] = SetVendorNpc;
		arrayCallFunc[1] = ReceiveBuy;
		arrayCallFunc[3] = ReceiveRecentBuy;
		arrayCallFunc[4] = ReceiveSell;
		arrayCallFunc[5] = ReceiveGoToStuff;
		arrayCallFunc[2] = UseItem;
		panelVendor = GetComponent(typeof(Panel_Vendor)) as Panel_Vendor;
		panelPC = GetComponent(typeof(Panel_PCStuffScript)) as Panel_PCStuffScript;
		panelEq = GetComponent(typeof(Panel_Equip)) as Panel_Equip;
		if (panelPC == null || panelVendor == null)
		{
			Logger.Log("null");
			Debug.Break();
		}
	}

	private void Start()
	{
		panelVendor = GetComponent(typeof(Panel_Vendor)) as Panel_Vendor;
		panelPC = GetComponent(typeof(Panel_PCStuffScript)) as Panel_PCStuffScript;
		panelEq = GetComponent(typeof(Panel_Equip)) as Panel_Equip;
		pDelScroll = panelPC.Scroll;
	}

	public void UseItem(cnEvent recEvent)
	{
		cnEvent cnEvent2 = new cnEvent(5, 16, 0);
		cnEvent.SendEvent(cnEvent2, 1, 0, (int)recEvent[0]);
		OCSlotEntity oCSlotEntity = (OCSlotEntity)cnEvent2[0];
		Logger.Log("UseIte");
		if (oCSlotEntity.Item.iItemType == 9)
		{
			Logger.Log("if(entity.Item.iItemType == (int)eItemType.eItemType_Chest)");
			sP_CL2FE_REQ_ITEM_CHEST_OPEN sP_CL2FE_REQ_ITEM_CHEST_OPEN2 = default;
			sP_CL2FE_REQ_ITEM_CHEST_OPEN2.iSlotNum = (int)recEvent[0];
			sP_CL2FE_REQ_ITEM_CHEST_OPEN2.ChestItem.iID = (short)oCSlotEntity.Item.iItemTableID;
			sP_CL2FE_REQ_ITEM_CHEST_OPEN2.ChestItem.iOpt = oCSlotEntity.Item.iItemOpt;
			sP_CL2FE_REQ_ITEM_CHEST_OPEN2.ChestItem.iType = (short)oCSlotEntity.Item.iItemType;
			sP_CL2FE_REQ_ITEM_CHEST_OPEN2.ChestItem.iTimeLimit = 0;
			sP_CL2FE_REQ_ITEM_CHEST_OPEN2.eIL = 1;
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_ITEM_CHEST_OPEN)), 318767175, sP_CL2FE_REQ_ITEM_CHEST_OPEN2);
			Send(send: true);
		}
		recEvent.iReturn = 1;
	}

	private void Exit()
	{
		cnEvent sendevent = new cnEvent(11, 0);
		cnEvent.SendEvent(sendevent, 10);
		Screen.lockCursor = bOldLockCursor;
		sendevent = new cnEvent(2, 1);
		cnEvent.SendEvent(sendevent);
		SoundUtil.StopUIModeSound();
		panelVendor.FreeAssets();
		NpcMoveController npcMoveController = tNpc.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
		if ((bool)npcMoveController)
		{
			AvatarUtil.CallVoicePlay(tNpc, npcMoveController.pStringTable.m_strComment2, eVoice.CloseNpcUI);
		}
	}

	private void Update()
	{
		if (cnSystemMessageManager.IsSysPopUp() || bSend || GameFrame.bHelp)
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Esc))
		{
			cnEvent cnEvent2 = new cnEvent(2, 24);
			cnEvent.SendEvent(cnEvent2);
			if (!bSend && cnEvent2.iReturn == 1 && !cnSystemMessageManager.IsSysPopUp())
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
		if (panelPC.bInArea)
		{
			pDelScroll = panelPC.Scroll;
		}
		else if (panelVendor.bInArea)
		{
			pDelScroll = panelVendor.Scroll;
		}
		if (GUI.enabled && pDelScroll != null)
		{
			float fVal = Mathf.Clamp(ConfigurableInput.GetAxis(ConfigurableInput.Axis.CameraZoom), -1f, 1f) * 75f;
			pDelScroll(fVal);
		}
	}

	public void CloseDlg()
	{
		if (!bSend)
		{
			cnEvent cnEvent2 = new cnEvent(11, 13);
			cnEvent.SendEvent(cnEvent2);
			if ((int)cnEvent2[0] == 0)
			{
				Exit();
			}
		}
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		Logger.Log("Vendor ReceiveEvent " + myevent.ElementFuncNumber);
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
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
		case 822083674u:
		{
			sP_FE2CL_REP_PC_VENDOR_START_SUCC structT3 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_VENDOR_START_SUCC>(0);
			Logger.Log("sP_FE2CL_REP_PC_VENDOR_START_SUCC  succ " + structT3.iNPC_ID);
			sP_CL2FE_REQ_PC_VENDOR_TABLE_UPDATE sP_CL2FE_REQ_PC_VENDOR_TABLE_UPDATE2 = default;
			iVendorID = (sP_CL2FE_REQ_PC_VENDOR_TABLE_UPDATE2.iNPC_ID = structT3.iNPC_ID);
			sP_CL2FE_REQ_PC_VENDOR_TABLE_UPDATE2.iVendorID = structT3.iVendorID;
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_VENDOR_TABLE_UPDATE)), 318767153, sP_CL2FE_REQ_PC_VENDOR_TABLE_UPDATE2);
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		}
		case 822083709u:
			Logger.Log("csDefines.P_FE2CL_REP_ITEM_CHEST_OPEN_SUCC");
			Send(send: false);
			myEvent.iReturn = 1;
			break;
		case 822083675u:
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 21, "Exit", "");
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		case 822083676u:
		{
			sP_FE2CL_REP_PC_VENDOR_TABLE_UPDATE_SUCC structT6 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_VENDOR_TABLE_UPDATE_SUCC>(0);
			cnEvent sendevent5 = new cnEvent(11, 0);
			cnEvent.SendEvent(sendevent5, 3, structT6);
			myEvent.iReturn = 1;
			Send(send: false);
			panelVendor.SetVendorItem();
			break;
		}
		case 822083677u:
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 22, "Exit", "");
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		case 822083637u:
		{
			sP_FE2CL_REP_PC_VENDOR_ITEM_BUY_SUCC structT5 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_VENDOR_ITEM_BUY_SUCC>(0);
			sItemBase item = structT5.Item;
			cnEvent sendevent4 = new cnEvent(5, 16, 2);
			cnEvent.SendEvent(sendevent4, 1, 0, structT5.iInvenSlotNum, item);
			ownstatus.iTaros = structT5.iCandy;
			SoundUtil.Playsound("Money_Transfer0" + (Random.Range(0, 2) + 1));
			sendevent4 = new cnEvent(11, 6);
			cnEvent.SendEvent(sendevent4);
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		}
		case 822083638u:
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 23, "", "");
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		case 822083712u:
		{
			sP_FE2CL_REP_PC_VENDOR_BATTERY_BUY_SUCC structT4 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_VENDOR_BATTERY_BUY_SUCC>(0);
			SoundUtil.Playsound("Money_Transfer0" + (Random.Range(0, 2) + 1));
			ownstatus.iTaros = structT4.iCandy;
			ownstatus.iBatteryNano = structT4.iBatteryN;
			ownstatus.iBatteryWpn = structT4.iBatteryW;
			cnEvent sendevent3 = new cnEvent(11, 6);
			cnEvent.SendEvent(sendevent3);
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		}
		case 822083713u:
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 24, "", "");
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		case 822083639u:
		{
			sP_FE2CL_REP_PC_VENDOR_ITEM_SELL_SUCC structT2 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_VENDOR_ITEM_SELL_SUCC>(0);
			sItemBase sItemBase3 = structT2.Item;
			if (structT2.Item.iType == 7)
			{
				sItemBase3 = structT2.ItemStay;
			}
			else
			{
				sItemBase3.iID = 0;
			}
			cnEvent sendevent2 = new cnEvent(5, 16, 2);
			cnEvent.SendEvent(sendevent2, 1, 0, structT2.iInvenSlotNum, sItemBase3);
			ownstatus.iTaros = structT2.iCandy;
			SoundUtil.Playsound("Money_Transfer0" + (Random.Range(0, 2) + 1));
			sendevent2 = new cnEvent(11, 3);
			cnEvent.SendEvent(sendevent2, structT2.Item);
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		}
		case 822083640u:
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 25, "", "");
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		case 822083678u:
		{
			sP_FE2CL_REP_PC_VENDOR_ITEM_RESTORE_BUY_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_REP_PC_VENDOR_ITEM_RESTORE_BUY_SUCC>(0);
			sItemBase sItemBase2 = default;
			sItemBase2.iID = structT.Item.iID;
			sItemBase2.iOpt = structT.Item.iOpt;
			sItemBase2.iType = structT.Item.iType;
			sItemBase2.iTimeLimit = 0;
			cnEvent sendevent = new cnEvent(5, 16, 2);
			cnEvent.SendEvent(sendevent, 1, 0, structT.iInvenSlotNum, sItemBase2);
			ownstatus.iTaros = structT.iCandy;
			SoundUtil.Playsound("Money_Transfer0" + (Random.Range(0, 2) + 1));
			sendevent = new cnEvent(11, 4);
			cnEvent.SendEvent(sendevent, sItemBase2);
			sendevent = new cnEvent(11, 6);
			cnEvent.SendEvent(sendevent);
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		}
		case 822083679u:
			Logger.Log("buy fail " + csSocketData2.GetStructT<sP_FE2CL_REP_PC_VENDOR_ITEM_RESTORE_BUY_FAIL>(0).iErrorCode);
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 23, "", "");
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		case 822083641u:
			Send(send: false);
			break;
		case 822083882u:
		case 822083883u:
			Send(send: false);
			break;
		}
	}

	private void ReceiveBuy(cnEvent recEvent)
	{
		Logger.Log("ReceiveBuy");
		int num = (int)recEvent[0];
		int iItemType = (int)recEvent[1];
		int num2 = (int)recEvent[2];
		int iTimeLimit = (int)recEvent[3];
		cnEvent cnEvent2 = new cnEvent(5, 16, 6);
		cnEvent.SendEvent(cnEvent2, 0, 1);
		int iSlot = (int)cnEvent2[0];
		if (num2 == 0)
		{
			Buy(num, iItemType, 1, iSlot, iTimeLimit);
		}
		else
		{
			cnEvent2 = new cnEvent(1, 1);
			cnEvent.SendEvent(cnEvent2, 27, 0, num);
			GeneralItemElement generalItemElement = (GeneralItemElement)cnEvent2[0];
			if (generalItemElement.m_iItemType == 2)
			{
				BuyGeneral(num, iItemType, num2, iTimeLimit);
			}
			else
			{
				Buy(num, iItemType, num2, iSlot, iTimeLimit);
			}
		}
		recEvent.iReturn = 1;
	}

	public void Buy(int iItemID, int iItemType, int iOpt, int iSlot, int iTimeLimit)
	{
		cnEvent cnEvent2 = new cnEvent(5, 16, 6);
		cnEvent.SendEvent(cnEvent2, eSlotType.eSlotType_Inventory, 0);
		sP_CL2FE_REQ_PC_VENDOR_ITEM_BUY sP_CL2FE_REQ_PC_VENDOR_ITEM_BUY2 = default;
		sP_CL2FE_REQ_PC_VENDOR_ITEM_BUY2.iNPC_ID = iVendorID;
		sP_CL2FE_REQ_PC_VENDOR_ITEM_BUY2.iVendorID = iVendorID;
		sP_CL2FE_REQ_PC_VENDOR_ITEM_BUY2.iListID = (sbyte)iVendorID;
		sP_CL2FE_REQ_PC_VENDOR_ITEM_BUY2.Item.iID = (short)iItemID;
		sP_CL2FE_REQ_PC_VENDOR_ITEM_BUY2.Item.iType = (short)iItemType;
		sP_CL2FE_REQ_PC_VENDOR_ITEM_BUY2.Item.iOpt = iOpt;
		sP_CL2FE_REQ_PC_VENDOR_ITEM_BUY2.iInvenSlotNum = iSlot;
		sP_CL2FE_REQ_PC_VENDOR_ITEM_BUY2.Item.iTimeLimit = iTimeLimit;
		Logger.Log("iTimeLimit " + iTimeLimit);
		sP_CL2FE_REQ_PC_VENDOR_ITEM_BUY2.iInvenSlotNum = (int)cnEvent2[0];
		if (sP_CL2FE_REQ_PC_VENDOR_ITEM_BUY2.iInvenSlotNum >= 0)
		{
			Logger.Log("Buy iVendor " + iVendorID + " iID " + iItemID + " iType " + iItemType + " iOpt " + iOpt);
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_VENDOR_ITEM_BUY)), 318767127, sP_CL2FE_REQ_PC_VENDOR_ITEM_BUY2);
			Send(send: true);
		}
		else
		{
			Logger.Log("Buy fail");
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 12, "", "");
		}
	}

	public void Cancel()
	{
	}

	public void BuyGeneral(int iItemID, int iItemType, int iOpt, int iTimeLimit)
	{
		sP_CL2FE_REQ_PC_VENDOR_BATTERY_BUY sP_CL2FE_REQ_PC_VENDOR_BATTERY_BUY2 = default;
		sP_CL2FE_REQ_PC_VENDOR_BATTERY_BUY2.iNPC_ID = iVendorID;
		sP_CL2FE_REQ_PC_VENDOR_BATTERY_BUY2.iVendorID = iVendorID;
		sP_CL2FE_REQ_PC_VENDOR_BATTERY_BUY2.iListID = (sbyte)iVendorID;
		sP_CL2FE_REQ_PC_VENDOR_BATTERY_BUY2.Item.iID = (short)iItemID;
		sP_CL2FE_REQ_PC_VENDOR_BATTERY_BUY2.Item.iType = (short)iItemType;
		sP_CL2FE_REQ_PC_VENDOR_BATTERY_BUY2.Item.iOpt = iOpt;
		sP_CL2FE_REQ_PC_VENDOR_BATTERY_BUY2.Item.iTimeLimit = iTimeLimit;
		cnEvent cnEvent2 = new cnEvent(1, 1);
		cnEvent.SendEvent(cnEvent2, TableContainer.TableObject.GeneralItemTable, GeneralItemTableScript.Type.Data, iItemID);
		GeneralItemElement generalItemElement = (GeneralItemElement)cnEvent2[0];
		if (generalItemElement != null)
		{
			if (generalItemElement.m_iBatteryRecharge == 0)
			{
				cnEvent2 = new cnEvent(5, 16, 6);
				cnEvent.SendEvent(cnEvent2, eSlotType.eSlotType_Inventory, 0);
				if ((int)cnEvent2[0] == -1)
				{
					sP_CL2FE_REQ_PC_VENDOR_BATTERY_BUY2.Item.iOpt = -1;
				}
			}
		}
		else
		{
			sP_CL2FE_REQ_PC_VENDOR_BATTERY_BUY2.Item.iOpt = -1;
		}
		if (sP_CL2FE_REQ_PC_VENDOR_BATTERY_BUY2.Item.iOpt != -1)
		{
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_VENDOR_BATTERY_BUY)), 318767178, sP_CL2FE_REQ_PC_VENDOR_BATTERY_BUY2);
			Send(send: true);
		}
	}

	private void ReceiveRecentBuy(cnEvent recEvent)
	{
		int iRow = (int)recEvent[0];
		int iItemID = (int)recEvent[1];
		int iItemType = (int)recEvent[2];
		int iOpt = (int)recEvent[3];
		RecentBuy(iRow, iItemID, iItemType, iOpt);
		recEvent.iReturn = 1;
	}

	public void RecentBuy(int iRow, int iItemID, int iItemType, int iOpt)
	{
		cnEvent cnEvent2 = new cnEvent(5, 16, 6);
		cnEvent.SendEvent(cnEvent2, eSlotType.eSlotType_Inventory, 0);
		sP_CL2FE_REQ_PC_VENDOR_ITEM_RESTORE_BUY sP_CL2FE_REQ_PC_VENDOR_ITEM_RESTORE_BUY2 = default;
		sP_CL2FE_REQ_PC_VENDOR_ITEM_RESTORE_BUY2.iNPC_ID = iVendorID;
		sP_CL2FE_REQ_PC_VENDOR_ITEM_RESTORE_BUY2.iVendorID = iVendorID;
		sP_CL2FE_REQ_PC_VENDOR_ITEM_RESTORE_BUY2.iListID = (sbyte)iRow;
		sP_CL2FE_REQ_PC_VENDOR_ITEM_RESTORE_BUY2.Item.iID = (short)iItemID;
		sP_CL2FE_REQ_PC_VENDOR_ITEM_RESTORE_BUY2.Item.iType = (short)iItemType;
		sP_CL2FE_REQ_PC_VENDOR_ITEM_RESTORE_BUY2.Item.iOpt = iOpt;
		sP_CL2FE_REQ_PC_VENDOR_ITEM_RESTORE_BUY2.iInvenSlotNum = (int)cnEvent2[0];
		sP_CL2FE_REQ_PC_VENDOR_ITEM_RESTORE_BUY2.Item.iTimeLimit = 0;
		if (sP_CL2FE_REQ_PC_VENDOR_ITEM_RESTORE_BUY2.iInvenSlotNum >= 0)
		{
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_VENDOR_ITEM_RESTORE_BUY)), 318767154, sP_CL2FE_REQ_PC_VENDOR_ITEM_RESTORE_BUY2);
			Send(send: true);
		}
	}

	public void RecentBuyCancel()
	{
	}

	private void ReceiveSell(cnEvent recEvent)
	{
		int iItemID = (int)recEvent[0];
		int iItemType = (int)recEvent[1];
		int iItemSlotNum = (int)recEvent[2];
		int iCount = (int)recEvent[3];
		Sell(iItemID, iItemType, iItemSlotNum, iCount);
		recEvent.iReturn = 1;
	}

	public void Sell(int iItemID, int iItemType, int iItemSlotNum, int iCount)
	{
		switch (iItemType)
		{
		case 9:
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 107, "", "");
			return;
		case 8:
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 108, "", "");
			return;
		}
		int num = 0;
		cnEvent cnEvent2 = new cnEvent(1, 1);
		if (iItemType == 7)
		{
			cnEvent.SendEvent(cnEvent2, AvatarUtil.ItemTypeToTableType(iItemType), GeneralItemTableScript.Type.Data, iItemID);
			GeneralItemElement generalItemElement = (GeneralItemElement)cnEvent2[0];
			num = generalItemElement.m_iSellAble;
		}
		else
		{
			cnEvent.SendEvent(cnEvent2, AvatarUtil.ItemTypeToTableType(iItemType), EquipmentItemTableScript.Type.Data, iItemID);
			ItemElement itemElement = (ItemElement)cnEvent2[0];
			num = itemElement.m_iSellAble;
			cnEvent cnEvent3 = new cnEvent(5, 16, 0);
			cnEvent.SendEvent(cnEvent3, 1, 0, iItemSlotNum);
			OCSlotEntity oCSlotEntity = (OCSlotEntity)cnEvent3[0];
		}
		if (num == 1)
		{
			sP_CL2FE_REQ_PC_VENDOR_ITEM_SELL sP_CL2FE_REQ_PC_VENDOR_ITEM_SELL2 = default;
			sP_CL2FE_REQ_PC_VENDOR_ITEM_SELL2.iInvenSlotNum = iItemSlotNum;
			sP_CL2FE_REQ_PC_VENDOR_ITEM_SELL2.iItemCnt = iCount;
			Logger.Log("Send Sell");
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_VENDOR_ITEM_SELL)), 318767128, sP_CL2FE_REQ_PC_VENDOR_ITEM_SELL2);
			Send(send: true);
		}
		else
		{
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 109, "", "");
		}
	}

	public void SellCancel()
	{
	}

	private void SetVendorNpc(cnEvent recEvent)
	{
		SoundUtil.PlayUIModeSound();
		cnEvent cnEvent2 = new cnEvent(5, 10);
		cnEvent.SendEvent(cnEvent2);
		Transform transform = (Transform)cnEvent2[0];
		ownstatus = transform.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		status = transform.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		bOldLockCursor = Screen.lockCursor;
		Screen.lockCursor = false;
		int iNPC_ID = (int)recEvent[0];
		int num = (int)recEvent[1];
		tNpc = (Transform)recEvent[2];
		sP_CL2FE_REQ_PC_VENDOR_START sP_CL2FE_REQ_PC_VENDOR_START2 = default;
		sP_CL2FE_REQ_PC_VENDOR_START2.iNPC_ID = iNPC_ID;
		sP_CL2FE_REQ_PC_VENDOR_START2.iVendorID = num;
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_VENDOR_START)), 318767152, sP_CL2FE_REQ_PC_VENDOR_START2);
		Panel_Vendor panel_Vendor = GetComponent(typeof(Panel_Vendor)) as Panel_Vendor;
		panel_Vendor.SetNpc(tNpc);
		recEvent.iReturn = 1;
		Logger.Log("SetVendorNpc");
		panelVendor.ShowWindow();
		panelPC.ActiveInventoryTab = 0;
		panelPC.ShowWindow();
		panelEq.ShowWindow();
	}

	private void ReceiveGoToStuff(cnEvent myevent)
	{
		Exit();
	}

	private void Send(bool send)
	{
		bSend = send;
		panelVendor.bSend = send;
		panelPC.bSend = send;
		panelEq.bSend = send;
	}

	private void ClickHelp()
	{
		cnEvent sendevent = new cnEvent(2, 21);
		cnEvent.SendEvent(sendevent, 24);
	}

	public void DeleteItem(cnEvent myevent)
	{
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem = (InventoryManagerScript.PlayerInventoryItem)myevent[1];
		iDeleteItem = playerInventoryItem.SlotID;
		cnSystemMessageElement cnSystemMessageElement2 = cnSystemMessageManager.SendSystemMessageBox(gameObject, 153, "DeleteItemOk", "", (string[])null);
		cnSystemMessageElement2.IconTexture = playerInventoryItem.icon;
		if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
		{
			cnSystemMessageElement2.iDeleteNums = playerInventoryItem.iOpt;
		}
	}

	private void DeleteItemOk()
	{
		sP_CL2FE_REQ_PC_ITEM_DELETE sP_CL2FE_REQ_PC_ITEM_DELETE2 = default;
		sP_CL2FE_REQ_PC_ITEM_DELETE2.iSlotNum = iDeleteItem;
		sP_CL2FE_REQ_PC_ITEM_DELETE2.eIL = 1;
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ITEM_DELETE)), 318767129, sP_CL2FE_REQ_PC_ITEM_DELETE2);
		Send(send: true);
	}

	public void HammerItem(cnEvent myevent)
	{
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem = (InventoryManagerScript.PlayerInventoryItem)myevent[1];
		iHammerItem = playerInventoryItem.SlotID;
		cnSystemMessageElement cnSystemMessageElement2 = cnSystemMessageManager.SendSystemMessageBox(gameObject, 257, "HammerItemOk", "", (string[])null);
		cnSystemMessageElement2.IconTexture = playerInventoryItem.icon;
	}

	private void HammerItemOk()
	{
		sP_CL2FE_REQ_PC_DISASSEMBLE_ITEM sP_CL2FE_REQ_PC_DISASSEMBLE_ITEM2 = default;
		sP_CL2FE_REQ_PC_DISASSEMBLE_ITEM2.iItemSlot = iHammerItem;
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_DISASSEMBLE_ITEM)), 318767266, sP_CL2FE_REQ_PC_DISASSEMBLE_ITEM2);
		Send(send: true);
	}
}

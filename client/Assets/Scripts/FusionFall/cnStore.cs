using System.Runtime.InteropServices;
using UnityEngine;

internal class cnStore : MonoBehaviour
{
	public enum eStoreMode
	{
		eMyStore,
		eUserStore,
		eReturnStore
	}

	public enum FuncType
	{
		InitMode,
		GotoMain,
		SetItem,
		Unregist,
		Buy,
		SetItemTaros,
		OpenStore,
		StoreStateChange,
		Max
	}

	public delegate void ManagerFunc(cnEvent myevent);

	public delegate void delScroll(float fVal);

	private cnAvatarStatus status;

	private cnOwnAvatarStatus ownstatus;

	private Status mystatus;

	private Status userstatus;

	private Transform tNpc;

	private bool bSend;

	private bool bOldLockCursor;

	private Panel_UserStore panelStore;

	private Panel_PCStuffScript panelPC;

	private Panel_Equip panelEq;

	private int iDeleteItem;

	private int iHammerItem;

	private int iMaxSlot;

	private int iUserID;

	private int iStoreOpenItemSlot;

	private int iMode;

	private bool bOpenStroe;

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[8];

	public delScroll pDelScroll;

	private InventoryManagerScript.PlayerInventoryItem pEquipItem;

	public void Awake()
	{
		arrayCallFunc[0] = ReceiveInitMode;
		arrayCallFunc[1] = ReceiveGotoMain;
		arrayCallFunc[2] = ReceiveSetItem;
		arrayCallFunc[3] = ReceiveUnregist;
		arrayCallFunc[5] = ReceiveSetItemTaros;
		arrayCallFunc[6] = ReceiveOpenStore;
		arrayCallFunc[4] = ReceiveBuy;
		arrayCallFunc[7] = ReceiceStoreStateChange;
	}

	private void Start()
	{
		if (panelStore == null)
		{
			panelStore = GetComponent(typeof(Panel_UserStore)) as Panel_UserStore;
		}
		if (panelPC == null)
		{
			panelPC = GetComponent(typeof(Panel_PCStuffScript)) as Panel_PCStuffScript;
		}
		if (panelEq == null)
		{
			panelEq = GetComponent(typeof(Panel_Equip)) as Panel_Equip;
		}
		pDelScroll = panelPC.Scroll;
	}

	private void Exit()
	{
		if (iMode == 1)
		{
			ReceiveExit();
			return;
		}
		sP_CL2FE_PC_STREETSTALL_REQ_CANCEL sP_CL2FE_PC_STREETSTALL_REQ_CANCEL2 = default;
		sP_CL2FE_PC_STREETSTALL_REQ_CANCEL2.iPC_ID = mystatus.iID;
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_PC_STREETSTALL_REQ_CANCEL)), 318767250, sP_CL2FE_PC_STREETSTALL_REQ_CANCEL2);
		Send(send: true);
	}

	private void ReceiveExit()
	{
		cnEvent sendevent = new cnEvent(11, 0);
		cnEvent.SendEvent(sendevent, 10);
		Screen.lockCursor = bOldLockCursor;
		sendevent = new cnEvent(2, 1);
		cnEvent.SendEvent(sendevent);
		SoundUtil.StopUIModeSound();
		panelStore.FreeAssets();
	}

	private void ReceiveInitMode(cnEvent myevent)
	{
		iMode = (int)myevent[0];
		if (panelStore == null)
		{
			panelStore = GetComponent(typeof(Panel_UserStore)) as Panel_UserStore;
		}
		if (panelPC == null)
		{
			panelPC = GetComponent(typeof(Panel_PCStuffScript)) as Panel_PCStuffScript;
		}
		if (panelEq == null)
		{
			panelEq = GetComponent(typeof(Panel_Equip)) as Panel_Equip;
		}
		panelPC.ActiveInventoryTab = 0;
		cnEvent cnEvent2 = new cnEvent(5, 10);
		cnEvent.SendEvent(cnEvent2);
		Transform transform = (Transform)cnEvent2[0];
		ownstatus = transform.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		status = transform.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		mystatus = transform.GetComponent(typeof(Status)) as Status;
		panelStore.ShowWindow();
		panelPC.ShowWindow();
		panelEq.ShowWindow();
		panelStore.SetMode(myevent);
		bOldLockCursor = Screen.lockCursor;
		Screen.lockCursor = false;
		if (iMode == 1)
		{
			iUserID = (int)myevent[1];
			Transform transform2 = UserContainer.SearchPlayer(iUserID);
			if ((bool)transform2)
			{
				userstatus = transform2.GetComponent(typeof(Status)) as Status;
			}
			sP_CL2FE_PC_STREETSTALL_REQ_ITEM_LIST sP_CL2FE_PC_STREETSTALL_REQ_ITEM_LIST2 = default;
			sP_CL2FE_PC_STREETSTALL_REQ_ITEM_LIST2.iStreetStallPC_ID = iUserID;
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_PC_STREETSTALL_REQ_ITEM_LIST)), 318767254, sP_CL2FE_PC_STREETSTALL_REQ_ITEM_LIST2);
			Send(send: true);
		}
		else if (iMode == 0)
		{
			bOpenStroe = false;
			iStoreOpenItemSlot = (int)myevent[1];
			sP_CL2FE_PC_STREETSTALL_REQ_READY sP_CL2FE_PC_STREETSTALL_REQ_READY2 = default;
			sP_CL2FE_PC_STREETSTALL_REQ_READY2.iStreetStallItemInvenSlotNum = iStoreOpenItemSlot;
			Logger.Log("ReceiveInitMode slot " + iStoreOpenItemSlot);
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_PC_STREETSTALL_REQ_READY)), 318767249, sP_CL2FE_PC_STREETSTALL_REQ_READY2);
			Send(send: true);
		}
	}

	private void ReceiveGotoMain(cnEvent myevent)
	{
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
		if (pEquipItem != null)
		{
			panelStore.SetItemTaros(pEquipItem);
			pEquipItem = null;
		}
		if (panelPC.bInArea)
		{
			pDelScroll = panelPC.Scroll;
		}
		else if (panelStore.bInArea)
		{
			pDelScroll = panelStore.Scroll;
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
		case 822083641u:
			Send(send: false);
			break;
		case 822083847u:
		{
			Send(send: false);
			sP_FE2CL_PC_STREETSTALL_REP_READY_SUCC structT8 = csSocketData2.GetStructT<sP_FE2CL_PC_STREETSTALL_REP_READY_SUCC>(0);
			panelStore.SetReady(structT8);
			iMaxSlot = structT8.iItemListCountMax;
			Logger.Log("P_FE2CL_PC_STREETSTALL_REP_READY_SUCC iMaxSlot " + iMaxSlot);
			cnEvent sendevent2 = new cnEvent(11, 0);
			cnEvent.SendEvent(sendevent2, 6);
			break;
		}
		case 822083848u:
			Logger.Log("P_FE2CL_PC_STREETSTALL_REP_READY_FAIL " + csSocketData2.GetStructT<sP_FE2CL_PC_STREETSTALL_REP_READY_FAIL>(0).iErrorCode);
			Send(send: false);
			break;
		case 822083849u:
		{
			Logger.Log("P_FE2CL_PC_STREETSTALL_REP_CANCEL_SUCC ");
			Send(send: false);
			sP_FE2CL_PC_STREETSTALL_REP_CANCEL_SUCC structT9 = csSocketData2.GetStructT<sP_FE2CL_PC_STREETSTALL_REP_CANCEL_SUCC>(0);
			ReceiveExit();
			break;
		}
		case 822083850u:
			Logger.Log("P_FE2CL_PC_STREETSTALL_REP_CANCEL_FAIL " + csSocketData2.GetStructT<sP_FE2CL_PC_STREETSTALL_REP_CANCEL_FAIL>(0).iErrorCode);
			Send(send: false);
			break;
		case 822083857u:
		{
			Logger.Log("P_FE2CL_PC_STREETSTALL_REP_ITEM_LIST ");
			sP_FE2CL_PC_STREETSTALL_REP_ITEM_LIST structT6 = csSocketData2.GetStructT<sP_FE2CL_PC_STREETSTALL_REP_ITEM_LIST>(0);
			for (int i = 0; i < structT6.iItemListCount; i++)
			{
				sCNStreetStall_ItemInfo_for_Client structT7 = csSocketData2.GetStructT<sCNStreetStall_ItemInfo_for_Client>(Marshal.SizeOf(typeof(sP_FE2CL_PC_STREETSTALL_REP_ITEM_LIST)) + Marshal.SizeOf(typeof(sCNStreetStall_ItemInfo_for_Client)) * i);
				panelStore.SetListItem(structT7);
			}
			cnEvent sendevent = new cnEvent(11, 0);
			cnEvent.SendEvent(sendevent, 6);
			panelStore.ShowListItem();
			Send(send: false);
			break;
		}
		case 822083858u:
			Logger.Log("P_FE2CL_PC_STREETSTALL_REP_ITEM_LIST_FAIL " + csSocketData2.GetStructT<sP_FE2CL_PC_STREETSTALL_REP_ITEM_LIST_FAIL>(0).iErrorCode);
			Send(send: false);
			break;
		case 822083851u:
		{
			Logger.Log("P_FE2CL_PC_STREETSTALL_REP_REGIST_ITEM_SUCC ");
			sP_FE2CL_PC_STREETSTALL_REP_REGIST_ITEM_SUCC structT5 = csSocketData2.GetStructT<sP_FE2CL_PC_STREETSTALL_REP_REGIST_ITEM_SUCC>(0);
			panelStore.RegistItem(structT5);
			Send(send: false);
			break;
		}
		case 822083852u:
			Logger.Log("P_FE2CL_PC_STREETSTALL_REP_REGIST_ITEM_FAIL " + csSocketData2.GetStructT<sP_FE2CL_PC_STREETSTALL_REP_REGIST_ITEM_FAIL>(0).iErrorCode);
			Send(send: false);
			break;
		case 822083853u:
		{
			Logger.Log("P_FE2CL_PC_STREETSTALL_REP_UNREGIST_ITEM_SUCC ");
			sP_FE2CL_PC_STREETSTALL_REP_UNREGIST_ITEM_SUCC structT4 = csSocketData2.GetStructT<sP_FE2CL_PC_STREETSTALL_REP_UNREGIST_ITEM_SUCC>(0);
			panelStore.UnregistItem(structT4);
			Send(send: false);
			break;
		}
		case 822083854u:
			Logger.Log("P_FE2CL_PC_STREETSTALL_REP_UNREGIST_ITEM_FAIL " + csSocketData2.GetStructT<sP_FE2CL_PC_STREETSTALL_REP_UNREGIST_ITEM_FAIL>(0).iErrorCode);
			Send(send: false);
			break;
		case 822083859u:
		{
			Logger.Log("P_FE2CL_PC_STREETSTALL_REP_ITEM_BUY_SUCC_BUYER ");
			sP_FE2CL_PC_STREETSTALL_REP_ITEM_BUY_SUCC_BUYER structT3 = csSocketData2.GetStructT<sP_FE2CL_PC_STREETSTALL_REP_ITEM_BUY_SUCC_BUYER>(0);
			ownstatus.iTaros = structT3.iPC_Candy;
			cnEvent cnEvent4 = new cnEvent(5, 16, 2);
			cnEvent4[0] = 1;
			cnEvent4[1] = 0;
			cnEvent4[2] = structT3.iPC_ItemInvenSlotNum;
			cnEvent4[3] = structT3.PC_Item;
			cnEvent.SendEvent(cnEvent4);
			cnEvent4 = new cnEvent(11, 0);
			cnEvent.SendEvent(cnEvent4, 6);
			panelStore.SellItem(structT3.iItemListNum);
			panelStore.ShowListItem();
			Send(send: false);
			break;
		}
		case 822083860u:
		{
			Logger.Log("P_FE2CL_PC_STREETSTALL_REP_ITEM_BUY_SUCC_SELLER ");
			sP_FE2CL_PC_STREETSTALL_REP_ITEM_BUY_SUCC_SELLER structT2 = csSocketData2.GetStructT<sP_FE2CL_PC_STREETSTALL_REP_ITEM_BUY_SUCC_SELLER>(0);
			ownstatus.iTaros = structT2.iStreetStallPC_Candy;
			panelStore.SellItem(structT2.iItemListNum);
			cnEvent cnEvent3 = new cnEvent(5, 16, 2);
			cnEvent3[0] = 1;
			cnEvent3[1] = 0;
			cnEvent3[2] = structT2.iStreetStallPC_ItemInvenSlotNum;
			cnEvent3[3] = structT2.StreetStallPC_Item;
			cnEvent.SendEvent(cnEvent3);
			Send(send: false);
			break;
		}
		case 822083861u:
			Logger.Log("P_FE2CL_PC_STREETSTALL_REP_ITEM_BUY_FAIL " + csSocketData2.GetStructT<sP_FE2CL_PC_STREETSTALL_REP_ITEM_BUY_FAIL>(0).iErrorCode);
			Send(send: false);
			break;
		case 822083855u:
		{
			Logger.Log("P_FE2CL_PC_STREETSTALL_REP_SALE_START_SUCC ");
			sP_FE2CL_PC_STREETSTALL_REP_SALE_START_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_PC_STREETSTALL_REP_SALE_START_SUCC>(0);
			Send(send: false);
			cnEvent cnEvent2 = new cnEvent(5, 16, 2);
			cnEvent2[0] = 1;
			cnEvent2[1] = 0;
			cnEvent2[2] = structT.iStreetStallItemInvenSlotNum;
			cnEvent2[3] = structT.OpenItem;
			cnEvent.SendEvent(cnEvent2);
			cnEvent2 = new cnEvent(11, 0);
			cnEvent.SendEvent(cnEvent2, 6);
			panelStore.StoreStart();
			bOpenStroe = true;
			break;
		}
		case 822083856u:
			Logger.Log("P_FE2CL_PC_STREETSTALL_REP_SALE_START_FAIL " + csSocketData2.GetStructT<sP_FE2CL_PC_STREETSTALL_REP_SALE_START_FAIL>(0).iErrorCode);
			Send(send: false);
			break;
		case 822083882u:
		case 822083883u:
			Send(send: false);
			break;
		}
	}

	private void ReceiveSetItem(cnEvent myEvent)
	{
		int iItemInvenSlotNum = (int)myEvent[0];
		int num = (int)myEvent[1];
		int num2 = (int)myEvent[2];
		int iOpt = (int)myEvent[3];
		int num3 = (int)myEvent[4];
		int iPrice = (int)myEvent[5];
		Logger.Log("SetItem ");
		sP_CL2FE_PC_STREETSTALL_REQ_REGIST_ITEM sP_CL2FE_PC_STREETSTALL_REQ_REGIST_ITEM2 = default;
		sP_CL2FE_PC_STREETSTALL_REQ_REGIST_ITEM2.iItemInvenSlotNum = iItemInvenSlotNum;
		sP_CL2FE_PC_STREETSTALL_REQ_REGIST_ITEM2.iItemListNum = num3;
		sP_CL2FE_PC_STREETSTALL_REQ_REGIST_ITEM2.iPrice = iPrice;
		sP_CL2FE_PC_STREETSTALL_REQ_REGIST_ITEM2.Item.iID = (short)num;
		sP_CL2FE_PC_STREETSTALL_REQ_REGIST_ITEM2.Item.iOpt = iOpt;
		sP_CL2FE_PC_STREETSTALL_REQ_REGIST_ITEM2.Item.iType = (short)num2;
		sP_CL2FE_PC_STREETSTALL_REQ_REGIST_ITEM2.Item.iTimeLimit = 0;
		if (iMode == 0 && bOpenStroe)
		{
			cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_Ok, null, null, null, "Can't Regist item.");
			return;
		}
		if (num3 >= iMaxSlot)
		{
			cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_Ok, null, null, null, "Can't Regist item.(Over Item)");
			return;
		}
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_PC_STREETSTALL_REQ_REGIST_ITEM)), 318767251, sP_CL2FE_PC_STREETSTALL_REQ_REGIST_ITEM2);
		Send(send: true);
	}

	private void ReceiveUnregist(cnEvent myEvent)
	{
		int iItemListNum = (int)myEvent[0];
		sP_CL2FE_PC_STREETSTALL_REQ_UNREGIST_ITEM sP_CL2FE_PC_STREETSTALL_REQ_UNREGIST_ITEM2 = default;
		sP_CL2FE_PC_STREETSTALL_REQ_UNREGIST_ITEM2.iItemListNum = iItemListNum;
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_PC_STREETSTALL_REQ_UNREGIST_ITEM)), 318767252, sP_CL2FE_PC_STREETSTALL_REQ_UNREGIST_ITEM2);
		Send(send: true);
	}

	private void ReceiveBuy(cnEvent myEvent)
	{
		int num = (int)myEvent[0];
		int num2 = (int)myEvent[1];
		Logger.Log("ReceiveBuy(cnEvent myEvent) iItemListNum " + num + " iCost " + num2);
		cnEvent cnEvent2 = new cnEvent(5, 16, 6);
		cnEvent.SendEvent(cnEvent2, 1, 0);
		int num3 = (int)cnEvent2[0];
		if (num2 <= ownstatus.iTaros && num3 >= 0)
		{
			sP_CL2FE_PC_STREETSTALL_REQ_ITEM_BUY sP_CL2FE_PC_STREETSTALL_REQ_ITEM_BUY2 = default;
			sP_CL2FE_PC_STREETSTALL_REQ_ITEM_BUY2.iEmptyInvenSlotNum = num3;
			sP_CL2FE_PC_STREETSTALL_REQ_ITEM_BUY2.iItemListNum = num;
			sP_CL2FE_PC_STREETSTALL_REQ_ITEM_BUY2.iStreetStallPC_ID = userstatus.iID;
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_PC_STREETSTALL_REQ_ITEM_BUY)), 318767255, sP_CL2FE_PC_STREETSTALL_REQ_ITEM_BUY2);
			Send(send: true);
		}
	}

	private void ReceiveOpenStore(cnEvent myEvent)
	{
		sP_CL2FE_PC_STREETSTALL_REQ_SALE_START sP_CL2FE_PC_STREETSTALL_REQ_SALE_START2 = default;
		sP_CL2FE_PC_STREETSTALL_REQ_SALE_START2.iStreetStallItemInvenSlotNum = iStoreOpenItemSlot;
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_PC_STREETSTALL_REQ_SALE_START)), 318767253, sP_CL2FE_PC_STREETSTALL_REQ_SALE_START2);
		Send(send: true);
	}

	private void ReceiveSetItemTaros(cnEvent myEvent)
	{
		int num = (int)myEvent[0];
		pEquipItem = (InventoryManagerScript.PlayerInventoryItem)myEvent[1];
	}

	private void ReceiceStoreStateChange(cnEvent myEvent)
	{
		if (iMode == 1)
		{
			int num = (int)myEvent[0];
			int num2 = (int)myEvent[1];
			if (userstatus.iID == num && num2 == 0)
			{
				cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_Ok, null, null, null, TextManager.GetStr("Store Close"));
				ReceiveExit();
			}
		}
	}

	public void Cancel()
	{
	}

	private void ReceiveGoToStuff(cnEvent myevent)
	{
		Exit();
	}

	private void Send(bool send)
	{
		bSend = send;
		panelStore.bSend = send;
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

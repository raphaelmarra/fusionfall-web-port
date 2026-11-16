using System.Runtime.InteropServices;
using UnityEngine;

internal class cnBank : MonoBehaviour
{
	public enum FuncType
	{
		Init,
		ItemMove,
		UseItem,
		Max
	}

	public delegate void ManagerFunc(cnEvent myevent);

	public delegate void delScroll(float fVal);

	private cnAvatarStatus status;

	private cnOwnAvatarStatus ownstatus;

	private Transform tNpc;

	private bool bSend;

	private bool bOldLockCursor;

	private Panel_BankScript panelBank;

	private Panel_PCStuffScript panelPC;

	private Panel_Equip eqScript;

	private int iDeleteItem;

	private int iHammerItem;

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[3];

	public delScroll pDelScroll;

	public void Awake()
	{
		arrayCallFunc[0] = ReceiveBankStart;
		arrayCallFunc[1] = ReceiveItemMove;
		arrayCallFunc[2] = UseItem;
		panelBank = GetComponent(typeof(Panel_BankScript)) as Panel_BankScript;
		panelPC = GetComponent(typeof(Panel_PCStuffScript)) as Panel_PCStuffScript;
		eqScript = GetComponent(typeof(Panel_Equip)) as Panel_Equip;
	}

	private void Start()
	{
		pDelScroll = panelPC.Scroll;
	}

	public void UseItem(cnEvent recEvent)
	{
		cnEvent cnEvent2 = new cnEvent(5, 16, 0);
		cnEvent.SendEvent(cnEvent2, 1, 0, (int)recEvent[0]);
		OCSlotEntity oCSlotEntity = (OCSlotEntity)cnEvent2[0];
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
					BankOut();
				}
			}
		}
		if (panelPC.bInArea)
		{
			pDelScroll = panelPC.Scroll;
		}
		else if (panelBank.bInArea)
		{
			pDelScroll = panelBank.Scroll;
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
				BankOut();
			}
		}
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
	}

	public void ReceivePacket(cnEvent recEvent)
	{
		csSocketData csSocketData2 = (csSocketData)recEvent[0];
		if (csSocketData2 == null)
		{
			return;
		}
		switch (csSocketData2.GetPacketType())
		{
		case 822083670u:
		{
			sP_FE2CL_REP_PC_BANK_OPEN_SUCC structT2 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_BANK_OPEN_SUCC>(0);
			cnEvent sendevent2 = new cnEvent(5, 16, 4);
			cnEvent.SendEvent(sendevent2, 3, 0, structT2.aBank);
			sendevent2 = new cnEvent(11, 0);
			cnEvent.SendEvent(sendevent2, 1);
			Send(send: false);
			if (structT2.iExtraBank == 1)
			{
				panelBank.Half = false;
			}
			else
			{
				panelBank.Half = true;
			}
			break;
		}
		case 822083709u:
			Logger.Log("csDefines.P_FE2CL_REP_ITEM_CHEST_OPEN_SUCC");
			Send(send: false);
			recEvent.iReturn = 1;
			break;
		case 822083671u:
			BankOut();
			break;
		case 822083672u:
			BankOut();
			break;
		case 822083673u:
			BankOut();
			break;
		case 822083610u:
		{
			sP_FE2CL_PC_ITEM_MOVE_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_PC_ITEM_MOVE_SUCC>(0);
			cnEvent sendevent = new cnEvent(11, 1);
			cnEvent.SendEvent(sendevent, structT.eFrom, structT.iFromSlotNum, structT.eTo, structT.iToSlotNum);
			Send(send: false);
			break;
		}
		case 822083641u:
		case 822083882u:
		case 822083883u:
			Send(send: false);
			break;
		}
	}

	private void ReceiveItemMove(cnEvent myevent)
	{
		sP_CL2FE_REQ_ITEM_MOVE sP_CL2FE_REQ_ITEM_MOVE2 = default;
		sP_CL2FE_REQ_ITEM_MOVE2.eFrom = (int)myevent[0];
		sP_CL2FE_REQ_ITEM_MOVE2.iFromSlotNum = (int)myevent[1];
		sP_CL2FE_REQ_ITEM_MOVE2.eTo = (int)myevent[2];
		sP_CL2FE_REQ_ITEM_MOVE2.iToSlotNum = (int)myevent[3];
		if (sP_CL2FE_REQ_ITEM_MOVE2.eFrom != sP_CL2FE_REQ_ITEM_MOVE2.eTo || sP_CL2FE_REQ_ITEM_MOVE2.iFromSlotNum != sP_CL2FE_REQ_ITEM_MOVE2.iToSlotNum)
		{
			cnEvent cnEvent2 = new cnEvent(5, 16, 0);
			if (sP_CL2FE_REQ_ITEM_MOVE2.eFrom == 1)
			{
				cnEvent.SendEvent(cnEvent2, 1, 0, sP_CL2FE_REQ_ITEM_MOVE2.iFromSlotNum);
			}
			else
			{
				cnEvent.SendEvent(cnEvent2, 3, 0, sP_CL2FE_REQ_ITEM_MOVE2.iFromSlotNum);
			}
			OCSlotEntity oCSlotEntity = (OCSlotEntity)cnEvent2[0];
			if (oCSlotEntity != null)
			{
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_ITEM_MOVE)), 318767114, sP_CL2FE_REQ_ITEM_MOVE2);
				myevent.iReturn = 1;
				Send(send: true);
			}
		}
	}

	public void BankOut()
	{
		cnEvent sendevent = new cnEvent(11, 0);
		cnEvent.SendEvent(sendevent, 10);
		Send(send: false);
		Screen.lockCursor = bOldLockCursor;
		sendevent = new cnEvent(2, 1);
		cnEvent.SendEvent(sendevent);
		SoundUtil.StopUIModeSound();
		panelBank.FreeAssets();
	}

	public void ReceiveBankStart(cnEvent recEvent)
	{
		SoundUtil.PlayUIModeSound();
		bOldLockCursor = Screen.lockCursor;
		Screen.lockCursor = false;
		Send(send: false);
		Transform player = UserContainer.GetPlayer();
		ownstatus = player.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		this.status = player.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		Status status = player.GetComponent(typeof(Status)) as Status;
		sP_CL2FE_REQ_PC_BANK_OPEN sP_CL2FE_REQ_PC_BANK_OPEN2 = default;
		sP_CL2FE_REQ_PC_BANK_OPEN2.iPC_ID = status.iID;
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_BANK_OPEN)), 318767150, sP_CL2FE_REQ_PC_BANK_OPEN2);
		Send(send: true);
		recEvent.iReturn = 1;
		panelPC.ActiveInventoryTab = 0;
		panelBank.ShowWindow();
		panelPC.ShowWindow();
		eqScript.ShowWindow();
	}

	private void Send(bool send)
	{
		bSend = send;
		panelBank.bSend = send;
		panelPC.bSend = send;
		eqScript.bSend = send;
	}

	private void ClickHelp()
	{
		cnEvent sendevent = new cnEvent(2, 21);
		cnEvent.SendEvent(sendevent, 3);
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

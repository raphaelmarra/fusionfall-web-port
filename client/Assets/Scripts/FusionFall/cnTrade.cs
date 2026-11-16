using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;

internal class cnTrade : MonoBehaviour
{
	public enum FuncType
	{
		SetTrade,
		Init,
		Confirm,
		Exit,
		SetTaros,
		Unregist,
		Max
	}

	public enum TradeStatus
	{
		Trade_Wait,
		Trade_Trade
	}

	public delegate void ManagerFunc(cnEvent myevent);

	public delegate void delScroll(float fVal);

	private cnAvatarStatus status;

	private cnOwnAvatarStatus ownstatus;

	private Status baseStatus;

	public GUISkin pMenuSkin;

	private int iFrom;

	private int iTo;

	private int iMyID;

	private bool bTreadReq;

	private bool bOfferCancel;

	private bool bSend;

	private bool bOldLockCursor;

	private int iDeleteItem;

	private int iHammerItem;

	public Rect PopupRect;

	public Rect PopupTextRect;

	public Rect OkRect;

	public Texture IconTexture;

	private ManagerFunc[] arrayCallFunc;

	public delScroll pDelScroll;

	private Panel_Trade panelTrade;

	private Panel_PCStuffScript panelPC;

	private Panel_Equip panelEQ;

	private MenuChatScript mcScript;

	private ArrayList mItemList;

	public TradeStatus tStatus;

	public cnTrade()
	{
		ref Rect popupRect = ref PopupRect;
		popupRect = new Rect(0f, 0f, 520f, 164f);
		PopupRect = PopupRect;
		ref Rect popupTextRect = ref PopupTextRect;
		popupTextRect = new Rect(140f, 20f, 340f, 104f);
		PopupTextRect = PopupTextRect;
		ref Rect okRect = ref OkRect;
		okRect = new Rect(205f, 124f, 110f, 25f);
		OkRect = OkRect;
		arrayCallFunc = new ManagerFunc[6];
		mItemList = new ArrayList();
		base._002Ector();
	}

	public void Awake()
	{
		Logger.Log("Trade Awake ");
		arrayCallFunc[0] = ReceiveSetTrade;
		arrayCallFunc[1] = ReceiveInit;
		arrayCallFunc[2] = ReceiveConfirm;
		arrayCallFunc[3] = ReceiveExit;
		arrayCallFunc[4] = ReceiveSetTaros;
		arrayCallFunc[5] = ReceiveUnregits;
	}

	private void Start()
	{
		panelTrade = GetComponent(typeof(Panel_Trade)) as Panel_Trade;
		panelPC = GetComponent(typeof(Panel_PCStuffScript)) as Panel_PCStuffScript;
		mcScript = GetComponent(typeof(MenuChatScript)) as MenuChatScript;
		panelEQ = GetComponent(typeof(Panel_Equip)) as Panel_Equip;
		pDelScroll = panelPC.Scroll;
	}

	private void Update()
	{
		if (GameCondition.IsEventCondition(eCondition.eC_Combat))
		{
			CloseDlg();
			cnGUINanocom.SendMessageBox(gameObject, 0, "Your trade has been cancelled because combat has started.", 1, (object)null, "", "", (string[])null);
		}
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
			if (!bSend && cnEvent2.iReturn == 1)
			{
				cnEvent2 = new cnEvent(11, 13);
				cnEvent.SendEvent(cnEvent2);
				if ((int)cnEvent2[0] == 0)
				{
					TradeOff();
				}
			}
		}
		if (panelPC.bInArea)
		{
			pDelScroll = panelPC.Scroll;
		}
		else if (panelTrade.bInArea)
		{
			pDelScroll = panelTrade.Scroll;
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
				TradeOff();
			}
		}
	}

	public void ReceiveEvent(cnEvent myevent)
	{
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
		case 822083652u:
		{
			sP_FE2CL_REP_PC_TRADE_OFFER_SUCC structT7 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_TRADE_OFFER_SUCC>(0);
			if (structT7.iID_From != iFrom || structT7.iID_To != iTo)
			{
				Logger.Log("csDefines.P_FE2CL_REP_PC_TRADE_OFFER: " + structT7.iID_From + " " + iFrom + " " + structT7.iID_To + " " + iTo);
				sP_CL2FE_REQ_PC_TRADE_OFFER_CANCEL sP_CL2FE_REQ_PC_TRADE_OFFER_CANCEL2 = default;
				sP_CL2FE_REQ_PC_TRADE_OFFER_CANCEL2.iID_From = structT7.iID_From;
				sP_CL2FE_REQ_PC_TRADE_OFFER_CANCEL2.iID_To = structT7.iID_To;
				sP_CL2FE_REQ_PC_TRADE_OFFER_CANCEL2.iID_Request = iMyID;
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TRADE_OFFER_CANCEL)), 318767139, sP_CL2FE_REQ_PC_TRADE_OFFER_CANCEL2);
				myEvent.iReturn = 1;
			}
			Send(send: false);
			break;
		}
		case 822083653u:
		{
			Logger.Log(" csDefines.P_FE2CL_REP_PC_TRADE_OFFER_REFUSAL");
			if (tStatus == TradeStatus.Trade_Wait)
			{
				TradeOut();
				break;
			}
			if (csSocketData2.GetStructT<sP_FE2CL_REP_PC_TRADE_OFFER_REFUSAL>(0).iID_Request == iMyID)
			{
				if (!bOfferCancel)
				{
					TradeOut();
				}
				break;
			}
			bOfferCancel = true;
			cnEvent cnEvent7 = new cnEvent(5, 2);
			cnEvent.SendEvent(cnEvent7, iTo);
			Transform transform5 = (Transform)cnEvent7[0];
			if (transform5 != null)
			{
				cnAvatarStatus cnAvatarStatus6 = transform5.gameObject.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnGUINanocom.SendMessageBox(gameObject, 0, 27, 1, null, "", "", cnAvatarStatus6.szFirstName + " " + cnAvatarStatus6.szLastName);
			}
			else
			{
				cnGUINanocom.SendMessageBox(gameObject, 0, 27, 1, null, "", "", "unknow");
			}
			Send(send: false);
			myEvent.iReturn = 1;
			break;
		}
		case 822083654u:
		{
			if (csSocketData2.GetStructT<sP_FE2CL_REP_PC_TRADE_OFFER_ABORT>(0).iID_Request == iMyID)
			{
				if (!bOfferCancel)
				{
					TradeOut();
				}
				break;
			}
			bOfferCancel = true;
			cnEvent cnEvent3 = new cnEvent(5, 2);
			cnEvent.SendEvent(cnEvent3, iTo);
			Transform transform = (Transform)cnEvent3[0];
			if ((bool)transform)
			{
				cnAvatarStatus cnAvatarStatus2 = transform.gameObject.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 28, "TradeOut", "", cnAvatarStatus2.szFirstName);
			}
			else
			{
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 28, "TradeOut", "", "none");
			}
			Send(send: false);
			myEvent.iReturn = 1;
			break;
		}
		case 822083651u:
		{
			if (csSocketData2.GetStructT<sP_FE2CL_REP_PC_TRADE_OFFER_CANCEL>(0).iID_Request == iMyID)
			{
				TradeOut();
				break;
			}
			bOfferCancel = true;
			cnEvent cnEvent6 = new cnEvent(5, 2);
			cnEvent.SendEvent(cnEvent6, iTo);
			Transform transform4 = (Transform)cnEvent6[0];
			if ((bool)transform4)
			{
				cnAvatarStatus cnAvatarStatus5 = transform4.gameObject.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 29, "TradeOut", "", cnAvatarStatus5.szFirstName);
			}
			else
			{
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 29, "TradeOut", "", "none");
			}
			Send(send: false);
			myEvent.iReturn = 1;
			break;
		}
		case 822083655u:
		{
			sP_FE2CL_REP_PC_TRADE_CONFIRM structT10 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_TRADE_CONFIRM>(0);
			if ((!bTreadReq && structT10.iID_To == structT10.iID_Request) || (bTreadReq && structT10.iID_From == structT10.iID_Request))
			{
				panelTrade.UserReady = true;
			}
			else
			{
				panelTrade.OwnReady = true;
			}
			Send(send: false);
			myEvent.iReturn = 1;
			break;
		}
		case 822083656u:
		{
			sP_FE2CL_REP_PC_TRADE_CONFIRM_CANCEL structT4 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_TRADE_CONFIRM_CANCEL>(0);
			if (structT4.iID_Request == iMyID)
			{
				TradeOut();
				break;
			}
			bOfferCancel = true;
			cnEvent cnEvent4 = new cnEvent(5, 2);
			cnEvent.SendEvent(cnEvent4, structT4.iID_Request);
			Transform transform2 = (Transform)cnEvent4[0];
			if ((bool)transform2)
			{
				cnAvatarStatus cnAvatarStatus3 = transform2.gameObject.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 30, "TradeOut", "", cnAvatarStatus3.szFirstName);
			}
			else
			{
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 30, "TradeOut", "", "none");
			}
			Send(send: false);
			myEvent.iReturn = 1;
			break;
		}
		case 822083657u:
		{
			if (csSocketData2.GetStructT<sP_FE2CL_REP_PC_TRADE_CONFIRM_ABORT>(0).iID_Request == iMyID)
			{
				TradeOut();
				break;
			}
			bOfferCancel = true;
			cnEvent cnEvent5 = new cnEvent(5, 2);
			cnEvent.SendEvent(cnEvent5, iTo);
			Transform transform3 = (Transform)cnEvent5[0];
			if ((bool)transform3)
			{
				cnAvatarStatus cnAvatarStatus4 = transform3.gameObject.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 30, "TradeOut", "", cnAvatarStatus4.szFirstName);
			}
			else
			{
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 30, "TradeOut", "", "none");
			}
			Send(send: false);
			myEvent.iReturn = 1;
			break;
		}
		case 822083658u:
		{
			sP_FE2CL_REP_PC_TRADE_CONFIRM_SUCC structT9 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_TRADE_CONFIRM_SUCC>(0);
			ownstatus.iTaros = structT9.iCandy;
			cnEvent sendevent3 = new cnEvent(5, 16, 12);
			cnEvent.SendEvent(sendevent3, structT9.Item);
			mItemList.Clear();
			TradeOut();
			Send(send: false);
			myEvent.iReturn = 1;
			SoundUtil.Playsound("Action_Sucess");
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 160, "", "", (string[])null);
			break;
		}
		case 822083659u:
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 31, "TradeOut", "", (string[])null);
			bOfferCancel = true;
			Send(send: false);
			myEvent.iReturn = 1;
			break;
		case 822083660u:
		{
			sP_FE2CL_REP_PC_TRADE_ITEM_REGISTER_SUCC structT5 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_TRADE_ITEM_REGISTER_SUCC>(0);
			if (iMyID == structT5.iID_Request)
			{
				sItemBase sItemBase3 = default;
				cnEvent sendevent;
				if (structT5.TradeItem.iType == 7)
				{
					sItemBase3.iID = structT5.InvenItem.iID;
					sItemBase3.iType = structT5.InvenItem.iType;
					sItemBase3.iOpt = structT5.InvenItem.iOpt;
					sItemBase3.iTimeLimit = 0;
					if (structT5.InvenItem.iOpt == 0)
					{
						sItemBase3.iID = 0;
					}
					sendevent = new cnEvent(5, 16, 2);
					cnEvent.SendEvent(sendevent, 1, 0, structT5.InvenItem.iInvenNum, sItemBase3);
				}
				else
				{
					sItemBase3.iID = 0;
					sItemBase3.iType = structT5.InvenItem.iType;
					sItemBase3.iOpt = structT5.InvenItem.iOpt;
					sItemBase3.iTimeLimit = 0;
					sendevent = new cnEvent(5, 16, 2);
					cnEvent.SendEvent(sendevent, 1, 0, structT5.TradeItem.iInvenNum, sItemBase3);
				}
				sendevent = new cnEvent(11, 7);
				cnEvent.SendEvent(sendevent, 0, (int)structT5.TradeItem.iID, (int)structT5.TradeItem.iType, structT5.TradeItem.iSlotNum, structT5.TradeItem.iOpt, 0);
				sendevent = new cnEvent(11, 6);
				cnEvent.SendEvent(sendevent);
			}
			else
			{
				Logger.Log("csDefines.P_FE2CL_REP_PC_TRADE_ITEM_REGISTER_SUCC: other");
				cnEvent sendevent = new cnEvent(11, 7);
				cnEvent.SendEvent(sendevent, 1, (int)structT5.TradeItem.iID, (int)structT5.TradeItem.iType, structT5.TradeItem.iSlotNum, structT5.TradeItem.iOpt, 0);
			}
			panelTrade.CancelSubmit();
			myEvent.iReturn = 1;
			Send(send: false);
			SoundUtil.Playsound("Action_Sucess");
			break;
		}
		case 822083661u:
			Logger.Log("sP_FE2CL_REP_PC_TRADE_ITEM_REGISTER_FAIL " + csSocketData2.GetStructT<sP_FE2CL_REP_PC_TRADE_ITEM_REGISTER_FAIL>(0).iErrorCode);
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 32, "RegistFail", "", (string[])null);
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		case 822083662u:
		{
			sP_FE2CL_REP_PC_TRADE_ITEM_UNREGISTER_SUCC structT8 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_TRADE_ITEM_UNREGISTER_SUCC>(0);
			if (iMyID == structT8.iID_Request)
			{
				sItemBase sItemBase4 = default;
				sItemBase4.iID = structT8.InvenItem.iID;
				sItemBase4.iType = structT8.InvenItem.iType;
				sItemBase4.iOpt = structT8.InvenItem.iOpt;
				sItemBase4.iTimeLimit = 0;
				Logger.Log("ReceiveUnregistSucc id " + structT8.TradeItem.iID + " type " + structT8.TradeItem.iType + " opt " + structT8.TradeItem.iOpt + " invennum " + structT8.TradeItem.iInvenNum + " slotnum " + structT8.TradeItem.iSlotNum + " id " + structT8.InvenItem.iID + " type " + structT8.InvenItem.iType + " opt " + structT8.InvenItem.iOpt + " invennum " + structT8.InvenItem.iInvenNum + " slotnum " + structT8.InvenItem.iSlotNum);
				cnEvent sendevent2 = new cnEvent(5, 16, 2);
				cnEvent.SendEvent(sendevent2, 1, 0, structT8.InvenItem.iInvenNum, sItemBase4);
				sendevent2 = new cnEvent(11, 8);
				cnEvent.SendEvent(sendevent2, 0, (int)structT8.TradeItem.iID, (int)structT8.TradeItem.iType, structT8.TradeItem.iSlotNum, structT8.TradeItem.iOpt);
				sendevent2 = new cnEvent(11, 6);
				cnEvent.SendEvent(sendevent2);
			}
			else
			{
				cnEvent sendevent2 = new cnEvent(11, 8);
				cnEvent.SendEvent(sendevent2, 1, (int)structT8.TradeItem.iID, (int)structT8.TradeItem.iType, structT8.TradeItem.iSlotNum, structT8.TradeItem.iOpt);
			}
			panelTrade.CancelSubmit();
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		}
		case 822083663u:
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 33, "RegistFail", "", (string[])null);
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		case 822083664u:
		{
			Panel_Trade panel_Trade = GetComponent(typeof(Panel_Trade)) as Panel_Trade;
			sP_FE2CL_REP_PC_TRADE_CASH_REGISTER_SUCC structT6 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_TRADE_CASH_REGISTER_SUCC>(0);
			if (iMyID == structT6.iID_Request)
			{
				panel_Trade.iOwnMoney = structT6.iCandy;
			}
			else
			{
				panel_Trade.iOtherMoney = structT6.iCandy;
			}
			panelTrade.CancelSubmit();
			myEvent.iReturn = 1;
			Send(send: false);
			SoundUtil.Playsound("Action_Sucess");
			break;
		}
		case 822083665u:
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 33, "RegistFail", "", (string[])null);
			Send(send: false);
			myEvent.iReturn = 1;
			break;
		case 822083666u:
		{
			int num = 0;
			sP_FE2CL_REP_SEND_MENUCHAT_MESSAGE_SUCC sP_FE2CL_REP_SEND_MENUCHAT_MESSAGE_SUCC2 = default;
			sP_FE2CL_REP_PC_TRADE_EMOTES_CHAT structT3 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_TRADE_EMOTES_CHAT>(0);
			sP_FE2CL_REP_SEND_MENUCHAT_MESSAGE_SUCC2.iPC_ID = structT3.iID_Request;
			sP_FE2CL_REP_SEND_MENUCHAT_MESSAGE_SUCC2.iEmoteCode = structT3.iEmoteCode;
			sP_FE2CL_REP_SEND_MENUCHAT_MESSAGE_SUCC2.szFreeChat = structT3.szFreeChat;
			if (sP_FE2CL_REP_SEND_MENUCHAT_MESSAGE_SUCC2.iEmoteCode == 0 || (sP_FE2CL_REP_SEND_MENUCHAT_MESSAGE_SUCC2.iEmoteCode == 1 && !baseStatus.CheckSpecialState(64)))
			{
				SendMessage("ReceiveMenuChat", sP_FE2CL_REP_SEND_MENUCHAT_MESSAGE_SUCC2);
			}
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		}
		case 822083641u:
			Send(send: false);
			break;
		case 822083830u:
			Logger.Log("chat fail " + csSocketData2.GetStructT<sP_FE2CL_REP_PC_TRADE_EMOTES_CHAT_FAIL>(0).iErrorCode);
			break;
		case 822083882u:
		case 822083883u:
			Send(send: false);
			break;
		case 822083881u:
		{
			sP_FE2CL_PC_DELETE_TIME_LIMIT_ITEM structT = csSocketData2.GetStructT<sP_FE2CL_PC_DELETE_TIME_LIMIT_ITEM>(0);
			sItemBase sItemBase2 = default;
			sItemBase2.iID = 0;
			sItemBase2.iOpt = 0;
			sItemBase2.iTimeLimit = 0;
			sItemBase2.iType = 0;
			for (int i = 0; i < structT.iItemListCount; i++)
			{
				sTimeLimitItemDeleteInfo2CL structT2 = csSocketData2.GetStructT<sTimeLimitItemDeleteInfo2CL>(Marshal.SizeOf(typeof(sP_FE2CL_PC_DELETE_TIME_LIMIT_ITEM)) + Marshal.SizeOf(typeof(sTimeLimitItemDeleteInfo2CL)) * i);
				cnEvent cnEvent2 = new cnEvent(5, 16, 0);
				cnEvent.SendEvent(cnEvent2, structT2.eIL, 0, structT2.iSlotNum);
				OCSlotEntity oCSlotEntity = (OCSlotEntity)cnEvent2[0];
			}
			break;
		}
		}
	}

	private void MenuChat(cnEvent recEvent)
	{
		string szFreeChat = (string)recEvent[0];
		sP_CL2FE_REQ_PC_TRADE_EMOTES_CHAT sP_CL2FE_REQ_PC_TRADE_EMOTES_CHAT2 = default;
		sP_CL2FE_REQ_PC_TRADE_EMOTES_CHAT2.iID_From = iFrom;
		sP_CL2FE_REQ_PC_TRADE_EMOTES_CHAT2.iID_To = iTo;
		sP_CL2FE_REQ_PC_TRADE_EMOTES_CHAT2.iID_Request = iMyID;
		sP_CL2FE_REQ_PC_TRADE_EMOTES_CHAT2.iEmoteCode = 0;
		sP_CL2FE_REQ_PC_TRADE_EMOTES_CHAT2.szFreeChat = szFreeChat;
		sP_CL2FE_REQ_PC_TRADE_EMOTES_CHAT2.iFreeChatUse = 0;
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TRADE_EMOTES_CHAT)), 318767149, sP_CL2FE_REQ_PC_TRADE_EMOTES_CHAT2);
	}

	private void FreeChat(cnEvent recEvent)
	{
		string text = (string)recEvent[0];
		if (text.Length > 0)
		{
			sP_CL2FE_REQ_PC_TRADE_EMOTES_CHAT sP_CL2FE_REQ_PC_TRADE_EMOTES_CHAT2 = default;
			sP_CL2FE_REQ_PC_TRADE_EMOTES_CHAT2.iID_From = iFrom;
			sP_CL2FE_REQ_PC_TRADE_EMOTES_CHAT2.iID_To = iTo;
			sP_CL2FE_REQ_PC_TRADE_EMOTES_CHAT2.iID_Request = iMyID;
			sP_CL2FE_REQ_PC_TRADE_EMOTES_CHAT2.iEmoteCode = 1;
			sP_CL2FE_REQ_PC_TRADE_EMOTES_CHAT2.szFreeChat = text;
			sP_CL2FE_REQ_PC_TRADE_EMOTES_CHAT2.iFreeChatUse = 1;
			Logger.Log("FreeChat ");
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TRADE_EMOTES_CHAT)), 318767149, sP_CL2FE_REQ_PC_TRADE_EMOTES_CHAT2);
		}
	}

	private void ReceiveInit(cnEvent recEvent)
	{
		Logger.Log("ReceiveInit");
		SoundUtil.PlayUIModeSound();
		int initType = (int)recEvent[0];
		Init(initType, recEvent[1]);
		recEvent.iReturn = 1;
	}

	public void Init(int initType, object o)
	{
		bOldLockCursor = Screen.lockCursor;
		Screen.lockCursor = false;
		panelTrade = GetComponent(typeof(Panel_Trade)) as Panel_Trade;
		panelPC = GetComponent(typeof(Panel_PCStuffScript)) as Panel_PCStuffScript;
		mcScript = GetComponent(typeof(MenuChatScript)) as MenuChatScript;
		panelEQ = GetComponent(typeof(Panel_Equip)) as Panel_Equip;
		cnFirstUseSysManager.CheckCondition(34);
		cnEvent cnEvent2 = new cnEvent(5, 10);
		cnEvent.SendEvent(cnEvent2);
		Transform transform = (Transform)cnEvent2[0];
		ownstatus = transform.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		status = transform.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		baseStatus = transform.GetComponent(typeof(Status)) as Status;
		cnEvent2 = new cnEvent(11, 0);
		Panel_Trade panel_Trade = GetComponent(typeof(Panel_Trade)) as Panel_Trade;
		panel_Trade.iMaxMoney = ownstatus.iTaros;
		cnEvent.SendEvent(cnEvent2, 2);
		Logger.Log("TradeStart");
		Send(send: false);
		iMyID = baseStatus.iID;
		if ((long)initType == 822083650)
		{
			sP_FE2CL_REP_PC_TRADE_OFFER sP_FE2CL_REP_PC_TRADE_OFFER2 = (sP_FE2CL_REP_PC_TRADE_OFFER)o;
			bTreadReq = true;
			iFrom = sP_FE2CL_REP_PC_TRADE_OFFER2.iID_From;
			iTo = sP_FE2CL_REP_PC_TRADE_OFFER2.iID_To;
		}
		else if ((long)initType == 822083652)
		{
			sP_FE2CL_REP_PC_TRADE_OFFER_SUCC sP_FE2CL_REP_PC_TRADE_OFFER_SUCC2 = (sP_FE2CL_REP_PC_TRADE_OFFER_SUCC)o;
			bTreadReq = false;
			iFrom = sP_FE2CL_REP_PC_TRADE_OFFER_SUCC2.iID_From;
			iTo = sP_FE2CL_REP_PC_TRADE_OFFER_SUCC2.iID_To;
		}
		Logger.Log(" Init iFor " + iFrom + " iTo " + iTo);
		int num = ((iMyID != iTo) ? iTo : iFrom);
		cnEvent cnEvent3 = new cnEvent(5, 2);
		cnEvent.SendEvent(cnEvent3, num);
		Transform user = (Transform)cnEvent3[0];
		if (panelTrade == null)
		{
			Start();
		}
		panelTrade.SetUser(transform, user);
		panelPC.ActiveInventoryTab = 0;
		panelTrade.ShowWindow();
		panelPC.ShowWindow();
		panelEQ.ShowWindow();
		mcScript.SetTransEmote();
		panelTrade.pMenuChat = mcScript;
		mcScript.EmoteMenuPos.x = 50f;
		mcScript.EmoteMenuPos.y = 100f;
		OCSlotEntity[] array = null;
		cnEvent cnEvent4 = new cnEvent(5, 16, 1);
		cnEvent.SendEvent(cnEvent4, 1, 0);
		array = (OCSlotEntity[])cnEvent4[0];
		mItemList.Clear();
		sItemBase itemBase = default;
		for (int i = 0; i < 50; i++)
		{
			if (array[i] != null && !array[i].Empty && array[i].pIconElement != null)
			{
				itemBase.iID = (short)array[i].Item.iItemTableID;
				itemBase.iOpt = array[i].Item.iItemOpt;
				itemBase.iType = (short)array[i].Item.iItemType;
				itemBase.iTimeLimit = 0;
				OCSlotEntity oCSlotEntity = new OCSlotEntity();
				oCSlotEntity.SetItemBase(itemBase);
				oCSlotEntity.SetSlotPos(0, array[i].Colum);
				mItemList.Add(oCSlotEntity);
			}
		}
	}

	private void ReceiveSetTaros(cnEvent recEvent)
	{
		long num = (long)recEvent[0];
		SetTrade(0, 0, 0, (int)num, 0);
	}

	private void ReceiveConfirm(cnEvent myevent)
	{
		sP_CL2FE_REQ_PC_TRADE_CONFIRM sP_CL2FE_REQ_PC_TRADE_CONFIRM2 = default;
		sP_CL2FE_REQ_PC_TRADE_CONFIRM2.iID_From = iFrom;
		sP_CL2FE_REQ_PC_TRADE_CONFIRM2.iID_To = iTo;
		sP_CL2FE_REQ_PC_TRADE_CONFIRM2.iID_Request = iMyID;
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TRADE_CONFIRM)), 318767143, sP_CL2FE_REQ_PC_TRADE_CONFIRM2);
		myevent.iReturn = 1;
		Send(send: true);
	}

	private void ReceiveExit(cnEvent myevent)
	{
		Exit();
		myevent.iReturn = 1;
	}

	public void Exit()
	{
		sP_CL2FE_REQ_PC_TRADE_CONFIRM_CANCEL sP_CL2FE_REQ_PC_TRADE_CONFIRM_CANCEL2 = default;
		sP_CL2FE_REQ_PC_TRADE_CONFIRM_CANCEL2.iID_From = iFrom;
		sP_CL2FE_REQ_PC_TRADE_CONFIRM_CANCEL2.iID_To = iTo;
		sP_CL2FE_REQ_PC_TRADE_CONFIRM_CANCEL2.iID_Request = iMyID;
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TRADE_CONFIRM_CANCEL)), 318767144, sP_CL2FE_REQ_PC_TRADE_CONFIRM_CANCEL2);
		TradeOut();
		SoundUtil.StopUIModeSound();
		panelTrade.FreeAssets();
	}

	private void ReceiveSetTrade(cnEvent recEvent)
	{
		int iColum = (int)recEvent[0];
		int iItemID = (int)recEvent[1];
		int iItemType = (int)recEvent[2];
		int iCandy = (int)recEvent[3];
		int iEmptySlot = (int)recEvent[4];
		SetTrade(iColum, iItemID, iItemType, iCandy, iEmptySlot);
		recEvent.iReturn = 1;
	}

	public void SetTrade(int iColum, int iItemID, int iItemType, int iCandy, int iEmptySlot)
	{
		Logger.Log("SetTrade");
		if (iItemID == 0)
		{
			if (iCandy >= 0 && iCandy <= ownstatus.iTaros)
			{
				sP_CL2FE_REQ_PC_TRADE_CASH_REGISTER sP_CL2FE_REQ_PC_TRADE_CASH_REGISTER2 = default;
				sP_CL2FE_REQ_PC_TRADE_CASH_REGISTER2.iID_From = iFrom;
				sP_CL2FE_REQ_PC_TRADE_CASH_REGISTER2.iID_To = iTo;
				sP_CL2FE_REQ_PC_TRADE_CASH_REGISTER2.iID_Request = iMyID;
				sP_CL2FE_REQ_PC_TRADE_CASH_REGISTER2.iCandy = iCandy;
				Logger.Log("sP_CL2FE_REQ_PC_TRADE_CASH_REGISTER Register form " + iFrom + " to " + iTo + " iColum  Request " + iMyID + " iCandy " + iCandy);
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TRADE_CASH_REGISTER)), 318767148, sP_CL2FE_REQ_PC_TRADE_CASH_REGISTER2);
				Send(send: true);
			}
			return;
		}
		sP_CL2FE_REQ_PC_TRADE_ITEM_REGISTER sP_CL2FE_REQ_PC_TRADE_ITEM_REGISTER2 = default;
		sP_CL2FE_REQ_PC_TRADE_ITEM_REGISTER2.iID_From = iFrom;
		sP_CL2FE_REQ_PC_TRADE_ITEM_REGISTER2.iID_To = iTo;
		sP_CL2FE_REQ_PC_TRADE_ITEM_REGISTER2.Item.iInvenNum = iColum;
		sP_CL2FE_REQ_PC_TRADE_ITEM_REGISTER2.Item.iID = (short)iItemID;
		sP_CL2FE_REQ_PC_TRADE_ITEM_REGISTER2.Item.iType = (short)iItemType;
		sP_CL2FE_REQ_PC_TRADE_ITEM_REGISTER2.Item.iOpt = iCandy;
		sP_CL2FE_REQ_PC_TRADE_ITEM_REGISTER2.Item.iSlotNum = iEmptySlot;
		sP_CL2FE_REQ_PC_TRADE_ITEM_REGISTER2.iID_Request = iMyID;
		if (sP_CL2FE_REQ_PC_TRADE_ITEM_REGISTER2.Item.iSlotNum == -1)
		{
			Logger.Log("SetTrade Not Register");
			return;
		}
		Logger.Log("SetTrade Register form " + iFrom + " to " + iTo + " iColum " + iColum + " itemid " + iItemID + " type " + iItemType + " iOpt " + iCandy + " Slot " + iEmptySlot + " Request " + iMyID);
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TRADE_ITEM_REGISTER)), 318767146, sP_CL2FE_REQ_PC_TRADE_ITEM_REGISTER2);
		Send(send: true);
	}

	public void TradeOut()
	{
		cnEvent sendevent = new cnEvent(11, 13);
		cnEvent.SendEvent(sendevent);
		sendevent = new cnEvent(11, 0);
		cnEvent.SendEvent(sendevent, 10);
		Send(send: false);
		Screen.lockCursor = bOldLockCursor;
		sendevent = new cnEvent(2, 1);
		cnEvent.SendEvent(sendevent);
		sItemBase sItemBase2 = default;
		foreach (OCSlotEntity mItem in mItemList)
		{
			sItemBase2.iID = (short)mItem.Item.iItemTableID;
			sItemBase2.iType = (short)mItem.Item.iItemType;
			sItemBase2.iOpt = mItem.Item.iItemOpt;
			sItemBase2.iTimeLimit = 0;
			sendevent = new cnEvent(5, 16, 2);
			cnEvent.SendEvent(sendevent, 1, 0, mItem.Colum, sItemBase2);
		}
	}

	public void TradeOff()
	{
		sP_CL2FE_REQ_PC_TRADE_CONFIRM_CANCEL sP_CL2FE_REQ_PC_TRADE_CONFIRM_CANCEL2 = default;
		sP_CL2FE_REQ_PC_TRADE_CONFIRM_CANCEL2.iID_From = iFrom;
		sP_CL2FE_REQ_PC_TRADE_CONFIRM_CANCEL2.iID_To = iTo;
		sP_CL2FE_REQ_PC_TRADE_CONFIRM_CANCEL2.iID_Request = iMyID;
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TRADE_CONFIRM_CANCEL)), 318767144, sP_CL2FE_REQ_PC_TRADE_CONFIRM_CANCEL2);
		TradeOut();
	}

	public void RegistFail()
	{
	}

	private void Send(bool send)
	{
		bSend = send;
		panelTrade.bSend = send;
		panelPC.bSend = send;
		panelEQ.bSend = send;
	}

	private void ClickHelp()
	{
		cnEvent sendevent = new cnEvent(2, 21);
		cnEvent.SendEvent(sendevent, 34);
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

	private void ReceiveUnregits(cnEvent myevent)
	{
		sP_CL2FE_REQ_PC_TRADE_ITEM_UNREGISTER sP_CL2FE_REQ_PC_TRADE_ITEM_UNREGISTER2 = default;
		sP_CL2FE_REQ_PC_TRADE_ITEM_UNREGISTER2.iID_From = iFrom;
		sP_CL2FE_REQ_PC_TRADE_ITEM_UNREGISTER2.iID_To = iTo;
		sP_CL2FE_REQ_PC_TRADE_ITEM_UNREGISTER2.iID_Request = iMyID;
		sP_CL2FE_REQ_PC_TRADE_ITEM_UNREGISTER2.Item.iID = (short)myevent[0];
		sP_CL2FE_REQ_PC_TRADE_ITEM_UNREGISTER2.Item.iType = (short)myevent[1];
		sP_CL2FE_REQ_PC_TRADE_ITEM_UNREGISTER2.Item.iOpt = (int)myevent[2];
		sP_CL2FE_REQ_PC_TRADE_ITEM_UNREGISTER2.Item.iInvenNum = (int)myevent[3];
		sP_CL2FE_REQ_PC_TRADE_ITEM_UNREGISTER2.Item.iSlotNum = (int)myevent[3];
		Logger.Log("ReceiveUnregist id " + sP_CL2FE_REQ_PC_TRADE_ITEM_UNREGISTER2.Item.iID + " type " + sP_CL2FE_REQ_PC_TRADE_ITEM_UNREGISTER2.Item.iType + " opt " + sP_CL2FE_REQ_PC_TRADE_ITEM_UNREGISTER2.Item.iOpt + " invennum " + sP_CL2FE_REQ_PC_TRADE_ITEM_UNREGISTER2.Item.iInvenNum + " slotnum " + sP_CL2FE_REQ_PC_TRADE_ITEM_UNREGISTER2.Item.iSlotNum);
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TRADE_ITEM_UNREGISTER)), 318767147, sP_CL2FE_REQ_PC_TRADE_ITEM_UNREGISTER2);
		Send(send: true);
	}

	private void OnGUI()
	{
		mcScript.SetTransEmote();
		mcScript.OnOwnGUI();
	}
}

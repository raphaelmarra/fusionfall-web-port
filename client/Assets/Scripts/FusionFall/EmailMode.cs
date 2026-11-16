using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;

internal class EmailMode : MonoBehaviour
{
	public enum FuncType
	{
		Init,
		ComEmail,
		UserEmail,
		NewEmail,
		CheckUserEmail,
		DeleteBuddy,
		ArrangeItem,
		EmailCandy,
		DeleteEmail,
		ReplyEmail,
		NewEmailClose,
		NewEmailCancel,
		SelectBuddy,
		SetMoney,
		SendEmail,
		GetEmailItem,
		GetEmailMode,
		Max
	}

	public delegate void ManagerFunc(cnEvent myevent);

	public delegate void delScroll(float fVal);

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[17];

	public delScroll pDelScroll;

	private cnOwnAvatarStatus ownstatus;

	private bool bSend;

	private SlangChecker schecker;

	private bool bOldLockCursor;

	private int iCurPage;

	private int iDeleteItem;

	private int iHammerItem;

	private int iCash;

	private sEmailInfo[] aEmailInfo = new sEmailInfo[5];

	private Panel_EmailList EmailList;

	private Panel_NewEmail NewEmail;

	private Panel_PCStuffScript panelPC;

	private sP_FE2CL_REP_PC_READ_EMAIL_SUCC curEmailsucc;

	public Texture backFillImage;

	private string firstName = "";

	private string lastName = "";

	private ArrayList list;

	private int iSendEmailItem;

	private void Start()
	{
		pDelScroll = panelPC.Scroll;
	}

	private void Awake()
	{
		arrayCallFunc[0] = ReceiveInit;
		arrayCallFunc[1] = ReceiveComEmail;
		arrayCallFunc[2] = ReceiveUserEmail;
		arrayCallFunc[3] = ReceiveNewEmail;
		arrayCallFunc[4] = ReceiveCheckUserEmail;
		arrayCallFunc[5] = ReceiveDeleteBuddy;
		arrayCallFunc[6] = ReceiveArrangeItem;
		arrayCallFunc[7] = ReceiveEmailCnady;
		arrayCallFunc[8] = ReceiveDeleteEmail;
		arrayCallFunc[9] = ReceiveReplyEmail;
		arrayCallFunc[10] = ReceiveNewEmailClose;
		arrayCallFunc[11] = ReceiveNewEmailClose;
		arrayCallFunc[12] = ReceiveSelectBuddy;
		arrayCallFunc[13] = ReceiveSetMoney;
		arrayCallFunc[14] = ReceiveSendEmail;
		arrayCallFunc[15] = ReceiveGetEmailItem;
		arrayCallFunc[16] = ReceiveGetEmailMode;
		EmailList = GetComponent(typeof(Panel_EmailList)) as Panel_EmailList;
		if (EmailList == null)
		{
			Logger.Log("EmailList null");
		}
		NewEmail = GetComponent(typeof(Panel_NewEmail)) as Panel_NewEmail;
		panelPC = GetComponent(typeof(Panel_PCStuffScript)) as Panel_PCStuffScript;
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
		if (!bSend && (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Esc) || (!NewEmail.enabled && ConfigurableInput.GetKeyDown(ConfigurableInput.Key.QEmailBox))) && !cnSystemMessageManager.IsSysPopUp())
		{
			if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Esc))
			{
				cnEvent cnEvent2 = new cnEvent(2, 24);
				cnEvent.SendEvent(cnEvent2);
				if (cnEvent2.iReturn == 1)
				{
					cnEvent2.Clear();
					cnEvent2 = new cnEvent(11, 13);
					cnEvent.SendEvent(cnEvent2);
					NewEmail.HidePopup();
					if ((int)cnEvent2[0] == 0)
					{
						Exit();
					}
				}
			}
			else
			{
				cnEvent cnEvent3 = new cnEvent(11, 13);
				cnEvent.SendEvent(cnEvent3);
				NewEmail.HidePopup();
				if ((int)cnEvent3[0] == 0)
				{
					Exit();
				}
			}
		}
		if (!bSend && iSendEmailItem > 0)
		{
			int num = 1;
			bool flag = false;
			sItemBase[] aItem = curEmailsucc.aItem;
			int num2 = aItem.Length;
			for (int i = 0; i < num2; i++)
			{
				sItemBase sItemBase2 = aItem[i];
				if (sItemBase2.iID > 0)
				{
					ArrangeItem(curEmailsucc.iEmailIndex, num, (int)list[num - 1]);
					Send(send: true);
					flag = true;
					break;
				}
				num++;
			}
			if (!bSend)
			{
				iSendEmailItem = 0;
			}
		}
		if (NewEmail.enabled && NewEmail.bInArea)
		{
			pDelScroll = NewEmail.Scroll;
		}
		else if (EmailList.enabled && EmailList.bInArea)
		{
			pDelScroll = EmailList.Scroll;
		}
		else if (panelPC.bInArea)
		{
			pDelScroll = panelPC.Scroll;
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
			NewEmail.HidePopup();
			if ((int)cnEvent2[0] == 0)
			{
				Exit();
			}
		}
	}

	public void ReceiveEvent(cnEvent recEvent)
	{
		arrayCallFunc[recEvent.ElementFuncNumber](recEvent);
	}

	public void ReceivePacket(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		if (csSocketData2 == null)
		{
			return;
		}
		Logger.Log("ReceivePacket " + csSocketData2.GetPacketType());
		switch (csSocketData2.GetPacketType())
		{
		case 822083808u:
			funcP_FE2CL_REP_PC_NEW_EMAIL(csSocketData2);
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		case 822083809u:
			funcP_FE2CL_REP_PC_READ_EMAIL_SUCC(csSocketData2);
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		case 822083810u:
			funcP_FE2CL_REP_PC_READ_EMAIL_FAIL(csSocketData2);
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		case 822083811u:
			funcP_FE2CL_REP_PC_RECV_EMAIL_PAGE_LIST_SUCC(csSocketData2);
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		case 822083812u:
			funcP_FE2CL_REP_PC_RECV_EMAIL_PAGE_LIST_FAIL(csSocketData2);
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		case 822083813u:
			funcP_FE2CL_REP_PC_DELETE_EMAIL_SUCC(csSocketData2);
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		case 822083814u:
			funcP_FE2CL_REP_PC_DELETE_EMAIL_FAIL(csSocketData2);
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		case 822083815u:
			funcP_FE2CL_REP_PC_SEND_EMAIL_SUCC(csSocketData2);
			myEvent.iReturn = 1;
			Send(send: false);
			EmailList.enabled = true;
			NewEmail.enabled = false;
			NewEmail.bMailSend = false;
			EmailList.ComEmail();
			break;
		case 822083816u:
			funcP_FE2CL_REP_PC_SEND_EMAIL_FAIL(csSocketData2);
			myEvent.iReturn = 1;
			Send(send: false);
			NewEmail.bMailSend = false;
			break;
		case 822083817u:
			Logger.Log("item succ");
			funcP_FE2CL_REP_PC_RECV_EMAIL_ITEM_SUCC(csSocketData2);
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		case 822083818u:
			Logger.Log("item fail");
			funcP_FE2CL_REP_PC_RECV_EMAIL_ITEM_FAIL(csSocketData2);
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		case 822083819u:
			Logger.Log("candy succ");
			funcP_FE2CL_REP_PC_RECV_EMAIL_CANDY_SUCC(csSocketData2);
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		case 822083820u:
			funcP_FE2CL_REP_PC_RECV_EMAIL_CANDY_FAIL(csSocketData2);
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		case 822083681u:
		{
			cnEvent sendevent = new cnEvent(11, 6);
			cnEvent.SendEvent(sendevent);
			EmailList.UserReadEmail(curEmailsucc);
			myEvent.iReturn = 1;
			break;
		}
		case 822083682u:
			myEvent.iReturn = 1;
			break;
		case 822083610u:
			myEvent.iReturn = 1;
			break;
		case 822083832u:
		{
			sP_FE2CL_REP_PC_RECV_EMAIL_ITEM_ALL_FAIL structT2 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_RECV_EMAIL_ITEM_ALL_FAIL>(0);
			Logger.Log("P_FE2CL_REP_PC_RECV_EMAIL_ITEM_ALL_FAIL " + structT2.iErrorCode);
			Send(send: false);
			if (structT2.iErrorCode == 1)
			{
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 221, "", "", (string[])null);
			}
			else if (structT2.iErrorCode == 5)
			{
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 222, "", "", (string[])null);
			}
			else
			{
				cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_FaileOk, gameObject, "", "", "Email item all fail. " + structT2.iErrorCode);
			}
			break;
		}
		case 822083831u:
		{
			sP_FE2CL_REP_PC_RECV_EMAIL_ITEM_ALL_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_REP_PC_RECV_EMAIL_ITEM_ALL_SUCC>(0);
			for (int i = 0; i < 4; i++)
			{
				curEmailsucc.aItem[i].iID = 0;
			}
			EmailList.UserReadEmail(curEmailsucc);
			Send(send: false);
			break;
		}
		case 822083641u:
			Send(send: false);
			break;
		case 822083882u:
		case 822083883u:
			Send(send: false);
			break;
		}
	}

	private void ReceiveInit(cnEvent recEvent)
	{
		SoundUtil.PlayUIModeSound();
		Logger.Log("EmailMode ReceiveInit");
		GameObject gameObject = GameObject.FindGameObjectWithTag("GlobalManager");
		schecker = gameObject.GetComponent(typeof(SlangChecker)) as SlangChecker;
		recEvent.iReturn = 1;
		bOldLockCursor = Screen.lockCursor;
		Screen.lockCursor = false;
		Send(send: false);
		cnEvent sendevent = new cnEvent(15, 7);
		cnEvent.SendEvent(sendevent);
		Transform player = UserContainer.GetPlayer();
		ownstatus = player.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		NewEmail.iMaxOptCount = ownstatus.iTaros;
		EmailList.enabled = true;
		NewEmail.enabled = false;
		EmailList.Init();
		NewEmail.Init();
		panelPC.ActiveInventoryTab = 0;
		EmailList.ShowWindow();
		panelPC.ShowWindow();
		sendevent = new cnEvent(11, 0);
		cnEvent.SendEvent(sendevent, 4);
		if (backFillImage == null)
		{
			backFillImage = AssetLoader.Load("TutorialAssets/panelback.png", typeof(Texture)) as Texture;
		}
	}

	public void FreeAssets()
	{
		if (backFillImage != null)
		{
			backFillImage = null;
		}
		DongLoader.GabageCollect();
		Logger.Log("EmailMode Gabage Collect");
	}

	private void Exit()
	{
		cnEvent sendevent = new cnEvent(11, 0);
		cnEvent.SendEvent(sendevent, 10);
		Screen.lockCursor = bOldLockCursor;
		sendevent = new cnEvent(2, 1);
		cnEvent.SendEvent(sendevent);
		Send(send: false);
		SoundUtil.StopUIModeSound();
		FreeAssets();
	}

	private void ComEmail()
	{
		cnEvent sendevent = new cnEvent(15, 7);
		cnEvent.SendEvent(sendevent);
	}

	private void ReceiveComEmail(cnEvent recEvent)
	{
		ComEmail();
		recEvent.iReturn = 1;
	}

	private void ReceiveUserEmail(cnEvent recEvent)
	{
		sP_CL2FE_REQ_PC_RECV_EMAIL_PAGE_LIST sP_CL2FE_REQ_PC_RECV_EMAIL_PAGE_LIST2 = new sP_CL2FE_REQ_PC_RECV_EMAIL_PAGE_LIST
		{
			iPageNum = (sbyte)recEvent[0]
		};
		iCurPage = sP_CL2FE_REQ_PC_RECV_EMAIL_PAGE_LIST2.iPageNum;
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_RECV_EMAIL_PAGE_LIST)), 318767229, sP_CL2FE_REQ_PC_RECV_EMAIL_PAGE_LIST2);
		Send(send: true);
		recEvent.iReturn = 1;
	}

	private void ReceiveNewEmail(cnEvent recEvent)
	{
		EmailList.enabled = false;
		NewEmail.enabled = true;
		NewEmail.Init();
		NewEmail.ShowWindow();
		recEvent.iReturn = 1;
	}

	private void ReceiveGetEmailMode(cnEvent recEvent)
	{
		if (NewEmail.enabled)
		{
			recEvent[0] = 0;
		}
		else if (EmailList.bComEmail)
		{
			recEvent[0] = 2;
		}
		else
		{
			recEvent[0] = 1;
		}
		recEvent.iReturn = 1;
	}

	private void ReceiveCheckUserEmail(cnEvent recEvent)
	{
		cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_READ_EMAIL
		{
			iEmailIndex = (long)recEvent[0]
		}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_READ_EMAIL)), iPackID: 318767228);
		Send(send: true);
		recEvent.iReturn = 1;
	}

	private void DeleteBuddy()
	{
		cnEvent cnEvent2 = new cnEvent();
		cnEvent2[0] = firstName;
		cnEvent2[1] = lastName;
		SendMessage("GetBuddyID", cnEvent2);
		cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_REMOVE_BUDDY
		{
			iBuddyPCUID = (long)cnEvent2[0],
			iBuddySlot = (sbyte)cnEvent2[1]
		}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_REMOVE_BUDDY)), iPackID: 318767163);
	}

	private void ReceiveDeleteBuddy(cnEvent recEvent)
	{
		firstName = (string)recEvent[0];
		lastName = (string)recEvent[1];
		cnSystemMessageManager.SendSystemMessageBox(gameObject, 165, "DeleteBuddy", "", firstName);
		recEvent.iReturn = 1;
	}

	private void ArrangeItem(long iIndex, int iEmailSlot, int iInvSlot)
	{
		sP_CL2FE_REQ_PC_RECV_EMAIL_ITEM sP_CL2FE_REQ_PC_RECV_EMAIL_ITEM2 = new sP_CL2FE_REQ_PC_RECV_EMAIL_ITEM
		{
			iEmailIndex = iIndex,
			iEmailItemSlot = iEmailSlot,
			iSlotNum = iInvSlot
		};
		Logger.Log("ArrangeItem " + iIndex + " " + sP_CL2FE_REQ_PC_RECV_EMAIL_ITEM2.iEmailItemSlot + " " + sP_CL2FE_REQ_PC_RECV_EMAIL_ITEM2.iSlotNum);
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_RECV_EMAIL_ITEM)), 318767232, sP_CL2FE_REQ_PC_RECV_EMAIL_ITEM2);
	}

	private void ReceiveArrangeItem(cnEvent recEvent)
	{
		int num = (int)recEvent[0];
		int iInvSlot = (int)recEvent[1];
		if (num == -1)
		{
			cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_RECV_EMAIL_ITEM_ALL
			{
				iEmailIndex = curEmailsucc.iEmailIndex
			}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_RECV_EMAIL_ITEM_ALL)), iPackID: 318767241);
			Send(send: true);
		}
		else
		{
			ArrangeItem(curEmailsucc.iEmailIndex, num, iInvSlot);
			Send(send: true);
		}
		recEvent.iReturn = 1;
	}

	private void ReceiveEmailCnady(cnEvent recEvent)
	{
		cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_RECV_EMAIL_CANDY
		{
			iEmailIndex = curEmailsucc.iEmailIndex
		}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_RECV_EMAIL_CANDY)), iPackID: 318767233);
		Send(send: true);
		recEvent.iReturn = 1;
	}

	private void DeleteEmail()
	{
		sP_CL2FE_REQ_PC_DELETE_EMAIL sP_CL2FE_REQ_PC_DELETE_EMAIL2 = new sP_CL2FE_REQ_PC_DELETE_EMAIL
		{
			iEmailIndexArray = new long[5]
		};
		for (int i = 0; i < 5; i++)
		{
			sP_CL2FE_REQ_PC_DELETE_EMAIL2.iEmailIndexArray[i] = 0L;
		}
		sP_CL2FE_REQ_PC_DELETE_EMAIL2.iEmailIndexArray[0] = curEmailsucc.iEmailIndex;
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_DELETE_EMAIL)), 318767230, sP_CL2FE_REQ_PC_DELETE_EMAIL2);
		Send(send: true);
	}

	private void ReceiveDeleteEmail(cnEvent recEvent)
	{
		cnSystemMessageManager.SendSystemMessageBox(gameObject, 166, "DeleteEmail", "", (string[])null);
		recEvent.iReturn = 1;
	}

	private void ReceiveReplyEmail(cnEvent recEvent)
	{
		EmailList.enabled = false;
		NewEmail.enabled = true;
		NewEmail.Init();
		NewEmail.ShowWindow();
		NewEmail.ReplyEmail((long)recEvent[0], (string)recEvent[1]);
		recEvent.iReturn = 1;
	}

	private void ReceiveNewEmailClose(cnEvent recEvent)
	{
		EmailList.enabled = true;
		NewEmail.enabled = false;
		EmailList.ComEmail();
		recEvent.iReturn = 1;
	}

	private void ReceiveSelectBuddy(cnEvent recEvent)
	{
		recEvent.iReturn = 1;
	}

	private void ReceiveSetMoney(cnEvent recEvent)
	{
		recEvent.iReturn = 1;
	}

	private void ReceiveSendEmail(cnEvent recEvent)
	{
		sP_CL2FE_REQ_PC_SEND_EMAIL sP_CL2FE_REQ_PC_SEND_EMAIL2 = new sP_CL2FE_REQ_PC_SEND_EMAIL
		{
			iTo_PCUID = (long)recEvent[0],
			iCash = (int)recEvent[4]
		};
		ArrayList arrayList = (ArrayList)recEvent[1];
		int i = 0;
		sP_CL2FE_REQ_PC_SEND_EMAIL2.aItem = new sEmailItemInfoFromCL[4];
		foreach (InventoryManagerScript.PlayerInventoryItem item in arrayList)
		{
			sP_CL2FE_REQ_PC_SEND_EMAIL2.aItem[i].iSlotNum = item.SlotID;
			sP_CL2FE_REQ_PC_SEND_EMAIL2.aItem[i].ItemInven.iID = (short)item.iID;
			sP_CL2FE_REQ_PC_SEND_EMAIL2.aItem[i].ItemInven.iOpt = item.iOpt;
			sP_CL2FE_REQ_PC_SEND_EMAIL2.aItem[i].ItemInven.iType = (short)item.ItemType;
			i++;
		}
		for (; i < 4; i++)
		{
			sP_CL2FE_REQ_PC_SEND_EMAIL2.aItem[i].iSlotNum = 0;
			sP_CL2FE_REQ_PC_SEND_EMAIL2.aItem[i].ItemInven.iID = 0;
			sP_CL2FE_REQ_PC_SEND_EMAIL2.aItem[i].ItemInven.iOpt = 0;
			sP_CL2FE_REQ_PC_SEND_EMAIL2.aItem[i].ItemInven.iType = 0;
		}
		sP_CL2FE_REQ_PC_SEND_EMAIL2.szSubject = (string)recEvent[2];
		sP_CL2FE_REQ_PC_SEND_EMAIL2.szContent = (string)recEvent[3];
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_SEND_EMAIL)), 318767231, sP_CL2FE_REQ_PC_SEND_EMAIL2);
		Send(send: true);
		NewEmail.bMailSend = true;
		recEvent.iReturn = 1;
		SoundUtil.Playsound("Outgoing_chat");
	}

	private void ReceiveGetEmailItem(cnEvent recEvent)
	{
		int iEmailSlot = (int)recEvent[0];
		int iInvSlot = (int)recEvent[1];
		ArrangeItem(curEmailsucc.iEmailIndex, iEmailSlot, iInvSlot);
		recEvent.iReturn = 1;
	}

	private void funcP_FE2CL_REP_PC_NEW_EMAIL(csSocketData data)
	{
	}

	private void funcP_FE2CL_REP_PC_READ_EMAIL_SUCC(csSocketData data)
	{
		sP_FE2CL_REP_PC_READ_EMAIL_SUCC structT = data.GetStructT<sP_FE2CL_REP_PC_READ_EMAIL_SUCC>(0);
		schecker.CheckStringIgnoreBlank(ref structT.szContent);
		curEmailsucc = structT;
		EmailList.UserReadEmail(structT);
		SoundUtil.Playsound("Email_arrived");
	}

	private void funcP_FE2CL_REP_PC_READ_EMAIL_FAIL(csSocketData data)
	{
		sP_FE2CL_REP_PC_READ_EMAIL_FAIL structT = data.GetStructT<sP_FE2CL_REP_PC_READ_EMAIL_FAIL>(0);
		cnSystemMessageManager.SendSystemMessageBox(gameObject, 167, "", "", structT.iEmailIndex.ToString(), structT.iErrorCode.ToString());
	}

	private void funcP_FE2CL_REP_PC_RECV_EMAIL_PAGE_LIST_SUCC(csSocketData data)
	{
		sP_FE2CL_REP_PC_RECV_EMAIL_PAGE_LIST_SUCC structT = data.GetStructT<sP_FE2CL_REP_PC_RECV_EMAIL_PAGE_LIST_SUCC>(0);
		Logger.Log("funcP_FE2CL_REP_PC_RECV_EMAIL_PAGE_LIST_SUCC " + structT.iPageNum);
		for (int i = 0; (long)i < 5L; i++)
		{
			if (structT.aEmailInfo[i].iEmailIndex != 0L)
			{
				ref sEmailInfo reference = ref aEmailInfo[i];
				reference = structT.aEmailInfo[i];
			}
			else
			{
				aEmailInfo[i].iEmailIndex = 0L;
			}
			if (aEmailInfo[i].iEmailIndex != 0L)
			{
				schecker.CheckStringIgnoreBlank(ref aEmailInfo[i].szSubject);
			}
		}
		EmailList.SetUserEmail(aEmailInfo, structT.iPageNum);
	}

	private void funcP_FE2CL_REP_PC_RECV_EMAIL_PAGE_LIST_FAIL(csSocketData data)
	{
		sP_FE2CL_REP_PC_RECV_EMAIL_PAGE_LIST_FAIL structT = data.GetStructT<sP_FE2CL_REP_PC_RECV_EMAIL_PAGE_LIST_FAIL>(0);
		Logger.Log("funcP_FE2CL_REP_PC_RECV_EMAIL_PAGE_LIST_FAIL " + structT.iErrorCode + " " + structT.iPageNum);
		for (int i = 0; (long)i < 5L; i++)
		{
			aEmailInfo[i].iEmailIndex = 0L;
		}
		EmailList.SetUserEmail(aEmailInfo, structT.iPageNum);
	}

	private void PageList(int n)
	{
		Logger.Log("PageList");
		iCurPage = n;
		cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_RECV_EMAIL_PAGE_LIST
		{
			iPageNum = (sbyte)iCurPage
		}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_RECV_EMAIL_PAGE_LIST)), iPackID: 318767229);
	}

	private void funcP_FE2CL_REP_PC_DELETE_EMAIL_SUCC(csSocketData data)
	{
		PageList(iCurPage);
	}

	private void funcP_FE2CL_REP_PC_DELETE_EMAIL_FAIL(csSocketData data)
	{
		cnSystemMessageManager.SendSystemMessageBox(gameObject, 168, "", "", (string[])null);
	}

	private void funcP_FE2CL_REP_PC_SEND_EMAIL_SUCC(csSocketData data)
	{
		sP_FE2CL_REP_PC_SEND_EMAIL_SUCC structT = data.GetStructT<sP_FE2CL_REP_PC_SEND_EMAIL_SUCC>(0);
		sItemBase sItemBase2 = default;
		sItemBase2.iID = 0;
		cnEvent sendevent = new cnEvent(5, 16, 2);
		for (int i = 0; i < 4; i++)
		{
			if (structT.aItem[i].ItemInven.iID != 0 && structT.aItem[i].ItemInven.iType != 7)
			{
				Logger.Log("funcP_FE2CL_REP_PC_SEND_EMAIL_SUCC " + structT.aItem[i].iSlotNum + " " + structT.aItem[i].ItemInven.iID + " " + structT.aItem[i].ItemInven.iOpt);
				structT.aItem[i].ItemInven.iID = 0;
				cnEvent.SendEvent(sendevent, 1, 0, structT.aItem[i].iSlotNum, structT.aItem[i].ItemInven);
			}
		}
		sendevent = new cnEvent(11, 6);
		cnEvent.SendEvent(sendevent);
		EmailList.enabled = true;
		NewEmail.enabled = false;
		ReceiveComEmail(sendevent);
		Logger.Log("EMAIL_SUCC sCandy.iCandy " + structT.iCandy);
		SoundUtil.Playsound("Action_Sucess");
	}

	private void funcP_FE2CL_REP_PC_RECV_EMAIL_ITEM_SUCC(csSocketData data)
	{
		cnEvent sendevent = new cnEvent(11, 6);
		cnEvent.SendEvent(sendevent);
		sP_FE2CL_REP_PC_RECV_EMAIL_ITEM_SUCC structT = data.GetStructT<sP_FE2CL_REP_PC_RECV_EMAIL_ITEM_SUCC>(0);
		Logger.Log("funcP_FE2CL_REP_PC_RECV_EMAIL_ITEM_SUCC " + structT.iEmailIndex + " " + curEmailsucc.iEmailIndex + " " + structT.iEmailItemSlot);
		if (structT.iEmailIndex == curEmailsucc.iEmailIndex)
		{
			curEmailsucc.aItem[structT.iEmailItemSlot - 1].iID = 0;
			EmailList.UserReadEmail(curEmailsucc);
		}
	}

	private void funcP_FE2CL_REP_PC_RECV_EMAIL_ITEM_FAIL(csSocketData data)
	{
		sP_FE2CL_REP_PC_RECV_EMAIL_ITEM_FAIL structT = data.GetStructT<sP_FE2CL_REP_PC_RECV_EMAIL_ITEM_FAIL>(0);
		Logger.Log("sP_FE2CL_REP_PC_RECV_EMAIL_ITEM_FAIL " + structT.iErrorCode);
		if (structT.iErrorCode == 1)
		{
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 221, "", "", (string[])null);
		}
		else if (structT.iErrorCode == 5)
		{
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 222, "", "", (string[])null);
		}
		else
		{
			cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_FaileOk, gameObject, "", "", "Email item fail. " + structT.iErrorCode);
		}
	}

	private void funcP_FE2CL_REP_PC_RECV_EMAIL_CANDY_SUCC(csSocketData data)
	{
		sP_FE2CL_REP_PC_RECV_EMAIL_CANDY_SUCC structT = data.GetStructT<sP_FE2CL_REP_PC_RECV_EMAIL_CANDY_SUCC>(0);
		Logger.Log("CANDY_SUCC sCandy.iCandy " + structT.iCandy);
		curEmailsucc.iCash = 0;
		EmailList.UserCandySucc();
		ownstatus.iTaros = structT.iCandy;
		NewEmail.iMaxOptCount = ownstatus.iTaros;
	}

	private void funcP_FE2CL_REP_PC_RECV_EMAIL_CANDY_FAIL(csSocketData data)
	{
		sP_FE2CL_REP_PC_RECV_EMAIL_CANDY_FAIL structT = data.GetStructT<sP_FE2CL_REP_PC_RECV_EMAIL_CANDY_FAIL>(0);
		Logger.Log("sP_FE2CL_REP_PC_RECV_EMAIL_ITEM_FAIL " + structT.iErrorCode);
		if (structT.iErrorCode == 1)
		{
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 225, "", "", (string[])null);
		}
		else if (structT.iErrorCode == 5)
		{
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 222, "", "", (string[])null);
		}
		else
		{
			cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_FaileOk, gameObject, "", "", "Email taros fail. " + structT.iErrorCode);
		}
	}

	private void funcP_FE2CL_REP_PC_SEND_EMAIL_FAIL(csSocketData data)
	{
		sP_FE2CL_REP_PC_SEND_EMAIL_FAIL structT = data.GetStructT<sP_FE2CL_REP_PC_SEND_EMAIL_FAIL>(0);
		if (structT.iErrorCode == 1)
		{
			cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_FaileOk, gameObject, "", "", "ERROR!\nMail Error. " + structT.iErrorCode);
		}
		if (structT.iErrorCode == 2)
		{
			cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_FaileOk, gameObject, "", "", "ERROR!\nMail Error. " + structT.iErrorCode);
		}
		if (structT.iErrorCode == 3)
		{
			cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_FaileOk, gameObject, "", "", "ERROR!\nMail Error. " + structT.iErrorCode);
		}
		if (structT.iErrorCode == 4)
		{
			cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_FaileOk, gameObject, "", "", "ERROR!\nYour message contains improper language and cannot be sent. Please make corrections and try sending the email again.");
		}
		if (structT.iErrorCode == 5)
		{
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 171, "", "", (string[])null);
		}
		if (structT.iErrorCode == 6)
		{
			cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_FaileOk, gameObject, "", "", "ERROR!\nMail Error. " + structT.iErrorCode);
		}
		if (structT.iErrorCode == 7)
		{
			cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_FaileOk, gameObject, "", "", "ERROR!\nMail Error. " + structT.iErrorCode);
		}
		if (structT.iErrorCode == 8)
		{
			cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_FaileOk, gameObject, "", "", "ERROR!\nMail Error. " + structT.iErrorCode);
		}
		if (structT.iErrorCode == 9)
		{
			cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_FaileOk, gameObject, "", "", "EMAIL TIME TRAVEL ERROR!\nYou cannot send messages with attachments (items and/or Taros) through time. Please remove any attachments and try again. ");
		}
	}

	private void OnGUI()
	{
		GUI.depth = 11;
		Rect position = new Rect((Screen.width - 1920) / 2, (Screen.height - 1440) / 2, 1920f, 1440f);
		GUI.DrawTexture(position, backFillImage, ScaleMode.ScaleToFit);
	}

	private void Send(bool send)
	{
		bSend = send;
		EmailList.bSend = send;
		NewEmail.bSend = send;
		panelPC.bSend = send;
	}

	private void ClickHelp()
	{
		cnEvent sendevent = new cnEvent(2, 21);
		cnEvent.SendEvent(sendevent, 11);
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

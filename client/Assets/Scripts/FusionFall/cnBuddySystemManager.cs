using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;

[Serializable]
public class cnBuddySystemManager : MonoBehaviour
{
	public enum FuncType
	{
		FE2CL_PC_BUDDY_WARP_OTHER_SHARD_SUCC,
		FE2CL_PC_BUDDYLIST_INFO_SUCC,
		FE2CL_SEND_BUDDY_MENUCHAT_MESSAGE_SUCC,
		FE2CL_SEND_BUDDY_FREECHAT_MESSAGE_SUCC,
		FE2CL_SEND_BUDDY_FREECHAT_MESSAGE_FAIL,
		FE2CL_SET_BUDDY_BLOCK_SUCC,
		FE2CL_REMOVE_BUDDY_SUCC,
		FE2CL_GET_BUDDY_STYLE_SUCC,
		FE2CL_GET_BUDDY_STATE_SUCC,
		FE2CL_REQUEST_MAKE_BUDDY_SUCC,
		FE2CL_ACCEPT_MAKE_BUDDY_SUCC,
		FE2CL_ACCEPT_MAKE_BUDDY_FAIL,
		FE2CL_REQUEST_MAKE_BUDDY_SUCC_TO_ACCEPTER,
		FE2CL_REQUEST_MAKE_BUDDY_FAIL,
		FE2CL_GET_BUDDY_STATE_FAIL,
		FE2CL_REMOVE_BUDDY_FAIL,
		FE2CL_SET_PC_BLOCK_SUCC,
		FE2CL_PC_BUDDY_WARP_FAIL,
		FE2CL_SEND_ALL_GROUP_MENUCHAT_MESSAGE_SUCC,
		FE2CL_SEND_ALL_GROUP_FREECHAT_MESSAGE_SUCC,
		FE2CL_SEND_ALL_GROUP_MENUCHAT_MESSAGE_FAIL,
		FE2CL_SEND_ALL_GROUP_FREECHAT_MESSAGE_FAIL,
		FE2CL_SEND_ANY_GROUP_MENUCHAT_MESSAGE_SUCC,
		FE2CL_SEND_ANY_GROUP_FREECHAT_MESSAGE_SUCC,
		FE2CL_SEND_ANY_GROUP_MENUCHAT_MESSAGE_FAIL,
		FE2CL_SEND_ANY_GROUP_FREECHAT_MESSAGE_FAIL,
		P_FE2CL_REP_PC_FIND_NAME_MAKE_BUDDY_SUCC,
		P_FE2CL_REP_PC_FIND_NAME_MAKE_BUDDY_FAIL,
		P_FE2CL_REP_PC_FIND_NAME_ACCEPT_BUDDY_FAIL,
		P_FE2CL_REP_PC_BUDDY_WARP_SAME_SHARD_SUCC,
		OnBuddyWarpToGroup,
		SetRemoveBuddy,
		Max
	}

	public enum NumDef
	{
		Buddy_Number_Max = 50
	}

	public delegate void ManagerFunc(cnEvent myevent);

	public static string OwnName = "BuddyManager";

	public sBuddyBaseInfo[] m_sBuddyList = new sBuddyBaseInfo[50];

	public int m_iChannelNum;

	public int m_iBuddyListNum;

	public int m_iBuddyWarpCooltime;

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[32];

	public CnGuiChat pGUIChat;

	private CnCharSelectionMode charSelectionMode;

	private bool bRemoveBuddy;

	private float fRefreshTime;

	private float fTime;

	public float fCooltimeChk;

	public bool bBuddyWarpToGroup;

	public int saveIDforIgnoreNew;

	public void SetChatClass(CnGuiChat pClass)
	{
		pGUIChat = pClass;
	}

	private void Awake()
	{
		arrayCallFunc[0] = func_FE2CL_PC_BUDDY_WARP_OTHER_SHARD_SUCC;
		arrayCallFunc[1] = func_FE2CL_PC_BUDDYLIST_INFO_SUCC;
		arrayCallFunc[2] = func_FE2CL_SEND_BUDDY_MENUCHAT_MESSAGE_SUCC;
		arrayCallFunc[3] = func_FE2CL_SEND_BUDDY_FREECHAT_MESSAGE_SUCC;
		arrayCallFunc[4] = func_FE2CL_SEND_BUDDY_FREECHAT_MESSAGE_FAIL;
		arrayCallFunc[5] = func_FE2CL_SET_BUDDY_BLOCK_SUCC;
		arrayCallFunc[6] = func_FE2CL_REMOVE_BUDDY_SUCC;
		arrayCallFunc[7] = func_FE2CL_GET_BUDDY_STYLE_SUCC;
		arrayCallFunc[8] = func_FE2CL_GET_BUDDY_STATE_SUCC;
		arrayCallFunc[9] = func_FE2CL_REQUEST_MAKE_BUDDY_SUCC;
		arrayCallFunc[10] = func_FE2CL_ACCEPT_MAKE_BUDDY_SUCC;
		arrayCallFunc[11] = func_FE2CL_ACCEPT_MAKE_BUDDY_FAIL;
		arrayCallFunc[12] = func_FE2CL_REQUEST_MAKE_BUDDY_SUCC_TO_ACCEPTER;
		arrayCallFunc[13] = func_FE2CL_REQUEST_MAKE_BUDDY_FAIL;
		arrayCallFunc[14] = func_FE2CL_GET_BUDDY_STATE_FAIL;
		arrayCallFunc[15] = func_FE2CL_REMOVE_BUDDY_FAIL;
		arrayCallFunc[16] = func_FE2CL_SET_PC_BLOCK_SUCC;
		arrayCallFunc[17] = func_FE2CL_PC_BUDDY_WARP_FAIL;
		arrayCallFunc[18] = func_FE2CL_SEND_ALL_GROUP_MENUCHAT_MESSAGE_SUCC;
		arrayCallFunc[19] = func_FE2CL_SEND_ALL_GROUP_FREECHAT_MESSAGE_SUCC;
		arrayCallFunc[20] = func_FE2CL_SEND_ALL_GROUP_MENUCHAT_MESSAGE_FAIL;
		arrayCallFunc[21] = func_FE2CL_SEND_ALL_GROUP_FREECHAT_MESSAGE_FAIL;
		arrayCallFunc[22] = func_FE2CL_SEND_ANY_GROUP_MENUCHAT_MESSAGE_SUCC;
		arrayCallFunc[23] = func_FE2CL_SEND_ANY_GROUP_FREECHAT_MESSAGE_SUCC;
		arrayCallFunc[24] = func_FE2CL_SEND_ANY_GROUP_MENUCHAT_MESSAGE_FAIL;
		arrayCallFunc[25] = func_FE2CL_SEND_ANY_GROUP_FREECHAT_MESSAGE_FAIL;
		arrayCallFunc[26] = func_P_FE2CL_REP_PC_FIND_NAME_MAKE_BUDDY_SUCC;
		arrayCallFunc[27] = func_P_FE2CL_REP_PC_FIND_NAME_MAKE_BUDDY_FAIL;
		arrayCallFunc[28] = func_P_FE2CL_REP_PC_FIND_NAME_ACCEPT_BUDDY_FAIL;
		arrayCallFunc[29] = func_P_FE2CL_REP_PC_BUDDY_WARP_SAME_SHARD_SUCC;
		arrayCallFunc[31] = func_SetRemoveBuddy;
		arrayCallFunc[30] = func_OnBuddyWarpToGroup;
		m_iBuddyListNum = 0;
		charSelectionMode = UnityEngine.Object.FindObjectOfType(typeof(CnCharSelectionMode)) as CnCharSelectionMode;
		bBuddyWarpToGroup = false;
	}

	private void func_OnBuddyWarpToGroup(cnEvent myevent)
	{
		bBuddyWarpToGroup = true;
	}

	private void Start()
	{
	}

	private void Update()
	{
		fTime = Time.realtimeSinceStartup;
		if ((bool)pGUIChat && pGUIChat.bChatEnable && pGUIChat.SendFilter == pGUIChat.TabName[2] && fTime - fRefreshTime > 10f)
		{
			fRefreshTime = fTime;
			if (m_iBuddyListNum > 0)
			{
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_GET_BUDDY_STATE)), 318767164, default(sP_CL2FE_REQ_GET_BUDDY_STATE));
			}
		}
		if (m_iBuddyWarpCooltime > 0 && fTime - fCooltimeChk > 1f)
		{
			m_iBuddyWarpCooltime--;
			fCooltimeChk = fTime;
			pGUIChat.m_iBuddyWarpCoolTime = m_iBuddyWarpCooltime;
		}
	}

	public void ResetReFreshTime()
	{
		fRefreshTime = Time.realtimeSinceStartup;
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.FuncNumber](myevent);
	}

	public void func_P_FE2CL_REP_PC_BUDDY_WARP_SAME_SHARD_SUCC(cnEvent myEvent)
	{
		if (bBuddyWarpToGroup)
		{
			bBuddyWarpToGroup = false;
			return;
		}
		bBuddyWarpToGroup = false;
		Logger.Log("CL2FE_GROUP_LEAVE");
		cnEvent sendevent = new cnEvent(13, 18);
		cnEvent.SendEvent(sendevent);
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_GROUP_LEAVE)), 318767183, default(sP_CL2FE_REQ_PC_GROUP_LEAVE));
	}

	public void func_P_FE2CL_REP_PC_FIND_NAME_MAKE_BUDDY_SUCC(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_REP_PC_FIND_NAME_MAKE_BUDDY_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_REP_PC_FIND_NAME_MAKE_BUDDY_SUCC>(0);
		sP_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY sP_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY2 = new sP_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY
		{
			iBuddyPCUID = structT.iPCUID
		};
		Transform player = UserContainer.GetPlayer();
		Status status = player.GetComponent(typeof(Status)) as Status;
		if (structT.iPCUID != status.iUniqueID)
		{
			if (structT.iNameCheckFlag != 1)
			{
				structT.szFirstName = "Player";
				structT.szLastName = structT.iPCUID.ToString();
			}
			sP_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY2.szFirstName = structT.szFirstName;
			sP_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY2.szLastName = structT.szLastName;
			if (!cnOption.socialOption.bBuddy)
			{
				sP_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY2.iAcceptFlag = 0;
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY)), 318767247, sP_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY2);
			}
			else
			{
				cnGUINanocom.SendMessageBox(gameObject, 0, 69, 13, sP_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY2, "func_P_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY", "func_P_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY_REJECT", structT.szFirstName + " " + structT.szLastName);
			}
		}
	}

	private void func_P_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY(object obj)
	{
		sP_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY sP_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY2 = (sP_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY)obj;
		sP_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY2.iAcceptFlag = 1;
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY)), 318767247, sP_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY2);
	}

	private void func_P_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY_REJECT(object obj)
	{
		sP_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY sP_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY2 = (sP_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY)obj;
		sP_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY2.iAcceptFlag = 0;
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY)), 318767247, sP_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY2);
	}

	public void func_P_FE2CL_REP_PC_FIND_NAME_ACCEPT_BUDDY_FAIL(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_REP_PC_FIND_NAME_ACCEPT_BUDDY_FAIL structT = csSocketData2.GetStructT<sP_FE2CL_REP_PC_FIND_NAME_ACCEPT_BUDDY_FAIL>(0);
		int num = 0;
		if (structT.iErrorCode == 1)
		{
			num = 144;
		}
		if (structT.iErrorCode == 2)
		{
			num = 104;
		}
		if (structT.iErrorCode == 3)
		{
			num = 138;
		}
		if (structT.iErrorCode == 4)
		{
			num = 145;
		}
		if (structT.iErrorCode == 5)
		{
			num = 146;
		}
		if (structT.iErrorCode == 6)
		{
			num = 138;
		}
		Transform player = UserContainer.GetPlayer();
		Status status = player.GetComponent(typeof(Status)) as Status;
		if (status.iUniqueID != structT.iPCUID && num > 0)
		{
			if (structT.iNameCheckFlag != 1)
			{
				structT.szFirstName = "Player";
				structT.szLastName = structT.iPCUID.ToString();
			}
			cnGUINanocom.SendMessageBox(gameObject, 0, num, 7, null, "", "", structT.szFirstName + " " + structT.szLastName);
		}
	}

	public void func_P_FE2CL_REP_PC_FIND_NAME_MAKE_BUDDY_FAIL(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_REP_PC_FIND_NAME_MAKE_BUDDY_FAIL structT = csSocketData2.GetStructT<sP_FE2CL_REP_PC_FIND_NAME_MAKE_BUDDY_FAIL>(0);
		int num = 0;
		if (structT.iErrorCode == 1)
		{
			num = 143;
		}
		if (structT.iErrorCode == 2)
		{
			num = 144;
		}
		if (structT.iErrorCode == 3)
		{
			num = 145;
		}
		if (structT.iErrorCode == 4)
		{
			num = 146;
		}
		if (structT.iErrorCode == 5)
		{
			num = 104;
		}
		Debug.Log("func_P_FE2CL_REP_PC_FIND_NAME_MAKE_BUDDY_FAIL ------ iErrorCode : " + structT.iErrorCode);
		if (num > 0)
		{
			cnGUINanocom.SendMessageBox(gameObject, 0, num, 7, null, "", "", structT.szFirstName + " " + structT.szLastName);
		}
	}

	public void InitList()
	{
		m_iBuddyListNum = 0;
		for (int i = 0; i < 50; i++)
		{
			m_sBuddyList[i].iPCUID = 0L;
		}
	}

	private void func_P_CL2FE_REQ_ACCEPT_MAKE_BUDDY(object obj)
	{
		sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY2 = (sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY)obj;
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY)), 318767158, sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY2);
	}

	private void func_P_CL2FE_REQ_ACCEPT_MAKE_BUDDY_REJECT(object obj)
	{
		sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY2 = (sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY)obj;
		sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY2.iAcceptFlag = 0;
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY)), 318767158, sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY2);
	}

	public void func_FE2CL_PC_BUDDY_WARP_OTHER_SHARD_SUCC(cnEvent myEvent)
	{
		cnSystemMessageManager.SetFocusOUt(focus: false);
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_REP_PC_BUDDY_WARP_OTHER_SHARD_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_REP_PC_BUDDY_WARP_OTHER_SHARD_SUCC>(0);
		m_iChannelNum = structT.iChannelNum;
		cnEvent sendevent = new cnEvent(5, 7);
		cnEvent.SendEvent(sendevent);
		sendevent = new cnEvent(4, 9);
		cnEvent.SendEvent(sendevent);
		sendevent = new cnEvent(7, 3);
		cnEvent.SendEvent(sendevent);
		sendevent = new cnEvent(6, 3);
		cnEvent.SendEvent(sendevent);
		sendevent = new cnEvent(5, 20);
		cnEvent.SendEvent(sendevent);
		sendevent = new cnEvent(9, 6);
		cnEvent.SendEvent(sendevent);
		sendevent = new cnEvent(13, 19);
		cnEvent.SendEvent(sendevent);
		sendevent = new cnEvent(3, 1);
		cnEvent.SendEvent(sendevent);
		sendevent = new cnEvent(2, 0);
		sendevent[0] = 1;
		cnEvent.SendEvent(sendevent);
		sendevent = new cnEvent(2, 3, 8);
		cnEvent.SendEvent(sendevent);
		sendevent = new cnEvent(2, 3, 11);
		sendevent[0] = structT.iShardNum;
		cnEvent.SendEvent(sendevent);
		sendevent = new cnEvent(2, 3, 13);
		cnEvent.SendEvent(sendevent);
		if ((bool)charSelectionMode)
		{
			charSelectionMode = UnityEngine.Object.FindObjectOfType(typeof(CnCharSelectionMode)) as CnCharSelectionMode;
			if ((bool)charSelectionMode)
			{
				charSelectionMode.Play();
			}
		}
		cnSystemMessageManager.SetFocusOUt(focus: false);
	}

	public void func_FE2CL_PC_BUDDYLIST_INFO_SUCC(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		Logger.Log("BuddyList info succ");
		sP_FE2CL_REP_PC_BUDDYLIST_INFO_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_REP_PC_BUDDYLIST_INFO_SUCC>(0);
		for (int i = 0; i < structT.iBuddyCnt && structT.iListNum + i < 50; i++)
		{
			sBuddyBaseInfo structT2 = csSocketData2.GetStructT<sBuddyBaseInfo>(Marshal.SizeOf(typeof(sP_FE2CL_REP_PC_BUDDYLIST_INFO_SUCC)) + Marshal.SizeOf(typeof(sBuddyBaseInfo)) * i);
			m_sBuddyList[structT.iListNum + i] = structT2;
			pGUIChat.m_sBuddyChatStrings[structT2.iPCUID] = new ArrayList();
		}
		m_iBuddyListNum += structT.iBuddyCnt;
	}

	public void func_FE2CL_SEND_BUDDY_MENUCHAT_MESSAGE_SUCC(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_REP_SEND_BUDDY_MENUCHAT_MESSAGE_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_REP_SEND_BUDDY_MENUCHAT_MESSAGE_SUCC>(0);
		pGUIChat.ReceiveBuddyMenuChat(structT);
	}

	public void func_FE2CL_SEND_BUDDY_FREECHAT_MESSAGE_FAIL(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_REP_SEND_BUDDY_FREECHAT_MESSAGE_FAIL structT = csSocketData2.GetStructT<sP_FE2CL_REP_SEND_BUDDY_FREECHAT_MESSAGE_FAIL>(0);
		int num = 0;
		if (structT.iErrorCode == 5)
		{
			num = 135;
		}
		else if (structT.iErrorCode == 3)
		{
			num = 136;
		}
		else if (structT.iErrorCode == 2)
		{
			num = 137;
		}
		if (num > 0)
		{
			if (m_sBuddyList[pGUIChat.iSendIndex].iNameCheckFlag != 1)
			{
				cnGUINanocom.SendMessageBox(gameObject, 0, num, 7, null, "", "", TextManager.GetStr("Player") + " " + m_sBuddyList[pGUIChat.iSendIndex].iPCUID);
			}
			else
			{
				cnGUINanocom.SendMessageBox(gameObject, 0, num, 7, null, "", "", m_sBuddyList[pGUIChat.iSendIndex].szFirstName + " " + m_sBuddyList[pGUIChat.iSendIndex].szLastName);
			}
		}
		pGUIChat.ReceiveBuddyChatFail(structT);
	}

	public void func_FE2CL_SEND_BUDDY_FREECHAT_MESSAGE_SUCC(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_REP_SEND_BUDDY_FREECHAT_MESSAGE_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_REP_SEND_BUDDY_FREECHAT_MESSAGE_SUCC>(0);
		pGUIChat.ReceiveBuddyChat(structT);
	}

	public void func_FE2CL_SET_BUDDY_BLOCK_SUCC(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_REP_SET_BUDDY_BLOCK_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_REP_SET_BUDDY_BLOCK_SUCC>(0);
		if (bRemoveBuddy)
		{
			sP_CL2FE_REQ_REMOVE_BUDDY sP_CL2FE_REQ_REMOVE_BUDDY2 = new sP_CL2FE_REQ_REMOVE_BUDDY
			{
				iBuddyPCUID = structT.iBuddyPCUID,
				iBuddySlot = structT.iBuddySlot
			};
			if (sP_CL2FE_REQ_REMOVE_BUDDY2.iBuddySlot >= 0)
			{
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_REMOVE_BUDDY)), 318767163, sP_CL2FE_REQ_REMOVE_BUDDY2);
			}
			bRemoveBuddy = false;
		}
		else if (structT.iBuddyPCUID == m_sBuddyList[structT.iBuddySlot].iPCUID)
		{
			m_sBuddyList[structT.iBuddySlot].iPCUID = structT.iBuddyPCUID;
			m_sBuddyList[structT.iBuddySlot].bBlocked = 1;
			m_sBuddyList[structT.iBuddySlot].iID = saveIDforIgnoreNew;
			if (pGUIChat.m_sBuddyChatStrings.ContainsKey(structT.iBuddyPCUID))
			{
				pGUIChat.m_sBuddyChatStrings[structT.iBuddyPCUID].Clear();
			}
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_GET_BUDDY_STATE)), 318767164, default(sP_CL2FE_REQ_GET_BUDDY_STATE));
		}
	}

	public void func_FE2CL_REMOVE_BUDDY_SUCC(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_REP_REMOVE_BUDDY_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_REP_REMOVE_BUDDY_SUCC>(0);
		if (structT.iBuddyPCUID == m_sBuddyList[structT.iBuddySlot].iPCUID)
		{
			m_sBuddyList[structT.iBuddySlot].bBlocked = 0;
			m_sBuddyList[structT.iBuddySlot].iPCUID = 0L;
			m_sBuddyList[structT.iBuddySlot].iNameCheckFlag = 0;
			if (pGUIChat.m_sBuddyChatStrings.ContainsKey(structT.iBuddyPCUID))
			{
				pGUIChat.m_sBuddyChatStrings[structT.iBuddyPCUID].Clear();
			}
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_GET_BUDDY_STATE)), 318767164, default(sP_CL2FE_REQ_GET_BUDDY_STATE));
		}
	}

	public void func_FE2CL_GET_BUDDY_STYLE_SUCC(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
	}

	public void func_FE2CL_GET_BUDDY_STATE_SUCC(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_REP_GET_BUDDY_STATE_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_REP_GET_BUDDY_STATE_SUCC>(0);
		for (int i = 0; i < 50; i++)
		{
			m_sBuddyList[i].iID = structT.aBuddyID[i];
			if (m_sBuddyList[i].iPCState != (sbyte)structT.aBuddyState[i])
			{
				pGUIChat.m_iBuddyIndex = -1;
			}
			m_sBuddyList[i].iPCState = (sbyte)structT.aBuddyState[i];
		}
	}

	public void func_FE2CL_REQUEST_MAKE_BUDDY_SUCC(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
	}

	public void func_FE2CL_ACCEPT_MAKE_BUDDY_SUCC(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_REP_ACCEPT_MAKE_BUDDY_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_REP_ACCEPT_MAKE_BUDDY_SUCC>(0);
		ref sBuddyBaseInfo reference = ref m_sBuddyList[structT.iBuddySlot];
		reference = structT.BuddyInfo;
		m_iBuddyListNum++;
		string text = m_sBuddyList[structT.iBuddySlot].szFirstName + " " + m_sBuddyList[structT.iBuddySlot].szLastName;
		if (m_sBuddyList[structT.iBuddySlot].iNameCheckFlag != 1)
		{
			text = "Player " + m_sBuddyList[structT.iBuddySlot].iPCUID;
		}
		if (!pGUIChat.m_sBuddyChatStrings.ContainsKey(structT.BuddyInfo.iPCUID))
		{
			pGUIChat.m_sBuddyChatStrings[structT.BuddyInfo.iPCUID] = new ArrayList();
		}
		else
		{
			pGUIChat.m_sBuddyChatStrings[structT.BuddyInfo.iPCUID].Clear();
		}
		cnGUINanocom.SendMessageBox(gameObject, 0, 140, 5, null, "", "", text);
		SoundUtil.Playsound("Action_Sucess");
	}

	public void func_FE2CL_ACCEPT_MAKE_BUDDY_FAIL(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_REP_ACCEPT_MAKE_BUDDY_FAIL structT = csSocketData2.GetStructT<sP_FE2CL_REP_ACCEPT_MAKE_BUDDY_FAIL>(0);
		Transform player = UserContainer.GetPlayer();
		Status status = player.GetComponent(typeof(Status)) as Status;
		Logger.Log("eBtn_BuddyDecline : " + structT.iBuddyPCUID + " , " + status.iUniqueID);
		if (structT.iBuddyPCUID == status.iUniqueID)
		{
			return;
		}
		int num = 0;
		if (structT.iErrorCode == 6)
		{
			num = 138;
		}
		if (num <= 0)
		{
			return;
		}
		Transform transform = UserContainer.SearchPlayer(structT.iBuddyID);
		string text = "none";
		if (transform != null)
		{
			cnAvatarStatus cnAvatarStatus2 = transform.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
			if (cnAvatarStatus2.iNameCheck != 1)
			{
				cnAvatarStatus2.szFirstName = "Player";
				cnAvatarStatus2.szLastName = structT.iBuddyPCUID.ToString();
			}
			text = cnAvatarStatus2.szFirstName + " " + cnAvatarStatus2.szLastName;
			Logger.Log("eBtn_BuddyDecline : " + structT.iBuddyID + " " + structT.iBuddyPCUID + " " + text + "  , " + status.iUniqueID);
			cnGUINanocom.SendMessageBox(gameObject, 0, num, 7, null, "", "", text);
			SoundUtil.Playsound("Action_Failure01");
		}
	}

	private bool IsBlockedU(long iTargetUID)
	{
		GameObject manager = GlobalManager.GetManager(14);
		cnBuddySystemManager cnBuddySystemManager2 = manager.GetComponent(typeof(cnBuddySystemManager)) as cnBuddySystemManager;
		for (int i = 0; i < 50; i++)
		{
			if (cnBuddySystemManager2.m_sBuddyList[i].iPCUID != 0L && iTargetUID == cnBuddySystemManager2.m_sBuddyList[i].iPCUID)
			{
				return 0 != cnBuddySystemManager2.m_sBuddyList[i].bBlocked;
			}
		}
		return false;
	}

	public void func_FE2CL_REQUEST_MAKE_BUDDY_SUCC_TO_ACCEPTER(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_REP_REQUEST_MAKE_BUDDY_SUCC_TO_ACCEPTER structT = csSocketData2.GetStructT<sP_FE2CL_REP_REQUEST_MAKE_BUDDY_SUCC_TO_ACCEPTER>(0);
		Transform player = UserContainer.GetPlayer();
		Status status = player.GetComponent(typeof(Status)) as Status;
		if (structT.iBuddyID != status.iID)
		{
			return;
		}
		cnEvent cnEvent2 = new cnEvent(5, 2);
		cnEvent2[0] = structT.iRequestID;
		cnEvent.SendEvent(cnEvent2);
		Transform transform = UserContainer.SearchPlayer(structT.iRequestID);
		if (!(transform != null))
		{
			return;
		}
		sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY2 = new sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY
		{
			iAcceptFlag = 1,
			iBuddyID = structT.iRequestID
		};
		cnAvatarStatus cnAvatarStatus2 = transform.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		Status status2 = transform.GetComponent(typeof(Status)) as Status;
		sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY2.iBuddyPCUID = status2.iUniqueID;
		if (!IsBlockedU(status2.iUniqueID))
		{
			if (!cnOption.socialOption.bBuddy)
			{
				sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY2.iAcceptFlag = 0;
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY)), 318767158, sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY2);
			}
			else
			{
				cnGUINanocom.SendMessageBox(gameObject, 0, 69, 13, sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY2, "func_P_CL2FE_REQ_ACCEPT_MAKE_BUDDY", "func_P_CL2FE_REQ_ACCEPT_MAKE_BUDDY_REJECT", cnAvatarStatus2.szFirstName + " " + cnAvatarStatus2.szLastName);
			}
		}
	}

	public void func_FE2CL_REQUEST_MAKE_BUDDY_FAIL(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_REP_REQUEST_MAKE_BUDDY_FAIL structT = csSocketData2.GetStructT<sP_FE2CL_REP_REQUEST_MAKE_BUDDY_FAIL>(0);
		Transform transform = UserContainer.SearchPlayer(structT.iBuddyID);
		if (transform != null)
		{
			cnAvatarStatus cnAvatarStatus2 = transform.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
			int iStrNum = 105;
			if (structT.iErrorCode == 3)
			{
				iStrNum = 145;
			}
			if (structT.iErrorCode == 4)
			{
				iStrNum = 139;
			}
			if (structT.iErrorCode == 5)
			{
				iStrNum = 146;
			}
			Debug.Log("func_FE2CL_REQUEST_MAKE_BUDDY_FAIL ---- iErrorCode : " + structT.iErrorCode);
			cnGUINanocom.SendMessageBox(gameObject, 0, iStrNum, 7, null, "", "", cnAvatarStatus2.szFirstName);
			SoundUtil.Playsound("Action_Failure01");
		}
	}

	public void func_FE2CL_GET_BUDDY_STATE_FAIL(cnEvent myEvent)
	{
	}

	public void func_FE2CL_REMOVE_BUDDY_FAIL(cnEvent myEvent)
	{
		SoundUtil.Playsound("Action_Failure01");
	}

	public void func_FE2CL_SET_PC_BLOCK_SUCC(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_REP_SET_PC_BLOCK_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_REP_SET_PC_BLOCK_SUCC>(0);
		Transform transform = UserContainer.SearchPlayer(structT.iBlock_ID);
		cnAvatarStatus cnAvatarStatus2 = transform.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		m_sBuddyList[structT.iBuddySlot].szFirstName = cnAvatarStatus2.szFirstName;
		m_sBuddyList[structT.iBuddySlot].szLastName = cnAvatarStatus2.szLastName;
		m_sBuddyList[structT.iBuddySlot].iPCUID = structT.iBlock_PCUID;
		m_sBuddyList[structT.iBuddySlot].iID = structT.iBlock_ID;
		m_sBuddyList[structT.iBuddySlot].bBlocked = 1;
		m_sBuddyList[structT.iBuddySlot].iNameCheckFlag = cnAvatarStatus2.iNameCheck;
	}

	public void func_FE2CL_PC_BUDDY_WARP_FAIL(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_REP_PC_BUDDY_WARP_FAIL structT = csSocketData2.GetStructT<sP_FE2CL_REP_PC_BUDDY_WARP_FAIL>(0);
		cnSystemMessageManager.SetFocusOUt(focus: false);
		SoundUtil.Playsound("Action_Failure01");
		if (pGUIChat != null)
		{
			pGUIChat.WarpFail(structT.iErrorCode);
		}
	}

	public void func_FE2CL_SEND_ALL_GROUP_MENUCHAT_MESSAGE_SUCC(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_REP_SEND_ALL_GROUP_MENUCHAT_MESSAGE_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_REP_SEND_ALL_GROUP_MENUCHAT_MESSAGE_SUCC>(0);
		pGUIChat.ReceiveGroupMenuChat(structT);
	}

	public void func_FE2CL_SEND_ALL_GROUP_FREECHAT_MESSAGE_SUCC(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_REP_SEND_ALL_GROUP_FREECHAT_MESSAGE_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_REP_SEND_ALL_GROUP_FREECHAT_MESSAGE_SUCC>(0);
		pGUIChat.ReceiveGroupChat(structT);
	}

	public void func_FE2CL_SEND_ALL_GROUP_MENUCHAT_MESSAGE_FAIL(cnEvent myEvent)
	{
	}

	public void func_FE2CL_SEND_ALL_GROUP_FREECHAT_MESSAGE_FAIL(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_REP_SEND_ALL_GROUP_FREECHAT_MESSAGE_FAIL structT = csSocketData2.GetStructT<sP_FE2CL_REP_SEND_ALL_GROUP_FREECHAT_MESSAGE_FAIL>(0);
		pGUIChat.ReceiveGroupChatFail();
	}

	public void func_FE2CL_SEND_ANY_GROUP_MENUCHAT_MESSAGE_SUCC(cnEvent myEvent)
	{
	}

	public void func_FE2CL_SEND_ANY_GROUP_FREECHAT_MESSAGE_SUCC(cnEvent myEvent)
	{
	}

	public void func_FE2CL_SEND_ANY_GROUP_MENUCHAT_MESSAGE_FAIL(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_REP_SEND_ANY_GROUP_FREECHAT_MESSAGE_FAIL structT = csSocketData2.GetStructT<sP_FE2CL_REP_SEND_ANY_GROUP_FREECHAT_MESSAGE_FAIL>(0);
		pGUIChat.ReceiveGroupChatFail();
	}

	public void func_FE2CL_SEND_ANY_GROUP_FREECHAT_MESSAGE_FAIL(cnEvent myEvent)
	{
	}

	public void func_SetRemoveBuddy(cnEvent myEvent)
	{
		bRemoveBuddy = true;
	}
}

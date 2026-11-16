using System.Runtime.InteropServices;
using UnityEngine;

public class cnGroupManager : MonoBehaviour
{
	public enum FuncType
	{
		SetPlayer,
		CL2FE_GROUP_INVITE_REFUSE,
		CL2FE_GROUP_JOIN,
		CL2FE_GROUP_LEAVE,
		FE2CL_GROUP_INVITE,
		FE2CL_GROUP_INVITE_FAIL,
		FE2CL_GROUP_INVITE_REFUSE,
		FE2CL_GROUP_JOIN,
		FE2CL_GROUP_JOIN_FAIL,
		FE2CL_GROUP_JOIN_SUCC,
		FE2CL_GROUP_LEAVE,
		FE2CL_GROUP_LEAVE_FAIL,
		FE2CL_GROUP_LEAVE_SUCC,
		FE2CL_GROUP_MEMBER_INFO,
		FE2CL_NPCGROUP_INVITE,
		FE2CL_NPCGROUP_KICK,
		GetGroupUser,
		GetGroupSize,
		OnBuddyWarpGroupLeave,
		ShardWarpGroupClear,
		Max
	}

	public enum NumDef
	{
		Group_Member_Max = 4
	}

	public delegate void ManagerFunc(cnEvent myevent);

	public static string OwnName = "GroupManager";

	public sPCGroupMemberInfo[] m_sGroupInfo = new sPCGroupMemberInfo[4];

	public sNPCGroupMemberInfo m_NpcGroupInfo;

	public int m_iGroupSize;

	public int m_iNpcGroupSize;

	public Transform Player;

	public Status mystatus;

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[20];

	public bool bFlagWarpGroupLeave;

	private void Awake()
	{
		arrayCallFunc[0] = SetPlayer;
		arrayCallFunc[1] = func_CL2FE_GROUP_INVITE_REFUSE;
		arrayCallFunc[2] = func_CL2FE_GROUP_JOIN;
		arrayCallFunc[3] = func_CL2FE_GROUP_LEAVE;
		arrayCallFunc[4] = func_FE2CL_GROUP_INVITE;
		arrayCallFunc[5] = func_FE2CL_GROUP_INVITE_FAIL;
		arrayCallFunc[6] = func_FE2CL_GROUP_INVITE_REFUSE;
		arrayCallFunc[7] = func_FE2CL_GROUP_JOIN;
		arrayCallFunc[9] = func_FE2CL_GROUP_JOIN_SUCC;
		arrayCallFunc[8] = func_FE2CL_GROUP_JOIN_FAIL;
		arrayCallFunc[10] = func_FE2CL_GROUP_LEAVE;
		arrayCallFunc[12] = func_FE2CL_GROUP_LEAVE_SUCC;
		arrayCallFunc[11] = func_FE2CL_GROUP_LEAVE_FAIL;
		arrayCallFunc[13] = func_FE2CL_GROUP_MEMBER_INFO;
		arrayCallFunc[16] = ReceiveGetGroupUser;
		arrayCallFunc[17] = ReceiveGetGroupSize;
		arrayCallFunc[18] = ReceiveOnBuddyWarpGroupLeave;
		arrayCallFunc[14] = func_FE2CL_NPCGROUP_INVITE_SUCC;
		arrayCallFunc[15] = func_P_FE2CL_REP_NPC_GROUP_KICK_SUCC;
		arrayCallFunc[19] = func_FE2CL_GROUP_LEAVE_SUCC;
		bFlagWarpGroupLeave = true;
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.FuncNumber](myevent);
	}

	public void SetPlayer(cnEvent myevent)
	{
		Player = (Transform)myevent[0];
		mystatus = Player.GetComponent(typeof(Status)) as Status;
	}

	private void ReceiveOnBuddyWarpGroupLeave(cnEvent myevent)
	{
		bFlagWarpGroupLeave = false;
	}

	private void ReceiveGetGroupUser(cnEvent myevent)
	{
		long num = (long)myevent[0];
		for (int i = 0; i < m_iGroupSize; i++)
		{
			if (m_sGroupInfo[i].iPCUID == (ulong)num)
			{
				myevent[0] = m_sGroupInfo[i];
				return;
			}
		}
		myevent[0] = null;
	}

	private void ReceiveGetGroupSize(cnEvent myevent)
	{
		myevent[0] = m_iGroupSize;
		myevent[1] = m_iNpcGroupSize;
	}

	public void func_CL2FE_GROUP_INVITE_REFUSE(cnEvent myevent)
	{
		Logger.Log("CL2FE_GROUP_INVITE_REFUSE");
		sP_CL2FE_REQ_PC_GROUP_INVITE_REFUSE sP_CL2FE_REQ_PC_GROUP_INVITE_REFUSE2 = (sP_CL2FE_REQ_PC_GROUP_INVITE_REFUSE)myevent[1];
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_GROUP_INVITE_REFUSE)), 318767181, sP_CL2FE_REQ_PC_GROUP_INVITE_REFUSE2);
	}

	public void func_CL2FE_GROUP_JOIN(cnEvent myevent)
	{
		Logger.Log("CL2FE_GROUP_JOIN");
		sP_CL2FE_REQ_PC_GROUP_JOIN sP_CL2FE_REQ_PC_GROUP_JOIN2 = (sP_CL2FE_REQ_PC_GROUP_JOIN)myevent[0];
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_GROUP_JOIN)), 318767182, sP_CL2FE_REQ_PC_GROUP_JOIN2);
	}

	public void func_CL2FE_GROUP_LEAVE(cnEvent myevent)
	{
		Logger.Log("CL2FE_GROUP_LEAVE");
		sP_CL2FE_REQ_PC_GROUP_LEAVE sP_CL2FE_REQ_PC_GROUP_LEAVE2 = (sP_CL2FE_REQ_PC_GROUP_LEAVE)myevent[0];
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_GROUP_LEAVE)), 318767183, sP_CL2FE_REQ_PC_GROUP_LEAVE2);
	}

	private bool IsBlocked(int iTargetID)
	{
		GameObject manager = GlobalManager.GetManager(14);
		cnBuddySystemManager cnBuddySystemManager2 = manager.GetComponent(typeof(cnBuddySystemManager)) as cnBuddySystemManager;
		for (int i = 0; i < 50; i++)
		{
			if (cnBuddySystemManager2.m_sBuddyList[i].iID != 0 && iTargetID == cnBuddySystemManager2.m_sBuddyList[i].iID)
			{
				return 0 != cnBuddySystemManager2.m_sBuddyList[i].bBlocked;
			}
		}
		return false;
	}

	public void func_FE2CL_GROUP_INVITE(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_PC_GROUP_INVITE structT = csSocketData2.GetStructT<sP_FE2CL_PC_GROUP_INVITE>(0);
		if (!cnOption.socialOption.bGroup)
		{
			Logger.Log("CL2FE_GROUP_INVITE_REFUSE");
			cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_GROUP_INVITE_REFUSE
			{
				iID_From = structT.iHostID
			}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_GROUP_INVITE_REFUSE)), iPackID: 318767181);
		}
		else if (!IsBlocked(structT.iHostID))
		{
			Transform transform = UserContainer.SearchPlayer(structT.iHostID);
			if (transform != null)
			{
				sP_CL2FE_REQ_PC_GROUP_JOIN sP_CL2FE_REQ_PC_GROUP_JOIN2 = default;
				sP_CL2FE_REQ_PC_GROUP_INVITE_REFUSE sP_CL2FE_REQ_PC_GROUP_INVITE_REFUSE2 = default;
				sP_CL2FE_REQ_PC_GROUP_JOIN2.iID_From = structT.iHostID;
				sP_CL2FE_REQ_PC_GROUP_INVITE_REFUSE2.iID_From = structT.iHostID;
				cnAvatarStatus cnAvatarStatus2 = transform.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnEvent cnEvent2 = new cnEvent();
				cnEvent2[0] = sP_CL2FE_REQ_PC_GROUP_JOIN2;
				cnEvent2[1] = sP_CL2FE_REQ_PC_GROUP_INVITE_REFUSE2;
				cnGUINanocom.SendMessageBox(gameObject, 0, 61, 14, cnEvent2, "func_CL2FE_GROUP_JOIN", "func_CL2FE_GROUP_INVITE_REFUSE", cnAvatarStatus2.szFirstName + " " + cnAvatarStatus2.szLastName);
			}
		}
	}

	public void func_FE2CL_GROUP_INVITE_FAIL(cnEvent myEvent)
	{
		cnSystemMessageManager.SendSystemMessageBox(gameObject, 59, "", "", (string[])null);
		SoundUtil.Playsound("Action_Failure01");
	}

	public void func_FE2CL_GROUP_INVITE_REFUSE(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		Transform transform = UserContainer.SearchPlayer(csSocketData2.GetStructT<sP_FE2CL_PC_GROUP_INVITE_REFUSE>(0).iID_To);
		if ((bool)transform)
		{
			cnAvatarStatus cnAvatarStatus2 = transform.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
			string[] array = new string[1];
			string text = (array[0] = cnAvatarStatus2.szFirstName + " " + cnAvatarStatus2.szLastName);
			cnGUINanocom.SendMessageBox(gameObject, 0, 62, 3, null, "", "", text);
			SoundUtil.Playsound("Action_Failure01");
		}
	}

	public void func_FE2CL_GROUP_JOIN(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_PC_GROUP_JOIN structT = csSocketData2.GetStructT<sP_FE2CL_PC_GROUP_JOIN>(0);
		m_iGroupSize = structT.iMemberPCCnt;
		cnEvent sendevent = new cnEvent(5, 17);
		cnEvent.SendEvent(sendevent);
		sendevent = new cnEvent(5, 18);
		int num = 0;
		for (int i = 0; i < m_iGroupSize; i++)
		{
			sPCGroupMemberInfo structT2 = csSocketData2.GetStructT<sPCGroupMemberInfo>(Marshal.SizeOf(typeof(sP_FE2CL_PC_GROUP_JOIN)) + Marshal.SizeOf(typeof(sPCGroupMemberInfo)) * i);
			if (mystatus.iID != structT2.iPC_ID)
			{
				sendevent[num++] = structT2.iPC_ID;
			}
			m_sGroupInfo[i] = structT2;
			if (m_sGroupInfo[i].iPC_ID != mystatus.iID)
			{
				Transform transform = UserContainer.SearchPlayer(m_sGroupInfo[i].iPC_ID);
				if (transform != null)
				{
					Status status = transform.GetComponent(typeof(Status)) as Status;
					status.iCurHP = m_sGroupInfo[i].iHP;
					status.iMaxHP = m_sGroupInfo[i].iMaxHP;
					status.iLevel = m_sGroupInfo[i].iLv;
				}
			}
			if (m_sGroupInfo[i].iNameCheck != 1)
			{
				m_sGroupInfo[i].szFirstName = "Player";
				m_sGroupInfo[i].szLastName = m_sGroupInfo[i].iPCUID.ToString();
			}
		}
		m_iNpcGroupSize = structT.iMemberNPCCnt;
		if (m_iNpcGroupSize > 0)
		{
			m_NpcGroupInfo = csSocketData2.GetStructT<sNPCGroupMemberInfo>(Marshal.SizeOf(typeof(sP_FE2CL_PC_GROUP_JOIN)) + Marshal.SizeOf(typeof(sPCGroupMemberInfo)) * m_iGroupSize);
		}
		cnEvent.SendEvent(sendevent);
	}

	public void func_FE2CL_GROUP_JOIN_FAIL(cnEvent myevent)
	{
		cnSystemMessageManager.SendSystemMessageBox(gameObject, 60, "", "", (string[])null);
		SoundUtil.Playsound("Action_Failure01");
	}

	public void func_FE2CL_GROUP_JOIN_SUCC(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_PC_GROUP_JOIN_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_PC_GROUP_JOIN_SUCC>(0);
		m_iGroupSize = structT.iMemberPCCnt;
		int num = 0;
		cnEvent cnEvent2 = new cnEvent(5, 18);
		for (int i = 0; i < m_iGroupSize; i++)
		{
			sPCGroupMemberInfo structT2 = csSocketData2.GetStructT<sPCGroupMemberInfo>(Marshal.SizeOf(typeof(sP_FE2CL_PC_GROUP_JOIN_SUCC)) + Marshal.SizeOf(typeof(sPCGroupMemberInfo)) * i);
			if (mystatus.iID != structT2.iPC_ID)
			{
				cnEvent2[num++] = structT2.iPC_ID;
			}
			m_sGroupInfo[i] = structT2;
			if (m_sGroupInfo[i].iPC_ID != mystatus.iID)
			{
				Transform transform = UserContainer.SearchPlayer(m_sGroupInfo[i].iPC_ID);
				if (transform != null)
				{
					Status status = transform.GetComponent(typeof(Status)) as Status;
					status.iCurHP = m_sGroupInfo[i].iHP;
					status.iMaxHP = m_sGroupInfo[i].iMaxHP;
					status.iLevel = m_sGroupInfo[i].iLv;
				}
			}
			if (m_sGroupInfo[i].iNameCheck != 1)
			{
				m_sGroupInfo[i].szFirstName = "Player";
				m_sGroupInfo[i].szLastName = m_sGroupInfo[i].iPCUID.ToString();
			}
		}
		cnEvent.SendEvent(cnEvent2);
		m_iNpcGroupSize = structT.iMemberNPCCnt;
		if (m_iNpcGroupSize > 0)
		{
			m_NpcGroupInfo = csSocketData2.GetStructT<sNPCGroupMemberInfo>(Marshal.SizeOf(typeof(sP_FE2CL_PC_GROUP_JOIN_SUCC)) + Marshal.SizeOf(typeof(sPCGroupMemberInfo)) * m_iGroupSize);
		}
	}

	public void func_FE2CL_GROUP_LEAVE(cnEvent myEvent)
	{
		cnEvent sendevent = new cnEvent(5, 17);
		cnEvent.SendEvent(sendevent);
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_PC_GROUP_LEAVE structT = csSocketData2.GetStructT<sP_FE2CL_PC_GROUP_LEAVE>(0);
		for (int i = 0; i < m_iGroupSize; i++)
		{
			if (structT.iID_LeaveMember == m_sGroupInfo[i].iPC_ID)
			{
				if (m_sGroupInfo[i].iNameCheck != 1)
				{
					m_sGroupInfo[i].szFirstName = "Player";
					m_sGroupInfo[i].szLastName = m_sGroupInfo[i].iPCUID.ToString();
				}
				int iStrNum = 63;
				cnGUINanocom.SendMessageBox(gameObject, 0, iStrNum, 7, null, "", "", m_sGroupInfo[i].szFirstName + " " + m_sGroupInfo[i].szLastName);
				break;
			}
		}
		m_iGroupSize = structT.iMemberPCCnt;
		int num = 0;
		sendevent = new cnEvent(5, 18);
		for (int j = 0; j < m_iGroupSize; j++)
		{
			sPCGroupMemberInfo structT2 = csSocketData2.GetStructT<sPCGroupMemberInfo>(Marshal.SizeOf(typeof(sP_FE2CL_PC_GROUP_LEAVE)) + Marshal.SizeOf(typeof(sPCGroupMemberInfo)) * j);
			if (mystatus.iID != structT2.iPC_ID)
			{
				sendevent[num++] = structT2.iPC_ID;
			}
			m_sGroupInfo[j] = structT2;
			if (m_sGroupInfo[j].iPC_ID != mystatus.iID)
			{
				Transform transform = UserContainer.SearchPlayer(m_sGroupInfo[j].iPC_ID);
				if (transform != null)
				{
					Status status = transform.GetComponent(typeof(Status)) as Status;
					status.iCurHP = m_sGroupInfo[j].iHP;
					status.iMaxHP = m_sGroupInfo[j].iMaxHP;
					status.iLevel = m_sGroupInfo[j].iLv;
				}
			}
			if (m_sGroupInfo[j].iNameCheck != 1)
			{
				m_sGroupInfo[j].szFirstName = "Player";
				m_sGroupInfo[j].szLastName = m_sGroupInfo[j].iPCUID.ToString();
			}
		}
		cnEvent.SendEvent(sendevent);
		m_iNpcGroupSize = structT.iMemberNPCCnt;
		if (m_iNpcGroupSize > 0)
		{
			m_NpcGroupInfo = csSocketData2.GetStructT<sNPCGroupMemberInfo>(Marshal.SizeOf(typeof(sP_FE2CL_PC_GROUP_LEAVE)) + Marshal.SizeOf(typeof(sPCGroupMemberInfo)) * m_iGroupSize);
		}
	}

	public void func_FE2CL_GROUP_LEAVE_SUCC(cnEvent myEvent)
	{
		int num = 147;
		if (bFlagWarpGroupLeave)
		{
			cnGUINanocom.SendMessageBox(gameObject, 0, 147, 7, (object)null, "", "", (string[])null);
		}
		bFlagWarpGroupLeave = true;
		m_iGroupSize = 0;
		m_iNpcGroupSize = 0;
		cnEvent sendevent = new cnEvent(5, 17);
		cnEvent.SendEvent(sendevent);
	}

	public void func_FE2CL_GROUP_LEAVE_FAIL(cnEvent myEvent)
	{
		SoundUtil.Playsound("Action_Failure01");
	}

	public void func_FE2CL_GROUP_MEMBER_INFO(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_PC_GROUP_MEMBER_INFO structT = csSocketData2.GetStructT<sP_FE2CL_PC_GROUP_MEMBER_INFO>(0);
		m_iGroupSize = structT.iMemberPCCnt;
		int num = 0;
		for (int i = 0; i < m_iGroupSize; i++)
		{
			sPCGroupMemberInfo structT2 = csSocketData2.GetStructT<sPCGroupMemberInfo>(Marshal.SizeOf(typeof(sP_FE2CL_PC_GROUP_MEMBER_INFO)) + Marshal.SizeOf(typeof(sPCGroupMemberInfo)) * i);
			m_sGroupInfo[i] = structT2;
			if (m_sGroupInfo[i].iPC_ID != mystatus.iID)
			{
				Transform transform = UserContainer.SearchPlayer(m_sGroupInfo[i].iPC_ID);
				if (transform != null)
				{
					Status status = transform.GetComponent(typeof(Status)) as Status;
					status.iCurHP = m_sGroupInfo[i].iHP;
					status.iMaxHP = m_sGroupInfo[i].iMaxHP;
					status.iLevel = m_sGroupInfo[i].iLv;
					if (m_sGroupInfo[i].bNano == 1)
					{
						NanoContainer nanoContainer = transform.GetComponent(typeof(NanoContainer)) as NanoContainer;
						nanoContainer.SetCurrentStamina(m_sGroupInfo[i].Nano.iStamina);
					}
				}
			}
			if (m_sGroupInfo[i].iNameCheck != 1)
			{
				m_sGroupInfo[i].szFirstName = "Player";
				m_sGroupInfo[i].szLastName = m_sGroupInfo[i].iPCUID.ToString();
			}
		}
		m_iNpcGroupSize = structT.iMemberNPCCnt;
		if (m_iNpcGroupSize > 0)
		{
			m_NpcGroupInfo = csSocketData2.GetStructT<sNPCGroupMemberInfo>(Marshal.SizeOf(typeof(sP_FE2CL_PC_GROUP_MEMBER_INFO)) + Marshal.SizeOf(typeof(sPCGroupMemberInfo)) * m_iGroupSize);
		}
	}

	public void func_FE2CL_NPCGROUP_INVITE_SUCC(cnEvent myEvent)
	{
		Logger.Log("process npc invite succ");
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_REP_NPC_GROUP_INVITE_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_REP_NPC_GROUP_INVITE_SUCC>(0);
		m_iGroupSize = structT.iMemberPCCnt;
		int num = 0;
		cnEvent cnEvent2 = new cnEvent(5, 18);
		for (int i = 0; i < m_iGroupSize; i++)
		{
			sPCGroupMemberInfo structT2 = csSocketData2.GetStructT<sPCGroupMemberInfo>(Marshal.SizeOf(typeof(sP_FE2CL_REP_NPC_GROUP_INVITE_SUCC)) + Marshal.SizeOf(typeof(sPCGroupMemberInfo)) * i);
			if (mystatus.iID != structT2.iPC_ID)
			{
				cnEvent2[num++] = structT2.iPC_ID;
			}
			m_sGroupInfo[i] = structT2;
			Logger.Log("func_FE2CL_NPCGROUP_INVITE_SUCC  " + i + "  " + m_sGroupInfo[i].Nano.iID);
			if (m_sGroupInfo[i].iNameCheck != 1)
			{
				m_sGroupInfo[i].szFirstName = "Player";
				m_sGroupInfo[i].szLastName = m_sGroupInfo[i].iPCUID.ToString();
			}
		}
		cnEvent.SendEvent(cnEvent2);
		m_iNpcGroupSize = structT.iMemberNPCCnt;
		if (m_iNpcGroupSize > 0)
		{
			m_NpcGroupInfo = csSocketData2.GetStructT<sNPCGroupMemberInfo>(Marshal.SizeOf(typeof(sP_FE2CL_REP_NPC_GROUP_INVITE_SUCC)) + Marshal.SizeOf(typeof(sPCGroupMemberInfo)) * m_iGroupSize);
		}
	}

	public void func_P_FE2CL_REP_NPC_GROUP_KICK_SUCC(cnEvent myEvent)
	{
		Logger.Log("process npc kick succ");
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		sP_FE2CL_REP_NPC_GROUP_KICK_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_REP_NPC_GROUP_KICK_SUCC>(0);
		m_iGroupSize = structT.iMemberPCCnt;
		int num = 0;
		cnEvent cnEvent2 = new cnEvent(5, 18);
		for (int i = 0; i < m_iGroupSize; i++)
		{
			sPCGroupMemberInfo structT2 = csSocketData2.GetStructT<sPCGroupMemberInfo>(Marshal.SizeOf(typeof(sP_FE2CL_REP_NPC_GROUP_KICK_SUCC)) + Marshal.SizeOf(typeof(sPCGroupMemberInfo)) * i);
			if (mystatus.iID != structT2.iPC_ID)
			{
				cnEvent2[num++] = structT2.iPC_ID;
			}
			m_sGroupInfo[i] = structT2;
			Logger.Log("func_P_FE2CL_REP_NPC_GROUP_KICK_SUCC  " + i + "  " + m_sGroupInfo[i].Nano.iID);
			if (m_sGroupInfo[i].iNameCheck != 1)
			{
				m_sGroupInfo[i].szFirstName = "Player";
				m_sGroupInfo[i].szLastName = m_sGroupInfo[i].iPCUID.ToString();
			}
		}
		cnEvent.SendEvent(cnEvent2);
		m_iNpcGroupSize = structT.iMemberNPCCnt;
		int iNPC_Type = m_NpcGroupInfo.iNPC_Type;
		if (m_iNpcGroupSize > 0)
		{
			m_NpcGroupInfo = csSocketData2.GetStructT<sNPCGroupMemberInfo>(Marshal.SizeOf(typeof(sP_FE2CL_REP_NPC_GROUP_KICK_SUCC)) + Marshal.SizeOf(typeof(sPCGroupMemberInfo)) * m_iGroupSize);
		}
		Logger.Log("Npc Kick : " + iNPC_Type);
		cnEvent2 = new cnEvent(12, 20);
		cnEvent2[0] = iNPC_Type;
		cnEvent.SendEvent(cnEvent2);
	}
}

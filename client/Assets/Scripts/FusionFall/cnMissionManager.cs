using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

public class cnMissionManager : MonoBehaviour
{
	public enum FuncType
	{
		GetActiveMission,
		GetCompleteMission,
		CheckMissionKillCount,
		CheckMissionItemCount,
		KillMissionNPC,
		RequestTaskStart,
		RequestTaskEnd,
		ClearMissionManager,
		CheckToActiveTask,
		GetToChargeChangeGuide,
		GetNpcMission,
		SetAvatar,
		GetStartCondition,
		GetCompleteCondition,
		GetMissionCondition,
		GetMissionTask,
		GetMission,
		GetSelectMission,
		SetSelectMission,
		StartGame,
		CheckEscortQuest,
		ProcessStartSucc,
		ProcessStartFail,
		ProsessEndSucc,
		ProsessEndFail,
		SetMissionTaskFlag,
		DelActiveMissionSucc,
		DelActiveMissionFail,
		ReceiveCheckNanoFreeTuning,
		CheckWarpMission,
		ChangeGuide,
		GetMissionNano,
		MissionClear,
		IsRepeatCompleated,
		Max
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated89 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal GameObject _003C90_003Ago_003E;

		internal int _003C90_003AnpcNum_003E;

		internal string _003C90_003Astr_003E;

		internal int _0024PC;

		internal object _0024current;

		object IEnumerator<object>.Current
		{
			get
			{
				if (_0024PC <= 0)
				{
					throw new InvalidOperationException();
				}
				return _0024current;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				if (_0024PC <= 0)
				{
					throw new InvalidOperationException();
				}
				return _0024current;
			}
		}

		public _003C_003Ec__CompilerGenerated89(int _0024PC)
		{
			this._0024PC = _0024PC;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_0024current = new WaitForSeconds(8f);
					_0024PC = 1;
					return true;
				case 1:
					cnGUINanocom.SendMessageBox(_003C90_003Ago_003E, _003C90_003AnpcNum_003E, _003C90_003Astr_003E, 9, (object)null, "", "", (string[])null);
					_0024PC = -1;
					break;
				}
				return false;
			}
			catch
			{
				//try-fault
				Dispose();
				throw;
			}
		}

		public void Dispose()
		{
			switch (_0024PC)
			{
			case 0:
			case 1:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated90 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated435
		{
			internal GameObject _003C329_003ANanoTimeEffect_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated436
		{
			internal int _003C330_003Aicount_003E;
		}

		internal AssetBundleRequest _003C91_003Arequest_003E;

		internal cnMissionManager _003C91_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated436 _003C91_003Ascope330_003E;

		internal _003C_003Ec__CompilerGenerated435 _003C91_003Ascope329_003E;

		object IEnumerator<object>.Current
		{
			get
			{
				if (_0024PC <= 0)
				{
					throw new InvalidOperationException();
				}
				return _0024current;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				if (_0024PC <= 0)
				{
					throw new InvalidOperationException();
				}
				return _0024current;
			}
		}

		public _003C_003Ec__CompilerGenerated90(int _0024PC, cnMissionManager parent)
		{
			this._0024PC = _0024PC;
			_003C91_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C91_003Arequest_003E = EffectController.PreloadEffect(710);
					if (_003C91_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_004e;
				case 1:
					if (!((AsynchronousOperation)_003C91_003Arequest_003E).isDone)
					{
						_0024current = 0;
						_0024PC = 1;
						break;
					}
					goto IL_004e;
				case 2:
					if (_003C91_003Ascope329_003E._003C329_003ANanoTimeEffect_003E == null)
					{
						_003C91_003Ascope330_003E._003C330_003Aicount_003E++;
						if (_003C91_003Ascope330_003E._003C330_003Aicount_003E <= 10)
						{
							_003C91_003Ascope329_003E._003C329_003ANanoTimeEffect_003E = EffectController.InstantiateEffect(710, _003C91_003A_003C_003ETHIS_003E.myuser.position, _003C91_003A_003C_003ETHIS_003E.myuser.rotation);
							_0024current = new WaitForSeconds(0.1f);
							_0024PC = 2;
							break;
						}
					}
					if ((bool)_003C91_003Ascope329_003E._003C329_003ANanoTimeEffect_003E)
					{
						_003C91_003Ascope329_003E._003C329_003ANanoTimeEffect_003E.transform.parent = _003C91_003A_003C_003ETHIS_003E.myuser;
					}
					_0024PC = -1;
					goto default;
				default:
					{
						return false;
					}
					IL_004e:
					if (_003C91_003A_003C_003ETHIS_003E.myuser == null)
					{
						_0024PC = -1;
						goto default;
					}
					_ = 262;
					_003C91_003Ascope329_003E = new _003C_003Ec__CompilerGenerated435();
					_003C91_003Ascope329_003E._003C329_003ANanoTimeEffect_003E = EffectController.InstantiateEffect(710, _003C91_003A_003C_003ETHIS_003E.myuser.position, _003C91_003A_003C_003ETHIS_003E.myuser.rotation);
					_ = 263;
					_003C91_003Ascope330_003E = new _003C_003Ec__CompilerGenerated436();
					_003C91_003Ascope330_003E._003C330_003Aicount_003E = 0;
					goto case 2;
				}
				return true;
			}
			catch
			{
				//try-fault
				Dispose();
				throw;
			}
		}

		public void Dispose()
		{
			switch (_0024PC)
			{
			case 0:
			case 1:
			case 2:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	public delegate void ManagerFunc(cnEvent myevent);

	public static string OwnName = "MissionManager";

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[34];

	private ArrayList m_MissionGroupList = new ArrayList();

	private ArrayList m_NPCAndMissionRelationList = new ArrayList();

	private ArrayList m_MissionTaskCheckerList = new ArrayList();

	public ArrayList m_ActivateMissionList = new ArrayList();

	public ArrayList m_CompletedMissionList = new ArrayList();

	private SearchList m_NearList = new SearchList();

	private float m_fLastRefreshedTime;

	private int m_iloopTemp;

	public int m_iMenualSelectedMissionID;

	private Transform myuser;

	private cnOwnAvatarStatus ownstatus;

	private Status status;

	private cnAvatarStatus avstatus;

	private int[] GuideNpcNum = new int[5] { 707, 728, 731, 732, 1171 };

	public MissionTableScript missionscript;

	public cnMissionNode SelectMissionTask;

	private NpcContainer pNpcContainer;

	public long[] m_iRepeatQuestFlag = new long[8];

	private ArrayList arrRequestStartTask = new ArrayList();

	private bool bStartFlag;

	private void Awake()
	{
		transform.name = OwnName;
		arrayCallFunc[0] = ReceiveGetActiveMission;
		arrayCallFunc[1] = ReceiveGetCompletedMission;
		arrayCallFunc[2] = ReceiveCheckMissionKilledCount;
		arrayCallFunc[3] = ReceiveCheckMissionItemCount;
		arrayCallFunc[4] = ReceiveKillMissionNPC;
		arrayCallFunc[5] = ReceiveRequestTaskStart;
		arrayCallFunc[6] = ReceiveRequestTaskEnd;
		arrayCallFunc[7] = ReceiveClearMissionSystemManagerData;
		arrayCallFunc[8] = ReceiveCheckToActiveTask;
		arrayCallFunc[9] = ReceiveGetToChargeChangingGuide;
		arrayCallFunc[10] = ReceiveGetNpcMission;
		arrayCallFunc[11] = SetAvatar;
		arrayCallFunc[12] = ReceiveStartCondition;
		arrayCallFunc[13] = ReceiveCompleteCondition;
		arrayCallFunc[14] = ReceiveMissionCondition;
		arrayCallFunc[15] = ReceiveGetTask;
		arrayCallFunc[16] = ReceiveGetMission;
		arrayCallFunc[17] = ReceiveGetSelectMission;
		arrayCallFunc[18] = ReceiveSetSelectMission;
		arrayCallFunc[21] = ProcessStartSucc;
		arrayCallFunc[22] = ProcessStartFail;
		arrayCallFunc[23] = ProcessEndSucc;
		arrayCallFunc[24] = ProcessEndFail;
		arrayCallFunc[25] = SetMissionAndTaskFlags;
		arrayCallFunc[26] = DelActiveMissionSucc;
		arrayCallFunc[27] = DelActiveMissionFail;
		arrayCallFunc[19] = ReceiveStartGames;
		arrayCallFunc[20] = CheckEscortQuest;
		arrayCallFunc[28] = CheckNanoFreeTuning;
		arrayCallFunc[29] = CheckWarpAllMision;
		arrayCallFunc[30] = ChangeGuide;
		arrayCallFunc[31] = ReceiveGetMissionNano;
		arrayCallFunc[32] = ReceiveMissionClear;
		arrayCallFunc[33] = ReceiveIsRepeatCompleated;
	}

	private void SetAvatar(cnEvent myevent)
	{
		myuser = (Transform)myevent[0];
		ownstatus = myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		status = myuser.GetComponent(typeof(Status)) as Status;
		avstatus = myuser.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		ReceiveStartGames(null);
	}

	private void LoadAssets()
	{
		Init();
	}

	private void Start()
	{
		GameObject manager = GlobalManager.GetManager(4);
		pNpcContainer = manager.GetComponent(typeof(NpcContainer)) as NpcContainer;
	}

	private void ChangeGuide(cnEvent myevnet)
	{
		int count = m_ActivateMissionList.Count;
		for (int i = 0; i < count; i++)
		{
			cnMissionNode cnMissionNode2 = (cnMissionNode)m_ActivateMissionList[i];
			MissionElement me = cnMissionNode2.GetMe();
			if (null != me && me.m_iHMissionType == 1 && me.m_iCSTReqGuide != ownstatus.iGuide)
			{
				cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_TASK_STOP
				{
					iTaskNum = me.m_iHTaskID
				}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TASK_STOP)), iPackID: 318767122);
			}
		}
		ReceiveStartGames(null);
	}

	private void RefreshQuestSymbol()
	{
		for (int i = 0; i < m_NearList.iCount; i++)
		{
			Transform transform = m_NearList.SearchedList[i];
			NpcMoveController npcMoveController = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if (npcMoveController.pTable.m_iNpcType == 0 || npcMoveController.pTable.m_iNpcType == 25)
			{
				continue;
			}
			bool smartIndicator = false;
			for (int j = 0; j < m_ActivateMissionList.Count; j++)
			{
				cnMissionNode cnMissionNode2 = (cnMissionNode)m_ActivateMissionList[j];
				if (cnMissionNode2.GetMe().m_iSTGrantWayPoint == npcMoveController.pTable.m_iNpcNumber && cnMissionNode2.GetMe().m_iHMissionID == m_iMenualSelectedMissionID)
				{
					smartIndicator = true;
					break;
				}
			}
			npcMoveController.SetSmartIndicator(smartIndicator);
			bool flag = false;
			if (npcMoveController.pTable.m_iNpcType == 100 || npcMoveController.pTable.m_iNpcType == 101 || npcMoveController.pTable.m_iNpcType == 105 || npcMoveController.pTable.m_iNpcType == 110 || npcMoveController.pTable.m_iNpcType == 111)
			{
				continue;
			}
			for (int k = 0; k < m_ActivateMissionList.Count; k++)
			{
				cnMissionNode cnMissionNode3 = (cnMissionNode)m_ActivateMissionList[k];
				if (flag)
				{
					continue;
				}
				cnNPCAndMissionRelationNode cnNPCAndMissionRelationNode2 = (cnNPCAndMissionRelationNode)m_NPCAndMissionRelationList[npcMoveController.pTable.m_iNpcNumber];
				foreach (MissionElement terminateTask in cnNPCAndMissionRelationNode2.m_TerminateTaskList)
				{
					if (terminateTask.m_iHTaskID == cnMissionNode3.GetMe().m_iHTaskID)
					{
						npcMoveController.SetQuestSymbol(669);
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				continue;
			}
			cnNPCAndMissionRelationNode cnNPCAndMissionRelationNode3 = (cnNPCAndMissionRelationNode)m_NPCAndMissionRelationList[npcMoveController.pTable.m_iNpcNumber];
			for (int l = 0; l < cnNPCAndMissionRelationNode3.m_GrantTaskList.Count; l++)
			{
				MissionElement missionElement2 = (MissionElement)cnNPCAndMissionRelationNode3.m_GrantTaskList[l];
				bool flag2 = false;
				if (missionElement2.m_iRepeatflag == 0)
				{
					for (int m = 0; m < m_CompletedMissionList.Count; m++)
					{
						cnMissionNode cnMissionNode4 = (cnMissionNode)m_CompletedMissionList[m];
						if (cnMissionNode4.GetMe().m_iHMissionID == missionElement2.m_iHMissionID)
						{
							flag2 = true;
						}
					}
				}
				else if (IsRepeatCompleated(missionElement2.m_iRepeatflag))
				{
					flag2 = true;
					continue;
				}
				if (flag2)
				{
					continue;
				}
				flag2 = false;
				for (int n = 0; n < m_ActivateMissionList.Count; n++)
				{
					cnMissionNode cnMissionNode5 = (cnMissionNode)m_ActivateMissionList[n];
					if (cnMissionNode5.GetMe().m_iHTaskID == missionElement2.m_iHTaskID)
					{
						flag2 = true;
						break;
					}
				}
				if (flag2 || CheckToStartTaskCondition(missionElement2.m_iHTaskID) != 0)
				{
					continue;
				}
				flag = true;
				npcMoveController.SetQuestSymbol(686);
				break;
			}
			if (!flag)
			{
				npcMoveController.SetQuestSymbol(0);
			}
		}
	}

	private void ReceiveIsRepeatCompleated(cnEvent myevent)
	{
		myevent[0] = IsRepeatCompleated((int)myevent[0]);
	}

	private bool IsRepeatCompleated(int repeatFlag)
	{
		int num = repeatFlag / 8;
		int num2 = repeatFlag % 8;
		if (num2 == 0)
		{
			num--;
			num2 = 8;
		}
		if (num > -1 && ((m_iRepeatQuestFlag[num] >> num2 - 1) & 1) != 0L)
		{
			return true;
		}
		return false;
	}

	private void AddRepeatFlag(int repeatFlag)
	{
		int num = repeatFlag / 8;
		int num2 = repeatFlag % 8;
		if (num2 == 0)
		{
			num--;
			num2 = 8;
		}
		if (num > -1)
		{
			m_iRepeatQuestFlag[num] |= 1 << num2 - 1;
		}
	}

	private void CheckEscortQuest(cnEvent myevent)
	{
		int num = (int)myevent[0];
		for (int i = 0; i < m_ActivateMissionList.Count; i++)
		{
			cnMissionNode cnMissionNode2 = (cnMissionNode)m_ActivateMissionList[i];
			MissionElement me = cnMissionNode2.GetMe();
			if (null != me && me.m_iHTaskType == 6 && me.m_iCSUDEFNPCID == num)
			{
				Logger.Log("Send Escort Error");
				RequestTaskComplete(me.m_iHTaskID, num, bError: true);
				break;
			}
		}
	}

	private void CheckWarpAllMision(cnEvent myevent)
	{
		for (int i = 0; i < m_ActivateMissionList.Count; i++)
		{
			cnMissionNode cnMissionNode2 = (cnMissionNode)m_ActivateMissionList[i];
			MissionElement me = cnMissionNode2.GetMe();
			if (null != me && me.m_iRequireInstanceID > 0)
			{
				RequestTaskComplete(me.m_iHTaskID, 0, bError: true);
			}
		}
	}

	private void Update()
	{
		if (myuser == null || !GameFrame.IsReadyForPlay())
		{
			return;
		}
		if (bStartFlag && GameFrame.IsReadyForPlay() && GameFrame.myGameFrame.IsGameMode(eGameMode.MainGame))
		{
			ReceiveStartGames(null);
			cnEvent ev = new cnEvent();
			CheckNanoFreeTuning(ev);
			cnFirstUseSysManager.CheckCondition(46);
			bStartFlag = false;
		}
		UpdateQuestTaskChecker();
		if (1f > Time.time - m_fLastRefreshedTime)
		{
			return;
		}
		m_fLastRefreshedTime = Time.time;
		m_NearList.Clear();
		GetNearList(myuser);
		RefreshQuestSymbol();
		for (int i = 0; i < m_ActivateMissionList.Count; i++)
		{
			cnMissionNode cnMissionNode2 = (cnMissionNode)m_ActivateMissionList[i];
			MissionElement me = cnMissionNode2.GetMe();
			if (null == me)
			{
				continue;
			}
			if (0 < me.m_iSTGrantTimer)
			{
				cnMissionNode2.UpdateRemainTime();
				if (0f >= cnMissionNode2.m_fRemainTime)
				{
					Logger.Log("Send Time mission.");
					RequestTaskComplete(cnMissionNode2.GetMe().m_iHTaskID, 0, bError: false);
					continue;
				}
			}
			if (cnMissionNode2.GetMe().m_iHTaskType == 6 && 0 < cnMissionNode2.GetMe().m_iCSUDEFNPCID)
			{
				cnEvent cnEvent2 = new cnEvent(13, 17);
				cnEvent.SendEvent(cnEvent2);
				if ((int)cnEvent2[1] == 0)
				{
					Transform nearbyNPC = GetNearbyNPC(cnMissionNode2.GetMe().m_iCSUDEFNPCID);
					if (nearbyNPC != null)
					{
						Status status = nearbyNPC.GetComponent(typeof(Status)) as Status;
						if (null != status)
						{
							cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_NPC_GROUP_INVITE
							{
								iNPC_ID = status.iID
							}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_NPC_GROUP_INVITE)), iPackID: 318767236);
						}
					}
				}
			}
			for (int j = 0; j < 3; j++)
			{
				if (0 < me.m_iCSUItemID[j])
				{
					int num = SearchQuestItem(me.m_iCSUItemID[j]);
					cnMissionNode2.m_aiCurrentRemainItemNum[j] = me.m_iCSUItemNumNeeded[j] - num;
				}
			}
			if (0 >= me.m_iHTerminatorNPCID || (me.m_iHTaskType != 2 && me.m_iHTaskType != 6))
			{
				continue;
			}
			Transform nearbyNPC2 = GetNearbyNPC(me.m_iHTerminatorNPCID);
			if (null == nearbyNPC2)
			{
				continue;
			}
			NpcMoveController npcMoveController = nearbyNPC2.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			NpcTableElement pTable = npcMoveController.pTable;
			if (!(CoordUtil.Distance_SToC(pTable.m_iSightRange) > (nearbyNPC2.position - myuser.position).magnitude))
			{
				continue;
			}
			if (CheckToCompleteTaskCondition(me.m_iHTaskID) != 3)
			{
				return;
			}
			bool flag = false;
			int num2 = 0;
			num2 = ((localized.LevelExpansion != eLevelExpansion.eUse) ? me.m_iSUReward : me.m_iKorSuccRewardID);
			if (0 >= num2)
			{
				if (me.m_iHTaskType == 6 && 0 < me.m_iCSUDEFNPCID)
				{
					Transform nearbyNPC3 = GetNearbyNPC(me.m_iCSUDEFNPCID);
					if (null != nearbyNPC3)
					{
						flag = true;
						if (5f > (nearbyNPC3.position - nearbyNPC2.position).magnitude)
						{
							RequestTaskComplete(me.m_iHTaskID, me.m_iHTerminatorNPCID, bError: false);
						}
					}
				}
				if (!flag)
				{
					Logger.Log("Location check : " + me.m_iHTaskID);
					RequestTaskComplete(me.m_iHTaskID, me.m_iHTerminatorNPCID, bError: false);
				}
				return;
			}
			cnEvent cnEvent3 = new cnEvent(2, 2);
			cnEvent.SendEvent(cnEvent3);
			int num3 = (int)cnEvent3[0];
			if (num3 != 7)
			{
				cnEvent3 = new cnEvent(2, 0);
				cnEvent3[0] = 7;
				cnEvent.SendEvent(cnEvent3);
				cnEvent3 = new cnEvent(2, 4, 0);
				cnEvent3[0] = 7;
				cnEvent3[1] = eJournalMode.eJM_Reward;
				cnEvent3[2] = me;
				cnEvent3[3] = null;
				cnEvent.SendEvent(cnEvent3);
			}
			break;
		}
		m_iloopTemp++;
		if (1 * m_iloopTemp < 20)
		{
			return;
		}
		m_iloopTemp = 0;
		if (0 >= m_CompletedMissionList.Count)
		{
			return;
		}
		cnMissionNode cnMissionNode3 = (cnMissionNode)m_CompletedMissionList[UnityEngine.Random.Range(0, m_CompletedMissionList.Count)];
		for (int k = 0; k < m_NearList.iCount; k++)
		{
			Transform transform = m_NearList.SearchedList[k];
			bool flag2 = false;
			NpcMoveController npcMoveController2 = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if (npcMoveController2.pTable.m_iBarkerType > 0 && npcMoveController2.pTable.m_iBarkerType <= 4)
			{
				if (0 < cnMissionNode3.GetMe().m_iHBarkerTextID[npcMoveController2.pTable.m_iBarkerType - 1])
				{
					Status status2 = transform.GetComponent(typeof(Status)) as Status;
					cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_BARKER
					{
						iMissionTaskID = cnMissionNode3.GetMe().m_iHTaskID,
						iNPC_ID = status2.iID
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_BARKER)), iPackID: 318767205);
					flag2 = true;
					break;
				}
			}
			else if (flag2)
			{
				break;
			}
		}
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.FuncNumber](myevent);
	}

	private void Init()
	{
		m_MissionTaskCheckerList.Clear();
		m_ActivateMissionList.Clear();
		m_CompletedMissionList.Clear();
		m_iMenualSelectedMissionID = 0;
		m_fLastRefreshedTime = 0f;
		m_iloopTemp = 0;
		MakeMissionGroup();
		TaskBindWithNPC();
	}

	private void ResetSelectMission()
	{
		m_iMenualSelectedMissionID = 0;
		SelectMissionTask = null;
		if (m_ActivateMissionList.Count > 0)
		{
			cnMissionNode cnMissionNode2 = (cnMissionNode)m_ActivateMissionList[m_ActivateMissionList.Count - 1];
			m_iMenualSelectedMissionID = cnMissionNode2.GetMe().m_iHMissionID;
			StartSelectMissionTask();
		}
		else
		{
			cnEvent cnEvent2 = new cnEvent(2, 4, 10);
			cnEvent2[0] = 5;
			cnEvent2[1] = false;
			cnEvent.SendEvent(cnEvent2);
		}
	}

	private void MakeMissionGroup()
	{
		m_MissionGroupList.Clear();
		missionscript = (MissionTableScript)TableContainer.GetTable(7);
		int length = missionscript.m_pMissionData.GetLength(0);
		for (int i = 0; i < length; i++)
		{
			int count = m_MissionGroupList.Count;
			bool flag = false;
			for (int j = 0; j < count; j++)
			{
				if (missionscript.m_pMissionData[i].m_iHMissionID == ((cnMissionNode)m_MissionGroupList[j]).GetMissionID())
				{
					((cnMissionNode)m_MissionGroupList[j]).AddChild(missionscript.m_pMissionData[i]);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				cnMissionNode cnMissionNode2 = new cnMissionNode();
				cnMissionNode2.Init();
				cnMissionNode2.AddChild(missionscript.m_pMissionData[i]);
				m_MissionGroupList.Add(cnMissionNode2);
			}
		}
	}

	private void TaskBindWithNPC()
	{
		m_NPCAndMissionRelationList.Clear();
		MissionTableScript missionTableScript = (MissionTableScript)TableContainer.GetTable(7);
		NpcTableScript npcTableScript = (NpcTableScript)TableContainer.GetTable(10);
		int num = npcTableScript.m_pNpcData.Length;
		int num2 = missionTableScript.m_pMissionData.Length;
		for (int i = 0; i < npcTableScript.m_pNpcData.Length; i++)
		{
			cnNPCAndMissionRelationNode cnNPCAndMissionRelationNode2 = new cnNPCAndMissionRelationNode();
			cnNPCAndMissionRelationNode2.Init();
			cnNPCAndMissionRelationNode2.SetNPCID(npcTableScript.m_pNpcData[i].m_iNpcNumber);
			if (npcTableScript.m_pNpcData[i].m_iNpcNumber > 0)
			{
				for (int j = 1; j < num2; j++)
				{
					if (npcTableScript.m_pNpcData[i].m_iNpcNumber == missionTableScript.m_pMissionData[j].m_iHNPCID)
					{
						cnNPCAndMissionRelationNode2.AddGrantTaskID(missionTableScript.m_pMissionData[j]);
					}
					if (npcTableScript.m_pNpcData[i].m_iNpcNumber == missionTableScript.m_pMissionData[j].m_iHTerminatorNPCID)
					{
						cnNPCAndMissionRelationNode2.AddTerminateTaskID(missionTableScript.m_pMissionData[j]);
					}
				}
			}
			m_NPCAndMissionRelationList.Add(cnNPCAndMissionRelationNode2);
		}
	}

	private int CheckToStartTaskCondition(int iTaskID)
	{
		if (0 >= iTaskID)
		{
			return -1;
		}
		cnMissionNode task = GetTask(iTaskID);
		if (null == task)
		{
			return -1;
		}
		if (null == task.GetMe())
		{
			return -1;
		}
		if (localized.LevelExpansion == eLevelExpansion.eNone && task.GetMe().m_iHMissionType == 2)
		{
			return 1;
		}
		foreach (object item in arrRequestStartTask)
		{
			int iTaskID2 = (int)item;
			cnMissionNode task2 = GetTask(iTaskID2);
			if (task2.GetMe().m_iHMissionID == task.GetMe().m_iHMissionID)
			{
				return 1;
			}
		}
		if (task.GetMe().m_iRepeatflag == 0)
		{
			if (IsExistMissionInCompletedMission(task.GetMe().m_iHMissionID))
			{
				return 5;
			}
		}
		else if (IsRepeatCompleated(task.GetMe().m_iRepeatflag))
		{
			return 5;
		}
		if (IsExistMissionInActieMission(task.GetMe().m_iHMissionID))
		{
			return 2;
		}
		for (int i = 0; i < 2; i++)
		{
			if (0 < task.GetMe().m_iCSTReqMission[i] && !IsExistMissionInCompletedMission(task.GetMe().m_iCSTReqMission[i]))
			{
				return 1;
			}
		}
		if (localized.LevelExpansion == eLevelExpansion.eUse)
		{
			if (0 < task.GetMe().m_iKorStReqLvlMin && status.iLevel < task.GetMe().m_iKorStReqLvlMin)
			{
				return 1;
			}
		}
		else
		{
			if (0 < task.GetMe().m_iCTRReqLvMin && status.iLevel < task.GetMe().m_iCTRReqLvMin)
			{
				return 1;
			}
			if (0 < task.GetMe().m_iCTRReqLvMax && status.iLevel < task.GetMe().m_iCTRReqLvMax)
			{
				return 1;
			}
		}
		for (int i = 0; i < 5; i++)
		{
			if (0 < task.GetMe().m_iCSTRReqNano[i])
			{
				int j;
				for (j = 0; j < 37 && !task.GetMe().m_iCSTRReqNano[i].Equals(ownstatus.aNanoBank[j].iID); j++)
				{
				}
				if (j >= 37)
				{
					return 1;
				}
			}
		}
		if (0 < task.GetMe().m_iCSTReqGuide && !ownstatus.iGuide.Equals(task.GetMe().m_iCSTReqGuide))
		{
			return 1;
		}
		for (int i = 0; i < 2; i++)
		{
			if (0 < task.GetMe().m_iCSTReqMission[i] && !IsCompletedMission(task.GetMe().m_iCSTReqMission[i]))
			{
				return 1;
			}
		}
		for (int i = 0; i < 3; i++)
		{
			if (0 < task.GetMe().m_iCSTItemID[i] && SearchQuestItem(task.GetMe().m_iCSTItemID[i]) < task.GetMe().m_iCSTItemNumNeeded[i])
			{
				return 1;
			}
		}
		if (0 < task.GetMe().m_iCSTTrigger && !IsExistTaskInActiveMission(task.GetMe().m_iCSTTrigger))
		{
			return 1;
		}
		return 0;
	}

	private int CheckToCompleteTaskCondition(int iTaskID)
	{
		if (0 >= iTaskID)
		{
			return -1;
		}
		cnMissionNode task = GetTask(iTaskID);
		if (null == task)
		{
			return -1;
		}
		if (null == task.GetMe())
		{
			return -1;
		}
		if (!IsExistTaskInActiveMission(task.GetMe().m_iHTaskID))
		{
			return 4;
		}
		Logger.Log("CheckToCompleteTaskCondition " + iTaskID);
		if (0 < task.GetMe().m_iCSUCheckTimer && 0f >= task.m_fRemainTime)
		{
			return 6;
		}
		for (int i = 0; i < 3; i++)
		{
			if (0 < task.GetMe().m_iCSUEnemyID[i] && 0 < task.m_aiCurrentRemainEnemyNum[i])
			{
				return 4;
			}
		}
		for (int i = 0; i < 3; i++)
		{
			if (0 < task.GetMe().m_iCSUItemID[i] && 0 < task.m_aiCurrentRemainItemNum[i])
			{
				return 4;
			}
		}
		return 3;
	}

	private void KillMissionNPC(int iNPCID)
	{
		bool[] array = new bool[3];
		for (int i = 0; i < m_ActivateMissionList.Count; i++)
		{
			if (m_ActivateMissionList[i] == null || null == ((cnMissionNode)m_ActivateMissionList[i]).GetMe())
			{
				continue;
			}
			for (int j = 0; j < 3; j++)
			{
				array[j] = false;
				if (iNPCID.Equals(((cnMissionNode)m_ActivateMissionList[i]).GetMe().m_iCSUEnemyID[j]))
				{
					((cnMissionNode)m_ActivateMissionList[i]).m_aiCurrentRemainEnemyNum[j]--;
					if (0 >= ((cnMissionNode)m_ActivateMissionList[i]).m_aiCurrentRemainEnemyNum[j])
					{
						array[j] = true;
					}
				}
				if (0 >= ((cnMissionNode)m_ActivateMissionList[i]).m_aiCurrentRemainEnemyNum[j])
				{
					array[j] = true;
				}
			}
			bool obj = true;
			for (int k = 0; k < 3; k++)
			{
				if (false.Equals(array[k]))
				{
					obj = false;
					break;
				}
			}
			if (!true.Equals(obj))
			{
				continue;
			}
			int l = 0;
			int num = 0;
			for (; l < 3; l++)
			{
				num += ((cnMissionNode)m_ActivateMissionList[i]).GetMe().m_iCSUNumToKill[l];
			}
			if (0 < ((cnMissionNode)m_ActivateMissionList[i]).GetMe().m_iHTerminatorNPCID || num <= 0)
			{
				continue;
			}
			int num2 = 0;
			num2 = ((localized.LevelExpansion != eLevelExpansion.eUse) ? ((cnMissionNode)m_ActivateMissionList[i]).GetMe().m_iSUReward : ((cnMissionNode)m_ActivateMissionList[i]).GetMe().m_iKorSuccRewardID);
			if (0 < num2)
			{
				if (CheckToCompleteTaskCondition(((cnMissionNode)m_ActivateMissionList[i]).GetMe().m_iHTaskID) == 3)
				{
					cnEvent cnEvent2 = new cnEvent(2, 2);
					cnEvent.SendEvent(cnEvent2);
					int num3 = (int)cnEvent2[0];
					if (num3 != 7)
					{
						cnEvent2 = new cnEvent(2, 0);
						cnEvent2[0] = 7;
						cnEvent.SendEvent(cnEvent2);
						cnEvent2 = new cnEvent(2, 4, 0);
						cnEvent2[0] = 7;
						cnEvent2[1] = eJournalMode.eJM_Reward;
						cnEvent2[2] = ((cnMissionNode)m_ActivateMissionList[i]).GetMe();
						cnEvent2[3] = null;
						cnEvent.SendEvent(cnEvent2);
					}
					break;
				}
			}
			else
			{
				RequestTaskComplete(((cnMissionNode)m_ActivateMissionList[i]).GetMe().m_iHTaskID, 0, bError: false);
			}
		}
	}

	private void RequestTaskComplete(int iTaskID, int iNPCID, bool bError)
	{
		if (0 >= iTaskID || 0 < SearchMissionTaskChecker(iTaskID))
		{
			return;
		}
		cnMissionNode task = GetTask(iTaskID);
		if (null == task || null == task.GetMe())
		{
			return;
		}
		sP_CL2FE_REQ_PC_TASK_END sP_CL2FE_REQ_PC_TASK_END2 = new sP_CL2FE_REQ_PC_TASK_END
		{
			iTaskNum = iTaskID
		};
		if (bError)
		{
			sP_CL2FE_REQ_PC_TASK_END2.iEscortNPC_ID = -1;
		}
		if (iNPCID != 0)
		{
			Transform transform = pNpcContainer.SearchTableID(iNPCID);
			if (transform == null && !bError)
			{
				return;
			}
			if ((bool)transform)
			{
				Status status = transform.GetComponent(typeof(Status)) as Status;
				if (null != status)
				{
					sP_CL2FE_REQ_PC_TASK_END2.iNPC_ID = status.iID;
				}
			}
		}
		if (task.GetMe().m_iHTaskType == 6 && 0 < task.GetMe().m_iCSUDEFNPCID)
		{
			Transform nearbyNPC = GetNearbyNPC(task.GetMe().m_iCSUDEFNPCID);
			if ((bool)nearbyNPC)
			{
				Status status2 = nearbyNPC.GetComponent(typeof(Status)) as Status;
				if (null != status2)
				{
					sP_CL2FE_REQ_PC_TASK_END2.iEscortNPC_ID = status2.iID;
				}
			}
			else if (bError)
			{
				sP_CL2FE_REQ_PC_TASK_END2.iEscortNPC_ID = -1;
			}
		}
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TASK_END)), 318767116, sP_CL2FE_REQ_PC_TASK_END2);
		AddMissionTaskChecker(iTaskID);
	}

	private void AssignedQuestSlotNum(ref int iGuide, ref int iNano, ref int iNormal)
	{
		iNormal = 0;
		iNano = 0;
		iGuide = 0;
		int count = m_ActivateMissionList.Count;
		while (0 < count--)
		{
			cnMissionNode cnMissionNode2 = (cnMissionNode)m_ActivateMissionList[count];
			if (null != cnMissionNode2 && null != cnMissionNode2.GetMe())
			{
				switch (cnMissionNode2.GetMe().m_iHMissionType)
				{
				case 1:
					iGuide++;
					break;
				case 2:
					iNano++;
					break;
				case 3:
					iNormal++;
					break;
				}
			}
		}
	}

	private void CheckMissionKilledCount(int iNPCID)
	{
	}

	private void CheckMissionItemCount(int iItemID)
	{
		bool[] array = new bool[3];
		for (int i = 0; i < m_ActivateMissionList.Count; i++)
		{
			cnMissionNode cnMissionNode2 = (cnMissionNode)m_ActivateMissionList[i];
			if (cnMissionNode2.GetMe() == null)
			{
				continue;
			}
			for (int j = 0; j < 3; j++)
			{
				array[j] = false;
				if (0 >= cnMissionNode2.GetMe().m_iCSUItemID[j])
				{
					array[j] = true;
					continue;
				}
				int num = SearchQuestItem(cnMissionNode2.GetMe().m_iCSUItemID[j]);
				cnMissionNode2.m_aiCurrentRemainItemNum[j] = cnMissionNode2.GetMe().m_iCSUItemNumNeeded[j] - num;
				if (0 >= cnMissionNode2.m_aiCurrentRemainItemNum[j])
				{
					array[j] = true;
				}
			}
			bool flag = true;
			for (int k = 0; k < 3; k++)
			{
				if (!array[k])
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				continue;
			}
			int l = 0;
			int num2 = 0;
			for (; l < 3; l++)
			{
				num2 += cnMissionNode2.GetMe().m_iCSUItemNumNeeded[l];
			}
			if (0 < cnMissionNode2.GetMe().m_iHTerminatorNPCID || num2 <= 0)
			{
				continue;
			}
			int num3 = 0;
			num3 = ((localized.LevelExpansion != eLevelExpansion.eUse) ? cnMissionNode2.GetMe().m_iSUReward : cnMissionNode2.GetMe().m_iKorSuccRewardID);
			if (0 < num3)
			{
				if (CheckToCompleteTaskCondition(cnMissionNode2.GetMe().m_iHTaskID) == 3)
				{
					cnEvent cnEvent2 = new cnEvent(2, 2);
					cnEvent.SendEvent(cnEvent2);
					int num4 = (int)cnEvent2[0];
					if (num4 != 7)
					{
						cnEvent2 = new cnEvent(2, 0);
						cnEvent2[0] = 7;
						cnEvent.SendEvent(cnEvent2);
						cnEvent2 = new cnEvent(2, 4, 0);
						cnEvent2[0] = 7;
						cnEvent2[1] = eJournalMode.eJM_Reward;
						cnEvent2[2] = cnMissionNode2.GetMe();
						cnEvent2[3] = null;
						cnEvent.SendEvent(cnEvent2);
					}
				}
			}
			else
			{
				RequestTaskComplete(cnMissionNode2.GetMe().m_iHTaskID, 0, bError: false);
				Logger.Log("Complete Check Mission Item : " + iItemID);
			}
			break;
		}
	}

	private int GetToChargeChangingGuide(int iGuideID)
	{
		cnMissionNode cnMissionNode2 = new cnMissionNode();
		cnMissionNode cnMissionNode3 = new cnMissionNode();
		if (iGuideID <= 0)
		{
			return -1;
		}
		if (iGuideID >= 6)
		{
			return -1;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 1;
		int num4 = 1;
		num2 = ownstatus.iGuide;
		num = iGuideID;
		if (num2.Equals(num))
		{
			return 0;
		}
		GuideElement guideElement = (GuideElement)TableContainer.GetTableData(4, 0, num);
		if (null == guideElement)
		{
			return -1;
		}
		for (int i = 0; i < m_CompletedMissionList.Count; i++)
		{
			cnMissionNode2 = (cnMissionNode)m_CompletedMissionList[i];
			if (null != cnMissionNode2 && null != cnMissionNode2.GetMe() && num2.Equals(cnMissionNode2.GetMe().m_iCSTReqGuide))
			{
				int num5 = 0;
				num5 = ((localized.LevelExpansion != eLevelExpansion.eUse) ? cnMissionNode2.GetMe().m_iCTRReqLvMin : cnMissionNode2.GetMe().m_iKorStReqLvlMin);
				if (num3 < num5)
				{
					num3 = num5;
				}
			}
		}
		bool flag = false;
		for (int i = 0; i < m_CompletedMissionList.Count; i++)
		{
			cnMissionNode2 = (cnMissionNode)m_CompletedMissionList[i];
			if (null == cnMissionNode2 || null == cnMissionNode2.GetMe())
			{
				continue;
			}
			for (int j = 0; j < guideElement.m_iQuest.Length; j++)
			{
				if (!guideElement.m_iQuest[j].Equals(cnMissionNode2.GetMe().m_iHMissionID))
				{
					continue;
				}
				if (null != cnMissionNode2)
				{
					int num6 = 0;
					if (cnMissionNode2.GetMe() == null)
					{
						break;
					}
					if (localized.LevelExpansion == eLevelExpansion.eUse)
					{
						num6 = cnMissionNode2.GetMe().m_iKorStReqLvlMin;
						flag = true;
					}
					else
					{
						num6 = cnMissionNode2.GetMe().m_iCTRReqLvMin;
						flag = true;
					}
					if (num4 < num6)
					{
						num4 = num6;
						if (num4 < 7)
						{
							flag = false;
						}
					}
				}
				else
				{
					num4 = 1;
				}
				break;
			}
		}
		if (num4 == 1)
		{
			num4 = 4;
		}
		else if (flag)
		{
			num4++;
		}
		int num7 = num3 - num4 + 1;
		if (num7 <= 0)
		{
			num7 = 1;
		}
		num7 = ownstatus.iChangeGuideCount * num4 * 100 / num7;
		Logger.Log("ownstatus.iChangeGuideCount " + (ownstatus.iChangeGuideCount + " iCurLv " + num3 + " iTargetLv " + num4 + " * (int)eMissionConst.MENTOR_CHANGE_BASE_COST) " + 100).ToString());
		Logger.Log("ownstatus.iChangeGuideCount * iTargetLv * (int)eMissionConst.MENTOR_CHANGE_BASE_COST) " + num7 + " (iCurLv - iTargetLv  + 1) " + (num3 - num4 + 1).ToString());
		return 0;
	}

	private void UpdateQuestTaskChecker()
	{
		int count = m_MissionTaskCheckerList.Count;
		while (0 < count--)
		{
			cnMissionTaskCheckerNode cnMissionTaskCheckerNode2 = (cnMissionTaskCheckerNode)m_MissionTaskCheckerList[count];
			if (null != cnMissionTaskCheckerNode2)
			{
				if (0f >= cnMissionTaskCheckerNode2.m_fLifeTime - (float)(DateTime.Now.Ticks - cnMissionTaskCheckerNode2.m_lStartedTime) * 1E-07f)
				{
					m_MissionTaskCheckerList.RemoveAt(count);
				}
				else
				{
					cnMissionTaskCheckerNode2.m_fRemainTime = cnMissionTaskCheckerNode2.m_fLifeTime - (float)(DateTime.Now.Ticks - cnMissionTaskCheckerNode2.m_lStartedTime) * 1E-07f;
				}
			}
		}
	}

	private cnMissionNode GetSelectedActiveMission()
	{
		for (int i = 0; i < m_ActivateMissionList.Count; i++)
		{
			cnMissionNode cnMissionNode2 = (cnMissionNode)m_ActivateMissionList[i];
			if (cnMissionNode2 != null && cnMissionNode2.GetMe() != null && m_iMenualSelectedMissionID == cnMissionNode2.GetMe().m_iHMissionID)
			{
				return cnMissionNode2;
			}
		}
		return null;
	}

	private void RequestTaskStart(int iTaskID, int iNPCID)
	{
		if (0 >= iTaskID || 0 < SearchMissionTaskChecker(iTaskID))
		{
			return;
		}
		arrRequestStartTask.Add(iTaskID);
		cnMissionNode task = GetTask(iTaskID);
		if (null == task || null == task.GetMe())
		{
			return;
		}
		sP_CL2FE_REQ_PC_TASK_START sP_CL2FE_REQ_PC_TASK_START2 = new sP_CL2FE_REQ_PC_TASK_START
		{
			iTaskNum = task.GetMe().m_iHTaskID
		};
		if (0 < task.GetMe().m_iHNPCID)
		{
			Logger.Log("Mision NPC ID : " + task.GetMe().m_iHNPCID);
			Transform transform = pNpcContainer.SearchTableID(task.GetMe().m_iHNPCID);
			if (transform != null)
			{
				Status status = transform.GetComponent(typeof(Status)) as Status;
				sP_CL2FE_REQ_PC_TASK_START2.iNPC_ID = status.iID;
				Logger.Log("mission npc id" + sP_CL2FE_REQ_PC_TASK_START2.iNPC_ID);
			}
		}
		if (task.GetMe().m_iHTaskType == 6 && 0 < task.GetMe().m_iCSUDEFNPCID)
		{
			Transform nearbyNPC = GetNearbyNPC(task.GetMe().m_iCSUDEFNPCID);
			if (null != nearbyNPC)
			{
				Status status2 = nearbyNPC.GetComponent(typeof(Status)) as Status;
				sP_CL2FE_REQ_PC_TASK_START2.iEscortNPC_ID = status2.iID;
			}
		}
		Logger.Log("Send Start Mission : " + iTaskID);
		task.InitializeBeforeStart();
		AddMissionTaskChecker(task.GetMe().m_iHTaskID);
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TASK_START)), 318767115, sP_CL2FE_REQ_PC_TASK_START2);
	}

	private void GetNearList(Transform tr)
	{
		pNpcContainer.GetNearListAnyTeamAnyType(m_NearList, tr.position, 5000f);
	}

	private Transform GetNearbyNPC(int iTableID)
	{
		if (0 >= iTableID)
		{
			return null;
		}
		for (int i = 0; i < m_NearList.iCount; i++)
		{
			Transform transform = m_NearList.SearchedList[i];
			if (!(transform == null))
			{
				Status status = transform.GetComponent(typeof(Status)) as Status;
				if (null != status && iTableID.Equals(status.iTableID))
				{
					return transform;
				}
			}
		}
		return null;
	}

	private int SearchMissionTaskChecker(int iTaskID)
	{
		for (int i = 0; i < m_MissionTaskCheckerList.Count; i++)
		{
			if (iTaskID.Equals(((cnMissionTaskCheckerNode)m_MissionTaskCheckerList[i]).GetTaskID()))
			{
				return i;
			}
		}
		return -1;
	}

	private bool AddMissionTaskChecker(int iTaskID)
	{
		if (0 >= iTaskID)
		{
			return false;
		}
		if (IsExistMissionTaskChecker(iTaskID))
		{
			return false;
		}
		cnMissionTaskCheckerNode cnMissionTaskCheckerNode2 = new cnMissionTaskCheckerNode();
		cnMissionTaskCheckerNode2.SetTaskID(iTaskID, 10f);
		m_MissionTaskCheckerList.Add(cnMissionTaskCheckerNode2);
		return true;
	}

	private bool DelMissionTaskChecker(int iTaskID)
	{
		Debug.Log("DelMissionTaskChecker TaskID: " + iTaskID);
		if (0 >= iTaskID)
		{
			return false;
		}
		for (int i = 0; i < m_MissionTaskCheckerList.Count; i++)
		{
			if (iTaskID.Equals(((cnMissionTaskCheckerNode)m_MissionTaskCheckerList[i]).GetTaskID()))
			{
				m_MissionTaskCheckerList.RemoveAt(i);
				return true;
			}
		}
		return false;
	}

	private bool IsExistMissionTaskChecker(int iTaskID)
	{
		for (int i = 0; i < m_MissionTaskCheckerList.Count; i++)
		{
			if (iTaskID.Equals(((cnMissionTaskCheckerNode)m_MissionTaskCheckerList[i]).GetTaskID()))
			{
				return true;
			}
		}
		return false;
	}

	private int SearchQuestItem(int iItemID)
	{
		cnEvent cnEvent2 = new cnEvent(5, 16, 7);
		cnEvent2[0] = 2;
		cnEvent2[1] = 0;
		cnEvent2[2] = iItemID;
		cnEvent2[3] = 8;
		cnEvent.SendEvent(cnEvent2);
		int num = (int)cnEvent2[0];
		if (num < 0)
		{
			return 0;
		}
		cnEvent2 = new cnEvent(5, 16, 0);
		cnEvent2[0] = 2;
		cnEvent2[1] = 0;
		cnEvent2[2] = num;
		cnEvent.SendEvent(cnEvent2);
		OCSlotEntity oCSlotEntity = (OCSlotEntity)cnEvent2[0];
		return oCSlotEntity.Item.iItemOpt;
	}

	private bool IsExistTaskInActiveMission(int iTaskID)
	{
		for (int i = 0; i < m_ActivateMissionList.Count; i++)
		{
			cnMissionNode cnMissionNode2 = (cnMissionNode)m_ActivateMissionList[i];
			if (cnMissionNode2.GetMe() != null && iTaskID == cnMissionNode2.GetMe().m_iHTaskID)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsExistTaskInCompletedMission(int iTaskID)
	{
		for (int i = 0; i < m_CompletedMissionList.Count; i++)
		{
			cnMissionNode cnMissionNode2 = (cnMissionNode)m_CompletedMissionList[i];
			if (cnMissionNode2.GetMe() != null && iTaskID == cnMissionNode2.GetMe().m_iHTaskID)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsExistMissionInActieMission(int iMissionID)
	{
		for (int i = 0; i < m_ActivateMissionList.Count; i++)
		{
			cnMissionNode cnMissionNode2 = (cnMissionNode)m_ActivateMissionList[i];
			if (cnMissionNode2.GetMe() != null && iMissionID == cnMissionNode2.GetMe().m_iHMissionID)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsExistMissionInCompletedMission(int iMissionID)
	{
		for (int i = 0; i < m_CompletedMissionList.Count; i++)
		{
			cnMissionNode cnMissionNode2 = (cnMissionNode)m_CompletedMissionList[i];
			if (cnMissionNode2.GetMe() != null && iMissionID == cnMissionNode2.GetMe().m_iHMissionID)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsCompletedMission(int iMissionID)
	{
		for (int i = 0; i < m_CompletedMissionList.Count; i++)
		{
			cnMissionNode cnMissionNode2 = (cnMissionNode)m_CompletedMissionList[i];
			if (cnMissionNode2.GetMe() != null && iMissionID == cnMissionNode2.GetMe().m_iHMissionID && cnMissionNode2.IsFinalTask())
			{
				return true;
			}
		}
		return false;
	}

	private void EliminateCompletedMission(int iMissionID)
	{
		for (int i = 0; i < m_CompletedMissionList.Count; i++)
		{
			cnMissionNode cnMissionNode2 = (cnMissionNode)m_CompletedMissionList[i];
			if (cnMissionNode2.GetMe() != null && iMissionID == cnMissionNode2.GetMe().m_iHMissionID)
			{
				m_CompletedMissionList.Remove(cnMissionNode2);
				break;
			}
		}
	}

	private void EliminateActiveMission(int iMissionID)
	{
		for (int i = 0; i < m_ActivateMissionList.Count; i++)
		{
			cnMissionNode cnMissionNode2 = (cnMissionNode)m_ActivateMissionList[i];
			if (cnMissionNode2.GetMe() != null && iMissionID == cnMissionNode2.GetMe().m_iHMissionID)
			{
				m_ActivateMissionList.Remove(cnMissionNode2);
				break;
			}
		}
	}

	private void EliminateActiveTask(int iTaskID)
	{
		for (int i = 0; i < m_ActivateMissionList.Count; i++)
		{
			cnMissionNode cnMissionNode2 = (cnMissionNode)m_ActivateMissionList[i];
			if (cnMissionNode2.GetMe() != null && iTaskID == cnMissionNode2.GetMe().m_iHTaskID)
			{
				m_ActivateMissionList.Remove(cnMissionNode2);
				break;
			}
		}
	}

	private void InsertActivateTask(int iTaskID)
	{
		if (IsExistTaskInActiveMission(iTaskID))
		{
			return;
		}
		cnMissionNode task = GetTask(iTaskID);
		if (null == task || null == task.GetMe())
		{
			return;
		}
		EliminateActiveMission(task.GetMe().m_iHMissionID);
		if (task.GetMe().m_iHMissionType == 2)
		{
			for (int i = 0; i < m_ActivateMissionList.Count; i++)
			{
				cnMissionNode cnMissionNode2 = (cnMissionNode)m_ActivateMissionList[i];
				if (cnMissionNode2.GetMe() != null && cnMissionNode2.GetMe().m_iHMissionType == 2)
				{
					m_ActivateMissionList.Remove(cnMissionNode2);
					break;
				}
			}
		}
		m_ActivateMissionList.Add(task);
	}

	private void InsertCompletedTask(int iTaskID)
	{
		if (!IsExistTaskInCompletedMission(iTaskID))
		{
			cnMissionNode task = GetTask(iTaskID);
			if (null != task && null != task.GetMe())
			{
				EliminateCompletedMission(task.GetMe().m_iHMissionID);
				m_CompletedMissionList.Add(task);
			}
		}
	}

	private cnMissionNode GetTask(int iTaskID)
	{
		for (int i = 0; i < m_MissionGroupList.Count; i++)
		{
			cnMissionNode childByTaskID = ((cnMissionNode)m_MissionGroupList[i]).GetChildByTaskID(iTaskID);
			if (childByTaskID != null)
			{
				return childByTaskID;
			}
		}
		Logger.Log("GetTask Fail" + iTaskID);
		return null;
	}

	private cnMissionNode GetMission(int iMissionID)
	{
		for (int i = 0; i < m_MissionGroupList.Count; i++)
		{
			if (iMissionID == ((cnMissionNode)m_MissionGroupList[i]).GetMissionID())
			{
				return (cnMissionNode)m_MissionGroupList[i];
			}
		}
		return null;
	}

	private void ReceiveStartCondition(cnEvent myevent)
	{
		int iTaskID = (int)myevent[0];
		myevent[0] = CheckToStartTaskCondition(iTaskID);
	}

	private void ReceiveCompleteCondition(cnEvent myevent)
	{
		int iTaskID = (int)myevent[0];
		myevent[0] = CheckToCompleteTaskCondition(iTaskID);
	}

	private void ReceiveMissionCondition(cnEvent myevent)
	{
		int iTaskID = (int)myevent[0];
		myevent[0] = CheckToStartTaskCondition(iTaskID);
		myevent[1] = CheckToCompleteTaskCondition(iTaskID);
	}

	private void ReceiveGetNpcMission(cnEvent myevent)
	{
		int num = (int)myevent[0];
		if (m_NPCAndMissionRelationList.Count <= num)
		{
			myevent[0] = null;
		}
		else
		{
			myevent[0] = m_NPCAndMissionRelationList[num];
		}
	}

	private void ReceiveGetTask(cnEvent myevent)
	{
		int iTaskID = (int)myevent[0];
		myevent[0] = GetTask(iTaskID);
	}

	private void ReceiveGetMission(cnEvent myevent)
	{
		int iMissionID = (int)myevent[0];
		myevent[0] = GetMission(iMissionID);
	}

	private void ReceiveGetSelectMission(cnEvent myevent)
	{
		myevent[0] = SelectMissionTask;
	}

	private void ReceiveSetSelectMission(cnEvent myevent)
	{
		m_iMenualSelectedMissionID = (int)myevent[0];
		StartSelectMissionTask();
	}

	private void ReceiveGetActiveMission(cnEvent myevent)
	{
		myevent[0] = m_ActivateMissionList;
	}

	private void ReceiveGetCompletedMission(cnEvent myevent)
	{
		myevent[0] = m_CompletedMissionList;
	}

	private void ReceiveCheckMissionKilledCount(cnEvent myevent)
	{
		int iNPCID = (int)myevent[0];
		CheckMissionKilledCount(iNPCID);
	}

	private void ReceiveCheckMissionItemCount(cnEvent myevent)
	{
		short iItemID = (short)myevent[0];
		CheckMissionItemCount(iItemID);
	}

	private void ReceiveKillMissionNPC(cnEvent myevent)
	{
		int iNPCID = (int)myevent[0];
		KillMissionNPC(iNPCID);
	}

	private void ReceiveRequestTaskStart(cnEvent myevent)
	{
		int iTaskID = (int)myevent[0];
		int iNPCID = (int)myevent[1];
		RequestTaskStart(iTaskID, iNPCID);
	}

	private void ReceiveRequestTaskEnd(cnEvent myevent)
	{
		int iTaskID = (int)myevent[0];
		int iNPCID = (int)myevent[1];
		RequestTaskComplete(iTaskID, iNPCID, bError: false);
	}

	private void ReceiveClearMissionSystemManagerData(cnEvent myevent)
	{
		Init();
	}

	private void ReceiveCheckToActiveTask(cnEvent myevent)
	{
		int iTaskID = (int)myevent[0];
		myevent[0] = IsExistTaskInActiveMission(iTaskID);
	}

	private void ReceiveGetToChargeChangingGuide(cnEvent myevent)
	{
		int iGuideID = (int)myevent[0];
		myevent[0] = GetToChargeChangingGuide(iGuideID);
	}

	private void SetBubbleChat(eMissionProcess eProcess, cnMissionNode node)
	{
		string text = "";
		int num = 0;
		int num2 = 0;
		switch (eProcess)
		{
		case eMissionProcess.Start:
			if (node.GetMe().m_iSTDialogBubble > 0 && missionscript.m_pMissionStringData.Length > node.GetMe().m_iSTDialogBubble)
			{
				text = missionscript.m_pMissionStringData[node.GetMe().m_iSTDialogBubble].m_pstrNameString;
				num = node.GetMe().m_iSTDialogBubbleNPCID;
			}
			num2 = node.GetMe().m_iHNPCID;
			break;
		case eMissionProcess.Success:
		case eMissionProcess.Complete:
			if (node.GetMe().m_iSUDialogBubble > 0 && missionscript.m_pMissionStringData.Length > node.GetMe().m_iSUDialogBubble)
			{
				text = missionscript.m_pMissionStringData[node.GetMe().m_iSUDialogBubble].m_pstrNameString;
				num = node.GetMe().m_iSUDialogBubbleNPCID;
			}
			num2 = node.GetMe().m_iHTerminatorNPCID;
			break;
		case eMissionProcess.Fail:
			if (node.GetMe().m_iFDialogBubble > 0 && missionscript.m_pMissionStringData.Length > node.GetMe().m_iFDialogBubble)
			{
				text = missionscript.m_pMissionStringData[node.GetMe().m_iFDialogBubble].m_pstrNameString;
				num = node.GetMe().m_iFDialogBubbleNPCID;
			}
			break;
		}
		if (num > 0 && text.Length > 1)
		{
			m_NearList.Clear();
			GetNearList(myuser);
			Transform nearbyNPC = GetNearbyNPC(num);
			if (nearbyNPC == null)
			{
				return;
			}
			PrintName printName = nearbyNPC.GetComponent(typeof(PrintName)) as PrintName;
			if ((bool)printName)
			{
				printName.SetChatBubble(text, eChatbubbleType.QuestChat);
			}
		}
		if (num2 <= 0)
		{
			Logger.Log("SetBubbleChat : iVoiceID == 0");
			return;
		}
		NpcTableElement npcTableElement = (NpcTableElement)TableContainer.GetTableData(10, 0, num2);
		if (npcTableElement == null)
		{
			return;
		}
		StringTableElement stringTableElement = (StringTableElement)TableContainer.GetTableData(10, 1, npcTableElement.m_iNpcName);
		if (stringTableElement == null)
		{
			return;
		}
		Transform nearbyNPC2 = GetNearbyNPC(num2);
		switch (eProcess)
		{
		case eMissionProcess.Start:
			if (node.GetMe().m_iHTaskType == 6)
			{
				AvatarUtil.CallVoicePlay(nearbyNPC2, stringTableElement.m_strComment2, eVoice.QuestStartEscort);
			}
			else
			{
				AvatarUtil.CallVoicePlay(nearbyNPC2, stringTableElement.m_strComment2, eVoice.QuestAcce);
			}
			break;
		case eMissionProcess.Complete:
			AvatarUtil.CallVoicePlay(nearbyNPC2, stringTableElement.m_strComment2, eVoice.QuestEnd);
			break;
		}
	}

	private void SetMissionMessage(int iNpc, int iMessagetype, int iTextNameIndex, int MessageIndex, int BtnType, int iNano)
	{
		if (iTextNameIndex <= 0 || MessageIndex <= 0)
		{
			return;
		}
		if ((iMessagetype & 2) != 0)
		{
			NameStringElement nameStringElement = missionscript.m_pMissionStringData[MessageIndex];
			if (nameStringElement.m_pstrNameString.Length <= 1)
			{
				return;
			}
			cnNanoMessage cnNanoMessage2 = cnGUINanocom.SendMissionMessageBox(gameObject, iNpc, iNano, nameStringElement.m_pstrNameString, BtnType, (object)null, "", "", (string[])null);
		}
		if ((iMessagetype & 4) != 0)
		{
			cnEvent cnEvent2 = new cnEvent(2, 4, 19);
			cnEvent2[0] = 5;
			cnEvent2[1] = 0;
			cnEvent.SendEvent(cnEvent2);
		}
	}

	private void StartSelectMissionTask()
	{
		cnMissionNode selectMissionTask = SelectMissionTask;
		SelectMissionTask = GetSelectedActiveMission();
		Logger.Log("StartSelectMissionTask " + SelectMissionTask);
		if (null != SelectMissionTask)
		{
			if (0 < SelectMissionTask.GetMe().m_iSTGrantWayPoint)
			{
				Vector3 clientNpcPos = WorldDataContainer.GetClientNpcPos(SelectMissionTask.GetMe().m_iSTGrantWayPoint);
				if (!clientNpcPos.Equals((object)Vector3.zero))
				{
					cnEvent cnEvent2 = new cnEvent(2, 4, 10);
					cnEvent2[0] = 5;
					cnEvent2[1] = true;
					cnEvent2[2] = clientNpcPos;
					cnEvent.SendEvent(cnEvent2);
				}
			}
			else
			{
				cnEvent cnEvent3 = new cnEvent(2, 4, 10);
				cnEvent3[0] = 5;
				cnEvent3[1] = false;
				cnEvent.SendEvent(cnEvent3);
			}
			if ((bool)myuser)
			{
				m_NearList.Clear();
				GetNearList(myuser);
				RefreshQuestSymbol();
			}
			if (selectMissionTask != SelectMissionTask)
			{
				cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_SET_CURRENT_MISSION_ID
				{
					iCurrentMissionID = SelectMissionTask.GetMe().m_iHMissionID
				}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_SET_CURRENT_MISSION_ID)), iPackID: 318767235);
			}
		}
		else
		{
			cnEvent cnEvent4 = new cnEvent(2, 4, 10);
			cnEvent4[0] = 5;
			cnEvent4[1] = false;
			cnEvent.SendEvent(cnEvent4);
		}
	}

	private void ReceiveStartGames(cnEvent myevent)
	{
		if (!GameFrame.IsReadyForPlay())
		{
			bStartFlag = true;
		}
		else
		{
			if (cntutorialscript.bTutorial)
			{
				return;
			}
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < m_ActivateMissionList.Count; i++)
			{
				MissionElement me = ((cnMissionNode)m_ActivateMissionList[i]).GetMe();
				switch ((eMissionTypeProperty)me.m_iHMissionType)
				{
				case eMissionTypeProperty.Guide:
					num++;
					break;
				case eMissionTypeProperty.Nano:
					num2++;
					break;
				}
			}
			int num3 = 0;
			MissionElement[] pMissionData = missionscript.m_pMissionData;
			int num4 = pMissionData.Length;
			for (int j = 0; j < num4; j++)
			{
				MissionElement missionElement = pMissionData[j];
				for (int k = 0; k < m_ActivateMissionList.Count; k++)
				{
					MissionElement me = ((cnMissionNode)m_ActivateMissionList[k]).GetMe();
					if (me.m_iHMissionID == missionElement.m_iHMissionID)
					{
						break;
					}
					num3++;
				}
				if (m_ActivateMissionList.Count > num3)
				{
					continue;
				}
				num3 = 0;
				for (int l = 0; l < m_CompletedMissionList.Count; l++)
				{
					MissionElement me = ((cnMissionNode)m_CompletedMissionList[l]).GetMe();
					if (me.m_iHMissionID == missionElement.m_iHMissionID)
					{
						break;
					}
					num3++;
				}
				if (m_CompletedMissionList.Count > num3)
				{
					continue;
				}
				if (missionElement.m_iHMissionType == 1)
				{
					if (1 <= num)
					{
						continue;
					}
				}
				else if (missionElement.m_iHMissionType != 2 || 1 <= num2)
				{
					continue;
				}
				int num5 = 0;
				for (int m = 0; m < 5; m++)
				{
					num5 += missionElement.m_iMentorEmailID[m];
				}
				if (0 >= num5)
				{
					continue;
				}
				int num6 = CheckToStartTaskCondition(missionElement.m_iHTaskID);
				int num7 = CheckToCompleteTaskCondition(missionElement.m_iHTaskID);
				if (num6 == 0 && (missionElement.m_iSTMessageType & 2) != 0)
				{
					if (missionElement.m_iHMissionType == 1)
					{
						num++;
					}
					else if (missionElement.m_iHMissionType == 2)
					{
						num2++;
					}
				}
			}
			cnEvent sendevent = new cnEvent(15, 7);
			cnEvent.SendEvent(sendevent);
			GameObject manager = GlobalManager.GetManager(15);
			cnEmailSystemManager cnEmailSystemManager2 = (cnEmailSystemManager)manager.GetComponent(typeof(cnEmailSystemManager));
			sEmailNode sEmailNode2 = null;
			bool flag = false;
			for (int n = 0; n < cnEmailSystemManager2.EmailNodeList.Count; n++)
			{
				if (n < cnEmailSystemManager2.EmailNodeList.Count)
				{
					sEmailNode2 = cnEmailSystemManager2.EmailNodeList[n];
					if (sEmailNode2.iMode == 2)
					{
						flag = true;
						break;
					}
				}
			}
			GuideTableScript guideTableScript = (GuideTableScript)TableContainer.GetTable(4);
			GuideElement guideElement = (GuideElement)guideTableScript.GetAt(0, ownstatus.iGuide);
			if (guideElement != null)
			{
				GuideStringElement guideStringElement = null;
				if (myevent != null)
				{
					guideStringElement = (GuideStringElement)guideTableScript.GetAt(1, guideElement.m_iLevelUp);
				}
				else
				{
					guideStringElement = ((!flag) ? ((GuideStringElement)guideTableScript.GetAt(1, guideElement.m_iLoginNomail)) : ((GuideStringElement)guideTableScript.GetAt(1, guideElement.m_iLoginMail)));
				}
				if (!cnFirstUseSysManager.GetCheckCondition(46))
				{
					StartCoroutine(CallGuideMessage(gameObject, GuideNpcNum[ownstatus.iGuide - 1], guideStringElement.m_pszString));
				}
				else
				{
					cnGUINanocom.SendMessageBox(gameObject, GuideNpcNum[ownstatus.iGuide - 1], guideStringElement.m_pszString, 9, (object)null, "", "", (string[])null);
				}
			}
		}
	}

	private IEnumerator CallGuideMessage(GameObject go, int npcNum, string str)
	{
		_ = 260;
		_003C_003Ec__CompilerGenerated89 obj = new _003C_003Ec__CompilerGenerated89(0);
		obj._003C90_003AnpcNum_003E = npcNum;
		obj._003C90_003Astr_003E = str;
		obj._003C90_003Ago_003E = go;
		return obj;
	}

	private IEnumerator NanoTimeEffect()
	{
		_ = 261;
		_003C_003Ec__CompilerGenerated90 obj = new _003C_003Ec__CompilerGenerated90(0, this);
		return obj;
	}

	private void ProcessStartSucc(cnEvent myevent)
	{
		sP_FE2CL_REP_PC_TASK_START_SUCC sP_FE2CL_REP_PC_TASK_START_SUCC2 = (sP_FE2CL_REP_PC_TASK_START_SUCC)myevent[0];
		Debug.Log("ProcessStartSucc : " + sP_FE2CL_REP_PC_TASK_START_SUCC2.iTaskNum);
		int iTaskNum = sP_FE2CL_REP_PC_TASK_START_SUCC2.iTaskNum;
		cnFirstUseSysManager.CheckCondition(15);
		switch (iTaskNum)
		{
		case 548:
			cnFirstUseSysManager.CheckCondition(16);
			break;
		case 572:
			cnFirstUseSysManager.CheckCondition(17);
			break;
		case 463:
			cnFirstUseSysManager.CheckCondition(18);
			break;
		case 488:
			cnFirstUseSysManager.CheckCondition(64);
			break;
		}
		DelMissionTaskChecker(iTaskNum);
		for (int i = 0; i < arrRequestStartTask.Count; i++)
		{
			int num = (int)arrRequestStartTask[i];
			if (num == iTaskNum)
			{
				arrRequestStartTask.RemoveAt(i);
				break;
			}
		}
		cnMissionNode task = GetTask(iTaskNum);
		if (null == task || null == task.GetMe())
		{
			return;
		}
		bool flag = false;
		task.InitializeBeforeStart();
		if (0 < task.GetMe().m_iSTGrantTimer)
		{
			task.SetRemainTime(sP_FE2CL_REP_PC_TASK_START_SUCC2.iRemainTime);
		}
		SetBubbleChat(eMissionProcess.Start, task);
		InsertActivateTask(iTaskNum);
		if (task.GetMe().m_iHMissionType == 2)
		{
			cnMissionNode parents = task.GetParents();
			if (parents.GetChildByIndex(0) == task)
			{
				SetMissionMessage(task.GetMe().m_iSTMessageSendNPC, task.GetMe().m_iSTMessageType, task.GetMe().m_iHMissionName, task.GetMe().m_iSTMessageTextID, 10, task.GetMe().m_iSTNanoID);
				ownstatus.UpdateAttrib(null);
				flag = true;
			}
		}
		if (!flag)
		{
			SetMissionMessage(task.GetMe().m_iSTMessageSendNPC, task.GetMe().m_iSTMessageType, task.GetMe().m_iHMissionName, task.GetMe().m_iSTMessageTextID, 9, 0);
		}
		task.SetMissionState(1);
		if (!IsExistMissionInActieMission(m_iMenualSelectedMissionID))
		{
			m_iMenualSelectedMissionID = task.GetMe().m_iHMissionID;
		}
		StartSelectMissionTask();
		Logger.Log("ProcessStartSucc ");
		if ((task.m_ParentMissionNode != null && task.m_ParentMissionNode.GetMe() != null && m_iMenualSelectedMissionID == task.m_ParentMissionNode.GetMe().m_iHMissionID) || m_iMenualSelectedMissionID == task.GetMe().m_iHMissionID)
		{
			if (0 < task.GetMe().m_iSTGrantWayPoint)
			{
				Vector3 clientNpcPos = WorldDataContainer.GetClientNpcPos(task.GetMe().m_iSTGrantWayPoint);
				if (!clientNpcPos.Equals((object)Vector3.zero))
				{
					cnEvent cnEvent2 = new cnEvent(2, 4, 10);
					cnEvent2[0] = 5;
					cnEvent2[1] = true;
					cnEvent2[2] = clientNpcPos;
					Logger.Log("TaskNode.GetMe().m_iSTGrantWayPoint " + clientNpcPos);
					cnEvent.SendEvent(cnEvent2);
				}
				else
				{
					Logger.Log("TaskNode.GetMe().m_iSTGrantWayPoint null" + clientNpcPos);
					cnEvent cnEvent3 = new cnEvent(2, 4, 10);
					cnEvent3[0] = 5;
					cnEvent3[1] = false;
					cnEvent.SendEvent(cnEvent3);
				}
			}
			else
			{
				Logger.Log("TaskNode.GetMe().m_iSTGrantWayPoint = false ");
				cnEvent cnEvent4 = new cnEvent(2, 4, 10);
				cnEvent4[0] = 5;
				cnEvent4[1] = false;
				cnEvent.SendEvent(cnEvent4);
			}
		}
		for (int j = 0; j < 3; j++)
		{
			if (0 < task.GetMe().m_iCSUItemID[j])
			{
				int num2 = SearchQuestItem(task.GetMe().m_iCSUItemID[j]);
				task.m_aiCurrentRemainItemNum[j] = task.GetMe().m_iCSUItemNumNeeded[j] - num2;
			}
		}
		if (task.GetMe().m_iHTaskType == 6 && 0 < task.GetMe().m_iCSUDEFNPCID)
		{
			m_NearList.Clear();
			GetNearList(myuser);
			Transform nearbyNPC = GetNearbyNPC(task.GetMe().m_iCSUDEFNPCID);
			if (nearbyNPC != null)
			{
				Status status = nearbyNPC.GetComponent(typeof(Status)) as Status;
				if (null != status)
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_NPC_GROUP_INVITE
					{
						iNPC_ID = status.iID
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_NPC_GROUP_INVITE)), iPackID: 318767236);
				}
			}
		}
		if (m_ActivateMissionList.Count == 2)
		{
			cnFirstUseSysManager.CheckCondition(63);
		}
	}

	private void ProcessStartFail(cnEvent myevent)
	{
		sP_FE2CL_REP_PC_TASK_START_FAIL sP_FE2CL_REP_PC_TASK_START_FAIL2 = (sP_FE2CL_REP_PC_TASK_START_FAIL)myevent[0];
		Debug.Log("ProcessStartFail tasknumber : " + sP_FE2CL_REP_PC_TASK_START_FAIL2.iTaskNum);
		DelMissionTaskChecker(sP_FE2CL_REP_PC_TASK_START_FAIL2.iTaskNum);
	}

	private void ProcessEndSucc(cnEvent myevent)
	{
		sP_FE2CL_REP_PC_TASK_END_SUCC sP_FE2CL_REP_PC_TASK_END_SUCC2 = (sP_FE2CL_REP_PC_TASK_END_SUCC)myevent[0];
		Debug.Log("ProcessStartFail tasknum : " + sP_FE2CL_REP_PC_TASK_END_SUCC2.iTaskNum);
		if (sP_FE2CL_REP_PC_TASK_END_SUCC2.iTaskNum == 616)
		{
			cnFirstUseSysManager.CheckCondition(62);
		}
		if (sP_FE2CL_REP_PC_TASK_END_SUCC2.iTaskNum == 461)
		{
			cnFirstUseSysManager.CheckCondition(11);
		}
		DelMissionTaskChecker(sP_FE2CL_REP_PC_TASK_END_SUCC2.iTaskNum);
		cnMissionNode task = GetTask(sP_FE2CL_REP_PC_TASK_END_SUCC2.iTaskNum);
		if (null == task || null == task.GetMe())
		{
			return;
		}
		task.SetMissionState(2);
		EliminateActiveMission(task.GetMe().m_iHMissionID);
		EliminateCompletedMission(task.GetMe().m_iHMissionID);
		if (task.IsFinalTask() || task.GetMe().m_iSUOutgoingTask == 0)
		{
			InsertCompletedTask(sP_FE2CL_REP_PC_TASK_END_SUCC2.iTaskNum);
			if (task.GetMe().m_iRepeatflag != 0)
			{
				AddRepeatFlag(task.GetMe().m_iRepeatflag);
			}
			SetBubbleChat(eMissionProcess.Complete, task);
			SoundUtil.Playsound("Mission_Completed");
			if (task.GetMe().m_iHMissionID == m_iMenualSelectedMissionID)
			{
				ResetSelectMission();
			}
		}
		else
		{
			SoundUtil.Playsound("Task_Completed");
			SetBubbleChat(eMissionProcess.Success, task);
			cnEvent cnEvent2 = new cnEvent(2, 4, 27);
			cnEvent2[0] = 5;
			cnEvent.SendEvent(cnEvent2);
		}
		SetMissionMessage(task.GetMe().m_iSUMessageSendNPC, task.GetMe().m_iSUMessageType, task.GetMe().m_iHMissionName, task.GetMe().m_iSUMessagetextID, 9, 0);
		if (task.GetMe().m_iHTaskType == 6 && 0 < task.GetMe().m_iCSUDEFNPCID)
		{
			m_NearList.Clear();
			GetNearList(myuser);
			Transform nearbyNPC = GetNearbyNPC(task.GetMe().m_iCSUDEFNPCID);
			if (nearbyNPC != null)
			{
				Status status = nearbyNPC.GetComponent(typeof(Status)) as Status;
				if (null != status)
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_NPC_GROUP_KICK
					{
						iNPC_ID = status.iID
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_NPC_GROUP_KICK)), iPackID: 318767237);
					Logger.Log("kick npc : " + status.iID);
				}
			}
		}
		if (0 < task.GetMe().m_iSUOutgoingTask)
		{
			cnMissionNode task2 = GetTask(task.GetMe().m_iSUOutgoingTask);
			if (null != task2 && null != task2.GetMe())
			{
				RequestTaskStart(task2.GetMe().m_iHTaskID, 0);
			}
		}
		else if (0 < task.GetMe().m_iSUOutgoingMission)
		{
			cnMissionNode task3 = GetTask(task.GetMe().m_iSUOutgoingTask);
			if (null != task3 && null != task3.GetMe())
			{
				Logger.Log("send outgoing mission task");
				RequestTaskStart(task3.GetMe().m_iHTaskID, 0);
			}
		}
	}

	private void ProcessEndFail(cnEvent myevent)
	{
		sP_FE2CL_REP_PC_TASK_END_FAIL sP_FE2CL_REP_PC_TASK_END_FAIL2 = (sP_FE2CL_REP_PC_TASK_END_FAIL)myevent[0];
		DelMissionTaskChecker(sP_FE2CL_REP_PC_TASK_END_FAIL2.iTaskNum);
		Debug.Log("ProcessEndFail : " + sP_FE2CL_REP_PC_TASK_END_FAIL2.iTaskNum + " Error Code : " + sP_FE2CL_REP_PC_TASK_END_FAIL2.iErrorCode);
		cnMissionNode task = GetTask(sP_FE2CL_REP_PC_TASK_END_FAIL2.iTaskNum);
		if (null == task || null == task.GetMe())
		{
			return;
		}
		switch (sP_FE2CL_REP_PC_TASK_END_FAIL2.iErrorCode)
		{
		case 1:
		case 11:
		case 12:
			if (task.GetMe().m_iHTaskType == 6 && 0 < task.GetMe().m_iCSUDEFNPCID)
			{
				m_NearList.Clear();
				GetNearList(myuser);
				Transform nearbyNPC = GetNearbyNPC(task.GetMe().m_iCSUDEFNPCID);
				if (nearbyNPC != null)
				{
					Status status = nearbyNPC.GetComponent(typeof(Status)) as Status;
					if (null != status)
					{
						cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_NPC_GROUP_KICK
						{
							iNPC_ID = status.iID
						}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_NPC_GROUP_KICK)), iPackID: 318767237);
					}
				}
			}
			task.SetMissionState(0);
			EliminateActiveMission(task.GetMe().m_iHMissionID);
			SetBubbleChat(eMissionProcess.Fail, task);
			SetMissionMessage(task.GetMe().m_iFMessageSendNPC, task.GetMe().m_iFMessageType, task.GetMe().m_iHMissionName, task.GetMe().m_iFMessageTextID, 9, 0);
			Logger.Log("Fail Outgoing Task : " + task.GetMe().m_iFOutgoingTask);
			if (0 < task.GetMe().m_iFOutgoingTask)
			{
				cnMissionNode task2 = GetTask(task.GetMe().m_iFOutgoingTask);
				if (null != task2 && null != task2.GetMe())
				{
					RequestTaskStart(task2.GetMe().m_iHTaskID, 0);
				}
			}
			else if (task.IsFinalTask() && m_iMenualSelectedMissionID == task.GetMe().m_iHMissionID)
			{
				ResetSelectMission();
			}
			break;
		case 13:
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 12, "", "", (string[])null);
			break;
		}
	}

	private void ReceiveMissionClear(cnEvent myevent)
	{
		m_ActivateMissionList.Clear();
	}

	private void SetMissionAndTaskFlags(cnEvent myevent)
	{
		sP_FE2CL_REP_PC_ENTER_SUCC sP_FE2CL_REP_PC_ENTER_SUCC2 = (sP_FE2CL_REP_PC_ENTER_SUCC)myevent[0];
		m_iMenualSelectedMissionID = 0;
		m_CompletedMissionList.Clear();
		m_ActivateMissionList.Clear();
		cnMissionNode cnMissionNode2 = null;
		m_iRepeatQuestFlag = sP_FE2CL_REP_PC_ENTER_SUCC2.PCLoadData2CL.aRepeatQuestFlag;
		int num = Marshal.SizeOf((object)sP_FE2CL_REP_PC_ENTER_SUCC2.PCLoadData2CL.aQuestFlag[0]) * 8;
		for (int i = 0; i < 16; i++)
		{
			int j = 0;
			int num2 = 1;
			for (; j < num; j++)
			{
				cnMissionNode mission = GetMission(1 + i * num + j);
				if (null == mission)
				{
					num2 *= 2;
					continue;
				}
				mission.SetMissionGroupState(0);
				bool flag = ((sP_FE2CL_REP_PC_ENTER_SUCC2.PCLoadData2CL.aQuestFlag[i] >> j) & 1) != 0L;
				num2 *= 2;
				if (flag)
				{
					mission.SetMissionGroupState(2);
					cnMissionNode finalTask = mission.GetFinalTask();
					if (null != finalTask && null != finalTask.GetMe())
					{
						InsertCompletedTask(finalTask.GetMe().m_iHTaskID);
					}
				}
			}
		}
		for (int i = 0; (long)i < 9L; i++)
		{
			if (sP_FE2CL_REP_PC_ENTER_SUCC2.PCLoadData2CL.aRunningQuest[i].m_aCurrTaskID <= 0)
			{
				continue;
			}
			cnMissionNode task = GetTask(sP_FE2CL_REP_PC_ENTER_SUCC2.PCLoadData2CL.aRunningQuest[i].m_aCurrTaskID);
			Logger.Log("active task id : " + task.GetMe().m_iHTaskID + " mission id : " + task.GetMe().m_iHMissionID + " slot : " + i);
			if (task.GetMe().m_iHMissionType == 2 && i != 0)
			{
				Logger.LogError("nano mission must 0 slot.. wrong slot :" + i);
				continue;
			}
			task.SetMissionState(1);
			task.InitializeBeforeStart();
			InsertActivateTask(sP_FE2CL_REP_PC_ENTER_SUCC2.PCLoadData2CL.aRunningQuest[i].m_aCurrTaskID);
			for (int j = 0; j < 3; j++)
			{
				for (int num2 = 0; num2 < 3; num2++)
				{
					if (task.GetMe().m_iCSUEnemyID[j] == sP_FE2CL_REP_PC_ENTER_SUCC2.PCLoadData2CL.aRunningQuest[i].m_aKillNPCID[num2])
					{
						task.m_aiCurrentRemainEnemyNum[j] = sP_FE2CL_REP_PC_ENTER_SUCC2.PCLoadData2CL.aRunningQuest[i].m_aKillNPCCount[num2];
					}
				}
			}
			for (int j = 0; j < 3; j++)
			{
				if (task.GetMe().m_iCSUItemID[j] > 0)
				{
					task.m_aiCurrentRemainItemNum[j] = task.GetMe().m_iCSUItemNumNeeded[j];
					cnEvent cnEvent2 = new cnEvent(5, 16, 7);
					cnEvent2[0] = 2;
					cnEvent2[1] = 0;
					cnEvent2[2] = task.GetMe().m_iCSUItemID[j];
					cnEvent2[3] = 8;
					cnEvent.SendEvent(cnEvent2);
					int num3 = (int)cnEvent2[0];
					if (num3 >= 0)
					{
						cnEvent2 = new cnEvent(5, 16, 0);
						cnEvent2[0] = 2;
						cnEvent2[1] = 0;
						cnEvent2[2] = num3;
						cnEvent.SendEvent(cnEvent2);
						OCSlotEntity oCSlotEntity = (OCSlotEntity)cnEvent2[0];
						task.m_aiCurrentRemainItemNum[j] -= oCSlotEntity.Item.iItemOpt;
					}
					Logger.Log("remain item id : " + task.GetMe().m_iCSUItemID[j] + " count " + task.m_aiCurrentRemainItemNum[j]);
				}
			}
		}
		if (sP_FE2CL_REP_PC_ENTER_SUCC2.PCLoadData2CL.iCurrentMissionID != 0)
		{
			m_iMenualSelectedMissionID = sP_FE2CL_REP_PC_ENTER_SUCC2.PCLoadData2CL.iCurrentMissionID;
			SelectMissionTask = GetSelectedActiveMission();
		}
		else if (m_ActivateMissionList.Count > 0)
		{
			cnMissionNode2 = (cnMissionNode)m_ActivateMissionList[m_ActivateMissionList.Count - 1];
			m_iMenualSelectedMissionID = cnMissionNode2.GetMe().m_iHMissionID;
		}
		Logger.Log("StartSelectMission");
		StartSelectMissionTask();
	}

	private void DelActiveMissionSucc(cnEvent myevent)
	{
		sP_FE2CL_REP_PC_TASK_STOP_SUCC sP_FE2CL_REP_PC_TASK_STOP_SUCC2 = (sP_FE2CL_REP_PC_TASK_STOP_SUCC)myevent[0];
		DelMissionTaskChecker(sP_FE2CL_REP_PC_TASK_STOP_SUCC2.iTaskNum);
		cnMissionNode task = GetTask(sP_FE2CL_REP_PC_TASK_STOP_SUCC2.iTaskNum);
		if (null == task || null == task.GetMe())
		{
			return;
		}
		EliminateCompletedMission(task.GetMe().m_iHMissionID);
		if (IsExistTaskInActiveMission(sP_FE2CL_REP_PC_TASK_STOP_SUCC2.iTaskNum))
		{
			EliminateActiveTask(sP_FE2CL_REP_PC_TASK_STOP_SUCC2.iTaskNum);
			Logger.Log("DelActiveMissionSucc " + m_iMenualSelectedMissionID + " " + task.GetMe().m_iHMissionID + " " + m_ActivateMissionList.Count);
			if (m_iMenualSelectedMissionID == task.GetMe().m_iHMissionID || m_ActivateMissionList.Count <= 0)
			{
				ResetSelectMission();
			}
		}
	}

	private void DelActiveMissionFail(cnEvent myevent)
	{
		sP_FE2CL_REP_PC_TASK_STOP_FAIL sP_FE2CL_REP_PC_TASK_STOP_FAIL2 = (sP_FE2CL_REP_PC_TASK_STOP_FAIL)myevent[0];
	}

	private void CheckNanoFreeTuning(cnEvent ev)
	{
		for (int i = 0; (long)i < 37L; i++)
		{
			if (ownstatus.aNanoBank[i].iID != 0 && ownstatus.aNanoBank[i].iSkillID == 0)
			{
				cnEvent cnEvent2 = new cnEvent(2, 0);
				cnEvent2[0] = 22;
				cnEvent.SendEvent(cnEvent2);
				cnEvent2 = new cnEvent(2, 3, 0);
				cnEvent2[0] = i;
				cnEvent.SendEvent(cnEvent2);
				ev.iReturn = 1;
				return;
			}
		}
		ev.iReturn = 0;
	}

	private void ReceiveGetMissionNano(cnEvent ev)
	{
		foreach (cnMissionNode activateMission in m_ActivateMissionList)
		{
			if (activateMission.GetMe().m_iHMissionType == 2)
			{
				ev[0] = activateMission;
				return;
			}
		}
		ev[0] = null;
	}
}

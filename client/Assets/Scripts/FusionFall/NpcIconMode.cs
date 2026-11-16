using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

public class NpcIconMode : MonoBehaviour
{
	private class IconString
	{
		public int IconIndex;

		public string IconName;

		public IconString(int index, string name)
		{
			IconIndex = index;
			IconName = name;
		}
	}

	public enum FuncType
	{
		InitMode,
		ReceivePacket,
		NpcWarpOK,
		Max
	}

	public enum ButtonType
	{
		Npc_Vendor,
		Npc_Bank,
		Npc_Mission,
		Npc_Warp,
		Npc_Club,
		Npc_Auction,
		Npc_Ep,
		Npc_Guide,
		Npc_Rank,
		Npc_NanoTune,
		Npc_Monkey,
		Npc_Scamp,
		User_Trade,
		User_Group,
		User_Buddy,
		User_Club,
		User_BuddyOut,
		Npc_Exit,
		Npc_TimeMachine,
		User_Store,
		Npc_Combi,
		Npc_CombiRule,
		Npc_Enchant,
		Npc_Rule,
		Max
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated83 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated417
		{
			internal GameObject _003C311_003AGO_003E;
		}

		internal AssetBundleRequest _003C84_003Arequest_003E;

		internal Transform _003C84_003Amyuser_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated417 _003C84_003Ascope311_003E;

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

		public _003C_003Ec__CompilerGenerated83(int _0024PC)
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
					_003C84_003Arequest_003E = EffectController.PreloadEffect(394);
					if (_003C84_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_004e;
				case 1:
					{
						if (!((AsynchronousOperation)_003C84_003Arequest_003E).isDone)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_004e;
					}
					IL_004e:
					_ = 237;
					_003C84_003Ascope311_003E = new _003C_003Ec__CompilerGenerated417();
					_003C84_003Ascope311_003E._003C311_003AGO_003E = EffectController.InstantiateEffect(394, _003C84_003Amyuser_003E.position, _003C84_003Amyuser_003E.rotation);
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

	public delegate void ManagerFunc(cnEvent myevent);

	private ArrayList ButtonArray = new ArrayList();

	private ArrayList StartTaskList = new ArrayList();

	private ArrayList CompleteTaskList = new ArrayList();

	public GUISkin pMenuSkin;

	private bool bCursor;

	public Rect WinRect;

	private ManagerFunc[] arrayCallFunc;

	public Texture[] pButtonTex;

	public Texture[] pMissionIcon;

	public Texture BlackTextue;

	public Transform pTarget;

	private int iRuleIndex;

	private int iID;

	private int iNpctype;

	private bool bVendor;

	private bool bQuest;

	private bool bUserStore;

	private bool bSendFlag;

	private float fWarpWaitTime;

	private bool bWarpFlag;

	public static string OwnName = "NpcIconMode";

	private sP_CL2FE_REQ_PC_WARP_USE_NPC warp;

	private bool bSendPacket;

	private bool bEndMode;

	public string strName;

	private bool bNpcMode;

	private string TopString;

	public int saveIDforIgnoreNew;

	public NpcIconMode()
	{
		ref Rect winRect = ref WinRect;
		winRect = new Rect(0f, 0f, 1020f, 638f);
		WinRect = WinRect;
		arrayCallFunc = new ManagerFunc[3];
		pButtonTex = new Texture[24];
		pMissionIcon = new Texture[6];
		strName = "";
		base._002Ector();
	}

	private void Awake()
	{
		warp = default;
		transform.name = OwnName;
		arrayCallFunc[0] = InitMode;
		arrayCallFunc[1] = ReceiveEvent;
		arrayCallFunc[2] = NpcWarpOK;
	}

	private void Start()
	{
	}

	private void Update()
	{
		Screen.lockCursor = false;
		if (fWarpWaitTime > 0f && !bSendFlag)
		{
			fWarpWaitTime -= Time.deltaTime;
			if (fWarpWaitTime <= 0f)
			{
				GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
				cnAvatarThirdPersonMove cnAvatarThirdPersonMove2 = gameObject.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
				cnAvatarThirdPersonMove2.bEnableSendPacket = false;
				GameFrame.DongReady();
				bSendFlag = true;
				fWarpWaitTime = 0f;
				cnEvent cnEvent2 = new cnEvent(2, 15);
				cnEvent2[0] = eFadeType.WIn;
				cnEvent.SendEvent(cnEvent2);
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_WARP_USE_NPC)), 318767179, warp);
			}
		}
		if ((ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Esc) && !bSendFlag && fWarpWaitTime <= 0f && !cnSystemMessageManager.IsSysPopUp()) || pTarget == null)
		{
			if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Esc) && !bSendFlag && fWarpWaitTime <= 0f && !cnSystemMessageManager.IsSysPopUp())
			{
				cnEvent cnEvent3 = new cnEvent(2, 24);
				cnEvent.SendEvent(cnEvent3);
				if (cnEvent3.iReturn == 1)
				{
					EndMode();
				}
			}
			else
			{
				EndMode();
			}
		}
		if (bEndMode)
		{
			bEndMode = false;
			EndMode();
		}
	}

	private void LateUpdate()
	{
		if ((bool)pTarget)
		{
			PrintName printName = pTarget.GetComponent(typeof(PrintName)) as PrintName;
			if ((bool)printName)
			{
				printName.SetCombatIcon(-1);
				printName.SetSkillIcon(bFlag: false);
			}
		}
	}

	private bool CheckVendor(NpcMoveController npc)
	{
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent2[0] = 15;
		cnEvent.SendEvent(cnEvent2);
		VendorTableScript vendorTableScript = (VendorTableScript)cnEvent2[0];
		for (int i = 0; i < vendorTableScript.m_pItemData.Length; i++)
		{
			if (vendorTableScript.m_pItemData[i].m_iNpcNumber == npc.pTable.m_iNpcNumber)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckMissionSlot(int iMissionType)
	{
		if (iMissionType < 1 || iMissionType > 3)
		{
			return false;
		}
		cnEvent cnEvent2 = new cnEvent(12, 0);
		cnEvent.SendEvent(cnEvent2);
		ArrayList arrayList = (ArrayList)cnEvent2[0];
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (cnMissionNode item in arrayList)
		{
			if (item != null && item.GetMe() != null)
			{
				switch (item.GetMe().m_iHMissionType)
				{
				case 1:
					num++;
					break;
				case 2:
					num2++;
					break;
				case 3:
					num3++;
					break;
				}
			}
		}
		switch (iMissionType)
		{
		case 1:
			if (1 <= num)
			{
				return false;
			}
			break;
		case 2:
			if (1 <= num2)
			{
				return false;
			}
			break;
		case 3:
			if (4 <= num3)
			{
				return false;
			}
			break;
		default:
			return false;
		}
		return true;
	}

	private bool AddStartMissionString(int iTaskID)
	{
		cnEvent cnEvent2 = new cnEvent(12, 15);
		cnEvent2[0] = iTaskID;
		cnEvent.SendEvent(cnEvent2);
		cnMissionNode cnMissionNode2 = (cnMissionNode)cnEvent2[0];
		int missionID = cnMissionNode2.GetMissionID();
		int count = StartTaskList.Count;
		for (int i = 0; i < count; i++)
		{
			if (((MissionText)StartTaskList[i]).Mission.m_iHMissionID == missionID)
			{
				return false;
			}
		}
		MissionText missionText = new MissionText();
		missionText.pGiver = pTarget;
		missionText.Mission = cnMissionNode2.GetMe();
		if (missionText.Mission.m_iHMissionType == 1)
		{
			missionText.MissionIcon = pMissionIcon[missionText.Mission.m_iCSTReqGuide];
		}
		else
		{
			missionText.MissionIcon = pMissionIcon[0];
		}
		cnEvent2 = new cnEvent(1, 1);
		cnEvent2[0] = 7;
		cnEvent2[1] = 1;
		cnEvent2[2] = cnMissionNode2.GetMe().m_iHMissionName;
		cnEvent.SendEvent(cnEvent2);
		NameStringElement nameStringElement = (NameStringElement)cnEvent2[0];
		missionText.MissionString = nameStringElement.m_pstrNameString;
		StartTaskList.Add(missionText);
		return true;
	}

	private bool AddCompleteMissionString(int iTaskID)
	{
		cnEvent cnEvent2 = new cnEvent(12, 15);
		cnEvent2[0] = iTaskID;
		cnEvent.SendEvent(cnEvent2);
		cnMissionNode cnMissionNode2 = (cnMissionNode)cnEvent2[0];
		int missionID = cnMissionNode2.GetMissionID();
		int count = CompleteTaskList.Count;
		for (int i = 0; i < count; i++)
		{
			if (((MissionText)CompleteTaskList[i]).Mission.m_iHMissionID == missionID)
			{
				return false;
			}
		}
		MissionText missionText = new MissionText();
		missionText.pTerminator = pTarget;
		missionText.Mission = cnMissionNode2.GetMe();
		if (missionText.Mission.m_iHMissionType == 1)
		{
			missionText.MissionIcon = pMissionIcon[missionText.Mission.m_iCSTReqGuide];
		}
		else
		{
			missionText.MissionIcon = pMissionIcon[0];
		}
		cnEvent2 = new cnEvent(1, 1);
		cnEvent2[0] = 7;
		cnEvent2[1] = 1;
		cnEvent2[2] = cnMissionNode2.GetMe().m_iHMissionName;
		cnEvent.SendEvent(cnEvent2);
		NameStringElement nameStringElement = (NameStringElement)cnEvent2[0];
		missionText.MissionString = nameStringElement.m_pstrNameString;
		CompleteTaskList.Add(missionText);
		return true;
	}

	private bool CheckQuest(NpcMoveController npc)
	{
		StartTaskList.Clear();
		CompleteTaskList.Clear();
		cnEvent cnEvent2 = new cnEvent(12, 10);
		cnEvent2[0] = npc.pTable.m_iNpcNumber;
		cnEvent.SendEvent(cnEvent2);
		cnNPCAndMissionRelationNode cnNPCAndMissionRelationNode2 = (cnNPCAndMissionRelationNode)cnEvent2[0];
		bool result = false;
		foreach (MissionElement grantTask in cnNPCAndMissionRelationNode2.m_GrantTaskList)
		{
			cnEvent2 = new cnEvent(12, 12);
			cnEvent2[0] = grantTask.m_iHTaskID;
			cnEvent.SendEvent(cnEvent2);
			if ((int)cnEvent2[0] == 0 && AddStartMissionString(grantTask.m_iHTaskID))
			{
				result = true;
			}
		}
		foreach (MissionElement terminateTask in cnNPCAndMissionRelationNode2.m_TerminateTaskList)
		{
			cnEvent2 = new cnEvent(12, 13);
			cnEvent2[0] = terminateTask.m_iHTaskID;
			cnEvent.SendEvent(cnEvent2);
			int num = (int)cnEvent2[0];
			if (num == 3 && AddCompleteMissionString(terminateTask.m_iHTaskID))
			{
				result = true;
			}
		}
		return result;
	}

	private void NpcGreetingBubble(bool bQuest)
	{
		if (pTarget == null)
		{
			return;
		}
		NpcMoveController npcMoveController = pTarget.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
		if (npcMoveController == null || npcMoveController.pStringTable == null)
		{
			return;
		}
		PrintName printName = pTarget.GetComponent(typeof(PrintName)) as PrintName;
		if ((bool)printName)
		{
			printName.SetChatBubble(npcMoveController.pStringTable.m_strComment, eChatbubbleType.Barker);
		}
		GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
		if (gameObject == null)
		{
			return;
		}
		cnOwnAvatarStatus cnOwnAvatarStatus2 = gameObject.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		if (npcMoveController.pTable.m_iNpcType == 14)
		{
			if (cnOwnAvatarStatus2.bRingRace)
			{
				AvatarUtil.CallVoicePlay(pTarget, npcMoveController.pStringTable.m_strComment2, eVoice.RaceEnd);
			}
			else
			{
				AvatarUtil.CallVoicePlay(pTarget, npcMoveController.pStringTable.m_strComment2, eVoice.NpcClick);
			}
		}
		else if (bQuest)
		{
			AvatarUtil.CallVoicePlay(pTarget, npcMoveController.pStringTable.m_strComment2, eVoice.NpcClick1);
		}
		else
		{
			AvatarUtil.CallVoicePlay(pTarget, npcMoveController.pStringTable.m_strComment2, eVoice.NpcClick);
		}
	}

	private void NpcVoiceOut(cnEvent myevent)
	{
		eVoice type = (eVoice)myevent[0];
		NpcMoveController npcMoveController = pTarget.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
		AvatarUtil.CallVoicePlay(pTarget, npcMoveController.pStringTable.m_strComment2, type);
	}

	private void NpcInteraction()
	{
		cnEvent cnEvent2 = new cnEvent(5, 9, 17);
		cnEvent2[0] = true;
		cnEvent2[1] = pTarget;
		cnEvent.SendEvent(cnEvent2);
	}

	private void CheckTransport(int itype)
	{
		cnEvent cnEvent2 = new cnEvent(5, 9, 18);
		cnEvent2[0] = pTarget;
		cnEvent.SendEvent(cnEvent2);
		int num = (int)cnEvent2[0];
		if (num > 0)
		{
			sP_CL2FE_REQ_REGIST_TRANSPORTATION_LOCATION sP_CL2FE_REQ_REGIST_TRANSPORTATION_LOCATION2 = new sP_CL2FE_REQ_REGIST_TRANSPORTATION_LOCATION
			{
				iLocationID = num,
				iNPC_ID = iID
			};
			if (itype == 15)
			{
				sP_CL2FE_REQ_REGIST_TRANSPORTATION_LOCATION2.eTT = 1;
			}
			else
			{
				sP_CL2FE_REQ_REGIST_TRANSPORTATION_LOCATION2.eTT = 2;
			}
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_REGIST_TRANSPORTATION_LOCATION)), 318767208, sP_CL2FE_REQ_REGIST_TRANSPORTATION_LOCATION2);
		}
	}

	private void SetCameraAngle()
	{
		Quaternion quaternion = pTarget.rotation * Quaternion.Euler(0f, 180f, 0f);
		NpcMoveController npcMoveController = pTarget.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
		cnEvent cnEvent2 = new cnEvent();
		cnEvent2[0] = pTarget;
		cnEvent2[1] = quaternion;
		if ((bool)npcMoveController)
		{
			cnEvent2[2] = npcMoveController.fRadius * 3f;
			cnEvent2[3] = npcMoveController.fHeight;
		}
		else
		{
			cnEvent2[2] = 2f;
			cnEvent2[3] = 2f;
		}
		cnPlayerCamera cnPlayerCamera2 = Camera.main.GetComponent(typeof(cnPlayerCamera)) as cnPlayerCamera;
		cnPlayerCamera2.SetSubTarget(cnEvent2);
		cnEvent2 = new cnEvent(2, 15);
		cnEvent2[0] = eFadeType.In;
		cnEvent.SendEvent(cnEvent2);
	}

	private void InitMode(cnEvent myevent)
	{
		bWarpFlag = false;
		TopString = "";
		bEndMode = false;
		fWarpWaitTime = 0f;
		bSendFlag = false;
		bSendPacket = false;
		pTarget = (Transform)myevent[0];
		bool flag = (bool)myevent[1];
		bQuest = false;
		bVendor = false;
		StartTaskList.Clear();
		CompleteTaskList.Clear();
		ButtonArray.Clear();
		Status status = pTarget.GetComponent(typeof(Status)) as Status;
		iID = status.iID;
		PrintName printName = pTarget.GetComponent(typeof(PrintName)) as PrintName;
		if ((bool)printName)
		{
			strName = printName.GetName();
		}
		if (status.iType == 3)
		{
			if (status.iTeam != 1)
			{
				pTarget = null;
				EndMode();
				return;
			}
			bNpcMode = true;
			NpcMoveController npcMoveController = pTarget.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			npcMoveController.SetSmartIndicatorDelete(bFlag: true);
			GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
			npcMoveController.SetForceAngle(gameObject.transform);
			bQuest = CheckQuest(npcMoveController);
			bVendor = CheckVendor(npcMoveController);
			if (flag)
			{
				NpcGreetingBubble(bQuest);
			}
			NpcInteraction();
			iNpctype = npcMoveController.pTable.m_iNpcType;
			Logger.Log("contl.pTable.m_iNpcType " + npcMoveController.pTable.m_iNpcType);
			if (npcMoveController.pTable.m_iNpcNumber == 668 || npcMoveController.pTable.m_iNpcNumber == 1067 || npcMoveController.pTable.m_iNpcNumber == 1060)
			{
				cnFirstUseSysManager.CheckCondition(47);
			}
			if (npcMoveController.pTable.m_iMapIcon == 33)
			{
				cnFirstUseSysManager.CheckCondition(66);
			}
			if (bVendor)
			{
				ButtonArray.Add(new IconString(0, " " + TextManager.GetStr("ENTER STORE")));
			}
			if (npcMoveController.pTable.m_iNpcType == 7 || npcMoveController.pTable.m_iNpcType == 9 || npcMoveController.pTable.m_iNpcType == 8)
			{
				ButtonArray.Add(new IconString(9, " " + TextManager.GetStr("NANO STATION")));
				cnFirstUseSysManager.CheckCondition(21);
			}
			if (npcMoveController.pTable.m_iNpcType == 12)
			{
				ButtonArray.Add(new IconString(1, " " + TextManager.GetStr("BANK")));
			}
			if (npcMoveController.pTable.m_iNpcType >= 18 && npcMoveController.pTable.m_iNpcType < 23)
			{
				ButtonArray.Add(new IconString(7, " " + TextManager.GetStr("GUIDE CHANGER")));
				cnFirstUseSysManager.CheckCondition(44);
			}
			if (npcMoveController.pTable.m_iNpcType == 23)
			{
				ButtonArray.Add(new IconString(18, " " + TextManager.GetStr("WARP TO PAST")));
			}
			if (npcMoveController.pTable.m_iNpcType == 5 || npcMoveController.pTable.m_iNpcType == 101 || npcMoveController.pTable.m_iNpcType == 15 || npcMoveController.pTable.m_iNpcType == 16)
			{
				if (npcMoveController.pTable.m_iNpcType == 15 || npcMoveController.pTable.m_iNpcType == 16)
				{
					CheckTransport(npcMoveController.pTable.m_iNpcType);
				}
				if (npcMoveController.pTable.m_iNpcType == 5)
				{
					ButtonArray.Add(new IconString(3, " " + TextManager.GetStr("WARP")));
					cnFirstUseSysManager.CheckCondition(12);
				}
				else if (npcMoveController.pTable.m_iNpcType == 15)
				{
					ButtonArray.Add(new IconString(11, " " + TextManager.GetStr("WARP")));
					cnFirstUseSysManager.CheckCondition(27);
				}
				else if (npcMoveController.pTable.m_iNpcType == 16)
				{
					ButtonArray.Add(new IconString(10, " " + TextManager.GetStr("WARP")));
					cnFirstUseSysManager.CheckCondition(28);
				}
			}
			if (npcMoveController.pTable.m_iNpcType == 13 || npcMoveController.pTable.m_iNpcType == 14 || npcMoveController.pTable.m_iNpcType == 17)
			{
				if (npcMoveController.pTable.m_iNpcType == 17)
				{
					StartRXCom();
					return;
				}
				cnOwnAvatarStatus cnOwnAvatarStatus2 = gameObject.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
				if (cnOwnAvatarStatus2.bRingRace && npcMoveController.pTable.m_iNpcType == 14 && !bQuest)
				{
					SetCameraAngle();
					StartEECom();
					return;
				}
				if (npcMoveController.pTable.m_iNpcType == 13)
				{
					if (cnOwnAvatarStatus2.bRingRace)
					{
						ButtonArray.Add(new IconString(6, " " + TextManager.GetStr("CANCEL RACE")));
					}
					else
					{
						ButtonArray.Add(new IconString(6, " " + TextManager.GetStr("START RACE")));
					}
					cnFirstUseSysManager.CheckCondition(9);
				}
				ButtonArray.Add(new IconString(8, " " + TextManager.GetStr("RACE RANK")));
			}
			if (npcMoveController.pTable.m_iNpcType == 26)
			{
				ButtonArray.Add(new IconString(20, " " + TextManager.GetStr("COMBINE ITEMS")));
				cnFirstUseSysManager.CheckCondition(67);
			}
			if (npcMoveController.pTable.m_iNpcType == 27)
			{
				ButtonArray.Add(new IconString(22, " " + TextManager.GetStr("ENCHANT ITEMS")));
			}
			SetCameraAngle();
			if (npcMoveController.pTable.m_iServiceNumber == 10)
			{
				iRuleIndex = 2;
			}
			else if (npcMoveController.pTable.m_iServiceNumber == 9)
			{
				iRuleIndex = 1;
			}
			else
			{
				iRuleIndex = 0;
			}
			if (iRuleIndex > 0)
			{
				RulesTableElement rulesTableElement = (RulesTableElement)TableContainer.GetTableData(32, 0, iRuleIndex);
				StringTableElement stringTableElement = (StringTableElement)TableContainer.GetTableData(32, 1, rulesTableElement.m_iString);
				ButtonArray.Add(new IconString(23, " " + TextManager.GetStr(stringTableElement.m_strName)));
			}
			ButtonArray.Add(new IconString(17, " " + TextManager.GetStr("CLOSE")));
		}
		else
		{
			bNpcMode = false;
			ButtonArray.Add(new IconString(12, " " + TextManager.GetStr("INVITE TO TRADE")));
			ButtonArray.Add(new IconString(13, " " + TextManager.GetStr("INVITE TO GROUP")));
			ButtonArray.Add(new IconString(14, " " + TextManager.GetStr("MAKE A BUDDY")));
			if (IsBlockedU(status.iUniqueID))
			{
				ButtonArray.Add(new IconString(16, " " + TextManager.GetStr("UNIGNORE PLAYER")));
			}
			else
			{
				ButtonArray.Add(new IconString(16, " " + TextManager.GetStr("IGNORE PLAYER")));
			}
			bUserStore = false;
			if (status.storeState == eStoreState.eStoreOpen)
			{
				ButtonArray.Add(new IconString(19, " " + TextManager.GetStr("User Store")));
				bUserStore = true;
			}
			ButtonArray.Add(new IconString(17, " " + TextManager.GetStr("CLOSE")));
			GameObject manager = GlobalManager.GetManager(14);
			cnBuddySystemManager cnBuddySystemManager2 = manager.GetComponent(typeof(cnBuddySystemManager)) as cnBuddySystemManager;
			cnBuddySystemManager2.saveIDforIgnoreNew = status.iID;
			saveIDforIgnoreNew = status.iID;
		}
		bCursor = Screen.lockCursor;
	}

	private void EndMode()
	{
		if (cntutorialscript.IsLock(cntutorialscript.eLock.ModeChange))
		{
			return;
		}
		cnPlayerCamera cnPlayerCamera2 = Camera.main.GetComponent(typeof(cnPlayerCamera)) as cnPlayerCamera;
		cnPlayerCamera2.EndSubTarget();
		Screen.lockCursor = bCursor;
		cnEvent sendevent = new cnEvent(2, 1);
		cnEvent.SendEvent(sendevent);
		if ((bool)pTarget)
		{
			NpcMoveController npcMoveController = pTarget.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if ((bool)npcMoveController)
			{
				npcMoveController.SetSmartIndicatorDelete(bFlag: false);
			}
			if ((bool)npcMoveController && !bWarpFlag)
			{
				AvatarUtil.CallVoicePlay(pTarget, npcMoveController.pStringTable.m_strComment2, eVoice.CloseNpcUI);
			}
			if (ButtonArray.Count > 0 && (bool)npcMoveController && npcMoveController.pTable.m_iNpcType != 5 && npcMoveController.pTable.m_iNpcType != 101 && npcMoveController.pTable.m_iNpcType != 15 && npcMoveController.pTable.m_iNpcType != 16)
			{
				sendevent = new cnEvent(2, 15);
				sendevent[0] = eFadeType.In;
				cnEvent.SendEvent(sendevent);
			}
		}
		bWarpFlag = false;
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
	}

	public void ReceivePacket(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		switch (csSocketData2.GetPacketType())
		{
		case 822083775u:
			if (csSocketData2.GetStructT<sP_FE2CL_REP_PC_REGIST_TRANSPORTATION_LOCATION_SUCC>(0).eTT == 1)
			{
				TopString = TextManager.GetStr("New warp hub registered in your NanoCom!");
			}
			else
			{
				TopString = TextManager.GetStr("New transportation hub registered in your NanoCom!");
			}
			break;
		case 822083728u:
			EndMode();
			myEvent.iReturn = 1;
			break;
		case 822083729u:
		{
			sP_FE2CL_REP_PC_WARP_USE_NPC_FAIL structT = csSocketData2.GetStructT<sP_FE2CL_REP_PC_WARP_USE_NPC_FAIL>(0);
			switch (structT.iErrorCode)
			{
			case 0:
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 173, "EndMode", "", structT.iErrorCode.ToString());
				break;
			case 1:
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 173, "EndMode", "", structT.iErrorCode.ToString());
				break;
			}
			myEvent.iReturn = 1;
			break;
		}
		case 822083614u:
			if (bSendPacket)
			{
				bSendPacket = false;
				NpcMoveController npc2 = pTarget.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
				bQuest = CheckQuest(npc2);
				myEvent.iReturn = 1;
			}
			break;
		case 822083615u:
			if (bSendPacket)
			{
				bSendPacket = false;
				NpcMoveController npc = pTarget.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
				bQuest = CheckQuest(npc);
				myEvent.iReturn = 1;
			}
			break;
		}
	}

	private void StartVendor()
	{
		NpcMoveController npcMoveController = pTarget.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent2[0] = 15;
		cnEvent.SendEvent(cnEvent2);
		VendorTableScript vendorTableScript = (VendorTableScript)cnEvent2[0];
		VendorItemElement[] pItemData = vendorTableScript.m_pItemData;
		int num = pItemData.Length;
		for (int i = 0; i < num; i++)
		{
			VendorItemElement vendorItemElement = pItemData[i];
			if (npcMoveController.pTable.m_iNpcNumber == vendorItemElement.m_iNpcNumber)
			{
				cnEvent2 = new cnEvent(2, 0);
				cnEvent.SendEvent(cnEvent2, 8);
				cnEvent2 = new cnEvent(2, 3, 0);
				cnEvent.SendEvent(cnEvent2, vendorItemElement.m_iNpcNumber, vendorItemElement.m_iNpcNumber, pTarget);
				cnFirstUseSysManager.CheckCondition(24);
				break;
			}
		}
	}

	private void StartNanoMachine(int iType)
	{
		cnEvent sendevent = new cnEvent(2, 0);
		cnEvent.SendEvent(sendevent, 6);
		sendevent = new cnEvent(2, 3, 0);
		cnEvent.SendEvent(sendevent, 0, pTarget);
	}

	private void StartBank()
	{
		cnEvent sendevent = new cnEvent(2, 0);
		cnEvent.SendEvent(sendevent, 11);
		sendevent = new cnEvent(2, 3, 0);
		cnEvent.SendEvent(sendevent);
		cnFirstUseSysManager.CheckCondition(30);
	}

	private void StartMission()
	{
	}

	private void StartWarp()
	{
		bool flag = false;
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent2[0] = 5;
		cnEvent.SendEvent(cnEvent2);
		InstanceTableScript instanceTableScript = (InstanceTableScript)cnEvent2[0];
		WarpOK();
	}

	private void NpcWarpOK(cnEvent myevent)
	{
		fWarpWaitTime = 0f;
		bSendFlag = false;
		bSendPacket = false;
		ButtonArray.Clear();
		int num = (int)myevent[0];
		cnEvent cnEvent2 = new cnEvent(4, 3);
		cnEvent2[0] = num;
		cnEvent.SendEvent(cnEvent2);
		if (cnEvent2[0] != null)
		{
			pTarget = (Transform)cnEvent2[0];
			Status status = pTarget.GetComponent(typeof(Status)) as Status;
			iID = status.iID;
			WarpOK();
		}
		else
		{
			EndMode();
		}
	}

	private void WarpOK()
	{
		NpcMoveController npcMoveController = pTarget.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent2[0] = 5;
		cnEvent.SendEvent(cnEvent2);
		InstanceTableScript instanceTableScript = (InstanceTableScript)cnEvent2[0];
		Transform player = UserContainer.GetPlayer();
		cnOwnAvatarStatus cnOwnAvatarStatus2 = player.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		Status status = player.GetComponent(typeof(Status)) as Status;
		int num = 0;
		WarpElement[] pWarpData = instanceTableScript.m_pWarpData;
		int num2 = pWarpData.Length;
		for (int i = 0; i < num2; i++)
		{
			WarpElement warpElement = pWarpData[i];
			if (npcMoveController.pTable.m_iNpcNumber != warpElement.m_iNpcNumber)
			{
				continue;
			}
			warp.iNPC_ID = iID;
			warp.iWarpID = warpElement.m_iWarpNumber;
			warp.eIL1 = 4;
			warp.eIL2 = 4;
			if (cnOwnAvatarStatus2.iTaros < warpElement.m_iCost)
			{
				num = 110;
			}
			if (num == 0 && status.iLevel < warpElement.m_iLimit_Level)
			{
				num = 111;
			}
			if (num == 0 && warpElement.m_iLimit_ItemID != 0)
			{
				cnEvent2 = new cnEvent(5, 16, 7);
				if (warpElement.m_iLimit_ItemType == 8)
				{
					cnEvent2[0] = 2;
				}
				else
				{
					cnEvent2[0] = 1;
				}
				cnEvent2[1] = 0;
				cnEvent2[2] = warpElement.m_iLimit_ItemID;
				cnEvent2[3] = warpElement.m_iLimit_ItemType;
				cnEvent.SendEvent(cnEvent2);
				warp.iItemSlot1 = (int)cnEvent2[0];
				if (warp.iItemSlot1 < 0)
				{
					num = 112;
				}
			}
			if (num == 0 && warpElement.m_iLimit_UseItemID != 0)
			{
				cnEvent2 = new cnEvent(5, 16, 7);
				if (warpElement.m_iLimit_ItemType == 8)
				{
					cnEvent2[0] = 2;
				}
				else
				{
					cnEvent2[0] = 1;
				}
				cnEvent2[1] = 0;
				cnEvent2[2] = warpElement.m_iLimit_UseItemID;
				cnEvent2[3] = warpElement.m_iLimit_UseItemType;
				cnEvent.SendEvent(cnEvent2);
				warp.iItemSlot2 = (int)cnEvent2[0];
				if (warp.iItemSlot2 < 0)
				{
					num = 113;
				}
			}
			if (num == 0 && warpElement.m_iLimit_TaskID != 0)
			{
				cnEvent2 = new cnEvent(12, 8);
				cnEvent2[0] = warpElement.m_iLimit_TaskID;
				cnEvent.SendEvent(cnEvent2);
				if (!(bool)cnEvent2[0])
				{
					num = 114;
					cnEvent2 = new cnEvent(12, 1);
					cnEvent.SendEvent(cnEvent2);
					ArrayList arrayList = (ArrayList)cnEvent2[0];
					foreach (cnMissionNode item in arrayList)
					{
						if (item.m_MissionElement.m_iHMissionID == warpElement.m_iMissionID)
						{
							num = 0;
						}
					}
				}
			}
			if (num == 0 && warpElement.m_iWarpGroupType == 1)
			{
				GameObject manager = GlobalManager.GetManager(13);
				cnGroupManager cnGroupManager2 = manager.GetComponent(typeof(cnGroupManager)) as cnGroupManager;
				for (int j = 0; j < cnGroupManager2.m_iGroupSize; j++)
				{
					if (cnGroupManager2.m_sGroupInfo[j].iPCUID != (ulong)status.iUniqueID)
					{
						Vector3 kVec = default;
						CoordUtil.ServerToClient(ref cnGroupManager2.m_sGroupInfo[j].iX, ref cnGroupManager2.m_sGroupInfo[j].iY, ref cnGroupManager2.m_sGroupInfo[j].iZ, ref kVec);
						Vector3 vector = pTarget.position - kVec;
						vector.y = 0f;
						if (vector.magnitude > 5f)
						{
							num = 115;
							break;
						}
					}
				}
			}
			if (num == 0)
			{
				cnPlayerCamera cnPlayerCamera2 = Camera.main.GetComponent(typeof(cnPlayerCamera)) as cnPlayerCamera;
				cnPlayerCamera2.EndSubTarget();
				fWarpWaitTime = 1.5f;
				if (cntutorialscript.bTutorial)
				{
					cnEvent cnEvent3 = new cnEvent(2, 4, 11);
					cnEvent3[0] = 5;
					cnEvent3[1] = 33;
					cnEvent.SendEvent(cnEvent3);
				}
				SoundUtil.Playsound(pTarget, "Dexbot_Warp");
				StartCoroutine(LoadWarpEffect(player));
				if ((bool)pTarget)
				{
					NpcMoveController npcMoveController2 = pTarget.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
					if ((bool)npcMoveController2 && npcMoveController2.pStringTable != null)
					{
						AvatarUtil.CallVoicePlay(pTarget, npcMoveController2.pStringTable.m_strComment2, eVoice.WarpOK);
					}
					bWarpFlag = true;
				}
			}
			else
			{
				Logger.Log("iWarrpCode " + num);
				cnSystemMessageManager.SendSystemMessageBox(gameObject, num, "EndMode", "", (string[])null);
			}
			break;
		}
	}

	private IEnumerator LoadWarpEffect(Transform myuser)
	{
		_ = 236;
		_003C_003Ec__CompilerGenerated83 obj = new _003C_003Ec__CompilerGenerated83(0);
		obj._003C84_003Amyuser_003E = myuser;
		return obj;
	}

	private void StartTransport()
	{
		if (pTarget == null)
		{
			EndMode();
			return;
		}
		cnEvent cnEvent2 = new cnEvent(2, 0);
		cnEvent2[0] = 19;
		cnEvent.SendEvent(cnEvent2);
		cnEvent2 = new cnEvent(2, 4, 0);
		cnEvent2[0] = 19;
		cnEvent2[1] = pTarget;
		cnEvent2[2] = false;
		cnEvent.SendEvent(cnEvent2);
	}

	private void StartRank()
	{
		cnEvent cnEvent2 = new cnEvent(2, 0);
		cnEvent2[0] = 17;
		cnEvent.SendEvent(cnEvent2);
		cnEvent2 = new cnEvent(2, 4, 0);
		cnEvent2[0] = 17;
		cnEvent2[1] = strName;
		cnEvent.SendEvent(cnEvent2);
	}

	private void StartRule()
	{
		cnEvent cnEvent2 = new cnEvent(2, 0);
		cnEvent2[0] = 30;
		cnEvent.SendEvent(cnEvent2);
		cnEvent2 = new cnEvent(2, 3, 0);
		cnEvent2[0] = iRuleIndex;
		cnEvent.SendEvent(cnEvent2);
	}

	private void StartSECom()
	{
		cnEvent cnEvent2 = new cnEvent(2, 0);
		cnEvent2[0] = 16;
		cnEvent.SendEvent(cnEvent2);
		cnEvent2 = new cnEvent(2, 4, 0);
		cnEvent2[0] = 16;
		cnEvent2[1] = cnRaceMode.Type.StartEcom;
		cnEvent2[2] = pTarget;
		cnEvent.SendEvent(cnEvent2);
	}

	private void StartEECom()
	{
		cnEvent cnEvent2 = new cnEvent(2, 0);
		cnEvent2[0] = 16;
		cnEvent.SendEvent(cnEvent2);
		cnEvent2 = new cnEvent(2, 4, 0);
		cnEvent2[0] = 16;
		cnEvent2[1] = cnRaceMode.Type.EndEcom;
		cnEvent2[2] = pTarget;
		cnEvent.SendEvent(cnEvent2);
	}

	private void StartRXCom()
	{
		cnFirstUseSysManager.CheckCondition(58);
		GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
		if (gameObject != null)
		{
			cnOwnAvatarStatus cnOwnAvatarStatus2 = gameObject.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			bool flag = false;
			for (int i = 0; i < 3; i++)
			{
				if (cnOwnAvatarStatus2.iNanoSlot[i] > 0)
				{
					int iSkillID = cnOwnAvatarStatus2.aNanoBank[cnOwnAvatarStatus2.iNanoSlot[i]].iSkillID;
					cnEvent cnEvent2 = new cnEvent(1, 1);
					cnEvent2[0] = 12;
					cnEvent2[1] = 0;
					cnEvent2[2] = iSkillID;
					cnEvent.SendEvent(cnEvent2);
					SkillElement skillElement = (SkillElement)cnEvent2[0];
					Logger.Log("Recall Point: " + iSkillID + " " + skillElement.m_iSkillType);
					if (skillElement.m_iSkillType == 27 || skillElement.m_iSkillType == 28)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				if (cnOwnAvatarStatus2 != null && cnOwnAvatarStatus2.iRXCom != iID)
				{
					cnGUINanocom.SendMessageBox(base.gameObject, 0, "Recall Point registered! Use your Recall Nano to return to this point.", 6, (object)gameObject, "", "", (string[])null);
					NpcMoveController npcMoveController = pTarget.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
					if (npcMoveController.pEffectGameIcon != null)
					{
						UnityEngine.Object.Destroy(npcMoveController.pEffectGameIcon);
						npcMoveController.pEffectGameIcon = null;
						SoundUtil.Playsound("Action_Sucess");
					}
					cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_REGIST_RXCOM
					{
						iNPCID = iID
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_REGIST_RXCOM)), iPackID: 318767217);
					Logger.Log("sP_CL2FE_REQ_REGIST_RXCOM" + iID);
				}
			}
			else
			{
				cnGUINanocom.SendMessageBox(base.gameObject, 0, "Unable to register. No Recall Nano Equipped.", 6, (object)gameObject, "", "", (string[])null);
			}
		}
		EndMode();
	}

	private void StartGuideChage(int iType, int iButIndex)
	{
		if (iButIndex == 18 && CnCharSelectionMode.iPaymentFlag == 0)
		{
			cnEvent sendevent = new cnEvent(2, 0);
			cnEvent.SendEvent(sendevent, 24);
			sendevent = new cnEvent(2, 3, 0);
			cnEvent.SendEvent(sendevent, 4);
			return;
		}
		cnEvent cnEvent2 = new cnEvent(2, 0);
		cnEvent2[0] = 20;
		cnEvent.SendEvent(cnEvent2);
		cnEvent2 = new cnEvent(2, 3, 0);
		if (iType == 23)
		{
			cnEvent2[0] = 0;
		}
		else
		{
			cnEvent2[0] = iType - 18 + 1;
		}
		cnEvent2[1] = pTarget;
		cnEvent.SendEvent(cnEvent2);
	}

	private void StartTrade()
	{
		if (!(pTarget == null))
		{
			cnFirstUseSysManager.CheckCondition(35);
			sP_CL2FE_REQ_PC_TRADE_OFFER sP_CL2FE_REQ_PC_TRADE_OFFER2 = default;
			Transform player = UserContainer.GetPlayer();
			Status status = player.GetComponent(typeof(Status)) as Status;
			Status status2 = pTarget.GetComponent(typeof(Status)) as Status;
			sP_CL2FE_REQ_PC_TRADE_OFFER2.iID_From = status.iID;
			sP_CL2FE_REQ_PC_TRADE_OFFER2.iID_To = status2.iID;
			sP_CL2FE_REQ_PC_TRADE_OFFER2.iID_Request = status.iID;
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TRADE_OFFER)), 318767138, sP_CL2FE_REQ_PC_TRADE_OFFER2);
			EndMode();
		}
	}

	private void StartStore()
	{
		if (!(pTarget == null))
		{
			EndMode();
			Status status = pTarget.GetComponent(typeof(Status)) as Status;
			cnEvent sendevent = new cnEvent(2, 0);
			cnEvent.SendEvent(sendevent, 28);
			sendevent = new cnEvent(2, 3, 0);
			cnEvent.SendEvent(sendevent, 1, status.iID);
		}
	}

	private void StartGroup()
	{
		if (!(pTarget == null))
		{
			cnFirstUseSysManager.CheckCondition(36);
			sP_CL2FE_REQ_PC_GROUP_INVITE sP_CL2FE_REQ_PC_GROUP_INVITE2 = default;
			Status status = pTarget.GetComponent(typeof(Status)) as Status;
			sP_CL2FE_REQ_PC_GROUP_INVITE2.iID_To = status.iID;
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_GROUP_INVITE)), 318767180, sP_CL2FE_REQ_PC_GROUP_INVITE2);
			EndMode();
		}
	}

	private void StartBuddy()
	{
		if (pTarget == null)
		{
			return;
		}
		cnFirstUseSysManager.CheckCondition(37);
		sP_CL2FE_REQ_REQUEST_MAKE_BUDDY sP_CL2FE_REQ_REQUEST_MAKE_BUDDY2 = default;
		Transform player = UserContainer.GetPlayer();
		Status status = pTarget.GetComponent(typeof(Status)) as Status;
		cnAvatarStatus cnAvatarStatus2 = pTarget.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		sP_CL2FE_REQ_REQUEST_MAKE_BUDDY2.iBuddyID = status.iID;
		sP_CL2FE_REQ_REQUEST_MAKE_BUDDY2.iBuddyPCUID = status.iUniqueID;
		int buddySlotU = GetBuddySlotU(status.iUniqueID);
		if (buddySlotU != -1)
		{
			GameObject manager = GlobalManager.GetManager(14);
			cnBuddySystemManager cnBuddySystemManager2 = manager.GetComponent(typeof(cnBuddySystemManager)) as cnBuddySystemManager;
			string text = cnAvatarStatus2.szFirstName + " " + cnAvatarStatus2.szLastName;
			if (cnBuddySystemManager2.m_sBuddyList[buddySlotU].iNameCheckFlag != 1)
			{
				text = "Player " + cnBuddySystemManager2.m_sBuddyList[buddySlotU].iPCUID;
			}
			int iStrNum = 104;
			if (cnBuddySystemManager2.m_sBuddyList[buddySlotU].bBlocked != 0)
			{
				iStrNum = 105;
			}
			cnGUINanocom.SendMessageBox(gameObject, 0, iStrNum, 7, null, "", "", text);
			SoundUtil.Playsound("Action_Failure01");
		}
		else
		{
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_REQUEST_MAKE_BUDDY)), 318767157, sP_CL2FE_REQ_REQUEST_MAKE_BUDDY2);
		}
		EndMode();
	}

	private void StartClub()
	{
		cnSystemMessageManager.SendSystemMessageBox(gameObject, 172, "", "", (string[])null);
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

	private int GetBuddySlot(int iTargetID)
	{
		GameObject manager = GlobalManager.GetManager(14);
		cnBuddySystemManager cnBuddySystemManager2 = manager.GetComponent(typeof(cnBuddySystemManager)) as cnBuddySystemManager;
		for (int i = 0; i < 50; i++)
		{
			if (cnBuddySystemManager2.m_sBuddyList[i].iID != 0 && iTargetID == cnBuddySystemManager2.m_sBuddyList[i].iID)
			{
				return i;
			}
		}
		return -1;
	}

	private int GetBuddySlotU(long iTargetUID)
	{
		GameObject manager = GlobalManager.GetManager(14);
		cnBuddySystemManager cnBuddySystemManager2 = manager.GetComponent(typeof(cnBuddySystemManager)) as cnBuddySystemManager;
		for (int i = 0; i < 50; i++)
		{
			if (cnBuddySystemManager2.m_sBuddyList[i].iPCUID != 0L && iTargetUID == cnBuddySystemManager2.m_sBuddyList[i].iPCUID)
			{
				return i;
			}
		}
		return -1;
	}

	private void StartBuddyOut()
	{
		if (pTarget == null)
		{
			return;
		}
		cnFirstUseSysManager.CheckCondition(38);
		Transform player = UserContainer.GetPlayer();
		Status status = player.GetComponent(typeof(Status)) as Status;
		Status status2 = pTarget.GetComponent(typeof(Status)) as Status;
		if (IsBlockedU(status2.iUniqueID))
		{
			sP_CL2FE_REQ_REMOVE_BUDDY sP_CL2FE_REQ_REMOVE_BUDDY2 = new sP_CL2FE_REQ_REMOVE_BUDDY
			{
				iBuddyPCUID = status2.iUniqueID,
				iBuddySlot = (sbyte)GetBuddySlotU(status2.iUniqueID)
			};
			if (sP_CL2FE_REQ_REMOVE_BUDDY2.iBuddySlot >= 0)
			{
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_REMOVE_BUDDY)), 318767163, sP_CL2FE_REQ_REMOVE_BUDDY2);
			}
			Logger.Log("IsBlockedU");
		}
		else
		{
			GameObject manager = GlobalManager.GetManager(14);
			cnBuddySystemManager cnBuddySystemManager2 = manager.GetComponent(typeof(cnBuddySystemManager)) as cnBuddySystemManager;
			int i;
			for (i = 0; i < 50 && (cnBuddySystemManager2.m_sBuddyList[i].iPCUID == 0L || status2.iUniqueID != cnBuddySystemManager2.m_sBuddyList[i].iPCUID); i++)
			{
			}
			if (i >= 50)
			{
				cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_SET_PC_BLOCK
				{
					iBlock_ID = status2.iID,
					iBlock_PCUID = status2.iUniqueID
				}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_SET_PC_BLOCK)), iPackID: 318767216);
			}
			else
			{
				cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_SET_BUDDY_BLOCK
				{
					iBuddyPCUID = status2.iUniqueID,
					iBuddySlot = (sbyte)i
				}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_SET_BUDDY_BLOCK)), iPackID: 318767162);
			}
		}
		EndMode();
	}

	private void OnGUI()
	{
		if (cnSystemMessageManager.IsSysPopUp() || !(fWarpWaitTime <= 0f) || bSendFlag || bSendPacket)
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		GUI.skin = pMenuSkin;
		GUI.depth = 8;
		if (bNpcMode)
		{
			DoNpcWindow();
		}
		else
		{
			DoPcWindow();
		}
	}

	private void DoPcWindow()
	{
		Rect position;
		if (localized.local != eLocal.US)
		{
			position = (bUserStore ? new Rect(0f, 0f, 242f, 393f) : new Rect(0f, 0f, 242f, 339f));
		}
		else
		{
			position = new Rect(0f, 0f, 242f, 339f);
		}
		position.x = Screen.width * 3 / 4 - 121;
		position.y = Screen.height / 2 - 169;
		int num = 0;
		GUI.BeginGroup(position, GUI.skin.box);
		Rect position2 = new Rect(15f, 10f, 190f, 40f);
		GUI.Label(position2, strName);
		Rect position3 = new Rect(204f, 1f, 32f, 32f);
		if (GUI.Button(position3, "", GUI.skin.GetStyle("CloseButton")))
		{
			SoundUtil.ButtonSound();
			EndMode();
		}
		foreach (IconString item in ButtonArray)
		{
			Rect position4 = new Rect(0f, 0f, 212f, 48f);
			position4.x = 15f;
			position4.y = 50 + 54 * num++;
			if (GUI.Button(position4, new GUIContent(item.IconName, pButtonTex[item.IconIndex])))
			{
				SoundUtil.ButtonSound();
				switch (item.IconIndex)
				{
				case 12:
					StartTrade();
					break;
				case 13:
					StartGroup();
					break;
				case 14:
					StartBuddy();
					break;
				case 15:
					StartClub();
					break;
				case 16:
					StartBuddyOut();
					break;
				case 19:
					StartStore();
					break;
				case 17:
					SoundUtil.ButtonSound();
					EndMode();
					break;
				}
			}
		}
		GUI.EndGroup();
	}

	private void DoNpcWindow()
	{
		Rect position = new Rect(0f, 0f, Screen.width, 0.15673982f * (float)Screen.height);
		GUI.DrawTexture(position, BlackTextue);
		Rect position2 = new Rect(0f, (float)Screen.height - 0.15673982f * (float)Screen.height, Screen.width, 0.15673982f * (float)Screen.height);
		GUI.DrawTexture(position2, BlackTextue);
		foreach (IconString item in ButtonArray)
		{
			int iconIndex = item.IconIndex;
			if (iconIndex == 6 && iNpctype == 13)
			{
				cnEvent cnEvent2 = new cnEvent(5, 16, 5);
				cnEvent.SendEvent(cnEvent2, 1, 0);
				if ((int)cnEvent2[0] == 0)
				{
					Color color = GUI.color;
					Color color2 = new Color(1f, 0f, 0f);
					GUI.color = color2;
					Rect position3 = new Rect(((float)Screen.width - 400f) / 2f, 0.15673982f * (float)Screen.height / 2f, 400f, 30f);
					GUI.Label(position3, TextManager.GetStr("YOUR INVENTORY IS FULL. YOU WILL BE UNABLE TO ACCEPT ANY ITEM REWARDS."), pMenuSkin.GetStyle("BigFont16"));
					GUI.color = color;
				}
			}
		}
		if (TopString.Length > 0)
		{
			Rect position4 = new Rect(0f, 0f, Screen.width, 0.15673982f * (float)Screen.height);
			GUI.Label(position4, TopString, GUI.skin.GetStyle("BigFont16"));
		}
		Rect position5 = new Rect(0f, 0f, 1000f, 1000f);
		if (bQuest)
		{
			position5.width = 332f;
			position5.height = 50f;
			int num = Mathf.Min(4, CompleteTaskList.Count);
			int num2 = Mathf.Min(4 - num, StartTaskList.Count);
			if (num2 > 0)
			{
				position5.height += 25f;
				position5.height += num2 * 32;
			}
			if (num > 0)
			{
				position5.height += 25f;
				position5.height += num * 32;
			}
			if (ButtonArray.Count > 1)
			{
				position5.height += 131f;
			}
			else
			{
				position5.height += 76f;
			}
			position5.x = (float)(Screen.width * 3 / 4) - position5.width / 2f;
			position5.y = (float)(Screen.height / 2) - position5.height / 2f;
			GUI.BeginGroup(position5);
			Rect position6 = new Rect(0f, 0f, 332f, 50f);
			GUI.Label(position6, "", GUI.skin.GetStyle("M_Top"));
			float num3 = 50f;
			if (num > 0)
			{
				Rect position7 = new Rect(0f, num3, 332f, 20 + 32 * num + 5);
				GUI.Label(position7, "", GUI.skin.GetStyle("mission_body"));
				Rect position8 = new Rect(0f, num3, 328f, 20f);
				GUI.Label(position8, TextManager.GetStr("Active missions") + ":", GUI.skin.GetStyle("Sel_bar"));
				num3 += 20f;
				for (int i = 0; i < num; i++)
				{
					MissionText missionText = (MissionText)CompleteTaskList[i];
					Rect position9 = new Rect(7f, num3 + 5f + (float)(i * 32), 312f, 27f);
					if (GUI.Button(position9, new GUIContent(" " + missionText.MissionString, missionText.MissionIcon), GUI.skin.GetStyle("m_button")) && !cntutorialscript.IsLock(cntutorialscript.eLock.Mouse))
					{
						SoundUtil.ButtonSound();
						int num4 = 0;
						num4 = ((localized.LevelExpansion != eLevelExpansion.eUse) ? missionText.Mission.m_iSUReward : missionText.Mission.m_iKorSuccRewardID);
						if (num4 > 0)
						{
							cnEvent cnEvent3 = new cnEvent(2, 0);
							cnEvent3[0] = 7;
							cnEvent.SendEvent(cnEvent3);
							cnEvent3 = new cnEvent(2, 4, 0);
							cnEvent3[0] = 7;
							cnEvent3[1] = eJournalMode.eJM_Reward;
							cnEvent3[2] = missionText.Mission;
							cnEvent3[3] = pTarget;
							cnEvent.SendEvent(cnEvent3);
						}
						else
						{
							bSendPacket = true;
							cnEvent cnEvent4 = new cnEvent(12, 6);
							cnEvent4[0] = missionText.Mission.m_iHTaskID;
							cnEvent4[1] = missionText.Mission.m_iHTerminatorNPCID;
							cnEvent.SendEvent(cnEvent4);
						}
					}
				}
				num3 += (float)(32 * num + 5);
			}
			if (num2 > 0)
			{
				Rect position10 = new Rect(0f, num3, 332f, 20 + 32 * num2 + 5);
				GUI.Label(position10, "", GUI.skin.GetStyle("mission_body"));
				Rect position11 = new Rect(0f, num3, 328f, 20f);
				GUI.Label(position11, TextManager.GetStr("Available missions") + ":", GUI.skin.GetStyle("Sel_bar"));
				num3 += 20f;
				for (int j = 0; j < num2; j++)
				{
					MissionText missionText2 = (MissionText)StartTaskList[j];
					Rect position12 = new Rect(7f, num3 + 5f + (float)(j * 32), 312f, 27f);
					if (GUI.Button(position12, new GUIContent(" " + missionText2.MissionString, missionText2.MissionIcon), GUI.skin.GetStyle("m_button")) && !cntutorialscript.IsLock(cntutorialscript.eLock.Mouse))
					{
						SoundUtil.ButtonSound();
						cnEvent cnEvent5 = new cnEvent(2, 0);
						cnEvent5[0] = 7;
						cnEvent.SendEvent(cnEvent5);
						cnEvent5 = new cnEvent(2, 4, 0);
						cnEvent5[0] = 7;
						cnEvent5[1] = eJournalMode.eJM_Allow;
						cnEvent5[2] = missionText2.Mission;
						cnEvent5[3] = pTarget;
						cnEvent.SendEvent(cnEvent5);
					}
				}
				num3 += (float)(32 * num2 + 5);
			}
			if (ButtonArray.Count > 1)
			{
				Rect position13 = new Rect(0f, num3, 332f, 131f);
				GUI.Label(position13, "", GUI.skin.GetStyle("M_Bottom_Func"));
			}
			else
			{
				Rect position14 = new Rect(0f, num3, 332f, 76f);
				GUI.Label(position14, "", GUI.skin.GetStyle("M_Bottom"));
			}
		}
		else if (ButtonArray.Count > 2)
		{
			position5 = new Rect(0f, 0f, 242f, 228f);
			position5.x = Screen.width * 3 / 4 - 121;
			position5.y = Screen.height / 2 - 114;
			GUI.BeginGroup(position5, GUI.skin.GetStyle("multi_win"));
		}
		else if (ButtonArray.Count > 1)
		{
			position5 = new Rect(0f, 0f, 242f, 171f);
			position5.x = Screen.width * 3 / 4 - 121;
			position5.y = Screen.height / 2 - 85;
			GUI.BeginGroup(position5, GUI.skin.GetStyle("multi_win"));
		}
		else
		{
			position5 = new Rect(0f, 0f, 242f, 114f);
			position5.x = Screen.width * 3 / 4 - 121;
			position5.y = Screen.height / 2 - 57;
			GUI.BeginGroup(position5, GUI.skin.GetStyle("single_win"));
		}
		Rect position15 = new Rect(15f, 10f, position5.width - 55f, 40f);
		GUI.Label(position15, strName);
		Rect position16 = new Rect(position5.width - 36f, 0.5f, 32f, 32f);
		if (GUI.Button(position16, "", GUI.skin.GetStyle("CloseButton")) && !cntutorialscript.IsLock(cntutorialscript.eLock.Mouse))
		{
			SoundUtil.ButtonSound();
			EndMode();
		}
		int num5 = 0;
		foreach (IconString item2 in ButtonArray)
		{
			Rect position17 = new Rect(0f, 0f, 212f, 48f);
			position17.x = (position5.width - 212f) / 2f;
			position17.y = position5.height - (float)(ButtonArray.Count * 54) + (float)(num5 * 54) - 10f;
			num5++;
			bool flag = false;
			flag = ((item2.IconIndex != 17) ? GUI.Button(position17, new GUIContent(item2.IconName, pButtonTex[item2.IconIndex])) : GUI.Button(position17, new GUIContent(item2.IconName, pButtonTex[item2.IconIndex]), pMenuSkin.GetStyle("CancelButton")));
			if (!flag || cntutorialscript.IsLock(cntutorialscript.eLock.Mouse))
			{
				continue;
			}
			SoundUtil.ButtonSound();
			switch (item2.IconIndex)
			{
			case 0:
				if (bVendor)
				{
					StartVendor();
				}
				else
				{
					StartNanoMachine(iNpctype);
				}
				break;
			case 9:
				StartNanoMachine(iNpctype);
				break;
			case 1:
				StartBank();
				break;
			case 3:
				if (iNpctype == 5 || iNpctype == 101)
				{
					StartWarp();
				}
				else
				{
					StartTransport();
				}
				break;
			case 10:
			case 11:
				StartTransport();
				break;
			case 6:
				if (iNpctype == 13)
				{
					StartSECom();
				}
				else if (iNpctype == 14)
				{
					StartEECom();
				}
				else if (iNpctype == 17)
				{
					StartRXCom();
				}
				break;
			case 7:
			case 18:
				StartGuideChage(iNpctype, item2.IconIndex);
				break;
			case 8:
				StartRank();
				break;
			case 20:
				StartCombi();
				break;
			case 21:
				StartCombiRule();
				break;
			case 22:
				StartEnchant();
				break;
			case 23:
				SoundUtil.ButtonSound();
				StartRule();
				break;
			case 17:
				SoundUtil.ButtonSound();
				EndMode();
				break;
			}
		}
		GUI.EndGroup();
	}

	private void StartCombi()
	{
		cnEvent sendevent = new cnEvent(2, 0);
		cnEvent.SendEvent(sendevent, 25);
		sendevent = new cnEvent(2, 4, 0);
		sendevent[0] = 25;
		cnEvent.SendEvent(sendevent);
	}

	private void StartCombiRule()
	{
		cnEvent sendevent = new cnEvent(2, 0);
		cnEvent.SendEvent(sendevent, 25);
		sendevent = new cnEvent(2, 4, 1);
		sendevent[0] = 25;
		cnEvent.SendEvent(sendevent);
	}

	private void StartEnchant()
	{
		cnEvent sendevent = new cnEvent(2, 0);
		cnEvent.SendEvent(sendevent, 29);
		sendevent = new cnEvent(2, 4, 0);
		sendevent[0] = 29;
		cnEvent.SendEvent(sendevent);
	}
}

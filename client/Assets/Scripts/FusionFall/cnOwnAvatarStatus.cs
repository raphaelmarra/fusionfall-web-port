using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

public class cnOwnAvatarStatus : MonoBehaviour
{
	public enum FuncType
	{
		RegenSucc,
		SetCurHP,
		PcTick,
		NanoEquip,
		NanoUnEquip,
		NanoActive,
		NanoStaminaChange,
		UpdateAttrib,
		SetPosition,
		SetTaros,
		AttackSucc,
		AttackResult,
		RocketFire,
		GrenadeFire,
		EquipItem,
		SetPCValue,
		BuffUpdate,
		NpcInteraction,
		CheckTransportation,
		Emote,
		NanoCreate,
		NanoTune,
		CashBuffUpdate,
		Max
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated155 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated764
		{
			internal GameObject _003C643_003ANanoTimeEffect_003E;
		}

		internal AssetBundleRequest _003C156_003Arequest_003E;

		internal cnOwnAvatarStatus _003C156_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated764 _003C156_003Ascope643_003E;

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

		public _003C_003Ec__CompilerGenerated155(int _0024PC, cnOwnAvatarStatus parent)
		{
			this._0024PC = _0024PC;
			_003C156_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C156_003Arequest_003E = EffectController.PreloadEffect(710);
					if (_003C156_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_004e;
				case 1:
					{
						if (!((AsynchronousOperation)_003C156_003Arequest_003E).isDone)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_004e;
					}
					IL_004e:
					_ = 641;
					_003C156_003Ascope643_003E = new _003C_003Ec__CompilerGenerated764();
					_003C156_003Ascope643_003E._003C643_003ANanoTimeEffect_003E = EffectController.InstantiateEffect(710, _003C156_003A_003C_003ETHIS_003E.transform.position, _003C156_003A_003C_003ETHIS_003E.transform.rotation);
					if ((bool)_003C156_003Ascope643_003E._003C643_003ANanoTimeEffect_003E)
					{
						_003C156_003Ascope643_003E._003C643_003ANanoTimeEffect_003E.transform.parent = _003C156_003A_003C_003ETHIS_003E.transform;
					}
					SoundUtil.Playsound("Nano_Creation_Complete");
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

	public sNano[] aNanoBank = new sNano[37];

	public int[] iNanoSlot = new int[3];

	public bool bInsMap;

	public bool bRingRace;

	public int iInsRaceMode;

	public int iRingNum;

	public float fStartTime;

	public float fRaceLimitTime;

	public int iInsMapNum;

	public int iRXCom;

	public int iBatteryWpn;

	public int iBatteryNano;

	public int iTaros;

	public int iFusionMatter;

	public int iMaxFusionMatter;

	public int iChangeGuideCount;

	public int iGuide;

	public int iWarpLocationFlag;

	public long[] aWyvernLocationFlag = new long[2];

	public int iUserLevel;

	public bool bPhoenixSkill;

	private Status status;

	private cnAvatarStatus avatarstatus;

	public NanoContainer container;

	private Transform pContactNpc;

	private bool bInputEnable = true;

	public bool bPoisionArea;

	public bool bHealArea;

	public int iFatigureLevel;

	public int iFatigureValue;

	private cnAvatarThirdPersonMove movecontroller;

	private cnAvatarAttack attack;

	private cnAvatarAnimation ani;

	private PrintName printName;

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[23];

	public bool bRecallLock;

	public int iEp_ID;

	public int iEpTopRecord_Score;

	public int iEpTopRecord_Rank;

	public int iEpTopRecord_Time;

	public int iEpTopRecord_RingCount;

	public long iFirstUseFlag1;

	public long iFirstUseFlag2;

	private float m_fPoisionTimer;

	private float m_fHealTimer;

	private float m_fMinimumCheckTimer = 1f;

	public sQuickSlot[] quickSlot = new sQuickSlot[8];

	private void Awake()
	{
		status = GetComponent(typeof(Status)) as Status;
		avatarstatus = GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		container = GetComponent(typeof(NanoContainer)) as NanoContainer;
		movecontroller = GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
		attack = GetComponent(typeof(cnAvatarAttack)) as cnAvatarAttack;
		ani = GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
		printName = GetComponent(typeof(PrintName)) as PrintName;
		arrayCallFunc[0] = ReceiveRegenSucc;
		arrayCallFunc[1] = ReceiveCurrentHP;
		arrayCallFunc[2] = ReceivePcTick;
		arrayCallFunc[3] = ReceiveNanoEquip;
		arrayCallFunc[4] = ReceiveNanoUnEquip;
		arrayCallFunc[7] = UpdateAttrib;
		arrayCallFunc[5] = ReceiveNanoActive;
		arrayCallFunc[6] = ReceiveNanoStaminaChange;
		arrayCallFunc[8] = SetPosition;
		arrayCallFunc[10] = ReceiveAttackSucc;
		arrayCallFunc[12] = ReceiveRocketFire;
		arrayCallFunc[13] = ReceiveGrenadeFire;
		arrayCallFunc[14] = EquipItem;
		arrayCallFunc[11] = ReceiveAttackResult;
		arrayCallFunc[15] = ReceiveSetPCValue;
		arrayCallFunc[16] = ReceiveBuffUpdate;
		arrayCallFunc[17] = ReceiveNpcInteraction;
		arrayCallFunc[9] = ReceiveCurrentTaros;
		arrayCallFunc[18] = ReceiveCheckTranspotation;
		arrayCallFunc[19] = ReceiveEmote;
		arrayCallFunc[21] = ReceiveNanoTune;
		arrayCallFunc[20] = ReceiveNanoCreate;
		arrayCallFunc[22] = ReceiveCashBuffUpdate;
	}

	public IEnumerator NanoTimeEffect()
	{
		_ = 640;
		_003C_003Ec__CompilerGenerated155 obj = new _003C_003Ec__CompilerGenerated155(0, this);
		return obj;
	}

	public void SetModel(Transform tr)
	{
		SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)tr.gameObject.GetComponent(typeof(SkinnedMeshRenderer));
		if ((bool)skinnedMeshRenderer)
		{
			skinnedMeshRenderer.updateWhenOffscreen = true;
		}
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
	}

	private void SetInputEnable(cnEvent myevent)
	{
		bInputEnable = (bool)myevent[0];
	}

	private void UseRing(EpTrigger trigger)
	{
		if (bRingRace)
		{
			cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_EP_GET_RING
			{
				iRingLID = trigger.serverId
			}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_EP_GET_RING)), iPackID: 318767198);
		}
	}

	private void ReceiveBuffUpdate(cnEvent myevent)
	{
		sP_FE2CL_PC_BUFF_UPDATE update = (sP_FE2CL_PC_BUFF_UPDATE)myevent[0];
		status.UpdateSkillBuff(update);
	}

	private void ReceiveCashBuffUpdate(cnEvent myevent)
	{
		sP_FE2CL_PC_CASH_BUFF_UPDATE update = (sP_FE2CL_PC_CASH_BUFF_UPDATE)myevent[0];
		status.UpdateCashSkillBuff(update);
	}

	private void ReceiveEmote(cnEvent myevent)
	{
		sP_FE2CL_REP_PC_AVATAR_EMOTES_CHAT sP_FE2CL_REP_PC_AVATAR_EMOTES_CHAT2 = (sP_FE2CL_REP_PC_AVATAR_EMOTES_CHAT)myevent[0];
		int iEmoteCode = sP_FE2CL_REP_PC_AVATAR_EMOTES_CHAT2.iEmoteCode;
		ani.AvatarEmote(iEmoteCode);
	}

	public void Damage(cnEvent myevent)
	{
		if (myevent.GetCount() < 3)
		{
			return;
		}
		int num = (int)myevent[0];
		int num2 = (int)myevent[1];
		Transform transform = (Transform)myevent[2];
		if (transform == null)
		{
			return;
		}
		NpcMoveController npcMoveController = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
		if (npcMoveController == null)
		{
			return;
		}
		switch (num)
		{
		case 5:
			CnGuiChat.AddEventString(6, $"The {npcMoveController.pStringTable.m_strName} unleashed a mighty <Corruption> attack.");
			break;
		case 6:
			CnGuiChat.AddEventString(6, $"The {npcMoveController.pStringTable.m_strName} unleashed a mighty <Eruption> attack.");
			break;
		case 3:
			if (npcMoveController.iUseSkill > 0)
			{
				StringTableElement stringTableElement = (StringTableElement)TableContainer.GetTableData(12, 3, npcMoveController.iUseSkill);
				CnGuiChat.AddEventString(6, $"The {npcMoveController.pStringTable.m_strName} attack you with {stringTableElement.m_strName}.");
			}
			break;
		}
		if (status.iCurHP <= 0)
		{
			CnGuiChat.AddEventString(6, $"You have been defeated by {npcMoveController.pStringTable.m_strName}");
		}
		else if (num2 > 0)
		{
			CnGuiChat.AddEventString(6, $"The {npcMoveController.pStringTable.m_strName} wounds you for {num2} points of damage.");
		}
	}

	private void ReceiveNpcInteraction(cnEvent myevent)
	{
		bool flag = (bool)myevent[0];
		sP_CL2FE_REQ_NPC_INTERACTION sP_CL2FE_REQ_NPC_INTERACTION2 = default;
		if (pContactNpc != null)
		{
			NpcMoveController npcMoveController = pContactNpc.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if (npcMoveController.pTable.m_iAiType > 0 && !flag)
			{
				Status status = pContactNpc.GetComponent(typeof(Status)) as Status;
				sP_CL2FE_REQ_NPC_INTERACTION2.bFlag = 0;
				sP_CL2FE_REQ_NPC_INTERACTION2.iNPC_ID = status.iID;
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_NPC_INTERACTION)), 318767224, sP_CL2FE_REQ_NPC_INTERACTION2);
			}
			pContactNpc = null;
		}
		if (!flag)
		{
			return;
		}
		pContactNpc = (Transform)myevent[1];
		if (!(pContactNpc == null))
		{
			NpcMoveController npcMoveController2 = pContactNpc.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if (npcMoveController2 != null && npcMoveController2.pTable.m_iAiType > 0)
			{
				Status status2 = pContactNpc.GetComponent(typeof(Status)) as Status;
				sP_CL2FE_REQ_NPC_INTERACTION2.bFlag = 1;
				sP_CL2FE_REQ_NPC_INTERACTION2.iNPC_ID = status2.iID;
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_NPC_INTERACTION)), 318767224, sP_CL2FE_REQ_NPC_INTERACTION2);
				npcMoveController2.Goto(npcMoveController2.transform.position, 0f);
			}
			else
			{
				pContactNpc = null;
			}
		}
	}

	private void SetInstanceFlag(cnEvent myevent)
	{
		bInsMap = (bool)myevent[0];
		if (myevent.GetCount() > 1)
		{
			iInsMapNum = (int)myevent[1];
		}
		else
		{
			iInsMapNum = 0;
		}
	}

	private void ReceiveAttackResult(cnEvent myevent)
	{
		sAttackResult sAttackResult2 = (sAttackResult)myevent[0];
		SetHP(sAttackResult2.iHP);
		myevent[0] = transform;
	}

	private void ReceiveSetPCValue(cnEvent myevent)
	{
		sP_FE2CL_GM_REP_PC_SET_VALUE sP_FE2CL_GM_REP_PC_SET_VALUE2 = (sP_FE2CL_GM_REP_PC_SET_VALUE)myevent[0];
		switch (sP_FE2CL_GM_REP_PC_SET_VALUE2.iSetValueType)
		{
		case 1:
			SetHP(sP_FE2CL_GM_REP_PC_SET_VALUE2.iSetValue);
			break;
		case 2:
			iBatteryWpn = sP_FE2CL_GM_REP_PC_SET_VALUE2.iSetValue;
			break;
		case 3:
			iBatteryNano = sP_FE2CL_GM_REP_PC_SET_VALUE2.iSetValue;
			break;
		case 4:
			iFusionMatter = sP_FE2CL_GM_REP_PC_SET_VALUE2.iSetValue;
			break;
		case 5:
			iTaros = sP_FE2CL_GM_REP_PC_SET_VALUE2.iSetValue;
			break;
		case 6:
			avatarstatus.CurAttrib.iRunSpeed = sP_FE2CL_GM_REP_PC_SET_VALUE2.iSetValue;
			break;
		case 7:
			avatarstatus.CurAttrib.iJumpHeight = sP_FE2CL_GM_REP_PC_SET_VALUE2.iSetValue * 100;
			break;
		}
	}

	private void ReceiveRocketFire(cnEvent myevent)
	{
		sP_FE2CL_REP_PC_ROCKET_STYLE_FIRE_SUCC sP_FE2CL_REP_PC_ROCKET_STYLE_FIRE_SUCC2 = (sP_FE2CL_REP_PC_ROCKET_STYLE_FIRE_SUCC)myevent[0];
		sWarheadInfo sWarheadInfo2 = new sWarheadInfo();
		sWarheadInfo2.bWpnBoost = iBatteryWpn > 0;
		if (sP_FE2CL_REP_PC_ROCKET_STYLE_FIRE_SUCC2.iSkillID == 0)
		{
			iBatteryWpn = sP_FE2CL_REP_PC_ROCKET_STYLE_FIRE_SUCC2.iBatteryW;
		}
		else
		{
			container.SetCurrentStamina(sP_FE2CL_REP_PC_ROCKET_STYLE_FIRE_SUCC2.iNanoStamina);
		}
		if (sP_FE2CL_REP_PC_ROCKET_STYLE_FIRE_SUCC2.bNanoDeactive != 0)
		{
			avatarstatus.iCurActiveNanoSlot = -1;
			sNanoInfo info = new sNanoInfo
			{
				iNanoID = -1
			};
			container.AddNano(info);
			UpdateAttrib(null);
		}
		sWarheadInfo2.iSkillID = sP_FE2CL_REP_PC_ROCKET_STYLE_FIRE_SUCC2.iSkillID;
		sWarheadInfo2.iType = sP_FE2CL_REP_PC_ROCKET_STYLE_FIRE_SUCC2.Bullet.iID;
		sWarheadInfo2.iID = sP_FE2CL_REP_PC_ROCKET_STYLE_FIRE_SUCC2.iBulletID;
		sWarheadInfo2.bUpdate = true;
		if (sWarheadInfo2.iSkillID == 0)
		{
			CoordUtil.ServerToClient(ref sP_FE2CL_REP_PC_ROCKET_STYLE_FIRE_SUCC2.iX, ref sP_FE2CL_REP_PC_ROCKET_STYLE_FIRE_SUCC2.iY, ref sP_FE2CL_REP_PC_ROCKET_STYLE_FIRE_SUCC2.iZ, ref sWarheadInfo2.kStartPos);
			Transform transform = AvatarUtil.FindObjectByName(base.transform, "Gtag01");
			CoordUtil.ServerToClient(ref sP_FE2CL_REP_PC_ROCKET_STYLE_FIRE_SUCC2.iToX, ref sP_FE2CL_REP_PC_ROCKET_STYLE_FIRE_SUCC2.iToY, ref sP_FE2CL_REP_PC_ROCKET_STYLE_FIRE_SUCC2.iToZ, ref sWarheadInfo2.kToPos);
			if ((bool)transform)
			{
				sWarheadInfo2.kStartPos = transform.position;
				sWarheadInfo2.kToPos.y = sWarheadInfo2.kStartPos.y;
			}
		}
		else
		{
			sWarheadInfo2.kStartPos = base.transform.position;
			sWarheadInfo2.kStartPos.y += 0.8f;
			CoordUtil.ServerToClient(ref sP_FE2CL_REP_PC_ROCKET_STYLE_FIRE_SUCC2.iToX, ref sP_FE2CL_REP_PC_ROCKET_STYLE_FIRE_SUCC2.iToY, ref sP_FE2CL_REP_PC_ROCKET_STYLE_FIRE_SUCC2.iToZ, ref sWarheadInfo2.kToPos);
		}
		sWarheadInfo2.bOther = false;
		cnWarHeadContainer cnWarHeadContainer2 = GetComponent(typeof(cnWarHeadContainer)) as cnWarHeadContainer;
		cnWarHeadContainer2.AddWarHead(sWarheadInfo2);
	}

	private void ReceiveGrenadeFire(cnEvent myevent)
	{
		sP_FE2CL_REP_PC_GRENADE_STYLE_FIRE_SUCC sP_FE2CL_REP_PC_GRENADE_STYLE_FIRE_SUCC2 = (sP_FE2CL_REP_PC_GRENADE_STYLE_FIRE_SUCC)myevent[0];
		sWarheadInfo sWarheadInfo2 = new sWarheadInfo();
		sWarheadInfo2.bWpnBoost = iBatteryWpn > 0;
		if (sP_FE2CL_REP_PC_GRENADE_STYLE_FIRE_SUCC2.iSkillID == 0)
		{
			iBatteryWpn = sP_FE2CL_REP_PC_GRENADE_STYLE_FIRE_SUCC2.iBatteryW;
		}
		else
		{
			container.SetCurrentStamina(sP_FE2CL_REP_PC_GRENADE_STYLE_FIRE_SUCC2.iNanoStamina);
		}
		if (sP_FE2CL_REP_PC_GRENADE_STYLE_FIRE_SUCC2.bNanoDeactive != 0)
		{
			avatarstatus.iCurActiveNanoSlot = -1;
			sNanoInfo info = new sNanoInfo
			{
				iNanoID = -1
			};
			container.AddNano(info);
			UpdateAttrib(null);
		}
		sWarheadInfo2.iSkillID = sP_FE2CL_REP_PC_GRENADE_STYLE_FIRE_SUCC2.iSkillID;
		sWarheadInfo2.iType = sP_FE2CL_REP_PC_GRENADE_STYLE_FIRE_SUCC2.Bullet.iID;
		sWarheadInfo2.iID = sP_FE2CL_REP_PC_GRENADE_STYLE_FIRE_SUCC2.iBulletID;
		sWarheadInfo2.bUpdate = true;
		CoordUtil.ServerToClient(ref sP_FE2CL_REP_PC_GRENADE_STYLE_FIRE_SUCC2.iToX, ref sP_FE2CL_REP_PC_GRENADE_STYLE_FIRE_SUCC2.iToY, ref sP_FE2CL_REP_PC_GRENADE_STYLE_FIRE_SUCC2.iToZ, ref sWarheadInfo2.kToPos);
		sWarheadInfo2.kStartPos = transform.position;
		sWarheadInfo2.kStartPos.y += 0.8f;
		sWarheadInfo2.bOther = false;
		cnWarHeadContainer cnWarHeadContainer2 = GetComponent(typeof(cnWarHeadContainer)) as cnWarHeadContainer;
		cnWarHeadContainer2.AddWarHead(sWarheadInfo2);
	}

	private void ReceiveCurrentHP(cnEvent myevent)
	{
		SetHP((int)myevent[0]);
	}

	private void ReceiveCurrentTaros(cnEvent myevent)
	{
		iTaros = (int)myevent[0];
	}

	private void SetPosition(cnEvent myevent)
	{
		movecontroller.ResetCollisionVariables();
		Vector3 position = (Vector3)myevent[0];
		transform.position = position;
	}

	public void SetHP(int iHP)
	{
		status.iCurHP = iHP;
		printName.SetHP(status.iCurHP);
		if (status.iCurHP <= 0 && !GameFrame.myGameFrame.IsGameMode(eGameMode.Launcher))
		{
			cnFirstUseSysManager.CheckCondition(29);
			cnEvent cnEvent2 = new cnEvent(2, 2);
			cnEvent.SendEvent(cnEvent2);
			int num = (int)cnEvent2[0];
			cnEvent2 = new cnEvent(2, 0);
			cnEvent2[0] = 14;
			cnEvent.SendEvent(cnEvent2);
			cnEvent2 = new cnEvent(2, 4, 0);
			cnEvent2[0] = 14;
			cnEvent2[1] = num;
			cnEvent.SendEvent(cnEvent2);
			ani.AvatarDead();
			if ((bool)container.m_pCurNano)
			{
				container.m_pCurNano.SendMessage("Sad", SendMessageOptions.DontRequireReceiver);
			}
			if (GameCondition.IsEventCondition(eCondition.eC_Combat))
			{
				GameCondition.SetGameCondition(eCondition.eC_Combat, Enable: false);
				cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_COMBAT_END
				{
					iPC_ID = status.iID
				}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_COMBAT_END)), iPackID: 318767156);
			}
		}
	}

	public void UpdateAttrib(cnEvent myevent)
	{
		avatarstatus.UpdateAttribute();
		for (uint num = 0u; num < 3; num++)
		{
			if (iNanoSlot[num] > 0)
			{
				NanoElement nanoElement = (NanoElement)TableContainer.GetTableData(9, 0, iNanoSlot[num]);
				avatarstatus.CurAttrib.iPower += nanoElement.m_iPower;
				avatarstatus.CurAttrib.iAccuracy += nanoElement.m_iAccuracy;
				avatarstatus.CurAttrib.iProtection += nanoElement.m_iProtection;
				avatarstatus.CurAttrib.iDodge += nanoElement.m_iDodge;
				avatarstatus.CurAttrib.iDefenseRat += nanoElement.m_iProtection + nanoElement.m_iDodge;
				SkillElement skillElement = (SkillElement)TableContainer.GetTableData(12, 0, aNanoBank[iNanoSlot[num]].iSkillID);
				if (num == 0)
				{
					GameCondition.SetCoolTimeMax(6, (float)skillElement.m_iCoolTime * 0.1f);
				}
				if (num == 1)
				{
					GameCondition.SetCoolTimeMax(7, (float)skillElement.m_iCoolTime * 0.1f);
				}
				if (num == 2)
				{
					GameCondition.SetCoolTimeMax(8, (float)skillElement.m_iCoolTime * 0.1f);
				}
			}
		}
		int num2 = 1;
		if (localized.LevelExpansion == eLevelExpansion.eNone)
		{
			if (status.iLevel != 0)
			{
				num2 = Mathf.Min(36, status.iLevel);
			}
			myevent = new cnEvent(12, 31);
			cnEvent.SendEvent(myevent);
			cnMissionNode cnMissionNode2 = (cnMissionNode)myevent[0];
			if (cnMissionNode2 != null)
			{
				num2++;
			}
			if (status.iLevel != 0)
			{
				num2 = Mathf.Min(36, num2);
			}
			if (cntutorialscript.bTutorial)
			{
				num2 = 1;
			}
			AvatarGrowElement avatarGrowElement = (AvatarGrowElement)TableContainer.GetTableData(1, 1, num2);
			iMaxFusionMatter = avatarGrowElement.m_iReqBlob_NanoCreate;
		}
		else
		{
			if (status.iLevel != 0)
			{
				num2 = Mathf.Min(120, status.iLevel);
			}
			if (cntutorialscript.bTutorial)
			{
				num2 = 1;
			}
			AvatarGrowElement avatarGrowElement2 = (AvatarGrowElement)TableContainer.GetTableData(1, 1, num2);
			iMaxFusionMatter = avatarGrowElement2.m_iBonusFM;
		}
		cnAvatarAttack cnAvatarAttack2 = GetComponent(typeof(cnAvatarAttack)) as cnAvatarAttack;
		cnAvatarAttack2.EquipItems();
		ani.ChangeAniSpeed();
	}

	private void ReceiveNanoEquip(cnEvent myevent)
	{
		sP_FE2CL_REP_NANO_EQUIP_SUCC sP_FE2CL_REP_NANO_EQUIP_SUCC2 = (sP_FE2CL_REP_NANO_EQUIP_SUCC)myevent[0];
		iNanoSlot[sP_FE2CL_REP_NANO_EQUIP_SUCC2.iNanoSlotNum] = sP_FE2CL_REP_NANO_EQUIP_SUCC2.iNanoID;
		if (sP_FE2CL_REP_NANO_EQUIP_SUCC2.bNanoDeactive == 1)
		{
			avatarstatus.iCurActiveNanoSlot = -1;
			sNanoInfo info = new sNanoInfo
			{
				iNanoID = -1
			};
			container.AddNano(info);
		}
		UpdateAttrib(myevent);
	}

	private void ReceiveAttackSucc(cnEvent myevent)
	{
		sP_FE2CL_PC_ATTACK_NPCs_SUCC sP_FE2CL_PC_ATTACK_NPCs_SUCC2 = (sP_FE2CL_PC_ATTACK_NPCs_SUCC)myevent[0];
		iBatteryWpn = sP_FE2CL_PC_ATTACK_NPCs_SUCC2.iBatteryW;
		myevent[0] = transform;
	}

	private void ReceiveNanoUnEquip(cnEvent myevent)
	{
		sP_FE2CL_REP_NANO_UNEQUIP_SUCC sP_FE2CL_REP_NANO_UNEQUIP_SUCC2 = (sP_FE2CL_REP_NANO_UNEQUIP_SUCC)myevent[0];
		iNanoSlot[sP_FE2CL_REP_NANO_UNEQUIP_SUCC2.iNanoSlotNum] = 0;
		if (sP_FE2CL_REP_NANO_UNEQUIP_SUCC2.bNanoDeactive != 0)
		{
			avatarstatus.iCurActiveNanoSlot = -1;
			sNanoInfo info = new sNanoInfo
			{
				iNanoID = -1
			};
			container.AddNano(info);
		}
		UpdateAttrib(myevent);
	}

	private void ReceiveNanoActive(cnEvent myevent)
	{
		int num = 0;
		sP_FE2CL_REP_NANO_ACTIVE_SUCC sP_FE2CL_REP_NANO_ACTIVE_SUCC2 = (sP_FE2CL_REP_NANO_ACTIVE_SUCC)myevent[0];
		if (sP_FE2CL_REP_NANO_ACTIVE_SUCC2.iActiveNanoSlotNum < 0)
		{
			num = -1;
			avatarstatus.iCurActiveNanoSlot = sP_FE2CL_REP_NANO_ACTIVE_SUCC2.iActiveNanoSlotNum;
		}
		else
		{
			avatarstatus.iCurActiveNanoSlot = sP_FE2CL_REP_NANO_ACTIVE_SUCC2.iActiveNanoSlotNum;
			num = iNanoSlot[sP_FE2CL_REP_NANO_ACTIVE_SUCC2.iActiveNanoSlotNum];
			UpdateAttrib(myevent);
		}
		sNanoInfo info = new sNanoInfo
		{
			iNanoID = num
		};
		if (num >= 0)
		{
			info.iNanoSkillID = aNanoBank[info.iNanoID].iSkillID;
			info.iNanoStamina = aNanoBank[info.iNanoID].iStamina;
		}
		container.AddNano(info);
		if (info.iNanoID > 0)
		{
			container.SetPassiveSkill(sP_FE2CL_REP_NANO_ACTIVE_SUCC2.eCSTB___Add != 0);
		}
	}

	private void ReceiveNanoStaminaChange(cnEvent myevent)
	{
		sP_FE2CL_REP_CHARGE_NANO_STAMINA sP_FE2CL_REP_CHARGE_NANO_STAMINA2 = (sP_FE2CL_REP_CHARGE_NANO_STAMINA)myevent[0];
		iBatteryNano = sP_FE2CL_REP_CHARGE_NANO_STAMINA2.iBatteryN;
		aNanoBank[sP_FE2CL_REP_CHARGE_NANO_STAMINA2.iNanoID].iStamina = sP_FE2CL_REP_CHARGE_NANO_STAMINA2.iNanoStamina;
		SoundUtil.Playsound("Nano_Potion");
		container.SetCurrentStamina(sP_FE2CL_REP_CHARGE_NANO_STAMINA2.iNanoID, sP_FE2CL_REP_CHARGE_NANO_STAMINA2.iNanoStamina);
	}

	private void ReceiveRegenSucc(cnEvent myevent)
	{
		sP_FE2CL_REP_PC_REGEN_SUCC sP_FE2CL_REP_PC_REGEN_SUCC2 = (sP_FE2CL_REP_PC_REGEN_SUCC)myevent[0];
		bPhoenixSkill = false;
		Vector3 kVec = default;
		CoordUtil.ServerToClient(ref sP_FE2CL_REP_PC_REGEN_SUCC2.PCRegenData.iX, ref sP_FE2CL_REP_PC_REGEN_SUCC2.PCRegenData.iY, ref sP_FE2CL_REP_PC_REGEN_SUCC2.PCRegenData.iZ, ref kVec);
		DongLoader.LoadPosition(kVec);
		transform.position = kVec;
		avatarstatus.iCurActiveNanoSlot = sP_FE2CL_REP_PC_REGEN_SUCC2.PCRegenData.iActiveNanoSlotNum;
		if (sP_FE2CL_REP_PC_REGEN_SUCC2.PCRegenData.iActiveNanoSlotNum == -1)
		{
			sNanoInfo info = new sNanoInfo
			{
				iNanoID = -1
			};
			container.AddNano(info);
		}
		for (int i = 0; (long)i < 3L; i++)
		{
			aNanoBank[iNanoSlot[i]].iStamina = sP_FE2CL_REP_PC_REGEN_SUCC2.PCRegenData.Nanos[i].iStamina;
		}
		if ((bool)container.m_pCurNano)
		{
			container.m_pCurNano.SendMessage("Happy", SendMessageOptions.DontRequireReceiver);
		}
		status.iCurHP = sP_FE2CL_REP_PC_REGEN_SUCC2.PCRegenData.iHP;
		movecontroller.Jump(0f);
		if (localized.deadPenalty == eDeathPenalty.eUse)
		{
			iFusionMatter = sP_FE2CL_REP_PC_REGEN_SUCC2.iFusionMatter;
		}
	}

	private void ReceivePcTick(cnEvent myevent)
	{
		sP_FE2CL_REP_PC_TICK tick = (sP_FE2CL_REP_PC_TICK)myevent[0];
		PCTick(tick);
	}

	public void PCTick(sP_FE2CL_REP_PC_TICK tick)
	{
		SetHP(tick.iHP);
		iBatteryNano = tick.iBatteryN;
		for (int i = 0; (long)i < 3L; i++)
		{
			aNanoBank[iNanoSlot[i]].iStamina = tick.aNano[i].iStamina;
		}
		if (avatarstatus.iCurActiveNanoSlot >= 0)
		{
			if (tick.aNano[avatarstatus.iCurActiveNanoSlot].iStamina > 0)
			{
				container.SetCurrentStamina(tick.aNano[avatarstatus.iCurActiveNanoSlot].iStamina);
				return;
			}
			avatarstatus.iCurActiveNanoSlot = -1;
			sNanoInfo info = new sNanoInfo
			{
				iNanoID = 0
			};
			container.AddNano(info);
		}
	}

	private void SwitchOn(EpTrigger trigger)
	{
		cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_IM_CHANGE_SWITCH_STATUS
		{
			iSwitchLID = trigger.serverId
		}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_IM_CHANGE_SWITCH_STATUS)), iPackID: 318767199);
	}

	public void UseEp(EpTrigger trigger)
	{
		switch (trigger.triggerType)
		{
		case EpTrigger.TriggerType.Zipline:
			movecontroller.StartEP(trigger);
			break;
		case EpTrigger.TriggerType.Launcher:
		{
			cnEvent sendevent = new cnEvent(2, 0);
			cnEvent.SendEvent(sendevent, 13);
			sendevent = new cnEvent(2, 3, 0);
			cnEvent.SendEvent(sendevent, (EpLauncherTrigger)trigger);
			break;
		}
		}
	}

	public void SetLoadData(sPCLoadData2CL data)
	{
		avatarstatus.SetLoadData(data);
		iTaros = data.iCandy;
		iFusionMatter = data.iFusionMatter;
		iBatteryWpn = data.iBatteryW;
		iBatteryNano = data.iBatteryN;
		iChangeGuideCount = data.iMentorCount;
		iGuide = data.iMentor;
		iWarpLocationFlag = data.iWarpLocationFlag;
		iUserLevel = data.iUserLevel;
		if (iFatigureLevel != data.iFatigue_Level && data.iFatigue_Level == 2)
		{
			cnGUINanocom.SendMessageBox(gameObject, 730, "Warning: your NanoCom is low on energy. You will begin to collect less Fusion Matter and fewer Taros. Take d break from playing to recharge your NanoCom.", 9, (object)null, "", "", (string[])null);
		}
		if (iFatigureValue > 0 && data.iFatigue == 0)
		{
			cnGUINanocom.SendMessageBox(gameObject, 730, "Warning: your NanoCom is about to lose its charge. You will no longer be able to collect Fusion Matter and Taros. Take abreak from playing to recharge your NanoCom.", 9, (object)null, "", "", (string[])null);
		}
		iFatigureLevel = data.iFatigue_Level;
		iFatigureValue = data.iFatigue;
		if (iFatigureLevel == 2)
		{
			cnFirstUseSysManager.CheckCondition(13);
		}
		iFirstUseFlag1 = data.iFirstUseFlag1;
		iFirstUseFlag2 = data.iFirstUseFlag2;
		cnFirstUseSysManager.iFirstUseFlag1 = iFirstUseFlag1;
		cnFirstUseSysManager.iFirstUseFlag2 = iFirstUseFlag2;
		for (int i = 0; (long)i < 2L; i++)
		{
			aWyvernLocationFlag[i] = data.aWyvernLocationFlag[i];
		}
		for (int j = 0; (long)j < 3L; j++)
		{
			iNanoSlot[j] = data.aNanoSlots[j];
		}
		for (int k = 0; (long)k < 37L; k++)
		{
			ref sNano reference = ref aNanoBank[k];
			reference = data.aNanoBank[k];
		}
		Status status = GetComponent(typeof(Status)) as Status;
		status.iSkillconditionBitFlag = data.iConditionBitFlag;
		if (data.iActiveNanoSlotNum >= 0)
		{
			sNanoInfo info = default;
			info.iNanoID = iNanoSlot[data.iActiveNanoSlotNum];
			info.iNanoStamina = aNanoBank[info.iNanoID].iStamina;
			info.iNanoSkillID = aNanoBank[info.iNanoID].iSkillID;
			container.AddNano(info);
			container.SetPassiveSkill(data.eCSTB___Add != 0);
		}
		SetHP(data.iHP);
		UpdateAttrib(null);
		attack.ChangeWpn();
		Transform transform = base.transform.Find("shadow");
		ActorShadowCaster actorShadowCaster = null;
		if (transform != null)
		{
			actorShadowCaster = base.transform.Find("shadow").GetComponent(typeof(ActorShadowCaster)) as ActorShadowCaster;
			if ((bool)actorShadowCaster)
			{
				actorShadowCaster.overhit = attack.CheckHit;
			}
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (!GameFrame.IsReadyForPlay())
		{
			return;
		}
		int num = 0;
		if (bInputEnable && !cnSystemMessageManager.IsSysPopUp() && status.iCurHP > 0 && status.iTimeBuffCondition != 6 && status.iTimeBuffCondition != 5 && movecontroller.MoveTYPE == cnAvatarStatus.MoveType.None && !cntutorialscript.IsLock(cntutorialscript.eLock.NanoActive) && (localized.MacroChat != eMacroChat.eUse || !Input.GetKey(localized.MacroChatKey)))
		{
			if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Nano1))
			{
				num = 1;
				if (ani.iVehicle > 0)
				{
					num = 0;
					SoundUtil.Playsound("Nano_FailSummon");
				}
			}
			if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Nano2))
			{
				num = 2;
				if (ani.iVehicle > 0)
				{
					num = 0;
					SoundUtil.Playsound("Nano_FailSummon");
				}
			}
			if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Nano3))
			{
				num = 3;
				if (ani.iVehicle > 0)
				{
					num = 0;
					SoundUtil.Playsound("Nano_FailSummon");
				}
			}
		}
		byte attributes = MapAttributeTable.GetAttributes(transform.position);
		bool bFlag = false;
		bool bFlag2 = false;
		float height = MapAttributeTable.GetHeight(transform.position);
		bool flag = ani.bWater | (Mathf.Abs(transform.position.y - height) < 0.5f);
		if ((attributes & 8) != 0 && attributes < 64 && flag)
		{
			bFlag = (byte)(1u & ((ani.iVehicle == 0) ? 1u : 0u)) != 0;
		}
		if ((attributes & 0x10) != 0 && attributes < 64 && flag)
		{
			bFlag2 = (byte)(1u & ((ani.iVehicle == 0) ? 1u : 0u)) != 0;
		}
		EnterHealArea(bFlag2);
		EnterPoisonArea(bFlag);
		if (num > 0 && !GameCondition.IsCoolTime(9))
		{
			bool flag2 = false;
			sP_CL2FE_REQ_NANO_ACTIVE sP_CL2FE_REQ_NANO_ACTIVE2 = default;
			if (avatarstatus.iCurActiveNanoSlot != num - 1)
			{
				sP_CL2FE_REQ_NANO_ACTIVE2.iNanoSlotNum = (short)(num - 1);
				if (iNanoSlot[sP_CL2FE_REQ_NANO_ACTIVE2.iNanoSlotNum] > 0)
				{
					int num2 = iNanoSlot[sP_CL2FE_REQ_NANO_ACTIVE2.iNanoSlotNum];
					int num3 = 0;
					int num4 = 0;
					int iStamina = aNanoBank[num2].iStamina;
					NanoElement nanoElement = (NanoElement)TableContainer.GetTableData(9, 0, num2);
					num3 = nanoElement.m_iNanoBattery1;
					if (num3 > 0 && (float)iStamina / (float)num3 > 0.2f)
					{
						flag2 = true;
					}
					else
					{
						SoundUtil.PlayUISoundAtPoint("ui sound/Nano_FailSummon.wav", Camera.main.transform.position + Camera.main.transform.forward, "SFXSound", loop: false, cnOption.soundOption.GetSFXVolume() * 0.7f);
					}
				}
			}
			else
			{
				sP_CL2FE_REQ_NANO_ACTIVE2.iNanoSlotNum = -1;
				if (avatarstatus.iCurActiveNanoSlot >= 0)
				{
					flag2 = true;
					Logger.Log("nano deactive");
				}
			}
			if (flag2)
			{
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_NANO_ACTIVE)), 318767119, sP_CL2FE_REQ_NANO_ACTIVE2);
				GameCondition.SetUpdateCoolTime(9);
			}
		}
		if (bRingRace && fRaceLimitTime < Time.time - fStartTime && bInputEnable)
		{
			cnEvent cnEvent2 = new cnEvent(2, 2);
			cnEvent.SendEvent(cnEvent2);
			int num5 = (int)cnEvent2[0];
			if (num5 == 5 || cnEvent2.GetCount() > 1)
			{
				cnEvent cnEvent3 = new cnEvent(2, 0);
				cnEvent3[0] = 16;
				cnEvent.SendEvent(cnEvent3);
				cnEvent3 = new cnEvent(2, 4, 0);
				cnEvent3[0] = 16;
				cnEvent3[1] = cnRaceMode.Type.FailEcom;
				cnEvent3[2] = null;
				cnEvent.SendEvent(cnEvent3);
			}
		}
	}

	private void EnterPoisonArea(bool bFlag)
	{
		if (bFlag != bPoisionArea && Time.time - m_fPoisionTimer > m_fMinimumCheckTimer)
		{
			m_fPoisionTimer = Time.time;
			sP_CL2FE_DOT_DAMAGE_ONOFF sP_CL2FE_DOT_DAMAGE_ONOFF2 = default;
			bPoisionArea = bFlag;
			if (bPoisionArea)
			{
				sP_CL2FE_DOT_DAMAGE_ONOFF2.iFlag = 1;
			}
			else
			{
				sP_CL2FE_DOT_DAMAGE_ONOFF2.iFlag = 0;
			}
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_DOT_DAMAGE_ONOFF)), 318767177, sP_CL2FE_DOT_DAMAGE_ONOFF2);
		}
	}

	private void EnterHealArea(bool bFlag)
	{
		if (bFlag != bHealArea && Time.time - m_fHealTimer > m_fMinimumCheckTimer)
		{
			m_fHealTimer = Time.time;
			sP_CL2FE_DOT_HEAL_ONOFF sP_CL2FE_DOT_HEAL_ONOFF2 = default;
			bHealArea = bFlag;
			if (bHealArea)
			{
				sP_CL2FE_DOT_HEAL_ONOFF2.iFlag = 1;
			}
			else
			{
				sP_CL2FE_DOT_HEAL_ONOFF2.iFlag = 0;
			}
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_DOT_HEAL_ONOFF)), 318767225, sP_CL2FE_DOT_HEAL_ONOFF2);
		}
	}

	private void EquipItem(cnEvent myevent)
	{
		cnAvatarStatus cnAvatarStatus2 = GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		if (cnAvatarStatus2 != null)
		{
			cnAvatarStatus2.EquipItem((int)myevent[0], (sItemBase)myevent[1]);
		}
		UpdateAttrib(null);
		if ((int)myevent[0] == 0)
		{
			if ((bool)ani)
			{
				ani.ChangeWpn(0);
			}
			attack.ChangeWpn();
		}
	}

	private void ReceiveCheckTranspotation(cnEvent myevent)
	{
		Transform transform = (Transform)myevent[0];
		if (transform == null)
		{
			return;
		}
		TransportationTableScript transportationTableScript = (TransportationTableScript)TableContainer.GetTable(14);
		myevent[0] = -1;
		NpcMoveController npcMoveController = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
		if (npcMoveController.pTable.m_iNpcType == 16)
		{
			TransportLocationElement[] pBroomstickLocation = transportationTableScript.m_pBroomstickLocation;
			int num = pBroomstickLocation.Length;
			for (int i = 0; i < num; i++)
			{
				TransportLocationElement transportLocationElement = pBroomstickLocation[i];
				if (transportLocationElement.m_iNPCID != npcMoveController.pTable.m_iNpcNumber)
				{
					continue;
				}
				if (transportLocationElement.m_iLocationID != 0 && transportLocationElement.m_iLocationID > 63)
				{
					if ((aWyvernLocationFlag[1] & (1L << transportLocationElement.m_iLocationID - 64)) != 0L)
					{
						myevent[0] = 0;
					}
					else
					{
						myevent[0] = transportLocationElement.m_iLocationID;
					}
				}
				else if (transportLocationElement.m_iLocationID != 0)
				{
					if ((aWyvernLocationFlag[0] & (1L << transportLocationElement.m_iLocationID - 1)) != 0L)
					{
						myevent[0] = 0;
					}
					else
					{
						myevent[0] = transportLocationElement.m_iLocationID;
					}
				}
			}
			return;
		}
		TransportLocationElement[] pTransportationWarpLocation = transportationTableScript.m_pTransportationWarpLocation;
		int num2 = pTransportationWarpLocation.Length;
		for (int j = 0; j < num2; j++)
		{
			TransportLocationElement transportLocationElement2 = pTransportationWarpLocation[j];
			if (transportLocationElement2.m_iNPCID == npcMoveController.pTable.m_iNpcNumber && transportLocationElement2.m_iLocationID != 0)
			{
				if ((iWarpLocationFlag & (1 << transportLocationElement2.m_iLocationID - 1)) != 0)
				{
					myevent[0] = 0;
				}
				else
				{
					myevent[0] = transportLocationElement2.m_iLocationID;
				}
			}
		}
	}

	private void ReceiveNanoCreate(cnEvent myevent)
	{
		sP_FE2CL_REP_PC_NANO_CREATE_SUCC sP_FE2CL_REP_PC_NANO_CREATE_SUCC2 = (sP_FE2CL_REP_PC_NANO_CREATE_SUCC)myevent[0];
		iFusionMatter = sP_FE2CL_REP_PC_NANO_CREATE_SUCC2.iPC_FusionMatter;
		ref sNano reference = ref aNanoBank[sP_FE2CL_REP_PC_NANO_CREATE_SUCC2.Nano.iID];
		reference = sP_FE2CL_REP_PC_NANO_CREATE_SUCC2.Nano;
		Status status = GetComponent(typeof(Status)) as Status;
		status.iLevel = sP_FE2CL_REP_PC_NANO_CREATE_SUCC2.iPC_Level;
		if (localized.LevelExpansion == eLevelExpansion.eNone)
		{
			cnEvent cnEvent2 = new cnEvent(1, 1);
			cnEvent2[0] = TableContainer.TableObject.AvatarTable;
			cnEvent2[1] = AvatarTableScript.Type.Grow;
			if (status.iLevel == 0)
			{
				cnEvent2[2] = Mathf.Min(36, status.iLevel + 1);
			}
			else
			{
				cnEvent2[2] = Mathf.Min(36, status.iLevel);
			}
			if (cntutorialscript.bTutorial)
			{
				cnEvent2[2] = 1;
			}
			cnEvent.SendEvent(cnEvent2);
			AvatarGrowElement avatarGrowElement = (AvatarGrowElement)cnEvent2[0];
			iMaxFusionMatter = avatarGrowElement.m_iReqBlob_NanoCreate;
		}
	}

	private void ReceiveNanoTune(cnEvent myevent)
	{
		sP_FE2CL_REP_NANO_TUNE_SUCC sP_FE2CL_REP_NANO_TUNE_SUCC2 = (sP_FE2CL_REP_NANO_TUNE_SUCC)myevent[0];
		iFusionMatter = sP_FE2CL_REP_NANO_TUNE_SUCC2.iPC_FusionMatter;
		aNanoBank[sP_FE2CL_REP_NANO_TUNE_SUCC2.iNanoID].iSkillID = sP_FE2CL_REP_NANO_TUNE_SUCC2.iSkillID;
		SkillElement skillElement = (SkillElement)TableContainer.GetTableData(12, 0, sP_FE2CL_REP_NANO_TUNE_SUCC2.iSkillID);
		if (skillElement.m_iBatteryDrainType == 2)
		{
			cnFirstUseSysManager.CheckCondition(14);
		}
		cnEvent cnEvent2 = new cnEvent(5, 16, 2);
		cnEvent2[0] = 1;
		cnEvent2[1] = 0;
		for (int i = 0; (long)i < 10L; i++)
		{
			if (sP_FE2CL_REP_NANO_TUNE_SUCC2.aiItemSlotNum[i] != -1)
			{
				cnEvent2[2] = sP_FE2CL_REP_NANO_TUNE_SUCC2.aiItemSlotNum[i];
				cnEvent2[3] = sP_FE2CL_REP_NANO_TUNE_SUCC2.aItem[i];
				cnEvent.SendEvent(cnEvent2);
			}
		}
	}
}

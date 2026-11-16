using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;

public class cnVirtualServer : MonoBehaviour
{
	private const float g_fStyleMod_Tie = 1f;

	private const float g_fStyleMod_WinDefender = 0.5f;

	private const float g_fStyleMod_WinAttacker = 1.5f;

	private float[,] g_afStyleEffect = new float[4, 4]
	{
		{ 1f, 0.5f, 0.5f, 0.5f },
		{ 1.5f, 1f, 0.5f, 1.5f },
		{ 1.5f, 1.5f, 1f, 0.5f },
		{ 1.5f, 0.5f, 1.5f, 1f }
	};

	public bool bVirtualServer;

	private float fTimer;

	private int iDotFlag;

	private float fDotTimer;

	private bool bCombatMode;

	private float GetStyleEffect(int iAttackerStyle, int pDefenderStyle)
	{
		return g_afStyleEffect[iAttackerStyle + 1, pDefenderStyle + 1];
	}

	private void Start()
	{
		fTimer = Time.time;
	}

	public void SetVSvrFlag(bool bFlag)
	{
		bVirtualServer = bFlag;
		fTimer = Time.time;
	}

	private void Update()
	{
		if (!bVirtualServer || !DongLoader.IsReadyForPlay())
		{
			return;
		}
		if (Time.time - fTimer > 5f && !bCombatMode)
		{
			Transform player = UserContainer.GetPlayer();
			cnOwnAvatarStatus cnOwnAvatarStatus2 = player.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			Status status = player.GetComponent(typeof(Status)) as Status;
			sP_FE2CL_REP_PC_TICK sP_FE2CL_REP_PC_TICK2 = new sP_FE2CL_REP_PC_TICK
			{
				iHP = Mathf.Min(status.iMaxHP, status.iCurHP + 200),
				iBatteryN = 0,
				aNano = new sNano[3]
			};
			for (int i = 0; (long)i < 3L; i++)
			{
				sP_FE2CL_REP_PC_TICK2.aNano[i].iStamina = 200;
			}
			SendPacket(Marshal.SizeOf(typeof(sP_FE2CL_REP_PC_TICK)), 822083635, sP_FE2CL_REP_PC_TICK2);
			fTimer = Time.time;
		}
		if (iDotFlag == 1 && Time.time - fDotTimer > 2f)
		{
			Transform player2 = UserContainer.GetPlayer();
			cnOwnAvatarStatus cnOwnAvatarStatus3 = player2.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			Status status2 = player2.GetComponent(typeof(Status)) as Status;
			NanoContainer nanoContainer = player2.GetComponent(typeof(NanoContainer)) as NanoContainer;
			sP_FE2CL_CHAR_TIME_BUFF_TIME_TICK sP_FE2CL_CHAR_TIME_BUFF_TIME_TICK2 = new sP_FE2CL_CHAR_TIME_BUFF_TIME_TICK
			{
				iTB_ID = 17,
				iID = status2.iID,
				eCT = 1
			};
			sSkillResult_DotDamage sSkillResult_DotDamage2 = default;
			sSkillResult_DotDamage2.eCT = 1;
			sSkillResult_DotDamage2.bProtected = 0;
			sSkillResult_DotDamage2.bNanoDeactive = 0;
			sSkillResult_DotDamage2.iConditionBitFlag = 0;
			int num = Mathf.Max(100, status2.iCurHP - 100);
			sSkillResult_DotDamage2.iDamage = status2.iCurHP - num;
			sSkillResult_DotDamage2.iHP = num;
			sSkillResult_DotDamage2.iID = status2.iID;
			sSkillResult_DotDamage2.iStamina = (short)nanoContainer.m_iStamina;
			sSkillResult_DotDamage2.iConditionBitFlag = 65536;
			fDotTimer = Time.time;
			csSocketData csSocketData2 = new csSocketData();
			csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_FE2CL_CHAR_TIME_BUFF_TIME_TICK)) + Marshal.SizeOf(typeof(sSkillResult_DotDamage)), 822083711);
			csSocketData2.SetStruct(sP_FE2CL_CHAR_TIME_BUFF_TIME_TICK2, 0);
			csSocketData2.SetStruct(sSkillResult_DotDamage2, Marshal.SizeOf(typeof(sP_FE2CL_CHAR_TIME_BUFF_TIME_TICK)));
			cnEvent cnEvent2 = new cnEvent(2, 5);
			cnEvent2[0] = csSocketData2;
			cnEvent.SendEvent(cnEvent2);
		}
	}

	private void SendPacket(int iSize, int iPackID, object Packet)
	{
		csSocketData csSocketData2 = new csSocketData();
		csSocketData2.InitPacket(iSize, iPackID);
		csSocketData2.SetStruct(Packet, 0);
		cnEvent cnEvent2 = new cnEvent(2, 5);
		cnEvent2[0] = csSocketData2;
		cnEvent.SendEvent(cnEvent2);
	}

	private void SendProcessPacket(csSocketData data)
	{
		cnEvent cnEvent2 = new cnEvent(2, 4, 12);
		cnEvent2[0] = 5;
		cnEvent2[1] = data;
		cnEvent.SendEvent(cnEvent2);
	}

	private void SendTutorialEvent(int iType)
	{
		cnEvent cnEvent2 = new cnEvent(2, 4, 11);
		cnEvent2[0] = 5;
		cnEvent2[1] = iType;
		cnEvent.SendEvent(cnEvent2);
	}

	private void SendReward()
	{
		Transform player = UserContainer.GetPlayer();
		SendTutorialEvent(5);
		cnOwnAvatarStatus cnOwnAvatarStatus2 = player.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		cnEvent cnEvent2 = new cnEvent(12, 0);
		cnEvent.SendEvent(cnEvent2);
		ArrayList arrayList = (ArrayList)cnEvent2[0];
		sP_FE2CL_REP_REWARD_ITEM sP_FE2CL_REP_REWARD_ITEM2 = new sP_FE2CL_REP_REWARD_ITEM
		{
			m_iCandy = cnOwnAvatarStatus2.iTaros,
			m_iFusionMatter = cnOwnAvatarStatus2.iFusionMatter + 30,
			m_iBatteryN = cnOwnAvatarStatus2.iBatteryNano,
			m_iBatteryW = cnOwnAvatarStatus2.iBatteryWpn
		};
		bool flag = false;
		if (arrayList.Count > 0)
		{
			foreach (cnMissionNode item in arrayList)
			{
				MissionElement me = item.GetMe();
				if (null != me && me.m_iHMissionID == 1)
				{
					flag = true;
				}
			}
		}
		if (!flag)
		{
			sP_FE2CL_REP_REWARD_ITEM2.iItemCnt = 0;
			SendPacket(Marshal.SizeOf(typeof(sP_FE2CL_REP_REWARD_ITEM)), 822083708, sP_FE2CL_REP_REWARD_ITEM2);
			return;
		}
		sP_FE2CL_REP_REWARD_ITEM2.iItemCnt = 1;
		sItemReward sItemReward2 = default;
		sItemReward2.eIL = 2;
		sItemReward2.iSlotNum = 1;
		sItemReward2.sItem = default;
		sItemReward2.sItem.iType = 8;
		sItemReward2.sItem.iID = 537;
		sItemReward2.sItem.iOpt = 1;
		csSocketData csSocketData2 = new csSocketData();
		csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_FE2CL_REP_REWARD_ITEM)) + Marshal.SizeOf(typeof(sItemReward)), 822083708);
		csSocketData2.SetStruct(sP_FE2CL_REP_REWARD_ITEM2, 0);
		csSocketData2.SetStruct(sItemReward2, Marshal.SizeOf(typeof(sP_FE2CL_REP_REWARD_ITEM)));
		cnEvent cnEvent3 = new cnEvent(2, 5);
		cnEvent3[0] = csSocketData2;
		cnEvent.SendEvent(cnEvent3);
	}

	public void ReceivePacket(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		switch (csSocketData2.GetPacketType())
		{
		case 318767177u:
		{
			iDotFlag = csSocketData2.GetStructT<sP_CL2FE_DOT_DAMAGE_ONOFF>(0).iFlag;
			fDotTimer = Time.time;
			Transform player10 = UserContainer.GetPlayer();
			Status status10 = player10.GetComponent(typeof(Status)) as Status;
			sP_FE2CL_PC_BUFF_UPDATE sP_FE2CL_PC_BUFF_UPDATE2 = default;
			if (iDotFlag == 1)
			{
				sP_FE2CL_PC_BUFF_UPDATE2.eTBU = 1;
				sP_FE2CL_PC_BUFF_UPDATE2.iConditionBitFlag = 65536;
			}
			else
			{
				sP_FE2CL_PC_BUFF_UPDATE2.eTBU = 2;
				sP_FE2CL_PC_BUFF_UPDATE2.iConditionBitFlag = 0;
			}
			sP_FE2CL_PC_BUFF_UPDATE2.eTBT = 0;
			sP_FE2CL_PC_BUFF_UPDATE2.eCSTB = 17;
			sP_FE2CL_PC_BUFF_UPDATE2.TimeBuff = default;
			sP_FE2CL_PC_BUFF_UPDATE2.TimeBuff.iTimeLimit = 2uL;
			sP_FE2CL_PC_BUFF_UPDATE2.TimeBuff.iValue = 0;
			SendPacket(Marshal.SizeOf(typeof(sP_FE2CL_PC_BUFF_UPDATE)), 822083807, sP_FE2CL_PC_BUFF_UPDATE2);
			break;
		}
		case 318767155u:
			bCombatMode = true;
			break;
		case 318767156u:
			bCombatMode = false;
			break;
		case 318767107u:
			SendTutorialEvent(1);
			break;
		case 318767108u:
			SendTutorialEvent(1);
			break;
		case 318767109u:
			SendTutorialEvent(3);
			break;
		case 318767121u:
		{
			Transform player5 = UserContainer.GetPlayer();
			cnOwnAvatarStatus cnOwnAvatarStatus6 = player5.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			NanoContainer nanoContainer3 = player5.GetComponent(typeof(NanoContainer)) as NanoContainer;
			Status status3 = player5.GetComponent(typeof(Status)) as Status;
			sP_CL2FE_REQ_NANO_SKILL_USE structT5 = csSocketData2.GetStructT<sP_CL2FE_REQ_NANO_SKILL_USE>(0);
			sP_FE2CL_NANO_SKILL_USE_SUCC sP_FE2CL_NANO_SKILL_USE_SUCC2 = new sP_FE2CL_NANO_SKILL_USE_SUCC
			{
				iPC_ID = status3.iID,
				iBulletID = structT5.iBulletID
			};
			int iNanoSkill = nanoContainer3.m_iNanoSkill;
			sP_FE2CL_NANO_SKILL_USE_SUCC2.iSkillID = (short)iNanoSkill;
			if (iNanoSkill > 0)
			{
				SkillElement skillElement = (SkillElement)TableContainer.GetTableData(12, 0, iNanoSkill);
				sP_FE2CL_NANO_SKILL_USE_SUCC2.eST = skillElement.m_iSkillType;
			}
			else
			{
				sP_FE2CL_NANO_SKILL_USE_SUCC2.eST = 1;
			}
			sP_FE2CL_NANO_SKILL_USE_SUCC2.iTargetCnt = structT5.iTargetCnt;
			sP_FE2CL_NANO_SKILL_USE_SUCC2.iArg1 = structT5.iArg1;
			sP_FE2CL_NANO_SKILL_USE_SUCC2.iArg2 = structT5.iArg2;
			sP_FE2CL_NANO_SKILL_USE_SUCC2.iArg3 = structT5.iArg3;
			sP_FE2CL_NANO_SKILL_USE_SUCC2.iNanoID = (short)nanoContainer3.m_iNanoID;
			if (nanoContainer3.m_pCurNano != null)
			{
				Status status4 = nanoContainer3.m_pCurNano.GetComponent(typeof(Status)) as Status;
				sP_FE2CL_NANO_SKILL_USE_SUCC2.iNanoStamina = (short)(status4.iCurHP - 20);
				if (sP_FE2CL_NANO_SKILL_USE_SUCC2.iNanoStamina < 50)
				{
					sP_FE2CL_NANO_SKILL_USE_SUCC2.iNanoStamina = 50;
				}
			}
			if (sP_FE2CL_NANO_SKILL_USE_SUCC2.eST == 8)
			{
				csSocketData csSocketData3 = new csSocketData();
				csSocketData3.InitPacket(Marshal.SizeOf(typeof(sP_FE2CL_NANO_SKILL_USE_SUCC)) + Marshal.SizeOf(typeof(sSkillResult_Damage_N_Debuff)) * structT5.iTargetCnt, 822083627);
				csSocketData3.SetStruct(sP_FE2CL_NANO_SKILL_USE_SUCC2, 0);
				for (int i = 0; i < structT5.iTargetCnt; i++)
				{
					sSkillResult_Damage_N_Debuff sSkillResult_Damage_N_Debuff2 = default;
					int structT6 = csSocketData2.GetStructT<int>(Marshal.SizeOf(typeof(sP_CL2FE_REQ_NANO_SKILL_USE)) + 4 * i);
					Transform transform2 = NpcContainer.SearchNpc(structT6);
					sSkillResult_Damage_N_Debuff2.eCT = 2;
					sSkillResult_Damage_N_Debuff2.iID = structT6;
					sSkillResult_Damage_N_Debuff2.iDamage = 0;
					sSkillResult_Damage_N_Debuff2.bProtected = 0;
					sSkillResult_Damage_N_Debuff2.iConditionBitFlag = 512;
					Status status5 = transform2.GetComponent(typeof(Status)) as Status;
					sSkillResult_Damage_N_Debuff2.iHP = status5.iCurHP - 0;
					SendTutorialEvent(6);
					if (sSkillResult_Damage_N_Debuff2.iHP <= 0)
					{
						sSkillResult_Damage_N_Debuff2.iHP = 0;
						SendReward();
					}
					csSocketData3.SetStruct(sSkillResult_Damage_N_Debuff2, Marshal.SizeOf(typeof(sP_FE2CL_NANO_SKILL_USE_SUCC)) + Marshal.SizeOf(typeof(sSkillResult_Damage_N_Debuff)) * i);
				}
				cnEvent cnEvent2 = new cnEvent(2, 5);
				cnEvent2[0] = csSocketData3;
				cnEvent.SendEvent(cnEvent2);
			}
			else if (sP_FE2CL_NANO_SKILL_USE_SUCC2.eST == 2)
			{
				structT5.iTargetCnt = 1;
				csSocketData csSocketData4 = new csSocketData();
				csSocketData4.InitPacket(Marshal.SizeOf(typeof(sP_FE2CL_NANO_SKILL_USE_SUCC)) + Marshal.SizeOf(typeof(sSkillResult_Heal_HP)) * structT5.iTargetCnt, 822083627);
				csSocketData4.SetStruct(sP_FE2CL_NANO_SKILL_USE_SUCC2, 0);
				sSkillResult_Heal_HP sSkillResult_Heal_HP2 = default;
				Status status6 = player5.GetComponent(typeof(Status)) as Status;
				sSkillResult_Heal_HP2.eCT = 1;
				sSkillResult_Heal_HP2.iID = status6.iID;
				sSkillResult_Heal_HP2.iHealHP = 100;
				sSkillResult_Heal_HP2.iHP = status6.iCurHP + 100;
				if (sSkillResult_Heal_HP2.iHP > 1000)
				{
					sSkillResult_Heal_HP2.iHP = 1000;
				}
				csSocketData4.SetStruct(sSkillResult_Heal_HP2, Marshal.SizeOf(typeof(sP_FE2CL_NANO_SKILL_USE_SUCC)));
				cnEvent cnEvent3 = new cnEvent(2, 5);
				cnEvent3[0] = csSocketData4;
				cnEvent.SendEvent(cnEvent3);
			}
			SendTutorialEvent(4);
			break;
		}
		case 318767110u:
		{
			Transform player8 = UserContainer.GetPlayer();
			cnOwnAvatarStatus cnOwnAvatarStatus9 = player8.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			NanoContainer nanoContainer4 = player8.GetComponent(typeof(NanoContainer)) as NanoContainer;
			sP_CL2FE_REQ_PC_ATTACK_NPCs structT12 = csSocketData2.GetStructT<sP_CL2FE_REQ_PC_ATTACK_NPCs>(0);
			int iAttackerStyle = -1;
			if (nanoContainer4.m_pCurNano != null)
			{
				Status status8 = player8.GetComponent(typeof(Status)) as Status;
				iAttackerStyle = status8.iStyle;
			}
			sP_FE2CL_PC_ATTACK_NPCs_SUCC sP_FE2CL_PC_ATTACK_NPCs_SUCC2 = new sP_FE2CL_PC_ATTACK_NPCs_SUCC
			{
				iNPCCnt = structT12.iNPCCnt,
				iBatteryW = cnOwnAvatarStatus9.iBatteryWpn
			};
			csSocketData csSocketData5 = new csSocketData();
			csSocketData5.InitPacket(Marshal.SizeOf(typeof(sP_FE2CL_PC_ATTACK_NPCs_SUCC)) + Marshal.SizeOf(typeof(sAttackResult)) * structT12.iNPCCnt, 822083604);
			csSocketData5.SetStruct(sP_FE2CL_PC_ATTACK_NPCs_SUCC2, 0);
			for (int k = 0; k < structT12.iNPCCnt; k++)
			{
				sAttackResult sAttackResult2 = default;
				int structT13 = csSocketData2.GetStructT<int>(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ATTACK_NPCs)) + 4 * k);
				Transform transform3 = NpcContainer.SearchNpc(structT13);
				Status status9 = transform3.GetComponent(typeof(Status)) as Status;
				sAttackResult2.iID = structT13;
				int num = (int)(200f * GetStyleEffect(iAttackerStyle, status9.iStyle));
				if (cntutorialscript.bTutorial && cntutorialscript.bDontKill)
				{
					num = 0;
				}
				sAttackResult2.iDamage = num;
				sAttackResult2.iHP = status9.iCurHP - num;
				sAttackResult2.bProtected = 0;
				sAttackResult2.iHitFlag = 0;
				SendTutorialEvent(6);
				if (sAttackResult2.iHP <= 0)
				{
					sAttackResult2.iHP = 0;
					SendReward();
				}
				csSocketData5.SetStruct(sAttackResult2, Marshal.SizeOf(typeof(sP_FE2CL_PC_ATTACK_NPCs_SUCC)) + Marshal.SizeOf(typeof(sAttackResult)) * k);
			}
			cnEvent cnEvent5 = new cnEvent(2, 5);
			cnEvent5[0] = csSocketData5;
			cnEvent.SendEvent(cnEvent5);
			break;
		}
		case 318767111u:
		{
			Transform player6 = UserContainer.GetPlayer();
			cnOwnAvatarStatus cnOwnAvatarStatus7 = player6.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			Status status7 = player6.GetComponent(typeof(Status)) as Status;
			sP_CL2FE_REQ_SEND_FREECHAT_MESSAGE structT7 = csSocketData2.GetStructT<sP_CL2FE_REQ_SEND_FREECHAT_MESSAGE>(0);
			SendPacket(Packet: new sP_FE2CL_REP_SEND_FREECHAT_MESSAGE_SUCC
			{
				iPC_ID = status7.iID,
				szFreeChat = structT7.szFreeChat
			}, iSize: Marshal.SizeOf(typeof(sP_FE2CL_REP_SEND_FREECHAT_MESSAGE_SUCC)), iPackID: 822083602);
			SendTutorialEvent(10);
			break;
		}
		case 318767117u:
		{
			Transform player3 = UserContainer.GetPlayer();
			cnOwnAvatarStatus cnOwnAvatarStatus4 = player3.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			NanoContainer nanoContainer2 = player3.GetComponent(typeof(NanoContainer)) as NanoContainer;
			cnAvatarStatus cnAvatarStatus2 = player3.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
			sP_CL2FE_REQ_NANO_EQUIP structT = csSocketData2.GetStructT<sP_CL2FE_REQ_NANO_EQUIP>(0);
			sP_FE2CL_REP_NANO_EQUIP_SUCC sP_FE2CL_REP_NANO_EQUIP_SUCC2 = new sP_FE2CL_REP_NANO_EQUIP_SUCC
			{
				iNanoID = structT.iNanoID,
				iNanoSlotNum = structT.iNanoSlotNum
			};
			if (cnAvatarStatus2.iCurActiveNanoSlot == sP_FE2CL_REP_NANO_EQUIP_SUCC2.iNanoSlotNum)
			{
				sP_FE2CL_REP_NANO_EQUIP_SUCC2.bNanoDeactive = 1;
			}
			else
			{
				sP_FE2CL_REP_NANO_EQUIP_SUCC2.bNanoDeactive = 0;
			}
			SendPacket(Marshal.SizeOf(typeof(sP_FE2CL_REP_NANO_EQUIP_SUCC)), 822083622, sP_FE2CL_REP_NANO_EQUIP_SUCC2);
			SendTutorialEvent(11);
			break;
		}
		case 318767118u:
		{
			Transform player9 = UserContainer.GetPlayer();
			cnOwnAvatarStatus cnOwnAvatarStatus10 = player9.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			NanoContainer nanoContainer5 = player9.GetComponent(typeof(NanoContainer)) as NanoContainer;
			cnAvatarStatus cnAvatarStatus3 = player9.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
			sP_CL2FE_REQ_NANO_UNEQUIP structT15 = csSocketData2.GetStructT<sP_CL2FE_REQ_NANO_UNEQUIP>(0);
			sP_FE2CL_REP_NANO_UNEQUIP_SUCC sP_FE2CL_REP_NANO_UNEQUIP_SUCC2 = new sP_FE2CL_REP_NANO_UNEQUIP_SUCC
			{
				iNanoSlotNum = structT15.iNanoSlotNum
			};
			if (cnAvatarStatus3.iCurActiveNanoSlot == sP_FE2CL_REP_NANO_UNEQUIP_SUCC2.iNanoSlotNum)
			{
				sP_FE2CL_REP_NANO_UNEQUIP_SUCC2.bNanoDeactive = 1;
			}
			else
			{
				sP_FE2CL_REP_NANO_UNEQUIP_SUCC2.bNanoDeactive = 0;
			}
			SendPacket(Marshal.SizeOf(typeof(sP_FE2CL_REP_NANO_UNEQUIP_SUCC)), 822083623, sP_FE2CL_REP_NANO_UNEQUIP_SUCC2);
			SendTutorialEvent(12);
			break;
		}
		case 318767119u:
		{
			sP_CL2FE_REQ_NANO_ACTIVE structT14 = csSocketData2.GetStructT<sP_CL2FE_REQ_NANO_ACTIVE>(0);
			SendPacket(Packet: new sP_FE2CL_REP_NANO_ACTIVE_SUCC
			{
				iActiveNanoSlotNum = structT14.iNanoSlotNum,
				eCSTB___Add = 0
			}, iSize: Marshal.SizeOf(typeof(sP_FE2CL_REP_NANO_ACTIVE_SUCC)), iPackID: 822083624);
			SendTutorialEvent(13);
			break;
		}
		case 318767120u:
		{
			Transform player7 = UserContainer.GetPlayer();
			cnOwnAvatarStatus cnOwnAvatarStatus8 = player7.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			sP_CL2FE_REQ_NANO_TUNE structT11 = csSocketData2.GetStructT<sP_CL2FE_REQ_NANO_TUNE>(0);
			sP_FE2CL_REP_NANO_TUNE_SUCC sP_FE2CL_REP_NANO_TUNE_SUCC2 = new sP_FE2CL_REP_NANO_TUNE_SUCC
			{
				iPC_FusionMatter = cnOwnAvatarStatus8.iFusionMatter,
				iNanoID = structT11.iNanoID,
				iSkillID = structT11.iTuneID
			};
			for (int j = 0; (long)j < 10L; j++)
			{
				sP_FE2CL_REP_NANO_TUNE_SUCC2.aiItemSlotNum[j] = -1;
			}
			SendPacket(Marshal.SizeOf(typeof(sP_FE2CL_REP_NANO_TUNE_SUCC)), 822083625, sP_FE2CL_REP_NANO_TUNE_SUCC2);
			break;
		}
		case 318767114u:
		{
			sP_CL2FE_REQ_ITEM_MOVE structT10 = csSocketData2.GetStructT<sP_CL2FE_REQ_ITEM_MOVE>(0);
			sP_FE2CL_PC_ITEM_MOVE_SUCC sP_FE2CL_PC_ITEM_MOVE_SUCC2 = new sP_FE2CL_PC_ITEM_MOVE_SUCC
			{
				eFrom = structT10.eFrom,
				eTo = structT10.eTo,
				iFromSlotNum = structT10.iFromSlotNum,
				iToSlotNum = structT10.iToSlotNum
			};
			cnEvent cnEvent4 = new cnEvent(5, 16, 0);
			cnEvent4[0] = sP_FE2CL_PC_ITEM_MOVE_SUCC2.eFrom;
			cnEvent4[1] = 0;
			cnEvent4[2] = sP_FE2CL_PC_ITEM_MOVE_SUCC2.iFromSlotNum;
			cnEvent.SendEvent(cnEvent4);
			OCSlotEntity oCSlotEntity = null;
			if (cnEvent4[0] != null)
			{
				oCSlotEntity = (OCSlotEntity)cnEvent4[0];
			}
			cnEvent4 = new cnEvent(5, 16, 0);
			cnEvent4[0] = sP_FE2CL_PC_ITEM_MOVE_SUCC2.eTo;
			cnEvent4[1] = 0;
			cnEvent4[2] = sP_FE2CL_PC_ITEM_MOVE_SUCC2.iToSlotNum;
			cnEvent.SendEvent(cnEvent4);
			OCSlotEntity oCSlotEntity2 = null;
			if (cnEvent4[0] != null)
			{
				oCSlotEntity2 = (OCSlotEntity)cnEvent4[0];
			}
			if (sP_FE2CL_PC_ITEM_MOVE_SUCC2.eTo == 0 && oCSlotEntity2 != null)
			{
				if (oCSlotEntity != null && sP_FE2CL_PC_ITEM_MOVE_SUCC2.eFrom == 1 && sP_FE2CL_PC_ITEM_MOVE_SUCC2.iToSlotNum == 0)
				{
					SendTutorialEvent(8);
				}
				if (oCSlotEntity != null && sP_FE2CL_PC_ITEM_MOVE_SUCC2.eFrom == 1 && sP_FE2CL_PC_ITEM_MOVE_SUCC2.iToSlotNum == 7)
				{
					SendTutorialEvent(31);
				}
				if (oCSlotEntity != null && sP_FE2CL_PC_ITEM_MOVE_SUCC2.eFrom == 1 && sP_FE2CL_PC_ITEM_MOVE_SUCC2.iToSlotNum == 4)
				{
					SendTutorialEvent(24);
				}
				if (oCSlotEntity != null && sP_FE2CL_PC_ITEM_MOVE_SUCC2.eFrom == 0 && (sP_FE2CL_PC_ITEM_MOVE_SUCC2.iToSlotNum == 0 || sP_FE2CL_PC_ITEM_MOVE_SUCC2.iFromSlotNum == 0))
				{
					SendTutorialEvent(9);
				}
			}
			if (oCSlotEntity2 != null)
			{
				sP_FE2CL_PC_ITEM_MOVE_SUCC2.FromSlotItem.iID = (short)oCSlotEntity2.Item.iItemTableID;
				sP_FE2CL_PC_ITEM_MOVE_SUCC2.FromSlotItem.iOpt = oCSlotEntity2.Item.iItemOpt;
				sP_FE2CL_PC_ITEM_MOVE_SUCC2.FromSlotItem.iType = (short)oCSlotEntity2.Item.iItemType;
			}
			else
			{
				sP_FE2CL_PC_ITEM_MOVE_SUCC2.FromSlotItem.iID = 0;
				sP_FE2CL_PC_ITEM_MOVE_SUCC2.FromSlotItem.iOpt = 0;
				sP_FE2CL_PC_ITEM_MOVE_SUCC2.FromSlotItem.iType = 0;
			}
			if (oCSlotEntity != null)
			{
				sP_FE2CL_PC_ITEM_MOVE_SUCC2.ToSlotItem.iID = (short)oCSlotEntity.Item.iItemTableID;
				sP_FE2CL_PC_ITEM_MOVE_SUCC2.ToSlotItem.iOpt = oCSlotEntity.Item.iItemOpt;
				sP_FE2CL_PC_ITEM_MOVE_SUCC2.ToSlotItem.iType = (short)oCSlotEntity.Item.iItemType;
			}
			else
			{
				sP_FE2CL_PC_ITEM_MOVE_SUCC2.ToSlotItem.iID = 0;
				sP_FE2CL_PC_ITEM_MOVE_SUCC2.ToSlotItem.iOpt = 0;
				sP_FE2CL_PC_ITEM_MOVE_SUCC2.ToSlotItem.iType = 0;
			}
			SendPacket(Marshal.SizeOf(typeof(sP_FE2CL_PC_ITEM_MOVE_SUCC)), 822083610, sP_FE2CL_PC_ITEM_MOVE_SUCC2);
			break;
		}
		case 318767115u:
		{
			SendTutorialEvent(28);
			sP_CL2FE_REQ_PC_TASK_START structT9 = csSocketData2.GetStructT<sP_CL2FE_REQ_PC_TASK_START>(0);
			SendPacket(Packet: new sP_FE2CL_REP_PC_TASK_START_SUCC
			{
				iTaskNum = structT9.iTaskNum
			}, iSize: Marshal.SizeOf(typeof(sP_FE2CL_REP_PC_TASK_START_SUCC)), iPackID: 822083612);
			break;
		}
		case 318767122u:
			SendPacket(Packet: new sP_FE2CL_REP_PC_TASK_STOP_FAIL
			{
				iErrorCode = 1
			}, iSize: Marshal.SizeOf(typeof(sP_FE2CL_REP_PC_TASK_STOP_FAIL)), iPackID: 822083630);
			break;
		case 318767116u:
		{
			SendTutorialEvent(23);
			sP_CL2FE_REQ_PC_TASK_END structT8 = csSocketData2.GetStructT<sP_CL2FE_REQ_PC_TASK_END>(0);
			SendPacket(Packet: new sP_FE2CL_REP_PC_TASK_END_SUCC
			{
				iTaskNum = structT8.iTaskNum
			}, iSize: Marshal.SizeOf(typeof(sP_FE2CL_REP_PC_TASK_END_SUCC)), iPackID: 822083614);
			break;
		}
		case 318767126u:
		{
			sP_CL2FE_REQ_PC_KILL_QUEST_NPCs structT3 = csSocketData2.GetStructT<sP_CL2FE_REQ_PC_KILL_QUEST_NPCs>(0);
			int structT4 = csSocketData2.GetStructT<int>(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_KILL_QUEST_NPCs)));
			sP_FE2CL_REP_PC_KILL_QUEST_NPCs_SUCC sP_FE2CL_REP_PC_KILL_QUEST_NPCs_SUCC2 = default;
			Transform transform = NpcContainer.SearchNpc(structT4);
			if (transform != null)
			{
				Status status2 = transform.GetComponent(typeof(Status)) as Status;
				sP_FE2CL_REP_PC_KILL_QUEST_NPCs_SUCC2.iNPCID = status2.iTableID;
			}
			else
			{
				sP_FE2CL_REP_PC_KILL_QUEST_NPCs_SUCC2.iNPCID = 2676;
			}
			SendPacket(Marshal.SizeOf(typeof(sP_FE2CL_REP_PC_KILL_QUEST_NPCs_SUCC)), 822083636, sP_FE2CL_REP_PC_KILL_QUEST_NPCs_SUCC2);
			break;
		}
		case 318767165u:
			SendTutorialEvent(18);
			break;
		case 318767166u:
			SendTutorialEvent(19);
			break;
		case 318767169u:
			SendTutorialEvent(22);
			break;
		case 318767167u:
			SendTutorialEvent(20);
			break;
		case 318767168u:
			SendTutorialEvent(21);
			break;
		case 318767152u:
		case 318767153u:
		case 318767200u:
			SendProcessPacket(csSocketData2);
			break;
		case 318767127u:
		{
			Transform player4 = UserContainer.GetPlayer();
			cnOwnAvatarStatus cnOwnAvatarStatus5 = player4.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			sP_CL2FE_REQ_PC_VENDOR_ITEM_BUY structT2 = csSocketData2.GetStructT<sP_CL2FE_REQ_PC_VENDOR_ITEM_BUY>(0);
			SendPacket(Packet: new sP_FE2CL_REP_PC_VENDOR_ITEM_BUY_SUCC
			{
				iCandy = cnOwnAvatarStatus5.iTaros - 10,
				iInvenSlotNum = structT2.iInvenSlotNum,
				Item = 
				{
					iID = structT2.Item.iID,
					iType = structT2.Item.iType,
					iOpt = structT2.Item.iOpt
				}
			}, iSize: Marshal.SizeOf(typeof(sP_FE2CL_REP_PC_VENDOR_ITEM_BUY_SUCC)), iPackID: 822083637);
			SendTutorialEvent(17);
			break;
		}
		case 318767154u:
			SendPacket(Packet: new sP_FE2CL_REP_PC_VENDOR_ITEM_RESTORE_BUY_FAIL
			{
				iErrorCode = 0
			}, iSize: Marshal.SizeOf(typeof(sP_FE2CL_REP_PC_VENDOR_ITEM_RESTORE_BUY_FAIL)), iPackID: 822083679);
			break;
		case 318767128u:
			SendPacket(Packet: new sP_FE2CL_REP_PC_VENDOR_ITEM_SELL_FAIL
			{
				iErrorCode = 0
			}, iSize: Marshal.SizeOf(typeof(sP_FE2CL_REP_PC_VENDOR_ITEM_SELL_FAIL)), iPackID: 822083640);
			break;
		case 318767125u:
		{
			Transform player2 = UserContainer.GetPlayer();
			cnOwnAvatarStatus cnOwnAvatarStatus3 = player2.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			NanoContainer nanoContainer = player2.GetComponent(typeof(NanoContainer)) as NanoContainer;
			sP_FE2CL_REP_CHARGE_NANO_STAMINA sP_FE2CL_REP_CHARGE_NANO_STAMINA2 = default;
			Status status = nanoContainer.m_pCurNano.GetComponent(typeof(Status)) as Status;
			sP_FE2CL_REP_CHARGE_NANO_STAMINA2.iNanoID = (short)status.iID;
			sP_FE2CL_REP_CHARGE_NANO_STAMINA2.iNanoStamina = (short)status.iMaxHP;
			sP_FE2CL_REP_CHARGE_NANO_STAMINA2.iBatteryN = cnOwnAvatarStatus3.iBatteryNano - 20;
			if (sP_FE2CL_REP_CHARGE_NANO_STAMINA2.iBatteryN < 0)
			{
				sP_FE2CL_REP_CHARGE_NANO_STAMINA2.iBatteryN = 0;
			}
			SendPacket(Marshal.SizeOf(typeof(sP_FE2CL_REP_CHARGE_NANO_STAMINA)), 822083634, sP_FE2CL_REP_CHARGE_NANO_STAMINA2);
			SendTutorialEvent(15);
			break;
		}
		case 318767175u:
			SendProcessPacket(csSocketData2);
			SendTutorialEvent(25);
			break;
		case 318767179u:
		{
			Transform player = UserContainer.GetPlayer();
			cnOwnAvatarStatus cnOwnAvatarStatus2 = player.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			WarpElement warpElement = (WarpElement)TableContainer.GetTableData(5, 1, csSocketData2.GetStructT<sP_CL2FE_REQ_PC_WARP_USE_NPC>(0).iWarpID);
			SendPacket(Packet: new sP_FE2CL_REP_PC_WARP_USE_NPC_SUCC
			{
				iX = warpElement.m_iToX,
				iY = warpElement.m_iToY,
				iZ = warpElement.m_iToZ,
				iCandy = cnOwnAvatarStatus2.iTaros,
				iItemSlotNum = 0,
				Item = default
			}, iSize: Marshal.SizeOf(typeof(sP_FE2CL_REP_PC_WARP_USE_NPC_SUCC)), iPackID: 822083728);
			SendTutorialEvent(32);
			break;
		}
		case 318767245u:
			SendPacket(Marshal.SizeOf(typeof(sP_FE2CL_REP_PC_LOADING_COMPLETE_SUCC)), 822083833, default(sP_FE2CL_REP_PC_LOADING_COMPLETE_SUCC));
			break;
		}
	}
}

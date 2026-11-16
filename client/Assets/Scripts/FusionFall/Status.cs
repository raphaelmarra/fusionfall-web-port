using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Status : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated102 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated506
		{
			internal Transform _003C400_003ApRoot_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated507
		{
			internal Quaternion _003C401_003Aq_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated508
		{
			internal GameObject _003C402_003AGO_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated509
		{
			internal float _003C403_003AfScale_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated510
		{
			internal cnAvatarStatus _003C404_003Aavstatus_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated511
		{
			internal NpcMoveController _003C405_003Anc_003E;
		}

		internal int _003C103_003AiNum_003E;

		internal AssetBundleRequest _003C103_003Arequest_003E;

		internal int _003C103_003AiBuffNumber_003E;

		internal Status _003C103_003A_003C_003ETHIS_003E;

		internal int _003C103_003AiPriority_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated506 _003C103_003Ascope400_003E;

		internal _003C_003Ec__CompilerGenerated511 _003C103_003Ascope405_003E;

		internal _003C_003Ec__CompilerGenerated510 _003C103_003Ascope404_003E;

		internal _003C_003Ec__CompilerGenerated509 _003C103_003Ascope403_003E;

		internal _003C_003Ec__CompilerGenerated508 _003C103_003Ascope402_003E;

		internal _003C_003Ec__CompilerGenerated507 _003C103_003Ascope401_003E;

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

		public _003C_003Ec__CompilerGenerated102(int _0024PC, Status parent)
		{
			this._0024PC = _0024PC;
			_003C103_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C103_003Arequest_003E = EffectController.PreloadEffect(_003C103_003AiNum_003E);
					if (_003C103_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_004f;
				case 1:
					{
						if (!((AsynchronousOperation)_003C103_003Arequest_003E).isDone)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_004f;
					}
					IL_004f:
					_ = 345;
					_003C103_003Ascope400_003E = new _003C_003Ec__CompilerGenerated506();
					_003C103_003Ascope400_003E._003C400_003ApRoot_003E = null;
					_ = 346;
					_003C103_003Ascope401_003E = new _003C_003Ec__CompilerGenerated507();
					_003C103_003Ascope401_003E._003C401_003Aq_003E = Quaternion.identity;
					if (_003C103_003AiBuffNumber_003E == 12 || _003C103_003AiBuffNumber_003E == 15 || _003C103_003AiBuffNumber_003E == 16 || _003C103_003AiBuffNumber_003E == 14)
					{
						_003C103_003Ascope400_003E._003C400_003ApRoot_003E = AvatarUtil.FindObjectByName(_003C103_003A_003C_003ETHIS_003E.transform, "state");
					}
					else if (_003C103_003AiBuffNumber_003E == 13)
					{
						_003C103_003Ascope400_003E._003C400_003ApRoot_003E = AvatarUtil.FindObjectByName(_003C103_003A_003C_003ETHIS_003E.transform, "Bip01 Footsteps");
					}
					else if (_003C103_003AiBuffNumber_003E == 10 || _003C103_003AiBuffNumber_003E == 11)
					{
						_003C103_003Ascope400_003E._003C400_003ApRoot_003E = AvatarUtil.FindObjectByName(_003C103_003A_003C_003ETHIS_003E.transform, "state");
					}
					else if (_003C103_003AiBuffNumber_003E == 19)
					{
						_003C103_003Ascope400_003E._003C400_003ApRoot_003E = AvatarUtil.FindObjectByName(_003C103_003A_003C_003ETHIS_003E.transform, "center");
						if (_003C103_003Ascope400_003E._003C400_003ApRoot_003E == null)
						{
							_003C103_003Ascope400_003E._003C400_003ApRoot_003E = AvatarUtil.FindObjectByName(_003C103_003A_003C_003ETHIS_003E.transform, "Bip01 spine");
							if (_003C103_003Ascope400_003E._003C400_003ApRoot_003E == null)
							{
								_003C103_003Ascope400_003E._003C400_003ApRoot_003E = AvatarUtil.FindObjectByName(_003C103_003A_003C_003ETHIS_003E.transform, "Bip01 spine1");
							}
						}
					}
					if (_003C103_003Ascope400_003E._003C400_003ApRoot_003E == null)
					{
						_003C103_003Ascope400_003E._003C400_003ApRoot_003E = _003C103_003A_003C_003ETHIS_003E.transform;
					}
					else
					{
						_003C103_003Ascope401_003E._003C401_003Aq_003E = Quaternion.Euler(90f, 0f, 0f);
					}
					_ = 347;
					_003C103_003Ascope402_003E = new _003C_003Ec__CompilerGenerated508();
					_003C103_003Ascope402_003E._003C402_003AGO_003E = EffectController.InstantiateEffect(_003C103_003AiNum_003E, _003C103_003Ascope400_003E._003C400_003ApRoot_003E.position, _003C103_003Ascope401_003E._003C401_003Aq_003E, _003C103_003AiPriority_003E);
					if ((bool)_003C103_003Ascope402_003E._003C402_003AGO_003E)
					{
						_ = 348;
						_003C103_003Ascope403_003E = new _003C_003Ec__CompilerGenerated509();
						_003C103_003Ascope403_003E._003C403_003AfScale_003E = 1f;
						_ = 349;
						_003C103_003Ascope404_003E = new _003C_003Ec__CompilerGenerated510();
						_003C103_003Ascope404_003E._003C404_003Aavstatus_003E = _003C103_003A_003C_003ETHIS_003E.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
						if (_003C103_003Ascope404_003E._003C404_003Aavstatus_003E == null)
						{
							_ = 350;
							_003C103_003Ascope405_003E = new _003C_003Ec__CompilerGenerated511();
							_003C103_003Ascope405_003E._003C405_003Anc_003E = _003C103_003A_003C_003ETHIS_003E.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
							if ((bool)_003C103_003Ascope405_003E._003C405_003Anc_003E)
							{
								_003C103_003Ascope403_003E._003C403_003AfScale_003E = _003C103_003Ascope405_003E._003C405_003Anc_003E.fRadius * 2f;
								(_003C103_003Ascope402_003E._003C402_003AGO_003E.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).SetParticleScale(_003C103_003Ascope403_003E._003C403_003AfScale_003E);
							}
						}
						if ((bool)_003C103_003Ascope400_003E._003C400_003ApRoot_003E)
						{
							_003C103_003Ascope402_003E._003C402_003AGO_003E.transform.parent = _003C103_003Ascope400_003E._003C400_003ApRoot_003E;
						}
						_003C103_003Ascope402_003E._003C402_003AGO_003E.transform.localRotation = _003C103_003Ascope401_003E._003C401_003Aq_003E;
					}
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

	public int iType;

	public int iStyle = -1;

	public int iTeam;

	public int iCurHP;

	public int iMaxHP;

	public int iLevel;

	public int iTableID;

	public int iID;

	public int iBarkerType;

	public long iUniqueID;

	public sbyte iSpecialState;

	public int iSkillconditionBitFlag;

	public int iCashSkillconditionBitFlag;

	public int iTimeBuffCondition;

	private int iFreedomEffect = 806;

	private int iHealEffect = 54;

	private int iPoisonEffect = 385;

	public int iRecallEffectBullet = 93;

	private int iProtectionBatteryProtectedEffect = 803;

	private int iProtectionInfectionProtectedEffect = 804;

	private int iPositiveSpdBuff;

	private int iNegativeSpdBuff;

	private int iJumpBuff;

	public GameObject pGmEffect;

	private Transform pModel;

	private bool bReLoadBuffIcon;

	public sTimeBuffData[] arrSkillTimeBuff = new sTimeBuffData[26];

	public sTimeBuffData[] arrCashTimeBuff = new sTimeBuffData[26];

	public float fDistance;

	public eStoreState storeState;

	private void Start()
	{
	}

	public void SetModel(Transform tr)
	{
		pModel = tr;
	}

	private void Update()
	{
		if (bReLoadBuffIcon)
		{
			UpdateSkillBuff();
		}
	}

	public void SetDistance(float fR)
	{
		fDistance = fR;
	}

	public bool IsLive()
	{
		return iCurHP > 0;
	}

	public bool CheckSpecialState(sbyte flag)
	{
		return (iSpecialState & flag) != 0;
	}

	public bool CheckSkillBitFlag(int iFlag)
	{
		return (iSkillconditionBitFlag & iFlag) != 0;
	}

	private void ReceiveSpecialState(cnEvent myevent)
	{
		sbyte flag = (sbyte)myevent[0];
		myevent[0] = CheckSpecialState(flag);
	}

	public void ProcessSpecialState(sbyte iState, sbyte Flag)
	{
		if ((iState & Flag) != 0)
		{
			if (Flag == 1)
			{
				Quaternion localRotation = Quaternion.identity;
				Transform transform = AvatarUtil.FindObjectByName(pModel, "state");
				if (transform == null)
				{
					transform = pModel;
				}
				else
				{
					localRotation = Quaternion.Euler(90f, 0f, 0f);
				}
				pGmEffect = EffectController.InstantiateEffect(392, transform.position, transform.rotation);
				if ((bool)pGmEffect)
				{
					pGmEffect.transform.parent = transform;
					pGmEffect.transform.localRotation = localRotation;
				}
				cnAvatarAttack cnAvatarAttack2 = GetComponent(typeof(cnAvatarAttack)) as cnAvatarAttack;
				if ((bool)cnAvatarAttack2)
				{
					cnEvent cnEvent2 = new cnEvent();
					cnEvent2[0] = true;
					cnAvatarAttack2.SetEnableAttackPC(cnEvent2);
				}
			}
			else if (Flag == 2)
			{
				SendMessage("SetVisible", false);
			}
			else if (Flag != 4)
			{
			}
		}
		else if (Flag == 1)
		{
			UnityEngine.Object.Destroy(pGmEffect);
			pGmEffect = null;
			cnAvatarAttack cnAvatarAttack3 = GetComponent(typeof(cnAvatarAttack)) as cnAvatarAttack;
			if ((bool)cnAvatarAttack3)
			{
				cnEvent cnEvent3 = new cnEvent();
				cnEvent3[0] = false;
				cnAvatarAttack3.SetEnableAttackPC(cnEvent3);
			}
		}
		else if (Flag == 2)
		{
			SendMessage("SetVisible", true);
		}
		else if (Flag != 4)
		{
		}
		iSpecialState = iState;
	}

	public void SetSpecialState(sbyte iState)
	{
		iSpecialState = iState;
		if (((ulong)iState & 1uL) != 0L)
		{
			Quaternion localRotation = Quaternion.identity;
			Transform transform = AvatarUtil.FindObjectByName(pModel, "state");
			if (transform == null)
			{
				transform = pModel;
			}
			else
			{
				localRotation = Quaternion.Euler(90f, 0f, 0f);
			}
			pGmEffect = EffectController.InstantiateEffect(392, transform.position, transform.rotation);
			if ((bool)pGmEffect)
			{
				pGmEffect.transform.parent = transform;
				pGmEffect.transform.localRotation = localRotation;
			}
		}
		else if (((ulong)iState & 2uL) != 0L)
		{
			SendMessage("SetVisible", false);
		}
		else if (((ulong)iState & 0x10uL) != 0L)
		{
			SendMessage("SetInvenMode", true);
		}
	}

	public void UpdateCashSkillBuff(sP_FE2CL_PC_CASH_BUFF_UPDATE update)
	{
		iCashSkillconditionBitFlag = update.iConditionBitFlag;
		cnOwnAvatarStatus cnOwnAvatarStatus2 = GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		cnAvatarStatus cnAvatarStatus2 = GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		if (cnOwnAvatarStatus2 == null || cnAvatarStatus2 == null)
		{
			return;
		}
		UpdateCashSkillBuff();
		if (update.eTBU == 1 || update.eTBU == 3)
		{
			arrCashTimeBuff[update.eCSTB].Buff.iTimeLimit = update.TimeBuff.iTimeDuration;
			Debug.Log("arrCashTimeBuff : " + update.TimeBuff.iTimeDuration + " " + update.eCSTB);
			switch (update.eCSTB)
			{
			case 13:
			{
				cnEvent cnEvent3 = new cnEvent(2, 4, 8);
				cnEvent3[0] = 5;
				cnEvent3[1] = true;
				cnEvent.SendEvent(cnEvent3);
				break;
			}
			case 14:
			{
				cnEvent cnEvent2 = new cnEvent(2, 4, 9);
				cnEvent2[0] = 5;
				cnEvent2[1] = true;
				cnEvent.SendEvent(cnEvent2);
				break;
			}
			}
		}
		else if (update.eTBU == 2)
		{
			arrCashTimeBuff[update.eCSTB].Buff.iTimeLimit = 0uL;
			switch (update.eCSTB)
			{
			case 13:
			{
				cnEvent cnEvent5 = new cnEvent(2, 4, 8);
				cnEvent5[0] = 5;
				cnEvent5[1] = false;
				cnEvent.SendEvent(cnEvent5);
				break;
			}
			case 14:
			{
				cnEvent cnEvent4 = new cnEvent(2, 4, 9);
				cnEvent4[0] = 5;
				cnEvent4[1] = false;
				cnEvent.SendEvent(cnEvent4);
				break;
			}
			}
		}
		cnEvent cnEvent6 = new cnEvent(2, 4, 17);
		cnEvent6[0] = 5;
		cnEvent.SendEvent(cnEvent6);
	}

	public void UpdateVehicleSpd()
	{
		cnOwnAvatarStatus cnOwnAvatarStatus2 = GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		cnAvatarStatus cnAvatarStatus2 = GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		cnAvatarAnimation cnAvatarAnimation2 = GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
		cnAvatarStatus2.BaseAttrib.iRunSpeed = cnAvatarStatus2.BaseCopy.iRunSpeed;
		cnAvatarStatus2.BaseAttrib.iRunSpeed += iPositiveSpdBuff;
		if (cnAvatarAnimation2.iVehicle > 0)
		{
			ItemElement itemElement = (ItemElement)TableContainer.GetTableData(26, 0, cnAvatarStatus2.iEquipSlot[8]);
			if (itemElement.m_iUp_runSpeed > cnAvatarStatus2.BaseAttrib.iRunSpeed)
			{
				cnAvatarStatus2.BaseAttrib.iRunSpeed = itemElement.m_iUp_runSpeed;
			}
			cnAvatarStatus2.BaseAttrib.iJumpHeight = cnAvatarStatus2.BaseCopy.iJumpHeight;
		}
		else
		{
			cnAvatarStatus2.BaseAttrib.iJumpHeight = cnAvatarStatus2.BaseCopy.iJumpHeight + iJumpBuff;
		}
		cnAvatarStatus2.BaseAttrib.iRunSpeed -= iNegativeSpdBuff;
		if (cnAvatarStatus2.BaseAttrib.iRunSpeed < 0)
		{
			cnAvatarStatus2.BaseAttrib.iRunSpeed = 0;
		}
		if (cnOwnAvatarStatus2 != null)
		{
			cnOwnAvatarStatus2.UpdateAttrib(null);
		}
		else
		{
			Debug.Log("owstatus is null");
		}
	}

	public void UpdateSkillBuff(sP_FE2CL_PC_BUFF_UPDATE update)
	{
		iSkillconditionBitFlag = update.iConditionBitFlag;
		cnOwnAvatarStatus cnOwnAvatarStatus2 = GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		cnAvatarStatus cnAvatarStatus2 = GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		cnAvatarAnimation cnAvatarAnimation2 = GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
		if (cnOwnAvatarStatus2 == null || cnAvatarStatus2 == null)
		{
			return;
		}
		UpdateSkillBuff();
		cnEvent cnEvent2 = new cnEvent(2, 4, 16);
		cnEvent2[0] = 5;
		cnEvent.SendEvent(cnEvent2);
		if (update.eTBU == 1 || update.eTBU == 3)
		{
			arrSkillTimeBuff[update.eCSTB].Buff.iTimeLimit = update.TimeBuff.iTimeLimit;
			arrSkillTimeBuff[update.eCSTB].Buff.iValue = update.TimeBuff.iValue;
			switch (update.eCSTB)
			{
			case 1:
				cnAvatarStatus2.BaseAttrib.iRunSpeed = cnAvatarStatus2.BaseCopy.iRunSpeed;
				cnAvatarStatus2.BaseAttrib.iRunSpeed += update.TimeBuff.iValue;
				if (cnAvatarAnimation2.iVehicle > 0)
				{
					ItemElement itemElement2 = (ItemElement)TableContainer.GetTableData(26, 0, cnAvatarStatus2.iEquipSlot[8]);
					if (itemElement2.m_iUp_runSpeed > cnAvatarStatus2.BaseAttrib.iRunSpeed)
					{
						cnAvatarStatus2.BaseAttrib.iRunSpeed = itemElement2.m_iUp_runSpeed;
					}
				}
				cnAvatarStatus2.BaseAttrib.iRunSpeed -= iNegativeSpdBuff;
				if (cnAvatarStatus2.BaseAttrib.iRunSpeed < 0)
				{
					cnAvatarStatus2.BaseAttrib.iRunSpeed = 0;
				}
				iPositiveSpdBuff = update.TimeBuff.iValue;
				cnOwnAvatarStatus2.UpdateAttrib(null);
				break;
			case 3:
				if (cnAvatarAnimation2.iVehicle == 0)
				{
					cnAvatarStatus2.BaseAttrib.iJumpHeight = cnAvatarStatus2.BaseCopy.iJumpHeight;
					cnAvatarStatus2.BaseAttrib.iJumpHeight += update.TimeBuff.iValue;
					cnOwnAvatarStatus2.UpdateAttrib(null);
				}
				iJumpBuff = update.TimeBuff.iValue;
				break;
			case 8:
				cnAvatarStatus2.BaseAttrib.iRunSpeed = cnAvatarStatus2.BaseCopy.iRunSpeed;
				cnAvatarStatus2.BaseAttrib.iRunSpeed += iPositiveSpdBuff;
				cnAvatarStatus2.BaseAttrib.iRunSpeed -= update.TimeBuff.iValue;
				if (cnAvatarStatus2.BaseAttrib.iRunSpeed < 0)
				{
					cnAvatarStatus2.BaseAttrib.iRunSpeed = 0;
				}
				if (cnAvatarAnimation2.iVehicle > 0)
				{
					ItemElement itemElement = (ItemElement)TableContainer.GetTableData(26, 0, cnAvatarStatus2.iEquipSlot[8]);
					if (itemElement.m_iUp_runSpeed - update.TimeBuff.iValue > cnAvatarStatus2.BaseAttrib.iRunSpeed)
					{
						cnAvatarStatus2.BaseAttrib.iRunSpeed = itemElement.m_iUp_runSpeed - update.TimeBuff.iValue;
					}
				}
				iNegativeSpdBuff = update.TimeBuff.iValue;
				cnOwnAvatarStatus2.UpdateAttrib(null);
				break;
			case 13:
			{
				cnEvent cnEvent4 = new cnEvent(2, 4, 8);
				cnEvent4[0] = 5;
				cnEvent4[1] = true;
				cnEvent.SendEvent(cnEvent4);
				break;
			}
			case 14:
			{
				cnEvent cnEvent3 = new cnEvent(2, 4, 9);
				cnEvent3[0] = 5;
				cnEvent3[1] = true;
				cnEvent.SendEvent(cnEvent3);
				break;
			}
			}
		}
		else
		{
			if (update.eTBU != 2)
			{
				return;
			}
			arrSkillTimeBuff[update.eCSTB].Buff.iTimeLimit = 0uL;
			arrSkillTimeBuff[update.eCSTB].Buff.iValue = 0;
			switch (update.eCSTB)
			{
			case 1:
				cnAvatarStatus2.BaseAttrib.iRunSpeed = cnAvatarStatus2.BaseCopy.iRunSpeed;
				if (cnAvatarAnimation2.iVehicle > 0)
				{
					ItemElement itemElement4 = (ItemElement)TableContainer.GetTableData(26, 0, cnAvatarStatus2.iEquipSlot[8]);
					if (itemElement4.m_iUp_runSpeed > cnAvatarStatus2.BaseAttrib.iRunSpeed)
					{
						cnAvatarStatus2.BaseAttrib.iRunSpeed = itemElement4.m_iUp_runSpeed;
					}
				}
				cnAvatarStatus2.BaseAttrib.iRunSpeed -= iNegativeSpdBuff;
				if (cnAvatarStatus2.BaseAttrib.iRunSpeed < 0)
				{
					cnAvatarStatus2.BaseAttrib.iRunSpeed = 0;
				}
				iPositiveSpdBuff = 0;
				cnOwnAvatarStatus2.UpdateAttrib(null);
				break;
			case 3:
				cnAvatarStatus2.BaseAttrib.iJumpHeight = cnAvatarStatus2.BaseCopy.iJumpHeight;
				cnOwnAvatarStatus2.UpdateAttrib(null);
				iJumpBuff = 0;
				break;
			case 8:
				cnAvatarStatus2.BaseAttrib.iRunSpeed = cnAvatarStatus2.BaseCopy.iRunSpeed;
				cnAvatarStatus2.BaseAttrib.iRunSpeed += iPositiveSpdBuff;
				if (cnAvatarAnimation2.iVehicle > 0)
				{
					ItemElement itemElement3 = (ItemElement)TableContainer.GetTableData(26, 0, cnAvatarStatus2.iEquipSlot[8]);
					if (itemElement3.m_iUp_runSpeed > cnAvatarStatus2.BaseAttrib.iRunSpeed)
					{
						cnAvatarStatus2.BaseAttrib.iRunSpeed = itemElement3.m_iUp_runSpeed;
					}
				}
				iNegativeSpdBuff = 0;
				cnOwnAvatarStatus2.UpdateAttrib(null);
				break;
			case 13:
			{
				cnEvent cnEvent6 = new cnEvent(2, 4, 8);
				cnEvent6[0] = 5;
				cnEvent6[1] = false;
				cnEvent.SendEvent(cnEvent6);
				break;
			}
			case 14:
			{
				cnEvent cnEvent5 = new cnEvent(2, 4, 9);
				cnEvent5[0] = 5;
				cnEvent5[1] = false;
				cnEvent.SendEvent(cnEvent5);
				break;
			}
			}
		}
	}

	public void UpdateCashSkillBuff()
	{
		bReLoadBuffIcon = false;
		iTimeBuffCondition = 0;
		cnEvent cnEvent2 = new cnEvent();
		cnAvatarStatus cnAvatarStatus2 = GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		int priority = 0;
		cnOwnAvatarStatus cnOwnAvatarStatus2 = GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		if (cnOwnAvatarStatus2 == null)
		{
			priority = 2;
		}
		for (int i = 1; i < 26; i++)
		{
			int num = 1 << i - 1;
			if ((iCashSkillconditionBitFlag & num) != 0)
			{
				if (!(arrCashTimeBuff[i].pEffect == null))
				{
					continue;
				}
				SkillBuffElement skillBuffElement = (SkillBuffElement)TableContainer.GetTableData(12, 1, i);
				int iBuffEffect = skillBuffElement.m_iBuffEffect;
				Transform transform = null;
				Quaternion localRotation = Quaternion.identity;
				switch (i)
				{
				case 12:
				case 14:
				case 15:
				case 16:
					transform = AvatarUtil.FindObjectByName(base.transform, "state");
					break;
				case 13:
					transform = AvatarUtil.FindObjectByName(base.transform, "Bip01 Footsteps");
					break;
				case 10:
				{
					iTimeBuffCondition = 5;
					transform = AvatarUtil.FindObjectByName(base.transform, "state");
					NpcAnimation npcAnimation2 = GetComponent(typeof(NpcAnimation)) as NpcAnimation;
					if ((bool)npcAnimation2)
					{
						npcAnimation2.StandMotion();
					}
					cnAvatarAnimation cnAvatarAnimation3 = GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
					if ((bool)cnAvatarAnimation3)
					{
						cnAvatarAnimation3.Play("stun");
					}
					break;
				}
				case 19:
					transform = AvatarUtil.FindObjectByName(base.transform, "center");
					if (transform == null)
					{
						transform = AvatarUtil.FindObjectByName(base.transform, "Bip01 spine");
						if (transform == null)
						{
							transform = AvatarUtil.FindObjectByName(base.transform, "Bip01 spine1");
						}
					}
					break;
				case 11:
				{
					iTimeBuffCondition = 6;
					NpcAnimation npcAnimation = GetComponent(typeof(NpcAnimation)) as NpcAnimation;
					if ((bool)npcAnimation)
					{
						npcAnimation.StandMotion();
					}
					cnAvatarAnimation cnAvatarAnimation2 = GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
					if ((bool)cnAvatarAnimation2)
					{
						cnAvatarAnimation2.Play("sleep");
					}
					break;
				}
				}
				if (iBuffEffect == 0)
				{
					continue;
				}
				if (transform == null)
				{
					transform = base.transform;
				}
				else
				{
					localRotation = Quaternion.Euler(90f, 0f, 0f);
				}
				arrCashTimeBuff[i].pEffect = EffectController.InstantiateEffect(iBuffEffect, transform.position, transform.rotation, priority);
				if ((bool)arrCashTimeBuff[i].pEffect)
				{
					arrCashTimeBuff[i].pEffect.transform.parent = transform;
					arrCashTimeBuff[i].pEffect.transform.localRotation = localRotation;
					if (cnAvatarStatus2 == null)
					{
						NpcMoveController npcMoveController = GetComponent(typeof(NpcMoveController)) as NpcMoveController;
						if ((bool)npcMoveController)
						{
							(arrCashTimeBuff[i].pEffect.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).SetParticleScale(npcMoveController.fRadius * 2f);
						}
					}
				}
				else
				{
					bReLoadBuffIcon = true;
				}
			}
			else if (arrCashTimeBuff[i].pEffect != null)
			{
				UnityEngine.Object.Destroy(arrCashTimeBuff[i].pEffect);
				arrCashTimeBuff[i].pEffect = null;
			}
		}
	}

	public void UpdateSkillBuff()
	{
		bReLoadBuffIcon = false;
		iTimeBuffCondition = 0;
		cnEvent cnEvent2 = new cnEvent();
		cnAvatarStatus cnAvatarStatus2 = GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		if (cnAvatarStatus2 == null && (bool)base.transform)
		{
			cnEvent2.iManager = 2;
			cnEvent2.FuncNumber = 4;
			cnEvent2.ElementFuncNumber = 18;
			cnEvent2[0] = 5;
			cnEvent2[1] = base.transform;
			cnEvent.SendEvent(cnEvent2);
		}
		int priority = 0;
		cnOwnAvatarStatus cnOwnAvatarStatus2 = GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		if (cnOwnAvatarStatus2 == null)
		{
			priority = 2;
		}
		for (int i = 1; i < 26; i++)
		{
			int num = 1 << i - 1;
			if ((iSkillconditionBitFlag & num) != 0)
			{
				if (!(arrSkillTimeBuff[i].pEffect == null))
				{
					continue;
				}
				SkillBuffElement skillBuffElement = (SkillBuffElement)TableContainer.GetTableData(12, 1, i);
				int iBuffEffect = skillBuffElement.m_iBuffEffect;
				Transform transform = null;
				Quaternion localRotation = Quaternion.identity;
				switch (i)
				{
				case 12:
				case 14:
				case 15:
				case 16:
					transform = AvatarUtil.FindObjectByName(base.transform, "state");
					break;
				case 13:
					transform = AvatarUtil.FindObjectByName(base.transform, "Bip01 Footsteps");
					break;
				case 10:
				{
					iTimeBuffCondition = 5;
					transform = AvatarUtil.FindObjectByName(base.transform, "state");
					NpcAnimation npcAnimation2 = GetComponent(typeof(NpcAnimation)) as NpcAnimation;
					if ((bool)npcAnimation2)
					{
						npcAnimation2.StandMotion();
					}
					cnAvatarAnimation cnAvatarAnimation3 = GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
					if ((bool)cnAvatarAnimation3)
					{
						cnAvatarAnimation3.Play("stun");
					}
					break;
				}
				case 19:
					transform = AvatarUtil.FindObjectByName(base.transform, "center");
					if (transform == null)
					{
						transform = AvatarUtil.FindObjectByName(base.transform, "Bip01 spine");
						if (transform == null)
						{
							transform = AvatarUtil.FindObjectByName(base.transform, "Bip01 spine1");
						}
					}
					break;
				case 11:
				{
					iTimeBuffCondition = 6;
					NpcAnimation npcAnimation = GetComponent(typeof(NpcAnimation)) as NpcAnimation;
					if ((bool)npcAnimation)
					{
						npcAnimation.StandMotion();
					}
					cnAvatarAnimation cnAvatarAnimation2 = GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
					if ((bool)cnAvatarAnimation2)
					{
						cnAvatarAnimation2.Play("sleep");
					}
					break;
				}
				}
				if (iBuffEffect == 0)
				{
					continue;
				}
				if (transform == null)
				{
					transform = base.transform;
				}
				else
				{
					localRotation = Quaternion.Euler(90f, 0f, 0f);
				}
				arrSkillTimeBuff[i].pEffect = EffectController.InstantiateEffect(iBuffEffect, transform.position, transform.rotation, priority);
				if ((bool)arrSkillTimeBuff[i].pEffect)
				{
					arrSkillTimeBuff[i].pEffect.transform.parent = transform;
					arrSkillTimeBuff[i].pEffect.transform.localRotation = localRotation;
					if (cnAvatarStatus2 == null)
					{
						NpcMoveController npcMoveController = GetComponent(typeof(NpcMoveController)) as NpcMoveController;
						if ((bool)npcMoveController)
						{
							(arrSkillTimeBuff[i].pEffect.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).SetParticleScale(npcMoveController.fRadius * 2f);
						}
					}
				}
				else
				{
					bReLoadBuffIcon = true;
				}
			}
			else if (arrSkillTimeBuff[i].pEffect != null)
			{
				UnityEngine.Object.Destroy(arrSkillTimeBuff[i].pEffect);
				arrSkillTimeBuff[i].pEffect = null;
			}
		}
	}

	public void BuffTimeTick(cnEvent myevent)
	{
		cnOwnAvatarStatus cnOwnAvatarStatus2 = GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		cnAvatarStatus cnAvatarStatus2 = GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		int priority = 0;
		if (cnOwnAvatarStatus2 == null)
		{
			priority = 2;
		}
		sP_FE2CL_CHAR_TIME_BUFF_TIME_TICK sP_FE2CL_CHAR_TIME_BUFF_TIME_TICK2 = (sP_FE2CL_CHAR_TIME_BUFF_TIME_TICK)myevent[0];
		if (sP_FE2CL_CHAR_TIME_BUFF_TIME_TICK2.iTB_ID == 19)
		{
			sSkillResult_Damage sSkillResult_Damage2 = (sSkillResult_Damage)myevent[1];
			if (cnOwnAvatarStatus2 != null)
			{
				if (cnOwnAvatarStatus2.bInsMap)
				{
					SoundUtil.Playsound("Poision_Damager");
				}
				cnOwnAvatarStatus2.SetHP(sSkillResult_Damage2.iHP);
				cnEvent cnEvent2 = new cnEvent(8, 3);
				cnEvent2[0] = transform;
				cnEvent2[1] = 1;
				cnEvent2[2] = sSkillResult_Damage2.iDamage;
				cnEvent.SendEvent(cnEvent2);
				cnEvent2 = new cnEvent(2, 13);
				cnEvent2[0] = transform;
				cnEvent.SendEvent(cnEvent2);
				cnEvent2 = new cnEvent();
				cnEvent2[0] = 1;
				SendMessage("Damage", cnEvent2);
			}
			else
			{
				iCurHP = sSkillResult_Damage2.iHP;
				if (iCurHP <= 0)
				{
					DeadMotion deadMotion = GetComponent(typeof(DeadMotion)) as DeadMotion;
					if ((bool)deadMotion)
					{
						deadMotion.Dead(transform);
					}
					NpcAnimation npcAnimation = GetComponent(typeof(NpcAnimation)) as NpcAnimation;
					if ((bool)npcAnimation)
					{
						npcAnimation.DeadMotion();
					}
					cnAvatarAnimation cnAvatarAnimation2 = GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
					if ((bool)cnAvatarAnimation2)
					{
						cnAvatarAnimation2.AvatarDead();
					}
				}
			}
			if (sSkillResult_Damage2.bProtected != 0)
			{
				CharacterController characterController = GetComponent(typeof(CharacterController)) as CharacterController;
				Vector3 position = transform.position;
				if ((bool)characterController)
				{
					position += characterController.center;
				}
				else
				{
					NpcMoveController npcMoveController = GetComponent(typeof(NpcMoveController)) as NpcMoveController;
					if ((bool)npcMoveController)
					{
						position += transform.up * npcMoveController.fHeight * 0.5f;
					}
				}
				GameObject gameObject = EffectController.InstantiateEffect(iFreedomEffect, position, Quaternion.identity, priority);
				if ((bool)gameObject)
				{
					(gameObject.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).SetParticleScale(2f);
				}
				return;
			}
			CharacterController characterController2 = GetComponent(typeof(CharacterController)) as CharacterController;
			Vector3 position2 = transform.position;
			if ((bool)characterController2)
			{
				position2 += characterController2.center;
			}
			else
			{
				NpcMoveController npcMoveController2 = GetComponent(typeof(NpcMoveController)) as NpcMoveController;
				if ((bool)npcMoveController2)
				{
					position2 += transform.up * npcMoveController2.fHeight * 0.5f;
				}
			}
			EffectController.InstantiateEffect(iPoisonEffect, position2, Quaternion.identity, priority);
		}
		else if (sP_FE2CL_CHAR_TIME_BUFF_TIME_TICK2.iTB_ID == 17)
		{
			sSkillResult_DotDamage sSkillResult_DotDamage2 = (sSkillResult_DotDamage)myevent[1];
			if (cnOwnAvatarStatus2 != null)
			{
				cnFirstUseSysManager.CheckCondition(57);
				cnOwnAvatarStatus2.SetHP(sSkillResult_DotDamage2.iHP);
				cnEvent cnEvent3 = new cnEvent(8, 3);
				cnEvent3[0] = transform;
				cnEvent3[1] = 1;
				cnEvent3[2] = sSkillResult_DotDamage2.iDamage;
				cnEvent.SendEvent(cnEvent3);
				cnEvent3 = new cnEvent(2, 13);
				cnEvent3[0] = transform;
				cnEvent.SendEvent(cnEvent3);
				cnEvent3 = new cnEvent();
				cnEvent3[0] = 1;
				SendMessage("Damage", cnEvent3);
				SoundUtil.Playsound("SFX_PoisonDamage");
			}
			else
			{
				iCurHP = sSkillResult_DotDamage2.iHP;
				if (iCurHP <= 0)
				{
					DeadMotion deadMotion2 = GetComponent(typeof(DeadMotion)) as DeadMotion;
					if ((bool)deadMotion2)
					{
						deadMotion2.Dead(transform);
					}
					NpcAnimation npcAnimation2 = GetComponent(typeof(NpcAnimation)) as NpcAnimation;
					if ((bool)npcAnimation2)
					{
						npcAnimation2.DeadMotion();
					}
					cnAvatarAnimation cnAvatarAnimation3 = GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
					if ((bool)cnAvatarAnimation3)
					{
						cnAvatarAnimation3.AvatarDead();
					}
				}
			}
			if (sSkillResult_DotDamage2.bProtected != 0)
			{
				GameObject gameObject2 = EffectController.InstantiateEffect(iProtectionInfectionProtectedEffect, transform.position, Quaternion.identity, priority);
				if (cnOwnAvatarStatus2 != null)
				{
					cnOwnAvatarStatus2.aNanoBank[cnAvatarStatus2.iCurActiveNanoSlot].iStamina = sSkillResult_DotDamage2.iStamina;
					NanoContainer nanoContainer = GetComponent(typeof(NanoContainer)) as NanoContainer;
					nanoContainer.SetCurrentStamina(cnOwnAvatarStatus2.aNanoBank[cnAvatarStatus2.iCurActiveNanoSlot].iStamina);
					if (sSkillResult_DotDamage2.bNanoDeactive != 0)
					{
						cnAvatarStatus2.iCurActiveNanoSlot = -1;
						sNanoInfo info = new sNanoInfo
						{
							iNanoID = -1
						};
						if (nanoContainer != null)
						{
							nanoContainer.AddNano(info);
						}
						else
						{
							Debug.LogError("NanoContainer is null. Something is wrong here..");
						}
						cnOwnAvatarStatus2.UpdateAttrib(null);
					}
					iSkillconditionBitFlag = sSkillResult_DotDamage2.iConditionBitFlag;
					return;
				}
				if (cnAvatarStatus2 != null && sSkillResult_DotDamage2.bNanoDeactive != 0)
				{
					cnAvatarStatus2.iCurActiveNanoSlot = -1;
					sNanoInfo info2 = new sNanoInfo
					{
						iNanoID = -1
					};
					NanoContainer nanoContainer2 = GetComponent(typeof(NanoContainer)) as NanoContainer;
					if (nanoContainer2 != null)
					{
						nanoContainer2.AddNano(info2);
					}
					else
					{
						Debug.LogError("NanoContainer is null. Something is wrong here..");
					}
					cnAvatarStatus2.UpdateAttribute();
				}
				iSkillconditionBitFlag = sSkillResult_DotDamage2.iConditionBitFlag;
				UpdateSkillBuff();
				return;
			}
			CharacterController characterController3 = GetComponent(typeof(CharacterController)) as CharacterController;
			Vector3 position3 = transform.position;
			if ((bool)characterController3)
			{
				position3 += characterController3.center;
			}
			else
			{
				NpcMoveController npcMoveController3 = GetComponent(typeof(NpcMoveController)) as NpcMoveController;
				if ((bool)npcMoveController3)
				{
					position3 += transform.up * npcMoveController3.fHeight * 0.5f;
				}
			}
			EffectController.InstantiateEffect(iPoisonEffect, position3, Quaternion.identity, priority);
		}
		else
		{
			if (sP_FE2CL_CHAR_TIME_BUFF_TIME_TICK2.iTB_ID != 24)
			{
				return;
			}
			sSkillResult_Heal_HP sSkillResult_Heal_HP2 = (sSkillResult_Heal_HP)myevent[1];
			if (cnOwnAvatarStatus2 != null)
			{
				if (cnOwnAvatarStatus2.bInsMap)
				{
					SoundUtil.Playsound("Healing_Pool");
				}
				cnOwnAvatarStatus2.SetHP(sSkillResult_Heal_HP2.iHP);
				cnEvent cnEvent4 = new cnEvent(8, 3);
				cnEvent4[0] = transform;
				cnEvent4[1] = 2;
				cnEvent4[2] = sSkillResult_Heal_HP2.iHealHP;
				cnEvent.SendEvent(cnEvent4);
			}
			else
			{
				iCurHP = sSkillResult_Heal_HP2.iHP;
			}
			CharacterController characterController4 = GetComponent(typeof(CharacterController)) as CharacterController;
			Vector3 position4 = transform.position;
			if ((bool)characterController4)
			{
				position4 += characterController4.center;
			}
			else
			{
				NpcMoveController npcMoveController4 = GetComponent(typeof(NpcMoveController)) as NpcMoveController;
				if ((bool)npcMoveController4)
				{
					position4 += transform.up * npcMoveController4.fHeight * 0.5f;
				}
			}
			EffectController.InstantiateEffect(iHealEffect, position4, Quaternion.identity, priority);
		}
	}

	public void ProcessSkillResult(cnEvent myevent)
	{
		int num = (int)myevent[2];
		int num2 = 0;
		Transform transform = (Transform)myevent[1];
		if (transform != null)
		{
			Status status = transform.GetComponent(typeof(Status)) as Status;
			if (status != null)
			{
				num2 = status.iID;
			}
		}
		cnOwnAvatarStatus cnOwnAvatarStatus2 = GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		cnAvatarStatus cnAvatarStatus2 = GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		cnEvent cnEvent2 = new cnEvent();
		switch (num)
		{
		case 1:
		{
			sSkillResult_Damage sSkillResult_Damage2 = (sSkillResult_Damage)myevent[0];
			if (cnOwnAvatarStatus2 != null)
			{
				cnEvent2 = new cnEvent(2, 13);
				cnEvent2[0] = base.transform;
				cnEvent.SendEvent(cnEvent2);
				cnOwnAvatarStatus2.SetHP(sSkillResult_Damage2.iHP);
			}
			else
			{
				iCurHP = sSkillResult_Damage2.iHP;
				if (iCurHP <= 0)
				{
					DeadMotion deadMotion = GetComponent(typeof(DeadMotion)) as DeadMotion;
					if ((bool)deadMotion)
					{
						deadMotion.Dead(base.transform);
					}
					NpcAnimation npcAnimation = GetComponent(typeof(NpcAnimation)) as NpcAnimation;
					if ((bool)npcAnimation)
					{
						npcAnimation.DeadMotion();
					}
					cnAvatarAnimation cnAvatarAnimation2 = GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
					if ((bool)cnAvatarAnimation2)
					{
						cnAvatarAnimation2.AvatarDead();
					}
				}
			}
			if (sSkillResult_Damage2.bProtected <= 0)
			{
				break;
			}
			CharacterController characterController = GetComponent(typeof(CharacterController)) as CharacterController;
			Vector3 position = base.transform.position;
			if ((bool)characterController)
			{
				position += characterController.center;
			}
			else
			{
				NpcMoveController npcMoveController = GetComponent(typeof(NpcMoveController)) as NpcMoveController;
				if ((bool)npcMoveController)
				{
					position += base.transform.up * npcMoveController.fHeight * 0.5f;
				}
			}
			GameObject gameObject2 = EffectController.InstantiateEffect(iFreedomEffect, position, Quaternion.identity);
			if ((bool)gameObject2)
			{
				(gameObject2.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).SetParticleScale(2f);
			}
			break;
		}
		case 2:
		case 34:
		{
			sSkillResult_Heal_HP sSkillResult_Heal_HP3 = (sSkillResult_Heal_HP)myevent[0];
			if (cnOwnAvatarStatus2 != null)
			{
				cnOwnAvatarStatus2.SetHP(sSkillResult_Heal_HP3.iHP);
			}
			else
			{
				iCurHP = sSkillResult_Heal_HP3.iHP;
			}
			break;
		}
		case 6:
		{
			sSkillResult_Heal_Stamina sSkillResult_Heal_Stamina2 = (sSkillResult_Heal_Stamina)myevent[0];
			if (cnOwnAvatarStatus2 != null)
			{
				ref sNano reference = ref cnOwnAvatarStatus2.aNanoBank[sSkillResult_Heal_Stamina2.Nano.iID];
				reference = sSkillResult_Heal_Stamina2.Nano;
			}
			NanoContainer nanoContainer5 = GetComponent(typeof(NanoContainer)) as NanoContainer;
			if (nanoContainer5 != null)
			{
				nanoContainer5.SetCurrentStamina(sSkillResult_Heal_Stamina2.Nano.iStamina);
			}
			break;
		}
		case 3:
		case 4:
		case 5:
		case 8:
		{
			sSkillResult_Damage_N_Debuff sSkillResult_Damage_N_Debuff2 = (sSkillResult_Damage_N_Debuff)myevent[0];
			if (cnOwnAvatarStatus2 != null)
			{
				cnOwnAvatarStatus2.SetHP(sSkillResult_Damage_N_Debuff2.iHP);
				cnEvent2 = new cnEvent(2, 13);
				cnEvent2[0] = base.transform;
				cnEvent.SendEvent(cnEvent2);
				if (num == 8)
				{
					cnFirstUseSysManager.CheckCondition(59);
				}
			}
			else
			{
				iCurHP = sSkillResult_Damage_N_Debuff2.iHP;
				if (iCurHP <= 0)
				{
					DeadMotion deadMotion3 = GetComponent(typeof(DeadMotion)) as DeadMotion;
					if ((bool)deadMotion3)
					{
						deadMotion3.Dead(base.transform);
					}
					NpcAnimation npcAnimation3 = GetComponent(typeof(NpcAnimation)) as NpcAnimation;
					if ((bool)npcAnimation3)
					{
						npcAnimation3.DeadMotion();
					}
					cnAvatarAnimation cnAvatarAnimation4 = GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
					if ((bool)cnAvatarAnimation4)
					{
						cnAvatarAnimation4.AvatarDead();
					}
				}
				else
				{
					iSkillconditionBitFlag = sSkillResult_Damage_N_Debuff2.iConditionBitFlag;
					UpdateSkillBuff();
				}
			}
			if (sSkillResult_Damage_N_Debuff2.bProtected > 0)
			{
				GameObject gameObject5 = EffectController.InstantiateEffect(iFreedomEffect, base.transform.position, Quaternion.identity);
				if (cnOwnAvatarStatus2 != null)
				{
					NanoContainer nanoContainer3 = GetComponent(typeof(NanoContainer)) as NanoContainer;
					if (cnAvatarStatus2.iCurActiveNanoSlot >= 0 && (bool)nanoContainer3)
					{
						cnOwnAvatarStatus2.aNanoBank[cnAvatarStatus2.iCurActiveNanoSlot].iStamina = sSkillResult_Damage_N_Debuff2.iStamina;
						nanoContainer3.SetCurrentStamina(cnOwnAvatarStatus2.aNanoBank[cnAvatarStatus2.iCurActiveNanoSlot].iStamina);
					}
					if (sSkillResult_Damage_N_Debuff2.bNanoDeactive != 0)
					{
						cnAvatarStatus2.iCurActiveNanoSlot = -1;
						sNanoInfo info3 = new sNanoInfo
						{
							iNanoID = -1
						};
						if (nanoContainer3 != null)
						{
							nanoContainer3.AddNano(info3);
						}
						else
						{
							Debug.LogError("NanoContainer is null. Something is wrong here..");
						}
						cnOwnAvatarStatus2.UpdateAttrib(null);
					}
					iSkillconditionBitFlag = sSkillResult_Damage_N_Debuff2.iConditionBitFlag;
					break;
				}
				if (cnAvatarStatus2 != null && sSkillResult_Damage_N_Debuff2.bNanoDeactive != 0)
				{
					cnAvatarStatus2.iCurActiveNanoSlot = -1;
					sNanoInfo info4 = new sNanoInfo
					{
						iNanoID = -1
					};
					NanoContainer nanoContainer4 = GetComponent(typeof(NanoContainer)) as NanoContainer;
					if (nanoContainer4 != null)
					{
						nanoContainer4.AddNano(info4);
					}
					else
					{
						Debug.LogError("NanoContainer is null. Something is wrong here..");
					}
					cnAvatarStatus2.UpdateAttribute();
				}
				iSkillconditionBitFlag = sSkillResult_Damage_N_Debuff2.iConditionBitFlag;
				UpdateSkillBuff();
			}
			else
			{
				ProcessInstantBuffEffect(num);
			}
			break;
		}
		case 10:
		case 11:
		case 12:
		case 14:
		case 15:
		case 16:
		case 17:
		case 18:
		case 19:
		case 20:
		case 23:
		case 25:
		case 31:
		case 32:
		case 33:
		case 35:
		{
			sSkillResult_Buff sSkillResult_Buff2 = (sSkillResult_Buff)myevent[0];
			if (sSkillResult_Buff2.bProtected > 0)
			{
				CharacterController characterController3 = GetComponent(typeof(CharacterController)) as CharacterController;
				Vector3 position3 = base.transform.position;
				if (characterController3 == null)
				{
					NpcMoveController npcMoveController3 = GetComponent(typeof(NpcMoveController)) as NpcMoveController;
					position3 += base.transform.up * npcMoveController3.fHeight * 0.5f;
				}
				else
				{
					position3 += characterController3.center;
				}
				GameObject gameObject4 = EffectController.InstantiateEffect(iFreedomEffect, position3, Quaternion.identity);
				if ((bool)gameObject4)
				{
					(gameObject4.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).SetParticleScale(2f);
				}
			}
			else
			{
				ProcessInstantBuffEffect(num);
			}
			if (cnOwnAvatarStatus2 == null)
			{
				iSkillconditionBitFlag = sSkillResult_Buff2.iConditionBitFlag;
				UpdateSkillBuff();
			}
			break;
		}
		case 30:
		{
			if (num2 == iID)
			{
				sSkillResult_Heal_HP sSkillResult_Heal_HP2 = (sSkillResult_Heal_HP)myevent[0];
				if (cnOwnAvatarStatus2 != null)
				{
					cnOwnAvatarStatus2.SetHP(sSkillResult_Heal_HP2.iHP);
					cnEvent2 = new cnEvent(2, 13);
					cnEvent2[0] = base.transform;
					cnEvent.SendEvent(cnEvent2);
				}
				else
				{
					iCurHP = sSkillResult_Heal_HP2.iHP;
				}
				break;
			}
			sSkillResult_Damage sSkillResult_Damage3 = (sSkillResult_Damage)myevent[0];
			if (cnOwnAvatarStatus2 != null)
			{
				cnOwnAvatarStatus2.SetHP(sSkillResult_Damage3.iHP);
				cnEvent2 = new cnEvent(2, 13);
				cnEvent2[0] = base.transform;
				cnEvent.SendEvent(cnEvent2);
			}
			else
			{
				iCurHP = sSkillResult_Damage3.iHP;
				if (iCurHP <= 0)
				{
					DeadMotion deadMotion2 = GetComponent(typeof(DeadMotion)) as DeadMotion;
					if ((bool)deadMotion2)
					{
						deadMotion2.Dead(base.transform);
					}
					NpcAnimation npcAnimation2 = GetComponent(typeof(NpcAnimation)) as NpcAnimation;
					if ((bool)npcAnimation2)
					{
						npcAnimation2.DeadMotion();
					}
					cnAvatarAnimation cnAvatarAnimation3 = GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
					if ((bool)cnAvatarAnimation3)
					{
						cnAvatarAnimation3.AvatarDead();
					}
				}
			}
			if (sSkillResult_Damage3.bProtected > 0)
			{
				CharacterController characterController2 = GetComponent(typeof(CharacterController)) as CharacterController;
				Vector3 position2 = base.transform.position;
				if (characterController2 == null)
				{
					NpcMoveController npcMoveController2 = GetComponent(typeof(NpcMoveController)) as NpcMoveController;
					position2 += base.transform.up * npcMoveController2.fHeight * 0.5f;
				}
				else
				{
					position2 += characterController2.center;
				}
				GameObject gameObject3 = EffectController.InstantiateEffect(iFreedomEffect, position2, Quaternion.identity);
				if ((bool)gameObject3)
				{
					(gameObject3.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).SetParticleScale(2f);
				}
			}
			break;
		}
		case 29:
			if (num2 == iID)
			{
				cnAvatarAnimation cnAvatarAnimation5 = GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
				if ((bool)cnAvatarAnimation5)
				{
					cnAvatarAnimation5.AvatarJump();
				}
			}
			break;
		case 28:
			num2 = (int)myevent[3];
			if (num2 != iID && cnOwnAvatarStatus2 != null && !cnOwnAvatarStatus2.bRecallLock)
			{
				sSkillResult_Move sSkillResult_Move2 = (sSkillResult_Move)myevent[0];
				GameObject pMode = GameObject.Find("MainGame");
				cnEvent cnEvent3 = new cnEvent(13, 16);
				cnEvent3[0] = iUniqueID;
				cnEvent.SendEvent(cnEvent3);
				sPCGroupMemberInfo sPCGroupMemberInfo2 = (sPCGroupMemberInfo)cnEvent3[0];
				string outstring = $"{sPCGroupMemberInfo2.szFirstName} {sPCGroupMemberInfo2.szLastName} is trying to recall you. Accept?";
				cnGUINanocom.SendMessageBox(pMode, 0, outstring, 16, (object)num2, "RecallOk", "RecallNo", (string[])null);
				cnOwnAvatarStatus2.bRecallLock = true;
				Transform player = UserContainer.GetPlayer();
				if ((bool)player)
				{
					cnAvatarThirdPersonMove cnAvatarThirdPersonMove2 = player.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
					cnAvatarThirdPersonMove2.bEnableSendPacket = false;
				}
			}
			break;
		case 26:
			if (cnOwnAvatarStatus2 != null && num2 != iID && iCurHP <= 0)
			{
				cnOwnAvatarStatus2.bPhoenixSkill = true;
			}
			break;
		case 21:
		{
			sSkillResult_BatteryDrain sSkillResult_BatteryDrain2 = (sSkillResult_BatteryDrain)myevent[0];
			cnFirstUseSysManager.CheckCondition(60);
			if ((bool)cnOwnAvatarStatus2)
			{
				cnOwnAvatarStatus2.iBatteryNano = sSkillResult_BatteryDrain2.iBatteryN;
				cnOwnAvatarStatus2.iBatteryWpn = sSkillResult_BatteryDrain2.iBatteryW;
				cnEvent2 = new cnEvent(2, 13);
				cnEvent2[0] = base.transform;
				cnEvent.SendEvent(cnEvent2);
			}
			if (sSkillResult_BatteryDrain2.bProtected > 0)
			{
				GameObject gameObject = EffectController.InstantiateEffect(iProtectionBatteryProtectedEffect, base.transform.position, Quaternion.identity);
				if (cnOwnAvatarStatus2 != null)
				{
					cnOwnAvatarStatus2.aNanoBank[cnAvatarStatus2.iCurActiveNanoSlot].iStamina = sSkillResult_BatteryDrain2.iStamina;
					NanoContainer nanoContainer = GetComponent(typeof(NanoContainer)) as NanoContainer;
					nanoContainer.SetCurrentStamina(cnOwnAvatarStatus2.aNanoBank[cnAvatarStatus2.iCurActiveNanoSlot].iStamina);
					if (sSkillResult_BatteryDrain2.bNanoDeactive != 0)
					{
						cnAvatarStatus2.iCurActiveNanoSlot = -1;
						sNanoInfo info = new sNanoInfo
						{
							iNanoID = -1
						};
						if (nanoContainer != null)
						{
							nanoContainer.AddNano(info);
						}
						else
						{
							Debug.LogError("NanoContainer is null. Something is wrong here..");
						}
						cnOwnAvatarStatus2.UpdateAttrib(null);
					}
					iSkillconditionBitFlag = sSkillResult_BatteryDrain2.iConditionBitFlag;
					break;
				}
				if (cnAvatarStatus2 != null && sSkillResult_BatteryDrain2.bNanoDeactive != 0)
				{
					cnAvatarStatus2.iCurActiveNanoSlot = -1;
					sNanoInfo info2 = new sNanoInfo
					{
						iNanoID = -1
					};
					NanoContainer nanoContainer2 = GetComponent(typeof(NanoContainer)) as NanoContainer;
					if (nanoContainer2 != null)
					{
						nanoContainer2.AddNano(info2);
					}
					else
					{
						Debug.LogError("NanoContainer is null. Something is wrong here..");
					}
					cnAvatarStatus2.UpdateAttribute();
				}
				iSkillconditionBitFlag = sSkillResult_BatteryDrain2.iConditionBitFlag;
				UpdateSkillBuff();
			}
			else
			{
				ProcessInstantBuffEffect(num);
			}
			break;
		}
		}
	}

	public void ProcessCorruptionSkillResult(cnEvent myevent)
	{
		sCAttackResult sCAttackResult2 = (sCAttackResult)myevent[0];
		cnOwnAvatarStatus cnOwnAvatarStatus2 = GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		cnAvatarStatus cnAvatarStatus2 = GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		cnEvent cnEvent2 = new cnEvent();
		iSkillconditionBitFlag = sCAttackResult2.iConditionBitFlag;
		if ((bool)cnAvatarStatus2)
		{
			cnAvatarStatus2.iCurActiveNanoSlot = sCAttackResult2.iActiveNanoSlotNum;
			NanoContainer nanoContainer = GetComponent(typeof(NanoContainer)) as NanoContainer;
			if (nanoContainer != null)
			{
				if (sCAttackResult2.iActiveNanoSlotNum >= 0)
				{
					nanoContainer.SetCurrentStamina(sCAttackResult2.iNanoStamina);
				}
				if (sCAttackResult2.bNanoDeactive == 1)
				{
					cnAvatarStatus2.iCurActiveNanoSlot = -1;
					nanoContainer.AddNano(new sNanoInfo
					{
						iNanoID = -1
					});
					if ((bool)cnOwnAvatarStatus2)
					{
						cnOwnAvatarStatus2.UpdateAttrib(null);
					}
					else
					{
						cnAvatarStatus2.UpdateAttribute();
					}
				}
				if ((sCAttackResult2.iHitFlag & 4) != 0)
				{
					nanoContainer.RPSDamage(2);
				}
				else if ((sCAttackResult2.iHitFlag & 8) != 0)
				{
					nanoContainer.RPSDamage(1);
				}
				else if ((sCAttackResult2.iHitFlag & 0x10) != 0)
				{
					nanoContainer.RPSDamage(3);
				}
			}
			if (cnOwnAvatarStatus2 == null && sCAttackResult2.eCSTB___Del > 0)
			{
				UpdateSkillBuff();
			}
		}
		if ((bool)cnOwnAvatarStatus2)
		{
			cnEvent2 = new cnEvent(2, 13);
			cnEvent2[0] = transform;
			cnEvent.SendEvent(cnEvent2);
			cnOwnAvatarStatus2.SetHP(sCAttackResult2.iHP);
			cnOwnAvatarStatus2.aNanoBank[sCAttackResult2.iNanoID].iStamina = sCAttackResult2.iNanoStamina;
			NanoContainer nanoContainer2 = GetComponent(typeof(NanoContainer)) as NanoContainer;
			nanoContainer2.SetCurrentStamina(cnOwnAvatarStatus2.aNanoBank[sCAttackResult2.iNanoID].iStamina);
		}
		else
		{
			iCurHP = sCAttackResult2.iHP;
			if (iCurHP <= 0)
			{
				DeadMotion deadMotion = GetComponent(typeof(DeadMotion)) as DeadMotion;
				if ((bool)deadMotion)
				{
					deadMotion.Dead(transform);
				}
				NpcAnimation npcAnimation = GetComponent(typeof(NpcAnimation)) as NpcAnimation;
				if ((bool)npcAnimation)
				{
					npcAnimation.DeadMotion();
				}
				cnAvatarAnimation cnAvatarAnimation2 = GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
				if ((bool)cnAvatarAnimation2)
				{
					cnAvatarAnimation2.AvatarDead();
				}
			}
			else
			{
				NpcAnimation npcAnimation2 = GetComponent(typeof(NpcAnimation)) as NpcAnimation;
				if ((bool)npcAnimation2)
				{
					npcAnimation2.DamageMotion();
				}
			}
		}
		if (sCAttackResult2.bProtected > 0)
		{
			CharacterController characterController = GetComponent(typeof(CharacterController)) as CharacterController;
			Vector3 position = transform.position;
			if (characterController == null)
			{
				NpcMoveController npcMoveController = GetComponent(typeof(NpcMoveController)) as NpcMoveController;
				position += transform.up * npcMoveController.fHeight * 0.5f;
			}
			else
			{
				position += characterController.center;
			}
			GameObject gameObject = EffectController.InstantiateEffect(iFreedomEffect, position, Quaternion.identity);
			if ((bool)gameObject)
			{
				(gameObject.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).SetParticleScale(2f);
			}
		}
	}

	public int GetSkillBuff(int iSkillType)
	{
		int result = 0;
		switch (iSkillType)
		{
		case 11:
			result = 1;
			break;
		case 10:
			result = 3;
			break;
		case 12:
			result = 4;
			break;
		case 16:
			result = 5;
			break;
		case 17:
			result = 6;
			break;
		case 18:
			result = 7;
			break;
		case 5:
			result = 8;
			break;
		case 4:
			result = 11;
			break;
		case 14:
			result = 13;
			break;
		case 15:
			result = 14;
			break;
		case 19:
			result = 15;
			break;
		case 20:
			result = 16;
			break;
		case 23:
			result = 17;
			break;
		case 25:
			result = 18;
			break;
		case 31:
			result = 19;
			break;
		case 32:
			result = 20;
			break;
		case 35:
			result = 24;
			break;
		case 33:
			result = 21;
			break;
		}
		return result;
	}

	public void ProcessInstantBuffEffect(int iSkillType)
	{
		int num = 0;
		num = GetSkillBuff(iSkillType);
		SkillBuffElement skillBuffElement = (SkillBuffElement)TableContainer.GetTableData(12, 1, num);
		int iBuffEffectInstant = skillBuffElement.m_iBuffEffectInstant;
		if (iBuffEffectInstant != 0)
		{
			cnOwnAvatarStatus cnOwnAvatarStatus2 = GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			if (cnOwnAvatarStatus2 == null)
			{
				StartCoroutine(LoadBuffEffectPriority(iBuffEffectInstant, num, 2));
			}
			else
			{
				StartCoroutine(LoadBuffEffectPriority(iBuffEffectInstant, num, 0));
			}
		}
	}

	private IEnumerator LoadBuffEffectPriority(int iNum, int iBuffNumber, int iPriority)
	{
		_ = 344;
		_003C_003Ec__CompilerGenerated102 obj = new _003C_003Ec__CompilerGenerated102(0, this);
		obj._003C103_003AiNum_003E = iNum;
		obj._003C103_003AiBuffNumber_003E = iBuffNumber;
		obj._003C103_003AiPriority_003E = iPriority;
		return obj;
	}

	public void SetStreetStore(int flag)
	{
		PrintName printName = GetComponent(typeof(PrintName)) as PrintName;
		switch (flag)
		{
		case 6:
			storeState = eStoreState.eStoreReady;
			if (printName != null)
			{
				printName.SetStoreFlag((int)storeState);
			}
			break;
		case 7:
			storeState = eStoreState.eStoreOpen;
			if (printName != null)
			{
				printName.SetStoreFlag((int)storeState);
			}
			break;
		case 0:
			storeState = eStoreState.eStoreNone;
			if (printName != null)
			{
				printName.SetStoreFlag((int)storeState);
			}
			break;
		}
	}
}

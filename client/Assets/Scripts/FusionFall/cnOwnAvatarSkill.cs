using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

public class cnOwnAvatarSkill : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated154
	{
		internal cnOwnAvatarSkill _003C155_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated154(cnOwnAvatarSkill parent)
		{
			_003C155_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CCacuSkillReady_003Ec__762<T>(ClassSkillManagerElement el)
		{
			return el.m_iSkillbutton == _003C155_003A_003C_003ETHIS_003E.iSkillButton && el.m_iConditionSkill == _003C155_003A_003C_003ETHIS_003E.iCurSkill && el.m_iKeyMaxtime < _003C155_003A_003C_003ETHIS_003E.time && el.m_iKeyMintime > _003C155_003A_003C_003ETHIS_003E.time;
		}

		[CompilerGenerated]
		internal bool _003CCacuSkillReady_003Ec__763<T>(ClassSkillManagerElement el)
		{
			return el.m_iSkillbutton == _003C155_003A_003C_003ETHIS_003E.iSkillButton && el.m_iConditionSkill == _003C155_003A_003C_003ETHIS_003E.iCurSkill;
		}
	}

	public const int Max_Skill = 32;

	private float[] SkillCoolTime = new float[32];

	private int iCurSkill;

	private int iNextSkill;

	private cnAvatarThirdPersonMove move;

	private cnAvatarAnimation ani;

	private cnAvatarAttack att;

	private cnAvatarStatus avstatus;

	private ClassSkillTableScript classSkillScript;

	private Status status;

	private cnOwnAvatarStatus ownstatus;

	private NpcContainer pNpcContainer;

	private UserContainer pUserContainer;

	private CnGuiMonster_info mobinfo;

	private ClassSkillManagerElement curSkillMannager;

	private ClassSkillManagerElement nextSkillManager;

	private ClassSkilElement SkillEle;

	private int iSkillButton;

	private int time;

	private List<ClassSkillManagerElement> mgList = new List<ClassSkillManagerElement>();

	private SearchList targetList = new SearchList();

	public int CurSkill
	{
		get
		{
			return iCurSkill;
		}
		set
		{
			CurSkill = value;
		}
	}

	public void Start()
	{
		ani = GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
		move = GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
		att = GetComponent(typeof(cnAvatarAttack)) as cnAvatarAttack;
		avstatus = GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		status = GetComponent(typeof(Status)) as Status;
		ownstatus = GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		GameObject manager = GlobalManager.GetManager(5);
		pUserContainer = manager.GetComponent(typeof(UserContainer)) as UserContainer;
		manager = GlobalManager.GetManager(4);
		pNpcContainer = manager.GetComponent(typeof(NpcContainer)) as NpcContainer;
		mobinfo = Object.FindObjectOfType(typeof(CnGuiMonster_info)) as CnGuiMonster_info;
		if (classSkillScript == null)
		{
			cnEvent cnEvent2 = new cnEvent(1, 0);
			cnEvent.SendEvent(cnEvent2, TableContainer.TableObject.ClassSkillTable);
			classSkillScript = (ClassSkillTableScript)cnEvent2[0];
			mgList.Clear();
			ClassSkillManagerElement[] pSkillManagerData = classSkillScript.m_pSkillManagerData;
			int num = pSkillManagerData.Length;
			for (int i = 0; i < num; i++)
			{
				ClassSkillManagerElement item = pSkillManagerData[i];
				mgList.Add(item);
			}
		}
	}

	public void SetAvatar(Transform t)
	{
	}

	private void OnGUI()
	{
		if (iCurSkill == 1 || iCurSkill == 3)
		{
			Rect rect = new Rect(0f, 0f, Screen.width, Screen.height);
		}
	}

	private void SkillUse()
	{
		int iSkillNumber = SkillEle.m_iSkillNumber;
		if (iSkillNumber <= 0)
		{
			return;
		}
		ClassSkilElement skillEle = SkillEle;
		if (skillEle == null)
		{
			return;
		}
		cnEvent cnEvent2 = new cnEvent(3, 2);
		sP_CL2FE_REQ_NANO_SKILL_USE sP_CL2FE_REQ_NANO_SKILL_USE2 = default;
		csSocketData csSocketData2 = new csSocketData();
		sP_CL2FE_REQ_NANO_SKILL_USE2.iTargetCnt = 0;
		sP_CL2FE_REQ_NANO_SKILL_USE2.iBulletID = -1;
		sP_CL2FE_REQ_NANO_SKILL_USE2.iArg1 = 0;
		targetList.Clear();
		if (skillEle.m_iEffectType == 1)
		{
			if (skillEle.m_iEffectTarget == 1)
			{
				if (skillEle.m_iTargetType == 1)
				{
					if (mobinfo.InfoAvatar != null)
					{
						Status status = mobinfo.InfoAvatar.GetComponent(typeof(Status)) as Status;
						if (status.fDistance <= CoordUtil.Distance_SToC(skillEle.m_iEffectRange) && status.iTeam > 1)
						{
							sP_CL2FE_REQ_NANO_SKILL_USE2.iArg1 = status.iID;
							targetList.Add(mobinfo.InfoAvatar);
						}
					}
				}
				else if (skillEle.m_iTargetType == 2)
				{
					if (mobinfo.InfoAvatar != null)
					{
						Status status2 = mobinfo.InfoAvatar.GetComponent(typeof(Status)) as Status;
						if (status2.fDistance <= CoordUtil.Distance_SToC(skillEle.m_iEffectRange) && status2.iTeam == 1)
						{
							sP_CL2FE_REQ_NANO_SKILL_USE2.iArg1 = status2.iID;
							targetList.Add(mobinfo.InfoAvatar);
						}
					}
				}
				else if (skillEle.m_iTargetType == 3)
				{
					Logger.Log("Error!! Not valid skill target type");
				}
			}
			else if (skillEle.m_iEffectTarget == 2)
			{
				if (skillEle.m_iSkillType == 29)
				{
					cnAvatarThirdPersonMove cnAvatarThirdPersonMove2 = GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
					if (!GameCondition.IsCoolTime(6 + avstatus.iCurActiveNanoSlot) && cnAvatarThirdPersonMove2.JumpFlag)
					{
						sP_CL2FE_REQ_NANO_SKILL_USE2.iArg1 = this.status.iID;
						targetList.Add(base.transform);
						int num = 1 << 21 + avstatus.iCurActiveNanoSlot;
						if ((this.status.iSkillconditionBitFlag & num) > 0)
						{
							int iValue = this.status.arrSkillTimeBuff[21 + avstatus.iCurActiveNanoSlot].Buff.iValue;
							cnAvatarThirdPersonMove2.Jump(CoordUtil.Distance_SToC(avstatus.CurAttrib.iJumpHeight) + CoordUtil.Distance_SToC(skillEle.m_iValueA[iValue]));
						}
						else
						{
							cnAvatarThirdPersonMove2.Jump(CoordUtil.Distance_SToC(avstatus.CurAttrib.iJumpHeight) + CoordUtil.Distance_SToC(skillEle.m_iValueA[0]));
						}
					}
				}
				else if (skillEle.m_iSkillType == 27 || skillEle.m_iSkillType == 28)
				{
					if (ownstatus.bInsMap && ownstatus.iRXCom != 0 && !GameCondition.IsCoolTime(6 + avstatus.iCurActiveNanoSlot))
					{
						sP_CL2FE_REQ_NANO_SKILL_USE2.iArg1 = this.status.iID;
						targetList.Add(base.transform);
						cnAvatarThirdPersonMove cnAvatarThirdPersonMove3 = GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
						cnAvatarThirdPersonMove3.bEnableSendPacket = false;
					}
					else if (!GameCondition.IsCoolTime(6 + avstatus.iCurActiveNanoSlot))
					{
						if (!ownstatus.bInsMap)
						{
							cnSystemMessageManager.SendSystemMessageBox(gameObject, 217, "", "", (string[])null);
						}
						else if (ownstatus.iRXCom == 0)
						{
							cnSystemMessageManager.SendSystemMessageBox(gameObject, 218, "", "", (string[])null);
						}
					}
				}
				else
				{
					sP_CL2FE_REQ_NANO_SKILL_USE2.iArg1 = this.status.iID;
					targetList.Add(base.transform);
				}
			}
			else if (skillEle.m_iEffectTarget == 3)
			{
				if (skillEle.m_iTargetType == 1)
				{
					if (mobinfo.InfoAvatar != null)
					{
						Status status3 = mobinfo.InfoAvatar.GetComponent(typeof(Status)) as Status;
						if (status3.iTeam > 1)
						{
							pNpcContainer.GetSkillConeList(targetList, skillEle.m_iEffectAngle, CoordUtil.Distance_SToC(skillEle.m_iEffectRange), base.transform);
							if (targetList.IsMember(mobinfo.InfoAvatar))
							{
								sP_CL2FE_REQ_NANO_SKILL_USE2.iArg1 = status3.iID;
								targetList.Insert(mobinfo.InfoAvatar);
							}
							else
							{
								targetList.Clear();
							}
						}
					}
				}
				else if (skillEle.m_iTargetType == 2)
				{
					if (mobinfo.InfoAvatar != null)
					{
						Status status4 = mobinfo.InfoAvatar.GetComponent(typeof(Status)) as Status;
						if (this.status.iTeam == 1)
						{
							pUserContainer.GetSkillConeList(targetList, skillEle.m_iEffectAngle, CoordUtil.Distance_SToC(skillEle.m_iEffectRange), base.transform);
							if (targetList.IsMember(mobinfo.InfoAvatar))
							{
								sP_CL2FE_REQ_NANO_SKILL_USE2.iArg1 = status4.iID;
								targetList.Insert(mobinfo.InfoAvatar);
							}
							else
							{
								targetList.Clear();
							}
						}
					}
				}
				else if (skillEle.m_iTargetType == 3)
				{
					Logger.Log("Error!! not a valid skill target type");
				}
			}
			else if (skillEle.m_iEffectTarget == 4)
			{
				Logger.Log("Something wrong!!! Not a valid skill target type!!!");
			}
			else if (skillEle.m_iEffectTarget == 5)
			{
				sP_CL2FE_REQ_NANO_SKILL_USE2.iArg1 = this.status.iID;
				if (skillEle.m_iTargetType == 1)
				{
					pNpcContainer.GetNearListMobTeam(targetList, base.transform.position, CoordUtil.Distance_SToC(skillEle.m_iEffectArea));
				}
				else if (skillEle.m_iTargetType == 2)
				{
					targetList.Add(base.transform);
					pUserContainer.GetNearListAnyTeam(targetList, base.transform.position, CoordUtil.Distance_SToC(skillEle.m_iEffectArea));
				}
				else if (skillEle.m_iTargetType == 3)
				{
					targetList.Add(base.transform);
				}
			}
			else if (skillEle.m_iEffectTarget == 6)
			{
				if (skillEle.m_iTargetType == 1)
				{
					if (mobinfo.InfoAvatar != null)
					{
						Status status5 = mobinfo.InfoAvatar.GetComponent(typeof(Status)) as Status;
						if (status5.iTeam > 1)
						{
							pNpcContainer.GetNearListMobTeam(targetList, mobinfo.InfoAvatar.position, CoordUtil.Distance_SToC(skillEle.m_iEffectArea));
							targetList.Insert(mobinfo.InfoAvatar);
							sP_CL2FE_REQ_NANO_SKILL_USE2.iArg1 = status5.iID;
						}
					}
				}
				else if (skillEle.m_iTargetType == 2)
				{
					if (mobinfo.InfoAvatar != null)
					{
						Status status6 = mobinfo.InfoAvatar.GetComponent(typeof(Status)) as Status;
						if (this.status.iTeam == 1)
						{
							pUserContainer.GetNearListAnyTeam(targetList, mobinfo.InfoAvatar.position, CoordUtil.Distance_SToC(skillEle.m_iEffectArea));
							targetList.Insert(mobinfo.InfoAvatar);
							sP_CL2FE_REQ_NANO_SKILL_USE2.iArg1 = status6.iID;
						}
					}
				}
				else if (skillEle.m_iTargetType == 3)
				{
					Logger.Log("Error!! Not a valid skill target type");
				}
			}
			if (targetList.iCount > 0)
			{
				if (targetList.iCount > skillEle.m_iTargetNumber)
				{
					sP_CL2FE_REQ_NANO_SKILL_USE2.iTargetCnt = skillEle.m_iTargetNumber;
				}
				else
				{
					sP_CL2FE_REQ_NANO_SKILL_USE2.iTargetCnt = targetList.iCount;
				}
				csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_NANO_SKILL_USE)) + 4 * sP_CL2FE_REQ_NANO_SKILL_USE2.iTargetCnt, 318767121);
				csSocketData2.SetStruct(sP_CL2FE_REQ_NANO_SKILL_USE2, 0);
				for (int i = 0; i < sP_CL2FE_REQ_NANO_SKILL_USE2.iTargetCnt; i++)
				{
					Transform transform = targetList.SearchedList[i];
					Status status7 = transform.GetComponent(typeof(Status)) as Status;
					csSocketData2.SetStruct(status7.iID, Marshal.SizeOf(typeof(sP_CL2FE_REQ_NANO_SKILL_USE)) + 4 * i);
				}
			}
		}
		else
		{
			Logger.Log("Something wrong!! Nano skill is not a type of Target.");
		}
	}

	private void CallSkill(ClassSkillManagerElement el)
	{
		ArrayList arrayList = new ArrayList();
		move.MoveTYPE = cnAvatarStatus.MoveType.Skill;
		SkillEle = classSkillScript.m_pSkillData[el.m_iSkillNumber];
		sP_CL2FE_REQ_PC_SKILL_USE sP_CL2FE_REQ_PC_SKILL_USE2 = new sP_CL2FE_REQ_PC_SKILL_USE
		{
			iSkillSlotNum = 0,
			iSkillID = SkillEle.m_iSkillNumber,
			iMoveFlag = SkillEle.m_iMoveType,
			iMainTargetType = SkillEle.m_iTargetType
		};
		GameCondition.IsClassSkillCallCoolTime(iCurSkill, (float)SkillEle.m_iAnimationTime * 0.1f, SkillEle.m_iCoolType, (float)SkillEle.m_iCoolTime * 0.1f);
		SkillUse();
		if (targetList.iCount > 0)
		{
			Status status = targetList.SearchedList[0].GetComponent(typeof(Status)) as Status;
			sP_CL2FE_REQ_PC_SKILL_USE2.iMainTargetID = status.iID;
			sP_CL2FE_REQ_PC_SKILL_USE2.iTargetCount = targetList.iCount;
			for (int i = 0; i < targetList.iCount; i++)
			{
				Status status2 = targetList.SearchedList[i].GetComponent(typeof(Status)) as Status;
				arrayList.Add(sP_CL2FE_REQ_PC_SKILL_USE2.iMainTargetType);
				arrayList.Add(status2.iID);
			}
		}
		Vector3 kVec = new Vector3(transform.position.x, transform.position.y, transform.position.z);
		CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_SKILL_USE2.iToX, ref sP_CL2FE_REQ_PC_SKILL_USE2.iToY, ref sP_CL2FE_REQ_PC_SKILL_USE2.iToZ, ref kVec);
		kVec = default;
		CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_SKILL_USE2.iFromX, ref sP_CL2FE_REQ_PC_SKILL_USE2.iFromY, ref sP_CL2FE_REQ_PC_SKILL_USE2.iFromZ, ref kVec);
		csSocketData csSocketData2 = new csSocketData();
		csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_SKILL_USE)) + 4 * arrayList.Count, 318767260);
		csSocketData2.SetStruct(sP_CL2FE_REQ_PC_SKILL_USE2, 0);
		int num = 0;
		foreach (object item in arrayList)
		{
			int num2 = (int)item;
			csSocketData2.SetStruct(num2, Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ATTACK_CHARs)) + 4 * num);
			num++;
		}
		cnEvent cnEvent2 = new cnEvent(3, 2);
		cnEvent2[0] = csSocketData2;
		cnEvent.SendEvent(cnEvent2);
		ClassSkillString classSkillString = (ClassSkillString)classSkillScript.GetAt(3, el.m_iSkillNumber);
		ani.AvatarSkill(classSkillString.m_animationName, (float)SkillEle.m_iAnimationTime * 0.1f);
	}

	public bool MoveSkill(bool bSend, CharacterController controller)
	{
		ArrayList arrayList = new ArrayList();
		SkillEle = classSkillScript.m_pSkillData[curSkillMannager.m_iSkillNumber];
		Vector3 zero = Vector3.zero;
		zero.z = 1f;
		Vector3 vector = transform.TransformDirection(zero);
		vector.Normalize();
		if (curSkillMannager.m_iSkillNumber == 5 || curSkillMannager.m_iSkillNumber == 9)
		{
			vector *= (float)SkillEle.m_iMoveSpeed * -0.01f;
		}
		else
		{
			vector *= (float)SkillEle.m_iMoveSpeed * 0.01f;
		}
		if (bSend)
		{
			sP_CL2FE_REQ_PC_SKILL_USE sP_CL2FE_REQ_PC_SKILL_USE2 = new sP_CL2FE_REQ_PC_SKILL_USE
			{
				iSkillSlotNum = 0,
				iSkillID = SkillEle.m_iSkillNumber,
				iMoveFlag = SkillEle.m_iMoveType,
				iMainTargetType = SkillEle.m_iTargetType
			};
			if (targetList.iCount > 0)
			{
				Status status = targetList.SearchedList[0].GetComponent(typeof(Status)) as Status;
				sP_CL2FE_REQ_PC_SKILL_USE2.iMainTargetID = status.iID;
				sP_CL2FE_REQ_PC_SKILL_USE2.iTargetCount = targetList.iCount;
				for (int i = 0; i < targetList.iCount; i++)
				{
					Status status2 = targetList.SearchedList[i].GetComponent(typeof(Status)) as Status;
					arrayList.Add(sP_CL2FE_REQ_PC_SKILL_USE2.iMainTargetType);
					arrayList.Add(status2.iID);
				}
			}
			Vector3 kVec = new Vector3(transform.position.x, transform.position.y, transform.position.z);
			CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_SKILL_USE2.iToX, ref sP_CL2FE_REQ_PC_SKILL_USE2.iToY, ref sP_CL2FE_REQ_PC_SKILL_USE2.iToZ, ref kVec);
			kVec = default;
			CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_SKILL_USE2.iFromX, ref sP_CL2FE_REQ_PC_SKILL_USE2.iFromY, ref sP_CL2FE_REQ_PC_SKILL_USE2.iFromZ, ref kVec);
			csSocketData csSocketData2 = new csSocketData();
			csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_SKILL_USE)) + 4 * arrayList.Count, 318767260);
			csSocketData2.SetStruct(sP_CL2FE_REQ_PC_SKILL_USE2, 0);
			int num = 0;
			foreach (object item in arrayList)
			{
				int num2 = (int)item;
				csSocketData2.SetStruct(num2, Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ATTACK_CHARs)) + 4 * num);
				num++;
			}
			cnEvent cnEvent2 = new cnEvent(3, 2);
			cnEvent2[0] = csSocketData2;
			cnEvent.SendEvent(cnEvent2);
		}
		Logger.Log("el.m_iSkillNmber " + curSkillMannager.m_iSkillNumber);
		ClassSkillString classSkillString = (ClassSkillString)classSkillScript.GetAt(3, curSkillMannager.m_iSkillNumber);
		controller.Move(vector * Time.deltaTime - Vector3.one * 1E-06f);
		ani.AvatarSkill(classSkillString.m_animationName, (float)SkillEle.m_iAnimationTime * 0.1f);
		return true;
	}

	private void GetSkillContinueTime()
	{
	}

	private int GetSkillButton()
	{
		iSkillButton = 0;
		if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Skill1))
		{
			iSkillButton = 1;
		}
		if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Skill2))
		{
			iSkillButton = 2;
		}
		if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Skill3))
		{
			iSkillButton = 3;
		}
		if (iSkillButton > 0)
		{
			Logger.Log("GetSkillButton " + iSkillButton);
		}
		return iSkillButton;
	}

	private bool IsBattleCondition(ClassSkillConditionElement el)
	{
		if (el.m_iBattleCondition == 0)
		{
			return true;
		}
		if (el.m_iBattleCondition == 1)
		{
			if (GameCondition.IsEventCondition(eCondition.eC_Combat))
			{
				return true;
			}
			return false;
		}
		if (el.m_iBattleCondition == 2)
		{
			if (GameCondition.IsEventCondition(eCondition.eC_Combat))
			{
				return false;
			}
			return true;
		}
		return true;
	}

	private bool IsMoveCondition(ClassSkillConditionElement el)
	{
		if (el.m_iMoveCondition == 0)
		{
			return true;
		}
		if (el.m_iMoveCondition == 1 && move.iMoveDirNum != 0)
		{
			return false;
		}
		if (el.m_iMoveCondition == 2)
		{
			if (move.iMoveDirNum != 1)
			{
				return false;
			}
		}
		else if (el.m_iMoveCondition == 3)
		{
			if (move.iMoveDirNum != 5)
			{
				return false;
			}
		}
		else if (el.m_iMoveCondition == 4)
		{
			if (move.iMoveDirNum != 3 && move.iMoveDirNum != 7)
			{
				return false;
			}
		}
		else if (el.m_iMoveCondition == 5)
		{
			if (move.iMoveDirNum != 3)
			{
				return false;
			}
		}
		else if (el.m_iMoveCondition == 6 && move.iMoveDirNum != 7)
		{
			return false;
		}
		return true;
	}

	private bool IsJumpCondition(ClassSkillConditionElement el)
	{
		if (el.m_iJumpCondition == 0)
		{
			return true;
		}
		if (el.m_iJumpCondition == 1)
		{
			if (!move.JumpFlag)
			{
				return false;
			}
		}
		else if (el.m_iJumpCondition == 2 && move.JumpFlag)
		{
			return true;
		}
		return true;
	}

	private bool IsCheckCondition(ClassSkillConditionElement el)
	{
		if (IsBattleCondition(el) && IsMoveCondition(el) && IsJumpCondition(el))
		{
			return true;
		}
		return false;
	}

	private bool CacuSkillReady()
	{
		_ = 639;
		_003C_003Ec__CompilerGenerated154 obj = new _003C_003Ec__CompilerGenerated154(this);
		if (obj._003C155_003A_003C_003ETHIS_003E.ani.bWater)
		{
			return false;
		}
		if (obj._003C155_003A_003C_003ETHIS_003E.iCurSkill != 0)
		{
			obj._003C155_003A_003C_003ETHIS_003E.time = (int)(GameCondition.IsClassSkillTime(obj._003C155_003A_003C_003ETHIS_003E.iCurSkill) * 10f);
			if (obj._003C155_003A_003C_003ETHIS_003E.iNextSkill > 0)
			{
				return false;
			}
			List<ClassSkillManagerElement> list = obj._003C155_003A_003C_003ETHIS_003E.mgList.FindAll(obj._003CCacuSkillReady_003Ec__762<ClassSkillManagerElement>);
			if (list != null && list.Count > 0)
			{
				List<ClassSkillManagerElement> list2 = new List<ClassSkillManagerElement>();
				List<ClassSkillManagerElement>.Enumerator enumerator = list.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						ClassSkillManagerElement current = enumerator.Current;
						ClassSkillConditionElement classSkillConditionElement = obj._003C155_003A_003C_003ETHIS_003E.classSkillScript.m_pClassSkillCondition[current.m_iConditionChar];
						if (classSkillConditionElement == null)
						{
							continue;
						}
						ClassSkilElement classSkilElement = obj._003C155_003A_003C_003ETHIS_003E.classSkillScript.m_pSkillData[current.m_iSkillNumber];
						if (GameCondition.IsClassSkillTime(current.m_iSkillNumber) <= 0f && !(GameCondition.IsClassSkillCoolTime(classSkilElement.m_iCoolType) > 0f))
						{
							Logger.Log("CacuSkillReady Check " + current.m_iSkillNumber);
							if (obj._003C155_003A_003C_003ETHIS_003E.IsCheckCondition(classSkillConditionElement))
							{
								Logger.Log("CacuSkillReady Add ");
								list2.Add(current);
							}
						}
					}
				}
				finally
				{
					enumerator.Dispose();
				}
				Logger.Log("CacuSkillReady Go ");
				ClassSkillManagerElement classSkillManagerElement = null;
				List<ClassSkillManagerElement>.Enumerator enumerator2 = list2.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						ClassSkillManagerElement current2 = enumerator2.Current;
						if (classSkillManagerElement != null)
						{
							if (classSkillManagerElement.m_iPriority < current2.m_iPriority)
							{
								classSkillManagerElement = current2;
							}
						}
						else
						{
							classSkillManagerElement = current2;
						}
					}
				}
				finally
				{
					enumerator2.Dispose();
				}
				if (classSkillManagerElement != null)
				{
					if (classSkillManagerElement.m_iMotionSkipTime > obj._003C155_003A_003C_003ETHIS_003E.time)
					{
						obj._003C155_003A_003C_003ETHIS_003E.iCurSkill = classSkillManagerElement.m_iSkillNumber;
						obj._003C155_003A_003C_003ETHIS_003E.iNextSkill = 0;
						obj._003C155_003A_003C_003ETHIS_003E.nextSkillManager = null;
						obj._003C155_003A_003C_003ETHIS_003E.curSkillMannager = classSkillManagerElement;
						obj._003C155_003A_003C_003ETHIS_003E.CallSkill(classSkillManagerElement);
						return true;
					}
					obj._003C155_003A_003C_003ETHIS_003E.iNextSkill = classSkillManagerElement.m_iSkillNumber;
					Logger.Log("Next skill " + obj._003C155_003A_003C_003ETHIS_003E.iNextSkill);
					obj._003C155_003A_003C_003ETHIS_003E.nextSkillManager = classSkillManagerElement;
					return false;
				}
			}
		}
		else
		{
			List<ClassSkillManagerElement> list3 = obj._003C155_003A_003C_003ETHIS_003E.mgList.FindAll(obj._003CCacuSkillReady_003Ec__763<ClassSkillManagerElement>);
			if (list3 != null)
			{
				List<ClassSkillManagerElement> list4 = new List<ClassSkillManagerElement>();
				List<ClassSkillManagerElement>.Enumerator enumerator3 = list3.GetEnumerator();
				try
				{
					while (enumerator3.MoveNext())
					{
						ClassSkillManagerElement current3 = enumerator3.Current;
						ClassSkillConditionElement classSkillConditionElement2 = obj._003C155_003A_003C_003ETHIS_003E.classSkillScript.m_pClassSkillCondition[current3.m_iConditionChar];
						if (classSkillConditionElement2 != null)
						{
							ClassSkilElement classSkilElement2 = obj._003C155_003A_003C_003ETHIS_003E.classSkillScript.m_pSkillData[current3.m_iSkillNumber];
							if (GameCondition.IsClassSkillTime(current3.m_iSkillNumber) <= 0f && !(GameCondition.IsClassSkillCoolTime(classSkilElement2.m_iCoolType) > 0f) && obj._003C155_003A_003C_003ETHIS_003E.IsCheckCondition(classSkillConditionElement2))
							{
								list4.Add(current3);
							}
						}
					}
				}
				finally
				{
					enumerator3.Dispose();
				}
				ClassSkillManagerElement classSkillManagerElement2 = null;
				List<ClassSkillManagerElement>.Enumerator enumerator4 = list4.GetEnumerator();
				try
				{
					while (enumerator4.MoveNext())
					{
						ClassSkillManagerElement current4 = enumerator4.Current;
						if (classSkillManagerElement2 != null)
						{
							if (classSkillManagerElement2.m_iPriority < current4.m_iPriority)
							{
								classSkillManagerElement2 = current4;
							}
						}
						else
						{
							classSkillManagerElement2 = current4;
						}
					}
				}
				finally
				{
					enumerator4.Dispose();
				}
				if (classSkillManagerElement2 != null)
				{
					obj._003C155_003A_003C_003ETHIS_003E.iCurSkill = classSkillManagerElement2.m_iSkillNumber;
					obj._003C155_003A_003C_003ETHIS_003E.iNextSkill = 0;
					obj._003C155_003A_003C_003ETHIS_003E.curSkillMannager = classSkillManagerElement2;
					obj._003C155_003A_003C_003ETHIS_003E.CallSkill(classSkillManagerElement2);
					return true;
				}
			}
		}
		return false;
	}

	private void UpdateSkill()
	{
		if (iCurSkill <= 0)
		{
			return;
		}
		time = (int)(GameCondition.IsClassSkillTime(iCurSkill) * 10f);
		if (iNextSkill > 0)
		{
			if (curSkillMannager.m_iMotionSkipTime > time)
			{
				iCurSkill = iNextSkill;
				Logger.Log("call nextSkill " + iNextSkill);
				iNextSkill = 0;
				curSkillMannager = nextSkillManager;
				nextSkillManager = null;
				CallSkill(curSkillMannager);
			}
		}
		else if (GameCondition.IsClassSkillTime(iCurSkill) <= 0f)
		{
			iCurSkill = 0;
			move.MoveTYPE = cnAvatarStatus.MoveType.None;
		}
	}

	public void ForceUpdate()
	{
		if (GetSkillButton() > 0 && CacuSkillReady())
		{
			Logger.Log("CacuSkillReady");
		}
		else
		{
			UpdateSkill();
		}
	}
}

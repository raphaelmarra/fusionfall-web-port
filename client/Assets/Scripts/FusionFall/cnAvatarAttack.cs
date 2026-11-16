using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;

public class cnAvatarAttack : MonoBehaviour
{
	private SearchList SearchViewNpcList = new SearchList();

	private SearchList SearchAttackNpcList = new SearchList();

	private SearchList SearchViewUserList = new SearchList();

	private SearchList SearchAttackUserList = new SearchList();

	private SearchList SearchShinyList = new SearchList();

	private UserContainer pUserContainer;

	private NpcContainer pNpcContainer;

	private cnShinyContainer pShinyContainer;

	private float Npc_Penalty = 4f;

	private float MatchJobAdv = 0.75f;

	private Status status;

	private cnOwnAvatarStatus ownstatus;

	private cnAvatarStatus avstatus;

	private cnWarHeadContainer hcontainer;

	private cnAvatarThirdPersonMove movecontroller;

	private PrintName myname;

	private bool bInputEnable = true;

	public bool bEnableAttackPC;

	private ItemElement pMainWpn;

	private ItemElement pSubWpn;

	public ClassWpnTypeElement pMainWpnOverheat;

	public ClassWpnTypeElement pSubWpnOverheat;

	public int iWeaponSwitched;

	private CnGuiMonster_info mobinfo;

	private bool bChangeWpn;

	private bool bOldAttack;

	private bool bOldNanoAttack;

	public float fMainWpnOverheat;

	public float fOldMainWpnOverheat;

	public float fSubWpnOverheat;

	private bool bVehicleAxisToggle;

	private int iOverHitLoop = 500;

	private Transform pModel;

	private ArrayList ColorList = new ArrayList();

	private bool bNpcTalkEnable;

	private bool bCheckAttackTarget = true;

	private bool bUserTalkEnable;

	private Transform npc;

	private Transform user;

	private SearchList pcnpcTarget = new SearchList();

	private bool bAttackDelay;

	private float fAttackHideTime;

	private SearchList targetList = new SearchList();

	public void SetEnableAttackPC(cnEvent myevent)
	{
		bEnableAttackPC = (bool)myevent[0];
	}

	private void SetInputEnable(cnEvent myevent)
	{
		bInputEnable = (bool)myevent[0];
	}

	public void SetModel(Transform tr)
	{
		pModel = tr;
	}

	private void Awake()
	{
		status = GetComponent(typeof(Status)) as Status;
		ownstatus = GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		avstatus = GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		hcontainer = GetComponent(typeof(cnWarHeadContainer)) as cnWarHeadContainer;
		movecontroller = GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
		myname = GetComponent(typeof(PrintName)) as PrintName;
		mobinfo = Object.FindObjectOfType(typeof(CnGuiMonster_info)) as CnGuiMonster_info;
		GameObject manager = GlobalManager.GetManager(5);
		pUserContainer = manager.GetComponent(typeof(UserContainer)) as UserContainer;
		manager = GlobalManager.GetManager(4);
		pNpcContainer = manager.GetComponent(typeof(NpcContainer)) as NpcContainer;
		manager = GlobalManager.GetManager(7);
		pShinyContainer = manager.GetComponent(typeof(cnShinyContainer)) as cnShinyContainer;
	}

	private bool IsMatchJob(ItemElement pItem)
	{
		if (pItem == null)
		{
			return false;
		}
		if (avstatus.iClass < 1)
		{
			return false;
		}
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent.SendEvent(cnEvent2, TableContainer.TableObject.ClassTable);
		ClassTableScript classTableScript = (ClassTableScript)cnEvent2[0];
		if (classTableScript == null)
		{
			return false;
		}
		ClassTypeElement classTypeElement = classTableScript.m_pClassTypeData[avstatus.iClass];
		if (classTypeElement != null)
		{
			if (classTypeElement.m_iWpnType1 == pItem.m_iTargetMode)
			{
				return true;
			}
			if (classTypeElement.m_iWpnType2 == pItem.m_iTargetMode)
			{
				return true;
			}
		}
		return false;
	}

	public void EquipItems()
	{
		ItemElement itemElement = null;
		ItemElement itemElement2 = null;
		float num = 1f;
		float num2 = 1f;
		ClassWpnTypeElement classWpnTypeElement = null;
		ClassWpnTypeElement classWpnTypeElement2 = null;
		GameCondition.SetCoolTimeMax(0, (float)avstatus.CurAttrib.iDelayTime * 0.1f);
		if (avstatus.iEquipAttri[0] > 0)
		{
			itemElement = (ItemElement)TableContainer.GetTableData(25, 0, avstatus.iEquipSlot[0]);
			if (localized.weapon == eJobMatchedWeapon.eUseJob)
			{
				if (IsMatchJob(itemElement))
				{
					num = (float)itemElement.m_iDelayTime * 0.1f * MatchJobAdv;
					Logger.Log("Main Weapon Delay time : " + num);
				}
				else
				{
					num = (float)itemElement.m_iDelayTime * 0.1f;
				}
			}
			else
			{
				num = (float)itemElement.m_iDelayTime * 0.1f;
			}
			GameCondition.SetCoolTimeMax(0, num);
			Logger.Log("Main Weapon Delay time : " + GameCondition.GetCoolTimeMax(0) + "  SubWeapon Delay time :" + num);
			if (localized.WpnOverheat == eWpnOverheat.eUse)
			{
				classWpnTypeElement = (ClassWpnTypeElement)TableContainer.GetTableData(37, 1, itemElement.m_iTargetMode);
				GameCondition.SetCoolTimeMax(17, (float)classWpnTypeElement.m_iCoolTime * 0.1f);
			}
		}
		if (avstatus.iEquipAttri[7] > 0)
		{
			itemElement2 = (ItemElement)TableContainer.GetTableData(25, 0, avstatus.iEquipSlot[7]);
			if (localized.weapon != eJobMatchedWeapon.eUseJob)
			{
				num2 = (float)itemElement2.m_iDelayTime * 0.1f;
			}
			else
			{
				num2 = ((!IsMatchJob(itemElement2)) ? ((float)itemElement2.m_iDelayTime * 0.1f * 1f) : ((float)itemElement2.m_iDelayTime * 0.1f * MatchJobAdv));
			}
			GameCondition.SetCoolTimeMax(1, num2);
			if (localized.WpnOverheat == eWpnOverheat.eUse)
			{
				classWpnTypeElement2 = (ClassWpnTypeElement)TableContainer.GetTableData(37, 1, itemElement2.m_iTargetMode);
				GameCondition.SetCoolTimeMax(18, (float)classWpnTypeElement2.m_iCoolTime * 0.1f);
			}
		}
		if (itemElement != pMainWpn || pSubWpn != itemElement2)
		{
			if (pMainWpn == itemElement2 && pSubWpn == itemElement)
			{
				float coolTime = GameCondition.GetCoolTime(0);
				GameCondition.SetCoolTime(0, GameCondition.GetCoolTime(1));
				GameCondition.SetCoolTime(1, coolTime);
			}
			else
			{
				pMainWpn = itemElement;
				pSubWpn = itemElement2;
				GameCondition.SetCoolTime(0, Time.time - num);
				GameCondition.SetCoolTime(1, Time.time - num2);
				if (localized.WpnOverheat == eWpnOverheat.eUse)
				{
					pMainWpnOverheat = classWpnTypeElement;
					pSubWpnOverheat = classWpnTypeElement2;
				}
			}
		}
		if (pMainWpn != null)
		{
			cnEvent cnEvent2 = new cnEvent(8, 4);
			cnEvent2[0] = pMainWpn.m_iEffect1;
			cnEvent.SendEvent(cnEvent2);
			cnEvent2.Clear();
			cnEvent2[0] = pMainWpn.m_iEffect2;
			cnEvent.SendEvent(cnEvent2);
		}
		bChangeWpn = false;
		if (localized.WpnOverheat == eWpnOverheat.eUse)
		{
			if (iWeaponSwitched == 1)
			{
				float num3 = fMainWpnOverheat;
				fMainWpnOverheat = fSubWpnOverheat;
				fSubWpnOverheat = num3;
				iWeaponSwitched = 0;
			}
			else if (iWeaponSwitched == 2)
			{
				fSubWpnOverheat = fMainWpnOverheat;
				fMainWpnOverheat = 0f;
				iWeaponSwitched = 0;
			}
			else if (iWeaponSwitched == 3)
			{
				fMainWpnOverheat = fSubWpnOverheat;
				fSubWpnOverheat = 0f;
				iWeaponSwitched = 0;
			}
		}
	}

	private void GetConeList(bool bFlag)
	{
		SearchViewNpcList.Clear();
		SearchAttackNpcList.Clear();
		SearchViewUserList.Clear();
		SearchAttackUserList.Clear();
		SearchShinyList.Clear();
		if (movecontroller.MoveTYPE != cnAvatarStatus.MoveType.BroomStick)
		{
			if (!bFlag || bEnableAttackPC)
			{
				pUserContainer.GetConeList(SearchViewUserList, SearchAttackUserList, transform);
			}
			pNpcContainer.GetConeList(SearchViewNpcList, SearchAttackNpcList, transform);
			if (status.iCurHP > 0)
			{
				pShinyContainer.GetNearListAnyTeam(SearchShinyList, transform.position, 2f);
			}
		}
	}

	private void CheckShiny()
	{
		if (status.iCurHP <= 0)
		{
			return;
		}
		for (int i = 0; i < SearchShinyList.iCount; i++)
		{
			Transform transform = SearchShinyList.SearchedList[i];
			if ((transform.position - base.transform.position).magnitude <= pShinyContainer.fShinyRadius * 2f)
			{
				sP_CL2FE_REQ_SHINY_PICKUP sP_CL2FE_REQ_SHINY_PICKUP2 = default;
				cnShinyController cnShinyController2 = transform.GetComponent(typeof(cnShinyController)) as cnShinyController;
				sP_CL2FE_REQ_SHINY_PICKUP2.iShinyID = cnShinyController2.iD;
				cnFirstUseSysManager.CheckCondition(25);
				if (cnShinyController2.pTableData.m_iGetEffect > 0)
				{
					pShinyContainer.ShinyEffect(cnShinyController2.pTableData.m_iGetEffect, transform.position, transform.rotation);
				}
				else
				{
					pShinyContainer.ShinyEffect(397, transform.position, transform.rotation);
				}
				SoundUtil.Playsound("Egg_Pickup");
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_SHINY_PICKUP)), 318767200, sP_CL2FE_REQ_SHINY_PICKUP2);
				pShinyContainer.Delete(sP_CL2FE_REQ_SHINY_PICKUP2.iShinyID);
			}
		}
	}

	public void UserSkillAttack(int n)
	{
		int num = 0;
		bool flag = true;
		pcnpcTarget.Clear();
		GetConeList(bFlag: true);
		if (bCheckAttackTarget && !cntutorialscript.IsLock(cntutorialscript.eLock.Attack))
		{
			Logger.Log("target attackable@");
			SearchList searchList = new SearchList();
			for (int i = 0; i < SearchAttackNpcList.iCount; i++)
			{
				Transform obj = SearchAttackNpcList.SearchedList[i];
				searchList.Add(obj);
			}
			for (int j = 0; j < SearchAttackUserList.iCount; j++)
			{
				Transform obj2 = SearchAttackUserList.SearchedList[j];
				searchList.Add(obj2);
			}
			searchList.Sort();
			for (int k = 0; k < searchList.iCount; k++)
			{
				Transform transform = searchList.SearchedList[k];
				NpcMoveController npcMoveController = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
				if ((bool)npcMoveController)
				{
					if (npcMoveController.pTable.m_iTeam != 1)
					{
						pcnpcTarget.Add(transform);
						PrintName printName = transform.GetComponent(typeof(PrintName)) as PrintName;
						if (num == 0)
						{
							if (flag)
							{
								npc = transform;
							}
							if (pMainWpn != null && (pMainWpn.m_iTargetMode == 5 || pMainWpn.m_iTargetMode == 6))
							{
								printName.SetCombatIcon(-1);
							}
							else
							{
								printName.SetCombatIcon(0);
							}
						}
						else if (pMainWpn != null && (pMainWpn.m_iTargetMode == 5 || pMainWpn.m_iTargetMode == 6))
						{
							printName.SetCombatIcon(-1);
						}
						else
						{
							printName.SetCombatIcon(1);
						}
						num++;
					}
				}
				else
				{
					pcnpcTarget.Add(transform);
					PrintName printName2 = transform.GetComponent(typeof(PrintName)) as PrintName;
					if (num == 0)
					{
						if (flag)
						{
							user = transform;
						}
						if (pMainWpn != null && (pMainWpn.m_iTargetMode == 5 || pMainWpn.m_iTargetMode == 6))
						{
							printName2.SetCombatIcon(-1);
						}
						else
						{
							printName2.SetCombatIcon(0);
						}
					}
					else if (pMainWpn != null && (pMainWpn.m_iTargetMode == 5 || pMainWpn.m_iTargetMode == 6))
					{
						printName2.SetCombatIcon(-1);
					}
					else
					{
						printName2.SetCombatIcon(1);
					}
					num++;
				}
				if (num >= avstatus.CurAttrib.iTargetNumber)
				{
					break;
				}
			}
		}
		AttackTargetUserSkill(pcnpcTarget);
	}

	private void Update()
	{
		if (!GameFrame.IsReadyForPlay())
		{
			return;
		}
		if (localized.WpnOverheat == eWpnOverheat.eUse && pMainWpnOverheat != null && fMainWpnOverheat > 0f)
		{
			fOldMainWpnOverheat = fMainWpnOverheat;
			float num = ((float)pMainWpnOverheat.m_iOverheatMax - fMainWpnOverheat) / (float)pMainWpnOverheat.m_iOverheatMax;
			if (num < 0.5f)
			{
				int num2 = (int)(Time.time * 1000f);
				if (num2 % iOverHitLoop < 250)
				{
					num = 0.5f;
				}
			}
			if (num < 0f)
			{
				num = 0f;
			}
			int index = 0;
			ActorSkinCombiner actorSkinCombiner = (ActorSkinCombiner)pModel.GetComponent(typeof(ActorSkinCombiner));
			if (actorSkinCombiner.Objcontain[3] != null && ColorList.Count > 0)
			{
				Component[] componentsInChildren = actorSkinCombiner.Objcontain[3].GetComponentsInChildren(typeof(Renderer));
				Component[] array = componentsInChildren;
				int num3 = array.Length;
				for (int i = 0; i < num3; i++)
				{
					Renderer renderer = (Renderer)array[i];
					if (renderer.material.HasProperty("_Color"))
					{
						Color color = (Color)ColorList[index];
						Color value = color;
						value.g = color.g * num;
						value.b = color.b * num;
						value.r = Mathf.Min(color.r + color.r * (1f - num), 1f);
						renderer.material.SetColor("_Color", value);
					}
					Material[] sharedMaterials = renderer.sharedMaterials;
					int num4 = sharedMaterials.Length;
					for (int j = 0; j < num4; j++)
					{
						Material material = sharedMaterials[j];
						if (material.HasProperty("_Color"))
						{
							Color color2 = (Color)ColorList[index];
							Color value2 = color2;
							value2.g = color2.g * num;
							value2.b = color2.b * num;
							value2.r = Mathf.Min(color2.r + color2.r * (1f - num), 1f);
							material.SetColor("_Color", value2);
						}
					}
				}
			}
			else if (actorSkinCombiner.Objcontain[3] != null)
			{
				ChangeWpn();
			}
		}
		if (bAttackDelay)
		{
			fAttackHideTime -= Time.deltaTime;
			if (fAttackHideTime < 0f)
			{
				AttackDelayMotion();
				bAttackDelay = false;
			}
		}
		if (movecontroller.MoveTYPE == cnAvatarStatus.MoveType.Skill)
		{
			return;
		}
		if (movecontroller.MoveTYPE != cnAvatarStatus.MoveType.None)
		{
			myname.SetCombatIcon(-1);
			mobinfo.MobInfo(null);
			return;
		}
		pcnpcTarget.Clear();
		bool flag = GameCondition.IsEventCondition(eCondition.eC_Combat);
		GetConeList(flag);
		npc = null;
		user = null;
		bNpcTalkEnable = false;
		bUserTalkEnable = false;
		bCheckAttackTarget = true;
		EpTrigger epTrigger = null;
		if (movecontroller.triggers.Count > 0)
		{
			epTrigger = (EpTrigger)movecontroller.triggers[0];
		}
		myname.SetCombatIcon(-1);
		if (SearchViewNpcList.iCount > 0)
		{
			npc = SearchViewNpcList.SearchedList[0];
		}
		if (SearchViewUserList.iCount > 0)
		{
			user = SearchViewUserList.SearchedList[0];
		}
		int num5 = 0;
		if (bEnableAttackPC)
		{
			if (!(npc == null) || !(user != null))
			{
				if (npc != null && user == null)
				{
					NpcMoveController npcMoveController = npc.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
					if (npcMoveController.pTable.m_iTeam == 1)
					{
						if (flag)
						{
							npc = null;
						}
						else
						{
							bCheckAttackTarget = false;
						}
					}
				}
				else if (npc != null && user != null && !(((Status)npc.GetComponent(typeof(Status))).fDistance > ((Status)user.GetComponent(typeof(Status))).fDistance))
				{
					NpcMoveController npcMoveController2 = npc.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
					if (npcMoveController2.pTable.m_iTeam == 1)
					{
						if (flag)
						{
							npc = null;
						}
						else
						{
							bCheckAttackTarget = false;
						}
					}
				}
			}
			if (bCheckAttackTarget && !cntutorialscript.IsLock(cntutorialscript.eLock.Attack))
			{
				SearchList searchList = new SearchList();
				for (int k = 0; k < SearchAttackNpcList.iCount; k++)
				{
					Transform obj = SearchAttackNpcList.SearchedList[k];
					searchList.Add(obj);
				}
				for (int l = 0; l < SearchAttackUserList.iCount; l++)
				{
					Transform obj2 = SearchAttackUserList.SearchedList[l];
					searchList.Add(obj2);
				}
				searchList.Sort();
				for (int m = 0; m < searchList.iCount; m++)
				{
					Transform transform = searchList.SearchedList[m];
					NpcMoveController npcMoveController3 = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
					if ((bool)npcMoveController3)
					{
						if (npcMoveController3.pTable.m_iTeam != 1)
						{
							pcnpcTarget.Add(transform);
							PrintName printName = transform.GetComponent(typeof(PrintName)) as PrintName;
							if (num5 == 0)
							{
								if (flag)
								{
									npc = transform;
								}
								if (pMainWpn != null && (pMainWpn.m_iTargetMode == 5 || pMainWpn.m_iTargetMode == 6))
								{
									printName.SetCombatIcon(-1);
								}
								else
								{
									printName.SetCombatIcon(0);
								}
							}
							else if (pMainWpn != null && (pMainWpn.m_iTargetMode == 5 || pMainWpn.m_iTargetMode == 6))
							{
								printName.SetCombatIcon(-1);
							}
							else
							{
								printName.SetCombatIcon(1);
							}
							num5++;
						}
					}
					else
					{
						pcnpcTarget.Add(transform);
						PrintName printName2 = transform.GetComponent(typeof(PrintName)) as PrintName;
						if (num5 == 0)
						{
							if (flag)
							{
								user = transform;
							}
							if (pMainWpn != null && (pMainWpn.m_iTargetMode == 5 || pMainWpn.m_iTargetMode == 6))
							{
								printName2.SetCombatIcon(-1);
							}
							else
							{
								printName2.SetCombatIcon(0);
							}
						}
						else if (pMainWpn != null && (pMainWpn.m_iTargetMode == 5 || pMainWpn.m_iTargetMode == 6))
						{
							printName2.SetCombatIcon(-1);
						}
						else
						{
							printName2.SetCombatIcon(1);
						}
						num5++;
					}
					if (num5 >= avstatus.CurAttrib.iTargetNumber)
					{
						break;
					}
				}
			}
		}
		else
		{
			if (npc != null)
			{
				NpcMoveController npcMoveController4 = npc.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
				if (npcMoveController4.pTable.m_iTeam == 1)
				{
					if (flag)
					{
						npc = null;
					}
					else
					{
						bCheckAttackTarget = false;
					}
				}
			}
			if (bCheckAttackTarget && !cntutorialscript.IsLock(cntutorialscript.eLock.Attack))
			{
				for (int n = 0; n < SearchAttackNpcList.iCount; n++)
				{
					Transform transform2 = SearchAttackNpcList.SearchedList[n];
					NpcMoveController npcMoveController5 = transform2.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
					if (npcMoveController5.pTable.m_iTeam == 1)
					{
						continue;
					}
					pcnpcTarget.Add(transform2);
					PrintName printName3 = transform2.GetComponent(typeof(PrintName)) as PrintName;
					if (num5 == 0)
					{
						if (flag)
						{
							npc = transform2;
						}
						if (pMainWpn != null && (pMainWpn.m_iTargetMode == 5 || pMainWpn.m_iTargetMode == 6))
						{
							printName3.SetCombatIcon(-1);
						}
						else
						{
							printName3.SetCombatIcon(0);
						}
					}
					else if (pMainWpn != null && (pMainWpn.m_iTargetMode == 5 || pMainWpn.m_iTargetMode == 6))
					{
						printName3.SetCombatIcon(-1);
					}
					else
					{
						printName3.SetCombatIcon(1);
					}
					num5++;
					if (num5 >= avstatus.CurAttrib.iTargetNumber)
					{
						break;
					}
				}
			}
			if (num5 == 0)
			{
				bCheckAttackTarget = false;
			}
		}
		if ((bool)epTrigger)
		{
			if (flag)
			{
				if ((bool)npc && ((Status)npc.GetComponent(typeof(Status))).fDistance > epTrigger.radius)
				{
					npc = null;
					bCheckAttackTarget = false;
				}
			}
			else
			{
				if ((bool)npc && ((Status)npc.GetComponent(typeof(Status))).fDistance >= epTrigger.radius)
				{
					npc = null;
				}
				if ((bool)user && ((Status)user.GetComponent(typeof(Status))).fDistance >= epTrigger.radius - 2f)
				{
					user = null;
				}
			}
			if ((bool)npc || (bool)user)
			{
				epTrigger = null;
			}
			else
			{
				myname.SetCombatIcon(4);
			}
		}
		if (localized.skilltarget == eSkillTarget.eView)
		{
			SearchNanoSkillTarget();
		}
		UpdateTargetUI(user, npc, bCheckAttackTarget);
		CheckShiny();
		if (!bInputEnable || cnSystemMessageManager.IsSysPopUp() || status.iTimeBuffCondition == 6 || status.iTimeBuffCondition == 5)
		{
			return;
		}
		bool flag2 = false;
		bool flag3 = false;
		if (Application.platform == RuntimePlatform.WindowsWebPlayer)
		{
			float axisOnly = ConfigurableInput.GetAxisOnly(ConfigurableInput.Axis.Attack);
			float axisOnly2 = ConfigurableInput.GetAxisOnly(ConfigurableInput.Axis.NanoAttack);
			flag2 = axisOnly < 0f;
			flag3 = axisOnly2 > 0f;
		}
		else
		{
			float axisOnly3 = ConfigurableInput.GetAxisOnly(ConfigurableInput.Axis.Attack);
			float axisOnly4 = ConfigurableInput.GetAxisOnly(ConfigurableInput.Axis.NanoAttack);
			flag2 = axisOnly3 > 0f;
			flag3 = axisOnly4 > 0f;
		}
		Transform player = UserContainer.GetPlayer();
		cnAvatarAnimation cnAvatarAnimation2 = player.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
		if (((flag2 && flag2 != bOldAttack) || ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Fire1)) && !cntutorialscript.IsLock(cntutorialscript.eLock.Attack) && (bool)epTrigger)
		{
			if (cnAvatarAnimation2.iVehicle > 0)
			{
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_VEHICLE_OFF)), 318767264, default(sP_CL2FE_REQ_PC_VEHICLE_OFF));
				cnFirstUseSysManager.CheckCondition(70);
			}
			else
			{
				epTrigger.Use(gameObject);
			}
		}
		else if (((flag2 && flag2 != bOldAttack) || ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Fire1)) && !cntutorialscript.IsLock(cntutorialscript.eLock.Attack) && !flag && (npc != null || user != null))
		{
			if (cnAvatarAnimation2.iVehicle > 0)
			{
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_VEHICLE_OFF)), 318767264, default(sP_CL2FE_REQ_PC_VEHICLE_OFF));
				cnFirstUseSysManager.CheckCondition(70);
			}
			else if ((bool)npc && !bCheckAttackTarget && bNpcTalkEnable)
			{
				TalkNpc(npc);
			}
			else if ((bool)user && !bEnableAttackPC && bUserTalkEnable)
			{
				TalkUser(user);
			}
		}
		else if ((flag2 || ConfigurableInput.GetKey(ConfigurableInput.Key.Fire1)) && !cntutorialscript.IsLock(cntutorialscript.eLock.Attack) && epTrigger == null)
		{
			if (localized.WpnOverheat == eWpnOverheat.eNone || (pMainWpnOverheat != null && !(fMainWpnOverheat >= (float)pMainWpnOverheat.m_iOverheatMax)) || pMainWpnOverheat == null)
			{
				if (cnAvatarAnimation2.iVehicle > 0)
				{
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_VEHICLE_OFF)), 318767264, default(sP_CL2FE_REQ_PC_VEHICLE_OFF));
					cnFirstUseSysManager.CheckCondition(70);
				}
				if (flag)
				{
					AttackTarget(pcnpcTarget);
				}
				else if (cnAvatarAnimation2.iVehicle > 0)
				{
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_VEHICLE_OFF)), 318767264, default(sP_CL2FE_REQ_PC_VEHICLE_OFF));
					cnFirstUseSysManager.CheckCondition(70);
				}
				else if (npc == null && user == null)
				{
					AttackTarget(pcnpcTarget);
				}
				else if ((bool)npc)
				{
					if (bCheckAttackTarget || !bNpcTalkEnable)
					{
						AttackTarget(pcnpcTarget);
					}
				}
				else if ((bool)user && (bEnableAttackPC || !bUserTalkEnable))
				{
					AttackTarget(pcnpcTarget);
				}
			}
		}
		else if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.WpnChange) && !cntutorialscript.IsLock(cntutorialscript.eLock.WpnChange))
		{
			WeaponChange();
		}
		else if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.VehicleToggle) || (ConfigurableInput.GetAxisOnly(ConfigurableInput.Axis.Vehicle) > 0f && !bVehicleAxisToggle))
		{
			if (ConfigurableInput.GetAxisOnly(ConfigurableInput.Axis.Vehicle) > 0f)
			{
				bVehicleAxisToggle = true;
			}
			VehicleToggle();
		}
		if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.NanoCharge))
		{
			for (int num6 = 0; num6 < 35; num6++)
			{
			}
		}
		if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.NanoCharge))
		{
			NanoCharge();
		}
		if (((flag3 && flag3 != bOldNanoAttack) || ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Fire2)) && !cntutorialscript.IsLock(cntutorialscript.eLock.NanoPower))
		{
			NanoSkillUse();
		}
		if (bVehicleAxisToggle && ConfigurableInput.GetAxisOnly(ConfigurableInput.Axis.Vehicle) <= 0f)
		{
			bVehicleAxisToggle = false;
		}
		bOldAttack = flag2;
		bOldNanoAttack = flag3;
	}

	private void UpdateTargetUI(Transform user, Transform npc, bool bCheckAttackTarget)
	{
		if (npc == null && user == null)
		{
			mobinfo.MobInfo(null);
		}
		else if (npc != null && user != null)
		{
			if (bEnableAttackPC)
			{
				Npc_Penalty = 0f;
			}
			else
			{
				Npc_Penalty = 4f;
			}
			if (((Status)npc.GetComponent(typeof(Status))).fDistance - Npc_Penalty > ((Status)user.GetComponent(typeof(Status))).fDistance)
			{
				if (bEnableAttackPC)
				{
					if (bCheckAttackTarget)
					{
						mobinfo.MobInfo(user);
					}
					else
					{
						mobinfo.MobInfo(user);
					}
				}
				else
				{
					mobinfo.MobInfo(user);
					PrintName printName = user.GetComponent(typeof(PrintName)) as PrintName;
					printName.SetCombatIcon(2);
					bUserTalkEnable = true;
				}
			}
			else if (!bCheckAttackTarget)
			{
				Status status = npc.GetComponent(typeof(Status)) as Status;
				NpcMoveController npcMoveController = npc.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
				float num = CoordUtil.Distance_SToC(npcMoveController.pTable.m_iSightRange);
				if (cntutorialscript.bTutorial)
				{
					num = 6f;
				}
				if (status.fDistance < num && !cntutorialscript.IsLock(cntutorialscript.eLock.Attack))
				{
					mobinfo.MobInfo(npc);
					PrintName printName2 = npc.GetComponent(typeof(PrintName)) as PrintName;
					printName2.SetCombatIcon(3);
					bNpcTalkEnable = true;
				}
				else
				{
					mobinfo.MobInfo(null);
				}
			}
			else
			{
				mobinfo.MobInfo(npc);
			}
		}
		else if ((bool)user)
		{
			if (bEnableAttackPC)
			{
				if (bCheckAttackTarget)
				{
					mobinfo.MobInfo(user);
				}
				else
				{
					mobinfo.MobInfo(user);
				}
			}
			else
			{
				mobinfo.MobInfo(user);
				PrintName printName3 = user.GetComponent(typeof(PrintName)) as PrintName;
				printName3.SetCombatIcon(2);
				bUserTalkEnable = true;
			}
		}
		else
		{
			if (!npc)
			{
				return;
			}
			if (!bCheckAttackTarget)
			{
				Status status2 = npc.GetComponent(typeof(Status)) as Status;
				NpcMoveController npcMoveController2 = npc.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
				float num2 = CoordUtil.Distance_SToC(npcMoveController2.pTable.m_iSightRange);
				if (cntutorialscript.bTutorial)
				{
					num2 = 6f;
				}
				if (!(status2.fDistance >= num2) || status2.iTeam != 1)
				{
					mobinfo.MobInfo(npc);
					if (status2.iTeam == 1 && status2.fDistance < num2 && !cntutorialscript.IsLock(cntutorialscript.eLock.Attack))
					{
						PrintName printName4 = npc.GetComponent(typeof(PrintName)) as PrintName;
						printName4.SetCombatIcon(3);
						bNpcTalkEnable = true;
					}
				}
				else
				{
					mobinfo.MobInfo(null);
				}
			}
			else
			{
				mobinfo.MobInfo(npc);
			}
		}
	}

	private void WeaponChange()
	{
		Transform player = UserContainer.GetPlayer();
		cnAvatarAnimation cnAvatarAnimation2 = player.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
		if (cnAvatarAnimation2.iVehicle > 0 || GameCondition.IsCallCoolTime(2))
		{
			return;
		}
		int num = IsChangeWpn();
		if (num <= -1)
		{
			return;
		}
		bChangeWpn = true;
		int iFromSlotNum = 7;
		int iToSlotNum = 0;
		if (num > 0)
		{
			iFromSlotNum = 0;
			iToSlotNum = 7;
		}
		cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_ITEM_MOVE
		{
			eFrom = 0,
			iFromSlotNum = iFromSlotNum,
			eTo = 0,
			iToSlotNum = iToSlotNum
		}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_ITEM_MOVE)), iPackID: 318767114);
		if (localized.WpnOverheat == eWpnOverheat.eUse)
		{
			cnEvent cnEvent2 = new cnEvent(5, 16, 0);
			cnEvent.SendEvent(cnEvent2, 0, 0, 0);
			OCSlotEntity oCSlotEntity = (OCSlotEntity)cnEvent2[0];
			cnEvent2 = new cnEvent(5, 16, 0);
			cnEvent.SendEvent(cnEvent2, 0, 0, 7);
			OCSlotEntity oCSlotEntity2 = (OCSlotEntity)cnEvent2[0];
			if (oCSlotEntity == null && oCSlotEntity2 != null)
			{
				iWeaponSwitched = 3;
			}
			else if (oCSlotEntity2 == null && oCSlotEntity != null)
			{
				iWeaponSwitched = 2;
			}
			else if (oCSlotEntity != null && oCSlotEntity2 != null)
			{
				iWeaponSwitched = 1;
			}
		}
	}

	private void VehicleToggle()
	{
		Logger.Log("VehicleToggle ");
		Transform player = UserContainer.GetPlayer();
		cnAvatarAnimation cnAvatarAnimation2 = player.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
		cnOwnAvatarStatus cnOwnAvatarStatus2 = player.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		bool flag = GameCondition.IsEventCondition(eCondition.eC_Combat);
		if (cnOwnAvatarStatus2.bInsMap || cnAvatarAnimation2.IsSpecialAnimation())
		{
			SoundUtil.Playsound("Action_Failure01");
			return;
		}
		cnAvatarThirdPersonMove cnAvatarThirdPersonMove2 = player.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
		cnSystemMessageManager.SetFocusOUt(focus: true);
		if (cnAvatarAnimation2.iVehicle > 0)
		{
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_VEHICLE_OFF)), 318767264, default(sP_CL2FE_REQ_PC_VEHICLE_OFF));
		}
		else if (!GameCondition.IsCoolTime(10))
		{
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_VEHICLE_ON)), 318767263, default(sP_CL2FE_REQ_PC_VEHICLE_ON));
		}
		else
		{
			cnSystemMessageManager.SetFocusOUt(focus: false);
		}
	}

	private void NanoCharge()
	{
		if (avstatus.iCurActiveNanoSlot >= 0 && !GameCondition.IsCallCoolTime(5) && ownstatus.iBatteryNano > 0)
		{
			cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_CHARGE_NANO_STAMINA
			{
				iPC_ID = status.iID
			}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_CHARGE_NANO_STAMINA)), iPackID: 318767125);
		}
	}

	private bool IsEquipItem(OCSlotEntity entity)
	{
		cnEvent cnEvent2 = null;
		if (entity.Item.iItemType <= 6 || entity.Item.iItemType == 10)
		{
			int num = 0;
			int num2 = 0;
			switch (entity.Item.iItemType)
			{
			case 0:
				num2 = 25;
				break;
			case 1:
				num2 = 23;
				break;
			case 2:
				num2 = 22;
				break;
			case 3:
				num2 = 24;
				break;
			case 4:
				num2 = 20;
				break;
			case 5:
				num2 = 19;
				break;
			case 6:
				num2 = 17;
				break;
			case 10:
				num2 = 26;
				break;
			}
			cnEvent2 = new cnEvent(1, 1);
			int num3 = (entity.Item.iItemOpt >> 16) & 0xFFFF;
			if (num3 > 0)
			{
				cnEvent.SendEvent(cnEvent2, num2, 0, num3);
				ItemElement itemElement = (ItemElement)cnEvent2[0];
				cnEvent.SendEvent(cnEvent2, num2, 0, entity.Item.iItemTableID);
				ItemElement itemElement2 = (ItemElement)cnEvent2[0];
				Logger.Log("ele.m_iMinreqlev " + itemElement2.m_iMinReqLev);
				if (itemElement2 == null || itemElement == null)
				{
					return false;
				}
				if (itemElement2.m_iMinReqLev > status.iLevel)
				{
					num = 1;
				}
				if (itemElement.m_iReqSex != 0 && itemElement.m_iReqSex != avstatus.iGender)
				{
					num = 2;
				}
				if (itemElement.m_iMentor != 0 && itemElement.m_iMentor != ownstatus.iGuide)
				{
					num = 3;
				}
			}
			else
			{
				cnEvent.SendEvent(cnEvent2, num2, 0, entity.Item.iItemTableID);
				ItemElement itemElement3 = (ItemElement)cnEvent2[0];
				if (itemElement3 == null)
				{
					Logger.Log("non Data");
					return false;
				}
				if (itemElement3.m_iMinReqLev > status.iLevel)
				{
					num = 1;
				}
				if (itemElement3.m_iReqSex != 0 && itemElement3.m_iReqSex != avstatus.iGender)
				{
					num = 2;
				}
				if (itemElement3.m_iMentor != 0 && itemElement3.m_iMentor != ownstatus.iGuide)
				{
					num = 3;
				}
			}
			if (num == 0)
			{
				return true;
			}
			cnSystemMessageElement cnSystemMessageElement2 = null;
			switch (num)
			{
			case 1:
				cnSystemMessageElement2 = cnSystemMessageManager.SendSystemMessageBox(gameObject, 17, "", "", (string[])null);
				break;
			case 2:
				cnSystemMessageElement2 = ((avstatus.iGender != 1) ? cnSystemMessageManager.SendSystemMessageBox(gameObject, 134, "", "", (string[])null) : cnSystemMessageManager.SendSystemMessageBox(gameObject, 133, "", "", (string[])null));
				break;
			case 3:
				cnSystemMessageElement2 = cnSystemMessageManager.SendSystemMessageBox(gameObject, 92, "", "", (string[])null);
				break;
			}
			if (cnSystemMessageElement2 != null)
			{
				cnSystemMessageElement2.IconTexture = entity.pIconImage;
			}
			return false;
		}
		return false;
	}

	private int IsChangeWpn()
	{
		int num = 0;
		int num2 = 0;
		cnEvent cnEvent2 = new cnEvent(5, 16, 0);
		cnEvent.SendEvent(cnEvent2, 0, 0, 0);
		OCSlotEntity oCSlotEntity = (OCSlotEntity)cnEvent2[0];
		if (oCSlotEntity != null && !oCSlotEntity.Empty)
		{
			num = 1;
		}
		cnEvent2 = new cnEvent(5, 16, 0);
		cnEvent.SendEvent(cnEvent2, 0, 0, 7);
		oCSlotEntity = (OCSlotEntity)cnEvent2[0];
		if (oCSlotEntity != null && !oCSlotEntity.Empty)
		{
			if (oCSlotEntity.pIconImage == null)
			{
				oCSlotEntity.LoadIconImage();
			}
			if (!IsEquipItem(oCSlotEntity))
			{
				return -1;
			}
		}
		if (oCSlotEntity != null && !oCSlotEntity.Empty)
		{
			num2 = 1;
		}
		if (num == 0 && num2 == 0)
		{
			return -1;
		}
		if (num2 == 0)
		{
			return 1;
		}
		return 0;
	}

	private void TalkNpc(Transform npc)
	{
		if (!(npc == null))
		{
			cnEvent cnEvent2 = new cnEvent(2, 0);
			cnEvent2[0] = 10;
			cnEvent.SendEvent(cnEvent2);
			cnEvent2 = new cnEvent(2, 3, 0);
			cnEvent2[0] = npc;
			cnEvent2[1] = true;
			cnEvent.SendEvent(cnEvent2);
		}
	}

	private void TalkUser(Transform user)
	{
		if (!(user == null))
		{
			cnEvent cnEvent2 = new cnEvent(2, 0);
			cnEvent2[0] = 10;
			cnEvent.SendEvent(cnEvent2);
			cnEvent2 = new cnEvent(2, 3, 0);
			cnEvent2[0] = user;
			cnEvent2[1] = false;
			cnEvent.SendEvent(cnEvent2);
		}
	}

	public void AttackDelayMotion()
	{
		if (pMainWpn == null)
		{
			cnAvatarAnimation cnAvatarAnimation2 = (cnAvatarAnimation)GetComponent(typeof(cnAvatarAnimation));
			cnAvatarAnimation2.Delay(0.15f);
		}
		else if (pMainWpn.m_iTargetMode == 1 || pMainWpn.m_iTargetMode == 0)
		{
			cnAvatarAnimation cnAvatarAnimation3 = (cnAvatarAnimation)GetComponent(typeof(cnAvatarAnimation));
			cnAvatarAnimation3.Delay(0.15f);
		}
	}

	private void AttackTarget(SearchList pcnpcTargetList)
	{
		if (bChangeWpn || this.status.CheckSpecialState(4) || GameCondition.IsCallCoolTime(0))
		{
			return;
		}
		if (localized.WpnOverheat == eWpnOverheat.eUse)
		{
			GameCondition.SetUpdateCoolTime(17);
			if (pMainWpnOverheat != null)
			{
				if (pMainWpn != null && IsMatchJob(pMainWpn))
				{
					fMainWpnOverheat += (float)pMainWpnOverheat.m_iOverheatUse * MatchJobAdv;
				}
				else
				{
					fMainWpnOverheat += pMainWpnOverheat.m_iOverheatUse;
				}
			}
			else
			{
				fMainWpnOverheat = 0f;
			}
		}
		bAttackDelay = false;
		cnAvatarAnimation cnAvatarAnimation2 = (cnAvatarAnimation)GetComponent(typeof(cnAvatarAnimation));
		cnPlayerCamera cnPlayerCamera2 = Camera.main.GetComponent(typeof(cnPlayerCamera)) as cnPlayerCamera;
		if ((bool)cnPlayerCamera2)
		{
			cnPlayerCamera2.SetForceAngle();
		}
		if (pMainWpn != null && pMainWpn.m_iTargetMode == 5)
		{
			int num = hcontainer.IsShootable();
			if (num != -1)
			{
				sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2 = new sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE
				{
					iSkillID = 0
				};
				Vector3 kVec = base.transform.position;
				CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2.iX, ref sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2.iY, ref sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2.iZ, ref kVec);
				Vector3 vector = new Vector3(0f, 0f, 1f);
				vector = Matrix4x4.TRS(Vector3.zero, base.transform.rotation, Vector3.one).MultiplyVector(vector);
				vector.y = 0f;
				vector.Normalize();
				vector *= CoordUtil.Distance_SToC(avstatus.CurAttrib.iAttackRange);
				CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2.iToX, ref sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2.iToY, ref sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2.iToZ, ref vector);
				sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2.iToX += sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2.iX;
				sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2.iToY += sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2.iY;
				sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2.iToZ += sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2.iZ;
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE)), 318767132, sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2);
				cnAvatarAnimation2.AvatarAttack(bAttackDelay);
			}
			return;
		}
		if (pMainWpn != null && pMainWpn.m_iTargetMode == 6)
		{
			int num2 = hcontainer.IsShootable();
			if (num2 != -1)
			{
				sP_CL2FE_REQ_PC_GRENADE_STYLE_FIRE sP_CL2FE_REQ_PC_GRENADE_STYLE_FIRE2 = new sP_CL2FE_REQ_PC_GRENADE_STYLE_FIRE
				{
					iSkillID = 0
				};
				Vector3 kVec2 = base.transform.position;
				int x = 0;
				int y = 0;
				int z = 0;
				CoordUtil.ClientToServer(ref x, ref y, ref z, ref kVec2);
				Vector3 vector2 = new Vector3(0f, 0f, 1f);
				vector2 = Matrix4x4.TRS(Vector3.zero, base.transform.rotation, Vector3.one).MultiplyVector(vector2);
				vector2.y = 0f;
				vector2.Normalize();
				vector2 *= CoordUtil.Distance_SToC(avstatus.CurAttrib.iAttackRange);
				CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_GRENADE_STYLE_FIRE2.iToX, ref sP_CL2FE_REQ_PC_GRENADE_STYLE_FIRE2.iToY, ref sP_CL2FE_REQ_PC_GRENADE_STYLE_FIRE2.iToZ, ref vector2);
				sP_CL2FE_REQ_PC_GRENADE_STYLE_FIRE2.iToX += x;
				sP_CL2FE_REQ_PC_GRENADE_STYLE_FIRE2.iToY += y;
				sP_CL2FE_REQ_PC_GRENADE_STYLE_FIRE2.iToZ += z;
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_GRENADE_STYLE_FIRE)), 318767135, sP_CL2FE_REQ_PC_GRENADE_STYLE_FIRE2);
				cnAvatarAnimation2.AvatarAttack(bAttackDelay);
			}
			return;
		}
		if (pcnpcTargetList.iCount > 0)
		{
			bAttackDelay = true;
			fAttackHideTime = 0.6f;
			csSocketData csSocketData2 = new csSocketData();
			if (bEnableAttackPC)
			{
				sP_CL2FE_REQ_PC_ATTACK_CHARs sP_CL2FE_REQ_PC_ATTACK_CHARs2 = new sP_CL2FE_REQ_PC_ATTACK_CHARs
				{
					iTargetCnt = pcnpcTargetList.iCount
				};
				csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ATTACK_CHARs)) + 4 * sP_CL2FE_REQ_PC_ATTACK_CHARs2.iTargetCnt * 2, 318767248);
				csSocketData2.SetStruct(sP_CL2FE_REQ_PC_ATTACK_CHARs2, 0);
				for (int i = 0; i < pcnpcTargetList.iCount; i++)
				{
					Transform transform = pcnpcTargetList.SearchedList[i];
					MakeBullet(transform);
					Status status = transform.GetComponent(typeof(Status)) as Status;
					int iID = status.iID;
					csSocketData2.SetStruct(iID, Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ATTACK_CHARs)) + 4 * i * 2);
					NpcMoveController npcMoveController = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
					if ((bool)npcMoveController)
					{
						int num3 = 4;
						csSocketData2.SetStruct(num3, Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ATTACK_CHARs)) + 4 * (i * 2 + 1));
					}
					else
					{
						int num4 = 1;
						csSocketData2.SetStruct(num4, Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ATTACK_CHARs)) + 4 * (i * 2 + 1));
					}
				}
			}
			else
			{
				sP_CL2FE_REQ_PC_ATTACK_NPCs sP_CL2FE_REQ_PC_ATTACK_NPCs2 = new sP_CL2FE_REQ_PC_ATTACK_NPCs
				{
					iNPCCnt = pcnpcTargetList.iCount
				};
				csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ATTACK_NPCs)) + 4 * sP_CL2FE_REQ_PC_ATTACK_NPCs2.iNPCCnt, 318767110);
				csSocketData2.SetStruct(sP_CL2FE_REQ_PC_ATTACK_NPCs2, 0);
				for (int j = 0; j < pcnpcTargetList.iCount; j++)
				{
					Transform transform2 = pcnpcTargetList.SearchedList[j];
					MakeBullet(transform2);
					Status status2 = transform2.GetComponent(typeof(Status)) as Status;
					int iID2 = status2.iID;
					csSocketData2.SetStruct(iID2, Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ATTACK_NPCs)) + 4 * j);
				}
			}
			cnEvent cnEvent2 = new cnEvent(3, 2);
			cnEvent2[0] = csSocketData2;
			cnEvent.SendEvent(cnEvent2);
		}
		else
		{
			MakeBullet(null);
		}
		cnAvatarAnimation2.AvatarAttack(bAttackDelay);
	}

	private void AttackTargetUserSkill(SearchList pcnpcTargetList)
	{
		if (bChangeWpn)
		{
			return;
		}
		if (this.status.CheckSpecialState(4))
		{
			Logger.Log("status.CheckSpecialState ");
		}
		else
		{
			if (GameCondition.IsCallCoolTime(0))
			{
				return;
			}
			bAttackDelay = false;
			cnPlayerCamera cnPlayerCamera2 = Camera.main.GetComponent(typeof(cnPlayerCamera)) as cnPlayerCamera;
			if ((bool)cnPlayerCamera2)
			{
				cnPlayerCamera2.SetForceAngle();
			}
			if (pMainWpn != null && pMainWpn.m_iTargetMode == 5)
			{
				int num = hcontainer.IsShootable();
				if (num != -1)
				{
					sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2 = new sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE
					{
						iSkillID = 0
					};
					Vector3 kVec = base.transform.position;
					CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2.iX, ref sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2.iY, ref sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2.iZ, ref kVec);
					Vector3 vector = new Vector3(0f, 0f, 1f);
					vector = Matrix4x4.TRS(Vector3.zero, base.transform.rotation, Vector3.one).MultiplyVector(vector);
					vector.y = 0f;
					vector.Normalize();
					vector *= CoordUtil.Distance_SToC(avstatus.CurAttrib.iAttackRange);
					CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2.iToX, ref sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2.iToY, ref sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2.iToZ, ref vector);
					sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2.iToX += sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2.iX;
					sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2.iToY += sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2.iY;
					sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2.iToZ += sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2.iZ;
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE)), 318767132, sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE2);
				}
			}
			else if (pMainWpn != null && pMainWpn.m_iTargetMode == 6)
			{
				int num2 = hcontainer.IsShootable();
				if (num2 != -1)
				{
					sP_CL2FE_REQ_PC_GRENADE_STYLE_FIRE sP_CL2FE_REQ_PC_GRENADE_STYLE_FIRE2 = new sP_CL2FE_REQ_PC_GRENADE_STYLE_FIRE
					{
						iSkillID = 0
					};
					Vector3 kVec2 = base.transform.position;
					int x = 0;
					int y = 0;
					int z = 0;
					CoordUtil.ClientToServer(ref x, ref y, ref z, ref kVec2);
					Vector3 vector2 = new Vector3(0f, 0f, 1f);
					vector2 = Matrix4x4.TRS(Vector3.zero, base.transform.rotation, Vector3.one).MultiplyVector(vector2);
					vector2.y = 0f;
					vector2.Normalize();
					vector2 *= CoordUtil.Distance_SToC(avstatus.CurAttrib.iAttackRange);
					CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_GRENADE_STYLE_FIRE2.iToX, ref sP_CL2FE_REQ_PC_GRENADE_STYLE_FIRE2.iToY, ref sP_CL2FE_REQ_PC_GRENADE_STYLE_FIRE2.iToZ, ref vector2);
					sP_CL2FE_REQ_PC_GRENADE_STYLE_FIRE2.iToX += x;
					sP_CL2FE_REQ_PC_GRENADE_STYLE_FIRE2.iToY += y;
					sP_CL2FE_REQ_PC_GRENADE_STYLE_FIRE2.iToZ += z;
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_GRENADE_STYLE_FIRE)), 318767135, sP_CL2FE_REQ_PC_GRENADE_STYLE_FIRE2);
				}
			}
			else if (pcnpcTargetList.iCount > 0)
			{
				bAttackDelay = true;
				fAttackHideTime = 0.6f;
				csSocketData csSocketData2 = new csSocketData();
				if (bEnableAttackPC)
				{
					sP_CL2FE_REQ_PC_ATTACK_CHARs sP_CL2FE_REQ_PC_ATTACK_CHARs2 = new sP_CL2FE_REQ_PC_ATTACK_CHARs
					{
						iTargetCnt = pcnpcTargetList.iCount
					};
					csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ATTACK_CHARs)) + 4 * sP_CL2FE_REQ_PC_ATTACK_CHARs2.iTargetCnt * 2, 318767248);
					csSocketData2.SetStruct(sP_CL2FE_REQ_PC_ATTACK_CHARs2, 0);
					for (int i = 0; i < pcnpcTargetList.iCount; i++)
					{
						Transform transform = pcnpcTargetList.SearchedList[i];
						MakeBullet(transform);
						Status status = transform.GetComponent(typeof(Status)) as Status;
						int iID = status.iID;
						csSocketData2.SetStruct(iID, Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ATTACK_CHARs)) + 4 * i * 2);
						NpcMoveController npcMoveController = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
						if ((bool)npcMoveController)
						{
							int num3 = 4;
							csSocketData2.SetStruct(num3, Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ATTACK_CHARs)) + 4 * (i * 2 + 1));
						}
						else
						{
							int num4 = 1;
							Logger.Log(num4);
							csSocketData2.SetStruct(num4, Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ATTACK_CHARs)) + 4 * (i * 2 + 1));
						}
					}
				}
				else
				{
					sP_CL2FE_REQ_PC_ATTACK_NPCs sP_CL2FE_REQ_PC_ATTACK_NPCs2 = new sP_CL2FE_REQ_PC_ATTACK_NPCs
					{
						iNPCCnt = pcnpcTargetList.iCount
					};
					csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ATTACK_NPCs)) + 4 * sP_CL2FE_REQ_PC_ATTACK_NPCs2.iNPCCnt, 318767110);
					csSocketData2.SetStruct(sP_CL2FE_REQ_PC_ATTACK_NPCs2, 0);
					for (int j = 0; j < pcnpcTargetList.iCount; j++)
					{
						Transform transform2 = pcnpcTargetList.SearchedList[j];
						MakeBullet(transform2);
						Status status2 = transform2.GetComponent(typeof(Status)) as Status;
						int iID2 = status2.iID;
						csSocketData2.SetStruct(iID2, Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ATTACK_NPCs)) + 4 * j);
					}
				}
				cnEvent cnEvent2 = new cnEvent(3, 2);
				cnEvent2[0] = csSocketData2;
				cnEvent.SendEvent(cnEvent2);
			}
			else
			{
				MakeBullet(null);
			}
		}
	}

	private void MakeBullet(Transform pTarget)
	{
		int iBulletType = 1;
		NanoContainer nanoContainer = GetComponent(typeof(NanoContainer)) as NanoContainer;
		if (pMainWpn != null)
		{
			iBulletType = pMainWpn.m_iEffect1;
			if (ownstatus.iBatteryWpn > 0 && pMainWpn.m_iEffect2 != 0)
			{
				iBulletType = pMainWpn.m_iEffect2;
			}
		}
		if ((bool)pTarget)
		{
			AvatarUtil.MakeBullet(transform, pTarget, iBulletType, 0);
			return;
		}
		Vector3 vector = new Vector3(0f, 0f, 1f);
		vector = Matrix4x4.TRS(Vector3.zero, transform.rotation, Vector3.one).MultiplyVector(vector);
		vector.Normalize();
		vector *= CoordUtil.Distance_SToC(avstatus.CurAttrib.iAttackRange);
		vector.y++;
		AvatarUtil.MakeBullet(transform, transform.position + vector, iBulletType, 0);
	}

	private void SearchNanoSkillTarget()
	{
		if (avstatus.iCurActiveNanoSlot < 0)
		{
			return;
		}
		int iSkillID = ownstatus.aNanoBank[ownstatus.iNanoSlot[avstatus.iCurActiveNanoSlot]].iSkillID;
		if (iSkillID <= 0)
		{
			return;
		}
		SkillElement skillElement = (SkillElement)TableContainer.GetTableData(12, 0, iSkillID);
		if (ownstatus.aNanoBank[ownstatus.iNanoSlot[avstatus.iCurActiveNanoSlot]].iStamina <= 0 || skillElement.m_iBatteryDrainType != 1)
		{
			return;
		}
		targetList.Clear();
		if (skillElement.m_iEffectType == 1)
		{
			if (skillElement.m_iEffectTarget == 1)
			{
				if (skillElement.m_iTargetType == 1)
				{
					if (mobinfo.InfoAvatar != null)
					{
						Status status = mobinfo.InfoAvatar.GetComponent(typeof(Status)) as Status;
						if (status.fDistance <= CoordUtil.Distance_SToC(skillElement.m_iEffectRange) && status.iTeam > 1)
						{
							targetList.Add(mobinfo.InfoAvatar);
						}
					}
				}
				else if (skillElement.m_iTargetType == 2)
				{
					if (mobinfo.InfoAvatar != null)
					{
						Status status2 = mobinfo.InfoAvatar.GetComponent(typeof(Status)) as Status;
						if (status2.fDistance <= CoordUtil.Distance_SToC(skillElement.m_iEffectRange) && status2.iTeam == 1)
						{
							targetList.Add(mobinfo.InfoAvatar);
						}
					}
				}
				else if (skillElement.m_iTargetType == 3)
				{
					Logger.Log("Error!! Not valid skill target type");
				}
			}
			else if (skillElement.m_iEffectTarget == 3)
			{
				if (skillElement.m_iTargetType == 1)
				{
					if (mobinfo.InfoAvatar != null)
					{
						Status status3 = mobinfo.InfoAvatar.GetComponent(typeof(Status)) as Status;
						if (status3.iTeam > 1)
						{
							pNpcContainer.GetSkillConeList(targetList, skillElement.m_iEffectAngle, CoordUtil.Distance_SToC(skillElement.m_iEffectRange), base.transform);
							if (targetList.IsMember(mobinfo.InfoAvatar))
							{
								targetList.Insert(mobinfo.InfoAvatar);
							}
							else
							{
								targetList.Clear();
							}
						}
					}
					else if (skillElement.m_iTargetType == 2 && mobinfo.InfoAvatar != null)
					{
						Status status4 = mobinfo.InfoAvatar.GetComponent(typeof(Status)) as Status;
						if (this.status.iTeam == 1)
						{
							pUserContainer.GetSkillConeList(targetList, skillElement.m_iEffectAngle, CoordUtil.Distance_SToC(skillElement.m_iEffectRange), base.transform);
							if (targetList.IsMember(mobinfo.InfoAvatar))
							{
								targetList.Insert(mobinfo.InfoAvatar);
							}
							else
							{
								targetList.Clear();
							}
						}
					}
				}
			}
			else if (skillElement.m_iEffectTarget != 4)
			{
				if (skillElement.m_iEffectTarget == 5)
				{
					if (skillElement.m_iTargetType == 1)
					{
						pNpcContainer.GetNearListMobTeam(targetList, base.transform.position, CoordUtil.Distance_SToC(skillElement.m_iEffectArea));
					}
					else if (skillElement.m_iTargetType == 2)
					{
						pUserContainer.GetNearListAnyTeam(targetList, base.transform.position, CoordUtil.Distance_SToC(skillElement.m_iEffectArea));
					}
				}
				else if (skillElement.m_iEffectTarget == 6)
				{
					if (skillElement.m_iTargetType == 1)
					{
						if (mobinfo.InfoAvatar != null)
						{
							Status status5 = mobinfo.InfoAvatar.GetComponent(typeof(Status)) as Status;
							if (status5.iTeam > 1)
							{
								pNpcContainer.GetNearListMobTeam(targetList, mobinfo.InfoAvatar.position, CoordUtil.Distance_SToC(skillElement.m_iEffectArea));
								targetList.Insert(mobinfo.InfoAvatar);
							}
						}
					}
					else if (skillElement.m_iTargetType == 2 && mobinfo.InfoAvatar != null)
					{
						Status status6 = mobinfo.InfoAvatar.GetComponent(typeof(Status)) as Status;
						if (this.status.iTeam == 1)
						{
							pUserContainer.GetNearListAnyTeam(targetList, mobinfo.InfoAvatar.position, CoordUtil.Distance_SToC(skillElement.m_iEffectArea));
							targetList.Insert(mobinfo.InfoAvatar);
						}
					}
				}
			}
			int num = targetList.iCount;
			if (num > skillElement.m_iTargetNumber)
			{
				num = skillElement.m_iTargetNumber;
			}
			for (int i = 0; i < num; i++)
			{
				Transform transform = targetList.SearchedList[i];
				PrintName printName = transform.GetComponent(typeof(PrintName)) as PrintName;
				printName.SetSkillIcon(bFlag: true);
			}
		}
		else
		{
			Logger.Log("Something wrong!! Nano skill is not a type of Target.");
		}
	}

	private void NanoSkillUse()
	{
		if (avstatus.iCurActiveNanoSlot < 0)
		{
			return;
		}
		int iSkillID = ownstatus.aNanoBank[ownstatus.iNanoSlot[avstatus.iCurActiveNanoSlot]].iSkillID;
		if (iSkillID <= 0)
		{
			return;
		}
		SkillElement skillElement = (SkillElement)TableContainer.GetTableData(12, 0, iSkillID);
		if (skillElement == null || ownstatus.aNanoBank[ownstatus.iNanoSlot[avstatus.iCurActiveNanoSlot]].iStamina <= 0 || skillElement.m_iBatteryDrainType != 1)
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
		if (skillElement.m_iEffectType == 1)
		{
			if (skillElement.m_iEffectTarget == 1)
			{
				if (skillElement.m_iTargetType == 1)
				{
					if (mobinfo.InfoAvatar != null)
					{
						Status status = mobinfo.InfoAvatar.GetComponent(typeof(Status)) as Status;
						if (status.fDistance <= CoordUtil.Distance_SToC(skillElement.m_iEffectRange) && status.iTeam > 1)
						{
							sP_CL2FE_REQ_NANO_SKILL_USE2.iArg1 = status.iID;
							targetList.Add(mobinfo.InfoAvatar);
						}
					}
				}
				else if (skillElement.m_iTargetType == 2)
				{
					if (mobinfo.InfoAvatar != null)
					{
						Status status2 = mobinfo.InfoAvatar.GetComponent(typeof(Status)) as Status;
						if (status2.fDistance <= CoordUtil.Distance_SToC(skillElement.m_iEffectRange) && status2.iTeam == 1)
						{
							sP_CL2FE_REQ_NANO_SKILL_USE2.iArg1 = status2.iID;
							targetList.Add(mobinfo.InfoAvatar);
						}
					}
				}
				else if (skillElement.m_iTargetType == 3)
				{
					Logger.Log("Error!! Not valid skill target type");
				}
			}
			else if (skillElement.m_iEffectTarget == 2)
			{
				if (skillElement.m_iSkillType == 29)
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
							cnAvatarThirdPersonMove2.Jump(CoordUtil.Distance_SToC(avstatus.CurAttrib.iJumpHeight) + CoordUtil.Distance_SToC(skillElement.m_iValueA[iValue]));
						}
						else
						{
							cnAvatarThirdPersonMove2.Jump(CoordUtil.Distance_SToC(avstatus.CurAttrib.iJumpHeight) + CoordUtil.Distance_SToC(skillElement.m_iValueA[0]));
						}
					}
				}
				else if (skillElement.m_iSkillType == 27 || skillElement.m_iSkillType == 28)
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
			else if (skillElement.m_iEffectTarget == 3)
			{
				if (skillElement.m_iTargetType == 1)
				{
					if (mobinfo.InfoAvatar != null)
					{
						Status status3 = mobinfo.InfoAvatar.GetComponent(typeof(Status)) as Status;
						if (status3.iTeam > 1)
						{
							pNpcContainer.GetSkillConeList(targetList, skillElement.m_iEffectAngle, CoordUtil.Distance_SToC(skillElement.m_iEffectRange), base.transform);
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
				else if (skillElement.m_iTargetType == 2)
				{
					if (mobinfo.InfoAvatar != null)
					{
						Status status4 = mobinfo.InfoAvatar.GetComponent(typeof(Status)) as Status;
						if (this.status.iTeam == 1)
						{
							pUserContainer.GetSkillConeList(targetList, skillElement.m_iEffectAngle, CoordUtil.Distance_SToC(skillElement.m_iEffectRange), base.transform);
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
				else if (skillElement.m_iTargetType == 3)
				{
					Logger.Log("Error!! not a valid skill target type");
				}
			}
			else if (skillElement.m_iEffectTarget == 4)
			{
				Logger.Log("Something wrong!!! Not a valid skill target type!!!");
			}
			else if (skillElement.m_iEffectTarget == 5)
			{
				sP_CL2FE_REQ_NANO_SKILL_USE2.iArg1 = this.status.iID;
				if (skillElement.m_iTargetType == 1)
				{
					pNpcContainer.GetNearListMobTeam(targetList, base.transform.position, CoordUtil.Distance_SToC(skillElement.m_iEffectArea));
				}
				else if (skillElement.m_iTargetType == 2)
				{
					targetList.Add(base.transform);
					pUserContainer.GetNearListAnyTeam(targetList, base.transform.position, CoordUtil.Distance_SToC(skillElement.m_iEffectArea));
				}
				else if (skillElement.m_iTargetType == 3)
				{
					targetList.Add(base.transform);
				}
			}
			else if (skillElement.m_iEffectTarget == 6)
			{
				if (skillElement.m_iTargetType == 1)
				{
					if (mobinfo.InfoAvatar != null)
					{
						Status status5 = mobinfo.InfoAvatar.GetComponent(typeof(Status)) as Status;
						if (status5.iTeam > 1)
						{
							pNpcContainer.GetNearListMobTeam(targetList, mobinfo.InfoAvatar.position, CoordUtil.Distance_SToC(skillElement.m_iEffectArea));
							targetList.Insert(mobinfo.InfoAvatar);
							sP_CL2FE_REQ_NANO_SKILL_USE2.iArg1 = status5.iID;
						}
					}
				}
				else if (skillElement.m_iTargetType == 2)
				{
					if (mobinfo.InfoAvatar != null)
					{
						Status status6 = mobinfo.InfoAvatar.GetComponent(typeof(Status)) as Status;
						if (this.status.iTeam == 1)
						{
							pUserContainer.GetNearListAnyTeam(targetList, mobinfo.InfoAvatar.position, CoordUtil.Distance_SToC(skillElement.m_iEffectArea));
							targetList.Insert(mobinfo.InfoAvatar);
							sP_CL2FE_REQ_NANO_SKILL_USE2.iArg1 = status6.iID;
						}
					}
				}
				else if (skillElement.m_iTargetType == 3)
				{
					Logger.Log("Error!! Not a valid skill target type");
				}
			}
			if (targetList.iCount > 0)
			{
				if (targetList.iCount > skillElement.m_iTargetNumber)
				{
					sP_CL2FE_REQ_NANO_SKILL_USE2.iTargetCnt = skillElement.m_iTargetNumber;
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
				if (!GameCondition.IsCallCoolTime(6 + avstatus.iCurActiveNanoSlot))
				{
					CoolTimeCheck(skillElement.m_iCoolType);
					cnEvent2[0] = csSocketData2;
					cnEvent.SendEvent(cnEvent2);
					NanoContainer nanoContainer = GetComponent(typeof(NanoContainer)) as NanoContainer;
					nanoContainer.SkillAnimation();
				}
			}
		}
		else
		{
			Logger.Log("Something wrong!! Nano skill is not a type of Target.");
		}
	}

	private void CoolTimeCheck(int iCoolType)
	{
		for (int i = 0; (long)i < 3L; i++)
		{
			if (i != avstatus.iCurActiveNanoSlot && ownstatus.iNanoSlot[i] > 0)
			{
				int iSkillID = ownstatus.aNanoBank[ownstatus.iNanoSlot[i]].iSkillID;
				SkillElement skillElement = null;
				skillElement = (SkillElement)TableContainer.GetTableData(12, 0, iSkillID);
				if (iCoolType != 0 && skillElement.m_iCoolType == iCoolType)
				{
					GameCondition.SetUpdateCoolTime(6 + i);
				}
			}
		}
	}

	public void ChangeWpn()
	{
		ColorList.Clear();
		ActorSkinCombiner actorSkinCombiner = (ActorSkinCombiner)pModel.GetComponent(typeof(ActorSkinCombiner));
		if (!(actorSkinCombiner.Objcontain[3] != null))
		{
			return;
		}
		Component[] componentsInChildren = actorSkinCombiner.Objcontain[3].GetComponentsInChildren(typeof(Renderer));
		Component[] array = componentsInChildren;
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			Renderer renderer = (Renderer)array[i];
			if (renderer.material.HasProperty("_Color"))
			{
				Color color = renderer.material.GetColor("_Color");
				ColorList.Add(color);
			}
			Material[] sharedMaterials = renderer.sharedMaterials;
			int num2 = sharedMaterials.Length;
			for (int j = 0; j < num2; j++)
			{
				Material material = sharedMaterials[j];
				if (material.HasProperty("_Color"))
				{
					Color color2 = material.GetColor("_Color");
					ColorList.Add(color2);
				}
			}
		}
	}

	public void ClearColor()
	{
		int index = 0;
		ActorSkinCombiner actorSkinCombiner = (ActorSkinCombiner)pModel.GetComponent(typeof(ActorSkinCombiner));
		if (actorSkinCombiner.Objcontain[3] != null && ColorList != null && ColorList.Count > 0)
		{
			Component[] componentsInChildren = actorSkinCombiner.Objcontain[3].GetComponentsInChildren(typeof(Renderer));
			Component[] array = componentsInChildren;
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				Renderer renderer = (Renderer)array[i];
				if (renderer.material.HasProperty("_Color"))
				{
					Color value = (Color)ColorList[index];
					renderer.material.SetColor("_Color", value);
				}
				Material[] sharedMaterials = renderer.sharedMaterials;
				int num2 = sharedMaterials.Length;
				for (int j = 0; j < num2; j++)
				{
					Material material = sharedMaterials[j];
					if (material.HasProperty("_Color"))
					{
						Color value2 = (Color)ColorList[index];
						material.SetColor("_Color", value2);
					}
				}
			}
		}
		ColorList.Clear();
	}

	public void CheckHit(Color scol)
	{
		if (localized.WpnOverheat != eWpnOverheat.eUse || pMainWpnOverheat == null)
		{
			return;
		}
		float num = ((float)pMainWpnOverheat.m_iOverheatMax - fMainWpnOverheat) / (float)pMainWpnOverheat.m_iOverheatMax;
		if (num < 0f)
		{
			num = 0f;
		}
		int index = 0;
		if (num < 0.5f)
		{
			int num2 = (int)(Time.time * 1000f);
			if (num2 % iOverHitLoop < 250)
			{
				num = 0.5f;
			}
		}
		ActorSkinCombiner actorSkinCombiner = (ActorSkinCombiner)pModel.GetComponent(typeof(ActorSkinCombiner));
		if (!(actorSkinCombiner.Objcontain[3] != null) || ColorList.Count <= 0)
		{
			return;
		}
		Component[] componentsInChildren = actorSkinCombiner.Objcontain[3].GetComponentsInChildren(typeof(Renderer));
		Component[] array = componentsInChildren;
		int num3 = array.Length;
		for (int i = 0; i < num3; i++)
		{
			Renderer renderer = (Renderer)array[i];
			if (renderer.material.HasProperty("_Color"))
			{
				Color color = (Color)ColorList[index];
				Color color2 = renderer.material.GetColor("_Color");
				color2.g = color.g * num;
				color2.b = color.b * num;
				color2.r = Mathf.Min(color.r + color.r * (1f - num), 1f);
				Color value = color2 * scol;
				renderer.material.SetColor("_Color", value);
			}
			Material[] sharedMaterials = renderer.sharedMaterials;
			int num4 = sharedMaterials.Length;
			for (int j = 0; j < num4; j++)
			{
				Material material = sharedMaterials[j];
				if (material.HasProperty("_Color"))
				{
					Color color3 = (Color)ColorList[index];
					Color color4 = color3;
					color4.g = color3.g * num;
					color4.b = color3.b * num;
					color4.r = Mathf.Min(color3.r + color3.r * (1f - num), 1f);
					Color value2 = color4 * scol;
					renderer.material.SetColor("_Color", value2);
				}
			}
		}
	}
}

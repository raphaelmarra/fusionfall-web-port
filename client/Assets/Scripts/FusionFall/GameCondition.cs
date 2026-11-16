using System.Collections.Generic;
using UnityEngine;

public class GameCondition
{
	protected static float[] fArrCoolTimeMax = new float[19];

	protected static float[] fArrCurCoolTime = new float[19];

	protected static string errString;

	protected static Dictionary<int, sItemCoolTime> dicCoolTime = new Dictionary<int, sItemCoolTime>();

	protected static Dictionary<int, sItemCoolTime> dicClassSkillTime = new Dictionary<int, sItemCoolTime>();

	protected static Dictionary<int, sItemCoolTime> dicClassSkillCoolTime = new Dictionary<int, sItemCoolTime>();

	protected static sUpdateEventCondition[] ArrGameCondition = new sUpdateEventCondition[64];

	private static int iGameCondition;

	public static Transform gameManager;

	protected static float fGameTime;

	public static bool InitCoolTime()
	{
		for (int i = 0; i < 19; i++)
		{
			fArrCoolTimeMax[i] = 0f;
			fArrCurCoolTime[i] = 0f;
		}
		fArrCoolTimeMax[2] = 1f;
		fArrCoolTimeMax[3] = 0.5f;
		fArrCoolTimeMax[4] = 0.3f;
		fArrCoolTimeMax[9] = 0.5f;
		fArrCoolTimeMax[10] = 0.5f;
		fArrCoolTimeMax[5] = 1f;
		fArrCoolTimeMax[14] = 0.5f;
		fArrCoolTimeMax[11] = 10f;
		fArrCoolTimeMax[12] = 60f;
		return true;
	}

	public static void SetCoolTimeMax(int iCoolTimeType, float fCoolTimeMax)
	{
		fArrCoolTimeMax[iCoolTimeType] = fCoolTimeMax;
	}

	public static void SetCoolTime(int iCoolTimeType, float fTime)
	{
		fArrCurCoolTime[iCoolTimeType] = fTime;
	}

	public static float GetCoolTime(int iCoolTimeType)
	{
		return fArrCurCoolTime[iCoolTimeType];
	}

	public static float GetCoolTimeMax(int iCoolTimeType)
	{
		return fArrCoolTimeMax[iCoolTimeType];
	}

	public static void SetUpdateCoolTime(int iCoolTimeType)
	{
		fArrCurCoolTime[iCoolTimeType] = Time.time;
	}

	public static bool IsCoolTime(int iCoolTimeType)
	{
		if (Time.time - fArrCurCoolTime[iCoolTimeType] < fArrCoolTimeMax[iCoolTimeType])
		{
			return true;
		}
		return false;
	}

	public static bool IsCallCoolTime(int eTime)
	{
		if (IsCoolTime(eTime))
		{
			return true;
		}
		fArrCurCoolTime[eTime] = Time.time;
		return false;
	}

	public static void SetGameCondition(eCondition eECondition, bool Enable)
	{
		if (Enable)
		{
			iGameCondition |= 1 << (int)(eECondition & (eCondition)0x1F);
			return;
		}
		if ((iGameCondition & (1 << (int)eECondition)) > 0)
		{
			iGameCondition -= 1 << (int)(eECondition & (eCondition)0x1F);
		}
		ArrGameCondition[(int)eECondition].pFunc = null;
	}

	public static void SetGameCondition(eCondition eECondition, bool Enable, ConditionDelegate func, params object[] arrObj)
	{
		if (Enable)
		{
			iGameCondition |= 1 << (int)(eECondition & (eCondition)0x1F);
		}
		else if ((iGameCondition & (1 << (int)eECondition)) > 0)
		{
			iGameCondition -= 1 << (int)(eECondition & (eCondition)0x1F);
		}
		if (ArrGameCondition[(int)eECondition] == null)
		{
			ArrGameCondition[(int)eECondition] = new sUpdateEventCondition();
		}
		ArrGameCondition[(int)eECondition].pFunc = func;
		ArrGameCondition[(int)eECondition].sECState.iCondition = (long)eECondition;
		ArrGameCondition[(int)eECondition].sECState.ValueList.Clear();
		for (int i = 0; i < arrObj.Length; i++)
		{
			ArrGameCondition[(int)eECondition].sECState.ValueList.Add(arrObj[i]);
		}
	}

	public static void UpdateGameCondition()
	{
		for (int i = 0; i < 64; i++)
		{
			if (ArrGameCondition[i] != null && ArrGameCondition[i].pFunc != null && ArrGameCondition[i].pFunc(ArrGameCondition[i].sECState) == 1)
			{
				ArrGameCondition[i].pFunc = null;
			}
		}
	}

	public static bool IsEventCondition(eCondition eECondition)
	{
		if ((iGameCondition & (1 << (int)eECondition)) > 0)
		{
			return true;
		}
		return false;
	}

	public static string IsConditionOKErrString(eCheckCondition checkCondition, bool bOther)
	{
		string result = "";
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent2[0] = 13;
		cnEvent.SendEvent(cnEvent2);
		StatusTableScript statusTableScript = (StatusTableScript)cnEvent2[0];
		int num = 1;
		if (statusTableScript != null)
		{
			for (num = 1; num < 18; num++)
			{
				if (!IsEventCondition((eCondition)num))
				{
					continue;
				}
				StatusElement statusElement = (StatusElement)statusTableScript.GetAt(0, num);
				if (bOther)
				{
					if (statusElement.m_iConditionMap[(int)checkCondition * 2 + 1] == 0)
					{
						return result = GetConditionErr((eCondition)num, checkCondition, bOther: false);
					}
				}
				else if (statusElement.m_iConditionMap[(int)checkCondition * 2] == 0)
				{
					return result = GetConditionErr((eCondition)num, checkCondition, bOther: true);
				}
			}
		}
		else
		{
			result = "NotTable";
		}
		return result;
	}

	public static int IsConditionOKErrCode(eCheckCondition checkCondition, bool bOther)
	{
		int result = -1;
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent2[0] = 13;
		cnEvent.SendEvent(cnEvent2);
		StatusTableScript statusTableScript = (StatusTableScript)cnEvent2[0];
		int num = 1;
		if (statusTableScript != null)
		{
			for (num = 1; num < 18; num++)
			{
				if (!IsEventCondition((eCondition)num))
				{
					continue;
				}
				StatusElement statusElement = (StatusElement)statusTableScript.GetAt(0, num);
				if (bOther)
				{
					if (statusElement.m_iConditionMap[(int)checkCondition * 2 + 1] == 0)
					{
						return result = num;
					}
				}
				else if (statusElement.m_iConditionMap[(int)checkCondition * 2] == 0)
				{
					return result = num;
				}
			}
		}
		else
		{
			result = -1;
		}
		return result;
	}

	private static string GetConditionErr(eCondition condition, eCheckCondition checkCondition, bool bOther)
	{
		string result = "impossibility";
		if (checkCondition == eCheckCondition.eCC_Trade)
		{
		}
		return result;
	}

	public static bool IsItemCoolTime(int iSkillNumber)
	{
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent.SendEvent(cnEvent2, TableContainer.TableObject.SkillTable);
		SkillTableScript skillTableScript = (SkillTableScript)cnEvent2[0];
		SkillElement skillElement = (SkillElement)skillTableScript.GetAt(0, iSkillNumber);
		if (skillElement.m_iCoolTime > 0)
		{
			if (dicCoolTime.ContainsKey(skillElement.m_iCoolType))
			{
				sItemCoolTime sItemCoolTime2 = dicCoolTime[skillElement.m_iCoolType];
				if (Time.time - sItemCoolTime2.TimeMax < sItemCoolTime2.CoolTimeMax)
				{
					return true;
				}
				sItemCoolTime2.CoolTimeMax = (float)skillElement.m_iCoolTime * 0.1f;
				sItemCoolTime2.TimeMax = Time.time;
			}
			else
			{
				sItemCoolTime sItemCoolTime3 = new sItemCoolTime();
				sItemCoolTime3.CoolTimeMax = (float)skillElement.m_iCoolTime * 0.1f;
				sItemCoolTime3.TimeMax = Time.time;
				dicCoolTime.Add(skillElement.m_iCoolType, sItemCoolTime3);
			}
		}
		return false;
	}

	public static float IsItemCoolTimePercent(int iSkillNumber)
	{
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent.SendEvent(cnEvent2, TableContainer.TableObject.SkillTable);
		SkillTableScript skillTableScript = (SkillTableScript)cnEvent2[0];
		SkillElement skillElement = (SkillElement)skillTableScript.GetAt(0, iSkillNumber);
		if (skillElement.m_iCoolTime > 0 && dicCoolTime.ContainsKey(skillElement.m_iCoolType))
		{
			sItemCoolTime sItemCoolTime2 = dicCoolTime[skillElement.m_iCoolType];
			if (Time.time - sItemCoolTime2.TimeMax < sItemCoolTime2.CoolTimeMax)
			{
				return 1f - (Time.time - sItemCoolTime2.TimeMax) / sItemCoolTime2.CoolTimeMax;
			}
			return 0f;
		}
		return 0f;
	}

	public static float IsClassSkillCoolTime(int iSkillNumber)
	{
		if (dicClassSkillCoolTime.ContainsKey(iSkillNumber))
		{
			sItemCoolTime sItemCoolTime2 = dicClassSkillCoolTime[iSkillNumber];
			if (Time.time - sItemCoolTime2.TimeMax < sItemCoolTime2.CoolTimeMax)
			{
				return sItemCoolTime2.CoolTimeMax - (Time.time - sItemCoolTime2.TimeMax);
			}
			return 0f;
		}
		return 0f;
	}

	public static float IsClassSkillTime(int iSkillNumber)
	{
		if (iSkillNumber == 0)
		{
			return 0f;
		}
		if (dicClassSkillTime.ContainsKey(iSkillNumber))
		{
			sItemCoolTime sItemCoolTime2 = dicClassSkillTime[iSkillNumber];
			if (Time.time - sItemCoolTime2.TimeMax < sItemCoolTime2.CoolTimeMax)
			{
				return sItemCoolTime2.CoolTimeMax - (Time.time - sItemCoolTime2.TimeMax);
			}
			return 0f;
		}
		return 0f;
	}

	public static bool IsClassSkillCallCoolTime(int iSkillNumber, float fMaxAniTime, int iSkillCoolNumber, float fCoolTime)
	{
		if (dicClassSkillTime.ContainsKey(iSkillNumber))
		{
			sItemCoolTime sItemCoolTime2 = dicClassSkillTime[iSkillNumber];
			if (Time.time - sItemCoolTime2.TimeMax < sItemCoolTime2.CoolTimeMax)
			{
				return true;
			}
			sItemCoolTime2.CoolTimeMax = fMaxAniTime;
			sItemCoolTime2.TimeMax = Time.time;
		}
		else
		{
			sItemCoolTime sItemCoolTime3 = new sItemCoolTime();
			sItemCoolTime3.CoolTimeMax = fMaxAniTime;
			sItemCoolTime3.TimeMax = Time.time;
			dicClassSkillTime.Add(iSkillNumber, sItemCoolTime3);
		}
		if (dicClassSkillCoolTime.ContainsKey(iSkillCoolNumber))
		{
			sItemCoolTime sItemCoolTime4 = dicClassSkillCoolTime[iSkillCoolNumber];
			if (Time.time - sItemCoolTime4.TimeMax < sItemCoolTime4.CoolTimeMax)
			{
				return true;
			}
			sItemCoolTime4.CoolTimeMax = fCoolTime;
			sItemCoolTime4.TimeMax = Time.time;
		}
		else
		{
			sItemCoolTime sItemCoolTime5 = new sItemCoolTime();
			sItemCoolTime5.CoolTimeMax = fCoolTime;
			sItemCoolTime5.TimeMax = Time.time;
			dicClassSkillCoolTime.Add(iSkillCoolNumber, sItemCoolTime5);
		}
		return false;
	}

	public static void QuickItemCool(Rect rect, int itemID)
	{
		cnEvent cnEvent2 = new cnEvent(1, 1);
		cnEvent.SendEvent(cnEvent2, 27, 0, itemID);
		GeneralItemElement generalItemElement = (GeneralItemElement)cnEvent2[0];
		float num = IsItemCoolTimePercent(generalItemElement.m_iLinkSkill);
		if (!(num > 0f))
		{
			return;
		}
		Rect position = new Rect(rect.x, rect.y + rect.height - rect.height * num, rect.width, rect.height * num);
		GameObject gameObject = GameFrame.myGameFrame.GetGameObject(5);
		if (gameObject == null)
		{
			return;
		}
		cnMainGame cnMainGame2 = gameObject.GetComponent(typeof(cnMainGame)) as cnMainGame;
		if (!(cnMainGame2 == null))
		{
			cnGUINanocom cnGUINanocom2 = cnMainGame2.HUD.GetComponent(typeof(cnGUINanocom)) as cnGUINanocom;
			if (!(cnGUINanocom2 == null))
			{
				GUI.DrawTexture(position, cnGUINanocom2.BoxAlpha);
			}
		}
	}

	public static void QuickItemCool(Rect rect, InventoryManagerScript.PlayerInventoryItem temp)
	{
		if (temp.ItemType != InventoryManagerScript.sItemType.eItemType_General)
		{
			return;
		}
		int num = -1;
		cnEvent cnEvent2 = new cnEvent(1, 1);
		cnEvent.SendEvent(cnEvent2, 27, 0, temp.iID);
		GeneralItemElement generalItemElement = (GeneralItemElement)cnEvent2[0];
		float num2 = IsItemCoolTimePercent(generalItemElement.m_iLinkSkill);
		if (!(num2 > 0f))
		{
			return;
		}
		Rect position = new Rect(rect.x, rect.y + rect.height - rect.height * num2, rect.width, rect.height * num2);
		GameObject gameObject = GameFrame.myGameFrame.GetGameObject(5);
		if (gameObject == null)
		{
			return;
		}
		cnMainGame cnMainGame2 = gameObject.GetComponent(typeof(cnMainGame)) as cnMainGame;
		if (!(cnMainGame2 == null))
		{
			cnGUINanocom cnGUINanocom2 = cnMainGame2.HUD.GetComponent(typeof(cnGUINanocom)) as cnGUINanocom;
			if (!(cnGUINanocom2 == null))
			{
				GUI.DrawTexture(position, cnGUINanocom2.BoxAlpha);
			}
		}
	}
}

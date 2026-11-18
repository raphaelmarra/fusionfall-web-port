using System;
using UnityEngine;

public class localized
{
	public static eLocal local = eLocal.US;

	public static eLocalSysInOut Upsell = eLocalSysInOut.eLocalSysIn;

	public static eBankHalf bankhalf = eBankHalf.eBankHalfOff;

	public static eSkillTarget skilltarget = eSkillTarget.eView;

	public static eExpBar expBartype = eExpBar.eCircleType;

	public static eAlarm alarmtype = eAlarm.eFullScreen;

	public static eJobMatchedWeapon weapon = eJobMatchedWeapon.eNone;

	public static eSideJump sidejump = eSideJump.eNone;

	public static eQuickSlot quickSlot = eQuickSlot.eNone;

	public static eChatModify ChatModify = eChatModify.eNone;

	public static eMacroChat MacroChat = eMacroChat.eNone;

	public static KeyCode MacroChatKey = KeyCode.LeftShift;

	public static eWpnOverheat WpnOverheat = eWpnOverheat.eNone;

	public static eUserSkill UserSkill = eUserSkill.eNone;

	public static eLevelExpansion LevelExpansion = eLevelExpansion.eNone;

	public static eWarpAwayEp WarpAwayEp = eWarpAwayEp.eNormal;

	public static eDisplayNameOption DisplayOpt = eDisplayNameOption.eHide;

	public static eUseCashItem cashitem = eUseCashItem.eNone;

	public static eXcomPos xcomPos = eXcomPos.eAny;

	public static eKorEnchant korEnchant = eKorEnchant.eNone;

	public static eDeathPenalty deadPenalty = eDeathPenalty.eNone;

	public static eCombine combine = eCombine.eUse;

	public static eChatWindowStyle chatWindowStyle = eChatWindowStyle.eSmall;

	public static eSpecRamp specRamp = eSpecRamp.eNone;

	public static eNewInv newInv = eNewInv.eUse;

	public static ePVP pvp = ePVP.eNone;

	public static int DefaultSpeed = 600;

	public static bool bIsFontLoad = false;

	public static string[] attachStr = new string[1] { "" };

	public static string[] attachFolderNameStr = new string[1] { "1us_" };

	public static void SetLocalState(string strData)
	{
		Debug.Log("SetLocalState");
		string[] array = strData.Split(new char[1] { '\n' });
		string[] array2 = array;
		int num = array2.Length;
		for (int i = 0; i < num; i++)
		{
			string text = array2[i];
			Debug.Log("SetLocalState: " + text);
			if (text.IndexOf("#") > 0)
			{
				break;
			}
			LocalState(text);
		}
	}

	public static void SetEditerMode()
	{
		LocalState("Local:0");
	}

	private static void LocalState(string strType)
	{
		Debug.Log("LocalState");
		strType = "Local:0";
		if (strType.Length <= 0)
		{
			return;
		}
		string[] array = strType.Split(new char[1] { ':' });
		string text = array[0];
		if (text == null)
		{
			return;
		}
		/* C37: text = string.IsInterned(text); comparação por conteúdo abaixo */
		if (text == "Local")
		{
			int num = Convert.ToInt32(array[1]);
			local = (eLocal)num;
			Debug.Log("Local " + local);
			if (local == eLocal.US)
			{
				Upsell = eLocalSysInOut.eLocalSysIn;
				bankhalf = eBankHalf.eBankHalfOff;
				skilltarget = eSkillTarget.eView;
				expBartype = eExpBar.eCircleType;
				alarmtype = eAlarm.eFullScreen;
				weapon = eJobMatchedWeapon.eNone;
				sidejump = eSideJump.eNone;
				quickSlot = eQuickSlot.eNone;
				ChatModify = eChatModify.eNone;
				MacroChat = eMacroChat.eNone;
				MacroChatKey = KeyCode.LeftShift;
				WpnOverheat = eWpnOverheat.eNone;
				UserSkill = eUserSkill.eNone;
				LevelExpansion = eLevelExpansion.eNone;
				WarpAwayEp = eWarpAwayEp.eNormal;
				DisplayOpt = eDisplayNameOption.eHide;
				cashitem = eUseCashItem.eNone;
				xcomPos = eXcomPos.eAny;
				korEnchant = eKorEnchant.eNone;
				deadPenalty = eDeathPenalty.eNone;
				combine = eCombine.eUse;
				specRamp = eSpecRamp.eNone;
				DefaultSpeed = 600;
				chatWindowStyle = eChatWindowStyle.eSmall;
				newInv = eNewInv.eUse;
			}
			else if (local == eLocal.KOREA)
			{
				Upsell = eLocalSysInOut.eLocalSysOut;
				bankhalf = eBankHalf.eBankHalfOn;
				skilltarget = eSkillTarget.eView;
				expBartype = eExpBar.eBarType;
				alarmtype = eAlarm.eMinimap;
				weapon = eJobMatchedWeapon.eUseJob;
				sidejump = eSideJump.eUse;
				quickSlot = eQuickSlot.eQuick;
				ChatModify = eChatModify.eModifyType1;
				MacroChat = eMacroChat.eUse;
				MacroChatKey = KeyCode.LeftShift;
				WpnOverheat = eWpnOverheat.eUse;
				UserSkill = eUserSkill.eUse;
				LevelExpansion = eLevelExpansion.eUse;
				WarpAwayEp = eWarpAwayEp.eCancel;
				DisplayOpt = eDisplayNameOption.eView;
				cashitem = eUseCashItem.eUse;
				xcomPos = eXcomPos.eInDong;
				korEnchant = eKorEnchant.eUse;
				deadPenalty = eDeathPenalty.eUse;
				combine = eCombine.eNone;
				specRamp = eSpecRamp.eUse;
				DefaultSpeed = 500;
				chatWindowStyle = eChatWindowStyle.eLarge;
				newInv = eNewInv.eUse;
			}
		}
	}
}

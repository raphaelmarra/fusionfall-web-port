using System.Runtime.InteropServices;
using UnityEngine;

public class cnFirstUseSysManager : MonoBehaviour
{
	public enum eConditon
	{
		None,
		NanoStamina,
		OpenInventory,
		UseInventory,
		Armor,
		Weapons,
		Accessories,
		TuningItems,
		Crates,
		EPRaces,
		Gumball,
		Email,
		EPWarp,
		Fatigue,
		PassiveNanoSkill,
		Map,
		ABC,
		CorruptionAttack,
		EruptionAttack,
		NanoPotions,
		WeaponBoosts,
		EquipNano,
		TuneNano,
		ChoosePower,
		Vendor,
		CocoEgg,
		Taros,
		WarpRoutes,
		Fliers,
		Resurrect,
		Bank,
		Emote,
		MenuChat,
		BuddyWarp,
		Trade,
		InviteTrade,
		InviteGroup,
		InviteBuddy,
		IgnorePlayer,
		NanoCollection,
		NanoBook,
		Shotgun,
		Rocket,
		Grenade,
		GuideChanger,
		SecondWeapon,
		Welcome,
		LairWarp,
		GroupMobs,
		RecallPower,
		FreedomSelf,
		RevivePower,
		GuardPower,
		AntidotePower,
		Rifle,
		Pistol,
		Melee,
		InfectedPatch,
		RecallMarker,
		MonsterStunAttacks,
		MonsterBoostDrainAttacks,
		MonsterPotionDrainAttacks,
		WeaponsSwitching,
		ActivateMissions,
		WaypointUpAndDown,
		VehicleVendor,
		Egger,
		Combining,
		MysteryEgg,
		VehicleItem,
		InteractingVehicle,
		VehicleExpiration,
		MountingVehicle,
		Max
	}

	public static long iFirstUseFlag1;

	public static long iFirstUseFlag2;

	public static void CheckCondition(int iCond)
	{
		if (cntutorialscript.bTutorial || !cnOption.displayOption.bGameHint)
		{
			return;
		}
		cnEvent cnEvent2 = new cnEvent();
		if (iCond > 0 && iCond < 73 && !GetCheckCondition(iCond))
		{
			if (iCond <= 64)
			{
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(2, 16);
				cnEvent2[0] = iCond;
				cnEvent.SendEvent(cnEvent2);
				long num = 1L << iCond - 1;
				iFirstUseFlag1 |= num;
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(3, 2);
				sP_CL2FE_REQ_PC_FIRST_USE_FLAG_SET sP_CL2FE_REQ_PC_FIRST_USE_FLAG_SET2 = new sP_CL2FE_REQ_PC_FIRST_USE_FLAG_SET
				{
					iFlagCode = iCond
				};
				csSocketData csSocketData2 = new csSocketData();
				csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_FIRST_USE_FLAG_SET)), 318767238);
				csSocketData2.SetStruct(sP_CL2FE_REQ_PC_FIRST_USE_FLAG_SET2, 0);
				cnEvent2[0] = csSocketData2;
				cnEvent.SendEvent(cnEvent2);
			}
			else
			{
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(2, 16);
				cnEvent2[0] = iCond;
				cnEvent.SendEvent(cnEvent2);
				long num2 = 1L << iCond - 64 - 1;
				iFirstUseFlag2 |= num2;
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(3, 2);
				sP_CL2FE_REQ_PC_FIRST_USE_FLAG_SET sP_CL2FE_REQ_PC_FIRST_USE_FLAG_SET3 = new sP_CL2FE_REQ_PC_FIRST_USE_FLAG_SET
				{
					iFlagCode = iCond
				};
				csSocketData csSocketData3 = new csSocketData();
				csSocketData3.InitPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_FIRST_USE_FLAG_SET)), 318767238);
				csSocketData3.SetStruct(sP_CL2FE_REQ_PC_FIRST_USE_FLAG_SET3, 0);
				cnEvent2[0] = csSocketData3;
				cnEvent.SendEvent(cnEvent2);
			}
		}
	}

	public static bool GetCheckCondition(int iCondition)
	{
		if (iCondition <= 64)
		{
			long num = 1L << iCondition - 1;
			if ((iFirstUseFlag1 & num) != 0L)
			{
				return true;
			}
			return false;
		}
		long num2 = 1L << iCondition - 64 - 1;
		if ((iFirstUseFlag2 & num2) != 0L)
		{
			return true;
		}
		return false;
	}
}

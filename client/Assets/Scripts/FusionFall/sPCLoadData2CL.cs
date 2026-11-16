using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 2688)]
public struct sPCLoadData2CL
{
	[MarshalAs(UnmanagedType.I2)]
	public short iUserLevel;

	[MarshalAs(UnmanagedType.Struct)]
	public sPCStyle PCStyle;

	[MarshalAs(UnmanagedType.Struct)]
	public sPCStyle2 PCStyle2;

	[MarshalAs(UnmanagedType.I2)]
	public short iLevel;

	[MarshalAs(UnmanagedType.I2)]
	public short iMentor;

	[MarshalAs(UnmanagedType.I2)]
	public short iMentorCount;

	[MarshalAs(UnmanagedType.I4)]
	public int iHP;

	[MarshalAs(UnmanagedType.I4)]
	public int iBatteryW;

	[MarshalAs(UnmanagedType.I4)]
	public int iBatteryN;

	[MarshalAs(UnmanagedType.I4)]
	public int iCandy;

	[MarshalAs(UnmanagedType.I4)]
	public int iFusionMatter;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iSpecialState;

	[MarshalAs(UnmanagedType.I4)]
	public int iMapNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iX;

	[MarshalAs(UnmanagedType.I4)]
	public int iY;

	[MarshalAs(UnmanagedType.I4)]
	public int iZ;

	[MarshalAs(UnmanagedType.I4)]
	public int iAngle;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 9)]
	public sItemBase[] aEquip;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
	public sItemBase[] aInven;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
	public sItemBase[] aQInven;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 37)]
	public sNano[] aNanoBank;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
	public short[] aNanoSlots;

	[MarshalAs(UnmanagedType.I2)]
	public short iActiveNanoSlotNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iConditionBitFlag;

	[MarshalAs(UnmanagedType.I4)]
	public int eCSTB___Add;

	[MarshalAs(UnmanagedType.Struct)]
	public sTimeBuff TimeBuff;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
	public long[] aQuestFlag;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
	public long[] aRepeatQuestFlag;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 9)]
	public sRunningQuest[] aRunningQuest;

	[MarshalAs(UnmanagedType.I4)]
	public int iCurrentMissionID;

	[MarshalAs(UnmanagedType.I4)]
	public int iWarpLocationFlag;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
	public long[] aWyvernLocationFlag;

	[MarshalAs(UnmanagedType.I4)]
	public int iBuddyWarpTime;

	[MarshalAs(UnmanagedType.I4)]
	public int iFatigue;

	[MarshalAs(UnmanagedType.I4)]
	public int iFatigue_Level;

	[MarshalAs(UnmanagedType.I4)]
	public int iFatigueRate;

	[MarshalAs(UnmanagedType.I8)]
	public long iFirstUseFlag1;

	[MarshalAs(UnmanagedType.I8)]
	public long iFirstUseFlag2;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 33)]
	public int[] aiPCSkill;
}

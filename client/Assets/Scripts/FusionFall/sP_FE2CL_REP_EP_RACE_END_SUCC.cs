using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 72)]
public struct sP_FE2CL_REP_EP_RACE_END_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iEPRaceMode;

	[MarshalAs(UnmanagedType.I4)]
	public int iEPRaceTime;

	[MarshalAs(UnmanagedType.I4)]
	public int iEPRingCnt;

	[MarshalAs(UnmanagedType.I4)]
	public int iEPScore;

	[MarshalAs(UnmanagedType.I4)]
	public int iEPRank;

	[MarshalAs(UnmanagedType.I4)]
	public int iEPRewardFM;

	[MarshalAs(UnmanagedType.I4)]
	public int iEPTopScore;

	[MarshalAs(UnmanagedType.I4)]
	public int iEPTopRank;

	[MarshalAs(UnmanagedType.I4)]
	public int iEPTopTime;

	[MarshalAs(UnmanagedType.I4)]
	public int iEPTopRingCount;

	[MarshalAs(UnmanagedType.I4)]
	public int iFusionMatter;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemReward RewardItem;

	[MarshalAs(UnmanagedType.I4)]
	public int iFatigue;

	[MarshalAs(UnmanagedType.I4)]
	public int iFatigue_Level;
}

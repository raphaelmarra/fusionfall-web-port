using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 36)]
public struct sP_FE2CL_REP_REWARD_ITEM
{
	[MarshalAs(UnmanagedType.I4)]
	public int m_iCandy;

	[MarshalAs(UnmanagedType.I4)]
	public int m_iFusionMatter;

	[MarshalAs(UnmanagedType.I4)]
	public int m_iBatteryN;

	[MarshalAs(UnmanagedType.I4)]
	public int m_iBatteryW;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iItemCnt;

	[MarshalAs(UnmanagedType.I4)]
	public int iFatigue;

	[MarshalAs(UnmanagedType.I4)]
	public int iFatigue_Level;

	[MarshalAs(UnmanagedType.I4)]
	public int iNPC_TypeID;

	[MarshalAs(UnmanagedType.I4)]
	public int iTaskID;
}

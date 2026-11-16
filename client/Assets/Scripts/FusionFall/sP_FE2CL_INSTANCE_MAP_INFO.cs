using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 60)]
public struct sP_FE2CL_INSTANCE_MAP_INFO
{
	[MarshalAs(UnmanagedType.I4)]
	public int iInstanceMapNum;

	[MarshalAs(UnmanagedType.U8)]
	public ulong iCreateTick;

	[MarshalAs(UnmanagedType.I4)]
	public int iMapCoordX_Min;

	[MarshalAs(UnmanagedType.I4)]
	public int iMapCoordX_Max;

	[MarshalAs(UnmanagedType.I4)]
	public int iMapCoordY_Min;

	[MarshalAs(UnmanagedType.I4)]
	public int iMapCoordY_Max;

	[MarshalAs(UnmanagedType.I4)]
	public int iMapCoordZ_Min;

	[MarshalAs(UnmanagedType.I4)]
	public int iMapCoordZ_Max;

	[MarshalAs(UnmanagedType.I4)]
	public int iEP_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iEPTopRecord_Score;

	[MarshalAs(UnmanagedType.I4)]
	public int iEPTopRecord_Rank;

	[MarshalAs(UnmanagedType.I4)]
	public int iEPTopRecord_Time;

	[MarshalAs(UnmanagedType.I4)]
	public int iEPTopRecord_RingCount;

	[MarshalAs(UnmanagedType.I4)]
	public int iEPSwitch_StatusON_Cnt;
}

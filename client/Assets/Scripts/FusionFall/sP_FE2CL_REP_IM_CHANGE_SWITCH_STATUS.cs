using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sP_FE2CL_REP_IM_CHANGE_SWITCH_STATUS
{
	[MarshalAs(UnmanagedType.I4)]
	public int iMapNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iSwitchLID;

	[MarshalAs(UnmanagedType.I4)]
	public int iSwitchGID;

	[MarshalAs(UnmanagedType.I4)]
	public int iSwitchStatus;
}

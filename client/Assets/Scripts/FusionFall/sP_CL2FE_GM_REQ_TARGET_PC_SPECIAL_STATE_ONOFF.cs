using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 80)]
public struct sP_CL2FE_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF
{
	[MarshalAs(UnmanagedType.I4)]
	public int eTargetSearchBy;

	[MarshalAs(UnmanagedType.I4)]
	public int iTargetPC_ID;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 10)]
	public string szTargetPC_FirstName;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 18)]
	public string szTargetPC_LastName;

	[MarshalAs(UnmanagedType.I8)]
	public long iTargetPC_UID;

	[MarshalAs(UnmanagedType.I4)]
	public int iONOFF;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iSpecialStateFlag;
}

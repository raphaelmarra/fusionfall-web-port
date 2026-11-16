using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 64)]
public struct sP_FE2CL_REP_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iTargetPC_ID;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 10)]
	public string szTargetPC_FirstName;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 18)]
	public string szTargetPC_LastName;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iReqSpecialStateFlag;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iSpecialState;
}

using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 84)]
public struct sP_LS2CL_REP_LOGIN_SUCC
{
	[MarshalAs(UnmanagedType.I1)]
	public sbyte iCharCount;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iSlotNum;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iPaymentFlag;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iTempForPacking4;

	[MarshalAs(UnmanagedType.U8)]
	public ulong uiSvrTime;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 33)]
	public string szID;

	[MarshalAs(UnmanagedType.I4)]
	public int iOpenBetaFlag;
}

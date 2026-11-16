using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 76)]
public struct sP_LS2CL_REP_CHECK_NAME_LIST_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iFNCode;

	[MarshalAs(UnmanagedType.I4)]
	public int iMNCode;

	[MarshalAs(UnmanagedType.I4)]
	public int iLNCode;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
	public long[] aNameCodeFlag;
}

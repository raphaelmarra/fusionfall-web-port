using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 1084)]
public struct sP_FE2CL_REP_PC_READ_EMAIL_SUCC
{
	[MarshalAs(UnmanagedType.I8)]
	public long iEmailIndex;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 512)]
	public string szContent;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public sItemBase[] aItem;

	[MarshalAs(UnmanagedType.I4)]
	public int iCash;
}

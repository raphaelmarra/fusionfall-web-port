using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 1024)]
public struct sP_FE2CL_REP_PC_RECV_EMAIL_PAGE_LIST_SUCC
{
	[MarshalAs(UnmanagedType.I1)]
	public sbyte iPageNum;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
	public sEmailInfo[] aEmailInfo;
}

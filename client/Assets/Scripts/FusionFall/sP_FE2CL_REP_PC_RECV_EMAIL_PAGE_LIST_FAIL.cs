using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_FE2CL_REP_PC_RECV_EMAIL_PAGE_LIST_FAIL
{
	[MarshalAs(UnmanagedType.I1)]
	public sbyte iPageNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iErrorCode;
}

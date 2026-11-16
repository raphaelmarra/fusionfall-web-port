using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 1, Size = 1)]
public struct sP_CL2FE_REQ_PC_RECV_EMAIL_PAGE_LIST
{
	[MarshalAs(UnmanagedType.I1)]
	public sbyte iPageNum;
}

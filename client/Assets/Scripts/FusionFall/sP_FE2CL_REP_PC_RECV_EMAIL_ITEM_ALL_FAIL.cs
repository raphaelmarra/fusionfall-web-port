using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 12)]
public struct sP_FE2CL_REP_PC_RECV_EMAIL_ITEM_ALL_FAIL
{
	[MarshalAs(UnmanagedType.I8)]
	public long iEmailIndex;

	[MarshalAs(UnmanagedType.I4)]
	public int iErrorCode;
}

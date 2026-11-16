using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_CL2FE_REQ_PC_RECV_EMAIL_ITEM_ALL
{
	[MarshalAs(UnmanagedType.I8)]
	public long iEmailIndex;
}

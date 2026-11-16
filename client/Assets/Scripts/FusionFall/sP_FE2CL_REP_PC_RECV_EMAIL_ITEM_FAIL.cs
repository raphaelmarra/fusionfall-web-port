using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 20)]
public struct sP_FE2CL_REP_PC_RECV_EMAIL_ITEM_FAIL
{
	[MarshalAs(UnmanagedType.I8)]
	public long iEmailIndex;

	[MarshalAs(UnmanagedType.I4)]
	public int iSlotNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iEmailItemSlot;

	[MarshalAs(UnmanagedType.I4)]
	public int iErrorCode;
}

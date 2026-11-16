using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sP_CL2FE_REQ_PC_WARP_USE_TRANSPORTATION
{
	[MarshalAs(UnmanagedType.I4)]
	public int iNPC_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iTransporationID;

	[MarshalAs(UnmanagedType.I4)]
	public int eIL;

	[MarshalAs(UnmanagedType.I4)]
	public int iSlotNum;
}

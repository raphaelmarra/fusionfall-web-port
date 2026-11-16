using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 24)]
public struct sP_CL2FE_REQ_PC_WARP_USE_NPC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iNPC_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iWarpID;

	[MarshalAs(UnmanagedType.I4)]
	public int eIL1;

	[MarshalAs(UnmanagedType.I4)]
	public int iItemSlot1;

	[MarshalAs(UnmanagedType.I4)]
	public int eIL2;

	[MarshalAs(UnmanagedType.I4)]
	public int iItemSlot2;
}

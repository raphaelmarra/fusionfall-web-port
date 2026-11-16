using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 32)]
public struct sP_CL2FE_REQ_PC_TIME_TO_GO_WARP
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

	[MarshalAs(UnmanagedType.I4)]
	public int iPC_Level;

	[MarshalAs(UnmanagedType.I4)]
	public int iPayFlag;
}

using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sP_CL2FE_REQ_PC_ITEM_COMBINATION
{
	[MarshalAs(UnmanagedType.I4)]
	public int iCostumeItemSlot;

	[MarshalAs(UnmanagedType.I4)]
	public int iStatItemSlot;

	[MarshalAs(UnmanagedType.I4)]
	public int iCashItemSlot1;

	[MarshalAs(UnmanagedType.I4)]
	public int iCashItemSlot2;
}

using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 20)]
public struct sP_FE2CL_REP_PC_ITEM_COMBINATION_FAIL
{
	[MarshalAs(UnmanagedType.I4)]
	public int iErrorCode;

	[MarshalAs(UnmanagedType.I4)]
	public int iCostumeItemSlot;

	[MarshalAs(UnmanagedType.I4)]
	public int iStatItemSlot;

	[MarshalAs(UnmanagedType.I4)]
	public int iCashItemSlot1;

	[MarshalAs(UnmanagedType.I4)]
	public int iCashItemSlot2;
}

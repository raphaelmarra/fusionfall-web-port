using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 36)]
public struct sP_FE2CL_REP_PC_ITEM_COMBINATION_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iNewItemSlot;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemBase sNewItem;

	[MarshalAs(UnmanagedType.I4)]
	public int iStatItemSlot;

	[MarshalAs(UnmanagedType.I4)]
	public int iCashItemSlot1;

	[MarshalAs(UnmanagedType.I4)]
	public int iCashItemSlot2;

	[MarshalAs(UnmanagedType.I4)]
	public int iCandy;

	[MarshalAs(UnmanagedType.I4)]
	public int iSuccessFlag;
}

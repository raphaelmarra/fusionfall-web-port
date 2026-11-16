using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 20)]
public struct sP_FE2CL_REP_PC_VENDOR_ITEM_RESTORE_BUY_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iCandy;

	[MarshalAs(UnmanagedType.I4)]
	public int iInvenSlotNum;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemBase Item;
}

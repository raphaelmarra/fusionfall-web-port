using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 28)]
public struct sP_CL2FE_REQ_PC_VENDOR_ITEM_RESTORE_BUY
{
	[MarshalAs(UnmanagedType.I4)]
	public int iNPC_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iVendorID;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iListID;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemBase Item;

	[MarshalAs(UnmanagedType.I4)]
	public int iInvenSlotNum;
}

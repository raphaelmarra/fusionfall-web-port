using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 28)]
public struct sP_FE2CL_PC_STREETSTALL_REP_ITEM_BUY_SUCC_BUYER
{
	[MarshalAs(UnmanagedType.I4)]
	public int iStreetStallPC_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iPC_Candy;

	[MarshalAs(UnmanagedType.I4)]
	public int iPC_ItemInvenSlotNum;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemBase PC_Item;

	[MarshalAs(UnmanagedType.I4)]
	public int iItemListNum;
}

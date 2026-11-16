using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 28)]
public struct sP_FE2CL_PC_STREETSTALL_REP_ITEM_BUY_SUCC_SELLER
{
	[MarshalAs(UnmanagedType.I4)]
	public int iBuyerPC_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iStreetStallPC_Candy;

	[MarshalAs(UnmanagedType.I4)]
	public int iStreetStallPC_ItemInvenSlotNum;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemBase StreetStallPC_Item;

	[MarshalAs(UnmanagedType.I4)]
	public int iItemListNum;
}

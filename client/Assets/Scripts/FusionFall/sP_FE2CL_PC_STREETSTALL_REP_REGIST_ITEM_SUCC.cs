using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 24)]
public struct sP_FE2CL_PC_STREETSTALL_REP_REGIST_ITEM_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iItemListNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iItemInvenSlotNum;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemBase Item;

	[MarshalAs(UnmanagedType.I4)]
	public int iPrice;
}

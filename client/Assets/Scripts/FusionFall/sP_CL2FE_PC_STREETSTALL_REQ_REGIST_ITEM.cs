using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 24)]
public struct sP_CL2FE_PC_STREETSTALL_REQ_REGIST_ITEM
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

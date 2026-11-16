using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 12)]
public struct sP_CL2FE_PC_STREETSTALL_REQ_ITEM_BUY
{
	[MarshalAs(UnmanagedType.I4)]
	public int iStreetStallPC_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iItemListNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iEmptyInvenSlotNum;
}

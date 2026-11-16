using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 20)]
public struct sCNStreetStall_ItemInfo_for_Client
{
	[MarshalAs(UnmanagedType.I4)]
	public int iListNum;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemBase Item;

	[MarshalAs(UnmanagedType.I4)]
	public int iPrice;
}

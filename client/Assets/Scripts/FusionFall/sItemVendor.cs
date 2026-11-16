using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 24)]
public struct sItemVendor
{
	[MarshalAs(UnmanagedType.I4)]
	public int iVendorID;

	[MarshalAs(UnmanagedType.R4)]
	public float fBuyCost;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemBase item;

	[MarshalAs(UnmanagedType.I4)]
	public int iSortNum;
}

using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_FE2CL_PC_STREETSTALL_REP_ITEM_LIST
{
	[MarshalAs(UnmanagedType.I4)]
	public int iStreetStallPC_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iItemListCount;
}

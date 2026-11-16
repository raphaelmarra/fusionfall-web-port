using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 20)]
public struct sP_FE2CL_PC_STREETSTALL_REP_SALE_START_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iStreetStallItemInvenSlotNum;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemBase OpenItem;

	[MarshalAs(UnmanagedType.I4)]
	public int ePCCharState;
}

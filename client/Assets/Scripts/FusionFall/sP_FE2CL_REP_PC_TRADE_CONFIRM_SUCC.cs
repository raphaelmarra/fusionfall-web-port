using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 400)]
public struct sP_FE2CL_REP_PC_TRADE_CONFIRM_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iID_Request;

	[MarshalAs(UnmanagedType.I4)]
	public int iID_From;

	[MarshalAs(UnmanagedType.I4)]
	public int iID_To;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
	public sItemTrade[] Item;

	[MarshalAs(UnmanagedType.I4)]
	public int iCandy;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
	public sItemTrade[] ItemStay;
}

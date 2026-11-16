using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 44)]
public struct sP_FE2CL_REP_PC_TRADE_ITEM_UNREGISTER_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iID_Request;

	[MarshalAs(UnmanagedType.I4)]
	public int iID_From;

	[MarshalAs(UnmanagedType.I4)]
	public int iID_To;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemTrade TradeItem;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemTrade InvenItem;
}

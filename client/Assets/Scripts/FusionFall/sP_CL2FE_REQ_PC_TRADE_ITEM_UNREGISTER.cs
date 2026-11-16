using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 28)]
public struct sP_CL2FE_REQ_PC_TRADE_ITEM_UNREGISTER
{
	[MarshalAs(UnmanagedType.I4)]
	public int iID_Request;

	[MarshalAs(UnmanagedType.I4)]
	public int iID_From;

	[MarshalAs(UnmanagedType.I4)]
	public int iID_To;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemTrade Item;
}

using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_CL2FE_REQ_PC_VENDOR_ITEM_SELL
{
	[MarshalAs(UnmanagedType.I4)]
	public int iInvenSlotNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iItemCnt;
}

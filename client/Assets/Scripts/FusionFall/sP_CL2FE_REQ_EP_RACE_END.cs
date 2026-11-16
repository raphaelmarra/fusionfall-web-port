using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_CL2FE_REQ_EP_RACE_END
{
	[MarshalAs(UnmanagedType.I4)]
	public int iEndEcomID;

	[MarshalAs(UnmanagedType.I4)]
	public int iEPTicketItemSlotNum;
}

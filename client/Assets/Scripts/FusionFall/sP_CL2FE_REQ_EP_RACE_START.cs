using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 12)]
public struct sP_CL2FE_REQ_EP_RACE_START
{
	[MarshalAs(UnmanagedType.I4)]
	public int iStartEcomID;

	[MarshalAs(UnmanagedType.I4)]
	public int iEPRaceMode;

	[MarshalAs(UnmanagedType.I4)]
	public int iEPTicketItemSlotNum;
}

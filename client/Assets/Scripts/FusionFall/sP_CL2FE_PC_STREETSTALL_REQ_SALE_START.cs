using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 4)]
public struct sP_CL2FE_PC_STREETSTALL_REQ_SALE_START
{
	[MarshalAs(UnmanagedType.I4)]
	public int iStreetStallItemInvenSlotNum;
}

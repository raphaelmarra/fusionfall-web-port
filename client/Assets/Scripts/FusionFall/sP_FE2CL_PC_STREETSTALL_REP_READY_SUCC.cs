using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sP_FE2CL_PC_STREETSTALL_REP_READY_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iStreetStallItemInvenSlotNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iItemListCountMax;

	[MarshalAs(UnmanagedType.R4)]
	public float fTaxPercentage;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iPCCharState;
}

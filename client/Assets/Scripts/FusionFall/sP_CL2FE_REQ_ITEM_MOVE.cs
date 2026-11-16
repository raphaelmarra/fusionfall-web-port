using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sP_CL2FE_REQ_ITEM_MOVE
{
	[MarshalAs(UnmanagedType.I4)]
	public int eFrom;

	[MarshalAs(UnmanagedType.I4)]
	public int iFromSlotNum;

	[MarshalAs(UnmanagedType.I4)]
	public int eTo;

	[MarshalAs(UnmanagedType.I4)]
	public int iToSlotNum;
}

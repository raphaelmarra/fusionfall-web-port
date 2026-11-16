using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 24)]
public struct sP_CL2FE_REQ_PC_GIVE_ITEM
{
	[MarshalAs(UnmanagedType.I4)]
	public int eIL;

	[MarshalAs(UnmanagedType.I4)]
	public int iSlotNum;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemBase Item;

	[MarshalAs(UnmanagedType.I4)]
	public int iTimeLeft;
}

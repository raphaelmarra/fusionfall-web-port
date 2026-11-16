using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 40)]
public struct sP_FE2CL_PC_ITEM_MOVE_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int eFrom;

	[MarshalAs(UnmanagedType.I4)]
	public int iFromSlotNum;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemBase FromSlotItem;

	[MarshalAs(UnmanagedType.I4)]
	public int eTo;

	[MarshalAs(UnmanagedType.I4)]
	public int iToSlotNum;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemBase ToSlotItem;
}

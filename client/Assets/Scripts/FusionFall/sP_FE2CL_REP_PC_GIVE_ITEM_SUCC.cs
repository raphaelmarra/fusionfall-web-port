using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 20)]
public struct sP_FE2CL_REP_PC_GIVE_ITEM_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int eIL;

	[MarshalAs(UnmanagedType.I4)]
	public int iSlotNum;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemBase Item;
}

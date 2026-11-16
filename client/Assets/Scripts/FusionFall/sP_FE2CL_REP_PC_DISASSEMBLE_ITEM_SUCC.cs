using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sP_FE2CL_REP_PC_DISASSEMBLE_ITEM_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iNewItemSlot;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemBase sNewItem;
}

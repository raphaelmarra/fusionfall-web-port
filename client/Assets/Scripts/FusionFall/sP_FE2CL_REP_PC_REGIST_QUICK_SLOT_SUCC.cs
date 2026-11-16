using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_FE2CL_REP_PC_REGIST_QUICK_SLOT_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iSlotNum;

	[MarshalAs(UnmanagedType.I2)]
	public short iItemType;

	[MarshalAs(UnmanagedType.I2)]
	public short iItemID;
}

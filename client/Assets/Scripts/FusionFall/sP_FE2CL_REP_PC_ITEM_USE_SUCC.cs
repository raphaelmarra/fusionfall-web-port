using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 36)]
public struct sP_FE2CL_REP_PC_ITEM_USE_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iPC_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int eIL;

	[MarshalAs(UnmanagedType.I4)]
	public int iSlotNum;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemBase RemainItem;

	[MarshalAs(UnmanagedType.I2)]
	public short iSkillID;

	[MarshalAs(UnmanagedType.I4)]
	public int eST;

	[MarshalAs(UnmanagedType.I4)]
	public int iTargetCnt;
}

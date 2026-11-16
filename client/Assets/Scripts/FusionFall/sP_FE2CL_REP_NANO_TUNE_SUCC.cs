using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 168)]
public struct sP_FE2CL_REP_NANO_TUNE_SUCC
{
	[MarshalAs(UnmanagedType.I2)]
	public short iNanoID;

	[MarshalAs(UnmanagedType.I2)]
	public short iSkillID;

	[MarshalAs(UnmanagedType.I4)]
	public int iPC_FusionMatter;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
	public int[] aiItemSlotNum;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
	public sItemBase[] aItem;
}

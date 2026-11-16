using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sP_FE2CL_PC_ITEM_USE
{
	[MarshalAs(UnmanagedType.I4)]
	public int iPC_ID;

	[MarshalAs(UnmanagedType.I2)]
	public short iSkillID;

	[MarshalAs(UnmanagedType.I4)]
	public int eST;

	[MarshalAs(UnmanagedType.I4)]
	public int iTargetCnt;
}

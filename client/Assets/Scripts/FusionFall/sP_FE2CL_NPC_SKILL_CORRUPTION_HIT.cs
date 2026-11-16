using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 24)]
public struct sP_FE2CL_NPC_SKILL_CORRUPTION_HIT
{
	[MarshalAs(UnmanagedType.I4)]
	public int iNPC_ID;

	[MarshalAs(UnmanagedType.I2)]
	public short iSkillID;

	[MarshalAs(UnmanagedType.I2)]
	public short iStyle;

	[MarshalAs(UnmanagedType.I4)]
	public int iValue1;

	[MarshalAs(UnmanagedType.I4)]
	public int iValue2;

	[MarshalAs(UnmanagedType.I4)]
	public int iValue3;

	[MarshalAs(UnmanagedType.I4)]
	public int iTargetCnt;
}

using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 36)]
public struct sP_FE2CL_NANO_SKILL_USE_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iPC_ID;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iBulletID;

	[MarshalAs(UnmanagedType.I2)]
	public short iSkillID;

	[MarshalAs(UnmanagedType.I4)]
	public int iArg1;

	[MarshalAs(UnmanagedType.I4)]
	public int iArg2;

	[MarshalAs(UnmanagedType.I4)]
	public int iArg3;

	[MarshalAs(UnmanagedType.I4)]
	public int bNanoDeactive;

	[MarshalAs(UnmanagedType.I2)]
	public short iNanoID;

	[MarshalAs(UnmanagedType.I2)]
	public short iNanoStamina;

	[MarshalAs(UnmanagedType.I4)]
	public int eST;

	[MarshalAs(UnmanagedType.I4)]
	public int iTargetCnt;
}

using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_FE2CL_REP_PC_CHANGE_MENTOR_SUCC
{
	[MarshalAs(UnmanagedType.I2)]
	public short iMentor;

	[MarshalAs(UnmanagedType.I2)]
	public short iMentorCnt;

	[MarshalAs(UnmanagedType.I4)]
	public int iFusionMatter;
}

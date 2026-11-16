using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_FE2CL_REP_PC_TASK_START_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iTaskNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iRemainTime;
}

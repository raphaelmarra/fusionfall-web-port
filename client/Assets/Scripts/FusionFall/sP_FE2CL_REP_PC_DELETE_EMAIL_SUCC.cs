using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 40)]
public struct sP_FE2CL_REP_PC_DELETE_EMAIL_SUCC
{
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
	public long[] iEmailIndexArray;
}

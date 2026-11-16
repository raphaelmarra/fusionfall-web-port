using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 44)]
public struct sP_FE2CL_REP_PC_DELETE_EMAIL_FAIL
{
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
	public long[] iEmailIndexArray;

	[MarshalAs(UnmanagedType.I4)]
	public int iErrorCode;
}

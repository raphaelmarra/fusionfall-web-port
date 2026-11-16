using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sP_LS2CL_REP_CHECK_NAME_LIST_FAIL
{
	[MarshalAs(UnmanagedType.I4)]
	public int iFNCode;

	[MarshalAs(UnmanagedType.I4)]
	public int iMNCode;

	[MarshalAs(UnmanagedType.I4)]
	public int iLNCode;

	[MarshalAs(UnmanagedType.I4)]
	public int iErrorCode;
}

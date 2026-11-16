using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 12)]
public struct sP_CL2LS_CHECK_NAME_LIST
{
	[MarshalAs(UnmanagedType.I4)]
	public int iFNCode;

	[MarshalAs(UnmanagedType.I4)]
	public int iMNCode;

	[MarshalAs(UnmanagedType.I4)]
	public int iLNCode;
}

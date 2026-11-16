using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_FE2CL_PC_GROUP_LEAVE_FAIL
{
	[MarshalAs(UnmanagedType.I4)]
	public int iID;

	[MarshalAs(UnmanagedType.I4)]
	public int iErrorCode;
}

using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 12)]
public struct sP_FE2CL_REP_PC_REGIST_TRANSPORTATION_LOCATION_FAIL
{
	[MarshalAs(UnmanagedType.I4)]
	public int eTT;

	[MarshalAs(UnmanagedType.I4)]
	public int iLocationID;

	[MarshalAs(UnmanagedType.I4)]
	public int iErrorCode;
}

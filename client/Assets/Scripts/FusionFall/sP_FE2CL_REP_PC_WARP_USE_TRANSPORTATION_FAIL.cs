using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_FE2CL_REP_PC_WARP_USE_TRANSPORTATION_FAIL
{
	[MarshalAs(UnmanagedType.I4)]
	public int iTransportationID;

	[MarshalAs(UnmanagedType.I4)]
	public int iErrorCode;
}

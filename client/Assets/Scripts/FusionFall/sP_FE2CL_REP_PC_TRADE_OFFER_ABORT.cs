using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sP_FE2CL_REP_PC_TRADE_OFFER_ABORT
{
	[MarshalAs(UnmanagedType.I4)]
	public int iID_Request;

	[MarshalAs(UnmanagedType.I4)]
	public int iID_From;

	[MarshalAs(UnmanagedType.I4)]
	public int iID_To;

	[MarshalAs(UnmanagedType.I2)]
	public short iErrorCode;
}

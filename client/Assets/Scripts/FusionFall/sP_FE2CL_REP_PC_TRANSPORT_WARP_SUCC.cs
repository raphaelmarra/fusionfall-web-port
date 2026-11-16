using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 36)]
public struct sP_FE2CL_REP_PC_TRANSPORT_WARP_SUCC
{
	[MarshalAs(UnmanagedType.Struct)]
	public sTransportationAppearanceData TransportationAppearanceData;

	[MarshalAs(UnmanagedType.I4)]
	public int iLcX;

	[MarshalAs(UnmanagedType.I4)]
	public int iLcY;

	[MarshalAs(UnmanagedType.I4)]
	public int iLcZ;
}

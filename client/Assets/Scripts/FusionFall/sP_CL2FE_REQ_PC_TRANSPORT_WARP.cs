using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sP_CL2FE_REQ_PC_TRANSPORT_WARP
{
	[MarshalAs(UnmanagedType.I4)]
	public int iTransport_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iLcX;

	[MarshalAs(UnmanagedType.I4)]
	public int iLcY;

	[MarshalAs(UnmanagedType.I4)]
	public int iLcZ;
}

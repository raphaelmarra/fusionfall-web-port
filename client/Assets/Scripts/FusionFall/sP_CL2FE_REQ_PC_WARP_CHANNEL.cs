using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_CL2FE_REQ_PC_WARP_CHANNEL
{
	[MarshalAs(UnmanagedType.I4)]
	public int iChannelNum;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iWarpType;
}

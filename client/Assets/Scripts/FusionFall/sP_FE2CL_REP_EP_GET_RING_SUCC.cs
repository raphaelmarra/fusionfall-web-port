using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_FE2CL_REP_EP_GET_RING_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iRingLID;

	[MarshalAs(UnmanagedType.I4)]
	public int iRingCount_Get;
}

using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_FE2CL_REP_CHANNEL_INFO
{
	[MarshalAs(UnmanagedType.I4)]
	public int iCurrChannelNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iChannelCnt;
}

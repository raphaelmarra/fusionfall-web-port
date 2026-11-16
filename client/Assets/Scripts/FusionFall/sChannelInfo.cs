using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sChannelInfo
{
	[MarshalAs(UnmanagedType.I4)]
	public int iChannelNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iCurrentUserCnt;
}

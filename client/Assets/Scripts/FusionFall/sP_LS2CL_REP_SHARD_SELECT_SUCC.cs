using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 28)]
public struct sP_LS2CL_REP_SHARD_SELECT_SUCC
{
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
	public byte[] g_FE_ServerIP;

	[MarshalAs(UnmanagedType.I4)]
	public int g_FE_ServerPort;

	[MarshalAs(UnmanagedType.I8)]
	public long iEnterSerialKey;
}

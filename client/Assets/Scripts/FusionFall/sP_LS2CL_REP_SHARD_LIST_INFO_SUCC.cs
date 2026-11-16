using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 1, Size = 26)]
public struct sP_LS2CL_REP_SHARD_LIST_INFO_SUCC
{
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 26)]
	public byte[] aShardConnectFlag;
}

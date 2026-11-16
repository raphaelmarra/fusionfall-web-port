using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sP_FE2CL_REP_PC_BUDDY_WARP_OTHER_SHARD_SUCC
{
	[MarshalAs(UnmanagedType.I8)]
	public long iBuddyPCUID;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iShardNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iChannelNum;
}

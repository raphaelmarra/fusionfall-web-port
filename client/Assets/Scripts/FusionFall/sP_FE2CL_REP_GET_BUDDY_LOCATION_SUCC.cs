using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 28)]
public struct sP_FE2CL_REP_GET_BUDDY_LOCATION_SUCC
{
	[MarshalAs(UnmanagedType.I8)]
	public long iBuddyPCUID;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iSlotNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iX;

	[MarshalAs(UnmanagedType.I4)]
	public int iY;

	[MarshalAs(UnmanagedType.I4)]
	public int iZ;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iShardNum;
}

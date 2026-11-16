using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sP_FE2CL_REP_PC_BUDDYLIST_INFO_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iID;

	[MarshalAs(UnmanagedType.I8)]
	public long iPCUID;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iListNum;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iBuddyCnt;
}

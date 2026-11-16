using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sP_FE2CL_REP_REQUEST_MAKE_BUDDY_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iRequestID;

	[MarshalAs(UnmanagedType.I4)]
	public int iBuddyID;

	[MarshalAs(UnmanagedType.I8)]
	public long iBuddyPCUID;
}

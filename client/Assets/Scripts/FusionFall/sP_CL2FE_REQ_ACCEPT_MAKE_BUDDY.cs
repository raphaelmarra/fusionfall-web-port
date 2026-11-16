using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY
{
	[MarshalAs(UnmanagedType.I1)]
	public sbyte iAcceptFlag;

	[MarshalAs(UnmanagedType.I4)]
	public int iBuddyID;

	[MarshalAs(UnmanagedType.I8)]
	public long iBuddyPCUID;
}

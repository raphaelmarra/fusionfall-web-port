using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 12)]
public struct sP_CL2FE_REQ_REQUEST_MAKE_BUDDY
{
	[MarshalAs(UnmanagedType.I4)]
	public int iBuddyID;

	[MarshalAs(UnmanagedType.I8)]
	public long iBuddyPCUID;
}

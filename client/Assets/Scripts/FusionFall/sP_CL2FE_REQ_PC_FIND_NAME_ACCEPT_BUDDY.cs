using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 64)]
public struct sP_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY
{
	[MarshalAs(UnmanagedType.I4)]
	public int iAcceptFlag;

	[MarshalAs(UnmanagedType.I8)]
	public long iBuddyPCUID;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
	public string szFirstName;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
	public string szLastName;
}

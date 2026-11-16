using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 12)]
public struct sP_CL2FE_REQ_GET_MEMBER_STYLE
{
	[MarshalAs(UnmanagedType.I4)]
	public int iMemberID;

	[MarshalAs(UnmanagedType.I8)]
	public long iMemberUID;
}

using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 196)]
public struct sP_FE2CL_REP_GET_MEMBER_STYLE_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iMemberID;

	[MarshalAs(UnmanagedType.I8)]
	public long iMemberUID;

	[MarshalAs(UnmanagedType.Struct)]
	public sBuddyStyleInfo BuddyStyleInfo;
}

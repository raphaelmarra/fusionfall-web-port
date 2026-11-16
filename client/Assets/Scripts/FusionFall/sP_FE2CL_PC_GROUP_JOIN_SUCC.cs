using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 12)]
public struct sP_FE2CL_PC_GROUP_JOIN_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iID_NewMember;

	[MarshalAs(UnmanagedType.I4)]
	public int iMemberPCCnt;

	[MarshalAs(UnmanagedType.I4)]
	public int iMemberNPCCnt;
}

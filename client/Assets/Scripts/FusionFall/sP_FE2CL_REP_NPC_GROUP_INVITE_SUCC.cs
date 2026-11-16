using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sP_FE2CL_REP_NPC_GROUP_INVITE_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iPC_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iNPC_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iMemberPCCnt;

	[MarshalAs(UnmanagedType.I4)]
	public int iMemberNPCCnt;
}

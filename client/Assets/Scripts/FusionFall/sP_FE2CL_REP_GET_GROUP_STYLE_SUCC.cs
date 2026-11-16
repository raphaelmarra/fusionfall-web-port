using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 4)]
public struct sP_FE2CL_REP_GET_GROUP_STYLE_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iMemberCnt;
}

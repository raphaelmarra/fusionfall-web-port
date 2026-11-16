using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 252)]
public struct sP_FE2CL_REP_GET_BUDDY_STATE_SUCC
{
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
	public int[] aBuddyID;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
	public byte[] aBuddyState;
}

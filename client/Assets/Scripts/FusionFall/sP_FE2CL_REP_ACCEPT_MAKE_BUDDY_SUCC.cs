using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 76)]
public struct sP_FE2CL_REP_ACCEPT_MAKE_BUDDY_SUCC
{
	[MarshalAs(UnmanagedType.I1)]
	public sbyte iBuddySlot;

	[MarshalAs(UnmanagedType.Struct)]
	public sBuddyBaseInfo BuddyInfo;
}

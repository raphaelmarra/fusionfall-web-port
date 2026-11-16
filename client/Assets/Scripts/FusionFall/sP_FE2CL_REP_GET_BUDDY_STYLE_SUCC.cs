using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 196)]
public struct sP_FE2CL_REP_GET_BUDDY_STYLE_SUCC
{
	[MarshalAs(UnmanagedType.I8)]
	public long iBuddyPCUID;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iBuddySlot;

	[MarshalAs(UnmanagedType.Struct)]
	public sBuddyStyleInfo sBuddyStyle;
}

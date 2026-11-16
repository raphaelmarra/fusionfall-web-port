using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sP_FE2CL_REP_SET_PC_BLOCK_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iBlock_ID;

	[MarshalAs(UnmanagedType.I8)]
	public long iBlock_PCUID;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iBuddySlot;
}

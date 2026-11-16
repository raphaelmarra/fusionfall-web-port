using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 1, Size = 1)]
public struct sP_LS2CL_REP_CHAR_DELETE_SUCC
{
	[MarshalAs(UnmanagedType.I1)]
	public sbyte iSlotNum;
}

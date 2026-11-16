using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_FE2CL_REP_NANO_ACTIVE_SUCC
{
	[MarshalAs(UnmanagedType.I2)]
	public short iActiveNanoSlotNum;

	[MarshalAs(UnmanagedType.I4)]
	public int eCSTB___Add;
}

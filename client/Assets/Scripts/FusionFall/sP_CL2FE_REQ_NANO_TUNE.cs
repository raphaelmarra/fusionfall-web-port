using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 44)]
public struct sP_CL2FE_REQ_NANO_TUNE
{
	[MarshalAs(UnmanagedType.I2)]
	public short iNanoID;

	[MarshalAs(UnmanagedType.I2)]
	public short iTuneID;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
	public int[] aiNeedItemSlotNum;
}

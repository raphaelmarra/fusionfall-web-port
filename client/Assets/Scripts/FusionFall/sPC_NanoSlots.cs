using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sPC_NanoSlots
{
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
	public int[] aNanoSlots;

	[MarshalAs(UnmanagedType.I2)]
	public short iActiveNanoSlotNum;
}

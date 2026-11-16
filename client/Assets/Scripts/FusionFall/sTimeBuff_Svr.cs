using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 32)]
public struct sTimeBuff_Svr
{
	[MarshalAs(UnmanagedType.U8)]
	public ulong iTimeLimit;

	[MarshalAs(UnmanagedType.U8)]
	public ulong iTimeDuration;

	[MarshalAs(UnmanagedType.I4)]
	public int iTimeRepeat;

	[MarshalAs(UnmanagedType.I4)]
	public int iValue;

	[MarshalAs(UnmanagedType.I4)]
	public int iConfirmNum;

	[MarshalAs(UnmanagedType.I2)]
	public short iTimeFlow;
}

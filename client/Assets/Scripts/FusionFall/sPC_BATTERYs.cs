using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 12)]
public struct sPC_BATTERYs
{
	[MarshalAs(UnmanagedType.I4)]
	public int iPC_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iBatteryW;

	[MarshalAs(UnmanagedType.I4)]
	public int iBatteryN;
}

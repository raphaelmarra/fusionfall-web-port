using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 12)]
public struct sP_FE2CL_REP_PC_VENDOR_BATTERY_BUY_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iCandy;

	[MarshalAs(UnmanagedType.I4)]
	public int iBatteryW;

	[MarshalAs(UnmanagedType.I4)]
	public int iBatteryN;
}

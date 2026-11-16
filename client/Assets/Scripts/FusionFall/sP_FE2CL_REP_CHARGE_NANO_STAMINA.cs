using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_FE2CL_REP_CHARGE_NANO_STAMINA
{
	[MarshalAs(UnmanagedType.I4)]
	public int iBatteryN;

	[MarshalAs(UnmanagedType.I2)]
	public short iNanoID;

	[MarshalAs(UnmanagedType.I2)]
	public short iNanoStamina;
}

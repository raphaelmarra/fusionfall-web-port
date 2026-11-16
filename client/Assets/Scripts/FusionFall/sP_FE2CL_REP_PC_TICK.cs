using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 32)]
public struct sP_FE2CL_REP_PC_TICK
{
	[MarshalAs(UnmanagedType.I4)]
	public int iHP;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
	public sNano[] aNano;

	[MarshalAs(UnmanagedType.I4)]
	public int iBatteryN;

	[MarshalAs(UnmanagedType.I4)]
	public int bResetMissionFlag;
}

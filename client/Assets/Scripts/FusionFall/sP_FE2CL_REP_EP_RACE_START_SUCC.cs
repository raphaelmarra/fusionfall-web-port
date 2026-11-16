using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 12)]
public struct sP_FE2CL_REP_EP_RACE_START_SUCC
{
	[MarshalAs(UnmanagedType.U8)]
	public ulong iStartTick;

	[MarshalAs(UnmanagedType.I4)]
	public int iLimitTime;
}

using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_FE2CL_PC_ATTACK_NPCs_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iBatteryW;

	[MarshalAs(UnmanagedType.I4)]
	public int iNPCCnt;
}

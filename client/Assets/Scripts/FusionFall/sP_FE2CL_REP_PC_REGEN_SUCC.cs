using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 48)]
public struct sP_FE2CL_REP_PC_REGEN_SUCC
{
	[MarshalAs(UnmanagedType.Struct)]
	public sPCRegenData PCRegenData;

	[MarshalAs(UnmanagedType.I4)]
	public int bMoveLocation;

	[MarshalAs(UnmanagedType.I4)]
	public int iFusionMatter;
}

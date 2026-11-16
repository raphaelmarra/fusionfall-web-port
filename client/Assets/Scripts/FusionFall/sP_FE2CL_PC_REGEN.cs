using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 36)]
public struct sP_FE2CL_PC_REGEN
{
	[MarshalAs(UnmanagedType.Struct)]
	public sPCRegenDataForOtherPC PCRegenDataForOtherPC;
}

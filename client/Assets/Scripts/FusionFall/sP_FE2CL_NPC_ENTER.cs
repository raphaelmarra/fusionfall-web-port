using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 36)]
public struct sP_FE2CL_NPC_ENTER
{
	[MarshalAs(UnmanagedType.Struct)]
	public sNPCAppearanceData NPCAppearanceData;
}

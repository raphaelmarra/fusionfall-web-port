using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_FE2CL_NPC_ATTACK_CHARs
{
	[MarshalAs(UnmanagedType.I4)]
	public int iNPC_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iTargetCnt;
}

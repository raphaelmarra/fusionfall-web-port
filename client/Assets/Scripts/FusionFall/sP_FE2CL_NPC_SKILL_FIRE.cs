using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 20)]
public struct sP_FE2CL_NPC_SKILL_FIRE
{
	[MarshalAs(UnmanagedType.I4)]
	public int iNPC_ID;

	[MarshalAs(UnmanagedType.I2)]
	public short iSkillID;

	[MarshalAs(UnmanagedType.I4)]
	public int iVX;

	[MarshalAs(UnmanagedType.I4)]
	public int iVY;

	[MarshalAs(UnmanagedType.I4)]
	public int iVZ;
}

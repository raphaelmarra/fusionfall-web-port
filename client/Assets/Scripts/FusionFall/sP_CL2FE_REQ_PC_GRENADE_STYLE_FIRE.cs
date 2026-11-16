using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sP_CL2FE_REQ_PC_GRENADE_STYLE_FIRE
{
	[MarshalAs(UnmanagedType.I4)]
	public int iSkillID;

	[MarshalAs(UnmanagedType.I4)]
	public int iToX;

	[MarshalAs(UnmanagedType.I4)]
	public int iToY;

	[MarshalAs(UnmanagedType.I4)]
	public int iToZ;
}

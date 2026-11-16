using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 28)]
public struct sP_CL2FE_REQ_PC_ROCKET_STYLE_FIRE
{
	[MarshalAs(UnmanagedType.I4)]
	public int iSkillID;

	[MarshalAs(UnmanagedType.I4)]
	public int iX;

	[MarshalAs(UnmanagedType.I4)]
	public int iY;

	[MarshalAs(UnmanagedType.I4)]
	public int iZ;

	[MarshalAs(UnmanagedType.I4)]
	public int iToX;

	[MarshalAs(UnmanagedType.I4)]
	public int iToY;

	[MarshalAs(UnmanagedType.I4)]
	public int iToZ;
}

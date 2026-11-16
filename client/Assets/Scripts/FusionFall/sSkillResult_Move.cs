using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 24)]
public struct sSkillResult_Move
{
	[MarshalAs(UnmanagedType.I4)]
	public int eCT;

	[MarshalAs(UnmanagedType.I4)]
	public int iID;

	[MarshalAs(UnmanagedType.I4)]
	public int iMapNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iMoveX;

	[MarshalAs(UnmanagedType.I4)]
	public int iMoveY;

	[MarshalAs(UnmanagedType.I4)]
	public int iMoveZ;
}

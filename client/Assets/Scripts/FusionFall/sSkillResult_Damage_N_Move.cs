using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 36)]
public struct sSkillResult_Damage_N_Move
{
	[MarshalAs(UnmanagedType.I4)]
	public int eCT;

	[MarshalAs(UnmanagedType.I4)]
	public int iID;

	[MarshalAs(UnmanagedType.I4)]
	public int bProtected;

	[MarshalAs(UnmanagedType.I4)]
	public int iDamage;

	[MarshalAs(UnmanagedType.I4)]
	public int iHP;

	[MarshalAs(UnmanagedType.I4)]
	public int iMoveX;

	[MarshalAs(UnmanagedType.I4)]
	public int iMoveY;

	[MarshalAs(UnmanagedType.I4)]
	public int iMoveZ;

	[MarshalAs(UnmanagedType.I4)]
	public int iBlockMove;
}

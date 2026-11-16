using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 60)]
public struct sP_FE2CL_REP_PC_SKILL_USE_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iPC_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iSkillSlotNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iSkillID;

	[MarshalAs(UnmanagedType.I4)]
	public int iX;

	[MarshalAs(UnmanagedType.I4)]
	public int iY;

	[MarshalAs(UnmanagedType.I4)]
	public int iZ;

	[MarshalAs(UnmanagedType.I4)]
	public int iAngle;

	[MarshalAs(UnmanagedType.I4)]
	public int iBlockMove;

	[MarshalAs(UnmanagedType.I4)]
	public int eST;

	[MarshalAs(UnmanagedType.I4)]
	public int iTargetID;

	[MarshalAs(UnmanagedType.I4)]
	public int iTargetType;

	[MarshalAs(UnmanagedType.I4)]
	public int iTargetLocationX;

	[MarshalAs(UnmanagedType.I4)]
	public int iTargetLocationY;

	[MarshalAs(UnmanagedType.I4)]
	public int iTargetLocationZ;

	[MarshalAs(UnmanagedType.I4)]
	public int iTargetCnt;
}

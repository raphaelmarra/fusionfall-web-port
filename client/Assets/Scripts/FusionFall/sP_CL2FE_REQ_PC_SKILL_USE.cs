using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 60)]
public struct sP_CL2FE_REQ_PC_SKILL_USE
{
	[MarshalAs(UnmanagedType.I4)]
	public int iSkillSlotNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iSkillID;

	[MarshalAs(UnmanagedType.I4)]
	public int iMoveFlag;

	[MarshalAs(UnmanagedType.I4)]
	public int iFromX;

	[MarshalAs(UnmanagedType.I4)]
	public int iFromY;

	[MarshalAs(UnmanagedType.I4)]
	public int iFromZ;

	[MarshalAs(UnmanagedType.I4)]
	public int iToX;

	[MarshalAs(UnmanagedType.I4)]
	public int iToY;

	[MarshalAs(UnmanagedType.I4)]
	public int iToZ;

	[MarshalAs(UnmanagedType.I4)]
	public int iMainTargetType;

	[MarshalAs(UnmanagedType.I4)]
	public int iMainTargetID;

	[MarshalAs(UnmanagedType.I4)]
	public int iTargetLocationX;

	[MarshalAs(UnmanagedType.I4)]
	public int iTargetLocationY;

	[MarshalAs(UnmanagedType.I4)]
	public int iTargetLocationZ;

	[MarshalAs(UnmanagedType.I4)]
	public int iTargetCount;
}

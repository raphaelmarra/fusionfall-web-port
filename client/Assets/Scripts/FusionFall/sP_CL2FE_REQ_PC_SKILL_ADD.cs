using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 20)]
public struct sP_CL2FE_REQ_PC_SKILL_ADD
{
	[MarshalAs(UnmanagedType.I4)]
	public int iSkillSlotNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iSkillID;

	[MarshalAs(UnmanagedType.I4)]
	public int iSkillItemInvenSlotNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iPreSkillSlotNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iPreSkillID;
}

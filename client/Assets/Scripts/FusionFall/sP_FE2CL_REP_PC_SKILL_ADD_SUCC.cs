using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 24)]
public struct sP_FE2CL_REP_PC_SKILL_ADD_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iSkillSlotNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iSkillID;

	[MarshalAs(UnmanagedType.I4)]
	public int iSkillItemInvenSlotNum;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemBase SkillItem;
}

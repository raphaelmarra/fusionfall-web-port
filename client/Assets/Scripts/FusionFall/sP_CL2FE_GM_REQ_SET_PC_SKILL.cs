using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_CL2FE_GM_REQ_SET_PC_SKILL
{
	[MarshalAs(UnmanagedType.I4)]
	public int iSkillSlotNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iSkillID;
}

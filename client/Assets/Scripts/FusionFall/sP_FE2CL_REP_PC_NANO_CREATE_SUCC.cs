using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 28)]
public struct sP_FE2CL_REP_PC_NANO_CREATE_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iPC_FusionMatter;

	[MarshalAs(UnmanagedType.I4)]
	public int iQuestItemSlotNum;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemBase QuestItem;

	[MarshalAs(UnmanagedType.Struct)]
	public sNano Nano;

	[MarshalAs(UnmanagedType.I2)]
	public short iPC_Level;
}

using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_CL2FE_REQ_PC_NANO_CREATE
{
	[MarshalAs(UnmanagedType.I2)]
	public short iNanoID;

	[MarshalAs(UnmanagedType.I4)]
	public int iNeedQuestItemSlotNum;
}

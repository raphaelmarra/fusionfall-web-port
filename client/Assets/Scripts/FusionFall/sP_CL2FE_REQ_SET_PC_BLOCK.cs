using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 12)]
public struct sP_CL2FE_REQ_SET_PC_BLOCK
{
	[MarshalAs(UnmanagedType.I4)]
	public int iBlock_ID;

	[MarshalAs(UnmanagedType.I8)]
	public long iBlock_PCUID;
}

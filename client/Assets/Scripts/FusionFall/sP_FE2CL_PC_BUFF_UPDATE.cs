using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 44)]
public struct sP_FE2CL_PC_BUFF_UPDATE
{
	[MarshalAs(UnmanagedType.I4)]
	public int eCSTB;

	[MarshalAs(UnmanagedType.I4)]
	public int eTBU;

	[MarshalAs(UnmanagedType.I4)]
	public int eTBT;

	[MarshalAs(UnmanagedType.Struct)]
	public sTimeBuff TimeBuff;

	[MarshalAs(UnmanagedType.I4)]
	public int iConditionBitFlag;
}

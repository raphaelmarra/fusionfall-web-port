using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sP_LS2CL_REP_CHANGE_CHAR_NAME_FAIL
{
	[MarshalAs(UnmanagedType.I8)]
	public long iPC_UID;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iSlotNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iErrorCode;
}

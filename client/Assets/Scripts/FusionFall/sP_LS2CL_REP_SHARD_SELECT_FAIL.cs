using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 4)]
public struct sP_LS2CL_REP_SHARD_SELECT_FAIL
{
	[MarshalAs(UnmanagedType.I4)]
	public int iErrorCode;
}

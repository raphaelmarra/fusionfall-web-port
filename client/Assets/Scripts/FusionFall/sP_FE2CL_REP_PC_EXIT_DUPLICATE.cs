using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 4)]
public struct sP_FE2CL_REP_PC_EXIT_DUPLICATE
{
	[MarshalAs(UnmanagedType.I4)]
	public int iErrorCode;
}

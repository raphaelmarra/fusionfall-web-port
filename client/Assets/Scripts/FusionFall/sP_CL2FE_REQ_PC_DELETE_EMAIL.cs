using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 40)]
public struct sP_CL2FE_REQ_PC_DELETE_EMAIL
{
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
	public long[] iEmailIndexArray;
}

using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 80)]
public struct sP_CL2FE_REQ_PC_ENTER
{
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 33)]
	public string szID;

	[MarshalAs(UnmanagedType.I4)]
	public int iTempValue;

	[MarshalAs(UnmanagedType.I8)]
	public long iEnterSerialKey;
}

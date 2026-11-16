using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 1, Size = 1)]
public struct sP_CL2LS_REQ_SERVER_SELECT
{
	[MarshalAs(UnmanagedType.I1)]
	public sbyte ServerNum;
}

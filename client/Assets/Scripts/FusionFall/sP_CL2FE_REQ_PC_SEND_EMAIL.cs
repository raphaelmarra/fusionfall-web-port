using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 1164)]
public struct sP_CL2FE_REQ_PC_SEND_EMAIL
{
	[MarshalAs(UnmanagedType.I8)]
	public long iTo_PCUID;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
	public string szSubject;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 512)]
	public string szContent;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public sEmailItemInfoFromCL[] aItem;

	[MarshalAs(UnmanagedType.I4)]
	public int iCash;
}

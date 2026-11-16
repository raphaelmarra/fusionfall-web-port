using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 76)]
public struct sP_FE2CL_REP_PC_SEND_EMAIL_SUCC
{
	[MarshalAs(UnmanagedType.I8)]
	public long iTo_PCUID;

	[MarshalAs(UnmanagedType.I4)]
	public int iCandy;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public sEmailItemInfoFromCL[] aItem;
}

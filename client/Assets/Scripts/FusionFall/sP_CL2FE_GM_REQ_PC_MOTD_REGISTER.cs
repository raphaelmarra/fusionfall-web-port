using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 2, Size = 1026)]
public struct sP_CL2FE_GM_REQ_PC_MOTD_REGISTER
{
	[MarshalAs(UnmanagedType.I1)]
	public sbyte iType;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 512)]
	public string szSystemMsg;
}

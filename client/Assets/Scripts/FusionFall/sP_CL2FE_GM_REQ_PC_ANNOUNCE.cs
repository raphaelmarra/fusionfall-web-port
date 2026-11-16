using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 1032)]
public struct sP_CL2FE_GM_REQ_PC_ANNOUNCE
{
	[MarshalAs(UnmanagedType.I1)]
	public sbyte iAreaType;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iAnnounceType;

	[MarshalAs(UnmanagedType.I4)]
	public int iDuringTime;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 512)]
	public string szAnnounceMsg;
}

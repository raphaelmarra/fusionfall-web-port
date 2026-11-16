using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 276)]
public struct sP_FE2CL_REP_SEND_BUDDY_FREECHAT_MESSAGE_SUCC
{
	[MarshalAs(UnmanagedType.I8)]
	public long iFromPCUID;

	[MarshalAs(UnmanagedType.I8)]
	public long iToPCUID;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
	public string szFreeChat;

	[MarshalAs(UnmanagedType.I4)]
	public int iEmoteCode;
}

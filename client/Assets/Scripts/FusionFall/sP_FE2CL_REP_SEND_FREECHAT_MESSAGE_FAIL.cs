using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 264)]
public struct sP_FE2CL_REP_SEND_FREECHAT_MESSAGE_FAIL
{
	[MarshalAs(UnmanagedType.I4)]
	public int iErrorCode;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
	public string szFreeChat;

	[MarshalAs(UnmanagedType.I4)]
	public int iEmoteCode;
}

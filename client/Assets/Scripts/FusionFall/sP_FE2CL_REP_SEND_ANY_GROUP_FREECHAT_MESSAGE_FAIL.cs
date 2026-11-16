using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 272)]
public struct sP_FE2CL_REP_SEND_ANY_GROUP_FREECHAT_MESSAGE_FAIL
{
	[MarshalAs(UnmanagedType.I4)]
	public int iSendPCID;

	[MarshalAs(UnmanagedType.I4)]
	public int iGroupPC_ID;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
	public string szFreeChat;

	[MarshalAs(UnmanagedType.I4)]
	public int iEmoteCode;

	[MarshalAs(UnmanagedType.I4)]
	public int iErrorCode;
}

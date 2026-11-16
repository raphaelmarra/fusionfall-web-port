using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 276)]
public struct sP_CL2FE_REQ_PC_TRADE_EMOTES_CHAT
{
	[MarshalAs(UnmanagedType.I4)]
	public int iID_Request;

	[MarshalAs(UnmanagedType.I4)]
	public int iID_From;

	[MarshalAs(UnmanagedType.I4)]
	public int iID_To;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
	public string szFreeChat;

	[MarshalAs(UnmanagedType.I4)]
	public int iEmoteCode;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iFreeChatUse;
}

using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 260)]
public struct sP_CL2FE_REQ_SEND_ALL_GROUP_MENUCHAT_MESSAGE
{
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
	public string szFreeChat;

	[MarshalAs(UnmanagedType.I4)]
	public int iEmoteCode;
}

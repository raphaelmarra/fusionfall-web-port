using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 272)]
public struct sP_CL2FE_REQ_SEND_BUDDY_FREECHAT_MESSAGE
{
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
	public string szFreeChat;

	[MarshalAs(UnmanagedType.I4)]
	public int iEmoteCode;

	[MarshalAs(UnmanagedType.I8)]
	public long iBuddyPCUID;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iBuddySlot;
}

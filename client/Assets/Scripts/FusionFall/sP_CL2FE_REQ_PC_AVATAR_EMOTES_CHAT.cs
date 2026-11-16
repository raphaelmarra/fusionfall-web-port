using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_CL2FE_REQ_PC_AVATAR_EMOTES_CHAT
{
	[MarshalAs(UnmanagedType.I4)]
	public int iID_From;

	[MarshalAs(UnmanagedType.I4)]
	public int iEmoteCode;
}

using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 72)]
public struct sBuddyBaseInfo
{
	[MarshalAs(UnmanagedType.I4)]
	public int iID;

	[MarshalAs(UnmanagedType.I8)]
	public long iPCUID;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte bBlocked;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte bFreeChat;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iPCState;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
	public string szFirstName;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
	public string szLastName;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iGender;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iNameCheckFlag;
}

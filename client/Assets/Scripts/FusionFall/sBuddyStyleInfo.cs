using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 184)]
public struct sBuddyStyleInfo
{
	[MarshalAs(UnmanagedType.Struct)]
	public sPCStyle sBuddyStyle;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 9)]
	public sItemBase[] aEquip;
}

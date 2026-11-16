using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 1, Size = 3)]
public struct sPCStyle2
{
	[MarshalAs(UnmanagedType.I1)]
	public sbyte iAppearanceFlag;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iTutorialFlag;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iPayzoneFlag;
}

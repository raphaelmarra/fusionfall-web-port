using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 76)]
public struct sPCStyle
{
	[MarshalAs(UnmanagedType.I8)]
	public long iPC_UID;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iNameCheck;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
	public string szFirstName;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
	public string szLastName;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iGender;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iFaceStyle;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iHairStyle;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iHairColor;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iSkinColor;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iEyeColor;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iHeight;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iBody;

	[MarshalAs(UnmanagedType.I4)]
	public int iClass;
}

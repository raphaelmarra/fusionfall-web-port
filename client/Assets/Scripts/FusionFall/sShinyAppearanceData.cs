using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 24)]
public struct sShinyAppearanceData
{
	[MarshalAs(UnmanagedType.I4)]
	public int iShiny_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iShinyType;

	[MarshalAs(UnmanagedType.I4)]
	public int iMapNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iX;

	[MarshalAs(UnmanagedType.I4)]
	public int iY;

	[MarshalAs(UnmanagedType.I4)]
	public int iZ;
}

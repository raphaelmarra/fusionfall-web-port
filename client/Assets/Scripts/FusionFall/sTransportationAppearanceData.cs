using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 24)]
public struct sTransportationAppearanceData
{
	[MarshalAs(UnmanagedType.I4)]
	public int eTT;

	[MarshalAs(UnmanagedType.I4)]
	public int iT_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iT_Type;

	[MarshalAs(UnmanagedType.I4)]
	public int iX;

	[MarshalAs(UnmanagedType.I4)]
	public int iY;

	[MarshalAs(UnmanagedType.I4)]
	public int iZ;
}

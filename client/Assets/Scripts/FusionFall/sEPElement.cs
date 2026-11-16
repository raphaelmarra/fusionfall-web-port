using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 36)]
public struct sEPElement
{
	[MarshalAs(UnmanagedType.I4)]
	public int iLID;

	[MarshalAs(UnmanagedType.I4)]
	public int iGID;

	[MarshalAs(UnmanagedType.I4)]
	public int iType;

	[MarshalAs(UnmanagedType.I4)]
	public int iTargetGID;

	[MarshalAs(UnmanagedType.I4)]
	public int iX;

	[MarshalAs(UnmanagedType.I4)]
	public int iY;

	[MarshalAs(UnmanagedType.I4)]
	public int iZ;

	[MarshalAs(UnmanagedType.I4)]
	public int iEnable;

	[MarshalAs(UnmanagedType.I4)]
	public int iONOFF;
}

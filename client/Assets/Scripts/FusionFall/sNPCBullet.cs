using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sNPCBullet
{
	[MarshalAs(UnmanagedType.I4)]
	public int eAT;

	[MarshalAs(UnmanagedType.I4)]
	public int iID;

	[MarshalAs(UnmanagedType.I4)]
	public int bCharged;

	[MarshalAs(UnmanagedType.I4)]
	public int eST;
}

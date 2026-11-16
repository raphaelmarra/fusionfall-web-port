using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 2, Size = 6)]
public struct sEPRecord
{
	[MarshalAs(UnmanagedType.I2)]
	public short uiScore;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte uiRank;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte uiRing;

	[MarshalAs(UnmanagedType.I2)]
	public short uiTime;
}

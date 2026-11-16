using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sItemTrade
{
	[MarshalAs(UnmanagedType.I2)]
	public short iType;

	[MarshalAs(UnmanagedType.I2)]
	public short iID;

	[MarshalAs(UnmanagedType.I4)]
	public int iOpt;

	[MarshalAs(UnmanagedType.I4)]
	public int iInvenNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iSlotNum;
}

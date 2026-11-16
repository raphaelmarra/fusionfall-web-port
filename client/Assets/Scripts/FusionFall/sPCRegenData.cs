using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 40)]
public struct sPCRegenData
{
	[MarshalAs(UnmanagedType.I4)]
	public int iHP;

	[MarshalAs(UnmanagedType.I4)]
	public int iMapNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iX;

	[MarshalAs(UnmanagedType.I4)]
	public int iY;

	[MarshalAs(UnmanagedType.I4)]
	public int iZ;

	[MarshalAs(UnmanagedType.I2)]
	public short iActiveNanoSlotNum;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
	public sNano[] Nanos;
}

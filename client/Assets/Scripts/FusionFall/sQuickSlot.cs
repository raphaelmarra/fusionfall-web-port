using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 2, Size = 4)]
public struct sQuickSlot
{
	[MarshalAs(UnmanagedType.I2)]
	public short iType;

	[MarshalAs(UnmanagedType.I2)]
	public short iID;
}

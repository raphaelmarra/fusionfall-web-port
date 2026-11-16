using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 2, Size = 10)]
public struct sOnItem_Index
{
	[MarshalAs(UnmanagedType.I2)]
	public short iEquipUBID_index;

	[MarshalAs(UnmanagedType.I2)]
	public short iEquipLBID_index;

	[MarshalAs(UnmanagedType.I2)]
	public short iEquipFootID_index;

	[MarshalAs(UnmanagedType.I2)]
	public short iFaceStyle;

	[MarshalAs(UnmanagedType.I2)]
	public short iHairStyle;
}

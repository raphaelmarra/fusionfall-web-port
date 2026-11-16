using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 2, Size = 14)]
public struct sOnItem
{
	[MarshalAs(UnmanagedType.I2)]
	public short iEquipHandID;

	[MarshalAs(UnmanagedType.I2)]
	public short iEquipUBID;

	[MarshalAs(UnmanagedType.I2)]
	public short iEquipLBID;

	[MarshalAs(UnmanagedType.I2)]
	public short iEquipFootID;

	[MarshalAs(UnmanagedType.I2)]
	public short iEquipHeadID;

	[MarshalAs(UnmanagedType.I2)]
	public short iEquipFaceID;

	[MarshalAs(UnmanagedType.I2)]
	public short iEquipBackID;
}

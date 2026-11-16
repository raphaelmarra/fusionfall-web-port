using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 100)]
public struct sP_LS2CL_REP_CHAR_CREATE_SUCC
{
	[MarshalAs(UnmanagedType.I2)]
	public short iLevel;

	[MarshalAs(UnmanagedType.Struct)]
	public sPCStyle sPC_Style;

	[MarshalAs(UnmanagedType.Struct)]
	public sPCStyle2 sPC_Style2;

	[MarshalAs(UnmanagedType.Struct)]
	public sOnItem sOn_Item;
}

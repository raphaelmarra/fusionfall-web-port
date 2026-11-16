using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 204)]
public struct sP_LS2CL_REP_CHAR_INFO
{
	[MarshalAs(UnmanagedType.I1)]
	public sbyte iSlot;

	[MarshalAs(UnmanagedType.I2)]
	public short iLevel;

	[MarshalAs(UnmanagedType.Struct)]
	public sPCStyle sPC_Style;

	[MarshalAs(UnmanagedType.Struct)]
	public sPCStyle2 sPC_Style2;

	[MarshalAs(UnmanagedType.I4)]
	public int iX;

	[MarshalAs(UnmanagedType.I4)]
	public int iY;

	[MarshalAs(UnmanagedType.I4)]
	public int iZ;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 9)]
	public sItemBase[] aEquip;
}

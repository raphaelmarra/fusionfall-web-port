using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 232)]
public struct sPCAppearanceData
{
	[MarshalAs(UnmanagedType.I4)]
	public int iID;

	[MarshalAs(UnmanagedType.Struct)]
	public sPCStyle PCStyle;

	[MarshalAs(UnmanagedType.I4)]
	public int iConditionBitFlag;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iPCState;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iSpecialState;

	[MarshalAs(UnmanagedType.I2)]
	public short iLv;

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

	[MarshalAs(UnmanagedType.I4)]
	public int iAngle;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 9)]
	public sItemBase[] ItemEquip;

	[MarshalAs(UnmanagedType.Struct)]
	public sNano Nano;

	[MarshalAs(UnmanagedType.I4)]
	public int eRT;
}

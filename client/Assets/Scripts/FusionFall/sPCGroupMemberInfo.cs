using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 112)]
public struct sPCGroupMemberInfo
{
	[MarshalAs(UnmanagedType.I4)]
	public int iPC_ID;

	[MarshalAs(UnmanagedType.U8)]
	public ulong iPCUID;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iNameCheck;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
	public string szFirstName;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
	public string szLastName;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iSpecialState;

	[MarshalAs(UnmanagedType.I2)]
	public short iLv;

	[MarshalAs(UnmanagedType.I4)]
	public int iHP;

	[MarshalAs(UnmanagedType.I4)]
	public int iMaxHP;

	[MarshalAs(UnmanagedType.I4)]
	public int iMapType;

	[MarshalAs(UnmanagedType.I4)]
	public int iMapNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iX;

	[MarshalAs(UnmanagedType.I4)]
	public int iY;

	[MarshalAs(UnmanagedType.I4)]
	public int iZ;

	[MarshalAs(UnmanagedType.I4)]
	public int bNano;

	[MarshalAs(UnmanagedType.Struct)]
	public sNano Nano;
}

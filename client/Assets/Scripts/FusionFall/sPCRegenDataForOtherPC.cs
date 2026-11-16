using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 36)]
public struct sPCRegenDataForOtherPC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iPC_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iHP;

	[MarshalAs(UnmanagedType.I4)]
	public int iX;

	[MarshalAs(UnmanagedType.I4)]
	public int iY;

	[MarshalAs(UnmanagedType.I4)]
	public int iZ;

	[MarshalAs(UnmanagedType.I4)]
	public int iAngle;

	[MarshalAs(UnmanagedType.I4)]
	public int iConditionBitFlag;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iPCState;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iSpecialState;

	[MarshalAs(UnmanagedType.Struct)]
	public sNano Nano;
}

using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 40)]
public struct sCAttackResult
{
	[MarshalAs(UnmanagedType.I4)]
	public int eCT;

	[MarshalAs(UnmanagedType.I4)]
	public int iID;

	[MarshalAs(UnmanagedType.I4)]
	public int bProtected;

	[MarshalAs(UnmanagedType.I4)]
	public int iDamage;

	[MarshalAs(UnmanagedType.I4)]
	public int iHP;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iHitFlag;

	[MarshalAs(UnmanagedType.I2)]
	public short iActiveNanoSlotNum;

	[MarshalAs(UnmanagedType.I4)]
	public int bNanoDeactive;

	[MarshalAs(UnmanagedType.I2)]
	public short iNanoID;

	[MarshalAs(UnmanagedType.I2)]
	public short iNanoStamina;

	[MarshalAs(UnmanagedType.I4)]
	public int iConditionBitFlag;

	[MarshalAs(UnmanagedType.I4)]
	public int eCSTB___Del;
}

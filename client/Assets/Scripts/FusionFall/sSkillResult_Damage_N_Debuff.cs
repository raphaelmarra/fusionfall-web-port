using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 32)]
public struct sSkillResult_Damage_N_Debuff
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

	[MarshalAs(UnmanagedType.I2)]
	public short iStamina;

	[MarshalAs(UnmanagedType.I4)]
	public int bNanoDeactive;

	[MarshalAs(UnmanagedType.I4)]
	public int iConditionBitFlag;
}

using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sSkillResult_Heal_Stamina
{
	[MarshalAs(UnmanagedType.I4)]
	public int eCT;

	[MarshalAs(UnmanagedType.I4)]
	public int iID;

	[MarshalAs(UnmanagedType.I2)]
	public short iHealNanoStamina;

	[MarshalAs(UnmanagedType.Struct)]
	public sNano Nano;
}

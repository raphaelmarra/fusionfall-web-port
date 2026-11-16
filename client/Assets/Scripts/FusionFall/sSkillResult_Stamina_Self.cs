using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 24)]
public struct sSkillResult_Stamina_Self
{
	[MarshalAs(UnmanagedType.I4)]
	public int eCT;

	[MarshalAs(UnmanagedType.I4)]
	public int iID;

	[MarshalAs(UnmanagedType.I4)]
	public int iReduceHP;

	[MarshalAs(UnmanagedType.I4)]
	public int iHP;

	[MarshalAs(UnmanagedType.I2)]
	public short iHealNanoStamina;

	[MarshalAs(UnmanagedType.Struct)]
	public sNano Nano;
}

using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 2, Size = 6)]
public struct sNano
{
	[MarshalAs(UnmanagedType.I2)]
	public short iID;

	[MarshalAs(UnmanagedType.I2)]
	public short iSkillID;

	[MarshalAs(UnmanagedType.I2)]
	public short iStamina;
}

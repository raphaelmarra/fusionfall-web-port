using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 40)]
public struct sSkillResult_BatteryDrain
{
	[MarshalAs(UnmanagedType.I4)]
	public int eCT;

	[MarshalAs(UnmanagedType.I4)]
	public int iID;

	[MarshalAs(UnmanagedType.I4)]
	public int bProtected;

	[MarshalAs(UnmanagedType.I4)]
	public int iDrainW;

	[MarshalAs(UnmanagedType.I4)]
	public int iBatteryW;

	[MarshalAs(UnmanagedType.I4)]
	public int iDrainN;

	[MarshalAs(UnmanagedType.I4)]
	public int iBatteryN;

	[MarshalAs(UnmanagedType.I2)]
	public short iStamina;

	[MarshalAs(UnmanagedType.I4)]
	public int bNanoDeactive;

	[MarshalAs(UnmanagedType.I4)]
	public int iConditionBitFlag;
}

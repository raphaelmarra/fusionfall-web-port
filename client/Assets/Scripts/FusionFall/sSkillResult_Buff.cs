using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sSkillResult_Buff
{
	[MarshalAs(UnmanagedType.I4)]
	public int eCT;

	[MarshalAs(UnmanagedType.I4)]
	public int iID;

	[MarshalAs(UnmanagedType.I4)]
	public int bProtected;

	[MarshalAs(UnmanagedType.I4)]
	public int iConditionBitFlag;
}

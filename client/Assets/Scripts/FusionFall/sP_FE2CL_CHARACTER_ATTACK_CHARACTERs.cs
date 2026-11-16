using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 12)]
public struct sP_FE2CL_CHARACTER_ATTACK_CHARACTERs
{
	[MarshalAs(UnmanagedType.I4)]
	public int eCT;

	[MarshalAs(UnmanagedType.I4)]
	public int iCharacterID;

	[MarshalAs(UnmanagedType.I4)]
	public int iTargetCnt;
}

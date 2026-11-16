using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 1432)]
public struct sP_FE2CL_REP_PC_BANK_OPEN_SUCC
{
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 119)]
	public sItemBase[] aBank;

	[MarshalAs(UnmanagedType.I4)]
	public int iExtraBank;
}

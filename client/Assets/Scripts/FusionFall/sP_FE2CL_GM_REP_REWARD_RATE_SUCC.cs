using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 40)]
public struct sP_FE2CL_GM_REP_REWARD_RATE_SUCC
{
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
	public float[] afRewardRate_Taros;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
	public float[] afRewardRate_FusionMatter;
}

using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sP_CL2FE_GM_REQ_REWARD_RATE
{
	[MarshalAs(UnmanagedType.I4)]
	public int iGetSet;

	[MarshalAs(UnmanagedType.I4)]
	public int iRewardType;

	[MarshalAs(UnmanagedType.I4)]
	public int iRewardRateIndex;

	[MarshalAs(UnmanagedType.I4)]
	public int iSetRateValue;
}

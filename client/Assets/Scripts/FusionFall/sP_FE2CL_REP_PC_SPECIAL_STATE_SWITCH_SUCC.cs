using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_FE2CL_REP_PC_SPECIAL_STATE_SWITCH_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iPC_ID;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iReqSpecialStateFlag;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iSpecialState;
}

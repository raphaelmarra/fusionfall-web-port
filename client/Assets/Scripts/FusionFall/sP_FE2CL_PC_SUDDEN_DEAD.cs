using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sP_FE2CL_PC_SUDDEN_DEAD
{
	[MarshalAs(UnmanagedType.I4)]
	public int iPC_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iSuddenDeadReason;

	[MarshalAs(UnmanagedType.I4)]
	public int iDamage;

	[MarshalAs(UnmanagedType.I4)]
	public int iHP;
}

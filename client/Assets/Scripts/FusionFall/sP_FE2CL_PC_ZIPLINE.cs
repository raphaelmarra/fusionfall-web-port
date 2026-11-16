using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 88)]
public struct sP_FE2CL_PC_ZIPLINE
{
	[MarshalAs(UnmanagedType.U8)]
	public ulong iCliTime;

	[MarshalAs(UnmanagedType.I4)]
	public int iStX;

	[MarshalAs(UnmanagedType.I4)]
	public int iStY;

	[MarshalAs(UnmanagedType.I4)]
	public int iStZ;

	[MarshalAs(UnmanagedType.R4)]
	public float fMovDistance;

	[MarshalAs(UnmanagedType.R4)]
	public float fMaxDistance;

	[MarshalAs(UnmanagedType.R4)]
	public float fDummy;

	[MarshalAs(UnmanagedType.I4)]
	public int iX;

	[MarshalAs(UnmanagedType.I4)]
	public int iY;

	[MarshalAs(UnmanagedType.I4)]
	public int iZ;

	[MarshalAs(UnmanagedType.R4)]
	public float fVX;

	[MarshalAs(UnmanagedType.R4)]
	public float fVY;

	[MarshalAs(UnmanagedType.R4)]
	public float fVZ;

	[MarshalAs(UnmanagedType.I4)]
	public int bDown;

	[MarshalAs(UnmanagedType.I4)]
	public int iRollMax;

	[MarshalAs(UnmanagedType.U1)]
	public byte iRoll;

	[MarshalAs(UnmanagedType.I4)]
	public int iAngle;

	[MarshalAs(UnmanagedType.I4)]
	public int iSpeed;

	[MarshalAs(UnmanagedType.I4)]
	public int iPC_ID;

	[MarshalAs(UnmanagedType.U8)]
	public ulong iSvrTime;
}

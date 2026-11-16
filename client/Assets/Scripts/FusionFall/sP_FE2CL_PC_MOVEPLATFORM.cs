using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 76)]
public struct sP_FE2CL_PC_MOVEPLATFORM
{
	[MarshalAs(UnmanagedType.U8)]
	public ulong iCliTime;

	[MarshalAs(UnmanagedType.I4)]
	public int iLcX;

	[MarshalAs(UnmanagedType.I4)]
	public int iLcY;

	[MarshalAs(UnmanagedType.I4)]
	public int iLcZ;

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
	public int iPlatformID;

	[MarshalAs(UnmanagedType.I4)]
	public int iAngle;

	[MarshalAs(UnmanagedType.U1)]
	public byte cKeyValue;

	[MarshalAs(UnmanagedType.I4)]
	public int iSpeed;

	[MarshalAs(UnmanagedType.I4)]
	public int iPC_ID;

	[MarshalAs(UnmanagedType.U8)]
	public ulong iSvrTime;
}

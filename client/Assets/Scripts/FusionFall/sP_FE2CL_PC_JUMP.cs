using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 56)]
public struct sP_FE2CL_PC_JUMP
{
	[MarshalAs(UnmanagedType.U8)]
	public ulong iCliTime;

	[MarshalAs(UnmanagedType.I4)]
	public int iX;

	[MarshalAs(UnmanagedType.I4)]
	public int iY;

	[MarshalAs(UnmanagedType.I4)]
	public int iZ;

	[MarshalAs(UnmanagedType.I4)]
	public int iVX;

	[MarshalAs(UnmanagedType.I4)]
	public int iVY;

	[MarshalAs(UnmanagedType.I4)]
	public int iVZ;

	[MarshalAs(UnmanagedType.I4)]
	public int iAngle;

	[MarshalAs(UnmanagedType.U1)]
	public byte cKeyValue;

	[MarshalAs(UnmanagedType.I4)]
	public int iSpeed;

	[MarshalAs(UnmanagedType.I4)]
	public int iID;

	[MarshalAs(UnmanagedType.U8)]
	public ulong iSvrTime;
}

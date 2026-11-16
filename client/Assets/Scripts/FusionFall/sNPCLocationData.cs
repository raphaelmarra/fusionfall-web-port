using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 24)]
public struct sNPCLocationData
{
	[MarshalAs(UnmanagedType.I4)]
	public int iNPC_Type;

	[MarshalAs(UnmanagedType.I4)]
	public int iX;

	[MarshalAs(UnmanagedType.I4)]
	public int iY;

	[MarshalAs(UnmanagedType.I4)]
	public int iZ;

	[MarshalAs(UnmanagedType.I4)]
	public int iAngle;

	[MarshalAs(UnmanagedType.I4)]
	public int iRoute;
}

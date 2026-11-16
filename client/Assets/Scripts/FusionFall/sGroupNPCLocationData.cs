using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 44)]
public struct sGroupNPCLocationData
{
	[MarshalAs(UnmanagedType.I4)]
	public int iGroupType;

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

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
	public int[] aGroupNPCIDs;
}

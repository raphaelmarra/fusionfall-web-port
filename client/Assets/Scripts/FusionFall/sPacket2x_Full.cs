using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8200)]
public struct sPacket2x_Full
{
	[MarshalAs(UnmanagedType.U4)]
	public uint dwSize;

	[MarshalAs(UnmanagedType.U4)]
	public uint dwType;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8192)]
	public byte[] szData;
}

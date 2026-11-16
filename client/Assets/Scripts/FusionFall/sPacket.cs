using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 4100)]
public struct sPacket
{
	[MarshalAs(UnmanagedType.U4)]
	public uint dwType;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4096)]
	public byte[] szData;
}

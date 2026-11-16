using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8196)]
public struct sPacket2x
{
	[MarshalAs(UnmanagedType.U4)]
	public uint dwType;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8192)]
	public byte[] szData;
}

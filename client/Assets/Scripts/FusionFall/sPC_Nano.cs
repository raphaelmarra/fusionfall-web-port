using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 12)]
public struct sPC_Nano
{
	[MarshalAs(UnmanagedType.I4)]
	public int iPC_ID;

	[MarshalAs(UnmanagedType.Struct)]
	public sNano Nano;

	[MarshalAs(UnmanagedType.I2)]
	public short iActiveNanoSlotNum;
}

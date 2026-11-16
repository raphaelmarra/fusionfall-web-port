using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 2, Size = 2)]
public struct sP_CL2FE_REQ_NANO_UNEQUIP
{
	[MarshalAs(UnmanagedType.I2)]
	public short iNanoSlotNum;
}

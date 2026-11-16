using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 2, Size = 32)]
public struct sP_FE2CL_PC_QUICK_SLOT_INFO
{
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
	public sQuickSlot[] aQuickSlot;
}

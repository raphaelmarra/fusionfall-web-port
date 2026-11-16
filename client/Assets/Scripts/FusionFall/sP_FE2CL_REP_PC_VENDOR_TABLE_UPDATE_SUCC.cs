using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 480)]
public struct sP_FE2CL_REP_PC_VENDOR_TABLE_UPDATE_SUCC
{
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
	public sItemVendor[] item;
}

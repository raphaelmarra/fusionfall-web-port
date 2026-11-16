using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 4)]
public struct sP_FE2CL_REP_PC_VENDOR_ITEM_RESTORE_BUY_FAIL
{
	[MarshalAs(UnmanagedType.I4)]
	public int iErrorCode;
}

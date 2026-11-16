using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 4)]
public struct sP_FE2CL_PC_DELETE_TIME_LIMIT_ITEM
{
	[MarshalAs(UnmanagedType.I4)]
	public int iItemListCount;
}

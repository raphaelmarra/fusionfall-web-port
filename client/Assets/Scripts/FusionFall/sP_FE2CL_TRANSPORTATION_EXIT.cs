using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_FE2CL_TRANSPORTATION_EXIT
{
	[MarshalAs(UnmanagedType.I4)]
	public int eTT;

	[MarshalAs(UnmanagedType.I4)]
	public int iT_ID;
}

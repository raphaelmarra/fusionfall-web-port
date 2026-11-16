using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 64)]
public struct sP_FE2CL_REP_PC_FIND_NAME_MAKE_BUDDY_SUCC
{
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
	public string szFirstName;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
	public string szLastName;

	[MarshalAs(UnmanagedType.I8)]
	public long iPCUID;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iNameCheckFlag;
}

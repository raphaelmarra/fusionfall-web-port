using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 76)]
public struct sP_CL2LS_REQ_CHANGE_CHAR_NAME
{
	[MarshalAs(UnmanagedType.I8)]
	public long iPCUID;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iSlotNum;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iGender;

	[MarshalAs(UnmanagedType.I4)]
	public int iFNCode;

	[MarshalAs(UnmanagedType.I4)]
	public int iLNCode;

	[MarshalAs(UnmanagedType.I4)]
	public int iMNCode;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
	public string szFirstName;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
	public string szLastName;
}

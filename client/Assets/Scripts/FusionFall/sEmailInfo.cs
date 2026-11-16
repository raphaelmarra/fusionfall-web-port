using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 204)]
public struct sEmailInfo
{
	[MarshalAs(UnmanagedType.I8)]
	public long iEmailIndex;

	[MarshalAs(UnmanagedType.I8)]
	public long iFromPCUID;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
	public string szFirstName;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
	public string szLastName;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
	public string szSubject;

	[MarshalAs(UnmanagedType.I4)]
	public int iReadFlag;

	[MarshalAs(UnmanagedType.Struct)]
	public sSYSTEMTIME SendTime;

	[MarshalAs(UnmanagedType.Struct)]
	public sSYSTEMTIME DeleteTime;

	[MarshalAs(UnmanagedType.I4)]
	public int iItemCandyFlag;
}

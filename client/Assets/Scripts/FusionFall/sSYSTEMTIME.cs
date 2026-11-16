using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 32)]
public struct sSYSTEMTIME
{
	[MarshalAs(UnmanagedType.I4)]
	public int wYear;

	[MarshalAs(UnmanagedType.I4)]
	public int wMonth;

	[MarshalAs(UnmanagedType.I4)]
	public int wDayOfWeek;

	[MarshalAs(UnmanagedType.I4)]
	public int wDay;

	[MarshalAs(UnmanagedType.I4)]
	public int wHour;

	[MarshalAs(UnmanagedType.I4)]
	public int wMinute;

	[MarshalAs(UnmanagedType.I4)]
	public int wSecond;

	[MarshalAs(UnmanagedType.I4)]
	public int wMilliseconds;
}

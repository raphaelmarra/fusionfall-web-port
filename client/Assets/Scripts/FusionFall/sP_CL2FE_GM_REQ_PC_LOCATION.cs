using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 72)]
public struct sP_CL2FE_GM_REQ_PC_LOCATION
{
	[MarshalAs(UnmanagedType.I4)]
	public int eTargetSearchBy;

	[MarshalAs(UnmanagedType.I4)]
	public int iTargetPC_ID;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 10)]
	public string szTargetPC_FirstName;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 18)]
	public string szTargetPC_LastName;

	[MarshalAs(UnmanagedType.I8)]
	public long iTargetPC_UID;
}

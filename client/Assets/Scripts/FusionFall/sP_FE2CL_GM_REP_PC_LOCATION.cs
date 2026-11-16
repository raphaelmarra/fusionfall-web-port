using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 96)]
public struct sP_FE2CL_GM_REP_PC_LOCATION
{
	[MarshalAs(UnmanagedType.I8)]
	public long iTargetPC_UID;

	[MarshalAs(UnmanagedType.I4)]
	public int iTargetPC_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iShardID;

	[MarshalAs(UnmanagedType.I4)]
	public int iMapType;

	[MarshalAs(UnmanagedType.I4)]
	public int iMapID;

	[MarshalAs(UnmanagedType.I4)]
	public int iMapNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iX;

	[MarshalAs(UnmanagedType.I4)]
	public int iY;

	[MarshalAs(UnmanagedType.I4)]
	public int iZ;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 10)]
	public string szTargetPC_FirstName;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 18)]
	public string szTargetPC_LastName;
}

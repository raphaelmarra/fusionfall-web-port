using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 172)]
public struct sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT
{
	[MarshalAs(UnmanagedType.I4)]
	public int iPC_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int eTargetPCSearchBy;

	[MarshalAs(UnmanagedType.I4)]
	public int iTargetPC_ID;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 10)]
	public string szTargetPC_FirstName;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 18)]
	public string szTargetPC_LastName;

	[MarshalAs(UnmanagedType.I8)]
	public long iTargetPC_UID;

	[MarshalAs(UnmanagedType.I4)]
	public int eTeleportType;

	[MarshalAs(UnmanagedType.I4)]
	public int iToMapType;

	[MarshalAs(UnmanagedType.I4)]
	public int iToMap;

	[MarshalAs(UnmanagedType.I4)]
	public int iToX;

	[MarshalAs(UnmanagedType.I4)]
	public int iToY;

	[MarshalAs(UnmanagedType.I4)]
	public int iToZ;

	[MarshalAs(UnmanagedType.I4)]
	public int eGoalPCSearchBy;

	[MarshalAs(UnmanagedType.I4)]
	public int iGoalPC_ID;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 10)]
	public string szGoalPC_FirstName;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 18)]
	public string szGoalPC_LastName;

	[MarshalAs(UnmanagedType.I8)]
	public long iGoalPC_UID;
}

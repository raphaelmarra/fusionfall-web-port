using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 12)]
public struct sP_CL2FE_REQ_REGIST_TRANSPORTATION_LOCATION
{
	[MarshalAs(UnmanagedType.I4)]
	public int eTT;

	[MarshalAs(UnmanagedType.I4)]
	public int iNPC_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iLocationID;
}

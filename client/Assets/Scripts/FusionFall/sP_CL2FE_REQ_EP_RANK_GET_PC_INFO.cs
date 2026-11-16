using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 56)]
public struct sP_CL2FE_REQ_EP_RANK_GET_PC_INFO
{
	[MarshalAs(UnmanagedType.I4)]
	public int iEP_ID;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
	public string szFirstName;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
	public string szLastName;
}

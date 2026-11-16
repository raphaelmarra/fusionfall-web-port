using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 2700)]
public struct sP_FE2CL_REP_PC_ENTER_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iID;

	[MarshalAs(UnmanagedType.Struct)]
	public sPCLoadData2CL PCLoadData2CL;

	[MarshalAs(UnmanagedType.U8)]
	public ulong uiSvrTime;
}

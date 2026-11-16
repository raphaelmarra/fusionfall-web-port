using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 4)]
public struct sP_CL2FE_REQ_PC_MISSION_COMPLETE
{
	[MarshalAs(UnmanagedType.I4)]
	public int iMissionNum;
}

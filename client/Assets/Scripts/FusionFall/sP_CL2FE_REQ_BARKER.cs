using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_CL2FE_REQ_BARKER
{
	[MarshalAs(UnmanagedType.I4)]
	public int iMissionTaskID;

	[MarshalAs(UnmanagedType.I4)]
	public int iNPC_ID;
}

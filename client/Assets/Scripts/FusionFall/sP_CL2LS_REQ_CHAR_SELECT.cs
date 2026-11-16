using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_CL2LS_REQ_CHAR_SELECT
{
	[MarshalAs(UnmanagedType.I8)]
	public long iPC_UID;
}

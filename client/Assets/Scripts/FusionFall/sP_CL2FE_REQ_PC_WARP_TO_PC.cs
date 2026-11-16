using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 8)]
public struct sP_CL2FE_REQ_PC_WARP_TO_PC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iPC_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iPCUID;
}

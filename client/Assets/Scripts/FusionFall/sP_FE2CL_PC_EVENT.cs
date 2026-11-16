using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 20)]
public struct sP_FE2CL_PC_EVENT
{
	[MarshalAs(UnmanagedType.I4)]
	public int iPC_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iEventID;

	[MarshalAs(UnmanagedType.I4)]
	public int iEventValue1;

	[MarshalAs(UnmanagedType.I4)]
	public int iEventValue2;

	[MarshalAs(UnmanagedType.I4)]
	public int iEventValue3;
}

using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sP_CL2FE_REQ_PC_TASK_END
{
	[MarshalAs(UnmanagedType.I4)]
	public int iTaskNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iNPC_ID;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iBox1Choice;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iBox2Choice;

	[MarshalAs(UnmanagedType.I4)]
	public int iEscortNPC_ID;
}

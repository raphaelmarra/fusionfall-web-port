using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 20)]
public struct sP_CL2FE_REQ_NANO_SKILL_USE
{
	[MarshalAs(UnmanagedType.I1)]
	public sbyte iBulletID;

	[MarshalAs(UnmanagedType.I4)]
	public int iArg1;

	[MarshalAs(UnmanagedType.I4)]
	public int iArg2;

	[MarshalAs(UnmanagedType.I4)]
	public int iArg3;

	[MarshalAs(UnmanagedType.I4)]
	public int iTargetCnt;
}

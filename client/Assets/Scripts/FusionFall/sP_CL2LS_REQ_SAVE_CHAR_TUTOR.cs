using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 12)]
public struct sP_CL2LS_REQ_SAVE_CHAR_TUTOR
{
	[MarshalAs(UnmanagedType.I8)]
	public long iPC_UID;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iTutorialFlag;
}

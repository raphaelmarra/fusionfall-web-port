using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 16)]
public struct sNanoTuneNeedItemInfo2CL
{
	[MarshalAs(UnmanagedType.I4)]
	public int iSlotNum;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemBase ItemBase;
}

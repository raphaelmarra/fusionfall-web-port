using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 20)]
public struct sItemReward
{
	[MarshalAs(UnmanagedType.Struct)]
	public sItemBase sItem;

	[MarshalAs(UnmanagedType.I4)]
	public int eIL;

	[MarshalAs(UnmanagedType.I4)]
	public int iSlotNum;
}

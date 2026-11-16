using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 52)]
public struct sRunningQuest
{
	[MarshalAs(UnmanagedType.I4)]
	public int m_aCurrTaskID;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
	public int[] m_aKillNPCID;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
	public int[] m_aKillNPCCount;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
	public int[] m_aNeededItemID;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
	public int[] m_aNeededItemCount;
}

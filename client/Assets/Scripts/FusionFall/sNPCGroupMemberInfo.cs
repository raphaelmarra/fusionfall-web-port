using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 32)]
public struct sNPCGroupMemberInfo
{
	[MarshalAs(UnmanagedType.I4)]
	public int iNPC_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iNPC_Type;

	[MarshalAs(UnmanagedType.I4)]
	public int iHP;

	[MarshalAs(UnmanagedType.I4)]
	public int iMapType;

	[MarshalAs(UnmanagedType.I4)]
	public int iMapNum;

	[MarshalAs(UnmanagedType.I4)]
	public int iX;

	[MarshalAs(UnmanagedType.I4)]
	public int iY;

	[MarshalAs(UnmanagedType.I4)]
	public int iZ;
}

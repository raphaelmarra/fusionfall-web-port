using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 100)]
public struct sP_CL2LS_REQ_CHAR_CREATE
{
	[MarshalAs(UnmanagedType.Struct)]
	public sPCStyle PCStyle;

	[MarshalAs(UnmanagedType.Struct)]
	public sOnItem sOn_Item;

	[MarshalAs(UnmanagedType.Struct)]
	public sOnItem_Index sOn_Item_Index;
}

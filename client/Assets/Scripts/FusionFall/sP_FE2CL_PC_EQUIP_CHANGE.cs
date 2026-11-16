using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 20)]
public struct sP_FE2CL_PC_EQUIP_CHANGE
{
	[MarshalAs(UnmanagedType.I4)]
	public int iPC_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iEquipSlotNum;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemBase EquipSlotItem;
}

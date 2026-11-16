using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 20)]
public struct sP_CL2FE_REQ_PC_ITEM_ENCHANT
{
	[MarshalAs(UnmanagedType.I4)]
	public int iEnchantItemSlot;

	[MarshalAs(UnmanagedType.I4)]
	public int iWeaponMaterialItemSlot;

	[MarshalAs(UnmanagedType.I4)]
	public int iDefenceMaterialItemSlot;

	[MarshalAs(UnmanagedType.I4)]
	public int iCashItemSlot1;

	[MarshalAs(UnmanagedType.I4)]
	public int iCashItemSlot2;
}

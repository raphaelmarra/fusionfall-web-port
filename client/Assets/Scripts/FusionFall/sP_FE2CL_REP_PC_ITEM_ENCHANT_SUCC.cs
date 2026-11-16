using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 64)]
public struct sP_FE2CL_REP_PC_ITEM_ENCHANT_SUCC
{
	[MarshalAs(UnmanagedType.I4)]
	public int iEnchantItemSlot;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemBase sEnchantItem;

	[MarshalAs(UnmanagedType.I4)]
	public int iWeaponMaterialItemSlot;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemBase sWeaponMaterialItem;

	[MarshalAs(UnmanagedType.I4)]
	public int iDefenceMaterialItemSlot;

	[MarshalAs(UnmanagedType.Struct)]
	public sItemBase sDefenceMaterialItem;

	[MarshalAs(UnmanagedType.I4)]
	public int iCashItemSlot1;

	[MarshalAs(UnmanagedType.I4)]
	public int iCashItemSlot2;

	[MarshalAs(UnmanagedType.I4)]
	public int iCandy;

	[MarshalAs(UnmanagedType.I4)]
	public int iSuccessFlag;
}

using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 24)]
public struct sP_FE2CL_REP_PC_ITEM_ENCHANT_FAIL
{
	[MarshalAs(UnmanagedType.I4)]
	public int iErrorCode;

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

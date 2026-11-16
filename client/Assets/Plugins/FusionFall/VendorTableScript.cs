using System;

[Serializable]
public class VendorTableScript : BaseTableObject
{
	public VendorItemElement[] m_pItemData;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		return m_pItemData[iIndex];
	}
}

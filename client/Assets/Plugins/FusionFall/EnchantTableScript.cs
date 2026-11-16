using System;

[Serializable]
public class EnchantTableScript : BaseTableObject
{
	public EnchantElement[] m_pEnchantData;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		return m_pEnchantData[iIndex];
	}
}

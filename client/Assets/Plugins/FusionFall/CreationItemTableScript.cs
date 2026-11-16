using System;

[Serializable]
public class CreationItemTableScript : BaseTableObject
{
	public CreationItemElement[] m_pCreationItemData;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		return m_pCreationItemData[iIndex];
	}
}

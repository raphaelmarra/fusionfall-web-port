using System;

[Serializable]
public class XComTableScript : BaseTableObject
{
	public XComElement[] m_pXComData;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		return m_pXComData[iIndex];
	}
}

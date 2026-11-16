using System;

[Serializable]
public class CombiningTableScript : BaseTableObject
{
	public CombiningElement[] m_pCombiningData;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		return m_pCombiningData[iIndex];
	}
}

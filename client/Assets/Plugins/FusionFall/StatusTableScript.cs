using System;

[Serializable]
public class StatusTableScript : BaseTableObject
{
	public StatusElement[] m_pConditionData;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		return m_pConditionData[iIndex];
	}
}

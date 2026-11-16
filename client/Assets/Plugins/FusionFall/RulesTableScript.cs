using System;

[Serializable]
public class RulesTableScript : BaseTableObject
{
	public enum Size
	{
		StringArraySize = 7,
		ImageArraySize = 4
	}

	public enum Type
	{
		Data,
		String
	}

	public RulesTableElement[] m_pRulesData;

	public StringTableElement[] m_pRulesString;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		return iTable switch
		{
			0 => (BaseTableElement)m_pRulesData[iIndex], 
			1 => m_pRulesString[iIndex], 
			_ => null, 
		};
	}
}

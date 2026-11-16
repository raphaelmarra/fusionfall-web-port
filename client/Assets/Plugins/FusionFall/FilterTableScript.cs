using System;

[Serializable]
public class FilterTableScript : BaseTableObject
{
	public enum Type
	{
		WhiteData,
		BlackData,
		NameData
	}

	public FilterElement[] m_pWhiteFilterData;

	public FilterElement[] m_pBlackFilterData;

	public FilterElement[] m_pNameFilterData;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		return iTable switch
		{
			0 => (BaseTableElement)m_pWhiteFilterData[iIndex], 
			1 => m_pBlackFilterData[iIndex], 
			2 => m_pNameFilterData[iIndex], 
			_ => null, 
		};
	}
}

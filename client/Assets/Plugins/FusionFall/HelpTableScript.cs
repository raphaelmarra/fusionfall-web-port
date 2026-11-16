using System;

[Serializable]
public class HelpTableScript : BaseTableObject
{
	public enum Type
	{
		Data,
		PageData,
		PageDescData,
		PageString,
		String
	}

	public HelpTableElement[] m_pHelpData;

	public HelpPageTableElement[] m_pHelpPageData;

	public HelpPageDescTableElement[] m_pHelpPageDescData;

	public StringTableElement[] m_pHelpPageString;

	public StringTableElement[] m_pHelpString;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		return iTable switch
		{
			0 => (BaseTableElement)m_pHelpData[iIndex], 
			4 => m_pHelpString[iIndex], 
			1 => m_pHelpPageData[iIndex], 
			2 => m_pHelpPageDescData[iIndex], 
			3 => m_pHelpPageString[iIndex], 
			_ => null, 
		};
	}
}

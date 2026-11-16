using System;

[Serializable]
public class FirstUseTableScript : BaseTableObject
{
	public enum Type
	{
		Data,
		String
	}

	public FirstUseTableElement[] m_pFirstUseData;

	public StringTableElement[] m_pFirstUseString;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		return iTable switch
		{
			0 => (BaseTableElement)m_pFirstUseData[iIndex], 
			1 => m_pFirstUseString[iIndex], 
			_ => null, 
		};
	}
}

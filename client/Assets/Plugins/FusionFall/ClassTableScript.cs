using System;

[Serializable]
public class ClassTableScript : BaseTableObject
{
	public enum Type
	{
		ClassTypeData,
		ClassWpnTypeData,
		ClassString,
		ClassIconData
	}

	public ClassTypeElement[] m_pClassTypeData;

	public ClassWpnTypeElement[] m_pClassWpnTypeData;

	public StringTableElement[] m_pClassString;

	public IconElement[] m_pClassIconData;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		return iTable switch
		{
			0 => (BaseTableElement)m_pClassTypeData[iIndex], 
			1 => m_pClassWpnTypeData[iIndex], 
			2 => m_pClassString[iIndex], 
			3 => m_pClassIconData[iIndex], 
			_ => null, 
		};
	}
}

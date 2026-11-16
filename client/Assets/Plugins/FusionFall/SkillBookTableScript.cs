using System;

[Serializable]
public class SkillBookTableScript : BaseTableObject
{
	public enum Type
	{
		SkillBookData,
		SkillBookDataString,
		SkillBookDataIconData
	}

	public SkilBookItemElement[] m_pSkillBookElement;

	public StringTableElement[] m_pSkillBookString;

	public IconElement[] m_pSkillBookIconData;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		return iTable switch
		{
			0 => (BaseTableElement)m_pSkillBookElement[iIndex], 
			1 => m_pSkillBookString[iIndex], 
			2 => m_pSkillBookIconData[iIndex], 
			_ => null, 
		};
	}
}

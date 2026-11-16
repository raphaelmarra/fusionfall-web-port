using System;
using UnityEngine;

[Serializable]
public class SkillTableScript : BaseTableObject
{
	public enum Type
	{
		Data,
		Buff,
		Icon,
		String
	}

	public SkillElement[] m_pSkillData;

	public SkillBuffElement[] m_pSkillBuffData;

	public IconElement[] m_pSkillIconData;

	public StringTableElement[] m_pSkillStringData;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		switch (iTable)
		{
		case 0:
			return m_pSkillData[iIndex];
		case 1:
			return m_pSkillBuffData[iIndex];
		case 2:
			return m_pSkillIconData[iIndex];
		case 3:
			return m_pSkillStringData[iIndex];
		default:
			Debug.Log("cannot find table data [SkillTableScript : " + iTable + "]");
			return null;
		}
	}
}

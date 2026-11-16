using System;

[Serializable]
public class ClassSkillTableScript : BaseTableObject
{
	public enum Type
	{
		ClassSkillCharging,
		ClassSkillManager,
		ClassSkillTypeData,
		ClassSkillString,
		ClassSkillBuff,
		ClassCondition,
		ClassSkillIconData,
		ClassSkillSound
	}

	public ClassSkillChargingElement[] m_pClassSkillChargingElement;

	public ClassSkillManagerElement[] m_pSkillManagerData;

	public ClassSkilElement[] m_pSkillData;

	public ClassSkillBuffElement[] m_pSkillBuffElement;

	public ClassSkillString[] m_pSkillString;

	public ClassSkillConditionElement[] m_pClassSkillCondition;

	public IconElement[] m_pSkillIconData;

	public SoundElement[] m_pSkillSound;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		return iTable switch
		{
			0 => (BaseTableElement)m_pClassSkillChargingElement[iIndex], 
			1 => m_pSkillManagerData[iIndex], 
			2 => m_pSkillData[iIndex], 
			3 => m_pSkillString[iIndex], 
			4 => m_pSkillBuffElement[iIndex], 
			5 => m_pClassSkillCondition[iIndex], 
			6 => m_pSkillIconData[iIndex], 
			7 => m_pSkillSound[iIndex], 
			_ => null, 
		};
	}
}

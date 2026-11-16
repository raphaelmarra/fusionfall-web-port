using System;

[Serializable]
public class SkillElement : BaseTableElement
{
	public int m_iSkillNumber;

	public int m_iSkillType;

	public int m_iEffectTarget;

	public int m_iEffectType;

	public int m_iTargetType;

	public int m_iValueA_Type;

	public int[] m_iValueA = new int[4];

	public int m_iValueB_Type;

	public int[] m_iValueB = new int[4];

	public int m_iValueC_Type;

	public int[] m_iValueC = new int[4];

	public int m_iEffectRange;

	public int m_iEffectAngle;

	public int m_iEffectArea;

	public int m_iCoolTime;

	public int m_iTargetNumber;

	public int m_iBatteryDrainType;

	public int[] m_iBatteryDrainUse = new int[4];

	public int m_iInitialTime;

	public int m_iDeleverTime;

	public int m_iDelayTime;

	public int[] m_iDurationTime = new int[4];

	public int m_iDBType;

	public int m_iIcon;

	public int m_iEffect;

	public int m_iTargetEffect;

	public int m_iBuffEffect;

	public int m_iSound;

	public int m_iCoolType;
}

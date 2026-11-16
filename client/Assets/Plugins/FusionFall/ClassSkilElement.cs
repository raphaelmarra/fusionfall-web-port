using System;

[Serializable]
public class ClassSkilElement : BaseTableElement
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

	public int m_iClassType;

	public int m_iClassNum;

	public int m_iWpnType;

	public int m_iDisCharging;

	public int m_iPlusCharging;

	public int m_iMoveType;

	public int m_iMoveSpeed;

	public int m_iJumpPower;

	public int m_iSkillLevel;

	public int m_iAnimationTime;
}

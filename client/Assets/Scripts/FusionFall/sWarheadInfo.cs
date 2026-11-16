using UnityEngine;

public class sWarheadInfo
{
	public enum CrashType
	{
		Npc,
		OtherPc,
		PcOtherPc
	}

	public int iSkillID;

	public int iID;

	public int iType;

	public int iCrashType;

	public bool bUpdate;

	public bool bOther;

	public bool bWpnBoost;

	public Vector3 kStartPos;

	public Vector3 kToPos;

	public Vector3 kBound;
}

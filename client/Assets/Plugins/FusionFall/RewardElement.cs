using System;

[Serializable]
public class RewardElement : BaseTableElement
{
	public int m_iMissionRewardID;

	public int[] m_iMissionRewarItemType = new int[4];

	public int[] m_iMissionRewardItemID = new int[4];

	public int m_iBox1Choice;

	public int[] m_iMissionRewardItemType2 = new int[4];

	public int[] m_iMissionRewardItemID2 = new int[4];

	public int m_iBox2Choice;

	public int m_iCash;

	public int m_iFusionMatter;
}

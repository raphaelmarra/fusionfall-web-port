using System;

[Serializable]
public class GuideElement : BaseTableElement
{
	public int m_iNameIndex;

	public int[] m_iQuest = new int[36];

	public int m_iSelect;

	public int m_iLoginNomail;

	public int m_iLoginMail;

	public int m_iLevelUp;
}

using System;

[Serializable]
public class AnimationElement : BaseTableElement
{
	public int m_iAniState;

	public string m_szSequenceName;

	public string m_szNextMotion;

	public int m_iEndOfSequence;
}

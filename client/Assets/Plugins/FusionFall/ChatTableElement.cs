using System;

[Serializable]
public class ChatTableElement : BaseTableElement
{
	public int m_iItemStringIndex;

	public int m_iItemConditionNum;

	public int m_iItemConditionNum2;

	public int[] m_iNextItem = new int[30];
}

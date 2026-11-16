using System;

[Serializable]
public class MessageTableScript : BaseTableObject
{
	public MessageElement[] m_pMessageData;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		return m_pMessageData[iIndex];
	}
}

using System;
using UnityEngine;

[Serializable]
public class ChatTableScript : BaseTableObject
{
	public enum Type
	{
		First,
		Second,
		Third,
		String,
		MenuChat,
		MenuChatClass,
		MenuChatEmote,
		Max
	}

	public ChatTableElement[] m_pFirstChatData;

	public ChatTableElement[] m_pSecondChatData;

	public ChatTableElement[] m_pThirdChatData;

	public MeshNameElement[] m_pChatStringData;

	public MenuChatTableElement[] m_pMenuChatData;

	public MenuChatClassElement[] m_pMenuChatClassData;

	public MenuChatEmoteElement[] m_pMenuChatEmoteData;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		switch (iTable)
		{
		case 0:
			return m_pFirstChatData[iIndex];
		case 1:
			return m_pSecondChatData[iIndex];
		case 2:
			return m_pThirdChatData[iIndex];
		case 3:
			return m_pChatStringData[iIndex];
		case 4:
			return m_pMenuChatData[iIndex];
		case 5:
			return m_pMenuChatClassData[iIndex];
		case 6:
			return m_pMenuChatEmoteData[iIndex];
		default:
			Debug.Log("cannot find table data [ChatTableScript : " + iTable + "]");
			return null;
		}
	}
}

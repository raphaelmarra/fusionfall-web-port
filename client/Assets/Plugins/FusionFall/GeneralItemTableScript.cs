using System;
using UnityEngine;

[Serializable]
public class GeneralItemTableScript : BaseTableObject
{
	public enum Type
	{
		Data,
		String,
		Icon,
		Max
	}

	public GeneralItemElement[] m_pItemData;

	public StringTableElement[] m_pItemStringData;

	public IconElement[] m_pItemIconData;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		switch (iTable)
		{
		case 0:
			return m_pItemData[iIndex];
		case 1:
			return m_pItemStringData[iIndex];
		case 2:
			return m_pItemIconData[iIndex];
		default:
			Debug.Log("cannot find table data [GeneralItemTableScript : " + iTable + "]");
			return null;
		}
	}
}

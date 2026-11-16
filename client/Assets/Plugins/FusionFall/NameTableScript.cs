using System;
using UnityEngine;

[Serializable]
public class NameTableScript : BaseTableObject
{
	public enum Type
	{
		First,
		Middle,
		Last,
		Max
	}

	public NameStringElement[] m_pFirstName;

	public NameStringElement[] m_pMiddleName;

	public NameStringElement[] m_pLastName;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		switch (iTable)
		{
		case 0:
			return m_pFirstName[iIndex];
		case 1:
			return m_pMiddleName[iIndex];
		case 2:
			return m_pLastName[iIndex];
		default:
			Debug.Log("cannot find table data [NameTableScript : " + iTable + "]");
			return null;
		}
	}
}

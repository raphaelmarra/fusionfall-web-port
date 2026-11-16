using System;
using UnityEngine;

[Serializable]
public class GuideTableScript : BaseTableObject
{
	public enum Type
	{
		Data,
		String
	}

	public GuideElement[] m_pGuideData;

	public GuideStringElement[] m_pGuideStringData;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		switch (iTable)
		{
		case 0:
			return m_pGuideData[iIndex];
		case 1:
			return m_pGuideStringData[iIndex];
		default:
			Debug.Log("cannot find table data [GuideTableScript : " + iTable + "]");
			return null;
		}
	}
}

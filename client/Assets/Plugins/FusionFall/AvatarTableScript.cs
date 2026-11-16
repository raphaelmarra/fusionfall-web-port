using System;
using UnityEngine;

[Serializable]
public class AvatarTableScript : BaseTableObject
{
	public enum Type
	{
		Status,
		Grow,
		Max
	}

	public AvatarElement[] m_pAvatarData;

	public AvatarGrowElement[] m_pAvatarGrowData;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		switch (iTable)
		{
		case 0:
			return m_pAvatarData[iIndex];
		case 1:
			return m_pAvatarGrowData[iIndex];
		default:
			Debug.Log("cannot find table data [AvatarTableScript : " + iTable + "]");
			return null;
		}
	}
}

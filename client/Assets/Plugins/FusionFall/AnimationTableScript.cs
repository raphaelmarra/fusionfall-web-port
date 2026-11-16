using System;
using UnityEngine;

[Serializable]
public class AnimationTableScript : BaseTableObject
{
	public enum Type
	{
		Avatar,
		Npc,
		Nano,
		Max
	}

	public AnimationElement[] m_pAvatarData;

	public AnimationElement[] m_pNpcData;

	public AnimationElement[] m_pNanoData;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		switch (iTable)
		{
		case 0:
			return m_pAvatarData[iIndex];
		case 1:
			return m_pNpcData[iIndex];
		case 2:
			return m_pNanoData[iIndex];
		default:
			Debug.Log("cannot find table data [AnimationTableScript : " + iTable + "]");
			return null;
		}
	}
}

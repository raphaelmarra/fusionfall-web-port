using System;
using UnityEngine;

[Serializable]
public class EmoteTableScript : BaseTableObject
{
	public enum Type
	{
		Animation,
		Texture,
		Max
	}

	public EmoteAnimationElement[] m_pEmoteAnimationData;

	public MeshNameElement[] m_pEmoteTextureData;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		switch (iTable)
		{
		case 0:
			return m_pEmoteAnimationData[iIndex];
		case 1:
			return m_pEmoteTextureData[iIndex];
		default:
			Debug.Log("cannot find table data [EmoteTableScript : " + iTable + "]");
			return null;
		}
	}
}

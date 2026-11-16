using System;
using UnityEngine;

[Serializable]
public class ShinyTableScript : BaseTableObject
{
	public enum Type
	{
		Data,
		String,
		Mesh
	}

	public ShinyElement[] m_pShinyData;

	public StringTableElement[] m_pShinyStringData;

	public MeshNameElement[] m_pShinyMeshData;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		switch (iTable)
		{
		case 0:
			return m_pShinyData[iIndex];
		case 1:
			return m_pShinyStringData[iIndex];
		case 2:
			return m_pShinyMeshData[iIndex];
		default:
			Debug.Log("cannot find table data [ShinyTableScript : " + iTable + "]");
			return null;
		}
	}
}

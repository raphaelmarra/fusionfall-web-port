using System;
using UnityEngine;

[Serializable]
public class NpcTableScript : BaseTableObject
{
	public enum Type
	{
		Data,
		String,
		Mesh,
		Icon,
		Barker,
		Group,
		Service,
		Max
	}

	public NpcTableElement[] m_pNpcData;

	public StringTableElement[] m_pNpcStringData;

	public StringTableElement[] m_pNpcBarkerData;

	public MeshNameElement[] m_pNpcMeshData;

	public IconElement[] m_pNpcIconData;

	public NpcGroupTableElement[] m_pNpcGroupData;

	public ServiceString[] m_pNpcServiceData;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		switch (iTable)
		{
		case 0:
			if (m_pNpcData.Length > iIndex)
			{
				return m_pNpcData[iIndex];
			}
			break;
		case 1:
			if (m_pNpcStringData.Length > iIndex)
			{
				return m_pNpcStringData[iIndex];
			}
			break;
		case 2:
			if (m_pNpcMeshData.Length > iIndex)
			{
				return m_pNpcMeshData[iIndex];
			}
			break;
		case 3:
			if (m_pNpcIconData.Length > iIndex)
			{
				return m_pNpcIconData[iIndex];
			}
			break;
		case 4:
			if (m_pNpcBarkerData.Length > iIndex)
			{
				return m_pNpcBarkerData[iIndex];
			}
			break;
		case 5:
			if (m_pNpcGroupData.Length > iIndex)
			{
				return m_pNpcGroupData[iIndex];
			}
			break;
		case 6:
			if (m_pNpcServiceData.Length > iIndex)
			{
				return m_pNpcServiceData[iIndex];
			}
			break;
		}
		Debug.Log("cannot find table data [NpcTableScript : " + iTable + "]");
		return null;
	}
}

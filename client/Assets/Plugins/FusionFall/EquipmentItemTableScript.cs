using System;
using UnityEngine;

[Serializable]
public class EquipmentItemTableScript : BaseTableObject
{
	public enum Type
	{
		Data,
		String,
		Icon,
		Mesh,
		Sound,
		Max
	}

	public ItemElement[] m_pItemData;

	public StringTableElement[] m_pItemStringData;

	public IconElement[] m_pItemIconData;

	public MeshNameElement[] m_pItemMeshData;

	public SoundElement[] m_pItemSoundData;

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
		case 3:
			return m_pItemMeshData[iIndex];
		case 4:
			return m_pItemSoundData[iIndex];
		default:
			Debug.Log("cannot find table data [EquipmentItemTableScript : " + iTable + "]");
			return null;
		}
	}
}

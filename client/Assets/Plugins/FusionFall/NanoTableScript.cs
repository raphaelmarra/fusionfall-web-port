using System;
using UnityEngine;

[Serializable]
public class NanoTableScript : BaseTableObject
{
	public enum Type
	{
		Data,
		String,
		Mesh,
		Icon,
		Tune,
		TuneString,
		TuneIcon,
		Max
	}

	public NanoElement[] m_pNanoData;

	public StringTableElement[] m_pNanoStringData;

	public MeshNameElement[] m_pNanoMeshData;

	public IconElement[] m_pNanoIconData;

	public NanoTuneElement[] m_pNanoTuneData;

	public StringTableElement[] m_pNanoTuneStringData;

	public IconElement[] m_pNanoTuneIconData;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		switch (iTable)
		{
		case 0:
			return m_pNanoData[iIndex];
		case 1:
			return m_pNanoStringData[iIndex];
		case 2:
			return m_pNanoMeshData[iIndex];
		case 3:
			return m_pNanoIconData[iIndex];
		case 4:
			return m_pNanoTuneData[iIndex];
		case 5:
			return m_pNanoTuneStringData[iIndex];
		case 6:
			return m_pNanoTuneIconData[iIndex];
		default:
			Debug.Log("cannot find table data [NanoTableScript : " + iTable + "]");
			return null;
		}
	}
}

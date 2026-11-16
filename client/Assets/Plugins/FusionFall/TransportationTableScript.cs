using System;
using UnityEngine;

[Serializable]
public class TransportationTableScript : BaseTableObject
{
	public enum Type
	{
		Data,
		Mesh,
		Warp,
		WarpString,
		Broomstick,
		BroomstickString,
		TransIcon,
		Max
	}

	public MeshNameElement[] m_pTransportationMeshData;

	public TransportationElement[] m_pTransportationData;

	public TransportLocationElement[] m_pTransportationWarpLocation;

	public TransportationStringElement[] m_pTransportationWarpString;

	public TransportLocationElement[] m_pBroomstickLocation;

	public TransportationStringElement[] m_pBroomstickString;

	public IconElement[] m_pTransIcon;

	public override BaseTableElement GetAt(int iTable, int iIndex)
	{
		switch (iTable)
		{
		case 0:
			return m_pTransportationData[iIndex];
		case 1:
			return m_pTransportationMeshData[iIndex];
		case 2:
			return m_pTransportationWarpLocation[iIndex];
		case 3:
			return m_pTransportationWarpString[iIndex];
		case 4:
			return m_pBroomstickLocation[iIndex];
		case 5:
			return m_pBroomstickString[iIndex];
		case 6:
			return m_pTransIcon[iIndex];
		default:
			Debug.Log("cannot find table data [TransportationTableScript : " + iTable + "]");
			return null;
		}
	}
}

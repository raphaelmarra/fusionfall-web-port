using System.Collections;

public class OCInventorySlot
{
	protected OCSlotEntity[,] m_Slot = new OCSlotEntity[1, 50];

	protected int iNextPos;

	public int NextPos
	{
		get
		{
			return iNextPos;
		}
		set
		{
			iNextPos = value;
		}
	}

	public OCSlotEntity GetEntity(int iRow, int iColum)
	{
		return m_Slot[iRow, iColum];
	}

	public OCSlotEntity[] GetEntityArray(int iRow)
	{
		OCSlotEntity[] array = new OCSlotEntity[50];
		int num = 0;
		for (num = 0; num < 50; num++)
		{
			array[num] = m_Slot[iRow, num];
		}
		return array;
	}

	public int SetEntity(int iRow, int iColum, sItemBase itemBase)
	{
		if (itemBase.iType == 7 && itemBase.iOpt == 0)
		{
			m_Slot[iRow, iColum] = null;
		}
		if (itemBase.iID == 0)
		{
			m_Slot[iRow, iColum] = null;
			return 1;
		}
		m_Slot[iRow, iColum] = new OCSlotEntity();
		m_Slot[iRow, iColum].SlotType = 1;
		m_Slot[iRow, iColum].SetSlotPos(iRow, iColum);
		return m_Slot[iRow, iColum].SetItemBase(itemBase);
	}

	public int SetEntityArray(int iRow, int iSize, sItemBase[] aInven)
	{
		for (int i = 0; i < iSize; i++)
		{
			if (SetEntity(iRow, i, aInven[i]) > 0)
			{
				m_Slot[iRow, i] = null;
			}
		}
		return 0;
	}

	public int GetEmptySlotNums(int iRow, ArrayList list)
	{
		int num = 0;
		for (int i = 0; i < 50; i++)
		{
			if (m_Slot[iRow, i] == null)
			{
				num++;
				list.Add(i);
			}
		}
		return num;
	}

	public int GetEmptySlot(int iRow)
	{
		for (int i = 0; i < 50; i++)
		{
			if (m_Slot[iRow, i] == null)
			{
				return i;
			}
		}
		return -1;
	}

	public int GetSearchItem(int iRow, int iItemTableNum, int iItemType)
	{
		iNextPos = -1;
		for (int i = 0; i < 50; i++)
		{
			if (m_Slot[iRow, i] != null && m_Slot[iRow, i].Item.iItemTableID == iItemTableNum && m_Slot[iRow, i].Item.iItemType == iItemType)
			{
				iNextPos = i;
				return iNextPos;
			}
		}
		return iNextPos;
	}

	public int GetSearchItemNext(int iRow, int iItemTableNum, int iItemType)
	{
		for (int i = iNextPos + 1; i < 50; i++)
		{
			if (m_Slot[iRow, i] != null && m_Slot[iRow, i].Item.iItemTableID == iItemTableNum && m_Slot[iRow, i].Item.iItemType == iItemType)
			{
				iNextPos = i;
				return iNextPos;
			}
		}
		return -1;
	}
}

using System.Collections;

public class OCBankSlot
{
	protected OCSlotEntity[,] m_Slot = new OCSlotEntity[1, 119];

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
		OCSlotEntity[] array = new OCSlotEntity[119];
		int num = 0;
		for (num = 0; num < 119; num++)
		{
			array[num] = m_Slot[iRow, num];
		}
		return array;
	}

	public int SetEntity(int iRow, int iColum, sItemBase itemBase)
	{
		Logger.Log("bank SetEntity");
		if (itemBase.iType == 119 && itemBase.iOpt == 0)
		{
			m_Slot[iRow, iColum] = null;
			return 1;
		}
		if (itemBase.iID == 0)
		{
			m_Slot[iRow, iColum] = null;
			return 1;
		}
		m_Slot[iRow, iColum] = new OCSlotEntity();
		m_Slot[iRow, iColum].SlotType = 3;
		m_Slot[iRow, iColum].SetSlotPos(iRow, iColum);
		return m_Slot[iRow, iColum].SetItemBase(itemBase);
	}

	public int SetEntityArray(int iRow, int iSize, sItemBase[] aBank)
	{
		for (int i = 0; i < iSize; i++)
		{
			if (SetEntity(iRow, i, aBank[i]) > 0)
			{
				m_Slot[iRow, i] = null;
			}
		}
		return 0;
	}

	public int GetEmptySlotNums(int iRow, ArrayList list)
	{
		int num = 0;
		for (int i = 0; i < 119; i++)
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
		for (int i = 0; i < 119; i++)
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
		for (int i = 0; i < 119; i++)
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
		for (int i = iNextPos + 1; i < 119; i++)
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

using System.Collections;

public class OCNanoSlot
{
	protected OCSlotEntity[,] m_Slot = new OCSlotEntity[1, 50];

	protected sNano[,] m_Nano = new sNano[1, 50];

	protected int iNextPos;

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

	public int SetEntity(int iRow, int iColum, sNano nanoBase, int iCondition)
	{
		sItemBase itemBase = new sItemBase
		{
			iID = nanoBase.iID,
			iOpt = nanoBase.iSkillID,
			iType = 19
		};
		if (itemBase.iID == 0)
		{
			m_Slot[iRow, iColum] = null;
			return 1;
		}
		m_Slot[iRow, iColum] = new OCSlotEntity();
		m_Slot[iRow, iColum].SlotType = 5;
		m_Nano[iRow, iColum + 1] = nanoBase;
		m_Slot[iRow, iColum].SetSlotPos(iRow, iColum);
		return m_Slot[iRow, iColum].SetItemBase(itemBase, iCondition);
	}

	public int SetEntityArray(int iRow, int iSize, sNano[] aNanoBank)
	{
		for (int i = 0; i < iSize; i++)
		{
			if (SetEntity(iRow, i, aNanoBank[i + 1], 0) > 0)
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

	public int GetSearchItem(int iRow, int iItemTableNum)
	{
		iNextPos = -1;
		for (int i = 0; i < 50; i++)
		{
			if (m_Slot[iRow, i] != null && m_Slot[iRow, i].Item.iItemTableID == iItemTableNum)
			{
				iNextPos = i;
				return iNextPos;
			}
		}
		return iNextPos;
	}
}

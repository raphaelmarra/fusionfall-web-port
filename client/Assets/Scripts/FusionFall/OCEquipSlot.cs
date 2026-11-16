public class OCEquipSlot
{
	private OCSlotEntity[] ItemSlot = new OCSlotEntity[9];

	private OCSlotEntity[] NanoSlot = new OCSlotEntity[3];

	public int SetEntity(int equipPos, sItemBase itemBase)
	{
		if (itemBase.iID == 0)
		{
			ItemSlot[equipPos] = null;
			return 1;
		}
		ItemSlot[equipPos] = new OCSlotEntity();
		ItemSlot[equipPos].SlotType = 0;
		ItemSlot[equipPos].SetSlotPos(0, equipPos);
		return ItemSlot[equipPos].SetItemBase(itemBase);
	}

	public int EnterEntity(int equipPos)
	{
		return 0;
	}

	public int SetItemArray(int iSize, sItemBase[] aEquip)
	{
		sItemBase sItemBase2 = default;
		for (int i = 0; i < iSize; i++)
		{
			if (SetEntity(i, aEquip[i]) > 0)
			{
				ItemSlot[i] = null;
			}
		}
		return 0;
	}

	public int SetNanoArray(int iSize, sNano[] aNano, short[] aSlot)
	{
		sItemBase itemBase = default;
		int num = 0;
		for (num = 0; num < 3; num++)
		{
			if (aNano[aSlot[num]].iID > 0)
			{
				itemBase.iID = aNano[aSlot[num]].iID;
				itemBase.iType = 19;
			}
			else
			{
				itemBase.iID = 0;
				itemBase.iType = 0;
			}
			if (SetNaonEntity(num, itemBase) > 0)
			{
				NanoSlot[num] = null;
			}
		}
		return 0;
	}

	public int SetNaonEntity(int equipPos, sItemBase itemBase)
	{
		if (itemBase.iID == 0)
		{
			NanoSlot[equipPos] = null;
			return 1;
		}
		NanoSlot[equipPos] = new OCSlotEntity();
		NanoSlot[equipPos].SlotType = 6;
		NanoSlot[equipPos].SetSlotPos(0, equipPos);
		return NanoSlot[equipPos].SetItemBase(itemBase);
	}

	public OCSlotEntity GetItemEntity(int iSlot)
	{
		if (ItemSlot[iSlot] != null && !ItemSlot[iSlot].Empty)
		{
			return ItemSlot[iSlot];
		}
		return null;
	}

	public OCSlotEntity GetNanoEntity(int iSlot)
	{
		if (NanoSlot[iSlot] != null && !NanoSlot[iSlot].Empty)
		{
			return NanoSlot[iSlot];
		}
		return null;
	}

	public OCSlotEntity[] GetItemArray()
	{
		return ItemSlot;
	}

	public OCSlotEntity[] GetNanoArray()
	{
		return NanoSlot;
	}
}

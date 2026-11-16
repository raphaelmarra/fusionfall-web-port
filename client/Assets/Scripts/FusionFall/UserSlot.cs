using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;

public class UserSlot : MonoBehaviour
{
	public enum FuncType
	{
		GetEntity,
		GetEntityArray,
		SetEntity,
		SetEntityArray,
		SetArray,
		GetEmptySlotNums,
		GetEmptySlot,
		SearchItem,
		SearchItemNext,
		Event,
		ItemMove,
		ItemEquip,
		TradeSucc,
		Max
	}

	public delegate void ManagerFunc(cnEvent myevent);

	public OCEquipSlot m_Equip = new OCEquipSlot();

	public OCInventorySlot m_Inventory = new OCInventorySlot();

	public OCNanoSlot m_NanoItem = new OCNanoSlot();

	public OCQuestSlot m_QuestItem = new OCQuestSlot();

	public OCBankSlot m_BankItem = new OCBankSlot();

	private int[] iCurSlot = new int[7];

	public static string OwnName = "UserSlot";

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[13];

	private void Awake()
	{
		transform.name = OwnName;
		arrayCallFunc[10] = ItemMove;
		arrayCallFunc[0] = ReceiveGetEntity;
		arrayCallFunc[1] = ReceiveGetEntityArray;
		arrayCallFunc[2] = ReceiveSetEntity;
		arrayCallFunc[3] = ReceiveSetEntityArray;
		arrayCallFunc[4] = ReceiveSetArray;
		arrayCallFunc[5] = ReceiveGetEmptySlotNums;
		arrayCallFunc[6] = ReceiveGetEmptySlot;
		arrayCallFunc[7] = ReceiveSearchItem;
		arrayCallFunc[8] = ReceiveSearchItemNext;
		arrayCallFunc[9] = ReceiveEvent;
		arrayCallFunc[11] = ItemEquip;
		arrayCallFunc[12] = ReceiveTradeSucc;
		for (int i = 0; (long)i < 7L; i++)
		{
			iCurSlot[i] = 0;
		}
	}

	public void ReceiveGetEntity(cnEvent myevent)
	{
		if ((int)myevent[0] == 0)
		{
			OCSlotEntity itemEntity = m_Equip.GetItemEntity((int)myevent[2]);
			myevent[0] = itemEntity;
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 1)
		{
			OCSlotEntity entity = m_Inventory.GetEntity((int)myevent[1], (int)myevent[2]);
			myevent[0] = entity;
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 5)
		{
			OCSlotEntity entity2 = m_NanoItem.GetEntity((int)myevent[1], (int)myevent[2]);
			myevent[0] = entity2;
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 2)
		{
			OCSlotEntity entity3 = m_QuestItem.GetEntity((int)myevent[1], (int)myevent[2]);
			myevent[0] = entity3;
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 3)
		{
			OCSlotEntity entity4 = m_BankItem.GetEntity((int)myevent[1], (int)myevent[2]);
			myevent[0] = entity4;
			myevent.iReturn = 1;
		}
	}

	public bool GetEmptyInventory()
	{
		int emptySlot = m_Inventory.GetEmptySlot(0);
		return emptySlot >= 0;
	}

	public void ReceiveGetEntityArray(cnEvent myevent)
	{
		if ((int)myevent[0] == 0)
		{
			myevent[0] = m_Equip.GetItemArray();
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 1)
		{
			myevent[0] = m_Inventory.GetEntityArray((int)myevent[1]);
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 5)
		{
			myevent[0] = m_NanoItem.GetEntityArray((int)myevent[1]);
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 2)
		{
			myevent[0] = m_QuestItem.GetEntityArray((int)myevent[1]);
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 3)
		{
			myevent[0] = m_BankItem.GetEntityArray((int)myevent[1]);
			myevent.iReturn = 1;
		}
	}

	public void ReceiveSetEntity(cnEvent myevent)
	{
		if ((int)myevent[0] == 0)
		{
			m_Equip.SetEntity((int)myevent[2], (sItemBase)myevent[3]);
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 1)
		{
			m_Inventory.SetEntity((int)myevent[1], (int)myevent[2], (sItemBase)myevent[3]);
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 5)
		{
			m_NanoItem.SetEntity((int)myevent[1], (int)myevent[2], (sNano)myevent[3], (int)myevent[4]);
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 2)
		{
			m_QuestItem.SetEntity((int)myevent[1], (int)myevent[2], (sItemBase)myevent[3]);
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 3)
		{
			m_BankItem.SetEntity((int)myevent[1], (int)myevent[2], (sItemBase)myevent[3]);
			myevent.iReturn = 1;
		}
	}

	public void ReceiveSetEntityArray(cnEvent myevent)
	{
		if (myevent[0] != null)
		{
			sPCLoadData2CL sPCLoadData2CL2 = (sPCLoadData2CL)myevent[0];
			m_Equip.SetItemArray(9, sPCLoadData2CL2.aEquip);
			m_Equip.SetNanoArray(3, sPCLoadData2CL2.aNanoBank, sPCLoadData2CL2.aNanoSlots);
			m_Inventory.SetEntityArray(0, 50, sPCLoadData2CL2.aInven);
			m_NanoItem.SetEntityArray(0, 36, sPCLoadData2CL2.aNanoBank);
			m_QuestItem.SetEntityArray(0, 50, sPCLoadData2CL2.aQInven);
		}
		else
		{
			Logger.Log("ReceiveSetEntityArray null Error");
		}
		myevent.iReturn = 1;
	}

	public void ReceiveSetArray(cnEvent myevent)
	{
		if ((int)myevent[0] == 1)
		{
			m_Inventory.SetEntityArray((int)myevent[1], 50, (sItemBase[])myevent[2]);
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 5)
		{
			m_NanoItem.SetEntityArray((int)myevent[1], 36, (sNano[])myevent[2]);
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 2)
		{
			m_QuestItem.SetEntityArray((int)myevent[1], 50, (sItemBase[])myevent[2]);
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 3)
		{
			m_BankItem.SetEntityArray((int)myevent[1], 119, (sItemBase[])myevent[2]);
			myevent.iReturn = 1;
		}
	}

	public void ReceiveGetEmptySlotNums(cnEvent myevent)
	{
		ArrayList arrayList = new ArrayList();
		if ((int)myevent[0] == 1)
		{
			myevent[0] = m_Inventory.GetEmptySlotNums((int)myevent[1], arrayList);
			myevent[1] = arrayList;
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 5)
		{
			myevent[0] = m_NanoItem.GetEmptySlotNums((int)myevent[1], arrayList);
			myevent[1] = arrayList;
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 2)
		{
			myevent[0] = m_QuestItem.GetEmptySlotNums((int)myevent[1], arrayList);
			myevent[1] = arrayList;
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 3)
		{
			myevent[0] = m_BankItem.GetEmptySlotNums((int)myevent[1], arrayList);
			myevent[1] = arrayList;
			myevent.iReturn = 1;
		}
	}

	public void ReceiveGetEmptySlot(cnEvent myevent)
	{
		if ((int)myevent[0] == 1)
		{
			myevent[0] = m_Inventory.GetEmptySlot((int)myevent[1]);
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 5)
		{
			myevent[0] = m_NanoItem.GetEmptySlot((int)myevent[1]);
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 2)
		{
			myevent[0] = m_QuestItem.GetEmptySlot((int)myevent[1]);
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 3)
		{
			myevent[0] = m_BankItem.GetEmptySlot((int)myevent[1]);
			myevent.iReturn = 1;
		}
	}

	public void ReceiveSearchItem(cnEvent myevent)
	{
		if ((int)myevent[0] == 1)
		{
			myevent[0] = m_Inventory.GetSearchItem((int)myevent[1], (int)myevent[2], (int)myevent[3]);
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 5)
		{
			myevent[0] = m_NanoItem.GetSearchItem((int)myevent[1], (int)myevent[2]);
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 2)
		{
			myevent[0] = m_QuestItem.GetSearchItem((int)myevent[1], (int)myevent[2], (int)myevent[3]);
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 3)
		{
			myevent[0] = m_BankItem.GetSearchItem((int)myevent[1], (int)myevent[2], (int)myevent[3]);
			myevent.iReturn = 1;
		}
	}

	public void ReceiveSearchItemNext(cnEvent myevent)
	{
		if ((int)myevent[0] == 1)
		{
			myevent[0] = m_Inventory.GetSearchItemNext((int)myevent[1], (int)myevent[2], (int)myevent[3]);
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 2)
		{
			myevent[0] = m_QuestItem.GetSearchItemNext((int)myevent[1], (int)myevent[2], (int)myevent[3]);
			myevent.iReturn = 1;
		}
		else if ((int)myevent[0] == 3)
		{
			myevent[0] = m_BankItem.GetSearchItemNext((int)myevent[1], (int)myevent[2], (int)myevent[3]);
			myevent.iReturn = 1;
		}
		else
		{
			myevent[0] = -1;
			myevent.iReturn = 1;
		}
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		if (arrayCallFunc[myevent.ElementFuncNumber] != null)
		{
			arrayCallFunc[myevent.ElementFuncNumber](myevent);
		}
	}

	public void ItemMove(cnEvent myevent)
	{
		int num = -1;
		sItemBase sItemBase2 = default;
		sP_FE2CL_PC_ITEM_MOVE_SUCC sP_FE2CL_PC_ITEM_MOVE_SUCC2 = (sP_FE2CL_PC_ITEM_MOVE_SUCC)myevent[0];
		Logger.Log("Item Move eFrom " + sP_FE2CL_PC_ITEM_MOVE_SUCC2.eFrom + " iFromSlotNum " + sP_FE2CL_PC_ITEM_MOVE_SUCC2.iFromSlotNum + " eTo " + sP_FE2CL_PC_ITEM_MOVE_SUCC2.eTo + " iToSlotNum " + sP_FE2CL_PC_ITEM_MOVE_SUCC2.iToSlotNum);
		if (sP_FE2CL_PC_ITEM_MOVE_SUCC2.eFrom == 1)
		{
			m_Inventory.SetEntity(0, sP_FE2CL_PC_ITEM_MOVE_SUCC2.iFromSlotNum, sP_FE2CL_PC_ITEM_MOVE_SUCC2.FromSlotItem);
		}
		else if (sP_FE2CL_PC_ITEM_MOVE_SUCC2.eFrom == 0)
		{
			sItemBase2 = sP_FE2CL_PC_ITEM_MOVE_SUCC2.FromSlotItem;
			num = sP_FE2CL_PC_ITEM_MOVE_SUCC2.iFromSlotNum;
		}
		else if (sP_FE2CL_PC_ITEM_MOVE_SUCC2.eFrom == 3)
		{
			m_BankItem.SetEntity(0, sP_FE2CL_PC_ITEM_MOVE_SUCC2.iFromSlotNum, sP_FE2CL_PC_ITEM_MOVE_SUCC2.FromSlotItem);
		}
		if (sP_FE2CL_PC_ITEM_MOVE_SUCC2.eTo == 1)
		{
			m_Inventory.SetEntity(0, sP_FE2CL_PC_ITEM_MOVE_SUCC2.iToSlotNum, sP_FE2CL_PC_ITEM_MOVE_SUCC2.ToSlotItem);
		}
		else if (sP_FE2CL_PC_ITEM_MOVE_SUCC2.eTo == 0)
		{
			if (sP_FE2CL_PC_ITEM_MOVE_SUCC2.eFrom == 0)
			{
				cnEvent cnEvent2 = new cnEvent(5, 9, 14);
				cnEvent2[0] = num;
				cnEvent2[1] = sItemBase2;
				cnEvent.SendEvent(cnEvent2);
				m_Equip.SetEntity(num, sItemBase2);
			}
			else if (sP_FE2CL_PC_ITEM_MOVE_SUCC2.eFrom == 1)
			{
				if (localized.WpnOverheat == eWpnOverheat.eUse)
				{
					if (sP_FE2CL_PC_ITEM_MOVE_SUCC2.iToSlotNum == 0)
					{
						Logger.Log("EQUIP_SLOT_HAND");
						Transform player = UserContainer.GetPlayer();
						cnAvatarAttack cnAvatarAttack2 = player.gameObject.GetComponent(typeof(cnAvatarAttack)) as cnAvatarAttack;
						if ((bool)cnAvatarAttack2)
						{
							cnAvatarAttack2.fMainWpnOverheat = 0f;
						}
					}
					else if (sP_FE2CL_PC_ITEM_MOVE_SUCC2.iToSlotNum == 7)
					{
						Logger.Log("EQUIP_SLOT_HAND_EX");
						Transform player2 = UserContainer.GetPlayer();
						cnAvatarAttack cnAvatarAttack3 = player2.gameObject.GetComponent(typeof(cnAvatarAttack)) as cnAvatarAttack;
						if ((bool)cnAvatarAttack3)
						{
							cnAvatarAttack3.fSubWpnOverheat = 0f;
						}
					}
				}
				if ((long)sP_FE2CL_PC_ITEM_MOVE_SUCC2.iToSlotNum == 8)
				{
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_VEHICLE_OFF)), 318767264, default(sP_CL2FE_REQ_PC_VEHICLE_OFF));
				}
			}
			sItemBase2 = sP_FE2CL_PC_ITEM_MOVE_SUCC2.ToSlotItem;
			num = sP_FE2CL_PC_ITEM_MOVE_SUCC2.iToSlotNum;
		}
		else if (sP_FE2CL_PC_ITEM_MOVE_SUCC2.eTo == 3)
		{
			m_BankItem.SetEntity(0, sP_FE2CL_PC_ITEM_MOVE_SUCC2.iToSlotNum, sP_FE2CL_PC_ITEM_MOVE_SUCC2.ToSlotItem);
		}
		if (num > -1)
		{
			m_Equip.SetEntity(num, sItemBase2);
			cnEvent cnEvent3 = new cnEvent(5, 9, 14);
			cnEvent3[0] = num;
			cnEvent3[1] = sItemBase2;
			cnEvent.SendEvent(cnEvent3);
		}
	}

	private void ItemEquip(cnEvent myevent)
	{
		int num = (int)myevent[0];
		myevent[0] = null;
		cnEvent cnEvent2 = null;
		int num2 = 0;
		if ((long)num < 0L || (long)num > 6L)
		{
			return;
		}
		if (iCurSlot[num] + 1 >= 50)
		{
			iCurSlot[num] = 0;
		}
		else
		{
			iCurSlot[num]++;
		}
		OCSlotEntity oCSlotEntity = null;
		Transform player = UserContainer.GetPlayer();
		cnOwnAvatarStatus cnOwnAvatarStatus2 = player.gameObject.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		cnAvatarStatus cnAvatarStatus2 = player.gameObject.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		Status status = player.gameObject.GetComponent(typeof(Status)) as Status;
		switch (num)
		{
		case 0:
			num2 = 25;
			break;
		case 2:
			num2 = 22;
			break;
		case 1:
			num2 = 23;
			break;
		case 3:
			num2 = 24;
			break;
		case 4:
			num2 = 20;
			break;
		case 6:
			num2 = 17;
			break;
		case 5:
			num2 = 19;
			break;
		}
		int num3 = 0;
		for (num3 = iCurSlot[num]; num3 < 50; num3++)
		{
			oCSlotEntity = m_Inventory.GetEntity(0, num3);
			if (oCSlotEntity == null || oCSlotEntity.Empty || oCSlotEntity.Item.iItemType != num)
			{
				continue;
			}
			int num4 = (oCSlotEntity.Item.iItemOpt >> 16) & 0xFFFF;
			if (localized.combine == eCombine.eUse && num4 > 0)
			{
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = num2;
				cnEvent2[1] = 0;
				cnEvent2[3] = num4;
				cnEvent.SendEvent(cnEvent2);
				ItemElement itemElement = (ItemElement)cnEvent2[0];
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = num2;
				cnEvent2[1] = 0;
				cnEvent2[3] = oCSlotEntity.Item.iItemTableID;
				cnEvent.SendEvent(cnEvent2);
				ItemElement itemElement2 = (ItemElement)cnEvent2[0];
				if (status.iLevel >= itemElement2.m_iMinReqLev && (itemElement.m_iReqSex == 0 || cnAvatarStatus2.iGender == itemElement.m_iReqSex) && itemElement.m_iMentor == 0)
				{
					iCurSlot[num] = num3;
					myevent[0] = new sP_CL2FE_REQ_ITEM_MOVE
					{
						eFrom = 1,
						eTo = 0,
						iFromSlotNum = num3,
						iToSlotNum = num
					};
					break;
				}
				Logger.Log("Not Equip item ");
			}
			else
			{
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = num2;
				cnEvent2[1] = 0;
				cnEvent2[3] = oCSlotEntity.Item.iItemTableID;
				cnEvent.SendEvent(cnEvent2);
				ItemElement itemElement3 = (ItemElement)cnEvent2[0];
				if (status.iLevel >= itemElement3.m_iMinReqLev && (itemElement3.m_iReqSex == 0 || cnAvatarStatus2.iGender == itemElement3.m_iReqSex) && (itemElement3.m_iMentor == 0 || itemElement3.m_iMentor == cnOwnAvatarStatus2.iGuide))
				{
					iCurSlot[num] = num3;
					myevent[0] = new sP_CL2FE_REQ_ITEM_MOVE
					{
						eFrom = 1,
						eTo = 0,
						iFromSlotNum = num3,
						iToSlotNum = num
					};
					break;
				}
				Logger.Log("Not Equip item ");
			}
		}
		iCurSlot[num] = num3;
	}

	private void ReceiveTradeSucc(cnEvent recEvent)
	{
		sItemTrade[] array = (sItemTrade[])recEvent[0];
		sItemTrade[] array2 = array;
		int num = array2.Length;
		sItemBase itemBase = default;
		for (int i = 0; i < num; i++)
		{
			sItemTrade sItemTrade2 = array2[i];
			if (sItemTrade2.iID > 0)
			{
				itemBase.iID = sItemTrade2.iID;
				itemBase.iOpt = sItemTrade2.iOpt;
				itemBase.iType = sItemTrade2.iType;
				itemBase.iTimeLimit = 0;
				m_Inventory.SetEntity(0, sItemTrade2.iInvenNum, itemBase);
			}
		}
	}
}

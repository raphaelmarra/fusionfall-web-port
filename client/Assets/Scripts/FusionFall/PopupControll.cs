using System.Collections;
using UnityEngine;

public class PopupControll
{
	private static ArrayList popupList = new ArrayList();

	private static ArrayList hidepopupList = new ArrayList();

	private static int listNums = 0;

	private static bool SlotTypeInven(int iUiMode, int slotType, ePopupType popType, eInout inout, Rect Pos, int iDepth, params object[] arrO)
	{
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem = (InventoryManagerScript.PlayerInventoryItem)arrO[0];
		switch (iUiMode)
		{
		case 0:
		{
			if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Hand)
			{
				cnFirstUseSysManager.CheckCondition(5);
				EquipPopup equipPopup9 = new EquipPopup();
				popupList.Add(equipPopup9);
				listNums++;
				equipPopup9.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
				if (equipPopup9.info.TypeName == TextManager.GetStr("Shattergun"))
				{
					cnFirstUseSysManager.CheckCondition(41);
				}
				else if (equipPopup9.info.TypeName == TextManager.GetStr("Rocket"))
				{
					cnFirstUseSysManager.CheckCondition(42);
				}
				else if (equipPopup9.info.TypeName == TextManager.GetStr("Thrown"))
				{
					cnFirstUseSysManager.CheckCondition(43);
				}
				if (equipPopup9.info.iTargetMode == 4)
				{
					cnFirstUseSysManager.CheckCondition(54);
				}
				else if (equipPopup9.info.iTargetMode == 2)
				{
					cnFirstUseSysManager.CheckCondition(55);
				}
				else if (equipPopup9.info.iTargetMode == 1)
				{
					cnFirstUseSysManager.CheckCondition(56);
				}
				return true;
			}
			if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Chest)
			{
				cnEvent cnEvent5 = new cnEvent(1, 0);
				cnEvent.SendEvent(cnEvent5, 28);
				ChestItemTableScript chestItemTableScript2 = (ChestItemTableScript)cnEvent5[0];
				ChestItemElement chestItemElement2 = chestItemTableScript2.m_pItemData[playerInventoryItem.iID];
				if (chestItemElement2.m_iChestCheck == 0)
				{
					cnFirstUseSysManager.CheckCondition(8);
				}
				TuringPopup turingPopup7 = new TuringPopup();
				popupList.Add(turingPopup7);
				listNums++;
				turingPopup7.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
				return true;
			}
			if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
			{
				cnEvent cnEvent6 = new cnEvent(1, 1);
				cnEvent.SendEvent(cnEvent6, 27, 0, playerInventoryItem.iID);
				GeneralItemElement generalItemElement = (GeneralItemElement)cnEvent6[0];
				if (generalItemElement != null && generalItemElement.m_iItemType == 11)
				{
					TuringPopup turingPopup8 = new TuringPopup();
					popupList.Add(turingPopup8);
					listNums++;
					turingPopup8.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
					return true;
				}
				return GeneralPopup(iUiMode, slotType, popType, inout, Pos, iDepth, arrO);
			}
			if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_UpperBody || playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_LowerBody || playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Foot)
			{
				cnFirstUseSysManager.CheckCondition(4);
			}
			else
			{
				cnFirstUseSysManager.CheckCondition(6);
			}
			EquipPopup equipPopup10 = new EquipPopup();
			popupList.Add(equipPopup10);
			listNums++;
			equipPopup10.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
			return true;
		}
		case 1:
		{
			Logger.Log("bank " + playerInventoryItem.ItemType);
			if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Chest)
			{
				cnEvent cnEvent7 = new cnEvent(1, 0);
				cnEvent.SendEvent(cnEvent7, 28);
				ChestItemTableScript chestItemTableScript3 = (ChestItemTableScript)cnEvent7[0];
				ChestItemElement chestItemElement3 = chestItemTableScript3.m_pItemData[playerInventoryItem.iID];
				if (chestItemElement3.m_iChestCheck == 0)
				{
					cnFirstUseSysManager.CheckCondition(8);
				}
				TuringPopup turingPopup9 = new TuringPopup();
				popupList.Add(turingPopup9);
				listNums++;
				turingPopup9.ShowPopup(1, 2, inout, Pos, iDepth, arrO);
				return true;
			}
			if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
			{
				return GeneralPopup(iUiMode, slotType, popType, inout, Pos, iDepth, arrO);
			}
			EquipPopup equipPopup11 = new EquipPopup();
			popupList.Add(equipPopup11);
			listNums++;
			equipPopup11.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
			return true;
		}
		case 2:
		{
			cnItemDisplayInfo cnItemDisplayInfo3 = new cnItemDisplayInfo();
			cnItemDisplayInfo3.SetData((int)playerInventoryItem.ItemType, playerInventoryItem.iID, playerInventoryItem.iOpt);
			if (playerInventoryItem.ItemType != InventoryManagerScript.sItemType.eItemType_Cash && cnItemDisplayInfo3.Trade == TextManager.GetStr("Not tradable"))
			{
				cnSystemMessageElement cnSystemMessageElement3 = cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 176, "", "", (string[])null);
				cnSystemMessageElement3.IconTexture = cnItemDisplayInfo3.Icon;
				return true;
			}
			if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Chest)
			{
				EquipPopup equipPopup12 = new EquipPopup();
				popupList.Add(equipPopup12);
				listNums++;
				equipPopup12.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
				return true;
			}
			if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
			{
				return GeneralPopup(iUiMode, slotType, popType, inout, Pos, iDepth, arrO);
			}
			if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Cash)
			{
				CacuPopup cacuPopup = new CacuPopup();
				popupList.Add(cacuPopup);
				listNums++;
				cacuPopup.ShowPopup(iUiMode, (int)popType, eInout.eIn, Pos, iDepth, arrO);
				return true;
			}
			EquipPopup equipPopup13 = new EquipPopup();
			popupList.Add(equipPopup13);
			listNums++;
			equipPopup13.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
			return true;
		}
		case 4:
		{
			Logger.Log("iUiMode == (int)GUIMode.eGui_Email");
			if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Chest)
			{
				TuringPopup turingPopup5 = new TuringPopup();
				popupList.Add(turingPopup5);
				listNums++;
				turingPopup5.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
				return true;
			}
			if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
			{
				return GeneralPopup(iUiMode, slotType, popType, inout, Pos, iDepth, arrO);
			}
			EquipPopup equipPopup4 = new EquipPopup();
			popupList.Add(equipPopup4);
			listNums++;
			equipPopup4.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
			return true;
		}
		case 3:
		{
			if (popType == ePopupType.eReVendor)
			{
				EquipPopup equipPopup5 = new EquipPopup();
				popupList.Add(equipPopup5);
				listNums++;
				equipPopup5.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
				return true;
			}
			if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Chest)
			{
				cnEvent cnEvent4 = new cnEvent(1, 0);
				cnEvent.SendEvent(cnEvent4, 28);
				ChestItemTableScript chestItemTableScript = (ChestItemTableScript)cnEvent4[0];
				ChestItemElement chestItemElement = chestItemTableScript.m_pItemData[playerInventoryItem.iID];
				if (chestItemElement.m_iChestCheck == 0)
				{
					cnFirstUseSysManager.CheckCondition(8);
				}
				TuringPopup turingPopup6 = new TuringPopup();
				popupList.Add(turingPopup6);
				listNums++;
				turingPopup6.ShowPopup(0, 2, inout, Pos, iDepth, arrO);
				return true;
			}
			if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
			{
				return GeneralPopup(iUiMode, slotType, popType, inout, Pos, iDepth, arrO);
			}
			EquipPopup equipPopup6 = new EquipPopup();
			popupList.Add(equipPopup6);
			listNums++;
			equipPopup6.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
			return true;
		}
		case 6:
		{
			Logger.Log("iUiMode == (int)GUIMode.eGui_Store slotType " + slotType);
			int num3 = 0;
			if (arrO.Length >= 4)
			{
				num3 = (int)arrO[3];
			}
			cnItemDisplayInfo cnItemDisplayInfo2 = new cnItemDisplayInfo();
			cnItemDisplayInfo2.SetData((int)playerInventoryItem.ItemType, playerInventoryItem.iID, playerInventoryItem.iOpt);
			if (playerInventoryItem.ItemType != InventoryManagerScript.sItemType.eItemType_Cash && cnItemDisplayInfo2.Trade == TextManager.GetStr("Not tradable"))
			{
				cnSystemMessageElement cnSystemMessageElement2 = cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 176, "", "", (string[])null);
				cnSystemMessageElement2.IconTexture = cnItemDisplayInfo2.Icon;
				return true;
			}
			switch (slotType)
			{
			case 17:
			{
				if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Chest)
				{
					return false;
				}
				if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
				{
					return GeneralPopup(iUiMode, slotType, popType, inout, Pos, iDepth, arrO);
				}
				EquipPopup equipPopup8 = new EquipPopup();
				popupList.Add(equipPopup8);
				listNums++;
				equipPopup8.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
				return true;
			}
			case 18:
			{
				Logger.Log("slotType == (int)eSlotType.eSlotType_UserStore");
				if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Chest)
				{
					return false;
				}
				if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
				{
					return GeneralPopup(iUiMode, slotType, popType, inout, Pos, iDepth, arrO);
				}
				EquipPopup equipPopup7 = new EquipPopup();
				popupList.Add(equipPopup7);
				listNums++;
				equipPopup7.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
				return true;
			}
			case 1:
				if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Chest)
				{
					return false;
				}
				if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
				{
					return GeneralPopup(iUiMode, slotType, popType, inout, Pos, iDepth, arrO);
				}
				return GeneralPopup(iUiMode, slotType, popType, inout, Pos, iDepth, arrO);
			}
			break;
		}
		case 7:
			if (slotType == 1 || slotType == 19 || slotType == 20)
			{
				if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Chest || playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
				{
					TuringPopup turingPopup4 = new TuringPopup();
					popupList.Add(turingPopup4);
					listNums++;
					turingPopup4.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
					return true;
				}
				EquipPopup equipPopup3 = new EquipPopup();
				popupList.Add(equipPopup3);
				listNums++;
				equipPopup3.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
				return true;
			}
			break;
		case 8:
			switch (slotType)
			{
			case 1:
			case 21:
			{
				if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Chest)
				{
					TuringPopup turingPopup2 = new TuringPopup();
					popupList.Add(turingPopup2);
					listNums++;
					turingPopup2.ShowPopup(iUiMode, 2, inout, Pos, iDepth, arrO);
					return true;
				}
				if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
				{
					TuringPopup turingPopup3 = new TuringPopup();
					popupList.Add(turingPopup3);
					listNums++;
					turingPopup3.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
					cnEvent cnEvent2 = new cnEvent(2, 3, 6);
					cnEvent.SendEvent(cnEvent2);
					if ((bool)cnEvent2[0])
					{
						cnEvent cnEvent3 = new cnEvent(2, 3, 4);
						cnEvent.SendEvent(cnEvent3);
						int num = (int)cnEvent3[0];
						cnEvent3 = new cnEvent(2, 3, 5);
						cnEvent.SendEvent(cnEvent3);
						int num2 = (int)cnEvent3[0];
						if (playerInventoryItem.iID == num)
						{
							turingPopup3.iEnchantCode = 2;
						}
						else if (playerInventoryItem.iID == num2)
						{
							turingPopup3.iEnchantCode = 3;
						}
						else
						{
							turingPopup3.iEnchantCode = 1;
						}
					}
					else
					{
						turingPopup3.iEnchantCode = 1;
					}
					return true;
				}
				EquipPopup equipPopup2 = new EquipPopup();
				popupList.Add(equipPopup2);
				listNums++;
				equipPopup2.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
				return true;
			}
			case 22:
			case 23:
			case 24:
			case 25:
			{
				TuringPopup turingPopup = new TuringPopup();
				popupList.Add(turingPopup);
				listNums++;
				turingPopup.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
				return true;
			}
			}
			break;
		case 9:
		{
			EquipPopup equipPopup = new EquipPopup();
			popupList.Add(equipPopup);
			listNums++;
			equipPopup.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
			return true;
		}
		}
		return false;
	}

	public static bool Popup(int iUiMode, int slotType, Rect Pos, int iDepth, params object[] arrO)
	{
		HideAll();
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem = (InventoryManagerScript.PlayerInventoryItem)arrO[0];
		if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Nano)
		{
			return false;
		}
		Logger.Log("popup");
		eInout inout = eInout.eIn;
		if (playerInventoryItem.iSlotType != 1)
		{
			inout = eInout.eOut;
		}
		ePopupType ePopupType2 = ePopupType.eEquip;
		switch ((GUIMode)iUiMode)
		{
		case GUIMode.eGui_Equip:
			ePopupType2 = ePopupType.eEquip;
			break;
		case GUIMode.eGui_Bank:
			ePopupType2 = ePopupType.eBank;
			if (playerInventoryItem.iSlotType == 0)
			{
				inout = eInout.eIn;
			}
			break;
		case GUIMode.eGui_Email:
			ePopupType2 = ePopupType.eEmail;
			break;
		case GUIMode.eGui_Trade:
			ePopupType2 = ePopupType.eTrade;
			break;
		case GUIMode.eGui_Vendor:
			ePopupType2 = ePopupType.eVendor;
			if (playerInventoryItem.iSlotType == 12)
			{
				ePopupType2 = ePopupType.eReVendor;
			}
			break;
		case GUIMode.eGui_Store:
			ePopupType2 = ePopupType.eStroe;
			break;
		case GUIMode.eGui_Combi:
			ePopupType2 = ePopupType.eCombi;
			break;
		case GUIMode.eGui_Enchant:
			ePopupType2 = ePopupType.eEnchant;
			break;
		case GUIMode.eGui_EnchantPreview:
			ePopupType2 = ePopupType.eEnchantPreview;
			break;
		}
		if (slotType == 0 && iUiMode == 0)
		{
			UnequipPopup unequipPopup = new UnequipPopup();
			popupList.Add(unequipPopup);
			listNums++;
			unequipPopup.ShowPopup(iUiMode, (int)ePopupType2, inout, Pos, iDepth, arrO);
			return true;
		}
		if (slotType == 0 && iUiMode == 7)
		{
			UnequipPopup unequipPopup2 = new UnequipPopup();
			popupList.Add(unequipPopup2);
			listNums++;
			unequipPopup2.ShowPopup(iUiMode, (int)ePopupType2, inout, Pos, iDepth, arrO);
			return true;
		}
		return SlotTypeInven(iUiMode, slotType, ePopupType2, inout, Pos, iDepth, arrO);
	}

	public static bool SecondPopup(int iUiMode, int slotType, Rect Pos, int iDepth, eInout inoutVal, params object[] arrO)
	{
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem = (InventoryManagerScript.PlayerInventoryItem)arrO[0];
		if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Nano)
		{
			return false;
		}
		ePopupType iPopupType = ((inoutVal != eInout.eIn) ? ePopupType.eEquip : ePopupType.eEquip);
		EquipPopup equipPopup = new EquipPopup();
		popupList.Add(equipPopup);
		equipPopup.bSecondPopup = true;
		listNums++;
		equipPopup.ShowPopup(iUiMode, (int)iPopupType, inoutVal, Pos, iDepth, arrO);
		return true;
	}

	private static bool GeneralPopup(int iUiMode, int slotType, ePopupType popType, eInout inout, Rect Pos, int iDepth, params object[] arrO)
	{
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem = (InventoryManagerScript.PlayerInventoryItem)arrO[0];
		switch (iUiMode)
		{
		case 0:
		{
			cnEvent cnEvent2 = new cnEvent(1, 1);
			cnEvent.SendEvent(cnEvent2, 27, 0, playerInventoryItem.iID);
			GeneralItemElement generalItemElement = (GeneralItemElement)cnEvent2[0];
			if (generalItemElement.m_iItemType == 3)
			{
				cnFirstUseSysManager.CheckCondition(10);
				GumPopup gumPopup2 = new GumPopup();
				popupList.Add(gumPopup2);
				listNums++;
				gumPopup2.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
				return true;
			}
			if (generalItemElement.m_iItemType == 4 || generalItemElement.m_iItemType == 5 || generalItemElement.m_iItemType == 8 || generalItemElement.m_iItemType == 7 || generalItemElement.m_iItemType == 9)
			{
				TuringPopup turingPopup = new TuringPopup();
				popupList.Add(turingPopup);
				listNums++;
				turingPopup.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
				return true;
			}
			if (generalItemElement.m_iItemType == 1)
			{
				cnFirstUseSysManager.CheckCondition(7);
			}
			GumPopup gumPopup3 = new GumPopup();
			popupList.Add(gumPopup3);
			listNums++;
			gumPopup3.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
			return true;
		}
		case 1:
		{
			EquipPopup equipPopup = new EquipPopup();
			popupList.Add(equipPopup);
			listNums++;
			equipPopup.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
			return true;
		}
		case 2:
		{
			cnEvent cnEvent3 = new cnEvent(1, 1);
			cnEvent.SendEvent(cnEvent3, 27, 0, playerInventoryItem.iID);
			GeneralItemElement generalItemElement2 = (GeneralItemElement)cnEvent3[0];
			if (generalItemElement2.m_iTradeAble == 0)
			{
				cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 186, "", "", (string[])null);
			}
			if (generalItemElement2.m_iItemType == 3)
			{
				GumPopup gumPopup5 = new GumPopup();
				popupList.Add(gumPopup5);
				listNums++;
				gumPopup5.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
				return true;
			}
			GumPopup gumPopup6 = new GumPopup();
			popupList.Add(gumPopup6);
			listNums++;
			gumPopup6.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
			return true;
		}
		case 3:
		{
			cnEvent cnEvent4 = new cnEvent(1, 1);
			cnEvent.SendEvent(cnEvent4, 27, 0, playerInventoryItem.iID);
			GeneralItemElement generalItemElement3 = (GeneralItemElement)cnEvent4[0];
			if (generalItemElement3.m_iSellAble > 0 || inout == eInout.eOut)
			{
				GumPopup gumPopup9 = new GumPopup();
				popupList.Add(gumPopup9);
				listNums++;
				gumPopup9.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
				return true;
			}
			break;
		}
		case 4:
		{
			GumPopup gumPopup8 = new GumPopup();
			popupList.Add(gumPopup8);
			listNums++;
			gumPopup8.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
			return true;
		}
		case 6:
			switch (slotType)
			{
			case 1:
			{
				GumPopup gumPopup7 = new GumPopup();
				popupList.Add(gumPopup7);
				listNums++;
				gumPopup7.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
				return true;
			}
			case 17:
			{
				TuringPopup turingPopup3 = new TuringPopup();
				popupList.Add(turingPopup3);
				listNums++;
				turingPopup3.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
				return true;
			}
			case 18:
			{
				TuringPopup turingPopup2 = new TuringPopup();
				popupList.Add(turingPopup2);
				listNums++;
				turingPopup2.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
				return true;
			}
			}
			break;
		case 7:
			if (slotType == 1)
			{
				GumPopup gumPopup4 = new GumPopup();
				popupList.Add(gumPopup4);
				listNums++;
				gumPopup4.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
				return true;
			}
			break;
		case 8:
			if (slotType == 1)
			{
				GumPopup gumPopup = new GumPopup();
				popupList.Add(gumPopup);
				listNums++;
				gumPopup.ShowPopup(iUiMode, (int)popType, inout, Pos, iDepth, arrO);
				return true;
			}
			break;
		}
		return false;
	}

	public static void HidePopup(BagicPopup popup)
	{
		SoundUtil.Playsound("Close_Screen");
		hidepopupList.Add(popup);
	}

	private static void RemovePopup(BagicPopup popup)
	{
		if (popup.bSecondPopup)
		{
			BagicPopup obj = null;
			foreach (BagicPopup popup2 in popupList)
			{
				if (popup2 == popup)
				{
					popup2.RemoveTry();
					obj = popup2;
					break;
				}
			}
			popupList.Remove(obj);
			listNums--;
		}
		else
		{
			popup.RemoveTry();
			popupList.Clear();
			listNums = 0;
		}
	}

	public static void HideAll()
	{
		foreach (BagicPopup popup in popupList)
		{
			popup.RemoveTry();
		}
		popupList.Clear();
		listNums = 0;
	}

	public static bool IsShowPopup()
	{
		return popupList.Count > 0;
	}

	public static void DrawPopupDlg()
	{
		if (cnSystemMessageManager.IsSysPopUp())
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		foreach (BagicPopup popup in popupList)
		{
			popup?.DrawPopup();
		}
	}

	public static void Update()
	{
		foreach (BagicPopup hidepopup in hidepopupList)
		{
			RemovePopup(hidepopup);
		}
		hidepopupList.Clear();
	}
}

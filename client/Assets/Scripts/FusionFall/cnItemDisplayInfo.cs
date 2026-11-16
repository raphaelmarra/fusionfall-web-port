using UnityEngine;

public class cnItemDisplayInfo
{
	public Texture Icon;

	public int iType;

	public int iID;

	public int iOpt;

	public int iAccuracy;

	public int iDodge;

	public int iPower;

	public int iDefence;

	public int iItemPrice;

	public int iItemSelePrice;

	public int iLevel;

	public string Name;

	public int iSex;

	public int iTargetMode;

	public int iStackNumber;

	public int iPointRat;

	public int iGroupRat;

	public int iDefenseRat;

	public string Description;

	public string TypeName;

	public string RateOfFire;

	public string Rarity;

	public string Trade;

	public void SetData(int iItemType, int iItemID, int iOption)
	{
		Icon = AvatarUtil.GetIconTexture(AvatarUtil.GetEquipIconElement(iItemType, iItemID, iOption));
		if (Icon == null)
		{
			return;
		}
		iType = iItemType;
		iID = iItemID;
		iOpt = iOption;
		iLevel = 0;
		if (iItemType > 6)
		{
			switch (iItemType)
			{
			case 10:
				break;
			case 9:
			{
				cnEvent cnEvent3 = new cnEvent(1, 0);
				cnEvent.SendEvent(cnEvent3, 28);
				ChestItemTableScript chestItemTableScript = (ChestItemTableScript)cnEvent3[0];
				ChestItemElement chestItemElement = chestItemTableScript.m_pItemData[iItemID];
				Name = chestItemTableScript.m_pItemStringData[chestItemTableScript.m_pItemData[iItemID].m_iItemName].m_strName;
				Description = chestItemTableScript.m_pItemStringData[chestItemTableScript.m_pItemData[iItemID].m_iItemName].m_strComment;
				iItemPrice = chestItemElement.m_iItemPrice;
				iItemSelePrice = chestItemElement.m_iItemSellPrice;
				if (chestItemElement.m_iTradeAble != 0)
				{
					Trade = TextManager.GetStr("Tradable");
				}
				else
				{
					Trade = TextManager.GetStr("Not tradable");
				}
				return;
			}
			default:
			{
				cnEvent cnEvent2 = new cnEvent(1, 0);
				cnEvent.SendEvent(cnEvent2, 27);
				GeneralItemTableScript generalItemTableScript = (GeneralItemTableScript)cnEvent2[0];
				GeneralItemElement generalItemElement = generalItemTableScript.m_pItemData[iItemID];
				Name = generalItemTableScript.m_pItemStringData[generalItemTableScript.m_pItemData[iItemID].m_iItemName].m_strName;
				Description = generalItemTableScript.m_pItemStringData[generalItemTableScript.m_pItemData[iItemID].m_iItemName].m_strComment;
				iItemPrice = generalItemElement.m_iItemPrice;
				iItemSelePrice = generalItemElement.m_iItemSellPrice;
				if (generalItemElement.m_iTradeAble != 0)
				{
					Trade = TextManager.GetStr("Tradable");
				}
				else
				{
					Trade = TextManager.GetStr("Not tradable");
				}
				iStackNumber = generalItemElement.m_iStackNumber;
				return;
			}
			}
		}
		int num = 0;
		switch (iItemType)
		{
		case 0:
			num = 25;
			TypeName = TextManager.GetStr("Weapon");
			break;
		case 1:
			num = 23;
			TypeName = TextManager.GetStr("Body");
			break;
		case 2:
			num = 22;
			TypeName = TextManager.GetStr("Legs");
			break;
		case 3:
			num = 24;
			TypeName = TextManager.GetStr("Shoes");
			break;
		case 4:
			num = 20;
			TypeName = TextManager.GetStr("Hat");
			break;
		case 5:
			num = 19;
			TypeName = TextManager.GetStr("Glasses");
			break;
		case 6:
			num = 17;
			TypeName = TextManager.GetStr("Backpack");
			break;
		case 10:
			num = 26;
			TypeName = TextManager.GetStr("Vehicle");
			break;
		}
		if (localized.combine == eCombine.eUse && iItemType <= 3 && ((iOpt >> 16) & 0xFFFF) > 0)
		{
			short num2 = (short)((iOpt >> 16) & 0xFFFF);
			cnEvent cnEvent4 = new cnEvent(1, 0);
			cnEvent.SendEvent(cnEvent4, num);
			EquipmentItemTableScript equipmentItemTableScript = (EquipmentItemTableScript)cnEvent4[0];
			ItemElement itemElement = equipmentItemTableScript.m_pItemData[iItemID];
			ItemElement itemElement2 = equipmentItemTableScript.m_pItemData[num2];
			iAccuracy = itemElement.m_iUp_accuracy;
			iDodge = itemElement.m_iUp_dodge;
			iDefence = itemElement.m_iUp_protection;
			iPower = itemElement.m_iUp_power;
			iLevel = itemElement.m_iMinReqLev;
			iPointRat = itemElement.m_iPointRat;
			iGroupRat = itemElement.m_iGroupRat;
			iDefenseRat = itemElement.m_iDefenseRat;
			iSex = itemElement2.m_iReqSex;
			Name = equipmentItemTableScript.m_pItemStringData[equipmentItemTableScript.m_pItemData[num2].m_iItemName].m_strName;
			Description = equipmentItemTableScript.m_pItemStringData[equipmentItemTableScript.m_pItemData[num2].m_iItemName].m_strComment;
			iItemPrice = 0;
			iItemSelePrice = 0;
			if (iItemType == 0)
			{
				RateOfFire = (1f / ((float)itemElement.m_iDelayTime * 0.1f)).ToString("0.00");
				switch (itemElement.m_iEquipType)
				{
				case 0:
				case 1:
				case 6:
					RateOfFire = TextManager.GetStr("Short");
					break;
				case 3:
				case 4:
				case 5:
				case 8:
				case 9:
				case 10:
					RateOfFire = TextManager.GetStr("Medium");
					break;
				case 2:
				case 7:
				case 11:
					RateOfFire = TextManager.GetStr("Long");
					break;
				}
			}
			else
			{
				RateOfFire = TextManager.GetStr("N/A");
			}
			Trade = TextManager.GetStr("Not tradable");
			if (TypeName == TextManager.GetStr("Weapon"))
			{
				switch (itemElement.m_iTargetMode)
				{
				case 1:
					TypeName = TextManager.GetStr("Melee");
					break;
				case 2:
					TypeName = TextManager.GetStr("Pistol");
					break;
				case 3:
					TypeName = TextManager.GetStr("Shattergun");
					break;
				case 4:
					TypeName = TextManager.GetStr("Rifle");
					break;
				case 5:
					TypeName = TextManager.GetStr("Rocket");
					break;
				case 6:
					TypeName = TextManager.GetStr("Thrown");
					break;
				}
			}
			Rarity = TextManager.GetStr("Special");
			iTargetMode = itemElement.m_iTargetMode;
		}
		else
		{
			cnEvent cnEvent5 = new cnEvent(1, 0);
			cnEvent.SendEvent(cnEvent5, num);
			EquipmentItemTableScript equipmentItemTableScript2 = (EquipmentItemTableScript)cnEvent5[0];
			ItemElement itemElement3 = equipmentItemTableScript2.m_pItemData[iItemID];
			iAccuracy = itemElement3.m_iUp_accuracy;
			iDodge = itemElement3.m_iUp_dodge;
			iDefence = itemElement3.m_iUp_protection;
			iPower = itemElement3.m_iUp_power;
			iLevel = itemElement3.m_iMinReqLev;
			iItemPrice = itemElement3.m_iItemPrice;
			iItemSelePrice = itemElement3.m_iItemSellPrice;
			iSex = itemElement3.m_iReqSex;
			iPointRat = itemElement3.m_iPointRat;
			iGroupRat = itemElement3.m_iGroupRat;
			iDefenseRat = itemElement3.m_iDefenseRat;
			Name = equipmentItemTableScript2.m_pItemStringData[equipmentItemTableScript2.m_pItemData[iItemID].m_iItemName].m_strName;
			Description = equipmentItemTableScript2.m_pItemStringData[equipmentItemTableScript2.m_pItemData[iItemID].m_iItemName].m_strComment;
			if (iItemType == 0)
			{
				RateOfFire = (1f / ((float)itemElement3.m_iDelayTime * 0.1f)).ToString("0.00");
				switch (itemElement3.m_iEquipType)
				{
				case 0:
				case 1:
				case 6:
					RateOfFire = TextManager.GetStr("Short");
					break;
				case 3:
				case 4:
				case 5:
				case 8:
				case 9:
				case 10:
					RateOfFire = TextManager.GetStr("Medium");
					break;
				case 2:
				case 7:
				case 11:
					RateOfFire = TextManager.GetStr("Long");
					break;
				}
			}
			else
			{
				RateOfFire = TextManager.GetStr("N/A");
			}
			if (itemElement3.m_iTradeAble != 0)
			{
				Trade = TextManager.GetStr("Tradable");
			}
			else
			{
				Trade = TextManager.GetStr("Not tradable");
			}
			if (TypeName == TextManager.GetStr("Weapon"))
			{
				switch (itemElement3.m_iTargetMode)
				{
				case 1:
					TypeName = TextManager.GetStr("Melee");
					break;
				case 2:
					TypeName = TextManager.GetStr("Pistol");
					break;
				case 3:
					TypeName = TextManager.GetStr("Shattergun");
					break;
				case 4:
					TypeName = TextManager.GetStr("Rifle");
					break;
				case 5:
					TypeName = TextManager.GetStr("Rocket");
					break;
				case 6:
					TypeName = TextManager.GetStr("Thrown");
					break;
				}
			}
			switch (itemElement3.m_iRarity)
			{
			case 1:
				Rarity = TextManager.GetStr("Common");
				break;
			case 2:
				Rarity = TextManager.GetStr("Uncommon");
				break;
			case 3:
				Rarity = TextManager.GetStr("Rare");
				break;
			case 4:
				Rarity = TextManager.GetStr("Ultra rare");
				break;
			}
			iTargetMode = itemElement3.m_iTargetMode;
		}
		if (localized.korEnchant != eKorEnchant.eUse || iItemType > 3)
		{
			return;
		}
		int num3 = iOpt & 0xFFFF;
		if (num3 <= 1)
		{
			return;
		}
		cnEvent cnEvent6 = new cnEvent(1, 1);
		cnEvent.SendEvent(cnEvent6, 38, 1, num3);
		EnchantElement enchantElement = (EnchantElement)cnEvent6[0];
		if (enchantElement != null)
		{
			if (iItemType == 0)
			{
				iPower += enchantElement.m_iOffenceUp;
				iPointRat += enchantElement.m_iOffenceUp;
				iGroupRat += enchantElement.m_iOffenceUp;
			}
			else
			{
				iDefence += enchantElement.m_iDefenceUp;
				iDefenseRat += enchantElement.m_iDefenceUp;
			}
		}
	}
}

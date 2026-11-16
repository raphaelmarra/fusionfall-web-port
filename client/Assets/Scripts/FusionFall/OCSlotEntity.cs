using UnityEngine;

public class OCSlotEntity
{
	public enum eCondition
	{
		eCondition_None,
		eCondition_Quest,
		eCondition_Ready,
		eCondition_Made,
		eCondition_NoNano,
		eCondition_OtherNanoInSet
	}

	protected int m_iRow = -1;

	protected int m_iColum = -1;

	protected int m_SlotType = -1;

	protected sItemHead itemHead;

	protected bool bEmpty = true;

	public IconElement pIconElement;

	public Texture pIconImage;

	protected int nanoCondition;

	public sItemHead Item => itemHead;

	public int Colum
	{
		get
		{
			return m_iColum;
		}
		set
		{
			m_iColum = value;
		}
	}

	public int Row
	{
		get
		{
			return m_iRow;
		}
		set
		{
			m_iRow = value;
		}
	}

	public int SlotType
	{
		get
		{
			return m_SlotType;
		}
		set
		{
			m_SlotType = value;
		}
	}

	public bool Empty
	{
		get
		{
			return bEmpty;
		}
		set
		{
			Empty = value;
		}
	}

	private void MakeIcon()
	{
		Logger.Log("MakeIcon");
		cnEvent cnEvent2 = null;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (itemHead.iItemType <= 6 || itemHead.iItemType == 10)
		{
			int num4 = 0;
			switch (itemHead.iItemType)
			{
			case 0:
				num4 = 25;
				break;
			case 1:
				num4 = 23;
				break;
			case 2:
				num4 = 22;
				break;
			case 3:
				num4 = 24;
				break;
			case 4:
				num4 = 20;
				break;
			case 5:
				num4 = 19;
				break;
			case 6:
				num4 = 17;
				break;
			case 10:
				num4 = 26;
				break;
			}
			int num5 = (itemHead.iItemOpt >> 16) & 0xFFFF;
			if (localized.combine != eCombine.eUse || num5 <= 0)
			{
				num5 = itemHead.iItemTableID;
			}
			cnEvent2 = new cnEvent(1, 1);
			cnEvent.SendEvent(cnEvent2, num4, 0, num5);
			ItemElement itemElement = (ItemElement)cnEvent2[0];
			num = num4;
			num2 = 2;
			num3 = itemElement.m_iIcon;
		}
		else if (itemHead.iItemType == 19)
		{
			cnEvent2 = new cnEvent(1, 0);
			cnEvent2[0] = 9;
			cnEvent.SendEvent(cnEvent2);
			NanoTableScript nanoTableScript = (NanoTableScript)cnEvent2[0];
			if (nanoTableScript.m_pNanoData.Length <= itemHead.iItemTableID)
			{
				return;
			}
			NanoElement nanoElement = nanoTableScript.m_pNanoData[itemHead.iItemTableID];
			num = 9;
			num2 = 3;
			num3 = nanoElement.m_iIcon1;
		}
		else
		{
			if (itemHead.iItemType == 8)
			{
				cnEvent2 = new cnEvent(1, 0);
				cnEvent2[0] = 29;
				cnEvent.SendEvent(cnEvent2);
				QuestItemTableScript questItemTableScript = (QuestItemTableScript)cnEvent2[0];
				if (questItemTableScript.m_pItemData.Length > itemHead.iItemTableID)
				{
					QuestItemElement questItemElement = questItemTableScript.m_pItemData[itemHead.iItemTableID];
					num = 29;
					num2 = 2;
					num3 = questItemElement.m_iIcon;
				}
				return;
			}
			if (itemHead.iItemType == 9)
			{
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 28;
				cnEvent2[1] = 0;
				cnEvent2[2] = itemHead.iItemTableID;
				cnEvent.SendEvent(cnEvent2);
				ChestItemElement chestItemElement = (ChestItemElement)cnEvent2[0];
				num = 28;
				num2 = 2;
				num3 = chestItemElement.m_iIcon;
			}
			else if (itemHead.iItemType == 24)
			{
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 9;
				cnEvent2[1] = 0;
				cnEvent2[2] = itemHead.iItemTableID;
				cnEvent.SendEvent(cnEvent2);
				NanoElement nanoElement2 = (NanoElement)cnEvent2[0];
				num = 9;
				num2 = 6;
				num3 = nanoElement2.m_iIcon1;
			}
			else if (itemHead.iItemType == 30)
			{
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 10;
				cnEvent2[1] = 0;
				cnEvent2[2] = itemHead.iItemTableID;
				cnEvent.SendEvent(cnEvent2);
				NpcTableElement npcTableElement = (NpcTableElement)cnEvent2[0];
				num = 10;
				num2 = 3;
				num3 = npcTableElement.m_iIcon1;
			}
			else if (itemHead.iItemType == 27)
			{
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 12;
				cnEvent2[1] = 0;
				cnEvent2[2] = itemHead.iItemTableID;
				cnEvent.SendEvent(cnEvent2);
				SkillElement skillElement = (SkillElement)cnEvent2[0];
				num = 12;
				num2 = 2;
				num3 = skillElement.m_iIcon;
			}
			else if (itemHead.iItemType == 138)
			{
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 12;
				cnEvent2[1] = 1;
				cnEvent2[2] = itemHead.iItemTableID;
				cnEvent.SendEvent(cnEvent2);
				SkillBuffElement skillBuffElement = (SkillBuffElement)cnEvent2[0];
				num = 12;
				num2 = 2;
				num3 = skillBuffElement.m_iBuffIcon;
			}
			else
			{
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 27;
				cnEvent2[1] = 0;
				cnEvent2[2] = itemHead.iItemTableID;
				cnEvent.SendEvent(cnEvent2);
				GeneralItemElement generalItemElement = (GeneralItemElement)cnEvent2[0];
				num = 27;
				num2 = 2;
				num3 = generalItemElement.m_iIcon;
			}
		}
		cnEvent2 = new cnEvent(1, 1);
		cnEvent2[0] = num;
		cnEvent2[1] = num2;
		cnEvent2[2] = num3;
		cnEvent.SendEvent(cnEvent2);
		pIconElement = (IconElement)cnEvent2[0];
	}

	public void LoadIconImage()
	{
		if (pIconElement != null)
		{
			pIconImage = AvatarUtil.GetIconTexture(pIconElement);
			if (nanoCondition == 2 || nanoCondition == 5)
			{
				pIconElement.m_iIconType = 5;
				pIconElement.m_iIconNumber = 36;
			}
			else if (nanoCondition == 2)
			{
				pIconElement.m_iIconType = 5;
			}
			else if (nanoCondition == 4)
			{
				pIconElement.m_iIconNumber = 36;
			}
			pIconImage = AvatarUtil.GetIconTexture(pIconElement);
		}
	}

	public int SetItemBase(sItemBase itemBase)
	{
		if (itemBase.iID > 0)
		{
			itemHead.iItemTableID = itemBase.iID;
			itemHead.iItemType = itemBase.iType;
			itemHead.iItemOpt = itemBase.iOpt;
			itemHead.iItemTimeLimit = itemBase.iTimeLimit;
			bEmpty = false;
			MakeIcon();
			return 0;
		}
		bEmpty = true;
		pIconImage = null;
		pIconElement = null;
		return 1;
	}

	public int SetItemBase(sItemBase itemBase, int iCondition)
	{
		if (itemBase.iID > 0)
		{
			itemHead.iItemTableID = itemBase.iID;
			itemHead.iItemType = itemBase.iType;
			itemHead.iItemOpt = itemBase.iOpt;
			itemHead.iItemTimeLimit = itemBase.iTimeLimit;
			bEmpty = false;
			nanoCondition = iCondition;
			MakeIcon();
			return 0;
		}
		bEmpty = true;
		pIconImage = null;
		pIconElement = null;
		return 1;
	}

	public void SetSlotPos(int iRow, int iColum)
	{
		m_iColum = iColum;
		m_iRow = iRow;
	}
}

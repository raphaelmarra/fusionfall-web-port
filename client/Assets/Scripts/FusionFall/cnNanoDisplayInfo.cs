using UnityEngine;

public class cnNanoDisplayInfo
{
	public class TuneInfo
	{
		public int iTuneNum;

		public string strTuneName;

		public string strTuneType;

		public string strTuneDesc;

		public float iFusionMatter;

		public int iTuneItem;

		public string strTuneItem;

		public int iTuneItemCnt;

		public Texture texTuneIcon;
	}

	public Texture Icon;

	public int iType;

	public int iID;

	public int iAccuracy;

	public int iDodge;

	public int iPower;

	public int iDefence;

	public bool bNextNano;

	public int iLevel;

	public string Name;

	public string TypeName;

	public string Description;

	public int iSlotNum;

	public TuneInfo[] arrTuneInfo = new TuneInfo[3];

	public void SetData(int iItemType, int iNanoID, int iSkillNum, int userLevel, bool bNext)
	{
		for (int i = 0; i < 3; i++)
		{
			arrTuneInfo[i] = new TuneInfo();
		}
		int num = 0;
		Icon = AvatarUtil.GetIconTexture(AvatarUtil.GetEquipIconElement(iItemType, iNanoID, 0));
		if (Icon == null)
		{
			return;
		}
		iType = iItemType;
		iID = iNanoID;
		iLevel = userLevel;
		bNextNano = bNext;
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent.SendEvent(cnEvent2, 9);
		NanoTableScript nanoTableScript = (NanoTableScript)cnEvent2[0];
		NanoElement nanoElement = nanoTableScript.m_pNanoData[iID];
		StringTableElement stringTableElement = nanoTableScript.m_pNanoStringData[nanoElement.m_iNanoName];
		cnEvent2 = new cnEvent(1, 0);
		cnEvent.SendEvent(cnEvent2, 1);
		AvatarTableScript avatarTableScript = (AvatarTableScript)cnEvent2[0];
		cnEvent2 = new cnEvent(1, 0);
		cnEvent.SendEvent(cnEvent2, 27);
		GeneralItemTableScript generalItemTableScript = (GeneralItemTableScript)cnEvent2[0];
		cnEvent2 = new cnEvent(1, 0);
		cnEvent.SendEvent(cnEvent2, 12);
		SkillTableScript skillTableScript = (SkillTableScript)cnEvent2[0];
		for (int j = 0; j < 3; j++)
		{
			if (nanoElement.m_iTune[j] == iSkillNum)
			{
				num = j;
				break;
			}
		}
		Name = stringTableElement.m_strName;
		Description = stringTableElement.m_strComment;
		TypeName = stringTableElement.m_strComment1;
		iAccuracy = nanoElement.m_iAccuracy;
		iDodge = nanoElement.m_iDodge;
		iPower = nanoElement.m_iPower;
		iDefence = nanoElement.m_iProtection;
		Transform player = UserContainer.GetPlayer();
		cnOwnAvatarStatus cnOwnAvatarStatus2 = player.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		iSlotNum = -1;
		for (int k = 0; k < 3; k++)
		{
			if (cnOwnAvatarStatus2.iNanoSlot[k] == iID)
			{
				iSlotNum = k;
				break;
			}
		}
		int num2 = 0;
		int num3 = 1;
		int num4 = 2;
		if (!bNext)
		{
			switch (num)
			{
			case 1:
				num2 = 1;
				num3 = 0;
				num4 = 2;
				break;
			case 2:
				num2 = 2;
				num3 = 0;
				num4 = 1;
				break;
			}
		}
		NanoTuneElement nanoTuneElement = nanoTableScript.m_pNanoTuneData[nanoElement.m_iTune[num2]];
		stringTableElement = nanoTableScript.m_pNanoTuneStringData[nanoElement.m_iTune[num2]];
		GeneralItemElement generalItemElement = generalItemTableScript.m_pItemData[nanoTuneElement.m_iReqItemID];
		StringTableElement stringTableElement2 = generalItemTableScript.m_pItemStringData[generalItemElement.m_iItemName];
		AvatarGrowElement avatarGrowElement = avatarTableScript.m_pAvatarGrowData[iLevel];
		arrTuneInfo[0].iTuneNum = nanoElement.m_iTune[num2];
		arrTuneInfo[0].strTuneName = stringTableElement.m_strName;
		arrTuneInfo[0].strTuneDesc = stringTableElement.m_strComment;
		arrTuneInfo[0].strTuneType = stringTableElement.m_strComment1;
		arrTuneInfo[0].strTuneItem = stringTableElement2.m_strName;
		arrTuneInfo[0].iFusionMatter = avatarGrowElement.m_iReqBlob_NanoCreate;
		arrTuneInfo[0].iTuneItemCnt = nanoTuneElement.m_iReqItemCount;
		arrTuneInfo[0].iTuneItem = nanoTuneElement.m_iReqItemID;
		SkillElement skillElement = skillTableScript.m_pSkillData[arrTuneInfo[0].iTuneNum];
		IconElement pIconTable = skillTableScript.m_pSkillIconData[skillElement.m_iIcon];
		arrTuneInfo[0].texTuneIcon = AvatarUtil.GetIconTexture(pIconTable);
		nanoTuneElement = nanoTableScript.m_pNanoTuneData[nanoElement.m_iTune[num3]];
		stringTableElement = nanoTableScript.m_pNanoTuneStringData[nanoElement.m_iTune[num3]];
		generalItemElement = generalItemTableScript.m_pItemData[nanoTuneElement.m_iReqItemID];
		stringTableElement2 = generalItemTableScript.m_pItemStringData[generalItemElement.m_iItemName];
		avatarGrowElement = avatarTableScript.m_pAvatarGrowData[iLevel];
		arrTuneInfo[1].iTuneNum = nanoElement.m_iTune[num3];
		arrTuneInfo[1].strTuneName = stringTableElement.m_strName;
		arrTuneInfo[1].strTuneDesc = stringTableElement.m_strComment;
		arrTuneInfo[1].strTuneType = stringTableElement.m_strComment1;
		arrTuneInfo[1].strTuneItem = stringTableElement2.m_strName;
		arrTuneInfo[1].iFusionMatter = avatarGrowElement.m_iReqBlob_NanoTune;
		arrTuneInfo[1].iTuneItemCnt = nanoTuneElement.m_iReqItemCount;
		arrTuneInfo[1].iTuneItem = nanoTuneElement.m_iReqItemID;
		skillElement = skillTableScript.m_pSkillData[arrTuneInfo[1].iTuneNum];
		pIconTable = skillTableScript.m_pSkillIconData[skillElement.m_iIcon];
		arrTuneInfo[1].texTuneIcon = AvatarUtil.GetIconTexture(pIconTable);
		nanoTuneElement = nanoTableScript.m_pNanoTuneData[nanoElement.m_iTune[num4]];
		stringTableElement = nanoTableScript.m_pNanoTuneStringData[nanoElement.m_iTune[num4]];
		generalItemElement = generalItemTableScript.m_pItemData[nanoTuneElement.m_iReqItemID];
		stringTableElement2 = generalItemTableScript.m_pItemStringData[generalItemElement.m_iItemName];
		avatarGrowElement = avatarTableScript.m_pAvatarGrowData[iLevel];
		arrTuneInfo[2].iTuneNum = nanoElement.m_iTune[num4];
		arrTuneInfo[2].strTuneName = stringTableElement.m_strName;
		arrTuneInfo[2].strTuneDesc = stringTableElement.m_strComment;
		arrTuneInfo[2].strTuneType = stringTableElement.m_strComment1;
		arrTuneInfo[2].strTuneItem = stringTableElement2.m_strName;
		arrTuneInfo[2].iFusionMatter = avatarGrowElement.m_iReqBlob_NanoTune;
		arrTuneInfo[2].iTuneItemCnt = nanoTuneElement.m_iReqItemCount;
		arrTuneInfo[2].iTuneItem = nanoTuneElement.m_iReqItemID;
		skillElement = skillTableScript.m_pSkillData[arrTuneInfo[2].iTuneNum];
		pIconTable = skillTableScript.m_pSkillIconData[skillElement.m_iIcon];
		arrTuneInfo[2].texTuneIcon = AvatarUtil.GetIconTexture(pIconTable);
	}
}

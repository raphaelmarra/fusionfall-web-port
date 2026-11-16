using System.Runtime.InteropServices;
using UnityEngine;

internal class CnEquip : MonoBehaviour
{
	public enum FuncType
	{
		SetEquipMode,
		ItemMove,
		UseItem,
		SetNanoInfo,
		ModeExit,
		ItemQuick,
		NanoAniEnd,
		Max
	}

	public delegate void ManagerFunc(cnEvent myevent);

	public delegate void delScroll(float fVal);

	private cnAvatarStatus status;

	private cnOwnAvatarStatus ownstatus;

	private Status bagicstatus;

	private bool bNanoCreated;

	private int iInvenMode;

	private bool bSend;

	private bool bOldLockCursor;

	private Panel_UserClothes clothe;

	private Panel_PCStuffScript stScript;

	private Panel_Equip eqScript;

	private int iDeleteItem;

	private int iHammerItem;

	private float fNanoSkillAnimationTimer;

	private bool bNanoSkillAnimation;

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[7];

	public delScroll pDelScroll;

	public GameObject TuningNano;

	private void Awake()
	{
		arrayCallFunc[0] = SetEquipMode;
		arrayCallFunc[1] = ReceiveItemMove;
		arrayCallFunc[2] = UseItem;
		arrayCallFunc[3] = SetNanoInfo;
		arrayCallFunc[4] = ModeExit;
		arrayCallFunc[5] = ReceiveItemQuick;
		arrayCallFunc[6] = ReceiveNanoAniEnd;
		clothe = GetComponent(typeof(Panel_UserClothes)) as Panel_UserClothes;
		stScript = GetComponent(typeof(Panel_PCStuffScript)) as Panel_PCStuffScript;
		eqScript = GetComponent(typeof(Panel_Equip)) as Panel_Equip;
	}

	private void Start()
	{
	}

	private void Exit()
	{
		cnEvent sendevent = new cnEvent(11, 0);
		cnEvent.SendEvent(sendevent, 10);
		Send(send: false);
		Screen.lockCursor = bOldLockCursor;
		sendevent = new cnEvent(2, 1);
		cnEvent.SendEvent(sendevent);
		SoundUtil.StopUIModeSound();
		clothe.FreeAssets();
		cnAvatarAnimation cnAvatarAnimation2 = UserContainer.GetPlayer().GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
		cnAvatarStatus cnAvatarStatus2 = UserContainer.GetPlayer().GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		if (cnAvatarAnimation2.iVehicle > 0)
		{
			cnAvatarStatus2.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: false);
		}
	}

	private void Update()
	{
		if (cnSystemMessageManager.IsSysPopUp() || bSend || GameFrame.bHelp)
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Esc))
		{
			cnEvent cnEvent2 = new cnEvent(2, 24);
			cnEvent.SendEvent(cnEvent2);
			if (!bSend && cnEvent2.iReturn == 1 && !cnSystemMessageManager.IsSysPopUp())
			{
				cnEvent2 = new cnEvent(11, 13);
				cnEvent.SendEvent(cnEvent2);
				if ((int)cnEvent2[0] == 0)
				{
					Exit();
				}
			}
		}
		if (!bSend && ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Inventory) && !cnSystemMessageManager.IsSysPopUp())
		{
			cnEvent cnEvent3 = new cnEvent(11, 13);
			cnEvent.SendEvent(cnEvent3);
			if ((int)cnEvent3[0] == 0)
			{
				Exit();
			}
		}
		clothe.SetNanoInfo();
		if (GUI.enabled && pDelScroll != null)
		{
			float fVal = Mathf.Clamp(ConfigurableInput.GetAxis(ConfigurableInput.Axis.CameraZoom), -1f, 1f) * 75f;
			pDelScroll(fVal);
		}
		if (bNanoSkillAnimation)
		{
			fNanoSkillAnimationTimer -= Time.deltaTime;
		}
		if (bNanoSkillAnimation && fNanoSkillAnimationTimer < 0f)
		{
			bNanoSkillAnimation = false;
			clothe.bNanoTuningAnimation = false;
			Object.Destroy(TuningNano);
		}
	}

	public void CloseDlg()
	{
		if (!bSend)
		{
			cnEvent cnEvent2 = new cnEvent(11, 13);
			cnEvent.SendEvent(cnEvent2);
			if ((int)cnEvent2[0] == 0)
			{
				Exit();
			}
		}
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
	}

	public void ReceivePacket(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		if (csSocketData2 == null)
		{
			return;
		}
		switch (csSocketData2.GetPacketType())
		{
		case 822083610u:
		{
			sP_FE2CL_PC_ITEM_MOVE_SUCC structT4 = csSocketData2.GetStructT<sP_FE2CL_PC_ITEM_MOVE_SUCC>(0);
			cnEvent sendevent3 = new cnEvent(11, 1);
			cnEvent.SendEvent(sendevent3, structT4.eFrom, structT4.iFromSlotNum, structT4.eTo, structT4.iToSlotNum);
			cnAvatarAnimation cnAvatarAnimation2 = UserContainer.GetPlayer().GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
			cnAvatarStatus cnAvatarStatus2 = UserContainer.GetPlayer().GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
			if (cnAvatarAnimation2.iVehicle > 0)
			{
				cnAvatarStatus2.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: false);
			}
			Send(send: false);
			myEvent.iReturn = 1;
			break;
		}
		case 822083709u:
			Logger.Log("csDefines.P_FE2CL_REP_ITEM_CHEST_OPEN_SUCC");
			Send(send: false);
			myEvent.iReturn = 1;
			break;
		case 822083710u:
			Logger.Log("csDefines.P_FE2CL_REP_ITEM_CHEST_OPEN_FAIL");
			myEvent.iReturn = 1;
			Send(send: false);
			break;
		case 822083624u:
		{
			sP_FE2CL_REP_NANO_ACTIVE_SUCC structT9 = csSocketData2.GetStructT<sP_FE2CL_REP_NANO_ACTIVE_SUCC>(0);
			Send(send: false);
			break;
		}
		case 822083667u:
		{
			sP_FE2CL_REP_PC_NANO_CREATE_SUCC structT8 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_NANO_CREATE_SUCC>(0);
			bNanoCreated = true;
			int i;
			for (i = 0; (long)i < 3L && ownstatus.iNanoSlot[i] != 0; i++)
			{
			}
			int num = 0;
			if ((long)i < 3L)
			{
				num = i;
			}
			sP_CL2FE_REQ_NANO_EQUIP sP_CL2FE_REQ_NANO_EQUIP2 = default;
			sP_CL2FE_REQ_NANO_EQUIP2.iNanoID = structT8.Nano.iID;
			sP_CL2FE_REQ_NANO_EQUIP2.iNanoSlotNum = (short)num;
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_NANO_EQUIP)), 318767117, sP_CL2FE_REQ_NANO_EQUIP2);
			Send(send: false);
			myEvent.iReturn = 1;
			break;
		}
		case 822083668u:
		{
			sP_FE2CL_REP_PC_NANO_CREATE_FAIL structT7 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_NANO_CREATE_FAIL>(0);
			Send(send: false);
			myEvent.iReturn = 1;
			break;
		}
		case 822083625u:
		{
			sP_FE2CL_REP_NANO_TUNE_SUCC structT6 = csSocketData2.GetStructT<sP_FE2CL_REP_NANO_TUNE_SUCC>(0);
			Send(send: false);
			cnEvent cnEvent5 = new cnEvent(11, 14);
			cnEvent5[0] = csSocketData2;
			cnEvent.SendEvent(cnEvent5);
			myEvent.iReturn = 1;
			NanoTuneAimation(structT6);
			break;
		}
		case 822083669u:
		{
			cnEvent cnEvent4 = new cnEvent(11, 14);
			cnEvent4[0] = csSocketData2;
			cnEvent.SendEvent(cnEvent4);
			break;
		}
		case 822083708u:
			Send(send: false);
			myEvent.iReturn = 1;
			break;
		case 822083795u:
		{
			Send(send: false);
			myEvent.iReturn = 1;
			cnEvent sendevent4 = new cnEvent(11, 6);
			cnEvent.SendEvent(sendevent4);
			break;
		}
		case 822083794u:
		{
			sP_FE2CL_REP_PC_ITEM_USE_FAIL structT5 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_ITEM_USE_FAIL>(0);
			Send(send: false);
			myEvent.iReturn = 1;
			break;
		}
		case 822083622u:
		{
			sP_FE2CL_REP_NANO_EQUIP_SUCC structT3 = csSocketData2.GetStructT<sP_FE2CL_REP_NANO_EQUIP_SUCC>(0);
			cnEvent cnEvent3 = new cnEvent(11, 14);
			cnEvent3[0] = csSocketData2;
			cnEvent.SendEvent(cnEvent3);
			if (bNanoCreated)
			{
				bNanoCreated = false;
				sP_CL2FE_REQ_NANO_ACTIVE sP_CL2FE_REQ_NANO_ACTIVE2 = default;
				sP_CL2FE_REQ_NANO_ACTIVE2.iNanoSlotNum = structT3.iNanoSlotNum;
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_NANO_ACTIVE)), 318767119, sP_CL2FE_REQ_NANO_ACTIVE2);
			}
			else if (iInvenMode != 3)
			{
			}
			Send(send: false);
			break;
		}
		case 822083623u:
		{
			sP_FE2CL_REP_NANO_UNEQUIP_SUCC structT2 = csSocketData2.GetStructT<sP_FE2CL_REP_NANO_UNEQUIP_SUCC>(0);
			Send(send: false);
			cnEvent cnEvent2 = new cnEvent(11, 14);
			cnEvent2[0] = csSocketData2;
			cnEvent.SendEvent(cnEvent2);
			break;
		}
		case 822083641u:
			Send(send: false);
			break;
		case 822083670u:
		{
			Send(send: false);
			Exit();
			cnEvent sendevent2 = new cnEvent(2, 0);
			cnEvent.SendEvent(sendevent2, 11);
			sendevent2 = new cnEvent(2, 3, 0);
			cnEvent.SendEvent(sendevent2);
			cnFirstUseSysManager.CheckCondition(30);
			break;
		}
		case 822083880u:
		{
			sP_FE2CL_REP_PC_REGIST_QUICK_SLOT_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_REP_PC_REGIST_QUICK_SLOT_SUCC>(0);
			ownstatus.quickSlot[structT.iSlotNum].iID = structT.iItemID;
			ownstatus.quickSlot[structT.iSlotNum].iType = structT.iItemType;
			cnEvent sendevent = new cnEvent(11, 1);
			cnEvent.SendEvent(sendevent, -1, 0, -1, 0);
			Send(send: false);
			break;
		}
		case 822083882u:
		case 822083883u:
			Send(send: false);
			break;
		}
	}

	private void ReceiveItemMove(cnEvent myevent)
	{
		sP_CL2FE_REQ_ITEM_MOVE sP_CL2FE_REQ_ITEM_MOVE2 = default;
		sP_CL2FE_REQ_ITEM_MOVE2.eFrom = (int)myevent[0];
		sP_CL2FE_REQ_ITEM_MOVE2.iFromSlotNum = (int)myevent[1];
		sP_CL2FE_REQ_ITEM_MOVE2.eTo = (int)myevent[2];
		sP_CL2FE_REQ_ITEM_MOVE2.iToSlotNum = (int)myevent[3];
		if (sP_CL2FE_REQ_ITEM_MOVE2.eFrom == sP_CL2FE_REQ_ITEM_MOVE2.eTo && sP_CL2FE_REQ_ITEM_MOVE2.iFromSlotNum == sP_CL2FE_REQ_ITEM_MOVE2.iToSlotNum)
		{
			return;
		}
		cnEvent cnEvent2 = new cnEvent(5, 16, 0);
		cnEvent.SendEvent(cnEvent2, sP_CL2FE_REQ_ITEM_MOVE2.eFrom, 0, sP_CL2FE_REQ_ITEM_MOVE2.iFromSlotNum);
		OCSlotEntity oCSlotEntity = (OCSlotEntity)cnEvent2[0];
		if (oCSlotEntity != null)
		{
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem = (InventoryManagerScript.PlayerInventoryItem)myevent[4];
			if (sP_CL2FE_REQ_ITEM_MOVE2.eTo == 0)
			{
				EquipItem(oCSlotEntity, sP_CL2FE_REQ_ITEM_MOVE2.iToSlotNum);
			}
			else
			{
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_ITEM_MOVE)), 318767114, sP_CL2FE_REQ_ITEM_MOVE2);
				Send(send: true);
			}
			myevent.iReturn = 1;
		}
	}

	private void ReceiveItemQuick(cnEvent myevent)
	{
		sP_CL2FE_REQ_PC_REGIST_QUICK_SLOT sP_CL2FE_REQ_PC_REGIST_QUICK_SLOT2 = default;
		sP_CL2FE_REQ_PC_REGIST_QUICK_SLOT2.iSlotNum = (int)myevent[0];
		sP_CL2FE_REQ_PC_REGIST_QUICK_SLOT2.iItemType = (short)myevent[1];
		sP_CL2FE_REQ_PC_REGIST_QUICK_SLOT2.iItemID = (short)myevent[2];
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_REGIST_QUICK_SLOT)), 318767265, sP_CL2FE_REQ_PC_REGIST_QUICK_SLOT2);
		Send(send: true);
		myevent.iReturn = 1;
	}

	private void ModeExit(cnEvent myevent)
	{
		Exit();
	}

	public void EquipItem(OCSlotEntity entity, int EquipPos)
	{
		cnEvent cnEvent2 = null;
		if (entity.Item.iItemType > 6 && entity.Item.iItemType != 10)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		switch (entity.Item.iItemType)
		{
		case 0:
			num2 = 25;
			break;
		case 1:
			num2 = 23;
			break;
		case 2:
			num2 = 22;
			break;
		case 3:
			num2 = 24;
			break;
		case 4:
			num2 = 20;
			break;
		case 5:
			num2 = 19;
			break;
		case 6:
			num2 = 17;
			break;
		case 10:
			num2 = 26;
			break;
		}
		int num3 = (entity.Item.iItemOpt >> 16) & 0xFFFF;
		if (localized.combine == eCombine.eUse && num3 > 0)
		{
			cnEvent2 = new cnEvent(1, 1);
			cnEvent.SendEvent(cnEvent2, num2, 0, entity.Item.iItemTableID);
			ItemElement itemElement = (ItemElement)cnEvent2[0];
			cnEvent2 = new cnEvent(1, 1);
			cnEvent.SendEvent(cnEvent2, num2, 0, num3);
			ItemElement itemElement2 = (ItemElement)cnEvent2[0];
			Logger.Log("statele.m_iMinreqlev " + itemElement.m_iMinReqLev);
			if (itemElement == null || itemElement2 == null)
			{
				Logger.Log("non Data");
			}
			else
			{
				if (itemElement.m_iMinReqLev > bagicstatus.iLevel)
				{
					num = 1;
				}
				if (itemElement2.m_iReqSex != 0 && itemElement2.m_iReqSex != status.iGender)
				{
					num = 2;
				}
				if (itemElement2.m_iMentor != 0 && itemElement2.m_iMentor != ownstatus.iGuide)
				{
					num = 3;
				}
			}
		}
		else
		{
			cnEvent2 = new cnEvent(1, 1);
			cnEvent.SendEvent(cnEvent2, num2, 0, entity.Item.iItemTableID);
			ItemElement itemElement3 = (ItemElement)cnEvent2[0];
			if (itemElement3 == null)
			{
				Logger.Log("non Data");
			}
			else
			{
				if (itemElement3.m_iMinReqLev > bagicstatus.iLevel)
				{
					num = 1;
				}
				if (itemElement3.m_iReqSex != 0 && itemElement3.m_iReqSex != status.iGender)
				{
					num = 2;
				}
				if (itemElement3.m_iMentor != 0 && itemElement3.m_iMentor != ownstatus.iGuide)
				{
					num = 3;
				}
			}
		}
		if (num == 0)
		{
			if (entity.SlotType == 1)
			{
				sP_CL2FE_REQ_ITEM_MOVE sP_CL2FE_REQ_ITEM_MOVE2 = default;
				sP_CL2FE_REQ_ITEM_MOVE2.eFrom = 1;
				sP_CL2FE_REQ_ITEM_MOVE2.eTo = 0;
				sP_CL2FE_REQ_ITEM_MOVE2.iFromSlotNum = entity.Colum;
				if (EquipPos == 7 && entity.Item.iItemType == 0)
				{
					sP_CL2FE_REQ_ITEM_MOVE2.iToSlotNum = 7;
				}
				else if (entity.Item.iItemType == 10)
				{
					sP_CL2FE_REQ_ITEM_MOVE2.iToSlotNum = 8;
				}
				else
				{
					sP_CL2FE_REQ_ITEM_MOVE2.iToSlotNum = entity.Item.iItemType;
				}
				if (sP_CL2FE_REQ_ITEM_MOVE2.eFrom != sP_CL2FE_REQ_ITEM_MOVE2.eTo || sP_CL2FE_REQ_ITEM_MOVE2.iFromSlotNum != sP_CL2FE_REQ_ITEM_MOVE2.iToSlotNum)
				{
					Logger.Log("Equip succ");
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_ITEM_MOVE)), 318767114, sP_CL2FE_REQ_ITEM_MOVE2);
				}
			}
			return;
		}
		Logger.Log("Equip fail");
		cnSystemMessageElement cnSystemMessageElement2 = null;
		switch (num)
		{
		case 1:
			cnSystemMessageElement2 = cnSystemMessageManager.SendSystemMessageBox(gameObject, 17, "", "", (string[])null);
			break;
		case 2:
			cnSystemMessageElement2 = ((status.iGender != 1) ? cnSystemMessageManager.SendSystemMessageBox(gameObject, 134, "", "", (string[])null) : cnSystemMessageManager.SendSystemMessageBox(gameObject, 133, "", "", (string[])null));
			break;
		case 3:
			cnSystemMessageElement2 = cnSystemMessageManager.SendSystemMessageBox(gameObject, 92, "", "", (string[])null);
			break;
		}
		if (cnSystemMessageElement2 != null)
		{
			cnSystemMessageElement2.IconTexture = entity.pIconImage;
		}
	}

	public void SetEquipMode(cnEvent recEvent)
	{
		cnEvent cnEvent2 = new cnEvent(5, 10);
		cnEvent.SendEvent(cnEvent2);
		Transform transform = (Transform)cnEvent2[0];
		ownstatus = transform.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		status = transform.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		bagicstatus = transform.GetComponent(typeof(Status)) as Status;
		bOldLockCursor = Screen.lockCursor;
		Screen.lockCursor = false;
		Send(send: false);
		SoundUtil.PlayUIModeSound();
		iInvenMode = (int)recEvent[0];
		pDelScroll = stScript.Scroll;
		switch ((eInvenMode)recEvent[0])
		{
		case eInvenMode.eInvenMode_Item:
			cnEvent2 = new cnEvent(11, 0);
			cnEvent.SendEvent(cnEvent2, 0);
			stScript.ActiveInventoryTab = 0;
			stScript.ShowWindow();
			clothe.ShowWindow();
			eqScript.ShowWindow();
			break;
		case eInvenMode.eInvenMode_NanoTuner:
			cnEvent2 = new cnEvent(11, 0);
			cnEvent.SendEvent(cnEvent2, 5, (Transform)recEvent[1]);
			stScript.ActiveInventoryTab = 1;
			stScript.ShowWindow();
			clothe.ShowWindow();
			eqScript.ShowWindow();
			break;
		}
		recEvent.iReturn = 1;
	}

	public void UseItem(cnEvent recEvent)
	{
		cnEvent cnEvent2 = new cnEvent(5, 16, 0);
		cnEvent.SendEvent(cnEvent2, 1, 0, (int)recEvent[0]);
		OCSlotEntity oCSlotEntity = (OCSlotEntity)cnEvent2[0];
		if (oCSlotEntity.Item.iItemType == 9)
		{
			sP_CL2FE_REQ_ITEM_CHEST_OPEN sP_CL2FE_REQ_ITEM_CHEST_OPEN2 = default;
			sP_CL2FE_REQ_ITEM_CHEST_OPEN2.iSlotNum = (int)recEvent[0];
			sP_CL2FE_REQ_ITEM_CHEST_OPEN2.ChestItem.iID = (short)oCSlotEntity.Item.iItemTableID;
			sP_CL2FE_REQ_ITEM_CHEST_OPEN2.ChestItem.iOpt = oCSlotEntity.Item.iItemOpt;
			sP_CL2FE_REQ_ITEM_CHEST_OPEN2.ChestItem.iType = (short)oCSlotEntity.Item.iItemType;
			sP_CL2FE_REQ_ITEM_CHEST_OPEN2.ChestItem.iTimeLimit = 0;
			sP_CL2FE_REQ_ITEM_CHEST_OPEN2.eIL = 1;
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_ITEM_CHEST_OPEN)), 318767175, sP_CL2FE_REQ_ITEM_CHEST_OPEN2);
			Send(send: true);
		}
		else if (oCSlotEntity.Item.iItemType == 7)
		{
			int num = (int)recEvent[1];
			cnEvent cnEvent3 = new cnEvent(1, 1);
			cnEvent.SendEvent(cnEvent3, 27, 0, oCSlotEntity.Item.iItemTableID);
			GeneralItemElement generalItemElement = (GeneralItemElement)cnEvent3[0];
			if (generalItemElement != null && generalItemElement.m_iItemType == 11)
			{
				byte attributes = MapAttributeTable.GetAttributes(ownstatus.transform.position);
				bool flag = false;
				bool flag2 = false;
				float height = MapAttributeTable.GetHeight(ownstatus.transform.position);
				bool flag3 = Mathf.Abs(ownstatus.transform.position.y - height) < 0.5f;
				if ((attributes & 1) != 0 && (attributes & 4) == 0 && flag3)
				{
					cnEvent2 = new cnEvent(5, 21);
					cnEvent2[0] = ownstatus.transform.position;
					cnEvent.SendEvent(cnEvent2);
					foreach (Transform value in cnEvent2.ValueList)
					{
						Status status = value.GetComponent(typeof(Status)) as Status;
						if ((status.transform.position - ownstatus.transform.position).sqrMagnitude < 1f)
						{
							cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_Ok, null, null, null, "Ather user store near");
							return;
						}
					}
					Exit();
					cnEvent sendevent = new cnEvent(2, 0);
					cnEvent.SendEvent(sendevent, 28);
					sendevent = new cnEvent(2, 3, 0);
					cnEvent.SendEvent(sendevent, 0, oCSlotEntity.Colum);
				}
				else
				{
					cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_Ok, null, null, null, "Can't open store area. " + (attributes & 1).ToString() + " " + (attributes & 4) + " " + flag3 + " " + ownstatus.transform.position.y + " " + height + " " + Mathf.Abs(transform.position.y - height) + " " + (Mathf.Abs(transform.position.y - height) < 0.5f));
				}
			}
			else
			{
				sP_CL2FE_REQ_ITEM_USE sP_CL2FE_REQ_ITEM_USE2 = default;
				sP_CL2FE_REQ_ITEM_USE2.eIL = 1;
				sP_CL2FE_REQ_ITEM_USE2.iSlotNum = (int)recEvent[0];
				if (num > 0)
				{
					int num2 = (int)recEvent[2];
					cnEvent2 = new cnEvent(1, 1);
					cnEvent.SendEvent(cnEvent2, 9, 0, ownstatus.iNanoSlot[num2]);
					NanoElement nanoElement = (NanoElement)cnEvent2[0];
					if ((generalItemElement == null || nanoElement == null) && generalItemElement.m_iStimPackAttri != nanoElement.m_iStyle + 1)
					{
						cnSystemMessageManager.SendSystemMessageBox(gameObject, 103, "", "");
						return;
					}
					sP_CL2FE_REQ_ITEM_USE2.iNanoSlot = (short)num2;
				}
				else
				{
					if (localized.cashitem == eUseCashItem.eUse)
					{
						if (generalItemElement.m_iItemType == 4)
						{
							if (GameCondition.IsItemCoolTime(generalItemElement.m_iLinkSkill))
							{
								cnEvent3 = new cnEvent(1, 0);
								cnEvent.SendEvent(cnEvent3, TableContainer.TableObject.MessageTable);
								MessageTableScript messageTableScript = (MessageTableScript)cnEvent3[0];
								CnGuiChat.AddEventString(4, ((MessageElement)messageTableScript.GetAt(0, 239)).m_szString);
								return;
							}
						}
						else if (generalItemElement.m_iItemType == 9)
						{
							cnEvent cnEvent4 = new cnEvent(5, 10);
							cnEvent.SendEvent(cnEvent4);
							Transform transform2 = (Transform)cnEvent4[0];
							cnAvatarThirdPersonMove cnAvatarThirdPersonMove2 = transform2.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
							if (GameCondition.IsEventCondition(eCondition.eC_Combat) || cnAvatarThirdPersonMove2.MoveTYPE == cnAvatarStatus.MoveType.BroomStick)
							{
								return;
							}
							cnEvent3 = new cnEvent(2, 4, 2);
							cnEvent3[0] = 19;
							cnEvent.SendEvent(cnEvent3);
							if ((bool)cnEvent3[0])
							{
								cnSystemMessageManager.SendSystemMessageBox(gameObject, 246, "", "", (string[])null);
								return;
							}
							cnOwnAvatarStatus cnOwnAvatarStatus2 = transform2.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
							if (cnOwnAvatarStatus2.bInsMap)
							{
								cnSystemMessageManager.SendSystemMessageBox(gameObject, 246, "", "", (string[])null);
								return;
							}
							Exit();
							cnEvent3 = new cnEvent(2, 0);
							cnEvent3[0] = 19;
							cnEvent.SendEvent(cnEvent3);
							cnEvent3 = new cnEvent(2, 4, 0);
							cnEvent3[0] = 19;
							cnEvent3[1] = null;
							cnEvent3[2] = true;
							cnEvent3[3] = eItemLocation.eIL_Inven;
							cnEvent3[4] = (int)recEvent[0];
							cnEvent.SendEvent(cnEvent3);
							return;
						}
					}
					sP_CL2FE_REQ_ITEM_USE2.iNanoSlot = 0;
				}
				if (localized.cashitem == eUseCashItem.eUse && generalItemElement.m_iCash != 0)
				{
					cnEvent2 = new cnEvent(1, 1);
					cnEvent.SendEvent(cnEvent2, 12, 0, generalItemElement.m_iLinkSkill);
					SkillElement skillElement = (SkillElement)cnEvent2[0];
					int skillBuff = bagicstatus.GetSkillBuff(skillElement.m_iSkillType);
					skillBuff += sP_CL2FE_REQ_ITEM_USE2.iNanoSlot;
					if (((bagicstatus.iCashSkillconditionBitFlag >> skillBuff - 1) & 1) != 0)
					{
						cnSystemMessageManager.SendSystemMessageBox(gameObject, 243, "", "");
						return;
					}
				}
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_ITEM_USE)), 318767219, sP_CL2FE_REQ_ITEM_USE2);
				Send(send: true);
			}
		}
		recEvent.iReturn = 1;
	}

	public void DeleteItem(cnEvent myevent)
	{
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem = (InventoryManagerScript.PlayerInventoryItem)myevent[1];
		iDeleteItem = playerInventoryItem.SlotID;
		cnSystemMessageElement cnSystemMessageElement2 = cnSystemMessageManager.SendSystemMessageBox(gameObject, 153, "DeleteItemOk", "", (string[])null);
		cnSystemMessageElement2.IconTexture = playerInventoryItem.icon;
		if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
		{
			cnSystemMessageElement2.iDeleteNums = playerInventoryItem.iOpt;
		}
	}

	private void DeleteItemOk()
	{
		sP_CL2FE_REQ_PC_ITEM_DELETE sP_CL2FE_REQ_PC_ITEM_DELETE2 = default;
		sP_CL2FE_REQ_PC_ITEM_DELETE2.iSlotNum = iDeleteItem;
		sP_CL2FE_REQ_PC_ITEM_DELETE2.eIL = 1;
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ITEM_DELETE)), 318767129, sP_CL2FE_REQ_PC_ITEM_DELETE2);
		Send(send: true);
	}

	public void HammerItem(cnEvent myevent)
	{
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem = (InventoryManagerScript.PlayerInventoryItem)myevent[1];
		iHammerItem = playerInventoryItem.SlotID;
		cnSystemMessageElement cnSystemMessageElement2 = cnSystemMessageManager.SendSystemMessageBox(gameObject, 257, "HammerItemOk", "", (string[])null);
		cnSystemMessageElement2.IconTexture = playerInventoryItem.icon;
	}

	private void HammerItemOk()
	{
		sP_CL2FE_REQ_PC_DISASSEMBLE_ITEM sP_CL2FE_REQ_PC_DISASSEMBLE_ITEM2 = default;
		sP_CL2FE_REQ_PC_DISASSEMBLE_ITEM2.iItemSlot = iHammerItem;
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_DISASSEMBLE_ITEM)), 318767266, sP_CL2FE_REQ_PC_DISASSEMBLE_ITEM2);
		Send(send: true);
	}

	public void SetNanoInfo(cnEvent ev)
	{
		clothe.SetNanoInfo();
	}

	private void Send(bool send)
	{
		bSend = send;
		clothe.bSend = send;
		stScript.bSend = send;
		eqScript.bSend = send;
	}

	private void ClickHelp()
	{
		cnEvent sendevent = new cnEvent(2, 21);
		if (iInvenMode == 0)
		{
			cnEvent.SendEvent(sendevent, 1);
		}
		else
		{
			cnEvent.SendEvent(sendevent, 3);
		}
	}

	private void NanoTuneAimation(sP_FE2CL_REP_NANO_TUNE_SUCC tune)
	{
		Logger.Log("NanoTuneAimation");
		sNanoInfo type = new sNanoInfo
		{
			iNanoID = tune.iNanoID
		};
		if (TuningNano == null)
		{
			TuningNano = new GameObject("TuningNano");
			TuningNano.AddComponent(typeof(NanoAnimation));
			TuningNano.AddComponent(typeof(NanoMoveControllerClone));
		}
		NanoAnimation nanoAnimation = TuningNano.GetComponent(typeof(NanoAnimation)) as NanoAnimation;
		NanoMoveControllerClone nanoMoveControllerClone = TuningNano.GetComponent(typeof(NanoMoveControllerClone)) as NanoMoveControllerClone;
		NanoTableScript nanoTableScript = (NanoTableScript)TableContainer.GetTable(9);
		if (nanoTableScript.m_pNanoData[tune.iNanoID].m_iTune[0] == tune.iSkillID)
		{
			nanoMoveControllerClone.iStartSkillAni = 1;
		}
		else if (nanoTableScript.m_pNanoData[tune.iNanoID].m_iTune[1] == tune.iSkillID)
		{
			nanoMoveControllerClone.iStartSkillAni = 2;
		}
		else if (nanoTableScript.m_pNanoData[tune.iNanoID].m_iTune[2] == tune.iSkillID)
		{
			nanoMoveControllerClone.iStartSkillAni = 3;
		}
		nanoMoveControllerClone.SetType(type);
		Transform transform = TuningNano.transform;
		Vector3 position = new Vector3(0f, 0f, -2400f);
		transform.position = position;
		clothe.cmNanoTuningAnimation.SendMessage("SetAvatar", TuningNano.transform);
		clothe.bNanoTuningAnimation = true;
	}

	private void ReceiveNanoAniEnd(cnEvent myevent)
	{
		Logger.Log("ReceiveNanoAniEnd");
		bNanoSkillAnimation = true;
		fNanoSkillAnimationTimer = 1f;
	}
}

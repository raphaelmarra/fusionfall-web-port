using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

public class cnCombiMode : MonoBehaviour
{
	public enum FuncType
	{
		InitCombiMode,
		InitCombiRuleMode,
		ReceivePacket,
		ReceiveEvent,
		SetItemAttached,
		Max
	}

	public enum CombiGUIMode
	{
		GUIMode_None,
		GUIMode_Rule,
		GUIMode_Combi
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated14
	{
		internal cnCombiMode _003C15_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated14(cnCombiMode parent)
		{
			_003C15_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CReceiveSetItemAttached_003Ec__222<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 19;
		}

		[CompilerGenerated]
		internal bool _003CReceiveSetItemAttached_003Ec__223<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 20;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated15
	{
		internal cnCombiMode _003C16_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated15(cnCombiMode parent)
		{
			_003C16_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CClearAll_003Ec__226<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 19;
		}

		[CompilerGenerated]
		internal bool _003CClearAll_003Ec__227<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 20;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated16
	{
		internal cnCombiMode _003C17_003A_003C_003ETHIS_003E;

		internal sP_FE2CL_REP_PC_ITEM_COMBINATION_SUCC _003C17_003Asucc_003E;

		public _003C_003Ec__CompilerGenerated16(cnCombiMode parent)
		{
			_003C17_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CCombinationSucc_003Ec__228<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 19 && PII.SlotID == _003C17_003Asucc_003E.iNewItemSlot;
		}

		[CompilerGenerated]
		internal bool _003CCombinationSucc_003Ec__229<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 20 && PII.SlotID == _003C17_003Asucc_003E.iStatItemSlot;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated17
	{
		internal cnCombiMode _003C18_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated17(cnCombiMode parent)
		{
			_003C18_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CCombiConfirmed_003Ec__230<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 19;
		}

		[CompilerGenerated]
		internal bool _003CCombiConfirmed_003Ec__231<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 20;
		}
	}

	public delegate void ManagerFunc(cnEvent myevent);

	public delegate void delScroll(float fVal);

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated224
	{
		internal InventoryManagerScript.PlayerInventoryItem _003C223_003ATempItem2_003E;

		internal _003C_003Ec__CompilerGenerated14 _003C223_003Ascope15_003E;

		[CompilerGenerated]
		internal bool _003CReceiveSetItemAttached_003Ec__225<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 0 && PII.ItemType == _003C223_003ATempItem2_003E.ItemType;
		}
	}

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[5];

	public delScroll pDelScroll;

	private cnGuiCombi panelCombi;

	private Panel_PCStuffScript panelInven;

	private Panel_Equip panelEquip;

	public GameObject mInventoryManager;

	private InventoryManagerScript mInventoryManagerScript;

	public Texture backFillImage;

	private bool bSend;

	private bool bOldLockCursor;

	private int iDeleteItem;

	public bool bCombiWaiting;

	public float fCombiTimer;

	public CombiGUIMode iGUIMode;

	public bool bLookItem;

	public bool bStatItem;

	public bool bCombiSucc;

	public int iLookItemError;

	public int iStatItemError;

	public Camera cNPC;

	public Camera cNPC2;

	private void Awake()
	{
		arrayCallFunc[2] = ReceivePacket;
		arrayCallFunc[0] = InitCombiMode;
		arrayCallFunc[1] = InitCombiRuleMode;
		arrayCallFunc[3] = ReceiveEvent;
		arrayCallFunc[4] = ReceiveSetItemAttached;
		panelCombi = GetComponent(typeof(cnGuiCombi)) as cnGuiCombi;
		panelInven = GetComponent(typeof(Panel_PCStuffScript)) as Panel_PCStuffScript;
		panelEquip = GetComponent(typeof(Panel_Equip)) as Panel_Equip;
		mInventoryManager = GlobalManager.GetManager(11);
		mInventoryManagerScript = (InventoryManagerScript)mInventoryManager.GetComponent(typeof(InventoryManagerScript));
	}

	public void InitCombiMode(cnEvent myevent)
	{
		SoundUtil.PlayUIModeSound();
		panelInven.ActiveInventoryTab = 0;
		panelInven.ShowWindow();
		panelEquip.ShowWindow();
		panelCombi.ShowWindow();
		myevent = new cnEvent(11, 0);
		cnEvent.SendEvent(myevent, 7);
		bOldLockCursor = Screen.lockCursor;
		Screen.lockCursor = false;
		Send(send: false);
		iGUIMode = CombiGUIMode.GUIMode_Combi;
		bLookItem = false;
		bStatItem = false;
		if (backFillImage == null)
		{
			backFillImage = AssetLoader.Load("TutorialAssets/panelback.png", typeof(Texture)) as Texture;
		}
		myevent = new cnEvent(4, 3);
		myevent[0] = 3219;
		cnEvent.SendEvent(myevent);
		if (myevent[0] != null)
		{
			Transform value = (Transform)myevent[0];
			cNPC.SendMessage("SetAvatar", value);
			cNPC2.SendMessage("SetAvatar", value);
		}
		panelCombi.iChanceLevel = -1;
		ref Color clrChance = ref panelCombi.clrChance;
		clrChance = new Color(0.15f, 0.31f, 0.5f);
		panelCombi.strChance = "NOT\nREADY";
		panelCombi.iTaros = 0;
	}

	public void InitCombiRuleMode(cnEvent myevent)
	{
		iGUIMode = CombiGUIMode.GUIMode_Rule;
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
	}

	public void ReceivePacket(cnEvent myevent)
	{
		csSocketData csSocketData2 = (csSocketData)myevent[0];
		if (csSocketData2 != null)
		{
			switch (csSocketData2.GetPacketType())
			{
			case 822083641u:
				Send(send: false);
				break;
			case 822083862u:
			{
				sP_FE2CL_REP_PC_ITEM_COMBINATION_SUCC structT2 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_ITEM_COMBINATION_SUCC>(0);
				CombinationSucc(structT2);
				break;
			}
			case 822083863u:
			{
				sP_FE2CL_REP_PC_ITEM_COMBINATION_FAIL structT = csSocketData2.GetStructT<sP_FE2CL_REP_PC_ITEM_COMBINATION_FAIL>(0);
				cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_FaileOk, gameObject, "", "", "Item Combination error. (" + structT.iErrorCode + ")");
				break;
			}
			}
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
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(11, 13);
				cnEvent.SendEvent(cnEvent2);
				if ((int)cnEvent2[0] == 0)
				{
					Exit();
				}
			}
		}
		if (panelInven.bInArea)
		{
			pDelScroll = panelInven.Scroll;
		}
		if (GUI.enabled && pDelScroll != null)
		{
			float fVal = Mathf.Clamp(ConfigurableInput.GetAxis(ConfigurableInput.Axis.CameraZoom), -1f, 1f) * 75f;
			pDelScroll(fVal);
		}
		if (bCombiWaiting)
		{
			fCombiTimer += Time.deltaTime;
			if (fCombiTimer > 4f)
			{
				bCombiWaiting = false;
				CombiConfirmed();
			}
		}
	}

	private void Send(bool send)
	{
		bSend = send;
		panelCombi.bSend = send;
		panelEquip.bSend = send;
		panelInven.bSend = send;
	}

	private void Exit()
	{
		cnEvent sendevent = new cnEvent(11, 0);
		cnEvent.SendEvent(sendevent, 10);
		Screen.lockCursor = bOldLockCursor;
		sendevent = new cnEvent(2, 1);
		cnEvent.SendEvent(sendevent);
		Send(send: false);
		SoundUtil.StopUIModeSound();
		FreeAssets();
	}

	private void FreeAssets()
	{
		DongLoader.GabageCollect();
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

	private void ReceiveSetItemAttached(cnEvent myevent)
	{
		_ = 79;
		_003C_003Ec__CompilerGenerated14 obj = new _003C_003Ec__CompilerGenerated14(this);
		obj._003C15_003A_003C_003ETHIS_003E.panelCombi.bCombiItemCannotEquip = false;
		switch ((int)myevent[0])
		{
		case 19:
			obj._003C15_003A_003C_003ETHIS_003E.bLookItem = (bool)myevent[1];
			break;
		case 20:
			obj._003C15_003A_003C_003ETHIS_003E.bStatItem = (bool)myevent[1];
			break;
		}
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem = null;
		_ = 80;
		_003C_003Ec__CompilerGenerated224 obj2 = new _003C_003Ec__CompilerGenerated224();
		obj2._003C223_003Ascope15_003E = obj;
		obj2._003C223_003ATempItem2_003E = null;
		ItemElement itemElement = null;
		ItemElement itemElement2 = null;
		if (obj._003C15_003A_003C_003ETHIS_003E.bLookItem)
		{
			playerInventoryItem = obj._003C15_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CReceiveSetItemAttached_003Ec__222<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem == null)
			{
				Debug.LogError("Inventory Item : Cannot find eSlotType_CombiLook item, Debug!");
				return;
			}
			if (playerInventoryItem.ItemType < InventoryManagerScript.sItemType.eItemType_Head)
			{
				cnEvent cnEvent2 = new cnEvent(1, 0);
				int num = 0;
				switch (playerInventoryItem.ItemType)
				{
				case InventoryManagerScript.sItemType.eItemType_Hand:
					num = 25;
					break;
				case InventoryManagerScript.sItemType.eItemType_UpperBody:
					num = 23;
					break;
				case InventoryManagerScript.sItemType.eItemType_LowerBody:
					num = 22;
					break;
				case InventoryManagerScript.sItemType.eItemType_Foot:
					num = 24;
					break;
				}
				cnEvent.SendEvent(cnEvent2, num);
				EquipmentItemTableScript equipmentItemTableScript = (EquipmentItemTableScript)cnEvent2[0];
				int num2 = (playerInventoryItem.iOpt >> 16) & 0xFFFF;
				if (num2 > 0)
				{
					itemElement = (ItemElement)equipmentItemTableScript.GetAt(0, num2);
					obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strLookName = equipmentItemTableScript.m_pItemStringData[equipmentItemTableScript.m_pItemData[num2].m_iItemName].m_strName;
					obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strLookDesc = equipmentItemTableScript.m_pItemStringData[equipmentItemTableScript.m_pItemData[num2].m_iItemName].m_strComment;
					ItemElement itemElement3 = (ItemElement)equipmentItemTableScript.GetAt(0, playerInventoryItem.iID);
					obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strLookLevel = TextManager.GetStr("LEVEL ") + itemElement3.m_iMinReqLev;
				}
				else
				{
					itemElement = (ItemElement)equipmentItemTableScript.GetAt(0, playerInventoryItem.iID);
					obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strLookName = equipmentItemTableScript.m_pItemStringData[equipmentItemTableScript.m_pItemData[playerInventoryItem.iID].m_iItemName].m_strName;
					obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strLookDesc = equipmentItemTableScript.m_pItemStringData[equipmentItemTableScript.m_pItemData[playerInventoryItem.iID].m_iItemName].m_strComment;
					obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strLookLevel = TextManager.GetStr("LEVEL ") + itemElement.m_iMinReqLev;
				}
				if (itemElement.m_iReqSex > 0 && itemElement.m_iReqSex != obj._003C15_003A_003C_003ETHIS_003E.mInventoryManagerScript.status.iGender)
				{
					obj._003C15_003A_003C_003ETHIS_003E.iLookItemError = 1;
				}
				else
				{
					obj._003C15_003A_003C_003ETHIS_003E.iLookItemError = 0;
				}
			}
			else
			{
				obj._003C15_003A_003C_003ETHIS_003E.iLookItemError = 3;
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strLookName = "";
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strLookDesc = "";
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strLookLevel = "";
			}
			obj._003C15_003A_003C_003ETHIS_003E.panelCombi.texLookIcon = playerInventoryItem.icon;
		}
		else
		{
			obj._003C15_003A_003C_003ETHIS_003E.iLookItemError = 0;
			obj._003C15_003A_003C_003ETHIS_003E.panelCombi.texLookIcon = null;
			obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strLookName = "";
			obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strLookDesc = "";
			obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strLookLevel = "";
		}
		if (obj._003C15_003A_003C_003ETHIS_003E.bStatItem)
		{
			obj2._003C223_003ATempItem2_003E = obj._003C15_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CReceiveSetItemAttached_003Ec__223<InventoryManagerScript.PlayerInventoryItem>);
			if (obj2._003C223_003ATempItem2_003E == null)
			{
				Debug.LogError("Inventory Item : Cannot find eSlotType_CombiLook item, Debug!");
				return;
			}
			if (obj2._003C223_003ATempItem2_003E.ItemType < InventoryManagerScript.sItemType.eItemType_Head)
			{
				cnEvent cnEvent3 = new cnEvent(1, 0);
				int num3 = 0;
				switch (obj2._003C223_003ATempItem2_003E.ItemType)
				{
				case InventoryManagerScript.sItemType.eItemType_Hand:
					num3 = 25;
					obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strStatType = TextManager.GetStr("Weapon");
					break;
				case InventoryManagerScript.sItemType.eItemType_UpperBody:
					num3 = 23;
					obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strStatType = TextManager.GetStr("Body");
					break;
				case InventoryManagerScript.sItemType.eItemType_LowerBody:
					num3 = 22;
					obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strStatType = TextManager.GetStr("Legs");
					break;
				case InventoryManagerScript.sItemType.eItemType_Foot:
					num3 = 24;
					obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strStatType = TextManager.GetStr("Shoes");
					break;
				}
				cnEvent.SendEvent(cnEvent3, num3);
				EquipmentItemTableScript equipmentItemTableScript2 = (EquipmentItemTableScript)cnEvent3[0];
				int num4 = (obj2._003C223_003ATempItem2_003E.iOpt >> 16) & 0xFFFF;
				ItemElement itemElement4 = null;
				if (num4 > 0)
				{
					itemElement4 = (ItemElement)equipmentItemTableScript2.GetAt(0, num4);
				}
				itemElement2 = (ItemElement)equipmentItemTableScript2.GetAt(0, obj2._003C223_003ATempItem2_003E.iID);
				if ((num4 > 0 && itemElement4.m_iMentor > 0) || itemElement2.m_iMentor > 0)
				{
					obj._003C15_003A_003C_003ETHIS_003E.iStatItemError = 1;
				}
				else if (itemElement2.m_iCashAble > 0)
				{
					obj._003C15_003A_003C_003ETHIS_003E.iStatItemError = 2;
				}
				else
				{
					obj._003C15_003A_003C_003ETHIS_003E.iStatItemError = 0;
				}
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iStatLevel = itemElement2.m_iMinReqLev;
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iStatSingle = itemElement2.m_iPointRat;
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iStatMulti = itemElement2.m_iGroupRat;
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iStatDefense = itemElement2.m_iDefenseRat;
				InventoryManagerScript.PlayerInventoryItem playerInventoryItem2 = obj._003C15_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj2._003CReceiveSetItemAttached_003Ec__225<InventoryManagerScript.PlayerInventoryItem>);
				if (playerInventoryItem2 != null)
				{
					ItemElement itemElement5 = (ItemElement)equipmentItemTableScript2.GetAt(0, playerInventoryItem2.iID);
					if (itemElement2.m_iPointRat > itemElement5.m_iPointRat)
					{
						obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrStatSingle = obj._003C15_003A_003C_003ETHIS_003E.panelCombi.colorGreen;
					}
					else if (itemElement2.m_iPointRat < itemElement5.m_iPointRat)
					{
						obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrStatSingle = obj._003C15_003A_003C_003ETHIS_003E.panelCombi.colorRed;
					}
					else
					{
						obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrStatSingle = obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrDefault;
					}
					if (itemElement2.m_iGroupRat > itemElement5.m_iGroupRat)
					{
						obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrStatMulti = obj._003C15_003A_003C_003ETHIS_003E.panelCombi.colorGreen;
					}
					else if (itemElement2.m_iGroupRat < itemElement5.m_iGroupRat)
					{
						obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrStatMulti = obj._003C15_003A_003C_003ETHIS_003E.panelCombi.colorRed;
					}
					else
					{
						obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrStatMulti = obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrDefault;
					}
					if (itemElement2.m_iDefenseRat > itemElement5.m_iDefenseRat)
					{
						obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrStatDefense = obj._003C15_003A_003C_003ETHIS_003E.panelCombi.colorGreen;
					}
					else if (itemElement2.m_iDefenseRat < itemElement5.m_iDefenseRat)
					{
						obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrStatDefense = obj._003C15_003A_003C_003ETHIS_003E.panelCombi.colorRed;
					}
					else
					{
						obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrStatDefense = obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrDefault;
					}
				}
				else
				{
					obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrStatMulti = obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrDefault;
					obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrStatSingle = obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrDefault;
					obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrStatDefense = obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrDefault;
				}
				if (obj2._003C223_003ATempItem2_003E.ItemType == InventoryManagerScript.sItemType.eItemType_Hand)
				{
					float num5 = 1f / ((float)itemElement2.m_iDelayTime * 0.1f);
					obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strStatRange = num5.ToString("0.00");
					switch (itemElement2.m_iEquipType)
					{
					case 0:
					case 1:
					case 2:
					case 3:
					case 7:
					case 8:
						obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strStatRange = TextManager.GetStr("Short");
						break;
					case 5:
					case 6:
					case 9:
					case 10:
						obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strStatRange = TextManager.GetStr("Medium");
						break;
					case 4:
					case 11:
						obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strStatRange = TextManager.GetStr("Long");
						break;
					}
				}
				else
				{
					obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strStatRange = TextManager.GetStr("N/A");
				}
			}
			else
			{
				obj._003C15_003A_003C_003ETHIS_003E.iStatItemError = 3;
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iStatLevel = 0;
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iStatSingle = 0;
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iStatMulti = 0;
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iStatDefense = 0;
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrStatMulti = obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrDefault;
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrStatSingle = obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrDefault;
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrStatDefense = obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrDefault;
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strStatRange = "";
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strStatType = "";
			}
		}
		else
		{
			obj._003C15_003A_003C_003ETHIS_003E.iStatItemError = 0;
			obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iStatLevel = 0;
			obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iStatSingle = 0;
			obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iStatMulti = 0;
			obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iStatDefense = 0;
			obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrStatMulti = obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrDefault;
			obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrStatSingle = obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrDefault;
			obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrStatDefense = obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrDefault;
			obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strStatRange = "";
			obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strStatType = "";
		}
		if (obj._003C15_003A_003C_003ETHIS_003E.bLookItem && obj._003C15_003A_003C_003ETHIS_003E.bStatItem)
		{
			if (playerInventoryItem != null && obj2._003C223_003ATempItem2_003E != null)
			{
				if (playerInventoryItem.ItemType < InventoryManagerScript.sItemType.eItemType_Head && obj2._003C223_003ATempItem2_003E.ItemType < InventoryManagerScript.sItemType.eItemType_Head)
				{
					bool flag = false;
					if (playerInventoryItem.ItemType == obj2._003C223_003ATempItem2_003E.ItemType)
					{
						if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Hand)
						{
							if (itemElement.m_iTargetMode == itemElement2.m_iTargetMode)
							{
								flag = true;
							}
						}
						else
						{
							flag = true;
						}
					}
					if (flag)
					{
						if (!obj._003C15_003A_003C_003ETHIS_003E.mInventoryManagerScript.EnableEquipCombi((int)obj2._003C223_003ATempItem2_003E.ItemType, obj2._003C223_003ATempItem2_003E.iID, obj2._003C223_003ATempItem2_003E.iOpt))
						{
							obj._003C15_003A_003C_003ETHIS_003E.panelCombi.bCombiItemCannotEquip = true;
						}
						int num6 = Math.Abs(itemElement.m_iMinReqLev - itemElement2.m_iMinReqLev);
						num6++;
						int num7 = Math.Abs(itemElement.m_iRarity - itemElement2.m_iRarity);
						CombiningElement combiningElement = (CombiningElement)TableContainer.GetTableData(35, 0, num6);
						obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iTaros = itemElement2.m_iItemPrice * combiningElement.m_iStatConstant + itemElement.m_iItemPrice * combiningElement.m_iLookConstant;
						float num8 = 0f;
						switch (num7)
						{
						case 0:
							num8 = combiningElement.m_fSameGrade;
							break;
						case 1:
							num8 = combiningElement.m_fOneGrade;
							break;
						case 2:
							num8 = combiningElement.m_fTwoGrade;
							break;
						case 3:
							num8 = combiningElement.m_fThreeGrade;
							break;
						}
						if (num8 < 10f)
						{
							obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strChance = "VERY\nLOW";
							obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iChanceLevel = 1;
							ref Color clrChance = ref obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrChance;
							clrChance = new Color(1f, 0f, 0f);
						}
						else if (num8 < 30f)
						{
							obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strChance = "LOW";
							obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iChanceLevel = 2;
							ref Color clrChance2 = ref obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrChance;
							clrChance2 = new Color(0.8f, 0.6f, 0f);
						}
						else if (num8 < 70f)
						{
							obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strChance = "MEDIUM";
							obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iChanceLevel = 3;
							ref Color clrChance3 = ref obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrChance;
							clrChance3 = new Color(1f, 1f, 0f);
						}
						else if (num8 < 90f)
						{
							obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strChance = "GOOD";
							obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iChanceLevel = 4;
							ref Color clrChance4 = ref obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrChance;
							clrChance4 = new Color(0.2f, 1f, 0f);
						}
						else if (num8 < 100f)
						{
							obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strChance = "VERY\nGOOD";
							obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iChanceLevel = 5;
							ref Color clrChance5 = ref obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrChance;
							clrChance5 = new Color(0f, 0.8f, 0.2f);
						}
					}
					else
					{
						obj._003C15_003A_003C_003ETHIS_003E.iLookItemError = 4;
						obj._003C15_003A_003C_003ETHIS_003E.iStatItemError = 4;
						obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strChance = "NOT\nPOSSIBLE";
						obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iChanceLevel = 0;
						obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iTaros = 0;
						ref Color clrChance6 = ref obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrChance;
						clrChance6 = new Color(0.6f, 0f, 0f);
					}
				}
			}
			else
			{
				Debug.LogError("LookItem or StatItem is null! Debug!");
			}
		}
		else
		{
			obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strChance = "";
			obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iChanceLevel = 0;
			obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iTaros = 0;
			ref Color clrChance7 = ref obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrChance;
			clrChance7 = new Color(0.6f, 0f, 0f);
		}
		if (!obj._003C15_003A_003C_003ETHIS_003E.bStatItem && !obj._003C15_003A_003C_003ETHIS_003E.bLookItem)
		{
			obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iChanceLevel = -1;
			ref Color clrChance8 = ref obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrChance;
			clrChance8 = new Color(0.15f, 0.31f, 0.5f);
			obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strChance = "NOT\nREADY";
			obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iTaros = 0;
		}
		else if (obj._003C15_003A_003C_003ETHIS_003E.bStatItem && !obj._003C15_003A_003C_003ETHIS_003E.bLookItem)
		{
			if (obj._003C15_003A_003C_003ETHIS_003E.iStatItemError != 0)
			{
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strChance = "NOT\nPOSSIBLE";
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iChanceLevel = 0;
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iTaros = 0;
				ref Color clrChance9 = ref obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrChance;
				clrChance9 = new Color(0.6f, 0f, 0f);
			}
			else
			{
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iChanceLevel = -1;
				ref Color clrChance10 = ref obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrChance;
				clrChance10 = new Color(0.15f, 0.31f, 0.5f);
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strChance = "NOT\nREADY";
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iTaros = 0;
			}
		}
		else if (obj._003C15_003A_003C_003ETHIS_003E.bLookItem && !obj._003C15_003A_003C_003ETHIS_003E.bStatItem)
		{
			if (obj._003C15_003A_003C_003ETHIS_003E.iLookItemError != 0)
			{
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strChance = "NOT\nPOSSIBLE";
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iChanceLevel = 0;
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iTaros = 0;
				ref Color clrChance11 = ref obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrChance;
				clrChance11 = new Color(0.6f, 0f, 0f);
			}
			else
			{
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iChanceLevel = -1;
				ref Color clrChance12 = ref obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrChance;
				clrChance12 = new Color(0.15f, 0.31f, 0.5f);
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strChance = "NOT\nREADY";
				obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iTaros = 0;
			}
		}
		else if (obj._003C15_003A_003C_003ETHIS_003E.iLookItemError != 0 || obj._003C15_003A_003C_003ETHIS_003E.iStatItemError != 0)
		{
			obj._003C15_003A_003C_003ETHIS_003E.panelCombi.strChance = "NOT\nPOSSIBLE";
			obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iChanceLevel = 0;
			obj._003C15_003A_003C_003ETHIS_003E.panelCombi.iTaros = 0;
			ref Color clrChance13 = ref obj._003C15_003A_003C_003ETHIS_003E.panelCombi.clrChance;
			clrChance13 = new Color(0.6f, 0f, 0f);
		}
	}

	public void ClearAll()
	{
		_ = 81;
		_003C_003Ec__CompilerGenerated15 obj = new _003C_003Ec__CompilerGenerated15(this);
		if (obj._003C16_003A_003C_003ETHIS_003E.bLookItem)
		{
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C16_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CClearAll_003Ec__226<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem != null)
			{
				obj._003C16_003A_003C_003ETHIS_003E.mInventoryManagerScript.DetachCombiItem(playerInventoryItem, 19);
			}
		}
		if (obj._003C16_003A_003C_003ETHIS_003E.bStatItem)
		{
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem2 = obj._003C16_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CClearAll_003Ec__227<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem2 != null)
			{
				obj._003C16_003A_003C_003ETHIS_003E.mInventoryManagerScript.DetachCombiItem(playerInventoryItem2, 20);
			}
		}
	}

	public void Combine()
	{
		if (panelCombi.iTaros > 0 && mInventoryManagerScript.ownstatus.iTaros > panelCombi.iTaros)
		{
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 254, 7, "CombiWaiting", "", (string[])null);
		}
		else
		{
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 256, "", "", (string[])null);
		}
	}

	public void CombiWaiting()
	{
		Send(send: true);
		bCombiWaiting = true;
		fCombiTimer = 0f;
		cnEvent cnEvent2 = new cnEvent(4, 3);
		cnEvent2[0] = 3219;
		cnEvent.SendEvent(cnEvent2);
		if (cnEvent2[0] != null)
		{
			Transform transform = (Transform)cnEvent2[0];
			NpcAnimation npcAnimation = transform.GetComponent(typeof(NpcAnimation)) as NpcAnimation;
			npcAnimation.SetEventAni2("in_make_out");
		}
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

	private void CombiFailed()
	{
		Send(send: false);
		ClearAll();
	}

	private void CombinationSucc(sP_FE2CL_REP_PC_ITEM_COMBINATION_SUCC succ)
	{
		_ = 82;
		_003C_003Ec__CompilerGenerated16 obj = new _003C_003Ec__CompilerGenerated16(this);
		obj._003C17_003Asucc_003E = succ;
		if (obj._003C17_003Asucc_003E.iSuccessFlag == 1)
		{
			SoundUtil.Playsound("CrocPot_success");
			obj._003C17_003A_003C_003ETHIS_003E.bCombiSucc = true;
			obj._003C17_003A_003C_003ETHIS_003E.mInventoryManagerScript.ownstatus.iTaros = obj._003C17_003Asucc_003E.iCandy;
			cnEvent cnEvent2 = new cnEvent(5, 16, 2);
			cnEvent2[0] = 1;
			cnEvent2[1] = 0;
			cnEvent2[2] = obj._003C17_003Asucc_003E.iNewItemSlot;
			cnEvent2[3] = obj._003C17_003Asucc_003E.sNewItem;
			cnEvent.SendEvent(cnEvent2);
			sItemBase sItemBase2 = default;
			cnEvent2 = new cnEvent(5, 16, 2);
			sItemBase2.iID = 0;
			cnEvent2[0] = 1;
			cnEvent2[1] = 0;
			cnEvent2[2] = obj._003C17_003Asucc_003E.iStatItemSlot;
			cnEvent2[3] = sItemBase2;
			cnEvent.SendEvent(cnEvent2);
			cnEvent2 = new cnEvent(11, 2);
			cnEvent.SendEvent(cnEvent2);
		}
		else
		{
			if (obj._003C17_003Asucc_003E.iSuccessFlag != 0)
			{
				return;
			}
			obj._003C17_003A_003C_003ETHIS_003E.Send(send: false);
			obj._003C17_003A_003C_003ETHIS_003E.mInventoryManagerScript.ownstatus.iTaros = obj._003C17_003Asucc_003E.iCandy;
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C17_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CCombinationSucc_003Ec__228<InventoryManagerScript.PlayerInventoryItem>);
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem2 = obj._003C17_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CCombinationSucc_003Ec__229<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem != null && playerInventoryItem2 != null)
			{
				cnSystemMessageElement cnSystemMessageElement2 = cnSystemMessageManager.SendSystemMessageBox(obj._003C17_003A_003C_003ETHIS_003E.gameObject, 255, 7, "CombiFailed", "", (string[])null);
				cnSystemMessageElement2.IconTexture2 = playerInventoryItem.icon;
				if (((playerInventoryItem.iOpt >> 16) & 0xFFFF) > 0)
				{
					cnSystemMessageElement2.bIconCombi2 = true;
				}
				else
				{
					cnSystemMessageElement2.bIconCombi2 = false;
				}
				cnSystemMessageElement2.IconTexture3 = playerInventoryItem2.icon;
				if (((playerInventoryItem2.iOpt >> 16) & 0xFFFF) > 0)
				{
					cnSystemMessageElement2.bIconCombi3 = true;
				}
				else
				{
					cnSystemMessageElement2.bIconCombi3 = false;
				}
			}
			else
			{
				Debug.LogError("sP_FE2CL_REP_PC_ITEM_COMBINATION_SUCC : Error! Debug!");
			}
		}
	}

	public void CombineMoreItem()
	{
		bCombiSucc = false;
		Send(send: false);
		bStatItem = false;
		bLookItem = false;
		panelCombi.iChanceLevel = -1;
		ref Color clrChance = ref panelCombi.clrChance;
		clrChance = new Color(0.15f, 0.31f, 0.5f);
		panelCombi.strChance = "NOT\nREADY";
		panelCombi.iTaros = 0;
	}

	public void GoToMyStuff()
	{
		bCombiSucc = false;
		Send(send: false);
		Exit();
		cnEvent sendevent = new cnEvent(2, 0);
		cnEvent.SendEvent(sendevent, 6);
		sendevent = new cnEvent(2, 3, 0);
		cnEvent.SendEvent(sendevent, 2);
		cnFirstUseSysManager.CheckCondition(3);
		sendevent = new cnEvent(11, 18);
		cnEvent.SendEvent(sendevent);
	}

	public void CombiConfirmed()
	{
		_ = 83;
		_003C_003Ec__CompilerGenerated17 obj = new _003C_003Ec__CompilerGenerated17(this);
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C18_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CCombiConfirmed_003Ec__230<InventoryManagerScript.PlayerInventoryItem>);
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem2 = obj._003C18_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CCombiConfirmed_003Ec__231<InventoryManagerScript.PlayerInventoryItem>);
		if (playerInventoryItem != null && playerInventoryItem2 != null)
		{
			cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_ITEM_COMBINATION
			{
				iCostumeItemSlot = playerInventoryItem.SlotID,
				iStatItemSlot = playerInventoryItem2.SlotID,
				iCashItemSlot1 = 0,
				iCashItemSlot2 = 0
			}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ITEM_COMBINATION)), iPackID: 318767256);
			obj._003C18_003A_003C_003ETHIS_003E.Send(send: true);
		}
		cnEvent cnEvent2 = new cnEvent(4, 3);
		cnEvent2[0] = 3219;
		cnEvent.SendEvent(cnEvent2);
		if (cnEvent2[0] != null)
		{
			Transform transform = (Transform)cnEvent2[0];
			NpcAnimation npcAnimation = transform.GetComponent(typeof(NpcAnimation)) as NpcAnimation;
			npcAnimation.StandMotion();
		}
	}

	private void OnGUI()
	{
		GUI.depth = 11;
		Rect position = new Rect((Screen.width - 1920) / 2, (Screen.height - 1440) / 2, 1920f, 1440f);
		GUI.DrawTexture(position, backFillImage, ScaleMode.ScaleToFit);
	}
}

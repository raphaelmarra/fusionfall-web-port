using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

public class cnEnchantMode : MonoBehaviour
{
	public enum FuncType
	{
		InitEnchantMode,
		ReceivePacket,
		ReceiveEvent,
		SetItemAttached,
		GetWpnRawInfo,
		GetArmorRawInfo,
		GetEnchantItemAttached,
		GetHelpItemInfo,
		Enchant,
		Max
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated26
	{
		internal cnEnchantMode _003C27_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated26(cnEnchantMode parent)
		{
			_003C27_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CReceiveSetItemAttached_003Ec__262<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 21;
		}

		[CompilerGenerated]
		internal bool _003CReceiveSetItemAttached_003Ec__263<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 22;
		}

		[CompilerGenerated]
		internal bool _003CReceiveSetItemAttached_003Ec__264<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 23;
		}

		[CompilerGenerated]
		internal bool _003CReceiveSetItemAttached_003Ec__265<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 24;
		}

		[CompilerGenerated]
		internal bool _003CReceiveSetItemAttached_003Ec__266<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 25;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated27
	{
		internal cnEnchantMode _003C28_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated27(cnEnchantMode parent)
		{
			_003C28_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CClearAll_003Ec__267<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 21;
		}

		[CompilerGenerated]
		internal bool _003CClearAll_003Ec__268<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 22;
		}

		[CompilerGenerated]
		internal bool _003CClearAll_003Ec__269<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 23;
		}

		[CompilerGenerated]
		internal bool _003CClearAll_003Ec__270<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 24;
		}

		[CompilerGenerated]
		internal bool _003CClearAll_003Ec__271<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 25;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated28
	{
		internal cnEnchantMode _003C29_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated28(cnEnchantMode parent)
		{
			_003C29_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CEnchant_003Ec__272<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 21;
		}

		[CompilerGenerated]
		internal bool _003CEnchant_003Ec__273<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 22;
		}

		[CompilerGenerated]
		internal bool _003CEnchant_003Ec__274<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 23;
		}

		[CompilerGenerated]
		internal bool _003CEnchant_003Ec__275<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 24;
		}

		[CompilerGenerated]
		internal bool _003CEnchant_003Ec__276<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 25;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated29
	{
		internal cnEnchantMode _003C30_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated29(cnEnchantMode parent)
		{
			_003C30_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CPreview_003Ec__277<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 21;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated30
	{
		internal cnEnchantMode _003C31_003A_003C_003ETHIS_003E;

		internal sP_FE2CL_REP_PC_ITEM_ENCHANT_SUCC _003C31_003Asucc_003E;

		public _003C_003Ec__CompilerGenerated30(cnEnchantMode parent)
		{
			_003C31_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CEnchantSucc_003Ec__278<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 0 && PII.ItemType == (InventoryManagerScript.sItemType)_003C31_003Asucc_003E.sEnchantItem.iType;
		}

		[CompilerGenerated]
		internal bool _003CEnchantSucc_003Ec__279<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 21;
		}
	}

	public delegate void ManagerFunc(cnEvent myevent);

	public delegate void delScroll(float fVal);

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[9];

	public delScroll pDelScroll;

	private cnGuiEnchant panelEnchant;

	private Panel_PCStuffScript panelInven;

	private Panel_Equip panelEquip;

	public GameObject mInventoryManager;

	private InventoryManagerScript mInventoryManagerScript;

	private bool bSend;

	private bool bOldLockCursor;

	private int iDeleteItem;

	private int iHammerItem;

	public Texture backFillImage;

	public Camera cNPC;

	public Camera cNPC2;

	public bool bItemAttached;

	public bool bWpnRawItemAttached;

	public bool bArmorRawItemAttached;

	public bool bHelpItem1Attached;

	public bool bHelpItem2Attached;

	public bool bEnchantWaiting;

	public float fEnchantTimer;

	public int iWpnMaterialNeededID;

	public int iArmorMaterialNeededID;

	public int iWpnMaterialNeededNum;

	public int iArmorMaterialNeededNum;

	public int iHelpItemID1 = 141;

	public int iHelpItemID2 = 142;

	public int iEnchantItemError;

	public int iWpnRawItemError;

	public int iArmorRawItemError;

	public cnItemDisplayInfo EnchantItemInfo = new cnItemDisplayInfo();

	public bool bEnchantSucc;

	private void Awake()
	{
		arrayCallFunc[1] = ReceivePacket;
		arrayCallFunc[0] = InitEnchantMode;
		arrayCallFunc[2] = ReceiveEvent;
		arrayCallFunc[3] = ReceiveSetItemAttached;
		arrayCallFunc[4] = ReceiveGetWpnRawInfo;
		arrayCallFunc[5] = ReceiveGetArmorRawInfo;
		arrayCallFunc[6] = ReceiveGetEnchantItemAttached;
		arrayCallFunc[7] = ReceiveGetHelpItemInfo;
		arrayCallFunc[8] = ReceiveEnchant;
		panelEnchant = GetComponent(typeof(cnGuiEnchant)) as cnGuiEnchant;
		panelInven = GetComponent(typeof(Panel_PCStuffScript)) as Panel_PCStuffScript;
		panelEquip = GetComponent(typeof(Panel_Equip)) as Panel_Equip;
		mInventoryManager = GlobalManager.GetManager(11);
		mInventoryManagerScript = (InventoryManagerScript)mInventoryManager.GetComponent(typeof(InventoryManagerScript));
	}

	public void InitEnchantMode(cnEvent myevent)
	{
		SoundUtil.PlayUIModeSound();
		panelInven.ActiveInventoryTab = 0;
		panelInven.ShowWindow();
		panelEquip.ShowWindow();
		myevent = new cnEvent(11, 0);
		cnEvent.SendEvent(myevent, 8);
		bOldLockCursor = Screen.lockCursor;
		Screen.lockCursor = false;
		Send(send: false);
		if (backFillImage == null)
		{
			backFillImage = AssetLoader.Load("TutorialAssets/panelback.png", typeof(Texture)) as Texture;
		}
		NpcIconMode npcIconMode = Object.FindObjectOfType(typeof(NpcIconMode)) as NpcIconMode;
		cNPC.SendMessage("SetAvatar", npcIconMode.pTarget);
		cNPC2.SendMessage("SetAvatar", npcIconMode.pTarget);
	}

	private void Update()
	{
		if (bEnchantWaiting)
		{
			fEnchantTimer += Time.deltaTime;
			if (fEnchantTimer > 4f)
			{
				bEnchantWaiting = false;
				Enchant();
			}
		}
	}

	private void Send(bool send)
	{
		bSend = send;
		panelEnchant.bSend = send;
		panelEquip.bSend = send;
		panelInven.bSend = send;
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
			case 822083882u:
			case 822083883u:
				Send(send: false);
				break;
			case 822083885u:
			{
				sP_FE2CL_REP_PC_ITEM_ENCHANT_SUCC structT2 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_ITEM_ENCHANT_SUCC>(0);
				Logger.Log("sP_FE2CL_REP_PC_ITEM_ENCHANT_SUCC");
				EnchantSucc(structT2);
				break;
			}
			case 822083886u:
			{
				sP_FE2CL_REP_PC_ITEM_ENCHANT_FAIL structT = csSocketData2.GetStructT<sP_FE2CL_REP_PC_ITEM_ENCHANT_FAIL>(0);
				Logger.Log("sP_FE2CL_REP_PC_ITEM_ENCHANT_FAIL");
				Send(send: false);
				break;
			}
			case 822083641u:
				Send(send: false);
				break;
			}
		}
	}

	private void OnGUI()
	{
		GUI.depth = 11;
		Rect position = new Rect((Screen.width - 1920) / 2, (Screen.height - 1440) / 2, 1920f, 1440f);
		GUI.DrawTexture(position, backFillImage, ScaleMode.ScaleToFit);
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

	private void Exit()
	{
		cnEvent sendevent = new cnEvent(11, 0);
		cnEvent.SendEvent(sendevent, 10);
		Screen.lockCursor = bOldLockCursor;
		sendevent = new cnEvent(2, 1);
		cnEvent.SendEvent(sendevent);
		Send(send: false);
		SoundUtil.StopUIModeSound();
		bItemAttached = false;
		bWpnRawItemAttached = false;
		bArmorRawItemAttached = false;
		bHelpItem1Attached = false;
		bHelpItem2Attached = false;
	}

	private void ReceiveSetItemAttached(cnEvent recEvent)
	{
		_ = 117;
		_003C_003Ec__CompilerGenerated26 obj = new _003C_003Ec__CompilerGenerated26(this);
		int num = (int)recEvent[0];
		switch (num)
		{
		case 21:
			obj._003C27_003A_003C_003ETHIS_003E.bItemAttached = (bool)recEvent[1];
			break;
		case 22:
			obj._003C27_003A_003C_003ETHIS_003E.bWpnRawItemAttached = (bool)recEvent[1];
			break;
		case 23:
			obj._003C27_003A_003C_003ETHIS_003E.bArmorRawItemAttached = (bool)recEvent[1];
			break;
		case 24:
			obj._003C27_003A_003C_003ETHIS_003E.bHelpItem1Attached = (bool)recEvent[1];
			break;
		case 25:
			obj._003C27_003A_003C_003ETHIS_003E.bHelpItem2Attached = (bool)recEvent[1];
			break;
		}
		switch (num)
		{
		case 21:
			obj._003C27_003A_003C_003ETHIS_003E.ClearAll(1);
			if (obj._003C27_003A_003C_003ETHIS_003E.bItemAttached)
			{
				InventoryManagerScript.PlayerInventoryItem playerInventoryItem3 = null;
				playerInventoryItem3 = obj._003C27_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CReceiveSetItemAttached_003Ec__262<InventoryManagerScript.PlayerInventoryItem>);
				if (playerInventoryItem3 == null)
				{
					Debug.LogError("Inventory Item : Cannot find eSlotType_Enchant item, Debug!");
					break;
				}
				cnEvent cnEvent2 = new cnEvent(1, 0);
				int num2 = 0;
				switch (playerInventoryItem3.ItemType)
				{
				case InventoryManagerScript.sItemType.eItemType_Hand:
					num2 = 25;
					break;
				case InventoryManagerScript.sItemType.eItemType_UpperBody:
					num2 = 23;
					break;
				case InventoryManagerScript.sItemType.eItemType_LowerBody:
					num2 = 22;
					break;
				case InventoryManagerScript.sItemType.eItemType_Foot:
					num2 = 24;
					break;
				}
				cnEvent.SendEvent(cnEvent2, num2);
				EquipmentItemTableScript equipmentItemTableScript = (EquipmentItemTableScript)cnEvent2[0];
				ItemElement itemElement = (ItemElement)equipmentItemTableScript.GetAt(0, playerInventoryItem3.iID);
				if (itemElement.m_iCashAble > 0)
				{
					obj._003C27_003A_003C_003ETHIS_003E.iEnchantItemError = 1;
				}
				else
				{
					obj._003C27_003A_003C_003ETHIS_003E.iEnchantItemError = 0;
				}
				obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.texEnchantItem = playerInventoryItem3.icon;
				obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strEnchantItemName = equipmentItemTableScript.m_pItemStringData[equipmentItemTableScript.m_pItemData[playerInventoryItem3.iID].m_iItemName].m_strName;
				obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strEnchantItemDesc = equipmentItemTableScript.m_pItemStringData[equipmentItemTableScript.m_pItemData[playerInventoryItem3.iID].m_iItemName].m_strComment;
				if ((playerInventoryItem3.iOpt & 0xFFFF) > 1)
				{
					obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.iEnchantLevel = playerInventoryItem3.iOpt & 0xFFFF;
				}
				else
				{
					obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.iEnchantLevel = 1;
				}
				cnEvent2 = new cnEvent(1, 1);
				cnEvent.SendEvent(cnEvent2, 38, 1, obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.iEnchantLevel + 1);
				EnchantElement enchantElement = (EnchantElement)cnEvent2[0];
				if (enchantElement.m_iClass == 0)
				{
					if (playerInventoryItem3.ItemType == InventoryManagerScript.sItemType.eItemType_Hand)
					{
						obj._003C27_003A_003C_003ETHIS_003E.iWpnMaterialNeededID = 101;
						obj._003C27_003A_003C_003ETHIS_003E.iWpnMaterialNeededNum = enchantElement.m_iWpnMatter;
						obj._003C27_003A_003C_003ETHIS_003E.iArmorMaterialNeededID = 0;
						obj._003C27_003A_003C_003ETHIS_003E.iArmorMaterialNeededNum = 0;
					}
					else
					{
						obj._003C27_003A_003C_003ETHIS_003E.iWpnMaterialNeededID = 0;
						obj._003C27_003A_003C_003ETHIS_003E.iWpnMaterialNeededNum = 0;
						obj._003C27_003A_003C_003ETHIS_003E.iArmorMaterialNeededID = 102;
						obj._003C27_003A_003C_003ETHIS_003E.iArmorMaterialNeededNum = enchantElement.m_iCostumeMatter;
					}
				}
				else
				{
					obj._003C27_003A_003C_003ETHIS_003E.iWpnMaterialNeededID = 101;
					obj._003C27_003A_003C_003ETHIS_003E.iWpnMaterialNeededNum = enchantElement.m_iWpnMatter;
					obj._003C27_003A_003C_003ETHIS_003E.iArmorMaterialNeededID = 102;
					obj._003C27_003A_003C_003ETHIS_003E.iArmorMaterialNeededNum = enchantElement.m_iCostumeMatter;
				}
				obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.iTaros = enchantElement.m_iCost;
				if (enchantElement.m_iProbability < 10)
				{
					obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.iChanceLevel = 1;
					obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strChance = obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.iChanceLevel + "(Very Low)";
				}
				else if (enchantElement.m_iProbability < 30)
				{
					obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.iChanceLevel = 2;
					obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strChance = obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.iChanceLevel + "(Low)";
				}
				else if (enchantElement.m_iProbability < 70)
				{
					obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.iChanceLevel = 3;
					obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strChance = obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.iChanceLevel + "(Medium)";
				}
				else if (enchantElement.m_iProbability < 90)
				{
					obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.iChanceLevel = 4;
					obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strChance = obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.iChanceLevel + "(High)";
				}
				else if (enchantElement.m_iProbability <= 100)
				{
					obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.iChanceLevel = 5;
					obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strChance = obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.iChanceLevel + "(Very High)";
				}
				if (obj._003C27_003A_003C_003ETHIS_003E.iWpnMaterialNeededID > 0)
				{
					cnEvent2 = new cnEvent(1, 0);
					cnEvent.SendEvent(cnEvent2, 27);
					GeneralItemTableScript generalItemTableScript = (GeneralItemTableScript)cnEvent2[0];
					GeneralItemElement generalItemElement = (GeneralItemElement)generalItemTableScript.GetAt(0, obj._003C27_003A_003C_003ETHIS_003E.iWpnMaterialNeededID);
					IconElement pIconTable = generalItemTableScript.m_pItemIconData[generalItemElement.m_iIcon];
					obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.texWpnRawItem = AvatarUtil.GetIconTexture(pIconTable);
					obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strWpnRawItemName = equipmentItemTableScript.m_pItemStringData[equipmentItemTableScript.m_pItemData[obj._003C27_003A_003C_003ETHIS_003E.iWpnMaterialNeededID].m_iItemName].m_strName;
					obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strWpnRawItemDesc = equipmentItemTableScript.m_pItemStringData[equipmentItemTableScript.m_pItemData[obj._003C27_003A_003C_003ETHIS_003E.iWpnMaterialNeededID].m_iItemName].m_strComment;
				}
				else
				{
					obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strWpnRawItemName = "";
					obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strWpnRawItemDesc = "";
				}
				if (obj._003C27_003A_003C_003ETHIS_003E.iArmorMaterialNeededID > 0)
				{
					cnEvent2 = new cnEvent(1, 0);
					cnEvent.SendEvent(cnEvent2, 27);
					GeneralItemTableScript generalItemTableScript2 = (GeneralItemTableScript)cnEvent2[0];
					GeneralItemElement generalItemElement2 = (GeneralItemElement)generalItemTableScript2.GetAt(0, obj._003C27_003A_003C_003ETHIS_003E.iArmorMaterialNeededID);
					IconElement pIconTable2 = generalItemTableScript2.m_pItemIconData[generalItemElement2.m_iIcon];
					obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.texArmorRawItem = AvatarUtil.GetIconTexture(pIconTable2);
					obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strArmorRawItemName = equipmentItemTableScript.m_pItemStringData[equipmentItemTableScript.m_pItemData[obj._003C27_003A_003C_003ETHIS_003E.iArmorMaterialNeededID].m_iItemName].m_strName;
					obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strArmorRawItemDesc = equipmentItemTableScript.m_pItemStringData[equipmentItemTableScript.m_pItemData[obj._003C27_003A_003C_003ETHIS_003E.iArmorMaterialNeededID].m_iItemName].m_strComment;
				}
				else
				{
					obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strArmorRawItemName = "";
					obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strArmorRawItemDesc = "";
				}
				cnEvent2 = new cnEvent(1, 0);
				cnEvent.SendEvent(cnEvent2, 27);
				GeneralItemTableScript generalItemTableScript3 = (GeneralItemTableScript)cnEvent2[0];
				GeneralItemElement generalItemElement3 = (GeneralItemElement)generalItemTableScript3.GetAt(0, obj._003C27_003A_003C_003ETHIS_003E.iHelpItemID1);
				IconElement pIconTable3 = generalItemTableScript3.m_pItemIconData[generalItemElement3.m_iIcon];
				obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.texHelpItem1 = AvatarUtil.GetIconTexture(pIconTable3);
				obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strHelpItemName1 = equipmentItemTableScript.m_pItemStringData[equipmentItemTableScript.m_pItemData[obj._003C27_003A_003C_003ETHIS_003E.iHelpItemID1].m_iItemName].m_strName;
				obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strHelpItemDesc1 = equipmentItemTableScript.m_pItemStringData[equipmentItemTableScript.m_pItemData[obj._003C27_003A_003C_003ETHIS_003E.iHelpItemID1].m_iItemName].m_strComment;
				generalItemElement3 = (GeneralItemElement)generalItemTableScript3.GetAt(0, obj._003C27_003A_003C_003ETHIS_003E.iHelpItemID2);
				pIconTable3 = generalItemTableScript3.m_pItemIconData[generalItemElement3.m_iIcon];
				obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.texHelpItem2 = AvatarUtil.GetIconTexture(pIconTable3);
				obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strHelpItemName2 = equipmentItemTableScript.m_pItemStringData[equipmentItemTableScript.m_pItemData[obj._003C27_003A_003C_003ETHIS_003E.iHelpItemID2].m_iItemName].m_strName;
				obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strHelpItemDesc2 = equipmentItemTableScript.m_pItemStringData[equipmentItemTableScript.m_pItemData[obj._003C27_003A_003C_003ETHIS_003E.iHelpItemID2].m_iItemName].m_strComment;
			}
			else
			{
				obj._003C27_003A_003C_003ETHIS_003E.iEnchantItemError = 0;
				obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.texEnchantItem = null;
				obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strEnchantItemName = "";
				obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strEnchantItemDesc = "";
				obj._003C27_003A_003C_003ETHIS_003E.iWpnMaterialNeededID = 0;
				obj._003C27_003A_003C_003ETHIS_003E.iWpnMaterialNeededNum = 0;
				obj._003C27_003A_003C_003ETHIS_003E.iArmorMaterialNeededID = 0;
				obj._003C27_003A_003C_003ETHIS_003E.iArmorMaterialNeededNum = 0;
				obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.iTaros = 0;
				obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.iChanceLevel = 0;
				obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strChance = "";
				obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strWpnRawItemName = "";
				obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strWpnRawItemDesc = "";
				obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strArmorRawItemName = "";
				obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strArmorRawItemDesc = "";
				obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strHelpItemName1 = "";
				obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strHelpItemDesc1 = "";
				obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strHelpItemName2 = "";
				obj._003C27_003A_003C_003ETHIS_003E.panelEnchant.strHelpItemDesc2 = "";
				obj._003C27_003A_003C_003ETHIS_003E.bWpnRawItemAttached = false;
				obj._003C27_003A_003C_003ETHIS_003E.bArmorRawItemAttached = false;
				obj._003C27_003A_003C_003ETHIS_003E.bHelpItem1Attached = false;
				obj._003C27_003A_003C_003ETHIS_003E.bHelpItem2Attached = false;
			}
			break;
		case 22:
			if (obj._003C27_003A_003C_003ETHIS_003E.bWpnRawItemAttached)
			{
				if (obj._003C27_003A_003C_003ETHIS_003E.bItemAttached)
				{
					InventoryManagerScript.PlayerInventoryItem playerInventoryItem4 = obj._003C27_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CReceiveSetItemAttached_003Ec__263<InventoryManagerScript.PlayerInventoryItem>);
					if (playerInventoryItem4 == null)
					{
						Debug.LogError("Inventory Item : Cannot find eSlotType_WpnRaw item, Debug!");
					}
					else if (playerInventoryItem4.iOpt < obj._003C27_003A_003C_003ETHIS_003E.iWpnMaterialNeededNum)
					{
						obj._003C27_003A_003C_003ETHIS_003E.iWpnRawItemError = 1;
					}
					else
					{
						obj._003C27_003A_003C_003ETHIS_003E.iWpnRawItemError = 0;
					}
				}
				else
				{
					obj._003C27_003A_003C_003ETHIS_003E.bWpnRawItemAttached = false;
					obj._003C27_003A_003C_003ETHIS_003E.iWpnRawItemError = 0;
				}
			}
			else
			{
				obj._003C27_003A_003C_003ETHIS_003E.iWpnRawItemError = 0;
			}
			break;
		case 23:
			if (obj._003C27_003A_003C_003ETHIS_003E.bArmorRawItemAttached)
			{
				if (obj._003C27_003A_003C_003ETHIS_003E.bItemAttached)
				{
					InventoryManagerScript.PlayerInventoryItem playerInventoryItem5 = obj._003C27_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CReceiveSetItemAttached_003Ec__264<InventoryManagerScript.PlayerInventoryItem>);
					if (playerInventoryItem5 == null)
					{
						Debug.LogError("Inventory Item : Cannot find eSlotType_ArmorRaw item, Debug!");
					}
					else if (playerInventoryItem5.iOpt < obj._003C27_003A_003C_003ETHIS_003E.iArmorMaterialNeededNum)
					{
						obj._003C27_003A_003C_003ETHIS_003E.iArmorRawItemError = 1;
					}
					else
					{
						obj._003C27_003A_003C_003ETHIS_003E.iArmorRawItemError = 0;
					}
				}
				else
				{
					obj._003C27_003A_003C_003ETHIS_003E.bArmorRawItemAttached = false;
					obj._003C27_003A_003C_003ETHIS_003E.iArmorRawItemError = 0;
				}
			}
			else
			{
				obj._003C27_003A_003C_003ETHIS_003E.iArmorRawItemError = 0;
			}
			break;
		case 24:
			if (!obj._003C27_003A_003C_003ETHIS_003E.bHelpItem1Attached)
			{
				break;
			}
			if (obj._003C27_003A_003C_003ETHIS_003E.bItemAttached)
			{
				InventoryManagerScript.PlayerInventoryItem playerInventoryItem2 = obj._003C27_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CReceiveSetItemAttached_003Ec__265<InventoryManagerScript.PlayerInventoryItem>);
				if (playerInventoryItem2 == null)
				{
					Debug.LogError("Inventory Item : Cannot find eSlotType_EnchantHelp1 item, Debug!");
				}
			}
			else
			{
				obj._003C27_003A_003C_003ETHIS_003E.bHelpItem1Attached = false;
			}
			break;
		case 25:
			if (!obj._003C27_003A_003C_003ETHIS_003E.bHelpItem2Attached)
			{
				break;
			}
			if (obj._003C27_003A_003C_003ETHIS_003E.bItemAttached)
			{
				InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C27_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CReceiveSetItemAttached_003Ec__266<InventoryManagerScript.PlayerInventoryItem>);
				if (playerInventoryItem == null)
				{
					Debug.LogError("Inventory Item : Cannot find eSlotType_EnchantHelp2 item, Debug!");
				}
			}
			else
			{
				obj._003C27_003A_003C_003ETHIS_003E.bHelpItem2Attached = false;
			}
			break;
		}
	}

	private void ReceiveGetWpnRawInfo(cnEvent myevent)
	{
		myevent[0] = iWpnMaterialNeededID;
		myevent[1] = iWpnMaterialNeededNum;
	}

	private void ReceiveGetArmorRawInfo(cnEvent myevent)
	{
		myevent[0] = iArmorMaterialNeededID;
		myevent[1] = iArmorMaterialNeededNum;
	}

	public void ClearAll(int iCode)
	{
		_ = 118;
		_003C_003Ec__CompilerGenerated27 obj = new _003C_003Ec__CompilerGenerated27(this);
		if (iCode == 0 && obj._003C28_003A_003C_003ETHIS_003E.bItemAttached)
		{
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C28_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CClearAll_003Ec__267<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem != null)
			{
				obj._003C28_003A_003C_003ETHIS_003E.mInventoryManagerScript.DetachEnchantItem(playerInventoryItem, 21);
			}
		}
		if (obj._003C28_003A_003C_003ETHIS_003E.bWpnRawItemAttached)
		{
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem2 = obj._003C28_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CClearAll_003Ec__268<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem2 != null)
			{
				obj._003C28_003A_003C_003ETHIS_003E.mInventoryManagerScript.DetachEnchantItem(playerInventoryItem2, 22);
			}
		}
		if (obj._003C28_003A_003C_003ETHIS_003E.bArmorRawItemAttached)
		{
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem3 = obj._003C28_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CClearAll_003Ec__269<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem3 != null)
			{
				obj._003C28_003A_003C_003ETHIS_003E.mInventoryManagerScript.DetachEnchantItem(playerInventoryItem3, 23);
			}
		}
		if (obj._003C28_003A_003C_003ETHIS_003E.bHelpItem1Attached)
		{
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem4 = obj._003C28_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CClearAll_003Ec__270<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem4 != null)
			{
				obj._003C28_003A_003C_003ETHIS_003E.mInventoryManagerScript.DetachEnchantItem(playerInventoryItem4, 24);
			}
		}
		if (obj._003C28_003A_003C_003ETHIS_003E.bHelpItem2Attached)
		{
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem5 = obj._003C28_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CClearAll_003Ec__271<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem5 != null)
			{
				obj._003C28_003A_003C_003ETHIS_003E.mInventoryManagerScript.DetachEnchantItem(playerInventoryItem5, 25);
			}
		}
	}

	private void ReceiveGetEnchantItemAttached(cnEvent myevent)
	{
		myevent[0] = bItemAttached;
	}

	private void ReceiveGetHelpItemInfo(cnEvent myevent)
	{
		myevent[0] = iHelpItemID1;
		myevent[1] = iHelpItemID2;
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

	public void Enchant()
	{
		_ = 119;
		_003C_003Ec__CompilerGenerated28 obj = new _003C_003Ec__CompilerGenerated28(this);
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C29_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CEnchant_003Ec__272<InventoryManagerScript.PlayerInventoryItem>);
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem2 = obj._003C29_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CEnchant_003Ec__273<InventoryManagerScript.PlayerInventoryItem>);
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem3 = obj._003C29_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CEnchant_003Ec__274<InventoryManagerScript.PlayerInventoryItem>);
		if (playerInventoryItem != null && (playerInventoryItem2 != null || playerInventoryItem3 != null))
		{
			sP_CL2FE_REQ_PC_ITEM_ENCHANT sP_CL2FE_REQ_PC_ITEM_ENCHANT2 = new sP_CL2FE_REQ_PC_ITEM_ENCHANT
			{
				iEnchantItemSlot = playerInventoryItem.SlotID
			};
			if (playerInventoryItem2 != null)
			{
				sP_CL2FE_REQ_PC_ITEM_ENCHANT2.iWeaponMaterialItemSlot = playerInventoryItem2.SlotID;
			}
			else
			{
				sP_CL2FE_REQ_PC_ITEM_ENCHANT2.iWeaponMaterialItemSlot = -1;
			}
			if (playerInventoryItem3 != null)
			{
				sP_CL2FE_REQ_PC_ITEM_ENCHANT2.iDefenceMaterialItemSlot = playerInventoryItem3.SlotID;
			}
			else
			{
				sP_CL2FE_REQ_PC_ITEM_ENCHANT2.iDefenceMaterialItemSlot = -1;
			}
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem4 = obj._003C29_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CEnchant_003Ec__275<InventoryManagerScript.PlayerInventoryItem>);
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem5 = obj._003C29_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CEnchant_003Ec__276<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem4 != null)
			{
				sP_CL2FE_REQ_PC_ITEM_ENCHANT2.iCashItemSlot1 = playerInventoryItem4.SlotID;
			}
			else
			{
				sP_CL2FE_REQ_PC_ITEM_ENCHANT2.iCashItemSlot1 = -1;
			}
			if (playerInventoryItem5 != null)
			{
				sP_CL2FE_REQ_PC_ITEM_ENCHANT2.iCashItemSlot2 = playerInventoryItem5.SlotID;
			}
			else
			{
				sP_CL2FE_REQ_PC_ITEM_ENCHANT2.iCashItemSlot2 = -1;
			}
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ITEM_ENCHANT)), 318767268, sP_CL2FE_REQ_PC_ITEM_ENCHANT2);
			obj._003C29_003A_003C_003ETHIS_003E.Send(send: true);
		}
		NpcIconMode npcIconMode = Object.FindObjectOfType(typeof(NpcIconMode)) as NpcIconMode;
		NpcAnimation npcAnimation = npcIconMode.pTarget.GetComponent(typeof(NpcAnimation)) as NpcAnimation;
		npcAnimation.StandMotion();
	}

	public void Preview()
	{
		_ = 120;
		_003C_003Ec__CompilerGenerated29 obj = new _003C_003Ec__CompilerGenerated29(this);
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C30_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CPreview_003Ec__277<InventoryManagerScript.PlayerInventoryItem>);
		Transform player = UserContainer.GetPlayer();
		cnOwnAvatarStatus cnOwnAvatarStatus2 = player.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		playerInventoryItem.iOpt++;
		Rect pos = new Rect(-1f, -1f, 0f, 0f);
		PopupControll.Popup(9, 21, pos, 7, playerInventoryItem, cnOwnAvatarStatus2, obj._003C30_003A_003C_003ETHIS_003E.mInventoryManagerScript);
	}

	public void ReceiveEnchant(cnEvent myevent)
	{
		EnchantReady();
	}

	public void EnchantConfirmed()
	{
		Send(send: true);
		bEnchantWaiting = true;
		fEnchantTimer = 0f;
		NpcIconMode npcIconMode = Object.FindObjectOfType(typeof(NpcIconMode)) as NpcIconMode;
		NpcAnimation npcAnimation = npcIconMode.pTarget.GetComponent(typeof(NpcAnimation)) as NpcAnimation;
		npcAnimation.SetEventAni2("in_make_out");
	}

	public void EnchantReady()
	{
		Transform player = UserContainer.GetPlayer();
		cnOwnAvatarStatus cnOwnAvatarStatus2 = player.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		if (cnOwnAvatarStatus2.iTaros >= panelEnchant.iTaros)
		{
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 254, "EnchantConfirmed", "", (string[])null);
		}
		else
		{
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 256, "", "", (string[])null);
		}
	}

	private void EnchantSucc(sP_FE2CL_REP_PC_ITEM_ENCHANT_SUCC succ)
	{
		_ = 121;
		_003C_003Ec__CompilerGenerated30 obj = new _003C_003Ec__CompilerGenerated30(this);
		obj._003C31_003Asucc_003E = succ;
		if (obj._003C31_003Asucc_003E.iSuccessFlag == 1)
		{
			SoundUtil.Playsound("CrocPot_success");
			obj._003C31_003A_003C_003ETHIS_003E.bEnchantSucc = true;
			obj._003C31_003A_003C_003ETHIS_003E.mInventoryManagerScript.ownstatus.iTaros = obj._003C31_003Asucc_003E.iCandy;
			cnEvent cnEvent2 = new cnEvent(5, 16, 2);
			cnEvent2[0] = 1;
			cnEvent2[1] = 0;
			cnEvent2[2] = obj._003C31_003Asucc_003E.iEnchantItemSlot;
			cnEvent2[3] = obj._003C31_003Asucc_003E.sEnchantItem;
			Logger.Log("sP_FE2CL_REP_PC_ITEM_ENCHANT_SUCC " + obj._003C31_003Asucc_003E.iEnchantItemSlot + " " + obj._003C31_003Asucc_003E.sEnchantItem.iID + " " + obj._003C31_003Asucc_003E.sEnchantItem.iOpt);
			cnEvent.SendEvent(cnEvent2);
			if (obj._003C31_003Asucc_003E.iWeaponMaterialItemSlot != -1)
			{
				cnEvent2 = new cnEvent(5, 16, 2);
				cnEvent2[0] = 1;
				cnEvent2[1] = 0;
				cnEvent2[2] = obj._003C31_003Asucc_003E.iWeaponMaterialItemSlot;
				cnEvent2[3] = obj._003C31_003Asucc_003E.sWeaponMaterialItem;
				cnEvent.SendEvent(cnEvent2);
			}
			if (obj._003C31_003Asucc_003E.iDefenceMaterialItemSlot != -1)
			{
				cnEvent2 = new cnEvent(5, 16, 2);
				cnEvent2[0] = 1;
				cnEvent2[1] = 0;
				cnEvent2[2] = obj._003C31_003Asucc_003E.iDefenceMaterialItemSlot;
				cnEvent2[3] = obj._003C31_003Asucc_003E.sDefenceMaterialItem;
				cnEvent.SendEvent(cnEvent2);
			}
			cnEvent2 = new cnEvent(11, 2);
			cnEvent.SendEvent(cnEvent2);
			obj._003C31_003A_003C_003ETHIS_003E.EnchantItemInfo.SetData(obj._003C31_003Asucc_003E.sEnchantItem.iType, obj._003C31_003Asucc_003E.sEnchantItem.iID, obj._003C31_003Asucc_003E.sEnchantItem.iOpt);
			obj._003C31_003A_003C_003ETHIS_003E.panelEnchant.iEnchantLevel = (obj._003C31_003Asucc_003E.sEnchantItem.iOpt & 0xFFFF) - 1;
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C31_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CEnchantSucc_003Ec__278<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem != null)
			{
				obj._003C31_003A_003C_003ETHIS_003E.panelEnchant.clrStatMulti = obj._003C31_003A_003C_003ETHIS_003E.panelEnchant.clrDefault;
				obj._003C31_003A_003C_003ETHIS_003E.panelEnchant.clrStatSingle = obj._003C31_003A_003C_003ETHIS_003E.panelEnchant.clrDefault;
				obj._003C31_003A_003C_003ETHIS_003E.panelEnchant.clrStatDefense = obj._003C31_003A_003C_003ETHIS_003E.panelEnchant.clrDefault;
			}
			else
			{
				obj._003C31_003A_003C_003ETHIS_003E.panelEnchant.clrStatMulti = obj._003C31_003A_003C_003ETHIS_003E.panelEnchant.clrDefault;
				obj._003C31_003A_003C_003ETHIS_003E.panelEnchant.clrStatSingle = obj._003C31_003A_003C_003ETHIS_003E.panelEnchant.clrDefault;
				obj._003C31_003A_003C_003ETHIS_003E.panelEnchant.clrStatDefense = obj._003C31_003A_003C_003ETHIS_003E.panelEnchant.clrDefault;
			}
		}
		else if (obj._003C31_003Asucc_003E.iSuccessFlag == 0)
		{
			SoundUtil.Playsound("CrocPot_fail");
			obj._003C31_003A_003C_003ETHIS_003E.Send(send: false);
			obj._003C31_003A_003C_003ETHIS_003E.mInventoryManagerScript.ownstatus.iTaros = obj._003C31_003Asucc_003E.iCandy;
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem2 = obj._003C31_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CEnchantSucc_003Ec__279<InventoryManagerScript.PlayerInventoryItem>);
			int num = 0;
			if (playerInventoryItem2 != null)
			{
				num = playerInventoryItem2.iOpt & 0xFFFF;
			}
			cnEvent cnEvent3 = new cnEvent(5, 16, 2);
			cnEvent3[0] = 1;
			cnEvent3[1] = 0;
			cnEvent3[2] = obj._003C31_003Asucc_003E.iEnchantItemSlot;
			cnEvent3[3] = obj._003C31_003Asucc_003E.sEnchantItem;
			Logger.Log("sP_FE2CL_REP_PC_ITEM_ENCHANT_SUCC " + obj._003C31_003Asucc_003E.iEnchantItemSlot + " " + obj._003C31_003Asucc_003E.sEnchantItem.iID + " " + obj._003C31_003Asucc_003E.sEnchantItem.iOpt);
			cnEvent.SendEvent(cnEvent3);
			cnEvent3 = new cnEvent(5, 16, 2);
			cnEvent3[0] = 1;
			cnEvent3[1] = 0;
			cnEvent3[2] = obj._003C31_003Asucc_003E.iWeaponMaterialItemSlot;
			cnEvent3[3] = obj._003C31_003Asucc_003E.sWeaponMaterialItem;
			cnEvent.SendEvent(cnEvent3);
			cnEvent3 = new cnEvent(5, 16, 2);
			cnEvent3[0] = 1;
			cnEvent3[1] = 0;
			cnEvent3[2] = obj._003C31_003Asucc_003E.iDefenceMaterialItemSlot;
			cnEvent3[3] = obj._003C31_003Asucc_003E.sDefenceMaterialItem;
			cnEvent.SendEvent(cnEvent3);
			cnEvent3 = new cnEvent(11, 2);
			cnEvent.SendEvent(cnEvent3);
			int num2 = num - (obj._003C31_003Asucc_003E.sEnchantItem.iOpt & 0xFFFF);
			cnSystemMessageManager.SendSystemMessageBox(obj._003C31_003A_003C_003ETHIS_003E.gameObject, 259, "EnchantFailed", "", num2.ToString());
		}
	}

	public void EnchantMoreItem()
	{
		bEnchantSucc = false;
		Send(send: false);
		bItemAttached = false;
		bWpnRawItemAttached = false;
		bArmorRawItemAttached = false;
		bHelpItem1Attached = false;
		bHelpItem2Attached = false;
	}

	public void GoToMyStuff()
	{
		bEnchantSucc = false;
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

	private void EnchantFailed()
	{
		Send(send: false);
		ClearAll(0);
		bItemAttached = false;
		bWpnRawItemAttached = false;
		bArmorRawItemAttached = false;
		bHelpItem1Attached = false;
		bHelpItem2Attached = false;
	}
}

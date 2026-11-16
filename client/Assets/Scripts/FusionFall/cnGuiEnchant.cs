using System.Runtime.CompilerServices;
using UnityEngine;

public class cnGuiEnchant : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated31
	{
		internal cnGuiEnchant _003C32_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated31(cnGuiEnchant parent)
		{
			_003C32_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CDoEnchantWnd_003Ec__280<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 21;
		}

		[CompilerGenerated]
		internal bool _003CDoEnchantWnd_003Ec__281<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 22;
		}

		[CompilerGenerated]
		internal bool _003CDoEnchantWnd_003Ec__282<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 23;
		}

		[CompilerGenerated]
		internal bool _003CDoEnchantWnd_003Ec__283<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 24;
		}

		[CompilerGenerated]
		internal bool _003CDoEnchantWnd_003Ec__284<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 25;
		}
	}

	public bool bSend;

	private cnEnchantMode enchantmode;

	public GameObject mInventoryManager;

	private InventoryManagerScript mInventoryManagerScript;

	public GUISkin skinCurSkin;

	public Texture texEnchantBG;

	public Texture texBlackShade;

	public Texture2D texEnchantItem;

	public string strEnchantItemName = "";

	public string strEnchantItemDesc = "";

	public Texture texWpnRawItem;

	public string strWpnRawItemName = "";

	public string strWpnRawItemDesc = "";

	public Texture texArmorRawItem;

	public string strArmorRawItemName = "";

	public string strArmorRawItemDesc = "";

	public Texture texHelpItem1;

	public string strHelpItemName1 = "";

	public string strHelpItemDesc1 = "";

	public Texture texHelpItem2;

	public string strHelpItemName2 = "";

	public string strHelpItemDesc2 = "";

	public string strChance = "";

	public int iChanceLevel;

	public int iTaros;

	public Texture texXMark;

	public int iEnchantLevel;

	public Color clrStatSingle;

	public Color clrStatMulti;

	public Color clrStatDefense;

	public Color clrDefault;

	public Texture texEchantWaitingProgress;

	public cnGuiEnchant()
	{
		ref Color reference = ref clrDefault;
		reference = new Color(204f, 255f, 255f);
		clrDefault = clrDefault;
	}

	private void Awake()
	{
		enchantmode = (cnEnchantMode)GetComponent(typeof(cnEnchantMode));
		mInventoryManager = GlobalManager.GetManager(11);
		mInventoryManagerScript = (InventoryManagerScript)mInventoryManager.GetComponent(typeof(InventoryManagerScript));
	}

	private void Update()
	{
	}

	private void OnGUI()
	{
		GUI.skin = skinCurSkin;
		if (bSend || GameFrame.bHelp)
		{
			GUI.enabled = false;
		}
		GUI.depth = 9;
		if (mInventoryManagerScript.PopupWindowIsModal)
		{
			GUI.enabled = false;
		}
		if (cnSystemMessageManager.IsSysPopUp() || PopupControll.IsShowPopup())
		{
			GUI.enabled = false;
		}
		DoEnchantWnd();
		if (enchantmode.bEnchantSucc)
		{
			DoEnchantSucc();
		}
		if (enchantmode.bEnchantWaiting)
		{
			DoEnchantWaiting();
		}
	}

	private void DoEnchantWnd()
	{
		_ = 122;
		_003C_003Ec__CompilerGenerated31 obj = new _003C_003Ec__CompilerGenerated31(this);
		Rect position = new Rect((Screen.width - 1036) / 2, (Screen.height - 653) / 2, 585f, 653f);
		GUI.BeginGroup(position);
		Rect position2 = new Rect(15f, 19f, 481f, 600f);
		GUI.DrawTexture(position2, obj._003C32_003A_003C_003ETHIS_003E.texEnchantBG);
		Rect position3 = new Rect(28f, 28f, 299f, 16f);
		GUI.Label(position3, TextManager.GetStr("ITEM ENCHANT"), "Jeff12LightBlue");
		Rect position4 = new Rect(28f, 38f, 327f, 49f);
		GUI.Label(position4, TextManager.GetStr("Select an item. We'll display your chance for a successful enchant."), "Cha12Yellow");
		Rect position5 = new Rect(355f, 2f, 148f, 147f);
		AvatarUtil.DrawCamera(position5, obj._003C32_003A_003C_003ETHIS_003E.enchantmode.cNPC);
		Rect position6 = new Rect(28f, 155f, 150f, 20f);
		GUI.Label(position6, TextManager.GetStr("Item to enchant"), "Cha12Yellow");
		Rect position7 = new Rect(28f, 268f, 110f, 20f);
		GUI.Label(position7, TextManager.GetStr("Items needed"), "Cha12Yellow");
		Rect position8 = new Rect(28f, 390f, 110f, 20f);
		GUI.Label(position8, TextManager.GetStr("Helping items"), "Cha12Yellow");
		Rect position9 = new Rect(100f, 519f, 143f, 25f);
		GUI.Label(position9, TextManager.GetStr("CHANCE"), "Jeff12LightBlueRight");
		Rect position10 = new Rect(365f, 519f, 112f, 25f);
		GUI.Label(position10, TextManager.GetStr("TAROS"), "Jeff12LightBlueRight");
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CDoEnchantWnd_003Ec__280<InventoryManagerScript.PlayerInventoryItem>);
		if (playerInventoryItem != null)
		{
			GUIStyle style = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlot;
			if (!obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.EnableEquip((int)playerInventoryItem.ItemType, playerInventoryItem.iID, playerInventoryItem.iOpt))
			{
				style = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.redItemBox;
			}
			if (obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0)
			{
				Logger.Log("ItemAttached-Drag");
				Color color = new Color(1f, 1f, 1f, 0.5f);
				GUI.color = color;
				InventoryManagerScript inventoryManagerScript = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript;
				Rect position11 = new Rect(28f, 189f, 64f, 64f);
				inventoryManagerScript.DragButton(position11, new GUIContent(playerInventoryItem.icon), style, playerInventoryItem, mIsDraggable: true, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
				if (localized.combine == eCombine.eUse)
				{
					short num = (short)(playerInventoryItem.iOpt >> 16);
					if (num > 0)
					{
						Rect position12 = new Rect(64f, 225f, 26f, 26f);
						GUI.Label(position12, "", "CIcon");
					}
				}
				if ((playerInventoryItem.iOpt & 0xFFFF) > 1)
				{
					int num2 = playerInventoryItem.iOpt & 0xFFFF;
					num2--;
					Rect position13 = new Rect(28f, 241f, 25f, 12f);
					GUI.Label(position13, "+" + num2, "EnchantLevel");
				}
				Color color2 = new Color(1f, 1f, 1f);
				GUI.color = color2;
			}
			else
			{
				Logger.Log("ItemAttached");
				InventoryManagerScript inventoryManagerScript2 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript;
				Rect position14 = new Rect(28f, 189f, 64f, 64f);
				inventoryManagerScript2.DragButton(position14, new GUIContent(playerInventoryItem.icon), style, playerInventoryItem, mIsDraggable: true, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
				if (localized.combine == eCombine.eUse)
				{
					short num3 = (short)(playerInventoryItem.iOpt >> 16);
					if (num3 > 0)
					{
						Rect position15 = new Rect(64f, 225f, 26f, 26f);
						GUI.Label(position15, "", "CIcon");
					}
				}
				if ((playerInventoryItem.iOpt & 0xFFFF) > 1)
				{
					int num4 = playerInventoryItem.iOpt & 0xFFFF;
					num4--;
					Rect position16 = new Rect(28f, 241f, 25f, 12f);
					GUI.Label(position16, "+" + num4, "EnchantLevel");
				}
			}
		}
		else if (obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0)
		{
			Color backgroundColor = new Color(0.7f, 0.7f, 0.7f);
			GUI.backgroundColor = backgroundColor;
			InventoryManagerScript inventoryManagerScript3 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript;
			Rect position17 = new Rect(28f, 189f, 64f, 64f);
			inventoryManagerScript3.DragButton(position17, new GUIContent(""), obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(21, 0, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
			Color backgroundColor2 = new Color(1f, 1f, 1f);
			GUI.backgroundColor = backgroundColor2;
		}
		else
		{
			InventoryManagerScript inventoryManagerScript4 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript;
			Rect position18 = new Rect(28f, 189f, 64f, 64f);
			inventoryManagerScript4.DragButton(position18, new GUIContent(""), obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(21, 0, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
		}
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem2 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CDoEnchantWnd_003Ec__281<InventoryManagerScript.PlayerInventoryItem>);
		if (playerInventoryItem2 != null)
		{
			GUIStyle fFSlot = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlot;
			if (obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0)
			{
				Logger.Log("ItemAttached-Drag");
				Color color3 = new Color(1f, 1f, 1f, 0.5f);
				GUI.color = color3;
				InventoryManagerScript inventoryManagerScript5 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript;
				Rect position19 = new Rect(28f, 302f, 64f, 64f);
				inventoryManagerScript5.DragButton(position19, new GUIContent(playerInventoryItem2.icon), fFSlot, playerInventoryItem2, mIsDraggable: true, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
				Rect position20 = new Rect(33f, 307f, 64f, 64f);
				GUI.Label(position20, playerInventoryItem2.iOpt.ToString());
				Color color4 = new Color(1f, 1f, 1f);
				GUI.color = color4;
			}
			else
			{
				Logger.Log("ItemAttached");
				InventoryManagerScript inventoryManagerScript6 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript;
				Rect position21 = new Rect(28f, 302f, 64f, 64f);
				inventoryManagerScript6.DragButton(position21, new GUIContent(playerInventoryItem2.icon), fFSlot, playerInventoryItem2, mIsDraggable: true, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
				Rect position22 = new Rect(33f, 307f, 64f, 64f);
				GUI.Label(position22, playerInventoryItem2.iOpt.ToString());
			}
		}
		else if (obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0)
		{
			Color backgroundColor3 = new Color(0.7f, 0.7f, 0.7f);
			GUI.backgroundColor = backgroundColor3;
			InventoryManagerScript inventoryManagerScript7 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript;
			Rect position23 = new Rect(28f, 302f, 64f, 64f);
			inventoryManagerScript7.DragButton(position23, new GUIContent(""), obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(22, 0, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
			Color backgroundColor4 = new Color(1f, 1f, 1f);
			GUI.backgroundColor = backgroundColor4;
		}
		else
		{
			InventoryManagerScript inventoryManagerScript8 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript;
			Rect position24 = new Rect(28f, 302f, 64f, 64f);
			inventoryManagerScript8.DragButton(position24, new GUIContent(""), obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(22, 0, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
		}
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem3 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CDoEnchantWnd_003Ec__282<InventoryManagerScript.PlayerInventoryItem>);
		if (playerInventoryItem3 != null)
		{
			GUIStyle fFSlot2 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlot;
			if (obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0)
			{
				Logger.Log("ItemAttached-Drag");
				Color color5 = new Color(1f, 1f, 1f, 0.5f);
				GUI.color = color5;
				InventoryManagerScript inventoryManagerScript9 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript;
				Rect position25 = new Rect(273f, 302f, 64f, 64f);
				inventoryManagerScript9.DragButton(position25, new GUIContent(playerInventoryItem3.icon), fFSlot2, playerInventoryItem3, mIsDraggable: true, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
				Rect position26 = new Rect(278f, 307f, 64f, 64f);
				GUI.Label(position26, playerInventoryItem3.iOpt.ToString());
				Color color6 = new Color(1f, 1f, 1f);
				GUI.color = color6;
			}
			else
			{
				Logger.Log("ItemAttached");
				InventoryManagerScript inventoryManagerScript10 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript;
				Rect position27 = new Rect(273f, 302f, 64f, 64f);
				inventoryManagerScript10.DragButton(position27, new GUIContent(playerInventoryItem3.icon), fFSlot2, playerInventoryItem3, mIsDraggable: true, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
				Rect position28 = new Rect(278f, 307f, 64f, 64f);
				GUI.Label(position28, playerInventoryItem3.iOpt.ToString());
			}
		}
		else if (obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0)
		{
			Color backgroundColor5 = new Color(0.7f, 0.7f, 0.7f);
			GUI.backgroundColor = backgroundColor5;
			InventoryManagerScript inventoryManagerScript11 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript;
			Rect position29 = new Rect(273f, 302f, 64f, 64f);
			inventoryManagerScript11.DragButton(position29, new GUIContent(""), obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(23, 0, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
			Color backgroundColor6 = new Color(1f, 1f, 1f);
			GUI.backgroundColor = backgroundColor6;
		}
		else
		{
			InventoryManagerScript inventoryManagerScript12 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript;
			Rect position30 = new Rect(273f, 302f, 64f, 64f);
			inventoryManagerScript12.DragButton(position30, new GUIContent(""), obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(23, 0, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
		}
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem4 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CDoEnchantWnd_003Ec__283<InventoryManagerScript.PlayerInventoryItem>);
		if (playerInventoryItem4 != null)
		{
			GUIStyle fFSlot3 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlot;
			if (obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0)
			{
				Logger.Log("ItemAttached-Drag");
				Color color7 = new Color(1f, 1f, 1f, 0.5f);
				GUI.color = color7;
				InventoryManagerScript inventoryManagerScript13 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript;
				Rect position31 = new Rect(28f, 425f, 64f, 64f);
				inventoryManagerScript13.DragButton(position31, new GUIContent(playerInventoryItem4.icon), fFSlot3, playerInventoryItem4, mIsDraggable: true, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
				Color color8 = new Color(1f, 1f, 1f);
				GUI.color = color8;
			}
			else
			{
				Logger.Log("ItemAttached");
				InventoryManagerScript inventoryManagerScript14 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript;
				Rect position32 = new Rect(28f, 425f, 64f, 64f);
				inventoryManagerScript14.DragButton(position32, new GUIContent(playerInventoryItem4.icon), fFSlot3, playerInventoryItem4, mIsDraggable: true, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
			}
		}
		else if (obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0)
		{
			Color backgroundColor7 = new Color(0.7f, 0.7f, 0.7f);
			GUI.backgroundColor = backgroundColor7;
			InventoryManagerScript inventoryManagerScript15 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript;
			Rect position33 = new Rect(28f, 425f, 64f, 64f);
			inventoryManagerScript15.DragButton(position33, new GUIContent(""), obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(24, 0, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
			Color backgroundColor8 = new Color(1f, 1f, 1f);
			GUI.backgroundColor = backgroundColor8;
		}
		else
		{
			InventoryManagerScript inventoryManagerScript16 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript;
			Rect position34 = new Rect(28f, 425f, 64f, 64f);
			inventoryManagerScript16.DragButton(position34, new GUIContent(""), obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(24, 0, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
		}
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem5 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CDoEnchantWnd_003Ec__284<InventoryManagerScript.PlayerInventoryItem>);
		if (playerInventoryItem5 != null)
		{
			GUIStyle fFSlot4 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlot;
			if (obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0)
			{
				Logger.Log("ItemAttached-Drag");
				Color color9 = new Color(1f, 1f, 1f, 0.5f);
				GUI.color = color9;
				InventoryManagerScript inventoryManagerScript17 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript;
				Rect position35 = new Rect(273f, 425f, 64f, 64f);
				inventoryManagerScript17.DragButton(position35, new GUIContent(playerInventoryItem5.icon), fFSlot4, playerInventoryItem5, mIsDraggable: true, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
				Color color10 = new Color(1f, 1f, 1f);
				GUI.color = color10;
			}
			else
			{
				Logger.Log("ItemAttached");
				InventoryManagerScript inventoryManagerScript18 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript;
				Rect position36 = new Rect(273f, 425f, 64f, 64f);
				inventoryManagerScript18.DragButton(position36, new GUIContent(playerInventoryItem5.icon), fFSlot4, playerInventoryItem, mIsDraggable: true, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
			}
		}
		else if (obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0)
		{
			Color backgroundColor9 = new Color(0.7f, 0.7f, 0.7f);
			GUI.backgroundColor = backgroundColor9;
			InventoryManagerScript inventoryManagerScript19 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript;
			Rect position37 = new Rect(273f, 425f, 64f, 64f);
			inventoryManagerScript19.DragButton(position37, new GUIContent(""), obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(25, 0, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
			Color backgroundColor10 = new Color(1f, 1f, 1f);
			GUI.backgroundColor = backgroundColor10;
		}
		else
		{
			InventoryManagerScript inventoryManagerScript20 = obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript;
			Rect position38 = new Rect(273f, 425f, 64f, 64f);
			inventoryManagerScript20.DragButton(position38, new GUIContent(""), obj._003C32_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(25, 0, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
		}
		if (obj._003C32_003A_003C_003ETHIS_003E.enchantmode.bItemAttached)
		{
			if (obj._003C32_003A_003C_003ETHIS_003E.enchantmode.iEnchantItemError == 0)
			{
				Rect position39 = new Rect(100f, 192f, 100f, 60f);
				GUI.Label(position39, obj._003C32_003A_003C_003ETHIS_003E.strEnchantItemName, "Jeff8LightBlueLeft");
				Rect position40 = new Rect(100f, 219f, 380f, 40f);
				GUI.Label(position40, obj._003C32_003A_003C_003ETHIS_003E.strEnchantItemDesc, "Cha10SkyBlue");
				Rect position41 = new Rect(100f, 545f, 143f, 20f);
				GUI.Label(position41, obj._003C32_003A_003C_003ETHIS_003E.strChance, "Cha12YellowRight");
				Rect position42 = new Rect(365f, 545f, 112f, 20f);
				GUI.Label(position42, obj._003C32_003A_003C_003ETHIS_003E.iTaros.ToString(), "Cha12YellowRight");
				if (obj._003C32_003A_003C_003ETHIS_003E.enchantmode.iWpnMaterialNeededID == 0)
				{
					Color color11 = new Color(0.3f, 0.3f, 0.3f);
					GUI.color = color11;
					Rect position43 = new Rect(29f, 303f, 62f, 62f);
					GUI.DrawTexture(position43, obj._003C32_003A_003C_003ETHIS_003E.texXMark);
					Color color12 = new Color(1f, 1f, 1f);
					GUI.color = color12;
				}
				else if (obj._003C32_003A_003C_003ETHIS_003E.enchantmode.bWpnRawItemAttached)
				{
					if (obj._003C32_003A_003C_003ETHIS_003E.enchantmode.iWpnRawItemError == 0)
					{
						Rect position44 = new Rect(100f, 304f, 100f, 60f);
						GUI.Label(position44, obj._003C32_003A_003C_003ETHIS_003E.strWpnRawItemName, "Jeff8LightBlueLeft");
						Rect position45 = new Rect(100f, 331f, 130f, 40f);
						GUI.Label(position45, obj._003C32_003A_003C_003ETHIS_003E.strWpnRawItemDesc, "Cha10SkyBlue");
					}
					else
					{
						Rect position46 = new Rect(95f, 300f, 147f, 68f);
						GUI.Label(position46, "", "RawCover2");
						Rect position47 = new Rect(115f, 326f, 120f, 37f);
						GUI.Label(position47, TextManager.GetStr("Item is not enough. Please check again."), "Cha10Blue");
					}
				}
				else
				{
					Color color13 = new Color(0.3f, 0.3f, 0.3f);
					GUI.color = color13;
					if ((bool)obj._003C32_003A_003C_003ETHIS_003E.texWpnRawItem)
					{
						Rect position48 = new Rect(28f, 302f, 64f, 64f);
						GUI.DrawTexture(position48, obj._003C32_003A_003C_003ETHIS_003E.texWpnRawItem);
					}
					Rect position49 = new Rect(100f, 304f, 100f, 60f);
					GUI.Label(position49, obj._003C32_003A_003C_003ETHIS_003E.strWpnRawItemName, "Jeff8LightBlueLeft");
					Rect position50 = new Rect(100f, 331f, 130f, 40f);
					GUI.Label(position50, obj._003C32_003A_003C_003ETHIS_003E.strWpnRawItemDesc, "Cha10SkyBlue");
					Color color14 = new Color(1f, 1f, 1f);
					GUI.color = color14;
					Rect position51 = new Rect(28f, 302f, 64f, 64f);
					GUI.Label(position51, obj._003C32_003A_003C_003ETHIS_003E.enchantmode.iWpnMaterialNeededNum.ToString(), "Jeff40LightBlue");
				}
				if (obj._003C32_003A_003C_003ETHIS_003E.enchantmode.iArmorMaterialNeededID == 0)
				{
					Color color15 = new Color(0.3f, 0.3f, 0.3f);
					GUI.color = color15;
					Rect position52 = new Rect(274f, 303f, 62f, 62f);
					GUI.DrawTexture(position52, obj._003C32_003A_003C_003ETHIS_003E.texXMark);
					Color color16 = new Color(1f, 1f, 1f);
					GUI.color = color16;
				}
				else if (obj._003C32_003A_003C_003ETHIS_003E.enchantmode.bArmorRawItemAttached)
				{
					if (obj._003C32_003A_003C_003ETHIS_003E.enchantmode.iArmorRawItemError == 0)
					{
						Rect position53 = new Rect(345f, 304f, 100f, 60f);
						GUI.Label(position53, obj._003C32_003A_003C_003ETHIS_003E.strArmorRawItemName, "Jeff8LightBlueLeft");
						Rect position54 = new Rect(345f, 331f, 130f, 40f);
						GUI.Label(position54, obj._003C32_003A_003C_003ETHIS_003E.strArmorRawItemDesc, "Cha10SkyBlue");
					}
					else
					{
						Rect position55 = new Rect(340f, 300f, 147f, 68f);
						GUI.Label(position55, "", "RawCover2");
						Rect position56 = new Rect(365f, 326f, 120f, 37f);
						GUI.Label(position56, TextManager.GetStr("Item is not enough. Please check again."), "Cha10Blue");
					}
				}
				else
				{
					Color color17 = new Color(0.3f, 0.3f, 0.3f);
					GUI.color = color17;
					if ((bool)obj._003C32_003A_003C_003ETHIS_003E.texArmorRawItem)
					{
						Rect position57 = new Rect(273f, 302f, 64f, 64f);
						GUI.DrawTexture(position57, obj._003C32_003A_003C_003ETHIS_003E.texWpnRawItem);
					}
					Rect position58 = new Rect(345f, 304f, 100f, 60f);
					GUI.Label(position58, obj._003C32_003A_003C_003ETHIS_003E.strArmorRawItemName, "Jeff8LightBlueLeft");
					Rect position59 = new Rect(345f, 331f, 130f, 40f);
					GUI.Label(position59, obj._003C32_003A_003C_003ETHIS_003E.strArmorRawItemDesc, "Cha10SkyBlue");
					Color color18 = new Color(1f, 1f, 1f);
					GUI.color = color18;
					Rect position60 = new Rect(273f, 302f, 64f, 64f);
					GUI.Label(position60, obj._003C32_003A_003C_003ETHIS_003E.enchantmode.iArmorMaterialNeededNum.ToString(), "Jeff40LightBlue");
				}
				if (obj._003C32_003A_003C_003ETHIS_003E.enchantmode.bHelpItem1Attached)
				{
					Rect position61 = new Rect(100f, 427f, 100f, 60f);
					GUI.Label(position61, obj._003C32_003A_003C_003ETHIS_003E.strHelpItemName1, "Jeff8LightBlueLeft");
					Rect position62 = new Rect(100f, 451f, 130f, 40f);
					GUI.Label(position62, obj._003C32_003A_003C_003ETHIS_003E.strHelpItemDesc1, "Cha10SkyBlue");
				}
				else
				{
					Color color19 = new Color(0.3f, 0.3f, 0.3f);
					GUI.color = color19;
					if ((bool)obj._003C32_003A_003C_003ETHIS_003E.texHelpItem1)
					{
						Rect position63 = new Rect(28f, 425f, 64f, 64f);
						GUI.DrawTexture(position63, obj._003C32_003A_003C_003ETHIS_003E.texHelpItem1);
					}
					Rect position64 = new Rect(100f, 427f, 100f, 60f);
					GUI.Label(position64, obj._003C32_003A_003C_003ETHIS_003E.strHelpItemName1, "Jeff8LightBlueLeft");
					Rect position65 = new Rect(100f, 451f, 130f, 40f);
					GUI.Label(position65, obj._003C32_003A_003C_003ETHIS_003E.strHelpItemDesc1, "Cha10SkyBlue");
					Color color20 = new Color(1f, 1f, 1f);
					GUI.color = color20;
				}
				if (obj._003C32_003A_003C_003ETHIS_003E.enchantmode.bHelpItem2Attached)
				{
					Rect position66 = new Rect(345f, 427f, 100f, 60f);
					GUI.Label(position66, obj._003C32_003A_003C_003ETHIS_003E.strHelpItemName2, "Jeff8LightBlueLeft");
					Rect position67 = new Rect(345f, 451f, 130f, 40f);
					GUI.Label(position67, obj._003C32_003A_003C_003ETHIS_003E.strHelpItemDesc2, "Cha10SkyBlue");
				}
				else
				{
					Color color21 = new Color(0.3f, 0.3f, 0.3f);
					GUI.color = color21;
					if ((bool)obj._003C32_003A_003C_003ETHIS_003E.texHelpItem1)
					{
						Rect position68 = new Rect(273f, 425f, 64f, 64f);
						GUI.DrawTexture(position68, obj._003C32_003A_003C_003ETHIS_003E.texHelpItem2);
					}
					Rect position69 = new Rect(345f, 427f, 100f, 60f);
					GUI.Label(position69, obj._003C32_003A_003C_003ETHIS_003E.strHelpItemName2, "Jeff8LightBlueLeft");
					Rect position70 = new Rect(345f, 451f, 130f, 40f);
					GUI.Label(position70, obj._003C32_003A_003C_003ETHIS_003E.strHelpItemDesc2, "Cha10SkyBlue");
					Color color22 = new Color(1f, 1f, 1f);
					GUI.color = color22;
				}
			}
			else if (obj._003C32_003A_003C_003ETHIS_003E.enchantmode.iEnchantItemError == 0)
			{
				Rect position71 = new Rect(100f, 190f, 385f, 68f);
				GUI.Label(position71, "", "ItemCover");
				Rect position72 = new Rect(142f, 200f, 325f, 46f);
				GUI.Label(position72, TextManager.GetStr("Warning%sThis item cannot be enchanted.", "\n"), "Char12Blue");
				Rect position73 = new Rect(16f, 266f, 479f, 237f);
				GUI.Label(position73, "", "RawCover");
				Rect position74 = new Rect(115f, 384f, 280f, 20f);
				GUI.Label(position74, TextManager.GetStr("Please Select Item to Enchant First."), "Char12Blue");
			}
		}
		else
		{
			Rect position75 = new Rect(16f, 266f, 479f, 237f);
			GUI.Label(position75, "", "RawCover");
			Rect position76 = new Rect(115f, 384f, 280f, 20f);
			GUI.Label(position76, TextManager.GetStr("Please Select Item to Enchant First."), "Char12Blue");
		}
		if (obj._003C32_003A_003C_003ETHIS_003E.enchantmode.bItemAttached && obj._003C32_003A_003C_003ETHIS_003E.enchantmode.iEnchantItemError == 0)
		{
			Rect position77 = new Rect(24f, 585f, 142f, 24f);
			if (GUI.Button(position77, TextManager.GetStr("PREVIEW")))
			{
				obj._003C32_003A_003C_003ETHIS_003E.enchantmode.Preview();
			}
		}
		else
		{
			bool flag = GUI.enabled;
			GUI.enabled = false;
			Rect position78 = new Rect(24f, 585f, 142f, 24f);
			GUI.Button(position78, TextManager.GetStr("PREVIEW"));
			GUI.enabled = flag;
		}
		if (obj._003C32_003A_003C_003ETHIS_003E.enchantmode.bItemAttached || obj._003C32_003A_003C_003ETHIS_003E.enchantmode.bWpnRawItemAttached || obj._003C32_003A_003C_003ETHIS_003E.enchantmode.bArmorRawItemAttached || obj._003C32_003A_003C_003ETHIS_003E.enchantmode.bHelpItem1Attached || obj._003C32_003A_003C_003ETHIS_003E.enchantmode.bHelpItem2Attached)
		{
			Rect position79 = new Rect(185f, 585f, 142f, 24f);
			if (GUI.Button(position79, TextManager.GetStr("CLEAR")))
			{
				obj._003C32_003A_003C_003ETHIS_003E.enchantmode.ClearAll(0);
			}
		}
		else
		{
			bool flag2 = GUI.enabled;
			GUI.enabled = false;
			Rect position80 = new Rect(185f, 585f, 142f, 24f);
			GUI.Button(position80, TextManager.GetStr("CLEAR"));
			GUI.enabled = flag2;
		}
		bool flag3 = true;
		if (obj._003C32_003A_003C_003ETHIS_003E.enchantmode.bItemAttached && obj._003C32_003A_003C_003ETHIS_003E.enchantmode.iEnchantItemError == 0)
		{
			if (obj._003C32_003A_003C_003ETHIS_003E.enchantmode.iWpnMaterialNeededID > 0)
			{
				if (obj._003C32_003A_003C_003ETHIS_003E.enchantmode.bWpnRawItemAttached)
				{
					if (obj._003C32_003A_003C_003ETHIS_003E.enchantmode.iWpnRawItemError != 0)
					{
						flag3 = false;
					}
				}
				else
				{
					flag3 = false;
				}
			}
			if (obj._003C32_003A_003C_003ETHIS_003E.enchantmode.iArmorMaterialNeededID > 0)
			{
				if (obj._003C32_003A_003C_003ETHIS_003E.enchantmode.bArmorRawItemAttached)
				{
					if (obj._003C32_003A_003C_003ETHIS_003E.enchantmode.iArmorRawItemError != 0)
					{
						flag3 = false;
					}
				}
				else
				{
					flag3 = false;
				}
			}
		}
		else
		{
			flag3 = false;
		}
		if (flag3)
		{
			Rect position81 = new Rect(345f, 585f, 142f, 24f);
			if (GUI.Button(position81, TextManager.GetStr("ENCHANT")))
			{
				obj._003C32_003A_003C_003ETHIS_003E.enchantmode.EnchantReady();
			}
		}
		else
		{
			bool flag4 = GUI.enabled;
			GUI.enabled = false;
			Rect position82 = new Rect(345f, 585f, 142f, 24f);
			GUI.Button(position82, TextManager.GetStr("ENCHANT"));
			GUI.enabled = flag4;
		}
		GUI.EndGroup();
	}

	private void DoEnchantWaiting()
	{
		bool flag = GUI.enabled;
		GUI.enabled = true;
		GUI.depth = 6;
		Color white = Color.white;
		white.a = 0.75f;
		GUI.color = white;
		Rect position = new Rect(0f, 0f, Screen.width, Screen.height);
		GUI.DrawTexture(position, texBlackShade);
		GUI.color = Color.white;
		Rect position2 = new Rect((float)(Screen.width - 434) * 0.5f, (float)(Screen.height - 435) * 0.5f, 434f, 435f);
		GUI.BeginGroup(position2, "", "EnchantWaiting");
		Rect position3 = new Rect(12f, 386f, 414f, 13f);
		position3.width *= enchantmode.fEnchantTimer / 4f;
		GUI.DrawTexture(position3, texEchantWaitingProgress);
		GUI.color = Color.black;
		Rect position4 = new Rect(25f, 20f, 170f, 22f);
		GUI.Label(position4, TextManager.GetStr("Enchanting...."), "Cha12Yellow");
		GUI.color = Color.white;
		Rect position5 = new Rect(18f, 69f, 403f, 288f);
		AvatarUtil.DrawCamera(position5, enchantmode.cNPC2);
		GUI.EndGroup();
	}

	private void DoEnchantSucc()
	{
		bool flag = GUI.enabled;
		GUI.enabled = true;
		GUI.depth = 6;
		Color white = Color.white;
		white.a = 0.75f;
		GUI.color = white;
		Rect position = new Rect(0f, 0f, Screen.width, Screen.height);
		GUI.DrawTexture(position, texBlackShade);
		GUI.color = Color.white;
		Rect position2 = new Rect((float)(Screen.width - 352) * 0.5f, (float)(Screen.height - 550) * 0.5f, 352f, 550f);
		GUI.BeginGroup(position2, "", "CombiSucc");
		Rect position3 = new Rect(10f, 10f, 64f, 64f);
		GUI.Label(position3, "", "CombiNpc");
		Rect position4 = new Rect(80f, 7f, 98f, 18f);
		GUI.Label(position4, TextManager.GetStr("HOORAY!"), "Jeff12SkyBlue");
		Rect position5 = new Rect(80f, 28f, 250f, 36f);
		GUI.Label(position5, TextManager.GetStr("Enchant was a success! Your new item is ready and piping hot."), "Cha10LightBlueLeft");
		Rect position6 = new Rect(38f, 102f, 60f, 60f);
		GUI.DrawTexture(position6, texEnchantItem);
		Rect position7 = new Rect(38f, 151f, 25f, 12f);
		GUI.Label(position7, "+" + iEnchantLevel, "EnchantLevel");
		Rect position8 = new Rect(106f, 101f, 201f, 25f);
		GUI.Label(position8, enchantmode.EnchantItemInfo.Name, "Jeff8LightBlueLeft");
		GUI.color = Color.yellow;
		Rect position9 = new Rect(106f, 138f, 81f, 14f);
		GUI.Label(position9, TextManager.GetStr("LEVEL ") + enchantmode.EnchantItemInfo.iLevel, "Jeff8LightBlueLeft");
		GUI.color = Color.white;
		Rect position10 = new Rect(32f, 180f, 285f, 40f);
		GUI.Label(position10, enchantmode.EnchantItemInfo.Description, "Cha10SkyBlue");
		GUI.color = clrStatSingle;
		Rect position11 = new Rect(58f, 305f, 59f, 14f);
		GUI.Label(position11, enchantmode.EnchantItemInfo.iPointRat.ToString(), "Jeff8LightBlue");
		GUI.color = Color.white;
		GUI.color = clrStatMulti;
		Rect position12 = new Rect(146f, 305f, 59f, 14f);
		GUI.Label(position12, enchantmode.EnchantItemInfo.iGroupRat.ToString(), "Jeff8LightBlue");
		GUI.color = Color.white;
		GUI.color = clrStatDefense;
		Rect position13 = new Rect(236f, 305f, 59f, 14f);
		GUI.Label(position13, enchantmode.EnchantItemInfo.iDefenseRat.ToString(), "Jeff8LightBlue");
		GUI.color = Color.white;
		Rect position14 = new Rect(127f, 348f, 27f, 14f);
		GUI.Label(position14, TextManager.GetStr("Type"), "Cha10SkyBlue");
		Rect position15 = new Rect(120f, 368f, 34f, 14f);
		GUI.Label(position15, TextManager.GetStr("Range"), "Cha10SkyBlue");
		Rect position16 = new Rect(122f, 389f, 32f, 14f);
		GUI.Label(position16, TextManager.GetStr("Rarity"), "Cha10SkyBlue");
		Rect position17 = new Rect(66f, 408f, 88f, 14f);
		GUI.Label(position17, TextManager.GetStr("Trade Availability"), "Cha10SkyBlue");
		Color color = new Color(204f, 255f, 255f);
		GUI.color = color;
		Rect position18 = new Rect(168f, 348f, 115f, 14f);
		GUI.Label(position18, enchantmode.EnchantItemInfo.TypeName, "Cha10LightBlue");
		Rect position19 = new Rect(168f, 368f, 115f, 14f);
		GUI.Label(position19, enchantmode.EnchantItemInfo.RateOfFire, "Cha10LightBlue");
		Rect position20 = new Rect(168f, 388f, 115f, 14f);
		GUI.Label(position20, enchantmode.EnchantItemInfo.Rarity, "Cha10LightBlue");
		Rect position21 = new Rect(168f, 408f, 115f, 14f);
		GUI.Label(position21, enchantmode.EnchantItemInfo.Trade, "Cha10LightBlue");
		GUI.color = Color.white;
		Rect position22 = new Rect(70f, 478f, 210f, 25f);
		if (GUI.Button(position22, TextManager.GetStr("ENCHANT MORE ITEMS")))
		{
			enchantmode.EnchantMoreItem();
		}
		Rect position23 = new Rect(70f, 513f, 210f, 25f);
		if (GUI.Button(position23, TextManager.GetStr("GO TO MY STUFF")))
		{
			enchantmode.GoToMyStuff();
		}
		GUI.EndGroup();
		GUI.enabled = flag;
	}
}

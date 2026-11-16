using System.Runtime.CompilerServices;
using UnityEngine;

public class cnGuiCombi : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated18
	{
		internal cnGuiCombi _003C19_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated18(cnGuiCombi parent)
		{
			_003C19_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CDoCombiWnd_003Ec__232<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 19;
		}

		[CompilerGenerated]
		internal bool _003CDoCombiWnd_003Ec__233<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 20;
		}
	}

	public bool bSend;

	public Texture texBlackShade;

	public Texture texCombiWndBG;

	public GUISkin skinCurSkin;

	private cnCombiMode combimode;

	public GameObject mInventoryManager;

	private InventoryManagerScript mInventoryManagerScript;

	public Color clrDefault;

	public Color colorGreen;

	public Color colorRed;

	public Texture2D texLookIcon;

	public string strLookName;

	public string strLookDesc;

	public string strLookLevel;

	public int iStatLevel;

	public int iStatSingle;

	public Color clrStatSingle;

	public int iStatMulti;

	public Color clrStatMulti;

	public int iStatDefense;

	public Color clrStatDefense;

	public string strStatType;

	public string strStatRange;

	public string strStatRarity;

	public string strStatTrade;

	public string strChance;

	public int iChanceLevel;

	public int iTaros;

	public bool bCombiItemCannotEquip;

	public Color clrChance;

	public cnGuiCombi()
	{
		ref Color reference = ref clrDefault;
		reference = new Color(204f, 255f, 255f);
		clrDefault = clrDefault;
		ref Color reference2 = ref colorGreen;
		reference2 = new Color(0f, 1f, 0f);
		colorGreen = colorGreen;
		ref Color reference3 = ref colorRed;
		reference3 = new Color(0.9f, 0.2f, 0f);
		colorRed = colorRed;
		strLookName = "";
		strLookDesc = "";
		strLookLevel = "";
		clrStatSingle = Color.white;
		clrStatMulti = Color.white;
		clrStatDefense = Color.white;
		strStatType = "";
		strStatRange = "";
		strStatRarity = "Special";
		strStatTrade = "Non-tradable";
		strChance = "";
		clrChance = Color.white;
	}

	private void Awake()
	{
		combimode = (cnCombiMode)GetComponent(typeof(cnCombiMode));
		mInventoryManager = GlobalManager.GetManager(11);
		mInventoryManagerScript = (InventoryManagerScript)mInventoryManager.GetComponent(typeof(InventoryManagerScript));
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
		if (combimode.iGUIMode == cnCombiMode.CombiGUIMode.GUIMode_Combi)
		{
			if ((bool)texCombiWndBG)
			{
				Rect position = new Rect((Screen.width - 1036) / 2, (Screen.height - 653) / 2, 585f, 653f);
				GUI.DrawTexture(position, texCombiWndBG, ScaleMode.ScaleToFit);
			}
			DoCombiWnd();
			if (combimode.bCombiSucc)
			{
				DoCombiSucc();
			}
			if (combimode.bCombiWaiting)
			{
				DoCombiWaiting();
			}
		}
		else if (combimode.iGUIMode != cnCombiMode.CombiGUIMode.GUIMode_Rule)
		{
		}
	}

	public void ShowWindow()
	{
	}

	public void FreeAssets()
	{
		if (combimode.backFillImage != null)
		{
			combimode.backFillImage = null;
		}
	}

	private void DoCombiWnd()
	{
		_ = 84;
		_003C_003Ec__CompilerGenerated18 obj = new _003C_003Ec__CompilerGenerated18(this);
		Rect position = new Rect((Screen.width - 1036) / 2, (Screen.height - 653) / 2, 585f, 653f);
		GUI.BeginGroup(position);
		Rect position2 = new Rect(363f, 2f, 143f, 128f);
		AvatarUtil.DrawCamera(position2, obj._003C19_003A_003C_003ETHIS_003E.combimode.cNPC);
		Rect position3 = new Rect(28f, 19f, 299f, 16f);
		GUI.Label(position3, TextManager.GetStr("Croc Pot Catering Company"), "Jeff12LightBlue");
		Rect position4 = new Rect(28f, 36f, 327f, 49f);
		GUI.Label(position4, TextManager.GetStr("Select one item for the STYLE slot and one item for the STATS slot. We'll display your chance for a successful combination."), "Cha12Yellow");
		Rect position5 = new Rect(52f, 154f, 55f, 11f);
		GUI.Label(position5, TextManager.GetStr("STYLE"), "Jeff8LightBlue");
		Rect position6 = new Rect(52f, 340f, 55f, 11f);
		GUI.Label(position6, TextManager.GetStr("STATS"), "Jeff8LightBlue");
		Rect position7 = new Rect(48f, 518f, 55f, 11f);
		GUI.Label(position7, obj._003C19_003A_003C_003ETHIS_003E.iTaros.ToString(), "Jeff8LightBlue");
		Rect position8 = new Rect(48f, 537f, 55f, 11f);
		GUI.Label(position8, TextManager.GetStr("TAROS"), "Jeff8LightBlue");
		Rect position9 = new Rect(106f, 532f, 23f, 24f);
		GUI.Label(position9, "", "TarosIcon");
		Rect position10 = new Rect(81f, 581f, 69f, 30f);
		GUI.Label(position10, TextManager.GetStr("CHANCE OF SUCCESS:"), "Jeff6LightBlue");
		GUI.color = obj._003C19_003A_003C_003ETHIS_003E.clrChance;
		Rect position11 = new Rect(75f, 603f, 80f, 28f);
		GUI.Label(position11, obj._003C19_003A_003C_003ETHIS_003E.strChance, "Jeff8LightBlue");
		if (obj._003C19_003A_003C_003ETHIS_003E.iChanceLevel == -1)
		{
			Rect position12 = new Rect(39f, 595f, 25f, 25f);
			GUI.Label(position12, "?", "Jeff24");
		}
		else
		{
			Rect position13 = new Rect(39f, 595f, 25f, 25f);
			GUI.Label(position13, obj._003C19_003A_003C_003ETHIS_003E.iChanceLevel.ToString(), "Jeff24");
		}
		GUI.color = Color.white;
		Rect position14 = new Rect(259f, 151f, 120f, 10f);
		GUI.Label(position14, TextManager.GetStr("NEW COMBINED ITEM"), "Jeff6Blue");
		InventoryManagerScript inventoryManagerScript = obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript;
		Rect position15 = new Rect(168f, 167f, 305f, 133f);
		inventoryManagerScript.DragButton(position15, new GUIContent(""), GUI.skin.GetStyle("Jeff8LightBlue"), null, mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_CombiLookArea);
		InventoryManagerScript inventoryManagerScript2 = obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript;
		Rect position16 = new Rect(168f, 321f, 305f, 230f);
		inventoryManagerScript2.DragButton(position16, new GUIContent(""), GUI.skin.GetStyle("Jeff8LightBlue"), null, mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_CombiStatArea);
		if (obj._003C19_003A_003C_003ETHIS_003E.combimode.bLookItem)
		{
			Rect position17 = new Rect(168f, 167f, 305f, 133f);
			GUI.Label(position17, "", "LookItemBG");
			if (obj._003C19_003A_003C_003ETHIS_003E.bCombiItemCannotEquip)
			{
				Rect position18 = new Rect(191f, 180f, 60f, 60f);
				GUI.Label(position18, "", obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript.redItemBox);
			}
			Rect position19 = new Rect(191f, 180f, 60f, 60f);
			GUI.Label(position19, obj._003C19_003A_003C_003ETHIS_003E.texLookIcon);
			Rect position20 = new Rect(225f, 215f, 25f, 25f);
			GUI.Label(position20, "", "CIcon");
			Rect position21 = new Rect(258f, 179f, 201f, 12f);
			GUI.Label(position21, obj._003C19_003A_003C_003ETHIS_003E.strLookName, "Jeff8LightBlueLeft");
			Rect position22 = new Rect(180f, 250f, 285f, 36f);
			GUI.Label(position22, obj._003C19_003A_003C_003ETHIS_003E.strLookDesc, "Cha10SkyBlue");
			Color yellow = Color.yellow;
			yellow.a = 0.3f;
			GUI.color = yellow;
			Rect position23 = new Rect(258f, 214f, 81f, 14f);
			GUI.Label(position23, obj._003C19_003A_003C_003ETHIS_003E.strLookLevel, "Jeff8LightBlueLeft");
			GUI.color = Color.white;
			if (obj._003C19_003A_003C_003ETHIS_003E.combimode.iLookItemError == 1)
			{
				Rect position24 = new Rect(168f, 169f, 303f, 131f);
				GUI.Label(position24, "", "GenderError");
				Rect position25 = new Rect(245f, 221f, 152f, 24f);
				GUI.Label(position25, TextManager.GetStr("DOES NOT MATCH PLAYER GENDER"), "Jeff8LightBlue");
			}
			else if (obj._003C19_003A_003C_003ETHIS_003E.combimode.iLookItemError == 3)
			{
				Rect position26 = new Rect(168f, 169f, 303f, 131f);
				GUI.Label(position26, "", "GenderError");
				Rect position27 = new Rect(215f, 221f, 202f, 24f);
				GUI.Label(position27, TextManager.GetStr("ONLY WEAPONS OR ARMOR CAN BE COMBINED"), "Jeff8LightBlue");
			}
			else if (obj._003C19_003A_003C_003ETHIS_003E.combimode.iLookItemError == 4)
			{
				Rect position28 = new Rect(168f, 169f, 303f, 131f);
				GUI.Label(position28, "", "GenderError");
				Rect position29 = new Rect(245f, 221f, 152f, 24f);
				GUI.Label(position29, TextManager.GetStr("DOES NOT MATCH STATS ITEM TYPE"), "Jeff8LightBlue");
			}
		}
		else
		{
			Rect position30 = new Rect(233f, 203f, 176f, 50f);
			GUI.Label(position30, TextManager.GetStr("Place an item here to choose what your new combined item will LOOK like."), "Jeff8LightBlue");
		}
		if (obj._003C19_003A_003C_003ETHIS_003E.combimode.bStatItem)
		{
			Rect position31 = new Rect(168f, 321f, 305f, 230f);
			GUI.Label(position31, "", "StatItemBG");
			GUI.color = Color.yellow;
			Rect position32 = new Rect(280f, 328f, 81f, 14f);
			GUI.Label(position32, TextManager.GetStr("LEVEL ") + obj._003C19_003A_003C_003ETHIS_003E.iStatLevel, "Jeff8LightBlue");
			GUI.color = Color.white;
			Rect position33 = new Rect(175f, 352f, 51f, 13f);
			GUI.Label(position33, TextManager.GetStr("STATS"), "Jeff8LightBlueLeft");
			GUI.color = obj._003C19_003A_003C_003ETHIS_003E.clrStatSingle;
			Rect position34 = new Rect(200f, 430f, 59f, 14f);
			GUI.Label(position34, obj._003C19_003A_003C_003ETHIS_003E.iStatSingle.ToString(), "Jeff8LightBlue");
			GUI.color = Color.white;
			GUI.color = obj._003C19_003A_003C_003ETHIS_003E.clrStatMulti;
			Rect position35 = new Rect(291f, 430f, 59f, 14f);
			GUI.Label(position35, obj._003C19_003A_003C_003ETHIS_003E.iStatMulti.ToString(), "Jeff8LightBlue");
			GUI.color = Color.white;
			GUI.color = obj._003C19_003A_003C_003ETHIS_003E.clrStatDefense;
			Rect position36 = new Rect(383f, 430f, 59f, 14f);
			GUI.Label(position36, obj._003C19_003A_003C_003ETHIS_003E.iStatDefense.ToString(), "Jeff8LightBlue");
			GUI.color = Color.white;
			Rect position37 = new Rect(175f, 453f, 42f, 13f);
			GUI.Label(position37, TextManager.GetStr("INFO"), "Jeff8LightBlueLeft");
			Rect position38 = new Rect(274f, 470f, 27f, 14f);
			GUI.Label(position38, TextManager.GetStr("Type"), "Cha10SkyBlue");
			Rect position39 = new Rect(267f, 491f, 34f, 14f);
			GUI.Label(position39, TextManager.GetStr("Range"), "Cha10SkyBlue");
			Rect position40 = new Rect(269f, 512f, 32f, 14f);
			GUI.Label(position40, TextManager.GetStr("Rarity"), "Cha10SkyBlue");
			Rect position41 = new Rect(213f, 532f, 88f, 14f);
			GUI.Label(position41, TextManager.GetStr("Trade Availability"), "Cha10SkyBlue");
			Color color = new Color(204f, 255f, 255f);
			GUI.color = color;
			Rect position42 = new Rect(335f, 470f, 115f, 14f);
			GUI.Label(position42, obj._003C19_003A_003C_003ETHIS_003E.strStatType, "Cha10LightBlue");
			Rect position43 = new Rect(335f, 491f, 115f, 14f);
			GUI.Label(position43, obj._003C19_003A_003C_003ETHIS_003E.strStatRange, "Cha10LightBlue");
			Rect position44 = new Rect(335f, 512f, 115f, 14f);
			GUI.Label(position44, obj._003C19_003A_003C_003ETHIS_003E.strStatRarity, "Cha10LightBlue");
			Rect position45 = new Rect(335f, 532f, 115f, 14f);
			GUI.Label(position45, obj._003C19_003A_003C_003ETHIS_003E.strStatTrade, "Cha10LightBlue");
			GUI.color = Color.white;
			if (obj._003C19_003A_003C_003ETHIS_003E.combimode.iStatItemError == 1)
			{
				Rect position46 = new Rect(168f, 323f, 304f, 228f);
				GUI.Label(position46, "", "StatItemErrorBG");
				Rect position47 = new Rect(245f, 423f, 152f, 24f);
				GUI.Label(position47, TextManager.GetStr("CANNOT PLACE GUIDE ITEM HERE"), "Jeff8LightBlue");
			}
			else if (obj._003C19_003A_003C_003ETHIS_003E.combimode.iStatItemError == 2)
			{
				Rect position48 = new Rect(168f, 323f, 304f, 228f);
				GUI.Label(position48, "", "StatItemErrorBG");
				Rect position49 = new Rect(245f, 423f, 152f, 24f);
				GUI.Label(position49, TextManager.GetStr("CANNOT PLACE SHOP ITEM HERE"), "Jeff8LightBlue");
			}
			else if (obj._003C19_003A_003C_003ETHIS_003E.combimode.iStatItemError == 3)
			{
				Rect position50 = new Rect(168f, 323f, 304f, 228f);
				GUI.Label(position50, "", "StatItemErrorBG");
				Rect position51 = new Rect(215f, 423f, 202f, 24f);
				GUI.Label(position51, TextManager.GetStr("ONLY WEAPONS OR ARMOR CAN BE COMBINED"), "Jeff8LightBlue");
			}
			else if (obj._003C19_003A_003C_003ETHIS_003E.combimode.iStatItemError == 4)
			{
				Rect position52 = new Rect(168f, 323f, 304f, 228f);
				GUI.Label(position52, "", "StatItemErrorBG");
				Rect position53 = new Rect(245f, 423f, 152f, 24f);
				GUI.Label(position53, TextManager.GetStr("DOES NOT MATCH STYLE ITEM TYPE"), "Jeff8LightBlue");
			}
		}
		else
		{
			Rect position54 = new Rect(233f, 396f, 163f, 45f);
			GUI.Label(position54, TextManager.GetStr("Place an item here to choose your new combined item's STATS and LEVEL."), "Jeff8LightBlue");
		}
		if (obj._003C19_003A_003C_003ETHIS_003E.combimode.bLookItem || obj._003C19_003A_003C_003ETHIS_003E.combimode.bStatItem)
		{
			Rect position55 = new Rect(180f, 579f, 104f, 20f);
			if (GUI.Button(position55, TextManager.GetStr("CLEAR ALL")))
			{
				obj._003C19_003A_003C_003ETHIS_003E.combimode.ClearAll();
			}
		}
		else
		{
			bool flag = GUI.enabled;
			GUI.enabled = false;
			Rect position56 = new Rect(180f, 579f, 104f, 20f);
			GUI.Button(position56, TextManager.GetStr("CLEAR ALL"));
			GUI.enabled = flag;
		}
		if (obj._003C19_003A_003C_003ETHIS_003E.combimode.bLookItem && obj._003C19_003A_003C_003ETHIS_003E.combimode.bStatItem && obj._003C19_003A_003C_003ETHIS_003E.combimode.iLookItemError == 0 && obj._003C19_003A_003C_003ETHIS_003E.combimode.iStatItemError == 0)
		{
			Rect position57 = new Rect(327f, 576f, 131f, 24f);
			if (GUI.Button(position57, TextManager.GetStr("COMBINE")))
			{
				obj._003C19_003A_003C_003ETHIS_003E.combimode.Combine();
			}
		}
		else
		{
			bool flag2 = GUI.enabled;
			GUI.enabled = false;
			Rect position58 = new Rect(327f, 576f, 131f, 24f);
			GUI.Button(position58, TextManager.GetStr("COMBINE"));
			GUI.enabled = flag2;
		}
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CDoCombiWnd_003Ec__232<InventoryManagerScript.PlayerInventoryItem>);
		if (playerInventoryItem != null)
		{
			GUIStyle style = obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlot;
			if (!obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript.EnableEquip((int)playerInventoryItem.ItemType, playerInventoryItem.iID, playerInventoryItem.iOpt) && (playerInventoryItem.ItemType < InventoryManagerScript.sItemType.eItemType_General || playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Vehicle))
			{
				style = obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript.redItemBox;
			}
			if (obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0)
			{
				Logger.Log("ItemAttached-Drag");
				Color color2 = new Color(1f, 1f, 1f, 0.5f);
				GUI.color = color2;
				InventoryManagerScript inventoryManagerScript3 = obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript;
				Rect position59 = new Rect(45f, 176f, 64f, 64f);
				inventoryManagerScript3.DragButton(position59, new GUIContent(playerInventoryItem.icon), style, playerInventoryItem, mIsDraggable: true, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
				short num = (short)((playerInventoryItem.iOpt >> 16) & 0xFFFF);
				if (num > 0)
				{
					Rect position60 = new Rect(83f, 212f, 26f, 26f);
					GUI.Label(position60, "", "CIcon");
				}
				Color color3 = new Color(1f, 1f, 1f);
				GUI.color = color3;
			}
			else
			{
				Logger.Log("ItemAttached");
				InventoryManagerScript inventoryManagerScript4 = obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript;
				Rect position61 = new Rect(45f, 176f, 64f, 64f);
				inventoryManagerScript4.DragButton(position61, new GUIContent(playerInventoryItem.icon), style, playerInventoryItem, mIsDraggable: true, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
				short num2 = (short)((playerInventoryItem.iOpt >> 16) & 0xFFFF);
				if (num2 > 0)
				{
					Rect position62 = new Rect(83f, 212f, 26f, 26f);
					GUI.Label(position62, "", "CIcon");
				}
			}
		}
		else if (obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0)
		{
			Color backgroundColor = new Color(0.7f, 0.7f, 0.7f);
			GUI.backgroundColor = backgroundColor;
			InventoryManagerScript inventoryManagerScript5 = obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript;
			Rect position63 = new Rect(45f, 176f, 64f, 64f);
			inventoryManagerScript5.DragButton(position63, new GUIContent(""), obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(19, 0, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
			Color backgroundColor2 = new Color(1f, 1f, 1f);
			GUI.backgroundColor = backgroundColor2;
		}
		else
		{
			InventoryManagerScript inventoryManagerScript6 = obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript;
			Rect position64 = new Rect(45f, 176f, 64f, 64f);
			inventoryManagerScript6.DragButton(position64, new GUIContent(""), obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(19, 0, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
		}
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem2 = obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CDoCombiWnd_003Ec__233<InventoryManagerScript.PlayerInventoryItem>);
		if (playerInventoryItem2 != null)
		{
			GUIStyle style2 = obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlot;
			if (!obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript.EnableEquip((int)playerInventoryItem2.ItemType, playerInventoryItem2.iID, playerInventoryItem2.iOpt) && (playerInventoryItem2.ItemType < InventoryManagerScript.sItemType.eItemType_General || playerInventoryItem2.ItemType == InventoryManagerScript.sItemType.eItemType_Vehicle))
			{
				style2 = obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript.redItemBox;
			}
			if (obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0)
			{
				Color color4 = new Color(1f, 1f, 1f, 0.5f);
				GUI.color = color4;
				InventoryManagerScript inventoryManagerScript7 = obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript;
				Rect position65 = new Rect(44f, 363f, 64f, 64f);
				inventoryManagerScript7.DragButton(position65, new GUIContent(playerInventoryItem2.icon), style2, playerInventoryItem2, mIsDraggable: true, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
				short num3 = (short)((playerInventoryItem2.iOpt >> 16) & 0xFFFF);
				if (num3 > 0)
				{
					Rect position66 = new Rect(82f, 399f, 26f, 26f);
					GUI.Label(position66, "", "CIcon");
				}
				Color color5 = new Color(1f, 1f, 1f);
				GUI.color = color5;
			}
			else
			{
				InventoryManagerScript inventoryManagerScript8 = obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript;
				Rect position67 = new Rect(44f, 363f, 64f, 64f);
				inventoryManagerScript8.DragButton(position67, new GUIContent(playerInventoryItem2.icon), style2, playerInventoryItem2, mIsDraggable: true, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
				short num4 = (short)((playerInventoryItem2.iOpt >> 16) & 0xFFFF);
				if (num4 > 0)
				{
					Rect position68 = new Rect(82f, 399f, 26f, 26f);
					GUI.Label(position68, "", "CIcon");
				}
			}
		}
		else if (obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0)
		{
			Color backgroundColor3 = new Color(0.7f, 0.7f, 0.7f);
			GUI.backgroundColor = backgroundColor3;
			InventoryManagerScript inventoryManagerScript9 = obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript;
			Rect position69 = new Rect(44f, 363f, 64f, 64f);
			inventoryManagerScript9.DragButton(position69, new GUIContent(""), obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(20, 0, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
			Color backgroundColor4 = new Color(1f, 1f, 1f);
			GUI.backgroundColor = backgroundColor4;
		}
		else
		{
			InventoryManagerScript inventoryManagerScript10 = obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript;
			Rect position70 = new Rect(44f, 363f, 64f, 64f);
			inventoryManagerScript10.DragButton(position70, new GUIContent(""), obj._003C19_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(20, 0, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
		}
		if (!obj._003C19_003A_003C_003ETHIS_003E.combimode.bLookItem || obj._003C19_003A_003C_003ETHIS_003E.combimode.bStatItem)
		{
		}
		GUI.EndGroup();
	}

	private void DoCombiSucc()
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
		GUI.Label(position5, TextManager.GetStr("The combination was a success! Your new item is ready and piping hot."), "Cha10LightBlueLeft");
		if (bCombiItemCannotEquip)
		{
			Rect position6 = new Rect(38f, 102f, 60f, 60f);
			GUI.Label(position6, "", mInventoryManagerScript.redItemBox);
		}
		Rect position7 = new Rect(38f, 102f, 60f, 60f);
		GUI.DrawTexture(position7, texLookIcon);
		Rect position8 = new Rect(70f, 136f, 25f, 25f);
		GUI.Label(position8, "", "CIcon");
		Rect position9 = new Rect(106f, 101f, 201f, 25f);
		GUI.Label(position9, strLookName, "Jeff8LightBlueLeft");
		GUI.color = Color.yellow;
		Rect position10 = new Rect(106f, 138f, 81f, 14f);
		GUI.Label(position10, TextManager.GetStr("LEVEL ") + iStatLevel, "Jeff8LightBlueLeft");
		GUI.color = Color.white;
		Rect position11 = new Rect(32f, 180f, 285f, 40f);
		GUI.Label(position11, strLookDesc, "Cha10SkyBlue");
		GUI.color = clrStatSingle;
		Rect position12 = new Rect(58f, 305f, 59f, 14f);
		GUI.Label(position12, iStatSingle.ToString(), "Jeff8LightBlue");
		GUI.color = Color.white;
		GUI.color = clrStatMulti;
		Rect position13 = new Rect(146f, 305f, 59f, 14f);
		GUI.Label(position13, iStatMulti.ToString(), "Jeff8LightBlue");
		GUI.color = Color.white;
		GUI.color = clrStatDefense;
		Rect position14 = new Rect(236f, 305f, 59f, 14f);
		GUI.Label(position14, iStatDefense.ToString(), "Jeff8LightBlue");
		GUI.color = Color.white;
		Rect position15 = new Rect(127f, 348f, 27f, 14f);
		GUI.Label(position15, TextManager.GetStr("Type"), "Cha10SkyBlue");
		Rect position16 = new Rect(120f, 368f, 34f, 14f);
		GUI.Label(position16, TextManager.GetStr("Range"), "Cha10SkyBlue");
		Rect position17 = new Rect(122f, 389f, 32f, 14f);
		GUI.Label(position17, TextManager.GetStr("Rarity"), "Cha10SkyBlue");
		Rect position18 = new Rect(66f, 408f, 88f, 14f);
		GUI.Label(position18, TextManager.GetStr("Trade Availability"), "Cha10SkyBlue");
		Color color = new Color(204f, 255f, 255f);
		GUI.color = color;
		Rect position19 = new Rect(168f, 348f, 115f, 14f);
		GUI.Label(position19, strStatType, "Cha10LightBlue");
		Rect position20 = new Rect(168f, 368f, 115f, 14f);
		GUI.Label(position20, strStatRange, "Cha10LightBlue");
		Rect position21 = new Rect(168f, 388f, 115f, 14f);
		GUI.Label(position21, strStatRarity, "Cha10LightBlue");
		Rect position22 = new Rect(168f, 408f, 115f, 14f);
		GUI.Label(position22, strStatTrade, "Cha10LightBlue");
		GUI.color = Color.white;
		Rect position23 = new Rect(70f, 478f, 210f, 25f);
		if (GUI.Button(position23, TextManager.GetStr("COMBINE MORE ITEMS")))
		{
			combimode.CombineMoreItem();
		}
		Rect position24 = new Rect(70f, 513f, 210f, 25f);
		if (GUI.Button(position24, TextManager.GetStr("GO TO MY STUFF")))
		{
			combimode.GoToMyStuff();
		}
		GUI.EndGroup();
		GUI.enabled = flag;
	}

	private void DoCombiWaiting()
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
		Rect position2 = new Rect((float)(Screen.width - 357) * 0.5f, (float)(Screen.height - 384) * 0.5f, 357f, 384f);
		GUI.BeginGroup(position2, "", "CombiWaitingBG");
		Rect position3 = new Rect(0f, 0f, 357f, 384f);
		AvatarUtil.DrawCamera(position3, combimode.cNPC2);
		GUI.EndGroup();
		GUI.enabled = flag;
	}
}

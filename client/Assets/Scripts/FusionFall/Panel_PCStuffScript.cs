using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Panel_PCStuffScript : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated65
	{
		internal Panel_PCStuffScript _003C66_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated65(Panel_PCStuffScript parent)
		{
			_003C66_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated66
	{
		internal Panel_PCStuffScript _003C67_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated66(Panel_PCStuffScript parent)
		{
			_003C67_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated368
	{
		internal int _003C289_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated65 _003C289_003Ascope66_003E;

		[CompilerGenerated]
		internal bool _003CDoNanoTab_003Ec__369<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 5 && PII.SlotID == _003C289_003Ai_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated370
	{
		internal int _003C290_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated66 _003C290_003Ascope67_003E;

		[CompilerGenerated]
		internal bool _003CDoEquipmentTab_003Ec__371<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 1 && PII.SlotID == _003C290_003Ai_003E;
		}
	}

	public GameObject mInventoryManager;

	public Rect PCStuffPanelRect;

	public Rect EquipmentContentRect;

	public Rect EquipmentContentShadowRect;

	public Rect NanoContentRect;

	public Rect NanoContentShadowRect;

	public Rect rectFusionMatter;

	public Rect rectTaros;

	public Rect rectFusionMatterLabel;

	public Rect rectTarosLabel;

	public Rect rectDexlabbut;

	public Rect rectNanoTab;

	public Rect rectItemTab;

	public Rect rectNanoTabBut;

	public Rect rectItemTabBut;

	public Rect rectCloseBut;

	public Vector2 vec2Close;

	public Rect rectTrashBut;

	public Vector2 vec2Trash;

	public Rect rectHelpBut;

	public Vector2 vec2Help;

	public Rect rectHammerBut;

	public Vector2 vec2Hammer;

	public int ActiveInventoryTab;

	private InventoryManagerScript mInventoryManagerScript;

	private int SlotBoxSize;

	public Texture2D backImage;

	public bool bSend;

	private Vector2 vecScrollPos;

	public static int iFusionMatter;

	public static int iTaros;

	private float fWindowScroll;

	private float fScrollStart;

	public float fScrollFos;

	private GUIStyle equipTitleStype;

	private GUIStyle shadowStyle;

	private GUIStyle backSkin;

	public Texture textureNanoTab;

	public Texture textureNanoTabOver;

	public Texture textureItemTab;

	public Texture textureItemTabOver;

	public float fHeight;

	private bool bClose;

	public bool bInArea;

	public bool bHide;

	public Panel_PCStuffScript()
	{
		ActiveInventoryTab = -1;
		SlotBoxSize = 67;
		vecScrollPos = default;
		vecScrollPos = vecScrollPos;
		fHeight = 500f;
	}

	private void Update()
	{
		if (bClose)
		{
			bClose = false;
			SendMessage("CloseDlg");
		}
	}

	private void Start()
	{
		backSkin = new GUIStyle();
		backSkin.normal.background = backImage;
		backSkin.border.left = 5;
		backSkin.border.right = 5;
		backSkin.border.top = 0;
		backSkin.border.bottom = 0;
		fHeight = 500f;
		ref Rect reference = ref rectNanoTab;
		reference = new Rect(96f, 0f, 129f, 29f);
		ref Rect reference2 = ref rectItemTab;
		reference2 = new Rect(0f, 0f, 142f, 29f);
		ref Rect reference3 = ref rectNanoTabBut;
		reference3 = new Rect(135f, 5f, 60f, 15f);
		ref Rect reference4 = ref rectItemTabBut;
		reference4 = new Rect(10f, 5f, 105f, 15f);
		ref Vector2 reference5 = ref vec2Close;
		reference5 = new Vector2(400f, 5f);
		ref Vector2 reference6 = ref vec2Trash;
		reference6 = new Vector2(390f, 555f);
		ref Vector2 reference7 = ref vec2Help;
		reference7 = new Vector2(390f, 590f);
		ref Vector2 reference8 = ref vec2Hammer;
		reference8 = new Vector2(390f, 520f);
		ref Rect reference9 = ref rectDexlabbut;
		reference9 = new Rect(170f, 561f, 203f, 67f);
		if (localized.newInv == eNewInv.eUse)
		{
			ref Rect equipmentContentRect = ref EquipmentContentRect;
			equipmentContentRect = new Rect(6f, 36f, 366f, 500f);
			ref Rect nanoContentRect = ref NanoContentRect;
			nanoContentRect = new Rect(12f, 33f, 360f, 504f);
			ref Rect equipmentContentShadowRect = ref EquipmentContentShadowRect;
			equipmentContentShadowRect = new Rect(3f, 33f, 350f, 503f);
			ref Rect nanoContentShadowRect = ref NanoContentShadowRect;
			nanoContentShadowRect = new Rect(6f, 33f, 348f, 504f);
			ref Rect reference10 = ref rectTaros;
			reference10 = new Rect(20f, 580f, 149f, 32f);
			ref Rect reference11 = ref rectTarosLabel;
			reference11 = new Rect(20f, 606f, 112f, 15f);
		}
		else
		{
			ref Rect equipmentContentRect2 = ref EquipmentContentRect;
			equipmentContentRect2 = new Rect(6f, 36f, 366f, 545f);
			ref Rect nanoContentRect2 = ref NanoContentRect;
			nanoContentRect2 = new Rect(12f, 33f, 360f, 549f);
			ref Rect equipmentContentShadowRect2 = ref EquipmentContentShadowRect;
			equipmentContentShadowRect2 = new Rect(6f, 33f, 345f, 549f);
			ref Rect nanoContentShadowRect2 = ref NanoContentShadowRect;
			nanoContentShadowRect2 = new Rect(12f, 33f, 354f, 549f);
			ref Rect reference12 = ref rectTaros;
			reference12 = new Rect(219f, 590f, 149f, 32f);
			ref Rect reference13 = ref rectTarosLabel;
			reference13 = new Rect(219f, 616f, 112f, 15f);
		}
		ref Rect reference14 = ref rectFusionMatter;
		reference14 = new Rect(27f, 594f, 147f, 31f);
		ref Rect reference15 = ref rectFusionMatterLabel;
		reference15 = new Rect(27f, 616f, 112f, 15f);
		mInventoryManager = GlobalManager.GetManager(11);
		mInventoryManagerScript = (InventoryManagerScript)mInventoryManager.GetComponent(typeof(InventoryManagerScript));
		fScrollFos = 1f;
		equipTitleStype = mInventoryManagerScript.FFGuiSkin.GetStyle("equiptitle");
		shadowStyle = mInventoryManagerScript.FFGuiSkin.GetStyle("shadow");
	}

	public void ShowWindow()
	{
		fWindowScroll = 0f;
		fScrollStart = Time.time;
		Logger.Log("pcstuff showwindow");
	}

	private void ScrollWindow()
	{
		int num = 0;
		num = (Screen.height - InventoryManagerScript.iHeight) / 2;
		if (num < 0)
		{
			num = 0;
		}
		int num2;
		if (Screen.width <= InventoryManagerScript.iWidth)
		{
			num2 = InventoryManagerScript.iWidth - 435;
		}
		else
		{
			num2 = InventoryManagerScript.iWidth - 435;
			num2 += (Screen.width - InventoryManagerScript.iWidth) / 2;
		}
		if (fWindowScroll < 1f)
		{
			fWindowScroll += Time.deltaTime * fScrollFos;
			if (fWindowScroll > 1f)
			{
				fWindowScroll = 1f;
			}
			float num3 = 1f - Mathf.Sin((float)Math.PI / 2f * fWindowScroll);
			num2 += (int)((float)(InventoryManagerScript.iWidth - num2) * num3);
			GUI.enabled = false;
		}
		ref Rect pCStuffPanelRect = ref PCStuffPanelRect;
		pCStuffPanelRect = new Rect(num2, num, 380f, 632f);
		ref Rect equipmentContentRect = ref EquipmentContentRect;
		equipmentContentRect = new Rect(6f, 36f, 366f, fHeight);
		ref Rect reference = ref rectCloseBut;
		reference = new Rect(PCStuffPanelRect.x + vec2Close.x, PCStuffPanelRect.y + vec2Close.y, 30f, 30f);
		ref Rect reference2 = ref rectTrashBut;
		reference2 = new Rect(PCStuffPanelRect.x + vec2Trash.x, PCStuffPanelRect.y + vec2Trash.y, 32f, 32f);
		ref Rect reference3 = ref rectHelpBut;
		reference3 = new Rect(PCStuffPanelRect.x + vec2Help.x, PCStuffPanelRect.y + vec2Help.y, 32f, 32f);
		ref Rect reference4 = ref rectHammerBut;
		reference4 = new Rect(PCStuffPanelRect.x + vec2Hammer.x, PCStuffPanelRect.y + vec2Hammer.y, 32f, 32f);
	}

	private void OnGUI()
	{
		if (bHide)
		{
			return;
		}
		if (bSend || GameFrame.bHelp)
		{
			GUI.enabled = false;
		}
		GUI.skin = mInventoryManagerScript.FFGuiSkin;
		ScrollWindow();
		GUIStyle style = mInventoryManagerScript.FFGuiSkin.GetStyle("blankbox");
		GUIStyle style2 = mInventoryManagerScript.FFGuiSkin.GetStyle("closebut");
		GUIStyle style3 = mInventoryManagerScript.FFGuiSkin.GetStyle("trashbut");
		GUIStyle style4 = mInventoryManagerScript.FFGuiSkin.GetStyle("helpbut");
		GUIStyle style5 = mInventoryManagerScript.FFGuiSkin.GetStyle("hammer");
		Rect position = new Rect((Screen.width - 1036) / 2 + 585, (Screen.height - 653) / 2, 451f, 653f);
		GUI.Label(position, "", backSkin);
		GUI.depth = 9;
		if (mInventoryManagerScript.PopupWindowIsModal)
		{
			GUI.enabled = false;
		}
		if (cnSystemMessageManager.IsSysPopUp() || PopupControll.IsShowPopup())
		{
			GUI.enabled = false;
		}
		if (ActiveInventoryTab == 0)
		{
			GUI.BeginGroup(PCStuffPanelRect);
			if (mInventoryManagerScript.InvenMode != GUIMode.eGui_Bank && mInventoryManagerScript.InvenMode != GUIMode.eGui_Trade && mInventoryManagerScript.InvenMode != GUIMode.eGui_Vendor && mInventoryManagerScript.InvenMode != GUIMode.eGui_Email && mInventoryManagerScript.InvenMode != GUIMode.eGui_Combi && mInventoryManagerScript.InvenMode != GUIMode.eGui_Enchant)
			{
				if (rectNanoTabBut.Contains(Event.current.mousePosition))
				{
					GUI.DrawTexture(rectNanoTab, textureNanoTabOver);
				}
				else
				{
					GUI.DrawTexture(rectNanoTab, textureNanoTab);
				}
			}
			GUI.EndGroup();
			GUI.BeginGroup(PCStuffPanelRect, mInventoryManagerScript.FFInvBack);
			if (mInventoryManagerScript.InvenMode != GUIMode.eGui_Bank && mInventoryManagerScript.InvenMode != GUIMode.eGui_Trade && mInventoryManagerScript.InvenMode != GUIMode.eGui_Vendor && mInventoryManagerScript.InvenMode != GUIMode.eGui_Email && mInventoryManagerScript.InvenMode != GUIMode.eGui_Combi && mInventoryManagerScript.InvenMode != GUIMode.eGui_Enchant && GUI.Button(rectNanoTabBut, TextManager.GetStr("NANOS"), style))
			{
				SoundUtil.Playsound("Tab_Click01");
				cnFirstUseSysManager.CheckCondition(40);
				ActiveInventoryTab = 1;
			}
			GUI.Button(rectItemTabBut, TextManager.GetStr("EQUIPMENT"), style);
		}
		else
		{
			GUI.BeginGroup(PCStuffPanelRect);
			if (mInventoryManagerScript.InvenMode != GUIMode.eGui_NanoMachine)
			{
				if (rectItemTabBut.Contains(Event.current.mousePosition))
				{
					GUI.DrawTexture(rectItemTab, textureItemTabOver);
				}
				else
				{
					GUI.DrawTexture(rectItemTab, textureItemTab);
				}
			}
			GUI.EndGroup();
			GUI.BeginGroup(PCStuffPanelRect, mInventoryManagerScript.FFNanoBack);
			if (mInventoryManagerScript.InvenMode != GUIMode.eGui_NanoMachine && GUI.Button(rectItemTabBut, TextManager.GetStr("EQUIPMENT"), style))
			{
				SoundUtil.Playsound("Tab_Click01");
				ActiveInventoryTab = 0;
			}
			GUI.Button(rectNanoTabBut, TextManager.GetStr("NANOS"), style);
		}
		bInArea = false;
		switch (ActiveInventoryTab)
		{
		case 0:
			if (EquipmentContentRect.Contains(Event.current.mousePosition))
			{
				bInArea = true;
			}
			DoEquipmentTab();
			GUI.Label(EquipmentContentShadowRect, "", shadowStyle);
			break;
		case 1:
			DoNanoTab();
			GUI.Label(NanoContentShadowRect, "", shadowStyle);
			break;
		}
		GUIStyle gUIStyle = new GUIStyle(style);
		gUIStyle.alignment = TextAnchor.MiddleRight;
		int num = iFusionMatter;
		int num2 = 100000000;
		if (localized.newInv == eNewInv.eUse)
		{
			GUI.DrawTexture(rectDexlabbut, mInventoryManagerScript.dexlabsbut);
			GUI.DrawTexture(rectTaros, mInventoryManagerScript.TarosBack);
			num = mInventoryManagerScript.ownstatus.iTaros;
			num2 = 100000000;
			for (int i = 0; i < 9; i++)
			{
				int num3 = num / num2;
				Rect position2 = new Rect(rectTaros.x + 2f + (float)(12 * i), rectTaros.y + 4f, 12f, 20f);
				GUI.Label(position2, num3.ToString(), gUIStyle);
				num -= num3 * num2;
				num2 /= 10;
			}
		}
		else
		{
			GUI.DrawTexture(rectFusionMatter, mInventoryManagerScript.FusionMatterBack);
			for (int j = 0; j < 9; j++)
			{
				int num4 = num / num2;
				Rect position3 = new Rect(rectFusionMatter.x + 2f + (float)(12 * j), rectFusionMatter.y + 1f, 12f, 20f);
				GUI.Label(position3, num4.ToString(), gUIStyle);
				num -= num4 * num2;
				num2 /= 10;
			}
			GUI.DrawTexture(rectTaros, mInventoryManagerScript.TarosBack);
			num = mInventoryManagerScript.ownstatus.iTaros;
			num2 = 100000000;
			for (int k = 0; k < 9; k++)
			{
				int num5 = num / num2;
				Rect position4 = new Rect(rectTaros.x + 2f + (float)(12 * k), rectTaros.y + 4f, 12f, 20f);
				GUI.Label(position4, num5.ToString(), gUIStyle);
				num -= num5 * num2;
				num2 /= 10;
			}
		}
		GUI.EndGroup();
		if (GUI.Button(rectCloseBut, "", style2))
		{
			bClose = true;
		}
		if (localized.korEnchant == eKorEnchant.eUse)
		{
			mInventoryManagerScript.DragButton(rectHammerBut, new GUIContent(""), style5, null, mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_Hammer);
		}
		mInventoryManagerScript.DragButton(rectTrashBut, new GUIContent(""), style3, null, mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_Trash);
		if (GUI.Button(rectHelpBut, "", style4))
		{
			SoundUtil.ButtonSound();
			gameObject.SendMessage("ClickHelp");
		}
		Color backgroundColor = new Color(1f, 1f, 1f);
		GUI.backgroundColor = backgroundColor;
	}

	private void DoNanoTab()
	{
		_ = 196;
		_003C_003Ec__CompilerGenerated65 obj = new _003C_003Ec__CompilerGenerated65(this);
		int num = 0;
		int num2 = 0;
		Panel_PCStuffScript panel_PCStuffScript = obj._003C66_003A_003C_003ETHIS_003E;
		Rect equipmentContentRect = obj._003C66_003A_003C_003ETHIS_003E.EquipmentContentRect;
		Vector2 scrollPosition = obj._003C66_003A_003C_003ETHIS_003E.vecScrollPos;
		Rect viewRect = new Rect(0f, 0f, 5 * (obj._003C66_003A_003C_003ETHIS_003E.SlotBoxSize + 2), 8 * (obj._003C66_003A_003C_003ETHIS_003E.SlotBoxSize + 2));
		panel_PCStuffScript.vecScrollPos = GUI.BeginScrollView(equipmentContentRect, scrollPosition, viewRect, alwaysShowHorizontal: false, alwaysShowVertical: false);
		_ = 197;
		_003C_003Ec__CompilerGenerated368 obj2 = new _003C_003Ec__CompilerGenerated368();
		obj2._003C289_003Ascope66_003E = obj;
		obj2._003C289_003Ai_003E = 0;
		while (obj2._003C289_003Ai_003E < 36)
		{
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C66_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj2._003CDoNanoTab_003Ec__369<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem != null)
			{
				GUIStyle fFSlot = obj._003C66_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlot;
				if (obj._003C66_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0 && obj._003C66_003A_003C_003ETHIS_003E.mInventoryManagerScript.mActiveDragItem.SlotID == obj2._003C289_003Ai_003E)
				{
					Color color = new Color(1f, 1f, 1f, 0.5f);
					GUI.color = color;
					InventoryManagerScript inventoryManagerScript = obj._003C66_003A_003C_003ETHIS_003E.mInventoryManagerScript;
					Rect position = new Rect(num * (obj._003C66_003A_003C_003ETHIS_003E.SlotBoxSize + 2), num2 * (obj._003C66_003A_003C_003ETHIS_003E.SlotBoxSize + 2), obj._003C66_003A_003C_003ETHIS_003E.SlotBoxSize, obj._003C66_003A_003C_003ETHIS_003E.SlotBoxSize);
					inventoryManagerScript.DragButton(position, new GUIContent(playerInventoryItem.icon), fFSlot, playerInventoryItem, mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
					Color color2 = new Color(1f, 1f, 1f);
					GUI.color = color2;
				}
				else
				{
					InventoryManagerScript inventoryManagerScript2 = obj._003C66_003A_003C_003ETHIS_003E.mInventoryManagerScript;
					Rect position2 = new Rect(num * (obj._003C66_003A_003C_003ETHIS_003E.SlotBoxSize + 2), num2 * (obj._003C66_003A_003C_003ETHIS_003E.SlotBoxSize + 2), obj._003C66_003A_003C_003ETHIS_003E.SlotBoxSize, obj._003C66_003A_003C_003ETHIS_003E.SlotBoxSize);
					inventoryManagerScript2.DragButton(position2, new GUIContent(playerInventoryItem.icon), fFSlot, playerInventoryItem, mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
				}
			}
			else if (obj._003C66_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0)
			{
				Color backgroundColor = new Color(0.7f, 0.7f, 0.7f);
				GUI.backgroundColor = backgroundColor;
				InventoryManagerScript inventoryManagerScript3 = obj._003C66_003A_003C_003ETHIS_003E.mInventoryManagerScript;
				Rect position3 = new Rect(num * (obj._003C66_003A_003C_003ETHIS_003E.SlotBoxSize + 2), num2 * (obj._003C66_003A_003C_003ETHIS_003E.SlotBoxSize + 2), obj._003C66_003A_003C_003ETHIS_003E.SlotBoxSize, obj._003C66_003A_003C_003ETHIS_003E.SlotBoxSize);
				inventoryManagerScript3.DragButton(position3, new GUIContent(""), obj._003C66_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(5, obj2._003C289_003Ai_003E, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: false, InventoryManagerScript.sItemType.eItemType_General);
				Color backgroundColor2 = new Color(1f, 1f, 1f);
				GUI.backgroundColor = backgroundColor2;
			}
			else
			{
				InventoryManagerScript inventoryManagerScript4 = obj._003C66_003A_003C_003ETHIS_003E.mInventoryManagerScript;
				Rect position4 = new Rect(num * (obj._003C66_003A_003C_003ETHIS_003E.SlotBoxSize + 2), num2 * (obj._003C66_003A_003C_003ETHIS_003E.SlotBoxSize + 2), obj._003C66_003A_003C_003ETHIS_003E.SlotBoxSize, obj._003C66_003A_003C_003ETHIS_003E.SlotBoxSize);
				inventoryManagerScript4.DragButton(position4, new GUIContent(""), obj._003C66_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(5, obj2._003C289_003Ai_003E, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: false, InventoryManagerScript.sItemType.eItemType_General);
			}
			if (num == 4)
			{
				num = 0;
				num2++;
			}
			else
			{
				num++;
			}
			obj2._003C289_003Ai_003E++;
		}
		GUI.EndScrollView();
	}

	private void DoEquipmentTab()
	{
		_ = 198;
		_003C_003Ec__CompilerGenerated66 obj = new _003C_003Ec__CompilerGenerated66(this);
		int num = 0;
		int num2 = 0;
		Panel_PCStuffScript panel_PCStuffScript = obj._003C67_003A_003C_003ETHIS_003E;
		Rect equipmentContentRect = obj._003C67_003A_003C_003ETHIS_003E.EquipmentContentRect;
		Vector2 scrollPosition = obj._003C67_003A_003C_003ETHIS_003E.vecScrollPos;
		Rect viewRect = new Rect(0f, 0f, 5 * (obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize + 2), 10 * (obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize + 2));
		panel_PCStuffScript.vecScrollPos = GUI.BeginScrollView(equipmentContentRect, scrollPosition, viewRect, alwaysShowHorizontal: false, alwaysShowVertical: false);
		_ = 199;
		_003C_003Ec__CompilerGenerated370 obj2 = new _003C_003Ec__CompilerGenerated370();
		obj2._003C290_003Ascope67_003E = obj;
		obj2._003C290_003Ai_003E = 0;
		while (obj2._003C290_003Ai_003E < 50)
		{
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C67_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj2._003CDoEquipmentTab_003Ec__371<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem != null)
			{
				GUIStyle style = obj._003C67_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlot;
				if ((playerInventoryItem.ItemType <= InventoryManagerScript.sItemType.eItemType_Back || playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Vehicle) && !obj._003C67_003A_003C_003ETHIS_003E.mInventoryManagerScript.EnableEquip((int)playerInventoryItem.ItemType, playerInventoryItem.iID, playerInventoryItem.iOpt))
				{
					style = obj._003C67_003A_003C_003ETHIS_003E.mInventoryManagerScript.redItemBox;
				}
				if (obj._003C67_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0 && obj._003C67_003A_003C_003ETHIS_003E.mInventoryManagerScript.mActiveDragItem.SlotID == obj2._003C290_003Ai_003E)
				{
					Color color = new Color(1f, 1f, 1f, 0.5f);
					GUI.color = color;
					InventoryManagerScript inventoryManagerScript = obj._003C67_003A_003C_003ETHIS_003E.mInventoryManagerScript;
					Rect position = new Rect(num * (obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize + 2), num2 * (obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize + 2), obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize, obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize);
					inventoryManagerScript.DragButton(position, new GUIContent(playerInventoryItem.icon), style, playerInventoryItem, mIsDraggable: true, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
					if (playerInventoryItem.ItemType < InventoryManagerScript.sItemType.eItemType_Head)
					{
						short num3 = (short)((playerInventoryItem.iOpt >> 16) & 0xFFFF);
						if (localized.combine == eCombine.eUse && num3 > 0)
						{
							Rect position2 = new Rect(num * (obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize + 2) + 36, num2 * (obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize + 2) + 36, 26f, 26f);
							GUI.Label(position2, "", "combi");
						}
						if (localized.korEnchant == eKorEnchant.eUse && (playerInventoryItem.iOpt & 0xFFFF) > 1)
						{
							int num4 = playerInventoryItem.iOpt & 0xFFFF;
							num4--;
							Rect position3 = new Rect(num * (obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize + 2), num2 * (obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize + 2) + 55, 25f, 12f);
							GUI.Label(position3, "+" + num4, "enchantlevel");
						}
					}
					Color color2 = new Color(1f, 1f, 1f);
					GUI.color = color2;
				}
				else
				{
					InventoryManagerScript inventoryManagerScript2 = obj._003C67_003A_003C_003ETHIS_003E.mInventoryManagerScript;
					Rect position4 = new Rect(num * (obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize + 2), num2 * (obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize + 2), obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize, obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize);
					inventoryManagerScript2.DragButton(position4, new GUIContent(playerInventoryItem.icon), style, playerInventoryItem, mIsDraggable: true, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
					if (playerInventoryItem.ItemType < InventoryManagerScript.sItemType.eItemType_Head)
					{
						short num5 = (short)((playerInventoryItem.iOpt >> 16) & 0xFFFF);
						if (localized.combine == eCombine.eUse && num5 > 0)
						{
							Rect position5 = new Rect(num * (obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize + 2) + 36, num2 * (obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize + 2) + 36, 26f, 26f);
							GUI.Label(position5, "", "combi");
						}
						if (localized.korEnchant == eKorEnchant.eUse && (playerInventoryItem.iOpt & 0xFFFF) > 1)
						{
							int num6 = playerInventoryItem.iOpt & 0xFFFF;
							num6--;
							Rect position6 = new Rect(num * (obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize + 2), num2 * (obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize + 2) + 55, 25f, 12f);
							GUI.Label(position6, "+" + num6, "enchantlevel");
						}
					}
				}
				if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
				{
					Rect position7 = new Rect(num * (obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize + 2) + 5, num2 * (obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize + 2) + 5, obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize, obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize);
					GUI.Label(position7, playerInventoryItem.iOpt.ToString());
				}
				if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Quest)
				{
					Rect position8 = new Rect(num * (obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize + 2) + 5, num2 * (obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize + 2) + 5, obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize, obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize);
					GUI.Label(position8, TextManager.GetStr("Quest") + " " + playerInventoryItem.iID);
				}
				Rect rect = new Rect(num * (obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize + 2) + 2, num2 * (obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize + 2) + 2, obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize - 4, obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize - 4);
				GameCondition.QuickItemCool(rect, playerInventoryItem);
			}
			else if (obj._003C67_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0)
			{
				Color backgroundColor = new Color(0.7f, 0.7f, 0.7f);
				GUI.backgroundColor = backgroundColor;
				InventoryManagerScript inventoryManagerScript3 = obj._003C67_003A_003C_003ETHIS_003E.mInventoryManagerScript;
				Rect position9 = new Rect(num * (obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize + 2), num2 * (obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize + 2), obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize, obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize);
				inventoryManagerScript3.DragButton(position9, new GUIContent(""), obj._003C67_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(1, obj2._003C290_003Ai_003E, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
				Color backgroundColor2 = new Color(1f, 1f, 1f);
				GUI.backgroundColor = backgroundColor2;
			}
			else
			{
				InventoryManagerScript inventoryManagerScript4 = obj._003C67_003A_003C_003ETHIS_003E.mInventoryManagerScript;
				Rect position10 = new Rect(num * (obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize + 2), num2 * (obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize + 2), obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize, obj._003C67_003A_003C_003ETHIS_003E.SlotBoxSize);
				inventoryManagerScript4.DragButton(position10, new GUIContent(""), obj._003C67_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(1, obj2._003C290_003Ai_003E, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
			}
			if (num == 4)
			{
				num = 0;
				num2++;
			}
			else
			{
				num++;
			}
			obj2._003C290_003Ai_003E++;
		}
		GUI.EndScrollView();
	}

	public void Scroll(float f)
	{
		vecScrollPos.y -= f;
	}
}

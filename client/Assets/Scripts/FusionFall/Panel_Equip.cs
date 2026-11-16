using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Panel_Equip : MonoBehaviour
{
	public enum QuickBarAni
	{
		QuickBarAni_None,
		QuickBarAni_change,
		QuickBarAni_Move
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated60
	{
		internal Panel_Equip _003C61_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated60(Panel_Equip parent)
		{
			_003C61_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated61
	{
		internal Panel_Equip _003C62_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated61(Panel_Equip parent)
		{
			_003C62_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated352
	{
		internal int _003C281_003AiEquipSlot_003E;

		internal _003C_003Ec__CompilerGenerated60 _003C281_003Ascope61_003E;

		[CompilerGenerated]
		internal bool _003CDoEquipPanelType_003Ec__353<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 0 && PII.IsEquipped && PII.SlotID == _003C281_003AiEquipSlot_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated354
	{
		internal int _003C282_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated61 _003C282_003Ascope62_003E;

		[CompilerGenerated]
		internal bool _003CDoQuick_003Ec__355<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 16 && PII.iQuickSlot == _003C282_003Ai_003E;
		}
	}

	public GameObject mInventoryManager;

	public Rect EquippedPanelRect;

	public Rect EquippedContentRect;

	public Rect EquippedPanelRectNew;

	public Rect EquippedContentRectNew;

	public Rect QuickPanelRect;

	public Rect QuickContentRect;

	public Rect QuickShadowRect;

	public Rect QuickToggleRect;

	private GUIStyle QuickTitle;

	private GUIStyle QuickToggle;

	private GUIStyle QuickShadow;

	private GUIStyle Combi;

	private int xSkip = 516;

	private bool IsQuick;

	private QuickBarAni qAni;

	private float[] fQuiAni;

	private bool bButClick;

	private float fAniTime;

	public Vector2 QuickPos;

	public Vector2 EquipPos;

	public Vector2 ToQuickDir;

	public Vector2 ToEquipDir;

	public Rect rectEquipTitle;

	private InventoryManagerScript mInventoryManagerScript;

	private int SlotBoxSize = 67;

	private float fWindowScroll;

	private float fScrollStart;

	public float fScrollFos;

	private GUIStyle equipTitleStype;

	public Texture backFillImage;

	private GUIStyle rightLabel;

	private GUIStyle equipfont;

	private Color emptyColor;

	private Color fullColor;

	public bool bSend;

	public bool bHide;

	private InventoryManagerScript.PlayerInventoryItem mDownItem;

	private string[] slotName;

	public Panel_Equip()
	{
		ref Color reference = ref emptyColor;
		reference = new Color(1f, 1f, 1f, 0.8f);
		emptyColor = emptyColor;
		ref Color reference2 = ref fullColor;
		reference2 = new Color(0.6f, 1f, 0f, 0.8f);
		fullColor = fullColor;
		slotName = new string[11]
		{
			"HEAD", "FACE", "BACK", "CHEST", "LEGS", "FEET", "WEAPON", "WEAPON", "VEHICLE", "BOOSTS",
			"POTIONS"
		};
	}

	private void Start()
	{
		fQuiAni = new float[3];
		fQuiAni[0] = 0f;
		fQuiAni[1] = 0.2f;
		fQuiAni[2] = 0.6f;
		for (int i = 0; i < slotName.Length; i++)
		{
			slotName[i] = TextManager.GetStr(slotName[i]);
		}
		slotName[6] += " 1";
		slotName[7] += " 2";
		if (localized.quickSlot == eQuickSlot.eQuick)
		{
			ref Rect reference = ref rectEquipTitle;
			reference = new Rect(0f, 3f, 64f, 9f);
			ref Rect equippedContentRect = ref EquippedContentRect;
			equippedContentRect = new Rect(0f, 13f, 66f, 625f);
			xSkip = 524;
			qAni = QuickBarAni.QuickBarAni_None;
			bButClick = false;
			fAniTime = 0f;
		}
		else
		{
			ref Rect reference2 = ref rectEquipTitle;
			reference2 = new Rect(0f, 3f, 64f, 13f);
			ref Rect equippedContentRect2 = ref EquippedContentRect;
			equippedContentRect2 = new Rect(0f, 14f, 66f, 625f);
		}
		ref Rect quickShadowRect = ref QuickShadowRect;
		quickShadowRect = new Rect(65f, 0f, 8f, 643f);
		ref Rect quickToggleRect = ref QuickToggleRect;
		quickToggleRect = new Rect(66f, 0f, 23f, 34f);
		mInventoryManager = GlobalManager.GetManager(11);
		mInventoryManagerScript = (InventoryManagerScript)mInventoryManager.GetComponent(typeof(InventoryManagerScript));
		fScrollFos = 1f;
		equipTitleStype = mInventoryManagerScript.FFGuiSkin.GetStyle("equipbar");
		equipfont = mInventoryManagerScript.FFGuiSkin.GetStyle("equipfont");
		QuickTitle = mInventoryManagerScript.FFGuiSkin.GetStyle("quicktitle");
		QuickToggle = mInventoryManagerScript.FFGuiSkin.GetStyle("quicktoggle");
		QuickShadow = mInventoryManagerScript.FFGuiSkin.GetStyle("quickshadow");
		Combi = mInventoryManagerScript.FFGuiSkin.GetStyle("combi");
	}

	private void Update()
	{
		if (bButClick)
		{
			bButClick = false;
			IsQuick = !IsQuick;
			fAniTime = 0f;
			qAni = QuickBarAni.QuickBarAni_change;
		}
		QuickAni();
	}

	public void ShowWindow()
	{
		fWindowScroll = 0f;
		fScrollStart = Time.time;
		mInventoryManager = GlobalManager.GetManager(11);
		mInventoryManagerScript = (InventoryManagerScript)mInventoryManager.GetComponent(typeof(InventoryManagerScript));
		rightLabel = mInventoryManagerScript.FFGuiSkin.GetStyle("rightLabel");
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
			num2 = InventoryManagerScript.iWidth - xSkip;
		}
		else
		{
			num2 = InventoryManagerScript.iWidth - xSkip;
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
		if (localized.quickSlot == eQuickSlot.eQuick)
		{
			ref Rect equippedPanelRect = ref EquippedPanelRect;
			equippedPanelRect = new Rect(num2, num, 102f, 643f);
			ref Vector2 equipPos = ref EquipPos;
			equipPos = new Vector2(num2, num);
			ref Vector2 quickPos = ref QuickPos;
			quickPos = new Vector2(num2 + 21, num + 36);
			if (qAni == QuickBarAni.QuickBarAni_None)
			{
				if (IsQuick)
				{
					ref Rect equippedPanelRectNew = ref EquippedPanelRectNew;
					equippedPanelRectNew = new Rect(QuickPos.x, QuickPos.y, EquippedPanelRect.width, EquippedPanelRect.height);
					ref Rect quickPanelRect = ref QuickPanelRect;
					quickPanelRect = new Rect(EquipPos.x, EquipPos.y, EquippedPanelRect.width, EquippedPanelRect.height);
				}
				else
				{
					ref Rect quickPanelRect2 = ref QuickPanelRect;
					quickPanelRect2 = new Rect(QuickPos.x, QuickPos.y, EquippedPanelRect.width, EquippedPanelRect.height);
					ref Rect equippedPanelRectNew2 = ref EquippedPanelRectNew;
					equippedPanelRectNew2 = new Rect(EquipPos.x, EquipPos.y, EquippedPanelRect.width, EquippedPanelRect.height);
				}
			}
		}
		else
		{
			ref Rect equippedPanelRect2 = ref EquippedPanelRect;
			equippedPanelRect2 = new Rect(num2, num, 66f, 639f);
		}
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
		if (qAni != QuickBarAni.QuickBarAni_None)
		{
			GUI.enabled = false;
		}
		ScrollWindow();
		GUI.depth = 9;
		if (mInventoryManagerScript.PopupWindowIsModal)
		{
			GUI.enabled = false;
		}
		if (cnSystemMessageManager.IsSysPopUp() || PopupControll.IsShowPopup())
		{
			GUI.enabled = false;
		}
		Color backgroundColor = new Color(1f, 1f, 1f);
		GUI.backgroundColor = backgroundColor;
		if (localized.quickSlot == eQuickSlot.eQuick)
		{
			if (IsQuick)
			{
				GUI.enabled = false;
				DoEquipPanelNew();
				GUI.enabled = true;
				DoQuick();
			}
			else
			{
				GUI.enabled = false;
				DoQuick();
				GUI.enabled = true;
				DoEquipPanelNew();
			}
			DoBattery();
		}
		else
		{
			DoEquipPanel();
		}
	}

	private void QuickAni()
	{
		if (qAni == QuickBarAni.QuickBarAni_change)
		{
			fAniTime += Time.deltaTime;
			if (IsQuick)
			{
				ref Rect equippedPanelRectNew = ref EquippedPanelRectNew;
				equippedPanelRectNew = new Rect(EquipPos.x - 2f, EquipPos.y - 2f, EquippedPanelRect.width, EquippedPanelRect.height);
				ref Rect quickPanelRect = ref QuickPanelRect;
				quickPanelRect = new Rect(QuickPos.x + 2f, QuickPos.y + 2f, EquippedPanelRect.width, EquippedPanelRect.height);
				ref Vector2 toEquipDir = ref ToEquipDir;
				toEquipDir = new Vector2(EquippedPanelRectNew.left - QuickPos.x, EquippedPanelRectNew.top - QuickPos.y);
				ref Vector2 toQuickDir = ref ToQuickDir;
				toQuickDir = new Vector2(QuickPanelRect.left - EquipPos.x, QuickPanelRect.top - EquipPos.y);
			}
			else
			{
				ref Rect quickPanelRect2 = ref QuickPanelRect;
				quickPanelRect2 = new Rect(EquipPos.x - 2f, EquipPos.y - 2f, EquippedPanelRect.width, EquippedPanelRect.height);
				ref Rect equippedPanelRectNew2 = ref EquippedPanelRectNew;
				equippedPanelRectNew2 = new Rect(QuickPos.x + 2f, QuickPos.y + 2f, EquippedPanelRect.width, EquippedPanelRect.height);
				ref Vector2 toEquipDir2 = ref ToEquipDir;
				toEquipDir2 = new Vector2(QuickPanelRect.left - QuickPos.x, QuickPanelRect.top - QuickPos.y);
				ref Vector2 toQuickDir2 = ref ToQuickDir;
				toQuickDir2 = new Vector2(EquippedPanelRectNew.left - EquipPos.x, EquippedPanelRectNew.top - EquipPos.y);
			}
			if (fAniTime > fQuiAni[1])
			{
				fAniTime = 0f;
				qAni = QuickBarAni.QuickBarAni_Move;
			}
		}
		else
		{
			if (qAni != QuickBarAni.QuickBarAni_Move)
			{
				return;
			}
			fAniTime += Time.deltaTime;
			if (fAniTime > fQuiAni[2])
			{
				fAniTime = fQuiAni[2];
			}
			float num = 1f - Mathf.Sin((float)Math.PI / 2f * fAniTime / fQuiAni[2]);
			if (IsQuick)
			{
				Vector2 vector = new Vector2(QuickPos.x + ToEquipDir.x * num, QuickPos.y + ToEquipDir.y * num);
				ref Rect equippedPanelRectNew3 = ref EquippedPanelRectNew;
				equippedPanelRectNew3 = new Rect(vector.x, vector.y, EquippedPanelRect.width, EquippedPanelRect.height);
				vector = new Vector2(EquipPos.x + ToQuickDir.x * num, EquipPos.y + ToQuickDir.y * num);
				ref Rect quickPanelRect3 = ref QuickPanelRect;
				quickPanelRect3 = new Rect(vector.x, vector.y, EquippedPanelRect.width, EquippedPanelRect.height);
			}
			else
			{
				Vector2 vector = new Vector2(QuickPos.x + ToEquipDir.x * num, QuickPos.y + ToEquipDir.y * num);
				ref Rect quickPanelRect4 = ref QuickPanelRect;
				quickPanelRect4 = new Rect(vector.x, vector.y, EquippedPanelRect.width, EquippedPanelRect.height);
				vector = new Vector2(EquipPos.x + ToQuickDir.x * num, EquipPos.y + ToQuickDir.y * num);
				ref Rect equippedPanelRectNew4 = ref EquippedPanelRectNew;
				equippedPanelRectNew4 = new Rect(vector.x, vector.y, EquippedPanelRect.width, EquippedPanelRect.height);
			}
			if (fAniTime >= fQuiAni[2])
			{
				if (IsQuick)
				{
					ref Rect equippedPanelRectNew5 = ref EquippedPanelRectNew;
					equippedPanelRectNew5 = new Rect(QuickPos.x, QuickPos.y, EquippedPanelRect.width, EquippedPanelRect.height);
					ref Rect quickPanelRect5 = ref QuickPanelRect;
					quickPanelRect5 = new Rect(EquipPos.x, EquipPos.y, EquippedPanelRect.width, EquippedPanelRect.height);
				}
				else
				{
					ref Rect quickPanelRect6 = ref QuickPanelRect;
					quickPanelRect6 = new Rect(QuickPos.x, QuickPos.y, EquippedPanelRect.width, EquippedPanelRect.height);
					ref Rect equippedPanelRectNew6 = ref EquippedPanelRectNew;
					equippedPanelRectNew6 = new Rect(EquipPos.x, EquipPos.y, EquippedPanelRect.width, EquippedPanelRect.height);
				}
				qAni = QuickBarAni.QuickBarAni_None;
			}
		}
	}

	private void DoEquipPanelType(int iSlot, InventoryManagerScript.sItemType type)
	{
		_ = 183;
		_003C_003Ec__CompilerGenerated60 obj = new _003C_003Ec__CompilerGenerated60(this);
		if (obj._003C61_003A_003C_003ETHIS_003E.mInventoryManagerScript != null && obj._003C61_003A_003C_003ETHIS_003E.rightLabel == null)
		{
			obj._003C61_003A_003C_003ETHIS_003E.rightLabel = obj._003C61_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin.GetStyle("rightLabel");
		}
		_ = 184;
		_003C_003Ec__CompilerGenerated352 obj2 = new _003C_003Ec__CompilerGenerated352();
		obj2._003C281_003Ascope61_003E = obj;
		obj2._003C281_003AiEquipSlot_003E = (int)type;
		if (type == InventoryManagerScript.sItemType.eItemType_Vehicle)
		{
			obj2._003C281_003AiEquipSlot_003E = 8;
		}
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C61_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj2._003CDoEquipPanelType_003Ec__353<InventoryManagerScript.PlayerInventoryItem>);
		bool flag = true;
		if (obj._003C61_003A_003C_003ETHIS_003E.mInventoryManagerScript.InvenMode == GUIMode.eGui_Trade || obj._003C61_003A_003C_003ETHIS_003E.mInventoryManagerScript.InvenMode == GUIMode.eGui_Vendor || obj._003C61_003A_003C_003ETHIS_003E.mInventoryManagerScript.InvenMode == GUIMode.eGui_Bank || obj._003C61_003A_003C_003ETHIS_003E.mInventoryManagerScript.InvenMode == GUIMode.eGui_Enchant)
		{
			flag = false;
		}
		Rect position = new Rect(0f, 62 * iSlot, 64f, 64f);
		if (playerInventoryItem != null)
		{
			obj._003C61_003A_003C_003ETHIS_003E.mInventoryManagerScript.DragButton(position, new GUIContent(playerInventoryItem.icon), obj._003C61_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlot, playerInventoryItem, flag, flag, type);
			short num = (short)((playerInventoryItem.iOpt >> 16) & 0xFFFF);
			if (localized.combine == eCombine.eUse && num > 0)
			{
				Rect position2 = new Rect(position.x + 36f, position.y + 36f, 26f, 26f);
				GUI.Label(position2, "", obj._003C61_003A_003C_003ETHIS_003E.Combi);
			}
			if (localized.korEnchant == eKorEnchant.eUse && (playerInventoryItem.iOpt & 0xFFFF) > 1)
			{
				int num2 = playerInventoryItem.iOpt & 0xFFFF;
				num2--;
				Rect position3 = new Rect(position.x, position.y + 55f, 25f, 12f);
				GUI.Label(position3, "+" + num2, "enchantlevel");
			}
			GUI.color = obj._003C61_003A_003C_003ETHIS_003E.fullColor;
		}
		else
		{
			obj._003C61_003A_003C_003ETHIS_003E.mInventoryManagerScript.DragButton(position, new GUIContent(""), obj._003C61_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(0, (int)type, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, flag, type);
			GUI.color = obj._003C61_003A_003C_003ETHIS_003E.emptyColor;
		}
		if (obj._003C61_003A_003C_003ETHIS_003E.mInventoryManagerScript.InvenMode == GUIMode.eGui_Trade && playerInventoryItem != null && Event.current.type == EventType.MouseUp && position.Contains(Event.current.mousePosition) && Input.GetMouseButtonUp(0))
		{
			GUIMode invenMode = obj._003C61_003A_003C_003ETHIS_003E.mInventoryManagerScript.InvenMode;
			int iSlotType = playerInventoryItem.iSlotType;
			Rect pos = new Rect(-1f, -1f, 0f, 0f);
			PopupControll.Popup((int)invenMode, iSlotType, pos, 7, playerInventoryItem, obj._003C61_003A_003C_003ETHIS_003E.mInventoryManagerScript.ownstatus, obj._003C61_003A_003C_003ETHIS_003E.mInventoryManagerScript);
		}
		Rect position4 = new Rect(0f, 62 * iSlot - 2, 60f, 19f);
		GUI.Label(position4, obj._003C61_003A_003C_003ETHIS_003E.slotName[iSlot], obj._003C61_003A_003C_003ETHIS_003E.equipfont);
		GUI.color = Color.white;
		if (type == InventoryManagerScript.sItemType.eItemType_General)
		{
			type = InventoryManagerScript.sItemType.eItemType_Hand;
		}
		if (obj._003C61_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0 && obj._003C61_003A_003C_003ETHIS_003E.mInventoryManagerScript.mActiveDragItem.ItemType == type)
		{
			Color backgroundColor = new Color(1f, 1f, 1f, 0.6f);
			GUI.backgroundColor = backgroundColor;
			Rect position5 = new Rect(0f, 62 * iSlot, 64f, 64f);
			GUI.Button(position5, "", obj._003C61_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty);
		}
	}

	private void DoEquipPanel()
	{
		int num = 0;
		GUI.BeginGroup(EquippedPanelRect);
		GUI.Label(rectEquipTitle, " " + TextManager.GetStr("Equipped"), equipTitleStype);
		GUI.BeginGroup(EquippedContentRect);
		DoEquipPanelType(num++, InventoryManagerScript.sItemType.eItemType_Head);
		DoEquipPanelType(num++, InventoryManagerScript.sItemType.eItemType_Face);
		DoEquipPanelType(num++, InventoryManagerScript.sItemType.eItemType_Back);
		DoEquipPanelType(num++, InventoryManagerScript.sItemType.eItemType_UpperBody);
		DoEquipPanelType(num++, InventoryManagerScript.sItemType.eItemType_LowerBody);
		DoEquipPanelType(num++, InventoryManagerScript.sItemType.eItemType_Foot);
		DoEquipPanelType(num++, InventoryManagerScript.sItemType.eItemType_Hand);
		DoEquipPanelType(num++, InventoryManagerScript.sItemType.eItemType_General);
		DoEquipPanelType(num++, InventoryManagerScript.sItemType.eItemType_Vehicle);
		InventoryManagerScript inventoryManagerScript = mInventoryManagerScript;
		Rect position = new Rect(0f, 62 * num, 64f, 30f);
		inventoryManagerScript.DragButton(position, new GUIContent(""), mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(0, 140, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: false, InventoryManagerScript.sItemType.eItemType_Cash);
		Rect position2 = new Rect(32f, 62 * num + 5, 30f, 28f);
		GUI.DrawTexture(position2, mInventoryManagerScript.BoostText);
		Rect position3 = new Rect(0f, 62 * num - 2, 60f, 19f);
		GUI.Label(position3, slotName[num], equipfont);
		Rect position4 = new Rect(4f, num * 62 + 8, 64f, 30f);
		GUI.Label(position4, mInventoryManagerScript.ownstatus.iBatteryWpn.ToString());
		InventoryManagerScript inventoryManagerScript2 = mInventoryManagerScript;
		Rect position5 = new Rect(0f, 62 * num + 30, 64f, 30f);
		inventoryManagerScript2.DragButton(position5, new GUIContent(""), mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(0, 140, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: false, InventoryManagerScript.sItemType.eItemType_Cash);
		Rect position6 = new Rect(32f, 62 * num + 34, 30f, 28f);
		GUI.DrawTexture(position6, mInventoryManagerScript.PotionText);
		Rect position7 = new Rect(0f, 62 * num + 27, 60f, 19f);
		GUI.Label(position7, slotName[num + 1], equipfont);
		Rect position8 = new Rect(4f, num++ * 62 + 38, 64f, 30f);
		GUI.Label(position8, mInventoryManagerScript.ownstatus.iBatteryNano.ToString());
		GUI.EndGroup();
		GUI.EndGroup();
	}

	private void DoQuick()
	{
		_ = 185;
		_003C_003Ec__CompilerGenerated61 obj = new _003C_003Ec__CompilerGenerated61(this);
		int num = 32;
		int num2 = 0;
		int num3 = 0;
		GUI.BeginGroup(obj._003C62_003A_003C_003ETHIS_003E.QuickPanelRect);
		GUI.Label(obj._003C62_003A_003C_003ETHIS_003E.rectEquipTitle, "Quick", obj._003C62_003A_003C_003ETHIS_003E.QuickTitle);
		GUI.BeginGroup(obj._003C62_003A_003C_003ETHIS_003E.EquippedContentRect);
		_ = 186;
		_003C_003Ec__CompilerGenerated354 obj2 = new _003C_003Ec__CompilerGenerated354();
		obj2._003C282_003Ascope62_003E = obj;
		obj2._003C282_003Ai_003E = 0;
		while (obj2._003C282_003Ai_003E < 8)
		{
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C62_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj2._003CDoQuick_003Ec__355<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem != null)
			{
				bool flag = GUI.enabled;
				Logger.Log("Temp item " + playerInventoryItem.iQuickSlot);
				GUIStyle style = obj._003C62_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlot;
				if ((playerInventoryItem.ItemType <= InventoryManagerScript.sItemType.eItemType_Back || playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Vehicle) && !obj._003C62_003A_003C_003ETHIS_003E.mInventoryManagerScript.EnableEquip((int)playerInventoryItem.ItemType, playerInventoryItem.iID, playerInventoryItem.iOpt))
				{
					style = obj._003C62_003A_003C_003ETHIS_003E.mInventoryManagerScript.redItemBox;
				}
				if (obj._003C62_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0 && obj._003C62_003A_003C_003ETHIS_003E.mInventoryManagerScript.mActiveDragItem.SlotID == obj2._003C282_003Ai_003E)
				{
					Color color = new Color(1f, 1f, 1f, 0.5f);
					GUI.color = color;
					InventoryManagerScript inventoryManagerScript = obj._003C62_003A_003C_003ETHIS_003E.mInventoryManagerScript;
					Rect position = new Rect(0f, obj2._003C282_003Ai_003E * 62, 64f, 64f);
					inventoryManagerScript.DragButton(position, new GUIContent(playerInventoryItem.icon), style, playerInventoryItem, mIsDraggable: true, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_Quick);
					if (playerInventoryItem.ItemType < InventoryManagerScript.sItemType.eItemType_Head)
					{
						short num4 = (short)((playerInventoryItem.iOpt >> 16) & 0xFFFF);
						if (localized.combine == eCombine.eUse && num4 > 0)
						{
							Rect position2 = new Rect(36f, obj2._003C282_003Ai_003E * 62 + 36, 26f, 26f);
							GUI.Label(position2, "", obj._003C62_003A_003C_003ETHIS_003E.Combi);
						}
						if (localized.korEnchant == eKorEnchant.eUse && (playerInventoryItem.iOpt & 0xFFFF) > 1)
						{
							int num5 = playerInventoryItem.iOpt & 0xFFFF;
							num5--;
							Rect position3 = new Rect(36f, obj2._003C282_003Ai_003E * 62 + 55, 25f, 12f);
							GUI.Label(position3, "+" + num5, "enchantlevel");
						}
					}
					Color color2 = new Color(1f, 1f, 1f);
					GUI.color = color2;
				}
				else
				{
					InventoryManagerScript inventoryManagerScript2 = obj._003C62_003A_003C_003ETHIS_003E.mInventoryManagerScript;
					Rect position4 = new Rect(0f, obj2._003C282_003Ai_003E * 62, 64f, 64f);
					inventoryManagerScript2.DragButton(position4, new GUIContent(playerInventoryItem.icon), style, playerInventoryItem, mIsDraggable: true, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_Quick);
					if (playerInventoryItem.ItemType < InventoryManagerScript.sItemType.eItemType_Head)
					{
						short num6 = (short)((playerInventoryItem.iOpt >> 16) & 0xFFFF);
						if (localized.combine == eCombine.eUse && num6 > 0)
						{
							Rect position5 = new Rect(36f, obj2._003C282_003Ai_003E * 62 + 36, 26f, 26f);
							GUI.Label(position5, "", obj._003C62_003A_003C_003ETHIS_003E.Combi);
						}
						if (localized.korEnchant == eKorEnchant.eUse && (playerInventoryItem.iOpt & 0xFFFF) > 1)
						{
							int num7 = playerInventoryItem.iOpt & 0xFFFF;
							num7--;
							Rect position6 = new Rect(36f, obj2._003C282_003Ai_003E * 62 + 55, 25f, 12f);
							GUI.Label(position6, "+" + num7, "enchantlevel");
						}
					}
				}
				if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
				{
				}
				GUI.enabled = flag;
				Rect rect = new Rect(1f, obj2._003C282_003Ai_003E * 62 + 1, 62f, 62f);
				GameCondition.QuickItemCool(rect, playerInventoryItem);
			}
			else
			{
				bool mIsDropTarget = true;
				if (obj2._003C282_003Ai_003E > 7)
				{
					mIsDropTarget = false;
				}
				if (obj._003C62_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0)
				{
					Color backgroundColor = new Color(0.7f, 0.7f, 0.7f);
					GUI.backgroundColor = backgroundColor;
					InventoryManagerScript inventoryManagerScript3 = obj._003C62_003A_003C_003ETHIS_003E.mInventoryManagerScript;
					Rect position7 = new Rect(0f, obj2._003C282_003Ai_003E * 62, 64f, 64f);
					inventoryManagerScript3.DragButton(position7, new GUIContent(""), obj._003C62_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(16, obj2._003C282_003Ai_003E, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget, InventoryManagerScript.sItemType.eItemType_Quick);
					Color backgroundColor2 = new Color(1f, 1f, 1f);
					GUI.backgroundColor = backgroundColor2;
				}
				else
				{
					InventoryManagerScript inventoryManagerScript4 = obj._003C62_003A_003C_003ETHIS_003E.mInventoryManagerScript;
					Rect position8 = new Rect(0f, obj2._003C282_003Ai_003E * 62, 64f, 64f);
					inventoryManagerScript4.DragButton(position8, new GUIContent(""), obj._003C62_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(16, obj2._003C282_003Ai_003E, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget, InventoryManagerScript.sItemType.eItemType_Quick);
				}
			}
			if (obj2._003C282_003Ai_003E < 6)
			{
				if (obj2._003C282_003Ai_003E == 5)
				{
					Rect position9 = new Rect(55f, obj2._003C282_003Ai_003E * 62 + 45, 64f, 64f);
					GUI.Label(position9, "0");
				}
				else
				{
					Rect position10 = new Rect(55f, obj2._003C282_003Ai_003E * 62 + 45, 64f, 64f);
					GUI.Label(position10, (obj2._003C282_003Ai_003E + 5).ToString());
				}
			}
			else if (obj2._003C282_003Ai_003E < 8)
			{
				if (obj2._003C282_003Ai_003E == 6)
				{
					Rect position11 = new Rect(55f, obj2._003C282_003Ai_003E * 62 + 45, 64f, 64f);
					GUI.Label(position11, "-");
				}
				else
				{
					Rect position12 = new Rect(55f, obj2._003C282_003Ai_003E * 62 + 45, 64f, 64f);
					GUI.Label(position12, "=");
				}
			}
			obj2._003C282_003Ai_003E++;
		}
		GUI.EndGroup();
		GUI.EndGroup();
	}

	private void DoEquipPanelNew()
	{
		int num = 0;
		GUI.BeginGroup(EquippedPanelRectNew);
		GUI.Label(rectEquipTitle, "Equip", QuickTitle);
		GUI.BeginGroup(EquippedContentRect);
		DoEquipPanelType(num++, InventoryManagerScript.sItemType.eItemType_Head);
		DoEquipPanelType(num++, InventoryManagerScript.sItemType.eItemType_Face);
		DoEquipPanelType(num++, InventoryManagerScript.sItemType.eItemType_Back);
		DoEquipPanelType(num++, InventoryManagerScript.sItemType.eItemType_UpperBody);
		DoEquipPanelType(num++, InventoryManagerScript.sItemType.eItemType_LowerBody);
		DoEquipPanelType(num++, InventoryManagerScript.sItemType.eItemType_Foot);
		DoEquipPanelType(num++, InventoryManagerScript.sItemType.eItemType_Hand);
		DoEquipPanelType(num++, InventoryManagerScript.sItemType.eItemType_General);
		GUI.EndGroup();
		GUI.EndGroup();
	}

	private void DoBattery()
	{
		int num = 8;
		GUI.BeginGroup(EquippedPanelRect);
		if (qAni == QuickBarAni.QuickBarAni_None)
		{
			GUI.Label(QuickShadowRect, " ", QuickShadow);
		}
		if (GUI.Button(QuickToggleRect, "", QuickToggle))
		{
			SoundUtil.Playsound("Tab_Click01");
			bButClick = true;
		}
		GUI.BeginGroup(EquippedContentRect);
		DoEquipPanelType(num++, InventoryManagerScript.sItemType.eItemType_Vehicle);
		InventoryManagerScript inventoryManagerScript = mInventoryManagerScript;
		Rect position = new Rect(0f, 62 * num, 64f, 30f);
		inventoryManagerScript.DragButton(position, new GUIContent(""), mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(0, 140, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: false, InventoryManagerScript.sItemType.eItemType_Cash);
		Rect position2 = new Rect(32f, 62 * num, 32f, 30f);
		GUI.DrawTexture(position2, mInventoryManagerScript.BoostText);
		Rect position3 = new Rect(0f, 62 * num + 2, 60f, 19f);
		GUI.Label(position3, slotName[num], equipfont);
		Rect position4 = new Rect(0f, num * 62, 64f, 30f);
		GUI.Label(position4, mInventoryManagerScript.ownstatus.iBatteryWpn.ToString());
		InventoryManagerScript inventoryManagerScript2 = mInventoryManagerScript;
		Rect position5 = new Rect(0f, 62 * num + 30, 64f, 30f);
		inventoryManagerScript2.DragButton(position5, new GUIContent(""), mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(0, 140, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: false, InventoryManagerScript.sItemType.eItemType_Cash);
		Rect position6 = new Rect(32f, 62 * num + 30, 32f, 30f);
		GUI.DrawTexture(position6, mInventoryManagerScript.PotionText);
		Rect position7 = new Rect(0f, 62 * num + 32, 60f, 19f);
		GUI.Label(position7, slotName[num + 1], equipfont);
		Rect position8 = new Rect(0f, num++ * 62 + 30, 64f, 30f);
		GUI.Label(position8, mInventoryManagerScript.ownstatus.iBatteryNano.ToString());
		GUI.EndGroup();
		GUI.EndGroup();
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Panel_NewEmail : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated62
	{
		internal Panel_NewEmail _003C63_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated62(Panel_NewEmail parent)
		{
			_003C63_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated63
	{
		internal Panel_NewEmail _003C64_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated63(Panel_NewEmail parent)
		{
			_003C64_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated64
	{
		internal Panel_NewEmail _003C65_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated64(Panel_NewEmail parent)
		{
			_003C65_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated356
	{
		internal int _003C283_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated62 _003C283_003Ascope63_003E;

		[CompilerGenerated]
		internal bool _003COnGUI_003Ec__357<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 15 && PII.BankSlotID == _003C283_003Ai_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated358
	{
		internal int _003C284_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated63 _003C284_003Ascope64_003E;

		[CompilerGenerated]
		internal bool _003CDoText_003Ec__359<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 15 && PII.BankSlotID == _003C284_003Ai_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated360
	{
		internal int _003C285_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated63 _003C285_003Ascope64_003E;

		[CompilerGenerated]
		internal bool _003CDoText_003Ec__361<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 15 && PII.BankSlotID == _003C285_003Ai_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated362
	{
		internal int _003C286_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated64 _003C286_003Ascope65_003E;

		[CompilerGenerated]
		internal bool _003CDoButton_003Ec__363<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 15 && PII.BankSlotID == _003C286_003Ai_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated364
	{
		internal int _003C287_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated64 _003C287_003Ascope65_003E;

		[CompilerGenerated]
		internal bool _003CDoButton_003Ec__365<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 15 && PII.BankSlotID == _003C287_003Ai_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated366
	{
		internal int _003C288_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated64 _003C288_003Ascope65_003E;

		[CompilerGenerated]
		internal bool _003CDoButton_003Ec__367<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 15 && PII.BankSlotID == _003C288_003Ai_003E;
		}
	}

	public Rect rectEmail;

	public Rect rectEmailRect;

	public Rect rectMailTitle;

	public Rect rectCloseBut;

	public Rect rectTo;

	public Rect rectSubjectNew;

	public Rect rectToName;

	public Rect rectSubjectNameNew;

	public Rect rectBuddyBut;

	public Rect rectSubjectDataNew;

	public Rect rectSubjectDataNewBack;

	public Rect rectClipBoxNew;

	public Rect rectAttStr;

	public Rect rectItemBoxNew;

	public Rect rectAddTarosBut;

	public Rect rectTarosNew;

	public Rect rectPostage;

	public Rect rectCancelBut;

	public Rect rectSendBut;

	public Rect rectBuddyBox;

	public Rect rectBuddyTitle;

	public Rect rectBuddyClose;

	public Rect rectBuddyListBox;

	public Rect rectBuddyListBut;

	public Texture buddyTexture;

	private Rect rectCacuBox;

	private Rect rectCacuTitle;

	private Rect rectCacuCloseBut;

	private Rect rectValueType;

	private Rect rectCacuWindow;

	private Rect[] rectCacuBut;

	private Rect rectCacuValRect;

	private Rect rectCacuEnter;

	public Texture cacuTexture;

	public Texture cacuButtonBack;

	private GUIStyle[] butstyle;

	private long iMaxNums;

	private long iCacuNums;

	public Vector2 scrBuddyPos;

	public Vector2 scrTextPos;

	public string username;

	public string subject;

	public string subdata;

	public int taros;

	public int iPostage;

	public int iMaxOptCount;

	public GameObject mInventoryManager;

	private InventoryManagerScript mInventoryManagerScript;

	private long SelectUser;

	private bool bBuddyWindow;

	private bool bCalWindow;

	public bool bSend;

	public bool bMailSend;

	public bool bInArea;

	private bool inText;

	private List<sBuddyBaseInfo> buddyList;

	private float fWindowScroll;

	public float fScrollFos;

	public Texture imageBack;

	public Texture clip;

	public Panel_NewEmail()
	{
		ref Rect reference = ref rectEmail;
		reference = new Rect(0f, 0f, 940f, 634f);
		rectEmail = rectEmail;
		ref Rect reference2 = ref rectValueType;
		reference2 = new Rect(8f, 47f, 188f, 20f);
		rectValueType = rectValueType;
		rectCacuBut = new Rect[12];
		ref Rect reference3 = ref rectCacuValRect;
		reference3 = new Rect(1f, 1f, 132f, 20f);
		rectCacuValRect = rectCacuValRect;
		ref Rect reference4 = ref rectCacuEnter;
		reference4 = new Rect(30f, 200f, 132f, 27f);
		rectCacuEnter = rectCacuEnter;
		butstyle = new GUIStyle[12];
		scrBuddyPos = Vector2.zero;
		scrTextPos = Vector2.zero;
		username = "";
		subject = "";
		subdata = "";
		buddyList = new List<sBuddyBaseInfo>();
	}

	private void Start()
	{
		mInventoryManager = GlobalManager.GetManager(11);
		mInventoryManagerScript = (InventoryManagerScript)mInventoryManager.GetComponent(typeof(InventoryManagerScript));
		subject = "";
		subdata = "";
		ref Rect reference = ref rectEmail;
		reference = new Rect(0f, 0f, 940f, 634f);
		ref Rect reference2 = ref rectEmailRect;
		reference2 = new Rect(6f, 3f, 565f, 600f);
		ref Rect reference3 = ref rectMailTitle;
		reference3 = new Rect(14f, 2f, 130f, 15f);
		ref Rect reference4 = ref rectCloseBut;
		reference4 = new Rect(534f, 15f, 30f, 30f);
		ref Rect reference5 = ref rectTo;
		reference5 = new Rect(20f, 37f, 80f, 20f);
		ref Rect reference6 = ref rectSubjectNew;
		reference6 = new Rect(20f, 77f, 80f, 20f);
		ref Rect reference7 = ref rectToName;
		reference7 = new Rect(115f, 40f, 280f, 20f);
		ref Rect reference8 = ref rectSubjectNameNew;
		reference8 = new Rect(115f, 80f, 234f, 20f);
		ref Rect reference9 = ref rectBuddyBut;
		reference9 = new Rect(408f, 36f, 115f, 22f);
		ref Rect reference10 = ref rectSubjectDataNew;
		reference10 = new Rect(18f, 120f, 536f, 206f);
		ref Rect reference11 = ref rectClipBoxNew;
		reference11 = new Rect(25f, 347f, 26f, 20f);
		ref Rect reference12 = ref rectAttStr;
		reference12 = new Rect(50f, 344f, 130f, 20f);
		ref Rect reference13 = ref rectItemBoxNew;
		reference13 = new Rect(30f, 392f, 68f, 64f);
		ref Rect reference14 = ref rectAddTarosBut;
		reference14 = new Rect(327f, 453f, 206f, 20f);
		ref Rect reference15 = ref rectTarosNew;
		reference15 = new Rect(341f, 411f, 145f, 20f);
		ref Rect reference16 = ref rectPostage;
		reference16 = new Rect(10f, 510f, 545f, 18f);
		ref Rect reference17 = ref rectCancelBut;
		reference17 = new Rect(15f, 550f, 150f, 25f);
		ref Rect reference18 = ref rectSendBut;
		reference18 = new Rect(416f, 550f, 130f, 25f);
		ref Rect reference19 = ref rectBuddyBox;
		reference19 = new Rect(568f, 28f, 358f, 255f);
		ref Rect reference20 = ref rectBuddyClose;
		reference20 = new Rect(326f, 2f, 30f, 30f);
		ref Rect reference21 = ref rectBuddyTitle;
		reference21 = new Rect(96f, 14f, 130f, 17f);
		ref Rect reference22 = ref rectBuddyListBox;
		reference22 = new Rect(20f, 54f, 310f, 178f);
		ref Rect reference23 = ref rectBuddyListBut;
		reference23 = new Rect(20f, 54f, 310f, 30f);
		ref Rect reference24 = ref rectSubjectDataNewBack;
		reference24 = new Rect(rectSubjectDataNew.x + 10f, rectSubjectDataNew.y + 10f, rectSubjectDataNew.width - 20f, rectSubjectDataNew.height - 20f);
		iMaxNums = (iCacuNums = 0L);
		ref Rect reference25 = ref rectCacuCloseBut;
		reference25 = new Rect(180f, 2f, 30f, 30f);
		ref Rect reference26 = ref rectCacuBox;
		reference26 = new Rect(564f, 287f, 210f, 255f);
		ref Rect reference27 = ref rectCacuTitle;
		reference27 = new Rect(20f, 15f, 140f, 20f);
		ref Rect reference28 = ref rectCacuWindow;
		reference28 = new Rect(25f, 63f, 136f, 109f);
		ref Rect reference29 = ref rectCacuBut[1];
		reference29 = new Rect(1f, 29f, 44f, 19f);
		ref Rect reference30 = ref rectCacuBut[2];
		reference30 = new Rect(46f, 29f, 44f, 19f);
		ref Rect reference31 = ref rectCacuBut[3];
		reference31 = new Rect(91f, 29f, 44f, 19f);
		ref Rect reference32 = ref rectCacuBut[4];
		reference32 = new Rect(1f, 49f, 44f, 19f);
		ref Rect reference33 = ref rectCacuBut[5];
		reference33 = new Rect(46f, 49f, 44f, 19f);
		ref Rect reference34 = ref rectCacuBut[6];
		reference34 = new Rect(91f, 49f, 44f, 19f);
		ref Rect reference35 = ref rectCacuBut[7];
		reference35 = new Rect(1f, 69f, 44f, 19f);
		ref Rect reference36 = ref rectCacuBut[8];
		reference36 = new Rect(46f, 69f, 44f, 19f);
		ref Rect reference37 = ref rectCacuBut[9];
		reference37 = new Rect(91f, 69f, 44f, 19f);
		ref Rect reference38 = ref rectCacuBut[10];
		reference38 = new Rect(1f, 89f, 44f, 19f);
		ref Rect reference39 = ref rectCacuBut[0];
		reference39 = new Rect(46f, 89f, 44f, 19f);
		ref Rect reference40 = ref rectCacuBut[11];
		reference40 = new Rect(91f, 89f, 44f, 19f);
		butstyle[0] = mInventoryManagerScript.FFGuiSkin.GetStyle("cacubut");
		butstyle[1] = mInventoryManagerScript.FFGuiSkin.GetStyle("cacubut1");
		butstyle[2] = mInventoryManagerScript.FFGuiSkin.GetStyle("cacubut");
		butstyle[3] = mInventoryManagerScript.FFGuiSkin.GetStyle("cacubut3");
		butstyle[4] = mInventoryManagerScript.FFGuiSkin.GetStyle("cacubut");
		butstyle[5] = mInventoryManagerScript.FFGuiSkin.GetStyle("cacubut");
		butstyle[6] = mInventoryManagerScript.FFGuiSkin.GetStyle("cacubut");
		butstyle[7] = mInventoryManagerScript.FFGuiSkin.GetStyle("cacubut");
		butstyle[8] = mInventoryManagerScript.FFGuiSkin.GetStyle("cacubut");
		butstyle[9] = mInventoryManagerScript.FFGuiSkin.GetStyle("cacubut");
		butstyle[10] = mInventoryManagerScript.FFGuiSkin.GetStyle("cacubutc");
		butstyle[11] = mInventoryManagerScript.FFGuiSkin.GetStyle("cacubutn");
		Logger.Log("NewEmail");
		fScrollFos = 1f;
	}

	public void HidePopup()
	{
		bCalWindow = false;
		bBuddyWindow = false;
	}

	public void ShowWindow()
	{
		if (imageBack == null)
		{
			imageBack = AssetLoader.Load("TutorialAssets/emailnew.png", typeof(Texture)) as Texture;
		}
		fWindowScroll = 0f;
		Init();
	}

	private void ScrollWindow()
	{
		int num = 0;
		int num2 = 0;
		if (Screen.width > InventoryManagerScript.iWidth)
		{
			num = (Screen.width - InventoryManagerScript.iWidth) / 2;
		}
		num2 = (Screen.height - InventoryManagerScript.iHeight) / 2;
		if (num2 < 0)
		{
			num2 = 0;
		}
		if (fWindowScroll < 1f)
		{
			fWindowScroll += Time.deltaTime * fScrollFos;
			if (fWindowScroll > 1f)
			{
				fWindowScroll = 1f;
			}
			float num3 = 1f - Mathf.Sin((float)Math.PI / 2f * fWindowScroll);
			num -= (int)((float)num + (rectEmail.width - rectBuddyBox.width) * num3);
			GUI.enabled = false;
		}
		rectEmail.x = num;
		rectEmail.y = num2;
	}

	private void OnGUI()
	{
		_ = 187;
		_003C_003Ec__CompilerGenerated62 obj = new _003C_003Ec__CompilerGenerated62(this);
		if (obj._003C63_003A_003C_003ETHIS_003E.bSend || obj._003C63_003A_003C_003ETHIS_003E.bMailSend)
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		GUI.depth = 8;
		GUISkin skin = GUI.skin;
		GUI.skin = obj._003C63_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin;
		obj._003C63_003A_003C_003ETHIS_003E.ScrollWindow();
		GUI.BeginGroup(obj._003C63_003A_003C_003ETHIS_003E.rectEmail);
		if (obj._003C63_003A_003C_003ETHIS_003E.bBuddyWindow)
		{
			obj._003C63_003A_003C_003ETHIS_003E.DoBuddy(obj._003C63_003A_003C_003ETHIS_003E.rectBuddyBox);
		}
		if (obj._003C63_003A_003C_003ETHIS_003E.bCalWindow)
		{
			obj._003C63_003A_003C_003ETHIS_003E.DoCacuWin(obj._003C63_003A_003C_003ETHIS_003E.rectCacuBox);
		}
		GUI.BeginGroup(obj._003C63_003A_003C_003ETHIS_003E.rectEmailRect, obj._003C63_003A_003C_003ETHIS_003E.imageBack);
		if (cnSystemMessageManager.IsSysPopUp() || obj._003C63_003A_003C_003ETHIS_003E.mInventoryManagerScript.PopupWindowIsModal)
		{
			GUI.enabled = false;
		}
		obj._003C63_003A_003C_003ETHIS_003E.DoButton();
		obj._003C63_003A_003C_003ETHIS_003E.DoText();
		_ = 188;
		_003C_003Ec__CompilerGenerated356 obj2 = new _003C_003Ec__CompilerGenerated356();
		obj2._003C283_003Ascope63_003E = obj;
		obj2._003C283_003Ai_003E = 0;
		while (obj2._003C283_003Ai_003E < 4)
		{
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C63_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj2._003COnGUI_003Ec__357<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem != null)
			{
				GUIStyle style = obj._003C63_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlot;
				if ((playerInventoryItem.ItemType <= InventoryManagerScript.sItemType.eItemType_Back || playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Vehicle) && !obj._003C63_003A_003C_003ETHIS_003E.mInventoryManagerScript.EnableEquip((int)playerInventoryItem.ItemType, playerInventoryItem.iID, playerInventoryItem.iOpt))
				{
					style = obj._003C63_003A_003C_003ETHIS_003E.mInventoryManagerScript.redItemBox;
				}
				if (obj._003C63_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0 && obj._003C63_003A_003C_003ETHIS_003E.mInventoryManagerScript.mActiveDragItem.SlotID == obj2._003C283_003Ai_003E)
				{
					Color color = new Color(1f, 1f, 1f, 0.5f);
					GUI.color = color;
					InventoryManagerScript inventoryManagerScript = obj._003C63_003A_003C_003ETHIS_003E.mInventoryManagerScript;
					Rect position = new Rect(obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.x + obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.width * (float)obj2._003C283_003Ai_003E, obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.y, obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.width, obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.height);
					inventoryManagerScript.DragButton(position, new GUIContent(playerInventoryItem.icon), style, playerInventoryItem, mIsDraggable: true, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
					if (playerInventoryItem.ItemType < InventoryManagerScript.sItemType.eItemType_Head)
					{
						short num = (short)((playerInventoryItem.iOpt >> 16) & 0xFFFF);
						if (localized.combine == eCombine.eUse && num > 0)
						{
							Rect position2 = new Rect(obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.x + obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.width * (float)obj2._003C283_003Ai_003E + 36f, obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.y + 36f, 26f, 26f);
							GUI.Label(position2, "", "combi");
						}
						if (localized.korEnchant == eKorEnchant.eUse && (playerInventoryItem.iOpt & 0xFFFF) > 1)
						{
							int num2 = playerInventoryItem.iOpt & 0xFFFF;
							num2--;
							Rect position3 = new Rect(obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.x + obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.width * (float)obj2._003C283_003Ai_003E, obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.y + 55f, 25f, 12f);
							GUI.Label(position3, "+" + num2, "enchantlevel");
						}
					}
					Color color2 = new Color(1f, 1f, 1f);
					GUI.color = color2;
				}
				else
				{
					InventoryManagerScript inventoryManagerScript2 = obj._003C63_003A_003C_003ETHIS_003E.mInventoryManagerScript;
					Rect position4 = new Rect(obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.x + obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.width * (float)obj2._003C283_003Ai_003E, obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.y, obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.width, obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.height);
					inventoryManagerScript2.DragButton(position4, new GUIContent(playerInventoryItem.icon), style, playerInventoryItem, mIsDraggable: true, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
					if (playerInventoryItem.ItemType < InventoryManagerScript.sItemType.eItemType_Head)
					{
						short num3 = (short)((playerInventoryItem.iOpt >> 16) & 0xFFFF);
						if (localized.combine == eCombine.eUse && num3 > 0)
						{
							Rect position5 = new Rect(obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.x + obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.width * (float)obj2._003C283_003Ai_003E + 36f, obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.y + 36f, 26f, 26f);
							GUI.Label(position5, "", "combi");
						}
						if (localized.korEnchant == eKorEnchant.eUse && (playerInventoryItem.iOpt & 0xFFFF) > 1)
						{
							int num4 = playerInventoryItem.iOpt & 0xFFFF;
							num4--;
							Rect position6 = new Rect(obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.x + obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.width * (float)obj2._003C283_003Ai_003E, obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.y + 55f, 25f, 12f);
							GUI.Label(position6, "+" + num4, "enchantlevel");
						}
					}
				}
				if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
				{
					Rect position7 = new Rect(obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.x + obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.width * (float)obj2._003C283_003Ai_003E + 5f, obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.y + 5f, obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.width, obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.height);
					GUI.Label(position7, playerInventoryItem.iOpt.ToString());
				}
			}
			else if (obj._003C63_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0)
			{
				Color backgroundColor = new Color(0.7f, 0.7f, 0.7f);
				GUI.backgroundColor = backgroundColor;
				InventoryManagerScript inventoryManagerScript3 = obj._003C63_003A_003C_003ETHIS_003E.mInventoryManagerScript;
				Rect position8 = new Rect(obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.x + obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.width * (float)obj2._003C283_003Ai_003E, obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.y, obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.width, obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.height);
				inventoryManagerScript3.DragButton(position8, new GUIContent(""), obj._003C63_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(15, obj2._003C283_003Ai_003E, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
				Color backgroundColor2 = new Color(1f, 1f, 1f);
				GUI.backgroundColor = backgroundColor2;
			}
			else
			{
				InventoryManagerScript inventoryManagerScript4 = obj._003C63_003A_003C_003ETHIS_003E.mInventoryManagerScript;
				Rect position9 = new Rect(obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.x + obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.width * (float)obj2._003C283_003Ai_003E, obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.y, obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.width, obj._003C63_003A_003C_003ETHIS_003E.rectItemBoxNew.height);
				inventoryManagerScript4.DragButton(position9, new GUIContent(""), obj._003C63_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(15, obj2._003C283_003Ai_003E, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
			}
			obj2._003C283_003Ai_003E++;
		}
		GUI.EndGroup();
		GUI.EndGroup();
		GUI.skin = skin;
	}

	public void ClearList()
	{
		buddyList.Clear();
		GameObject manager = GlobalManager.GetManager(14);
		cnBuddySystemManager cnBuddySystemManager2 = manager.GetComponent(typeof(cnBuddySystemManager)) as cnBuddySystemManager;
		sBuddyBaseInfo[] sBuddyList = cnBuddySystemManager2.m_sBuddyList;
		int num = sBuddyList.Length;
		for (int i = 0; i < num; i++)
		{
			sBuddyBaseInfo item = sBuddyList[i];
			if (item.iPCUID > 0)
			{
				buddyList.Add(item);
			}
		}
	}

	private void GetBuddyID(cnEvent myevent)
	{
		ClearList();
		string value = (string)myevent[0];
		string value2 = (string)myevent[1];
		myevent[0] = 0L;
		myevent[1] = (sbyte)0;
		int num = 0;
		GameObject manager = GlobalManager.GetManager(14);
		cnBuddySystemManager cnBuddySystemManager2 = manager.GetComponent(typeof(cnBuddySystemManager)) as cnBuddySystemManager;
		sBuddyBaseInfo[] sBuddyList = cnBuddySystemManager2.m_sBuddyList;
		int num2 = sBuddyList.Length;
		for (int i = 0; i < num2; i++)
		{
			sBuddyBaseInfo sBuddyBaseInfo2 = sBuddyList[i];
			if (sBuddyBaseInfo2.iPCUID != 0L && sBuddyBaseInfo2.bBlocked == 0)
			{
				if (sBuddyBaseInfo2.szFirstName.Equals(value) && sBuddyBaseInfo2.szLastName.Equals(value2))
				{
					myevent[0] = sBuddyBaseInfo2.iPCUID;
					myevent[1] = (sbyte)num;
				}
				num++;
			}
		}
	}

	public void Init()
	{
		iPostage = 0;
		username = "";
		subdata = "";
		subject = "";
		taros = 0;
		ClearList();
	}

	private int OnItemPostage()
	{
		int num = 0;
		List<InventoryManagerScript.PlayerInventoryItem>.Enumerator enumerator = mInventoryManagerScript.PlayerInventoryList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				InventoryManagerScript.PlayerInventoryItem current = enumerator.Current;
				if (current.iSlotType == 15)
				{
					num++;
				}
			}
			return num;
		}
		finally
		{
			enumerator.Dispose();
		}
	}

	private void DoText()
	{
		_ = 189;
		_003C_003Ec__CompilerGenerated63 obj = new _003C_003Ec__CompilerGenerated63(this);
		Color color = GUI.color;
		GUIStyle gUIStyle = new GUIStyle(obj._003C64_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin.label);
		GUIStyle style = obj._003C64_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin.GetStyle("emailsubbox");
		GUIStyle style2 = obj._003C64_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin.GetStyle("emailsubdataback");
		GUIStyle style3 = obj._003C64_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin.GetStyle("blankbox");
		GUIStyle style4 = obj._003C64_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin.GetStyle("rightLabel");
		GUIStyle style5 = obj._003C64_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin.GetStyle("centerLabel");
		GUIStyle style6 = obj._003C64_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin.GetStyle("blankbox");
		Color color2 = new Color(0.1f, 0.2f, 1f);
		GUI.color = color2;
		GUI.Button(obj._003C64_003A_003C_003ETHIS_003E.rectMailTitle, TextManager.GetStr("NEW EMAIL"), style6);
		GUI.color = color;
		gUIStyle.alignment = TextAnchor.MiddleRight;
		GUI.Label(obj._003C64_003A_003C_003ETHIS_003E.rectTo, TextManager.GetStr("TO") + ": ", gUIStyle);
		GUI.Label(obj._003C64_003A_003C_003ETHIS_003E.rectSubjectNew, TextManager.GetStr("SUBJECT") + ": ", gUIStyle);
		GUI.color = Color.yellow;
		GUI.Label(obj._003C64_003A_003C_003ETHIS_003E.rectToName, obj._003C64_003A_003C_003ETHIS_003E.username);
		GUI.color = color;
		obj._003C64_003A_003C_003ETHIS_003E.subject = GUI.TextField(obj._003C64_003A_003C_003ETHIS_003E.rectSubjectNameNew, obj._003C64_003A_003C_003ETHIS_003E.subject, 24, style3);
		if (GUI.changed)
		{
			obj._003C64_003A_003C_003ETHIS_003E.subject = CoordUtil.StringSplit(obj._003C64_003A_003C_003ETHIS_003E.subject, '\n');
		}
		if (obj._003C64_003A_003C_003ETHIS_003E.mInventoryManagerScript.baseStatus.CheckSpecialState(64))
		{
			obj._003C64_003A_003C_003ETHIS_003E.subject = TextManager.GetStr("Text Unavailable");
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem = null;
			_ = 190;
			_003C_003Ec__CompilerGenerated358 obj2 = new _003C_003Ec__CompilerGenerated358();
			obj2._003C284_003Ascope64_003E = obj;
			obj2._003C284_003Ai_003E = 0;
			while (obj2._003C284_003Ai_003E < 4)
			{
				playerInventoryItem = obj._003C64_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj2._003CDoText_003Ec__359<InventoryManagerScript.PlayerInventoryItem>);
				if (playerInventoryItem != null)
				{
					break;
				}
				obj2._003C284_003Ai_003E++;
			}
			if (playerInventoryItem != null)
			{
				cnItemDisplayInfo cnItemDisplayInfo2 = new cnItemDisplayInfo();
				cnItemDisplayInfo2.SetData((int)playerInventoryItem.ItemType, playerInventoryItem.iID, playerInventoryItem.iOpt);
				obj._003C64_003A_003C_003ETHIS_003E.subject = cnItemDisplayInfo2.Name;
			}
			else if (obj._003C64_003A_003C_003ETHIS_003E.taros > 0)
			{
				obj._003C64_003A_003C_003ETHIS_003E.subject = TextManager.GetStr("Taros") + " : " + obj._003C64_003A_003C_003ETHIS_003E.taros;
			}
		}
		if (obj._003C64_003A_003C_003ETHIS_003E.subject.Length > 32)
		{
			SoundUtil.Playsound("Character_Limit_Max");
		}
		GUI.color = color;
		GUI.Label(obj._003C64_003A_003C_003ETHIS_003E.rectClipBoxNew, obj._003C64_003A_003C_003ETHIS_003E.clip);
		GUI.Label(obj._003C64_003A_003C_003ETHIS_003E.rectAttStr, TextManager.GetStr("ATTACHMENTS") + ": ");
		GUI.Label(obj._003C64_003A_003C_003ETHIS_003E.rectSubjectDataNew, "", style);
		obj._003C64_003A_003C_003ETHIS_003E.bInArea = false;
		if (obj._003C64_003A_003C_003ETHIS_003E.rectSubjectDataNewBack.Contains(Event.current.mousePosition))
		{
			obj._003C64_003A_003C_003ETHIS_003E.inText = true;
			obj._003C64_003A_003C_003ETHIS_003E.bInArea = true;
		}
		GUILayout.BeginArea(obj._003C64_003A_003C_003ETHIS_003E.rectSubjectDataNewBack);
		obj._003C64_003A_003C_003ETHIS_003E.scrTextPos = GUILayout.BeginScrollView(obj._003C64_003A_003C_003ETHIS_003E.scrTextPos, GUILayout.Width(obj._003C64_003A_003C_003ETHIS_003E.rectSubjectDataNewBack.width), GUILayout.Height(obj._003C64_003A_003C_003ETHIS_003E.rectSubjectDataNewBack.height));
		GUI.SetNextControlName("name");
		Color color3 = GUI.color;
		Color color4 = new Color(0.1f, 0.1f, 0.1f);
		GUI.color = color4;
		string text = GUILayout.TextArea(obj._003C64_003A_003C_003ETHIS_003E.subdata, 512, style3);
		GUI.color = color3;
		if (text != obj._003C64_003A_003C_003ETHIS_003E.subdata)
		{
			obj._003C64_003A_003C_003ETHIS_003E.scrTextPos.y = 100000f;
		}
		obj._003C64_003A_003C_003ETHIS_003E.subdata = text;
		if (obj._003C64_003A_003C_003ETHIS_003E.mInventoryManagerScript.baseStatus.CheckSpecialState(64))
		{
			obj._003C64_003A_003C_003ETHIS_003E.subdata = TextManager.GetStr("Text Unavailable");
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem2 = null;
			_ = 191;
			_003C_003Ec__CompilerGenerated360 obj3 = new _003C_003Ec__CompilerGenerated360();
			obj3._003C285_003Ascope64_003E = obj;
			obj3._003C285_003Ai_003E = 0;
			while (obj3._003C285_003Ai_003E < 4)
			{
				playerInventoryItem2 = obj._003C64_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj3._003CDoText_003Ec__361<InventoryManagerScript.PlayerInventoryItem>);
				if (playerInventoryItem2 != null)
				{
					break;
				}
				obj3._003C285_003Ai_003E++;
			}
			if (playerInventoryItem2 != null)
			{
				cnItemDisplayInfo cnItemDisplayInfo3 = new cnItemDisplayInfo();
				cnItemDisplayInfo3.SetData((int)playerInventoryItem2.ItemType, playerInventoryItem2.iID, playerInventoryItem2.iOpt);
				obj._003C64_003A_003C_003ETHIS_003E.subdata = cnItemDisplayInfo3.Name;
			}
			else if (obj._003C64_003A_003C_003ETHIS_003E.taros > 0)
			{
				obj._003C64_003A_003C_003ETHIS_003E.subdata = TextManager.GetStr("Taros") + " : " + obj._003C64_003A_003C_003ETHIS_003E.taros;
			}
		}
		GUIStyle gUIStyle2 = new GUIStyle(style5);
		GUIStyle gUIStyle3 = new GUIStyle(obj._003C64_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin.GetStyle("blankbox"));
		gUIStyle3.alignment = TextAnchor.MiddleRight;
		GUI.color = color;
		Rect position = obj._003C64_003A_003C_003ETHIS_003E.rectSubjectDataNewBack;
		position.x = 0f;
		position.y = 0f;
		if (GUI.Button(position, "", GUI.skin.label))
		{
			GUI.FocusWindow(1);
			GUI.FocusControl("name");
		}
		GUILayout.EndScrollView();
		GUILayout.EndArea();
		GUI.Label(obj._003C64_003A_003C_003ETHIS_003E.rectTarosNew, obj._003C64_003A_003C_003ETHIS_003E.taros.ToString(), gUIStyle3);
		Rect position2 = new Rect(obj._003C64_003A_003C_003ETHIS_003E.rectTarosNew.x + obj._003C64_003A_003C_003ETHIS_003E.rectTarosNew.width + 3f, obj._003C64_003A_003C_003ETHIS_003E.rectTarosNew.y - ((float)obj._003C64_003A_003C_003ETHIS_003E.mInventoryManagerScript.TarosIcon.height - obj._003C64_003A_003C_003ETHIS_003E.rectTarosNew.height) / 2f, obj._003C64_003A_003C_003ETHIS_003E.mInventoryManagerScript.TarosIcon.width, obj._003C64_003A_003C_003ETHIS_003E.mInventoryManagerScript.TarosIcon.height);
		GUI.Label(position2, obj._003C64_003A_003C_003ETHIS_003E.mInventoryManagerScript.TarosIcon, gUIStyle3);
		obj._003C64_003A_003C_003ETHIS_003E.iPostage = 50;
		obj._003C64_003A_003C_003ETHIS_003E.iPostage += obj._003C64_003A_003C_003ETHIS_003E.OnItemPostage() * 20;
		Color color5 = new Color(0f, 0.2f, 0.5f);
		GUI.color = color5;
		float num = 0f;
		gUIStyle2.font = GUI.skin.GetStyle("vendorlistback").font;
		gUIStyle2.alignment = TextAnchor.MiddleRight;
		gUIStyle3.alignment = TextAnchor.MiddleLeft;
		gUIStyle2.CalcMinMaxWidth(new GUIContent(TextManager.GetStr("postage") + " : "), out var minWidth, out var maxWidth);
		num += maxWidth + 1f;
		gUIStyle3.CalcMinMaxWidth(new GUIContent(obj._003C64_003A_003C_003ETHIS_003E.iPostage.ToString()), out minWidth, out maxWidth);
		num += maxWidth;
		Rect position3 = new Rect(obj._003C64_003A_003C_003ETHIS_003E.rectPostage.x + (obj._003C64_003A_003C_003ETHIS_003E.rectPostage.width - num) / 2f, obj._003C64_003A_003C_003ETHIS_003E.rectPostage.y + 3f, num - maxWidth - 1f, obj._003C64_003A_003C_003ETHIS_003E.rectPostage.height);
		Rect position4 = new Rect(position3.x + position3.width + 5f, obj._003C64_003A_003C_003ETHIS_003E.rectPostage.y, num - maxWidth, obj._003C64_003A_003C_003ETHIS_003E.rectPostage.height);
		GUI.Label(position3, TextManager.GetStr("postage") + " : ", gUIStyle2);
		GUI.Label(position4, obj._003C64_003A_003C_003ETHIS_003E.iPostage.ToString(), gUIStyle3);
		GUI.color = Color.white;
		Rect position5 = new Rect(position4.x + minWidth, obj._003C64_003A_003C_003ETHIS_003E.rectPostage.y - ((float)obj._003C64_003A_003C_003ETHIS_003E.mInventoryManagerScript.TarosIcon.height - obj._003C64_003A_003C_003ETHIS_003E.rectPostage.height) / 2f, obj._003C64_003A_003C_003ETHIS_003E.mInventoryManagerScript.TarosIcon.width, obj._003C64_003A_003C_003ETHIS_003E.mInventoryManagerScript.TarosIcon.height);
		GUI.Label(position5, obj._003C64_003A_003C_003ETHIS_003E.mInventoryManagerScript.TarosIcon, gUIStyle3);
		GUI.color = color;
	}

	private void ClickBuddy(int i)
	{
		if (buddyList[i].iNameCheckFlag != 1)
		{
			username = TextManager.GetStr("Player") + " " + buddyList[i].iPCUID;
		}
		else
		{
			username = buddyList[i].szFirstName + buddyList[i].szLastName;
		}
		SelectUser = buddyList[i].iPCUID;
		bBuddyWindow = false;
		mInventoryManagerScript.PopupWindowIsModal = false;
	}

	private void DoBuddy(Rect box)
	{
		if (box.Contains(Event.current.mousePosition))
		{
			bInArea = true;
			inText = false;
		}
		GUIStyle style = mInventoryManagerScript.FFGuiSkin.GetStyle("closebut");
		GUI.BeginGroup(box, buddyTexture);
		GUI.Label(rectBuddyTitle, TextManager.GetStr("BUDDY LIST"));
		if (GUI.Button(rectBuddyClose, "", style))
		{
			mInventoryManagerScript.PopupWindowIsModal = false;
			bBuddyWindow = false;
			SoundUtil.ButtonSound();
		}
		GUIStyle style2 = mInventoryManagerScript.FFGuiSkin.GetStyle("rightLabel");
		Rect position = rectBuddyListBox;
		Vector2 scrollPosition = scrBuddyPos;
		Rect viewRect = new Rect(0f, 0f, rectBuddyListBox.width - 40f, rectBuddyListBut.height * (float)buddyList.Count);
		scrBuddyPos = GUI.BeginScrollView(position, scrollPosition, viewRect);
		int num = 0;
		List<sBuddyBaseInfo>.Enumerator enumerator = buddyList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				sBuddyBaseInfo current = enumerator.Current;
				string text = current.szFirstName + " " + current.szLastName;
				if (current.iNameCheckFlag != 1)
				{
					text = TextManager.GetStr("Player") + " " + current.iPCUID;
				}
				Rect position2 = new Rect(0f, rectBuddyListBut.height * (float)num, rectBuddyListBut.width - 30f, rectBuddyListBut.height);
				if (GUI.Button(position2, text, style2))
				{
					ClickBuddy(num);
				}
				num++;
			}
		}
		finally
		{
			enumerator.Dispose();
		}
		GUI.EndScrollView();
		GUI.EndGroup();
	}

	private void CacuNums(int num)
	{
		if (num < 0)
		{
			iCacuNums = 0L;
			return;
		}
		iCacuNums *= 10L;
		iCacuNums += num;
		if (iMaxOptCount < (int)iCacuNums)
		{
			iCacuNums = iMaxOptCount;
		}
	}

	private void DoCaculate()
	{
		GUIStyle style = mInventoryManagerScript.FFGuiSkin.GetStyle("rightLabel");
		GUI.BeginGroup(rectCacuWindow, cacuButtonBack);
		GUI.Label(rectCacuValRect, iCacuNums.ToString(), style);
		for (int i = 0; i < 10; i++)
		{
			if (GUI.Button(rectCacuBut[i], i.ToString(), butstyle[i]))
			{
				CacuNums(i);
			}
		}
		if (GUI.Button(rectCacuBut[10], "C", butstyle[10]))
		{
			CacuNums(-1);
		}
		GUI.Button(rectCacuBut[11], "", butstyle[11]);
		GUI.EndGroup();
	}

	private void DoCacuWin(Rect box)
	{
		GUIStyle style = mInventoryManagerScript.FFGuiSkin.GetStyle("closebut");
		GUIStyle style2 = mInventoryManagerScript.FFGuiSkin.GetStyle("centerLabel");
		GUI.BeginGroup(box, cacuTexture);
		GUI.Label(rectCacuTitle, TextManager.GetStr("ADD TAROS"));
		GUI.Label(rectValueType, TextManager.GetStr("Amount to Add"), style2);
		DoCaculate();
		if (GUI.Button(rectCacuEnter, TextManager.GetStr("ADD")))
		{
			SoundUtil.ButtonSound();
			bCalWindow = false;
			taros = (int)iCacuNums;
			iCacuNums = 0L;
			mInventoryManagerScript.PopupWindowIsModal = false;
		}
		if (GUI.Button(rectCacuCloseBut, "", style))
		{
			bCalWindow = false;
			mInventoryManagerScript.PopupWindowIsModal = false;
		}
		GUI.EndGroup();
	}

	private void DoButton()
	{
		_ = 192;
		_003C_003Ec__CompilerGenerated64 obj = new _003C_003Ec__CompilerGenerated64(this);
		GUIStyle style = obj._003C65_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin.GetStyle("closebut");
		GUIStyle style2 = obj._003C65_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin.GetStyle("Redbutton");
		GUIStyle gUIStyle = new GUIStyle(GUI.skin.button);
		gUIStyle.font = GUI.skin.label.font;
		GUIStyle gUIStyle2 = new GUIStyle(style2);
		gUIStyle2.font = GUI.skin.label.font;
		if (GUI.Button(obj._003C65_003A_003C_003ETHIS_003E.rectCloseBut, "", style))
		{
			_ = 193;
			_003C_003Ec__CompilerGenerated362 obj2 = new _003C_003Ec__CompilerGenerated362();
			obj2._003C286_003Ascope65_003E = obj;
			obj2._003C286_003Ai_003E = 0;
			while (obj2._003C286_003Ai_003E < 4)
			{
				InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C65_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj2._003CDoButton_003Ec__363<InventoryManagerScript.PlayerInventoryItem>);
				if (playerInventoryItem != null)
				{
					obj._003C65_003A_003C_003ETHIS_003E.mInventoryManagerScript.AttachMailItem(playerInventoryItem, playerInventoryItem.iOpt, 0, bAttach: false);
				}
				obj2._003C286_003Ai_003E++;
			}
			cnEvent sendevent = new cnEvent(2, 3, 10);
			cnEvent.SendEvent(sendevent);
			SoundUtil.ButtonSound();
		}
		if (GUI.Button(obj._003C65_003A_003C_003ETHIS_003E.rectBuddyBut, TextManager.GetStr("BUDDY LIST"), gUIStyle))
		{
			obj._003C65_003A_003C_003ETHIS_003E.mInventoryManagerScript.PopupWindowIsModal = true;
			obj._003C65_003A_003C_003ETHIS_003E.bBuddyWindow = true;
			SoundUtil.ButtonSound();
		}
		if (GUI.Button(obj._003C65_003A_003C_003ETHIS_003E.rectAddTarosBut, TextManager.GetStr("ADD TAROS"), gUIStyle))
		{
			obj._003C65_003A_003C_003ETHIS_003E.mInventoryManagerScript.PopupWindowIsModal = true;
			obj._003C65_003A_003C_003ETHIS_003E.bCalWindow = true;
			SoundUtil.ButtonSound();
		}
		if (GUI.Button(obj._003C65_003A_003C_003ETHIS_003E.rectCancelBut, TextManager.GetStr("CANCEL"), gUIStyle2))
		{
			_ = 194;
			_003C_003Ec__CompilerGenerated364 obj3 = new _003C_003Ec__CompilerGenerated364();
			obj3._003C287_003Ascope65_003E = obj;
			obj3._003C287_003Ai_003E = 0;
			while (obj3._003C287_003Ai_003E < 4)
			{
				InventoryManagerScript.PlayerInventoryItem mPlayerInvItem = obj._003C65_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj3._003CDoButton_003Ec__365<InventoryManagerScript.PlayerInventoryItem>);
				obj._003C65_003A_003C_003ETHIS_003E.mInventoryManagerScript.AttachMailItem(mPlayerInvItem, 0, 0, bAttach: false);
				obj3._003C287_003Ai_003E++;
			}
			cnEvent sendevent = new cnEvent(2, 3, 11);
			cnEvent.SendEvent(sendevent);
			SoundUtil.ButtonSound();
		}
		if (!GUI.Button(obj._003C65_003A_003C_003ETHIS_003E.rectSendBut, TextManager.GetStr("SEND"), gUIStyle))
		{
			return;
		}
		if (obj._003C65_003A_003C_003ETHIS_003E.mInventoryManagerScript.baseStatus.CheckSpecialState(64))
		{
			obj._003C65_003A_003C_003ETHIS_003E.subdata = TextManager.GetStr("Text Unavailable");
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem2 = null;
			_ = 195;
			_003C_003Ec__CompilerGenerated366 obj4 = new _003C_003Ec__CompilerGenerated366();
			obj4._003C288_003Ascope65_003E = obj;
			obj4._003C288_003Ai_003E = 0;
			while (obj4._003C288_003Ai_003E < 4)
			{
				playerInventoryItem2 = obj._003C65_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj4._003CDoButton_003Ec__367<InventoryManagerScript.PlayerInventoryItem>);
				if (playerInventoryItem2 != null)
				{
					break;
				}
				obj4._003C288_003Ai_003E++;
			}
			if (playerInventoryItem2 == null && obj._003C65_003A_003C_003ETHIS_003E.taros <= 0)
			{
				cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 180, "", "", (string[])null);
			}
		}
		if (obj._003C65_003A_003C_003ETHIS_003E.iPostage + obj._003C65_003A_003C_003ETHIS_003E.taros > obj._003C65_003A_003C_003ETHIS_003E.iMaxOptCount)
		{
			cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 181, "", "", (string[])null);
		}
		else
		{
			if (obj._003C65_003A_003C_003ETHIS_003E.subject.Length == 0)
			{
				obj._003C65_003A_003C_003ETHIS_003E.subject = "No subject.";
			}
			ArrayList arrayList = new ArrayList();
			List<InventoryManagerScript.PlayerInventoryItem>.Enumerator enumerator = obj._003C65_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					InventoryManagerScript.PlayerInventoryItem current = enumerator.Current;
					if (current.iSlotType == 15)
					{
						arrayList.Add(current);
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			cnEvent sendevent = new cnEvent(2, 3, 14);
			cnEvent.SendEvent(sendevent, obj._003C65_003A_003C_003ETHIS_003E.SelectUser, arrayList, obj._003C65_003A_003C_003ETHIS_003E.subject, obj._003C65_003A_003C_003ETHIS_003E.subdata, obj._003C65_003A_003C_003ETHIS_003E.taros);
		}
		SoundUtil.ButtonSound();
	}

	public void ReplyEmail(long iToUser, string name)
	{
		bool flag = false;
		int num = 0;
		List<sBuddyBaseInfo>.Enumerator enumerator = buddyList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.iPCUID == iToUser)
				{
					flag = true;
					break;
				}
				num++;
			}
		}
		finally
		{
			enumerator.Dispose();
		}
		if (flag)
		{
			if (buddyList[num].iNameCheckFlag != 1)
			{
				username = TextManager.GetStr("Player") + " " + buddyList[num].iPCUID;
			}
			else
			{
				username = buddyList[num].szFirstName + buddyList[num].szLastName;
			}
			SelectUser = buddyList[num].iPCUID;
		}
	}

	public void Scroll(float fVal)
	{
		fVal = Mathf.Clamp(fVal, -30f, 30f);
		if (inText)
		{
			scrTextPos.y -= fVal;
		}
		else
		{
			scrBuddyPos.y -= fVal;
		}
	}
}

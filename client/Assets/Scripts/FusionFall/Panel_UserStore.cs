using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Panel_UserStore : MonoBehaviour
{
	private class sRegistItem
	{
		public int iListSlot;

		public int iItemSlot;

		public int price;

		public sItemBase itembase;
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated70
	{
		internal Panel_UserStore _003C71_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated70(Panel_UserStore parent)
		{
			_003C71_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated71
	{
		internal Panel_UserStore _003C72_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated71(Panel_UserStore parent)
		{
			_003C72_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated72
	{
		internal Panel_UserStore _003C73_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated72(Panel_UserStore parent)
		{
			_003C73_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated73
	{
		internal Panel_UserStore _003C74_003A_003C_003ETHIS_003E;

		internal sP_FE2CL_PC_STREETSTALL_REP_UNREGIST_ITEM_SUCC _003C74_003Asucc_003E;

		public _003C_003Ec__CompilerGenerated73(Panel_UserStore parent)
		{
			_003C74_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CUnregistItem_003Ec__385<T>(sRegistItem PII)
		{
			return PII.iListSlot == _003C74_003Asucc_003E.iItemListNum;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated74
	{
		internal Panel_UserStore _003C75_003A_003C_003ETHIS_003E;

		internal int _003C75_003Aislot_003E;

		public _003C_003Ec__CompilerGenerated74(Panel_UserStore parent)
		{
			_003C75_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CSellItem_003Ec__386<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == _003C75_003A_003C_003ETHIS_003E.iSlotType && PII.SlotID == _003C75_003Aislot_003E;
		}

		[CompilerGenerated]
		internal bool _003CSellItem_003Ec__387<T>(sRegistItem r)
		{
			return r.iListSlot == _003C75_003Aislot_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated75
	{
		internal Panel_UserStore _003C76_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated75(Panel_UserStore parent)
		{
			_003C76_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated379
	{
		internal int _003C296_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated70 _003C296_003Ascope71_003E;

		[CompilerGenerated]
		internal bool _003CDoSlot_003Ec__380<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == _003C296_003Ascope71_003E._003C71_003A_003C_003ETHIS_003E.iSlotType && PII.BankSlotID == _003C296_003Ai_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated381
	{
		internal int _003C297_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated71 _003C297_003Ascope72_003E;

		[CompilerGenerated]
		internal bool _003CSetStoreItem_003Ec__382<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 9 && PII.SlotID == _003C297_003Ai_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated383
	{
		internal int _003C298_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated72 _003C298_003Ascope73_003E;

		[CompilerGenerated]
		internal bool _003COnGUI_003Ec__384<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == _003C298_003Ascope73_003E._003C73_003A_003C_003ETHIS_003E.iSlotType && PII.BankSlotID == _003C298_003Ai_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated388
	{
		internal sRegistItem _003C299_003ArItem_003E;

		internal _003C_003Ec__CompilerGenerated75 _003C299_003Ascope76_003E;

		[CompilerGenerated]
		internal bool _003CShowListItem_003Ec__389<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 18 && PII.SlotID == _003C299_003ArItem_003E.iListSlot;
		}
	}

	public bool bSend;

	public GameObject mInventoryManager;

	public int iMode;

	private int iSlotType;

	public Rect UserVenvorRect;

	public Rect StoreDlgRect;

	public Rect rectStoreinfo;

	public Rect tableRect;

	public Rect rectendorDlg;

	public Rect rectStoreTitle;

	public Rect rectNpcName;

	public Rect itemIconRect;

	public Rect rectStore;

	public Rect NpcFace;

	public Rect NpcName;

	public Vector2 vecScrollPos;

	public Vector2 vecVenderListPos;

	public Texture backFillImage;

	public Texture backImage;

	public Rect rectBuybackTabBut;

	public Rect rectBuybackTab;

	public Rect rectBuyTabBut;

	public Rect rectBuyTab;

	public Texture textureBuybackTabOver;

	public Texture textureBuybackTabNor;

	public Texture textureBuybackTab;

	public Texture textureBuyTabOver;

	public Texture textureBuyTabNor;

	public Texture textureBuyTab;

	public Rect rectStoreStart;

	public Rect rectGame;

	public Rect listBackRect;

	public Rect tableShadowRect;

	public bool bInArea;

	private Rect rectItemBox;

	private Vector2 vecItemPos;

	private Rect rectItemName;

	private Vector2 vecItemNamePos;

	private Vector2 vecItemLavelPos;

	private Rect rectItemPrice;

	private Vector2 vecItemPrice;

	public Transform npc;

	public Texture npcIcon;

	private int mItemNums;

	private string mUserName;

	public Texture itmeBar;

	private GUIStyle redItemBox;

	private GUIStyle ItemBox;

	private InventoryManagerScript mInventoryManagerScript;

	private float fWindowScroll;

	public float fScrollFos;

	public Texture infoTexture;

	private sP_FE2CL_PC_STREETSTALL_REP_READY_SUCC stroeSucc;

	private int itemSlotNums;

	private cnStore.eStoreMode storeMode;

	private int storeFlag;

	private List<sRegistItem> list;

	public Panel_UserStore()
	{
		ref Rect reference = ref rectStoreStart;
		reference = new Rect(313f, 586f, 161f, 25f);
		rectStoreStart = rectStoreStart;
		ref Rect reference2 = ref rectGame;
		reference2 = new Rect(30f, 586f, 161f, 25f);
		rectGame = rectGame;
		ref Rect reference3 = ref rectItemBox;
		reference3 = new Rect(0f, 0f, 66f, 66f);
		rectItemBox = rectItemBox;
		ref Vector2 reference4 = ref vecItemPos;
		reference4 = new Vector2(4f, 5f);
		vecItemPos = vecItemPos;
		ref Rect reference5 = ref rectItemName;
		reference5 = new Rect(0f, 0f, 300f, 20f);
		rectItemName = rectItemName;
		ref Vector2 reference6 = ref vecItemNamePos;
		reference6 = new Vector2(82f, 8f);
		vecItemNamePos = vecItemNamePos;
		ref Vector2 reference7 = ref vecItemLavelPos;
		reference7 = new Vector2(82f, 22f);
		vecItemLavelPos = vecItemLavelPos;
		ref Rect reference8 = ref rectItemPrice;
		reference8 = new Rect(0f, 0f, 134f, 20f);
		rectItemPrice = rectItemPrice;
		ref Vector2 reference9 = ref vecItemPrice;
		reference9 = new Vector2(262f, 50f);
		vecItemPrice = vecItemPrice;
		mUserName = "";
		list = new List<sRegistItem>();
	}

	private void Start()
	{
		ref Rect storeDlgRect = ref StoreDlgRect;
		storeDlgRect = new Rect(11f, 132f, 486f, 528f);
		ref Rect reference = ref listBackRect;
		reference = new Rect(0f, 20f, 486f, 485f);
		ref Rect reference2 = ref tableRect;
		reference2 = new Rect(2f, 32f, 479f, 410f);
		ref Vector2 reference3 = ref vecVenderListPos;
		reference3 = new Vector2(10f, 10f);
		ref Rect reference4 = ref tableShadowRect;
		reference4 = new Rect(2f, 3f, 450f, 412f);
		ref Rect reference5 = ref rectStoreinfo;
		reference5 = new Rect(3f, 9f, 481f, 87f);
		ref Rect reference6 = ref rectStoreTitle;
		reference6 = new Rect(14f, 10f, 150f, 20f);
		ref Rect reference7 = ref rectNpcName;
		reference7 = new Rect(14f, 30f, 300f, 20f);
		ref Rect npcFace = ref NpcFace;
		npcFace = new Rect(10f, 15f, 128f, 128f);
		ref Rect npcName = ref NpcName;
		npcName = new Rect(150f, 30f, 200f, 30f);
		ref Rect reference8 = ref rectStore;
		reference8 = new Rect(10f, 150f, 80f, 30f);
		ref Rect reference9 = ref rectBuybackTabBut;
		reference9 = new Rect(90f, 5f, 90f, 15f);
		ref Rect reference10 = ref rectBuybackTab;
		reference10 = new Rect(54f, 0f, 169f, 27f);
		ref Rect reference11 = ref rectBuyTabBut;
		reference11 = new Rect(10f, 5f, 80f, 15f);
		ref Rect reference12 = ref rectBuyTab;
		reference12 = new Rect(1f, 0f, 95f, 27f);
		ref Rect reference13 = ref rectStoreStart;
		reference13 = new Rect(313f, 595f, 161f, 25f);
		ref Rect reference14 = ref rectGame;
		reference14 = new Rect(30f, 595f, 161f, 25f);
		mInventoryManager = GlobalManager.GetManager(11);
		mInventoryManagerScript = (InventoryManagerScript)mInventoryManager.GetComponent(typeof(InventoryManagerScript));
		redItemBox = mInventoryManagerScript.FFGuiSkin.GetStyle("redItemBox");
		fScrollFos = 1f;
	}

	private void DrawListBack()
	{
		GUIStyle style = mInventoryManagerScript.FFGuiSkin.GetStyle("blankbox");
		GUIStyle style2 = mInventoryManagerScript.FFGuiSkin.GetStyle("vendorlistback");
		GUIStyle style3 = mInventoryManagerScript.FFGuiSkin.GetStyle("vendorlistbackbar");
		GUI.BeginGroup(StoreDlgRect);
		GUI.Label(listBackRect, "", style2);
		Rect position = new Rect(0f, 20f, 486f, 13f);
		GUI.Label(position, "", style3);
		GUI.DrawTexture(rectBuyTab, textureBuyTab);
		GUI.Button(rectBuyTabBut, TextManager.GetStr("Item"), style);
		RenderItem();
		GUI.EndGroup();
	}

	private void RenderNpc()
	{
		GUI.BeginGroup(rectStoreinfo, infoTexture);
		GUI.Label(rectStoreTitle, mUserName + TextManager.GetStr(" Stroe"));
		GUI.EndGroup();
	}

	private void DrawItemInfo(InventoryManagerScript.PlayerInventoryItem pItem, int n)
	{
		if (pItem == null)
		{
			GUI.Button(rectItemBox, "", mInventoryManagerScript.FFSlotEmpty);
			return;
		}
		GUIStyle style = mInventoryManagerScript.FFGuiSkin.GetStyle("blankbox");
		cnItemDisplayInfo cnItemDisplayInfo2 = new cnItemDisplayInfo();
		cnItemDisplayInfo2.SetData((int)pItem.ItemType, pItem.iID, pItem.iOpt);
		rectItemBox.x = vecItemPos.x;
		rectItemBox.y = vecItemPos.y + (float)(80 * n);
		int num = 0;
		num = pItem.iTaros;
		if (num > mInventoryManagerScript.ownstatus.iTaros)
		{
			if ((pItem.ItemType <= InventoryManagerScript.sItemType.eItemType_Back || pItem.ItemType == InventoryManagerScript.sItemType.eItemType_Vehicle) && !mInventoryManagerScript.EnableEquip((int)pItem.ItemType, pItem.iID, pItem.iOpt))
			{
				GUI.Button(rectItemBox, cnItemDisplayInfo2.Icon, style);
				Color color = new Color(1f, 1f, 1f, 0.4f);
				GUI.color = color;
				GUI.Label(rectItemBox, "", redItemBox);
				GUI.color = Color.white;
			}
			else
			{
				GUI.Button(rectItemBox, cnItemDisplayInfo2.Icon, style);
				Color color2 = new Color(1f, 1f, 1f, 0.4f);
				GUI.color = color2;
				GUI.Label(rectItemBox, "", mInventoryManagerScript.FFSlot);
				GUI.color = Color.white;
			}
		}
		else if ((pItem.ItemType <= InventoryManagerScript.sItemType.eItemType_Back || pItem.ItemType == InventoryManagerScript.sItemType.eItemType_Vehicle) && !mInventoryManagerScript.EnableEquip((int)pItem.ItemType, pItem.iID, pItem.iOpt))
		{
			GUI.Label(rectItemBox, "", redItemBox);
			GUI.Button(rectItemBox, cnItemDisplayInfo2.Icon, style);
		}
		else
		{
			GUI.Label(rectItemBox, "", mInventoryManagerScript.FFSlot);
			GUI.Button(rectItemBox, cnItemDisplayInfo2.Icon, style);
		}
		if (pItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
		{
			Rect position = new Rect(rectItemBox.left + 5f, rectItemBox.top + 5f, 62f, 62f);
			GUI.Label(position, pItem.iOpt.ToString());
		}
		rectItemName.x = vecItemNamePos.x;
		rectItemName.y = vecItemNamePos.y + (float)(80 * n);
		GUI.Label(rectItemName, cnItemDisplayInfo2.Name);
		GUI.color = Color.yellow;
		rectItemName.x = vecItemLavelPos.x;
		rectItemName.y = vecItemLavelPos.y + (float)(80 * n);
		GUI.Label(rectItemName, TextManager.GetStr("LEVEL") + " " + cnItemDisplayInfo2.iLevel);
		if (iMode == 1 && num > mInventoryManagerScript.ownstatus.iTaros)
		{
			GUI.color = Color.red;
		}
		else
		{
			GUI.color = Color.white;
			if (num < 1000)
			{
				Color color3 = new Color(0.4f, 0.4f, 0.4f);
				GUI.color = color3;
			}
			else if (num < 10000)
			{
				GUI.color = Color.white;
			}
			else if (num < 100000)
			{
				Color color4 = new Color(0.2f, 1f, 0f);
				GUI.color = color4;
			}
			else if (num < 1000000)
			{
				Color color5 = new Color(1f, 1f, 0f);
				GUI.color = color5;
			}
			else
			{
				Color color6 = new Color(1f, 0f, 1f);
				GUI.color = color6;
			}
		}
		rectItemPrice.x = vecItemPrice.x;
		rectItemPrice.y = vecItemPrice.y + (float)(80 * n) - 30f;
		string text = $"{num:N}";
		text.Remove(text.Length - 3);
		GUI.Label(rectItemPrice, text + " " + TextManager.GetStr("TAROS"));
		if (iMode != 1)
		{
			rectItemPrice.y += 10f;
			if (num > 0)
			{
				int num2 = num - (int)((double)num * 0.05);
				text = $"{num2:N}";
				text.Remove(text.Length - 3);
				GUI.Label(rectItemPrice, text + " " + TextManager.GetStr("TAROS"));
			}
		}
		GUI.color = Color.white;
	}

	private void DoSlot()
	{
		_ = 208;
		_003C_003Ec__CompilerGenerated70 obj = new _003C_003Ec__CompilerGenerated70(this);
		GUIStyle style = obj._003C71_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin.GetStyle("blankbox");
		string text = "";
		string text2 = "";
		bool flag = GUI.enabled;
		Rect position = new Rect(obj._003C71_003A_003C_003ETHIS_003E.vecVenderListPos.x, obj._003C71_003A_003C_003ETHIS_003E.vecVenderListPos.y, obj._003C71_003A_003C_003ETHIS_003E.tableRect.width - obj._003C71_003A_003C_003ETHIS_003E.vecVenderListPos.x - 5f, obj._003C71_003A_003C_003ETHIS_003E.tableRect.height - obj._003C71_003A_003C_003ETHIS_003E.vecVenderListPos.y);
		GUI.BeginGroup(position);
		int num = 0;
		_ = 209;
		_003C_003Ec__CompilerGenerated379 obj2 = new _003C_003Ec__CompilerGenerated379();
		obj2._003C296_003Ascope71_003E = obj;
		obj2._003C296_003Ai_003E = 0;
		while (obj2._003C296_003Ai_003E < obj._003C71_003A_003C_003ETHIS_003E.itemSlotNums)
		{
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C71_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj2._003CDoSlot_003Ec__380<InventoryManagerScript.PlayerInventoryItem>);
			if (obj._003C71_003A_003C_003ETHIS_003E.iSlotType != 18 || playerInventoryItem != null)
			{
				obj._003C71_003A_003C_003ETHIS_003E.rectItemBox.x = obj._003C71_003A_003C_003ETHIS_003E.vecItemPos.x;
				obj._003C71_003A_003C_003ETHIS_003E.rectItemBox.y = obj._003C71_003A_003C_003ETHIS_003E.vecItemPos.y + (float)(80 * num);
				if (playerInventoryItem != null && playerInventoryItem.iTaros < 0)
				{
					GUI.enabled = false;
				}
				else
				{
					GUI.enabled = flag;
				}
				if (playerInventoryItem != null)
				{
					if (Input.GetMouseButtonUp(1))
					{
						Rect position2 = new Rect(0f, 80 * num, 433f, 75f);
						if (GUI.Button(position2, obj._003C71_003A_003C_003ETHIS_003E.itmeBar, style))
						{
							SoundUtil.ButtonSound();
							if (obj._003C71_003A_003C_003ETHIS_003E.iSlotType == 17 && obj._003C71_003A_003C_003ETHIS_003E.storeFlag == 1)
							{
								cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_Ok, null, null, null, "Can't unregist item.");
							}
							else
							{
								obj._003C71_003A_003C_003ETHIS_003E.mInventoryManagerScript.VendorClickItem(playerInventoryItem);
							}
						}
					}
					else
					{
						Rect position3 = new Rect(0f, 80 * num, 433f, 75f);
						if (GUI.Button(position3, obj._003C71_003A_003C_003ETHIS_003E.itmeBar, style))
						{
							SoundUtil.ButtonSound();
							if (obj._003C71_003A_003C_003ETHIS_003E.iSlotType == 17 && obj._003C71_003A_003C_003ETHIS_003E.storeFlag == 1)
							{
								cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_Ok, null, null, null, "Can't unregist item.");
							}
							else
							{
								obj._003C71_003A_003C_003ETHIS_003E.mInventoryManagerScript.VendorClickItem(playerInventoryItem);
							}
						}
					}
				}
				else
				{
					Rect position4 = new Rect(0f, 80 * num, 433f, 75f);
					GUI.Button(position4, obj._003C71_003A_003C_003ETHIS_003E.itmeBar, style);
				}
				obj._003C71_003A_003C_003ETHIS_003E.DrawItemInfo(playerInventoryItem, num);
				num++;
			}
			obj2._003C296_003Ai_003E++;
		}
		GUI.enabled = flag;
		GUI.EndGroup();
	}

	private void RenderItem()
	{
		bInArea = false;
		if (tableRect.Contains(Event.current.mousePosition))
		{
			bInArea = true;
		}
		GUIStyle style = mInventoryManagerScript.FFGuiSkin.GetStyle("shadow");
		GUI.BeginGroup(tableRect);
		DoSlot();
		GUI.Label(tableShadowRect, "", style);
		GUI.EndGroup();
	}

	public void ShowWindow()
	{
		fWindowScroll = 0f;
		list.Clear();
		mInventoryManager = GlobalManager.GetManager(11);
		mInventoryManagerScript = (InventoryManagerScript)mInventoryManager.GetComponent(typeof(InventoryManagerScript));
		if (backFillImage == null)
		{
			backFillImage = AssetLoader.Load("TutorialAssets/panelback.png", typeof(Texture)) as Texture;
		}
		if (backImage == null)
		{
			backImage = AssetLoader.Load("TutorialAssets/vendorback.psd", typeof(Texture)) as Texture;
		}
	}

	public void FreeAssets()
	{
		if (backFillImage == null)
		{
			backFillImage = null;
		}
		if (backImage == null)
		{
			backImage = null;
		}
		DongLoader.GabageCollect();
		Logger.Log("Panel_Store Gabage Collect");
	}

	public void SetStoreItem()
	{
		_ = 210;
		_003C_003Ec__CompilerGenerated71 obj = new _003C_003Ec__CompilerGenerated71(this);
		obj._003C72_003A_003C_003ETHIS_003E.mItemNums = 0;
		_ = 211;
		_003C_003Ec__CompilerGenerated381 obj2 = new _003C_003Ec__CompilerGenerated381();
		obj2._003C297_003Ascope72_003E = obj;
		obj2._003C297_003Ai_003E = 0;
		while (obj2._003C297_003Ai_003E < 20)
		{
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C72_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj2._003CSetStoreItem_003Ec__382<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem != null)
			{
				obj._003C72_003A_003C_003ETHIS_003E.mItemNums++;
			}
			obj2._003C297_003Ai_003E++;
		}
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
			num -= (int)((float)(num + 498) * num3);
			GUI.enabled = false;
		}
		ref Rect userVenvorRect = ref UserVenvorRect;
		userVenvorRect = new Rect(num, num2, 498f, 638f);
	}

	private void OnGUI()
	{
		_ = 212;
		_003C_003Ec__CompilerGenerated72 obj = new _003C_003Ec__CompilerGenerated72(this);
		if (obj._003C73_003A_003C_003ETHIS_003E.bSend || GameFrame.bHelp)
		{
			GUI.enabled = false;
		}
		GUI.depth = 10;
		Rect position = new Rect((Screen.width - 1920) / 2, (Screen.height - 1440) / 2, 1920f, 1440f);
		GUISkin skin = GUI.skin;
		GUI.skin = obj._003C73_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin;
		GUI.DrawTexture(position, obj._003C73_003A_003C_003ETHIS_003E.backFillImage, ScaleMode.ScaleToFit);
		Rect position2 = new Rect((Screen.width - 1036) / 2, (Screen.height - 653) / 2, 585f, 653f);
		GUI.DrawTexture(position2, obj._003C73_003A_003C_003ETHIS_003E.backImage, ScaleMode.ScaleToFit);
		obj._003C73_003A_003C_003ETHIS_003E.ScrollWindow();
		if (cnSystemMessageManager.IsSysPopUp() || PopupControll.IsShowPopup())
		{
			GUI.enabled = false;
		}
		GUI.BeginGroup(obj._003C73_003A_003C_003ETHIS_003E.UserVenvorRect);
		obj._003C73_003A_003C_003ETHIS_003E.RenderNpc();
		obj._003C73_003A_003C_003ETHIS_003E.DrawListBack();
		if (obj._003C73_003A_003C_003ETHIS_003E.storeMode == cnStore.eStoreMode.eMyStore)
		{
			if (obj._003C73_003A_003C_003ETHIS_003E.storeFlag == 0)
			{
				if (GUI.Button(obj._003C73_003A_003C_003ETHIS_003E.rectStoreStart, TextManager.GetStr("OPEN STORE")))
				{
					int num = 0;
					_ = 213;
					_003C_003Ec__CompilerGenerated383 obj2 = new _003C_003Ec__CompilerGenerated383();
					obj2._003C298_003Ascope73_003E = obj;
					obj2._003C298_003Ai_003E = 0;
					while (obj2._003C298_003Ai_003E < obj._003C73_003A_003C_003ETHIS_003E.itemSlotNums)
					{
						InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C73_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj2._003COnGUI_003Ec__384<InventoryManagerScript.PlayerInventoryItem>);
						if (playerInventoryItem != null)
						{
							num++;
							break;
						}
						obj2._003C298_003Ai_003E++;
					}
					if (num > 0)
					{
						cnEvent sendevent = new cnEvent(2, 3, 6);
						cnEvent.SendEvent(sendevent);
					}
				}
			}
			else if (obj._003C73_003A_003C_003ETHIS_003E.storeFlag == 1)
			{
				if (GUI.Button(obj._003C73_003A_003C_003ETHIS_003E.rectStoreStart, TextManager.GetStr("CLOSE STORE")))
				{
					obj._003C73_003A_003C_003ETHIS_003E.SendMessage("CloseDlg");
				}
				if (GUI.Button(obj._003C73_003A_003C_003ETHIS_003E.rectGame, TextManager.GetStr("GO TO GAME")))
				{
					cnEvent sendevent2 = new cnEvent(2, 3, 1);
					cnEvent.SendEvent(sendevent2);
				}
			}
		}
		else if (obj._003C73_003A_003C_003ETHIS_003E.storeMode == cnStore.eStoreMode.eUserStore && GUI.Button(obj._003C73_003A_003C_003ETHIS_003E.rectStoreStart, TextManager.GetStr("CLOSE STORE")))
		{
			obj._003C73_003A_003C_003ETHIS_003E.SendMessage("CloseDlg");
		}
		GUI.EndGroup();
		GUI.skin = skin;
	}

	public void Scroll(float fVal)
	{
		fVal = Mathf.Clamp(fVal, -30f, 30f);
		vecScrollPos.y -= fVal;
	}

	public void SetMode(cnEvent myevent)
	{
		switch ((int)myevent[0])
		{
		case 0:
		{
			int num = (int)myevent[1];
			break;
		}
		}
	}

	public void SetReady(sP_FE2CL_PC_STREETSTALL_REP_READY_SUCC succ)
	{
		stroeSucc = succ;
		itemSlotNums = succ.iItemListCountMax;
		iSlotType = 17;
		storeMode = cnStore.eStoreMode.eMyStore;
		storeFlag = 0;
	}

	public void SetItemTaros(InventoryManagerScript.PlayerInventoryItem pItem)
	{
		mInventoryManagerScript.StoreClickItem(pItem);
	}

	public void RegistItem(sP_FE2CL_PC_STREETSTALL_REP_REGIST_ITEM_SUCC succ)
	{
		sRegistItem sRegistItem2 = new sRegistItem();
		sRegistItem2.iItemSlot = succ.iItemInvenSlotNum;
		sRegistItem2.iListSlot = succ.iItemListNum;
		sRegistItem2.itembase = succ.Item;
		sRegistItem2.price = succ.iPrice;
		list.Add(sRegistItem2);
		mInventoryManagerScript.AttachStoreItem(succ.Item, succ.iItemInvenSlotNum, succ.iItemListNum, succ.iPrice, bAttach: true);
	}

	public void UnregistItem(sP_FE2CL_PC_STREETSTALL_REP_UNREGIST_ITEM_SUCC succ)
	{
		_ = 214;
		_003C_003Ec__CompilerGenerated73 obj = new _003C_003Ec__CompilerGenerated73(this);
		obj._003C74_003Asucc_003E = succ;
		sItemBase itembase = default;
		sRegistItem sRegistItem2 = obj._003C74_003A_003C_003ETHIS_003E.list.Find(obj._003CUnregistItem_003Ec__385<sRegistItem>);
		if (sRegistItem2 != null)
		{
			obj._003C74_003A_003C_003ETHIS_003E.list.Remove(sRegistItem2);
		}
		obj._003C74_003A_003C_003ETHIS_003E.mInventoryManagerScript.AttachStoreItem(itembase, 0, obj._003C74_003Asucc_003E.iItemListNum, 0, bAttach: false);
	}

	public void SellItem(int islot)
	{
		_ = 215;
		_003C_003Ec__CompilerGenerated74 obj = new _003C_003Ec__CompilerGenerated74(this);
		obj._003C75_003Aislot_003E = islot;
		InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C75_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj._003CSellItem_003Ec__386<InventoryManagerScript.PlayerInventoryItem>);
		if (playerInventoryItem != null)
		{
			playerInventoryItem.iTaros = -1;
		}
		Logger.Log("SellItem " + obj._003C75_003Aislot_003E);
		sRegistItem sRegistItem2 = obj._003C75_003A_003C_003ETHIS_003E.list.Find(obj._003CSellItem_003Ec__387<sRegistItem>);
		if (sRegistItem2 != null)
		{
			Logger.Log("reg.price  " + sRegistItem2.price);
			sRegistItem2.price = -1;
			Logger.Log("reg.price  " + sRegistItem2.price);
		}
	}

	public void SetListItem(sCNStreetStall_ItemInfo_for_Client client)
	{
		sRegistItem sRegistItem2 = new sRegistItem();
		sRegistItem2.iListSlot = client.iListNum;
		sRegistItem2.itembase = client.Item;
		sRegistItem2.price = client.iPrice;
		list.Add(sRegistItem2);
	}

	public void ShowListItem()
	{
		_ = 216;
		_003C_003Ec__CompilerGenerated75 obj = new _003C_003Ec__CompilerGenerated75(this);
		obj._003C76_003A_003C_003ETHIS_003E.itemSlotNums = 0;
		_ = 217;
		_003C_003Ec__CompilerGenerated388 obj2 = new _003C_003Ec__CompilerGenerated388();
		obj2._003C299_003Ascope76_003E = obj;
		List<sRegistItem>.Enumerator enumerator = obj._003C76_003A_003C_003ETHIS_003E.list.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				obj2._003C299_003ArItem_003E = enumerator.Current;
				obj._003C76_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Add(new InventoryManagerScript.PlayerInventoryItem(18, obj2._003C299_003ArItem_003E.iListSlot, "", obj2._003C299_003ArItem_003E.itembase.iTimeLimit, (Texture2D)AvatarUtil.GetIconTexture(AvatarUtil.GetEquipIconElement(obj2._003C299_003ArItem_003E.itembase.iType, obj2._003C299_003ArItem_003E.itembase.iID, obj2._003C299_003ArItem_003E.itembase.iOpt)), (InventoryManagerScript.sItemType)obj2._003C299_003ArItem_003E.itembase.iType, obj2._003C299_003ArItem_003E.itembase.iID, obj2._003C299_003ArItem_003E.itembase.iOpt, mIsEquipped: false));
				InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C76_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj2._003CShowListItem_003Ec__389<InventoryManagerScript.PlayerInventoryItem>);
				playerInventoryItem.iTaros = obj2._003C299_003ArItem_003E.price;
				playerInventoryItem.BankSlotID = obj2._003C299_003ArItem_003E.iListSlot;
				Logger.Log("ShowListItem iPrice" + obj2._003C299_003ArItem_003E.price + " BankSlotId " + playerInventoryItem.BankSlotID);
				obj._003C76_003A_003C_003ETHIS_003E.itemSlotNums = obj2._003C299_003ArItem_003E.iListSlot + 1;
			}
		}
		finally
		{
			enumerator.Dispose();
		}
		obj._003C76_003A_003C_003ETHIS_003E.iSlotType = 18;
		obj._003C76_003A_003C_003ETHIS_003E.storeMode = cnStore.eStoreMode.eUserStore;
	}

	public void StoreStart()
	{
		storeFlag = 1;
		List<sRegistItem>.Enumerator enumerator = list.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				sRegistItem current = enumerator.Current;
				mInventoryManagerScript.AttachStoreItem(current.itembase, current.iItemSlot, current.iListSlot, current.price, bAttach: true);
			}
		}
		finally
		{
			enumerator.Dispose();
		}
	}
}

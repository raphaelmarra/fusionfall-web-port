using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Panel_Vendor : MonoBehaviour
{
	private enum eVendorTab
	{
		eWepTab,
		eCloTab,
		eBatTab,
		eResTab,
		eTabMax
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated76
	{
		internal Panel_Vendor _003C77_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated76(Panel_Vendor parent)
		{
			_003C77_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated77
	{
		internal Panel_Vendor _003C78_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated77(Panel_Vendor parent)
		{
			_003C78_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated390
	{
		internal int _003C300_003AslotType_003E;
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated391
	{
		internal int _003C301_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated390 _003C301_003Ascope300_003E;

		internal _003C_003Ec__CompilerGenerated76 _003C301_003Ascope77_003E;

		[CompilerGenerated]
		internal bool _003CDoSlot_003Ec__392<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == _003C301_003Ascope300_003E._003C300_003AslotType_003E && PII.SlotID == _003C301_003Ai_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated393
	{
		internal int _003C302_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated77 _003C302_003Ascope78_003E;

		[CompilerGenerated]
		internal bool _003CSetVendorItem_003Ec__394<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 9 && PII.SlotID == _003C302_003Ai_003E;
		}
	}

	public bool bSend;

	public GameObject mInventoryManager;

	public int iTabMode;

	public Rect UserVenvorRect;

	public Rect vendorDlgRect;

	public Rect rectvendorinfo;

	public Rect tableRect;

	public Rect rectendorDlg;

	public Rect rectVendorTitle;

	public Rect rectNpcName;

	public Rect rectNpcService;

	public Rect itemIconRect;

	public Rect rectVendor;

	public Rect rectResent;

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

	public Rect rectStuff;

	public Rect listBackRect;

	public Rect tableShadowRect;

	public bool bInArea;

	public Camera cNPC;

	private Rect rectItemBox;

	private Vector2 vecItemPos;

	private Rect rectItemName;

	private Vector2 vecItemNamePos;

	private Vector2 vecItemLavelPos;

	private Rect rectItemPrice;

	private Rect rectPriceIcon;

	private Vector2 vecItemPrice;

	public Rect ownposition;

	private bool bViewNpc;

	public Transform npc;

	public Texture npcIcon;

	private int mItemNums;

	private string mNpcName;

	private string mNpcService;

	public Texture itmeBar;

	private GUIStyle redItemBox;

	private GUIStyle ItemBox;

	private InventoryManagerScript mInventoryManagerScript;

	private float fWindowScroll;

	public float fScrollFos;

	public Texture infoTexture;

	public Panel_Vendor()
	{
		ref Rect reference = ref rectStuff;
		reference = new Rect(313f, 586f, 161f, 25f);
		rectStuff = rectStuff;
		ref Rect reference2 = ref rectItemBox;
		reference2 = new Rect(0f, 0f, 66f, 66f);
		rectItemBox = rectItemBox;
		ref Vector2 reference3 = ref vecItemPos;
		reference3 = new Vector2(4f, 5f);
		vecItemPos = vecItemPos;
		ref Rect reference4 = ref rectItemName;
		reference4 = new Rect(0f, 0f, 300f, 20f);
		rectItemName = rectItemName;
		ref Vector2 reference5 = ref vecItemNamePos;
		reference5 = new Vector2(82f, 8f);
		vecItemNamePos = vecItemNamePos;
		ref Vector2 reference6 = ref vecItemLavelPos;
		reference6 = new Vector2(82f, 22f);
		vecItemLavelPos = vecItemLavelPos;
		ref Rect reference7 = ref rectItemPrice;
		reference7 = new Rect(0f, 0f, 134f, 20f);
		rectItemPrice = rectItemPrice;
		ref Rect reference8 = ref rectPriceIcon;
		reference8 = new Rect(0f, 0f, 23f, 24f);
		rectPriceIcon = rectPriceIcon;
		ref Vector2 reference9 = ref vecItemPrice;
		reference9 = new Vector2(262f, 50f);
		vecItemPrice = vecItemPrice;
		ref Rect reference10 = ref ownposition;
		reference10 = new Rect(230f, 0f, 200f, 150f);
		ownposition = ownposition;
		mNpcName = "";
		mNpcService = "";
	}

	private void Start()
	{
		ref Rect reference = ref ownposition;
		reference = new Rect(310f, 0f, 200f, 150f);
		ref Rect reference2 = ref vendorDlgRect;
		reference2 = new Rect(11f, 132f, 486f, 528f);
		ref Rect reference3 = ref listBackRect;
		reference3 = new Rect(0f, 20f, 486f, 485f);
		ref Rect reference4 = ref tableRect;
		reference4 = new Rect(2f, 32f, 479f, 410f);
		ref Vector2 reference5 = ref vecVenderListPos;
		reference5 = new Vector2(10f, 10f);
		ref Rect reference6 = ref tableShadowRect;
		reference6 = new Rect(2f, 3f, 450f, 412f);
		ref Rect reference7 = ref rectvendorinfo;
		reference7 = new Rect(3f, 9f, 481f, 87f);
		ref Rect reference8 = ref rectVendorTitle;
		reference8 = new Rect(14f, 10f, 300f, 20f);
		ref Rect reference9 = ref rectNpcName;
		reference9 = new Rect(14f, 30f, 300f, 20f);
		ref Rect reference10 = ref rectNpcService;
		reference10 = new Rect(14f, 30f, 350f, 80f);
		ref Rect npcFace = ref NpcFace;
		npcFace = new Rect(10f, 15f, 128f, 128f);
		ref Rect npcName = ref NpcName;
		npcName = new Rect(150f, 30f, 200f, 30f);
		ref Rect reference11 = ref rectVendor;
		reference11 = new Rect(10f, 150f, 80f, 30f);
		ref Rect reference12 = ref rectResent;
		reference12 = new Rect(100f, 150f, 80f, 30f);
		ref Rect reference13 = ref rectBuybackTabBut;
		reference13 = new Rect(90f, 5f, 90f, 15f);
		ref Rect reference14 = ref rectBuybackTab;
		reference14 = new Rect(54f, 0f, 169f, 27f);
		ref Rect reference15 = ref rectBuyTabBut;
		reference15 = new Rect(10f, 5f, 80f, 15f);
		ref Rect reference16 = ref rectBuyTab;
		reference16 = new Rect(1f, 0f, 95f, 27f);
		ref Rect reference17 = ref rectStuff;
		reference17 = new Rect(313f, 595f, 161f, 25f);
		ref Rect reference18 = ref rectPriceIcon;
		reference18 = new Rect(0f, 0f, 23f, 24f);
		ref Vector2 reference19 = ref vecItemPrice;
		reference19 = new Vector2(262f, 45f);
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
		GUIStyle style4 = new GUIStyle(style);
		GUI.BeginGroup(vendorDlgRect);
		GUI.Label(listBackRect, "", style2);
		if (iTabMode == 0)
		{
			if (rectBuybackTabBut.Contains(Event.current.mousePosition))
			{
				GUI.DrawTexture(rectBuybackTab, textureBuybackTabOver);
			}
			else
			{
				GUI.DrawTexture(rectBuybackTab, textureBuybackTabNor);
			}
			Rect position = new Rect(0f, 20f, 486f, 13f);
			GUI.Label(position, "", style3);
			GUI.DrawTexture(rectBuyTab, textureBuyTab);
			if (GUI.Button(rectBuybackTabBut, TextManager.GetStr("BUY BACK"), style4))
			{
				iTabMode = 3;
				vecScrollPos = Vector2.zero;
				SoundUtil.Playsound("Tab_Click01");
			}
			GUI.Button(rectBuyTabBut, TextManager.GetStr("BUY"), style4);
		}
		else
		{
			if (rectBuyTabBut.Contains(Event.current.mousePosition))
			{
				GUI.DrawTexture(rectBuyTab, textureBuyTabOver);
			}
			else
			{
				GUI.DrawTexture(rectBuyTab, textureBuyTabNor);
			}
			Rect position2 = new Rect(0f, 20f, 486f, 13f);
			GUI.Label(position2, "", style3);
			GUI.DrawTexture(rectBuybackTab, textureBuybackTab);
			if (GUI.Button(rectBuyTabBut, TextManager.GetStr("BUY"), style))
			{
				iTabMode = 0;
				vecScrollPos = Vector2.zero;
				SoundUtil.Playsound("Tab_Click01");
			}
			GUI.Button(rectBuybackTabBut, TextManager.GetStr("BUY BACK"), style);
		}
		RenderItem();
		GUI.EndGroup();
	}

	private void RenderNpc()
	{
		GUI.BeginGroup(rectvendorinfo, infoTexture);
		GUI.Label(rectVendorTitle, TextManager.GetStr("SHOPKEEPER") + " - " + mNpcName);
		Color color = GUI.color;
		GUI.color = Color.yellow;
		GUIStyle gUIStyle = new GUIStyle(mInventoryManagerScript.FFGuiSkin.GetStyle("label"));
		gUIStyle.alignment = TextAnchor.UpperLeft;
		gUIStyle.font = mInventoryManagerScript.FFGuiSkin.GetStyle("leftLabel").font;
		GUI.Label(rectNpcService, mNpcService, gUIStyle);
		GUI.color = color;
		GUI.EndGroup();
		if (bViewNpc)
		{
			AvatarUtil.DrawCamera(ownposition, cNPC);
		}
	}

	private bool IsTabMode(int iItemType)
	{
		if (iTabMode == 0)
		{
			if (iItemType == 0)
			{
				return true;
			}
		}
		else
		{
			if (iTabMode != 1)
			{
				return true;
			}
			if (iItemType > 0 && iItemType < 7)
			{
				return true;
			}
		}
		return false;
	}

	private void DrawItemInfo(InventoryManagerScript.PlayerInventoryItem pItem, int n)
	{
		GUIStyle style = mInventoryManagerScript.FFGuiSkin.GetStyle("blankbox");
		cnItemDisplayInfo cnItemDisplayInfo2 = new cnItemDisplayInfo();
		cnItemDisplayInfo2.SetData((int)pItem.ItemType, pItem.iID, pItem.iOpt);
		rectItemBox.x = vecItemPos.x;
		rectItemBox.y = vecItemPos.y + (float)(80 * n);
		int num = 0;
		if (iTabMode == 0)
		{
			num = cnItemDisplayInfo2.iItemPrice;
		}
		else
		{
			num = cnItemDisplayInfo2.iItemSelePrice;
			if (pItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
			{
				num = cnItemDisplayInfo2.iItemSelePrice * pItem.iOpt;
			}
		}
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
		if (iTabMode != 0 && pItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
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
		if (pItem.ItemType == InventoryManagerScript.sItemType.eItemType_Vehicle)
		{
			ItemElement itemElement = (ItemElement)TableContainer.GetTableData(26, 0, cnItemDisplayInfo2.iID);
			Rect position2 = rectItemName;
			position2.y += 15f;
			GUI.Label(position2, TextManager.GetStr("Speed: " + itemElement.m_iUp_runSpeed + " Class"));
		}
		if (num > mInventoryManagerScript.ownstatus.iTaros)
		{
			GUI.color = Color.red;
		}
		else
		{
			GUI.color = Color.white;
		}
		rectItemPrice.x = vecItemPrice.x;
		rectPriceIcon.x = rectItemPrice.x + rectItemPrice.width + 10f;
		rectItemPrice.y = vecItemPrice.y + (float)(80 * n);
		rectPriceIcon.y = vecItemPrice.y + (float)(80 * n) - 5f;
		GUIStyle gUIStyle = new GUIStyle(style);
		gUIStyle.alignment = TextAnchor.MiddleRight;
		GUI.Label(rectItemPrice, num + " " + TextManager.GetStr("TAROS"), gUIStyle);
		GUI.Label(rectPriceIcon, mInventoryManagerScript.TarosIconW);
		GUI.color = Color.white;
	}

	private void DoSlot()
	{
		_ = 218;
		_003C_003Ec__CompilerGenerated76 obj = new _003C_003Ec__CompilerGenerated76(this);
		GUIStyle style = obj._003C77_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin.GetStyle("blankbox");
		int num = 0;
		string text = "";
		string text2 = "";
		_ = 219;
		_003C_003Ec__CompilerGenerated390 obj2 = new _003C_003Ec__CompilerGenerated390();
		obj2._003C300_003AslotType_003E = 9;
		if (obj._003C77_003A_003C_003ETHIS_003E.iTabMode == 0)
		{
			obj2._003C300_003AslotType_003E = 9;
			num = obj._003C77_003A_003C_003ETHIS_003E.mItemNums;
		}
		else
		{
			obj2._003C300_003AslotType_003E = 12;
			num = 5;
		}
		int num2 = 0;
		Panel_Vendor panel_Vendor = obj._003C77_003A_003C_003ETHIS_003E;
		Rect position = new Rect(obj._003C77_003A_003C_003ETHIS_003E.vecVenderListPos.x, obj._003C77_003A_003C_003ETHIS_003E.vecVenderListPos.y, obj._003C77_003A_003C_003ETHIS_003E.tableRect.width - obj._003C77_003A_003C_003ETHIS_003E.vecVenderListPos.x - 5f, obj._003C77_003A_003C_003ETHIS_003E.tableRect.height - obj._003C77_003A_003C_003ETHIS_003E.vecVenderListPos.y);
		Vector2 scrollPosition = obj._003C77_003A_003C_003ETHIS_003E.vecScrollPos;
		Rect viewRect = new Rect(0f, 0f, 433f, 80 * num);
		panel_Vendor.vecScrollPos = GUI.BeginScrollView(position, scrollPosition, viewRect);
		int num3 = (int)(obj._003C77_003A_003C_003ETHIS_003E.vecScrollPos.y / 80f);
		_ = 220;
		_003C_003Ec__CompilerGenerated391 obj3 = new _003C_003Ec__CompilerGenerated391();
		obj3._003C301_003Ascope300_003E = obj2;
		obj3._003C301_003Ascope77_003E = obj;
		obj3._003C301_003Ai_003E = 0;
		for (; obj3._003C301_003Ai_003E < 20; obj3._003C301_003Ai_003E++)
		{
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C77_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj3._003CDoSlot_003Ec__392<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem != null)
			{
				if (num3 > num2)
				{
					num2++;
					continue;
				}
				if (Input.GetMouseButtonUp(1))
				{
					Rect position2 = new Rect(0f, 80 * num2, 433f, 75f);
					if (GUI.Button(position2, obj._003C77_003A_003C_003ETHIS_003E.itmeBar, style))
					{
						Logger.Log("TempItem.ItemType " + playerInventoryItem.ItemType);
						SoundUtil.ButtonSound();
						if (playerInventoryItem.iSlotType == 9)
						{
							if (playerInventoryItem.ItemType < InventoryManagerScript.sItemType.eItemType_General || playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Vehicle)
							{
								Logger.Log("TempItem.ItemType < InventoryManagerScript.sItemType.eItemType_General");
								cnEvent sendevent = new cnEvent(2, 3, 1);
								cnEvent.SendEvent(sendevent, playerInventoryItem.iID, (int)playerInventoryItem.ItemType, 0, playerInventoryItem.iTimeLimit);
							}
							else if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Chest)
							{
								cnEvent sendevent2 = new cnEvent(2, 3, 1);
								cnEvent.SendEvent(sendevent2, playerInventoryItem.iID, (int)playerInventoryItem.ItemType, 0, playerInventoryItem.iTimeLimit);
							}
							else
							{
								obj._003C77_003A_003C_003ETHIS_003E.mInventoryManagerScript.VendorClickItem(playerInventoryItem);
							}
						}
						else if (playerInventoryItem.iSlotType == 12)
						{
							if (playerInventoryItem.ItemType < InventoryManagerScript.sItemType.eItemType_General || playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Vehicle)
							{
								Logger.Log("TempItem.ItemType < InventoryManagerScript.sItemType.eItemType_General");
								cnEvent sendevent3 = new cnEvent(2, 3, 3);
								cnEvent.SendEvent(sendevent3, playerInventoryItem.SlotID + 1, playerInventoryItem.iID, (int)playerInventoryItem.ItemType, playerInventoryItem.iOpt);
							}
							else
							{
								Logger.Log("TempItem.ItemType < InventoryManagerScript.sItemType.eItemType_General");
								cnEvent sendevent4 = new cnEvent(2, 3, 3);
								cnEvent.SendEvent(sendevent4, playerInventoryItem.SlotID + 1, playerInventoryItem.iID, (int)playerInventoryItem.ItemType, playerInventoryItem.iOpt);
							}
						}
					}
				}
				else
				{
					Rect position3 = new Rect(0f, 80 * num2, 433f, 75f);
					if (GUI.Button(position3, obj._003C77_003A_003C_003ETHIS_003E.itmeBar, style))
					{
						SoundUtil.ButtonSound();
						obj._003C77_003A_003C_003ETHIS_003E.mInventoryManagerScript.VendorClickItem(playerInventoryItem);
					}
				}
				obj._003C77_003A_003C_003ETHIS_003E.DrawItemInfo(playerInventoryItem, num2);
				num2++;
			}
			if (num2 - num3 > 6)
			{
				break;
			}
		}
		GUI.EndScrollView();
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
		Logger.Log("Panel_Vendor Gabage Collect");
	}

	public void SetVendorItem()
	{
		_ = 221;
		_003C_003Ec__CompilerGenerated77 obj = new _003C_003Ec__CompilerGenerated77(this);
		obj._003C78_003A_003C_003ETHIS_003E.mItemNums = 0;
		_ = 222;
		_003C_003Ec__CompilerGenerated393 obj2 = new _003C_003Ec__CompilerGenerated393();
		obj2._003C302_003Ascope78_003E = obj;
		obj2._003C302_003Ai_003E = 0;
		while (obj2._003C302_003Ai_003E < 20)
		{
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C78_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj2._003CSetVendorItem_003Ec__394<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem != null)
			{
				obj._003C78_003A_003C_003ETHIS_003E.mItemNums++;
			}
			obj2._003C302_003Ai_003E++;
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
		if (bSend || GameFrame.bHelp)
		{
			GUI.enabled = false;
		}
		GUI.depth = 10;
		Rect position = new Rect((Screen.width - 1920) / 2, (Screen.height - 1440) / 2, 1920f, 1440f);
		GUISkin skin = GUI.skin;
		GUI.skin = mInventoryManagerScript.FFGuiSkin;
		GUI.DrawTexture(position, backFillImage, ScaleMode.ScaleToFit);
		Rect position2 = new Rect((Screen.width - 1036) / 2, (Screen.height - 653) / 2, 585f, 653f);
		GUI.DrawTexture(position2, backImage, ScaleMode.ScaleToFit);
		ScrollWindow();
		if (cnSystemMessageManager.IsSysPopUp() || PopupControll.IsShowPopup())
		{
			GUI.enabled = false;
		}
		GUI.BeginGroup(UserVenvorRect);
		RenderNpc();
		DrawListBack();
		if (GUI.Button(rectStuff, TextManager.GetStr("GO TO MY STUFF")))
		{
			OnGoToStuff();
		}
		GUI.EndGroup();
		GUI.skin = skin;
	}

	public void SetNpc(Transform t)
	{
		mNpcName = ((PrintName)t.GetComponent(typeof(PrintName))).GetName();
		NpcMoveController npcMoveController = t.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
		Status status = t.GetComponent(typeof(Status)) as Status;
		NpcTableScript npcTableScript = (NpcTableScript)TableContainer.GetTable(10);
		NpcTableElement npcTableElement = (NpcTableElement)npcTableScript.GetAt(0, status.iTableID);
		if (npcTableElement.m_iHNpc > 0)
		{
			bViewNpc = true;
		}
		else
		{
			bViewNpc = false;
		}
		if (npcTableElement != null)
		{
			Logger.Log("service id " + npcTableElement.m_iServiceNumber);
			ServiceString serviceString = (ServiceString)npcTableScript.GetAt(6, npcTableElement.m_iServiceNumber);
			if (serviceString != null)
			{
				mNpcService = serviceString.m_strService;
			}
		}
		npcIcon = AvatarUtil.GetIconTexture(npcMoveController.pIconTable);
		vecScrollPos = Vector2.zero;
		cNPC.SendMessage("SetAvatar", t);
	}

	private void OnGoToStuff()
	{
		cnEvent sendevent = new cnEvent(2, 3, 5);
		cnEvent.SendEvent(sendevent);
		sendevent = new cnEvent(2, 0);
		cnEvent.SendEvent(sendevent, 6);
		sendevent = new cnEvent(2, 3, 0);
		cnEvent.SendEvent(sendevent, 2);
		cnFirstUseSysManager.CheckCondition(3);
		sendevent = new cnEvent(11, 18);
		cnEvent.SendEvent(sendevent);
	}

	public void Scroll(float fVal)
	{
		fVal = Mathf.Clamp(fVal, -30f, 30f);
		vecScrollPos.y -= fVal;
	}
}

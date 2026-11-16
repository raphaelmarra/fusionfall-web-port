using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Panel_Cashmall : MonoBehaviour
{
	public enum eCMTab
	{
		New,
		Scroll,
		Potion,
		Equipment,
		Etc,
		Max
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated57
	{
		internal Panel_Cashmall _003C58_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated57(Panel_Cashmall parent)
		{
			_003C58_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated58
	{
		internal Panel_Cashmall _003C59_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated58(Panel_Cashmall parent)
		{
			_003C59_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated345
	{
		internal int _003C277_003AslotType_003E;
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated346
	{
		internal int _003C278_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated345 _003C278_003Ascope277_003E;

		internal _003C_003Ec__CompilerGenerated57 _003C278_003Ascope58_003E;

		[CompilerGenerated]
		internal bool _003CDoSlot_003Ec__347<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == _003C278_003Ascope277_003E._003C277_003AslotType_003E && PII.SlotID == _003C278_003Ai_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated348
	{
		internal int _003C279_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated58 _003C279_003Ascope59_003E;

		[CompilerGenerated]
		internal bool _003CSetVendorItem_003Ec__349<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 9 && PII.SlotID == _003C279_003Ai_003E;
		}
	}

	public bool bSend;

	public GameObject mInventoryManager;

	public eCMTab eTabMode;

	public Rect UserCashmallRect;

	public Rect CahsmallDlgRect;

	public Rect rectCashmallinfo;

	public Rect tableRect;

	public Rect rectCashmallDlg;

	public Rect rectCashmallTitle;

	public Rect rectNpcName;

	public Rect itemIconRect;

	public Rect rectCashmall;

	public Rect NpcFace;

	public Rect NpcName;

	public Vector2 vecScrollPos;

	public Vector2 vecCashmallListPos;

	public Texture backFillImage;

	public Texture backImage;

	public Texture cashBack;

	public Rect[] rectTabBut = new Rect[5];

	public Rect[] rectTab = new Rect[5];

	private GUIStyle textureSecondTabOver;

	private GUIStyle textureSecondTabNor;

	private GUIStyle textureSecondTab;

	private GUIStyle textureFirstTabOver;

	private GUIStyle textureFirstTabNor;

	private GUIStyle textureFirstTab;

	public Rect rectStuff;

	public Rect rectCash;

	public Rect listBackRect;

	public Rect tableShadowRect;

	public bool bInArea;

	public int iUserCash;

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

	private string mNpcName;

	public Texture itmeBar;

	private GUIStyle redItemBox;

	private GUIStyle ItemBox;

	public GUISkin pSkin;

	private InventoryManagerScript mInventoryManagerScript;

	private float fWindowScroll;

	public float fScrollFos;

	public Texture infoTexture;

	public Panel_Cashmall()
	{
		ref Rect reference = ref rectStuff;
		reference = new Rect(313f, 586f, 161f, 25f);
		rectStuff = rectStuff;
		ref Rect reference2 = ref rectCash;
		reference2 = new Rect(300f, 50f, 147f, 31f);
		rectCash = rectCash;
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
		mNpcName = "";
	}

	private void Start()
	{
		ref Rect cahsmallDlgRect = ref CahsmallDlgRect;
		cahsmallDlgRect = new Rect(11f, 132f, 486f, 528f);
		ref Rect reference = ref listBackRect;
		reference = new Rect(0f, 20f, 486f, 485f);
		ref Rect reference2 = ref tableRect;
		reference2 = new Rect(2f, 32f, 479f, 410f);
		ref Vector2 reference3 = ref vecCashmallListPos;
		reference3 = new Vector2(10f, 10f);
		ref Rect reference4 = ref tableShadowRect;
		reference4 = new Rect(2f, 3f, 450f, 412f);
		ref Rect reference5 = ref rectCashmallinfo;
		reference5 = new Rect(3f, 9f, 481f, 87f);
		ref Rect reference6 = ref rectCashmallTitle;
		reference6 = new Rect(14f, 10f, 150f, 20f);
		ref Rect reference7 = ref rectNpcName;
		reference7 = new Rect(14f, 30f, 300f, 20f);
		ref Rect npcFace = ref NpcFace;
		npcFace = new Rect(10f, 15f, 128f, 128f);
		ref Rect npcName = ref NpcName;
		npcName = new Rect(150f, 30f, 200f, 30f);
		ref Rect reference8 = ref rectCashmall;
		reference8 = new Rect(10f, 150f, 80f, 30f);
		ref Rect reference9 = ref rectTab[0];
		reference9 = new Rect(1f, 2f, 80f, 27f);
		ref Rect reference10 = ref rectTab[1];
		reference10 = new Rect(40f, 2f, 130f, 27f);
		ref Rect reference11 = ref rectTab[2];
		reference11 = new Rect(120f, 2f, 130f, 27f);
		ref Rect reference12 = ref rectTab[3];
		reference12 = new Rect(200f, 2f, 150f, 27f);
		ref Rect reference13 = ref rectTab[4];
		reference13 = new Rect(300f, 2f, 130f, 27f);
		ref Rect reference14 = ref rectTabBut[0];
		reference14 = new Rect(10f, 5f, 30f, 15f);
		ref Rect reference15 = ref rectTabBut[1];
		reference15 = new Rect(rectTab[1].left + 36f, 5f, rectTab[1].width - 30f, 15f);
		ref Rect reference16 = ref rectTabBut[2];
		reference16 = new Rect(rectTab[2].left + 36f, 5f, rectTab[1].width - 30f, 15f);
		ref Rect reference17 = ref rectTabBut[3];
		reference17 = new Rect(rectTab[3].left + 36f, 5f, rectTab[1].width - 30f, 15f);
		ref Rect reference18 = ref rectTabBut[4];
		reference18 = new Rect(rectTab[4].left + 36f, 5f, rectTab[1].width - 30f, 15f);
		ref Rect reference19 = ref rectStuff;
		reference19 = new Rect(313f, 595f, 161f, 25f);
		mInventoryManager = GlobalManager.GetManager(11);
		mInventoryManagerScript = (InventoryManagerScript)mInventoryManager.GetComponent(typeof(InventoryManagerScript));
		redItemBox = mInventoryManagerScript.FFGuiSkin.GetStyle("redItemBox");
		textureSecondTabOver = pSkin.GetStyle("secondTabButOver");
		textureSecondTabNor = pSkin.GetStyle("secondTabBut");
		textureSecondTab = pSkin.GetStyle("secondTab");
		textureFirstTabOver = pSkin.GetStyle("firstTabButOver");
		textureFirstTabNor = pSkin.GetStyle("firstTabBut");
		textureFirstTab = pSkin.GetStyle("firstTab");
		fScrollFos = 1f;
	}

	private eCMTab DrawTab()
	{
		GUIStyle style = pSkin.GetStyle("backbar");
		GUIStyle style2 = mInventoryManagerScript.FFGuiSkin.GetStyle("blankbox");
		for (int num = 4; num >= 0; num--)
		{
			if (num != (int)eTabMode)
			{
				if (num == 0)
				{
					if (rectTabBut[num].Contains(Event.current.mousePosition))
					{
						GUI.Box(rectTab[num], "", textureFirstTabOver);
					}
					else
					{
						GUI.Box(rectTab[num], "", textureFirstTabNor);
					}
					if (GUI.Button(rectTabBut[num], TextManager.GetStr(((eCMTab)num).ToString()), style2))
					{
						eTabMode = (eCMTab)num;
						vecScrollPos = Vector2.zero;
						SoundUtil.Playsound("Tab_Click01");
					}
				}
				else
				{
					if (rectTabBut[num].Contains(Event.current.mousePosition))
					{
						GUI.Box(rectTab[num], "", textureSecondTabOver);
					}
					else
					{
						GUI.Box(rectTab[num], "", textureSecondTabNor);
					}
					if (GUI.Button(rectTabBut[num], TextManager.GetStr(((eCMTab)num).ToString()), style2))
					{
						eTabMode = (eCMTab)num;
						vecScrollPos = Vector2.zero;
						SoundUtil.Playsound("Tab_Click01");
					}
				}
			}
		}
		Rect position = new Rect(0f, 20f, 486f, 13f);
		GUI.Box(position, "", style);
		for (int i = 0; i < 5; i++)
		{
			if (i == (int)eTabMode)
			{
				if (i == 0)
				{
					GUI.Box(rectTab[i], "", textureFirstTab);
					GUI.Button(rectTabBut[i], ((eCMTab)i).ToString(), style2);
				}
				else
				{
					GUI.Box(rectTab[i], "", textureSecondTab);
					GUI.Button(rectTabBut[i], ((eCMTab)i).ToString(), style2);
				}
			}
		}
		return eTabMode;
	}

	private void DrawListBack()
	{
		GUIStyle style = mInventoryManagerScript.FFGuiSkin.GetStyle("vendorlistback");
		GUI.BeginGroup(CahsmallDlgRect);
		GUI.Label(listBackRect, "", style);
		DrawTab();
		RenderItem();
		GUI.EndGroup();
	}

	private void RenderNpc()
	{
		GUI.BeginGroup(rectCashmallinfo, infoTexture);
		GUI.Label(rectCashmallTitle, TextManager.GetStr("SHOWPPING MALL"));
		GUI.Label(rectNpcName, mNpcName);
		GUI.DrawTexture(rectCash, cashBack);
		GUIStyle style = mInventoryManagerScript.FFGuiSkin.GetStyle("blankbox");
		GUIStyle gUIStyle = new GUIStyle(style);
		gUIStyle.alignment = TextAnchor.MiddleRight;
		int num = iUserCash;
		int num2 = 100000000;
		for (int i = 0; i < 9; i++)
		{
			int num3 = num / num2;
			Rect position = new Rect(rectCash.x + 1f + (float)(12 * i), rectCash.y + 3f, 12f, 20f);
			GUI.Label(position, num3.ToString(), gUIStyle);
			num -= num3 * num2;
			num2 /= 10;
		}
		GUI.EndGroup();
	}

	private void DrawItemInfo(InventoryManagerScript.PlayerInventoryItem pItem, int n)
	{
		GUIStyle style = mInventoryManagerScript.FFGuiSkin.GetStyle("blankbox");
		cnItemDisplayInfo cnItemDisplayInfo2 = new cnItemDisplayInfo();
		cnItemDisplayInfo2.SetData((int)pItem.ItemType, pItem.iID, pItem.iOpt);
		rectItemBox.x = vecItemPos.x;
		rectItemBox.y = vecItemPos.y + (float)(80 * n);
		if (cnItemDisplayInfo2.iItemPrice > mInventoryManagerScript.ownstatus.iTaros)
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
		rectItemName.x = vecItemNamePos.x;
		rectItemName.y = vecItemNamePos.y + (float)(80 * n);
		GUI.Label(rectItemName, cnItemDisplayInfo2.Name);
		GUI.color = Color.yellow;
		rectItemName.x = vecItemLavelPos.x;
		rectItemName.y = vecItemLavelPos.y + (float)(80 * n);
		GUI.Label(rectItemName, TextManager.GetStr("LEVEL") + " " + cnItemDisplayInfo2.iLevel);
		if (cnItemDisplayInfo2.iItemPrice > mInventoryManagerScript.ownstatus.iTaros)
		{
			GUI.color = Color.red;
		}
		else
		{
			GUI.color = Color.white;
		}
		rectItemPrice.x = vecItemPrice.x;
		rectItemPrice.y = vecItemPrice.y + (float)(80 * n);
		GUI.color = Color.white;
	}

	private void DoSlot()
	{
		_ = 176;
		_003C_003Ec__CompilerGenerated57 obj = new _003C_003Ec__CompilerGenerated57(this);
		GUIStyle style = obj._003C58_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin.GetStyle("blankbox");
		int num = 0;
		string text = "";
		string text2 = "";
		_ = 177;
		_003C_003Ec__CompilerGenerated345 obj2 = new _003C_003Ec__CompilerGenerated345();
		obj2._003C277_003AslotType_003E = 9;
		num = obj._003C58_003A_003C_003ETHIS_003E.mItemNums;
		int num2 = 0;
		Panel_Cashmall panel_Cashmall = obj._003C58_003A_003C_003ETHIS_003E;
		Rect position = new Rect(obj._003C58_003A_003C_003ETHIS_003E.vecCashmallListPos.x, obj._003C58_003A_003C_003ETHIS_003E.vecCashmallListPos.y, obj._003C58_003A_003C_003ETHIS_003E.tableRect.width - obj._003C58_003A_003C_003ETHIS_003E.vecCashmallListPos.x - 5f, obj._003C58_003A_003C_003ETHIS_003E.tableRect.height - obj._003C58_003A_003C_003ETHIS_003E.vecCashmallListPos.y);
		Vector2 scrollPosition = obj._003C58_003A_003C_003ETHIS_003E.vecScrollPos;
		Rect viewRect = new Rect(0f, 0f, 433f, 80 * num);
		panel_Cashmall.vecScrollPos = GUI.BeginScrollView(position, scrollPosition, viewRect);
		_ = 178;
		_003C_003Ec__CompilerGenerated346 obj3 = new _003C_003Ec__CompilerGenerated346();
		obj3._003C278_003Ascope277_003E = obj2;
		obj3._003C278_003Ascope58_003E = obj;
		obj3._003C278_003Ai_003E = 0;
		while (obj3._003C278_003Ai_003E < 20)
		{
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C58_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj3._003CDoSlot_003Ec__347<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem != null)
			{
				if (Input.GetMouseButtonUp(1))
				{
					Rect position2 = new Rect(0f, 80 * num2, 433f, 75f);
					if (GUI.Button(position2, obj._003C58_003A_003C_003ETHIS_003E.itmeBar, style))
					{
						Logger.Log("TempItem.ItemType < InventoryManagerScript.sItemType.eItemType_General");
						SoundUtil.ButtonSound();
						if (playerInventoryItem.iSlotType == 9)
						{
							if (playerInventoryItem.ItemType < InventoryManagerScript.sItemType.eItemType_General)
							{
								Logger.Log("TempItem.ItemType < InventoryManagerScript.sItemType.eItemType_General");
								cnEvent sendevent = new cnEvent(2, 3, 1);
								cnEvent.SendEvent(sendevent, playerInventoryItem.iID, (int)playerInventoryItem.ItemType, 0);
							}
							else
							{
								obj._003C58_003A_003C_003ETHIS_003E.mInventoryManagerScript.VendorClickItem(playerInventoryItem);
							}
						}
						else if (playerInventoryItem.iSlotType == 12)
						{
							if (playerInventoryItem.ItemType < InventoryManagerScript.sItemType.eItemType_General && playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Vehicle)
							{
								Logger.Log("TempItem.ItemType < InventoryManagerScript.sItemType.eItemType_General");
								cnEvent sendevent2 = new cnEvent(2, 3, 3);
								cnEvent.SendEvent(sendevent2, playerInventoryItem.SlotID + 1, playerInventoryItem.iID, (int)playerInventoryItem.ItemType, playerInventoryItem.iOpt);
							}
							else
							{
								Logger.Log("TempItem.ItemType < InventoryManagerScript.sItemType.eItemType_General");
								cnEvent sendevent3 = new cnEvent(2, 3, 3);
								cnEvent.SendEvent(sendevent3, playerInventoryItem.SlotID + 1, playerInventoryItem.iID, (int)playerInventoryItem.ItemType, playerInventoryItem.iOpt);
							}
						}
					}
				}
				else
				{
					Rect position3 = new Rect(0f, 80 * num2, 433f, 75f);
					if (GUI.Button(position3, obj._003C58_003A_003C_003ETHIS_003E.itmeBar, style))
					{
						SoundUtil.ButtonSound();
						obj._003C58_003A_003C_003ETHIS_003E.mInventoryManagerScript.VendorClickItem(playerInventoryItem);
					}
				}
				obj._003C58_003A_003C_003ETHIS_003E.DrawItemInfo(playerInventoryItem, num2);
				num2++;
			}
			obj3._003C278_003Ai_003E++;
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
		_ = 179;
		_003C_003Ec__CompilerGenerated58 obj = new _003C_003Ec__CompilerGenerated58(this);
		obj._003C59_003A_003C_003ETHIS_003E.mItemNums = 0;
		_ = 180;
		_003C_003Ec__CompilerGenerated348 obj2 = new _003C_003Ec__CompilerGenerated348();
		obj2._003C279_003Ascope59_003E = obj;
		obj2._003C279_003Ai_003E = 0;
		while (obj2._003C279_003Ai_003E < 20)
		{
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C59_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj2._003CSetVendorItem_003Ec__349<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem != null)
			{
				obj._003C59_003A_003C_003ETHIS_003E.mItemNums++;
			}
			obj2._003C279_003Ai_003E++;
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
		ref Rect userCashmallRect = ref UserCashmallRect;
		userCashmallRect = new Rect(num, num2, 498f, 638f);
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
		GUI.BeginGroup(UserCashmallRect);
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
		npcIcon = AvatarUtil.GetIconTexture(npcMoveController.pIconTable);
		vecScrollPos = Vector2.zero;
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

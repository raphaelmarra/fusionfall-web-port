using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Panel_BankScript : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated56
	{
		internal Panel_BankScript _003C57_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated56(Panel_BankScript parent)
		{
			_003C57_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated343
	{
		internal int _003C276_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated56 _003C276_003Ascope57_003E;

		[CompilerGenerated]
		internal bool _003CDrawBankItem_003Ec__344<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 3 && PII.SlotID == _003C276_003Ai_003E;
		}
	}

	public GameObject mInventoryManager;

	public Rect BankPanelRect;

	public Rect BankPanelContentRect;

	public Rect BankUpSlot;

	public Rect BankDownSlot;

	public Rect BankContentShadowRect;

	public InventoryManagerScript mInventoryManagerScript;

	public Vector2 vecScrollPos;

	public Texture backFillImage;

	public Texture backImage;

	private GUIStyle shadowStyle;

	public Rect rectBankInfo;

	public Rect rectBankTitle;

	public Rect rectNpcName;

	public Rect bankDlgRect;

	public Rect rectBankTab;

	public bool bInArea;

	public Texture infoTexture;

	public bool bSend;

	private float fWindowScroll;

	public float fScrollFos;

	private bool bHalf;

	public bool Half
	{
		get
		{
			return bHalf;
		}
		set
		{
			bHalf = value;
		}
	}

	public Panel_BankScript()
	{
		ref Rect bankPanelRect = ref BankPanelRect;
		bankPanelRect = new Rect(0f, 0f, 495f, 638f);
		BankPanelRect = BankPanelRect;
		ref Rect bankPanelContentRect = ref BankPanelContentRect;
		bankPanelContentRect = new Rect(29f, 32f, 450f, 450f);
		BankPanelContentRect = BankPanelContentRect;
		ref Rect bankUpSlot = ref BankUpSlot;
		bankUpSlot = new Rect(10f, 28f, 370f, 20f);
		BankUpSlot = BankUpSlot;
		ref Rect bankDownSlot = ref BankDownSlot;
		bankDownSlot = new Rect(10f, 652f, 370f, 20f);
		BankDownSlot = BankDownSlot;
		vecScrollPos = default;
		vecScrollPos = vecScrollPos;
	}

	private void Start()
	{
		mInventoryManager = GlobalManager.GetManager(11);
		mInventoryManagerScript = (InventoryManagerScript)mInventoryManager.GetComponent(typeof(InventoryManagerScript));
		fScrollFos = 1f;
		ref Rect reference = ref rectBankInfo;
		reference = new Rect(3f, 9f, 481f, 87f);
		ref Rect reference2 = ref rectBankTitle;
		reference2 = new Rect(14f, 10f, 150f, 20f);
		ref Rect reference3 = ref rectNpcName;
		reference3 = new Rect(14f, 30f, 300f, 15f);
		ref Rect reference4 = ref bankDlgRect;
		reference4 = new Rect(11f, 105f, 482f, 531f);
		ref Rect bankContentShadowRect = ref BankContentShadowRect;
		bankContentShadowRect = new Rect(6f, 32f, 447f, 449f);
		ref Rect reference5 = ref rectBankTab;
		reference5 = new Rect(15f, 0f, 130f, 29f);
		ref Rect bankPanelContentRect = ref BankPanelContentRect;
		bankPanelContentRect = new Rect(29f, 34f, 450f, 445f);
		shadowStyle = mInventoryManagerScript.FFGuiSkin.GetStyle("shadow");
	}

	public void ShowWindow()
	{
		fWindowScroll = 0f;
		if (backFillImage == null)
		{
			backFillImage = AssetLoader.Load("TutorialAssets/panelback.png", typeof(Texture)) as Texture;
		}
		if (backImage == null)
		{
			backImage = AssetLoader.Load("TutorialAssets/tradeback.psd", typeof(Texture)) as Texture;
		}
	}

	public void FreeAssets()
	{
		if (backFillImage != null)
		{
			backFillImage = null;
		}
		if (backImage != null)
		{
			backImage = null;
		}
		DongLoader.GabageCollect();
		Logger.Log("Panel_BankScript Gabage Collect");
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
			num -= (int)((float)(num + 475) * num3);
			GUI.enabled = false;
		}
		ref Rect bankPanelRect = ref BankPanelRect;
		bankPanelRect = new Rect(num, num2, 495f, 638f);
	}

	private void DrawBankItem()
	{
		_ = 174;
		_003C_003Ec__CompilerGenerated56 obj = new _003C_003Ec__CompilerGenerated56(this);
		obj._003C57_003A_003C_003ETHIS_003E.bInArea = false;
		if (obj._003C57_003A_003C_003ETHIS_003E.bankDlgRect.Contains(Event.current.mousePosition))
		{
			obj._003C57_003A_003C_003ETHIS_003E.bInArea = true;
		}
		GUI.BeginGroup(obj._003C57_003A_003C_003ETHIS_003E.bankDlgRect, obj._003C57_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFBankBack);
		GUI.Label(obj._003C57_003A_003C_003ETHIS_003E.rectBankTab, TextManager.GetStr("MY VAULT"));
		Panel_BankScript panel_BankScript = obj._003C57_003A_003C_003ETHIS_003E;
		Rect bankPanelContentRect = obj._003C57_003A_003C_003ETHIS_003E.BankPanelContentRect;
		Vector2 scrollPosition = obj._003C57_003A_003C_003ETHIS_003E.vecScrollPos;
		Rect viewRect = new Rect(0f, 0f, 402f, 1340f);
		panel_BankScript.vecScrollPos = GUI.BeginScrollView(bankPanelContentRect, scrollPosition, viewRect);
		int num = 0;
		int num2 = 0;
		_ = 175;
		_003C_003Ec__CompilerGenerated343 obj2 = new _003C_003Ec__CompilerGenerated343();
		obj2._003C276_003Ascope57_003E = obj;
		obj2._003C276_003Ai_003E = 0;
		bool flag = true;
		obj2._003C276_003Ai_003E = 0;
		while (obj2._003C276_003Ai_003E < 119)
		{
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C57_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj2._003CDrawBankItem_003Ec__344<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem != null)
			{
				GUIStyle style = obj._003C57_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin.button;
				if ((playerInventoryItem.ItemType <= InventoryManagerScript.sItemType.eItemType_Back || playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Vehicle) && !obj._003C57_003A_003C_003ETHIS_003E.mInventoryManagerScript.EnableEquip((int)playerInventoryItem.ItemType, playerInventoryItem.iID, playerInventoryItem.iOpt))
				{
					style = obj._003C57_003A_003C_003ETHIS_003E.mInventoryManagerScript.redItemBox;
				}
				flag = true;
				if (localized.bankhalf == eBankHalf.eBankHalfOn && obj._003C57_003A_003C_003ETHIS_003E.bHalf && (long)obj2._003C276_003Ai_003E > 59L)
				{
					flag = false;
					style = obj._003C57_003A_003C_003ETHIS_003E.mInventoryManagerScript.redItemBox;
				}
				if (obj._003C57_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0 && obj._003C57_003A_003C_003ETHIS_003E.mInventoryManagerScript.mActiveDragItem.SlotID == obj2._003C276_003Ai_003E)
				{
					Color color = new Color(1f, 1f, 1f, 0.5f);
					GUI.color = color;
					InventoryManagerScript inventoryManagerScript = obj._003C57_003A_003C_003ETHIS_003E.mInventoryManagerScript;
					Rect position = new Rect(num * 67, num2 * 67, 66f, 66f);
					inventoryManagerScript.DragButton(position, new GUIContent(playerInventoryItem.icon), style, playerInventoryItem, mIsDraggable: true, flag, InventoryManagerScript.sItemType.eItemType_Bank);
					if (playerInventoryItem.ItemType < InventoryManagerScript.sItemType.eItemType_Head)
					{
						short num3 = (short)((playerInventoryItem.iOpt >> 16) & 0xFFFF);
						if (localized.combine == eCombine.eUse && num3 > 0)
						{
							Rect position2 = new Rect(num * 67 + 36, num2 * 67 + 36, 26f, 26f);
							GUI.Label(position2, "", "combi");
						}
						if (localized.korEnchant == eKorEnchant.eUse && (playerInventoryItem.iOpt & 0xFFFF) > 1)
						{
							int num4 = playerInventoryItem.iOpt & 0xFFFF;
							num4--;
							Rect position3 = new Rect(num * 67, num2 * 67 + 55, 25f, 12f);
							GUI.Label(position3, "+" + num4, "enchantlevel");
						}
					}
					Color color2 = new Color(1f, 1f, 1f);
					GUI.color = color2;
				}
				else
				{
					InventoryManagerScript inventoryManagerScript2 = obj._003C57_003A_003C_003ETHIS_003E.mInventoryManagerScript;
					Rect position4 = new Rect(num * 67, num2 * 67, 66f, 66f);
					inventoryManagerScript2.DragButton(position4, new GUIContent(playerInventoryItem.icon), style, playerInventoryItem, mIsDraggable: true, flag, InventoryManagerScript.sItemType.eItemType_Bank);
					if (playerInventoryItem.ItemType < InventoryManagerScript.sItemType.eItemType_Head)
					{
						short num5 = (short)((playerInventoryItem.iOpt >> 16) & 0xFFFF);
						if (localized.combine == eCombine.eUse && num5 > 0)
						{
							Rect position5 = new Rect(num * 67 + 36, num2 * 67 + 36, 26f, 26f);
							GUI.Label(position5, "", "combi");
						}
						if (localized.korEnchant == eKorEnchant.eUse && (playerInventoryItem.iOpt & 0xFFFF) > 1)
						{
							int num6 = playerInventoryItem.iOpt & 0xFFFF;
							num6--;
							Rect position6 = new Rect(num * 67, num2 * 67 + 55, 25f, 12f);
							GUI.Label(position6, "+" + num6, "enchantlevel");
						}
					}
				}
				if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
				{
					Rect position7 = new Rect(num * 67, num2 * 67, 66f, 66f);
					GUI.Label(position7, playerInventoryItem.iOpt.ToString());
				}
			}
			else
			{
				GUIStyle style = obj._003C57_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin.button;
				flag = true;
				if (localized.bankhalf == eBankHalf.eBankHalfOn && obj._003C57_003A_003C_003ETHIS_003E.bHalf && (long)obj2._003C276_003Ai_003E > 59L)
				{
					flag = false;
					style = obj._003C57_003A_003C_003ETHIS_003E.mInventoryManagerScript.redItemBox;
				}
				if (obj._003C57_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0)
				{
					Color backgroundColor = new Color(0.7f, 0.7f, 0.7f);
					GUI.backgroundColor = backgroundColor;
					InventoryManagerScript inventoryManagerScript3 = obj._003C57_003A_003C_003ETHIS_003E.mInventoryManagerScript;
					Rect position8 = new Rect(num * 67, num2 * 67, 66f, 66f);
					inventoryManagerScript3.DragButton(position8, new GUIContent(""), style, new InventoryManagerScript.PlayerInventoryItem(3, obj2._003C276_003Ai_003E, "", 0, null, InventoryManagerScript.sItemType.eItemType_Hand, 0, 0, mIsEquipped: false), mIsDraggable: false, flag, InventoryManagerScript.sItemType.eItemType_Bank);
					Color backgroundColor2 = new Color(1f, 1f, 1f);
					GUI.backgroundColor = backgroundColor2;
				}
				else
				{
					InventoryManagerScript inventoryManagerScript4 = obj._003C57_003A_003C_003ETHIS_003E.mInventoryManagerScript;
					Rect position9 = new Rect(num * 67, num2 * 67, 66f, 66f);
					inventoryManagerScript4.DragButton(position9, new GUIContent(""), style, new InventoryManagerScript.PlayerInventoryItem(3, obj2._003C276_003Ai_003E, "", 0, null, InventoryManagerScript.sItemType.eItemType_Hand, 0, 0, mIsEquipped: false), mIsDraggable: false, flag, InventoryManagerScript.sItemType.eItemType_Bank);
				}
			}
			if (num == 5)
			{
				num = 0;
				num2++;
			}
			else
			{
				num++;
			}
			obj2._003C276_003Ai_003E++;
		}
		GUI.EndScrollView();
		GUI.Label(obj._003C57_003A_003C_003ETHIS_003E.BankContentShadowRect, "", obj._003C57_003A_003C_003ETHIS_003E.shadowStyle);
		GUI.EndGroup();
	}

	private void RenderNpc()
	{
		GUI.BeginGroup(rectBankInfo, infoTexture);
		GUI.Label(rectBankTitle, TextManager.GetStr("VAULT"));
		GUI.EndGroup();
	}

	private void OnGUI()
	{
		if (bSend || GameFrame.bHelp)
		{
			GUI.enabled = false;
		}
		GUI.skin = mInventoryManagerScript.FFGuiSkin;
		GUI.depth = 9;
		Rect position = new Rect((Screen.width - 1920) / 2, (Screen.height - 1440) / 2, 1920f, 1440f);
		GUI.DrawTexture(position, backFillImage, ScaleMode.ScaleToFit);
		Rect position2 = new Rect((Screen.width - 1036) / 2, (Screen.height - 653) / 2, 585f, 653f);
		GUI.DrawTexture(position2, backImage, ScaleMode.ScaleToFit);
		ScrollWindow();
		if (mInventoryManagerScript.PopupWindowIsModal)
		{
			GUI.enabled = false;
		}
		if (cnSystemMessageManager.IsSysPopUp() || PopupControll.IsShowPopup())
		{
			GUI.enabled = false;
		}
		GUI.BeginGroup(BankPanelRect);
		RenderNpc();
		DrawBankItem();
		GUI.EndGroup();
	}

	public void Scroll(float fValue)
	{
		vecScrollPos.y -= fValue;
	}
}

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Panel_Trade : MonoBehaviour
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
	private class _003C_003Ec__CompilerGenerated67
	{
		internal Panel_Trade _003C68_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated67(Panel_Trade parent)
		{
			_003C68_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated68
	{
		internal Panel_Trade _003C69_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated68(Panel_Trade parent)
		{
			_003C69_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated372
	{
		internal int _003C291_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated67 _003C291_003Ascope68_003E;

		[CompilerGenerated]
		internal bool _003CRenderOwnTrade_003Ec__373<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 8 && PII.SlotID == _003C291_003Ai_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated374
	{
		internal int _003C292_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated68 _003C292_003Ascope69_003E;

		[CompilerGenerated]
		internal bool _003CRenderOtherTrade_003Ec__375<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 13 && PII.SlotID == _003C292_003Ai_003E;
		}
	}

	public GameObject mInventoryManager;

	public int iTabMode;

	public Rect rectStart;

	public Rect rectWindow;

	public Rect rectBack;

	public Rect rectOwnTradeBox;

	public Vector2 vecOwnItemPos;

	public Rect rectOwnMoneyBox;

	public Rect rectOwnMoneyStr;

	public Rect rectTarosBut;

	public Rect rectOwnFaceBack;

	public Rect rectOwnFace;

	public Rect rectOwnName;

	public Rect rectTradeBox;

	public Vector2 vecItemPos;

	public Rect rectMoneyBox;

	public Rect rectMoneyStr;

	public Rect rectFaceBack;

	public Rect rectFace;

	public Rect rectName;

	public GameObject ownCamera;

	public GameObject userCamera;

	public Rect rectComm1;

	public Rect rectComm2;

	public Rect rectBut;

	public Rect rectChatBox;

	public Rect rectMenuChatBut;

	public Rect rectChatList;

	public Rect rectChatListBox;

	public Rect rectChat;

	public Rect rectChatSendBut;

	public Rect rectMenuPos;

	public Vector2 vecMenuPos;

	public Rect rectAccName;

	public Rect rectAccSubject;

	private Transform tOwn;

	private Transform tUser;

	private Status statusOwn;

	private Status statusUser;

	public bool bSend;

	private Vector2 scrollpos;

	private ArrayList ChatStrings;

	private int ChatMax;

	public bool bUserReady;

	public bool bownReady;

	private bool bFadeOn;

	private float fButtonFade;

	public bool bInArea;

	public bool bHide;

	public long iOwnMoney;

	public long iOtherMoney;

	public int iMaxMoney;

	public Texture backFillImage;

	public Texture backImage;

	private float fWindowScroll;

	public float fScrollFos;

	public MenuChatScript pMenuChat;

	private GUIStyle textBack;

	private GUIStyle faceBack;

	private GUIStyle moneyBack;

	private GUIStyle rightLabel;

	private GUIStyle tradeBack;

	private GUIStyle chatBox;

	private GUIStyle ownBox;

	private GUIStyle ownBoxReady;

	private GUIStyle userBox;

	private GUIStyle userBoxReady;

	private GUIStyle leftLabel;

	private string userName;

	private string freeChat;

	private InventoryManagerScript mInventoryManagerScript;

	public bool UserReady
	{
		get
		{
			return bUserReady;
		}
		set
		{
			bFadeOn = true;
			fButtonFade = 0f;
			bUserReady = value;
		}
	}

	public bool OwnReady
	{
		get
		{
			return bownReady;
		}
		set
		{
			bownReady = value;
		}
	}

	public Panel_Trade()
	{
		ref Rect reference = ref rectStart;
		reference = new Rect(0f, 0f, 62f, 62f);
		rectStart = rectStart;
		ref Rect reference2 = ref rectWindow;
		reference2 = new Rect(0f, 0f, 504f, 638f);
		rectWindow = rectWindow;
		ref Rect reference3 = ref rectBack;
		reference3 = new Rect(12f, 29f, 480f, 448f);
		rectBack = rectBack;
		ref Rect reference4 = ref rectOwnTradeBox;
		reference4 = new Rect(25f, 35f, 480f, 157f);
		rectOwnTradeBox = rectOwnTradeBox;
		ref Vector2 reference5 = ref vecOwnItemPos;
		reference5 = new Vector2(49f, 36f);
		vecOwnItemPos = vecOwnItemPos;
		ref Rect reference6 = ref rectOwnMoneyBox;
		reference6 = new Rect(49f, 106f, 191f, 32f);
		rectOwnMoneyBox = rectOwnMoneyBox;
		ref Rect reference7 = ref rectOwnMoneyStr;
		reference7 = new Rect(1f, 1f, 150f, 28f);
		rectOwnMoneyStr = rectOwnMoneyStr;
		ref Rect reference8 = ref rectTarosBut;
		reference8 = new Rect(247f, 107f, 132f, 25f);
		rectTarosBut = rectTarosBut;
		ref Rect reference9 = ref rectOwnFaceBack;
		reference9 = new Rect(397f, 66f, 70f, 37f);
		rectOwnFaceBack = rectOwnFaceBack;
		ref Rect reference10 = ref rectOwnFace;
		reference10 = new Rect(400f, 20f, 70f, 70f);
		rectOwnFace = rectOwnFace;
		ref Rect reference11 = ref rectOwnName;
		reference11 = new Rect(50f, 20f, 330f, 20f);
		rectOwnName = rectOwnName;
		ref Rect reference12 = ref rectTradeBox;
		reference12 = new Rect(0f, 40f, 480f, 172f);
		rectTradeBox = rectTradeBox;
		ref Vector2 reference13 = ref vecItemPos;
		reference13 = new Vector2(113f, 36f);
		vecItemPos = vecItemPos;
		ref Rect reference14 = ref rectMoneyBox;
		reference14 = new Rect(115f, 108f, 327f, 30f);
		rectMoneyBox = rectMoneyBox;
		ref Rect reference15 = ref rectMoneyStr;
		reference15 = new Rect(1f, 1f, 326f, 28f);
		rectMoneyStr = rectMoneyStr;
		ref Rect reference16 = ref rectFaceBack;
		reference16 = new Rect(31f, 59f, 70f, 37f);
		rectFaceBack = rectFaceBack;
		ref Rect reference17 = ref rectFace;
		reference17 = new Rect(35f, 12f, 70f, 70f);
		rectFace = rectFace;
		ref Rect reference18 = ref rectName;
		reference18 = new Rect(110f, 15f, 330f, 20f);
		rectName = rectName;
		ref Rect reference19 = ref rectComm1;
		reference19 = new Rect(30f, 388f, 460f, 20f);
		rectComm1 = rectComm1;
		ref Rect reference20 = ref rectComm2;
		reference20 = new Rect(30f, 408f, 460f, 20f);
		rectComm2 = rectComm2;
		ref Rect reference21 = ref rectBut;
		reference21 = new Rect(340f, 432f, 133f, 30f);
		rectBut = rectBut;
		ref Rect reference22 = ref rectChatBox;
		reference22 = new Rect(10f, 490f, 483f, 141f);
		rectChatBox = rectChatBox;
		ref Rect reference23 = ref rectMenuChatBut;
		reference23 = new Rect(10f, 10f, 136f, 26f);
		rectMenuChatBut = rectMenuChatBut;
		ref Rect reference24 = ref rectChatListBox;
		reference24 = new Rect(10f, 47f, 462f, 53f);
		rectChatListBox = rectChatListBox;
		ref Rect reference25 = ref rectChat;
		reference25 = new Rect(10f, 104f, 403f, 25f);
		rectChat = rectChat;
		ref Rect reference26 = ref rectChatSendBut;
		reference26 = new Rect(412f, 101f, 57f, 24f);
		rectChatSendBut = rectChatSendBut;
		ref Rect reference27 = ref rectMenuPos;
		reference27 = new Rect(0f, 0f, 153f, 128f);
		rectMenuPos = rectMenuPos;
		ref Vector2 reference28 = ref vecMenuPos;
		reference28 = new Vector2(10f, 450f);
		vecMenuPos = vecMenuPos;
		ref Rect reference29 = ref rectAccName;
		reference29 = new Rect(32f, 400f, 440f, 20f);
		rectAccName = rectAccName;
		ref Rect reference30 = ref rectAccSubject;
		reference30 = new Rect(32f, 425f, 440f, 20f);
		rectAccSubject = rectAccSubject;
		scrollpos = default;
		scrollpos = scrollpos;
		ChatStrings = new ArrayList();
		userName = "";
		freeChat = "";
	}

	private void Awake()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate((UnityEngine.Object)userCamera) as GameObject;
		userCamera = gameObject;
		userCamera.transform.parent = transform;
		gameObject = UnityEngine.Object.Instantiate((UnityEngine.Object)ownCamera) as GameObject;
		ownCamera = gameObject;
		ownCamera.transform.parent = transform;
	}

	private void Update()
	{
		if (bUserReady)
		{
			if (bFadeOn)
			{
				fButtonFade += Time.deltaTime * fScrollFos;
			}
			else
			{
				fButtonFade -= Time.deltaTime * fScrollFos;
			}
			if (fButtonFade > 1f)
			{
				bFadeOn = false;
				fButtonFade = 1f;
			}
			else if (fButtonFade < 0f)
			{
				bFadeOn = true;
				fButtonFade = 0f;
			}
		}
	}

	private void Start()
	{
		mInventoryManager = GlobalManager.GetManager(11);
		mInventoryManagerScript = (InventoryManagerScript)mInventoryManager.GetComponent(typeof(InventoryManagerScript));
		iOwnMoney = (iOtherMoney = 0L);
		fScrollFos = 1f;
		ref Rect reference = ref rectStart;
		reference = new Rect(0f, 0f, 62f, 62f);
		ref Rect reference2 = ref rectOwnTradeBox;
		reference2 = new Rect(25f, 35f, 480f, 157f);
		ref Vector2 reference3 = ref vecOwnItemPos;
		reference3 = new Vector2(51f, 36f);
		ref Rect reference4 = ref rectOwnMoneyBox;
		reference4 = new Rect(49f, 103f, 191f, 32f);
		ref Rect reference5 = ref rectOwnMoneyStr;
		reference5 = new Rect(1f, 1f, 150f, 28f);
		ref Rect reference6 = ref rectTarosBut;
		reference6 = new Rect(247f, 107f, 132f, 25f);
		ref Rect reference7 = ref rectOwnFaceBack;
		reference7 = new Rect(397f, 66f, 70f, 37f);
		ref Rect reference8 = ref rectOwnFace;
		reference8 = new Rect(400f, 20f, 70f, 70f);
		ref Rect reference9 = ref rectOwnName;
		reference9 = new Rect(50f, 20f, 320f, 20f);
		ref Rect reference10 = ref rectTradeBox;
		reference10 = new Rect(0f, 200f, 480f, 172f);
		ref Vector2 reference11 = ref vecItemPos;
		reference11 = new Vector2(118f, 37f);
		ref Rect reference12 = ref rectMoneyBox;
		reference12 = new Rect(115f, 105f, 327f, 32f);
		ref Rect reference13 = ref rectMoneyStr;
		reference13 = new Rect(1f, 1f, 290f, 28f);
		ref Rect reference14 = ref rectFaceBack;
		reference14 = new Rect(31f, 59f, 70f, 37f);
		ref Rect reference15 = ref rectFace;
		reference15 = new Rect(35f, 12f, 70f, 70f);
		ref Rect reference16 = ref rectName;
		reference16 = new Rect(110f, 15f, 330f, 20f);
		ref Rect reference17 = ref rectChatSendBut;
		reference17 = new Rect(412f, 103f, 60f, 25f);
		ref Rect reference18 = ref rectMenuPos;
		reference18 = new Rect(0f, 0f, 153f, 128f);
		ref Vector2 reference19 = ref vecMenuPos;
		reference19 = new Vector2(10f, 445f);
		ref Rect reference20 = ref rectAccName;
		reference20 = new Rect(32f, 380f, 440f, 20f);
		ref Rect reference21 = ref rectAccSubject;
		reference21 = new Rect(32f, 395f, 440f, 20f);
		ref Rect reference22 = ref rectChat;
		reference22 = new Rect(18f, 104f, 400f, 25f);
		ref Rect reference23 = ref rectChatSendBut;
		reference23 = new Rect(415f, 105f, 57f, 24f);
		ref Rect reference24 = ref rectChatList;
		reference24 = new Rect(rectChatListBox.x + 2f, rectChatListBox.y + 2f, rectChatListBox.width - 4f, rectChatListBox.height - 4f);
		textBack = mInventoryManagerScript.FFGuiSkin.GetStyle("textfield");
		faceBack = mInventoryManagerScript.FFGuiSkin.GetStyle("userback");
		moneyBack = mInventoryManagerScript.FFGuiSkin.GetStyle("moneyback");
		rightLabel = mInventoryManagerScript.FFGuiSkin.GetStyle("rightlabel");
		chatBox = mInventoryManagerScript.FFGuiSkin.GetStyle("p2pchatbox");
		tradeBack = mInventoryManagerScript.FFGuiSkin.GetStyle("p2parea");
		ownBox = mInventoryManagerScript.FFGuiSkin.GetStyle("p2pmytrade");
		ownBoxReady = mInventoryManagerScript.FFGuiSkin.GetStyle("p2pmytradeready");
		userBox = mInventoryManagerScript.FFGuiSkin.GetStyle("p2ptrade");
		userBoxReady = mInventoryManagerScript.FFGuiSkin.GetStyle("p2ptradeready");
		leftLabel = mInventoryManagerScript.FFGuiSkin.GetStyle("leftLabel");
	}

	private void OkMoney()
	{
		iOwnMoney = mInventoryManagerScript.iOptCount;
		cnEvent sendevent = new cnEvent(2, 3, 0);
		cnEvent.SendEvent(sendevent, 0, 0, 0, (int)iOwnMoney, 0);
	}

	private void Cancel()
	{
	}

	private void RenderOwnTrade()
	{
		_ = 200;
		_003C_003Ec__CompilerGenerated67 obj = new _003C_003Ec__CompilerGenerated67(this);
		bool flag = GUI.enabled;
		if (!obj._003C68_003A_003C_003ETHIS_003E.bownReady)
		{
			GUI.BeginGroup(obj._003C68_003A_003C_003ETHIS_003E.rectOwnTradeBox, obj._003C68_003A_003C_003ETHIS_003E.ownBox);
		}
		else
		{
			GUI.BeginGroup(obj._003C68_003A_003C_003ETHIS_003E.rectOwnTradeBox, obj._003C68_003A_003C_003ETHIS_003E.ownBoxReady);
		}
		int num = 0;
		int num2 = 0;
		_ = 201;
		_003C_003Ec__CompilerGenerated372 obj2 = new _003C_003Ec__CompilerGenerated372();
		obj2._003C291_003Ascope68_003E = obj;
		obj2._003C291_003Ai_003E = 0;
		while (obj2._003C291_003Ai_003E < 5)
		{
			if (obj._003C68_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList == null)
			{
				Logger.Log("mInventoryManagerScript null");
			}
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C68_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj2._003CRenderOwnTrade_003Ec__373<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem != null)
			{
				GUIStyle style = obj._003C68_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlot;
				if ((playerInventoryItem.ItemType <= InventoryManagerScript.sItemType.eItemType_Back || playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Vehicle) && !obj._003C68_003A_003C_003ETHIS_003E.mInventoryManagerScript.EnableEquip((int)playerInventoryItem.ItemType, playerInventoryItem.iID, playerInventoryItem.iOpt))
				{
					style = obj._003C68_003A_003C_003ETHIS_003E.mInventoryManagerScript.redItemBox;
				}
				InventoryManagerScript inventoryManagerScript = obj._003C68_003A_003C_003ETHIS_003E.mInventoryManagerScript;
				Rect position = new Rect(obj._003C68_003A_003C_003ETHIS_003E.vecOwnItemPos.x + (float)num * (obj._003C68_003A_003C_003ETHIS_003E.rectStart.width + 5f), obj._003C68_003A_003C_003ETHIS_003E.vecOwnItemPos.y + (float)num2 * obj._003C68_003A_003C_003ETHIS_003E.rectStart.width, obj._003C68_003A_003C_003ETHIS_003E.rectStart.width, obj._003C68_003A_003C_003ETHIS_003E.rectStart.height);
				inventoryManagerScript.DragButton(position, new GUIContent(playerInventoryItem.icon), style, playerInventoryItem, mIsDraggable: true, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
				if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
				{
					Rect position2 = new Rect(obj._003C68_003A_003C_003ETHIS_003E.vecOwnItemPos.x + (float)num * (obj._003C68_003A_003C_003ETHIS_003E.rectStart.width + 5f) + 5f, obj._003C68_003A_003C_003ETHIS_003E.vecOwnItemPos.y + (float)num2 * obj._003C68_003A_003C_003ETHIS_003E.rectStart.width + 5f, obj._003C68_003A_003C_003ETHIS_003E.rectStart.width, obj._003C68_003A_003C_003ETHIS_003E.rectStart.height);
					GUI.Label(position2, playerInventoryItem.iOpt.ToString());
				}
			}
			else
			{
				GUIStyle style = obj._003C68_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty;
				InventoryManagerScript inventoryManagerScript2 = obj._003C68_003A_003C_003ETHIS_003E.mInventoryManagerScript;
				Rect position3 = new Rect(obj._003C68_003A_003C_003ETHIS_003E.vecOwnItemPos.x + (float)num * (obj._003C68_003A_003C_003ETHIS_003E.rectStart.width + 5f), obj._003C68_003A_003C_003ETHIS_003E.vecOwnItemPos.y + (float)num2 * obj._003C68_003A_003C_003ETHIS_003E.rectStart.width, obj._003C68_003A_003C_003ETHIS_003E.rectStart.width, obj._003C68_003A_003C_003ETHIS_003E.rectStart.height);
				inventoryManagerScript2.DragButton(position3, new GUIContent(""), style, new InventoryManagerScript.PlayerInventoryItem(8, obj2._003C291_003Ai_003E, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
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
			obj2._003C291_003Ai_003E++;
		}
		GUI.BeginGroup(obj._003C68_003A_003C_003ETHIS_003E.rectOwnMoneyBox);
		GUIStyle gUIStyle = new GUIStyle(obj._003C68_003A_003C_003ETHIS_003E.rightLabel);
		gUIStyle.font = GUI.skin.GetStyle("label").font;
		GUI.Label(obj._003C68_003A_003C_003ETHIS_003E.rectOwnMoneyStr, obj._003C68_003A_003C_003ETHIS_003E.iOwnMoney.ToString(), gUIStyle);
		Rect position4 = new Rect(obj._003C68_003A_003C_003ETHIS_003E.rectOwnMoneyStr.width + 2f, 0f, 32f, 32f);
		GUI.DrawTexture(position4, obj._003C68_003A_003C_003ETHIS_003E.mInventoryManagerScript.TarosIcon);
		GUI.EndGroup();
		if (GUI.Button(obj._003C68_003A_003C_003ETHIS_003E.rectTarosBut, TextManager.GetStr("ADD TAROS")))
		{
			SoundUtil.ButtonSound();
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem2 = new InventoryManagerScript.PlayerInventoryItem(-1, 0, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Cash, mIsEquipped: false);
			playerInventoryItem2.iOpt = obj._003C68_003A_003C_003ETHIS_003E.mInventoryManagerScript.ownstatus.iTaros;
			int iSlotType = playerInventoryItem2.iSlotType;
			Rect pos = new Rect(-1f, -1f, 0f, 0f);
			PopupControll.Popup(2, iSlotType, pos, 2, playerInventoryItem2, null, obj._003C68_003A_003C_003ETHIS_003E.mInventoryManagerScript);
		}
		GUIStyle gUIStyle2 = new GUIStyle(GUI.skin.GetStyle("label"));
		gUIStyle2.alignment = TextAnchor.MiddleRight;
		GUI.Label(obj._003C68_003A_003C_003ETHIS_003E.rectOwnName, TextManager.GetStr("MY OFFER"), gUIStyle2);
		AvatarUtil.DrawCamera(obj._003C68_003A_003C_003ETHIS_003E.rectOwnFace, obj._003C68_003A_003C_003ETHIS_003E.ownCamera.GetComponent<Camera>());
		if (!obj._003C68_003A_003C_003ETHIS_003E.statusOwn.CheckSpecialState(64))
		{
			Rect position5 = new Rect(obj._003C68_003A_003C_003ETHIS_003E.rectOwnFace.x, obj._003C68_003A_003C_003ETHIS_003E.rectOwnFace.y, 18f, 14f);
			GUI.DrawTexture(position5, obj._003C68_003A_003C_003ETHIS_003E.mInventoryManagerScript.FreeChatIcon);
		}
		GUI.EndGroup();
		GUI.enabled = flag;
	}

	private void RenderOtherTrade()
	{
		_ = 202;
		_003C_003Ec__CompilerGenerated68 obj = new _003C_003Ec__CompilerGenerated68(this);
		if (!obj._003C69_003A_003C_003ETHIS_003E.bUserReady)
		{
			GUI.BeginGroup(obj._003C69_003A_003C_003ETHIS_003E.rectTradeBox, obj._003C69_003A_003C_003ETHIS_003E.userBox);
		}
		else
		{
			GUI.BeginGroup(obj._003C69_003A_003C_003ETHIS_003E.rectTradeBox, obj._003C69_003A_003C_003ETHIS_003E.userBoxReady);
		}
		int num = 0;
		int num2 = 0;
		_ = 203;
		_003C_003Ec__CompilerGenerated374 obj2 = new _003C_003Ec__CompilerGenerated374();
		obj2._003C292_003Ascope69_003E = obj;
		obj2._003C292_003Ai_003E = 0;
		while (obj2._003C292_003Ai_003E < 5)
		{
			InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C69_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj2._003CRenderOtherTrade_003Ec__375<InventoryManagerScript.PlayerInventoryItem>);
			if (playerInventoryItem != null)
			{
				GUIStyle style = obj._003C69_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlot;
				if ((playerInventoryItem.ItemType <= InventoryManagerScript.sItemType.eItemType_Back || playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Vehicle) && !obj._003C69_003A_003C_003ETHIS_003E.mInventoryManagerScript.EnableEquip((int)playerInventoryItem.ItemType, playerInventoryItem.iID, playerInventoryItem.iOpt))
				{
					style = obj._003C69_003A_003C_003ETHIS_003E.mInventoryManagerScript.redItemBox;
				}
				InventoryManagerScript inventoryManagerScript = obj._003C69_003A_003C_003ETHIS_003E.mInventoryManagerScript;
				Rect position = new Rect(obj._003C69_003A_003C_003ETHIS_003E.vecItemPos.x + (float)num * (obj._003C69_003A_003C_003ETHIS_003E.rectStart.width + 5f), obj._003C69_003A_003C_003ETHIS_003E.vecItemPos.y + (float)num2 * obj._003C69_003A_003C_003ETHIS_003E.rectStart.width, obj._003C69_003A_003C_003ETHIS_003E.rectStart.width, obj._003C69_003A_003C_003ETHIS_003E.rectStart.height);
				inventoryManagerScript.DragButton(position, new GUIContent(playerInventoryItem.icon), style, playerInventoryItem, mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
				if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
				{
					Rect position2 = new Rect(obj._003C69_003A_003C_003ETHIS_003E.vecItemPos.x + (float)num * (obj._003C69_003A_003C_003ETHIS_003E.rectStart.width + 6f) + 5f, obj._003C69_003A_003C_003ETHIS_003E.vecItemPos.y + (float)num2 * obj._003C69_003A_003C_003ETHIS_003E.rectStart.width + 5f, obj._003C69_003A_003C_003ETHIS_003E.rectStart.width, obj._003C69_003A_003C_003ETHIS_003E.rectStart.height);
					GUI.Label(position2, playerInventoryItem.iOpt.ToString());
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
			obj2._003C292_003Ai_003E++;
		}
		GUI.BeginGroup(obj._003C69_003A_003C_003ETHIS_003E.rectMoneyBox);
		GUIStyle gUIStyle = new GUIStyle(obj._003C69_003A_003C_003ETHIS_003E.rightLabel);
		gUIStyle.font = GUI.skin.GetStyle("label").font;
		GUI.Label(obj._003C69_003A_003C_003ETHIS_003E.rectMoneyStr, obj._003C69_003A_003C_003ETHIS_003E.iOtherMoney.ToString(), gUIStyle);
		Rect position3 = new Rect(obj._003C69_003A_003C_003ETHIS_003E.rectMoneyStr.width + 2f, 0f, 32f, 32f);
		GUI.DrawTexture(position3, obj._003C69_003A_003C_003ETHIS_003E.mInventoryManagerScript.TarosIcon);
		GUI.EndGroup();
		GUI.Label(obj._003C69_003A_003C_003ETHIS_003E.rectName, TextManager.GetStr("%s's OFFER", obj._003C69_003A_003C_003ETHIS_003E.userName.ToUpper()));
		AvatarUtil.DrawCamera(obj._003C69_003A_003C_003ETHIS_003E.rectFace, obj._003C69_003A_003C_003ETHIS_003E.userCamera.GetComponent<Camera>());
		if (!obj._003C69_003A_003C_003ETHIS_003E.statusUser.CheckSpecialState(64))
		{
			Rect position4 = new Rect(obj._003C69_003A_003C_003ETHIS_003E.rectFace.x, obj._003C69_003A_003C_003ETHIS_003E.rectFace.y, 18f, 14f);
			GUI.DrawTexture(position4, obj._003C69_003A_003C_003ETHIS_003E.mInventoryManagerScript.FreeChatIcon);
		}
		GUI.EndGroup();
	}

	private void ReceiveMenuChat(sP_FE2CL_REP_SEND_MENUCHAT_MESSAGE_SUCC chat)
	{
		cnEvent cnEvent2 = new cnEvent(5, 2);
		cnEvent2[0] = chat.iPC_ID;
		cnEvent.SendEvent(cnEvent2);
		Transform transform = (Transform)cnEvent2[0];
		cnAvatarStatus cnAvatarStatus2 = transform.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		if (ChatStrings.Count > 40)
		{
			ChatStrings.RemoveAt(0);
		}
		if (cnAvatarStatus2 != null)
		{
			ChatStrings.Add(cnAvatarStatus2.szFirstName + " " + cnAvatarStatus2.szLastName + ": " + chat.szFreeChat);
		}
		else
		{
			ChatStrings.Add(TextManager.GetStr("none") + ": " + chat.szFreeChat);
		}
		if (ChatStrings != null && ChatStrings.Count > 3)
		{
			scrollpos.y = ChatStrings.Count * 15;
		}
	}

	private void RenderChat()
	{
		bInArea = false;
		if (rectChatBox.Contains(Event.current.mousePosition))
		{
			bInArea = true;
		}
		GUI.BeginGroup(rectChatBox, chatBox);
		float height = ChatStrings.Count * 15 + 16;
		GUI.Box(rectChatListBox, "", GUI.skin.GetStyle("textfield"));
		Rect position = rectChatList;
		Vector2 scrollPosition = scrollpos;
		Rect viewRect = new Rect(0f, 0f, rectChatList.width - 30f, height);
		scrollpos = GUI.BeginScrollView(position, scrollPosition, viewRect);
		int num = 0;
		for (num = 0; num < ChatStrings.Count && !((float)(num * 15 + 16) > scrollpos.y); num++)
		{
		}
		GUI.color = cnOption.arrayColor[cnOption.textOption.iGeneral];
		for (; num < ChatStrings.Count; num++)
		{
			string text = (string)ChatStrings[num];
			Rect position2 = new Rect(0f, num * 15, rectChatListBox.width - 16f, num * 15 + 16);
			GUI.Label(position2, text, leftLabel);
		}
		GUI.color = Color.white;
		GUI.EndScrollView();
		if (Event.current.keyCode != KeyCode.Return)
		{
			freeChat = GUI.TextField(rectChat, freeChat, 64, GUI.skin.GetStyle("pc2pcchatbar"));
		}
		if (GUI.Button(rectChatSendBut, TextManager.GetStr("SEND"), GUI.skin.GetStyle("pc2pcchatsendbut")) || Event.current.keyCode == KeyCode.Return)
		{
			freeChat = CoordUtil.StringSplit(freeChat, '\n');
			if (freeChat.Length > 0 && !CheckCheatKey(freeChat))
			{
				if (mInventoryManagerScript.baseStatus.CheckSpecialState(64))
				{
					freeChat = "";
					return;
				}
				cnEvent cnEvent2 = new cnEvent();
				cnEvent2[0] = freeChat;
				Logger.Log("chat message " + freeChat);
				SendMessage("FreeChat", cnEvent2);
			}
			freeChat = "";
		}
		GUI.EndGroup();
	}

	private bool CheckCheatKey(string str)
	{
		GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
		Status status = gameObject.GetComponent(typeof(Status)) as Status;
		cnOwnAvatarStatus cnOwnAvatarStatus2 = gameObject.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		string[] array = str.Split(new char[1] { ' ' });
		string text = array[0];
		if (text != null)
		{
			text = string.IsInterned(text);
			if ((object)text == "/emote" || (object)text == "/dance" || (object)text == "/motd" || (object)text == "/announce" || (object)text == "/bcast" || (object)text == "/nano_equip" || (object)text == "/nano_unequip" || (object)text == "nano_active" || (object)text == "/speed" || (object)text == "/jump" || (object)text == "/warp" || (object)text == "/goto" || (object)text == "/warptopc" || (object)text == "/itemN" || (object)text == "/itemQ" || (object)text == "/mapwarp" || (object)text == "/nano" || (object)text == "/nanoArr" || (object)text == "/summon" || (object)text == "/groupsummon" || (object)text == "/summonshiny" || (object)text == "/unsummon" || (object)text == "/nanoskill" || (object)text == "/mission" || (object)text == "/task" || (object)text == "/unstick_n" || (object)text == "/unstick_i" || (object)text == "/unstick_ui" || (object)text == "/locate_i" || (object)text == "/locate_ui" || (object)text == "/locate_n" || (object)text == "/teleport2me_n" || (object)text == "/teleport2me_i" || (object)text == "/teleport2me_ui" || (object)text == "/teleportXYZ_i" || (object)text == "/teleportXYZ_ui" || (object)text == "/teleportXYZ_n" || (object)text == "/teleportMapXYZ_i" || (object)text == "/teleportMapXYZ_n" || (object)text == "/teleportMapXYZ_ui" || (object)text == "/teleport_i_i" || (object)text == "/teleport_ui_ui" || (object)text == "/teleport_i_n" || (object)text == "/teleport_n_n" || (object)text == "/kick_i" || (object)text == "/kick_ui" || (object)text == "/kick_n" || (object)text == "/invisible" || (object)text == "/invulnerable" || (object)text == "/health" || (object)text == "/batteryW" || (object)text == "/batteryN" || (object)text == "/fusionmatter" || (object)text == "/taros" || (object)text == "/gmmarker" || (object)text == "/equipitem" || (object)text == "/viewloc" || (object)text == "/mute_i_on" || (object)text == "/mute_i_off" || (object)text == "/mute_ui_on" || (object)text == "/mute_ui_off" || (object)text == "/mute_n_on" || (object)text == "/mute_n_off" || (object)text == "/hideui" || (object)text == "/viewcol" || (object)text == "/unstick" || (object)text == "/rateF" || (object)text == "/rateT")
			{
				return true;
			}
		}
		if (status.CheckSpecialState(64))
		{
			return true;
		}
		return false;
	}

	private void RenderButton()
	{
		if (bUserReady)
		{
			if (GUI.Button(rectBut, TextManager.GetStr("ACCEPT")))
			{
				SoundUtil.Playsound("Yes_Button");
				cnEvent sendevent = new cnEvent(2, 3, 2);
				cnEvent.SendEvent(sendevent);
			}
			float a = 1f - Mathf.Sin((float)Math.PI / 2f * fButtonFade);
			Color color = GUI.color;
			Color color2 = new Color(1f, 1f, 1f, a);
			GUI.color = color2;
			GUIStyle gUIStyle = new GUIStyle(mInventoryManagerScript.FFGuiSkin.button);
			gUIStyle.normal = mInventoryManagerScript.FFGuiSkin.button.onHover;
			gUIStyle.Draw(rectBut, TextManager.GetStr("ACCEPT"), isHover: true, isActive: false, on: true, hasKeyboardFocus: false);
			GUI.color = color;
		}
		else if (bownReady)
		{
			bool flag = GUI.enabled;
			GUI.enabled = false;
			GUI.Button(rectBut, TextManager.GetStr("SUBMIT"));
			GUI.enabled = flag;
		}
		else if (GUI.Button(rectBut, TextManager.GetStr("SUBMIT")))
		{
			bownReady = true;
			SoundUtil.Playsound("Yes_Button");
			cnEvent sendevent2 = new cnEvent(2, 3, 2);
			cnEvent.SendEvent(sendevent2);
		}
	}

	public void SetUser(Transform own, Transform user)
	{
		tOwn = own;
		tUser = user;
		userCamera.active = true;
		cnCharRenderCamera cnCharRenderCamera2 = userCamera.GetComponent(typeof(cnCharRenderCamera)) as cnCharRenderCamera;
		cnCharRenderCamera2.SetAvatar(tUser);
		cnCharRenderCamera2 = ownCamera.GetComponent(typeof(cnCharRenderCamera)) as cnCharRenderCamera;
		cnCharRenderCamera2.SetAvatar(tOwn);
		cnAvatarStatus cnAvatarStatus2 = tUser.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		userName = cnAvatarStatus2.szFirstName + " " + cnAvatarStatus2.szLastName;
		iOwnMoney = (iOtherMoney = 0L);
		statusOwn = own.GetComponent(typeof(Status)) as Status;
		statusUser = user.GetComponent(typeof(Status)) as Status;
		ChatStrings.Clear();
	}

	public void ShowWindow()
	{
		fWindowScroll = 0f;
		bownReady = false;
		bUserReady = false;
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
		Logger.Log("Panel_Trade Gabage Collect");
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
		ref Rect reference = ref rectWindow;
		reference = new Rect(num, num2, 550f, 700f);
		Rect emoteMenuPos = rectMenuPos;
		emoteMenuPos.x = vecMenuPos.x + (float)num;
		emoteMenuPos.y = vecMenuPos.y + (float)num2;
		pMenuChat.EmoteMenuPos = emoteMenuPos;
	}

	private void OnGUI()
	{
		GUI.enabled = true;
		if (!bHide)
		{
			if (bSend || GameFrame.bHelp || pMenuChat.Level1ListVisible)
			{
				GUI.enabled = false;
			}
			GUISkin skin = GUI.skin;
			GUI.skin = mInventoryManagerScript.FFGuiSkin;
			GUI.depth = 9;
			Rect position = new Rect((Screen.width - 1920) / 2, (Screen.height - 1440) / 2, 1920f, 1440f);
			GUI.DrawTexture(position, backFillImage, ScaleMode.ScaleToFit);
			Rect position2 = new Rect((Screen.width - 1036) / 2, (Screen.height - 653) / 2, 585f, 653f);
			GUI.DrawTexture(position2, backImage, ScaleMode.ScaleToFit);
			ScrollWindow();
			if (cnSystemMessageManager.IsSysPopUp() || PopupControll.IsShowPopup())
			{
				GUI.enabled = false;
			}
			GUI.BeginGroup(rectWindow);
			GUI.Label(rectBack, "", tradeBack);
			RenderOwnTrade();
			RenderOtherTrade();
			RenderButton();
			RenderChat();
			if (bownReady)
			{
				GUIStyle gUIStyle = new GUIStyle(leftLabel);
				GUIStyle style = GUI.skin.GetStyle("cacubut");
				gUIStyle.font = style.font;
				gUIStyle.CalcMinMaxWidth(new GUIContent(TextManager.GetStr("Waiting For %s", userName)), out var _, out var maxWidth);
				Rect screenRect = new Rect(rectAccName.x, rectAccName.y, maxWidth, rectAccName.height);
				GUILayout.BeginArea(screenRect);
				GUILayout.BeginHorizontal();
				GUILayout.FlexibleSpace();
				GUI.color = Color.green;
				GUILayout.Label(TextManager.GetStr("Waiting For %s", " "), gUIStyle);
				GUILayout.Space(5f);
				GUI.color = Color.yellow;
				GUILayout.Label(userName, gUIStyle);
				GUILayout.FlexibleSpace();
				GUILayout.EndHorizontal();
				GUILayout.EndArea();
				GUI.color = Color.green;
				GUI.Label(rectAccSubject, " " + TextManager.GetStr("to accept your offer."), gUIStyle);
				GUI.color = Color.white;
			}
			else if (bUserReady)
			{
				GUIStyle gUIStyle2 = new GUIStyle(leftLabel);
				GUIStyle style2 = GUI.skin.GetStyle("cacubut");
				gUIStyle2.font = style2.font;
				GUI.color = Color.yellow;
				GUI.Label(rectAccName, userName, gUIStyle2);
				GUI.color = Color.green;
				GUI.Label(rectAccSubject, TextManager.GetStr("WOULD LIKE YOU TO ACCEPT THIS TRADE."), gUIStyle2);
				GUI.color = Color.white;
			}
			GUI.EndGroup();
			GUI.skin = skin;
			GUI.color = Color.white;
		}
	}

	public void Scroll(float fVal)
	{
		fVal = Mathf.Clamp(fVal, -30f, 30f);
		scrollpos.y -= fVal;
	}

	public void CancelSubmit()
	{
		bUserReady = false;
		bownReady = false;
	}
}

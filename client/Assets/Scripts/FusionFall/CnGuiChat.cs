using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class CnGuiChat : MonoBehaviour
{
	public enum eChatType
	{
		Normal,
		SystemMessage,
		Buddy,
		Group,
		NPC,
		Receive,
		Damage,
		Attack,
		Max
	}

	private class ChatItem
	{
		public string ChatText;

		public int Height;

		public int Offset;

		public int iChatType;

		public ChatItem(string mChatText, int mHeight, int mOffset, int ChatType)
		{
			ChatText = mChatText;
			Height = mHeight;
			Offset = mOffset;
			iChatType = ChatType;
		}
	}

	public enum Tab
	{
		eAll,
		eGroup,
		eBuddy,
		Max
	}

	public int iMaxChatList = 50;

	public int iMaxHistoryList = 20;

	public GUISkin pMenuSkin;

	public GUISkin popSkin;

	public Texture PressEnter;

	public Texture2D scrollbarBackGround;

	public Texture2D scrollbarThumb;

	public Texture2D scrollbarUpArrow;

	public Texture2D scrollbarDownArrow;

	public bool bViewCharLoc;

	private bool bBuddyBoxIn;

	private float fSlideMenu;

	private static CnGuiChat ms_Chat;

	private cnGUINanocom nanoCom;

	private cnNanoWheel nanoWheel;

	private cnQuickSlot QSlot;

	public Rect[] TabRect = new Rect[3]
	{
		new Rect(35f, 5f, 40f, 25f),
		new Rect(97f, 5f, 70f, 25f),
		new Rect(194f, 5f, 70f, 25f)
	};

	public string[] TabName = new string[3] { "ALL", "GROUP", "FRIEND" };

	private bool[] bTabEnable = new bool[3];

	private int SelectTab;

	public int m_iBuddyWarpCoolTime;

	public string ChatString;

	private SlangChecker schecker;

	public bool bChatEnable;

	private Vector2 scrollpos;

	private Vector2 scrollpos2;

	private int iCurHistory;

	private ArrayList AllChatStrings = new ArrayList();

	private ArrayList GroupChatStrings = new ArrayList();

	private ArrayList AllBuudyChatStrings = new ArrayList();

	private ArrayList BuddyChatStrings;

	private ArrayList BlankChatStrings = new ArrayList();

	public Dictionary<long, ArrayList> m_sBuddyChatStrings = new Dictionary<long, ArrayList>();

	private ArrayList CurChatStrings;

	private ArrayList ChatHistory = new ArrayList();

	public Rect MessageRect;

	public Rect WindowRect;

	public Rect BoxRect;

	public Rect send_butRect;

	public Rect menu_chat_butRect;

	public Rect BuddyRect;

	public Rect BuddyContentRect;

	public Rect Warp_butRect;

	public Rect Remove_butRect;

	public Rect Add_butRect;

	public Rect chat_listRect;

	public Rect chat_filerRect;

	public Rect chat_bar_editRect;

	public Rect EmoteBoxRect;

	public int m_iBuddyIndex;

	private cnBuddySystemManager pBuddyMngr;

	private cnGroupManager pGroupMngr;

	private MenuChatScript pMenuChat;

	public string SendFilter;

	public float fBuddyListHeight;

	private Transform myuser;

	private cnAvatarStatus myastatus;

	private cnOwnAvatarStatus myowstatus;

	private cnAvatarThirdPersonMove move;

	private Status mystatus;

	public int iSendIndex;

	private GUIStyle mTextStyle;

	public Texture2D alertIcon;

	public bool[] bAlert;

	private GUIStyle PopDeleteText;

	private GUIStyle PopCreateButton;

	private GUIStyle PopQuitButton;

	private GUIStyle PopTransparent3;

	private GUIStyle PopTransparent;

	private GUIStyle MenuBigFont14;

	private GUIStyle MenuWindow;

	private GUIStyle MenuBlueButton;

	private GUIStyle MenuChatTexts;

	private GUIStyle MenuBuddyWindow;

	private GUIStyle MenuRedButton2;

	private GUIStyle MenuBuddySelect;

	private GUIStyle MenuBuddyItem;

	public Texture texDelBG;

	public Texture texDelWin;

	public string strFirstName;

	public bool bAddPressed;

	public string Last;

	public string First;

	public Texture texFreeChat;

	public Rect iFreeChat;

	private float fWarpTimer;

	private bool bWarpEnable;

	private bool bToggleViewCollision;

	public CnGuiChat()
	{
		ref Rect messageRect = ref MessageRect;
		messageRect = new Rect(0f, 0f, 280f, 120f);
		MessageRect = MessageRect;
		ref Rect windowRect = ref WindowRect;
		windowRect = new Rect(0f, 0f, 300f, 150f);
		WindowRect = WindowRect;
		ref Rect boxRect = ref BoxRect;
		boxRect = new Rect(0f, 12f, 300f, 138f);
		BoxRect = BoxRect;
		ref Rect reference = ref send_butRect;
		reference = new Rect(235f, 122f, 60f, 25f);
		send_butRect = send_butRect;
		ref Rect reference2 = ref menu_chat_butRect;
		reference2 = new Rect(0f, 0f, 124f, 32f);
		menu_chat_butRect = menu_chat_butRect;
		ref Rect buddyRect = ref BuddyRect;
		buddyRect = new Rect(0f, 15f, 293f, 135f);
		BuddyRect = BuddyRect;
		ref Rect buddyContentRect = ref BuddyContentRect;
		buddyContentRect = new Rect(-1f, 32f, 290f, 91f);
		BuddyContentRect = BuddyContentRect;
		ref Rect warp_butRect = ref Warp_butRect;
		warp_butRect = new Rect(115f, 127f, 80f, 20f);
		Warp_butRect = Warp_butRect;
		ref Rect remove_butRect = ref Remove_butRect;
		remove_butRect = new Rect(30f, 127f, 80f, 20f);
		Remove_butRect = Remove_butRect;
		ref Rect add_butRect = ref Add_butRect;
		add_butRect = new Rect(200f, 127f, 80f, 20f);
		Add_butRect = Add_butRect;
		ref Rect reference3 = ref chat_listRect;
		reference3 = new Rect(5f, 20f, 288f, 100f);
		chat_listRect = chat_listRect;
		ref Rect reference4 = ref chat_filerRect;
		reference4 = new Rect(5f, 0f, 60f, 25f);
		chat_filerRect = chat_filerRect;
		ref Rect reference5 = ref chat_bar_editRect;
		reference5 = new Rect(5f, 122f, 240f, 25f);
		chat_bar_editRect = chat_bar_editRect;
		ref Rect emoteBoxRect = ref EmoteBoxRect;
		emoteBoxRect = new Rect(0f, 0f, 170f, 200f);
		EmoteBoxRect = EmoteBoxRect;
		fBuddyListHeight = 16f;
		bAlert = new bool[3];
	}

	private void Awake()
	{
		CurChatStrings = AllChatStrings;
		ms_Chat = this;
		mTextStyle = new GUIStyle(pMenuSkin.label);
		mTextStyle.fixedWidth = 0f;
		mTextStyle.margin.top = 0;
		mTextStyle.margin.bottom = 0;
		ref Rect reference = ref iFreeChat;
		reference = new Rect(0f, 0f, 15f, 15f);
	}

	private void Start()
	{
		pMenuSkin = (GUISkin)UnityEngine.Object.Instantiate((UnityEngine.Object)pMenuSkin);
		for (int i = 0; i < TabName.Length; i++)
		{
			TabName[i] = TextManager.GetStr(TabName[i]);
		}
		PopDeleteText = popSkin.GetStyle("DeleteText");
		PopCreateButton = popSkin.GetStyle("CreateButton");
		PopQuitButton = popSkin.GetStyle("QuitButton");
		PopTransparent3 = popSkin.GetStyle("Transparent3");
		PopTransparent = popSkin.GetStyle("Transparent");
		MenuBigFont14 = pMenuSkin.GetStyle("bigfont14");
		MenuWindow = pMenuSkin.GetStyle("window");
		MenuBlueButton = pMenuSkin.GetStyle("BlueButton");
		MenuChatTexts = pMenuSkin.GetStyle("chatTexts");
		MenuBuddyWindow = pMenuSkin.GetStyle("Buddy_Window");
		MenuRedButton2 = pMenuSkin.GetStyle("RedButton2");
		MenuBuddySelect = pMenuSkin.GetStyle("BuddySelect");
		MenuBuddyItem = pMenuSkin.GetStyle("BuddyItem");
		if (localized.chatWindowStyle == eChatWindowStyle.eLarge)
		{
			initLargeChatStyle();
		}
		else
		{
			MenuChatTexts = pMenuSkin.GetStyle("chatTexts");
		}
		GameObject manager = GlobalManager.GetManager(14);
		pBuddyMngr = manager.GetComponent(typeof(cnBuddySystemManager)) as cnBuddySystemManager;
		manager = GlobalManager.GetManager(13);
		pGroupMngr = manager.GetComponent(typeof(cnGroupManager)) as cnGroupManager;
		pMenuChat = GetComponent(typeof(MenuChatScript)) as MenuChatScript;
		nanoCom = GetComponent(typeof(cnGUINanocom)) as cnGUINanocom;
		nanoWheel = GetComponent(typeof(cnNanoWheel)) as cnNanoWheel;
		QSlot = GetComponent(typeof(cnQuickSlot)) as cnQuickSlot;
		GameObject gameObject = GameObject.FindGameObjectWithTag("GlobalManager");
		schecker = gameObject.GetComponent(typeof(SlangChecker)) as SlangChecker;
		fBuddyListHeight = 16f;
		ResetTab();
		pBuddyMngr.SetChatClass(this);
	}

	private void initLargeChatStyle()
	{
		EmoteBoxRect.width = 170f;
		EmoteBoxRect.height = 235f;
		WindowRect.y = (float)Screen.height - WindowRect.height;
		WindowRect.width = 460f;
		BoxRect.width = 440f;
		ref Rect reference = ref chat_listRect;
		reference = new Rect(0f, 13f, 440f, 120f);
		ref Rect reference2 = ref send_butRect;
		reference2 = new Rect(356f, 122f, 72f, 20f);
		ref Rect reference3 = ref chat_bar_editRect;
		reference3 = new Rect(78f, 122f, 288f, 20f);
		ref Rect messageRect = ref MessageRect;
		messageRect = new Rect(0f, 0f, 440f, 137f);
		scrollbarBackGround = pMenuSkin.verticalScrollbar.normal.background;
		scrollbarThumb = pMenuSkin.verticalScrollbarThumb.normal.background;
		scrollbarUpArrow = pMenuSkin.verticalScrollbarUpButton.normal.background;
		scrollbarDownArrow = pMenuSkin.verticalScrollbarDownButton.normal.background;
		Rect[] array = new Rect[3];
		ref Rect reference4 = ref array[0];
		Rect rect = new Rect(-30f, 0f, 135f, 14f);
		reference4 = rect;
		ref Rect reference5 = ref array[1];
		Rect rect2 = new Rect(230f, 0f, 135f, 14f);
		reference5 = rect2;
		ref Rect reference6 = ref array[2];
		Rect rect3 = new Rect(98f, 0f, 135f, 14f);
		reference6 = rect3;
		TabRect = array;
		MenuChatTexts = pMenuSkin.GetStyle("darkenedChatArea");
	}

	public void ResetTab()
	{
		SelectTab = 0;
		bTabEnable[0] = true;
		SendFilter = TabName[0];
		m_iBuddyIndex = -1;
	}

	private void SetAvatar(Transform tr)
	{
		myuser = tr;
		myastatus = myuser.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		move = myuser.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
		mystatus = myuser.GetComponent(typeof(Status)) as Status;
		myowstatus = myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		CurChatStrings = AllChatStrings;
		AllChatStrings.Clear();
		GroupChatStrings.Clear();
		BlankChatStrings.Clear();
		ChatHistory.Clear();
		iSendIndex = 0;
		m_iBuddyIndex = -1;
	}

	private void DoAddWindow(int WindowID)
	{
		GUI.skin = popSkin;
		Color color = new Color(0f, 0f, 0f, 0.75f);
		GUI.color = color;
		Rect position = new Rect(0f, 0f, Screen.width, Screen.height);
		GUI.DrawTexture(position, texDelBG);
		Color color2 = new Color(1f, 1f, 1f, 1f);
		GUI.color = color2;
		Rect position2 = new Rect(Screen.width / 2 - 263, Screen.height / 2 - 82, 526f, 164f);
		GUI.BeginGroup(position2, texDelWin);
		Rect position3 = new Rect(176f, 15f, 173f, 17f);
		GUI.Label(position3, TextManager.GetStr("ADD BUDDY"), PopTransparent3);
		Rect position4 = new Rect(118f, 36f, 288f, 17f);
		GUI.Label(position4, TextManager.GetStr("Please enter a character's full name to add buddy"), PopDeleteText);
		GUI.SetNextControlName("addname");
		Rect position5 = new Rect(75f, 73f, 378f, 24f);
		strFirstName = GUI.TextField(position5, strFirstName, 32, PopDeleteText);
		if (GUI.changed)
		{
			strFirstName = CoordUtil.StringSplit(strFirstName, '\n');
		}
		Rect position6 = new Rect(40f, 125f, 152f, 27f);
		if (GUI.Button(position6, TextManager.GetStr("CANCEL"), "cancel"))
		{
			SoundUtil.Playsound("No_Button");
			strFirstName = "";
			bAddPressed = false;
		}
		Rect position7 = new Rect(335f, 125f, 152f, 27f);
		if (GUI.Button(position7, TextManager.GetStr("ADD"), PopQuitButton))
		{
			SoundUtil.Playsound("Yes_Button");
			if (strFirstName.IndexOf(' ') >= 0)
			{
				Last = strFirstName.Substring(strFirstName.IndexOf(' ') + 1);
				First = strFirstName.Substring(0, strFirstName.IndexOf(' '));
				sP_CL2FE_REQ_PC_FIND_NAME_MAKE_BUDDY sP_CL2FE_REQ_PC_FIND_NAME_MAKE_BUDDY2 = default;
				sP_CL2FE_REQ_PC_FIND_NAME_MAKE_BUDDY2.szFirstName = First;
				sP_CL2FE_REQ_PC_FIND_NAME_MAKE_BUDDY2.szLastName = Last;
				char c = Last.ToCharArray()[0];
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_FIND_NAME_MAKE_BUDDY)), 318767246, sP_CL2FE_REQ_PC_FIND_NAME_MAKE_BUDDY2);
			}
			else
			{
				First = strFirstName;
				string str = TextManager.GetStr("You must enter a first name and a last name.");
				cnGUINanocom.SendMessageBox(gameObject, 0, str, 7, null, "", "");
			}
			strFirstName = "";
			bAddPressed = false;
		}
		GUI.EndGroup();
		GUI.FocusControl("addname");
		GUI.skin = pMenuSkin;
	}

	public void OnOwnGUI()
	{
		GUI.color = Color.white;
		if (!GameFrame.IsReadyForPlay())
		{
			return;
		}
		if (bAddPressed)
		{
			Rect clientRect = new Rect(0f, 0f, Screen.width, Screen.height);
			GUI.Window(99, clientRect, DoAddWindow, "", PopTransparent);
			GUI.BringWindowToFront(99);
		}
		if (localized.chatWindowStyle == eChatWindowStyle.eSmall)
		{
			if (cnSystemMessageManager.IsSysPopUp() || !(fSlideMenu <= 0f) || nanoCom.bNanoComMsg || bAddPressed)
			{
				GUI.enabled = false;
			}
			else
			{
				GUI.enabled = true;
			}
		}
		GUI.skin = pMenuSkin;
		GUI.depth = 9;
		Rect position = new Rect(400f, (float)Screen.height - WindowRect.height, 350f, 200f);
		if (localized.chatWindowStyle == eChatWindowStyle.eLarge)
		{
			position = new Rect(450f, (float)Screen.height - WindowRect.height, 350f, 200f);
		}
		if (localized.quickSlot == eQuickSlot.eQuick)
		{
			GUI.BeginGroup(position);
			QSlot.OnOwnGUI(SendFilter != TabName[2]);
			GUI.EndGroup();
		}
		if (bViewCharLoc && (bool)myuser)
		{
			string text = "";
			text = TextManager.GetStr("Pos: %s, %s, %s Speed: %s, JumpHeight: %s", myuser.position.x.ToString(), myuser.position.z.ToString(), myuser.position.y.ToString(), myastatus.CurAttrib.iRunSpeed.ToString(), myastatus.CurAttrib.iJumpHeight.ToString());
			Rect position2 = new Rect(Screen.width / 2 - 180, Screen.height - 20, 360f, 20f);
			GUI.Label(position2, text);
		}
		if (bChatEnable || fSlideMenu > 0f)
		{
			WindowRect.y = (float)Screen.height - WindowRect.height;
			if (localized.chatWindowStyle == eChatWindowStyle.eLarge)
			{
				pMenuSkin.verticalScrollbar.normal.background = scrollbarBackGround;
				pMenuSkin.verticalScrollbarThumb.normal.background = scrollbarThumb;
				pMenuSkin.verticalScrollbarUpButton.normal.background = scrollbarUpArrow;
				pMenuSkin.verticalScrollbarDownButton.normal.background = scrollbarDownArrow;
				DoLargeWindowChat(WindowRect, bEnable: true);
			}
			else
			{
				DoSmallWindowChat(WindowRect);
			}
			menu_chat_butRect.y = WindowRect.y - menu_chat_butRect.height;
			Rect emoteBoxRect = EmoteBoxRect;
			emoteBoxRect.y = WindowRect.y - emoteBoxRect.height;
			if (fSlideMenu > 0f)
			{
				float num = fSlideMenu * fSlideMenu;
				float num2 = ((!bChatEnable) ? Mathf.Sin((1f - num) * (float)Math.PI * 0.5f) : Mathf.Sin(num * (float)Math.PI * 0.5f));
				num2 *= num2;
				emoteBoxRect.x = (0f - num2) * emoteBoxRect.width;
			}
			pMenuChat.EmoteMenuPos = emoteBoxRect;
			pMenuChat.bGroup = pGroupMngr.m_iGroupSize > 1;
		}
		else
		{
			pMenuChat.bShow = false;
			MessageRect.y = (float)Screen.height - MessageRect.height;
			if (CurChatStrings != null)
			{
				if (localized.chatWindowStyle == eChatWindowStyle.eLarge)
				{
					pMenuSkin.verticalScrollbar.normal.background = null;
					pMenuSkin.verticalScrollbarThumb.normal.background = null;
					pMenuSkin.verticalScrollbarUpButton.normal.background = null;
					pMenuSkin.verticalScrollbarDownButton.normal.background = null;
					DoLargeWindowChat(WindowRect, bEnable: false);
				}
				else
				{
					DoWindowMessage(MessageRect);
				}
			}
		}
		if (localized.MacroChat == eMacroChat.eUse)
		{
			if (!bChatEnable && Input.GetKey(localized.MacroChatKey))
			{
				pMenuChat.bShow = true;
				WindowRect.y = (float)Screen.height - WindowRect.height;
				Rect emoteBoxRect2 = EmoteBoxRect;
				emoteBoxRect2.x = 0f;
				emoteBoxRect2.y = WindowRect.y - emoteBoxRect2.height;
				pMenuChat.EmoteMenuPos = emoteBoxRect2;
				pMenuChat.bGroup = pGroupMngr.m_iGroupSize > 1;
				pMenuChat.SetMacroChat(bFlag: true);
			}
			else
			{
				pMenuChat.bMacroChat = false;
			}
		}
		if (cnSystemMessageManager.IsSysPopUp() || bAddPressed)
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		GUI.enabled = true;
		GUI.color = Color.white;
		nanoCom.OnOwnGUI(GUI.enabled);
		GUI.enabled = true;
		GUI.color = Color.white;
		nanoWheel.OnOwnGUI();
		GUI.enabled = true;
		GUI.color = Color.white;
		pMenuChat.OnOwnGUI();
		if (bWarpEnable)
		{
			GUI.skin = pMenuSkin;
			Rect position3 = new Rect(0f, 0f, Screen.width, Screen.height);
			GUI.Label(position3, "WARP\n" + fWarpTimer.ToString("0"), GUI.skin.GetStyle("BigFont70"));
		}
	}

	private bool IsBlocked(int iTargetID)
	{
		for (int i = 0; i < 50; i++)
		{
			if (pBuddyMngr.m_sBuddyList[i].iID != 0 && iTargetID == pBuddyMngr.m_sBuddyList[i].iID)
			{
				return 0 != pBuddyMngr.m_sBuddyList[i].bBlocked;
			}
		}
		return false;
	}

	private bool IsBlocked(long iTargetID)
	{
		for (int i = 0; i < 50; i++)
		{
			if (pBuddyMngr.m_sBuddyList[i].iPCUID != 0L && iTargetID == pBuddyMngr.m_sBuddyList[i].iPCUID)
			{
				return 0 != pBuddyMngr.m_sBuddyList[i].bBlocked;
			}
		}
		return false;
	}

	public void ReceiveGroupMenuChat(sP_FE2CL_REP_SEND_ALL_GROUP_MENUCHAT_MESSAGE_SUCC rcv)
	{
		if (mystatus == null || IsBlocked(rcv.iSendPCID))
		{
			return;
		}
		for (int i = 0; i < pGroupMngr.m_iGroupSize; i++)
		{
			if (rcv.iSendPCID == pGroupMngr.m_sGroupInfo[i].iPC_ID)
			{
				string text = pGroupMngr.m_sGroupInfo[i].szFirstName + " " + pGroupMngr.m_sGroupInfo[i].szLastName;
				if (pGroupMngr.m_sGroupInfo[i].iNameCheck != 1)
				{
					text = TextManager.GetStr("Player") + " " + pBuddyMngr.m_sBuddyList[i].iPCUID;
				}
				AddChatString(3, text + ": " + rcv.szFreeChat);
				if (SendFilter != TabName[1])
				{
					bAlert[1] = true;
				}
				if (rcv.iSendPCID == mystatus.iID)
				{
					SoundUtil.Playsound("Outgoing_chat");
				}
				break;
			}
		}
	}

	public void ReceiveGroupChat(sP_FE2CL_REP_SEND_ALL_GROUP_FREECHAT_MESSAGE_SUCC rcv)
	{
		if (mystatus == null || mystatus.CheckSpecialState(64) || IsBlocked(rcv.iSendPCID))
		{
			return;
		}
		for (int i = 0; i < pGroupMngr.m_iGroupSize; i++)
		{
			if (rcv.iSendPCID == pGroupMngr.m_sGroupInfo[i].iPC_ID)
			{
				string text = pGroupMngr.m_sGroupInfo[i].szFirstName + " " + pGroupMngr.m_sGroupInfo[i].szLastName;
				if (pGroupMngr.m_sGroupInfo[i].iNameCheck != 1)
				{
					text = TextManager.GetStr("Player") + " " + pGroupMngr.m_sGroupInfo[i].iPCUID;
				}
				AddChatString(3, text + ": " + rcv.szFreeChat);
				if (SendFilter != TabName[1])
				{
					bAlert[1] = true;
				}
				if (rcv.iSendPCID == mystatus.iID)
				{
					SoundUtil.Playsound("Outgoing_chat");
				}
				break;
			}
		}
	}

	public void ReceiveGroupChatFail()
	{
		if (!(mystatus == null) && !mystatus.CheckSpecialState(64))
		{
		}
	}

	private int GetBuddySlotU(long iTargetUID)
	{
		GameObject manager = GlobalManager.GetManager(14);
		cnBuddySystemManager cnBuddySystemManager2 = manager.GetComponent(typeof(cnBuddySystemManager)) as cnBuddySystemManager;
		for (int i = 0; i < 50; i++)
		{
			if (cnBuddySystemManager2.m_sBuddyList[i].iPCUID != 0L && iTargetUID == cnBuddySystemManager2.m_sBuddyList[i].iPCUID)
			{
				return i;
			}
		}
		return -1;
	}

	public void ReceiveBuddyChat(sP_FE2CL_REP_SEND_BUDDY_FREECHAT_MESSAGE_SUCC rcv)
	{
		if (mystatus == null || mystatus.CheckSpecialState(64) || IsBlocked(rcv.iFromPCUID))
		{
			return;
		}
		if (rcv.iToPCUID == mystatus.iUniqueID)
		{
			for (int i = 0; i < 50; i++)
			{
				if (pBuddyMngr.m_sBuddyList[i].iPCUID == rcv.iFromPCUID && pBuddyMngr.m_sBuddyList[i].bBlocked == 0)
				{
					string text = pBuddyMngr.m_sBuddyList[i].szFirstName + " " + pBuddyMngr.m_sBuddyList[i].szLastName;
					if (pBuddyMngr.m_sBuddyList[i].iNameCheckFlag != 1)
					{
						text = TextManager.GetStr("Player") + " " + pBuddyMngr.m_sBuddyList[i].iPCUID;
					}
					BuddyChatStrings = m_sBuddyChatStrings[pBuddyMngr.m_sBuddyList[i].iPCUID];
					AddChatString(2, text + ": " + rcv.szFreeChat);
					if (SendFilter != TabName[2])
					{
						bAlert[2] = true;
					}
					SoundUtil.Playsound("Incoming_Tell");
					break;
				}
			}
		}
		else if (rcv.iFromPCUID == mystatus.iUniqueID)
		{
			BuddyChatStrings = m_sBuddyChatStrings[rcv.iToPCUID];
			AddChatString(2, myastatus.szFirstName + " " + myastatus.szLastName + ": " + rcv.szFreeChat);
			SoundUtil.Playsound("Outgoing_chat");
		}
	}

	public void ReceiveBuddyChatFail(sP_FE2CL_REP_SEND_BUDDY_FREECHAT_MESSAGE_FAIL rcv)
	{
		if (!(mystatus == null) && !mystatus.CheckSpecialState(64))
		{
		}
	}

	public void ReceiveBuddyMenuChat(sP_FE2CL_REP_SEND_BUDDY_MENUCHAT_MESSAGE_SUCC rcv)
	{
		if (mystatus == null || IsBlocked(rcv.iFromPCUID))
		{
			return;
		}
		if (rcv.iToPCUID == mystatus.iUniqueID)
		{
			for (int i = 0; i < 50; i++)
			{
				if (pBuddyMngr.m_sBuddyList[i].iPCUID == rcv.iFromPCUID && pBuddyMngr.m_sBuddyList[i].bBlocked == 0)
				{
					string text = pBuddyMngr.m_sBuddyList[i].szFirstName + " " + pBuddyMngr.m_sBuddyList[i].szLastName;
					if (pBuddyMngr.m_sBuddyList[i].iNameCheckFlag != 1)
					{
						text = TextManager.GetStr("Player") + " " + pBuddyMngr.m_sBuddyList[i].iPCUID;
					}
					BuddyChatStrings = m_sBuddyChatStrings[pBuddyMngr.m_sBuddyList[i].iPCUID];
					if (SendFilter != TabName[2])
					{
						bAlert[2] = true;
					}
					AddChatString(2, text + ": " + rcv.szFreeChat);
					SoundUtil.Playsound("Incoming_Tell");
					break;
				}
			}
		}
		else if (rcv.iFromPCUID == mystatus.iUniqueID)
		{
			BuddyChatStrings = m_sBuddyChatStrings[rcv.iToPCUID];
			AddChatString(2, myastatus.szFirstName + " " + myastatus.szLastName + ": " + rcv.szFreeChat);
			SoundUtil.Playsound("Outgoing_chat");
		}
	}

	public void ReceiveChat(sP_FE2CL_REP_SEND_FREECHAT_MESSAGE_SUCC chat)
	{
		Logger.Log("Receive Chat");
		if (mystatus == null || mystatus.CheckSpecialState(64))
		{
			return;
		}
		Transform transform = UserContainer.SearchPlayer(chat.iPC_ID);
		if (transform == null)
		{
			return;
		}
		cnAvatarStatus cnAvatarStatus2 = transform.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		if (chat.iPC_ID == mystatus.iID)
		{
			SoundUtil.Playsound("Outgoing_chat");
		}
		if (IsBlocked(chat.iPC_ID))
		{
			return;
		}
		AddChatString(0, cnAvatarStatus2.szFirstName + " " + cnAvatarStatus2.szLastName + ": " + chat.szFreeChat);
		PrintName printName = transform.GetComponent(typeof(PrintName)) as PrintName;
		printName.SetChatBubble(chat.szFreeChat, eChatbubbleType.FreeChat);
		if (chat.iEmoteCode > 0)
		{
			cnAvatarAnimation cnAvatarAnimation2 = transform.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
			if ((bool)cnAvatarAnimation2 && cnAvatarAnimation2.iVehicle == 0)
			{
				cnAvatarAnimation2.AvatarEmote(chat.iEmoteCode);
			}
		}
	}

	public void ReceiveChatFail(sP_FE2CL_REP_SEND_FREECHAT_MESSAGE_FAIL chat)
	{
		Logger.Log("Receive Chat");
		if (!(mystatus == null) && !mystatus.CheckSpecialState(64))
		{
		}
	}

	public void ReceiveMenuChat(sP_FE2CL_REP_SEND_MENUCHAT_MESSAGE_SUCC chat)
	{
		if (mystatus == null)
		{
			return;
		}
		Transform transform = UserContainer.SearchPlayer(chat.iPC_ID);
		if (transform == null)
		{
			return;
		}
		cnAvatarStatus cnAvatarStatus2 = transform.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		if (chat.iPC_ID == mystatus.iID)
		{
			SoundUtil.Playsound("Outgoing_chat");
		}
		if (IsBlocked(chat.iPC_ID))
		{
			return;
		}
		AddChatString(0, cnAvatarStatus2.szFirstName + " " + cnAvatarStatus2.szLastName + ": " + chat.szFreeChat);
		PrintName printName = transform.GetComponent(typeof(PrintName)) as PrintName;
		printName.SetChatBubble(chat.szFreeChat, eChatbubbleType.MenuChat);
		if (chat.iEmoteCode > 0)
		{
			cnAvatarAnimation cnAvatarAnimation2 = transform.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
			if ((bool)cnAvatarAnimation2 && cnAvatarAnimation2.iVehicle == 0)
			{
				cnAvatarAnimation2.AvatarEmote(chat.iEmoteCode);
			}
		}
	}

	public void ReceiveMOTD(sP_FE2CL_PC_MOTD_LOGIN login)
	{
		AddChatString(1, TextManager.GetStr("Gamemaster") + ": " + login.szSystemMsg);
	}

	public void ReceiveSystem(string str)
	{
		AddChatString(1, str);
	}

	public void ReceiveChannelInfo(csSocketData data)
	{
		sP_FE2CL_REP_CHANNEL_INFO structT = data.GetStructT<sP_FE2CL_REP_CHANNEL_INFO>(0);
		string text = TextManager.GetStr("current channel") + ": " + structT.iCurrChannelNum + "\n";
		for (int i = 0; i < structT.iChannelCnt; i++)
		{
			sChannelInfo structT2 = data.GetStructT<sChannelInfo>(Marshal.SizeOf(typeof(sP_FE2CL_REP_CHANNEL_INFO)) + Marshal.SizeOf(typeof(sChannelInfo)) * i);
			string text2 = structT2.iChannelNum + " " + TextManager.GetStr("channel cur user") + ": " + structT2.iCurrentUserCnt + "\n";
			text += text2;
		}
		AddChatString(1, text);
	}

	public void SetViewMenu(bool bChat)
	{
		bChatEnable = bChat;
		fSlideMenu = 1f;
		if ((bChatEnable || localized.chatWindowStyle == eChatWindowStyle.eLarge) && CurChatStrings != null && CurChatStrings.Count > 0)
		{
			ChatItem chatItem = (ChatItem)CurChatStrings[CurChatStrings.Count - 1];
			scrollpos.y = (float)(chatItem.Offset + chatItem.Height) - (chat_listRect.height - 20f);
			if (localized.chatWindowStyle == eChatWindowStyle.eLarge)
			{
				scrollpos.y += 22f;
			}
		}
	}

	public void ForceSetViewMenu(bool bChat)
	{
		bChatEnable = bChat;
		fSlideMenu = 0f;
		if ((bool)pMenuChat)
		{
			pMenuChat.fSlideMenu = fSlideMenu;
			pMenuChat.bShow = bChatEnable;
		}
	}

	public static void AddEventString(int type, string str)
	{
		if (((type != 4 && type != 5) || cnOption.displayOption.bEventMessage1) && ((type != 6 && type != 7) || cnOption.displayOption.bEventMessage2))
		{
			ms_Chat.AddChatString(type, str);
		}
	}

	public void AddChatString(int iChatType, string str)
	{
		if (str.Length != 0)
		{
			if (iChatType == 2)
			{
				SoundUtil.Playsound("Incoming_Tell");
			}
			switch (iChatType)
			{
			case 1:
				AddList(AllChatStrings, iChatType, str);
				AddList(GroupChatStrings, iChatType, str);
				break;
			case 2:
				AddList(AllBuudyChatStrings, iChatType, str);
				AddList(BuddyChatStrings, iChatType, str);
				AddList(AllChatStrings, iChatType, "[" + TextManager.GetStr("Friend") + "] " + str);
				break;
			case 3:
				AddList(GroupChatStrings, iChatType, str);
				AddList(AllChatStrings, iChatType, "[" + TextManager.GetStr("Group") + "] " + str);
				break;
			case 0:
				AddList(AllChatStrings, iChatType, "[" + TextManager.GetStr("Local") + "] " + str);
				break;
			default:
				AddList(AllChatStrings, iChatType, str);
				break;
			}
			if (CurChatStrings != null && CurChatStrings.Count > 0)
			{
				ChatItem chatItem = (ChatItem)CurChatStrings[CurChatStrings.Count - 1];
				scrollpos.y += chatItem.Height + chatItem.Offset;
			}
		}
	}

	private void AddList(ArrayList stringtable, int iChatType, string str)
	{
		int num = 26;
		if (localized.chatWindowStyle == eChatWindowStyle.eLarge)
		{
			num = 44;
		}
		int mHeight = Mathf.FloorToInt(pMenuSkin.label.CalcHeight(new GUIContent(str), chat_listRect.width - (float)num));
		ChatItem value = new ChatItem(str, mHeight, 0, iChatType);
		stringtable.Add(value);
		int num2 = 0;
		if (stringtable.Count > iMaxChatList)
		{
			stringtable.RemoveAt(0);
		}
		for (int i = 0; i < stringtable.Count; i++)
		{
			ChatItem chatItem = (ChatItem)stringtable[i];
			chatItem.Offset = num2;
			num2 += chatItem.Height;
			if (localized.chatWindowStyle == eChatWindowStyle.eLarge)
			{
				num2 += 4;
			}
		}
	}

	private void DoWindowMessage(Rect wRect)
	{
		GUI.Label(wRect, "", MenuWindow);
		GUI.BeginGroup(wRect);
		GUI.Label(chat_filerRect, SendFilter, MenuBigFont14);
		Rect position = new Rect(0f, 20f, wRect.width, wRect.height - 20f - 25f);
		GUI.BeginGroup(position);
		int num = Mathf.Max(0, CurChatStrings.Count - 5);
		int num2 = Mathf.Min(5, CurChatStrings.Count);
		int num3 = 0;
		for (int num4 = num2 - 1; num4 >= 0; num4--)
		{
			Rect position2 = wRect;
			ChatItem chatItem = (ChatItem)CurChatStrings[num + num4];
			position2.height = chatItem.Height;
			position2.width -= 10f;
			position2.y = wRect.height - 50f + (float)num3 - (float)chatItem.Height;
			position2.x = 5f;
			num3 -= chatItem.Height;
			if (position2.y + (float)chatItem.Height < 0f)
			{
				break;
			}
			switch (chatItem.iChatType)
			{
			case 0:
				GUI.color = cnOption.arrayColor[cnOption.textOption.iGeneral];
				break;
			case 2:
				GUI.color = cnOption.arrayColor[cnOption.textOption.iBuddy];
				break;
			case 3:
				GUI.color = cnOption.arrayColor[cnOption.textOption.iGroup];
				break;
			case 7:
				GUI.color = Color.blue;
				break;
			case 6:
				GUI.color = Color.red;
				break;
			case 4:
				GUI.color = Color.white;
				break;
			case 5:
				GUI.color = (Color.red + Color.yellow) / 2f;
				break;
			default:
				GUI.color = Color.red;
				break;
			}
			GUI.Label(position2, chatItem.ChatText);
			GUI.color = Color.white;
		}
		GUI.EndGroup();
		Rect position3 = new Rect(5f, 100f, 260f, 17f);
		GUI.DrawTexture(position3, PressEnter);
		GUI.EndGroup();
	}

	private void RemoveBuddy()
	{
		cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_SET_BUDDY_BLOCK
		{
			iBuddyPCUID = pBuddyMngr.m_sBuddyList[iSendIndex].iPCUID,
			iBuddySlot = (sbyte)iSendIndex
		}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_SET_BUDDY_BLOCK)), iPackID: 318767162);
		cnEvent sendevent = new cnEvent(14, 31);
		cnEvent.SendEvent(sendevent);
		m_iBuddyIndex = -1;
	}

	private bool IsGroupMember(long iTarPCUID)
	{
		for (int i = 0; i < pGroupMngr.m_iGroupSize; i++)
		{
			if (iTarPCUID == (long)pGroupMngr.m_sGroupInfo[i].iPCUID)
			{
				cnEvent sendevent = new cnEvent(14, 30);
				cnEvent.SendEvent(sendevent);
				Logger.Log("Flag OnBuddyWarpToGroup !");
				return true;
			}
		}
		return false;
	}

	private void PreBuddyWarpFunc()
	{
		if (pGroupMngr.m_iGroupSize > 1 && !IsGroupMember(pBuddyMngr.m_sBuddyList[m_iBuddyIndex].iPCUID))
		{
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 220, "BuddyWarp", "", pBuddyMngr.m_sBuddyList[m_iBuddyIndex].szFirstName);
		}
		else
		{
			BuddyWarp();
		}
	}

	private void BuddyWarp()
	{
		Logger.Log("Send P_CL2FE_REQ_PC_BUDDY_WARP");
		cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_BUDDY_WARP
		{
			iBuddyPCUID = pBuddyMngr.m_sBuddyList[iSendIndex].iPCUID,
			iSlotNum = (sbyte)iSendIndex
		}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_BUDDY_WARP)), iPackID: 318767185);
		pBuddyMngr.m_iBuddyWarpCooltime = 60;
		pBuddyMngr.fCooltimeChk = Time.realtimeSinceStartup;
		cnSystemMessageManager.SetFocusOUt(focus: true);
		SoundUtil.Playsound("Buddy_Warp");
	}

	private void DoSmallWindowChat(Rect wRect)
	{
		if (fSlideMenu > 0f)
		{
			float num = fSlideMenu * fSlideMenu;
			float num2 = ((!bChatEnable) ? Mathf.Sin((1f - num) * (float)Math.PI * 0.5f) : Mathf.Sin(num * (float)Math.PI * 0.5f));
			num2 *= num2;
			wRect.y += num2 * wRect.height;
			wRect.height -= num2 * wRect.height;
		}
		GUI.BeginGroup(wRect);
		GUI.Box(BoxRect, "");
		GUI.changed = false;
		if (pGroupMngr.m_iGroupSize > 1)
		{
			for (int num3 = 2; num3 >= 0; num3--)
			{
				if (!bTabEnable[num3] && GUI.Toggle(TabRect[num3], bTabEnable[num3], TabName[num3]))
				{
					SelectTab = num3;
					SendFilter = TabName[num3];
					for (int i = 0; i < 3; i++)
					{
						bTabEnable[i] = false;
					}
					bTabEnable[num3] = true;
				}
				if (SelectTab != 2)
				{
					m_iBuddyIndex = -1;
					pBuddyMngr.ResetReFreshTime();
				}
			}
			if (GUI.Toggle(TabRect[SelectTab], bTabEnable[SelectTab], TabName[SelectTab]))
			{
				SendFilter = TabName[SelectTab];
				for (int j = 0; j < 3; j++)
				{
					bTabEnable[j] = false;
				}
				bTabEnable[SelectTab] = true;
			}
		}
		else
		{
			if (!bTabEnable[2] && GUI.Toggle(TabRect[1], bTabEnable[2], TabName[2]))
			{
				SelectTab = 2;
				SendFilter = TabName[2];
				for (int k = 0; k < 3; k++)
				{
					bTabEnable[k] = false;
				}
				bTabEnable[2] = true;
			}
			if (GUI.Toggle(TabRect[0], bTabEnable[0], TabName[0]))
			{
				SelectTab = 0;
				m_iBuddyIndex = -1;
				pBuddyMngr.ResetReFreshTime();
				SendFilter = TabName[0];
				for (int l = 0; l < 3; l++)
				{
					bTabEnable[l] = false;
				}
				bTabEnable[0] = true;
			}
			if (bTabEnable[2] && GUI.Toggle(TabRect[1], bTabEnable[2], TabName[2]))
			{
				SelectTab = 2;
				SendFilter = TabName[2];
				for (int m = 0; m < 3; m++)
				{
					bTabEnable[m] = false;
				}
				bTabEnable[2] = true;
			}
		}
		if (GUI.changed)
		{
			SoundUtil.Playsound("Tab_Click01");
			if (SendFilter == TabName[2])
			{
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_GET_BUDDY_STATE)), 318767164, default(sP_CL2FE_REQ_GET_BUDDY_STATE));
				cnFirstUseSysManager.CheckCondition(33);
			}
		}
		if (GUI.Button(send_butRect, " " + TextManager.GetStr("SEND"), MenuBlueButton))
		{
			SoundUtil.ButtonSound();
			Chat();
		}
		if (!bAddPressed)
		{
			GUI.BeginGroup(chat_bar_editRect);
			GUI.SetNextControlName("ChatString");
			Rect position = new Rect(0f, 0f, 1000f, 25f);
			float minWidth = 0f;
			float maxWidth = 0f;
			pMenuSkin.textField.CalcMinMaxWidth(new GUIContent(ChatString), out minWidth, out maxWidth);
			if (maxWidth > chat_bar_editRect.width)
			{
				position.x = chat_bar_editRect.width - maxWidth;
			}
			ChatString = GUI.TextField(position, ChatString, 127);
			if (cntutorialscript.bTutorial)
			{
				ChatString = "";
			}
			GUI.EndGroup();
			GUI.FocusControl("ChatString");
		}
		GUI.Box(chat_listRect, "", MenuChatTexts);
		Rect rect = chat_listRect;
		rect.x += 5f;
		rect.width -= 10f;
		rect.y += 5f;
		rect.height -= 10f;
		float num4 = 0f;
		if (CurChatStrings.Count > 0)
		{
			ChatItem chatItem = (ChatItem)CurChatStrings[CurChatStrings.Count - 1];
			num4 = chatItem.Offset + chatItem.Height;
		}
		Rect position2 = rect;
		Vector2 scrollPosition = scrollpos;
		Rect viewRect = new Rect(0f, 0f, rect.width - 16f, num4 + 16f);
		scrollpos = GUI.BeginScrollView(position2, scrollPosition, viewRect, alwaysShowHorizontal: false, alwaysShowVertical: false);
		int num5 = 0;
		for (num5 = 0; num5 < CurChatStrings.Count; num5++)
		{
			ChatItem chatItem2 = (ChatItem)CurChatStrings[num5];
			if ((float)(chatItem2.Offset + chatItem2.Height) > scrollpos.y)
			{
				break;
			}
		}
		for (; num5 < CurChatStrings.Count; num5++)
		{
			ChatItem chatItem3 = (ChatItem)CurChatStrings[num5];
			if ((float)chatItem3.Offset >= scrollpos.y + rect.height)
			{
				break;
			}
			switch (chatItem3.iChatType)
			{
			case 0:
				GUI.color = cnOption.arrayColor[cnOption.textOption.iGeneral];
				break;
			case 2:
				GUI.color = cnOption.arrayColor[cnOption.textOption.iBuddy];
				break;
			case 3:
				GUI.color = cnOption.arrayColor[cnOption.textOption.iGroup];
				break;
			case 7:
				GUI.color = Color.blue;
				break;
			case 6:
				GUI.color = Color.red;
				break;
			case 4:
				GUI.color = Color.white;
				break;
			case 5:
				GUI.color = (Color.red + Color.yellow) / 2f;
				break;
			default:
				GUI.color = Color.red;
				break;
			}
			Rect position3 = new Rect(0f, chatItem3.Offset, rect.width - 16f, chatItem3.Height);
			GUI.Label(position3, chatItem3.ChatText);
		}
		GUI.color = Color.white;
		GUI.EndScrollView();
		GUI.EndGroup();
		if (!(SendFilter == TabName[2]))
		{
			return;
		}
		Rect buddyRect = BuddyRect;
		buddyRect.x = wRect.width;
		buddyRect.height += buddyRect.y;
		buddyRect.y = wRect.y;
		if (localized.quickSlot == eQuickSlot.eQuick)
		{
			buddyRect.height -= 40f;
		}
		GUI.BeginGroup(buddyRect);
		GUI.Box(BuddyRect, " " + TextManager.GetStr("BUDDY LIST"), MenuBuddyWindow);
		GUI.Box(BuddyContentRect, "", MenuChatTexts);
		bool flag = GUI.enabled;
		if (m_iBuddyIndex < 0)
		{
			GUI.enabled = false;
		}
		if (GUI.Button(Remove_butRect, TextManager.GetStr("DELETE"), MenuRedButton2))
		{
			SoundUtil.ButtonSound();
			if (m_iBuddyIndex != -1)
			{
				if (pBuddyMngr.m_sBuddyList[iSendIndex].iNameCheckFlag == 0)
				{
					cnSystemMessageManager.SendSystemMessageBox(gameObject, 212, "RemoveBuddy", "", TextManager.GetStr("Player") + " " + pBuddyMngr.m_sBuddyList[iSendIndex].iPCUID);
				}
				else
				{
					cnSystemMessageManager.SendSystemMessageBox(gameObject, 212, "RemoveBuddy", "", pBuddyMngr.m_sBuddyList[iSendIndex].szFirstName);
				}
			}
		}
		GUI.enabled = flag;
		if ((m_iBuddyIndex >= 0 && pBuddyMngr.m_sBuddyList[iSendIndex].iPCState == 0) || m_iBuddyIndex < 0 || move.MoveTYPE != cnAvatarStatus.MoveType.None)
		{
			GUI.enabled = false;
		}
		if (GUI.Button(Warp_butRect, TextManager.GetStr("WARP"), MenuBlueButton))
		{
			SoundUtil.ButtonSound();
			if (m_iBuddyIndex != -1)
			{
				string text = ((pBuddyMngr.m_sBuddyList[iSendIndex].iNameCheckFlag != 0) ? (pBuddyMngr.m_sBuddyList[iSendIndex].szFirstName + " " + pBuddyMngr.m_sBuddyList[iSendIndex].szLastName) : (TextManager.GetStr("Player") + " " + pBuddyMngr.m_sBuddyList[iSendIndex].iPCUID));
				if (pBuddyMngr.m_iBuddyWarpCooltime > 0)
				{
					WarpFail(6);
				}
				else
				{
					cnSystemMessageManager.SendSystemMessageBox(gameObject, 213, "PreBuddyWarpFunc", "", text);
				}
			}
		}
		GUI.enabled = flag;
		if (GUI.Button(Add_butRect, TextManager.GetStr("ADD"), MenuBlueButton))
		{
			bAddPressed = true;
		}
		rect = BuddyContentRect;
		rect.x += 5f;
		rect.width -= 10f;
		rect.y += 5f;
		rect.height -= 10f;
		bBuddyBoxIn = false;
		if (rect.Contains(Event.current.mousePosition))
		{
			bBuddyBoxIn = true;
		}
		Rect position4 = rect;
		Vector2 scrollPosition2 = scrollpos2;
		Rect viewRect2 = new Rect(0f, 0f, rect.width - 16f, (float)pBuddyMngr.m_iBuddyListNum * fBuddyListHeight);
		scrollpos2 = GUI.BeginScrollView(position4, scrollPosition2, viewRect2);
		int n = 0;
		int num6 = 0;
		for (; n < 50; n++)
		{
			if (num6 >= pBuddyMngr.m_iBuddyListNum)
			{
				break;
			}
			sBuddyBaseInfo sBuddyBaseInfo2 = pBuddyMngr.m_sBuddyList[n];
			if (sBuddyBaseInfo2.iPCUID == 0L || sBuddyBaseInfo2.bBlocked != 0)
			{
				continue;
			}
			bool flag2 = false;
			if (sBuddyBaseInfo2.iPCState != 0)
			{
				GUI.color = Color.yellow;
			}
			else
			{
				GUI.color = Color.gray;
			}
			if (m_iBuddyIndex == num6)
			{
				iSendIndex = n;
				Rect position5 = new Rect(0f, fBuddyListHeight * (float)m_iBuddyIndex, rect.width, fBuddyListHeight - 0.5f);
				GUI.Label(position5, "", MenuBuddySelect);
				if (fBuddyListHeight * (float)m_iBuddyIndex >= scrollpos2.y && fBuddyListHeight * (float)m_iBuddyIndex + fBuddyListHeight <= scrollpos2.y + rect.height)
				{
					Rect position6 = new Rect(-20f, fBuddyListHeight * (float)m_iBuddyIndex, 38f, fBuddyListHeight - 0.5f);
					GUI.DrawTexture(position6, MenuBuddySelect.normal.background);
				}
				Color color = new Color(0.1f, 0.1f, 0.1f);
				GUI.color = color;
			}
			string text2 = "    ";
			if (sBuddyBaseInfo2.bFreeChat != 0)
			{
				Rect position7 = iFreeChat;
				position7.y = (float)num6 * fBuddyListHeight;
				if ((float)num6 * fBuddyListHeight >= scrollpos2.y && (float)num6 * fBuddyListHeight + position7.height <= scrollpos2.y + rect.height)
				{
					GUI.DrawTexture(position7, texFreeChat);
				}
			}
			if (sBuddyBaseInfo2.iNameCheckFlag != 1)
			{
				sBuddyBaseInfo2.szFirstName = "Player";
				sBuddyBaseInfo2.szLastName = sBuddyBaseInfo2.iPCUID.ToString();
			}
			Rect position8 = new Rect(0f, fBuddyListHeight * (float)num6, rect.width - 16f, fBuddyListHeight - 0.5f);
			flag2 = GUI.Button(position8, text2 + sBuddyBaseInfo2.szFirstName + " " + sBuddyBaseInfo2.szLastName, MenuBuddyItem);
			if (flag2)
			{
				Logger.Log("pcstate " + num6 + " " + sBuddyBaseInfo2.iPCState);
			}
			if (flag2)
			{
				m_iBuddyIndex = num6;
				iSendIndex = n;
			}
			num6++;
		}
		GUI.EndScrollView();
		GUI.color = Color.white;
		GUI.EndGroup();
	}

	private void DoLargeWindowChat(Rect wRect, bool bEnable)
	{
		if (localized.chatWindowStyle == eChatWindowStyle.eLarge)
		{
			if (pMenuChat.ShowMenuChat && !pMenuChat.AnimatingGUI)
			{
				pMenuChat.DoMenuChat();
			}
			else if (pMenuChat.ShowEmotes && !pMenuChat.AnimatingGUI)
			{
				pMenuChat.DoEmote();
			}
		}
		GUI.BeginGroup(wRect);
		GUI.changed = false;
		for (int num = 2; num >= 0; num--)
		{
			if (!bTabEnable[num])
			{
				if ((pMenuChat.ShowMenuChat || pMenuChat.ShowEmotes) && !pMenuChat.AnimatingGUI)
				{
					GUI.Label(TabRect[num], TabName[num], "largeChatTab2");
				}
				else
				{
					if (GUI.Toggle(TabRect[num], bTabEnable[num], TabName[num], "largeChatTab"))
					{
						bAlert[num] = false;
						SelectTab = num;
						SendFilter = TabName[num];
						for (int i = 0; i < 3; i++)
						{
							bTabEnable[i] = false;
						}
						bTabEnable[num] = true;
					}
					if (bAlert[num])
					{
						Rect position = new Rect(TabRect[num].x + TabRect[num].width - 35f, TabRect[num].y, 14f, 14f);
						GUI.DrawTexture(position, alertIcon);
					}
				}
			}
			if (SelectTab != 2)
			{
				m_iBuddyIndex = -1;
				pBuddyMngr.ResetReFreshTime();
			}
		}
		if (GUI.Toggle(TabRect[SelectTab], bTabEnable[SelectTab], TabName[SelectTab], "largeChatTab_sel"))
		{
			SendFilter = TabName[SelectTab];
			for (int j = 0; j < 3; j++)
			{
				bTabEnable[j] = false;
			}
			bTabEnable[SelectTab] = true;
		}
		if (bEnable)
		{
			GUI.Box(chat_listRect, "", MenuChatTexts);
		}
		else
		{
			GUI.enabled = false;
			GUI.Box(chat_listRect, "", MenuChatTexts);
			GUI.enabled = true;
		}
		if (GUI.changed)
		{
			SoundUtil.Playsound("Tab_Click01");
			if (SendFilter == TabName[2])
			{
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_GET_BUDDY_STATE)), 318767164, default(sP_CL2FE_REQ_GET_BUDDY_STATE));
				cnFirstUseSysManager.CheckCondition(33);
			}
		}
		Rect position2 = new Rect(-10f, 115f, 464f, 40f);
		GUI.Label(position2, "", "chatEntryArea");
		Rect position3 = new Rect(9f, 122f, 31f, 19f);
		if (GUI.Button(position3, "", "menuChatButton"))
		{
			cnFirstUseSysManager.CheckCondition(32);
			pMenuChat.SwapMenuChatEmotes(1);
			SoundUtil.ButtonSound();
			SoundUtil.Playsound("Click_WindowSlideOut");
		}
		Rect position4 = new Rect(44f, 122f, 31f, 19f);
		if (GUI.Button(position4, "", "emoteButton"))
		{
			cnFirstUseSysManager.CheckCondition(31);
			pMenuChat.SwapMenuChatEmotes(0);
			SoundUtil.ButtonSound();
			SoundUtil.Playsound("Click_WindowSlideOut");
		}
		if (GUI.Button(send_butRect, " " + TextManager.GetStr("SEND"), MenuBlueButton))
		{
			SoundUtil.ButtonSound();
			Chat();
		}
		ref Rect reference = ref chat_bar_editRect;
		reference = new Rect(78f, 122f, 288f, 20f);
		if (!bAddPressed)
		{
			GUI.BeginGroup(chat_bar_editRect);
			GUI.SetNextControlName("ChatString");
			Rect position5 = new Rect(0f, 0f, 1000f, 20f);
			float minWidth = 0f;
			float maxWidth = 0f;
			pMenuSkin.textField.CalcMinMaxWidth(new GUIContent(ChatString), out minWidth, out maxWidth);
			if (maxWidth > chat_bar_editRect.width)
			{
				position5.x = chat_bar_editRect.width - maxWidth;
			}
			if (bEnable)
			{
				ChatString = GUI.TextField(position5, ChatString, 127, "largeChatTextField");
				if (ChatString.Length > 0 && ChatString.IndexOf("\n") >= 0)
				{
					ChatString = ChatString.Substring(0, ChatString.Length - 1);
				}
				if (cntutorialscript.bTutorial)
				{
					ChatString = "";
				}
				GUI.FocusControl("ChatString");
			}
			else
			{
				GUI.Label(position5, "", "largeChatTextField");
				GUI.color = Color.gray;
				Rect position6 = new Rect(10f, 0f, position5.width, position5.height);
				GUI.Label(position6, "Press ENTER to access chat and menus.");
				GUI.color = Color.white;
			}
			GUI.EndGroup();
		}
		Rect rect = chat_listRect;
		rect.x += 16f;
		rect.width -= 28f;
		rect.y += 8f;
		rect.height -= 32f;
		float num2 = 0f;
		if (CurChatStrings.Count > 0)
		{
			ChatItem chatItem = (ChatItem)CurChatStrings[CurChatStrings.Count - 1];
			num2 = chatItem.Offset + chatItem.Height;
		}
		bool flag = false;
		if (SendFilter == TabName[2])
		{
			int num3 = 0;
			int k = 0;
			int num4 = 0;
			for (; k < 50; k++)
			{
				if (num4 >= pBuddyMngr.m_iBuddyListNum)
				{
					break;
				}
				sBuddyBaseInfo sBuddyBaseInfo2 = pBuddyMngr.m_sBuddyList[k];
				if (sBuddyBaseInfo2.iPCUID != 0L && sBuddyBaseInfo2.bBlocked == 0)
				{
					num3++;
				}
			}
			if (num3 < 1)
			{
				GUI.enabled = bEnable;
				Rect position7 = new Rect(35f, 40f, 344f, 47f);
				GUI.Label(position7, "Click on 1 player and select FRIEND INVITE from the menu, or select ADD FRIEND from you FRIEND LIST.", "chatNullBack");
				Rect position8 = new Rect(45f, 50f, 29f, 29f);
				GUI.Label(position8, "", "FriendIcon");
				GUI.enabled = true;
				flag = true;
			}
		}
		else if (SendFilter == TabName[1] && pGroupMngr.m_iGroupSize < 1)
		{
			GUI.enabled = bEnable;
			Rect position9 = new Rect(35f, 40f, 344f, 47f);
			GUI.Label(position9, "Click on a player and select GROUP INVITE from the menu.", "chatNullBack");
			Rect position10 = new Rect(45f, 50f, 29f, 29f);
			GUI.Label(position10, "", "GroupIcon");
			GUI.enabled = true;
			flag = true;
		}
		if (!flag)
		{
			Rect position11 = rect;
			Vector2 scrollPosition = scrollpos;
			Rect viewRect = new Rect(0f, 0f, rect.width - 16f, num2 + 5f);
			scrollpos = GUI.BeginScrollView(position11, scrollPosition, viewRect, alwaysShowHorizontal: false, alwaysShowVertical: false);
			int num5 = 0;
			for (num5 = 0; num5 < CurChatStrings.Count; num5++)
			{
				ChatItem chatItem2 = (ChatItem)CurChatStrings[num5];
				if ((float)(chatItem2.Offset + chatItem2.Height) > scrollpos.y)
				{
					break;
				}
			}
			for (; num5 < CurChatStrings.Count; num5++)
			{
				ChatItem chatItem3 = (ChatItem)CurChatStrings[num5];
				if ((float)chatItem3.Offset >= scrollpos.y + rect.height)
				{
					break;
				}
				switch (chatItem3.iChatType)
				{
				case 0:
					GUI.color = cnOption.arrayColor[cnOption.textOption.iGeneral];
					break;
				case 2:
					GUI.color = cnOption.arrayColor[cnOption.textOption.iBuddy];
					break;
				case 3:
					GUI.color = cnOption.arrayColor[cnOption.textOption.iGroup];
					break;
				case 7:
					GUI.color = Color.blue;
					break;
				case 6:
					GUI.color = Color.red;
					break;
				case 4:
					GUI.color = Color.white;
					break;
				case 5:
					GUI.color = (Color.red + Color.yellow) / 2f;
					break;
				default:
					GUI.color = Color.red;
					break;
				}
				Rect position12 = new Rect(0f, chatItem3.Offset, rect.width - 16f, chatItem3.Height);
				GUI.Label(position12, chatItem3.ChatText);
			}
			GUI.color = Color.white;
			GUI.EndScrollView();
		}
		GUI.EndGroup();
		if (!(SendFilter == TabName[2]))
		{
			return;
		}
		Rect buddyRect = BuddyRect;
		buddyRect.x = wRect.width;
		buddyRect.height += buddyRect.y;
		buddyRect.y = wRect.y;
		GUI.BeginGroup(buddyRect);
		GUI.Box(BuddyRect, " " + TextManager.GetStr("FRIEND LIST"), MenuBuddyWindow);
		GUI.Box(BuddyContentRect, "", MenuChatTexts);
		bool flag2 = GUI.enabled;
		if (m_iBuddyIndex < 0)
		{
			GUI.enabled = false;
		}
		if (GUI.Button(Remove_butRect, TextManager.GetStr("DELETE"), MenuRedButton2))
		{
			SoundUtil.ButtonSound();
			if (m_iBuddyIndex != -1)
			{
				if (pBuddyMngr.m_sBuddyList[iSendIndex].iNameCheckFlag == 0)
				{
					cnSystemMessageManager.SendSystemMessageBox(gameObject, 212, "RemoveBuddy", "", TextManager.GetStr("Player") + " " + pBuddyMngr.m_sBuddyList[iSendIndex].iPCUID);
				}
				else
				{
					cnSystemMessageManager.SendSystemMessageBox(gameObject, 212, "RemoveBuddy", "", pBuddyMngr.m_sBuddyList[iSendIndex].szFirstName);
				}
			}
		}
		GUI.enabled = flag2;
		if ((m_iBuddyIndex >= 0 && pBuddyMngr.m_sBuddyList[iSendIndex].iPCState == 0) || m_iBuddyIndex < 0 || move.MoveTYPE != cnAvatarStatus.MoveType.None)
		{
			GUI.enabled = false;
		}
		if (GUI.Button(Warp_butRect, TextManager.GetStr("WARP"), MenuBlueButton))
		{
			SoundUtil.ButtonSound();
			if (m_iBuddyIndex != -1)
			{
				string text = ((pBuddyMngr.m_sBuddyList[iSendIndex].iNameCheckFlag != 0) ? (pBuddyMngr.m_sBuddyList[iSendIndex].szFirstName + " " + pBuddyMngr.m_sBuddyList[iSendIndex].szLastName) : (TextManager.GetStr("Player") + " " + pBuddyMngr.m_sBuddyList[iSendIndex].iPCUID));
				if (pBuddyMngr.m_iBuddyWarpCooltime > 0)
				{
					WarpFail(6);
				}
				else
				{
					cnSystemMessageManager.SendSystemMessageBox(gameObject, 213, "PreBuddyWarpFunc", "", text);
				}
			}
		}
		GUI.enabled = flag2;
		if (GUI.Button(Add_butRect, TextManager.GetStr("ADD"), MenuBlueButton))
		{
			bAddPressed = true;
		}
		rect = BuddyContentRect;
		rect.x += 5f;
		rect.width -= 10f;
		rect.y += 5f;
		rect.height -= 10f;
		bBuddyBoxIn = false;
		if (rect.Contains(Event.current.mousePosition))
		{
			bBuddyBoxIn = true;
		}
		Rect position13 = rect;
		Vector2 scrollPosition2 = scrollpos2;
		Rect viewRect2 = new Rect(0f, 0f, rect.width - 16f, (float)pBuddyMngr.m_iBuddyListNum * fBuddyListHeight);
		scrollpos2 = GUI.BeginScrollView(position13, scrollPosition2, viewRect2);
		int l = 0;
		int num6 = 0;
		for (; l < 50; l++)
		{
			if (num6 >= pBuddyMngr.m_iBuddyListNum)
			{
				break;
			}
			sBuddyBaseInfo sBuddyBaseInfo3 = pBuddyMngr.m_sBuddyList[l];
			if (sBuddyBaseInfo3.iPCUID == 0L || sBuddyBaseInfo3.bBlocked != 0)
			{
				continue;
			}
			bool flag3 = false;
			if (sBuddyBaseInfo3.iPCState != 0)
			{
				GUI.color = Color.yellow;
			}
			else
			{
				GUI.color = Color.gray;
			}
			if (m_iBuddyIndex == num6)
			{
				iSendIndex = l;
				Rect position14 = new Rect(0f, fBuddyListHeight * (float)m_iBuddyIndex, rect.width, fBuddyListHeight - 0.5f);
				GUI.Label(position14, "", MenuBuddySelect);
				if (fBuddyListHeight * (float)m_iBuddyIndex >= scrollpos2.y && fBuddyListHeight * (float)m_iBuddyIndex + fBuddyListHeight <= scrollpos2.y + rect.height)
				{
					Rect position15 = new Rect(-20f, fBuddyListHeight * (float)m_iBuddyIndex, 38f, fBuddyListHeight - 0.5f);
					GUI.DrawTexture(position15, MenuBuddySelect.normal.background);
				}
				Color color = new Color(0.1f, 0.1f, 0.1f);
				GUI.color = color;
			}
			string text2 = "    ";
			if (sBuddyBaseInfo3.bFreeChat != 0)
			{
				Rect position16 = iFreeChat;
				position16.y = (float)num6 * fBuddyListHeight;
				if ((float)num6 * fBuddyListHeight >= scrollpos2.y && (float)num6 * fBuddyListHeight + position16.height <= scrollpos2.y + rect.height)
				{
					GUI.DrawTexture(position16, texFreeChat);
				}
			}
			if (sBuddyBaseInfo3.iNameCheckFlag != 1)
			{
				sBuddyBaseInfo3.szFirstName = "Player";
				sBuddyBaseInfo3.szLastName = sBuddyBaseInfo3.iPCUID.ToString();
			}
			Rect position17 = new Rect(0f, fBuddyListHeight * (float)num6, rect.width - 16f, fBuddyListHeight - 0.5f);
			flag3 = GUI.Button(position17, text2 + sBuddyBaseInfo3.szFirstName + " " + sBuddyBaseInfo3.szLastName, MenuBuddyItem);
			if (flag3)
			{
				Logger.Log("pcstate " + num6 + " " + sBuddyBaseInfo3.iPCState);
			}
			if (flag3)
			{
				m_iBuddyIndex = num6;
				iSendIndex = l;
			}
			num6++;
		}
		GUI.EndScrollView();
		GUI.color = Color.white;
		GUI.EndGroup();
	}

	private void MenuChat(cnEvent myevent)
	{
		string szFreeChat = (string)myevent[0];
		int iEmoteCode = (int)myevent[1];
		if (SendFilter == TabName[0])
		{
			cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_SEND_MENUCHAT_MESSAGE
			{
				szFreeChat = szFreeChat,
				iEmoteCode = iEmoteCode
			}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_SEND_MENUCHAT_MESSAGE)), iPackID: 318767112);
		}
		else if (SendFilter == TabName[2] && m_iBuddyIndex != -1)
		{
			cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_SEND_BUDDY_MENUCHAT_MESSAGE
			{
				szFreeChat = szFreeChat,
				iBuddyPCUID = pBuddyMngr.m_sBuddyList[iSendIndex].iPCUID,
				iBuddySlot = (sbyte)iSendIndex
			}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_SEND_BUDDY_MENUCHAT_MESSAGE)), iPackID: 318767160);
		}
		else if (SendFilter == TabName[1])
		{
			sP_CL2FE_REQ_SEND_ALL_GROUP_MENUCHAT_MESSAGE sP_CL2FE_REQ_SEND_ALL_GROUP_MENUCHAT_MESSAGE2 = new sP_CL2FE_REQ_SEND_ALL_GROUP_MENUCHAT_MESSAGE
			{
				szFreeChat = szFreeChat
			};
			Logger.Log("send Group chat");
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_SEND_ALL_GROUP_MENUCHAT_MESSAGE)), 318767206, sP_CL2FE_REQ_SEND_ALL_GROUP_MENUCHAT_MESSAGE2);
		}
		if (localized.ChatModify != eChatModify.eModifyType1 && (bool)transform.parent)
		{
			transform.parent.SendMessage("ShowNanoMenu", false);
		}
	}

	private void EmoteChat(int iEmote)
	{
		sP_CL2FE_REQ_PC_AVATAR_EMOTES_CHAT sP_CL2FE_REQ_PC_AVATAR_EMOTES_CHAT2 = new sP_CL2FE_REQ_PC_AVATAR_EMOTES_CHAT
		{
			iEmoteCode = iEmote
		};
		GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
		Status status = gameObject.GetComponent(typeof(Status)) as Status;
		sP_CL2FE_REQ_PC_AVATAR_EMOTES_CHAT2.iID_From = status.iID;
		cnAvatarAnimation cnAvatarAnimation2 = gameObject.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
		if (cnAvatarAnimation2.iVehicle == 0)
		{
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_AVATAR_EMOTES_CHAT)), 318767184, sP_CL2FE_REQ_PC_AVATAR_EMOTES_CHAT2);
		}
		else
		{
			SoundUtil.Playsound("Action_Failure01");
		}
		if (localized.ChatModify != eChatModify.eModifyType1 && (bool)transform.parent)
		{
			transform.parent.SendMessage("ShowNanoMenu", false);
		}
	}

	private void LeaveGroup()
	{
		cnEvent cnEvent2 = new cnEvent(13, 17);
		cnEvent.SendEvent(cnEvent2);
		int num = (int)cnEvent2[0];
		if (num > 0)
		{
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 214, "LeaveGroup_OK", "", (string[])null);
		}
	}

	private int GetXCom()
	{
		bool flag = false;
		float num = 0f;
		float num2 = 0f;
		int result = 0;
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent2[0] = TableContainer.TableObject.XComTable;
		cnEvent.SendEvent(cnEvent2);
		XComTableScript xComTableScript = (XComTableScript)cnEvent2[0];
		cnOwnAvatarStatus cnOwnAvatarStatus2 = myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		for (int i = 1; i < xComTableScript.m_pXComData.Length; i++)
		{
			XComElement xComElement = xComTableScript.m_pXComData[i];
			Vector3 kVec = default;
			if (xComElement.m_iXpos == 0)
			{
				continue;
			}
			CoordUtil.ServerToClient(ref xComElement.m_iXpos, ref xComElement.m_iYpos, ref xComElement.m_iZpos, ref kVec);
			if (cnOwnAvatarStatus2.bInsMap)
			{
				if (xComElement.m_iZone == 0 || xComElement.m_iZone != cnOwnAvatarStatus2.iInsMapNum)
				{
					continue;
				}
			}
			else if (xComElement.m_iZone != 0)
			{
				continue;
			}
			if (flag)
			{
				num = (kVec - myuser.position).magnitude;
				if (num < num2)
				{
					result = i;
					num2 = num;
				}
			}
			else
			{
				result = i;
				num = (kVec - myuser.position).magnitude;
				num2 = num;
				flag = true;
			}
		}
		return result;
	}

	private void OnVehicle()
	{
		Transform player = UserContainer.GetPlayer();
		cnAvatarAnimation cnAvatarAnimation2 = player.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
		cnAvatarThirdPersonMove cnAvatarThirdPersonMove2 = player.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
		cnOwnAvatarStatus cnOwnAvatarStatus2 = player.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		bool flag = GameCondition.IsEventCondition(eCondition.eC_Combat);
		if (cnOwnAvatarStatus2.bInsMap || flag || cnAvatarAnimation2.IsSpecialAnimation())
		{
			SoundUtil.Playsound("Action_Failure01");
			return;
		}
		cnSystemMessageManager.SetFocusOUt(focus: true);
		if (cnAvatarAnimation2.iVehicle > 0)
		{
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_VEHICLE_OFF)), 318767264, default(sP_CL2FE_REQ_PC_VEHICLE_OFF));
		}
		else if (!GameCondition.IsCoolTime(10))
		{
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_VEHICLE_ON)), 318767263, default(sP_CL2FE_REQ_PC_VEHICLE_ON));
		}
		else
		{
			cnSystemMessageManager.SetFocusOUt(focus: false);
		}
		transform.parent.SendMessage("ShowNanoMenu", false);
	}

	private void WarpAway()
	{
		if (localized.WarpAwayEp == eWarpAwayEp.eCancel)
		{
			if (myowstatus.bRingRace)
			{
				cnEvent cnEvent2 = new cnEvent(2, 0);
				cnEvent2[0] = 16;
				cnEvent.SendEvent(cnEvent2);
				cnEvent2 = new cnEvent(2, 4, 0);
				cnEvent2[0] = 16;
				cnEvent2[1] = cnRaceMode.Type.FailEcom;
				cnEvent2[2] = null;
				cnEvent.SendEvent(cnEvent2);
			}
			else
			{
				fWarpTimer = 20f;
				bWarpEnable = true;
				cnSystemMessageManager.SetFocusOUt(focus: true);
			}
		}
		else
		{
			fWarpTimer = 20f;
			bWarpEnable = true;
			cnSystemMessageManager.SetFocusOUt(focus: true);
		}
	}

	public static void ResetWarp()
	{
		ms_Chat.fWarpTimer = 0f;
		ms_Chat.bWarpEnable = false;
		cnSystemMessageManager.SetFocusOUt(focus: false);
	}

	private void SendWarpAway()
	{
		fWarpTimer = 0f;
		bWarpEnable = false;
		GameCondition.SetUpdateCoolTime(12);
		sP_CL2FE_REQ_PC_REGEN sP_CL2FE_REQ_PC_REGEN2 = new sP_CL2FE_REQ_PC_REGEN
		{
			iRegenType = 5,
			iIndex = GetXCom()
		};
		csSocketData csSocketData2 = new csSocketData();
		csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_REGEN)), 318767113);
		csSocketData2.SetStruct(sP_CL2FE_REQ_PC_REGEN2, 0);
		cnEvent cnEvent2 = new cnEvent(3, 2);
		cnEvent2[0] = csSocketData2;
		cnEvent.SendEvent(cnEvent2);
		cnAvatarThirdPersonMove cnAvatarThirdPersonMove2 = myuser.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
		cnAvatarThirdPersonMove2.bEnableSendPacket = false;
	}

	private void LeaveGroup_OK()
	{
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_GROUP_LEAVE)), 318767183, default(sP_CL2FE_REQ_PC_GROUP_LEAVE));
		for (int i = 0; i < 3; i++)
		{
			bTabEnable[i] = false;
		}
		bTabEnable[0] = true;
		SelectTab = 0;
	}

	private void Chat()
	{
		if (ChatString.Length == 0 || mystatus == null)
		{
			return;
		}
		if (!CheckCheatKey())
		{
			if (mystatus.CheckSpecialState(64))
			{
				cnGUINanocom.SendMessageBox(gameObject, 0, 136, 7, null, "", "");
				ChatString = "";
				return;
			}
			if (localized.local == eLocal.KOREA)
			{
				schecker.CheckStringIgnoreBlank(ref ChatString);
			}
			if (SendFilter == TabName[0])
			{
				cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_SEND_FREECHAT_MESSAGE
				{
					szFreeChat = ChatString
				}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_SEND_FREECHAT_MESSAGE)), iPackID: 318767111);
			}
			else if (SendFilter == TabName[2] && m_iBuddyIndex != -1)
			{
				cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_SEND_BUDDY_FREECHAT_MESSAGE
				{
					szFreeChat = ChatString,
					iBuddyPCUID = pBuddyMngr.m_sBuddyList[iSendIndex].iPCUID,
					iBuddySlot = (sbyte)iSendIndex
				}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_SEND_BUDDY_FREECHAT_MESSAGE)), iPackID: 318767159);
			}
			else if (SendFilter == TabName[1])
			{
				cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_SEND_ALL_GROUP_FREECHAT_MESSAGE
				{
					szFreeChat = ChatString
				}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_SEND_ALL_GROUP_FREECHAT_MESSAGE)), iPackID: 318767203);
			}
			Logger.Log("Send Chat : " + SendFilter + " : " + ChatString);
		}
		else if (localized.ChatModify == eChatModify.eModifyType1 && (bool)transform.parent)
		{
			transform.parent.SendMessage("ShowNanoMenu", false);
		}
		ChatHistory.Add(ChatString);
		if (ChatHistory.Count > iMaxHistoryList)
		{
			ChatHistory.RemoveAt(0);
		}
		iCurHistory = ChatHistory.Count;
		ChatString = "";
	}

	private void Update()
	{
		if (bAddPressed)
		{
			pMenuChat.bHold = true;
		}
		else
		{
			pMenuChat.bHold = false;
		}
		if (fWarpTimer > 0f && bWarpEnable)
		{
			fWarpTimer -= Time.deltaTime;
			if (fWarpTimer <= 0f)
			{
				SendWarpAway();
			}
		}
		if (!GameFrame.IsReadyForPlay())
		{
			return;
		}
		pMenuChat.bShow = bChatEnable;
		pMenuChat.fSlideMenu = fSlideMenu;
		if (SendFilter == TabName[0])
		{
			CurChatStrings = AllChatStrings;
		}
		else if (SendFilter == TabName[1])
		{
			CurChatStrings = GroupChatStrings;
			if (pGroupMngr.m_iGroupSize <= 1)
			{
				SendFilter = TabName[0];
				CurChatStrings = AllChatStrings;
			}
		}
		else if (SendFilter == TabName[2])
		{
			if (localized.ChatModify == eChatModify.eModifyType1)
			{
				CurChatStrings = AllBuudyChatStrings;
			}
			else if (m_iBuddyIndex != -1)
			{
				CurChatStrings = m_sBuddyChatStrings[pBuddyMngr.m_sBuddyList[iSendIndex].iPCUID];
			}
			else
			{
				CurChatStrings = BlankChatStrings;
			}
		}
		if (fSlideMenu > 0f)
		{
			fSlideMenu -= Time.deltaTime * 2f;
		}
		if (bChatEnable)
		{
			if (localized.ChatModify == eChatModify.eModifyType1 && ChatString.Length > 3)
			{
				if ((ChatString.IndexOf("wwww") == 0 || ChatString.IndexOf("WWWW") == 0 || ChatString.IndexOf("ssss") == 0 || ChatString.IndexOf("SSSS") == 0 || ChatString.IndexOf("aaaa") == 0 || ChatString.IndexOf("AAAA") == 0 || ChatString.IndexOf("dddd") == 0 || ChatString.IndexOf("DDDD") == 0) && (bool)transform.parent)
				{
					ChatString = "";
					transform.parent.SendMessage("ShowNanoMenu", false);
					return;
				}
				if ((ChatString.IndexOf("????") == 0 || ChatString.IndexOf("????") == 0 || ChatString.IndexOf("????") == 0 || ChatString.IndexOf("????") == 0) && (bool)transform.parent)
				{
					ChatString = "";
					transform.parent.SendMessage("ShowNanoMenu", false);
					return;
				}
			}
			if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Menu))
			{
				if (localized.ChatModify == eChatModify.eModifyType1)
				{
					if (ChatString.Length > 0)
					{
						Chat();
					}
					else if ((bool)transform.parent)
					{
						transform.parent.SendMessage("ShowNanoMenu", false);
					}
				}
				else
				{
					if (ChatString.Length > 0)
					{
						Chat();
					}
					if ((bool)transform.parent)
					{
						transform.parent.SendMessage("ShowNanoMenu", false);
					}
				}
			}
			if (Input.GetKeyDown("up"))
			{
				iCurHistory--;
				if (iCurHistory <= 0)
				{
					iCurHistory = 0;
				}
				if (iCurHistory < ChatHistory.Count)
				{
					ChatString = (string)ChatHistory[iCurHistory];
				}
			}
			else if (Input.GetKeyDown("down"))
			{
				iCurHistory++;
				if (iCurHistory >= ChatHistory.Count)
				{
					iCurHistory = ChatHistory.Count;
				}
				if (iCurHistory < ChatHistory.Count)
				{
					ChatString = (string)ChatHistory[iCurHistory];
				}
			}
		}
		else if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Menu) && !cntutorialscript.IsLock(cntutorialscript.eLock.Menu))
		{
			if ((bool)transform.parent)
			{
				transform.parent.SendMessage("ShowNanoMenu", true);
			}
			iCurHistory = ChatHistory.Count;
		}
		Scroll();
	}

	private bool CheckCheatKey()
	{
		Status status = myuser.GetComponent(typeof(Status)) as Status;
		cnOwnAvatarStatus cnOwnAvatarStatus2 = myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		if (cnOwnAvatarStatus2.iUserLevel <= 50)
		{
			string[] array = ChatString.Split(new char[1] { ' ' });
			string text = array[0];
			if (text != null)
			{
				text = string.IsInterned(text);
				if ((object)text == "/rule")
				{
					cnEvent cnEvent2 = new cnEvent(2, 0);
					cnEvent2[0] = 30;
					cnEvent.SendEvent(cnEvent2);
					cnEvent2 = new cnEvent(2, 3, 0);
					cnEvent2[0] = int.Parse(array[1]);
					cnEvent.SendEvent(cnEvent2);
					return true;
				}
				if ((object)text == "/motd")
				{
					sP_CL2FE_GM_REQ_PC_MOTD_REGISTER sP_CL2FE_GM_REQ_PC_MOTD_REGISTER2 = new sP_CL2FE_GM_REQ_PC_MOTD_REGISTER
					{
						iType = (sbyte)int.Parse(array[1])
					};
					string[] array2 = ChatString.Split(new char[1] { '-' });
					sP_CL2FE_GM_REQ_PC_MOTD_REGISTER2.szSystemMsg = array2[1];
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_PC_MOTD_REGISTER)), 318767218, sP_CL2FE_GM_REQ_PC_MOTD_REGISTER2);
					return true;
				}
				if ((object)text == "/announce" || (object)text == "/bcast")
				{
					sP_CL2FE_GM_REQ_PC_ANNOUNCE sP_CL2FE_GM_REQ_PC_ANNOUNCE2 = new sP_CL2FE_GM_REQ_PC_ANNOUNCE
					{
						iAreaType = (sbyte)int.Parse(array[1]),
						iAnnounceType = (sbyte)int.Parse(array[2]),
						iDuringTime = int.Parse(array[3])
					};
					string[] array3 = ChatString.Split(new char[1] { '-' });
					sP_CL2FE_GM_REQ_PC_ANNOUNCE2.szAnnounceMsg = array3[1];
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_PC_ANNOUNCE)), 318767215, sP_CL2FE_GM_REQ_PC_ANNOUNCE2);
					return true;
				}
				if ((object)text == "/nano_equip")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_NANO_EQUIP
					{
						iNanoID = (short)int.Parse(array[1]),
						iNanoSlotNum = (short)int.Parse(array[2])
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_NANO_EQUIP)), iPackID: 318767117);
					return true;
				}
				if ((object)text == "/nano_unequip")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_NANO_UNEQUIP
					{
						iNanoSlotNum = (short)int.Parse(array[1])
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_NANO_UNEQUIP)), iPackID: 318767118);
					return true;
				}
				if ((object)text == "/nano_active")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_NANO_ACTIVE
					{
						iNanoSlotNum = (short)int.Parse(array[1])
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_NANO_ACTIVE)), iPackID: 318767119);
					return true;
				}
				if ((object)text == "/speed")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_PC_SET_VALUE
					{
						iPC_ID = status.iID,
						iSetValueType = 6,
						iSetValue = int.Parse(array[1])
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_PC_SET_VALUE)), iPackID: 318767211);
					return true;
				}
				if ((object)text == "/jump")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_PC_SET_VALUE
					{
						iPC_ID = status.iID,
						iSetValueType = 7,
						iSetValue = int.Parse(array[1])
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_PC_SET_VALUE)), iPackID: 318767211);
					return true;
				}
				if ((object)text == "/warp")
				{
					int num = int.Parse(array[1]) * 512 + 256;
					int num2 = int.Parse(array[2]) * 512 + 256;
					Vector3 vector = new Vector3(num, 100f, num2);
					cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_GOTO
					{
						iToX = num * 100,
						iToY = num2 * 100,
						iToZ = 10000
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_GOTO)), iPackID: 318767124);
					cnAvatarThirdPersonMove cnAvatarThirdPersonMove2 = myuser.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
					cnAvatarThirdPersonMove2.bEnableSendPacket = false;
					return true;
				}
				if ((object)text == "/goto")
				{
					int num3 = int.Parse(array[1]) * 100;
					int num4 = int.Parse(array[2]) * 100;
					int num5 = ((array.Length < 4) ? 10000 : (int.Parse(array[3]) * 100));
					Vector3 vector2 = new Vector3(num3, num5, num4);
					cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_GOTO
					{
						iToX = num3,
						iToY = num4,
						iToZ = num5
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_GOTO)), iPackID: 318767124);
					cnAvatarThirdPersonMove cnAvatarThirdPersonMove3 = myuser.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
					cnAvatarThirdPersonMove3.bEnableSendPacket = false;
					return true;
				}
				if ((object)text == "/warptopc")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_WARP_TO_PC
					{
						iPC_ID = int.Parse(array[1])
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_WARP_TO_PC)), iPackID: 318767191);
					cnAvatarThirdPersonMove cnAvatarThirdPersonMove4 = myuser.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
					cnAvatarThirdPersonMove4.bEnableSendPacket = false;
					return true;
				}
				if ((object)text == "/itemN")
				{
					cnEvent cnEvent3 = new cnEvent(5, 15);
					cnEvent3[0] = 1;
					cnEvent3[1] = 0;
					cnEvent.SendEvent(cnEvent3);
					sP_CL2FE_REQ_PC_GIVE_ITEM sP_CL2FE_REQ_PC_GIVE_ITEM2 = new sP_CL2FE_REQ_PC_GIVE_ITEM
					{
						eIL = 1,
						iSlotNum = (int)cnEvent3[0],
						Item = 
						{
							iType = (short)int.Parse(array[1]),
							iID = (short)int.Parse(array[2]),
							iOpt = int.Parse(array[3])
						}
					};
					if (array.Length == 5)
					{
						sP_CL2FE_REQ_PC_GIVE_ITEM2.iTimeLeft = int.Parse(array[4]);
					}
					if (sP_CL2FE_REQ_PC_GIVE_ITEM2.Item.iID > 0 && sP_CL2FE_REQ_PC_GIVE_ITEM2.Item.iOpt > 0 && sP_CL2FE_REQ_PC_GIVE_ITEM2.iSlotNum != -1)
					{
						cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_GIVE_ITEM)), 318767130, sP_CL2FE_REQ_PC_GIVE_ITEM2);
					}
					return true;
				}
				if ((object)text == "/itemQ")
				{
					cnEvent cnEvent4 = new cnEvent(5, 15);
					cnEvent4[0] = 2;
					cnEvent4[1] = 0;
					cnEvent.SendEvent(cnEvent4);
					sP_CL2FE_REQ_PC_GIVE_ITEM sP_CL2FE_REQ_PC_GIVE_ITEM3 = new sP_CL2FE_REQ_PC_GIVE_ITEM
					{
						eIL = 2,
						iSlotNum = (int)cnEvent4[0],
						Item = 
						{
							iID = (short)int.Parse(array[1]),
							iOpt = int.Parse(array[2]),
							iType = 8
						}
					};
					if (sP_CL2FE_REQ_PC_GIVE_ITEM3.Item.iID > 0 && sP_CL2FE_REQ_PC_GIVE_ITEM3.Item.iOpt > 0 && sP_CL2FE_REQ_PC_GIVE_ITEM3.iSlotNum != -1)
					{
						cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_GIVE_ITEM)), 318767130, sP_CL2FE_REQ_PC_GIVE_ITEM3);
					}
					return true;
				}
				if ((object)text == "/nano")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_GIVE_NANO
					{
						iNanoID = (short)int.Parse(array[1])
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_GIVE_NANO)), iPackID: 318767172);
					return true;
				}
				if ((object)text == "/nanoArr")
				{
					int num6 = int.Parse(array[1]);
					if (num6 > mystatus.iLevel && num6 < 37)
					{
						GameFrame.bNanoUp = true;
						GameFrame.iMaxNano = num6;
						cnEvent sendevent = new cnEvent(2, 25);
						cnEvent.SendEvent(sendevent);
					}
					return true;
				}
				if ((object)text == "/summon")
				{
					sP_CL2FE_REQ_NPC_SUMMON sP_CL2FE_REQ_NPC_SUMMON2 = new sP_CL2FE_REQ_NPC_SUMMON
					{
						iNPCType = int.Parse(array[1])
					};
					if (array.Length >= 3)
					{
						sP_CL2FE_REQ_NPC_SUMMON2.iNPCCnt = (short)int.Parse(array[2]);
					}
					else
					{
						sP_CL2FE_REQ_NPC_SUMMON2.iNPCCnt = 1;
					}
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_NPC_SUMMON)), 318767173, sP_CL2FE_REQ_NPC_SUMMON2);
					return true;
				}
				if ((object)text == "/groupsummon")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_NPC_GROUP_SUMMON
					{
						iNPCGroupType = int.Parse(array[1])
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_NPC_GROUP_SUMMON)), iPackID: 318767190);
					return true;
				}
				if ((object)text == "/summonshiny")
				{
					if (myuser == null)
					{
						return true;
					}
					sP_CL2FE_REQ_SHINY_SUMMON sP_CL2FE_REQ_SHINY_SUMMON2 = new sP_CL2FE_REQ_SHINY_SUMMON
					{
						iShinyType = int.Parse(array[1])
					};
					Vector3 kVec = myuser.transform.position;
					CoordUtil.ClientToServer(ref sP_CL2FE_REQ_SHINY_SUMMON2.iX, ref sP_CL2FE_REQ_SHINY_SUMMON2.iY, ref sP_CL2FE_REQ_SHINY_SUMMON2.iZ, ref kVec);
					sP_CL2FE_REQ_SHINY_SUMMON2.iX += UnityEngine.Random.Range(200, 600);
					sP_CL2FE_REQ_SHINY_SUMMON2.iY += UnityEngine.Random.Range(200, 600);
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_SHINY_SUMMON)), 318767201, sP_CL2FE_REQ_SHINY_SUMMON2);
					return true;
				}
				if ((object)text == "/unsummon")
				{
					CnGuiMonster_info cnGuiMonster_info = GetComponent(typeof(CnGuiMonster_info)) as CnGuiMonster_info;
					if (cnGuiMonster_info == null)
					{
						return true;
					}
					if (cnGuiMonster_info.InfoAvatar == null)
					{
						return true;
					}
					Status status2 = cnGuiMonster_info.InfoAvatar.GetComponent(typeof(Status)) as Status;
					if (status2.iType != 3)
					{
						return true;
					}
					if (status2.iCurHP <= 0)
					{
						return true;
					}
					cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_NPC_UNSUMMON
					{
						iNPC_ID = status2.iID
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_NPC_UNSUMMON)), iPackID: 318767174);
					return true;
				}
				if ((object)text == "/nanoskill")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_GIVE_NANO_SKILL
					{
						iNanoID = (short)int.Parse(array[1]),
						iNanoSkillID = (short)int.Parse(array[2])
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_GIVE_NANO_SKILL)), iPackID: 318767176);
					return true;
				}
				if ((object)text == "/mission")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_MISSION_COMPLETE
					{
						iMissionNum = int.Parse(array[1])
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_MISSION_COMPLETE)), iPackID: 318767222);
					return true;
				}
				if ((object)text == "/task")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_TASK_COMPLETE
					{
						iTaskNum = int.Parse(array[1])
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TASK_COMPLETE)), iPackID: 318767223);
					return true;
				}
				if ((object)text == "/unstick_n")
				{
					sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT2 = new sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT
					{
						iPC_ID = status.iID,
						eTargetPCSearchBy = 1
					};
					if (array.Length == 4)
					{
						string szTargetPC_LastName = array[2] + " " + array[3];
						sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT2.szTargetPC_LastName = szTargetPC_LastName;
					}
					else
					{
						sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT2.szTargetPC_LastName = array[2];
					}
					sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT2.szTargetPC_FirstName = array[1];
					sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT2.eTeleportType = 4;
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT)), 318767213, sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT2);
					return true;
				}
				if ((object)text == "/unstick_i")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT
					{
						iPC_ID = status.iID,
						eTargetPCSearchBy = 0,
						iTargetPC_ID = int.Parse(array[1]),
						eTeleportType = 4
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT)), iPackID: 318767213);
					return true;
				}
				if ((object)text == "/unstick_ui")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT
					{
						iPC_ID = status.iID,
						eTargetPCSearchBy = 2,
						iTargetPC_UID = int.Parse(array[1]),
						eTeleportType = 4
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT)), iPackID: 318767213);
					return true;
				}
				if ((object)text == "/unstick")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT
					{
						iPC_ID = status.iID,
						eTargetPCSearchBy = 0,
						iTargetPC_ID = status.iID,
						eTeleportType = 4
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT)), iPackID: 318767213);
					return true;
				}
				if ((object)text == "/locate_i")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_PC_LOCATION
					{
						eTargetSearchBy = 0,
						iTargetPC_ID = int.Parse(array[1])
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_PC_LOCATION)), iPackID: 318767214);
					return true;
				}
				if ((object)text == "/locate_ui")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_PC_LOCATION
					{
						eTargetSearchBy = 2,
						iTargetPC_UID = int.Parse(array[1])
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_PC_LOCATION)), iPackID: 318767214);
					return true;
				}
				if ((object)text == "/locate_n")
				{
					sP_CL2FE_GM_REQ_PC_LOCATION sP_CL2FE_GM_REQ_PC_LOCATION2 = new sP_CL2FE_GM_REQ_PC_LOCATION
					{
						eTargetSearchBy = 1,
						szTargetPC_FirstName = array[1]
					};
					if (array.Length == 4)
					{
						string szTargetPC_LastName2 = array[2] + " " + array[3];
						sP_CL2FE_GM_REQ_PC_LOCATION2.szTargetPC_LastName = szTargetPC_LastName2;
					}
					else
					{
						sP_CL2FE_GM_REQ_PC_LOCATION2.szTargetPC_LastName = array[2];
					}
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_PC_LOCATION)), 318767214, sP_CL2FE_GM_REQ_PC_LOCATION2);
					return true;
				}
				if ((object)text == "/teleport2me_n")
				{
					sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT3 = new sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT
					{
						iPC_ID = status.iID,
						eTargetPCSearchBy = 1,
						szTargetPC_FirstName = array[1]
					};
					if (array.Length == 4)
					{
						string szTargetPC_LastName3 = array[2] + " " + array[3];
						sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT3.szTargetPC_LastName = szTargetPC_LastName3;
					}
					else
					{
						sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT3.szTargetPC_LastName = array[2];
					}
					sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT3.eTeleportType = 2;
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT)), 318767213, sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT3);
					return true;
				}
				if ((object)text == "/teleport2me_i")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT
					{
						iPC_ID = status.iID,
						eTargetPCSearchBy = 0,
						iTargetPC_ID = int.Parse(array[1]),
						eTeleportType = 2
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT)), iPackID: 318767213);
					return true;
				}
				if ((object)text == "/teleport2me_ui")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT
					{
						iPC_ID = status.iID,
						eTargetPCSearchBy = 2,
						iTargetPC_UID = int.Parse(array[1]),
						eTeleportType = 2
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT)), iPackID: 318767213);
					return true;
				}
				if ((object)text == "/teleportXYZ_i")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT
					{
						iPC_ID = status.iID,
						eTargetPCSearchBy = 0,
						iTargetPC_ID = int.Parse(array[1]),
						eTeleportType = 0,
						iToX = int.Parse(array[2]) * 100,
						iToY = int.Parse(array[3]) * 100,
						iToZ = int.Parse(array[4]) * 100
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT)), iPackID: 318767213);
					return true;
				}
				if ((object)text == "/teleportXYZ_ui")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT
					{
						iPC_ID = status.iID,
						eTargetPCSearchBy = 2,
						iTargetPC_UID = int.Parse(array[1]),
						eTeleportType = 0,
						iToX = int.Parse(array[2]) * 100,
						iToY = int.Parse(array[3]) * 100,
						iToZ = int.Parse(array[4]) * 100
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT)), iPackID: 318767213);
					return true;
				}
				if ((object)text == "/teleportXYZ_n")
				{
					sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT4 = new sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT
					{
						iPC_ID = status.iID,
						eTargetPCSearchBy = 1,
						eTeleportType = 0,
						iToX = int.Parse(array[1]) * 100,
						iToY = int.Parse(array[2]) * 100,
						iToZ = int.Parse(array[3]) * 100,
						szTargetPC_FirstName = array[4]
					};
					if (array.Length == 7)
					{
						string szTargetPC_LastName4 = array[5] + " " + array[6];
						sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT4.szTargetPC_LastName = szTargetPC_LastName4;
					}
					else
					{
						sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT4.szTargetPC_LastName = array[5];
					}
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT)), 318767213, sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT4);
					return true;
				}
				if ((object)text == "/teleportMapXYZ_i")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT
					{
						iPC_ID = status.iID,
						eTargetPCSearchBy = 0,
						iTargetPC_ID = int.Parse(array[1]),
						eTeleportType = 1,
						iToMap = int.Parse(array[2]),
						iToX = int.Parse(array[3]) * 100,
						iToY = int.Parse(array[4]) * 100,
						iToZ = int.Parse(array[5]) * 100
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT)), iPackID: 318767213);
					return true;
				}
				if ((object)text == "/teleportMapXYZ_n")
				{
					sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT5 = new sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT
					{
						iPC_ID = status.iID,
						eTargetPCSearchBy = 1,
						eTeleportType = 1,
						iToMap = int.Parse(array[1]),
						iToX = int.Parse(array[2]) * 100,
						iToY = int.Parse(array[3]) * 100,
						iToZ = int.Parse(array[4]) * 100,
						szTargetPC_FirstName = array[5]
					};
					if (array.Length == 8)
					{
						string szTargetPC_LastName5 = array[6] + " " + array[7];
						sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT5.szTargetPC_LastName = szTargetPC_LastName5;
					}
					else
					{
						sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT5.szTargetPC_LastName = array[6];
					}
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT)), 318767213, sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT5);
					return true;
				}
				if ((object)text == "/teleportMapXYZ_ui")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT
					{
						iPC_ID = status.iID,
						eTargetPCSearchBy = 2,
						iTargetPC_UID = int.Parse(array[1]),
						eTeleportType = 1,
						iToMap = int.Parse(array[2]),
						iToX = int.Parse(array[3]) * 100,
						iToY = int.Parse(array[4]) * 100,
						iToZ = int.Parse(array[5]) * 100
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT)), iPackID: 318767213);
					return true;
				}
				if ((object)text == "/teleport_i_i")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT
					{
						iPC_ID = status.iID,
						eTargetPCSearchBy = 0,
						eGoalPCSearchBy = 0,
						iTargetPC_ID = int.Parse(array[1]),
						iGoalPC_ID = int.Parse(array[2]),
						eTeleportType = 3
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT)), iPackID: 318767213);
					return true;
				}
				if ((object)text == "/teleport_ui_ui")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT
					{
						iPC_ID = status.iID,
						eTargetPCSearchBy = 2,
						eGoalPCSearchBy = 2,
						iTargetPC_UID = int.Parse(array[1]),
						iGoalPC_UID = int.Parse(array[2]),
						eTeleportType = 3
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT)), iPackID: 318767213);
					return true;
				}
				if ((object)text == "/teleport_i_n")
				{
					sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT6 = new sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT
					{
						iPC_ID = status.iID,
						eTargetPCSearchBy = 0,
						eGoalPCSearchBy = 1,
						iTargetPC_ID = int.Parse(array[1]),
						szGoalPC_FirstName = array[2]
					};
					if (array.Length == 5)
					{
						string szTargetPC_LastName6 = array[3] + " " + array[4];
						sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT6.szTargetPC_LastName = szTargetPC_LastName6;
					}
					else
					{
						sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT6.szTargetPC_LastName = array[3];
					}
					sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT6.eTeleportType = 3;
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT)), 318767213, sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT6);
					return true;
				}
				if ((object)text == "/teleport_n_n")
				{
					sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT7 = new sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT
					{
						iPC_ID = status.iID,
						eTargetPCSearchBy = 1,
						eGoalPCSearchBy = 1,
						eTeleportType = 3
					};
					string[] array4 = ChatString.Split(new char[1] { ';' });
					string[] array5 = array4[0].Split(new char[1] { ' ' });
					string[] array6 = array4[1].Split(new char[1] { ' ' });
					sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT7.szTargetPC_FirstName = array5[1];
					if (array5.Length == 4)
					{
						string szTargetPC_LastName7 = array5[2] + " " + array5[3];
						sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT7.szTargetPC_LastName = szTargetPC_LastName7;
					}
					else
					{
						sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT7.szTargetPC_LastName = array5[2];
					}
					sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT7.szGoalPC_FirstName = array6[0];
					if (array6.Length == 3)
					{
						string szGoalPC_LastName = array6[1] + " " + array6[2];
						sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT7.szGoalPC_LastName = szGoalPC_LastName;
					}
					else
					{
						sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT7.szGoalPC_LastName = array6[1];
					}
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT)), 318767213, sP_CL2FE_GM_REQ_TARGET_PC_TELEPORT7);
					return true;
				}
				if ((object)text == "/kick_i")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_KICK_PLAYER
					{
						iPC_ID = status.iID,
						eTargetSearchBy = 0,
						iTargetPC_ID = int.Parse(array[1])
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_KICK_PLAYER)), iPackID: 318767212);
					return true;
				}
				if ((object)text == "/kick_ui")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_KICK_PLAYER
					{
						iPC_ID = status.iID,
						eTargetSearchBy = 2,
						iTargetPC_UID = int.Parse(array[1])
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_KICK_PLAYER)), iPackID: 318767212);
					return true;
				}
				if ((object)text == "/kick_n")
				{
					sP_CL2FE_GM_REQ_KICK_PLAYER sP_CL2FE_GM_REQ_KICK_PLAYER2 = new sP_CL2FE_GM_REQ_KICK_PLAYER
					{
						iPC_ID = status.iID,
						eTargetSearchBy = 1,
						szTargetPC_FirstName = array[1]
					};
					if (array.Length == 4)
					{
						string szTargetPC_LastName8 = array[2] + " " + array[3];
						sP_CL2FE_GM_REQ_KICK_PLAYER2.szTargetPC_LastName = szTargetPC_LastName8;
					}
					else
					{
						sP_CL2FE_GM_REQ_KICK_PLAYER2.szTargetPC_LastName = array[2];
					}
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_KICK_PLAYER)), 318767212, sP_CL2FE_GM_REQ_KICK_PLAYER2);
					return true;
				}
				if ((object)text == "/invisible")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_PC_SPECIAL_STATE_SWITCH
					{
						iPC_ID = status.iID,
						iSpecialStateFlag = 2
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_PC_SPECIAL_STATE_SWITCH)), iPackID: 318767210);
					return true;
				}
				if ((object)text == "/invulnerable")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_PC_SPECIAL_STATE_SWITCH
					{
						iPC_ID = status.iID,
						iSpecialStateFlag = 4
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_PC_SPECIAL_STATE_SWITCH)), iPackID: 318767210);
					return true;
				}
				if ((object)text == "/health")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_PC_SET_VALUE
					{
						iPC_ID = status.iID,
						iSetValueType = 1,
						iSetValue = int.Parse(array[1])
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_PC_SET_VALUE)), iPackID: 318767211);
					return true;
				}
				if ((object)text == "/batteryW")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_PC_SET_VALUE
					{
						iPC_ID = status.iID,
						iSetValueType = 2,
						iSetValue = int.Parse(array[1])
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_PC_SET_VALUE)), iPackID: 318767211);
					return true;
				}
				if ((object)text == "/batteryN")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_PC_SET_VALUE
					{
						iPC_ID = status.iID,
						iSetValueType = 3,
						iSetValue = int.Parse(array[1])
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_PC_SET_VALUE)), iPackID: 318767211);
					return true;
				}
				if ((object)text == "/fusionmatter")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_PC_SET_VALUE
					{
						iPC_ID = status.iID,
						iSetValueType = 4,
						iSetValue = int.Parse(array[1])
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_PC_SET_VALUE)), iPackID: 318767211);
					return true;
				}
				if ((object)text == "/taros")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_PC_SET_VALUE
					{
						iPC_ID = status.iID,
						iSetValueType = 5,
						iSetValue = int.Parse(array[1])
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_PC_SET_VALUE)), iPackID: 318767211);
					return true;
				}
				if ((object)text == "/gmmarker")
				{
					sP_CL2FE_GM_REQ_PC_SPECIAL_STATE_SWITCH sP_CL2FE_GM_REQ_PC_SPECIAL_STATE_SWITCH2 = default;
					sP_CL2FE_GM_REQ_PC_SPECIAL_STATE_SWITCH2.iPC_ID = status.iID;
					sP_CL2FE_GM_REQ_PC_SPECIAL_STATE_SWITCH2.iSpecialStateFlag = 1;
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_PC_SPECIAL_STATE_SWITCH)), 318767210, sP_CL2FE_GM_REQ_PC_SPECIAL_STATE_SWITCH2);
					return true;
				}
				if ((object)text == "/equipitem")
				{
					cnEvent cnEvent5 = new cnEvent(5, 16, 11);
					cnEvent5[0] = int.Parse(array[1]);
					cnEvent.SendEvent(cnEvent5);
					if (cnEvent5[0] != null)
					{
						sP_CL2FE_REQ_ITEM_MOVE sP_CL2FE_REQ_ITEM_MOVE2 = (sP_CL2FE_REQ_ITEM_MOVE)cnEvent5[0];
						Logger.Log("Send EquipItem");
						cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_ITEM_MOVE)), 318767114, sP_CL2FE_REQ_ITEM_MOVE2);
					}
					return true;
				}
				if ((object)text == "/viewloc")
				{
					bViewCharLoc = !bViewCharLoc;
					return true;
				}
				if ((object)text == "/mute_i_on")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF
					{
						iONOFF = 1,
						eTargetSearchBy = 0,
						iTargetPC_ID = int.Parse(array[1]),
						iSpecialStateFlag = 64
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF)), iPackID: 318767234);
					return true;
				}
				if ((object)text == "/mute_i_off")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF
					{
						iONOFF = 0,
						eTargetSearchBy = 0,
						iTargetPC_ID = int.Parse(array[1]),
						iSpecialStateFlag = 64
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF)), iPackID: 318767234);
					return true;
				}
				if ((object)text == "/mute_ui_on")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF
					{
						iONOFF = 1,
						eTargetSearchBy = 2,
						iTargetPC_UID = int.Parse(array[1]),
						iSpecialStateFlag = 64
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF)), iPackID: 318767234);
					return true;
				}
				if ((object)text == "/mute_ui_off")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF
					{
						iONOFF = 0,
						eTargetSearchBy = 2,
						iTargetPC_UID = int.Parse(array[1]),
						iSpecialStateFlag = 64
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF)), iPackID: 318767234);
					return true;
				}
				if ((object)text == "/mute_n_on")
				{
					sP_CL2FE_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF sP_CL2FE_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF2 = new sP_CL2FE_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF
					{
						iONOFF = 1,
						iSpecialStateFlag = 64,
						eTargetSearchBy = 1,
						szTargetPC_FirstName = array[1]
					};
					if (array.Length == 4)
					{
						string szTargetPC_LastName9 = array[2] + " " + array[3];
						sP_CL2FE_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF2.szTargetPC_LastName = szTargetPC_LastName9;
					}
					else
					{
						sP_CL2FE_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF2.szTargetPC_LastName = array[2];
					}
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF)), 318767234, sP_CL2FE_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF2);
					return true;
				}
				if ((object)text == "/mute_n_off")
				{
					sP_CL2FE_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF sP_CL2FE_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF3 = new sP_CL2FE_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF
					{
						iONOFF = 0,
						iSpecialStateFlag = 64,
						eTargetSearchBy = 1,
						szTargetPC_FirstName = array[1]
					};
					if (array.Length == 4)
					{
						string szTargetPC_LastName10 = array[2] + " " + array[3];
						sP_CL2FE_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF3.szTargetPC_LastName = szTargetPC_LastName10;
					}
					else
					{
						sP_CL2FE_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF3.szTargetPC_LastName = array[2];
					}
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF)), 318767234, sP_CL2FE_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF3);
					return true;
				}
				if ((object)text == "/hideui")
				{
					cnEvent sendevent2 = new cnEvent(2, 3, 20);
					cnEvent.SendEvent(sendevent2);
					return true;
				}
				if ((object)text == "/viewcol")
				{
					bToggleViewCollision = !bToggleViewCollision;
					UnityEngine.Object[] array7 = UnityEngine.Object.FindObjectsOfTypeAll(typeof(Collider));
					UnityEngine.Object[] array8 = array7;
					int num7 = array8.Length;
					for (int i = 0; i < num7; i++)
					{
						Collider collider = (Collider)array8[i];
						if ((bool)((Component)collider).GetComponent<Renderer>())
						{
							((Component)collider).GetComponent<Renderer>().enabled = bToggleViewCollision;
							continue;
						}
						collider.gameObject.AddComponent<MeshRenderer>();
						((Component)collider).GetComponent<Renderer>().enabled = bToggleViewCollision;
					}
					return true;
				}
				if ((object)text == "/qinven")
				{
					OCSlotEntity[] array9 = null;
					cnEvent cnEvent6 = new cnEvent(5, 16, 1);
					cnEvent.SendEvent(cnEvent6, 2, 0);
					array9 = (OCSlotEntity[])cnEvent6[0];
					OCSlotEntity[] array10 = array9;
					int num8 = array10.Length;
					for (int j = 0; j < num8; j++)
					{
						OCSlotEntity oCSlotEntity = array10[j];
						if (oCSlotEntity != null && !oCSlotEntity.Empty)
						{
							Debug.Log("quest inv slot Num " + oCSlotEntity.Colum + " iID " + oCSlotEntity.Item.iItemTableID + " type " + oCSlotEntity.Item.iItemType + " opt " + oCSlotEntity.Item.iItemOpt);
						}
					}
					return true;
				}
				if ((object)text == "/chnum")
				{
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_CHANNEL_NUM)), 318767243, default(sP_CL2FE_REQ_PC_CHANNEL_NUM));
					return true;
				}
				if ((object)text == "/chinfo")
				{
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_CHANNEL_INFO)), 318767242, default(sP_CL2FE_REQ_CHANNEL_INFO));
					return true;
				}
				if ((object)text == "/chwarp")
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_WARP_CHANNEL
					{
						iChannelNum = int.Parse(array[1]),
						iWarpType = 0
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_WARP_CHANNEL)), iPackID: 318767244);
					return true;
				}
				if ((object)text == "/shwarp")
				{
					OnShardWarp(int.Parse(array[1]));
					return true;
				}
				if ((object)text == "/viewid")
				{
					NpcContainer.bViewMOBId = !NpcContainer.bViewMOBId;
					return true;
				}
				if ((object)text == "/cashmall")
				{
					cnEvent sendevent3 = new cnEvent(2, 0);
					cnEvent.SendEvent(sendevent3, 27);
					sendevent3 = new cnEvent(2, 3, 0);
					cnEvent.SendEvent(sendevent3);
					return true;
				}
				if ((object)text == "/Store")
				{
					cnEvent sendevent4 = new cnEvent(2, 0);
					cnEvent.SendEvent(sendevent4, 28);
					sendevent4 = new cnEvent(2, 3, 0);
					cnEvent.SendEvent(sendevent4, 0);
					return true;
				}
				if ((object)text == "/rateT")
				{
					sP_CL2FE_GM_REQ_REWARD_RATE sP_CL2FE_GM_REQ_REWARD_RATE2 = default;
					int iGetSet = 0;
					int num9 = 0;
					int num10 = 0;
					if (array.Length == 3)
					{
						iGetSet = 1;
						num9 = int.Parse(array[1]);
						num10 = int.Parse(array[2]);
						if (num9 < 0 && num9 > 4)
						{
							return true;
						}
						if (num10 < 0 && num9 > 1000)
						{
							return true;
						}
					}
					sP_CL2FE_GM_REQ_REWARD_RATE2.iRewardType = 0;
					sP_CL2FE_GM_REQ_REWARD_RATE2.iGetSet = iGetSet;
					sP_CL2FE_GM_REQ_REWARD_RATE2.iRewardRateIndex = num9;
					sP_CL2FE_GM_REQ_REWARD_RATE2.iSetRateValue = num10;
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_REWARD_RATE)), 318767267, sP_CL2FE_GM_REQ_REWARD_RATE2);
					return true;
				}
				if ((object)text == "/rateF")
				{
					sP_CL2FE_GM_REQ_REWARD_RATE sP_CL2FE_GM_REQ_REWARD_RATE3 = default;
					int iGetSet2 = 0;
					int num11 = 0;
					int num12 = 0;
					if (array.Length == 3)
					{
						iGetSet2 = 1;
						num11 = int.Parse(array[1]);
						num12 = int.Parse(array[2]);
						if (num11 < 0 && num11 > 4)
						{
							return true;
						}
						if (num12 < 0 && num11 > 1000)
						{
							return true;
						}
					}
					sP_CL2FE_GM_REQ_REWARD_RATE3.iRewardType = 1;
					sP_CL2FE_GM_REQ_REWARD_RATE3.iGetSet = iGetSet2;
					sP_CL2FE_GM_REQ_REWARD_RATE3.iRewardRateIndex = num11;
					sP_CL2FE_GM_REQ_REWARD_RATE3.iSetRateValue = num12;
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_GM_REQ_REWARD_RATE)), 318767267, sP_CL2FE_GM_REQ_REWARD_RATE3);
					return true;
				}
				if ((object)text == "/tasklog")
				{
					Debug.Log("/tasklog_begin");
					cnEvent cnEvent7 = new cnEvent(12, 0);
					cnEvent.SendEvent(cnEvent7);
					ArrayList arrayList = (ArrayList)cnEvent7[0];
					for (int k = 0; k < arrayList.Count; k++)
					{
						MissionElement me = ((cnMissionNode)arrayList[k]).GetMe();
						Debug.Log(k + " ActiveTaskID : " + me.m_iHTaskID);
					}
					Debug.Log("/tasklog_end");
					return true;
				}
				if ((object)text == "/shardwarp")
				{
					int num13 = int.Parse(array[1]);
					cnEvent cnEvent8 = new cnEvent(2, 4, 11);
					cnEvent8[0] = 1;
					cnEvent8[1] = (sbyte)num13;
					cnEvent.SendEvent(cnEvent8);
					cnEvent8 = new cnEvent(2, 4, 3);
					cnEvent8[0] = 26;
					cnEvent8[1] = num13;
					cnEvent.SendEvent(cnEvent8);
					cnEvent8 = new cnEvent(2, 4, 25);
					cnEvent8[0] = 5;
					cnEvent.SendEvent(cnEvent8);
					return true;
				}
			}
			if (status.CheckSpecialState(64))
			{
				return true;
			}
		}
		else
		{
			string[] array11 = ChatString.Split(new char[1] { ' ' });
			string text2 = array11[0];
			if (text2 != null)
			{
				text2 = string.IsInterned(text2);
				if ((object)text2 == "/chwarp" || (object)text2 == "/chnum" || (object)text2 == "/chinfo" || (object)text2 == "/qinven" || (object)text2 == "/emote" || (object)text2 == "/dance" || (object)text2 == "/motd" || (object)text2 == "/announce" || (object)text2 == "/bcast" || (object)text2 == "/nano_equip" || (object)text2 == "/nano_unequip" || (object)text2 == "nano_active" || (object)text2 == "/speed" || (object)text2 == "/jump" || (object)text2 == "/warp" || (object)text2 == "/goto" || (object)text2 == "/warptopc" || (object)text2 == "/itemN" || (object)text2 == "/itemQ" || (object)text2 == "/mapwarp" || (object)text2 == "/nano" || (object)text2 == "/nanoArr" || (object)text2 == "/summon" || (object)text2 == "/groupsummon" || (object)text2 == "/summonshiny" || (object)text2 == "/unsummon" || (object)text2 == "/nanoskill" || (object)text2 == "/mission" || (object)text2 == "/task" || (object)text2 == "/unstick_n" || (object)text2 == "/unstick_i" || (object)text2 == "/unstick_ui" || (object)text2 == "/locate_i" || (object)text2 == "/locate_ui" || (object)text2 == "/locate_n" || (object)text2 == "/teleport2me_n" || (object)text2 == "/teleport2me_i" || (object)text2 == "/teleport2me_ui" || (object)text2 == "/teleportXYZ_i" || (object)text2 == "/teleportXYZ_ui" || (object)text2 == "/teleportXYZ_n" || (object)text2 == "/teleportMapXYZ_i" || (object)text2 == "/teleportMapXYZ_n" || (object)text2 == "/teleportMapXYZ_ui" || (object)text2 == "/teleport_i_i" || (object)text2 == "/teleport_ui_ui" || (object)text2 == "/teleport_i_n" || (object)text2 == "/teleport_n_n" || (object)text2 == "/kick_i" || (object)text2 == "/kick_ui" || (object)text2 == "/kick_n" || (object)text2 == "/invisible" || (object)text2 == "/invulnerable" || (object)text2 == "/health" || (object)text2 == "/batteryW" || (object)text2 == "/batteryN" || (object)text2 == "/fusionmatter" || (object)text2 == "/taros" || (object)text2 == "/gmmarker" || (object)text2 == "/equipitem" || (object)text2 == "/viewloc" || (object)text2 == "/mute_i_on" || (object)text2 == "/mute_i_off" || (object)text2 == "/mute_ui_on" || (object)text2 == "/mute_ui_off" || (object)text2 == "/mute_n_on" || (object)text2 == "/mute_n_off" || (object)text2 == "/hideui" || (object)text2 == "/viewcol" || (object)text2 == "/shwarp" || (object)text2 == "/viewid" || (object)text2 == "/rateF" || (object)text2 == "/rateT" || (object)text2 == "/tasklog")
				{
					return true;
				}
			}
			if (status.CheckSpecialState(64))
			{
				return true;
			}
		}
		return false;
	}

	public void WarpFail(int iErrCode)
	{
		int num = 0;
		string text = "";
		if (iErrCode == 3 || iErrCode == 4)
		{
			text = ((pBuddyMngr.m_sBuddyList[iSendIndex].iNameCheckFlag != 0) ? (pBuddyMngr.m_sBuddyList[iSendIndex].szFirstName + " " + pBuddyMngr.m_sBuddyList[iSendIndex].szLastName) : (TextManager.GetStr("Player") + " " + pBuddyMngr.m_sBuddyList[iSendIndex].iPCUID));
			num = 215;
		}
		if (iErrCode == 6)
		{
			text = m_iBuddyWarpCoolTime + "s";
			num = 219;
		}
		if (num > 0)
		{
			cnSystemMessageManager.SendSystemMessageBox(gameObject, num, "", "", text);
		}
	}

	private void Scroll()
	{
		if (bChatEnable)
		{
			float num = Mathf.Clamp(ConfigurableInput.GetAxis(ConfigurableInput.Axis.CameraZoom), -1f, 1f) * 75f;
			if (SendFilter == TabName[2] && bBuddyBoxIn)
			{
				scrollpos2.y -= num;
			}
			else
			{
				scrollpos.y -= num;
			}
		}
	}

	public void OnShardWarp(int iShardNum)
	{
		Logger.Log("OnSharWarp : " + iShardNum);
		CnCharSelectionMode cnCharSelectionMode = UnityEngine.Object.FindObjectOfType(typeof(CnCharSelectionMode)) as CnCharSelectionMode;
		if (cnCharSelectionMode != null)
		{
			cnEvent sendevent = new cnEvent(5, 7);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(4, 9);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(7, 3);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(6, 3);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(5, 20);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(9, 6);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(13, 19);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(3, 1);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(2, 0);
			sendevent[0] = 1;
			cnEvent.SendEvent(sendevent);
			DongLoader.GabageCollect();
			Logger.Log("ShardWarp Gabage Collect");
			sendevent = new cnEvent(2, 3, 8);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(2, 3, 11);
			sendevent[0] = (sbyte)iShardNum;
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(2, 3, 13);
			cnEvent.SendEvent(sendevent);
			cnCharSelectionMode.Play();
		}
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Panel_EmailList : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated59
	{
		internal Panel_EmailList _003C60_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated59(Panel_EmailList parent)
		{
			_003C60_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated350
	{
		internal int _003C280_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated59 _003C280_003Ascope60_003E;

		[CompilerGenerated]
		internal bool _003COnSub_003Ec__351<T>(InventoryManagerScript.PlayerInventoryItem PII)
		{
			return PII.iSlotType == 14 && PII.SlotID == _003C280_003Ai_003E + 1;
		}
	}

	public GameObject mInventoryManager;

	private InventoryManagerScript mInventoryManagerScript;

	private sEmailInfo[] userEmail = new sEmailInfo[5];

	private cnEmailSystemManager emailManager;

	private Texture npcIcon;

	public Texture2D backImage;

	private string strSubjectData = "";

	private int iClickList;

	private int iUserEmailPage = 1;

	private int iUserMailNums;

	public bool bSend;

	private cnOwnAvatarStatus ownstatus;

	private sP_FE2CL_REP_PC_READ_EMAIL_SUCC emailsucc;

	private float fWindowScroll;

	public float fScrollFos;

	public Rect rectEmail;

	public Rect rectEmailRect;

	public Rect rectListBack;

	public Rect rectDataBack;

	private bool bReadEmail;

	private bool bPrev;

	private bool bNext;

	public bool bInArea;

	public Rect rectNewEmailBut;

	public Rect rectPlayerTabBut;

	public Rect rectPlayerTab;

	public Rect rectGuideTabBut;

	public Rect rectGuideTab;

	public Rect rectGuideTabBack;

	public Rect rectFromTitle;

	public Rect rectSubjectTitle;

	public Rect rectDateTitle;

	public Rect rectClipTitle;

	public Rect rectFromBox;

	public Rect rectSubjectBox;

	public Rect rectDateBox;

	public Rect rectClipBox;

	public Rect rectFromSort;

	public Rect rectFromSortBuf;

	public Rect rectPrevBut;

	public Rect rectNextBut;

	public Rect rectList;

	public Rect rectOfStr;

	public Rect rectPage;

	public Rect rectPageStr;

	public Rect rectClick;

	public bool bComEmail;

	public bool bSortUp;

	private Vector2 vListScrollPos;

	public Texture textClip;

	public Texture textEmailList;

	public Texture textUserTabBack;

	public Texture textGuideBut;

	public Texture textGuideButOver;

	public Texture textUserBut;

	public Texture textUserButOver;

	private int iCurGuideMailPage;

	public Rect rectGuideIcon;

	public Rect rectFrom;

	public Rect rectSubject;

	public Rect rectFromName;

	public Rect rectSubjectName;

	public Rect rectDataBoxGuide;

	public Rect rectDataBoxGuide2;

	private Rect rectDataBoxGuideBack;

	private Rect rectDataBoxGuideBack2;

	public Rect rectReceived;

	public Rect rectReceivedDay;

	public Rect rectDeleteBuddyBut;

	public Rect rectDeleteEmailBut;

	public Rect rectReplyBut;

	public Rect rectItemBox;

	public Rect rectAllItemBut;

	public Rect rectTarosBut;

	public Rect rectTaros;

	public Rect rectNote;

	private Vector2 vSubScrollPos;

	private Vector2 vSubScrollPos2;

	private List<sBuddyBaseInfo> buddyList;

	private bool bDownButton;

	private GUIStyle backSkin;

	private int[] GuideNpcNum;

	public Panel_EmailList()
	{
		ref Rect reference = ref rectEmail;
		reference = new Rect(0f, 0f, 567f, 634f);
		rectEmail = rectEmail;
		ref Rect reference2 = ref rectEmailRect;
		reference2 = new Rect(6f, 3f, 561f, 631f);
		rectEmailRect = rectEmailRect;
		ref Rect reference3 = ref rectNewEmailBut;
		reference3 = new Rect(390f, 0f, 160f, 25f);
		rectNewEmailBut = rectNewEmailBut;
		ref Rect reference4 = ref rectPlayerTabBut;
		reference4 = new Rect(180f, 20f, 135f, 15f);
		rectPlayerTabBut = rectPlayerTabBut;
		ref Rect reference5 = ref rectPlayerTab;
		reference5 = new Rect(146f, 15f, 209f, 29f);
		rectPlayerTab = rectPlayerTab;
		ref Rect reference6 = ref rectGuideTabBut;
		reference6 = new Rect(13f, 20f, 130f, 15f);
		rectGuideTabBut = rectGuideTabBut;
		ref Rect reference7 = ref rectGuideTab;
		reference7 = new Rect(0f, 15f, 181f, 25f);
		rectGuideTab = rectGuideTab;
		ref Rect reference8 = ref rectGuideTabBack;
		reference8 = new Rect(0f, 15f, 343f, 19f);
		rectGuideTabBack = rectGuideTabBack;
		ref Rect reference9 = ref rectFromTitle;
		reference9 = new Rect(1f, 36f, 203f, 20f);
		rectFromTitle = rectFromTitle;
		ref Rect reference10 = ref rectSubjectTitle;
		reference10 = new Rect(204f, 36f, 219f, 20f);
		rectSubjectTitle = rectSubjectTitle;
		ref Rect reference11 = ref rectDateTitle;
		reference11 = new Rect(421f, 36f, 100f, 20f);
		rectDateTitle = rectDateTitle;
		ref Rect reference12 = ref rectClipTitle;
		reference12 = new Rect(522f, 36f, 35f, 20f);
		rectClipTitle = rectClipTitle;
		ref Rect reference13 = ref rectFromBox;
		reference13 = new Rect(1f, 58f, 203f, 28f);
		rectFromBox = rectFromBox;
		ref Rect reference14 = ref rectSubjectBox;
		reference14 = new Rect(204f, 58f, 219f, 28f);
		rectSubjectBox = rectSubjectBox;
		ref Rect reference15 = ref rectDateBox;
		reference15 = new Rect(421f, 58f, 100f, 28f);
		rectDateBox = rectDateBox;
		ref Rect reference16 = ref rectClipBox;
		reference16 = new Rect(522f, 58f, 35f, 28f);
		rectClipBox = rectClipBox;
		ref Rect reference17 = ref rectFromSort;
		reference17 = new Rect(187f, 40f, 11f, 7f);
		rectFromSort = rectFromSort;
		ref Rect reference18 = ref rectFromSortBuf;
		reference18 = new Rect(1f, 36f, 203f, 20f);
		rectFromSortBuf = rectFromSortBuf;
		ref Rect reference19 = ref rectPrevBut;
		reference19 = new Rect(10f, 204f, 120f, 20f);
		rectPrevBut = rectPrevBut;
		ref Rect reference20 = ref rectNextBut;
		reference20 = new Rect(430f, 204f, 120f, 20f);
		rectNextBut = rectNextBut;
		ref Rect reference21 = ref rectPage;
		reference21 = new Rect(131f, 205f, 297f, 20f);
		rectPage = rectPage;
		ref Rect reference22 = ref rectClick;
		reference22 = new Rect(0f, 0f, 560f, 23f);
		rectClick = rectClick;
		bComEmail = true;
		vListScrollPos = Vector2.zero;
		ref Rect reference23 = ref rectGuideIcon;
		reference23 = new Rect(10f, 10f, 79f, 68f);
		rectGuideIcon = rectGuideIcon;
		ref Rect reference24 = ref rectFrom;
		reference24 = new Rect(10f, 20f, 60f, 20f);
		rectFrom = rectFrom;
		ref Rect reference25 = ref rectSubject;
		reference25 = new Rect(10f, 45f, 80f, 20f);
		rectSubject = rectSubject;
		ref Rect reference26 = ref rectFromName;
		reference26 = new Rect(70f, 16f, 220f, 20f);
		rectFromName = rectFromName;
		ref Rect reference27 = ref rectSubjectName;
		reference27 = new Rect(95f, 42f, 200f, 20f);
		rectSubjectName = rectSubjectName;
		ref Rect reference28 = ref rectDataBoxGuide;
		reference28 = new Rect(10f, 82f, 538f, 238f);
		rectDataBoxGuide = rectDataBoxGuide;
		ref Rect reference29 = ref rectDataBoxGuide2;
		reference29 = new Rect(10f, 82f, 538f, 157f);
		rectDataBoxGuide2 = rectDataBoxGuide2;
		ref Rect reference30 = ref rectReceived;
		reference30 = new Rect(378f, 45f, 90f, 20f);
		rectReceived = rectReceived;
		ref Rect reference31 = ref rectReceivedDay;
		reference31 = new Rect(465f, 42f, 90f, 20f);
		rectReceivedDay = rectReceivedDay;
		ref Rect reference32 = ref rectDeleteBuddyBut;
		reference32 = new Rect(377f, 12f, 156f, 20f);
		rectDeleteBuddyBut = rectDeleteBuddyBut;
		ref Rect reference33 = ref rectDeleteEmailBut;
		reference33 = new Rect(10f, 342f, 152f, 26f);
		rectDeleteEmailBut = rectDeleteEmailBut;
		ref Rect reference34 = ref rectReplyBut;
		reference34 = new Rect(437f, 342f, 114f, 26f);
		rectReplyBut = rectReplyBut;
		ref Rect reference35 = ref rectItemBox;
		reference35 = new Rect(40f, 230f, 67f, 67f);
		rectItemBox = rectItemBox;
		ref Rect reference36 = ref rectAllItemBut;
		reference36 = new Rect(40f, 305f, 264f, 20f);
		rectAllItemBut = rectAllItemBut;
		ref Rect reference37 = ref rectTarosBut;
		reference37 = new Rect(324f, 305f, 205f, 20f);
		rectTarosBut = rectTarosBut;
		ref Rect reference38 = ref rectTaros;
		reference38 = new Rect(324f, 260f, 160f, 20f);
		rectTaros = rectTaros;
		vSubScrollPos = Vector2.zero;
		vSubScrollPos2 = Vector2.zero;
		buddyList = new List<sBuddyBaseInfo>();
		GuideNpcNum = new int[5] { 707, 728, 731, 732, 1171 };
	}

	private void Start()
	{
		backSkin = new GUIStyle();
		backSkin.normal.background = backImage;
		backSkin.border.left = 5;
		backSkin.border.right = 5;
		backSkin.border.top = 0;
		backSkin.border.bottom = 0;
		ref Rect reference = ref rectEmailRect;
		reference = new Rect(6f, 3f, 561f, 631f);
		ref Rect reference2 = ref rectListBack;
		reference2 = new Rect(0f, 15f, 561f, 229f);
		ref Rect reference3 = ref rectDataBack;
		reference3 = new Rect(0f, 248f, 560f, 382f);
		ref Rect reference4 = ref rectNewEmailBut;
		reference4 = new Rect(390f, 0f, 160f, 25f);
		ref Rect reference5 = ref rectPlayerTabBut;
		reference5 = new Rect(180f, 5f, 135f, 15f);
		ref Rect reference6 = ref rectPlayerTab;
		reference6 = new Rect(146f, 0f, 209f, 29f);
		ref Rect reference7 = ref rectGuideTabBut;
		reference7 = new Rect(13f, 5f, 130f, 15f);
		ref Rect reference8 = ref rectGuideTab;
		reference8 = new Rect(0f, 0f, 181f, 25f);
		ref Rect reference9 = ref rectGuideTabBack;
		reference9 = new Rect(0f, 0f, 343f, 30f);
		ref Rect reference10 = ref rectFromTitle;
		reference10 = new Rect(1f, 36f, 203f, 20f);
		ref Rect reference11 = ref rectSubjectTitle;
		reference11 = new Rect(204f, 36f, 219f, 20f);
		ref Rect reference12 = ref rectDateTitle;
		reference12 = new Rect(421f, 36f, 100f, 20f);
		ref Rect reference13 = ref rectClipTitle;
		reference13 = new Rect(522f, 36f, 35f, 20f);
		ref Rect reference14 = ref rectFromBox;
		reference14 = new Rect(1f, 58f, 203f, 28f);
		ref Rect reference15 = ref rectSubjectBox;
		reference15 = new Rect(204f, 58f, 219f, 28f);
		ref Rect reference16 = ref rectDateBox;
		reference16 = new Rect(421f, 58f, 100f, 28f);
		ref Rect reference17 = ref rectClipBox;
		reference17 = new Rect(522f, 58f, 35f, 28f);
		ref Rect reference18 = ref rectFromSort;
		reference18 = new Rect(187f, 40f, 11f, 7f);
		ref Rect reference19 = ref rectFromSortBuf;
		reference19 = new Rect(1f, 36f, 203f, 20f);
		ref Rect reference20 = ref rectPrevBut;
		reference20 = new Rect(1f, 202f, 120f, 26f);
		ref Rect reference21 = ref rectNextBut;
		reference21 = new Rect(440f, 202f, 120f, 26f);
		ref Rect reference22 = ref rectList;
		reference22 = new Rect(210f, 205f, 30f, 20f);
		ref Rect reference23 = ref rectOfStr;
		reference23 = new Rect(240f, 205f, 20f, 20f);
		ref Rect reference24 = ref rectPage;
		reference24 = new Rect(260f, 205f, 30f, 20f);
		ref Rect reference25 = ref rectPageStr;
		reference25 = new Rect(280f, 205f, 60f, 20f);
		ref Rect reference26 = ref rectGuideIcon;
		reference26 = new Rect(10f, 10f, 79f, 68f);
		ref Rect reference27 = ref rectFrom;
		reference27 = new Rect(10f, 20f, 60f, 20f);
		ref Rect reference28 = ref rectSubject;
		reference28 = new Rect(10f, 45f, 80f, 20f);
		ref Rect reference29 = ref rectFromName;
		reference29 = new Rect(70f, 17f, 220f, 20f);
		ref Rect reference30 = ref rectSubjectName;
		reference30 = new Rect(95f, 42f, 200f, 20f);
		ref Rect reference31 = ref rectDataBoxGuide;
		reference31 = new Rect(10f, 92f, 538f, 238f);
		ref Rect reference32 = ref rectDataBoxGuide2;
		reference32 = new Rect(10f, 82f, 538f, 140f);
		ref Rect reference33 = ref rectReceived;
		reference33 = new Rect(378f, 45f, 90f, 20f);
		ref Rect reference34 = ref rectReceivedDay;
		reference34 = new Rect(465f, 42f, 90f, 20f);
		ref Rect reference35 = ref rectDeleteBuddyBut;
		reference35 = new Rect(377f, 12f, 156f, 20f);
		ref Rect reference36 = ref rectDeleteEmailBut;
		reference36 = new Rect(10f, 342f, 152f, 26f);
		ref Rect reference37 = ref rectReplyBut;
		reference37 = new Rect(437f, 342f, 114f, 26f);
		ref Rect reference38 = ref rectItemBox;
		reference38 = new Rect(40f, 230f, 67f, 67f);
		ref Rect reference39 = ref rectAllItemBut;
		reference39 = new Rect(40f, 305f, 264f, 20f);
		ref Rect reference40 = ref rectTarosBut;
		reference40 = new Rect(324f, 305f, 205f, 20f);
		ref Rect reference41 = ref rectTaros;
		reference41 = new Rect(324f, 260f, 160f, 20f);
		ref Rect reference42 = ref rectDataBoxGuideBack;
		reference42 = new Rect(rectDataBoxGuide.x + 10f, rectDataBoxGuide.y + 10f, rectDataBoxGuide.width - 13f, rectDataBoxGuide.height - 23f);
		ref Rect reference43 = ref rectDataBoxGuideBack2;
		reference43 = new Rect(rectDataBoxGuide2.x + 10f, rectDataBoxGuide2.y + 10f, rectDataBoxGuide2.width - 13f, rectDataBoxGuide2.height - 23f);
		ref Rect reference44 = ref rectNote;
		reference44 = new Rect(23f, 335f, 520f, 20f);
		userEmail = new sEmailInfo[5];
		bComEmail = true;
		mInventoryManager = GlobalManager.GetManager(11);
		mInventoryManagerScript = (InventoryManagerScript)mInventoryManager.GetComponent(typeof(InventoryManagerScript));
		GameObject manager = GlobalManager.GetManager(15);
		emailManager = (cnEmailSystemManager)manager.GetComponent(typeof(cnEmailSystemManager));
		fScrollFos = 1f;
	}

	public void Init()
	{
		bPrev = false;
		bNext = false;
		npcIcon = null;
		bComEmail = true;
		for (int i = 0; i < 5; i++)
		{
			userEmail[i].iEmailIndex = 0L;
		}
		strSubjectData = "";
		iClickList = 0;
		Transform player = UserContainer.GetPlayer();
		ownstatus = player.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
	}

	public void SetUserEmail(sEmailInfo[] arrInfo, sbyte iPage)
	{
		int num = 0;
		iUserMailNums = 0;
		bReadEmail = false;
		int num2 = arrInfo.Length;
		for (int i = 0; i < num2; i++)
		{
			sEmailInfo sEmailInfo2 = arrInfo[i];
			userEmail[num] = sEmailInfo2;
			num++;
			if (sEmailInfo2.iEmailIndex > 0)
			{
				iUserMailNums++;
			}
		}
		Logger.Log("SetUserEmail " + iUserMailNums);
		strSubjectData = "";
		iClickList = 0;
		if (iPage != 4 && iUserMailNums == 5)
		{
			bNext = true;
		}
		else
		{
			bNext = false;
		}
		if (iPage == 1)
		{
			bPrev = false;
		}
		else
		{
			bPrev = true;
		}
		iUserEmailPage = iPage;
		iClickList = -1;
		if (iUserMailNums > 0)
		{
			OnClick(0);
		}
	}

	public void ShowWindow()
	{
		fWindowScroll = 1f;
		emailsucc.iEmailIndex = 0L;
		mInventoryManager = GlobalManager.GetManager(11);
		mInventoryManagerScript = (InventoryManagerScript)mInventoryManager.GetComponent(typeof(InventoryManagerScript));
		GameObject manager = GlobalManager.GetManager(15);
		emailManager = (cnEmailSystemManager)manager.GetComponent(typeof(cnEmailSystemManager));
		OnClick(0);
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
			num -= (int)(((float)num + rectEmail.width) * num3);
			GUI.enabled = false;
		}
		rectEmail.x = num;
		rectEmail.y = num2;
	}

	private void Update()
	{
		bDownButton = false;
	}

	private void OnGUI()
	{
		if (bSend || GameFrame.bHelp)
		{
			GUI.enabled = false;
		}
		GUI.skin = mInventoryManagerScript.FFGuiSkin;
		GUI.depth = 9;
		Rect position = new Rect((Screen.width - 1036) / 2, (Screen.height - 653) / 2, 585f, 653f);
		GUI.Label(position, "", backSkin);
		ScrollWindow();
		GUISkin skin = GUI.skin;
		GUI.skin = mInventoryManagerScript.FFGuiSkin;
		GUI.BeginGroup(rectEmail);
		if (GUI.Button(rectNewEmailBut, TextManager.GetStr("SEND MAIL")))
		{
			cnEvent sendevent = new cnEvent(2, 3, 3);
			if (!bDownButton)
			{
				cnEvent.SendEvent(sendevent);
			}
			bDownButton = true;
			SoundUtil.ButtonSound();
		}
		if (mInventoryManagerScript.PopupWindowIsModal)
		{
			GUI.enabled = false;
		}
		if (cnSystemMessageManager.IsSysPopUp() || PopupControll.IsShowPopup())
		{
			GUI.enabled = false;
		}
		GUI.BeginGroup(rectEmailRect);
		OnList();
		OnSub();
		GUI.EndGroup();
		GUI.EndGroup();
		GUI.skin = skin;
	}

	private string GetNpcName(int iNpcID)
	{
		string result = "";
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent.SendEvent(cnEvent2, TableContainer.TableObject.NpcTable);
		NpcTableScript npcTableScript = (NpcTableScript)cnEvent2[0];
		NpcTableElement npcTableElement = (NpcTableElement)npcTableScript.GetAt(0, iNpcID);
		StringTableElement stringTableElement = (StringTableElement)npcTableScript.GetAt(1, npcTableElement.m_iNpcName);
		if (stringTableElement != null)
		{
			result = stringTableElement.m_strName;
		}
		return result;
	}

	private string GetMissionStr(int iMissID)
	{
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent.SendEvent(cnEvent2, TableContainer.TableObject.MissionTable);
		MissionTableScript missionTableScript = (MissionTableScript)cnEvent2[0];
		return ((NameStringElement)missionTableScript.GetAt(1, iMissID))?.m_pstrNameString;
	}

	private string GetMissionNameStr(int iMissID)
	{
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent.SendEvent(cnEvent2, TableContainer.TableObject.MissionTable);
		MissionTableScript missionTableScript = (MissionTableScript)cnEvent2[0];
		MissionElement missionElement = (MissionElement)missionTableScript.GetAt(0, iMissID);
		return GetMissionStr(missionElement.m_iHMissionName);
	}

	private string GetDate(sSYSTEMTIME sysTime)
	{
		int num = 0;
		num += DateTime.Now.Day - sysTime.wDay;
		num += (DateTime.Now.Month - sysTime.wMonth) * 30;
		if (sysTime.wDay == 31)
		{
			num++;
		}
		num += (DateTime.Now.Year - sysTime.wYear) * 365;
		Logger.Log("Date day " + DateTime.Now.Day + " " + sysTime.wDay);
		Logger.Log("Date Month " + DateTime.Now.Month + " " + sysTime.wMonth);
		if (num == 0)
		{
			return TextManager.GetStr("today");
		}
		return num + " " + TextManager.GetStr("day");
	}

	private string GetDate(ulong sendTime)
	{
		ulong num = (ulong)(DateTime.Now.Ticks - GameFrame.localTime);
		num = (ulong)((float)num * 0.0001f) + GameFrame.enterTime;
		Logger.Log("GetDate curTime " + num);
		sendTime = num - sendTime;
		sendTime = (ulong)((float)sendTime * 0.001f);
		Logger.Log("GetDate sendTime " + sendTime);
		int num2 = (int)(sendTime / 86400);
		if (num2 == 0)
		{
			return TextManager.GetStr("today");
		}
		return num2 + " " + TextManager.GetStr("day");
	}

	private void ClickComEmail()
	{
		bNext = false;
		bPrev = false;
		if (iCurGuideMailPage * 5 + 5 < emailManager.EmailNodeList.Count)
		{
			bNext = true;
		}
		if (iCurGuideMailPage > 0)
		{
			bPrev = true;
		}
		if (iClickList + iCurGuideMailPage * 5 >= emailManager.EmailNodeList.Count)
		{
			iClickList = -1;
		}
		else if (emailManager.EmailNodeList[iClickList + iCurGuideMailPage * 5].iMode == 1)
		{
			cnEvent cnEvent2 = new cnEvent(1, 0);
			cnEvent.SendEvent(cnEvent2, 10);
			NpcTableScript npcTableScript = (NpcTableScript)cnEvent2[0];
			MissionElement mission = emailManager.EmailNodeList[iClickList].Mission;
			npcIcon = AvatarUtil.GetIconTexture(AvatarUtil.GetEquipIconElement(30, mission.m_iSTMessageSendNPC, 0));
			cnEvent2 = new cnEvent(12, 0);
			cnEvent.SendEvent(cnEvent2);
			ArrayList arrayList = (ArrayList)cnEvent2[0];
			cnEvent2 = new cnEvent(12, 1);
			cnEvent.SendEvent(cnEvent2);
			ArrayList arrayList2 = (ArrayList)cnEvent2[0];
			int num = 0;
			foreach (cnMissionNode item in arrayList)
			{
				MissionElement me = item.GetMe();
				if (me.m_iHMissionID == mission.m_iHMissionID)
				{
					num = me.m_iSTMessageTextID;
					break;
				}
			}
			if (num <= 0)
			{
				foreach (cnMissionNode item2 in arrayList2)
				{
					MissionElement me = item2.GetMe();
					if (me.m_iHMissionID == mission.m_iHMissionID)
					{
						num = me.m_iSTMessageTextID;
						break;
					}
				}
				if (num <= 0 && 1 <= ownstatus.iGuide && 5 >= ownstatus.iGuide)
				{
					num = mission.m_iMentorEmailID[ownstatus.iGuide - 1];
				}
			}
			strSubjectData = GetMissionStr(num);
			Logger.Log("ENUM_EMAIL_DATA_MODE.EEDM_MISSION" + strSubjectData);
		}
		else if (emailManager.EmailNodeList[iClickList + iCurGuideMailPage * 5].iMode == 2)
		{
			npcIcon = AvatarUtil.GetIconTexture(AvatarUtil.GetEquipIconElement(30, GuideNpcNum[ownstatus.iGuide - 1], 0));
			strSubjectData = GetMissionStr(emailManager.EmailNodeList[iClickList].Mission.m_iMentorEmailID[ownstatus.iGuide - 1]);
			Logger.Log("ENUM_EMAIL_DATA_MODE.EEDM_NORMAL" + strSubjectData);
		}
		else
		{
			strSubjectData = "";
			iClickList = -1;
			Logger.Log("strSub none" + strSubjectData);
		}
	}

	public void UserReadEmail(sP_FE2CL_REP_PC_READ_EMAIL_SUCC succ)
	{
		bReadEmail = true;
		emailsucc = succ;
		strSubjectData = emailsucc.szContent;
		Logger.Log("UserReadEmail succ " + emailsucc.iEmailIndex + " " + emailsucc.szContent);
		cnEvent sendevent = new cnEvent(11, 12);
		cnEvent.SendEvent(sendevent, emailsucc.aItem);
	}

	public void GiveItemSucc()
	{
		bReadEmail = true;
		cnEvent sendevent = new cnEvent(11, 12);
		cnEvent.SendEvent(sendevent, null);
	}

	public void UserCandySucc()
	{
		emailsucc.iCash = 0;
	}

	private void OnClick(int iClick)
	{
		iClickList = iClick;
		if (bComEmail)
		{
			ClickComEmail();
		}
		else
		{
			cnEvent sendevent = new cnEvent(2, 3, 4);
			if (!bDownButton)
			{
				bDownButton = true;
				cnEvent.SendEvent(sendevent, userEmail[iClickList].iEmailIndex);
			}
		}
		SoundUtil.ButtonSound();
	}

	private void OnList()
	{
		Color color = GUI.color;
		GUIStyle style = mInventoryManagerScript.FFGuiSkin.GetStyle("emaillistclick");
		GUIStyle gUIStyle = new GUIStyle(mInventoryManagerScript.FFGuiSkin.GetStyle("blankbox"));
		GUIStyle style2 = mInventoryManagerScript.FFGuiSkin.GetStyle("centerLabel");
		GUI.BeginGroup(rectListBack);
		GUIStyle style3 = mInventoryManagerScript.FFGuiSkin.GetStyle("emailsubdataback");
		gUIStyle.font = style3.font;
		DoListBut();
		GUIStyle gUIStyle2 = new GUIStyle(GUI.skin.label);
		gUIStyle2.alignment = TextAnchor.MiddleCenter;
		GUI.Label(rectFromTitle, TextManager.GetStr("FROM"), gUIStyle2);
		GUI.Label(rectSubjectTitle, TextManager.GetStr("SUBJECT"), gUIStyle2);
		GUI.Label(rectDateTitle, TextManager.GetStr("DAY"), gUIStyle2);
		GUI.Label(rectClipTitle, textClip, gUIStyle2);
		if (bComEmail)
		{
			int num = 0;
			if (5 * iCurGuideMailPage >= emailManager.EmailNodeList.Count)
			{
				GUIStyle style4 = mInventoryManagerScript.FFGuiSkin.GetStyle("label");
				GUIStyle gUIStyle3 = new GUIStyle(style4);
				gUIStyle3.alignment = TextAnchor.MiddleCenter;
				gUIStyle3.font = mInventoryManagerScript.FFGuiSkin.GetStyle("leftLabel").font;
				Color color2 = new Color(0.8f, 1f, 1f);
				GUI.color = color2;
				Rect position = new Rect(0f, rectFromBox.y, rectClick.width, rectClick.height * 5f);
				GUI.Label(position, TextManager.GetStr("There are no messages in this folder."), gUIStyle3);
				GUI.color = Color.yellow;
				GUI.Label(rectPage, 0.ToString(), style2);
				GUI.color = color;
				GUI.Label(rectPageStr, TextManager.GetStr("Emails"), style2);
			}
			else
			{
				int num2 = 5 * iCurGuideMailPage;
				while (num2 < 5 + 5 * iCurGuideMailPage)
				{
					if (num2 < emailManager.EmailNodeList.Count)
					{
						if (num == iClickList)
						{
							Rect position2 = new Rect(2f, rectFromBox.y + rectFromBox.height * (float)num, rectClick.width - 4f, rectClick.height);
							GUI.Label(position2, "", style);
							Color color3 = new Color(0.2f, 0.5f, 1f);
							GUI.color = color3;
						}
						sEmailNode sEmailNode2 = emailManager.EmailNodeList[num2];
						if (sEmailNode2.iMode == 1)
						{
							string npcName = GetNpcName(sEmailNode2.Mission.m_iSTMessageSendNPC);
							if (npcName != null)
							{
								Rect position3 = new Rect(rectFromBox.x + 2f, rectFromBox.y + rectFromBox.height * (float)num, rectFromBox.width - 2f, rectFromBox.height);
								if (GUI.Button(position3, npcName, gUIStyle))
								{
									OnClick(num);
								}
							}
							npcName = GetMissionStr(sEmailNode2.Mission.m_iHMissionName);
							if (npcName.Length > 24)
							{
								npcName = npcName.Remove(21);
								npcName += "...";
							}
							Rect position4 = new Rect(rectSubjectBox.x, rectSubjectBox.y + rectSubjectBox.height * (float)num, rectSubjectBox.width, rectSubjectBox.height);
							if (GUI.Button(position4, npcName, gUIStyle))
							{
								OnClick(num);
							}
						}
						else if (sEmailNode2.iMode == 2)
						{
							string npcName = GetNpcName(GuideNpcNum[ownstatus.iGuide - 1]);
							if (npcName != null)
							{
								Rect position5 = new Rect(rectFromBox.x + 2f, rectFromBox.y + rectFromBox.height * (float)num, rectFromBox.width, rectFromBox.height);
								if (GUI.Button(position5, npcName, gUIStyle))
								{
									OnClick(num);
								}
							}
							npcName = GetMissionStr(sEmailNode2.Mission.m_iHMissionName);
							if (npcName.Length > 24)
							{
								npcName = npcName.Remove(21);
								npcName += "...";
							}
							Rect position6 = new Rect(rectSubjectBox.x, rectSubjectBox.y + rectSubjectBox.height * (float)num, rectSubjectBox.width, rectSubjectBox.height);
							if (GUI.Button(position6, npcName, gUIStyle))
							{
								OnClick(num);
							}
						}
						GUI.color = Color.white;
					}
					num2++;
					num++;
				}
				if (emailManager.EmailNodeList.Count > 0)
				{
					GUI.color = Color.yellow;
					GUI.Label(rectList, iCurGuideMailPage + 1 + " - " + (iClickList + 1), style2);
					GUI.color = color;
					GUI.Label(rectOfStr, TextManager.GetStr("of"), style2);
				}
				GUI.color = Color.yellow;
				GUI.Label(rectPage, (iCurGuideMailPage + 1).ToString(), style2);
				GUI.color = color;
				GUI.Label(rectPageStr, TextManager.GetStr("Emails"), style2);
			}
		}
		else
		{
			int num3 = 0;
			int num4 = 0;
			sEmailInfo[] array = userEmail;
			int num5 = array.Length;
			for (int i = 0; i < num5; i++)
			{
				sEmailInfo sEmailInfo2 = array[i];
				if (sEmailInfo2.iEmailIndex > 0)
				{
					num3++;
				}
			}
			if (num3 == 0)
			{
				GUIStyle style5 = mInventoryManagerScript.FFGuiSkin.GetStyle("label");
				GUIStyle gUIStyle4 = new GUIStyle(style5);
				gUIStyle4.alignment = TextAnchor.MiddleCenter;
				gUIStyle4.font = mInventoryManagerScript.FFGuiSkin.GetStyle("leftLabel").font;
				Color color4 = new Color(0.8f, 1f, 1f);
				GUI.color = color4;
				Rect position7 = new Rect(0f, rectFromBox.y, rectClick.width, rectClick.height * 5f);
				GUI.Label(position7, TextManager.GetStr("There are no messages in this folder."), gUIStyle4);
			}
			else
			{
				num3 = 0;
				sEmailInfo[] array2 = userEmail;
				int num6 = array2.Length;
				for (int j = 0; j < num6; j++)
				{
					sEmailInfo sEmailInfo3 = array2[j];
					if (sEmailInfo3.iEmailIndex > 0)
					{
						if (num3 == iClickList)
						{
							Rect position8 = new Rect(2f, rectFromBox.y + rectFromBox.height * (float)num3, rectClick.width - 4f, rectClick.height);
							GUI.Label(position8, "", style);
							Color color5 = new Color(0.1f, 0.1f, 0.1f);
							GUI.color = color5;
						}
						else
						{
							GUI.color = color;
						}
						string text = sEmailInfo3.szFirstName;
						List<sBuddyBaseInfo>.Enumerator enumerator = buddyList.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								sBuddyBaseInfo current = enumerator.Current;
								if (current.iPCUID > 0 && current.iPCUID == sEmailInfo3.iFromPCUID && current.iNameCheckFlag != 1)
								{
									text = TextManager.GetStr("Player") + " " + current.iPCUID;
								}
							}
						}
						finally
						{
							enumerator.Dispose();
						}
						Rect position9 = new Rect(rectFromBox.x, rectFromBox.y + rectFromBox.height * (float)num3, rectFromBox.width, rectFromBox.height);
						if (GUI.Button(position9, text, gUIStyle))
						{
							OnClick(num3);
						}
						text = sEmailInfo3.szSubject;
						if (mInventoryManagerScript.baseStatus.CheckSpecialState(64))
						{
							text = TextManager.GetStr("Text Unavailable");
						}
						if (text.Length > 24)
						{
							text = text.Remove(21);
							text += "...";
						}
						Rect position10 = new Rect(rectSubjectBox.x, rectSubjectBox.y + rectSubjectBox.height * (float)num3, rectSubjectBox.width, rectSubjectBox.height);
						if (GUI.Button(position10, text, gUIStyle))
						{
							OnClick(num3);
						}
						string date = GetDate(sEmailInfo3.SendTime);
						Rect position11 = new Rect(rectDateBox.x, rectDateBox.y + rectDateBox.height * (float)num3, rectDateBox.width, rectDateBox.height);
						if (GUI.Button(position11, date, gUIStyle))
						{
							OnClick(num3);
						}
						if (sEmailInfo3.iItemCandyFlag != 0)
						{
							GUIStyle gUIStyle5 = new GUIStyle(gUIStyle);
							gUIStyle5.alignment = TextAnchor.UpperCenter;
							Rect position12 = new Rect(rectClipBox.x, rectClipBox.y + rectClipBox.height * (float)num3, rectClipBox.width, rectClipBox.height);
							if (GUI.Button(position12, textClip, gUIStyle5))
							{
								OnClick(num3);
							}
						}
						num4++;
					}
					num3++;
				}
			}
			GUI.color = color;
			if (iUserEmailPage != 0 || num4 > 0)
			{
				GUI.color = Color.yellow;
				GUI.Label(rectList, iUserEmailPage + " - " + (iClickList + 1), style2);
				GUI.color = color;
				GUI.Label(rectOfStr, TextManager.GetStr("of"), style2);
			}
			GUI.color = Color.yellow;
			GUI.Label(rectPage, iUserEmailPage.ToString(), style2);
			GUI.color = color;
			GUI.Label(rectPageStr, TextManager.GetStr("Emails"), style2);
		}
		GUI.EndGroup();
		GUI.color = color;
	}

	private void OnSub()
	{
		_ = 181;
		_003C_003Ec__CompilerGenerated59 obj = new _003C_003Ec__CompilerGenerated59(this);
		Color color = GUI.color;
		GUIStyle style = obj._003C60_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin.GetStyle("emailsubback");
		GUIStyle style2 = obj._003C60_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin.GetStyle("emailsubbox");
		GUIStyle style3 = obj._003C60_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin.GetStyle("emailsubdataback");
		GUIStyle gUIStyle = new GUIStyle(obj._003C60_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin.GetStyle("label"));
		gUIStyle.alignment = TextAnchor.MiddleCenter;
		gUIStyle.font = obj._003C60_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin.GetStyle("leftLabel").font;
		GUIStyle gUIStyle2 = new GUIStyle(gUIStyle);
		gUIStyle2.alignment = TextAnchor.MiddleLeft;
		gUIStyle2.font = obj._003C60_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin.GetStyle("leftLabel").font;
		GUI.BeginGroup(obj._003C60_003A_003C_003ETHIS_003E.rectDataBack, style);
		obj._003C60_003A_003C_003ETHIS_003E.bInArea = false;
		if (obj._003C60_003A_003C_003ETHIS_003E.rectDataBoxGuideBack.Contains(Event.current.mousePosition))
		{
			obj._003C60_003A_003C_003ETHIS_003E.bInArea = true;
		}
		if (obj._003C60_003A_003C_003ETHIS_003E.bComEmail)
		{
			if (obj._003C60_003A_003C_003ETHIS_003E.iClickList > -1)
			{
				GUI.Label(obj._003C60_003A_003C_003ETHIS_003E.rectGuideIcon, new GUIContent(obj._003C60_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty.normal.background));
			}
			GUI.Label(obj._003C60_003A_003C_003ETHIS_003E.rectGuideIcon, new GUIContent(obj._003C60_003A_003C_003ETHIS_003E.npcIcon));
			if (obj._003C60_003A_003C_003ETHIS_003E.emailManager.EmailNodeList.Count > 0 && obj._003C60_003A_003C_003ETHIS_003E.emailManager.EmailNodeList[obj._003C60_003A_003C_003ETHIS_003E.iClickList].iMode == 1)
			{
				string npcName = obj._003C60_003A_003C_003ETHIS_003E.GetNpcName(obj._003C60_003A_003C_003ETHIS_003E.emailManager.EmailNodeList[obj._003C60_003A_003C_003ETHIS_003E.iClickList].Mission.m_iSTMessageSendNPC);
				Color color3;
				if (npcName != null)
				{
					GUI.color = Color.yellow;
					string text = TextManager.GetStr("FROM") + ": ";
					Rect position = new Rect(obj._003C60_003A_003C_003ETHIS_003E.rectFrom.x + obj._003C60_003A_003C_003ETHIS_003E.rectGuideIcon.width, obj._003C60_003A_003C_003ETHIS_003E.rectFrom.y, obj._003C60_003A_003C_003ETHIS_003E.rectFrom.width, obj._003C60_003A_003C_003ETHIS_003E.rectFrom.height);
					GUI.Label(position, text);
					Color color2 = new Color(0.8f, 1f, 1f);
					color3 = (GUI.color = color2);
					GUI.color = color3;
					Rect position2 = new Rect(obj._003C60_003A_003C_003ETHIS_003E.rectFromName.x + obj._003C60_003A_003C_003ETHIS_003E.rectGuideIcon.width, obj._003C60_003A_003C_003ETHIS_003E.rectFromName.y, obj._003C60_003A_003C_003ETHIS_003E.rectFromName.width, obj._003C60_003A_003C_003ETHIS_003E.rectFromName.height);
					GUI.Label(position2, npcName, gUIStyle2);
				}
				GUI.color = Color.yellow;
				npcName = TextManager.GetStr("SUBJECT") + ": ";
				Rect position3 = new Rect(obj._003C60_003A_003C_003ETHIS_003E.rectSubject.x + obj._003C60_003A_003C_003ETHIS_003E.rectGuideIcon.width, obj._003C60_003A_003C_003ETHIS_003E.rectSubject.y, obj._003C60_003A_003C_003ETHIS_003E.rectSubject.width, obj._003C60_003A_003C_003ETHIS_003E.rectSubject.height);
				GUI.Label(position3, npcName);
				color3 = new Color(0.8f, 1f, 1f);
				Color color5 = (GUI.color = color3);
				GUI.color = color5;
				npcName = obj._003C60_003A_003C_003ETHIS_003E.GetMissionStr(obj._003C60_003A_003C_003ETHIS_003E.emailManager.EmailNodeList[obj._003C60_003A_003C_003ETHIS_003E.iClickList].Mission.m_iHMissionName);
				Rect position4 = new Rect(obj._003C60_003A_003C_003ETHIS_003E.rectSubjectName.x + obj._003C60_003A_003C_003ETHIS_003E.rectGuideIcon.width, obj._003C60_003A_003C_003ETHIS_003E.rectSubjectName.y, obj._003C60_003A_003C_003ETHIS_003E.rectSubjectName.width, obj._003C60_003A_003C_003ETHIS_003E.rectSubjectName.height);
				GUI.Label(position4, npcName, gUIStyle2);
			}
			else if (obj._003C60_003A_003C_003ETHIS_003E.emailManager.EmailNodeList.Count > 0 && obj._003C60_003A_003C_003ETHIS_003E.emailManager.EmailNodeList[obj._003C60_003A_003C_003ETHIS_003E.iClickList].iMode == 2)
			{
				string npcName = obj._003C60_003A_003C_003ETHIS_003E.GetNpcName(obj._003C60_003A_003C_003ETHIS_003E.GuideNpcNum[obj._003C60_003A_003C_003ETHIS_003E.ownstatus.iGuide - 1]);
				Color color7;
				if (npcName != null)
				{
					GUI.color = Color.yellow;
					string text2 = TextManager.GetStr("FROM") + ": ";
					Rect position5 = new Rect(obj._003C60_003A_003C_003ETHIS_003E.rectFrom.x + obj._003C60_003A_003C_003ETHIS_003E.rectGuideIcon.width, obj._003C60_003A_003C_003ETHIS_003E.rectFrom.y, obj._003C60_003A_003C_003ETHIS_003E.rectFrom.width, obj._003C60_003A_003C_003ETHIS_003E.rectFrom.height);
					GUI.Label(position5, text2);
					Color color5 = new Color(0.8f, 1f, 1f);
					color7 = (GUI.color = color5);
					GUI.color = color7;
					Rect position6 = new Rect(obj._003C60_003A_003C_003ETHIS_003E.rectFromName.x + obj._003C60_003A_003C_003ETHIS_003E.rectGuideIcon.width, obj._003C60_003A_003C_003ETHIS_003E.rectFromName.y, obj._003C60_003A_003C_003ETHIS_003E.rectFromName.width, obj._003C60_003A_003C_003ETHIS_003E.rectFromName.height);
					GUI.Label(position6, npcName, gUIStyle2);
				}
				GUI.color = Color.yellow;
				npcName = TextManager.GetStr("SUBJECT") + ": ";
				Rect position7 = new Rect(obj._003C60_003A_003C_003ETHIS_003E.rectSubject.x + obj._003C60_003A_003C_003ETHIS_003E.rectGuideIcon.width, obj._003C60_003A_003C_003ETHIS_003E.rectSubject.y, obj._003C60_003A_003C_003ETHIS_003E.rectSubject.width, obj._003C60_003A_003C_003ETHIS_003E.rectSubject.height);
				GUI.Label(position7, npcName);
				color7 = new Color(0.8f, 1f, 1f);
				Color color9 = (GUI.color = color7);
				GUI.color = color9;
				npcName = obj._003C60_003A_003C_003ETHIS_003E.GetMissionStr(obj._003C60_003A_003C_003ETHIS_003E.emailManager.EmailNodeList[obj._003C60_003A_003C_003ETHIS_003E.iClickList].Mission.m_iHMissionName);
				Rect position8 = new Rect(obj._003C60_003A_003C_003ETHIS_003E.rectSubjectName.x + obj._003C60_003A_003C_003ETHIS_003E.rectGuideIcon.width, obj._003C60_003A_003C_003ETHIS_003E.rectSubjectName.y, obj._003C60_003A_003C_003ETHIS_003E.rectSubjectName.width, obj._003C60_003A_003C_003ETHIS_003E.rectSubjectName.height);
				GUI.Label(position8, npcName, gUIStyle2);
				GUI.Label(obj._003C60_003A_003C_003ETHIS_003E.rectNote, TextManager.GetStr("Note: Guide emails are automatically deleted after the related mission is complete."), gUIStyle2);
			}
			if (obj._003C60_003A_003C_003ETHIS_003E.iClickList > -1)
			{
				GUI.Label(obj._003C60_003A_003C_003ETHIS_003E.rectDataBoxGuide, "", style2);
				GUILayout.BeginArea(obj._003C60_003A_003C_003ETHIS_003E.rectDataBoxGuideBack);
				obj._003C60_003A_003C_003ETHIS_003E.vSubScrollPos = GUILayout.BeginScrollView(obj._003C60_003A_003C_003ETHIS_003E.vSubScrollPos, GUILayout.Height(obj._003C60_003A_003C_003ETHIS_003E.rectDataBoxGuideBack.height));
				Color color11 = GUI.color;
				Color color9 = new Color(0.1f, 0.1f, 0.1f);
				GUI.color = color9;
				GUILayout.Label(obj._003C60_003A_003C_003ETHIS_003E.strSubjectData);
				GUI.color = color11;
				GUILayout.EndScrollView();
				GUILayout.EndArea();
			}
			else
			{
				GUIStyle style4 = obj._003C60_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin.GetStyle("label");
				Color color12 = new Color(0.8f, 1f, 1f);
				GUI.color = color12;
				GUI.Label(obj._003C60_003A_003C_003ETHIS_003E.rectDataBoxGuideBack, TextManager.GetStr("There is no message selected."), gUIStyle);
			}
		}
		else
		{
			int num = 0;
			if (obj._003C60_003A_003C_003ETHIS_003E.iUserMailNums > 0)
			{
				GUI.color = Color.yellow;
				string text3 = TextManager.GetStr("FROM") + ": ";
				GUI.Label(obj._003C60_003A_003C_003ETHIS_003E.rectFrom, text3);
				Color color13 = new Color(0.8f, 1f, 1f);
				Color color14 = (GUI.color = color13);
				GUI.color = color14;
				text3 = obj._003C60_003A_003C_003ETHIS_003E.userEmail[obj._003C60_003A_003C_003ETHIS_003E.iClickList].szFirstName;
				List<sBuddyBaseInfo>.Enumerator enumerator = obj._003C60_003A_003C_003ETHIS_003E.buddyList.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						sBuddyBaseInfo current = enumerator.Current;
						if (current.iPCUID > 0 && current.iPCUID == obj._003C60_003A_003C_003ETHIS_003E.userEmail[obj._003C60_003A_003C_003ETHIS_003E.iClickList].iFromPCUID && current.iNameCheckFlag != 1)
						{
							text3 = TextManager.GetStr("Player") + " " + current.iPCUID;
						}
					}
				}
				finally
				{
					enumerator.Dispose();
				}
				GUI.Label(obj._003C60_003A_003C_003ETHIS_003E.rectFromName, text3, gUIStyle2);
				GUI.color = Color.yellow;
				text3 = TextManager.GetStr("Subject") + ": ";
				GUI.Label(obj._003C60_003A_003C_003ETHIS_003E.rectSubject, text3);
				color14 = new Color(0.8f, 1f, 1f);
				Color color16 = (GUI.color = color14);
				GUI.color = color16;
				text3 = obj._003C60_003A_003C_003ETHIS_003E.userEmail[obj._003C60_003A_003C_003ETHIS_003E.iClickList].szSubject;
				if (obj._003C60_003A_003C_003ETHIS_003E.mInventoryManagerScript.baseStatus.CheckSpecialState(64))
				{
					text3 = TextManager.GetStr("Text Unavailable");
				}
				GUI.Label(obj._003C60_003A_003C_003ETHIS_003E.rectSubjectName, text3, gUIStyle2);
				GUI.color = Color.yellow;
				text3 = TextManager.GetStr("RECEIVED") + ": ";
				GUI.Label(obj._003C60_003A_003C_003ETHIS_003E.rectReceived, text3);
				color16 = new Color(0.8f, 1f, 1f);
				Color color18 = (GUI.color = color16);
				GUI.color = color18;
				text3 = obj._003C60_003A_003C_003ETHIS_003E.GetDate(obj._003C60_003A_003C_003ETHIS_003E.userEmail[obj._003C60_003A_003C_003ETHIS_003E.iClickList].SendTime);
				GUI.Label(obj._003C60_003A_003C_003ETHIS_003E.rectReceivedDay, text3, gUIStyle2);
			}
			GUI.color = Color.white;
			if (obj._003C60_003A_003C_003ETHIS_003E.iUserMailNums > 0 && obj._003C60_003A_003C_003ETHIS_003E.bReadEmail && (obj._003C60_003A_003C_003ETHIS_003E.emailsucc.iEmailIndex > 0 || obj._003C60_003A_003C_003ETHIS_003E.emailsucc.iCash > 0))
			{
				if (Input.GetMouseButtonUp(1))
				{
					Logger.Log("Input.GetMouseButtonUp");
					for (int i = 0; i < 4; i++)
					{
						Rect position9 = new Rect(obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.x + obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.width * (float)i, obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.y, obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.width, obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.height);
						if (!GUI.Button(position9, "", obj._003C60_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFGuiSkin.button))
						{
							continue;
						}
						Logger.Log("Input.GetMouseButtonUp1 " + i);
						if (obj._003C60_003A_003C_003ETHIS_003E.emailsucc.aItem[i].iID <= 0)
						{
							continue;
						}
						Logger.Log("Input.GetMouseButtonUp2 " + i);
						cnEvent cnEvent2 = new cnEvent(5, 16, 6);
						cnEvent.SendEvent(cnEvent2, 1, 0);
						num = (int)cnEvent2[0];
						if (num >= 0)
						{
							Logger.Log("Input.GetMouseButtonUp3 " + i);
							cnEvent2 = new cnEvent(2, 3, 6);
							if (!obj._003C60_003A_003C_003ETHIS_003E.bDownButton)
							{
								cnEvent.SendEvent(cnEvent2, i + 1, num, null);
							}
							obj._003C60_003A_003C_003ETHIS_003E.bDownButton = true;
						}
					}
				}
				GUI.color = Color.white;
				bool flag = false;
				_ = 182;
				_003C_003Ec__CompilerGenerated350 obj2 = new _003C_003Ec__CompilerGenerated350();
				obj2._003C280_003Ascope60_003E = obj;
				obj2._003C280_003Ai_003E = 0;
				while (obj2._003C280_003Ai_003E < 4)
				{
					InventoryManagerScript.PlayerInventoryItem playerInventoryItem = obj._003C60_003A_003C_003ETHIS_003E.mInventoryManagerScript.PlayerInventoryList.Find(obj2._003COnSub_003Ec__351<InventoryManagerScript.PlayerInventoryItem>);
					if (playerInventoryItem != null)
					{
						GUIStyle style5 = obj._003C60_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlot;
						if ((playerInventoryItem.ItemType <= InventoryManagerScript.sItemType.eItemType_Back || playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_Vehicle) && !obj._003C60_003A_003C_003ETHIS_003E.mInventoryManagerScript.EnableEquip((int)playerInventoryItem.ItemType, playerInventoryItem.iID, playerInventoryItem.iOpt))
						{
							style5 = obj._003C60_003A_003C_003ETHIS_003E.mInventoryManagerScript.redItemBox;
						}
						if (obj._003C60_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0 && obj._003C60_003A_003C_003ETHIS_003E.mInventoryManagerScript.mActiveDragItem.SlotID == obj2._003C280_003Ai_003E)
						{
							Color color18 = new Color(1f, 1f, 1f, 0.5f);
							GUI.color = color18;
							InventoryManagerScript inventoryManagerScript = obj._003C60_003A_003C_003ETHIS_003E.mInventoryManagerScript;
							Rect position10 = new Rect(obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.x + obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.width * (float)obj2._003C280_003Ai_003E, obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.y, obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.width, obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.height);
							inventoryManagerScript.DragButton(position10, new GUIContent(playerInventoryItem.icon), style5, playerInventoryItem, mIsDraggable: true, mIsDropTarget: false, InventoryManagerScript.sItemType.eItemType_General);
							if (playerInventoryItem.ItemType < InventoryManagerScript.sItemType.eItemType_Head)
							{
								short num2 = (short)((playerInventoryItem.iOpt >> 16) & 0xFFFF);
								if (localized.combine == eCombine.eUse && num2 > 0)
								{
									Rect position11 = new Rect(obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.x + obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.width * (float)obj2._003C280_003Ai_003E + 36f, obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.y + 36f, 26f, 26f);
									GUI.Label(position11, "", "combi");
								}
								if (localized.korEnchant == eKorEnchant.eUse && (playerInventoryItem.iOpt & 0xFFFF) > 1)
								{
									int num3 = playerInventoryItem.iOpt & 0xFFFF;
									num3--;
									Rect position12 = new Rect(obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.x + obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.width * (float)obj2._003C280_003Ai_003E, obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.y + 55f, 25f, 12f);
									GUI.Label(position12, "+" + num3, "enchantlevel");
								}
							}
							Color color20 = new Color(1f, 1f, 1f);
							GUI.color = color20;
						}
						else
						{
							InventoryManagerScript inventoryManagerScript2 = obj._003C60_003A_003C_003ETHIS_003E.mInventoryManagerScript;
							Rect position13 = new Rect(obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.x + obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.width * (float)obj2._003C280_003Ai_003E, obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.y, obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.width, obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.height);
							inventoryManagerScript2.DragButton(position13, new GUIContent(playerInventoryItem.icon), style5, playerInventoryItem, mIsDraggable: true, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_General);
							if (playerInventoryItem.ItemType < InventoryManagerScript.sItemType.eItemType_Head)
							{
								short num4 = (short)((playerInventoryItem.iOpt >> 16) & 0xFFFF);
								if (localized.combine == eCombine.eUse && num4 > 0)
								{
									Rect position14 = new Rect(obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.x + obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.width * (float)obj2._003C280_003Ai_003E + 36f, obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.y + 36f, 26f, 26f);
									GUI.Label(position14, "", "combi");
								}
								if (localized.korEnchant == eKorEnchant.eUse && (playerInventoryItem.iOpt & 0xFFFF) > 1)
								{
									int num5 = playerInventoryItem.iOpt & 0xFFFF;
									num5--;
									Rect position15 = new Rect(obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.x + obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.width * (float)obj2._003C280_003Ai_003E, obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.y + 55f, 25f, 12f);
									GUI.Label(position15, "+" + num5, "enchantlevel");
								}
							}
						}
						if (playerInventoryItem.ItemType == InventoryManagerScript.sItemType.eItemType_General)
						{
							Rect position16 = new Rect(obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.x + obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.width * (float)obj2._003C280_003Ai_003E + 5f, obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.y + 5f, obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.width, obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.height);
							GUI.Label(position16, playerInventoryItem.iOpt.ToString());
						}
						flag = true;
					}
					else if (obj._003C60_003A_003C_003ETHIS_003E.mInventoryManagerScript.mDraggedControlID > 0)
					{
						Color backgroundColor = new Color(0.7f, 0.7f, 0.7f);
						GUI.backgroundColor = backgroundColor;
						InventoryManagerScript inventoryManagerScript3 = obj._003C60_003A_003C_003ETHIS_003E.mInventoryManagerScript;
						Rect position17 = new Rect(obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.x + obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.width * (float)obj2._003C280_003Ai_003E, obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.y, obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.width, obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.height);
						inventoryManagerScript3.DragButton(position17, new GUIContent(""), obj._003C60_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(14, obj2._003C280_003Ai_003E, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: false, InventoryManagerScript.sItemType.eItemType_General);
						Color backgroundColor2 = new Color(1f, 1f, 1f);
						GUI.backgroundColor = backgroundColor2;
					}
					else
					{
						InventoryManagerScript inventoryManagerScript4 = obj._003C60_003A_003C_003ETHIS_003E.mInventoryManagerScript;
						Rect position18 = new Rect(obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.x + obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.width * (float)obj2._003C280_003Ai_003E, obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.y, obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.width, obj._003C60_003A_003C_003ETHIS_003E.rectItemBox.height);
						inventoryManagerScript4.DragButton(position18, new GUIContent(""), obj._003C60_003A_003C_003ETHIS_003E.mInventoryManagerScript.FFSlotEmpty, new InventoryManagerScript.PlayerInventoryItem(14, obj2._003C280_003Ai_003E, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: false, InventoryManagerScript.sItemType.eItemType_General);
					}
					obj2._003C280_003Ai_003E++;
				}
				GUI.Label(obj._003C60_003A_003C_003ETHIS_003E.rectTaros, TextManager.GetStr("TAROS") + " : " + obj._003C60_003A_003C_003ETHIS_003E.emailsucc.iCash);
				if (obj._003C60_003A_003C_003ETHIS_003E.userEmail[obj._003C60_003A_003C_003ETHIS_003E.iClickList].iItemCandyFlag > 0 && obj._003C60_003A_003C_003ETHIS_003E.emailsucc.iEmailIndex == obj._003C60_003A_003C_003ETHIS_003E.userEmail[obj._003C60_003A_003C_003ETHIS_003E.iClickList].iEmailIndex && !flag && obj._003C60_003A_003C_003ETHIS_003E.emailsucc.iCash == 0)
				{
					Logger.Log("bitem icash " + flag + " " + obj._003C60_003A_003C_003ETHIS_003E.emailsucc.iCash);
					obj._003C60_003A_003C_003ETHIS_003E.userEmail[obj._003C60_003A_003C_003ETHIS_003E.iClickList].iItemCandyFlag = 0;
				}
				GUI.Label(obj._003C60_003A_003C_003ETHIS_003E.rectDataBoxGuide2, "", style2);
				GUILayout.BeginArea(obj._003C60_003A_003C_003ETHIS_003E.rectDataBoxGuideBack2);
				obj._003C60_003A_003C_003ETHIS_003E.vSubScrollPos = GUILayout.BeginScrollView(obj._003C60_003A_003C_003ETHIS_003E.vSubScrollPos, GUILayout.Width(obj._003C60_003A_003C_003ETHIS_003E.rectDataBoxGuideBack2.width), GUILayout.Height(obj._003C60_003A_003C_003ETHIS_003E.rectDataBoxGuideBack2.height));
				string str = obj._003C60_003A_003C_003ETHIS_003E.strSubjectData;
				if (obj._003C60_003A_003C_003ETHIS_003E.mInventoryManagerScript.baseStatus.CheckSpecialState(64))
				{
					str = TextManager.GetStr("Text Unavailable");
				}
				Color color21 = GUI.color;
				Color color22 = new Color(0.1f, 0.1f, 0.1f);
				GUI.color = color22;
				GUILayout.TextArea(str);
				GUI.color = color21;
				GUILayout.EndScrollView();
				GUILayout.EndArea();
			}
			else
			{
				color = GUI.color;
				Color color23 = new Color(0.8f, 1f, 1f);
				GUI.color = color23;
				GUI.Label(obj._003C60_003A_003C_003ETHIS_003E.rectDataBoxGuideBack, TextManager.GetStr("There is no message selected."), gUIStyle);
			}
		}
		GUI.color = color;
		obj._003C60_003A_003C_003ETHIS_003E.DoSubBut();
		GUI.EndGroup();
	}

	public void ComEmail()
	{
		strSubjectData = "";
		iClickList = 0;
		iCurGuideMailPage = 0;
		bNext = false;
		bPrev = false;
		cnEvent sendevent = new cnEvent(2, 3, 1);
		cnEvent.SendEvent(sendevent);
		bComEmail = true;
		iClickList = 0;
		OnClick(0);
	}

	private void DoListBut()
	{
		Color color = GUI.color;
		GUIStyle style = mInventoryManagerScript.FFGuiSkin.GetStyle("blankbox");
		GUIStyle style2 = mInventoryManagerScript.FFGuiSkin.GetStyle("mailprevbut");
		GUIStyle style3 = mInventoryManagerScript.FFGuiSkin.GetStyle("mailnextbut");
		if (bComEmail)
		{
			if (rectPlayerTabBut.Contains(Event.current.mousePosition))
			{
				GUI.DrawTexture(rectPlayerTab, textUserButOver);
			}
			else
			{
				GUI.DrawTexture(rectPlayerTab, textUserBut);
			}
			Rect position = new Rect(0f, 0f, rectListBack.width, rectListBack.height);
			GUI.DrawTexture(position, textEmailList);
			if (GUI.Button(rectPlayerTabBut, TextManager.GetStr("PLAYER EMAIL"), style))
			{
				if (bComEmail)
				{
					strSubjectData = "";
					iClickList = 0;
					iUserEmailPage = 1;
					bPrev = false;
					bNext = false;
					cnEvent sendevent = new cnEvent(2, 3, 2);
					if (!bDownButton)
					{
						cnEvent.SendEvent(sendevent, (sbyte)iUserEmailPage);
					}
					bDownButton = true;
				}
				SoundUtil.Playsound("Tab_Click01");
				bComEmail = false;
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
			if (bPrev)
			{
				if (GUI.Button(rectPrevBut, TextManager.GetStr("PREVIOUS") + " 5", style2))
				{
					iCurGuideMailPage--;
					if (iCurGuideMailPage < 0)
					{
						iCurGuideMailPage = 0;
					}
					OnClick(0);
				}
			}
			else
			{
				bool flag = GUI.enabled;
				GUI.enabled = false;
				GUI.Button(rectPrevBut, TextManager.GetStr("PREVIOUS") + " 5", style2);
				GUI.enabled = flag;
			}
			if (bNext)
			{
				if (GUI.Button(rectNextBut, TextManager.GetStr("NEXT") + " 5", style3))
				{
					iCurGuideMailPage++;
					OnClick(0);
				}
			}
			else
			{
				bool flag2 = GUI.enabled;
				GUI.enabled = false;
				GUI.Button(rectNextBut, TextManager.GetStr("NEXT") + " 5", style3);
				GUI.enabled = flag2;
			}
			GUI.Button(rectGuideTabBut, TextManager.GetStr("GUIDE EMAIL"), style);
			if (rectPlayerTabBut.Contains(Event.current.mousePosition))
			{
				GUI.color = Color.black;
				GUI.Button(rectPlayerTabBut, TextManager.GetStr("PLAYER EMAIL"), style);
				GUI.color = color;
			}
			else
			{
				GUI.Button(rectPlayerTabBut, TextManager.GetStr("PLAYER EMAIL"), style);
			}
			return;
		}
		Rect position2 = new Rect(0f, 0f, rectListBack.width, rectListBack.height);
		GUI.DrawTexture(position2, textEmailList);
		if (rectGuideTabBut.Contains(Event.current.mousePosition))
		{
			GUI.DrawTexture(rectGuideTab, textGuideButOver);
		}
		else
		{
			GUI.DrawTexture(rectGuideTab, textGuideBut);
		}
		GUI.DrawTexture(rectGuideTabBack, textUserTabBack);
		if (GUI.Button(rectGuideTabBut, TextManager.GetStr("GUIDE EMAIL"), style))
		{
			if (!bComEmail)
			{
				ComEmail();
			}
			SoundUtil.Playsound("Tab_Click01");
		}
		if (bPrev)
		{
			if (GUI.Button(rectPrevBut, TextManager.GetStr("PREVIOUS") + " 5", style2))
			{
				iUserEmailPage--;
				if (iUserEmailPage < 1)
				{
					iUserEmailPage = 1;
				}
				cnEvent sendevent = new cnEvent(2, 3, 2);
				if (!bDownButton)
				{
					cnEvent.SendEvent(sendevent, (sbyte)iUserEmailPage);
				}
				bDownButton = true;
			}
		}
		else
		{
			bool flag3 = GUI.enabled;
			GUI.enabled = false;
			GUI.Button(rectPrevBut, TextManager.GetStr("PREVIOUS") + " 5", style2);
			GUI.enabled = flag3;
		}
		if (bNext)
		{
			if (GUI.Button(rectNextBut, TextManager.GetStr("NEXT") + " 5", style3))
			{
				iUserEmailPage++;
				if (iUserEmailPage > 4)
				{
					iUserEmailPage = 4;
				}
				cnEvent sendevent = new cnEvent(2, 3, 2);
				if (!bDownButton)
				{
					cnEvent.SendEvent(sendevent, (sbyte)iUserEmailPage);
				}
				bDownButton = true;
			}
		}
		else
		{
			bool flag4 = GUI.enabled;
			GUI.enabled = false;
			GUI.Button(rectNextBut, TextManager.GetStr("NEXT") + " 5", style3);
			GUI.enabled = flag4;
		}
		GUI.Button(rectPlayerTabBut, TextManager.GetStr("PLAYER EMAIL"), style);
		if (rectGuideTabBut.Contains(Event.current.mousePosition))
		{
			GUI.color = Color.black;
			GUI.Button(rectGuideTabBut, TextManager.GetStr("GUIDE EMAIL"), style);
			GUI.color = color;
		}
		else
		{
			GUI.Button(rectGuideTabBut, TextManager.GetStr("GUIDE EMAIL"), style);
		}
	}

	private void DoSubBut()
	{
		GUIStyle style = mInventoryManagerScript.FFGuiSkin.GetStyle("emailRedBut");
		GUIStyle style2 = mInventoryManagerScript.FFGuiSkin.GetStyle("RedButton");
		GUIStyle gUIStyle = new GUIStyle(GUI.skin.button);
		gUIStyle.font = GUI.skin.label.font;
		GUIStyle gUIStyle2 = new GUIStyle(style2);
		gUIStyle2.font = GUI.skin.label.font;
		if (bComEmail)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		if (iUserMailNums > 0 && GUI.Button(rectDeleteBuddyBut, TextManager.GetStr("REMOVE BUDDY"), gUIStyle2))
		{
			if (bReadEmail && emailsucc.iEmailIndex > 0)
			{
				cnEvent sendevent = new cnEvent(2, 3, 5);
				if (!bDownButton)
				{
					cnEvent.SendEvent(sendevent, userEmail[iClickList].szFirstName, userEmail[iClickList].szLastName);
				}
				bDownButton = true;
				SoundUtil.ButtonSound();
			}
			else
			{
				SoundUtil.ButtonSound();
			}
		}
		if (iUserMailNums > 0 || (bReadEmail && emailsucc.iCash > 0))
		{
			if (GUI.Button(rectAllItemBut, TextManager.GetStr("ACCEPT ALL ITEMS"), gUIStyle))
			{
				sItemBase[] aItem = emailsucc.aItem;
				int num3 = aItem.Length;
				for (int i = 0; i < num3; i++)
				{
					sItemBase sItemBase2 = aItem[i];
					if (sItemBase2.iID > 0)
					{
						num++;
					}
				}
				if (num > 0)
				{
					cnEvent sendevent = new cnEvent(5, 16, 5);
					cnEvent.SendEvent(sendevent, 1, 0);
					num2 = (int)sendevent[0];
					if (num2 >= num)
					{
						ArrayList arrayList = (ArrayList)sendevent[1];
						sendevent = new cnEvent(2, 3, 6);
						if (!bDownButton)
						{
							cnEvent.SendEvent(sendevent, -1, 0, arrayList);
						}
						bDownButton = true;
					}
					else
					{
						cnSystemMessageManager.SendSystemMessageBox(gameObject, 178, "", "", (string[])null);
					}
				}
				else
				{
					cnSystemMessageManager.SendSystemMessageBox(gameObject, 179, "", "", (string[])null);
				}
				SoundUtil.ButtonSound();
			}
			if (GUI.Button(rectTarosBut, TextManager.GetStr("ACCEPT TAROS"), gUIStyle))
			{
				if (bReadEmail && emailsucc.iEmailIndex > 0 && emailsucc.iCash > 0)
				{
					cnEvent sendevent = new cnEvent(2, 3, 7);
					if (!bDownButton)
					{
						cnEvent.SendEvent(sendevent);
					}
					bDownButton = true;
				}
				SoundUtil.ButtonSound();
			}
		}
		if (iUserMailNums > 0 && GUI.Button(rectDeleteEmailBut, TextManager.GetStr("DELETE"), gUIStyle2))
		{
			Logger.Log("Delete Mail 1");
			if (bReadEmail && emailsucc.iEmailIndex > 0)
			{
				Logger.Log("Delete Mail 2");
				cnEvent sendevent = new cnEvent(2, 3, 8);
				if (!bDownButton)
				{
					cnEvent.SendEvent(sendevent);
				}
				bDownButton = true;
				SoundUtil.ButtonSound();
			}
			else
			{
				SoundUtil.ButtonSound();
			}
		}
		if (iUserMailNums <= 0 || !GUI.Button(rectReplyBut, TextManager.GetStr("REPLY"), gUIStyle))
		{
			return;
		}
		if (bReadEmail && emailsucc.iEmailIndex > 0)
		{
			for (int j = 0; j < 5; j++)
			{
				if (userEmail[j].iEmailIndex == emailsucc.iEmailIndex)
				{
					cnEvent sendevent = new cnEvent(2, 3, 9);
					if (!bDownButton)
					{
						cnEvent.SendEvent(sendevent, userEmail[j].iFromPCUID, userEmail[j].szFirstName);
					}
					bDownButton = true;
					break;
				}
			}
		}
		SoundUtil.ButtonSound();
	}

	public void Scroll(float fVal)
	{
		fVal = Mathf.Clamp(fVal, -30f, 30f);
		vSubScrollPos.y -= fVal;
		vSubScrollPos2.y -= fVal;
	}
}

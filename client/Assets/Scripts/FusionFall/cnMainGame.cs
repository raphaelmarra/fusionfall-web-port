using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

public class cnMainGame : MonoBehaviour
{
	public enum FuncType
	{
		HideMenu,
		ShowMenu,
		InputEnable,
		SetWayPoint,
		CreatePlayer,
		ReceivePacket,
		NewMapName,
		MobInfo,
		MiniMapViewMob,
		MiniMapViewShiny,
		MiniMapViewWaypt,
		SendToTutorialEvent,
		SendToTutorialPacket,
		InitTutorial,
		RewardItem,
		RewardFM,
		UpdateSkillBuffIcon,
		UpdateSkillCashBuffIcon,
		UpdateSkillBuffIconForNPC,
		SetNewMail,
		HideMainMenu,
		ShinyPickupSucc,
		QuestItemDisplay,
		ForceShowNanoMenu,
		ToQuitLogOut,
		ToCharacter,
		ToQuit,
		TaskEnd,
		NanoWheelGumBallUpdate,
		NanoWheelUpdate,
		UpsellCall,
		ToTimeOutQuit,
		ToDuplicateOut,
		Max
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated85 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal cnMainGame _003C86_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		object IEnumerator<object>.Current
		{
			get
			{
				if (_0024PC <= 0)
				{
					throw new InvalidOperationException();
				}
				return _0024current;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				if (_0024PC <= 0)
				{
					throw new InvalidOperationException();
				}
				return _0024current;
			}
		}

		public _003C_003Ec__CompilerGenerated85(int _0024PC, cnMainGame parent)
		{
			this._0024PC = _0024PC;
			_003C86_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
				case 1:
					if (!AssetLoader.IsReadyFor(AssetLoader.Mode.Tutorial))
					{
						_0024current = 0;
						_0024PC = 1;
						return true;
					}
					_003C86_003A_003C_003ETHIS_003E.HUD.SendMessage("LoadAssets");
					_003C86_003A_003C_003ETHIS_003E.HUD.SendMessage("SetAvatar", _003C86_003A_003C_003ETHIS_003E.myuser);
					_0024PC = -1;
					break;
				}
				return false;
			}
			catch
			{
				//try-fault
				Dispose();
				throw;
			}
		}

		public void Dispose()
		{
			switch (_0024PC)
			{
			case 0:
			case 1:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated86 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated424
		{
			internal cnEvent _003C318_003AsendEvent_003E;
		}

		internal int _003C87_003AiReturn_003E;

		internal cnMainGame _003C87_003A_003C_003ETHIS_003E;

		internal string _003C87_003AfuncName_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated424 _003C87_003Ascope318_003E;

		object IEnumerator<object>.Current
		{
			get
			{
				if (_0024PC <= 0)
				{
					throw new InvalidOperationException();
				}
				return _0024current;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				if (_0024PC <= 0)
				{
					throw new InvalidOperationException();
				}
				return _0024current;
			}
		}

		public _003C_003Ec__CompilerGenerated86(int _0024PC, cnMainGame parent)
		{
			this._0024PC = _0024PC;
			_003C87_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C87_003AiReturn_003E = 0;
					_ = 247;
					_003C87_003Ascope318_003E = new _003C_003Ec__CompilerGenerated424();
					_003C87_003Ascope318_003E._003C318_003AsendEvent_003E = new cnEvent(2, 27);
					cnEvent.SendEvent(_003C87_003Ascope318_003E._003C318_003AsendEvent_003E);
					_003C87_003AiReturn_003E = (int)_003C87_003Ascope318_003E._003C318_003AsendEvent_003E[0];
					goto case 1;
				case 1:
					if (_003C87_003AiReturn_003E != 11000)
					{
						cnEvent.SendEvent(_003C87_003Ascope318_003E._003C318_003AsendEvent_003E);
						_003C87_003AiReturn_003E = (int)_003C87_003Ascope318_003E._003C318_003AsendEvent_003E[0];
						_0024current = new WaitForSeconds(0.05f);
						_0024PC = 1;
						return true;
					}
					_003C87_003A_003C_003ETHIS_003E.HUD.SendMessage(_003C87_003AfuncName_003E);
					_0024PC = -1;
					break;
				}
				return false;
			}
			catch
			{
				//try-fault
				Dispose();
				throw;
			}
		}

		public void Dispose()
		{
			switch (_0024PC)
			{
			case 0:
			case 1:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	public delegate void ManagerFunc(cnEvent myevent);

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[33];

	public GameObject HUD;

	private cnNanoWheel nanowheel;

	private cntutorialscript tutorial;

	public static string OwnName = "MainGame";

	private GameObject pGManager;

	private bool bInputEnable = true;

	private bool bMenuMode;

	private int iHideMainMenu;

	private CnGuiMonster_info mobinfo;

	private CnGuiCharacter_info char_info;

	private Transform myuser;

	private Status myStatus;

	private cnOwnAvatarStatus myowstatus;

	private CnGuiChat chat_ui;

	private cnDisplayMapName mapName;

	private void Awake()
	{
		transform.name = OwnName;
		GameObject gameObject = GameObject.Find(HUD.name);
		if (gameObject == null)
		{
			gameObject = UnityEngine.Object.Instantiate((UnityEngine.Object)HUD) as GameObject;
		}
		HUD = gameObject;
		HUD.transform.parent = transform;
		mapName = GetComponent(typeof(cnDisplayMapName)) as cnDisplayMapName;
		mobinfo = HUD.GetComponent(typeof(CnGuiMonster_info)) as CnGuiMonster_info;
		nanowheel = HUD.GetComponent(typeof(cnNanoWheel)) as cnNanoWheel;
		chat_ui = HUD.GetComponent(typeof(CnGuiChat)) as CnGuiChat;
		char_info = HUD.GetComponent(typeof(CnGuiCharacter_info)) as CnGuiCharacter_info;
		tutorial = GetComponent(typeof(cntutorialscript)) as cntutorialscript;
		arrayCallFunc[0] = HideMenu;
		arrayCallFunc[1] = ShowMenu;
		arrayCallFunc[2] = ReceiveInputEnable;
		arrayCallFunc[3] = ReceiveWayPoint;
		arrayCallFunc[4] = ReceiveCreatePlayer;
		arrayCallFunc[5] = ReceivePacket;
		arrayCallFunc[6] = ReceiveNewMapName;
		arrayCallFunc[7] = ReceiveMobInfo;
		arrayCallFunc[8] = ReceiveMinimapMob;
		arrayCallFunc[9] = ReceiveMinimapShiny;
		arrayCallFunc[10] = ReceiveMinimapWayPoint;
		arrayCallFunc[11] = ReceiveSendToTutorial;
		arrayCallFunc[12] = ReceiveSendToTutorialPacket;
		arrayCallFunc[13] = ReceiveInitTutorial;
		arrayCallFunc[14] = ReceiveRewardItem;
		arrayCallFunc[15] = ReceiveRewardFM;
		arrayCallFunc[16] = ReceiveUpdateSkillBuff;
		arrayCallFunc[17] = ReceiveUpdateSkillCashBuff;
		arrayCallFunc[18] = ReceiveUpdateSkillBuffForNPC;
		arrayCallFunc[19] = ReceiveNewMail;
		arrayCallFunc[20] = HideMainMenu;
		arrayCallFunc[21] = ReceiveShiny;
		arrayCallFunc[22] = ReceiveQuestItem;
		arrayCallFunc[23] = ReceiveForceShowNanoMenu;
		arrayCallFunc[24] = ReceiveToQuitLogOut;
		arrayCallFunc[25] = ReceiveToCharacter;
		arrayCallFunc[26] = ReceiveToQuit;
		arrayCallFunc[27] = ReceiveTaskEnd;
		arrayCallFunc[28] = ReceiveNanoWheelGumBallUpdate;
		arrayCallFunc[29] = ReceiveNanoWheelUpdate;
		arrayCallFunc[30] = CheckUpsell;
		arrayCallFunc[31] = ReceiveToTimeOutQuit;
		arrayCallFunc[32] = ReceiveToDuplicateOut;
	}

	private void OnGUI()
	{
		GUI.enabled = true;
		GUI.depth = 10;
		GUI.color = Color.white;
		mapName.OnOwnGUI();
		GUI.enabled = true;
		GUI.color = Color.white;
		if (chat_ui.enabled)
		{
			chat_ui.OnOwnGUI();
		}
		GUI.enabled = true;
		GUI.color = Color.white;
		GUI.depth = 10;
		if (char_info.enabled)
		{
			char_info.OnOwnGUI();
		}
		GUI.enabled = true;
		GUI.color = Color.white;
	}

	private void ReceiveTaskEnd(cnEvent myevent)
	{
		cnGUINanocom cnGUINanocom2 = HUD.GetComponent(typeof(cnGUINanocom)) as cnGUINanocom;
		cnGUINanocom2.ReceiveTaskEnd();
	}

	private void ReceiveRewardItem(cnEvent myevent)
	{
		if (myevent.GetCount() > 0)
		{
			sItemReward item = (sItemReward)myevent[0];
			mapName.RewardItem(item);
		}
		else
		{
			mapName.RewardFull();
		}
	}

	private void ReceiveQuestItem(cnEvent myevent)
	{
		mapName.QuestItem((int)myevent[0], (int)myevent[1], (int)myevent[2]);
	}

	private void ReceiveShiny(cnEvent myevent)
	{
		sP_FE2CL_REP_SHINY_PICKUP_SUCC succ = (sP_FE2CL_REP_SHINY_PICKUP_SUCC)myevent[0];
		cnDisplayMapName cnDisplayMapName2 = GetComponent(typeof(cnDisplayMapName)) as cnDisplayMapName;
		cnDisplayMapName2.ShinyIcon(succ);
	}

	private void ReceiveRewardFM(cnEvent myevent)
	{
		sP_FE2CL_REP_REWARD_ITEM reward = (sP_FE2CL_REP_REWARD_ITEM)myevent[0];
		mapName.RewardFM(reward);
	}

	private void ReceiveInitTutorial(cnEvent myevent)
	{
		cntutorialscript cntutorialscript2 = GetComponent(typeof(cntutorialscript)) as cntutorialscript;
		cntutorialscript2.InitTutorial(myevent);
		GameObject manager = GlobalManager.GetManager(14);
		cnBuddySystemManager cnBuddySystemManager2 = manager.GetComponent(typeof(cnBuddySystemManager)) as cnBuddySystemManager;
		cnBuddySystemManager2.m_iBuddyListNum = 0;
	}

	private void ReceiveSendToTutorial(cnEvent myevent)
	{
		if (cntutorialscript.bTutorial)
		{
			cntutorialscript cntutorialscript2 = GetComponent(typeof(cntutorialscript)) as cntutorialscript;
			cntutorialscript2.RecieveEvent(myevent);
		}
	}

	private void ReceiveSendToTutorialPacket(cnEvent myevent)
	{
		if (cntutorialscript.bTutorial)
		{
			cntutorialscript cntutorialscript2 = GetComponent(typeof(cntutorialscript)) as cntutorialscript;
			cntutorialscript2.ReceiveProcessPacket(myevent);
		}
	}

	private void ReceiveNewMail(cnEvent myevent)
	{
		SoundUtil.Playsound("Email_Arrived");
		HUD.SendMessage("SetNewMail", (int)myevent[0]);
	}

	private void HideMenu(cnEvent myevent)
	{
		bInputEnable = false;
		Component[] components = HUD.GetComponents(typeof(Behaviour));
		Component[] array = components;
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			Behaviour behaviour = (Behaviour)array[i];
			behaviour.enabled = false;
		}
		SetAvatarInputEnable(bFlag: false);
	}

	private void ShowMenu(cnEvent myevent)
	{
		bInputEnable = true;
		Component[] components = HUD.GetComponents(typeof(Behaviour));
		Component[] array = components;
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			Behaviour behaviour = (Behaviour)array[i];
			behaviour.enabled = true;
		}
		if (!bMenuMode)
		{
			SetAvatarInputEnable(bFlag: true);
		}
	}

	private void HideMainMenu(cnEvent myevent)
	{
		Component[] components = HUD.GetComponents(typeof(Behaviour));
		Component[] array = components;
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			Behaviour behaviour = (Behaviour)array[i];
			behaviour.enabled = false;
		}
		iHideMainMenu = 1;
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
	}

	private void ReceiveNewMapName(cnEvent myevent)
	{
		if ((bool)mapName)
		{
			mapName.ReceiveNewMapName(myevent);
		}
	}

	private void ReceiveMinimapMob(cnEvent myevent)
	{
		cnGUINanocom cnGUINanocom2 = HUD.GetComponent(typeof(cnGUINanocom)) as cnGUINanocom;
		cnGUINanocom2.bViewMob = (bool)myevent[0];
	}

	private void ReceiveMinimapShiny(cnEvent myevent)
	{
		cnGUINanocom cnGUINanocom2 = HUD.GetComponent(typeof(cnGUINanocom)) as cnGUINanocom;
		cnGUINanocom2.bViewShiny = (bool)myevent[0];
	}

	private void ReceiveMinimapWayPoint(cnEvent myevent)
	{
		cnGUINanocom cnGUINanocom2 = HUD.GetComponent(typeof(cnGUINanocom)) as cnGUINanocom;
		cnGUINanocom2.bViewWayPoint = (bool)myevent[0];
		if (cnGUINanocom2.bViewWayPoint)
		{
			cnGUINanocom2.WayPointpt = (Vector3)myevent[1];
		}
		cnEvent cnEvent2 = new cnEvent(2, 4, 1);
		cnEvent2[0] = 15;
		cnEvent2[1] = cnGUINanocom2.bViewWayPoint;
		cnEvent2[2] = cnGUINanocom2.WayPointpt;
		cnEvent.SendEvent(cnEvent2);
	}

	private void ReceiveInputEnable(cnEvent myevent)
	{
		SetAvatarInputEnable((bool)myevent[0]);
	}

	private void ReceiveWayPoint(cnEvent myevent)
	{
		cnGUINanocom cnGUINanocom2 = HUD.GetComponent(typeof(cnGUINanocom)) as cnGUINanocom;
		cnGUINanocom2.ReceiveWayPoint(myevent);
		myevent.iReturn = 1;
	}

	private void ReceiveCreatePlayer(cnEvent FromEvent)
	{
		FromEvent.iReturn = 1;
		cnEvent cnEvent2 = new cnEvent();
		cnEvent2[0] = false;
		ReceiveMinimapWayPoint(cnEvent2);
		cnEvent2 = new cnEvent(5, 11);
		cnEvent2[0] = FromEvent[0];
		cnEvent.SendEvent(cnEvent2);
		myuser = (Transform)cnEvent2[0];
		Camera.main.SendMessage("SetAvatar", myuser);
		EpPlatformTrigger.SetPlayer(myuser);
		cnEvent2 = new cnEvent(12, 11);
		cnEvent2[0] = myuser;
		cnEvent.SendEvent(cnEvent2);
		mapName.SetAvatar(myuser);
		cnEvent2 = new cnEvent(13, 0);
		cnEvent2[0] = myuser;
		cnEvent.SendEvent(cnEvent2);
		SoundUtil.SetPlayer(myuser);
		cnEvent2 = new cnEvent(9, 8);
		cnEvent2[0] = myuser;
		cnEvent.SendEvent(cnEvent2);
		StartCoroutine("DelayLoadAssets");
		myStatus = myuser.GetComponent(typeof(Status)) as Status;
		myowstatus = myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		cnUpsell.bUpsellUpdate = false;
	}

	private IEnumerator DelayLoadAssets()
	{
		_ = 245;
		_003C_003Ec__CompilerGenerated85 obj = new _003C_003Ec__CompilerGenerated85(0, this);
		return obj;
	}

	private void ReceiveMobInfo(cnEvent myevent)
	{
		Transform transform = ((myevent.GetCount() <= 0) ? null : ((Transform)myevent[0]));
		mobinfo.MobInfo(transform);
		cnEvent cnEvent2 = new cnEvent();
		cnEvent2[0] = transform;
		myevent.iReturn = 1;
	}

	public void ReceivePacket(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		switch (csSocketData2.GetPacketType())
		{
		case 822083834u:
			HUD.SendMessage("ReceiveChannelInfo", csSocketData2);
			break;
		case 822083835u:
		{
			string value = "current channel: " + csSocketData2.GetStructT<sP_FE2CL_REP_PC_CHANNEL_NUM>(0).iChannelNum;
			HUD.SendMessage("ReceiveSystem", value);
			break;
		}
		case 822083836u:
		{
			cnSystemMessageManager.SetFocusOUt(focus: false);
			sP_FE2CL_REP_PC_WARP_CHANNEL_FAIL structT7 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_WARP_CHANNEL_FAIL>(0);
			string outstring = "";
			switch (structT7.iErrorCode)
			{
			case 1:
				outstring = "this code can only be used in freezone.";
				break;
			case 2:
				outstring = "you're already in the channel.";
				break;
			case 3:
				outstring = "the channel number is invalid.";
				break;
			case 4:
				outstring = "the channel is full.";
				break;
			}
			cnGUINanocom.SendMessageBox(gameObject, 0, outstring, 7, null, "", "");
			break;
		}
		case 822083837u:
		{
			cnSystemMessageManager.SetFocusOUt(focus: false);
			sP_FE2CL_REP_PC_WARP_CHANNEL_SUCC structT6 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_WARP_CHANNEL_SUCC>(0);
			cnEvent sendevent = new cnEvent(5, 7);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(4, 9);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(7, 3);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(6, 3);
			cnEvent.SendEvent(sendevent);
			break;
		}
		case 822083602u:
		{
			sP_FE2CL_REP_SEND_FREECHAT_MESSAGE_SUCC structT5 = csSocketData2.GetStructT<sP_FE2CL_REP_SEND_FREECHAT_MESSAGE_SUCC>(0);
			chat_ui.ReceiveChat(structT5);
			myEvent.iReturn = 1;
			break;
		}
		case 822083603u:
		{
			sP_FE2CL_REP_SEND_FREECHAT_MESSAGE_FAIL structT4 = csSocketData2.GetStructT<sP_FE2CL_REP_SEND_FREECHAT_MESSAGE_FAIL>(0);
			chat_ui.ReceiveChatFail(structT4);
			myEvent.iReturn = 1;
			break;
		}
		case 822083608u:
		{
			sP_FE2CL_REP_SEND_MENUCHAT_MESSAGE_SUCC structT3 = csSocketData2.GetStructT<sP_FE2CL_REP_SEND_MENUCHAT_MESSAGE_SUCC>(0);
			HUD.SendMessage("ReceiveMenuChat", structT3);
			break;
		}
		case 822083793u:
		{
			sP_FE2CL_PC_MOTD_LOGIN structT2 = csSocketData2.GetStructT<sP_FE2CL_PC_MOTD_LOGIN>(0);
			HUD.SendMessage("ReceiveMOTD", structT2);
			myEvent.iReturn = 1;
			break;
		}
		case 822083618u:
		case 822083620u:
		case 822083622u:
		case 822083623u:
		case 822083624u:
		case 822083625u:
		case 822083627u:
		case 822083634u:
		case 822083635u:
		case 822083711u:
			nanowheel.CheckNanoIcon();
			myEvent.iReturn = 1;
			break;
		case 822083754u:
			HUD.SendMessage("NewRingEvent");
			break;
		case 822083884u:
		{
			sP_FE2CL_GM_REP_REWARD_RATE_SUCC structT8 = csSocketData2.GetStructT<sP_FE2CL_GM_REP_REWARD_RATE_SUCC>(0);
			string[] array = new string[5] { "All", "Combat", "Quest", "Shiny", "EPRace" };
			for (int i = 1; i < structT8.afRewardRate_Taros.Length; i++)
			{
				CnGuiChat.AddEventString(1, "RewardRate " + array[i] + " Taros: " + structT8.afRewardRate_Taros[i] + ", FF: " + structT8.afRewardRate_FusionMatter[i]);
			}
			break;
		}
		default:
			if (cntutorialscript.bTutorial)
			{
				cntutorialscript cntutorialscript2 = GetComponent(typeof(cntutorialscript)) as cntutorialscript;
				cntutorialscript2.ReceivePacket(myEvent);
			}
			break;
		case 822083584u:
		{
			sP_FE2CL_ERROR structT = csSocketData2.GetStructT<sP_FE2CL_ERROR>(0);
			if (structT.iErrorCode == 2)
			{
				HUD.SendMessage("ReceiveSystem", "Error : Race already started");
			}
			else if (structT.iErrorCode == 3)
			{
				HUD.SendMessage("ReceiveSystem", "Error : No race map info");
			}
			else if (structT.iErrorCode == 4)
			{
				HUD.SendMessage("ReceiveSystem", "Error : Race NOT started");
			}
			else if (structT.iErrorCode == 5)
			{
				HUD.SendMessage("ReceiveSystem", "Error : Race Ring's local ID error");
			}
			else if (structT.iErrorCode == 6)
			{
				HUD.SendMessage("ReceiveSystem", "Error : Race Ring is not there");
			}
			else if (structT.iErrorCode == 7)
			{
				HUD.SendMessage("ReceiveSystem", "Error : Race Ring is too far away");
			}
			else if (structT.iErrorCode == 8)
			{
				HUD.SendMessage("ReceiveSystem", "Error : Race impossible. You are in a group");
			}
			else if (structT.iErrorCode == 9)
			{
				HUD.SendMessage("ReceiveSystem", "Error : GM : Target search type error");
			}
			else if (structT.iErrorCode == 10)
			{
				HUD.SendMessage("ReceiveSystem", "Error : GM : Target PC is null.");
			}
			else if (structT.iErrorCode == 11)
			{
				HUD.SendMessage("ReceiveSystem", "Error : GM :Map coord. error.");
			}
			else if (structT.iErrorCode == 12)
			{
				HUD.SendMessage("ReceiveSystem", "Error : GM : Target search type error");
			}
			else if (structT.iErrorCode == 13)
			{
				HUD.SendMessage("ReceiveSystem", "Error : GM : Target search type error");
			}
			else if (structT.iErrorCode == 14)
			{
				HUD.SendMessage("ReceiveSystem", "Error : GM : Target search type error");
			}
			else if (structT.iErrorCode == 15)
			{
				HUD.SendMessage("ReceiveSystem", "Error : GM : Target search type error");
			}
			else if (structT.iErrorCode == 16)
			{
				HUD.SendMessage("ReceiveSystem", "Error : GM : Target search type error");
			}
			else if (structT.iErrorCode == 17)
			{
				HUD.SendMessage("ReceiveSystem", "Error : GM : Target search type error");
			}
			break;
		}
		}
	}

	private void SetAvatarInputEnable(bool bFlag)
	{
		cnEvent cnEvent2 = new cnEvent();
		cnEvent2[0] = bFlag;
		Camera.main.SendMessage("SetInputEnable", cnEvent2);
		GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
		if (gameObject != null)
		{
			gameObject.SendMessage("SetInputEnable", cnEvent2);
			myStatus = gameObject.GetComponent(typeof(Status)) as Status;
		}
	}

	private void Start()
	{
		if (pGManager == null)
		{
			pGManager = GameObject.FindGameObjectWithTag("GlobalManager");
		}
		mobinfo.MobInfo(null);
		Screen.lockCursor = true;
		cnEvent sendevent = new cnEvent(11, 15);
		cnEvent.SendEvent(sendevent);
	}

	private void ShowNanoMenu(bool bFlag)
	{
		if (bMenuMode != bFlag)
		{
			bMenuMode = bFlag;
			if (bMenuMode)
			{
				Screen.lockCursor = false;
				SetAvatarInputEnable(bFlag: false);
			}
			else
			{
				Screen.lockCursor = true;
				SetAvatarInputEnable(bFlag: true);
			}
			HUD.SendMessage("SetViewMenu", bMenuMode);
		}
	}

	private void ForceShowNanoMenu(bool bFlag)
	{
		if (bMenuMode != bFlag)
		{
			bMenuMode = bFlag;
			if (bMenuMode)
			{
				Screen.lockCursor = false;
				SetAvatarInputEnable(bFlag: false);
			}
			else
			{
				Screen.lockCursor = true;
				SetAvatarInputEnable(bFlag: true);
			}
			HUD.SendMessage("ForceSetViewMenu", bMenuMode);
		}
	}

	private void Update()
	{
		if (GameFrame.myGameFrame.IsGameMode(eGameMode.MainGame) && !cntutorialscript.bTutorial)
		{
			CheckUpsell(null);
		}
		if (bInputEnable && !cnSystemMessageManager.IsSysPopUp())
		{
			if (GameFrame.bHelp)
			{
				Screen.lockCursor = false;
			}
			else
			{
				Screen.lockCursor = !bMenuMode;
			}
		}
		if (Input.GetKeyDown(KeyCode.Keypad1) && Application.isEditor)
		{
			sItemReward item = default;
			item.eIL = 1;
			item.sItem = default;
			item.sItem.iType = 9;
			mapName.RewardItem(item);
		}
		if (Input.GetKeyDown(KeyCode.Keypad2) && Application.isEditor)
		{
			sP_FE2CL_REP_REWARD_ITEM reward = new sP_FE2CL_REP_REWARD_ITEM
			{
				m_iBatteryN = 100,
				m_iBatteryW = 100,
				m_iCandy = 1000,
				m_iFusionMatter = 2000
			};
			mapName.RewardFM(reward);
		}
		if (Input.GetKeyDown(KeyCode.Keypad3) && Application.isEditor)
		{
			mapName.RewardFull();
		}
		if (Input.GetKeyDown(KeyCode.Keypad4) && Application.isEditor)
		{
			sP_FE2CL_REP_SHINY_PICKUP_SUCC succ = new sP_FE2CL_REP_SHINY_PICKUP_SUCC
			{
				iSkillID = 1,
				eCSTB = 1
			};
			mapName.ShinyIcon(succ);
		}
		if (cnSystemMessageManager.IsSysPopUp() || Event.current.type != EventType.KeyUp || Event.current.keyCode != KeyCode.Return || iHideMainMenu <= 0 || !enabled)
		{
			return;
		}
		if (iHideMainMenu > 1)
		{
			Component[] components = HUD.GetComponents(typeof(Behaviour));
			Component[] array = components;
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				Behaviour behaviour = (Behaviour)array[i];
				behaviour.enabled = true;
			}
			iHideMainMenu = 0;
		}
		iHideMainMenu++;
	}

	private void ReceiveUpdateSkillBuff(cnEvent myevent)
	{
		CnGuiSkillBuffIcon cnGuiSkillBuffIcon = HUD.GetComponent(typeof(CnGuiSkillBuffIcon)) as CnGuiSkillBuffIcon;
		cnGuiSkillBuffIcon.UpdateIconList();
	}

	private void ReceiveUpdateSkillCashBuff(cnEvent myevent)
	{
		CnGuiSkillBuffIcon cnGuiSkillBuffIcon = HUD.GetComponent(typeof(CnGuiSkillBuffIcon)) as CnGuiSkillBuffIcon;
		cnGuiSkillBuffIcon.UpdateCashIconList();
	}

	private void ReceiveUpdateSkillBuffForNPC(cnEvent myevent)
	{
		Transform transform = (Transform)myevent[0];
		CnGuiSkillBuffIcon cnGuiSkillBuffIcon = HUD.GetComponent(typeof(CnGuiSkillBuffIcon)) as CnGuiSkillBuffIcon;
		if ((bool)cnGuiSkillBuffIcon && transform == mobinfo.InfoAvatar && mobinfo.displaytype == AvatarType.eMOB)
		{
			cnGuiSkillBuffIcon.UpdateIconListForNPC(transform);
		}
	}

	private void RecallOk(object obj)
	{
		int iGroupMemberID = (int)obj;
		cnEvent cnEvent2 = new cnEvent(3, 2);
		sP_CL2FE_REQ_WARP_USE_RECALL sP_CL2FE_REQ_WARP_USE_RECALL2 = new sP_CL2FE_REQ_WARP_USE_RECALL
		{
			iGroupMemberID = iGroupMemberID
		};
		csSocketData csSocketData2 = new csSocketData();
		csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_WARP_USE_RECALL)), 318767220);
		csSocketData2.SetStruct(sP_CL2FE_REQ_WARP_USE_RECALL2, 0);
		cnEvent2[0] = csSocketData2;
		cnEvent.SendEvent(cnEvent2);
		SoundUtil.Playsound("Recall_Warp");
		Transform player = UserContainer.GetPlayer();
		if ((bool)player)
		{
			Status status = player.GetComponent(typeof(Status)) as Status;
			AvatarUtil.MakeBullet(player, player, status.iRecallEffectBullet, 0);
			cnOwnAvatarStatus cnOwnAvatarStatus2 = player.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			cnOwnAvatarStatus2.bRecallLock = false;
			cnAvatarThirdPersonMove cnAvatarThirdPersonMove2 = player.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
			cnAvatarThirdPersonMove2.bEnableSendPacket = true;
		}
	}

	private void RecallNo(object obj)
	{
		int num = (int)obj;
		cnEvent cnEvent2 = new cnEvent(3, 2);
		sP_CL2FE_REQ_WARP_USE_RECALL sP_CL2FE_REQ_WARP_USE_RECALL2 = new sP_CL2FE_REQ_WARP_USE_RECALL
		{
			iGroupMemberID = 0
		};
		csSocketData csSocketData2 = new csSocketData();
		csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_WARP_USE_RECALL)), 318767220);
		csSocketData2.SetStruct(sP_CL2FE_REQ_WARP_USE_RECALL2, 0);
		cnEvent2[0] = csSocketData2;
		cnEvent.SendEvent(cnEvent2);
		Transform player = UserContainer.GetPlayer();
		if ((bool)player)
		{
			Status status = player.GetComponent(typeof(Status)) as Status;
			cnOwnAvatarStatus cnOwnAvatarStatus2 = player.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			cnOwnAvatarStatus2.bRecallLock = false;
			cnAvatarThirdPersonMove cnAvatarThirdPersonMove2 = player.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
			cnAvatarThirdPersonMove2.bEnableSendPacket = true;
		}
	}

	private void ReceiveForceShowNanoMenu(cnEvent myevent)
	{
		bool bFlag = (bool)myevent[0];
		ForceShowNanoMenu(bFlag);
	}

	private new IEnumerator SendMessage(string funcName)
	{
		_ = 246;
		_003C_003Ec__CompilerGenerated86 obj = new _003C_003Ec__CompilerGenerated86(0, this);
		obj._003C87_003AfuncName_003E = funcName;
		return obj;
	}

	private void ReceiveToQuitLogOut(cnEvent myevent)
	{
		cnEvent sendevent = new cnEvent(2, 28);
		cnEvent.SendEvent(sendevent, 10001);
		cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_EXIT
		{
			iID = myStatus.iID
		}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_EXIT)), iPackID: 318767106);
		chat_ui.ResetTab();
		StartCoroutine(SendMessage("OnToQuitLogOut"));
	}

	private void ReceiveToCharacter(cnEvent myevent)
	{
		cnEvent sendevent = new cnEvent(2, 28);
		cnEvent.SendEvent(sendevent, 10001);
		cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_EXIT
		{
			iID = myStatus.iID
		}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_EXIT)), iPackID: 318767106);
		chat_ui.ResetTab();
		StartCoroutine(SendMessage("OnToCharacter"));
	}

	private void ReceiveToShardWarp(cnEvent myevent)
	{
		cnEvent sendevent = new cnEvent(2, 28);
		cnEvent.SendEvent(sendevent, 10001);
		cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_EXIT
		{
			iID = myStatus.iID
		}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_EXIT)), iPackID: 318767106);
		chat_ui.ResetTab();
		StartCoroutine(SendMessage("OnToCharacter"));
	}

	private void ReceiveToQuit(cnEvent myevent)
	{
		cnEvent sendevent = new cnEvent(2, 28);
		cnEvent.SendEvent(sendevent, 10001);
		cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_EXIT
		{
			iID = myStatus.iID
		}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_EXIT)), iPackID: 318767106);
		chat_ui.ResetTab();
		StartCoroutine(SendMessage("OnToQuit"));
	}

	private void ReceiveToTimeOutQuit(cnEvent myevent)
	{
		HUD.SendMessage("OnToQuit");
	}

	private void ReceiveToDuplicateOut(cnEvent myevent)
	{
		HUD.SendMessage("OnToQuitLogOut");
	}

	private void ReceiveNanoWheelGumBallUpdate(cnEvent myevent)
	{
		nanowheel.SetNanoGumBallEffect((int)myevent[0]);
	}

	private void ReceiveNanoWheelUpdate(cnEvent myevent)
	{
		nanowheel.CheckNanoIcon();
	}

	public void CheckUpsell(cnEvent mevent)
	{
		if (localized.Upsell != eLocalSysInOut.eLocalSysOut && CnCharSelectionMode.iPaymentFlag == 0 && !cnUpsell.bUpsellUpdate && !myowstatus.bInsMap)
		{
			cnEvent sendevent = new cnEvent(2, 0);
			cnEvent.SendEvent(sendevent, 24);
			sendevent = new cnEvent(2, 3, 0);
			cnEvent.SendEvent(sendevent, myStatus.iLevel);
		}
	}
}

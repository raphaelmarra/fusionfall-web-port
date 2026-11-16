using System.Runtime.InteropServices;
using UnityEngine;

public class CnServerSelectionMode : MonoBehaviour
{
	public enum FuncType
	{
		ReceivePacket,
		InitServerSelectionMode,
		GetSelectedServer,
		SetSelectedServer,
		Max
	}

	public delegate void ManagerFunc(cnEvent myevent);

	private CnGuiServerSelection guiSSelection;

	private sP_LS2CL_REP_LOGIN_SUCC login;

	private ManagerFunc[] arrayCallFunc;

	private string strID;

	private bool bAutoLogin;

	private bool bWarpShard;

	private bool bPlay;

	private float fTimer;

	public CnServerSelectionMode()
	{
		login = default;
		login = login;
		arrayCallFunc = new ManagerFunc[4];
		strID = "";
		base._002Ector();
	}

	private void Awake()
	{
		fTimer = 0f;
		arrayCallFunc[0] = ReceivePacket;
		arrayCallFunc[1] = InitServerSelectionMode;
		arrayCallFunc[2] = ReceiveGetSelectedServer;
		arrayCallFunc[3] = ReceiveSetSelectedServer;
		guiSSelection = GetComponent(typeof(CnGuiServerSelection)) as CnGuiServerSelection;
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
	}

	private void Update()
	{
		fTimer += Time.deltaTime;
		if (fTimer > 60f)
		{
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2LS_REQ_SHARD_LIST_INFO)), 301989896, default(sP_CL2LS_REQ_SHARD_LIST_INFO));
			fTimer = 0f;
		}
	}

	private void InitServerSelectionMode(cnEvent myEvent)
	{
		login = (sP_LS2CL_REP_LOGIN_SUCC)myEvent[0];
		myEvent.iReturn = 1;
		bAutoLogin = (bool)myEvent[4];
		bWarpShard = (bool)myEvent[5];
		myEvent.Clear();
		myEvent = new cnEvent(3, 2);
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2LS_REQ_SHARD_LIST_INFO)), 301989896, default(sP_CL2LS_REQ_SHARD_LIST_INFO));
		Logger.Log("sP_CL2LS_REQ_SHARD_LIST_INFO");
		fTimer = 0f;
	}

	public void ReceivePacket(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		if (csSocketData2 == null)
		{
			return;
		}
		uint packetType = csSocketData2.GetPacketType();
		if (packetType == 553648153)
		{
			sP_LS2CL_REP_SHARD_LIST_INFO_SUCC structT = csSocketData2.GetStructT<sP_LS2CL_REP_SHARD_LIST_INFO_SUCC>(0);
			Logger.Log("sP_LS2CL_REP_SHARD_LIST_INFO_SUCC");
			for (int i = 1; (long)i < 26L; i++)
			{
				Logger.Log(structT.aShardConnectFlag[i]);
				CnGuiServerSelection.stServerInfo stServerInfo = (CnGuiServerSelection.stServerInfo)guiSSelection.arrServerList[1];
				stServerInfo.iShardStatus[i] = structT.aShardConnectFlag[i];
			}
		}
	}

	public void Login()
	{
		if (login.iCharCount > 0)
		{
			cnEvent cnEvent2 = new cnEvent(2, 0);
			cnEvent2[0] = 2;
			cnEvent.SendEvent(cnEvent2);
			cnEvent2 = new cnEvent(2, 3, 1);
			cnEvent2[0] = login;
			cnEvent2[1] = login.szID;
			cnEvent2[2] = guiSSelection.iShardSelected;
			cnEvent2[3] = 0;
			cnEvent2[4] = bAutoLogin;
			cnEvent2[5] = bWarpShard;
			cnEvent.SendEvent(cnEvent2);
			cnEvent.SendPacket(Packet: new sP_CL2LS_REQ_SERVER_SELECT
			{
				ServerNum = (sbyte)guiSSelection.iServerSelected
			}, iSize: Marshal.SizeOf(typeof(sP_CL2LS_REQ_SERVER_SELECT)), iPackID: 301989902);
		}
		else
		{
			int num = 1;
			cnEvent cnEvent3 = new cnEvent(2, 4, 1);
			cnEvent3[0] = 2;
			cnEvent3[1] = login;
			cnEvent3[2] = login.szID;
			cnEvent3[3] = guiSSelection.iShardSelected;
			cnEvent3[4] = 0;
			cnEvent3[5] = !bAutoLogin;
			cnEvent3[6] = false;
			cnEvent.SendEvent(cnEvent3);
			cnOption.soundOption.Apply();
			cnEvent3 = new cnEvent(2, 0);
			cnEvent3[0] = 21;
			cnEvent.SendEvent(cnEvent3);
			cnEvent3 = new cnEvent(2, 3, 1);
			cnEvent3[0] = 0L;
			cnEvent3[1] = cnDexterShipEventScene.eEventScene.NameCreate;
			cnEvent3[2] = num;
			cnEvent3[3] = null;
			cnEvent.SendEvent(cnEvent3);
			cnEvent3 = new cnEvent(9, 6);
			cnEvent.SendEvent(cnEvent3);
			cnEvent.SendPacket(Packet: new sP_CL2LS_REQ_SERVER_SELECT
			{
				ServerNum = (sbyte)guiSSelection.iServerSelected
			}, iSize: Marshal.SizeOf(typeof(sP_CL2LS_REQ_SERVER_SELECT)), iPackID: 301989902);
		}
	}

	public void MyAccount()
	{
		Application.OpenURL("http://www.fusionfall.co.kr");
	}

	public void Homepage()
	{
		Application.OpenURL("http://www.fusionfall.co.kr");
	}

	public void Quit()
	{
		cnEvent cnEvent2 = new cnEvent(3, 1);
		cnEvent.SendEvent(cnEvent2);
		if (cnEvent2.iReturn == 0)
		{
			cnEvent2 = new cnEvent(2, 0);
			cnEvent2[0] = 1;
			cnEvent.SendEvent(cnEvent2);
			cnEvent2 = new cnEvent(2, 3, 8);
			cnEvent.SendEvent(cnEvent2);
			if (!Application.isEditor)
			{
				cnSystemMessageManager.SetFocusOUt(focus: true);
				cnEvent sendevent = new cnEvent(9, 6);
				cnEvent.SendEvent(sendevent);
				WorldDataContainer.SkipUpdate(bskip: true);
				GameFrame.bSaveResolution = false;
				Application.ExternalCall("HomePage", gameObject);
			}
		}
	}

	private void ReceiveGetSelectedServer(cnEvent myevent)
	{
		myevent[0] = guiSSelection.iShardSelected;
	}

	private void ReceiveSetSelectedServer(cnEvent myevent)
	{
		guiSSelection.iShardSelected = (int)myevent[0];
	}
}

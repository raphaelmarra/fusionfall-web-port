using UnityEngine;

public class cnNetworkManager : MonoBehaviour
{
	public enum FuncType
	{
		Connect,
		Disconnect,
		SendPacket,
		VServerFlag,
		SetPlayer,
		Max
	}

	public delegate void ManagerFunc(cnEvent myevent);

	public static string OwnName = "cnNetworkManager";

	private cnVirtualServer pVServer;

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[5];

	private static bool bPlayer;

	private cnEvent Event = new cnEvent(2, 5);

	public static void ReceiveSetPlayer(cnEvent myevent)
	{
		bPlayer = (bool)myevent[0];
		myevent.iReturn = 1;
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.FuncNumber](myevent);
	}

	private void Awake()
	{
		pVServer = GetComponent(typeof(cnVirtualServer)) as cnVirtualServer;
		transform.name = OwnName;
		arrayCallFunc[0] = ReceiveConnect;
		arrayCallFunc[1] = ReceiveDisconnect;
		arrayCallFunc[2] = ReceiveSendPacket;
		arrayCallFunc[3] = ReceiveVServer;
		arrayCallFunc[4] = ReceiveSetPlayer;
	}

	private void Start()
	{
	}

	public void Update()
	{
		csSocketManager.Update();
		csSocketData packet = csSocketManager.GetPacket();
		int num = 0;
		while (packet != null)
		{
			num++;
			Event[0] = packet;
			csSocketManager.Decrypt_Data(packet.m_PacketData, (int)packet.m_iPacketSize);
			cnEvent.SendEvent(Event);
			packet = csSocketManager.GetPacket();
		}
	}

	private void ReceiveVServer(cnEvent myevent)
	{
		bool vSvrFlag = (bool)myevent[0];
		if (pVServer != null)
		{
			pVServer.SetVSvrFlag(vSvrFlag);
		}
	}

	public void ReceiveConnect(cnEvent myevent)
	{
		if (csSocketManager.Connect((string)myevent[0], (int)myevent[1]))
		{
			Logger.Log("func ReceiveConnect to");
			myevent.iReturn = 0;
		}
		else
		{
			myevent.iReturn = 1;
		}
	}

	public void ReceiveDisconnect(cnEvent myevent)
	{
		if (csSocketManager.Disconnect())
		{
			Logger.Log("func ReceiveDisconnect");
			myevent.iReturn = 0;
			if (pVServer != null)
			{
				pVServer.SetVSvrFlag(bFlag: false);
			}
		}
		else
		{
			myevent.iReturn = 1;
		}
	}

	public void ReceiveSendPacket(cnEvent myevent)
	{
		csSocketData csSocketData2 = (csSocketData)myevent[0];
		if (pVServer != null && pVServer.bVirtualServer && csSocketData2.GetPacketType() != 301989900)
		{
			pVServer.ReceivePacket(myevent);
		}
		else
		{
			csSocketManager.Send(csSocketData2);
		}
	}

	private void OnApplicationQuit()
	{
		csSocketManager.Disconnect();
		Logger.Log("Disconnecting from Server");
	}
}

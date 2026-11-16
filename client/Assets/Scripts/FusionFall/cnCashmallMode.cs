using UnityEngine;

public class cnCashmallMode : MonoBehaviour
{
	public enum FuncType
	{
		Init,
		Max
	}

	public delegate void ManagerFunc(cnEvent myevent);

	public delegate void delScroll(float fVal);

	private Transform tNpc;

	private bool bSend;

	private bool bOldLockCursor;

	private Panel_Cashmall panelCashmall;

	private Panel_PCStuffScript panelPC;

	private Panel_Equip panelEq;

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[1];

	public delScroll pDelScroll;

	public void Awake()
	{
		arrayCallFunc[0] = ReceiveInit;
		panelCashmall = GetComponent(typeof(Panel_Cashmall)) as Panel_Cashmall;
		panelPC = GetComponent(typeof(Panel_PCStuffScript)) as Panel_PCStuffScript;
		panelEq = GetComponent(typeof(Panel_Equip)) as Panel_Equip;
	}

	private void Start()
	{
		pDelScroll = panelPC.Scroll;
	}

	private void Exit()
	{
		cnEvent sendevent = new cnEvent(11, 0);
		cnEvent.SendEvent(sendevent, 10);
		Screen.lockCursor = bOldLockCursor;
		sendevent = new cnEvent(2, 1);
		cnEvent.SendEvent(sendevent);
		SoundUtil.StopUIModeSound();
		panelCashmall.FreeAssets();
	}

	public void CloseDlg()
	{
		if (!bSend)
		{
			cnEvent cnEvent2 = new cnEvent(11, 13);
			cnEvent.SendEvent(cnEvent2);
			if ((int)cnEvent2[0] == 0)
			{
				Exit();
			}
		}
	}

	private void Update()
	{
		Logger.Log("Screen.lockCursor " + Screen.lockCursor);
		if (cnSystemMessageManager.IsSysPopUp() || bSend || GameFrame.bHelp)
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Esc))
		{
			cnEvent cnEvent2 = new cnEvent(2, 24);
			cnEvent.SendEvent(cnEvent2);
			if (!bSend && cnEvent2.iReturn == 1 && !cnSystemMessageManager.IsSysPopUp())
			{
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(11, 13);
				cnEvent.SendEvent(cnEvent2);
				if ((int)cnEvent2[0] == 0)
				{
					Exit();
				}
			}
		}
		if (panelPC.bInArea)
		{
			pDelScroll = panelPC.Scroll;
		}
		else if (panelCashmall.bInArea)
		{
			pDelScroll = panelCashmall.Scroll;
		}
		if (GUI.enabled && pDelScroll != null)
		{
			float fVal = Mathf.Clamp(ConfigurableInput.GetAxis(ConfigurableInput.Axis.CameraZoom), -1f, 1f) * 75f;
			pDelScroll(fVal);
		}
		Screen.lockCursor = false;
	}

	private void ReceiveInit(cnEvent recEvent)
	{
		bOldLockCursor = Screen.lockCursor;
		Screen.lockCursor = false;
		Logger.Log("Screen.lockCursor " + Screen.lockCursor);
		panelPC.ActiveInventoryTab = 0;
		panelCashmall.ShowWindow();
		panelEq.ShowWindow();
		panelPC.ShowWindow();
		cnEvent sendevent = new cnEvent(11, 0);
		cnEvent.SendEvent(sendevent, 1);
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
	}

	public void ReceivePacket(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		if (csSocketData2 != null)
		{
			uint packetType = csSocketData2.GetPacketType();
		}
	}
}

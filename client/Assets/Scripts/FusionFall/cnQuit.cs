using System.Collections;
using UnityEngine;

internal class cnQuit : MonoBehaviour
{
	public enum FuncType
	{
		Init,
		Max
	}

	public delegate void ManagerFunc(cnEvent myevent);

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[1];

	public GUISkin pSkin;

	private Rect back;

	private Rect rectDlg;

	private Rect rectButtonBox;

	public Rect rectButton;

	private ArrayList ButtonName;

	private bool bOldLockCursor;

	public Texture backText;

	public cnQuit()
	{
		ref Rect reference = ref rectDlg;
		reference = new Rect(0f, 0f, 206f, 241f);
		rectDlg = rectDlg;
		ref Rect reference2 = ref rectButtonBox;
		reference2 = new Rect(12f, 12f, 180f, 213f);
		rectButtonBox = rectButtonBox;
		ref Rect reference3 = ref rectButton;
		reference3 = new Rect(13f, 16f, 175f, 45f);
		rectButton = rectButton;
		ButtonName = new ArrayList();
		base._002Ector();
	}

	private void Awake()
	{
		arrayCallFunc[0] = ReceiveInit;
	}

	private void Start()
	{
		ButtonName.Add(TextManager.GetStr("CHANGE CHARACTER"));
		ButtonName.Add(TextManager.GetStr("QUIT GAME"));
		ButtonName.Add(TextManager.GetStr("QUIT GAME AND LOG OUT"));
		ButtonName.Add(TextManager.GetStr("CANCEL"));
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

	private void ReceiveInit(cnEvent myevent)
	{
		bOldLockCursor = Screen.lockCursor;
		Screen.lockCursor = false;
	}

	private void Update()
	{
		Screen.lockCursor = false;
		if (cnSystemMessageManager.IsSysPopUp())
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
			if (cnEvent2.iReturn == 1)
			{
				Exit();
			}
		}
	}

	private void ScrollWindow()
	{
		int num = 0;
		int num2 = 0;
		ref Rect reference = ref back;
		reference = new Rect(num, num2, Screen.width, Screen.height);
		num = (Screen.width - (int)rectDlg.width) / 2;
		num2 = (Screen.height - (int)rectDlg.height) / 2;
		ref Rect reference2 = ref rectDlg;
		reference2 = new Rect(num, num2, rectDlg.width, rectDlg.height);
	}

	private void OnGUI()
	{
		ScrollWindow();
		GUISkin skin = GUI.skin;
		GUI.skin = pSkin;
		GUI.depth = 9;
		GUI.BeginGroup(back, pSkin.GetStyle("back"));
		GUI.BeginGroup(rectDlg, pSkin.GetStyle("dlg"));
		GUIStyle style = GUI.skin.GetStyle("Button");
		int num = 0;
		foreach (string item in ButtonName)
		{
			bool flag = false;
			if (item == TextManager.GetStr("CANCEL"))
			{
				Rect position = new Rect(rectButton.x, rectButton.y + (rectButton.height + 8f) * (float)num, rectButton.width, rectButton.height);
				flag = GUI.Button(position, item, pSkin.GetStyle("CancelButton"));
			}
			else
			{
				Rect position2 = new Rect(rectButton.x, rectButton.y + (rectButton.height + 8f) * (float)num, rectButton.width, rectButton.height);
				flag = GUI.Button(position2, item, style);
			}
			if (flag)
			{
				SoundUtil.ButtonSound();
				if (item == TextManager.GetStr("CHANGE CHARACTER"))
				{
					GoToCharacter();
				}
				else if (item == TextManager.GetStr("QUIT GAME"))
				{
					OnQuit();
				}
				else if (item == TextManager.GetStr("QUIT GAME AND LOG OUT"))
				{
					OnQuitLogOut();
				}
				else if (item == TextManager.GetStr("CANCEL"))
				{
					Exit();
				}
			}
			num++;
		}
		GUI.EndGroup();
		GUI.EndGroup();
		GUI.skin = skin;
	}

	private void GoToCharacter()
	{
		Exit();
		cnEvent cnEvent2 = new cnEvent(2, 4, 25);
		cnEvent2[0] = 5;
		cnEvent.SendEvent(cnEvent2);
	}

	private void OnQuit()
	{
		Exit();
		cnEvent cnEvent2 = new cnEvent(2, 4, 26);
		cnEvent2[0] = 5;
		cnEvent.SendEvent(cnEvent2);
	}

	private void OnQuitLogOut()
	{
		Exit();
		cnEvent cnEvent2 = new cnEvent(2, 4, 24);
		cnEvent2[0] = 5;
		cnEvent.SendEvent(cnEvent2);
	}

	private void Exit()
	{
		Screen.lockCursor = bOldLockCursor;
		cnEvent sendevent = new cnEvent(2, 1);
		cnEvent.SendEvent(sendevent);
	}
}

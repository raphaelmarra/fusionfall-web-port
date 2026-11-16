using System.Collections;
using UnityEngine;

public class cnSystemMessageManager : MonoBehaviour
{
	public enum FuncType
	{
		MessageBox,
		AdminMessage,
		Max
	}

	public enum IconIndex
	{
		IconIndex_warring,
		IconIndex_trade,
		IconIndex_buddy,
		IconIndex_group,
		IconIndex_monkey,
		IconIndex_scamp,
		IconIndex_ep,
		IconIndex_combi,
		IconIndex_Max
	}

	public delegate void ManagerFunc(cnEvent myevent);

	public GUISkin pMenuSkin;

	private static cnSystemMessageManager ms_SystemMessageManager;

	private ArrayList MsgBoxList = new ArrayList();

	public static string OwnName = "SystemMessageManager";

	private string strAdminMessage;

	private float fAdminMessageTime;

	public float fMaxAdminMessageTime = 5f;

	public Texture BlackTexture;

	public Texture ItemBox;

	private bool bAdminMessage;

	public Rect WidowRect;

	public Rect OKRect;

	public Rect CancelRect;

	public Rect ExitCCRect;

	private ManagerFunc[] arrayCallFunc;

	private bool bPopFlag;

	private MessageTableScript pTable;

	private static bool bSysPopUp;

	private static bool bFocusOut;

	private int iPopMessageSize;

	private cnSystemMessageElement currentMessage;

	public Texture[] pIcon;

	public cnSystemMessageManager()
	{
		ref Rect widowRect = ref WidowRect;
		widowRect = new Rect(0f, 0f, 600f, 164f);
		WidowRect = WidowRect;
		ref Rect oKRect = ref OKRect;
		oKRect = new Rect(454f, 124f, 110f, 25f);
		OKRect = OKRect;
		ref Rect cancelRect = ref CancelRect;
		cancelRect = new Rect(44f, 124f, 150f, 25f);
		CancelRect = CancelRect;
		ref Rect exitCCRect = ref ExitCCRect;
		exitCCRect = new Rect(310f, 124f, 250f, 25f);
		ExitCCRect = ExitCCRect;
		arrayCallFunc = new ManagerFunc[2];
		pIcon = new Texture[8];
		base._002Ector();
	}

	public static void SetFocusOUt(bool focus)
	{
		bFocusOut = focus;
	}

	public static cnSystemMessageElement SendSystemMessageBox(GameObject pMode, int iStrNum, string funcName1, string funcName2, params string[] stringlist)
	{
		Logger.Log("SendSystemMessageBox ");
		cnEvent cnEvent2 = new cnEvent(10, 0);
		cnEvent2[0] = iStrNum;
		cnEvent2[1] = " ";
		cnEvent2[2] = funcName1;
		cnEvent2[3] = funcName2;
		cnEvent2[4] = stringlist;
		cnEvent2[5] = pMode;
		cnEvent2[6] = 0;
		ms_SystemMessageManager.ReceiveEvent(cnEvent2);
		return (cnSystemMessageElement)cnEvent2[0];
	}

	public static cnSystemMessageElement SendSystemMessageBox(GameObject pMode, int iStrNum, int iIconIndex, string funcName1, string funcName2, params string[] stringlist)
	{
		Logger.Log("SendSystemMessageBox ");
		cnEvent cnEvent2 = new cnEvent(10, 0);
		cnEvent2[0] = iStrNum;
		cnEvent2[1] = " ";
		cnEvent2[2] = funcName1;
		cnEvent2[3] = funcName2;
		cnEvent2[4] = stringlist;
		cnEvent2[5] = pMode;
		cnEvent2[6] = iIconIndex;
		ms_SystemMessageManager.ReceiveEvent(cnEvent2);
		return (cnSystemMessageElement)cnEvent2[0];
	}

	public static cnSystemMessageElement SendSystemMessageBox(cnSystemMessageElement.Type iButtontype, GameObject pMode, string funcName1, string funcName2, string outstring)
	{
		Logger.Log("SendSystemMessageBox ");
		cnEvent cnEvent2 = new cnEvent(10, 0);
		if (iButtontype >= cnSystemMessageElement.Type.eMsg_FaileOk && iButtontype <= cnSystemMessageElement.Type.eMsg_FaileOkCancel)
		{
			iButtontype = ((iButtontype == cnSystemMessageElement.Type.eMsg_FaileOk) ? cnSystemMessageElement.Type.eMsg_Ok : cnSystemMessageElement.Type.eMsg_OkCancel);
			SoundUtil.Playsound("Action_Failure0" + (Random.Range(0, 2) + 1));
		}
		cnEvent2[0] = -1;
		cnEvent2[1] = outstring;
		cnEvent2[2] = funcName1;
		cnEvent2[3] = funcName2;
		cnEvent2[4] = (int)iButtontype;
		cnEvent2[5] = pMode;
		cnEvent2[6] = 0;
		ms_SystemMessageManager.ReceiveEvent(cnEvent2);
		return (cnSystemMessageElement)cnEvent2[0];
	}

	public static cnSystemMessageElement SendSystemMessageBox(cnSystemMessageElement.Type iButtontype, int iIconIndex, GameObject pMode, string funcName1, string funcName2, string outstring)
	{
		Logger.Log("SendSystemMessageBox ");
		cnEvent cnEvent2 = new cnEvent(10, 0);
		if (iButtontype >= cnSystemMessageElement.Type.eMsg_FaileOk && iButtontype <= cnSystemMessageElement.Type.eMsg_FaileOkCancel)
		{
			iButtontype = ((iButtontype == cnSystemMessageElement.Type.eMsg_FaileOk) ? cnSystemMessageElement.Type.eMsg_Ok : cnSystemMessageElement.Type.eMsg_OkCancel);
			SoundUtil.Playsound("Action_Failure0" + (Random.Range(0, 2) + 1));
		}
		cnEvent2[0] = -1;
		cnEvent2[1] = outstring;
		cnEvent2[2] = funcName1;
		cnEvent2[3] = funcName2;
		cnEvent2[4] = (int)iButtontype;
		cnEvent2[5] = pMode;
		cnEvent2[6] = iIconIndex;
		ms_SystemMessageManager.ReceiveEvent(cnEvent2);
		return (cnSystemMessageElement)cnEvent2[0];
	}

	private void ReceiveAdminMessage(cnEvent myevent)
	{
		strAdminMessage = (string)myevent[0];
		fMaxAdminMessageTime = (float)myevent[1];
		fAdminMessageTime = Time.time;
		bAdminMessage = true;
		SoundUtil.Playsound("System_Announcement_Alert");
	}

	public static bool IsSysPopUp()
	{
		return bSysPopUp || bFocusOut;
	}

	public static void SetSysPopUp(bool bFlag)
	{
		bSysPopUp = bFlag;
		if (bSysPopUp)
		{
			Transform player = UserContainer.GetPlayer();
			if ((bool)player)
			{
				cnAvatarAnimation cnAvatarAnimation2 = player.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
				cnAvatarAnimation2.AvatarStand();
			}
		}
	}

	private void Awake()
	{
		transform.name = OwnName;
		arrayCallFunc[0] = ReceiveMessageBox;
		arrayCallFunc[1] = ReceiveAdminMessage;
		ms_SystemMessageManager = this;
	}

	private void LoadAssets()
	{
		pTable = (MessageTableScript)TableContainer.GetTable(6);
	}

	private void Update()
	{
		if (MsgBoxList.Count > 0)
		{
			Screen.lockCursor = false;
		}
		if (bPopFlag && MsgBoxList.Count > 0 && currentMessage != null)
		{
			bool bShowCursor = currentMessage.bShowCursor;
			MsgBoxList.Remove(currentMessage);
			bPopFlag = false;
			if (MsgBoxList.Count == 0)
			{
				SetSysPopUp(bFlag: false);
				Screen.lockCursor = bShowCursor;
			}
		}
		if (bAdminMessage && Time.time - fAdminMessageTime > fMaxAdminMessageTime)
		{
			bAdminMessage = false;
		}
		iPopMessageSize = MsgBoxList.Count;
		if (iPopMessageSize > 0)
		{
			currentMessage = (cnSystemMessageElement)MsgBoxList[iPopMessageSize - 1];
		}
		else
		{
			currentMessage = null;
		}
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.FuncNumber](myevent);
	}

	private void ReceiveMessageBox(cnEvent myevent)
	{
		cnSystemMessageElement cnSystemMessageElement2 = new cnSystemMessageElement();
		if (0 < (int)myevent[0])
		{
			string[] strlist = (string[])myevent[4];
			int num = (int)myevent[0];
			int num2 = pTable.m_pMessageData[num].m_iButtonType;
			if (num > 0 && num2 >= 10 && num2 <= 11)
			{
				num2 = ((pTable.m_pMessageData[num].m_iButtonType == 10) ? 1 : 2);
				SoundUtil.Playsound("Action_Failure0" + (Random.Range(0, 2) + 1));
			}
			cnSystemMessageElement2.pTargetGame = (GameObject)myevent[5];
			cnSystemMessageElement2.CallFuncName[0] = (string)myevent[2];
			cnSystemMessageElement2.CallFuncName[1] = (string)myevent[3];
			cnSystemMessageElement2.ButtonType = num2;
			string szString = pTable.m_pMessageData[num].m_szString;
			cnSystemMessageElement2.OutString = AvatarUtil.PrintF(szString, strlist);
		}
		else
		{
			cnSystemMessageElement2.ButtonType = (int)myevent[4];
			cnSystemMessageElement2.OutString = (string)myevent[1];
			cnSystemMessageElement2.pTargetGame = (GameObject)myevent[5];
			cnSystemMessageElement2.CallFuncName[0] = (string)myevent[2];
			cnSystemMessageElement2.CallFuncName[1] = (string)myevent[3];
		}
		cnSystemMessageElement2.IconIndex = (int)myevent[6];
		cnSystemMessageElement2.IconTexture = pIcon[cnSystemMessageElement2.IconIndex];
		cnSystemMessageElement2.bShowCursor = Screen.lockCursor;
		MsgBoxList.Add(cnSystemMessageElement2);
		SetSysPopUp(bFlag: true);
		Screen.lockCursor = false;
		myevent[0] = cnSystemMessageElement2;
		if (cnSystemMessageElement2.ButtonType == 14)
		{
			SoundUtil.Playsound("CrocPot_fail");
		}
		else
		{
			SoundUtil.Playsound("Affirmation_Screen_Popup");
		}
	}

	private void PopElement()
	{
		bPopFlag = true;
	}

	public static void OnOwnGUI()
	{
		ms_SystemMessageManager.DrawAll();
	}

	private void DrawAll()
	{
		if (bFocusOut)
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		Rect widowRect = WidowRect;
		widowRect.x = ((float)Screen.width - widowRect.width) * 0.5f;
		widowRect.y = ((float)Screen.height - widowRect.height) * 0.5f;
		int num = 0;
		GUI.skin = pMenuSkin;
		GUI.depth = 0;
		if (iPopMessageSize > 0 || bAdminMessage)
		{
			Color white = Color.white;
			white.a = 0.75f;
			GUI.color = white;
			Rect position = new Rect(0f, 0f, Screen.width, Screen.height);
			GUI.DrawTexture(position, BlackTexture);
			GUI.color = Color.white;
		}
		if (bAdminMessage)
		{
			GUI.depth = 1;
			GUI.BeginGroup(widowRect);
			Rect widowRect2 = WidowRect;
			GUI.Box(WidowRect, "");
			widowRect2.x += 140f;
			widowRect2.y += 20f;
			widowRect2.width -= 180f;
			widowRect2.height -= 60f;
			Rect position2 = new Rect(60f, 27f, 62f, 62f);
			GUI.DrawTexture(position2, pIcon[0], ScaleMode.ScaleToFit);
			string[] array = strAdminMessage.Split(new char[1] { '\n' });
			if (array.Length > 2)
			{
				GUILayout.BeginArea(widowRect2);
				GUILayout.Label(array[0]);
				GUILayout.Space(10f);
				for (int i = 1; i < array.Length; i++)
				{
					GUILayout.Label(array[i], GUI.skin.GetStyle("imagewindow"));
					GUILayout.Space(5f);
				}
				GUILayout.EndArea();
			}
			else
			{
				GUI.Label(widowRect2, strAdminMessage);
			}
			GUI.EndGroup();
		}
		for (int j = 0; j < iPopMessageSize; j++)
		{
			widowRect.x += 10f;
			widowRect.y += 10f;
			GUI.BeginGroup(widowRect);
			if (iPopMessageSize - 1 == num)
			{
				cnSystemMessageElement cnSystemMessageElement2 = currentMessage;
				Rect rect = widowRect;
				rect.x = 0f;
				rect.y = 0f;
				GUI.Box(rect, "");
				rect.x += 140f;
				rect.y += 20f;
				rect.width -= 180f;
				rect.height -= 60f;
				if ((bool)cnSystemMessageElement2.IconTexture)
				{
					if (cnSystemMessageElement2.ButtonType == 12)
					{
						Rect position3 = new Rect(60f, 27f, 62f, 62f);
						GUI.DrawTexture(position3, ItemBox, ScaleMode.ScaleToFit);
						Rect position4 = new Rect(60f, 27f, 62f, 62f);
						GUI.DrawTexture(position4, cnSystemMessageElement2.IconTexture, ScaleMode.ScaleToFit);
						if (cnSystemMessageElement2.iDeleteNums > 0)
						{
							Rect position5 = new Rect(65f, 32f, 62f, 62f);
							GUI.Label(position5, cnSystemMessageElement2.iDeleteNums.ToString());
						}
					}
					else if (cnSystemMessageElement2.ButtonType == 15)
					{
						Rect position6 = new Rect(60f, 27f, 62f, 62f);
						GUI.DrawTexture(position6, cnSystemMessageElement2.IconTexture, ScaleMode.ScaleToFit);
					}
					else
					{
						Rect position7 = new Rect(60f, 27f, 62f, 62f);
						GUI.DrawTexture(position7, ItemBox, ScaleMode.ScaleToFit);
						Rect position8 = new Rect(60f, 27f, 62f, 62f);
						GUI.DrawTexture(position8, cnSystemMessageElement2.IconTexture, ScaleMode.ScaleToFit);
					}
				}
				if (cnSystemMessageElement2.IconTexture2 != null && cnSystemMessageElement2.IconTexture3 != null)
				{
					Rect position9 = new Rect(371f, 27f, 62f, 62f);
					GUI.DrawTexture(position9, ItemBox, ScaleMode.ScaleToFit);
					Rect position10 = new Rect(371f, 27f, 62f, 62f);
					GUI.DrawTexture(position10, cnSystemMessageElement2.IconTexture2, ScaleMode.ScaleToFit);
					if (cnSystemMessageElement2.bIconCombi2)
					{
						Rect position11 = new Rect(405f, 61f, 26f, 26f);
						GUI.Label(position11, "", "combi");
					}
					Rect position12 = new Rect(444f, 27f, 62f, 62f);
					GUI.DrawTexture(position12, ItemBox, ScaleMode.ScaleToFit);
					Rect position13 = new Rect(444f, 27f, 62f, 62f);
					GUI.DrawTexture(position13, cnSystemMessageElement2.IconTexture3, ScaleMode.ScaleToFit);
					if (cnSystemMessageElement2.bIconCombi3)
					{
						Rect position14 = new Rect(478f, 61f, 26f, 26f);
						GUI.Label(position14, "", "combi");
					}
				}
				if (cnSystemMessageElement2.ButtonType == 7)
				{
					string[] array2 = cnSystemMessageElement2.OutString.Split(new char[1] { '\n' });
					rect.width = 400f;
					GUILayout.BeginArea(rect);
					GUILayout.BeginHorizontal();
					GUILayout.Label(array2[0], GUILayout.Width(55f), GUILayout.Height(10f));
					GUI.color = Color.yellow;
					GUILayout.Label(array2[1], GUILayout.Width(350f), GUILayout.Height(20f));
					GUI.color = Color.white;
					GUILayout.EndHorizontal();
					GUILayout.Space(20f);
					GUILayout.Label(array2[2], GUI.skin.GetStyle("imagewindow"));
					GUILayout.Label(array2[3], GUI.skin.GetStyle("imagewindow"));
					GUILayout.EndArea();
				}
				else if (cnSystemMessageElement2.ButtonType == 14)
				{
					string[] array3 = cnSystemMessageElement2.OutString.Split(new char[1] { '\n' });
					rect.width = 220f;
					GUILayout.BeginArea(rect);
					Color color = new Color(0f, 1f, 1f);
					GUI.color = color;
					GUILayout.Label(array3[0]);
					GUI.color = Color.white;
					GUILayout.Space(10f);
					for (int k = 1; k < array3.Length; k++)
					{
						GUILayout.Label(array3[k], GUI.skin.GetStyle("imagewindow"));
						GUILayout.Space(5f);
					}
					GUILayout.EndArea();
				}
				else
				{
					string[] array4 = cnSystemMessageElement2.OutString.Split(new char[1] { '\n' });
					if (array4.Length >= 2)
					{
						GUILayout.BeginArea(rect);
						Color color2 = new Color(0f, 1f, 1f);
						GUI.color = color2;
						GUILayout.Label(array4[0]);
						GUI.color = Color.white;
						GUILayout.Space(10f);
						for (int l = 1; l < array4.Length; l++)
						{
							GUILayout.Label(array4[l], GUI.skin.GetStyle("imagewindow"));
							GUILayout.Space(5f);
						}
						GUILayout.EndArea();
					}
					else
					{
						GUI.Label(rect, cnSystemMessageElement2.OutString);
					}
				}
				Rect rect2 = widowRect;
				rect2.x = 40f;
				rect2.width -= 80f;
				rect2.y = 124f;
				rect2.height = 30f;
				switch (cnSystemMessageElement2.ButtonType)
				{
				case 0:
				case 1:
					SelectButton(TextManager.GetStr("OKAY"), GUI.skin.button, null, null, cnSystemMessageElement2);
					break;
				case 2:
					SelectButton(TextManager.GetStr("OKAY"), GUI.skin.button, TextManager.GetStr("CANCEL"), GUI.skin.GetStyle("CancelButton"), cnSystemMessageElement2);
					break;
				case 3:
					SelectButton(TextManager.GetStr("YES"), GUI.skin.button, TextManager.GetStr("NO"), GUI.skin.button, cnSystemMessageElement2);
					break;
				case 6:
					if (GUI.Button(ExitCCRect, TextManager.GetStr("EXIT CHARACTER CREATION"), "RedButton"))
					{
						SoundUtil.Playsound("Yes_Button");
						if ((bool)cnSystemMessageElement2.pTargetGame && cnSystemMessageElement2.CallFuncName[0].Length > 0)
						{
							cnSystemMessageElement2.pTargetGame.SendMessage(cnSystemMessageElement2.CallFuncName[0]);
						}
						PopElement();
					}
					if (GUI.Button(CancelRect, TextManager.GetStr("CANCEL"), GUI.skin.GetStyle("CancelButton")))
					{
						SoundUtil.Playsound("No_Button");
						if ((bool)cnSystemMessageElement2.pTargetGame && cnSystemMessageElement2.CallFuncName[1].Length > 0)
						{
							cnSystemMessageElement2.pTargetGame.SendMessage(cnSystemMessageElement2.CallFuncName[1]);
						}
						PopElement();
					}
					break;
				case 7:
					if (GUI.Button(ExitCCRect, TextManager.GetStr("DELETE MISSION"), GUI.skin.GetStyle("RedButton")))
					{
						SoundUtil.Playsound("Abandon_Mission");
						if ((bool)cnSystemMessageElement2.pTargetGame && cnSystemMessageElement2.CallFuncName[0].Length > 0)
						{
							cnSystemMessageElement2.pTargetGame.SendMessage(cnSystemMessageElement2.CallFuncName[0]);
						}
						PopElement();
					}
					if (GUI.Button(CancelRect, TextManager.GetStr("CANCEL")))
					{
						SoundUtil.Playsound("No_Button");
						if ((bool)cnSystemMessageElement2.pTargetGame && cnSystemMessageElement2.CallFuncName[1].Length > 0)
						{
							cnSystemMessageElement2.pTargetGame.SendMessage(cnSystemMessageElement2.CallFuncName[1]);
						}
						PopElement();
					}
					break;
				case 8:
					SelectButton(TextManager.GetStr("SKIP"), GUI.skin.button, TextManager.GetStr("CONTINUE"), GUI.skin.button, cnSystemMessageElement2);
					break;
				case 9:
					SelectButton(TextManager.GetStr("LEAVE"), GUI.skin.GetStyle("RedButton"), TextManager.GetStr("CANCEL"), GUI.skin.button, cnSystemMessageElement2);
					break;
				case 12:
					if (GUI.Button(OKRect, TextManager.GetStr("DELETE"), GUI.skin.GetStyle("RedButton")))
					{
						SoundUtil.Playsound("Yes_Button");
						if ((bool)cnSystemMessageElement2.pTargetGame && cnSystemMessageElement2.CallFuncName[0].Length > 0)
						{
							cnSystemMessageElement2.pTargetGame.SendMessage(cnSystemMessageElement2.CallFuncName[0]);
						}
						PopElement();
					}
					if (GUI.Button(CancelRect, TextManager.GetStr("CANCEL"), "CancelButton"))
					{
						SoundUtil.Playsound("No_Button");
						if ((bool)cnSystemMessageElement2.pTargetGame && cnSystemMessageElement2.CallFuncName[1].Length > 0)
						{
							cnSystemMessageElement2.pTargetGame.SendMessage(cnSystemMessageElement2.CallFuncName[1]);
						}
						PopElement();
					}
					break;
				case 13:
					SelectButton(TextManager.GetStr("WARP"), GUI.skin.button, TextManager.GetStr("CANCEL"), "CancelButton", cnSystemMessageElement2);
					break;
				case 14:
					SelectButton(TextManager.GetStr("OKAY"), GUI.skin.button, null, null, cnSystemMessageElement2);
					break;
				case 15:
					SelectButton(TextManager.GetStr("CONTINUE"), GUI.skin.button, TextManager.GetStr("CANCEL"), GUI.skin.button, cnSystemMessageElement2);
					break;
				}
			}
			else
			{
				Rect position15 = widowRect;
				position15.x = 0f;
				position15.y = 0f;
				GUI.Box(position15, "");
			}
			GUI.EndGroup();
			num++;
		}
	}

	private void SelectButton(string YesStr, GUIStyle YesStyle, string NoStr, GUIStyle NoStyle, cnSystemMessageElement el)
	{
		if (GUI.Button(OKRect, YesStr, YesStyle))
		{
			SoundUtil.Playsound("Yes_Button");
			if ((bool)el.pTargetGame && el.CallFuncName[0].Length > 0)
			{
				el.pTargetGame.SendMessage(el.CallFuncName[0]);
			}
			PopElement();
		}
		if (NoStr != null && GUI.Button(CancelRect, NoStr, NoStyle))
		{
			SoundUtil.Playsound("No_Button");
			if ((bool)el.pTargetGame && el.CallFuncName[1].Length > 0)
			{
				el.pTargetGame.SendMessage(el.CallFuncName[1]);
			}
			PopElement();
		}
	}
}

using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

public class CnCharNameCreationMode : MonoBehaviour
{
	public enum FuncType
	{
		InitMode,
		ReceivePacket,
		FinalNameCheck,
		SubmitName,
		Max
	}

	public delegate void ManagerFunc(cnEvent myevent);

	public CnGuiNameCreation guiNameCreation;

	public CnGuiSubmitName guiSubmitName;

	public string strFinalFirstName;

	public string strFinalLastName;

	public int iFinalFirstNameIndex;

	public int iFinalMiddleNameIndex;

	public int iFinalLastNameIndex;

	private GameObject gManager;

	public int iSlotNum;

	public int iNameCheckFlag;

	public long iPCUID;

	public SlangChecker schecker;

	public bool bFail;

	private sP_LS2CL_REP_SAVE_CHAR_NAME_SUCC temp;

	private ManagerFunc[] arrayCallFunc;

	public CnCharNameCreationMode()
	{
		temp = default;
		temp = temp;
		arrayCallFunc = new ManagerFunc[4];
		base._002Ector();
	}

	private void Awake()
	{
		arrayCallFunc[2] = FinalNameCheck;
		arrayCallFunc[1] = ReceivePacket;
		arrayCallFunc[0] = InitMode;
		arrayCallFunc[3] = SubmitName;
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void ReceivePacket(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		if (csSocketData2 == null)
		{
			return;
		}
		switch (csSocketData2.GetPacketType())
		{
		case 553648133u:
		{
			Logger.Log("P_LS2CL_REP_CHECK_CHAR_NAME_SUCC");
			sP_LS2CL_REP_CHECK_CHAR_NAME_SUCC structT8 = csSocketData2.GetStructT<sP_LS2CL_REP_CHECK_CHAR_NAME_SUCC>(0);
			strFinalFirstName = structT8.szFirstName;
			strFinalLastName = structT8.szLastName;
			Logger.Log("sP_CL2LS_REQ_CHECK_CHAR_NAME " + strFinalFirstName + " " + strFinalLastName);
			if (guiNameCreation.bRandomName)
			{
				guiNameCreation.RandomNameSucc();
			}
			else
			{
				cnEvent cnEvent9 = new cnEvent(3, 2);
				if (iNameCheckFlag == 2)
				{
					sP_CL2LS_REQ_CHANGE_CHAR_NAME sP_CL2LS_REQ_CHANGE_CHAR_NAME2 = new sP_CL2LS_REQ_CHANGE_CHAR_NAME
					{
						iPCUID = iPCUID,
						iSlotNum = (sbyte)iSlotNum,
						iFNCode = iFinalFirstNameIndex,
						iLNCode = iFinalLastNameIndex,
						iMNCode = iFinalMiddleNameIndex,
						szFirstName = structT8.szFirstName,
						szLastName = structT8.szLastName
					};
					csSocketData csSocketData6 = new csSocketData();
					csSocketData6.InitPacket(Marshal.SizeOf(typeof(sP_CL2LS_REQ_CHANGE_CHAR_NAME)), 301989901);
					csSocketData6.SetStruct(sP_CL2LS_REQ_CHANGE_CHAR_NAME2, 0);
					cnEvent9[0] = csSocketData6;
					cnEvent.SendEvent(cnEvent9);
					Logger.Log("sP_CL2LS_REQ_CHANGE_CHAR_NAME");
				}
				else if (guiNameCreation.bCheckOnly)
				{
					guiNameCreation.bCheckSucc = true;
					guiNameCreation.bGUIEnabled = true;
					guiNameCreation.bCheckOnly = false;
					cnSystemMessageManager.SendSystemMessageBox(gameObject, 249, "", "", (string[])null);
				}
				else
				{
					sP_CL2LS_REQ_SAVE_CHAR_NAME sP_CL2LS_REQ_SAVE_CHAR_NAME2 = new sP_CL2LS_REQ_SAVE_CHAR_NAME
					{
						iFNCode = iFinalFirstNameIndex,
						iLNCode = iFinalLastNameIndex,
						iMNCode = iFinalMiddleNameIndex,
						szFirstName = structT8.szFirstName,
						szLastName = structT8.szLastName,
						iGender = 1,
						iSlotNum = (sbyte)iSlotNum
					};
					csSocketData csSocketData7 = new csSocketData();
					csSocketData7.InitPacket(Marshal.SizeOf(typeof(sP_CL2LS_REQ_SAVE_CHAR_NAME)), 301989891);
					csSocketData7.SetStruct(sP_CL2LS_REQ_SAVE_CHAR_NAME2, 0);
					cnEvent9[0] = csSocketData7;
					cnEvent.SendEvent(cnEvent9);
					Logger.Log("sP_CL2LS_REQ_SAVE_CHAR_NAME");
				}
			}
			myEvent.iReturn = 1;
			break;
		}
		case 553648134u:
			if (guiNameCreation.bRandomName)
			{
				guiNameCreation.MakeRandomName();
			}
			else
			{
				sP_LS2CL_REP_CHECK_CHAR_NAME_FAIL structT6 = csSocketData2.GetStructT<sP_LS2CL_REP_CHECK_CHAR_NAME_FAIL>(0);
				string message2 = $"sP_LS2CL_REP_CHECK_CHAR_NAME_FAIL : {structT6.iErrorCode}";
				Logger.Log(message2);
				guiNameCreation.bGUIEnabled = true;
				if (structT6.iErrorCode == 1)
				{
					cnSystemMessageManager.SendSystemMessageBox(gameObject, 187, "", "", (string[])null);
				}
				else if (structT6.iErrorCode == 4)
				{
					cnSystemMessageManager.SendSystemMessageBox(gameObject, 228, "", "", (string[])null);
				}
				else if (structT6.iErrorCode == 5)
				{
					cnSystemMessageManager.SendSystemMessageBox(gameObject, 229, "", "", (string[])null);
				}
				else
				{
					cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_FaileOk, gameObject, "", "", "Name check error. (" + structT6.iErrorCode + ")");
				}
			}
			myEvent.iReturn = 1;
			break;
		case 553648135u:
		{
			sP_LS2CL_REP_SAVE_CHAR_NAME_SUCC structT5 = csSocketData2.GetStructT<sP_LS2CL_REP_SAVE_CHAR_NAME_SUCC>(0);
			if (!guiNameCreation.bGenerate)
			{
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 189, "TempNameOk", "", "Player " + structT5.iPC_UID);
				temp = structT5;
			}
			else
			{
				cnEvent cnEvent8 = new cnEvent(2, 0);
				cnEvent8[0] = 3;
				myEvent.iReturn = 1;
				cnEvent.SendEvent(cnEvent8);
				cnEvent8 = new cnEvent(2, 3, 1);
				cnEvent8[0] = structT5;
				cnEvent8[1] = guiNameCreation.bGenerate;
				cnEvent8[2] = true;
				cnEvent.SendEvent(cnEvent8);
			}
			Logger.Log("P_LS2CL_REP_SAVE_CHAR_NAME_SUCC");
			break;
		}
		case 553648136u:
		{
			sP_LS2CL_REP_SAVE_CHAR_NAME_FAIL structT7 = csSocketData2.GetStructT<sP_LS2CL_REP_SAVE_CHAR_NAME_FAIL>(0);
			guiNameCreation.bGUIEnabled = true;
			if (structT7.iErrorCode == 2)
			{
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 187, "", "", (string[])null);
			}
			else
			{
				cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_FaileOk, gameObject, "", "", "Name check error. (" + structT7.iErrorCode + ")");
			}
			string message3 = $"sP_LS2CL_REP_SAVE_CHAR_NAME_FAIL : {structT7.iErrorCode}";
			Logger.Log(message3);
			myEvent.iReturn = 1;
			break;
		}
		case 553648151u:
		{
			sP_LS2CL_REP_CHANGE_CHAR_NAME_SUCC structT4 = csSocketData2.GetStructT<sP_LS2CL_REP_CHANGE_CHAR_NAME_SUCC>(0);
			if (!guiNameCreation.bGenerate)
			{
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 189, "TempNameOk", "", (string[])null);
			}
			else
			{
				cnEvent cnEvent4 = new cnEvent(3, 2);
				sP_CL2LS_REQ_CHAR_SELECT sP_CL2LS_REQ_CHAR_SELECT2 = new sP_CL2LS_REQ_CHAR_SELECT
				{
					iPC_UID = iPCUID
				};
				csSocketData csSocketData4 = new csSocketData();
				csSocketData4.InitPacket(Marshal.SizeOf(typeof(sP_CL2LS_REQ_CHAR_SELECT)), 301989893);
				csSocketData4.SetStruct(sP_CL2LS_REQ_CHAR_SELECT2, 0);
				cnEvent4[0] = csSocketData4;
				cnEvent.SendEvent(cnEvent4);
				Logger.Log("sP_CL2LS_REQ_CHAR_SELECT");
			}
			Logger.Log("sP_LS2CL_REP_CHANGE_CHAR_NAME_SUCC");
			break;
		}
		case 553648152u:
			Logger.Log("P_LS2CL_REP_CHANGE_CHAR_NAME_FAIL " + csSocketData2.GetStructT<sP_LS2CL_REP_CHANGE_CHAR_NAME_FAIL>(0).iErrorCode);
			guiNameCreation.bGUIEnabled = true;
			break;
		case 553648139u:
		{
			Logger.Log("P_LS2CL_REP_CHAR_SELECT_SUCC");
			int num2 = 0;
			if (localized.local == eLocal.US)
			{
				cnEvent cnEvent5 = new cnEvent(2, 4, 10);
				cnEvent5[0] = 1;
				cnEvent.SendEvent(cnEvent5);
				num2 = (int)cnEvent5[0];
			}
			else if (localized.local == eLocal.KOREA)
			{
				cnEvent cnEvent6 = new cnEvent(2, 4, 2);
				cnEvent6[0] = 26;
				cnEvent.SendEvent(cnEvent6);
				num2 = (int)cnEvent6[0];
			}
			sP_CL2LS_REQ_SHARD_SELECT sP_CL2LS_REQ_SHARD_SELECT2 = new sP_CL2LS_REQ_SHARD_SELECT
			{
				ShardNum = (sbyte)num2
			};
			cnEvent cnEvent7 = new cnEvent(3, 2);
			csSocketData csSocketData5 = new csSocketData();
			csSocketData5.InitPacket(Marshal.SizeOf(typeof(sP_CL2LS_REQ_SHARD_SELECT)), 301989895);
			csSocketData5.SetStruct(sP_CL2LS_REQ_SHARD_SELECT2, 0);
			cnEvent7[0] = csSocketData5;
			cnEvent.SendEvent(cnEvent7);
			myEvent.iReturn = 1;
			guiNameCreation.bGUIEnabled = true;
			break;
		}
		case 553648140u:
			Logger.Log("P_LS2CL_REP_CHAR_SELECT_FAIL" + csSocketData2.GetStructT<sP_LS2CL_REP_CHAR_SELECT_FAIL>(0).iErrorCode);
			guiNameCreation.bGUIEnabled = true;
			break;
		case 553648143u:
		{
			Logger.Log("sP_LS2CL_REP_SHARD_SELECT_SUCC");
			sP_LS2CL_REP_SHARD_SELECT_SUCC structT3 = csSocketData2.GetStructT<sP_LS2CL_REP_SHARD_SELECT_SUCC>(0);
			long iEnterSerialKey = structT3.iEnterSerialKey;
			cnEvent cnEvent3 = new cnEvent(2, 7);
			cnEvent3[0] = iEnterSerialKey;
			cnEvent.SendEvent(cnEvent3);
			cnEvent3 = new cnEvent(2, 11);
			cnEvent.SendEvent(cnEvent3);
			int num = (int)cnEvent3[0];
			cnEvent3 = new cnEvent(3, 0);
			Encoding encoding = Encoding.Default;
			string value = encoding.GetString(structT3.g_FE_ServerIP);
			cnEvent3[0] = value;
			cnEvent3[1] = structT3.g_FE_ServerPort + num;
			cnEvent.SendEvent(cnEvent3);
			if (cnEvent3.iReturn == 0)
			{
				cnEvent3 = new cnEvent(2, 9);
				cnEvent.SendEvent(cnEvent3);
				string szID = (string)cnEvent3[0];
				sP_CL2FE_REQ_PC_ENTER sP_CL2FE_REQ_PC_ENTER2 = new sP_CL2FE_REQ_PC_ENTER
				{
					szID = szID,
					iEnterSerialKey = iEnterSerialKey
				};
				cnEvent3 = new cnEvent(3, 2);
				csSocketData csSocketData3 = new csSocketData();
				csSocketData3.InitPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ENTER)), 318767105);
				csSocketData3.SetStruct(sP_CL2FE_REQ_PC_ENTER2, 0);
				cnEvent3[0] = csSocketData3;
				cnEvent.SendEvent(cnEvent3);
				Logger.Log("P_CL2FE_REQ_PC_ENTER");
			}
			myEvent.iReturn = 1;
			break;
		}
		case 553648144u:
		{
			sP_LS2CL_REP_SHARD_SELECT_FAIL structT2 = csSocketData2.GetStructT<sP_LS2CL_REP_SHARD_SELECT_FAIL>(0);
			string message = $"sP_LS2CL_REP_SHARD_SELECT_FAIL : {structT2.iErrorCode}";
			Logger.Log(message);
			switch (structT2.iErrorCode)
			{
			case 0:
				Logger.Log(structT2.iErrorCode + " Enter fail: Shard number error");
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 193, "ShardSelectFail", "", (string[])null);
				break;
			case 1:
				Logger.Log(structT2.iErrorCode + " Enter fail: Shard connection error");
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 194, "ShardSelectFail", "", (string[])null);
				break;
			case 2:
				Logger.Log(structT2.iErrorCode + " Enter fail: Selected character error");
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 195, "ShardSelectFail", "", (string[])null);
				break;
			}
			break;
		}
		case 822083586u:
		{
			Logger.Log("P_FE2CL_REP_PC_ENTER_SUCC NameCreationMode");
			cnEvent cnEvent2 = new cnEvent(2, 0);
			cnEvent2[0] = 5;
			cnEvent.SendEvent(cnEvent2);
			sP_FE2CL_REP_PC_ENTER_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_REP_PC_ENTER_SUCC>(0);
			cnEvent2 = new cnEvent(2, 3, 4);
			cnEvent2[0] = structT;
			cnEvent.SendEvent(cnEvent2);
			GameFrame.uiServerTime = structT.uiSvrTime;
			guiNameCreation.bGUIEnabled = true;
			myEvent.iReturn = 1;
			break;
		}
		}
	}

	public void FinalNameCheck(cnEvent myEvent)
	{
		string text = (string)myEvent[0];
		string text2 = (string)myEvent[1];
		iFinalFirstNameIndex = (int)myEvent[2];
		iFinalMiddleNameIndex = (int)myEvent[3];
		iFinalLastNameIndex = (int)myEvent[4];
		if (guiNameCreation.bRandomName)
		{
			strFinalFirstName = text;
			strFinalLastName = text2;
			guiNameCreation.RandomNameSucc();
		}
		else if (localized.local == eLocal.US)
		{
			if (text.Length != 0 && text2.Length != 0)
			{
				guiNameCreation.bGUIEnabled = false;
				cnEvent cnEvent2 = new cnEvent(3, 2);
				sP_CL2LS_REQ_CHECK_CHAR_NAME sP_CL2LS_REQ_CHECK_CHAR_NAME2 = new sP_CL2LS_REQ_CHECK_CHAR_NAME
				{
					iFNCode = iFinalFirstNameIndex,
					iLNCode = iFinalLastNameIndex,
					iMNCode = iFinalMiddleNameIndex,
					szFirstName = text,
					szLastName = text2
				};
				csSocketData csSocketData2 = new csSocketData();
				csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_CL2LS_REQ_CHECK_CHAR_NAME)), 301989890);
				csSocketData2.SetStruct(sP_CL2LS_REQ_CHECK_CHAR_NAME2, 0);
				cnEvent2[0] = csSocketData2;
				cnEvent.SendEvent(cnEvent2);
			}
		}
		else if (localized.local == eLocal.KOREA)
		{
			guiNameCreation.bGUIEnabled = false;
			cnEvent cnEvent3 = new cnEvent(3, 2);
			sP_CL2LS_REQ_CHECK_CHAR_NAME sP_CL2LS_REQ_CHECK_CHAR_NAME3 = new sP_CL2LS_REQ_CHECK_CHAR_NAME
			{
				iFNCode = 0,
				iLNCode = 0,
				iMNCode = 0,
				szFirstName = "",
				szLastName = text2
			};
			csSocketData csSocketData3 = new csSocketData();
			csSocketData3.InitPacket(Marshal.SizeOf(typeof(sP_CL2LS_REQ_CHECK_CHAR_NAME)), 301989890);
			csSocketData3.SetStruct(sP_CL2LS_REQ_CHECK_CHAR_NAME3, 0);
			cnEvent3[0] = csSocketData3;
			Logger.Log("sP_CL2LS_REQ_CHECK_CHAR_NAME " + text + " " + text2 + " " + sP_CL2LS_REQ_CHECK_CHAR_NAME3.iFNCode + " " + sP_CL2LS_REQ_CHECK_CHAR_NAME3.iMNCode + " " + sP_CL2LS_REQ_CHECK_CHAR_NAME3.iLNCode);
			cnEvent.SendEvent(cnEvent3);
		}
	}

	public void InitMode(cnEvent myEvent)
	{
		Logger.Log("NameCreationMode InitMode");
		guiNameCreation = GetComponent(typeof(CnGuiNameCreation)) as CnGuiNameCreation;
		guiNameCreation.LoadAssets();
		guiSubmitName = GetComponent(typeof(CnGuiSubmitName)) as CnGuiSubmitName;
		gManager = GameObject.FindGameObjectWithTag("GlobalManager");
		schecker = gManager.GetComponent("SlangChecker") as SlangChecker;
		strFinalFirstName = "";
		strFinalLastName = "";
		iSlotNum = (int)myEvent[0];
		iNameCheckFlag = (int)myEvent[1];
		iPCUID = (long)myEvent[2];
		guiSubmitName.enabled = false;
		guiNameCreation.bGUIEnabled = true;
		SoundUtil.PlayLoopSound("CC Sound/CharacterCreation_Loop.mp3");
	}

	public void EnableSubmitNameWindow(bool bEnable)
	{
		guiSubmitName.enabled = bEnable;
		guiNameCreation.enabled = !bEnable;
	}

	public void SubmitName(cnEvent myEvent)
	{
		string text = (string)myEvent[0];
		string text2 = (string)myEvent[1];
		bFail = false;
		if (bFail)
		{
			Logger.Log("Name cannot be used");
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 192, "", "", (string[])null);
		}
		else if (CheckNameList(text, text2))
		{
			cnEvent cnEvent2 = new cnEvent();
			cnEvent2[0] = text;
			cnEvent2[1] = text2;
			cnEvent2[2] = 0;
			cnEvent2[3] = 0;
			cnEvent2[4] = 0;
			FinalNameCheck(cnEvent2);
		}
		else
		{
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 192, "", "", (string[])null);
		}
	}

	public void SubmitName2(cnEvent myEvent)
	{
		string text = (string)myEvent[0];
		bFail = false;
		if ((bool)schecker && !schecker.NameCheck(text))
		{
			Logger.Log("Firstname Slangcheck failed!");
			bFail = true;
		}
		if (bFail)
		{
			Logger.Log("Name cannot be used");
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 192, "", "", (string[])null);
			return;
		}
		cnEvent cnEvent2 = new cnEvent();
		cnEvent2[0] = "";
		cnEvent2[1] = text;
		cnEvent2[2] = 0;
		cnEvent2[3] = 0;
		cnEvent2[4] = 0;
		FinalNameCheck(cnEvent2);
	}

	public bool CheckNameList(string strFirst, string strLast)
	{
		string[] arrFirstName = guiNameCreation.arrFirstName;
		string[] arrMiddleName = guiNameCreation.arrMiddleName;
		string[] arrLastName = guiNameCreation.arrLastName;
		strFirst = strFirst.ToLower();
		strLast = strLast.ToLower();
		for (int i = 1; i < arrFirstName.Length; i++)
		{
			string text = arrFirstName[i];
			string strB = text.ToLower();
			if (string.Compare(strFirst, strB) != 0)
			{
				continue;
			}
			for (int j = 1; j < arrMiddleName.Length; j++)
			{
				string text2 = arrMiddleName[j];
				string text3 = text2.ToLower();
				if (text3.Length > strLast.Length)
				{
					continue;
				}
				string strA = strLast.Substring(0, text3.Length);
				if (string.Compare(strA, text3) != 0)
				{
					continue;
				}
				for (int k = 1; k < arrLastName.Length; k++)
				{
					string text4 = arrLastName[k];
					string strB2 = text4.ToLower();
					string strA2 = strLast.Substring(text3.Length - 1);
					if (string.Compare(strA2, strB2) == 0)
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	public void ExitNameCreation()
	{
		cnEvent cnEvent2 = new cnEvent(2, 0);
		cnEvent2[0] = 2;
		cnEvent.SendEvent(cnEvent2);
		cnEvent2 = new cnEvent(2, 3, 2);
		cnEvent.SendEvent(cnEvent2);
		SoundUtil.StopUIModeSound();
	}

	public void TempNameOk()
	{
		if (iNameCheckFlag == 2)
		{
			cnEvent cnEvent2 = new cnEvent(3, 2);
			sP_CL2LS_REQ_CHAR_SELECT sP_CL2LS_REQ_CHAR_SELECT2 = new sP_CL2LS_REQ_CHAR_SELECT
			{
				iPC_UID = iPCUID
			};
			csSocketData csSocketData2 = new csSocketData();
			csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_CL2LS_REQ_CHAR_SELECT)), 301989893);
			csSocketData2.SetStruct(sP_CL2LS_REQ_CHAR_SELECT2, 0);
			cnEvent2[0] = csSocketData2;
			cnEvent.SendEvent(cnEvent2);
			Logger.Log("sP_CL2LS_REQ_CHAR_SELECT");
		}
		else
		{
			cnEvent cnEvent3 = new cnEvent(2, 0);
			cnEvent3[0] = 3;
			cnEvent.SendEvent(cnEvent3);
			cnEvent3 = new cnEvent(2, 3, 1);
			cnEvent3[0] = temp;
			cnEvent3[1] = guiNameCreation.bGenerate;
			cnEvent3[2] = true;
			cnEvent.SendEvent(cnEvent3);
		}
	}

	private void ShardSelectFail()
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
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

public class CnCharSelectionMode : MonoBehaviour
{
	public enum FuncType
	{
		ReceivePacket,
		InitMode,
		InitMode2,
		InitMode3,
		IncrementMaxChar,
		Max
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated158
		{
			internal cnEvent _003C159_003AmyEvent_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated159
		{
			internal sP_CL2LS_REQ_CHAR_SELECT _003C160_003AplayRequest_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated160
		{
			internal csSocketData _003C161_003Adata_003E;
		}

		internal CnCharSelectionMode _003C1_003A_003C_003ETHIS_003E;

		internal sCharacterInfo _003C1_003Ainfo_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated160 _003C1_003Ascope161_003E;

		internal _003C_003Ec__CompilerGenerated158 _003C1_003Ascope159_003E;

		internal _003C_003Ec__CompilerGenerated159 _003C1_003Ascope160_003E;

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

		public _003C_003Ec__CompilerGenerated0(int _0024PC, CnCharSelectionMode parent)
		{
			this._0024PC = _0024PC;
			_003C1_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C1_003A_003C_003ETHIS_003E.isTutorial = true;
					goto case 1;
				case 1:
					if (!AssetLoader.IsReadyFor(AssetLoader.Mode.Tutorial))
					{
						_0024current = 0;
						_0024PC = 1;
						return true;
					}
					_ = 2;
					_003C1_003Ascope159_003E = new _003C_003Ec__CompilerGenerated158();
					_003C1_003Ascope159_003E._003C159_003AmyEvent_003E = new cnEvent(3, 2);
					_ = 3;
					_003C1_003Ascope160_003E = new _003C_003Ec__CompilerGenerated159();
					_003C1_003Ascope160_003E._003C160_003AplayRequest_003E = default;
					_003C1_003Ascope160_003E._003C160_003AplayRequest_003E.iPC_UID = _003C1_003Ainfo_003E.sStyle.iPC_UID;
					_ = 4;
					_003C1_003Ascope161_003E = new _003C_003Ec__CompilerGenerated160();
					_003C1_003Ascope161_003E._003C161_003Adata_003E = new csSocketData();
					_003C1_003Ascope161_003E._003C161_003Adata_003E.InitPacket(Marshal.SizeOf(typeof(sP_CL2LS_REQ_CHAR_SELECT)), 301989893);
					_003C1_003Ascope161_003E._003C161_003Adata_003E.SetStruct(_003C1_003Ascope160_003E._003C160_003AplayRequest_003E, 0);
					_003C1_003Ascope159_003E._003C159_003AmyEvent_003E[0] = _003C1_003Ascope161_003E._003C161_003Adata_003E;
					cnEvent.SendEvent(_003C1_003Ascope159_003E._003C159_003AmyEvent_003E);
					Logger.Log("sP_CL2LS_REQ_CHAR_SELECT");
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

	public int iLastPlayedSlotNum;

	public int iMaxCharacter;

	public int iCurCharacterIndex = -1;

	private string strID;

	public static int iPaymentFlag;

	public int iOpenBeta;

	public sCharacterInfo[] arrCharacterInfo = new sCharacterInfo[4];

	public int iCharsInArrCharacterInfo;

	private CnGuiCharSelection guiSelection;

	private MusicController mc;

	private int iServerSelected;

	private int iServerPortSelected;

	public int MAX_CHARACTER = 4;

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[5];

	public static string OwnName = "CharSelectionMode";

	public GameObject[] arrMyAvatars = new GameObject[4];

	public float fSpeed;

	private bool bWarpShard;

	public bool isTutorial;

	private sCharacterInfo tempInfo;

	public bool bPlayMovie;

	private cnMoviePlayer Player;

	private void Awake()
	{
		arrayCallFunc[0] = ReceivePacket;
		arrayCallFunc[1] = InitMode;
		arrayCallFunc[2] = InitMode2;
		arrayCallFunc[3] = InitMode3;
		arrayCallFunc[4] = IncrementMaxChar;
		fSpeed = 100f;
		mc = UnityEngine.Object.FindObjectOfType(typeof(MusicController)) as MusicController;
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
	}

	private void Update()
	{
		if (bPlayMovie)
		{
			if (Input.anyKeyDown)
			{
				bPlayMovie = false;
				UnityEngine.Object.Destroy(Player.gameObject);
				cnEvent sendevent = new cnEvent(9, 7);
				cnEvent.SendEvent(sendevent);
			}
			if (Player.IsDone())
			{
				bPlayMovie = false;
				UnityEngine.Object.Destroy(Player.gameObject);
				cnEvent sendevent2 = new cnEvent(9, 7);
				cnEvent.SendEvent(sendevent2);
			}
		}
		if (guiSelection.bMusic)
		{
			if ((bool)mc && mc.GetMusicVolume() == 0f)
			{
				guiSelection.ResetMusicOff();
			}
		}
		else if ((bool)mc && mc.GetMusicVolume() != 0f)
		{
			guiSelection.ResetMusicOff();
		}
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
		case 553648131u:
		{
			sP_LS2CL_REP_CHAR_INFO structT4 = csSocketData2.GetStructT<sP_LS2CL_REP_CHAR_INFO>(0);
			Logger.Log("char info slot " + structT4.iSlot + " level " + structT4.iLevel + " x " + structT4.iX + " y " + structT4.iY + " z " + structT4.iZ);
			SetCharacterInfo(structT4);
			myEvent.iReturn = 1;
			break;
		}
		case 553648139u:
		{
			Logger.Log("P_LS2CL_REP_CHAR_SELECT_SUCC");
			sP_CL2LS_REQ_SHARD_SELECT sP_CL2LS_REQ_SHARD_SELECT2 = new sP_CL2LS_REQ_SHARD_SELECT
			{
				ShardNum = (sbyte)iServerSelected
			};
			cnEvent cnEvent4 = new cnEvent(3, 2);
			csSocketData csSocketData4 = new csSocketData();
			csSocketData4.InitPacket(Marshal.SizeOf(typeof(sP_CL2LS_REQ_SHARD_SELECT)), 301989895);
			csSocketData4.SetStruct(sP_CL2LS_REQ_SHARD_SELECT2, 0);
			cnEvent4[0] = csSocketData4;
			cnEvent.SendEvent(cnEvent4);
			myEvent.iReturn = 1;
			break;
		}
		case 553648140u:
		{
			string message2 = $"sP_LS2CL_REP_CHAR_SELECT_FAIL : {csSocketData2.GetStructT<sP_LS2CL_REP_CHAR_SELECT_FAIL>(0).iErrorCode}";
			Logger.Log(message2);
			guiSelection.bGUIEnabled = true;
			myEvent.iReturn = 1;
			break;
		}
		case 553648143u:
		{
			Logger.Log("sP_LS2CL_REP_SHARD_SELECT_SUCC");
			sP_LS2CL_REP_SHARD_SELECT_SUCC structT3 = csSocketData2.GetStructT<sP_LS2CL_REP_SHARD_SELECT_SUCC>(0);
			long iEnterSerialKey = structT3.iEnterSerialKey;
			cnEvent cnEvent3 = new cnEvent(3, 0);
			Encoding encoding = Encoding.Default;
			string value = encoding.GetString(structT3.g_FE_ServerIP);
			cnEvent3[0] = value;
			cnEvent3[1] = structT3.g_FE_ServerPort + iServerPortSelected;
			cnEvent.SendEvent(cnEvent3);
			if (cnEvent3.iReturn == 0)
			{
				sP_CL2FE_REQ_PC_ENTER sP_CL2FE_REQ_PC_ENTER2 = new sP_CL2FE_REQ_PC_ENTER
				{
					szID = strID
				};
				Logger.Log(sP_CL2FE_REQ_PC_ENTER2.szID);
				sP_CL2FE_REQ_PC_ENTER2.iEnterSerialKey = iEnterSerialKey;
				cnEvent3 = new cnEvent(3, 2);
				csSocketData csSocketData3 = new csSocketData();
				csSocketData3.InitPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ENTER)), 318767105);
				csSocketData3.SetStruct(sP_CL2FE_REQ_PC_ENTER2, 0);
				cnEvent3[0] = csSocketData3;
				cnEvent.SendEvent(cnEvent3);
			}
			cnEvent3 = new cnEvent(2, 7);
			cnEvent3[0] = iEnterSerialKey;
			cnEvent.SendEvent(cnEvent3);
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
			Logger.Log("P_FE2CL_REP_PC_ENTER_SUCC CharSelectionMode");
			cnEvent cnEvent2 = new cnEvent(2, 0);
			cnEvent2[0] = 5;
			cnEvent.SendEvent(cnEvent2);
			sP_FE2CL_REP_PC_ENTER_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_REP_PC_ENTER_SUCC>(0);
			cnEvent2 = new cnEvent(2, 3, 4);
			cnEvent2[0] = structT;
			cnEvent.SendEvent(cnEvent2);
			GameFrame.uiServerTime = structT.uiSvrTime;
			guiSelection.bGUIEnabled = true;
			cnOption.soundOption.Apply();
			cnEvent sendevent = new cnEvent(9, 6);
			cnEvent.SendEvent(sendevent);
			guiSelection.bWarpShard = false;
			guiSelection.FreeAssets();
			break;
		}
		case 553648141u:
			UpdateOnDelete(csSocketData2.GetStructT<sP_LS2CL_REP_CHAR_DELETE_SUCC>(0).iSlotNum);
			break;
		}
	}

	private void InitMode(cnEvent myEvent)
	{
		isTutorial = false;
		for (int i = 0; i < MAX_CHARACTER; i++)
		{
			sCharacterInfo sCharacterInfo2 = new sCharacterInfo
			{
				arrItems = new sItemBase[9],
				bEmpty = true
			};
			arrCharacterInfo[i] = sCharacterInfo2;
		}
		iCharsInArrCharacterInfo = 0;
		guiSelection = GetComponent(typeof(CnGuiCharSelection)) as CnGuiCharSelection;
		guiSelection.bGUIEnabled = true;
		guiSelection.LoadAssets();
		iCurCharacterIndex = -1;
		sP_LS2CL_REP_LOGIN_SUCC sP_LS2CL_REP_LOGIN_SUCC2 = default;
		sP_LS2CL_REP_LOGIN_SUCC2 = (sP_LS2CL_REP_LOGIN_SUCC)myEvent[0];
		iLastPlayedSlotNum = sP_LS2CL_REP_LOGIN_SUCC2.iSlotNum;
		iMaxCharacter = sP_LS2CL_REP_LOGIN_SUCC2.iCharCount;
		strID = (string)myEvent[1];
		iServerSelected = (int)myEvent[2];
		iServerPortSelected = (int)myEvent[3];
		iPaymentFlag = sP_LS2CL_REP_LOGIN_SUCC2.iPaymentFlag;
		iOpenBeta = sP_LS2CL_REP_LOGIN_SUCC2.iOpenBetaFlag;
		if (iMaxCharacter == 0)
		{
			iCurCharacterIndex = -2;
			guiSelection.SetCharNames();
			SetCharacter3D();
		}
		myEvent.iReturn = 1;
		cnEvent cnEvent2 = new cnEvent(2, 6);
		cnEvent2[0] = strID;
		cnEvent.SendEvent(cnEvent2);
		cnEvent2 = new cnEvent(2, 8);
		cnEvent2[0] = iServerPortSelected;
		cnEvent.SendEvent(cnEvent2);
		bool flag = (bool)myEvent[4];
		bWarpShard = (bool)myEvent[5];
		guiSelection.bWarpShard = bWarpShard;
		if (flag)
		{
			Player = cnMoviePlayer.Play("intro.ogv");
			if (Player != null)
			{
				bPlayMovie = true;
				cnEvent sendevent = new cnEvent(9, 6);
				cnEvent.SendEvent(sendevent);
			}
		}
		guiSelection.ResetMusicOff();
	}

	private void InitMode2(cnEvent myevent)
	{
		isTutorial = false;
		guiSelection.bGUIEnabled = true;
		SetCharacter3D();
		guiSelection.LoadAssets();
		guiSelection.ResetMusicOff();
	}

	private void InitMode3(cnEvent myevent)
	{
		isTutorial = false;
		guiSelection.bGUIEnabled = true;
		sP_LS2CL_REP_CHAR_INFO characterInfo = (sP_LS2CL_REP_CHAR_INFO)myevent[0];
		IncrementMaxChar(myevent);
		SetCharacterInfo(characterInfo);
		guiSelection.LoadAssets();
		guiSelection.ResetMusicOff();
	}

	private void SetCharacterInfo(sP_LS2CL_REP_CHAR_INFO sCharInfo)
	{
		sCharacterInfo sCharacterInfo2 = new sCharacterInfo
		{
			arrItems = new sItemBase[9],
			bEmpty = false,
			iLevel = sCharInfo.iLevel,
			iSlotNumber = sCharInfo.iSlot,
			sStyle = sCharInfo.sPC_Style,
			sStyle2 = sCharInfo.sPC_Style2,
			iX = sCharInfo.iX,
			iY = sCharInfo.iY,
			iZ = sCharInfo.iZ
		};
		for (int i = 0; (long)i < 9L; i++)
		{
			ref sItemBase reference = ref sCharacterInfo2.arrItems[i];
			reference = sCharInfo.aEquip[i];
			Logger.Log(sCharacterInfo2.arrItems[i].iID + " " + sCharInfo.aEquip[i].iID);
		}
		arrCharacterInfo[sCharacterInfo2.iSlotNumber - 1] = sCharacterInfo2;
		iCharsInArrCharacterInfo++;
		if (iPaymentFlag == 0 && iCharsInArrCharacterInfo > 2 && sCharInfo.iSlot == iLastPlayedSlotNum)
		{
			iLastPlayedSlotNum = 1;
		}
		if (iCharsInArrCharacterInfo == iMaxCharacter)
		{
			guiSelection.SetCharNames();
			SetCharacter3D();
			UpdateCreateDeleteEnterButtonStatus();
		}
	}

	private void SetCharacter3D()
	{
		DressupAvatars();
		cnEvent sendevent = new cnEvent(9, 7);
		cnEvent.SendEvent(sendevent);
		cnSimpleCharRenderCamera cnSimpleCharRenderCamera2 = guiSelection.cam.GetComponent(typeof(cnSimpleCharRenderCamera)) as cnSimpleCharRenderCamera;
		sCharacterInfo sCharacterInfo2 = default;
		if (iCurCharacterIndex == -1)
		{
			for (int i = 0; i < MAX_CHARACTER; i++)
			{
				if (i + 1 == iLastPlayedSlotNum)
				{
					sCharacterInfo2 = arrCharacterInfo[i];
					iCurCharacterIndex = i;
					if (bWarpShard)
					{
						Play();
					}
					break;
				}
			}
			if (iCurCharacterIndex == -1 && iMaxCharacter > 0)
			{
				sCharacterInfo2 = arrCharacterInfo[0];
				iCurCharacterIndex = 0;
			}
		}
		else if (iCurCharacterIndex == -2)
		{
			for (int j = 0; j < MAX_CHARACTER; j++)
			{
				arrMyAvatars[j].SetActiveRecursively(state: false);
			}
		}
		else
		{
			sCharacterInfo2 = arrCharacterInfo[iCurCharacterIndex];
		}
		if (iCurCharacterIndex >= 0)
		{
			guiSelection.SetCurCharNameNLevel(iCurCharacterIndex, sCharacterInfo2.iLevel);
			for (int k = 0; k < iMaxCharacter; k++)
			{
				arrMyAvatars[k].SetActiveRecursively(state: true);
				cnAvatarStatus cnAvatarStatus2 = arrMyAvatars[k].GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				if (cnAvatarStatus2 != null && cnAvatarStatus2.actorSkin != null)
				{
					cnAvatarStatus2.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.Zipline, bActive: false);
				}
			}
			cnSimpleCharRenderCamera2.SetAvatar(arrMyAvatars[iCurCharacterIndex].transform);
		}
		Camera camera = guiSelection.cam.GetComponent(typeof(Camera)) as Camera;
		if ((bool)camera)
		{
			camera.enabled = false;
		}
	}

	public void SetCurCharacter(int iIndex)
	{
		iCurCharacterIndex = iIndex;
		cnSimpleCharRenderCamera cnSimpleCharRenderCamera2 = guiSelection.cam.GetComponent(typeof(cnSimpleCharRenderCamera)) as cnSimpleCharRenderCamera;
		cnSimpleCharRenderCamera2.vAngle.y = 0f;
		SetCharacter3D();
	}

	public void Play()
	{
		if (iCurCharacterIndex < 0)
		{
			guiSelection.bGUIEnabled = true;
			return;
		}
		cnEvent sendevent = new cnEvent(9, 6);
		cnEvent.SendEvent(sendevent);
		sCharacterInfo info = arrCharacterInfo[iCurCharacterIndex];
		if (info.sStyle2.iAppearanceFlag == 0)
		{
			cnOption.soundOption.Apply();
			sP_LS2CL_REP_SAVE_CHAR_NAME_SUCC sP_LS2CL_REP_SAVE_CHAR_NAME_SUCC2 = new sP_LS2CL_REP_SAVE_CHAR_NAME_SUCC
			{
				iPC_UID = info.sStyle.iPC_UID,
				iSlotNum = (sbyte)info.iSlotNumber,
				iGender = info.sStyle.iGender,
				szFirstName = info.sStyle.szFirstName,
				szLastName = info.sStyle.szLastName
			};
			cnEvent cnEvent2 = new cnEvent(2, 0);
			cnEvent2[0] = 3;
			cnEvent.SendEvent(cnEvent2);
			cnEvent2 = new cnEvent(2, 3, 1);
			cnEvent2[0] = sP_LS2CL_REP_SAVE_CHAR_NAME_SUCC2;
			if (info.sStyle.iNameCheck == 1)
			{
				cnEvent2[1] = true;
			}
			else
			{
				cnEvent2[1] = false;
			}
			cnEvent2[2] = false;
			cnEvent.SendEvent(cnEvent2);
			guiSelection.FreeAssets();
		}
		else if (info.sStyle.iNameCheck == 2)
		{
			Logger.Log("Name rejected!");
			tempInfo = info;
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 226, "NameRejected", "", (string[])null);
		}
		else if (info.sStyle2.iTutorialFlag == 0)
		{
			cnOption.soundOption.Apply();
			sendevent = new cnEvent(2, 0);
			sendevent[0] = 21;
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(2, 3, 1);
			sendevent[0] = info.sStyle.iPC_UID;
			sendevent[1] = cnDexterShipEventScene.eEventScene.SelectTutorial;
			sendevent[2] = 0;
			sendevent[3] = arrMyAvatars[iCurCharacterIndex];
			cnEvent.SendEvent(sendevent);
			guiSelection = GetComponent(typeof(CnGuiCharSelection)) as CnGuiCharSelection;
			guiSelection.FreeAssets();
		}
		else if (iPaymentFlag == 0 && info.sStyle2.iPayzoneFlag == 1)
		{
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 196, "", "", (string[])null);
			guiSelection.bGUIEnabled = true;
		}
		else
		{
			cnEvent sendevent2 = new cnEvent(2, 12);
			cnEvent.SendEvent(sendevent2);
			GameFrame.DongReady();
			AssetLoader.bFullScreen = true;
			StartCoroutine(IsTotorialLoad(info));
		}
	}

	private IEnumerator IsTotorialLoad(sCharacterInfo info)
	{
		_ = 1;
		_003C_003Ec__CompilerGenerated0 obj = new _003C_003Ec__CompilerGenerated0(0, this);
		obj._003C1_003Ainfo_003E = info;
		return obj;
	}

	public void DeleteCharacter(string strFirstName)
	{
		if (iCharsInArrCharacterInfo > 0)
		{
			sCharacterInfo sCharacterInfo2 = arrCharacterInfo[iCurCharacterIndex];
			if ((sCharacterInfo2.sStyle.iNameCheck == 1 && sCharacterInfo2.sStyle.szFirstName == strFirstName) || (sCharacterInfo2.sStyle.iNameCheck != 1 && strFirstName == "Player"))
			{
				cnEvent cnEvent2 = new cnEvent(3, 2);
				sP_CL2LS_REQ_CHAR_DELETE sP_CL2LS_REQ_CHAR_DELETE2 = new sP_CL2LS_REQ_CHAR_DELETE
				{
					iPC_UID = sCharacterInfo2.sStyle.iPC_UID
				};
				csSocketData csSocketData2 = new csSocketData();
				csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_CL2LS_REQ_CHAR_DELETE)), 301989894);
				csSocketData2.SetStruct(sP_CL2LS_REQ_CHAR_DELETE2, 0);
				cnEvent2[0] = csSocketData2;
				cnEvent.SendEvent(cnEvent2);
				guiSelection.bDeleteUIEnabled = false;
			}
		}
		guiSelection.strFirstName = "";
	}

	public void UpdateOnDelete(int iSlotNum)
	{
		arrCharacterInfo[iSlotNum - 1].bEmpty = true;
		iMaxCharacter--;
		iCharsInArrCharacterInfo--;
		if (iCharsInArrCharacterInfo == 0)
		{
			iCurCharacterIndex = -2;
			guiSelection.strCurName = "";
			guiSelection.strLevel = "";
		}
		else
		{
			iCurCharacterIndex = 0;
		}
		guiSelection.ClearCharNames();
		guiSelection.SetCharNames();
		SetCharacter3D();
		guiSelection.bDeletePressed = false;
		guiSelection.bGUIEnabled = true;
		guiSelection.bDeleteUIEnabled = true;
		UpdateCreateDeleteEnterButtonStatus();
	}

	public int FindEmptySlot()
	{
		bool flag = false;
		int mAX_CHARACTER = MAX_CHARACTER;
		if (iOpenBeta == 1)
		{
			if (arrCharacterInfo[0].bEmpty)
			{
				return 1;
			}
		}
		else if (iPaymentFlag == 0)
		{
			if (arrCharacterInfo[0].bEmpty)
			{
				return 1;
			}
			if (arrCharacterInfo[1].bEmpty)
			{
				return 2;
			}
		}
		else
		{
			for (int i = 0; i < MAX_CHARACTER; i++)
			{
				if (arrCharacterInfo[i].bEmpty)
				{
					return i + 1;
				}
			}
		}
		return 0;
	}

	public void CreateCharacter()
	{
		int num = FindEmptySlot();
		if (num != 0)
		{
			cnOption.soundOption.Apply();
			cnEvent cnEvent2 = new cnEvent(2, 0);
			cnEvent2[0] = 21;
			cnEvent.SendEvent(cnEvent2);
			cnEvent2 = new cnEvent(2, 3, 1);
			cnEvent2[0] = 0L;
			cnEvent2[1] = cnDexterShipEventScene.eEventScene.NameCreate;
			cnEvent2[2] = num;
			cnEvent2[3] = null;
			cnEvent.SendEvent(cnEvent2);
			cnEvent2 = new cnEvent(9, 6);
			cnEvent.SendEvent(cnEvent2);
			guiSelection = GetComponent(typeof(CnGuiCharSelection)) as CnGuiCharSelection;
			guiSelection.FreeAssets();
		}
	}

	public void Logout()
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

	public void RotateLeft()
	{
		if (iCharsInArrCharacterInfo != 0)
		{
			cnSimpleCharRenderCamera cnSimpleCharRenderCamera2 = guiSelection.cam.GetComponent(typeof(cnSimpleCharRenderCamera)) as cnSimpleCharRenderCamera;
			cnSimpleCharRenderCamera2.vAngle.y -= Time.smoothDeltaTime * fSpeed;
		}
	}

	public void RotateRight()
	{
		if (iCharsInArrCharacterInfo != 0)
		{
			cnSimpleCharRenderCamera cnSimpleCharRenderCamera2 = guiSelection.cam.GetComponent(typeof(cnSimpleCharRenderCamera)) as cnSimpleCharRenderCamera;
			cnSimpleCharRenderCamera2.vAngle.y += Time.smoothDeltaTime * fSpeed;
		}
	}

	public void IncrementMaxChar(cnEvent myevent)
	{
		iMaxCharacter++;
		UpdateCreateDeleteEnterButtonStatus();
	}

	public void DressupAvatars()
	{
		for (int i = 0; i < MAX_CHARACTER; i++)
		{
			UnityEngine.Object.Destroy(arrMyAvatars[i]);
			string text = "myAvatar" + i;
			arrMyAvatars[i] = new GameObject(text);
			arrMyAvatars[i].transform.parent = base.transform;
			arrMyAvatars[i].AddComponent<cnAvatarStatus>();
			Transform transform = arrMyAvatars[i].transform;
			Vector3 position = new Vector3(0f, i * 5, 0f);
			transform.position = position;
		}
		for (int j = 0; j < MAX_CHARACTER; j++)
		{
			for (int k = 0; (long)k < 9L; k++)
			{
				Logger.Log(arrCharacterInfo[j].arrItems[k].iID);
			}
		}
		for (int l = 0; l < MAX_CHARACTER; l++)
		{
			sCharacterInfo sCharacterInfo2 = arrCharacterInfo[l];
			if (!sCharacterInfo2.bEmpty)
			{
				cnAvatarStatus cnAvatarStatus2 = null;
				cnAvatarStatus2 = arrMyAvatars[l].GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				int num = (sCharacterInfo2.arrItems[2].iOpt >> 16) & 0xFFFF;
				if (localized.combine == eCombine.eUse && num > 0)
				{
					cnAvatarStatus2.iEquipSlot[2] = num;
				}
				else
				{
					cnAvatarStatus2.iEquipSlot[2] = sCharacterInfo2.arrItems[2].iID;
				}
				Logger.Log("EQUIP_SLOT_LOWERBODY " + cnAvatarStatus2.iEquipSlot[2]);
				num = (sCharacterInfo2.arrItems[1].iOpt >> 16) & 0xFFFF;
				if (localized.combine == eCombine.eUse && num > 0)
				{
					cnAvatarStatus2.iEquipSlot[1] = num;
				}
				else
				{
					cnAvatarStatus2.iEquipSlot[1] = sCharacterInfo2.arrItems[1].iID;
				}
				Logger.Log("EQUIP_SLOT_UPPERBODY " + cnAvatarStatus2.iEquipSlot[1]);
				num = (sCharacterInfo2.arrItems[3].iOpt >> 16) & 0xFFFF;
				if (localized.combine == eCombine.eUse && num > 0)
				{
					cnAvatarStatus2.iEquipSlot[3] = num;
				}
				else
				{
					cnAvatarStatus2.iEquipSlot[3] = sCharacterInfo2.arrItems[3].iID;
				}
				Logger.Log("EQUIP_SLOT_FOOT " + cnAvatarStatus2.iEquipSlot[3]);
				num = (sCharacterInfo2.arrItems[0].iOpt >> 16) & 0xFFFF;
				if (localized.combine == eCombine.eUse && num > 0)
				{
					cnAvatarStatus2.iEquipSlot[0] = num;
				}
				else
				{
					cnAvatarStatus2.iEquipSlot[0] = sCharacterInfo2.arrItems[0].iID;
				}
				Logger.Log("EQUIP_SLOT_HAND " + cnAvatarStatus2.iEquipSlot[0]);
				num = (sCharacterInfo2.arrItems[6].iOpt >> 16) & 0xFFFF;
				if (localized.combine == eCombine.eUse && num > 0)
				{
					cnAvatarStatus2.iEquipSlot[6] = num;
				}
				else
				{
					cnAvatarStatus2.iEquipSlot[6] = sCharacterInfo2.arrItems[6].iID;
				}
				Logger.Log("EQUIP_SLOT_BACK " + cnAvatarStatus2.iEquipSlot[6]);
				num = (sCharacterInfo2.arrItems[5].iOpt >> 16) & 0xFFFF;
				if (localized.combine == eCombine.eUse && num > 0)
				{
					cnAvatarStatus2.iEquipSlot[5] = num;
				}
				else
				{
					cnAvatarStatus2.iEquipSlot[5] = sCharacterInfo2.arrItems[5].iID;
				}
				Logger.Log("EQUIP_SLOT_FACE " + cnAvatarStatus2.iEquipSlot[5]);
				num = (sCharacterInfo2.arrItems[4].iOpt >> 16) & 0xFFFF;
				if (localized.combine == eCombine.eUse && num > 0)
				{
					cnAvatarStatus2.iEquipSlot[4] = num;
				}
				else
				{
					cnAvatarStatus2.iEquipSlot[4] = sCharacterInfo2.arrItems[4].iID;
				}
				Logger.Log("EQUIP_SLOT_HEAD " + cnAvatarStatus2.iEquipSlot[4]);
				cnAvatarStatus2.SetLook(sCharacterInfo2.sStyle);
				if (cnAvatarStatus2.iAniStyle == 0)
				{
					((Component)cnAvatarStatus2.Model).GetComponent<Animation>().Play("stand1");
				}
				else if (cnAvatarStatus2.iAniStyle == 1)
				{
					((Component)cnAvatarStatus2.Model).GetComponent<Animation>().Play("stand1");
				}
				else if (cnAvatarStatus2.iAniStyle == 2)
				{
					((Component)cnAvatarStatus2.Model).GetComponent<Animation>().Play("pistolstand1");
				}
				else if (cnAvatarStatus2.iAniStyle == 3)
				{
					((Component)cnAvatarStatus2.Model).GetComponent<Animation>().Play("riflestand1");
				}
				else if (cnAvatarStatus2.iAniStyle == 4)
				{
					((Component)cnAvatarStatus2.Model).GetComponent<Animation>().Play("rocketstand1");
				}
				else
				{
					((Component)cnAvatarStatus2.Model).GetComponent<Animation>().Play("stand1");
				}
				cnSimpleCharRenderCamera cnSimpleCharRenderCamera2 = guiSelection.camMyAvatars[l].GetComponent(typeof(cnSimpleCharRenderCamera)) as cnSimpleCharRenderCamera;
				Transform avatar = AvatarUtil.FindObjectByName(arrMyAvatars[l].transform, "Bip01 Head");
				cnSimpleCharRenderCamera2.SetAvatar(avatar);
				Camera camera = guiSelection.camMyAvatars[l].GetComponent(typeof(Camera)) as Camera;
				if ((bool)camera)
				{
					camera.enabled = false;
				}
			}
		}
	}

	private void UpdateCreateDeleteEnterButtonStatus()
	{
		if (iOpenBeta == 1)
		{
			if (arrCharacterInfo[0].bEmpty)
			{
				guiSelection.bCreateButtonEnable = true;
			}
			else
			{
				guiSelection.bCreateButtonEnable = false;
			}
		}
		else if (iPaymentFlag == 1)
		{
			if (iMaxCharacter == MAX_CHARACTER)
			{
				guiSelection.bCreateButtonEnable = false;
			}
			else
			{
				guiSelection.bCreateButtonEnable = true;
			}
		}
		else if (!arrCharacterInfo[0].bEmpty && !arrCharacterInfo[1].bEmpty)
		{
			guiSelection.bCreateButtonEnable = false;
		}
		else
		{
			guiSelection.bCreateButtonEnable = true;
		}
		if (iMaxCharacter == 0)
		{
			guiSelection.bDeleteButtonEnable = false;
			guiSelection.bEnterButtonEnabled = false;
		}
		else
		{
			guiSelection.bDeleteButtonEnable = true;
			guiSelection.bEnterButtonEnabled = true;
		}
	}

	private void ShardSelectFail()
	{
		Logout();
	}

	private void NameRejected()
	{
		cnOption.soundOption.Apply();
		cnEvent cnEvent2 = new cnEvent(2, 0);
		cnEvent2[0] = 4;
		cnEvent.SendEvent(cnEvent2);
		cnEvent2 = new cnEvent(2, 3, 0);
		cnEvent2[0] = tempInfo.iSlotNumber;
		cnEvent2[1] = (int)tempInfo.sStyle.iNameCheck;
		cnEvent2[2] = tempInfo.sStyle.iPC_UID;
		cnEvent.SendEvent(cnEvent2);
		guiSelection = GetComponent(typeof(CnGuiCharSelection)) as CnGuiCharSelection;
		guiSelection.FreeAssets();
	}
}

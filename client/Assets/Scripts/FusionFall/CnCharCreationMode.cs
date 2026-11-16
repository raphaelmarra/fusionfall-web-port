using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

public class CnCharCreationMode : MonoBehaviour
{
	public enum FuncType
	{
		ReceivePacket,
		InitCreationMode,
		Max
	}

	public delegate void ManagerFunc(cnEvent myevent);

	public CnGuiCharCreation guiCreation;

	public GameObject avatarMale;

	public GameObject avatarFemale;

	private float fAvatarMaleHead;

	private float fAvatarFemaleHead;

	private float fCamHeight;

	private float fCamDistance;

	private float fZoomInLimit = 1f;

	private float fZoomOutLimit = 3f;

	public sPCStyle sStyle;

	public int[] iEquipSlot = new int[9];

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[2];

	private int iSlotNumber;

	private bool bGeneratedName = true;

	private bool bAppearanceFlag;

	public float fSpeed = 100f;

	private void Start()
	{
	}

	private void Awake()
	{
		arrayCallFunc[0] = ReceivePacket;
		arrayCallFunc[1] = InitCreationMode;
		guiCreation = GetComponent(typeof(CnGuiCharCreation)) as CnGuiCharCreation;
	}

	private void Update()
	{
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
	}

	private void InitCreationMode(cnEvent myEvent)
	{
		guiCreation.LoadAssets();
		if (avatarMale == null)
		{
			avatarMale = new GameObject("avatarMale");
			avatarMale.transform.parent = transform;
			avatarMale.AddComponent<cnAvatarStatus>();
		}
		if (avatarFemale == null)
		{
			avatarFemale = new GameObject("avatarFemale");
			avatarFemale.transform.parent = transform;
			avatarFemale.AddComponent<cnAvatarStatus>();
		}
		sP_LS2CL_REP_SAVE_CHAR_NAME_SUCC sP_LS2CL_REP_SAVE_CHAR_NAME_SUCC2 = (sP_LS2CL_REP_SAVE_CHAR_NAME_SUCC)myEvent[0];
		sStyle.iPC_UID = sP_LS2CL_REP_SAVE_CHAR_NAME_SUCC2.iPC_UID;
		iSlotNumber = sP_LS2CL_REP_SAVE_CHAR_NAME_SUCC2.iSlotNum;
		sStyle.szFirstName = sP_LS2CL_REP_SAVE_CHAR_NAME_SUCC2.szFirstName;
		sStyle.szLastName = sP_LS2CL_REP_SAVE_CHAR_NAME_SUCC2.szLastName;
		bGeneratedName = (bool)myEvent[1];
		bAppearanceFlag = (bool)myEvent[2];
		if (bGeneratedName)
		{
			sStyle.iNameCheck = 1;
		}
		else
		{
			sStyle.iNameCheck = 0;
		}
		sStyle.iGender = 1;
		guiCreation.SetGender(sStyle.iGender);
		RandomCharacter();
		guiCreation.bGUIEnabled = true;
		SoundUtil.PlayLoopSound("CC Sound/CharacterCreation_Loop.mp3");
	}

	public void RandomCharacter()
	{
		cnSimpleCharRenderCamera cnSimpleCharRenderCamera2 = GetComponentInChildren(typeof(cnSimpleCharRenderCamera)) as cnSimpleCharRenderCamera;
		guiCreation.SetGender(sStyle.iGender);
		sStyle.iSkinColor = (sbyte)Random.Range(1, 13);
		guiCreation.SetSkinColor(sStyle.iSkinColor);
		sStyle.iHairColor = (sbyte)Random.Range(1, 19);
		guiCreation.SetHairColor(sStyle.iHairColor);
		int num = 0;
		cnEvent cnEvent2;
		if (sStyle.iGender == 1)
		{
			num = Random.Range(2, guiCreation.iFaceMMax + 2);
			cnEvent2 = new cnEvent(1, 1);
			cnEvent2[0] = 30;
			cnEvent2[1] = 0;
			cnEvent2[2] = num;
			cnEvent.SendEvent(cnEvent2);
			CreationItemElement creationItemElement = (CreationItemElement)cnEvent2[0];
			sStyle.iFaceStyle = (sbyte)creationItemElement.m_iFaceM;
		}
		else
		{
			num = Random.Range(2, guiCreation.iFaceFMax + 2);
			cnEvent2 = new cnEvent(1, 1);
			cnEvent2[0] = 30;
			cnEvent2[1] = 0;
			cnEvent2[2] = num;
			cnEvent.SendEvent(cnEvent2);
			CreationItemElement creationItemElement2 = (CreationItemElement)cnEvent2[0];
			sStyle.iFaceStyle = (sbyte)creationItemElement2.m_iFaceF;
		}
		guiCreation.SetFaceStyle(num);
		cnEvent2 = new cnEvent(1, 1);
		cnEvent2[0] = 18;
		cnEvent2[1] = 1;
		cnEvent2[2] = (int)sStyle.iFaceStyle;
		cnEvent.SendEvent(cnEvent2);
		StringTableElement stringTableElement = (StringTableElement)cnEvent2[0];
		guiCreation.strFaceText = stringTableElement.m_strName;
		int num2 = 0;
		if (sStyle.iGender == 1)
		{
			num2 = Random.Range(2, guiCreation.iHairMMax + 2);
			cnEvent2 = new cnEvent(1, 1);
			cnEvent2[0] = 30;
			cnEvent2[1] = 0;
			cnEvent2[2] = num2;
			cnEvent.SendEvent(cnEvent2);
			CreationItemElement creationItemElement3 = (CreationItemElement)cnEvent2[0];
			sStyle.iHairStyle = (sbyte)creationItemElement3.m_iHairM;
		}
		else
		{
			num2 = Random.Range(2, guiCreation.iHairFMax + 2);
			cnEvent2 = new cnEvent(1, 1);
			cnEvent2[0] = 30;
			cnEvent2[1] = 0;
			cnEvent2[2] = num2;
			cnEvent.SendEvent(cnEvent2);
			CreationItemElement creationItemElement4 = (CreationItemElement)cnEvent2[0];
			sStyle.iHairStyle = (sbyte)creationItemElement4.m_iHairF;
		}
		guiCreation.SetHairStyle(num2);
		cnEvent2 = new cnEvent(1, 1);
		cnEvent2[0] = 21;
		cnEvent2[1] = 1;
		cnEvent2[2] = (int)sStyle.iHairStyle;
		cnEvent.SendEvent(cnEvent2);
		stringTableElement = (StringTableElement)cnEvent2[0];
		guiCreation.strHairText = stringTableElement.m_strName;
		sStyle.iEyeColor = (sbyte)Random.Range(1, 6);
		guiCreation.SetEyeColor(sStyle.iEyeColor);
		sStyle.iBody = (sbyte)Random.Range(0, 3);
		guiCreation.SetBuild(sStyle.iBody);
		sStyle.iHeight = (sbyte)Random.Range(0, 5);
		guiCreation.SetHeight(sStyle.iHeight);
		int num3 = 0;
		if (sStyle.iGender == 1)
		{
			num3 = Random.Range(2, guiCreation.iShirtMMax + 2);
			cnEvent2 = new cnEvent(1, 1);
			cnEvent2[0] = 30;
			cnEvent2[1] = 0;
			cnEvent2[2] = num3;
			cnEvent.SendEvent(cnEvent2);
			CreationItemElement creationItemElement5 = (CreationItemElement)cnEvent2[0];
			iEquipSlot[1] = creationItemElement5.m_iShirtM;
		}
		else
		{
			num3 = Random.Range(2, guiCreation.iShirtFMax + 2);
			cnEvent2 = new cnEvent(1, 1);
			cnEvent2[0] = 30;
			cnEvent2[1] = 0;
			cnEvent2[2] = num3;
			cnEvent.SendEvent(cnEvent2);
			CreationItemElement creationItemElement6 = (CreationItemElement)cnEvent2[0];
			iEquipSlot[1] = creationItemElement6.m_iShirtF;
		}
		guiCreation.SetShirt(num3);
		int num4 = 0;
		if (sStyle.iGender == 1)
		{
			num4 = Random.Range(2, guiCreation.iPantsMMax + 2);
			cnEvent2 = new cnEvent(1, 1);
			cnEvent2[0] = 30;
			cnEvent2[1] = 0;
			cnEvent2[2] = num4;
			cnEvent.SendEvent(cnEvent2);
			CreationItemElement creationItemElement7 = (CreationItemElement)cnEvent2[0];
			iEquipSlot[2] = creationItemElement7.m_iPantsM;
		}
		else
		{
			num4 = Random.Range(2, guiCreation.iPantsFMax + 2);
			cnEvent2 = new cnEvent(1, 1);
			cnEvent2[0] = 30;
			cnEvent2[1] = 0;
			cnEvent2[2] = num4;
			cnEvent.SendEvent(cnEvent2);
			CreationItemElement creationItemElement8 = (CreationItemElement)cnEvent2[0];
			iEquipSlot[2] = creationItemElement8.m_iPantsF;
		}
		guiCreation.SetPants(num4);
		int num5 = 0;
		if (sStyle.iGender == 1)
		{
			num5 = Random.Range(2, guiCreation.iShoesMMax + 2);
			cnEvent2 = new cnEvent(1, 1);
			cnEvent2[0] = 30;
			cnEvent2[1] = 0;
			cnEvent2[2] = num5;
			cnEvent.SendEvent(cnEvent2);
			CreationItemElement creationItemElement9 = (CreationItemElement)cnEvent2[0];
			iEquipSlot[3] = creationItemElement9.m_iShoesM;
		}
		else
		{
			num5 = Random.Range(2, guiCreation.iShoesFMax + 2);
			cnEvent2 = new cnEvent(1, 1);
			cnEvent2[0] = 30;
			cnEvent2[1] = 0;
			cnEvent2[2] = num5;
			cnEvent.SendEvent(cnEvent2);
			CreationItemElement creationItemElement10 = (CreationItemElement)cnEvent2[0];
			iEquipSlot[3] = creationItemElement10.m_iShoesF;
		}
		guiCreation.SetShoes(num5);
		cnAvatarStatus cnAvatarStatus2 = default;
		if (sStyle.iGender == 1)
		{
			avatarFemale.SetActiveRecursively(state: false);
			avatarMale.SetActiveRecursively(state: true);
			cnAvatarStatus2 = avatarMale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
			cnSimpleCharRenderCamera2.SetAvatar(avatarMale.transform);
		}
		else if (sStyle.iGender == 2)
		{
			avatarFemale.SetActiveRecursively(state: true);
			avatarMale.SetActiveRecursively(state: false);
			cnAvatarStatus2 = avatarFemale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
			cnSimpleCharRenderCamera2.SetAvatar(avatarFemale.transform);
		}
		cnAvatarStatus2.iEquipSlot = iEquipSlot;
		cnAvatarStatus2.SetLook(sStyle);
		((Component)cnAvatarStatus2.Model).GetComponent<Animation>().Play("stand1");
		fCamHeight = cnSimpleCharRenderCamera2.fHeight;
		fCamDistance = cnSimpleCharRenderCamera2.Distance;
		if (sStyle.iGender == 1)
		{
			Transform transform = AvatarUtil.FindObjectByName(avatarMale.transform, "Bip01 Head");
			fAvatarMaleHead = transform.position.y;
		}
		else
		{
			Transform transform2 = AvatarUtil.FindObjectByName(avatarFemale.transform, "Bip01 Head");
			fAvatarFemaleHead = transform2.position.y;
		}
		Camera camera = GetComponentInChildren(typeof(Camera)) as Camera;
		if ((bool)camera)
		{
			camera.enabled = false;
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
		case 553648137u:
		{
			cnEvent cnEvent4 = new cnEvent(2, 0);
			cnEvent4[0] = 21;
			cnEvent.SendEvent(cnEvent4);
			cnEvent4 = new cnEvent(2, 3, 1);
			cnEvent4[0] = sStyle.iPC_UID;
			cnEvent4[1] = cnDexterShipEventScene.eEventScene.SelectTutorial;
			cnEvent4[2] = 0;
			if (avatarMale.active)
			{
				cnEvent4[3] = avatarMale;
			}
			else
			{
				cnEvent4[3] = avatarFemale;
			}
			cnEvent.SendEvent(cnEvent4);
			cnEvent4.Clear();
			cnEvent4 = new cnEvent(2, 4, 4);
			cnEvent4[0] = 2;
			cnEvent.SendEvent(cnEvent4);
			cnEvent4 = new cnEvent(2, 17);
			cnEvent.SendEvent(cnEvent4);
			SoundUtil.StopUIModeSound();
			Logger.Log("P_LS2CL_REP_CHAR_CREATE_SUCC");
			break;
		}
		case 553648138u:
			Logger.Log("P_LS2CL_REP_CHAR_CREATE_FAIL");
			Logger.Log(csSocketData2.GetStructT<sP_LS2CL_REP_CHAR_CREATE_FAIL>(0).iErrorCode.ToString());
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
			csSocketData csSocketData4 = new csSocketData();
			csSocketData4.InitPacket(Marshal.SizeOf(typeof(sP_CL2LS_REQ_SHARD_SELECT)), 301989895);
			csSocketData4.SetStruct(sP_CL2LS_REQ_SHARD_SELECT2, 0);
			cnEvent7[0] = csSocketData4;
			cnEvent.SendEvent(cnEvent7);
			break;
		}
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
			cnEvent cnEvent2 = new cnEvent(2, 0);
			cnEvent2[0] = 5;
			cnEvent.SendEvent(cnEvent2);
			sP_FE2CL_REP_PC_ENTER_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_REP_PC_ENTER_SUCC>(0);
			cnEvent2 = new cnEvent(2, 3, 4);
			cnEvent2[0] = structT;
			cnEvent.SendEvent(cnEvent2);
			GameFrame.uiServerTime = structT.uiSvrTime;
			guiCreation.bGUIEnabled = true;
			break;
		}
		case 822083585u:
			Debug.Log("PC Enter fail (error code : " + csSocketData2.GetStructT<sP_FE2CL_REP_PC_ENTER_FAIL>(0).iErrorCode + ")");
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 152, "EndGame", "", (string[])null);
			break;
		}
	}

	public void GenderSelected(int iGender)
	{
		sStyle.iGender = (sbyte)iGender;
		cnSimpleCharRenderCamera cnSimpleCharRenderCamera2 = GetComponentInChildren(typeof(cnSimpleCharRenderCamera)) as cnSimpleCharRenderCamera;
		cnAvatarStatus cnAvatarStatus2 = new cnAvatarStatus();
		switch (iGender)
		{
		case 1:
		{
			avatarFemale.SetActiveRecursively(state: false);
			avatarMale.SetActiveRecursively(state: true);
			cnAvatarStatus2 = avatarMale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
			cnSimpleCharRenderCamera2.SetAvatar(avatarFemale.transform);
			cnEvent cnEvent2;
			if (guiCreation.iFaceStyleSelected > guiCreation.iFaceMMax)
			{
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = guiCreation.iFaceMMax + 1;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement11 = (CreationItemElement)cnEvent2[0];
				sStyle.iFaceStyle = (sbyte)creationItemElement11.m_iFaceM;
				guiCreation.SetFaceStyle(guiCreation.iFaceMMax + 1);
			}
			else
			{
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = guiCreation.iFaceStyleSelected;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement12 = (CreationItemElement)cnEvent2[0];
				sStyle.iFaceStyle = (sbyte)creationItemElement12.m_iFaceM;
			}
			cnEvent2.Clear();
			cnEvent2 = new cnEvent(1, 1);
			cnEvent2[0] = 18;
			cnEvent2[1] = 1;
			cnEvent2[2] = (int)sStyle.iFaceStyle;
			cnEvent.SendEvent(cnEvent2);
			StringTableElement stringTableElement2 = (StringTableElement)cnEvent2[0];
			guiCreation.strFaceText = stringTableElement2.m_strName;
			if (guiCreation.iHairStyleSelected > guiCreation.iHairMMax)
			{
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = guiCreation.iHairMMax + 1;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement13 = (CreationItemElement)cnEvent2[0];
				sStyle.iHairStyle = (sbyte)creationItemElement13.m_iHairM;
				guiCreation.SetHairStyle(guiCreation.iHairMMax + 1);
			}
			else
			{
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = guiCreation.iHairStyleSelected;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement14 = (CreationItemElement)cnEvent2[0];
				sStyle.iHairStyle = (sbyte)creationItemElement14.m_iHairM;
			}
			cnEvent2.Clear();
			cnEvent2 = new cnEvent(1, 1);
			cnEvent2[0] = 21;
			cnEvent2[1] = 1;
			cnEvent2[2] = (int)sStyle.iHairStyle;
			cnEvent.SendEvent(cnEvent2);
			stringTableElement2 = (StringTableElement)cnEvent2[0];
			guiCreation.strHairText = stringTableElement2.m_strName;
			if (guiCreation.iShirtSelected > guiCreation.iShirtMMax)
			{
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = guiCreation.iShirtMMax + 1;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement15 = (CreationItemElement)cnEvent2[0];
				iEquipSlot[1] = creationItemElement15.m_iShirtM;
				guiCreation.SetShirt(guiCreation.iShirtMMax + 1);
			}
			else
			{
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = guiCreation.iShirtSelected;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement16 = (CreationItemElement)cnEvent2[0];
				iEquipSlot[1] = creationItemElement16.m_iShirtM;
				guiCreation.SetShirt(guiCreation.iShirtSelected);
			}
			if (guiCreation.iPantsSelected > guiCreation.iPantsFMax)
			{
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = guiCreation.iPantsMMax + 1;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement17 = (CreationItemElement)cnEvent2[0];
				iEquipSlot[2] = creationItemElement17.m_iPantsM;
				guiCreation.SetPants(guiCreation.iPantsMMax + 1);
			}
			else
			{
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = guiCreation.iPantsSelected;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement18 = (CreationItemElement)cnEvent2[0];
				iEquipSlot[2] = creationItemElement18.m_iPantsM;
				guiCreation.SetPants(guiCreation.iPantsSelected);
			}
			if (guiCreation.iShoesSelected > guiCreation.iShoesMMax)
			{
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = guiCreation.iShoesMMax + 1;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement19 = (CreationItemElement)cnEvent2[0];
				iEquipSlot[3] = creationItemElement19.m_iShoesM;
				guiCreation.SetShoes(guiCreation.iShoesMMax + 1);
			}
			else
			{
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = guiCreation.iShoesSelected;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement20 = (CreationItemElement)cnEvent2[0];
				iEquipSlot[3] = creationItemElement20.m_iShoesM;
				guiCreation.SetShoes(guiCreation.iShoesSelected);
			}
			break;
		}
		case 2:
		{
			avatarFemale.SetActiveRecursively(state: true);
			avatarMale.SetActiveRecursively(state: false);
			cnAvatarStatus2 = avatarFemale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
			cnSimpleCharRenderCamera2.SetAvatar(avatarFemale.transform);
			cnEvent cnEvent2;
			if (guiCreation.iFaceStyleSelected > guiCreation.iFaceFMax)
			{
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = guiCreation.iFaceFMax + 1;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement = (CreationItemElement)cnEvent2[0];
				sStyle.iFaceStyle = (sbyte)creationItemElement.m_iFaceF;
				guiCreation.SetFaceStyle(guiCreation.iFaceFMax + 1);
			}
			else
			{
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = guiCreation.iFaceStyleSelected;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement2 = (CreationItemElement)cnEvent2[0];
				sStyle.iFaceStyle = (sbyte)creationItemElement2.m_iFaceF;
			}
			cnEvent2 = new cnEvent(1, 1);
			cnEvent2[0] = 18;
			cnEvent2[1] = 1;
			cnEvent2[2] = (int)sStyle.iFaceStyle;
			cnEvent.SendEvent(cnEvent2);
			StringTableElement stringTableElement = (StringTableElement)cnEvent2[0];
			guiCreation.strFaceText = stringTableElement.m_strName;
			if (guiCreation.iHairStyleSelected > guiCreation.iHairFMax)
			{
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = guiCreation.iHairFMax + 1;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement3 = (CreationItemElement)cnEvent2[0];
				sStyle.iHairStyle = (sbyte)creationItemElement3.m_iHairF;
				guiCreation.SetHairStyle(guiCreation.iHairFMax + 1);
			}
			else
			{
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = guiCreation.iHairStyleSelected;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement4 = (CreationItemElement)cnEvent2[0];
				sStyle.iHairStyle = (sbyte)creationItemElement4.m_iHairF;
			}
			cnEvent2.Clear();
			cnEvent2 = new cnEvent(1, 1);
			cnEvent2[0] = 21;
			cnEvent2[1] = 1;
			cnEvent2[2] = (int)sStyle.iHairStyle;
			cnEvent.SendEvent(cnEvent2);
			stringTableElement = (StringTableElement)cnEvent2[0];
			guiCreation.strHairText = stringTableElement.m_strName;
			if (guiCreation.iShirtSelected > guiCreation.iShirtFMax)
			{
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = guiCreation.iShirtFMax + 1;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement5 = (CreationItemElement)cnEvent2[0];
				iEquipSlot[1] = creationItemElement5.m_iShirtF;
				guiCreation.SetShirt(guiCreation.iShirtFMax + 1);
			}
			else
			{
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = guiCreation.iShirtSelected;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement6 = (CreationItemElement)cnEvent2[0];
				iEquipSlot[1] = creationItemElement6.m_iShirtF;
				guiCreation.SetShirt(guiCreation.iShirtSelected);
			}
			if (guiCreation.iPantsSelected > guiCreation.iPantsFMax)
			{
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = guiCreation.iPantsFMax + 1;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement7 = (CreationItemElement)cnEvent2[0];
				iEquipSlot[2] = creationItemElement7.m_iPantsF;
				guiCreation.SetPants(guiCreation.iPantsFMax + 1);
			}
			else
			{
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = guiCreation.iPantsSelected;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement8 = (CreationItemElement)cnEvent2[0];
				iEquipSlot[2] = creationItemElement8.m_iPantsF;
				guiCreation.SetPants(guiCreation.iPantsSelected);
			}
			if (guiCreation.iShoesSelected > guiCreation.iShoesFMax)
			{
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = guiCreation.iShoesFMax + 1;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement9 = (CreationItemElement)cnEvent2[0];
				iEquipSlot[3] = creationItemElement9.m_iShoesF;
				guiCreation.SetShoes(guiCreation.iShoesFMax + 1);
			}
			else
			{
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 30;
				cnEvent2[1] = 0;
				cnEvent2[2] = guiCreation.iShoesSelected;
				cnEvent.SendEvent(cnEvent2);
				CreationItemElement creationItemElement10 = (CreationItemElement)cnEvent2[0];
				iEquipSlot[3] = creationItemElement10.m_iShoesF;
				guiCreation.SetShoes(guiCreation.iShoesSelected);
			}
			break;
		}
		}
		cnAvatarStatus2.iEquipSlot = iEquipSlot;
		cnAvatarStatus2.SetLook(sStyle);
		if (sStyle.iGender == 1)
		{
			Transform transform = AvatarUtil.FindObjectByName(avatarMale.transform, "Bip01 Head");
			fAvatarMaleHead = transform.position.y;
		}
		else
		{
			Transform transform2 = AvatarUtil.FindObjectByName(avatarFemale.transform, "Bip01 Head");
			fAvatarFemaleHead = transform2.position.y;
		}
		((Component)cnAvatarStatus2.Model).GetComponent<Animation>().Play("stand1");
	}

	public void SkinColorSelected(int iSkinColor)
	{
		if (iSkinColor + 1 != sStyle.iSkinColor)
		{
			sStyle.iSkinColor = (sbyte)(iSkinColor + 1);
			if (sStyle.iGender == 1)
			{
				cnAvatarStatus cnAvatarStatus2 = avatarMale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnAvatarStatus2.SetAvatarLookType(4, sStyle.iSkinColor, 1);
				cnAvatarStatus2.actorSkin.Generate();
				cnAvatarStatus2.actorSkin.oldHeight = -1f;
				cnAvatarStatus2.actorSkin.oldShape = -1f;
				cnAvatarStatus2.actorSkin.SetNewShape();
			}
			else if (sStyle.iGender == 2)
			{
				cnAvatarStatus cnAvatarStatus3 = avatarFemale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnAvatarStatus3.SetAvatarLookType(4, sStyle.iSkinColor, 1);
				cnAvatarStatus3.actorSkin.Generate();
				cnAvatarStatus3.actorSkin.oldHeight = -1f;
				cnAvatarStatus3.actorSkin.oldShape = -1f;
				cnAvatarStatus3.actorSkin.SetNewShape();
			}
		}
	}

	public void HairColorSelected(int iHairColor)
	{
		if (iHairColor + 1 != sStyle.iHairColor)
		{
			sStyle.iHairColor = (sbyte)(iHairColor + 1);
			if (sStyle.iGender == 1)
			{
				cnAvatarStatus cnAvatarStatus2 = avatarMale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnAvatarStatus2.SetAvatarLookType(1, sStyle.iHairColor, 1);
				cnAvatarStatus2.actorSkin.Generate();
				cnAvatarStatus2.actorSkin.oldHeight = -1f;
				cnAvatarStatus2.actorSkin.oldShape = -1f;
				cnAvatarStatus2.actorSkin.SetNewShape();
			}
			else if (sStyle.iGender == 2)
			{
				cnAvatarStatus cnAvatarStatus3 = avatarFemale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnAvatarStatus3.SetAvatarLookType(1, sStyle.iHairColor, 1);
				cnAvatarStatus3.actorSkin.Generate();
				cnAvatarStatus3.actorSkin.oldHeight = -1f;
				cnAvatarStatus3.actorSkin.oldShape = -1f;
				cnAvatarStatus3.actorSkin.SetNewShape();
			}
		}
	}

	public void EyeColorSelected(int iEyeColor)
	{
		if (iEyeColor + 1 != sStyle.iEyeColor)
		{
			sStyle.iEyeColor = (sbyte)(iEyeColor + 1);
			if (sStyle.iGender == 1)
			{
				cnAvatarStatus cnAvatarStatus2 = avatarMale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnAvatarStatus2.SetAvatarLookType(2, sStyle.iEyeColor, 1);
				cnAvatarStatus2.actorSkin.Generate();
				cnAvatarStatus2.actorSkin.oldHeight = -1f;
				cnAvatarStatus2.actorSkin.oldShape = -1f;
				cnAvatarStatus2.actorSkin.SetNewShape();
			}
			else if (sStyle.iGender == 2)
			{
				cnAvatarStatus cnAvatarStatus3 = avatarFemale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnAvatarStatus3.SetAvatarLookType(2, sStyle.iEyeColor, 1);
				cnAvatarStatus3.actorSkin.Generate();
				cnAvatarStatus3.actorSkin.oldHeight = -1f;
				cnAvatarStatus3.actorSkin.oldShape = -1f;
				cnAvatarStatus3.actorSkin.SetNewShape();
			}
		}
	}

	public void BuildSelected(int iBuild)
	{
		if (iBuild != sStyle.iBody)
		{
			sStyle.iBody = (sbyte)iBuild;
			if (sStyle.iGender == 1)
			{
				cnAvatarStatus cnAvatarStatus2 = avatarMale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnAvatarStatus2.actorSkin.shape = (float)iBuild / 2f;
				cnAvatarStatus2.iShapeType = iBuild;
			}
			else if (sStyle.iGender == 2)
			{
				cnAvatarStatus cnAvatarStatus3 = avatarFemale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnAvatarStatus3.actorSkin.shape = (float)iBuild / 2f;
				cnAvatarStatus3.iShapeType = iBuild;
			}
		}
	}

	public void HeightSelected(int iHeight)
	{
		if (iHeight != sStyle.iHeight)
		{
			sStyle.iHeight = (sbyte)iHeight;
			if (sStyle.iGender == 1)
			{
				cnAvatarStatus cnAvatarStatus2 = avatarMale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnAvatarStatus2.actorSkin.height = 1f - (float)iHeight / 4f;
				cnAvatarStatus2.iHeightType = iHeight;
			}
			else if (sStyle.iGender == 2)
			{
				cnAvatarStatus cnAvatarStatus3 = avatarFemale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnAvatarStatus3.actorSkin.height = 1f - (float)iHeight / 4f;
				cnAvatarStatus3.iHeightType = iHeight;
			}
		}
	}

	public void HairStyleSelected(int iHair)
	{
		int num = 0;
		cnEvent cnEvent2 = new cnEvent(1, 1);
		cnEvent2[0] = 30;
		cnEvent2[1] = 0;
		cnEvent2[2] = iHair;
		cnEvent.SendEvent(cnEvent2);
		CreationItemElement creationItemElement = (CreationItemElement)cnEvent2[0];
		if (sStyle.iGender == 1)
		{
			num = creationItemElement.m_iHairM;
		}
		else if (sStyle.iGender == 2)
		{
			num = creationItemElement.m_iHairF;
		}
		cnEvent2 = new cnEvent(1, 1);
		cnEvent2[0] = 21;
		cnEvent2[1] = 1;
		cnEvent2[2] = num;
		cnEvent.SendEvent(cnEvent2);
		StringTableElement stringTableElement = (StringTableElement)cnEvent2[0];
		guiCreation.strHairText = stringTableElement.m_strName;
		if (num != sStyle.iHairStyle)
		{
			sStyle.iHairStyle = (sbyte)num;
			if (sStyle.iGender == 1)
			{
				cnAvatarStatus cnAvatarStatus2 = avatarMale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnAvatarStatus2.SetAvatarLookType(0, sStyle.iHairStyle, 1);
				cnAvatarStatus2.actorSkin.Generate();
				cnAvatarStatus2.actorSkin.oldHeight = -1f;
				cnAvatarStatus2.actorSkin.oldShape = -1f;
				cnAvatarStatus2.actorSkin.SetNewShape();
			}
			else if (sStyle.iGender == 2)
			{
				cnAvatarStatus cnAvatarStatus3 = avatarFemale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnAvatarStatus3.SetAvatarLookType(0, sStyle.iHairStyle, 1);
				cnAvatarStatus3.actorSkin.Generate();
				cnAvatarStatus3.actorSkin.oldHeight = -1f;
				cnAvatarStatus3.actorSkin.oldShape = -1f;
				cnAvatarStatus3.actorSkin.SetNewShape();
			}
		}
	}

	public void FaceStyleSelected(int iFace)
	{
		int num = 0;
		cnEvent cnEvent2 = new cnEvent(1, 1);
		cnEvent2[0] = 30;
		cnEvent2[1] = 0;
		cnEvent2[2] = iFace;
		cnEvent.SendEvent(cnEvent2);
		CreationItemElement creationItemElement = (CreationItemElement)cnEvent2[0];
		if (sStyle.iGender == 1)
		{
			num = creationItemElement.m_iFaceM;
		}
		else if (sStyle.iGender == 2)
		{
			num = creationItemElement.m_iFaceF;
		}
		cnEvent2 = new cnEvent(1, 1);
		cnEvent2[0] = 18;
		cnEvent2[1] = 1;
		cnEvent2[2] = num;
		cnEvent.SendEvent(cnEvent2);
		StringTableElement stringTableElement = (StringTableElement)cnEvent2[0];
		guiCreation.strFaceText = stringTableElement.m_strName;
		if (num != sStyle.iFaceStyle)
		{
			sStyle.iFaceStyle = (sbyte)num;
			if (sStyle.iGender == 1)
			{
				cnAvatarStatus cnAvatarStatus2 = avatarMale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnAvatarStatus2.SetAvatarLookType(3, sStyle.iFaceStyle, 1);
				cnAvatarStatus2.actorSkin.Generate();
				cnAvatarStatus2.actorSkin.oldHeight = -1f;
				cnAvatarStatus2.actorSkin.oldShape = -1f;
				cnAvatarStatus2.actorSkin.SetNewShape();
			}
			else if (sStyle.iGender == 2)
			{
				cnAvatarStatus cnAvatarStatus3 = avatarFemale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnAvatarStatus3.SetAvatarLookType(3, sStyle.iFaceStyle, 1);
				cnAvatarStatus3.actorSkin.Generate();
				cnAvatarStatus3.actorSkin.oldHeight = -1f;
				cnAvatarStatus3.actorSkin.oldShape = -1f;
				cnAvatarStatus3.actorSkin.SetNewShape();
			}
		}
	}

	public void ShirtSelected(int iShirt)
	{
		int num = 0;
		cnEvent cnEvent2 = new cnEvent(1, 1);
		cnEvent2[0] = 30;
		cnEvent2[1] = 0;
		cnEvent2[2] = iShirt;
		cnEvent.SendEvent(cnEvent2);
		CreationItemElement creationItemElement = (CreationItemElement)cnEvent2[0];
		if (sStyle.iGender == 1)
		{
			num = creationItemElement.m_iShirtM;
		}
		else if (sStyle.iGender == 2)
		{
			num = creationItemElement.m_iShirtF;
		}
		if (num != iEquipSlot[1])
		{
			iEquipSlot[1] = (sbyte)num;
			if (sStyle.iGender == 1)
			{
				cnAvatarStatus cnAvatarStatus2 = avatarMale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnAvatarStatus2.SetAvatarLookType(5, num, 1);
				cnAvatarStatus2.actorSkin.Generate();
				cnAvatarStatus2.actorSkin.oldHeight = -1f;
				cnAvatarStatus2.actorSkin.oldShape = -1f;
				cnAvatarStatus2.actorSkin.SetNewShape();
			}
			else if (sStyle.iGender == 2)
			{
				cnAvatarStatus cnAvatarStatus3 = avatarFemale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnAvatarStatus3.SetAvatarLookType(5, num, 1);
				cnAvatarStatus3.actorSkin.Generate();
				cnAvatarStatus3.actorSkin.oldHeight = -1f;
				cnAvatarStatus3.actorSkin.oldShape = -1f;
				cnAvatarStatus3.actorSkin.SetNewShape();
			}
		}
	}

	public void PantsSelected(int iPlant)
	{
		int num = 0;
		cnEvent cnEvent2 = new cnEvent(1, 1);
		cnEvent2[0] = 30;
		cnEvent2[1] = 0;
		cnEvent2[2] = iPlant;
		cnEvent.SendEvent(cnEvent2);
		CreationItemElement creationItemElement = (CreationItemElement)cnEvent2[0];
		if (sStyle.iGender == 1)
		{
			num = creationItemElement.m_iPantsM;
		}
		else if (sStyle.iGender == 2)
		{
			num = creationItemElement.m_iPantsF;
		}
		if (num != iEquipSlot[2])
		{
			iEquipSlot[2] = (sbyte)num;
			if (sStyle.iGender == 1)
			{
				cnAvatarStatus cnAvatarStatus2 = avatarMale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnAvatarStatus2.SetAvatarLookType(6, num, 1);
				cnAvatarStatus2.actorSkin.Generate();
				cnAvatarStatus2.actorSkin.oldHeight = -1f;
				cnAvatarStatus2.actorSkin.oldShape = -1f;
				cnAvatarStatus2.actorSkin.SetNewShape();
			}
			else if (sStyle.iGender == 2)
			{
				cnAvatarStatus cnAvatarStatus3 = avatarFemale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnAvatarStatus3.SetAvatarLookType(6, num, 1);
				cnAvatarStatus3.actorSkin.Generate();
				cnAvatarStatus3.actorSkin.oldHeight = -1f;
				cnAvatarStatus3.actorSkin.oldShape = -1f;
				cnAvatarStatus3.actorSkin.SetNewShape();
			}
		}
	}

	public void ShoesSelected(int iShoes)
	{
		int num = 0;
		cnEvent cnEvent2 = new cnEvent(1, 1);
		cnEvent2[0] = 30;
		cnEvent2[1] = 0;
		cnEvent2[2] = iShoes;
		cnEvent.SendEvent(cnEvent2);
		CreationItemElement creationItemElement = (CreationItemElement)cnEvent2[0];
		if (sStyle.iGender == 1)
		{
			num = creationItemElement.m_iShoesM;
		}
		else if (sStyle.iGender == 2)
		{
			num = creationItemElement.m_iShoesF;
		}
		if (num != iEquipSlot[3])
		{
			iEquipSlot[3] = num;
			if (sStyle.iGender == 1)
			{
				cnAvatarStatus cnAvatarStatus2 = avatarMale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnAvatarStatus2.SetAvatarLookType(7, num, 1);
				cnAvatarStatus2.actorSkin.Generate();
				cnAvatarStatus2.actorSkin.oldHeight = -1f;
				cnAvatarStatus2.actorSkin.oldShape = -1f;
				cnAvatarStatus2.actorSkin.SetNewShape();
			}
			else if (sStyle.iGender == 2)
			{
				cnAvatarStatus cnAvatarStatus3 = avatarFemale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnAvatarStatus3.SetAvatarLookType(7, num, 1);
				cnAvatarStatus3.actorSkin.Generate();
				cnAvatarStatus3.actorSkin.oldHeight = -1f;
				cnAvatarStatus3.actorSkin.oldShape = -1f;
				cnAvatarStatus3.actorSkin.SetNewShape();
			}
		}
	}

	public void RotateRight()
	{
		if (sStyle.iGender == 1)
		{
			avatarMale.transform.Rotate(0f, 0f - Time.smoothDeltaTime * fSpeed, 0f);
		}
		else if (sStyle.iGender == 2)
		{
			avatarFemale.transform.Rotate(0f, 0f - Time.smoothDeltaTime * fSpeed, 0f);
		}
	}

	public void RotateLeft()
	{
		if (sStyle.iGender == 1)
		{
			avatarMale.transform.Rotate(0f, Time.smoothDeltaTime * fSpeed, 0f);
		}
		else if (sStyle.iGender == 2)
		{
			avatarFemale.transform.Rotate(0f, Time.smoothDeltaTime * fSpeed, 0f);
		}
	}

	public void ZoomIn()
	{
		cnSimpleCharRenderCamera cnSimpleCharRenderCamera2 = GetComponentInChildren(typeof(cnSimpleCharRenderCamera)) as cnSimpleCharRenderCamera;
		float num = (fZoomOutLimit - fZoomInLimit) / 5f;
		if (cnSimpleCharRenderCamera2.Distance > fZoomInLimit)
		{
			cnSimpleCharRenderCamera2.Distance -= Time.smoothDeltaTime * num;
		}
		if (sStyle.iGender == 1)
		{
			num = (fAvatarMaleHead - fCamHeight) / 2.5f;
			if (cnSimpleCharRenderCamera2.Distance < fCamDistance && cnSimpleCharRenderCamera2.fHeight < fAvatarMaleHead)
			{
				cnSimpleCharRenderCamera2.fHeight += Time.smoothDeltaTime * num;
			}
		}
		else
		{
			num = (fAvatarFemaleHead - fCamHeight) / 2.5f;
			if (cnSimpleCharRenderCamera2.Distance < fCamDistance && cnSimpleCharRenderCamera2.fHeight < fAvatarFemaleHead)
			{
				cnSimpleCharRenderCamera2.fHeight += Time.smoothDeltaTime * num;
			}
		}
	}

	public void ZoomOut()
	{
		cnSimpleCharRenderCamera cnSimpleCharRenderCamera2 = GetComponentInChildren(typeof(cnSimpleCharRenderCamera)) as cnSimpleCharRenderCamera;
		float num = (fZoomOutLimit - fZoomInLimit) / 5f;
		if (cnSimpleCharRenderCamera2.Distance < fZoomOutLimit)
		{
			cnSimpleCharRenderCamera2.Distance += Time.smoothDeltaTime * num;
		}
		num = ((sStyle.iGender != 1) ? ((fAvatarFemaleHead - fCamHeight) / 2.5f) : ((fAvatarMaleHead - fCamHeight) / 2.5f));
		if (cnSimpleCharRenderCamera2.Distance < fCamDistance && cnSimpleCharRenderCamera2.fHeight > fCamHeight)
		{
			cnSimpleCharRenderCamera2.fHeight -= Time.smoothDeltaTime * num;
		}
	}

	public void EnterGame()
	{
		sP_CL2LS_REQ_CHAR_CREATE sP_CL2LS_REQ_CHAR_CREATE2 = new sP_CL2LS_REQ_CHAR_CREATE
		{
			PCStyle = sStyle,
			sOn_Item = 
			{
				iEquipHandID = 0,
				iEquipUBID = (short)iEquipSlot[1],
				iEquipLBID = (short)iEquipSlot[2],
				iEquipFootID = (short)iEquipSlot[3],
				iEquipHeadID = 0,
				iEquipFaceID = 0,
				iEquipBackID = 0
			},
			sOn_Item_Index = 
			{
				iEquipUBID_index = (short)guiCreation.iShirtSelected,
				iEquipLBID_index = (short)guiCreation.iPantsSelected,
				iEquipFootID_index = (short)guiCreation.iShoesSelected,
				iFaceStyle = (short)guiCreation.iFaceStyleSelected,
				iHairStyle = (short)guiCreation.iHairStyleSelected
			}
		};
		cnEvent cnEvent2 = new cnEvent(3, 2);
		csSocketData csSocketData2 = new csSocketData();
		csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_CL2LS_REQ_CHAR_CREATE)), 301989892);
		csSocketData2.SetStruct(sP_CL2LS_REQ_CHAR_CREATE2, 0);
		cnEvent2[0] = csSocketData2;
		cnEvent.SendEvent(cnEvent2);
		Logger.Log("sP_CL2LS_REQ_CHAR_CREATE");
	}

	public void ExitCharacterCreation()
	{
		cnEvent cnEvent2 = new cnEvent(2, 0);
		cnEvent2[0] = 2;
		cnEvent.SendEvent(cnEvent2);
		SoundUtil.StopUIModeSound();
		if (!bAppearanceFlag)
		{
			cnEvent2 = new cnEvent(2, 3, 2);
			cnEvent.SendEvent(cnEvent2);
			return;
		}
		sP_LS2CL_REP_CHAR_INFO sP_LS2CL_REP_CHAR_INFO2 = new sP_LS2CL_REP_CHAR_INFO
		{
			iLevel = 1,
			iSlot = (sbyte)iSlotNumber,
			aEquip = new sItemBase[9]
		};
		for (int i = 0; (long)i < 9L; i++)
		{
			sP_LS2CL_REP_CHAR_INFO2.aEquip[i].iID = 0;
			sP_LS2CL_REP_CHAR_INFO2.aEquip[i].iOpt = 1;
		}
		sP_LS2CL_REP_CHAR_INFO2.sPC_Style.iBody = 1;
		sP_LS2CL_REP_CHAR_INFO2.sPC_Style.iHeight = 1;
		sP_LS2CL_REP_CHAR_INFO2.sPC_Style.iEyeColor = 1;
		sP_LS2CL_REP_CHAR_INFO2.sPC_Style.iFaceStyle = 1;
		sP_LS2CL_REP_CHAR_INFO2.sPC_Style.iGender = 1;
		sP_LS2CL_REP_CHAR_INFO2.sPC_Style.iHairColor = 1;
		sP_LS2CL_REP_CHAR_INFO2.sPC_Style.iHairStyle = 1;
		sP_LS2CL_REP_CHAR_INFO2.sPC_Style.iPC_UID = sStyle.iPC_UID;
		sP_LS2CL_REP_CHAR_INFO2.sPC_Style.iSkinColor = 1;
		sP_LS2CL_REP_CHAR_INFO2.sPC_Style2.iAppearanceFlag = 0;
		sP_LS2CL_REP_CHAR_INFO2.sPC_Style2.iTutorialFlag = 0;
		sP_LS2CL_REP_CHAR_INFO2.sPC_Style2.iPayzoneFlag = 0;
		sP_LS2CL_REP_CHAR_INFO2.sPC_Style.szFirstName = sStyle.szFirstName;
		sP_LS2CL_REP_CHAR_INFO2.sPC_Style.szLastName = sStyle.szLastName;
		if (bGeneratedName)
		{
			sP_LS2CL_REP_CHAR_INFO2.sPC_Style.iNameCheck = 1;
		}
		else
		{
			sP_LS2CL_REP_CHAR_INFO2.sPC_Style.iNameCheck = 0;
		}
		cnEvent2 = new cnEvent(2, 3, 3);
		cnEvent2[0] = sP_LS2CL_REP_CHAR_INFO2;
		cnEvent.SendEvent(cnEvent2);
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

	public void ClassSelected(int iClass)
	{
		sStyle.iClass = (sbyte)iClass;
		if (sStyle.iGender == 1)
		{
			cnAvatarStatus cnAvatarStatus2 = avatarMale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
			cnAvatarStatus2.iClass = iClass;
		}
		else if (sStyle.iGender == 2)
		{
			cnAvatarStatus cnAvatarStatus3 = avatarFemale.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
			cnAvatarStatus3.iClass = iClass;
		}
	}
}

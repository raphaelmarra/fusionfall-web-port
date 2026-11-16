using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

internal class cnTrans : MonoBehaviour
{
	public enum FuncType
	{
		InitMode,
		ReceivePacket,
		IsFuture,
		Max
	}

	private class TransportEl
	{
		public TransportationElement element;

		public string name;

		public string region;

		public string Taros;

		public bool bEnable;

		public Texture Icon;

		public Texture MapIcon;

		public Vector2 vPos;
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated88 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated434
		{
			internal GameObject _003C328_003AGO_003E;
		}

		internal AssetBundleRequest _003C89_003Arequest_003E;

		internal Transform _003C89_003Amyuser_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated434 _003C89_003Ascope328_003E;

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

		public _003C_003Ec__CompilerGenerated88(int _0024PC)
		{
			this._0024PC = _0024PC;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C89_003Arequest_003E = EffectController.PreloadEffect(394);
					if (_003C89_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_004e;
				case 1:
					{
						if (!((AsynchronousOperation)_003C89_003Arequest_003E).isDone)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_004e;
					}
					IL_004e:
					_ = 259;
					_003C89_003Ascope328_003E = new _003C_003Ec__CompilerGenerated434();
					_003C89_003Ascope328_003E._003C328_003AGO_003E = EffectController.InstantiateEffect(394, _003C89_003Amyuser_003E.position, _003C89_003Amyuser_003E.rotation);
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

	public Texture WorldMap;

	public Texture LineMap;

	public Texture[] LineEffect = new Texture[2];

	public GameObject pCameraPrefab;

	private GameObject pCamera;

	private cnOwnAvatarStatus ownstatus;

	public GUISkin pMenuSkin;

	private Status Npcstatus;

	private bool bCursor;

	private bool bWarp;

	public Texture BackWindow;

	public Texture RegWarpIcon;

	public Texture SelWarpIcon;

	public Texture UnRegWarpIcon;

	public Texture StartIcon;

	public Texture BloomSelectIcon;

	public Texture BloomIcon;

	public Texture BlommIconU;

	public Texture Monkey;

	public Texture Bubble;

	private bool isItemUse;

	private int eIL;

	private int iSlotNum;

	public static string OwnName = "TransportMode";

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[3];

	private Rect WorldMapRect;

	private Rect TargetWorldMapRect;

	public Rect WindowRect;

	public Rect close_butRect;

	public Rect map_picRect;

	public Rect gotoRect;

	public Rect SelectRect;

	private Rect FutureZoneRect;

	private Rect DarkZoneRect;

	private Rect TutorialRect;

	private Vector2 kStartPos;

	private Vector2 kTargetPos;

	private ArrayList TransportList;

	private TransportationTableScript tScript;

	private int iSelectTrans;

	private float fStartTimer;

	private bool bSend;

	private int iTransType;

	private float fDeltaTime;

	private float fDeltaTime2;

	public Texture tempIcon;

	public Texture TarosIcon;

	private bool bDarkZone;

	private bool bFuture;

	private Vector2 vStartLocation;

	private Vector2 scrollPos;

	public cnTrans()
	{
		ref Rect worldMapRect = ref WorldMapRect;
		worldMapRect = new Rect(0f, 0f, 1f, 1f);
		WorldMapRect = WorldMapRect;
		ref Rect targetWorldMapRect = ref TargetWorldMapRect;
		targetWorldMapRect = new Rect(0f, 0f, 1f, 1f);
		TargetWorldMapRect = TargetWorldMapRect;
		ref Rect windowRect = ref WindowRect;
		windowRect = new Rect(0f, 0f, 1036f, 654f);
		WindowRect = WindowRect;
		ref Rect reference = ref close_butRect;
		reference = new Rect(995f, 8f, 32f, 32f);
		close_butRect = close_butRect;
		ref Rect reference2 = ref map_picRect;
		reference2 = new Rect(390f, 10f, 590f, 630f);
		map_picRect = map_picRect;
		ref Rect reference3 = ref gotoRect;
		reference3 = new Rect(213f, 604f, 132f, 26f);
		gotoRect = gotoRect;
		ref Rect selectRect = ref SelectRect;
		selectRect = new Rect(20f, 148f, 340f, 445f);
		SelectRect = SelectRect;
		ref Rect futureZoneRect = ref FutureZoneRect;
		futureZoneRect = new Rect(5632f, 512f, 2150.4f, 2150.4f);
		FutureZoneRect = FutureZoneRect;
		ref Rect darkZoneRect = ref DarkZoneRect;
		darkZoneRect = new Rect(1024f, 5120f, 2560f, 2048f);
		DarkZoneRect = DarkZoneRect;
		ref Rect tutorialRect = ref TutorialRect;
		tutorialRect = new Rect(0f, 0f, 1536f, 1536f);
		TutorialRect = TutorialRect;
		TransportList = new ArrayList();
		iSelectTrans = -1;
		vStartLocation = default;
		vStartLocation = vStartLocation;
		scrollPos = default;
		scrollPos = scrollPos;
		base._002Ector();
	}

	private void Awake()
	{
		transform.name = OwnName;
		arrayCallFunc[0] = InitMode;
		arrayCallFunc[1] = ReceivePacket;
		arrayCallFunc[2] = IsFuture;
		pCamera = UnityEngine.Object.Instantiate((UnityEngine.Object)pCameraPrefab) as GameObject;
	}

	private void Start()
	{
	}

	private void InitMode(cnEvent myevent)
	{
		isItemUse = (bool)myevent[1];
		if (isItemUse)
		{
			eIL = (int)myevent[2];
			iSlotNum = (int)myevent[3];
		}
		else
		{
			eIL = 4;
			iSlotNum = 0;
		}
		cnEvent cnEvent2 = new cnEvent(5, 10);
		cnEvent.SendEvent(cnEvent2);
		Transform transform = (Transform)cnEvent2[0];
		Vector2 point = new Vector2
		{
			x = transform.position.x,
			y = transform.position.z
		};
		if (IsFuture())
		{
			bFuture = true;
			WorldMap = AssetLoader.Load("TutorialAssets/freezone_002.psd", typeof(Texture)) as Texture;
		}
		else
		{
			bFuture = false;
			if (DarkZoneRect.Contains(point))
			{
				bDarkZone = true;
				WorldMap = AssetLoader.Load("TutorialAssets/darkland_002.psd", typeof(Texture)) as Texture;
			}
			else
			{
				bDarkZone = false;
				WorldMap = AssetLoader.Load("TutorialAssets/payzone_004.psd", typeof(Texture)) as Texture;
			}
		}
		cnEvent2 = new cnEvent(1, 0);
		cnEvent.SendEvent(cnEvent2, TableContainer.TableObject.TransportationTable);
		tScript = (TransportationTableScript)cnEvent2[0];
		bCursor = Screen.lockCursor;
		bWarp = false;
		Send(send: false);
		if (!isItemUse)
		{
			Transform transform2 = (Transform)myevent[0];
			if ((bool)transform2)
			{
				Npcstatus = transform2.GetComponent(typeof(Status)) as Status;
			}
			if ((bool)pCamera)
			{
				pCamera.SendMessage("SetAvatar", transform2);
			}
			kStartPos.x = transform2.transform.position.x;
			kStartPos.y = transform2.transform.position.z;
			kTargetPos = kStartPos;
		}
		ownstatus = transform.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		GetWarpList();
		iSelectTrans = -1;
		SelectTrans(-1);
		if (BackWindow == null)
		{
			BackWindow = AssetLoader.Load("TutorialAssets/panelback.png", typeof(Texture)) as Texture;
		}
	}

	private void IsFuture(cnEvent myevent)
	{
		myevent[0] = IsFuture();
	}

	private bool IsFuture()
	{
		cnEvent cnEvent2 = new cnEvent(5, 10);
		cnEvent.SendEvent(cnEvent2);
		Transform transform = (Transform)cnEvent2[0];
		Vector2 point = new Vector2
		{
			x = transform.position.x,
			y = transform.position.z
		};
		if (FutureZoneRect.Contains(point) || TutorialRect.Contains(point))
		{
			return true;
		}
		return false;
	}

	public void FreeAssets()
	{
		if (BackWindow != null)
		{
			BackWindow = null;
		}
		DongLoader.GabageCollect();
		Logger.Log("cnTrans Gabage Collect");
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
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
		case 822083777u:
			Exit();
			myEvent.iReturn = 1;
			SoundUtil.Playsound("Action_Sucess");
			break;
		case 822083776u:
		{
			sP_FE2CL_REP_PC_WARP_USE_TRANSPORTATION_FAIL structT = csSocketData2.GetStructT<sP_FE2CL_REP_PC_WARP_USE_TRANSPORTATION_FAIL>(0);
			if (structT.iErrorCode == 5)
			{
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 161, "", "", (string[])null);
			}
			else if (structT.iErrorCode == 7)
			{
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 116, "", "");
			}
			else if (structT.iErrorCode == 8)
			{
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 162, "", "", (string[])null);
			}
			else
			{
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 163, "", "", (string[])null);
			}
			myEvent.iReturn = 1;
			break;
		}
		}
	}

	private void Update()
	{
		Screen.lockCursor = false;
		if (bWarp && !bSend && Time.time - fStartTimer > 1.5f)
		{
			TransportEl transportEl = (TransportEl)TransportList[iSelectTrans];
			if (isItemUse)
			{
				SendTrans(0, transportEl.element.m_iEndLocation);
			}
			else
			{
				SendTrans(Npcstatus.iID, transportEl.element.m_iVehicleID);
			}
			Send(send: true);
			bWarp = false;
			cnEvent cnEvent2 = new cnEvent(2, 15);
			cnEvent2[0] = eFadeType.WIn;
			cnEvent.SendEvent(cnEvent2);
		}
		if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Esc))
		{
			cnEvent cnEvent3 = new cnEvent(2, 24);
			cnEvent.SendEvent(cnEvent3);
			if (cnEvent3.iReturn == 1 && !bWarp && !bSend && !cnSystemMessageManager.IsSysPopUp())
			{
				Exit();
			}
		}
		scrollPos.y -= Mathf.Clamp(ConfigurableInput.GetAxis(ConfigurableInput.Axis.CameraZoom), -1f, 1f) * 75f;
	}

	public void Trans()
	{
		if (iSelectTrans < 0)
		{
			return;
		}
		TransportEl transportEl = (TransportEl)TransportList[iSelectTrans];
		if (!transportEl.bEnable)
		{
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 161, "", "", (string[])null);
			return;
		}
		if (ownstatus.iTaros < transportEl.element.m_iCost)
		{
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 116, "", "");
			return;
		}
		GameCondition.SetUpdateCoolTime(14);
		bWarp = true;
		fStartTimer = Time.time;
		cnPlayerCamera cnPlayerCamera2 = Camera.main.GetComponent(typeof(cnPlayerCamera)) as cnPlayerCamera;
		cnPlayerCamera2.EndSubTarget();
		StartCoroutine(LoadWarpEffect(ownstatus.transform));
		if ((bool)Npcstatus)
		{
			NpcMoveController npcMoveController = Npcstatus.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if ((bool)npcMoveController && npcMoveController.pStringTable != null)
			{
				AvatarUtil.CallVoicePlay(Npcstatus.transform, npcMoveController.pStringTable.m_strComment2, eVoice.MoveOK);
			}
			SoundUtil.Playsound(Npcstatus.transform, "Transportation_Warp");
		}
	}

	private IEnumerator LoadWarpEffect(Transform myuser)
	{
		_ = 258;
		_003C_003Ec__CompilerGenerated88 obj = new _003C_003Ec__CompilerGenerated88(0);
		obj._003C89_003Amyuser_003E = myuser;
		return obj;
	}

	public void SendTrans(int npcID, int iTransID)
	{
		sP_CL2FE_REQ_PC_WARP_USE_TRANSPORTATION sP_CL2FE_REQ_PC_WARP_USE_TRANSPORTATION2 = default;
		sP_CL2FE_REQ_PC_WARP_USE_TRANSPORTATION2.iNPC_ID = npcID;
		sP_CL2FE_REQ_PC_WARP_USE_TRANSPORTATION2.iTransporationID = iTransID;
		sP_CL2FE_REQ_PC_WARP_USE_TRANSPORTATION2.iSlotNum = iSlotNum;
		sP_CL2FE_REQ_PC_WARP_USE_TRANSPORTATION2.eIL = eIL;
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_WARP_USE_TRANSPORTATION)), 318767209, sP_CL2FE_REQ_PC_WARP_USE_TRANSPORTATION2);
		cnAvatarThirdPersonMove cnAvatarThirdPersonMove2 = ownstatus.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
		cnAvatarThirdPersonMove2.bEnableSendPacket = false;
	}

	public void GetWarpList()
	{
		NpcTableElement npcTableElement = new NpcTableElement();
		if (!isItemUse)
		{
			cnEvent cnEvent2 = new cnEvent(1, 1);
			cnEvent.SendEvent(cnEvent2, TableContainer.TableObject.NpcTable, NpcTableScript.Type.Data, Npcstatus.iTableID);
			npcTableElement = (NpcTableElement)cnEvent2[0];
		}
		TransportList.Clear();
		Texture texture = null;
		if (tScript == null)
		{
			return;
		}
		if (!isItemUse && npcTableElement.m_iNpcType == 16)
		{
			iTransType = 2;
			TransportationElement[] pTransportationData = tScript.m_pTransportationData;
			int num = pTransportationData.Length;
			for (int i = 0; i < num; i++)
			{
				TransportationElement transportationElement = pTransportationData[i];
				if (transportationElement.m_iNPCID == Npcstatus.iTableID)
				{
					texture = AvatarUtil.GetIconTexture(tScript.m_pTransIcon[tScript.m_pBroomstickLocation[transportationElement.m_iEndLocation].m_iIcon]);
					vStartLocation.x = CoordUtil.Distance_SToC(tScript.m_pBroomstickLocation[transportationElement.m_iStartLocation].m_iXpos);
					vStartLocation.y = CoordUtil.Distance_SToC(tScript.m_pBroomstickLocation[transportationElement.m_iStartLocation].m_iYpos);
					TransportEl transportEl = new TransportEl();
					transportEl.element = transportationElement;
					transportEl.name = tScript.m_pBroomstickString[transportationElement.m_iEndLocation].m_pstrLocationName;
					transportEl.Taros = transportationElement.m_iCost.ToString();
					transportEl.bEnable = false;
					if ((bool)texture)
					{
						transportEl.Icon = texture;
					}
					else
					{
						transportEl.Icon = tempIcon;
					}
					transportEl.vPos = default;
					transportEl.vPos.x = CoordUtil.Distance_SToC(tScript.m_pBroomstickLocation[transportationElement.m_iEndLocation].m_iXpos);
					transportEl.vPos.y = CoordUtil.Distance_SToC(tScript.m_pBroomstickLocation[transportationElement.m_iEndLocation].m_iYpos);
					cnEvent cnEvent2 = new cnEvent(9, 4);
					cnEvent2[0] = transportEl.vPos;
					cnEvent.SendEvent(cnEvent2);
					transportEl.region = (string)cnEvent2[1];
					if (transportationElement.m_iEndLocation > 63)
					{
						if ((ownstatus.aWyvernLocationFlag[1] & (1L << transportationElement.m_iEndLocation - 64)) != 0L)
						{
							transportEl.bEnable = true;
						}
					}
					else if (transportationElement.m_iEndLocation > 0 && (ownstatus.aWyvernLocationFlag[0] & (1L << transportationElement.m_iEndLocation - 1)) != 0L)
					{
						transportEl.bEnable = true;
					}
					if (transportEl.bEnable)
					{
						transportEl.MapIcon = BloomIcon;
					}
					else
					{
						transportEl.MapIcon = BlommIconU;
					}
					TransportList.Add(transportEl);
				}
				texture = null;
			}
			return;
		}
		if (isItemUse)
		{
			iTransType = 3;
			TransportLocationElement[] pBroomstickLocation = tScript.m_pBroomstickLocation;
			int num2 = pBroomstickLocation.Length;
			for (int j = 0; j < num2; j++)
			{
				TransportLocationElement transportLocationElement = pBroomstickLocation[j];
				if (transportLocationElement.m_iZone == 2 || transportLocationElement.m_iZone == 3)
				{
					texture = AvatarUtil.GetIconTexture(tScript.m_pTransIcon[transportLocationElement.m_iIcon]);
					cnEvent cnEvent3 = new cnEvent(5, 10);
					cnEvent.SendEvent(cnEvent3);
					Transform transform = (Transform)cnEvent3[0];
					vStartLocation.x = transform.position.x;
					vStartLocation.y = transform.position.y;
					TransportationElement transportationElement2 = new TransportationElement();
					TransportEl transportEl2 = new TransportEl();
					transportationElement2.m_iCost = 0;
					transportationElement2.m_iVehicleID = 1;
					transportationElement2.m_iEndLocation = transportLocationElement.m_iLocationID;
					transportEl2.element = transportationElement2;
					transportEl2.name = tScript.m_pBroomstickString[transportLocationElement.m_iLocationID].m_pstrLocationName;
					transportEl2.Taros = "0";
					transportEl2.bEnable = false;
					if ((bool)texture)
					{
						transportEl2.Icon = texture;
					}
					else
					{
						transportEl2.Icon = tempIcon;
					}
					transportEl2.vPos = default;
					transportEl2.vPos.x = CoordUtil.Distance_SToC(transportLocationElement.m_iXpos);
					transportEl2.vPos.y = CoordUtil.Distance_SToC(transportLocationElement.m_iYpos);
					cnEvent cnEvent2 = new cnEvent(9, 4);
					cnEvent2[0] = transportEl2.vPos;
					cnEvent.SendEvent(cnEvent2);
					transportEl2.region = (string)cnEvent2[1];
					if (transportationElement2.m_iEndLocation > 63)
					{
						if ((ownstatus.aWyvernLocationFlag[1] & (1L << transportationElement2.m_iEndLocation - 64)) != 0L)
						{
							transportEl2.bEnable = true;
						}
					}
					else if (transportationElement2.m_iEndLocation > 0 && (ownstatus.aWyvernLocationFlag[0] & (1L << transportationElement2.m_iEndLocation - 1)) != 0L)
					{
						transportEl2.bEnable = true;
					}
					if (transportEl2.bEnable)
					{
						transportEl2.MapIcon = RegWarpIcon;
					}
					else
					{
						transportEl2.MapIcon = UnRegWarpIcon;
					}
					TransportList.Add(transportEl2);
				}
				texture = null;
			}
			return;
		}
		iTransType = 1;
		TransportationElement[] pTransportationData2 = tScript.m_pTransportationData;
		int num3 = pTransportationData2.Length;
		for (int k = 0; k < num3; k++)
		{
			TransportationElement transportationElement3 = pTransportationData2[k];
			if (transportationElement3.m_iNPCID == Npcstatus.iTableID)
			{
				texture = AvatarUtil.GetIconTexture(tScript.m_pTransIcon[tScript.m_pTransportationWarpLocation[transportationElement3.m_iEndLocation].m_iIcon]);
				vStartLocation.x = CoordUtil.Distance_SToC(tScript.m_pTransportationWarpLocation[transportationElement3.m_iStartLocation].m_iXpos);
				vStartLocation.y = CoordUtil.Distance_SToC(tScript.m_pTransportationWarpLocation[transportationElement3.m_iStartLocation].m_iYpos);
				TransportEl transportEl3 = new TransportEl();
				transportEl3.element = transportationElement3;
				transportEl3.name = tScript.m_pTransportationWarpString[transportationElement3.m_iEndLocation].m_pstrLocationName;
				transportEl3.Taros = transportationElement3.m_iCost.ToString();
				transportEl3.bEnable = false;
				if ((bool)texture)
				{
					transportEl3.Icon = texture;
				}
				else
				{
					transportEl3.Icon = tempIcon;
				}
				transportEl3.vPos = default;
				transportEl3.vPos.x = CoordUtil.Distance_SToC(tScript.m_pTransportationWarpLocation[transportationElement3.m_iEndLocation].m_iXpos);
				transportEl3.vPos.y = CoordUtil.Distance_SToC(tScript.m_pTransportationWarpLocation[transportationElement3.m_iEndLocation].m_iYpos);
				cnEvent cnEvent2 = new cnEvent(9, 4);
				cnEvent2[0] = transportEl3.vPos;
				cnEvent.SendEvent(cnEvent2);
				transportEl3.region = (string)cnEvent2[1];
				if (transportationElement3.m_iEndLocation > 0 && (ownstatus.iWarpLocationFlag & (1 << transportationElement3.m_iEndLocation - 1)) != 0)
				{
					transportEl3.bEnable = true;
				}
				if (transportEl3.bEnable)
				{
					transportEl3.MapIcon = RegWarpIcon;
				}
				else
				{
					transportEl3.MapIcon = UnRegWarpIcon;
				}
				TransportList.Add(transportEl3);
				Logger.Log("add transportation");
			}
			texture = null;
		}
	}

	public void Exit()
	{
		Logger.Log("end transport");
		cnPlayerCamera cnPlayerCamera2 = Camera.main.GetComponent(typeof(cnPlayerCamera)) as cnPlayerCamera;
		cnPlayerCamera2.EndSubTarget();
		Screen.lockCursor = bCursor;
		cnEvent sendevent = new cnEvent(2, 1);
		cnEvent.SendEvent(sendevent);
		FreeAssets();
	}

	private void OnGUI()
	{
		if (!bWarp && !bSend)
		{
			Rect position = new Rect((Screen.width - 1920) / 2, (Screen.height - 1440) / 2, 1920f, 1440f);
			GUI.DrawTexture(position, BackWindow, ScaleMode.ScaleToFit);
			if (cnSystemMessageManager.IsSysPopUp() || bWarp)
			{
				GUI.enabled = false;
			}
			else
			{
				GUI.enabled = true;
			}
			GUI.skin = pMenuSkin;
			GUI.depth = 9;
			Rect windowRect = WindowRect;
			windowRect.x = ((float)Screen.width - WindowRect.width) / 2f;
			windowRect.y = ((float)Screen.height - WindowRect.height) / 2f;
			DoWindow(windowRect);
		}
	}

	private void SelectTrans(int index)
	{
		if (TransportList.Count <= index)
		{
			return;
		}
		float num;
		float num2;
		float num3;
		float num4;
		if (index >= 0)
		{
			iSelectTrans = index;
			TransportEl transportEl = (TransportEl)TransportList[index];
			if (iTransType == 2)
			{
				num = CoordUtil.Distance_SToC(tScript.m_pBroomstickLocation[transportEl.element.m_iEndLocation].m_iXpos);
				num2 = CoordUtil.Distance_SToC(tScript.m_pBroomstickLocation[transportEl.element.m_iEndLocation].m_iYpos);
				num3 = 0.2880543f;
				num4 = 0.3075834f;
			}
			else
			{
				if (isItemUse)
				{
					Vector3 point = new Vector3
					{
						x = tScript.m_pBroomstickLocation[transportEl.element.m_iEndLocation].m_iXpos / 100,
						y = tScript.m_pBroomstickLocation[transportEl.element.m_iEndLocation].m_iYpos / 100,
						z = tScript.m_pBroomstickLocation[transportEl.element.m_iEndLocation].m_iZpos / 10
					};
					if (DarkZoneRect.Contains(point))
					{
						bDarkZone = true;
						WorldMap = AssetLoader.Load("TutorialAssets/darkland_002.psd", typeof(Texture)) as Texture;
					}
					else
					{
						bDarkZone = false;
						WorldMap = AssetLoader.Load("TutorialAssets/payzone_004.psd", typeof(Texture)) as Texture;
					}
					num = CoordUtil.Distance_SToC(tScript.m_pBroomstickLocation[transportEl.element.m_iEndLocation].m_iXpos);
					num2 = CoordUtil.Distance_SToC(tScript.m_pBroomstickLocation[transportEl.element.m_iEndLocation].m_iYpos);
				}
				else
				{
					num = CoordUtil.Distance_SToC(tScript.m_pTransportationWarpLocation[transportEl.element.m_iEndLocation].m_iXpos);
					num2 = CoordUtil.Distance_SToC(tScript.m_pTransportationWarpLocation[transportEl.element.m_iEndLocation].m_iYpos);
				}
				if (bFuture)
				{
					num3 = 0.2880543f;
					num4 = 0.3075834f;
				}
				else
				{
					num3 = 0.5761086f;
					num4 = 0.6151668f;
				}
			}
			kTargetPos.x = num;
			kTargetPos.y = num2;
		}
		else
		{
			if (iTransType == 2)
			{
				num3 = 0.2880543f;
				num4 = 0.3075834f;
			}
			else if (bFuture)
			{
				num3 = 0.2880543f;
				num4 = 0.3075834f;
			}
			else
			{
				num3 = 0.5761086f;
				num4 = 0.6151668f;
			}
			num = kTargetPos.x;
			num2 = kTargetPos.y;
		}
		ref Rect targetWorldMapRect = ref TargetWorldMapRect;
		targetWorldMapRect = new Rect(num / 8192f - num3 / 2f, num2 / 8192f - num4 / 2f, num3, num4);
		if (bFuture)
		{
			if (TargetWorldMapRect.x < FutureZoneRect.x / 8192f)
			{
				TargetWorldMapRect.x = FutureZoneRect.x / 8192f;
			}
			if (TargetWorldMapRect.y < FutureZoneRect.y / 8192f)
			{
				TargetWorldMapRect.y = FutureZoneRect.y / 8192f;
			}
			if (TargetWorldMapRect.x + num3 > FutureZoneRect.xMax / 8192f)
			{
				TargetWorldMapRect.x = FutureZoneRect.xMax / 8192f - num3;
			}
			if (TargetWorldMapRect.y + num4 > FutureZoneRect.yMax / 8192f)
			{
				TargetWorldMapRect.y = FutureZoneRect.yMax / 8192f - num4;
			}
		}
		else
		{
			if (TargetWorldMapRect.x < 0f)
			{
				TargetWorldMapRect.x = 0f;
			}
			if (TargetWorldMapRect.y < 0f)
			{
				TargetWorldMapRect.y = 0f;
			}
			if (TargetWorldMapRect.x + num3 > 1f)
			{
				TargetWorldMapRect.x = 1f - num3;
			}
			if (TargetWorldMapRect.y + num4 > 1f)
			{
				TargetWorldMapRect.y = 1f - num4;
			}
		}
		if (iSelectTrans < 0)
		{
			WorldMapRect = TargetWorldMapRect;
		}
	}

	private void DoLeft(Rect wRect)
	{
		Rect position = new Rect(17f, 65f, 343f, 577f);
		GUI.Label(position, "", GUI.skin.GetStyle("left_box"));
		if (iTransType == 1)
		{
			Rect position2 = new Rect(20f, 34f, 90f, 90f);
			AvatarUtil.DrawCamera(position2, pCamera.GetComponent(typeof(Camera)) as Camera);
		}
		else
		{
			Rect position3 = new Rect(20f, 124 - Monkey.height, Monkey.width, Monkey.height);
			GUI.DrawTexture(position3, Monkey);
		}
		Rect position4 = new Rect(127f, 53f, 200f, 44f);
		GUI.DrawTexture(position4, Bubble);
		GUI.color = Color.black;
		Rect position5 = new Rect(182f, 65f, 140f, 20f);
		GUI.Label(position5, TextManager.GetStr("WHERE TO?"), GUI.skin.GetStyle("bigfont16"));
		GUI.color = Color.white;
		Rect position6 = wRect;
		Vector2 scrollPosition = scrollPos;
		Rect viewRect = new Rect(0f, 0f, wRect.width - 18f, 82 * TransportList.Count + 10);
		scrollPos = GUI.BeginScrollView(position6, scrollPosition, viewRect);
		int num = 0;
		foreach (TransportEl transport in TransportList)
		{
			bool flag;
			if (transport.bEnable)
			{
				Rect position7 = new Rect(10f, num * 82 + 5, 295f, 75f);
				flag = GUI.Button(position7, "", GUI.skin.GetStyle("sel_box"));
				GUI.color = Color.white;
				if (num == iSelectTrans)
				{
					Rect position8 = new Rect(9f, num * 82 - 1 + 5, 297f, 77f);
					GUI.Label(position8, "", GUI.skin.GetStyle("sel_frame"));
					GUI.color = Color.yellow;
				}
				Rect position9 = new Rect(93f, 14 + num * 82 + 5, 200f, 20f);
				GUI.Label(position9, transport.name, GUI.skin.GetStyle("bigfont14"));
				Rect position10 = new Rect(93f, 34 + num * 82 + 5, 200f, 20f);
				GUI.Label(position10, transport.region, GUI.skin.GetStyle("bigfont14"));
				if (ownstatus.iTaros < transport.element.m_iCost)
				{
					GUI.color = Color.red;
				}
				else
				{
					GUI.color = Color.white;
				}
				if (!isItemUse)
				{
					Rect position11 = new Rect(143f, 50 + num * 82 + 5, 130f, 25f);
					GUI.Label(position11, transport.Taros, GUI.skin.GetStyle("rightText"));
				}
				GUI.color = Color.white;
				if (!isItemUse)
				{
					Rect position12 = new Rect(273f, 50 + num * 82, 31f, 31f);
					GUI.Label(position12, TarosIcon, GUI.skin.GetStyle("rightText"));
				}
				Rect position13 = new Rect(18f, num * 82 + 5 + 5, 64f, 64f);
				GUI.Label(position13, transport.Icon, GUI.skin.GetStyle("icon_box"));
			}
			else
			{
				Color white = Color.white;
				white.a = 0.5f;
				GUI.color = white;
				Rect position14 = new Rect(10f, num * 82 + 5, 295f, 75f);
				GUI.Button(position14, "", GUI.skin.GetStyle("sel_box"));
				Rect position15 = new Rect(93f, 14 + num * 82 + 5, 200f, 20f);
				GUI.Label(position15, transport.name, GUI.skin.GetStyle("bigfont14"));
				Rect position16 = new Rect(93f, 34 + num * 82 + 5, 200f, 20f);
				GUI.Label(position16, transport.region, GUI.skin.GetStyle("bigfont14"));
				Rect position17 = new Rect(143f, 50 + num * 82 + 5, 130f, 25f);
				GUI.Label(position17, TextManager.GetStr("Unregistered"), GUI.skin.GetStyle("rightText"));
				Rect position18 = new Rect(18f, num * 82 + 5 + 5, 64f, 64f);
				GUI.Label(position18, transport.Icon, GUI.skin.GetStyle("icon_box"));
				GUI.color = Color.white;
				flag = false;
			}
			if (flag && num != iSelectTrans)
			{
				SelectTrans(num);
			}
			num++;
		}
		GUI.EndScrollView();
		if (GUI.Button(gotoRect, TextManager.GetStr("GO NOW") + "!"))
		{
			if (iSelectTrans == -1)
			{
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 148, "", "");
				SoundUtil.Playsound("Action_Failure01");
			}
			else
			{
				SoundUtil.Playsound("Transportation_Warp");
				Trans();
			}
		}
	}

	private void DoWindow(Rect wRect)
	{
		GUI.BeginGroup(wRect);
		Rect position = new Rect(379f, 0f, 658f, 652f);
		GUI.Label(position, "", GUI.skin.GetStyle("right_back"));
		Rect position2 = new Rect(0f, 0f, 380f, 652f);
		GUI.Label(position2, "", GUI.skin.GetStyle("left_back"));
		Rect position3 = new Rect(10f, 10f, 300f, 30f);
		GUI.Label(position3, TextManager.GetStr("TRANSPORTATION"), GUI.skin.GetStyle("bigfont16"));
		if (iSelectTrans >= 0 && iSelectTrans < TransportList.Count)
		{
			TransportEl transportEl = (TransportEl)TransportList[iSelectTrans];
			Rect position4 = new Rect(10f, 25f, 300f, 20f);
			GUI.Label(position4, transportEl.name + " - " + transportEl.region, GUI.skin.GetStyle("bigfont14"));
		}
		Rect rect = wRect;
		rect.x = 0f;
		rect.y = 0f;
		if (GUI.Button(close_butRect, "", GUI.skin.GetStyle("Closebutton")))
		{
			SoundUtil.ButtonSound();
			Exit();
		}
		if (Event.current.type == EventType.Repaint)
		{
			WorldMapRect.x = TargetWorldMapRect.x * 0.2f + WorldMapRect.x * 0.8f;
			WorldMapRect.y = TargetWorldMapRect.y * 0.2f + WorldMapRect.y * 0.8f;
			WorldMapRect.width = TargetWorldMapRect.width * 0.2f + WorldMapRect.width * 0.8f;
			WorldMapRect.height = TargetWorldMapRect.height * 0.2f + WorldMapRect.height * 0.8f;
			Graphics.DrawTexture(map_picRect, WorldMap, WorldMapRect, 0, 0, 0, 0, Color.gray);
			foreach (TransportEl transport in TransportList)
			{
				if (!bFuture)
				{
					if (bDarkZone)
					{
						if (!DarkZoneRect.Contains(transport.vPos))
						{
							continue;
						}
					}
					else if (DarkZoneRect.Contains(transport.vPos))
					{
						continue;
					}
				}
				RenderMyIcon(transport.vPos / 8192f, transport.MapIcon, bStart: false);
			}
			if (iTransType == 2)
			{
				RenderMyIcon(vStartLocation / 8192f, BloomIcon, bStart: true);
				if (iSelectTrans >= 0 && iSelectTrans < TransportList.Count)
				{
					TransportEl transportEl3 = (TransportEl)TransportList[iSelectTrans];
					RenderMyIcon(transportEl3.vPos / 8192f, BloomSelectIcon, bStart: false);
				}
			}
			else
			{
				RenderMyIcon(vStartLocation / 8192f, RegWarpIcon, bStart: true);
				if (iSelectTrans >= 0 && iSelectTrans < TransportList.Count)
				{
					TransportEl transportEl4 = (TransportEl)TransportList[iSelectTrans];
					if (!bFuture)
					{
						if (bDarkZone)
						{
							if (DarkZoneRect.Contains(transportEl4.vPos))
							{
								RenderMyIcon(transportEl4.vPos / 8192f, SelWarpIcon, bStart: false);
							}
						}
						else if (!DarkZoneRect.Contains(transportEl4.vPos))
						{
							RenderMyIcon(transportEl4.vPos / 8192f, SelWarpIcon, bStart: false);
						}
					}
				}
			}
			Graphics.DrawTexture(map_picRect, LineMap);
			Rect screenRect = map_picRect;
			screenRect.width = map_picRect.width;
			screenRect.height = LineEffect[0].height;
			fDeltaTime += Time.deltaTime * 0.15f;
			if (fDeltaTime > 1f + screenRect.height / map_picRect.height)
			{
				fDeltaTime = 0f;
			}
			float num = fDeltaTime * map_picRect.height - screenRect.height;
			Rect sourceRect = new Rect(0f, 0f, 1f, 1f);
			if (num < 0f)
			{
				sourceRect.y -= num / screenRect.height;
				sourceRect.height += num / screenRect.height;
				screenRect.height += num;
				num = 0f;
			}
			if (num > map_picRect.height - screenRect.height)
			{
				float num2 = map_picRect.height - num;
				sourceRect.height = num2 / screenRect.height;
				screenRect.height = num2;
			}
			screenRect.y += num;
			Graphics.DrawTexture(screenRect, LineEffect[0], sourceRect, 0, 0, 0, 0);
			screenRect = map_picRect;
			screenRect.width = map_picRect.width;
			screenRect.height = LineEffect[1].height;
			fDeltaTime2 += Time.deltaTime * 0.5f;
			if (fDeltaTime2 > 1f)
			{
				fDeltaTime2 = 0f;
			}
			num = Mathf.Min(map_picRect.height - screenRect.height, fDeltaTime2 * map_picRect.height);
			screenRect.y += num;
			Graphics.DrawTexture(screenRect, LineEffect[1]);
		}
		DoLeft(SelectRect);
		GUI.EndGroup();
	}

	private void RenderMyIcon(Vector2 vPos, Texture Icon, bool bStart)
	{
		if (!WorldMapRect.Contains(vPos))
		{
			return;
		}
		Rect screenRect = new Rect(map_picRect.x, map_picRect.y, 36f, 36f);
		vPos.x -= WorldMapRect.x;
		vPos.y -= WorldMapRect.y;
		screenRect.x += vPos.x / WorldMapRect.width * map_picRect.width - screenRect.width / 2f;
		screenRect.y += map_picRect.height - vPos.y / WorldMapRect.height * map_picRect.height - screenRect.height / 2f;
		if (screenRect.xMax > map_picRect.xMax || screenRect.yMax > map_picRect.yMax || screenRect.xMin < map_picRect.xMin || screenRect.yMin < map_picRect.yMin)
		{
			return;
		}
		Graphics.DrawTexture(screenRect, Icon);
		if (bStart)
		{
			screenRect.x += 26f;
			if (!(screenRect.xMax > map_picRect.xMax))
			{
				Graphics.DrawTexture(screenRect, StartIcon);
			}
		}
	}

	private void Send(bool send)
	{
		bSend = send;
	}
}

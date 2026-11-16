using UnityEngine;

public class WorldMapMode : MonoBehaviour
{
	public enum FuncType
	{
		InitMode,
		SetWayPoint,
		ReceivePacket,
		Max
	}

	public enum eZoomMode
	{
		Type1,
		Type2,
		Type3,
		Type4,
		Max
	}

	public enum eZoneIndex
	{
		Future,
		DarkLand,
		Tutorial,
		Other
	}

	public delegate void ManagerFunc(cnEvent myevent);

	public Texture[] mapIcons = new Texture[33];

	private Texture BackPannel;

	private Texture NoiseTex;

	public Texture LineMap;

	public Texture[] LineEffect = new Texture[2];

	private float fDeltaTime;

	private float fDeltaTime2;

	public int iZoneIndex = 2;

	private eZoomMode ZoomStep;

	public Rect ClickRect;

	public Rect FrameRect;

	private Texture FrameTex;

	private Vector2 screenSize;

	private float screenRatio;

	private GameObject pSndObject;

	public float[] fZoomRangeX;

	public float[] fZoomRangeY;

	private Rect WorldMapRect;

	private Rect TargetWorldMapRect;

	private Texture[] PayZone;

	private Texture[] FreeZone;

	private Texture[] DarkZone;

	public GUISkin pMenuSkin;

	private Transform myuser;

	public Rect WindowRect;

	public Rect close_butRect;

	public Rect help_butRect;

	private Rect FutureZoneRect;

	private Rect DarkZoneRect;

	private Rect TutorialRect;

	public Rect map_picRect;

	public Rect map_OrgRect;

	public Rect upButton;

	public Rect dnButton;

	public Rect ltButton;

	public Rect rtButton;

	public Rect local_butRect;

	public Rect world_map_butRect;

	public Rect ZoomIn;

	public Rect ZoomBar;

	public Rect[] ZoomButton;

	public Rect ZoomOut;

	public static string OwnName = "WorldMapMode";

	public bool bViewWayPoint;

	public Vector3 WayPointpt;

	private int CurrentMapMode;

	private MiniMapNpc ClientNPCs;

	private string NameNpc;

	private Vector3 MousePosition;

	private bool bCursor;

	private ManagerFunc[] arrayCallFunc;

	private bool bPlaySnd;

	private string localmap_name;

	private bool bInsFlag;

	public Texture BlackTex;

	public WorldMapMode()
	{
		ref Rect clickRect = ref ClickRect;
		clickRect = new Rect(70f, 60f, 870f, 540f);
		ClickRect = ClickRect;
		ref Rect frameRect = ref FrameRect;
		frameRect = new Rect(17f, 10f, 960f, 630f);
		FrameRect = FrameRect;
		ref Vector2 reference = ref screenSize;
		reference = new Vector2(950f, 624f);
		screenSize = screenSize;
		screenRatio = 0.6568421f;
		fZoomRangeX = new float[4] { 1f, 0.5f, 0.25f, 0.1159668f };
		fZoomRangeY = new float[4] { 1f, 0.5f, 0.25f, 0.1159668f };
		ref Rect worldMapRect = ref WorldMapRect;
		worldMapRect = new Rect(0f, 0f, 1f, 1f);
		WorldMapRect = WorldMapRect;
		ref Rect targetWorldMapRect = ref TargetWorldMapRect;
		targetWorldMapRect = new Rect(0f, 0f, 1f, 1f);
		TargetWorldMapRect = TargetWorldMapRect;
		PayZone = new Texture[4];
		FreeZone = new Texture[2];
		DarkZone = new Texture[2];
		ref Rect windowRect = ref WindowRect;
		windowRect = new Rect(0f, 0f, 1036f, 654f);
		WindowRect = WindowRect;
		ref Rect reference2 = ref close_butRect;
		reference2 = new Rect(995f, 13f, 26f, 26f);
		close_butRect = close_butRect;
		ref Rect reference3 = ref help_butRect;
		reference3 = new Rect(995f, 608f, 30f, 30f);
		help_butRect = help_butRect;
		ref Rect futureZoneRect = ref FutureZoneRect;
		futureZoneRect = new Rect(5632f, 512f, 2048f, 2048f);
		FutureZoneRect = FutureZoneRect;
		ref Rect darkZoneRect = ref DarkZoneRect;
		darkZoneRect = new Rect(1024f, 5120f, 2560f, 2048f);
		DarkZoneRect = DarkZoneRect;
		ref Rect tutorialRect = ref TutorialRect;
		tutorialRect = new Rect(0f, 0f, 1536f, 1536f);
		TutorialRect = TutorialRect;
		ref Rect reference4 = ref map_picRect;
		reference4 = new Rect(20f, 14f, 950f, 624f);
		map_picRect = map_picRect;
		ref Rect reference5 = ref map_OrgRect;
		reference5 = new Rect(20f, 14f, 950f, 624f);
		map_OrgRect = map_OrgRect;
		ref Rect reference6 = ref upButton;
		reference6 = new Rect(478f, 10f, 40f, 37f);
		upButton = upButton;
		ref Rect reference7 = ref dnButton;
		reference7 = new Rect(478f, 600f, 40f, 37f);
		dnButton = dnButton;
		ref Rect reference8 = ref ltButton;
		reference8 = new Rect(17f, 307f, 37f, 40f);
		ltButton = ltButton;
		ref Rect reference9 = ref rtButton;
		reference9 = new Rect(938f, 307f, 37f, 40f);
		rtButton = rtButton;
		ref Rect reference10 = ref local_butRect;
		reference10 = new Rect(25f, 18f, 110f, 18f);
		local_butRect = local_butRect;
		ref Rect reference11 = ref world_map_butRect;
		reference11 = new Rect(25f, 38f, 110f, 18f);
		world_map_butRect = world_map_butRect;
		ref Rect zoomIn = ref ZoomIn;
		zoomIn = new Rect(25f, 60f, 26f, 26f);
		ZoomIn = ZoomIn;
		ref Rect zoomBar = ref ZoomBar;
		zoomBar = new Rect(35f, 80f, 8f, 60f);
		ZoomBar = ZoomBar;
		ZoomButton = new Rect[3]
		{
			new Rect(28f, 110f, 20f, 7f),
			new Rect(28f, 100f, 20f, 7f),
			new Rect(28f, 90f, 20f, 7f)
		};
		ref Rect zoomOut = ref ZoomOut;
		zoomOut = new Rect(25f, 120f, 26f, 26f);
		ZoomOut = ZoomOut;
		arrayCallFunc = new ManagerFunc[3];
		localmap_name = "Player Location";
		base._002Ector();
	}

	private void Awake()
	{
		transform.name = OwnName;
		arrayCallFunc[0] = InitMode;
		arrayCallFunc[1] = ReceiveWayPoint;
		arrayCallFunc[2] = ReceivePacket;
		for (int i = 0; i < 4; i++)
		{
			fZoomRangeY[i] *= screenRatio;
		}
		Vector2 vector = new Vector2(0.5f, 0.5f);
		SetZoomRect(vector);
		WorldMapRect = TargetWorldMapRect;
	}

	private void Start()
	{
		cnEvent cnEvent2 = new cnEvent(9, 0);
		cnEvent.SendEvent(cnEvent2);
		ClientNPCs = (MiniMapNpc)cnEvent2[0];
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
		myevent.iReturn = 1;
	}

	public void ReceivePacket(cnEvent myevent)
	{
	}

	private void ReceiveWayPoint(cnEvent myevent)
	{
		bViewWayPoint = (bool)myevent[0];
		if (bViewWayPoint)
		{
			WayPointpt = (Vector3)myevent[1];
		}
	}

	private void FuncZoomIn(Vector3 retPos)
	{
		if (iZoneIndex == 3)
		{
			switch (ZoomStep)
			{
			case eZoomMode.Type1:
				ZoomStep = eZoomMode.Type2;
				retPos.x = retPos.x * fZoomRangeX[0] + TargetWorldMapRect.x;
				retPos.y = retPos.y * fZoomRangeY[0] + TargetWorldMapRect.y;
				SetZoomRect(retPos);
				break;
			case eZoomMode.Type2:
				ZoomStep = eZoomMode.Type3;
				retPos.x = retPos.x * fZoomRangeX[1] + TargetWorldMapRect.x;
				retPos.y = retPos.y * fZoomRangeY[1] + TargetWorldMapRect.y;
				SetZoomRect(retPos);
				break;
			case eZoomMode.Type3:
				break;
			case eZoomMode.Type4:
				break;
			}
		}
	}

	private void FuncZoomOut(Vector3 retPos)
	{
		if (iZoneIndex == 3)
		{
			switch (ZoomStep)
			{
			case eZoomMode.Type1:
				break;
			case eZoomMode.Type2:
				ZoomStep = eZoomMode.Type1;
				retPos.x = retPos.x * fZoomRangeX[1] + TargetWorldMapRect.x;
				retPos.y = retPos.y * fZoomRangeY[1] + TargetWorldMapRect.y;
				SetZoomRect(retPos);
				break;
			case eZoomMode.Type3:
				ZoomStep = eZoomMode.Type2;
				retPos.x = retPos.x * fZoomRangeX[2] + TargetWorldMapRect.x;
				retPos.y = retPos.y * fZoomRangeY[2] + TargetWorldMapRect.y;
				SetZoomRect(retPos);
				break;
			case eZoomMode.Type4:
				break;
			}
		}
	}

	private Vector3 GetCenterPos()
	{
		Vector3 result = new Vector3(0.5f, 0.5f, 0f);
		if (ZoomStep == eZoomMode.Type4)
		{
			result.x = result.x * fZoomRangeX[3] + TargetWorldMapRect.x;
			result.y = result.y * fZoomRangeY[3] + TargetWorldMapRect.y;
		}
		else if (ZoomStep == eZoomMode.Type3)
		{
			result.x = result.x * fZoomRangeX[2] + TargetWorldMapRect.x;
			result.y = result.y * fZoomRangeY[2] + TargetWorldMapRect.y;
		}
		else if (ZoomStep == eZoomMode.Type2)
		{
			result.x = result.x * fZoomRangeX[1] + TargetWorldMapRect.x;
			result.y = result.y * fZoomRangeY[1] + TargetWorldMapRect.y;
		}
		else
		{
			result.x = result.x * fZoomRangeX[0] + TargetWorldMapRect.x;
			result.y = result.y * fZoomRangeY[0] + TargetWorldMapRect.y;
		}
		return result;
	}

	private void Update()
	{
		MousePosition = Input.mousePosition;
		if (bPlaySnd)
		{
			if (pSndObject == null)
			{
				pSndObject = new GameObject("MapMode Loop Snd");
				pSndObject.transform.position = Camera.main.transform.position + Camera.main.transform.forward;
				SoundUtil.PlaySoundAtPoint(pSndObject.transform, "UI Sound/Character_Rotate_Left.wav", Camera.main.transform.position + Camera.main.transform.forward, "SFXSound", loop: true, cnOption.soundOption.GetSFXVolume());
			}
			bPlaySnd = false;
		}
		else if ((bool)pSndObject)
		{
			Object.Destroy(pSndObject);
		}
		if (cnSystemMessageManager.IsSysPopUp())
		{
			return;
		}
		if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Fire1))
		{
			Vector3 retPos = default;
			if (GetMousePos(ref retPos))
			{
				SoundUtil.ButtonSound();
				FuncZoomIn(retPos);
			}
		}
		else if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Fire2))
		{
			Vector3 retPos2 = default;
			if (GetMousePos(ref retPos2))
			{
				SoundUtil.ButtonSound();
				FuncZoomOut(retPos2);
			}
		}
		if (!ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Esc) && !ConfigurableInput.GetKeyDown(ConfigurableInput.Key.WorldMap))
		{
			return;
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
		else
		{
			Exit();
		}
	}

	private void SetZoomRect(Vector3 retPos)
	{
		ref Rect targetWorldMapRect = ref TargetWorldMapRect;
		targetWorldMapRect = new Rect(retPos.x - fZoomRangeX[(int)ZoomStep] / 2f, retPos.y - fZoomRangeY[(int)ZoomStep] / 2f, fZoomRangeX[(int)ZoomStep], fZoomRangeY[(int)ZoomStep]);
		if (TargetWorldMapRect.x < 0f)
		{
			TargetWorldMapRect.x = 0f;
		}
		if (TargetWorldMapRect.y < 0f)
		{
			TargetWorldMapRect.y = 0f;
		}
		if (TargetWorldMapRect.x + fZoomRangeX[(int)ZoomStep] > 1f)
		{
			TargetWorldMapRect.x = 1f - fZoomRangeX[(int)ZoomStep];
		}
		if (TargetWorldMapRect.y + fZoomRangeY[(int)ZoomStep] > 1f)
		{
			TargetWorldMapRect.y = 1f - fZoomRangeY[(int)ZoomStep];
		}
		if (iZoneIndex == 0)
		{
			if (TargetWorldMapRect.x < FutureZoneRect.x / 8192f)
			{
				TargetWorldMapRect.x = FutureZoneRect.x / 8192f;
			}
			if (TargetWorldMapRect.y < FutureZoneRect.y / 8192f)
			{
				TargetWorldMapRect.y = FutureZoneRect.y / 8192f;
			}
			if (TargetWorldMapRect.x + fZoomRangeX[(int)ZoomStep] > FutureZoneRect.xMax / 8192f)
			{
				TargetWorldMapRect.x = FutureZoneRect.xMax / 8192f - fZoomRangeX[(int)ZoomStep];
			}
			if (TargetWorldMapRect.y + fZoomRangeY[(int)ZoomStep] > FutureZoneRect.yMax / 8192f)
			{
				TargetWorldMapRect.y = FutureZoneRect.yMax / 8192f - fZoomRangeY[(int)ZoomStep];
			}
		}
		else if (iZoneIndex == 1)
		{
			if (TargetWorldMapRect.x < DarkZoneRect.x / 8192f)
			{
				TargetWorldMapRect.x = DarkZoneRect.x / 8192f;
			}
			if (TargetWorldMapRect.y < DarkZoneRect.y / 8192f)
			{
				TargetWorldMapRect.y = DarkZoneRect.y / 8192f;
			}
			if (TargetWorldMapRect.x + fZoomRangeX[(int)ZoomStep] > DarkZoneRect.xMax / 8192f)
			{
				TargetWorldMapRect.x = DarkZoneRect.xMax / 8192f - fZoomRangeX[(int)ZoomStep];
			}
			if (TargetWorldMapRect.y + fZoomRangeY[(int)ZoomStep] > DarkZoneRect.yMax / 8192f)
			{
				TargetWorldMapRect.y = DarkZoneRect.yMax / 8192f - fZoomRangeY[(int)ZoomStep];
			}
		}
		else if (iZoneIndex == 2)
		{
			if (TargetWorldMapRect.x < TutorialRect.x / 8192f)
			{
				TargetWorldMapRect.x = TutorialRect.x / 8192f;
			}
			if (TargetWorldMapRect.y < TutorialRect.y / 8192f)
			{
				TargetWorldMapRect.y = TutorialRect.y / 8192f;
			}
			if (TargetWorldMapRect.x + fZoomRangeX[(int)ZoomStep] > TutorialRect.xMax / 8192f)
			{
				TargetWorldMapRect.x = TutorialRect.xMax / 8192f - fZoomRangeX[(int)ZoomStep];
			}
			if (TargetWorldMapRect.y + fZoomRangeY[(int)ZoomStep] > TutorialRect.yMax / 8192f)
			{
				TargetWorldMapRect.y = TutorialRect.yMax / 8192f - fZoomRangeY[(int)ZoomStep];
			}
		}
		NameNpc = "";
	}

	private bool GetMousePos(ref Vector3 retPos)
	{
		Vector3 mousePosition = MousePosition;
		Vector3 point = mousePosition;
		point.y = (float)Screen.height - mousePosition.y;
		Rect clickRect = ClickRect;
		clickRect.x += ((float)Screen.width - WindowRect.width) / 2f;
		clickRect.y += ((float)Screen.height - WindowRect.height) / 2f;
		Rect rect = map_picRect;
		if (ZoomStep == eZoomMode.Type1)
		{
			if ((float)PayZone[0].width / map_picRect.width > (float)PayZone[0].height / map_picRect.height)
			{
				float num = map_picRect.height - (float)PayZone[0].height * map_picRect.width / (float)PayZone[0].width;
				float num2 = num / 3f;
				float num3 = num - num2;
				rect.y += num2;
				rect.height -= num3;
			}
			else
			{
				float num4 = map_picRect.width - (float)PayZone[0].width * map_picRect.height / (float)PayZone[0].height;
				float num5 = num4 / 3f;
				float num6 = num4 - num5;
				rect.x += num5;
				rect.width -= num6;
			}
		}
		if (clickRect.Contains(point))
		{
			retPos.x = mousePosition.x - ((float)Screen.width - WindowRect.width) / 2f;
			retPos.y = mousePosition.y - ((float)Screen.height - WindowRect.height) / 2f;
			retPos.x -= rect.x;
			retPos.y -= rect.y;
			retPos.x /= rect.width;
			retPos.y /= rect.height;
			return true;
		}
		return false;
	}

	private void OnGUI()
	{
		Rect position = new Rect((Screen.width - 1920) / 2, (Screen.height - 1440) / 2, 1920f, 1440f);
		GUI.DrawTexture(position, BackPannel, ScaleMode.ScaleToFit);
		if (bInsFlag)
		{
			position = WindowRect;
			position.x = ((float)Screen.width - WindowRect.width) / 2f;
			position.y = ((float)Screen.height - WindowRect.height) / 2f;
			GUI.BeginGroup(position);
			GUI.DrawTexture(FrameRect, NoiseTex, ScaleMode.ScaleToFit);
			GUI.EndGroup();
			return;
		}
		if (cnSystemMessageManager.IsSysPopUp())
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

	private eZoneIndex GetZoneIndex(Vector2 pt)
	{
		if (FutureZoneRect.Contains(pt))
		{
			return eZoneIndex.Future;
		}
		if (DarkZoneRect.Contains(pt))
		{
			return eZoneIndex.DarkLand;
		}
		if (TutorialRect.Contains(pt))
		{
			return eZoneIndex.Tutorial;
		}
		return eZoneIndex.Other;
	}

	private void InitMode(cnEvent fromevent)
	{
		if (BackPannel == null)
		{
			BackPannel = AssetLoader.Load("TutorialAssets/panelback.png", typeof(Texture)) as Texture;
		}
		if (FrameTex == null)
		{
			FrameTex = AssetLoader.Load("TutorialAssets/Mapframe.png", typeof(Texture)) as Texture;
		}
		for (int i = 0; i < 4; i++)
		{
			if (PayZone[i] == null)
			{
				PayZone[i] = AssetLoader.Load("TutorialAssets/payzone_00" + (i + 1) + ".psd", typeof(Texture)) as Texture;
			}
		}
		for (int j = 0; j < 2; j++)
		{
			if (FreeZone[j] == null)
			{
				FreeZone[j] = AssetLoader.Load("TutorialAssets/freezone_00" + (j + 1) + ".psd", typeof(Texture)) as Texture;
			}
			if (DarkZone[j] == null)
			{
				DarkZone[j] = AssetLoader.Load("TutorialAssets/darkland_00" + (j + 1) + ".psd", typeof(Texture)) as Texture;
			}
		}
		localmap_name = WorldDataContainer.GetDongName();
		bCursor = Screen.lockCursor;
		Screen.lockCursor = false;
		fromevent.iReturn = 1;
		myuser = UserContainer.GetPlayer();
		iZoneIndex = 3;
		if (!(myuser != null))
		{
			return;
		}
		cnOwnAvatarStatus cnOwnAvatarStatus2 = myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		bInsFlag = false;
		if (cnOwnAvatarStatus2.bInsMap && cnOwnAvatarStatus2.iEp_ID <= 0)
		{
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 174, "Exit", "", (string[])null);
			if (NoiseTex == null)
			{
				NoiseTex = AssetLoader.Load("TutorialAssets/no_map.psd", typeof(Texture)) as Texture;
			}
			bInsFlag = true;
		}
		Vector2 point = new Vector2
		{
			x = myuser.position.x,
			y = myuser.position.z
		};
		if (FutureZoneRect.Contains(point))
		{
			iZoneIndex = 0;
			ZoomStep = eZoomMode.Type3;
			Vector3 zero = Vector3.zero;
			zero.x = myuser.position.x / 8192f;
			zero.y = myuser.position.z / 8192f;
			SetZoomRect(zero);
			Logger.Log("Future mode");
		}
		else if (DarkZoneRect.Contains(point))
		{
			iZoneIndex = 1;
			ZoomStep = eZoomMode.Type3;
			Vector3 zero2 = Vector3.zero;
			zero2.x = myuser.position.x / 8192f;
			zero2.y = myuser.position.z / 8192f;
			SetZoomRect(zero2);
			Logger.Log("Darkzone mode");
		}
		else if (TutorialRect.Contains(point))
		{
			iZoneIndex = 2;
			ZoomStep = eZoomMode.Type4;
			Vector3 zero3 = Vector3.zero;
			zero3.x = myuser.position.x / 8192f;
			zero3.y = myuser.position.z / 8192f;
			SetZoomRect(zero3);
			Logger.Log("Tut mode");
		}
		else
		{
			ZoomStep = eZoomMode.Type1;
			fZoomRangeY[0] = 1f;
			fZoomRangeX[0] = 1f;
			Vector3 zero4 = Vector3.zero;
			zero4.x = myuser.position.x / 8192f;
			zero4.y = myuser.position.z / 8192f;
			SetZoomRect(zero4);
		}
	}

	public void FreeAssets()
	{
		if (BackPannel != null)
		{
			BackPannel = null;
		}
		if (FrameTex != null)
		{
			FrameTex = null;
		}
		for (int i = 0; i < 4; i++)
		{
			if (PayZone[i] != null)
			{
				PayZone[i] = null;
			}
		}
		for (int j = 0; j < 2; j++)
		{
			if (FreeZone[j] != null)
			{
				FreeZone[j] = null;
			}
			if (DarkZone[j] != null)
			{
				DarkZone[j] = null;
			}
		}
		DongLoader.GabageCollect();
		Logger.Log("WorldMapMode Gabage Collect");
	}

	private void Exit()
	{
		if ((bool)pSndObject)
		{
			Object.Destroy(pSndObject);
		}
		Screen.lockCursor = bCursor;
		cnEvent sendevent = new cnEvent(2, 1);
		cnEvent.SendEvent(sendevent);
		FreeAssets();
	}

	private void DoWindow(Rect wRect)
	{
		GUI.BeginGroup(wRect);
		Rect position = wRect;
		position.x = 0f;
		position.y = 0f;
		GUI.Box(position, "");
		if (GUI.Button(close_butRect, "", GUI.skin.GetStyle("CloseButton")))
		{
			SoundUtil.ButtonSound();
			Exit();
		}
		if (GUI.Button(help_butRect, "", GUI.skin.GetStyle("Help")))
		{
			SoundUtil.ButtonSound();
			cnEvent sendevent = new cnEvent(2, 21);
			cnEvent.SendEvent(sendevent, 15);
		}
		if (Event.current.type == EventType.Repaint)
		{
			Vector3 mousePosition = MousePosition;
			mousePosition.y = (float)Screen.height - mousePosition.y;
			mousePosition.x -= ((float)Screen.width - WindowRect.width) / 2f;
			mousePosition.y -= ((float)Screen.height - WindowRect.height) / 2f;
			WorldMapRect.x = TargetWorldMapRect.x * 0.2f + WorldMapRect.x * 0.8f;
			WorldMapRect.y = TargetWorldMapRect.y * 0.2f + WorldMapRect.y * 0.8f;
			WorldMapRect.width = TargetWorldMapRect.width * 0.2f + WorldMapRect.width * 0.8f;
			WorldMapRect.height = TargetWorldMapRect.height * 0.2f + WorldMapRect.height * 0.8f;
			Rect rect = map_picRect;
			if (iZoneIndex == 0 || iZoneIndex == 2)
			{
				Graphics.DrawTexture(rect, FreeZone[(int)(ZoomStep - 2)], WorldMapRect, 0, 0, 0, 0, Color.gray);
			}
			else if (iZoneIndex == 1)
			{
				Graphics.DrawTexture(rect, DarkZone[(int)(ZoomStep - 2)], WorldMapRect, 0, 0, 0, 0, Color.gray);
			}
			else
			{
				if (ZoomStep == eZoomMode.Type1)
				{
					Graphics.DrawTexture(rect, BlackTex);
					fZoomRangeY[0] = 1f;
					fZoomRangeX[0] = 1f;
					if ((float)PayZone[0].width / map_picRect.width > (float)PayZone[0].height / map_picRect.height)
					{
						float num = map_picRect.height - (float)PayZone[0].height * map_picRect.width / (float)PayZone[0].width;
						float num2 = num / 3f;
						float num3 = num - num2;
						rect.y += num2;
						rect.height -= num3;
					}
					else
					{
						float num4 = map_picRect.width - (float)PayZone[0].width * map_picRect.height / (float)PayZone[0].height;
						float num5 = num4 / 3f;
						float num6 = num4 - num5;
						rect.x += num5;
						rect.width -= num6;
					}
				}
				Graphics.DrawTexture(rect, PayZone[(int)ZoomStep], WorldMapRect, 0, 0, 0, 0, Color.gray);
			}
			if (ZoomStep == eZoomMode.Type4)
			{
				NameNpc = "";
				Rect rect2 = default;
				if ((bool)myuser)
				{
					rect2.x = myuser.position.x / 8192f - screenSize.x * 0.5f / 8192f;
					rect2.y = myuser.position.z / 8192f - screenSize.y * 0.5f / 8192f;
					rect2.width = screenSize.x / 8192f;
					rect2.height = screenSize.y / 8192f;
				}
				if (ClientNPCs != null && !cntutorialscript.bTutorial)
				{
					MiniMapNpcElement[] pElements = ClientNPCs.m_pElements;
					int num7 = pElements.Length;
					for (int i = 0; i < num7; i++)
					{
						MiniMapNpcElement miniMapNpcElement = pElements[i];
						Vector2 point = new Vector2
						{
							x = miniMapNpcElement.kPos.x / 8192f,
							y = miniMapNpcElement.kPos.z / 8192f
						};
						if (!TargetWorldMapRect.Contains(point) || !rect2.Contains(point))
						{
							continue;
						}
						Rect screenRect = rect;
						screenRect.width = 16f;
						screenRect.height = 16f;
						point.x -= WorldMapRect.x;
						point.y -= WorldMapRect.y;
						screenRect.x += point.x / WorldMapRect.width * rect.width - screenRect.width / 2f;
						screenRect.y += rect.height - point.y / WorldMapRect.height * rect.height - screenRect.height / 2f;
						NpcTableElement npcTableElement = (NpcTableElement)TableContainer.GetTableData(10, 0, miniMapNpcElement.m_iType);
						if (npcTableElement != null && npcTableElement.m_iMapIcon > 0)
						{
							Graphics.DrawTexture(screenRect, mapIcons[npcTableElement.m_iMapIcon]);
							if (screenRect.Contains(mousePosition))
							{
								StringTableElement stringTableElement = (StringTableElement)TableContainer.GetTableData(10, 1, npcTableElement.m_iNpcName);
								NameNpc = stringTableElement.m_strName;
							}
						}
					}
				}
			}
			else
			{
				NameNpc = "";
				Vector3 retPos = default;
				if (GetMousePos(ref retPos) && (bool)myuser)
				{
					retPos.x *= TargetWorldMapRect.width;
					retPos.y *= TargetWorldMapRect.height;
					retPos.x += TargetWorldMapRect.x;
					retPos.y += TargetWorldMapRect.y;
					Vector2 vector = new Vector2(retPos.x * 8192f, retPos.y * 8192f);
					cnEvent cnEvent2 = new cnEvent(9, 4);
					cnEvent2[0] = vector;
					cnEvent.SendEvent(cnEvent2);
					NameNpc = (string)cnEvent2[0];
					string text = (string)cnEvent2[1];
					if (iZoneIndex == 3 && (text.Contains(WorldDataContainer.GetLocalZoneName("The Future")) || text.Contains(WorldDataContainer.GetLocalZoneName("The Darklands"))))
					{
						NameNpc = "unknown";
					}
					text = text.ToUpper();
				}
			}
			if (bViewWayPoint)
			{
				Vector3 zero = Vector3.zero;
				zero.x = WayPointpt.x / 8192f;
				zero.y = WayPointpt.z / 8192f;
				Vector2 pt = new Vector2(WayPointpt.x, WayPointpt.z);
				eZoneIndex zoneIndex = GetZoneIndex(pt);
				if (zoneIndex == (eZoneIndex)iZoneIndex)
				{
					bool flag = false;
					if (zero.x < WorldMapRect.xMin)
					{
						zero.x = WorldMapRect.xMin;
						flag = true;
					}
					if (zero.y < WorldMapRect.yMin)
					{
						zero.y = WorldMapRect.yMin;
						flag = true;
					}
					if (zero.x > WorldMapRect.xMax)
					{
						zero.x = WorldMapRect.xMax;
						flag = true;
					}
					if (zero.y > WorldMapRect.yMax)
					{
						zero.y = WorldMapRect.yMax;
						flag = true;
					}
					Rect screenRect2 = rect;
					screenRect2.width = 16f;
					screenRect2.height = 16f;
					zero.x -= WorldMapRect.x;
					zero.y -= WorldMapRect.y;
					screenRect2.x += zero.x / WorldMapRect.width * rect.width - screenRect2.width / 2f;
					screenRect2.y += rect.height - zero.y / WorldMapRect.height * rect.height - screenRect2.height / 2f;
					if (flag)
					{
						float x = (screenRect2.x + screenRect2.width / 2f - (rect.x + rect.width / 2f)) / rect.width;
						float y = (screenRect2.y + screenRect2.height / 2f - (rect.y + rect.height / 2f)) / rect.height;
						float num8 = Mathf.Atan2(y, x) * 180f / 3.14f + 90f;
						Vector2 pivotPoint = new Vector2(screenRect2.x + 8f, screenRect2.y + 8f);
						GUIUtility.RotateAroundPivot(num8, pivotPoint);
						Graphics.DrawTexture(screenRect2, mapIcons[3]);
						float angle = 0f - num8;
						Vector2 pivotPoint2 = new Vector2(screenRect2.x + 8f, screenRect2.y + 8f);
						GUIUtility.RotateAroundPivot(angle, pivotPoint2);
					}
					else if (WayPointpt.y > myuser.transform.position.y + 5f)
					{
						Graphics.DrawTexture(screenRect2, mapIcons[28]);
					}
					else if (WayPointpt.y < myuser.transform.position.y - 5f)
					{
						Graphics.DrawTexture(screenRect2, mapIcons[29]);
					}
					else
					{
						Graphics.DrawTexture(screenRect2, mapIcons[2]);
					}
				}
			}
			if (myuser != null)
			{
				Vector3 zero2 = Vector3.zero;
				zero2.x = myuser.position.x / 8192f;
				zero2.y = myuser.position.z / 8192f;
				if (TargetWorldMapRect.Contains(zero2))
				{
					Rect screenRect3 = rect;
					screenRect3.width = 16f;
					screenRect3.height = 16f;
					zero2.x -= WorldMapRect.x;
					zero2.y -= WorldMapRect.y;
					screenRect3.x += zero2.x / WorldMapRect.width * rect.width - screenRect3.width / 2f;
					screenRect3.y += rect.height - zero2.y / WorldMapRect.height * rect.height - screenRect3.height / 2f;
					Vector3 eulerAngles = myuser.rotation.eulerAngles;
					float y2 = eulerAngles.y;
					Vector2 pivotPoint3 = new Vector2(screenRect3.x + 8f, screenRect3.y + 8f);
					GUIUtility.RotateAroundPivot(y2, pivotPoint3);
					Graphics.DrawTexture(screenRect3, mapIcons[0]);
					float angle2 = 0f - eulerAngles.y;
					Vector2 pivotPoint4 = new Vector2(screenRect3.x + 8f, screenRect3.y + 8f);
					GUIUtility.RotateAroundPivot(angle2, pivotPoint4);
				}
			}
			Graphics.DrawTexture(rect, LineMap);
			Rect screenRect4 = rect;
			screenRect4.width = rect.width;
			screenRect4.height = LineEffect[0].height;
			fDeltaTime += Time.deltaTime * 0.15f;
			if (fDeltaTime > 1f + screenRect4.height / rect.height)
			{
				fDeltaTime = 0f;
			}
			float num9 = fDeltaTime * rect.height - screenRect4.height;
			Rect sourceRect = new Rect(0f, 0f, 1f, 1f);
			if (num9 < 0f)
			{
				sourceRect.y -= num9 / screenRect4.height;
				sourceRect.height += num9 / screenRect4.height;
				screenRect4.height += num9;
				num9 = 0f;
			}
			if (num9 > rect.height - screenRect4.height)
			{
				float num10 = rect.height - num9;
				sourceRect.height = num10 / screenRect4.height;
				screenRect4.height = num10;
			}
			screenRect4.y += num9;
			Graphics.DrawTexture(screenRect4, LineEffect[0], sourceRect, 0, 0, 0, 0);
			screenRect4 = rect;
			screenRect4.width = rect.width;
			screenRect4.height = LineEffect[1].height;
			fDeltaTime2 += Time.deltaTime * 0.5f;
			if (fDeltaTime2 > 1f)
			{
				fDeltaTime2 = 0f;
			}
			num9 = Mathf.Min(rect.height - screenRect4.height, fDeltaTime2 * rect.height);
			screenRect4.y += num9;
			Graphics.DrawTexture(screenRect4, LineEffect[1]);
		}
		GUI.DrawTexture(FrameRect, FrameTex);
		if (GUI.RepeatButton(dnButton, "", GUI.skin.GetStyle("dn_arrow")))
		{
			bPlaySnd = true;
			TargetWorldMapRect.y -= fZoomRangeY[(int)ZoomStep] / 8192f * 1024f * Time.deltaTime;
			if (TargetWorldMapRect.y <= 0f)
			{
				TargetWorldMapRect.y = 0f;
			}
			if (iZoneIndex == 0)
			{
				if (TargetWorldMapRect.y < FutureZoneRect.y / 8192f)
				{
					TargetWorldMapRect.y = FutureZoneRect.y / 8192f;
				}
			}
			else if (iZoneIndex == 1 && TargetWorldMapRect.y < DarkZoneRect.y / 8192f)
			{
				TargetWorldMapRect.y = DarkZoneRect.y / 8192f;
			}
		}
		if (GUI.RepeatButton(upButton, "", GUI.skin.GetStyle("up_arrow")))
		{
			bPlaySnd = true;
			TargetWorldMapRect.y += fZoomRangeY[(int)ZoomStep] / 8192f * 1024f * Time.deltaTime;
			if (TargetWorldMapRect.y + TargetWorldMapRect.height > 1f)
			{
				TargetWorldMapRect.y = 1f - TargetWorldMapRect.height;
			}
			if (iZoneIndex == 0)
			{
				if (TargetWorldMapRect.y + fZoomRangeY[(int)ZoomStep] > FutureZoneRect.yMax / 8192f)
				{
					TargetWorldMapRect.y = FutureZoneRect.yMax / 8192f - fZoomRangeY[(int)ZoomStep];
				}
			}
			else if (iZoneIndex == 1 && TargetWorldMapRect.y + fZoomRangeY[(int)ZoomStep] > DarkZoneRect.yMax / 8192f)
			{
				TargetWorldMapRect.y = DarkZoneRect.yMax / 8192f - fZoomRangeY[(int)ZoomStep];
			}
		}
		if (GUI.RepeatButton(ltButton, "", GUI.skin.GetStyle("left_arrow")))
		{
			bPlaySnd = true;
			TargetWorldMapRect.x -= fZoomRangeX[(int)ZoomStep] / 8192f * 1024f * Time.deltaTime;
			if (TargetWorldMapRect.x <= 0f)
			{
				TargetWorldMapRect.x = 0f;
			}
			if (iZoneIndex == 0)
			{
				if (TargetWorldMapRect.x < FutureZoneRect.x / 8192f)
				{
					TargetWorldMapRect.x = FutureZoneRect.x / 8192f;
				}
			}
			else if (iZoneIndex == 1 && TargetWorldMapRect.x < DarkZoneRect.x / 8192f)
			{
				TargetWorldMapRect.x = DarkZoneRect.x / 8192f;
			}
		}
		if (GUI.RepeatButton(rtButton, "", GUI.skin.GetStyle("right_arrow")))
		{
			bPlaySnd = true;
			TargetWorldMapRect.x += fZoomRangeX[(int)ZoomStep] / 8192f * 1024f * Time.deltaTime;
			if (TargetWorldMapRect.x + TargetWorldMapRect.width > 1f)
			{
				TargetWorldMapRect.x = 1f - TargetWorldMapRect.width;
			}
			if (iZoneIndex == 0)
			{
				if (TargetWorldMapRect.x + fZoomRangeX[(int)ZoomStep] > FutureZoneRect.xMax / 8192f)
				{
					TargetWorldMapRect.x = FutureZoneRect.xMax / 8192f - fZoomRangeX[(int)ZoomStep];
				}
			}
			else if (iZoneIndex == 1 && TargetWorldMapRect.x + fZoomRangeX[(int)ZoomStep] > DarkZoneRect.xMax / 8192f)
			{
				TargetWorldMapRect.x = DarkZoneRect.xMax / 8192f - fZoomRangeX[(int)ZoomStep];
			}
		}
		if (iZoneIndex == 3)
		{
			GUI.Label(ZoomBar, "", GUI.skin.GetStyle("zoom_bar"));
			bool flag2 = GUI.enabled;
			if (ZoomStep == eZoomMode.Type4)
			{
				GUI.enabled = false;
			}
			if (GUI.Button(ZoomOut, "", GUI.skin.GetStyle("zoom_out")))
			{
				SoundUtil.ButtonSound();
				Vector3 retPos2 = new Vector3(0.5f, 0.5f, 0f);
				FuncZoomOut(retPos2);
			}
			for (int j = 0; j < 3; j++)
			{
				if (j == (int)ZoomStep)
				{
					GUI.Label(ZoomButton[j], "", GUI.skin.GetStyle("zoom_select"));
				}
				else if (GUI.Button(ZoomButton[j], "", GUI.skin.GetStyle("zoom_but")))
				{
					SoundUtil.ButtonSound();
					if (iZoneIndex == 3)
					{
						Vector3 centerPos = GetCenterPos();
						ZoomStep = (eZoomMode)j;
						SetZoomRect(centerPos);
					}
				}
			}
			if (GUI.Button(ZoomIn, "", GUI.skin.GetStyle("zoom_in")))
			{
				SoundUtil.ButtonSound();
				Vector3 retPos3 = new Vector3(0.5f, 0.5f, 0f);
				FuncZoomIn(retPos3);
			}
			GUI.enabled = flag2;
		}
		if (ZoomStep == eZoomMode.Type4)
		{
			if (GUI.Button(world_map_butRect, TextManager.GetStr("WORLD VIEW"), GUI.skin.GetStyle("view_but")) && iZoneIndex != 2)
			{
				SoundUtil.ButtonSound();
				if (iZoneIndex == 3)
				{
					ZoomStep = eZoomMode.Type1;
				}
				else
				{
					ZoomStep = eZoomMode.Type3;
				}
				Vector3 zero3 = Vector3.zero;
				if (myuser != null)
				{
					zero3.x = myuser.transform.position.x / 8192f;
					zero3.y = myuser.transform.position.z / 8192f;
				}
				SetZoomRect(zero3);
			}
			GUI.Label(local_butRect, TextManager.GetStr("MY VIEW"), GUI.skin.GetStyle("view_off"));
		}
		else
		{
			if (GUI.Button(local_butRect, TextManager.GetStr("MY VIEW"), GUI.skin.GetStyle("view_but")))
			{
				SoundUtil.ButtonSound();
				ZoomStep = eZoomMode.Type4;
				Vector3 zero4 = Vector3.zero;
				if (myuser != null)
				{
					zero4.x = myuser.transform.position.x / 8192f;
					zero4.y = myuser.transform.position.z / 8192f;
				}
				SetZoomRect(zero4);
			}
			GUI.Label(world_map_butRect, TextManager.GetStr("WORLD VIEW"), GUI.skin.GetStyle("view_off"));
		}
		Rect position2 = new Rect(55f, 616f, 110f, 20f);
		GUI.Label(position2, TextManager.GetStr("current location") + ":", GUI.skin.GetStyle("sfont"));
		Rect position3 = new Rect(170f, 616f, 270f, 20f);
		GUI.Label(position3, localmap_name, GUI.skin.GetStyle("gray"));
		GUI.EndGroup();
		if (NameNpc.Length > 0)
		{
			Rect position4 = new Rect(MousePosition.x, (float)Screen.height - MousePosition.y, 200f, 20f);
			GUI.Label(position4, NameNpc, GUI.skin.GetStyle("window"));
		}
	}
}

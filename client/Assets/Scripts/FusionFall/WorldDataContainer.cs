using System.Collections.Generic;
using UnityEngine;

public class WorldDataContainer : MonoBehaviour
{
	public enum FuncType
	{
		ClientNpcData,
		ClientNpcPos,
		ClientNpcDongName,
		GetDongName,
		GetPtDongName,
		GetWarpDongName,
		ResetMusic,
		PlayLobbyMusic,
		SetAvatar,
		GetPtDong,
		Max
	}

	public delegate void ManagerFunc(cnEvent myevent);

	public MusicController musicController;

	public MiniMapNpc MiniMapNpcData;

	public WorldNameScript WorldNameData;

	public Dictionary<string, string> localZoneName = new Dictionary<string, string>();

	private static WorldDataContainer ms_worldDataContainer;

	public float fTimeInterval = 1f;

	public static string OwnName = "WorldDataManager";

	private DongNameData pCurDong;

	private float fSearchTime;

	private bool bLobbyMusic;

	private bool bSkip;

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[10];

	private Transform myuser;

	public void LoadAssets()
	{
		if (WorldNameData == null)
		{
			WorldNameData = (WorldNameScript)AssetLoader.Load("worldname" + localized.attachStr[(int)localized.local] + ".asset", typeof(WorldNameScript));
			if (localized.local != eLocal.US)
			{
				MakeLocalZoneName();
			}
		}
		if (MiniMapNpcData == null)
		{
			MiniMapNpcData = (MiniMapNpc)AssetLoader.Load("clientnpc" + localized.attachStr[(int)localized.local] + ".asset", typeof(MiniMapNpc));
		}
	}

	public void MakeLocalZoneName()
	{
		WorldNameScript worldNameScript = (WorldNameScript)AssetLoader.Load("worldname.asset", typeof(WorldNameScript));
		for (int i = 0; i < worldNameScript.m_pWorldNameData.Length; i++)
		{
			if (!localZoneName.ContainsKey(worldNameScript.m_pWorldNameData[i].ZoneName))
			{
				localZoneName.Add(worldNameScript.m_pWorldNameData[i].ZoneName, WorldNameData.m_pWorldNameData[i].ZoneName);
			}
		}
	}

	private void Awake()
	{
		ms_worldDataContainer = this;
		transform.name = OwnName;
		arrayCallFunc[0] = ReceiveClientNpcData;
		arrayCallFunc[3] = ReceiveDongName;
		arrayCallFunc[1] = ReceiveClientNpcPos;
		arrayCallFunc[2] = ReceiveClientNpcDongName;
		arrayCallFunc[4] = ReceivePtDongName;
		arrayCallFunc[5] = ReceiveWarpDongName;
		arrayCallFunc[6] = ReceiveResetMusic;
		arrayCallFunc[7] = ReceiveLobbyMusic;
		arrayCallFunc[8] = ReceiveSetAvatar;
		arrayCallFunc[9] = ReceivePtDong;
	}

	private void ReceiveResetMusic(cnEvent myevent)
	{
		if ((bool)musicController)
		{
			musicController.ResetAmbientSound();
		}
		bLobbyMusic = false;
	}

	private void ReceiveLobbyMusic(cnEvent myevent)
	{
		if ((bool)this.musicController)
		{
			MusicController musicController = this.musicController;
			Vector2 point = new Vector2(1f, 1f);
			musicController.LoadSoundByCoordinate(point, bInstanceFlag: false);
		}
		bLobbyMusic = true;
	}

	private void ReceiveClientNpcPos(cnEvent myevent)
	{
		int num = (int)myevent[0];
		for (int i = 0; i < MiniMapNpcData.m_pElements.Length; i++)
		{
			if (num == MiniMapNpcData.m_pElements[i].m_iType)
			{
				myevent[0] = MiniMapNpcData.m_pElements[i].kPos;
				return;
			}
		}
		myevent[0] = Vector3.zero;
	}

	public static Vector3 GetClientNpcPos(int iType)
	{
		for (int i = 0; i < ms_worldDataContainer.MiniMapNpcData.m_pElements.Length; i++)
		{
			if (iType == ms_worldDataContainer.MiniMapNpcData.m_pElements[i].m_iType)
			{
				return ms_worldDataContainer.MiniMapNpcData.m_pElements[i].kPos;
			}
		}
		return Vector3.zero;
	}

	public static void SkipUpdate(bool bskip)
	{
		ms_worldDataContainer.bSkip = bskip;
	}

	private void ReceiveClientNpcDongName(cnEvent myevent)
	{
		int num = (int)myevent[0];
		for (int i = 0; i < MiniMapNpcData.m_pElements.Length; i++)
		{
			if (num != MiniMapNpcData.m_pElements[i].m_iType)
			{
				continue;
			}
			Vector2 point = new Vector2
			{
				x = MiniMapNpcData.m_pElements[i].kPos.x,
				y = MiniMapNpcData.m_pElements[i].kPos.z
			};
			for (int j = 0; j < WorldNameData.m_pWorldNameData.Length; j++)
			{
				if (WorldNameData.m_pWorldNameData[j].Area.Contains(point))
				{
					myevent[0] = WorldNameData.m_pWorldNameData[j].DongName;
					myevent[1] = WorldNameData.m_pWorldNameData[j].ZoneName;
					return;
				}
			}
			myevent[0] = "unknown";
			myevent[1] = "unknown";
			return;
		}
		myevent[0] = "unknown";
		myevent[1] = "unknown";
	}

	private void ReceivePtDongName(cnEvent myevent)
	{
		Vector2 point = (Vector2)myevent[0];
		for (int i = 0; i < WorldNameData.m_pWorldNameData.Length; i++)
		{
			if (WorldNameData.m_pWorldNameData[i].Area.Contains(point))
			{
				myevent[0] = WorldNameData.m_pWorldNameData[i].DongName;
				myevent[1] = WorldNameData.m_pWorldNameData[i].ZoneName;
				return;
			}
		}
		myevent[0] = "unknown";
		myevent[1] = "unknown";
	}

	private void ReceivePtDong(cnEvent myevent)
	{
		Vector2 point = (Vector2)myevent[0];
		for (int i = 0; i < WorldNameData.m_pWorldNameData.Length; i++)
		{
			if (WorldNameData.m_pWorldNameData[i].Area.Contains(point))
			{
				myevent[0] = WorldNameData.m_pWorldNameData[i];
				return;
			}
		}
		myevent[0] = null;
	}

	private void ReceiveWarpDongName(cnEvent myevent)
	{
		Vector2 vector = (Vector2)myevent[0];
		for (int i = 0; i < WorldNameData.m_pWorldNameData.Length; i++)
		{
			if ((int)(WorldNameData.m_pWorldNameData[i].Area.xMin / 512f) == (int)vector.x && (int)(WorldNameData.m_pWorldNameData[i].Area.yMin / 512f) == (int)vector.y)
			{
				myevent[0] = WorldNameData.m_pWorldNameData[i].DongName;
				myevent[1] = WorldNameData.m_pWorldNameData[i].ZoneName;
				return;
			}
		}
		myevent[0] = "unknown";
		myevent[1] = "unknown";
	}

	private void ReceiveClientNpcData(cnEvent myevent)
	{
		myevent[0] = MiniMapNpcData;
	}

	public static string GetDongName()
	{
		if (ms_worldDataContainer.pCurDong != null)
		{
			return ms_worldDataContainer.pCurDong.DongName;
		}
		return "unknown";
	}

	public static string GetZoneName()
	{
		if (ms_worldDataContainer.pCurDong != null)
		{
			return ms_worldDataContainer.pCurDong.ZoneName;
		}
		return "unknown";
	}

	public static string GetLocalZoneName(string zoneName)
	{
		if (localized.local == eLocal.US)
		{
			return zoneName;
		}
		if (ms_worldDataContainer.localZoneName.ContainsKey(zoneName))
		{
			string text = ms_worldDataContainer.localZoneName[zoneName];
			if (text == null || text == "")
			{
				return zoneName;
			}
			return text;
		}
		return zoneName;
	}

	private void ReceiveDongName(cnEvent myevent)
	{
		if (pCurDong != null)
		{
			myevent[0] = pCurDong.DongName;
			myevent[1] = pCurDong.ZoneName;
		}
		else
		{
			myevent[0] = "unknown";
			myevent[1] = "unknown";
		}
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.FuncNumber](myevent);
	}

	private void Start()
	{
		fSearchTime = Time.time;
	}

	public void ReceiveSetAvatar(cnEvent mevent)
	{
		myuser = (Transform)mevent[0];
	}

	private void Update()
	{
		if (!(Time.time - fSearchTime > fTimeInterval) || bSkip)
		{
			return;
		}
		fSearchTime = Time.time;
		if ((bool)myuser)
		{
			if (!GameFrame.IsReadyForPlay())
			{
				if ((bool)this.musicController)
				{
					MusicController musicController = this.musicController;
					Vector2 point = new Vector2(1f, 1f);
					musicController.LoadSoundByCoordinate(point, bInstanceFlag: false);
				}
				return;
			}
			Vector2 zero = Vector2.zero;
			zero.x = myuser.position.x;
			zero.y = myuser.position.z;
			if ((bool)this.musicController)
			{
				cnOwnAvatarStatus cnOwnAvatarStatus2 = myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
				this.musicController.LoadSoundByCoordinate(zero, cnOwnAvatarStatus2.bInsMap);
			}
			if (pCurDong != null)
			{
				if (pCurDong.Area.Contains(zero))
				{
					return;
				}
				for (int i = 0; i < WorldNameData.m_pWorldNameData.Length; i++)
				{
					if (WorldNameData.m_pWorldNameData[i].Area.Contains(zero))
					{
						pCurDong = WorldNameData.m_pWorldNameData[i];
						cnEvent cnEvent2 = new cnEvent(2, 4, 6);
						cnEvent2[0] = 5;
						cnEvent2[1] = pCurDong.DongName;
						cnEvent2[2] = pCurDong.ZoneName;
						cnEvent.SendEvent(cnEvent2);
						break;
					}
				}
				return;
			}
			for (int j = 0; j < WorldNameData.m_pWorldNameData.Length; j++)
			{
				if (WorldNameData.m_pWorldNameData[j].Area.Contains(zero))
				{
					pCurDong = WorldNameData.m_pWorldNameData[j];
					cnEvent cnEvent3 = new cnEvent(2, 4, 6);
					cnEvent3[0] = 5;
					cnEvent3[1] = pCurDong.DongName;
					cnEvent3[2] = pCurDong.ZoneName;
					cnEvent.SendEvent(cnEvent3);
					break;
				}
			}
		}
		else if (bLobbyMusic && (bool)this.musicController)
		{
			MusicController musicController2 = this.musicController;
			Vector2 point2 = new Vector2(1f, 1f);
			musicController2.LoadSoundByCoordinate(point2, bInstanceFlag: false);
		}
	}
}

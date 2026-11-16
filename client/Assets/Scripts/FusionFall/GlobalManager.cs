using UnityEngine;

public class GlobalManager : MonoBehaviour
{
	public enum FuncType
	{
		GetManager,
		LoadAssets,
		SetSkinFont,
		Max
	}

	public delegate void ManagerCallFunc(cnEvent myevent);

	public GameObject TableManager;

	public GameObject NpcManager;

	public GameObject UserManager;

	public GameObject BusManager;

	public GameObject ShinyManager;

	public GameObject BulletManager;

	public GameObject NetworkManager;

	public GameObject MainFrame;

	public GameObject WorldDataManager;

	public GameObject SystemMessageManager;

	public GameObject DongLoaderManager;

	public GameObject AssetLoaderManager;

	public GameObject MusicManager;

	public GameObject SwordTrailManager;

	public GameObject InvManager;

	public GameObject MissionManager;

	public GameObject GroupManager;

	public GameObject BuddyManager;

	public GameObject EmailManager;

	public GameObject FontLocalManager;

	private cnBusContainer busContainer;

	private UserContainer userContainer;

	private cnNetworkManager networkmanager;

	public int iStartGameMode = 1;

	private GameObject[] GameManagers = new GameObject[17];

	public static string OwnName = "GlobalManager";

	private ManagerCallFunc[] arrayCallFunc = new ManagerCallFunc[17];

	public static int iWebLogin;

	private static GlobalManager ms_GlobalManager;

	private void Awake()
	{
		ms_GlobalManager = this;
		transform.name = OwnName;
		GameObject gameObject = GameObject.Find(AssetLoaderManager.name);
		if (gameObject == null)
		{
			gameObject = Object.Instantiate((Object)AssetLoaderManager) as GameObject;
			gameObject.name = AssetLoaderManager.name;
		}
		gameObject = GameObject.Find(DongLoaderManager.name);
		if (gameObject == null)
		{
			gameObject = Object.Instantiate((Object)DongLoaderManager) as GameObject;
			gameObject.name = DongLoaderManager.name;
		}
		gameObject = GameObject.Find(TableContainer.OwnName);
		if (gameObject == null)
		{
			gameObject = Object.Instantiate((Object)TableManager) as GameObject;
		}
		TableContainer tableContainer = gameObject.GetComponent(typeof(TableContainer)) as TableContainer;
		arrayCallFunc[1] = tableContainer.ReceiveEvent;
		GameManagers[1] = gameObject;
		gameObject = GameObject.Find(cnNetworkManager.OwnName);
		if (gameObject == null)
		{
			gameObject = Object.Instantiate((Object)NetworkManager) as GameObject;
		}
		networkmanager = gameObject.GetComponent(typeof(cnNetworkManager)) as cnNetworkManager;
		arrayCallFunc[3] = networkmanager.ReceiveEvent;
		GameManagers[3] = gameObject;
		gameObject = GameObject.Find(WorldDataContainer.OwnName);
		if (gameObject == null)
		{
			gameObject = Object.Instantiate((Object)WorldDataManager) as GameObject;
		}
		WorldDataContainer worldDataContainer = gameObject.GetComponent(typeof(WorldDataContainer)) as WorldDataContainer;
		arrayCallFunc[9] = worldDataContainer.ReceiveEvent;
		GameManagers[9] = gameObject;
		gameObject = GameObject.Find(MusicManager.name);
		if (gameObject == null)
		{
			gameObject = Object.Instantiate((Object)MusicManager) as GameObject;
		}
		worldDataContainer.musicController = gameObject.GetComponent(typeof(MusicController)) as MusicController;
		gameObject = GameObject.Find(SwordTrailManager.name);
		if (gameObject == null)
		{
			gameObject = Object.Instantiate((Object)SwordTrailManager) as GameObject;
		}
		gameObject = GameObject.Find(NpcContainer.OwnName);
		if (gameObject == null)
		{
			gameObject = Object.Instantiate((Object)NpcManager) as GameObject;
		}
		NpcContainer npcContainer = gameObject.GetComponent(typeof(NpcContainer)) as NpcContainer;
		arrayCallFunc[4] = npcContainer.ReceiveEvent;
		GameManagers[4] = gameObject;
		gameObject = GameObject.Find(UserContainer.OwnName);
		if (gameObject == null)
		{
			gameObject = Object.Instantiate((Object)UserManager) as GameObject;
		}
		userContainer = gameObject.GetComponent(typeof(UserContainer)) as UserContainer;
		arrayCallFunc[5] = userContainer.ReceiveEvent;
		GameManagers[5] = gameObject;
		gameObject = GameObject.Find(cnBusContainer.OwnName);
		if (gameObject == null)
		{
			gameObject = Object.Instantiate((Object)BusManager) as GameObject;
		}
		busContainer = gameObject.GetComponent(typeof(cnBusContainer)) as cnBusContainer;
		arrayCallFunc[6] = busContainer.ReceiveEvent;
		GameManagers[6] = gameObject;
		gameObject = GameObject.Find(cnShinyContainer.OwnName);
		if (gameObject == null)
		{
			gameObject = Object.Instantiate((Object)ShinyManager) as GameObject;
		}
		cnShinyContainer cnShinyContainer2 = gameObject.GetComponent(typeof(cnShinyContainer)) as cnShinyContainer;
		arrayCallFunc[7] = cnShinyContainer2.ReceiveEvent;
		GameManagers[7] = gameObject;
		gameObject = GameObject.Find(BulletContainer.OwnName);
		if (gameObject == null)
		{
			gameObject = Object.Instantiate((Object)BulletManager) as GameObject;
		}
		BulletContainer bulletContainer = gameObject.GetComponent(typeof(BulletContainer)) as BulletContainer;
		arrayCallFunc[8] = bulletContainer.ReceiveEvent;
		GameManagers[8] = gameObject;
		gameObject = GameObject.Find(cnSystemMessageManager.OwnName);
		if (gameObject == null)
		{
			gameObject = Object.Instantiate((Object)SystemMessageManager) as GameObject;
		}
		cnSystemMessageManager cnSystemMessageManager2 = gameObject.GetComponent(typeof(cnSystemMessageManager)) as cnSystemMessageManager;
		arrayCallFunc[10] = cnSystemMessageManager2.ReceiveEvent;
		GameManagers[10] = gameObject;
		gameObject = GameObject.Find(cnGroupManager.OwnName);
		if (gameObject == null)
		{
			gameObject = Object.Instantiate((Object)GroupManager) as GameObject;
		}
		cnGroupManager cnGroupManager2 = gameObject.GetComponent(typeof(cnGroupManager)) as cnGroupManager;
		arrayCallFunc[13] = cnGroupManager2.ReceiveEvent;
		GameManagers[13] = gameObject;
		gameObject = GameObject.Find(cnBuddySystemManager.OwnName);
		if (gameObject == null)
		{
			gameObject = Object.Instantiate((Object)BuddyManager) as GameObject;
		}
		cnBuddySystemManager cnBuddySystemManager2 = gameObject.GetComponent(typeof(cnBuddySystemManager)) as cnBuddySystemManager;
		arrayCallFunc[14] = cnBuddySystemManager2.ReceiveEvent;
		GameManagers[14] = gameObject;
		gameObject = GameObject.Find(InventoryManagerScript.OwnName);
		if (gameObject == null)
		{
			gameObject = Object.Instantiate((Object)InvManager) as GameObject;
		}
		InventoryManagerScript inventoryManagerScript = gameObject.GetComponent(typeof(InventoryManagerScript)) as InventoryManagerScript;
		arrayCallFunc[11] = inventoryManagerScript.ReceiveEvent;
		GameManagers[11] = gameObject;
		gameObject = GameObject.Find(cnMissionManager.OwnName);
		if (gameObject == null && MissionManager != null)
		{
			gameObject = Object.Instantiate((Object)MissionManager) as GameObject;
		}
		cnMissionManager cnMissionManager2 = gameObject.GetComponent(typeof(cnMissionManager)) as cnMissionManager;
		arrayCallFunc[12] = cnMissionManager2.ReceiveEvent;
		GameManagers[12] = gameObject;
		gameObject = GameObject.Find(SkinFont.OwnName);
		if (gameObject == null)
		{
			gameObject = Object.Instantiate((Object)FontLocalManager) as GameObject;
		}
		GameManagers[16] = gameObject;
		gameObject = GameObject.Find(GameFrame.OwnName);
		if (gameObject == null)
		{
			gameObject = Object.Instantiate((Object)MainFrame) as GameObject;
		}
		GameFrame gameFrame = gameObject.GetComponent(typeof(GameFrame)) as GameFrame;
		arrayCallFunc[2] = gameFrame.ReceiveEvent;
		GameManagers[2] = gameObject;
		gameObject = GameObject.Find(cnEmailSystemManager.OwnName);
		if (gameObject == null)
		{
			gameObject = Object.Instantiate((Object)EmailManager) as GameObject;
		}
		cnEmailSystemManager cnEmailSystemManager2 = gameObject.GetComponent(typeof(cnEmailSystemManager)) as cnEmailSystemManager;
		arrayCallFunc[15] = cnEmailSystemManager2.ReceiveEvent;
		GameManagers[15] = gameObject;
		cnOption.RegisterDesktopResolution();
		cnOption.Load();
		cnEvent cnEvent2 = new cnEvent(2, 0);
		cnEvent2[0] = iStartGameMode;
		ReceiveEvent(cnEvent2);
		GameCondition.InitCoolTime();
	}

	public static GameObject GetManager(int iNum)
	{
		return ms_GlobalManager.GameManagers[iNum];
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		if (myevent.iManager == 18)
		{
			switch (myevent.FuncNumber)
			{
			case 0:
				myevent[0] = GameManagers[(int)myevent[0]];
				break;
			case 1:
				GameManagers[1].SendMessage("LoadAssets");
				GameManagers[8].SendMessage("LoadAssets");
				GameManagers[4].SendMessage("LoadAssets");
				GameManagers[5].SendMessage("LoadAssets");
				GameManagers[9].SendMessage("LoadAssets");
				GameManagers[12].SendMessage("LoadAssets");
				GameManagers[10].SendMessage("LoadAssets");
				break;
			case 2:
				GameManagers[16].SendMessage("SetSkinFont");
				break;
			}
		}
		else
		{
			arrayCallFunc[myevent.iManager](myevent);
		}
	}

	private void SetTEGid(string tegid)
	{
		Debug.Log("SetTEGid " + tegid);
		iWebLogin = 1;
		GameFrame gameFrame = GameManagers[2].GetComponent(typeof(GameFrame)) as GameFrame;
		if (!gameFrame)
		{
			return;
		}
		GameObject gameObject = gameFrame.GetGameObject(1);
		if ((bool)gameObject)
		{
			CnLoginMode cnLoginMode = gameObject.GetComponent(typeof(CnLoginMode)) as CnLoginMode;
			if ((bool)cnLoginMode)
			{
				cnLoginMode.SetTEGid(tegid);
			}
		}
	}

	private void SetAuthid(string authID)
	{
		Debug.Log("SetAuthid " + authID);
		iWebLogin++;
		GameFrame gameFrame = GameManagers[2].GetComponent(typeof(GameFrame)) as GameFrame;
		if (!gameFrame)
		{
			return;
		}
		GameObject gameObject = gameFrame.GetGameObject(1);
		if ((bool)gameObject)
		{
			CnLoginMode cnLoginMode = gameObject.GetComponent(typeof(CnLoginMode)) as CnLoginMode;
			if ((bool)cnLoginMode)
			{
				cnLoginMode.SetAuthid(authID);
			}
		}
	}

	private void NotCookie(int param)
	{
		iWebLogin = 3;
		GameFrame gameFrame = GameManagers[2].GetComponent(typeof(GameFrame)) as GameFrame;
		if (!gameFrame)
		{
			return;
		}
		GameObject gameObject = gameFrame.GetGameObject(1);
		if ((bool)gameObject)
		{
			CnLoginMode cnLoginMode = gameObject.GetComponent(typeof(CnLoginMode)) as CnLoginMode;
			if ((bool)cnLoginMode)
			{
				cnLoginMode.NotCookie(param);
			}
		}
	}

	private void DoAuth(int param)
	{
		iWebLogin += 4;
		GameFrame gameFrame = GameManagers[2].GetComponent(typeof(GameFrame)) as GameFrame;
		if (!gameFrame)
		{
			return;
		}
		GameObject gameObject = gameFrame.GetGameObject(1);
		if ((bool)gameObject)
		{
			CnLoginMode cnLoginMode = gameObject.GetComponent(typeof(CnLoginMode)) as CnLoginMode;
			if ((bool)cnLoginMode)
			{
				cnLoginMode.DoAuth(param);
			}
		}
	}

	private void OnFocus(int param)
	{
		cnSystemMessageManager.SetFocusOUt(focus: false);
	}

	private void OnBlur(int param)
	{
		cnSystemMessageManager.SetFocusOUt(focus: true);
	}
}

using System.Collections;
using UnityEngine;

public class CnGuiServerSelection : MonoBehaviour
{
	public struct stServerInfo
	{
		public int iStatus;

		public int[] iShardStatus;
	}

	public Texture bgTexture;

	private Rect fullWindowPos;

	public GUISkin skinCurSkin;

	public Vector2 scrollpos;

	public int iScrollViewHeight;

	private CnServerSelectionMode serverSelectionMode;

	private int iSERVER_NUM;

	private Rect rectButtonPos;

	public ArrayList arrServerList;

	public int iServerSelected;

	public int iShardSelected;

	private bool[] bButtonPressed;

	public CnGuiServerSelection()
	{
		ref Vector2 reference = ref scrollpos;
		reference = new Vector2(0f, 0f);
		scrollpos = scrollpos;
		iSERVER_NUM = 1;
		ref Rect reference2 = ref rectButtonPos;
		reference2 = new Rect(37f, 57f, 272f, 17f);
		rectButtonPos = rectButtonPos;
		arrServerList = new ArrayList();
		base._002Ector();
	}

	private void Awake()
	{
		ref Rect reference = ref fullWindowPos;
		reference = new Rect(0f, 0f, Screen.width, Screen.height);
		bButtonPressed = new bool[iSERVER_NUM + 1];
		for (int i = 0; i < iSERVER_NUM + 1; i++)
		{
			stServerInfo stServerInfo2 = new stServerInfo
			{
				iStatus = 1,
				iShardStatus = new int[26]
			};
			for (int j = 0; (long)j < 26L; j++)
			{
				stServerInfo2.iShardStatus[j] = 0;
			}
			arrServerList.Add(stServerInfo2);
			bButtonPressed[i] = false;
		}
		iScrollViewHeight += iSERVER_NUM * 402;
		serverSelectionMode = GetComponent(typeof(CnServerSelectionMode)) as CnServerSelectionMode;
	}

	private void Update()
	{
	}

	private void OnGUI()
	{
		GUI.depth = 10;
		GUI.skin = skinCurSkin;
		GUI.DrawTexture(fullWindowPos, bgTexture, ScaleMode.ScaleToFit);
		DoShardSelectWindow();
		Rect position = new Rect(Screen.width / 2 + 160, Screen.height / 2 + 180, 200f, 27f);
		if (GUI.Button(position, "My Account"))
		{
			OnMyAccount();
		}
		Rect position2 = new Rect(Screen.width / 2 + 160, Screen.height / 2 + 212, 200f, 27f);
		if (GUI.Button(position2, "Homepage"))
		{
			OnHomepage();
		}
		Rect position3 = new Rect(Screen.width / 2 + 198, Screen.height / 2 + 244, 125f, 27f);
		if (GUI.Button(position3, "Quit", "RedButton"))
		{
			OnQuit();
		}
	}

	private void DoShardSelectWindow()
	{
		Rect position = new Rect(Screen.width / 2 + 73, Screen.height / 2 - 160, 375f, 330f);
		GUI.BeginGroup(position, "", "SSbox");
		Rect position2 = new Rect(45f, 15f, 120f, 26f);
		GUI.Label(position2, "Server / Channel");
		Rect position3 = new Rect(275f, 15f, 50f, 26f);
		GUI.Label(position3, "Status");
		Rect position4 = new Rect(37f, 46f, 295f, 235f);
		GUI.Label(position4, "", "SSBoxInside");
		Rect position5 = new Rect(37f, 50f, 293f, 227f);
		Vector2 scrollPosition = scrollpos;
		Rect viewRect = new Rect(37f, 50f, 272f, iScrollViewHeight);
		scrollpos = GUI.BeginScrollView(position5, scrollPosition, viewRect);
		Rect position6 = rectButtonPos;
		for (int i = 1; i < iSERVER_NUM + 1; i++)
		{
			stServerInfo stServerInfo2 = (stServerInfo)arrServerList[i];
			bButtonPressed[i] = GUI.Toggle(position6, bButtonPressed[i], "", "SSButtonServer");
			GUI.color = Color.white;
			if (bButtonPressed[i])
			{
				Rect position7 = new Rect(63f, position6.y, 175f, 18f);
				GUI.Label(position7, "- Server " + i + " ----------------", "Font16");
			}
			else
			{
				Rect position8 = new Rect(63f, position6.y, 175f, 18f);
				GUI.Label(position8, "+ Server " + i + " ----------------", "Font16");
			}
			if (stServerInfo2.iStatus == 0)
			{
				GUI.color = Color.gray;
				Rect position9 = new Rect(232f, position6.y, 50f, 18f);
				GUI.Label(position9, "CLOSED", "Font16");
				GUI.color = Color.white;
			}
			else if (stServerInfo2.iStatus == 1)
			{
				GUI.color = Color.green;
				Rect position10 = new Rect(232f, position6.y, 50f, 18f);
				GUI.Label(position10, "EMPTY", "Font16");
				GUI.color = Color.white;
			}
			else if (stServerInfo2.iStatus == 2)
			{
				GUI.color = Color.yellow;
				Rect position11 = new Rect(232f, position6.y, 50f, 18f);
				GUI.Label(position11, "NORMAL", "Font16");
				GUI.color = Color.white;
			}
			else if (stServerInfo2.iStatus == 3)
			{
				GUI.color = Color.red;
				Rect position12 = new Rect(232f, position6.y, 50f, 18f);
				GUI.Label(position12, "BUSY", "Font16");
				GUI.color = Color.white;
			}
			if (bButtonPressed[i])
			{
				position6.y += 22f;
				for (int j = 1; (long)j < 26L; j++)
				{
					Rect position13 = new Rect(position6.x, position6.y, position6.width, 16f);
					if (GUI.Button(position13, "", "SSButtonServer"))
					{
						ServerSelected(i, j);
					}
					if (i == iServerSelected && j == iShardSelected)
					{
						Rect position14 = new Rect(position6.x, position6.y, position6.width, 16f);
						GUI.Label(position14, "", "SSButtonSelected");
					}
					GUI.color = Color.white;
					Rect position15 = new Rect(91f, position6.y, 112f, 18f);
					GUI.Label(position15, "- Channel " + j + "  -------", "Font14");
					if (stServerInfo2.iShardStatus[j] == 0)
					{
						GUI.color = Color.gray;
						Rect position16 = new Rect(205f, position6.y, 45f, 16f);
						GUI.Label(position16, "CLOSED", "Font14");
						GUI.color = Color.white;
					}
					else if (stServerInfo2.iShardStatus[j] == 1)
					{
						GUI.color = Color.green;
						Rect position17 = new Rect(205f, position6.y, 45f, 16f);
						GUI.Label(position17, "EMPTY", "Font14");
						GUI.color = Color.white;
					}
					else if (stServerInfo2.iShardStatus[j] == 2)
					{
						GUI.color = Color.yellow;
						Rect position18 = new Rect(205f, position6.y, 45f, 16f);
						GUI.Label(position18, "NORMAL", "Font14");
						GUI.color = Color.white;
					}
					else if (stServerInfo2.iShardStatus[j] == 3)
					{
						GUI.color = Color.red;
						Rect position19 = new Rect(205f, position6.y, 45f, 16f);
						GUI.Label(position19, "BUSY", "Font14");
						GUI.color = Color.white;
					}
					position6.y += 18f;
				}
			}
			else
			{
				position6.y += 10f;
			}
			position6.y += 20f;
		}
		GUI.EndScrollView();
		Rect position20 = new Rect(113f, 290f, 135f, 28f);
		if (GUI.Button(position20, "Connect"))
		{
			OnConnect();
		}
		GUI.EndGroup();
		iScrollViewHeight = (int)(position6.y - rectButtonPos.y);
	}

	private void ServerSelected(int iServer, int iShard)
	{
		iServerSelected = iServer;
		iShardSelected = iShard;
	}

	private void OnConnect()
	{
		if (iServerSelected == 0 || iShardSelected == 0)
		{
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 250, "", "", (string[])null);
		}
		else
		{
			serverSelectionMode.Login();
		}
	}

	private void OnMyAccount()
	{
		serverSelectionMode.MyAccount();
	}

	private void OnHomepage()
	{
		serverSelectionMode.Homepage();
	}

	private void OnQuit()
	{
		serverSelectionMode.Quit();
	}
}

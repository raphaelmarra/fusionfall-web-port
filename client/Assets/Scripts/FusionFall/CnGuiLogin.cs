using UnityEngine;

[ExecuteInEditMode]
public class CnGuiLogin : MonoBehaviour
{
	public GUISkin thisGUISkin;

	private Rect fullWindowPos;

	public Rect labelRect1;

	public Rect labelRect2;

	public Rect labelRect3;

	public Rect labelRect4;

	public Rect textRect1;

	public Rect textRect2;

	public Rect toggleRect;

	public Rect buttonRect;

	public Rect buttonRect2;

	public string textString1 = "";

	public string textString2 = " ";

	public Texture BlackTexture;

	private Rect mainWindowPos;

	private Rect subWindowPos;

	public Texture bgTexture;

	private Texture bgTexture2;

	public Texture2D bgWinTexture;

	public bool bToggleSave;

	public bool bButtonLogin;

	public bool bInit;

	public bool bLogInput;

	private int iServerSelected = 1;

	private int iServerLog = 1;

	private int iServerPortSelected;

	public CnLoginMode loginMode;

	public bool bWarpShard;

	private bool bShardSelect;

	private void Awake()
	{
	}

	private void Start()
	{
		cnOption.Load();
		if (Application.platform == RuntimePlatform.WindowsWebPlayer || Application.platform == RuntimePlatform.OSXWebPlayer)
		{
			iServerSelected = 0;
		}
		bInit = false;
		bButtonLogin = false;
		loginMode = gameObject.GetComponent(typeof(CnLoginMode)) as CnLoginMode;
		int num = PlayerPrefs.GetInt("IDSaved", 0);
		if (num == 1)
		{
			bToggleSave = true;
			textString1 = PlayerPrefs.GetString("UserID", "");
		}
	}

	private void Update()
	{
		if (!Input.GetKeyDown(KeyCode.BackQuote))
		{
			return;
		}
		bShardSelect = !bShardSelect;
		if (bShardSelect)
		{
			CnLoginMode cnLoginMode = gameObject.GetComponent(typeof(CnLoginMode)) as CnLoginMode;
			if ((bool)cnLoginMode)
			{
				cnLoginMode.SelectLogServer(iServerLog);
			}
		}
	}

	private void OnGUI()
	{
		Rect position = new Rect(0f, 0f, Screen.width, Screen.height);
		GUI.DrawTexture(position, BlackTexture);
		if (loginMode.bAutoLogin)
		{
			return;
		}
		ref Rect reference = ref fullWindowPos;
		reference = new Rect(0f, 0f, Screen.width, Screen.height);
		ref Rect reference2 = ref mainWindowPos;
		reference2 = new Rect(Screen.width / 2 + 73, Screen.height / 2 - 150, 370f, 230f);
		ref Rect reference3 = ref subWindowPos;
		reference3 = new Rect(mainWindowPos.xMin + mainWindowPos.width / 2f - 100f, mainWindowPos.yMax, 200f, 200f);
		if (bWarpShard)
		{
			GUI.DrawTexture(fullWindowPos, bgTexture, ScaleMode.ScaleToFit);
			return;
		}
		GUI.depth = 10;
		if ((bool)bgTexture2)
		{
			GUI.DrawTexture(fullWindowPos, bgTexture2, ScaleMode.ScaleToFit);
		}
		else
		{
			GUI.DrawTexture(fullWindowPos, bgTexture, ScaleMode.ScaleToFit);
		}
		if (!AssetLoader.IsReadyFor(AssetLoader.Mode.CharacterSelection))
		{
			return;
		}
		if (!loginMode.bWebLogin && bgTexture2 == null)
		{
			bgTexture2 = AssetLoader.Load("CharacterCreationAssets/login_screen_bg_16x10.png", typeof(Texture)) as Texture;
		}
		AssetLoader.bFullScreen = false;
		GUI.skin = thisGUISkin;
		if (bButtonLogin || cnSystemMessageManager.IsSysPopUp())
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		if (bLogInput)
		{
			DoLoginWindow(mainWindowPos);
			DoLoginWindow2(subWindowPos);
		}
		if (!bShardSelect)
		{
			return;
		}
		Rect screenRect = new Rect(0f, 500f, 1000f, 30f);
		GUILayout.BeginArea(screenRect);
		GUILayout.BeginHorizontal();
		GUILayout.FlexibleSpace();
		for (int i = 0; i < 10; i++)
		{
			bool flag = i == iServerSelected;
			bool flag2 = GUILayout.Toggle(flag, i.ToString());
			if (flag2 && flag != flag2)
			{
				iServerSelected = i;
			}
		}
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.EndArea();
		Rect screenRect2 = new Rect(0f, 600f, 1000f, 30f);
		GUILayout.BeginArea(screenRect2);
		GUILayout.BeginHorizontal();
		GUILayout.FlexibleSpace();
		for (int j = 0; j < 3; j++)
		{
			bool flag3 = j == iServerLog;
			bool flag4 = GUILayout.Toggle(flag3, j.ToString());
			if (flag4 && flag3 != flag4)
			{
				iServerLog = j;
				CnLoginMode cnLoginMode = gameObject.GetComponent(typeof(CnLoginMode)) as CnLoginMode;
				if ((bool)cnLoginMode)
				{
					cnLoginMode.SelectLogServer(iServerLog);
				}
			}
		}
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.EndArea();
	}

	private void DoLoginWindow(Rect rectPos)
	{
		GUIStyle gUIStyle = new GUIStyle("Window");
		gUIStyle.normal.background = bgWinTexture;
		int num = Random.Range(0, 30);
		GUI.BeginGroup(rectPos, gUIStyle);
		rectPos.x = 0f;
		rectPos.y = 0f;
		GUI.Label(labelRect2, TextManager.GetStr("User Name") + " :");
		GUI.Label(labelRect3, TextManager.GetStr("Password") + " :");
		GUI.SetNextControlName("name");
		textString1 = GUI.TextField(textRect1, textString1, 32, thisGUISkin.GetStyle("TextField"));
		if (GUI.changed)
		{
			textString1 = CoordUtil.StringSplit(textString1, '\n');
		}
		GUI.SetNextControlName("pass");
		textString2 = PasswordField(textString2, "*", textRect2, 32, thisGUISkin.GetStyle("TextField"));
		bToggleSave = GUI.Toggle(toggleRect, bToggleSave, TextManager.GetStr("Remember Me"));
		GUI.SetNextControlName("log");
		if (GUI.Button(buttonRect, TextManager.GetStr("Log In")) || (Event.current.type == EventType.KeyUp && Event.current.keyCode == KeyCode.Return))
		{
			cnOption.Load();
			bButtonLogin = true;
			cnEvent cnEvent2 = new cnEvent();
			cnEvent2.ElementFuncNumber = 0;
			textString1 = textString1.Trim();
			cnEvent2[0] = textString1;
			cnEvent2[1] = textString2;
			cnEvent2[2] = iServerSelected;
			cnEvent2[3] = iServerPortSelected;
			loginMode.ReceiveEvent(cnEvent2);
		}
		if (!bInit)
		{
			GUI.FocusWindow(1);
			GUI.FocusControl("name");
			bInit = true;
		}
		GUI.EndGroup();
	}

	private void DoLoginWindow2(Rect rectPos)
	{
		GUILayout.BeginArea(rectPos);
		GUILayout.BeginHorizontal();
		GUILayout.FlexibleSpace();
		GUILayout.BeginVertical();
		GUILayout.Space(15f);
		if (GUILayout.Button(TextManager.GetStr("Register")))
		{
			cnEvent cnEvent2 = new cnEvent();
			cnEvent2.ElementFuncNumber = 3;
			loginMode.ReceiveEvent(cnEvent2);
		}
		if (GUILayout.Button(TextManager.GetStr("Manage Account")))
		{
			cnEvent cnEvent3 = new cnEvent();
			cnEvent3.ElementFuncNumber = 4;
			loginMode.ReceiveEvent(cnEvent3);
		}
		if (GUILayout.Button(TextManager.GetStr("Community")))
		{
			cnEvent cnEvent4 = new cnEvent();
			cnEvent4.ElementFuncNumber = 5;
			loginMode.ReceiveEvent(cnEvent4);
		}
		GUILayout.FlexibleSpace();
		GUILayout.EndVertical();
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.EndArea();
	}

	private string PasswordField(string password, string maskChar, Rect r, int maxCharacters, GUIStyle guistyle)
	{
		string text = "";
		if (Event.current.type == EventType.Repaint || Event.current.type == EventType.MouseDown)
		{
			text = "";
			for (int i = 0; i < password.Length; i++)
			{
				text += maskChar;
			}
		}
		else
		{
			text = password;
		}
		GUI.changed = false;
		text = GUI.TextField(r, text, maxCharacters, guistyle);
		if (GUI.changed)
		{
			password = text;
		}
		return password.Trim();
	}
}

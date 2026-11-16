using UnityEngine;

public class CnGuiSubmitName : MonoBehaviour
{
	public GUISkin thisGUISkin;

	public Rect fullWindowPos;

	public Texture bgTexture;

	public Rect mainWindowPos;

	public string strFirstName;

	public string strLastName;

	public GUIStyle style;

	public CnCharNameCreationMode nameCreationMode;

	public bool bGUIEnabled = true;

	private void Start()
	{
		ref Rect reference = ref mainWindowPos;
		reference = new Rect(Screen.width / 2 - 180, Screen.height / 2 - 120, 360f, 200f);
		ref Rect reference2 = ref fullWindowPos;
		reference2 = new Rect(0f, 0f, Screen.width, Screen.height);
		style = new GUIStyle(thisGUISkin.GetStyle("ImageWindow"));
		style.alignment = TextAnchor.MiddleLeft;
		nameCreationMode = GetComponent(typeof(CnCharNameCreationMode)) as CnCharNameCreationMode;
	}

	private void Update()
	{
	}

	private void OnGUI()
	{
		GUI.DrawTexture(fullWindowPos, bgTexture);
		GUI.skin = thisGUISkin;
		GUI.enabled = bGUIEnabled;
		GUI.Window(41, mainWindowPos, DoSubmitWindow, "");
	}

	private void DoSubmitWindow(int WindowID)
	{
		GUILayout.BeginVertical();
		GUILayout.BeginHorizontal();
		GUILayout.Space(10f);
		GUILayout.Label(TextManager.GetStr("Type in a Name"), style);
		GUILayout.EndHorizontal();
		GUILayout.Space(30f);
		GUILayout.BeginHorizontal();
		GUILayout.Space(10f);
		GUILayout.Label(TextManager.GetStr("Enter the name you wish to use."), style);
		GUILayout.EndHorizontal();
		GUILayout.Space(15f);
		GUILayout.BeginHorizontal();
		GUILayout.FlexibleSpace();
		strFirstName = GUILayout.TextField(strFirstName, 8, GUILayout.Width(100f));
		strLastName = GUILayout.TextField(strLastName, 16, GUILayout.Width(150f));
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.Space(20f);
		GUILayout.BeginHorizontal();
		GUILayout.FlexibleSpace();
		if (GUILayout.Button(TextManager.GetStr("Cancel"), GUILayout.Width(130f)))
		{
			nameCreationMode.EnableSubmitNameWindow(bEnable: false);
		}
		if (GUILayout.Button(TextManager.GetStr("Request this Name"), GUILayout.Width(200f)))
		{
			cnEvent cnEvent2 = new cnEvent();
			cnEvent2[0] = strFirstName;
			cnEvent2[1] = strLastName;
			nameCreationMode.SubmitName(cnEvent2);
		}
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.EndVertical();
	}
}

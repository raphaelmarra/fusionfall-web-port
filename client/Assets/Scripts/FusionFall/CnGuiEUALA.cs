using UnityEngine;

public class CnGuiEUALA : MonoBehaviour
{
	private Rect rectFullWindow;

	public Texture texBGTexture;

	public TextAsset taEUALA;

	public Rect rectBox;

	public Rect rectBox2;

	public Vector2 vecScrollPos = Vector2.zero;

	public GUISkin skinCurSkin;

	private void Start()
	{
		ref Rect reference = ref rectFullWindow;
		reference = new Rect(0f, 0f, Screen.width, Screen.height);
		ref Rect reference2 = ref rectBox;
		reference2 = new Rect(Screen.width / 2 - 290, Screen.height / 2 - 130, 600f, 400f);
	}

	private void Awake()
	{
		ref Rect reference = ref rectFullWindow;
		reference = new Rect(0f, 0f, Screen.width, Screen.height);
		ref Rect reference2 = ref rectBox;
		reference2 = new Rect(Screen.width / 2 - 290, Screen.height / 2 - 130, 600f, 400f);
	}

	private void Update()
	{
	}

	private void OnGUI()
	{
		GUI.skin = skinCurSkin;
		GUI.DrawTexture(rectFullWindow, texBGTexture);
		GUI.Window(10, rectBox, DoEUALAWindow, "", GUI.skin.GetStyle("Imagewindow"));
	}

	private void DoEUALAWindow(int WindowID)
	{
		GUILayout.BeginVertical();
		GUILayout.Label(TextManager.GetStr("End User Access and License Agreement and Code of Conduct"));
		vecScrollPos = GUILayout.BeginScrollView(vecScrollPos, GUILayout.Width(600f), GUILayout.Height(300f));
		if (taEUALA != null)
		{
			GUILayout.TextArea(taEUALA.text);
		}
		GUILayout.EndScrollView();
		GUILayout.Label(TextManager.GetStr("EUALA acceptance is required to log in to the game"));
		GUILayout.BeginHorizontal();
		GUILayout.FlexibleSpace();
		if (GUILayout.Button(TextManager.GetStr("Decline"), GUILayout.Width(100f), GUILayout.Height(30f)))
		{
			SoundUtil.Playsound("No_Button");
		}
		GUILayout.Space(30f);
		if (GUILayout.Button(TextManager.GetStr("Accept"), GUILayout.Width(100f), GUILayout.Height(30f)))
		{
			SoundUtil.Playsound("Yes_Button");
		}
		GUILayout.EndHorizontal();
		GUILayout.EndVertical();
	}
}

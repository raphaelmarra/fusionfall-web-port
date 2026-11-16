using UnityEngine;

public class CnGuiLauncher : MonoBehaviour
{
	public Rect rectBack1;

	public Rect rectBack2;

	public Rect rectBack3;

	public Rect rectBack4;

	public Rect rectCross;

	public Rect rectPower;

	public Rect rectGage;

	public Rect rectGageArea;

	public Rect rectGageBar;

	public Rect rectTip;

	public Rect winBack;

	private float fPower;

	public GUISkin skin;

	private bool bDown;

	public GUIStyle back;

	public GUIStyle gage;

	public GUIStyle bar;

	public GUIStyle smalllabel;

	private Texture CrossTexture;

	public void SetPower(float f)
	{
		fPower = f;
	}

	public void Down()
	{
		bDown = true;
	}

	public void Start()
	{
		fPower = 0f;
		bDown = false;
		ref Rect reference = ref rectCross;
		reference = new Rect(0f, 0f, 660f, 660f);
		ref Rect reference2 = ref rectGage;
		reference2 = new Rect(0f, 0f, 169f, 595f);
		ref Rect reference3 = ref rectGageBar;
		reference3 = new Rect(0f, 0f, 87f, 31f);
		ref Rect reference4 = ref rectGageArea;
		reference4 = new Rect(42f, 30f, 87f, 500f);
		ref Rect reference5 = ref rectPower;
		reference5 = new Rect(0f, 0f, 169f, 30f);
		ref Rect reference6 = ref rectTip;
		reference6 = new Rect(10f, 560f, 150f, 30f);
		back = skin.GetStyle("launchback");
		gage = skin.GetStyle("launchbarback");
		bar = skin.GetStyle("launchbar");
		smalllabel = skin.GetStyle("smalllabel");
	}

	private void Repos()
	{
		ref Rect reference = ref rectBack1;
		reference = new Rect(0f, 0f, Screen.width, (int)((float)Screen.height - rectCross.height) / 2);
		ref Rect reference2 = ref rectBack2;
		reference2 = new Rect(0f, rectBack1.height, (int)((float)Screen.width - rectCross.width) / 2, (float)Screen.height - rectBack1.height);
		rectCross.x = rectBack2.width;
		rectCross.y = rectBack1.height;
		ref Rect reference3 = ref rectBack3;
		reference3 = new Rect(rectCross.x, rectCross.y + rectCross.height, (float)Screen.width - rectCross.x, (float)Screen.height - rectCross.y + rectCross.height);
		ref Rect reference4 = ref rectBack4;
		reference4 = new Rect(rectCross.x + rectCross.width, rectBack1.height, (float)Screen.width - rectCross.x - rectCross.width, rectCross.height);
		rectGage.x = rectCross.x - (rectGage.width + 10f);
		rectGage.y = rectCross.y + 30f;
		rectPower.x = rectGage.x;
		rectPower.y = rectGage.y - rectPower.width;
		ref Rect reference5 = ref winBack;
		reference5 = new Rect(0f, 0f, Screen.width, Screen.height);
		if (CrossTexture == null)
		{
			CrossTexture = AssetLoader.Load("TutorialAssets/launchcross.png", typeof(Texture)) as Texture;
		}
	}

	private void OnGUI()
	{
		GUISkin gUISkin = GUI.skin;
		GUI.skin = skin;
		GUI.depth = 9;
		Repos();
		GUI.color = Color.white;
		GUI.BeginGroup(winBack);
		GUI.Label(rectBack1, "", back);
		GUI.Label(rectBack2, "", back);
		GUI.Label(rectBack3, "", back);
		GUI.Label(rectBack4, "", back);
		if ((bool)CrossTexture)
		{
			GUI.DrawTexture(rectCross, CrossTexture);
		}
		GUI.Label(rectPower, TextManager.GetStr("POWER"));
		GUI.BeginGroup(rectGage, gage);
		GUI.Label(rectTip, TextManager.GetStr("HOLD SPACE BAR TO SET POWER AND RELEASE TO FIRE"), smalllabel);
		GUI.BeginGroup(rectGageArea);
		Rect rect = rectGageArea;
		rectGageBar.y = (rect.height - rectGageBar.height) * (1f - fPower);
		GUI.Label(rectGageBar, "", bar);
		GUI.EndGroup();
		GUI.EndGroup();
		GUI.EndGroup();
		GUI.skin = gUISkin;
	}
}

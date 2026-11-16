using UnityEngine;

public class CnGuiNanoFreeTuning : MonoBehaviour
{
	public cnNanoDisplayInfo curNanoInfo = new cnNanoDisplayInfo();

	public GUISkin NanoSkin;

	public Texture texNextNanoPopupBG;

	public bool bShow;

	public bool bGUIEnabled = true;

	public Texture BlackTextue;

	private float fStartTimer;

	public int iSendSkill;

	public int rr;

	private void Awake()
	{
		rr = 215;
	}

	private void Update()
	{
	}

	public void SetNanoInfo(int iNano)
	{
		cnEvent cnEvent2 = new cnEvent(5, 10);
		cnEvent.SendEvent(cnEvent2);
		Transform transform = (Transform)cnEvent2[0];
		Status status = transform.GetComponent(typeof(Status)) as Status;
		curNanoInfo.SetData(19, iNano, 0, status.iLevel, bNext: false);
		iSendSkill = -1;
	}

	private void OnGUI()
	{
		if (GameFrame.IsReadyForPlay() && bShow)
		{
			if (bGUIEnabled)
			{
				GUI.enabled = true;
			}
			else
			{
				GUI.enabled = false;
			}
			GUI.depth = 9;
			GUISkin skin = GUI.skin;
			GUI.skin = NanoSkin;
			Rect position = new Rect(0f, 0f, Screen.width, 0.15673982f * (float)Screen.height);
			GUI.DrawTexture(position, BlackTextue);
			Rect position2 = new Rect(0f, (float)Screen.height - 0.15673982f * (float)Screen.height, Screen.width, 0.15673982f * (float)Screen.height);
			GUI.DrawTexture(position2, BlackTextue);
			Rect screenRect = new Rect(0f, 0f, Screen.width, 0.15673982f * (float)Screen.height);
			GUILayout.BeginArea(screenRect);
			GUILayout.FlexibleSpace();
			GUILayout.BeginHorizontal();
			GUILayout.FlexibleSpace();
			GUILayout.Label(TextManager.GetStr("YOU HAVE ACQUIRED") + " ", GUI.skin.GetStyle("bigblue"));
			GUILayout.Label(" " + curNanoInfo.Name + " ", GUI.skin.GetStyle("bigyellow"));
			GUILayout.Label(" !", GUI.skin.GetStyle("bigblue"));
			GUILayout.FlexibleSpace();
			GUILayout.EndHorizontal();
			GUILayout.FlexibleSpace();
			GUILayout.EndArea();
			Rect rect = new Rect(0f, 0f, 356f, 460f);
			rect.x = Screen.width * 3 / 4 - 178;
			rect.y = Screen.height / 2 - 230;
			Rect position3 = new Rect(Screen.width / 2 + 100, Screen.height / 2 - 230, 356f, 460f);
			GUI.BeginGroup(position3, texNextNanoPopupBG);
			Rect position4 = new Rect(100f, 100f, 300f, 15f);
			GUI.Label(position4, TextManager.GetStr("SELECT A POWER"), "TransparentLightBlue");
			Rect position5 = new Rect(18f, 139f, 35f, 35f);
			GUI.Label(position5, curNanoInfo.arrTuneInfo[0].texTuneIcon);
			Rect position6 = new Rect(50f, 143f, 200f, 15f);
			GUI.Label(position6, curNanoInfo.arrTuneInfo[0].strTuneName, "TransparentLightBlue");
			Rect position7 = new Rect(50f, 158f, 150f, 12f);
			GUI.Label(position7, curNanoInfo.arrTuneInfo[0].strTuneType, "TransparentYellowSmall");
			Rect position8 = new Rect(20f, 180f, 317f, 25f);
			GUI.Label(position8, curNanoInfo.arrTuneInfo[0].strTuneDesc, "TransparentBlue");
			Rect position9 = new Rect(237f, 145f, 97f, 20f);
			if (GUI.Button(position9, TextManager.GetStr("SELECT")))
			{
				cnEvent cnEvent2 = new cnEvent(2, 3, 3);
				cnEvent2[0] = 0;
				iSendSkill = 0;
				cnEvent.SendEvent(cnEvent2);
			}
			Rect position10 = new Rect(18f, 221f, 35f, 35f);
			GUI.Label(position10, curNanoInfo.arrTuneInfo[1].texTuneIcon);
			Rect position11 = new Rect(51f, 226f, 200f, 15f);
			GUI.Label(position11, curNanoInfo.arrTuneInfo[1].strTuneName, "TransparentLightBlue");
			Rect position12 = new Rect(51f, 241f, 150f, 12f);
			GUI.Label(position12, curNanoInfo.arrTuneInfo[1].strTuneType, "TransparentYellowSmall");
			Rect position13 = new Rect(20f, 261f, 315f, 25f);
			GUI.Label(position13, curNanoInfo.arrTuneInfo[1].strTuneDesc, "TransparentBlue");
			Rect position14 = new Rect(237f, 232f, 97f, 20f);
			if (GUI.Button(position14, TextManager.GetStr("SELECT")))
			{
				cnEvent cnEvent3 = new cnEvent(2, 3, 3);
				cnEvent3[0] = 1;
				iSendSkill = 1;
				cnEvent.SendEvent(cnEvent3);
			}
			Rect position15 = new Rect(18f, 304f, 35f, 35f);
			GUI.Label(position15, curNanoInfo.arrTuneInfo[2].texTuneIcon);
			Rect position16 = new Rect(51f, 309f, 200f, 15f);
			GUI.Label(position16, curNanoInfo.arrTuneInfo[2].strTuneName, "TransparentLightBlue");
			Rect position17 = new Rect(51f, 324f, 150f, 12f);
			GUI.Label(position17, curNanoInfo.arrTuneInfo[2].strTuneType, "TransparentYellowSmall");
			Rect position18 = new Rect(20f, 345f, 315f, 25f);
			GUI.Label(position18, curNanoInfo.arrTuneInfo[2].strTuneDesc, "TransparentBlue");
			Rect position19 = new Rect(237f, 317f, 97f, 20f);
			if (GUI.Button(position19, TextManager.GetStr("SELECT")))
			{
				cnEvent cnEvent4 = new cnEvent(2, 3, 3);
				cnEvent4[0] = 2;
				iSendSkill = 2;
				cnEvent.SendEvent(cnEvent4);
			}
			GUI.skin = skin;
			GUI.EndGroup();
		}
	}
}

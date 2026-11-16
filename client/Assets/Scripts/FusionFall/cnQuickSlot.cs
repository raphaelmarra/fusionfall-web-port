using UnityEngine;

public class cnQuickSlot : MonoBehaviour
{
	private InventoryManagerScript mInventoryManagerScript;

	public GameObject mInventoryManager;

	public Rect QuickPanelRect;

	public Rect EquippedContentRect;

	public Rect RectQuickSlotBG;

	public Texture QuickSlotBG;

	public int df;

	public int bsize;

	public void OnOwnGUI(bool bEnClick)
	{
		DoQuick(bEnClick);
	}

	private void Start()
	{
		ref Rect quickPanelRect = ref QuickPanelRect;
		quickPanelRect = new Rect(6f, 114f, 300f, 100f);
		ref Rect equippedContentRect = ref EquippedContentRect;
		equippedContentRect = new Rect(0f, 0f, 300f, 39f);
		ref Rect rectQuickSlotBG = ref RectQuickSlotBG;
		rectQuickSlotBG = new Rect(0f, 110f, 290f, 39f);
		mInventoryManager = GlobalManager.GetManager(11);
		mInventoryManagerScript = (InventoryManagerScript)mInventoryManager.GetComponent(typeof(InventoryManagerScript));
	}

	private void Update()
	{
		if (localized.MacroChat == eMacroChat.eUse && Input.GetKey(localized.MacroChatKey))
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.Alpha5))
		{
			if (InventoryManagerScript.QuickItem[0] > 0)
			{
				cnEvent cnEvent2 = new cnEvent(11, 16);
				cnEvent2[0] = 0;
				cnEvent.SendEvent(cnEvent2);
				Debug.Log("UseQuick 1");
			}
		}
		else if (Input.GetKeyDown(KeyCode.Alpha6))
		{
			if (InventoryManagerScript.QuickItem[1] > 0)
			{
				cnEvent cnEvent3 = new cnEvent(11, 16);
				cnEvent3[0] = 1;
				cnEvent.SendEvent(cnEvent3);
				Debug.Log("UseQuick 2");
			}
		}
		else if (Input.GetKeyDown(KeyCode.Alpha7))
		{
			if (InventoryManagerScript.QuickItem[2] > 0)
			{
				cnEvent cnEvent4 = new cnEvent(11, 16);
				cnEvent4[0] = 2;
				cnEvent.SendEvent(cnEvent4);
				Debug.Log("UseQuick 3");
			}
		}
		else if (Input.GetKeyDown(KeyCode.Alpha8))
		{
			if (InventoryManagerScript.QuickItem[3] > 0)
			{
				cnEvent cnEvent5 = new cnEvent(11, 16);
				cnEvent5[0] = 3;
				cnEvent.SendEvent(cnEvent5);
				Debug.Log("UseQuick 4");
			}
		}
		else if (Input.GetKeyDown(KeyCode.Alpha9))
		{
			if (InventoryManagerScript.QuickItem[4] > 0)
			{
				cnEvent cnEvent6 = new cnEvent(11, 16);
				cnEvent6[0] = 4;
				cnEvent.SendEvent(cnEvent6);
				Debug.Log("UseQuick 5");
			}
		}
		else if (Input.GetKeyDown(KeyCode.Alpha0))
		{
			if (InventoryManagerScript.QuickItem[5] > 0)
			{
				cnEvent cnEvent7 = new cnEvent(11, 16);
				cnEvent7[0] = 5;
				cnEvent.SendEvent(cnEvent7);
			}
		}
		else if (Input.GetKeyDown(KeyCode.KeypadMinus))
		{
			if (InventoryManagerScript.QuickItem[6] > 0)
			{
				cnEvent cnEvent8 = new cnEvent(11, 16);
				cnEvent8[0] = 6;
				cnEvent.SendEvent(cnEvent8);
			}
		}
		else if (Input.GetKeyDown(KeyCode.KeypadEquals) && InventoryManagerScript.QuickItem[7] > 0)
		{
			cnEvent cnEvent9 = new cnEvent(11, 16);
			cnEvent9[0] = 7;
			cnEvent.SendEvent(cnEvent9);
		}
	}

	private void DoQuick(bool bEnClick)
	{
		int num = 0;
		int num2 = 0;
		GUI.DrawTexture(RectQuickSlotBG, QuickSlotBG);
		GUI.BeginGroup(QuickPanelRect);
		GUI.BeginGroup(EquippedContentRect);
		df = 1;
		bsize = 34;
		for (int i = 0; (long)i < 8L; i++)
		{
			if (InventoryManagerScript.QuickItem[i] > 0)
			{
				if (InventoryManagerScript.QuickInfo[i].t != null)
				{
					GUIStyle fFSlot = mInventoryManagerScript.FFSlot;
					bool flag = GUI.enabled;
					if (InventoryManagerScript.QuickInfo[i].bEmpty)
					{
						GUI.enabled = false;
					}
					Rect position = new Rect(i * (bsize + df), 0f, bsize, bsize);
					if (GUI.Button(position, new GUIContent(InventoryManagerScript.QuickInfo[i].t), fFSlot) && bEnClick)
					{
						string text = "Qslot: ";
						for (int j = 0; (long)j < 8L; j++)
						{
							text = string.Concat(text, InventoryManagerScript.QuickItem[j] + " ");
						}
						Debug.Log(text);
						cnEvent cnEvent2 = new cnEvent(11, 16);
						cnEvent2[0] = i + 1;
						cnEvent.SendEvent(cnEvent2);
					}
					GUI.enabled = flag;
					Rect rect = new Rect(i * (bsize + df) + 1, 1f, bsize - 2, bsize - 2);
					GameCondition.QuickItemCool(rect, InventoryManagerScript.QuickItem[i]);
				}
				else
				{
					Rect position2 = new Rect(i * (bsize + df), 0f, bsize, bsize);
					GUI.Button(position2, new GUIContent(""), mInventoryManagerScript.FFSlotEmpty);
				}
			}
			else
			{
				Rect position3 = new Rect(i * (bsize + df), 0f, bsize, bsize);
				GUI.Button(position3, new GUIContent(""), mInventoryManagerScript.FFSlotEmpty);
			}
		}
		GUI.EndGroup();
		GUI.EndGroup();
	}
}

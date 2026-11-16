using System.Collections;
using UnityEngine;

public class PrintName : MonoBehaviour
{
	public GUISkin pBubbleSkin;

	private static Color[] namecolors;

	public Texture[] CombatIcon = new Texture[5];

	public Texture SkillIcon;

	public int iRenderCombatIcon = -1;

	public bool bRenderSkillIcon;

	public bool bDrawName;

	private string _name;

	private int _colorindex;

	public float fMaxChatBubbleTime = 7f;

	private ArrayList ChatList = new ArrayList();

	private bool bUser;

	private bool bMyUser;

	private bool bRDrawName;

	private bool bRenderFlag = true;

	private bool bDrawHP;

	private int iHP;

	private int iMaxHP = 1;

	private CharacterController controller;

	private NpcMoveController move;

	private float fHeight;

	private int hitMask;

	private GUIStyle mButtonStyle;

	private Vector2 storeSize;

	private int istoreFlag;

	private string storeName;

	private Rect StoreBox;

	private Vector3 kChatPos;

	public Vector3 kNamePos;

	private Rect ChatRect;

	private Rect NameRect;

	private Color RenderIconColor;

	private Color RenderIconColor2;

	private Vector3 kIconPos;

	private Rect IconRect;

	private Vector3 kSkillPos;

	private Rect kSkillRect;

	private Rect rectHpBack;

	private Rect rectHpBar;

	private bool bRenderEnable = true;

	public float dx;

	static PrintName()
	{
		Color[] array = new Color[5];
		ref Color reference = ref array[0];
		Color color = new Color(0.23f, 0.57f, 0.78f, 1f);
		reference = color;
		ref Color reference2 = ref array[1];
		Color color2 = new Color(0.23f, 0.57f, 0.78f, 1f);
		reference2 = color2;
		ref Color reference3 = ref array[2];
		Color color3 = new Color(0.25f, 0.63f, 0.08f, 1f);
		reference3 = color3;
		ref Color reference4 = ref array[3];
		Color color4 = new Color(1f, 0.78f, 0f, 1f);
		reference4 = color4;
		ref Color reference5 = ref array[4];
		Color color5 = new Color(0.89f, 0.17f, 0.17f, 1f);
		reference5 = color5;
		namecolors = array;
	}

	private void Awake()
	{
		hitMask = 1792;
		hitMask = ~hitMask;
		cnAvatarStatus cnAvatarStatus2 = GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		if (cnAvatarStatus2 != null)
		{
			bUser = true;
		}
		cnOwnAvatarStatus cnOwnAvatarStatus2 = GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		if (cnOwnAvatarStatus2 != null)
		{
			bMyUser = true;
		}
		controller = GetComponent(typeof(CharacterController)) as CharacterController;
		move = GetComponent(typeof(NpcMoveController)) as NpcMoveController;
	}

	public void SetVisible(bool flag)
	{
		bRenderFlag = flag;
	}

	public void SetStoreFlag(int flag)
	{
		istoreFlag = flag;
	}

	public void SetChatBubble(string chat, eChatbubbleType ChatType)
	{
		if (chat == null || chat.Length == 0 || chat.Equals(" "))
		{
			return;
		}
		if (move != null)
		{
			CnGuiChat.AddEventString(4, move.pStringTable.m_strName + ": " + chat);
		}
		if (!cnOption.displayOption.bBaloonChat)
		{
			return;
		}
		cnChatString cnChatString2 = new cnChatString();
		cnChatString2.fStartTime = Time.time;
		cnChatString2.chatstring = chat;
		cnChatString2.ChatType = ChatType;
		mButtonStyle.CalcMinMaxWidth(new GUIContent(cnChatString2.chatstring), out var _, out var maxWidth);
		cnChatString2.ChatSize = default;
		cnChatString2.ChatSize.x = Mathf.Max(100f, Mathf.Min(300f, maxWidth));
		cnChatString2.ChatSize.y = pBubbleSkin.box.CalcHeight(new GUIContent(cnChatString2.chatstring), cnChatString2.ChatSize.x);
		cnChatString2.fMaxTime = Mathf.Max(fMaxChatBubbleTime, cnChatString2.ChatSize.y / 5f);
		if (move != null)
		{
			if (ChatType == eChatbubbleType.QuestChat)
			{
				for (int i = 0; i < ChatList.Count; i++)
				{
					cnChatString cnChatString3 = (cnChatString)ChatList[i];
					if (cnChatString3.ChatType != eChatbubbleType.QuestChat)
					{
						ChatList.Insert(i, cnChatString2);
						return;
					}
					cnChatString2.fStartTime = cnChatString3.fStartTime + cnChatString3.fMaxTime;
				}
				ChatList.Add(cnChatString2);
			}
			else
			{
				ChatList.Add(cnChatString2);
			}
		}
		else
		{
			ChatList.Clear();
			ChatList.Add(cnChatString2);
		}
	}

	public void SetCombatIcon(int iNum)
	{
		iRenderCombatIcon = iNum;
		if (iRenderCombatIcon == 0 && move != null)
		{
			Status status = GetComponent(typeof(Status)) as Status;
			if ((bool)status && status.iTableID == 82)
			{
				cnFirstUseSysManager.CheckCondition(48);
			}
		}
	}

	public void SetSkillIcon(bool bFlag)
	{
		bRenderSkillIcon = bFlag;
	}

	public void SetName(string name, int colorindex)
	{
		_name = name;
		if (bMyUser)
		{
			_colorindex = 0;
		}
		else
		{
			_colorindex = colorindex;
		}
	}

	public string GetName()
	{
		return _name;
	}

	public void SetHP(int hp)
	{
		if (localized.expBartype == eExpBar.eBarType)
		{
			iHP = hp;
			bDrawHP = true;
		}
	}

	public void SetMaxHP(int hp)
	{
		iMaxHP = hp;
	}

	public void ChangeColor(int colorindex)
	{
		if (bMyUser)
		{
			_colorindex = 0;
		}
		else
		{
			_colorindex = colorindex;
		}
	}

	private void Start()
	{
		mButtonStyle = new GUIStyle(pBubbleSkin.box);
		mButtonStyle.wordWrap = false;
	}

	public void ClearChat()
	{
		ChatList.Clear();
	}

	public void PositionUpdate()
	{
		cnAvatarAnimation cnAvatarAnimation2 = null;
		if (bUser)
		{
			cnAvatarAnimation2 = GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
		}
		dx = 0f;
		if ((bool)cnAvatarAnimation2)
		{
			if (cnAvatarAnimation2.iVehicle == 1)
			{
				dx = 0.35f;
			}
			else if (cnAvatarAnimation2.iVehicle == 2)
			{
				dx = 0.3f;
			}
		}
		if (ChatList.Count > 0)
		{
			cnChatString cnChatString2 = (cnChatString)ChatList[0];
			if (Time.time - cnChatString2.fStartTime > cnChatString2.fMaxTime)
			{
				ChatList.RemoveAt(0);
				Logger.Log("Remove Chat");
			}
		}
		bRDrawName = false;
		if (bDrawName)
		{
			if (bMyUser && cnOption.displayOption.bMyName)
			{
				bRDrawName = true;
			}
			else if (_colorindex == 1 && cnOption.displayOption.bOtherName)
			{
				bRDrawName = true;
			}
			if (_colorindex == 2 && cnOption.displayOption.bGroupName)
			{
				bRDrawName = true;
			}
			if (_colorindex == 3 && cnOption.displayOption.bNpcName)
			{
				bRDrawName = true;
			}
			if (_colorindex == 4 && cnOption.displayOption.bMonsterName)
			{
				bRDrawName = true;
			}
		}
		if (Application.isEditor && cntutorialscript.bTutorial)
		{
			bRDrawName = true;
		}
		Vector3 position = transform.position;
		position.y += dx;
		if ((bool)controller)
		{
			fHeight = controller.height;
		}
		else if ((bool)move)
		{
			fHeight = move.fHeight;
		}
		if (bDrawHP)
		{
			if (bUser)
			{
				position.y += fHeight * 0.9f;
			}
			else
			{
				position.y += fHeight * 0.8f;
			}
			kNamePos = Camera.main.WorldToScreenPoint(position);
			kNamePos.y -= 10f;
			ref Rect reference = ref rectHpBack;
			reference = new Rect(kNamePos.x - 50f, (float)Screen.height - kNamePos.y - 3f, 100f, 6f);
			ref Rect reference2 = ref rectHpBar;
			reference2 = new Rect(kNamePos.x - 49f, (float)Screen.height - kNamePos.y - 2f, 98f, 4f);
			position = transform.position;
		}
		if (bMyUser)
		{
			bRenderEnable = true;
		}
		else if ((ChatList.Count > 0 && cnOption.displayOption.bBaloonChat) || bRDrawName || iRenderCombatIcon >= 0 || bRenderSkillIcon)
		{
			float num = ((!bUser) ? (fHeight * 0.9f) : fHeight);
			Vector3 direction = transform.position + transform.up * num - Camera.main.transform.position;
			float magnitude = direction.magnitude;
			direction.Normalize();
			if (Physics.Raycast(Camera.main.transform.position, direction, magnitude, hitMask))
			{
				bRenderEnable = false;
			}
			else
			{
				bRenderEnable = true;
			}
		}
		else
		{
			bRenderEnable = false;
		}
		if (ChatList.Count > 0 && cnOption.displayOption.bBaloonChat)
		{
			position.y += dx;
			if (bUser)
			{
				position.y += fHeight * 0.9f;
			}
			else
			{
				position.y += fHeight * 0.8f;
			}
			kChatPos = Camera.main.WorldToScreenPoint(position);
			cnChatString cnChatString3 = (cnChatString)ChatList[0];
			if (bRDrawName)
			{
				kChatPos.y += 15f;
			}
			ref Rect chatRect = ref ChatRect;
			chatRect = new Rect(kChatPos.x - cnChatString3.ChatSize.x / 2f, (float)Screen.height - kChatPos.y - cnChatString3.ChatSize.y, cnChatString3.ChatSize.x, cnChatString3.ChatSize.y);
		}
		if (bRDrawName)
		{
			position = transform.position;
			position.y += dx;
			if (bUser)
			{
				position.y += fHeight * 0.9f;
			}
			else
			{
				position.y += fHeight * 0.8f;
			}
			kNamePos = Camera.main.WorldToScreenPoint(position);
			ref Rect nameRect = ref NameRect;
			nameRect = new Rect(kNamePos.x - 100f, (float)Screen.height - kNamePos.y - 15f, 200f, 30f);
		}
		if (iRenderCombatIcon >= 0)
		{
			RenderIconColor = Color.white * (0.5f + (Mathf.Sin(Time.time * 5f) + 1f) * 0.25f);
			if (bMyUser)
			{
				kIconPos.z = 1f;
				float num2 = Screen.width / 2;
				float num3 = Screen.height / 2;
				GUI.color = RenderIconColor;
				ref Rect iconRect = ref IconRect;
				iconRect = new Rect(num2 - (float)(CombatIcon[iRenderCombatIcon].width / 2), num3 - (float)(CombatIcon[iRenderCombatIcon].height / 2), CombatIcon[iRenderCombatIcon].width, CombatIcon[iRenderCombatIcon].height);
			}
			else
			{
				position = transform.position;
				if (iRenderCombatIcon <= 1)
				{
					position.y += fHeight * 0.5f;
				}
				else
				{
					position.y += fHeight * 0.8f;
				}
				kIconPos = Camera.main.WorldToScreenPoint(position);
				ref Rect iconRect2 = ref IconRect;
				iconRect2 = new Rect(kIconPos.x - (float)(CombatIcon[iRenderCombatIcon].width / 2), (float)Screen.height - kIconPos.y - (float)(CombatIcon[iRenderCombatIcon].height / 2), CombatIcon[iRenderCombatIcon].width, CombatIcon[iRenderCombatIcon].height);
			}
		}
		if (bRenderSkillIcon)
		{
			RenderIconColor2 = Color.white * (0.5f + (Mathf.Sin(Time.time * 5f) + 1f) * 0.25f);
			position = transform.position;
			position.y += fHeight * 0.5f;
			kSkillPos = Camera.main.WorldToScreenPoint(position);
			ref Rect reference3 = ref kSkillRect;
			reference3 = new Rect(kSkillPos.x - (float)(SkillIcon.width / 2), (float)Screen.height - kSkillPos.y - (float)(SkillIcon.height / 2), SkillIcon.width, SkillIcon.height);
		}
		if (istoreFlag > 0)
		{
			position = transform.position;
			position.y += fHeight * 0.9f;
			kChatPos = Camera.main.WorldToScreenPoint(position);
			storeName = _name + " Store Ready";
			if (istoreFlag == 1)
			{
				storeName = _name + " Store Ready";
			}
			else if (istoreFlag == 2)
			{
				storeName = _name + " Store Open";
			}
			mButtonStyle.CalcMinMaxWidth(new GUIContent(storeName), out var _, out var maxWidth);
			storeSize = default;
			storeSize.x = Mathf.Max(100f, Mathf.Min(300f, maxWidth));
			storeSize.y = pBubbleSkin.box.CalcHeight(new GUIContent(storeName), storeSize.x);
			Logger.Log("storeSize " + storeSize);
			Logger.Log("kChatPos " + kChatPos);
			ref Rect storeBox = ref StoreBox;
			storeBox = new Rect(kChatPos.x - storeSize.x / 2f, (float)Screen.height - kChatPos.y - storeSize.y, storeSize.x, storeSize.y);
			Logger.Log("SetStoreFlag " + istoreFlag + " " + StoreBox);
		}
	}

	private void LateUpdate()
	{
		if (!bUser)
		{
			PositionUpdate();
		}
	}

	public void DrawAll()
	{
		if (bRenderFlag && bRenderEnable)
		{
			GUI.skin = pBubbleSkin;
			if (ChatList.Count > 0 && kChatPos.z > 0f && cnOption.displayOption.bBaloonChat)
			{
				GUI.color = Color.white;
				cnChatString cnChatString2 = (cnChatString)ChatList[0];
			}
			if (bRDrawName && _name != null && kNamePos.z > 0f)
			{
				GUI.color = namecolors[_colorindex];
				GUI.depth = 1000;
				GUI.Label(NameRect, _name, GUI.skin.GetStyle("imagewindow"));
			}
			if (iRenderCombatIcon >= 0 && kIconPos.z > 0f)
			{
				GUI.depth = 900;
				GUI.color = RenderIconColor;
				GUI.DrawTexture(IconRect, CombatIcon[iRenderCombatIcon]);
			}
			if (ChatList.Count == 0 && (istoreFlag == 1 || istoreFlag == 2))
			{
				GUI.color = Color.white;
				GUI.Box(StoreBox, storeName, GUI.skin.GetStyle("fbBox"));
				Rect position = new Rect(StoreBox.x + StoreBox.width / 2f - 4f, StoreBox.yMax, 5f, 20f);
				GUI.Label(position, "", GUI.skin.GetStyle("fbLabel"));
			}
			if (bRenderSkillIcon && kSkillPos.z > 0f)
			{
				GUI.color = RenderIconColor2;
				GUI.DrawTexture(kSkillRect, SkillIcon);
			}
			if (bDrawHP)
			{
				GUI.color = Color.white;
				GUI.Label(rectHpBack, "", GUI.skin.GetStyle("HpBack"));
				Rect position2 = rectHpBar;
				position2.width *= Mathf.Min(1f, (float)iHP / (float)iMaxHP);
				GUI.Label(position2, "", GUI.skin.GetStyle("HpBar"));
			}
		}
	}

	public void DrawBarker()
	{
		if (!bRenderFlag || !bRenderEnable)
		{
			return;
		}
		GUI.skin = pBubbleSkin;
		if (ChatList.Count > 0 && kChatPos.z > 0f && cnOption.displayOption.bBaloonChat)
		{
			GUI.color = Color.white;
			cnChatString cnChatString2 = (cnChatString)ChatList[0];
			switch (cnChatString2.ChatType)
			{
			case eChatbubbleType.Barker:
			{
				GUI.Box(ChatRect, cnChatString2.chatstring, GUI.skin.GetStyle("bbBox"));
				Rect position4 = new Rect(ChatRect.x + ChatRect.width / 2f - 4f, ChatRect.yMax, 5f, 20f);
				GUI.Label(position4, "", GUI.skin.GetStyle("bbLabel"));
				break;
			}
			case eChatbubbleType.FreeChat:
			{
				GUI.Box(ChatRect, cnChatString2.chatstring, GUI.skin.GetStyle("fbBox"));
				Rect position3 = new Rect(ChatRect.x + ChatRect.width / 2f - 4f, ChatRect.yMax, 5f, 20f);
				GUI.Label(position3, "", GUI.skin.GetStyle("fbLabel"));
				break;
			}
			case eChatbubbleType.MenuChat:
			{
				GUI.Box(ChatRect, cnChatString2.chatstring);
				Rect position2 = new Rect(ChatRect.x + ChatRect.width / 2f - 4f, ChatRect.yMax, 5f, 20f);
				GUI.Label(position2, "");
				break;
			}
			case eChatbubbleType.QuestChat:
			{
				GUI.Box(ChatRect, cnChatString2.chatstring, GUI.skin.GetStyle("qbBox"));
				Rect position = new Rect(ChatRect.x + ChatRect.width / 2f - 4f, ChatRect.yMax, 5f, 20f);
				GUI.Label(position, "", GUI.skin.GetStyle("qbLabel"));
				break;
			}
			}
		}
	}
}

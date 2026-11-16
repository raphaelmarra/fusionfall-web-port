using UnityEngine;

public class CnGuiGroup_info : MonoBehaviour
{
	public GUISkin pMenuSkin;

	public Texture backTexture;

	public Texture barTexture;

	public Texture nanobackTexture;

	public Texture npcBackTexture;

	public Transform GroupNpc;

	public Texture FreeChatTexture;

	private int iGroupNpcType;

	private NpcTableElement npcTable;

	private StringTableElement npcStringTable;

	public Rect FreeChatRect;

	public Rect WindowRect;

	public Rect character_nameRect;

	public Rect character_level_textRect;

	public Rect character_hpRect;

	public Rect nano_nameRect;

	public Rect nano_hpFameRect;

	public Rect nano_hpRect;

	public Rect Nano_IconRect;

	public Rect Window2Rect;

	public Rect npcHPRect;

	public Rect npcNameRect;

	public cnGroupManager GroupManager;

	private NanoTableScript nanoscript;

	private Rect RenderRect;

	private Rect progress;

	public CnGuiGroup_info()
	{
		ref Rect freeChatRect = ref FreeChatRect;
		freeChatRect = new Rect(3f, 5f, 18f, 14f);
		FreeChatRect = FreeChatRect;
		ref Rect windowRect = ref WindowRect;
		windowRect = new Rect(2f, 0f, 198f, 48f);
		WindowRect = WindowRect;
		ref Rect reference = ref character_nameRect;
		reference = new Rect(10f, -4f, 180f, 20f);
		character_nameRect = character_nameRect;
		ref Rect reference2 = ref character_level_textRect;
		reference2 = new Rect(40f, 25f, 25f, 20f);
		character_level_textRect = character_level_textRect;
		ref Rect reference3 = ref character_hpRect;
		reference3 = new Rect(7f, 17f, 186f, 4f);
		character_hpRect = character_hpRect;
		ref Rect reference4 = ref nano_nameRect;
		reference4 = new Rect(60f, 15f, 96f, 20f);
		nano_nameRect = nano_nameRect;
		ref Rect reference5 = ref nano_hpFameRect;
		reference5 = new Rect(60f, 35f, 111f, 6f);
		nano_hpFameRect = nano_hpFameRect;
		ref Rect reference6 = ref nano_hpRect;
		reference6 = new Rect(61f, 36f, 109f, 4f);
		nano_hpRect = nano_hpRect;
		ref Rect nano_IconRect = ref Nano_IconRect;
		nano_IconRect = new Rect(172f, 21f, 26f, 26f);
		Nano_IconRect = Nano_IconRect;
		ref Rect window2Rect = ref Window2Rect;
		window2Rect = new Rect(5f, 0f, 192f, 28f);
		Window2Rect = Window2Rect;
		ref Rect reference7 = ref npcHPRect;
		reference7 = new Rect(10f, 17f, 180f, 4f);
		npcHPRect = npcHPRect;
		ref Rect reference8 = ref npcNameRect;
		reference8 = new Rect(10f, -4f, 180f, 20f);
		npcNameRect = npcNameRect;
		RenderRect = default;
		RenderRect = RenderRect;
		progress = default;
		progress = progress;
		base._002Ector();
	}

	private void Awake()
	{
	}

	private void Start()
	{
		GameObject manager = GlobalManager.GetManager(13);
		GroupManager = manager.GetComponent(typeof(cnGroupManager)) as cnGroupManager;
	}

	public void LoadAssets()
	{
		if (nanoscript == null)
		{
			cnEvent cnEvent2 = new cnEvent(1, 0);
			cnEvent2[0] = 9;
			cnEvent.SendEvent(cnEvent2);
			nanoscript = (NanoTableScript)cnEvent2[0];
		}
	}

	private void Update()
	{
		if (GroupManager.m_iNpcGroupSize > 0)
		{
			if (GroupManager.m_NpcGroupInfo.iNPC_Type != iGroupNpcType)
			{
				npcTable = null;
				npcStringTable = null;
				iGroupNpcType = GroupManager.m_NpcGroupInfo.iNPC_Type;
				cnEvent cnEvent2 = new cnEvent(1, 0);
				cnEvent2[0] = 10;
				cnEvent.SendEvent(cnEvent2);
				NpcTableScript npcTableScript = (NpcTableScript)cnEvent2[0];
				npcTable = (NpcTableElement)npcTableScript.GetAt(0, iGroupNpcType);
				if (npcTable != null)
				{
					npcStringTable = (StringTableElement)npcTableScript.GetAt(1, npcTable.m_iNpcName);
				}
			}
		}
		else
		{
			iGroupNpcType = 0;
		}
	}

	private void SetGroupNpc(Transform npc)
	{
	}

	public void OnOwnGUI()
	{
		if (cnSystemMessageManager.IsSysPopUp())
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		GUI.skin = pMenuSkin;
		GUI.depth = 11;
		int num = 0;
		for (int i = 0; i < GroupManager.m_iGroupSize; i++)
		{
			if (GroupManager.mystatus.iUniqueID != (long)GroupManager.m_sGroupInfo[i].iPCUID)
			{
				RenderRect = WindowRect;
				RenderRect.y += num * 50 + 100;
				DoWindow(i, RenderRect);
				num++;
			}
		}
		if (GroupManager.m_iNpcGroupSize > 0)
		{
			RenderRect = Window2Rect;
			RenderRect.y += GroupManager.m_iGroupSize * 50 + 100;
			DoNpcWindow(RenderRect);
		}
	}

	private void DoNpcWindow(Rect npcRect)
	{
		if (npcTable != null && npcStringTable != null)
		{
			GUI.BeginGroup(npcRect);
			GUI.DrawTexture(Window2Rect, npcBackTexture);
			progress = npcHPRect;
			progress.width *= Mathf.Min(1f, (float)GroupManager.m_NpcGroupInfo.iHP / (float)npcTable.m_iHP);
			GUI.DrawTexture(progress, barTexture);
			GUI.Label(npcNameRect, npcStringTable.m_strName);
			GUI.EndGroup();
		}
	}

	private void DoWindow(int iwindowID, Rect wRect)
	{
		GUI.BeginGroup(wRect);
		Rect windowRect = WindowRect;
		GUI.DrawTexture(windowRect, backTexture);
		GUI.Label(character_nameRect, GroupManager.m_sGroupInfo[iwindowID].szFirstName + " " + GroupManager.m_sGroupInfo[iwindowID].szLastName);
		GUI.Label(character_level_textRect, GroupManager.m_sGroupInfo[iwindowID].iLv.ToString());
		progress = character_hpRect;
		float num = ((!((float)GroupManager.m_sGroupInfo[iwindowID].iHP > (float)GroupManager.m_sGroupInfo[iwindowID].iMaxHP)) ? ((float)GroupManager.m_sGroupInfo[iwindowID].iHP) : ((float)GroupManager.m_sGroupInfo[iwindowID].iMaxHP));
		progress.width *= num / (float)GroupManager.m_sGroupInfo[iwindowID].iMaxHP;
		GUI.DrawTexture(progress, barTexture);
		if (GroupManager.m_sGroupInfo[iwindowID].bNano == 1 && GroupManager.m_sGroupInfo[iwindowID].Nano.iID > 0)
		{
			cnEvent cnEvent2 = new cnEvent(1, 0);
			cnEvent2[0] = 9;
			cnEvent.SendEvent(cnEvent2);
			NanoTableScript nanoTableScript = (NanoTableScript)cnEvent2[0];
			NanoElement nanoElement = (NanoElement)nanoTableScript.GetAt(0, GroupManager.m_sGroupInfo[iwindowID].Nano.iID);
			GUI.DrawTexture(nano_hpFameRect, nanobackTexture);
			Texture iconTexture = AvatarUtil.GetIconTexture(AvatarUtil.GetEquipIconElement(27, GroupManager.m_sGroupInfo[iwindowID].Nano.iSkillID, 0));
			GUI.Label(nano_nameRect, nanoscript.m_pNanoStringData[nanoscript.m_pNanoData[GroupManager.m_sGroupInfo[iwindowID].Nano.iID].m_iNanoName].m_strName);
			progress = nano_hpRect;
			progress.width *= Mathf.Min(1f, (float)GroupManager.m_sGroupInfo[iwindowID].Nano.iStamina / (float)nanoElement.m_iNanoBattery1);
			GUI.DrawTexture(progress, barTexture);
			GUI.DrawTexture(Nano_IconRect, iconTexture);
		}
		GUI.EndGroup();
	}
}

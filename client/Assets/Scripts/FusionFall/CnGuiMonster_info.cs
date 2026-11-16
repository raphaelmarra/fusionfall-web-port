using UnityEngine;

public class CnGuiMonster_info : MonoBehaviour
{
	private enum eABC_WinType
	{
		Win,
		Tie,
		Lose,
		Max
	}

	public GUISkin pMenuSkin;

	public Texture backNpcTexture;

	public Texture backMobTexture;

	public Texture backUserTexture;

	public Texture backNanoTexture;

	public Texture DiskFrontTexture;

	public Texture FreeChatTexture;

	public Texture DangerTexture;

	public Texture[] ABC_Win = new Texture[3];

	public Texture[] ABCIcon = new Texture[3];

	public Texture[] ABCEffect = new Texture[3];

	public Rect ABCIcon_Rect;

	public Rect ABCEffect_Rect;

	public Texture barTexture;

	public Rect WindowUserRect;

	public Rect WindowMobRect;

	public Rect NanoRect;

	private Rect ABC_Rect;

	public Rect name_Rect;

	public string name_String;

	public Rect level_textRect;

	public string level_textString;

	public Rect iconRect;

	public Rect mob_hpRect;

	public Rect hpRect;

	public Rect FreeChatRect;

	public Rect nanoname_Rect;

	public string nanoname;

	public Rect nano_hpRect;

	public Rect nano_SkillRect;

	public Rect mop_SkillRect;

	public float hpValue;

	public float nano_hpValue;

	public Transform InfoAvatar;

	public GameObject UserCamera;

	public Texture Skill_icon;

	public bool RenderNano;

	private bool bFreeChat;

	public AvatarType displaytype;

	private int iStyle;

	private bool bRender;

	private NpcMoveController pViewNpc;

	private Transform myuser;

	private NanoContainer container;

	private int iABC_Type;

	private CnGuiSkillBuffIcon buffIcon;

	private Rect RenderRect;

	private Rect progress;

	public bool InfoRender => bRender;

	public CnGuiMonster_info()
	{
		ref Rect aBCIcon_Rect = ref ABCIcon_Rect;
		aBCIcon_Rect = new Rect(28f, 53f, 21f, 21f);
		ABCIcon_Rect = ABCIcon_Rect;
		ref Rect aBCEffect_Rect = ref ABCEffect_Rect;
		aBCEffect_Rect = new Rect(6f, -13f, 58f, 72f);
		ABCEffect_Rect = ABCEffect_Rect;
		ref Rect windowUserRect = ref WindowUserRect;
		windowUserRect = new Rect(0f, 5f, 255f, 66f);
		WindowUserRect = WindowUserRect;
		ref Rect windowMobRect = ref WindowMobRect;
		windowMobRect = new Rect(0f, 5f, 290f, 66f);
		WindowMobRect = WindowMobRect;
		ref Rect nanoRect = ref NanoRect;
		nanoRect = new Rect(101f, 38f, 154f, 29f);
		NanoRect = NanoRect;
		ref Rect aBC_Rect = ref ABC_Rect;
		aBC_Rect = new Rect(0f, 0f, 0f, 0f);
		ABC_Rect = ABC_Rect;
		ref Rect reference = ref name_Rect;
		reference = new Rect(70f, 0f, 190f, 20f);
		name_Rect = name_Rect;
		name_String = "monster";
		ref Rect reference2 = ref level_textRect;
		reference2 = new Rect(90f, 23f, 60f, 20f);
		level_textRect = level_textRect;
		level_textString = "10";
		ref Rect reference3 = ref iconRect;
		reference3 = new Rect(5f, -3f, 64f, 64f);
		iconRect = iconRect;
		ref Rect reference4 = ref mob_hpRect;
		reference4 = new Rect(58f, 22f, 199f, 4f);
		mob_hpRect = mob_hpRect;
		ref Rect reference5 = ref hpRect;
		reference5 = new Rect(58f, 22f, 186f, 4f);
		hpRect = hpRect;
		ref Rect freeChatRect = ref FreeChatRect;
		freeChatRect = new Rect(3f, 10f, 18f, 14f);
		FreeChatRect = FreeChatRect;
		ref Rect reference6 = ref nanoname_Rect;
		reference6 = new Rect(121f, 35f, 100f, 20f);
		nanoname_Rect = nanoname_Rect;
		nanoname = "nano";
		ref Rect reference7 = ref nano_hpRect;
		reference7 = new Rect(119f, 57f, 104f, 4f);
		nano_hpRect = nano_hpRect;
		ref Rect reference8 = ref nano_SkillRect;
		reference8 = new Rect(226f, 40f, 26f, 26f);
		nano_SkillRect = nano_SkillRect;
		ref Rect reference9 = ref mop_SkillRect;
		reference9 = new Rect(260f, 7f, 26f, 26f);
		mop_SkillRect = mop_SkillRect;
		hpValue = 0.5f;
		nano_hpValue = 1f;
		RenderRect = default;
		RenderRect = RenderRect;
		progress = default;
		progress = progress;
		base._002Ector();
	}

	private void SetAvatar(Transform tr)
	{
		myuser = tr;
		container = myuser.GetComponent(typeof(NanoContainer)) as NanoContainer;
	}

	private void Awake()
	{
		GameObject userCamera = Object.Instantiate((Object)UserCamera) as GameObject;
		UserCamera = userCamera;
		UserCamera.transform.parent = transform;
		buffIcon = GetComponent(typeof(CnGuiSkillBuffIcon)) as CnGuiSkillBuffIcon;
	}

	public void OnOwnGUI()
	{
		if (!bRender)
		{
			GUI.skin = pMenuSkin;
			if (GameCondition.IsEventCondition(eCondition.eC_Combat) && (bool)DangerTexture)
			{
				Rect position = new Rect(Screen.width / 2 - DangerTexture.width / 2, 0f, DangerTexture.width, DangerTexture.height);
				GUI.DrawTexture(position, DangerTexture);
			}
			return;
		}
		GUI.skin = pMenuSkin;
		GUI.depth = 11;
		switch (displaytype)
		{
		case AvatarType.eMOB:
			RenderRect = WindowMobRect;
			RenderRect.x += (float)(Screen.width / 2) - WindowMobRect.width / 2f;
			RenderRect.height += 10f;
			DoWindowMob(RenderRect);
			break;
		case AvatarType.eNPC:
			RenderRect = WindowUserRect;
			RenderRect.x += (float)(Screen.width / 2) - WindowUserRect.width / 2f;
			DoWindowNpc(RenderRect);
			break;
		case AvatarType.eOTHERUSER:
			RenderRect = WindowUserRect;
			RenderRect.x += (float)(Screen.width / 2) - WindowUserRect.width / 2f;
			DoWindowUser(RenderRect);
			break;
		case AvatarType.eUSER:
			break;
		}
	}

	private void DoWindowNpc(Rect nRect)
	{
		GUI.BeginGroup(nRect);
		GUI.skin = pMenuSkin;
		GUI.DrawTexture(WindowUserRect, backNpcTexture);
		GUI.Label(name_Rect, name_String);
		if (pViewNpc != null && pViewNpc.pMobIcon != null)
		{
			GUI.Label(iconRect, pViewNpc.pMobIcon);
		}
		Rect position = new Rect(1f, 49f, 69f, 23f);
		GUI.DrawTexture(position, DiskFrontTexture);
		GUI.EndGroup();
	}

	private void DoWindowMob(Rect nRect)
	{
		if (container == null)
		{
			return;
		}
		GUI.BeginGroup(nRect);
		GUI.DrawTexture(WindowMobRect, backMobTexture);
		Rect position = new Rect(1f, 49f, 69f, 23f);
		GUI.DrawTexture(position, DiskFrontTexture);
		GUI.Label(name_Rect, name_String);
		GUI.Label(level_textRect, level_textString);
		GUI.DrawTexture(ABCEffect_Rect, ABCEffect[iStyle]);
		if (pViewNpc != null && pViewNpc.pMobIcon != null)
		{
			GUI.Label(iconRect, pViewNpc.pMobIcon);
		}
		GUI.DrawTexture(ABCEffect_Rect, ABCEffect[iStyle]);
		GUI.Label(ABCIcon_Rect, ABCIcon[iStyle]);
		progress = mob_hpRect;
		progress.width *= hpValue;
		GUI.DrawTexture(progress, barTexture);
		if (Skill_icon != null)
		{
			GUI.DrawTexture(mop_SkillRect, Skill_icon);
		}
		if ((bool)container.m_pCurNano)
		{
			int style = container.GetStyle();
			if (iStyle == style)
			{
				iABC_Type = 1;
			}
			else if (iStyle - style == 1 || iStyle - style == -2)
			{
				iABC_Type = 0;
			}
			else
			{
				iABC_Type = 2;
			}
			ABC_Rect.width = ABC_Win[iABC_Type].width;
			ABC_Rect.height = ABC_Win[iABC_Type].height;
			GUI.DrawTexture(ABC_Rect, ABC_Win[iABC_Type]);
		}
		GUI.EndGroup();
	}

	private void DoWindowUser(Rect nRect)
	{
		GUI.BeginGroup(nRect);
		GUI.DrawTexture(WindowUserRect, backUserTexture);
		GUI.Label(name_Rect, name_String);
		GUI.Label(level_textRect, level_textString);
		progress = hpRect;
		progress.width *= hpValue;
		GUI.DrawTexture(progress, barTexture);
		AvatarUtil.DrawCamera(iconRect, UserCamera.camera);
		if (bFreeChat)
		{
			GUI.DrawTexture(FreeChatRect, FreeChatTexture);
		}
		if (RenderNano)
		{
			GUI.DrawTexture(NanoRect, backNanoTexture);
			progress = nano_hpRect;
			progress.width *= nano_hpValue;
			GUI.DrawTexture(progress, barTexture);
			GUI.DrawTexture(nano_SkillRect, Skill_icon);
			GUI.Label(nanoname_Rect, nanoname);
		}
		Rect position = new Rect(1f, 49f, 69f, 23f);
		GUI.DrawTexture(position, DiskFrontTexture);
		GUI.EndGroup();
	}

	public void MobInfo(Transform obj)
	{
		if (obj == null)
		{
			bRender = false;
			UserCamera.active = false;
			InfoAvatar = null;
			buffIcon.UpdateIconListForNPC(null);
			return;
		}
		bRender = true;
		Status status = obj.GetComponent(typeof(Status)) as Status;
		if (status.iType == 3)
		{
			buffIcon.UpdateIconListForNPC(obj);
		}
		hpValue = Mathf.Min(1f, (float)status.iCurHP / (float)status.iMaxHP);
		level_textString = status.iLevel.ToString("00");
		if (status.iType == 2)
		{
			NanoContainer nanoContainer = obj.GetComponent(typeof(NanoContainer)) as NanoContainer;
			if ((bool)nanoContainer.m_pCurNano)
			{
				if (!RenderNano)
				{
					InfoAvatar = null;
				}
				else
				{
					Status status2 = nanoContainer.m_pCurNano.GetComponent(typeof(Status)) as Status;
					nano_hpValue = Mathf.Min(1f, (float)status2.iCurHP / (float)status2.iMaxHP);
				}
			}
			else
			{
				RenderNano = false;
			}
		}
		if (InfoAvatar == obj)
		{
			return;
		}
		if ((bool)InfoAvatar)
		{
			PrintName printName = InfoAvatar.GetComponent(typeof(PrintName)) as PrintName;
			if ((bool)printName)
			{
				printName.SetSkillIcon(bFlag: false);
			}
		}
		InfoAvatar = obj;
		if (status.iType == 3)
		{
			UserCamera.active = false;
			name_String = ((PrintName)obj.GetComponent(typeof(PrintName))).GetName();
			pViewNpc = obj.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if (pViewNpc.pTable.m_iNpcType >= 1)
			{
				displaytype = AvatarType.eNPC;
				return;
			}
			iStyle = status.iStyle;
			displaytype = AvatarType.eMOB;
			if (pViewNpc.pTable.m_iActiveSkill1 > 0)
			{
				SkillElement skillElement = (SkillElement)TableContainer.GetTableData(12, 0, pViewNpc.pTable.m_iActiveSkill1);
				IconElement pIconTable = (IconElement)TableContainer.GetTableData(12, 2, skillElement.m_iIcon);
				Skill_icon = AvatarUtil.GetIconTexture(pIconTable);
			}
			else
			{
				Skill_icon = null;
			}
		}
		else if (status.iType == 2)
		{
			UserCamera.active = true;
			cnCharRenderCamera cnCharRenderCamera2 = UserCamera.GetComponent(typeof(cnCharRenderCamera)) as cnCharRenderCamera;
			cnCharRenderCamera2.SetAvatar(obj);
			cnAvatarStatus cnAvatarStatus2 = obj.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
			name_String = cnAvatarStatus2.szFirstName + " " + cnAvatarStatus2.szLastName;
			displaytype = AvatarType.eOTHERUSER;
			bFreeChat = !status.CheckSpecialState(64);
			NanoContainer nanoContainer2 = obj.GetComponent(typeof(NanoContainer)) as NanoContainer;
			if ((bool)nanoContainer2.m_pCurNano)
			{
				RenderNano = true;
				NanoMoveController nanoMoveController = nanoContainer2.m_pCurNano.GetComponent(typeof(NanoMoveController)) as NanoMoveController;
				nanoname = nanoMoveController.m_pStringData.m_strName;
				Status status3 = nanoContainer2.m_pCurNano.GetComponent(typeof(Status)) as Status;
				nano_hpValue = Mathf.Min(1f, (float)status3.iCurHP / (float)status3.iMaxHP);
				SkillElement skillElement2 = (SkillElement)TableContainer.GetTableData(12, 0, nanoContainer2.m_iNanoSkill);
				IconElement pIconTable2 = (IconElement)TableContainer.GetTableData(12, 2, skillElement2.m_iIcon);
				Skill_icon = AvatarUtil.GetIconTexture(pIconTable2);
			}
			else
			{
				RenderNano = false;
			}
		}
	}
}

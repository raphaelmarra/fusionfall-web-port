using UnityEngine;

public class CnGuiCharacter_info : MonoBehaviour
{
	public GUISkin pMenuSkin;

	public Texture DiskFrontTexture;

	public Texture backTexture;

	public Texture combatbackTexture;

	public Texture barTexture;

	public Texture FreeChatTexture;

	public Texture ExpBar;

	public Texture ExpBonusBar;

	public Texture ExpBonusBack;

	public Texture ExpCursor;

	public Rect WindowRect;

	public Rect character_nameRect;

	public string character_nameString;

	public Rect character_level_textRect;

	public string character_level_textString;

	public Rect character_hpRect;

	public float character_hpValue;

	public Rect user_characterRect;

	public Rect FreeChatRect;

	public Transform myuser;

	private Status mystatus;

	private bool bFreeChat;

	private cnOwnAvatarStatus myOwnStatus;

	public GameObject PlayerCamera;

	public GameObject mInventoryManager;

	private InventoryManagerScript mInventoryManagerScript;

	private bool bSetAvatar;

	private bool bBuggyCamera;

	private CnGuiGroup_info groupInfo;

	private CnGuiMonster_info mobInfo;

	private CnGuiSkillBuffIcon buffIcon;

	private CnGuiNano_info nanoInfo;

	private CnGuiWpnOverheat overheat;

	public CnGuiCharacter_info()
	{
		ref Rect windowRect = ref WindowRect;
		windowRect = new Rect(0f, 6f, 255f, 66f);
		WindowRect = WindowRect;
		ref Rect reference = ref character_nameRect;
		reference = new Rect(60f, 1f, 190f, 20f);
		character_nameRect = character_nameRect;
		character_nameString = "firstname";
		ref Rect reference2 = ref character_level_textRect;
		reference2 = new Rect(90f, 24f, 60f, 20f);
		character_level_textRect = character_level_textRect;
		character_level_textString = "01";
		ref Rect reference3 = ref character_hpRect;
		reference3 = new Rect(58f, 23f, 186f, 4f);
		character_hpRect = character_hpRect;
		character_hpValue = 0.5f;
		ref Rect reference4 = ref user_characterRect;
		reference4 = new Rect(7f, 0f, 60f, 60f);
		user_characterRect = user_characterRect;
		ref Rect freeChatRect = ref FreeChatRect;
		freeChatRect = new Rect(3f, 10f, 19f, 14f);
		FreeChatRect = FreeChatRect;
		base._002Ector();
	}

	private void SetAvatar(Transform tr)
	{
		myuser = tr;
		mystatus = myuser.GetComponent(typeof(Status)) as Status;
		cnAvatarStatus cnAvatarStatus2 = myuser.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		character_nameString = cnAvatarStatus2.szFirstName + " " + cnAvatarStatus2.szLastName;
		myOwnStatus = myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		mInventoryManager = GlobalManager.GetManager(11);
		mInventoryManagerScript = (InventoryManagerScript)mInventoryManager.GetComponent(typeof(InventoryManagerScript));
		if (mInventoryManagerScript.OwnAvatar != null)
		{
			Object.Destroy(mInventoryManagerScript.OwnAvatar);
		}
		mInventoryManagerScript.OwnAvatar = null;
		cnEvent sendevent = new cnEvent(11, 15);
		cnEvent.SendEvent(sendevent);
		myuser = mInventoryManagerScript.OwnAvatar.transform;
		PlayerCamera.SendMessage("SetAvatar", mInventoryManagerScript.OwnAvatar.transform);
		if (localized.WpnOverheat == eWpnOverheat.eUse)
		{
			overheat = GetComponent(typeof(CnGuiWpnOverheat)) as CnGuiWpnOverheat;
			if ((bool)overheat)
			{
				overheat.InitOverheat(tr);
			}
		}
		bSetAvatar = false;
	}

	private void Update()
	{
		if ((bool)mystatus)
		{
			character_hpValue = Mathf.Min(1f, (float)mystatus.iCurHP / (float)mystatus.iMaxHP);
			character_level_textString = mystatus.iLevel.ToString("00");
			bFreeChat = !mystatus.CheckSpecialState(64);
		}
		if ((bool)mInventoryManagerScript && mInventoryManagerScript.OwnAvatar == null)
		{
			cnEvent sendevent = new cnEvent(11, 15);
			cnEvent.SendEvent(sendevent);
			myuser = mInventoryManagerScript.OwnAvatar.transform;
			PlayerCamera.SendMessage("SetAvatar", mInventoryManagerScript.OwnAvatar.transform);
		}
	}

	private void Start()
	{
		bBuggyCamera = BuggyCameraFrustum();
		groupInfo = GetComponent(typeof(CnGuiGroup_info)) as CnGuiGroup_info;
		mobInfo = GetComponent(typeof(CnGuiMonster_info)) as CnGuiMonster_info;
		buffIcon = GetComponent(typeof(CnGuiSkillBuffIcon)) as CnGuiSkillBuffIcon;
		nanoInfo = GetComponent(typeof(CnGuiNano_info)) as CnGuiNano_info;
		ref Rect reference = ref user_characterRect;
		reference = new Rect(7f, 0f, 50f, 60f);
	}

	private void Awake()
	{
		GameObject playerCamera = Object.Instantiate((Object)PlayerCamera) as GameObject;
		PlayerCamera = playerCamera;
		PlayerCamera.transform.parent = transform;
	}

	public void OnOwnGUI()
	{
		if (!GameFrame.IsReadyForPlay())
		{
			return;
		}
		if (cnSystemMessageManager.IsSysPopUp())
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		GUI.depth = 10;
		GUI.skin = pMenuSkin;
		if (Event.current.type != EventType.Repaint)
		{
			return;
		}
		if (localized.expBartype == eExpBar.eBarType)
		{
			Rect position = new Rect(0f, 0f, Screen.width, 7f);
			GUI.Label(position, "", pMenuSkin.GetStyle("expbar"));
			if ((bool)myOwnStatus)
			{
				float num = Mathf.Max(0f, Mathf.Min(1f, (float)myOwnStatus.iFusionMatter / (float)myOwnStatus.iMaxFusionMatter));
				if (myOwnStatus.iFatigureValue > 0)
				{
					float num2 = Mathf.Max(0f, Mathf.Min(1f, (float)(myOwnStatus.iFusionMatter + myOwnStatus.iFatigureValue) / (float)myOwnStatus.iMaxFusionMatter));
					Rect rect = new Rect(7f, 1f, Screen.width - 14, 3f);
					Rect position2 = rect;
					position2.width *= num2;
					float a = position2.width + position2.x;
					GUI.DrawTexture(position2, ExpBonusBack);
					position2 = rect;
					position2.width *= num;
					GUI.DrawTexture(position2, ExpBonusBar);
					Rect position3 = new Rect(Mathf.Max(7f, Mathf.Min(a, Screen.width - 7 - 2)), 0f, 3f, 5f);
					GUI.DrawTexture(position3, ExpCursor);
				}
				else
				{
					Rect rect2 = new Rect(7f, 1f, Screen.width - 14, 3f);
					Rect position4 = rect2;
					position4.width *= num;
					GUI.DrawTexture(position4, ExpBar);
				}
			}
		}
		GUI.DrawTexture(WindowRect, backTexture);
		GUI.Label(character_nameRect, character_nameString);
		GUI.Label(character_level_textRect, character_level_textString);
		Rect position5 = character_hpRect;
		position5.width *= character_hpValue;
		GUI.DrawTexture(position5, barTexture);
		if (!bBuggyCamera)
		{
			AvatarUtil.DrawCamera(user_characterRect, PlayerCamera.camera);
		}
		Rect position6 = new Rect(1f, 49f, 69f, 23f);
		GUI.DrawTexture(position6, DiskFrontTexture);
		if (bFreeChat)
		{
			GUI.DrawTexture(FreeChatRect, FreeChatTexture);
		}
		GUI.enabled = true;
		GUI.color = Color.white;
		buffIcon.OnOwnGUI();
		GUI.enabled = true;
		GUI.color = Color.white;
		nanoInfo.OnOwnGUI();
		GUI.enabled = true;
		GUI.color = Color.white;
		mobInfo.OnOwnGUI();
		GUI.enabled = true;
		GUI.color = Color.white;
		groupInfo.OnOwnGUI();
		if (localized.WpnOverheat == eWpnOverheat.eUse)
		{
			GUI.enabled = true;
			GUI.color = Color.white;
			overheat.OnOwnGUI();
		}
	}

	private bool BuggyCameraFrustum()
	{
		if (SystemInfo.graphicsDeviceVersion == "OpenGL 1.2 [1.2 APPLE-1.5.24]" && SystemInfo.graphicsDeviceName == "Intel GMA X3100 OpenGL Engine")
		{
			return true;
		}
		return false;
	}
}

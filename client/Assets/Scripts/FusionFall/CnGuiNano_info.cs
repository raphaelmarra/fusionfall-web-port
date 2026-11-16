using UnityEngine;

public class CnGuiNano_info : MonoBehaviour
{
	public Texture backTexture;

	public Texture barTexture;

	public GUISkin pMenuSkin;

	public Rect WindowRect;

	public Rect RenderRect;

	public Rect nano_info_picRect;

	public Texture pImage;

	public Rect nano_namo_textRect;

	public string nano_namo_textString;

	public Rect nano_hpRect;

	public float nano_hpValue;

	public Transform myuser;

	private NanoContainer container;

	private cnOwnAvatarStatus ownstatus;

	private cnAvatarStatus avstatus;

	private int iNanoID;

	private int iNanoSkillID;

	private bool bActiveSkill;

	public Texture[] CoolTime;

	public Texture CoolTime_00;

	private Rect progress;

	public CnGuiNano_info()
	{
		ref Rect windowRect = ref WindowRect;
		windowRect = new Rect(0f, 0f, 154f, 29f);
		WindowRect = WindowRect;
		ref Rect renderRect = ref RenderRect;
		renderRect = new Rect(101f, 42f, 154f, 29f);
		RenderRect = RenderRect;
		ref Rect reference = ref nano_info_picRect;
		reference = new Rect(125f, 2f, 26f, 26f);
		nano_info_picRect = nano_info_picRect;
		ref Rect reference2 = ref nano_namo_textRect;
		reference2 = new Rect(20f, 0f, 100f, 20f);
		nano_namo_textRect = nano_namo_textRect;
		nano_namo_textString = "nano name";
		ref Rect reference3 = ref nano_hpRect;
		reference3 = new Rect(18f, 19f, 104f, 4f);
		nano_hpRect = nano_hpRect;
		nano_hpValue = 0.5f;
		iNanoID = -1;
		iNanoSkillID = -1;
		CoolTime = new Texture[7];
		progress = default;
		progress = progress;
		base._002Ector();
	}

	private void SetAvatar(Transform tr)
	{
		myuser = tr;
		container = myuser.GetComponent(typeof(NanoContainer)) as NanoContainer;
		ownstatus = myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		avstatus = myuser.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
	}

	private void Update()
	{
		if ((bool)container && (bool)container.m_pCurNano)
		{
			Status status = container.m_pCurNano.GetComponent(typeof(Status)) as Status;
			nano_hpValue = Mathf.Max(0f, Mathf.Min(1f, (float)status.iCurHP / (float)status.iMaxHP));
			if (nano_hpValue <= 0.15f)
			{
				cnFirstUseSysManager.CheckCondition(1);
			}
			if (iNanoID != status.iID || (iNanoID == status.iID && iNanoSkillID != ownstatus.aNanoBank[iNanoID].iSkillID))
			{
				iNanoID = status.iID;
				NanoMoveController nanoMoveController = container.m_pCurNano.GetComponent(typeof(NanoMoveController)) as NanoMoveController;
				nano_namo_textString = nanoMoveController.m_pStringData.m_strName;
				iNanoSkillID = ownstatus.aNanoBank[iNanoID].iSkillID;
				SkillElement skillElement = (SkillElement)TableContainer.GetTableData(12, 0, ownstatus.aNanoBank[iNanoID].iSkillID);
				bActiveSkill = skillElement.m_iBatteryDrainType == 1;
				IconElement pIconTable = (IconElement)TableContainer.GetTableData(12, 2, skillElement.m_iIcon);
				pImage = AvatarUtil.GetIconTexture(pIconTable);
			}
		}
		else
		{
			iNanoID = -1;
		}
	}

	public void OnOwnGUI()
	{
		if (!(container == null) && (!container || !(container.m_pCurNano == null)))
		{
			GUI.skin = pMenuSkin;
			GUI.depth = 11;
			DoWindow(RenderRect);
		}
	}

	private void DoWindow(Rect nRect)
	{
		if (avstatus == null)
		{
			return;
		}
		GUI.BeginGroup(nRect);
		GUI.DrawTexture(WindowRect, backTexture);
		GUI.Label(nano_info_picRect, pImage);
		if (bActiveSkill && GameCondition.IsCoolTime(6 + avstatus.iCurActiveNanoSlot))
		{
			float num = Time.time - GameCondition.GetCoolTime(6 + avstatus.iCurActiveNanoSlot);
			float coolTimeMax = GameCondition.GetCoolTimeMax(6 + avstatus.iCurActiveNanoSlot);
			num = coolTimeMax - num;
			int num2 = Mathf.Min(7, Mathf.FloorToInt(num * 7f / coolTimeMax)) - 1;
			float num3 = num * 360f / coolTimeMax;
			float num4 = num3 - (float)(num2 * 45);
			Rect position = nano_info_picRect;
			position.x--;
			if (num3 > 45f && num2 >= 0)
			{
				Vector2 pivotPoint = new Vector2(position.x + position.width * 0.5f, position.y + position.height * 0.5f);
				GUIUtility.RotateAroundPivot(num4 - 45f, pivotPoint);
				GUI.DrawTexture(position, CoolTime[Mathf.Min(6, num2 + 1)]);
				GUIUtility.RotateAroundPivot(0f - (num4 - 45f), pivotPoint);
				GUI.DrawTexture(position, CoolTime[Mathf.Max(1, num2)]);
			}
			else
			{
				Vector2 pivotPoint2 = new Vector2(position.x + position.width * 0.5f, position.y + position.height * 0.5f);
				int num5 = Mathf.FloorToInt(num4 / 5f);
				for (int i = 0; i < num5; i++)
				{
					GUIUtility.RotateAroundPivot(i * 5, pivotPoint2);
					GUI.DrawTexture(position, CoolTime_00);
					GUIUtility.RotateAroundPivot(-i * 5, pivotPoint2);
				}
			}
		}
		GUI.Label(nano_namo_textRect, nano_namo_textString);
		progress = nano_hpRect;
		progress.width *= nano_hpValue;
		GUI.DrawTexture(progress, barTexture);
		GUI.EndGroup();
	}
}

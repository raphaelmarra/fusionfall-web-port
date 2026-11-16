using UnityEngine;

public class CnGuiWpnOverheat : MonoBehaviour
{
	public GUISkin curSkin;

	private Transform myuser;

	private cnAvatarAttack avattack;

	private cnAvatarStatus avstatus;

	private int iOverheatMax;

	private float fOverheatRatio;

	public Texture texOverheatNormal;

	public void InitOverheat(Transform user)
	{
		myuser = user;
		avattack = user.GetComponent(typeof(cnAvatarAttack)) as cnAvatarAttack;
		avstatus = user.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
	}

	private void Update()
	{
		if (localized.local != eLocal.KOREA || !avattack || !avstatus)
		{
			return;
		}
		if (avstatus.iEquipSlot[0] > 0)
		{
			if (GameCondition.IsCoolTime(17))
			{
				avattack.fMainWpnOverheat += Time.deltaTime * (float)avattack.pMainWpnOverheat.m_iUseCool;
			}
			else
			{
				avattack.fMainWpnOverheat += Time.deltaTime * (float)avattack.pMainWpnOverheat.m_iUnuseCool;
			}
			if (avattack.fMainWpnOverheat < 0f)
			{
				avattack.fMainWpnOverheat = 0f;
			}
			if (avattack.pMainWpnOverheat != null)
			{
				iOverheatMax = avattack.pMainWpnOverheat.m_iOverheatMax;
			}
			else
			{
				fOverheatRatio = 0f;
			}
			fOverheatRatio = Mathf.Min(1f, avattack.fMainWpnOverheat / (float)avattack.pMainWpnOverheat.m_iOverheatMax);
		}
		else
		{
			fOverheatRatio = 0f;
		}
		if (avstatus.iEquipSlot[7] > 0)
		{
			avattack.fSubWpnOverheat += Time.deltaTime * (float)avattack.pSubWpnOverheat.m_iUnuseCool;
			if (avattack.fSubWpnOverheat < 0f)
			{
				avattack.fSubWpnOverheat = 0f;
			}
		}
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
		GUI.skin = curSkin;
		if (Event.current.type == EventType.Repaint && fOverheatRatio > 0f)
		{
			Rect position = new Rect(Screen.width / 2 - 60, Screen.height / 2, 17f, 86f);
			GUI.Label(position, "", "OverheatBG");
			if (fOverheatRatio == 1f)
			{
				Rect position2 = new Rect(Screen.width / 2 - 61, Screen.height / 2 - 4, 22f, 95f);
				GUI.Label(position2, "", "OverheatMax");
				return;
			}
			Rect position3 = new Rect(Screen.width / 2 - 53, Screen.height / 2 + 4, 6f, 80f);
			position3.height *= fOverheatRatio;
			position3.y += 80f - position3.height;
			GUI.DrawTexture(position3, texOverheatNormal);
		}
	}
}

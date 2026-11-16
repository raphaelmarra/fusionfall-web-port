using UnityEngine;

public class FloatingPoint : ScriptableObject
{
	public enum Owner
	{
		eUSER,
		eMOB,
		eMAX
	}

	public enum Type
	{
		eDamage,
		eDotDamage,
		eHeal,
		eSkillDamage,
		eCorruptDamageWin,
		eCorruptDamageLose,
		eMegaDamage,
		eCritical,
		eMAX
	}

	private static Color[,] FontColor;

	private static float[] MaxTime;

	private int iOwnerType;

	private int iDamageType;

	private string strValue;

	private float fStartTime;

	private Vector3 Position;

	private Vector3 kScreenPos;

	static FloatingPoint()
	{
		Color[,] array = new Color[2, 8];
		Color color = new Color(1f, 0f, 0f);
		array[0, 0] = color;
		Color color2 = new Color(1f, 0f, 0f);
		array[0, 1] = color2;
		Color color3 = new Color(0.2f, 0.9f, 0f);
		array[0, 2] = color3;
		Color color4 = new Color(1f, 1f, 1f);
		array[0, 3] = color4;
		Color color5 = new Color(0.2f, 0.9f, 0f);
		array[0, 4] = color5;
		Color color6 = new Color(1f, 0f, 0f);
		array[0, 5] = color6;
		Color color7 = new Color(1f, 0.5f, 0.5f);
		array[0, 6] = color7;
		Color color8 = new Color(1f, 0f, 0f);
		array[0, 7] = color8;
		Color color9 = new Color(0.2f, 0.4f, 1f);
		array[1, 0] = color9;
		Color color10 = new Color(0.2f, 0.4f, 1f);
		array[1, 1] = color10;
		Color color11 = new Color(0.2f, 0.9f, 0f);
		array[1, 2] = color11;
		Color color12 = new Color(0f, 0.8f, 1f);
		array[1, 3] = color12;
		Color color13 = new Color(0.2f, 0.9f, 0f);
		array[1, 4] = color13;
		Color color14 = new Color(1f, 0f, 0f);
		array[1, 5] = color14;
		Color color15 = new Color(0.2f, 0.4f, 1f);
		array[1, 6] = color15;
		Color color16 = new Color(1f, 0.6f, 0f);
		array[1, 7] = color16;
		FontColor = array;
		MaxTime = new float[8] { 1.5f, 1f, 1f, 2f, 1f, 1f, 1f, 2f };
	}

	public bool Create(Transform TOwner, int iType, int iValue)
	{
		if (TOwner == null)
		{
			return false;
		}
		Status status = TOwner.GetComponent(typeof(Status)) as Status;
		if (status == null)
		{
			return false;
		}
		if (status.iType == 2 || status.iType == 1)
		{
			iOwnerType = 0;
		}
		else
		{
			iOwnerType = 1;
		}
		Vector3 position = TOwner.position;
		CharacterController characterController = TOwner.GetComponent(typeof(CharacterController)) as CharacterController;
		if (characterController != null)
		{
			position.y += characterController.height;
		}
		else
		{
			NpcMoveController npcMoveController = TOwner.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if ((bool)npcMoveController)
			{
				position.y += npcMoveController.fHeight;
			}
		}
		Position = position;
		iDamageType = iType;
		if (iDamageType == 2)
		{
			if (iValue <= 0)
			{
				return false;
			}
			strValue = "+" + iValue;
		}
		else if (iDamageType == 1)
		{
			if (iValue <= -2)
			{
				strValue = TextManager.GetStr("Protected");
			}
			else
			{
				strValue = "-" + iValue;
			}
		}
		else
		{
			switch (iValue)
			{
			case -3:
				strValue = "";
				break;
			case -2:
				strValue = TextManager.GetStr("Protected");
				break;
			case -1:
				strValue = TextManager.GetStr("Miss");
				break;
			case 0:
				strValue = "Block";
				break;
			default:
				strValue = iValue.ToString();
				break;
			}
		}
		fStartTime = Time.time;
		return true;
	}

	public bool Update()
	{
		if (!(Time.time - fStartTime <= MaxTime[iDamageType]) || strValue == null)
		{
			return false;
		}
		kScreenPos = Camera.main.WorldToScreenPoint(Position);
		kScreenPos.x -= strValue.Length * 4;
		kScreenPos.y = Camera.main.pixelHeight - kScreenPos.y;
		float num = Time.time - fStartTime;
		int num2 = ((iOwnerType == 1) ? 1 : (-1));
		switch (iDamageType)
		{
		case 2:
			kScreenPos.y += num * 40f;
			break;
		case 1:
			kScreenPos.y -= num * 40f;
			break;
		default:
		{
			float num3 = -2f + 3f * num / MaxTime[iDamageType];
			kScreenPos.y += num3 * num * 40f;
			kScreenPos.x += (float)num2 * num * 40f;
			break;
		}
		}
		return true;
	}

	public void Draw()
	{
		GUI.depth = 1000;
		if (kScreenPos.x > 0f && kScreenPos.y > 0f && kScreenPos.x < (float)Screen.width && kScreenPos.y < (float)Screen.height)
		{
			GUI.color = FontColor[iOwnerType, iDamageType];
			Rect position = new Rect(kScreenPos.x, kScreenPos.y, 100f, 24f);
			GUI.Label(position, strValue);
		}
	}
}

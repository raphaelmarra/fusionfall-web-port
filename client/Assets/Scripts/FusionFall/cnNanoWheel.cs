using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class cnNanoWheel : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated115 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated542
		{
			internal int _003C423_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated543
		{
			internal NanoElement _003C424_003Anano_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated544
		{
			internal IconElement _003C425_003Anicon_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated545
		{
			internal int _003C426_003Ananoskill_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated546
		{
			internal SkillElement _003C427_003Askillel_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated547
		{
			internal IconElement _003C428_003Askillicon_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated548
		{
			internal string _003C429_003Aname1_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated549
		{
			internal AssetLoader.ResultHolder _003C430_003Arh_003E;
		}

		internal cnNanoWheel _003C116_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated544 _003C116_003Ascope425_003E;

		internal _003C_003Ec__CompilerGenerated543 _003C116_003Ascope424_003E;

		internal _003C_003Ec__CompilerGenerated549 _003C116_003Ascope430_003E;

		internal _003C_003Ec__CompilerGenerated542 _003C116_003Ascope423_003E;

		internal _003C_003Ec__CompilerGenerated548 _003C116_003Ascope429_003E;

		internal _003C_003Ec__CompilerGenerated546 _003C116_003Ascope427_003E;

		internal _003C_003Ec__CompilerGenerated547 _003C116_003Ascope428_003E;

		internal _003C_003Ec__CompilerGenerated545 _003C116_003Ascope426_003E;

		object IEnumerator<object>.Current
		{
			get
			{
				if (_0024PC <= 0)
				{
					throw new InvalidOperationException();
				}
				return _0024current;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				if (_0024PC <= 0)
				{
					throw new InvalidOperationException();
				}
				return _0024current;
			}
		}

		public _003C_003Ec__CompilerGenerated115(int _0024PC, cnNanoWheel parent)
		{
			this._0024PC = _0024PC;
			_003C116_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
				case 1:
					if (_003C116_003A_003C_003ETHIS_003E.bcheck)
					{
						_0024current = 0;
						_0024PC = 1;
						break;
					}
					_003C116_003A_003C_003ETHIS_003E.bcheck = true;
					_ = 381;
					_003C116_003Ascope423_003E = new _003C_003Ec__CompilerGenerated542();
					_003C116_003Ascope423_003E._003C423_003Ai_003E = 0;
					goto IL_05ac;
				case 2:
					if (_003C116_003Ascope430_003E._003C430_003Arh_003E.result != null)
					{
						_003C116_003A_003C_003ETHIS_003E.NanoIcon[_003C116_003Ascope423_003E._003C423_003Ai_003E] = _003C116_003Ascope430_003E._003C430_003Arh_003E.result as Texture;
					}
					else
					{
						_003C116_003A_003C_003ETHIS_003E.NanoIcon[_003C116_003Ascope423_003E._003C423_003Ai_003E] = null;
					}
					_003C116_003Ascope429_003E._003C429_003Aname1_003E = AvatarUtil.GetIconName(_003C116_003Ascope428_003E._003C428_003Askillicon_003E);
					_003C116_003Ascope430_003E._003C430_003Arh_003E.result = null;
					_0024current = AssetLoader.RequestLoad("Icons/" + _003C116_003Ascope429_003E._003C429_003Aname1_003E + ".png", typeof(Texture), _003C116_003Ascope430_003E._003C430_003Arh_003E);
					_0024PC = 3;
					break;
				case 3:
					if (_003C116_003Ascope430_003E._003C430_003Arh_003E.result != null)
					{
						_003C116_003A_003C_003ETHIS_003E.SkillIcon[_003C116_003Ascope423_003E._003C423_003Ai_003E] = _003C116_003Ascope430_003E._003C430_003Arh_003E.result as Texture;
					}
					else
					{
						_003C116_003A_003C_003ETHIS_003E.SkillIcon[_003C116_003Ascope423_003E._003C423_003Ai_003E] = null;
					}
					goto IL_0599;
				default:
					{
						return false;
					}
					IL_05ac:
					if (_003C116_003Ascope423_003E._003C423_003Ai_003E < 3)
					{
						if (_003C116_003A_003C_003ETHIS_003E.nanoids[_003C116_003Ascope423_003E._003C423_003Ai_003E] != _003C116_003A_003C_003ETHIS_003E.ownstatus.iNanoSlot[_003C116_003Ascope423_003E._003C423_003Ai_003E] || (_003C116_003A_003C_003ETHIS_003E.nanoids[_003C116_003Ascope423_003E._003C423_003Ai_003E] == _003C116_003A_003C_003ETHIS_003E.ownstatus.iNanoSlot[_003C116_003Ascope423_003E._003C423_003Ai_003E] && _003C116_003A_003C_003ETHIS_003E.nanoskillids[_003C116_003Ascope423_003E._003C423_003Ai_003E] != _003C116_003A_003C_003ETHIS_003E.ownstatus.aNanoBank[_003C116_003A_003C_003ETHIS_003E.nanoids[_003C116_003Ascope423_003E._003C423_003Ai_003E]].iSkillID))
						{
							_003C116_003A_003C_003ETHIS_003E.nanoids[_003C116_003Ascope423_003E._003C423_003Ai_003E] = _003C116_003A_003C_003ETHIS_003E.ownstatus.iNanoSlot[_003C116_003Ascope423_003E._003C423_003Ai_003E];
							if (_003C116_003A_003C_003ETHIS_003E.nanoids[_003C116_003Ascope423_003E._003C423_003Ai_003E] > 0)
							{
								_ = 382;
								_003C116_003Ascope424_003E = new _003C_003Ec__CompilerGenerated543();
								_003C116_003Ascope424_003E._003C424_003Anano_003E = (NanoElement)TableContainer.GetTableData(9, 0, _003C116_003A_003C_003ETHIS_003E.nanoids[_003C116_003Ascope423_003E._003C423_003Ai_003E]);
								_003C116_003A_003C_003ETHIS_003E.nanostyle[_003C116_003Ascope423_003E._003C423_003Ai_003E] = _003C116_003Ascope424_003E._003C424_003Anano_003E.m_iStyle;
								_003C116_003A_003C_003ETHIS_003E.nanoMaxStamina[_003C116_003Ascope423_003E._003C423_003Ai_003E] = _003C116_003Ascope424_003E._003C424_003Anano_003E.m_iNanoBattery1;
								_ = 383;
								_003C116_003Ascope425_003E = new _003C_003Ec__CompilerGenerated544();
								_003C116_003Ascope425_003E._003C425_003Anicon_003E = (IconElement)TableContainer.GetTableData(9, 3, _003C116_003Ascope424_003E._003C424_003Anano_003E.m_iIcon1);
								_ = 384;
								_003C116_003Ascope426_003E = new _003C_003Ec__CompilerGenerated545();
								_003C116_003Ascope426_003E._003C426_003Ananoskill_003E = _003C116_003A_003C_003ETHIS_003E.ownstatus.aNanoBank[_003C116_003A_003C_003ETHIS_003E.nanoids[_003C116_003Ascope423_003E._003C423_003Ai_003E]].iSkillID;
								_003C116_003A_003C_003ETHIS_003E.nanoskillids[_003C116_003Ascope423_003E._003C423_003Ai_003E] = _003C116_003Ascope426_003E._003C426_003Ananoskill_003E;
								_ = 385;
								_003C116_003Ascope427_003E = new _003C_003Ec__CompilerGenerated546();
								_003C116_003Ascope427_003E._003C427_003Askillel_003E = (SkillElement)TableContainer.GetTableData(12, 0, _003C116_003Ascope426_003E._003C426_003Ananoskill_003E);
								_003C116_003A_003C_003ETHIS_003E.ActiveSkill[_003C116_003Ascope423_003E._003C423_003Ai_003E] = _003C116_003Ascope427_003E._003C427_003Askillel_003E.m_iBatteryDrainType == 1;
								_ = 386;
								_003C116_003Ascope428_003E = new _003C_003Ec__CompilerGenerated547();
								_003C116_003Ascope428_003E._003C428_003Askillicon_003E = (IconElement)TableContainer.GetTableData(12, 2, _003C116_003Ascope427_003E._003C427_003Askillel_003E.m_iIcon);
								_ = 387;
								_003C116_003Ascope429_003E = new _003C_003Ec__CompilerGenerated548();
								_003C116_003Ascope429_003E._003C429_003Aname1_003E = AvatarUtil.GetIconName(_003C116_003Ascope425_003E._003C425_003Anicon_003E);
								_ = 388;
								_003C116_003Ascope430_003E = new _003C_003Ec__CompilerGenerated549();
								_003C116_003Ascope430_003E._003C430_003Arh_003E = new AssetLoader.ResultHolder();
								_0024current = AssetLoader.RequestLoad("Icons/" + _003C116_003Ascope429_003E._003C429_003Aname1_003E + ".png", typeof(Texture), _003C116_003Ascope430_003E._003C430_003Arh_003E);
								_0024PC = 2;
								break;
							}
							_003C116_003A_003C_003ETHIS_003E.SkillIcon[_003C116_003Ascope423_003E._003C423_003Ai_003E] = null;
							_003C116_003A_003C_003ETHIS_003E.NanoIcon[_003C116_003Ascope423_003E._003C423_003Ai_003E] = null;
							_003C116_003A_003C_003ETHIS_003E.nanostyle[_003C116_003Ascope423_003E._003C423_003Ai_003E] = -1;
							_003C116_003A_003C_003ETHIS_003E.nanoMaxStamina[_003C116_003Ascope423_003E._003C423_003Ai_003E] = 0f;
							_003C116_003A_003C_003ETHIS_003E.ActiveSkill[_003C116_003Ascope423_003E._003C423_003Ai_003E] = false;
						}
						goto IL_0599;
					}
					_003C116_003A_003C_003ETHIS_003E.bcheck = false;
					_0024PC = -1;
					goto default;
					IL_0599:
					_003C116_003Ascope423_003E._003C423_003Ai_003E++;
					goto IL_05ac;
				}
				return true;
			}
			catch
			{
				//try-fault
				Dispose();
				throw;
			}
		}

		public void Dispose()
		{
			switch (_0024PC)
			{
			case 0:
			case 1:
			case 2:
			case 3:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	public GUISkin pMenuSkin;

	public Rect WindowRect;

	public Texture backTexture;

	public Texture SkillBack;

	public Texture[] ABCIcon;

	public Texture[] ABCBack;

	public Texture[] SlotIcon;

	public Texture[] CoolTime;

	public Texture CoolTime_00;

	public Texture NanoSBar;

	public Texture R_Bar;

	public Texture BoostCount;

	public Texture PotionCount;

	public Rect[] ABCIconRect;

	public Rect[] SlotIconRect;

	public Rect[] ABCBackRect;

	public Rect[] NanoRect;

	public bool bRender;

	public Texture[] NanoIcon;

	public Rect[] SkillRect;

	public Texture[] SkillIcon;

	private Transform myuser;

	private cnOwnAvatarStatus ownstatus;

	private cnAvatarStatus status;

	private int[] nanoids;

	private int[] nanoskillids;

	private int[] nanostyle;

	private bool bActive;

	private float[] nanoMaxStamina;

	private bool[] ActiveSkill;

	private float[] nanoStaminaRemain;

	public Texture[] ABCGumBall;

	private bool[] GumBallEnabled;

	private int[] GumBallType;

	public Rect[] GumBallRect;

	private bool bcheck;

	private GUIStyle MenuCenterBox3;

	private Color BatteryColor;

	private Rect RenderRect;

	private Rect RenderRect2;

	private Rect nnRect;

	public cnNanoWheel()
	{
		ref Rect windowRect = ref WindowRect;
		windowRect = new Rect(0f, 0f, 223f, 37f);
		WindowRect = WindowRect;
		ABCIcon = new Texture[3];
		ABCBack = new Texture[3];
		SlotIcon = new Texture[3];
		CoolTime = new Texture[7];
		ABCIconRect = new Rect[3]
		{
			new Rect(50f, 35f, 15f, 15f),
			new Rect(127f, 35f, 15f, 15f),
			new Rect(204f, 35f, 15f, 15f)
		};
		SlotIconRect = new Rect[3]
		{
			new Rect(18f, 75f, 36f, 36f),
			new Rect(96f, 75f, 36f, 36f),
			new Rect(172f, 75f, 36f, 36f)
		};
		ABCBackRect = new Rect[3]
		{
			new Rect(7f, 16f, 56f, 72f),
			new Rect(83f, 16f, 56f, 72f),
			new Rect(160f, 16f, 56f, 72f)
		};
		NanoRect = new Rect[3]
		{
			new Rect(8f, 20f, 64f, 64f),
			new Rect(85f, 20f, 64f, 64f),
			new Rect(162f, 20f, 64f, 64f)
		};
		bRender = true;
		NanoIcon = new Texture[3];
		SkillRect = new Rect[3]
		{
			new Rect(-5f, 5f, 26f, 26f),
			new Rect(72f, 5f, 26f, 26f),
			new Rect(149f, 5f, 26f, 26f)
		};
		SkillIcon = new Texture[3];
		nanoids = new int[3];
		nanoskillids = new int[3];
		nanostyle = new int[3];
		nanoMaxStamina = new float[3];
		ActiveSkill = new bool[3];
		nanoStaminaRemain = new float[3];
		ABCGumBall = new Texture[3];
		GumBallEnabled = new bool[3];
		GumBallType = new int[3];
		GumBallRect = new Rect[3]
		{
			new Rect(7f, 30f, 71f, 104f),
			new Rect(83f, 30f, 71f, 104f),
			new Rect(160f, 30f, 71f, 104f)
		};
		RenderRect = default;
		RenderRect = RenderRect;
		RenderRect2 = default;
		RenderRect2 = RenderRect2;
		nnRect = default;
		nnRect = nnRect;
		base._002Ector();
	}

	private void SetAvatar(Transform tr)
	{
		myuser = tr;
		ownstatus = myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		status = myuser.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		for (int i = 0; i < 3; i++)
		{
			nanoids[i] = 0;
			NanoIcon[i] = null;
			SkillIcon[i] = null;
			ActiveSkill[i] = false;
			GumBallEnabled[i] = false;
			GumBallType[i] = 0;
		}
		CheckNanoIcon();
	}

	public void CheckNanoIcon()
	{
		if (!(ownstatus == null))
		{
			StartCoroutine("CheckIcons");
		}
	}

	private IEnumerator CheckIcons()
	{
		_ = 380;
		_003C_003Ec__CompilerGenerated115 obj = new _003C_003Ec__CompilerGenerated115(0, this);
		return obj;
	}

	private void Start()
	{
		MenuCenterBox3 = pMenuSkin.GetStyle("centerbox3");
	}

	private void Update()
	{
		if ((bool)ownstatus && ((ownstatus.iBatteryNano < 100 && ownstatus.iBatteryNano > 0) || (ownstatus.iBatteryWpn > 0 && ownstatus.iBatteryWpn < 100)))
		{
			BatteryColor = Color.red;
		}
		else
		{
			BatteryColor = Color.white;
		}
		for (int i = 0; i < 3; i++)
		{
			if ((bool)NanoIcon[i])
			{
				nanoStaminaRemain[i] = Mathf.Min(1f, Mathf.Max(0f, (float)ownstatus.aNanoBank[nanoids[i]].iStamina / nanoMaxStamina[i]));
			}
			else
			{
				nanoStaminaRemain[i] = 1f;
			}
		}
	}

	public void OnOwnGUI()
	{
		if (!bRender || ownstatus == null || Event.current.type != EventType.Repaint)
		{
			return;
		}
		GUI.skin = pMenuSkin;
		RenderRect = WindowRect;
		RenderRect.x = (float)Screen.width - WindowRect.width - 20f;
		RenderRect.y = (float)Screen.height - WindowRect.height - 64f - 10f;
		RenderRect.height += 64f;
		GUI.depth = 11;
		DoWindow(RenderRect);
		RenderRect.x -= 81f;
		RenderRect.y = Screen.height - 85;
		RenderRect.width = 76f;
		RenderRect.height = 29f;
		RenderRect2 = RenderRect;
		RenderRect2.x += 12f;
		RenderRect2.y += 8f;
		if (ownstatus.iBatteryNano > 0)
		{
			if (ownstatus.iBatteryNano < 100)
			{
				GUI.color = BatteryColor;
			}
			else
			{
				GUI.color = Color.white;
			}
			GUI.DrawTexture(RenderRect, PotionCount);
			GUI.Label(RenderRect2, ownstatus.iBatteryNano.ToString("0000"), MenuCenterBox3);
			GUI.color = Color.white;
		}
		RenderRect.y += 35f;
		RenderRect2.y += 35f;
		if (ownstatus.iBatteryWpn > 0)
		{
			if (ownstatus.iBatteryWpn < 100)
			{
				GUI.color = BatteryColor;
			}
			else
			{
				GUI.color = Color.white;
			}
			GUI.DrawTexture(RenderRect, BoostCount);
			GUI.Label(RenderRect2, ownstatus.iBatteryWpn.ToString("0000"), MenuCenterBox3);
			GUI.color = Color.white;
		}
	}

	private void DoWindow(Rect nRect)
	{
		GUI.BeginGroup(nRect);
		Rect windowRect = WindowRect;
		windowRect.y += 64f;
		GUI.DrawTexture(windowRect, backTexture);
		for (int i = 0; i < 3; i++)
		{
			if ((bool)NanoIcon[i])
			{
				if (GumBallEnabled[i])
				{
					GUI.DrawTexture(GumBallRect[i], ABCGumBall[nanostyle[i]]);
				}
				GUI.DrawTexture(ABCBackRect[i], ABCBack[nanostyle[i]]);
				if (nanoStaminaRemain[i] < 0.2f && i != status.iCurActiveNanoSlot)
				{
					nnRect = NanoRect[i];
					float num = 24f + (nnRect.height - 24f) * nanoStaminaRemain[i] / 0.2f;
					nnRect.y += nnRect.height - num;
					nnRect.height = num;
					GUI.BeginGroup(nnRect);
					nnRect.x = 0f;
					nnRect.y = 0f;
					nnRect.height = NanoRect[i].height;
					GUI.Label(nnRect, NanoIcon[i]);
					GUI.EndGroup();
				}
				else
				{
					GUI.Label(NanoRect[i], NanoIcon[i]);
				}
				if (i != status.iCurActiveNanoSlot && nanoStaminaRemain[i] < 0.99f)
				{
					nnRect = NanoRect[i];
					nnRect.x += 14f;
					nnRect.y -= 3f;
					nnRect.width = 42f;
					nnRect.height = 6f;
					GUI.DrawTexture(nnRect, NanoSBar);
					nnRect.width = 40f * nanoStaminaRemain[i];
					nnRect.x++;
					nnRect.y++;
					nnRect.height = 4f;
					GUI.DrawTexture(nnRect, R_Bar);
				}
				GUI.DrawTexture(ABCBackRect[i], ABCBack[nanostyle[i]]);
				GUI.DrawTexture(ABCIconRect[i], ABCIcon[nanostyle[i]]);
			}
			if ((bool)SkillIcon[i])
			{
				GUI.DrawTexture(SkillRect[i], SkillBack);
				GUI.DrawTexture(SkillRect[i], SkillIcon[i]);
				if (ActiveSkill[i] && GameCondition.IsCoolTime(6 + i))
				{
					float num2 = Time.time - GameCondition.GetCoolTime(6 + i);
					float coolTimeMax = GameCondition.GetCoolTimeMax(6 + i);
					num2 = coolTimeMax - num2;
					int num3 = Mathf.Min(7, Mathf.FloorToInt(num2 * 7f / coolTimeMax)) - 1;
					float num4 = num2 * 360f / coolTimeMax;
					float num5 = num4 - (float)(num3 * 45);
					Rect position = SkillRect[i];
					position.x--;
					if (num4 > 45f && num3 >= 0)
					{
						Vector2 pivotPoint = new Vector2(position.x + position.width * 0.5f, position.y + position.height * 0.5f);
						GUIUtility.RotateAroundPivot(num5 - 45f, pivotPoint);
						GUI.DrawTexture(position, CoolTime[Mathf.Min(6, num3 + 1)]);
						GUIUtility.RotateAroundPivot(0f - (num5 - 45f), pivotPoint);
						GUI.DrawTexture(position, CoolTime[Mathf.Max(1, num3)]);
					}
					else
					{
						Vector2 pivotPoint2 = new Vector2(position.x + position.width * 0.5f, position.y + position.height * 0.5f);
						int num6 = Mathf.FloorToInt(num5 / 5f);
						for (int j = 0; j < num6; j++)
						{
							GUIUtility.RotateAroundPivot(j * 5, pivotPoint2);
							GUI.DrawTexture(position, CoolTime_00);
							GUIUtility.RotateAroundPivot(-j * 5, pivotPoint2);
						}
					}
				}
			}
			GUI.DrawTexture(SlotIconRect[i], SlotIcon[i]);
		}
		GUI.EndGroup();
	}

	public void SetNanoGumBallEffect(int iSlotNum)
	{
		if (iSlotNum == -1)
		{
			GumBallEnabled[0] = false;
			GumBallEnabled[1] = false;
			GumBallEnabled[2] = false;
		}
		else
		{
			GumBallEnabled[iSlotNum] = true;
		}
	}
}

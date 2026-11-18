using UnityEngine;

public class NanoAnimation : MonoBehaviour
{
	public enum eAniMode
	{
		None,
		Stand,
		Call,
		Discharge,
		Casting,
		Happy,
		Sad,
		Win,
		Lose,
		Tie,
		Withdraw,
		Skill1,
		Skill2,
		Skill3,
		Emote,
		SkillSpecial
	}

	private AnimationTableScript aniscript;

	public Transform pModel;

	public string strCurName;

	public int iCurMode;

	public int iHideEffect = 10;

	public int iPassiveSkill;

	public int iSkillAni;

	private NanoMoveController move;

	private bool bForcesound;

	public void SetModel(Transform tr)
	{
		if (pModel != null)
		{
			Object.Destroy(pModel.gameObject);
		}
		pModel = tr;
		AnimationEventHandler animationEventHandler = pModel.GetComponent(typeof(AnimationEventHandler)) as AnimationEventHandler;
		if (animationEventHandler == null)
		{
			pModel.gameObject.AddComponent<AnimationEventHandler>();
			animationEventHandler = pModel.GetComponent(typeof(AnimationEventHandler)) as AnimationEventHandler;
		}
		animationEventHandler.pEndAnimation = EndAnimation;
		animationEventHandler.pIsStand = IsStand;
		animationEventHandler.pIsNano = IsNano;
		Logger.Log("Nano SetModel");
		foreach (AnimationState item in ((Component)pModel).GetComponent<Animation>())
		{
			item.wrapMode = WrapMode.Loop;
		}
		aniscript = (AnimationTableScript)TableContainer.GetTable(0);
		if (animationEventHandler != null)
		{
			animationEventHandler.pPlayCharacterEffectPriority = ReceivePlayCharacterEffectPriority;
		}
	}

	private bool IsStand()
	{
		if (iCurMode == 1)
		{
			if (bForcesound)
			{
				return false;
			}
			if (Random.Range(0, 20) != 1)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsNano()
	{
		return true;
	}

	private void Start()
	{
		move = GetComponent(typeof(NanoMoveController)) as NanoMoveController;
	}

	public void SetStandMotion()
	{
		if (pModel == null)
		{
			return;
		}
		iCurMode = 1;
		bForcesound = false;
		Status status = GetComponent(typeof(Status)) as Status;
		if (status != null && (float)status.iCurHP / (float)status.iMaxHP < 0.2f)
		{
			if (strCurName != "discharge")
			{
				bForcesound = true;
			}
			strCurName = "discharge";
		}
		else
		{
			string text = "";
			text = "stand" + Random.Range(1, 4);
			if (text == "stand3" && strCurName == text)
			{
				strCurName = text;
			}
			else
			{
				strCurName = text;
			}
			if ((bool)pModel && ((Component)pModel).GetComponent<Animation>()[strCurName] == null)
			{
				strCurName = "stand1";
			}
		}
		((Component)pModel).GetComponent<Animation>().CrossFade(strCurName, 0.1f);
	}

	public void Discharge()
	{
		if (!(pModel == null))
		{
			iCurMode = 3;
			strCurName = "discharge";
			((Component)pModel).GetComponent<Animation>().CrossFade(strCurName, 0.1f);
		}
	}

	public void Withdraw()
	{
		if ((bool)move)
		{
			move.StartCoroutine(move.LoadEffectPriority(iHideEffect, transform.position, transform.rotation, 1f, null, move.m_iPriority));
		}
		if (!(pModel == null))
		{
			iCurMode = 10;
			strCurName = "withdraw";
			((Component)pModel).GetComponent<Animation>().CrossFade(strCurName, 0.1f);
		}
	}

	public void Hide()
	{
		Object.Destroy(gameObject);
	}

	public void Tie()
	{
		if (!(pModel == null))
		{
			iCurMode = 9;
			strCurName = "tie";
			((Component)pModel).GetComponent<Animation>().CrossFade(strCurName, 0.1f);
		}
	}

	public void Win()
	{
		if (!(pModel == null))
		{
			iCurMode = 7;
			strCurName = "win";
			((Component)pModel).GetComponent<Animation>().CrossFade(strCurName, 0.1f);
		}
	}

	public void Lose()
	{
		if (!(pModel == null))
		{
			iCurMode = 8;
			strCurName = "lose";
			((Component)pModel).GetComponent<Animation>().CrossFade(strCurName, 0.1f);
		}
	}

	public void Skill()
	{
		if (!(pModel == null))
		{
			if (iSkillAni == 11)
			{
				Skill1();
			}
			else if (iSkillAni == 12)
			{
				Skill2();
			}
			else if (iSkillAni == 13)
			{
				Skill3();
			}
		}
	}

	public void Skill1()
	{
		if (!(pModel == null))
		{
			iCurMode = 11;
			strCurName = "skill1";
			((Component)pModel).GetComponent<Animation>().CrossFade(strCurName, 0.1f);
			Logger.Log("Nano SkillMotion : " + strCurName);
		}
	}

	public void Skill2()
	{
		if (!(pModel == null))
		{
			iCurMode = 12;
			strCurName = "skill2";
			((Component)pModel).GetComponent<Animation>().CrossFade(strCurName, 0.1f);
			Logger.Log("Nano SkillMotion : " + strCurName);
		}
	}

	public void Skill3()
	{
		if (!(pModel == null))
		{
			iCurMode = 13;
			strCurName = "skill3";
			((Component)pModel).GetComponent<Animation>().CrossFade(strCurName, 0.1f);
			Logger.Log("Nano SkillMotion : " + strCurName);
		}
	}

	public void SetEmote(int iAni)
	{
		if (pModel == null)
		{
			return;
		}
		Status status = GetComponent(typeof(Status)) as Status;
		string szSequenceName = aniscript.m_pNanoData[iAni].m_szSequenceName;
		if (szSequenceName != null)
		{
			/* C37: szSequenceName = string.IsInterned(szSequenceName); comparação por conteúdo abaixo */
			if ((szSequenceName == "dance1" || szSequenceName == "dance2" || szSequenceName == "dance3" || szSequenceName == "dance4" || szSequenceName == "dance5") && status != null && (float)status.iCurHP / (float)status.iMaxHP < 0.2f)
			{
				return;
			}
		}
		iCurMode = 14;
		strCurName = aniscript.m_pNanoData[iAni].m_szSequenceName;
		((Component)pModel).GetComponent<Animation>().CrossFade(strCurName, 0.3f);
	}

	public void Sad()
	{
		if (!(pModel == null))
		{
			iCurMode = 6;
			strCurName = "sad";
			((Component)pModel).GetComponent<Animation>().CrossFade(strCurName, 0.1f);
		}
	}

	public void Happy()
	{
		if (!(pModel == null))
		{
			iCurMode = 5;
			strCurName = "happy";
			((Component)pModel).GetComponent<Animation>().CrossFade(strCurName, 0.1f);
		}
	}

	public void Call()
	{
		if (!(pModel == null))
		{
			iCurMode = 2;
			strCurName = "call";
			((Component)pModel).GetComponent<Animation>().CrossFade(strCurName, 0.1f);
		}
	}

	private void Update()
	{
	}

	private void EndAnimation(AnimationEvent aniEvent)
	{
		string[] array = aniEvent.animationState.name.Split(new char[1] { ' ' });
		if (!array[0].Equals(strCurName))
		{
			return;
		}
		Status status;
		switch (iCurMode)
		{
		case 1:
			SetStandMotion();
			break;
		case 2:
			if (iPassiveSkill == 11)
			{
				Skill1();
			}
			else if (iPassiveSkill == 12)
			{
				Skill2();
			}
			else if (iPassiveSkill == 13)
			{
				Skill3();
			}
			else
			{
				SetStandMotion();
			}
			iPassiveSkill = 0;
			break;
		case 3:
			if ((bool)move)
			{
				move.StartCoroutine(move.LoadEffectPriority(iHideEffect, transform.position, transform.rotation, 1f, null, move.m_iPriority));
			}
			iCurMode = 10;
			strCurName = "withdraw";
			((Component)pModel).GetComponent<Animation>().CrossFade(strCurName);
			break;
		case 10:
			Object.Destroy(gameObject);
			break;
		case 4:
		case 6:
			((Component)pModel).GetComponent<Animation>().CrossFade(strCurName);
			break;
		case 14:
		{
			string text = strCurName;
			if (text != null)
			{
				/* C37: text = string.IsInterned(text); comparação por conteúdo abaixo */
				if (text == "dance1" || text == "dance2" || text == "dance3" || text == "dance4" || text == "dance5")
				{
					((Component)pModel).GetComponent<Animation>().Play(strCurName);
					goto IL_020d;
				}
			}
			SetStandMotion();
			goto IL_020d;
		}
		case 15:
		{
			SetStandMotion();
			cnEvent sendevent = new cnEvent(2, 3, 6);
			cnEvent.SendEvent(sendevent);
			break;
		}
		default:
			{
				SetStandMotion();
				break;
			}
			IL_020d:
			status = GetComponent(typeof(Status)) as Status;
			if (status != null && (float)status.iCurHP / (float)status.iMaxHP < 0.2f)
			{
				SetStandMotion();
			}
			break;
		}
	}

	public void ReceivePlayCharacterEffectPriority(int id, Transform pRoot, Quaternion q)
	{
		if ((bool)move)
		{
			move.StartCoroutine(move.LoadEffectPriority(id, pRoot.position, pRoot.rotation, 1f, null, move.m_iPriority));
		}
	}

	public void SkillSpecial(int iSkill)
	{
		if (!(pModel == null))
		{
			Logger.Log("SkillSpecial " + iSkill);
			iCurMode = 15;
			switch (iSkill)
			{
			case 1:
				strCurName = "skill1";
				((Component)pModel).GetComponent<Animation>().CrossFade(strCurName, 0.1f);
				Logger.Log("Nano SkillMotion : " + strCurName);
				break;
			case 2:
				strCurName = "skill2";
				((Component)pModel).GetComponent<Animation>().CrossFade(strCurName, 0.1f);
				Logger.Log("Nano SkillMotion : " + strCurName);
				break;
			case 3:
				strCurName = "skill3";
				((Component)pModel).GetComponent<Animation>().CrossFade(strCurName, 0.1f);
				Logger.Log("Nano SkillMotion : " + strCurName);
				break;
			}
		}
	}
}

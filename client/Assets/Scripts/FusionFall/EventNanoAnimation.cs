using UnityEngine;

public class EventNanoAnimation : MonoBehaviour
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
		Emote
	}

	private AnimationTableScript aniscript;

	private Transform pModel;

	private string strCurName;

	public int iCurMode;

	public int iHideEffect = 10;

	public int iPassiveSkill;

	public int iSkillAni;

	public bool bVODisable = true;

	private void SetModel(Transform tr)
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
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent2[0] = 0;
		cnEvent.SendEvent(cnEvent2);
		aniscript = (AnimationTableScript)cnEvent2[0];
	}

	private bool IsStand()
	{
		return bVODisable;
	}

	private bool IsNano()
	{
		return true;
	}

	private void Start()
	{
	}

	public void SetStandMotion()
	{
		if (!(pModel == null))
		{
			iCurMode = 1;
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
			((Component)pModel).GetComponent<Animation>().CrossFade(strCurName, 0.1f);
		}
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

	public void Hide()
	{
		EffectController.InstantiateEffect(iHideEffect, transform.position, transform.rotation);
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
		if (!(pModel == null))
		{
			iCurMode = 14;
			strCurName = aniscript.m_pNanoData[iAni].m_szSequenceName;
			((Component)pModel).GetComponent<Animation>().CrossFade(strCurName, 0.3f);
		}
	}

	public void SetEmote(string name)
	{
		if (!(pModel == null))
		{
			iCurMode = 14;
			strCurName = name;
			((Component)pModel).GetComponent<Animation>().CrossFade(strCurName, 0.3f);
		}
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
			EffectController.InstantiateEffect(iHideEffect, transform.position, transform.rotation);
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
					break;
				}
			}
			SetStandMotion();
			break;
		}
		default:
			SetStandMotion();
			break;
		}
	}
}

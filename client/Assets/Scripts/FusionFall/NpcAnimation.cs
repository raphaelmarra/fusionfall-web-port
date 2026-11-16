using UnityEngine;

public class NpcAnimation : MonoBehaviour
{
	private enum eAniMode
	{
		None,
		Stand,
		Ready,
		Run,
		Melee,
		AttackReady,
		Range,
		Dodge,
		Death,
		Wound,
		CorrupAttack,
		Corrup_Ready,
		Mega_Ready,
		Skill_Ready,
		Skill0,
		Skill1,
		Skill2,
		Skill3,
		Emote,
		Max
	}

	private Transform Model;

	private float fadeTime = 0.2f;

	private int iCurrentLowMode;

	private int iCurrentHighMode;

	private bool bUpperAnimation;

	private bool bReady;

	private string CurLowAniName;

	private string CurHighAniName;

	private bool bHNpc;

	private int iHNpcStand;

	private MeshNameElement HNpcStandTable;

	private AnimationState mainAniState;

	private NpcMoveController movecontrol;

	public bool bStandAttack;

	private bool bOldWalk = true;

	private bool bMuteFlag;

	private void PlayCrossFade(string aniName)
	{
		if ((bool)Model)
		{
			mainAniState = ((Component)Model).GetComponent<Animation>()[aniName];
			((Component)Model).GetComponent<Animation>().CrossFade(aniName);
		}
		bReady = false;
	}

	private void PlayCrossFade(string aniName, float fadeTime)
	{
		if ((bool)Model)
		{
			mainAniState = ((Component)Model).GetComponent<Animation>()[aniName];
			((Component)Model).GetComponent<Animation>().CrossFade(aniName, fadeTime);
		}
		bReady = false;
	}

	private void CrossFadeQueued(string AniName, float fadeLength, QueueMode mode)
	{
		if ((bool)Model)
		{
			((Component)Model).GetComponent<Animation>().CrossFadeQueued(AniName, fadeLength, mode);
		}
	}

	private void PlayAnimation(string aniName)
	{
		if ((bool)Model)
		{
			((Component)Model).GetComponent<Animation>().Play(aniName);
		}
	}

	private void Pause()
	{
		if ((bool)Model)
		{
			((Component)Model).GetComponent<Animation>()[CurLowAniName].speed = 0f;
		}
	}

	public void MakeUperLayer()
	{
		if (Model == null)
		{
			return;
		}
		foreach (AnimationState item in ((Component)Model).GetComponent<Animation>())
		{
			if (item.name.IndexOf("upper", 0) >= 0)
			{
				item.layer = 100;
			}
			else if (item.name.IndexOf("event") >= 0)
			{
				item.wrapMode = WrapMode.Loop;
			}
			else if (item.name.IndexOf("melee", 0) >= 0)
			{
				item.blendMode = AnimationBlendMode.Additive;
				item.layer = 102;
				item.weight = 1f;
				item.wrapMode = WrapMode.Once;
			}
			else if (item.name.IndexOf("wound", 0) >= 0)
			{
				item.blendMode = AnimationBlendMode.Additive;
				item.layer = 104;
				item.weight = 1f;
				item.wrapMode = WrapMode.Once;
			}
			else if (item.name.IndexOf("death", 0) >= 0)
			{
				item.wrapMode = WrapMode.Once;
			}
			else if (item.name.IndexOf("height", 0) >= 0 || item.name.IndexOf("shape", 0) >= 0)
			{
				item.wrapMode = WrapMode.Once;
			}
			else if (item.name.IndexOf("in_make_out", 0) >= 0)
			{
				item.wrapMode = WrapMode.Once;
			}
			else
			{
				item.wrapMode = WrapMode.Loop;
			}
		}
	}

	public void SetModel(Transform tr)
	{
		Model = tr;
		GameObject gameObject = tr.gameObject;
		Status status = GetComponent(typeof(Status)) as Status;
		if ((bool)status)
		{
			NpcTableScript npcTableScript = (NpcTableScript)TableContainer.GetTable(10);
			NpcTableElement npcTableElement = (NpcTableElement)npcTableScript.GetAt(0, status.iTableID);
			if (npcTableElement.m_iHNpc != 0)
			{
				bHNpc = true;
			}
			if (bHNpc)
			{
				iHNpcStand = npcTableElement.m_iMesh;
				if (iHNpcStand > 0)
				{
					HNpcStandTable = (MeshNameElement)npcTableScript.GetAt(2, iHNpcStand);
				}
				if (HNpcStandTable == null)
				{
					Logger.Log("hnpc " + iHNpcStand + " " + npcTableElement.m_iHNpc);
				}
				else
				{
					Logger.Log("hnpc not null " + iHNpcStand + " " + npcTableElement.m_iHNpc);
				}
			}
		}
		AnimationEventHandler animationEventHandler = gameObject.GetComponent(typeof(AnimationEventHandler)) as AnimationEventHandler;
		if (animationEventHandler != null)
		{
			animationEventHandler.pEndAnimation = EndAnimation;
			animationEventHandler.pIsStand = IsStand;
		}
		else
		{
			animationEventHandler = gameObject.AddComponent(typeof(AnimationEventHandler)) as AnimationEventHandler;
			animationEventHandler.pEndAnimation = EndAnimation;
			animationEventHandler.pIsStand = IsStand;
		}
		MakeUperLayer();
		movecontrol = GetComponent(typeof(NpcMoveController)) as NpcMoveController;
		if ((bool)movecontrol)
		{
			foreach (AnimationState item in ((Component)Model).GetComponent<Animation>())
			{
				if (item.name == "walk")
				{
					item.speed = movecontrol.pTable.m_fWalkAnimationSpeed;
				}
				else if (item.name == "run")
				{
					item.speed = movecontrol.pTable.m_fRunAnimationSpeed;
				}
			}
		}
		if (iCurrentLowMode == 18)
		{
			((Component)Model).GetComponent<Animation>()[CurLowAniName].blendMode = AnimationBlendMode.Blend;
			((Component)Model).GetComponent<Animation>()[CurLowAniName].layer = 1;
			if (name.IndexOf("death", 0) >= 0)
			{
				((Component)Model).GetComponent<Animation>()[CurLowAniName].wrapMode = WrapMode.Once;
			}
			else
			{
				((Component)Model).GetComponent<Animation>()[CurLowAniName].wrapMode = WrapMode.Loop;
			}
			PlayAnimation(CurLowAniName);
		}
		else
		{
			StandMotion();
		}
	}

	public void ForceAnimation(string name)
	{
		if (iCurrentLowMode == 8)
		{
			return;
		}
		iCurrentLowMode = 18;
		CurLowAniName = name;
		if ((bool)Model)
		{
			((Component)Model).GetComponent<Animation>()[name].blendMode = AnimationBlendMode.Blend;
			((Component)Model).GetComponent<Animation>()[name].layer = 1;
			if (name.IndexOf("death", 0) >= 0)
			{
				((Component)Model).GetComponent<Animation>()[name].wrapMode = WrapMode.Once;
			}
			else
			{
				((Component)Model).GetComponent<Animation>()[name].wrapMode = WrapMode.Loop;
			}
		}
		PlayCrossFade(CurLowAniName);
	}

	public void ForceAnimationOnce(string name)
	{
		if (iCurrentLowMode == 8)
		{
			return;
		}
		iCurrentLowMode = 18;
		CurLowAniName = name;
		if ((bool)Model)
		{
			((Component)Model).GetComponent<Animation>()[name].blendMode = AnimationBlendMode.Blend;
			((Component)Model).GetComponent<Animation>()[name].layer = 1;
			if (name.IndexOf("death", 0) >= 0)
			{
				((Component)Model).GetComponent<Animation>()[name].wrapMode = WrapMode.Once;
			}
			else
			{
				((Component)Model).GetComponent<Animation>()[name].wrapMode = WrapMode.Once;
			}
		}
		PlayCrossFade(CurLowAniName);
	}

	private void SetMute(bool bFlag)
	{
		bMuteFlag = bFlag;
	}

	private bool IsStand()
	{
		if (bMuteFlag)
		{
			return true;
		}
		if (cntutorialscript.IsEvent())
		{
			return false;
		}
		if (iCurrentHighMode != 0 && iCurrentLowMode != iCurrentHighMode)
		{
			return false;
		}
		if (iCurrentLowMode == 1 && Vector3.Distance(SoundUtil.GListenerPosition(), transform.position) > 10f)
		{
			return true;
		}
		return false;
	}

	public void SkillReadyMotion()
	{
		if (iCurrentLowMode != 8 && !(Model == null))
		{
			if (((Component)Model).GetComponent<Animation>()["readyspell"] != null)
			{
				CurLowAniName = "readyspell";
				PlayCrossFade(CurLowAniName, fadeTime);
				iCurrentLowMode = 13;
			}
			else
			{
				CurLowAniName = "ready";
				PlayCrossFade(CurLowAniName, fadeTime);
				iCurrentLowMode = 2;
				bReady = true;
			}
		}
	}

	public void Skill(int iAni)
	{
		if (iCurrentLowMode != 8)
		{
			switch (iAni)
			{
			case 0:
				MegaAttackMotion();
				break;
			case 1:
				Skill1Motion();
				break;
			case 2:
				Skill2Motion();
				break;
			case 3:
				SupportSkillMotion();
				break;
			}
		}
	}

	public void Skill1Motion()
	{
		CurLowAniName = "skill1";
		PlayCrossFade(CurLowAniName, fadeTime);
		iCurrentLowMode = 15;
	}

	public void Skill2Motion()
	{
		CurLowAniName = "skill2";
		PlayCrossFade(CurLowAniName, fadeTime);
		iCurrentLowMode = 16;
	}

	public void MegaAttackMotion()
	{
		CurLowAniName = "skill0";
		PlayCrossFade(CurLowAniName, fadeTime);
		iCurrentLowMode = 14;
	}

	public void SupportSkillMotion()
	{
		CurLowAniName = "skill3";
		PlayCrossFade(CurLowAniName, fadeTime);
		iCurrentLowMode = 17;
	}

	public void AttackReady()
	{
		bStandAttack = false;
		CurLowAniName = "ready";
		PlayCrossFade(CurLowAniName, fadeTime);
		iCurrentLowMode = 5;
		bReady = true;
	}

	public void MegaReadyMotion()
	{
		if (iCurrentLowMode != 8 && !(Model == null))
		{
			if (((Component)Model).GetComponent<Animation>()["megatak_readyspell"] != null)
			{
				CurLowAniName = "megatak_readyspell";
				PlayCrossFade(CurLowAniName, fadeTime);
				iCurrentLowMode = 12;
			}
			else
			{
				CurLowAniName = "ready";
				PlayCrossFade(CurLowAniName, fadeTime);
				iCurrentLowMode = 2;
				bReady = true;
			}
		}
	}

	public void CorrupReadyMotion()
	{
		if (iCurrentLowMode != 8 && !(Model == null))
		{
			if (((Component)Model).GetComponent<Animation>()["corruptak_readyspell"] != null)
			{
				CurLowAniName = "corruptak_readyspell";
				PlayCrossFade(CurLowAniName, fadeTime);
				iCurrentLowMode = 11;
			}
			else
			{
				CurLowAniName = "ready";
				PlayCrossFade(CurLowAniName, fadeTime);
				iCurrentLowMode = 2;
				bReady = true;
			}
		}
	}

	public void CorruptAttackMotion()
	{
		if (iCurrentLowMode != 8)
		{
			CurLowAniName = "corruptak";
			PlayCrossFade(CurLowAniName, fadeTime);
			iCurrentLowMode = 10;
		}
	}

	public void MoveMotion(bool bWalk)
	{
		if (!Model || (iCurrentLowMode != 1 && iCurrentLowMode != 2 && iCurrentLowMode != 5 && iCurrentLowMode != 0) || iCurrentLowMode == 8 || iCurrentLowMode == 18)
		{
			return;
		}
		if (bWalk)
		{
			CurLowAniName = "walk";
		}
		else
		{
			CurLowAniName = "run";
		}
		bOldWalk = bWalk;
		if (!(Model == null))
		{
			if (((Component)Model).GetComponent<Animation>()[CurLowAniName] != null)
			{
				PlayCrossFade(CurLowAniName);
			}
			iCurrentLowMode = 3;
		}
	}

	public void ForceStandMotion()
	{
		iCurrentLowMode = 0;
		StandMotion();
	}

	public void StandMotion()
	{
		if ((bool)Model && !bReady && (!mainAniState || mainAniState.name.IndexOf("run") >= 0 || mainAniState.name.IndexOf("walk") >= 0 || iCurrentLowMode == 0) && iCurrentLowMode != 8 && iCurrentLowMode != 18)
		{
			if (!bOldWalk)
			{
				AttackReady();
				return;
			}
			SetStandMotion();
			iCurrentLowMode = 1;
		}
	}

	private bool SetHNpcStandMotion(int iRandom)
	{
		if (iHNpcStand == 0)
		{
			return false;
		}
		if (HNpcStandTable == null)
		{
			return false;
		}
		if (iRandom < 34)
		{
			name = HNpcStandTable.m_pstrMMeshModelString;
		}
		else if (iRandom < 67)
		{
			name = HNpcStandTable.m_pstrMTextureString;
			if (name.Equals(CurLowAniName))
			{
				name = HNpcStandTable.m_pstrMMeshModelString;
			}
		}
		else
		{
			name = HNpcStandTable.m_pstrMTextureString2;
			if (name.Equals(CurLowAniName))
			{
				name = HNpcStandTable.m_pstrMMeshModelString;
			}
		}
		CurLowAniName = name;
		if (((Component)Model).GetComponent<Animation>()[CurLowAniName] == null)
		{
			CurLowAniName = "stand1";
		}
		if (((Component)Model).GetComponent<Animation>() != null && (bool)((Component)Model).GetComponent<Animation>()[CurLowAniName])
		{
			PlayCrossFade(CurLowAniName, 0.3f);
		}
		return true;
	}

	private void SetStandMotion()
	{
		if (!Model || iCurrentLowMode == 8 || ((bool)mainAniState && mainAniState.name.IndexOf("death") >= 0))
		{
			return;
		}
		int num = Random.Range(0, 100);
		string text = "";
		if (!SetHNpcStandMotion(num))
		{
			if (num < 40)
			{
				text = "stand1";
			}
			else if (num < 70)
			{
				text = "stand2";
				if (text.Equals(CurLowAniName))
				{
					text = "stand1";
				}
			}
			else if (num < 90)
			{
				text = "stand3";
				if (text.Equals(CurLowAniName))
				{
					text = "stand1";
				}
			}
			else
			{
				text = "stand4";
				if (text.Equals(CurLowAniName))
				{
					text = "stand1";
				}
			}
			CurLowAniName = text;
			if (((Component)Model).GetComponent<Animation>()[CurLowAniName] == null)
			{
				CurLowAniName = "stand1";
			}
			if ((bool)movecontrol && movecontrol.pTable != null && movecontrol.pTable.m_iTeam != 1 && CurLowAniName == "stand4")
			{
				Vector3 vector = transform.position + transform.forward * (movecontrol.fRadius * 3f) + Vector3.up * (movecontrol.fHeight * 2f);
				int layerMask = -18177;
				if (Physics.Raycast(vector, Vector3.down, out var hitInfo, movecontrol.fHeight * 2f + 10f, layerMask))
				{
					vector.y = hitInfo.point.y;
					AvatarUtil.MakeBullet(transform, vector, 154, 2, 1);
				}
			}
			if (((Component)Model).GetComponent<Animation>() != null && (bool)((Component)Model).GetComponent<Animation>()[CurLowAniName])
			{
				PlayCrossFade(CurLowAniName, 0.3f);
			}
		}
		iCurrentLowMode = 1;
	}

	public void DamageMotion()
	{
		if ((bool)Model && iCurrentLowMode != 8)
		{
			iCurrentHighMode = 9;
			if (((Component)Model).GetComponent<Animation>()["wound"] != null)
			{
				CurHighAniName = "wound";
				PlayAnimation(CurHighAniName);
			}
		}
	}

	public void DeadMotion()
	{
		if ((bool)Model && iCurrentLowMode != 8)
		{
			iCurrentLowMode = 8;
			CurLowAniName = "death";
			PlayCrossFade("death");
			iCurrentHighMode = 9;
			if (((Component)Model).GetComponent<Animation>()["wound"] != null)
			{
				CurHighAniName = "wound";
				PlayAnimation(CurHighAniName);
			}
		}
	}

	public void AttackMotion()
	{
		int num = 1;
		if ((bool)Model && iCurrentLowMode != 8)
		{
			num = Random.Range(1, 3);
			Logger.Log("AttackMotion");
			int num2 = iCurrentLowMode;
			CurHighAniName = "melee" + num;
			if (((Component)Model).GetComponent<Animation>()[CurHighAniName] == null)
			{
				num = 1;
				CurHighAniName = "melee1";
			}
			PlayAnimation(CurHighAniName);
			iCurrentHighMode = 4;
			if (!bStandAttack)
			{
				bStandAttack = true;
			}
		}
	}

	private void Start()
	{
	}

	public void SetEventAni(string name)
	{
		iCurrentLowMode = 18;
		CurLowAniName = name;
		PlayCrossFade(name, 0.2f);
	}

	public void SetEventAni2(string name)
	{
		iCurrentLowMode = 1;
		CurLowAniName = name;
		PlayCrossFade(name, 0.2f);
	}

	private void EndAnimation(AnimationEvent aniEvent)
	{
		string[] array = aniEvent.animationState.name.Split(new char[1] { ' ' });
		if (array[0].Equals(CurLowAniName))
		{
			switch (iCurrentLowMode)
			{
			case 3:
			case 11:
			case 12:
			case 13:
			case 18:
				if (iCurrentLowMode == 8)
				{
					return;
				}
				if (!CurLowAniName.Equals("death"))
				{
					PlayAnimation(CurLowAniName);
				}
				break;
			case 4:
				bStandAttack = false;
				if (iCurrentLowMode == 8)
				{
					return;
				}
				AttackReady();
				break;
			case 5:
				AttackReady();
				break;
			default:
				SetStandMotion();
				break;
			case 8:
				break;
			}
		}
		if (array[0].Equals(CurHighAniName) && iCurrentLowMode != 8)
		{
			bUpperAnimation = false;
			CurHighAniName = "";
			iCurrentHighMode = 0;
			AttackReady();
			bReady = true;
		}
	}
}

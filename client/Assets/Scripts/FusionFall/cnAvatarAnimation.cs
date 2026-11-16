using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

public class cnAvatarAnimation : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated150 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated732
		{
			internal GameObject _003C613_003AGO_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated733
		{
			internal Transform _003C614_003ApLink_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated734
		{
			internal Component[] _003C615_003Arenders_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated735
		{
			internal Texture _003C616_003Amain_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated736
		{
			internal Texture _003C617_003Asub_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated737
		{
			internal Component[] _003C618_003A_0024s_349_003E;

			internal int _003C618_003A_0024s_350_003E;

			internal int _003C618_003A_0024s_351_003E;

			internal Renderer _003C618_003Ard_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated738
		{
			internal IEnumerator _003C619_003A_0024s_352_003E;

			internal AnimationState _003C619_003AaniState_003E;
		}

		internal AssetLoader.ResultHolder _003C151_003Arh_003E;

		internal cnAvatarAnimation _003C151_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated733 _003C151_003Ascope614_003E;

		internal _003C_003Ec__CompilerGenerated738 _003C151_003Ascope619_003E;

		internal _003C_003Ec__CompilerGenerated732 _003C151_003Ascope613_003E;

		internal _003C_003Ec__CompilerGenerated734 _003C151_003Ascope615_003E;

		internal _003C_003Ec__CompilerGenerated736 _003C151_003Ascope617_003E;

		internal _003C_003Ec__CompilerGenerated737 _003C151_003Ascope618_003E;

		internal _003C_003Ec__CompilerGenerated735 _003C151_003Ascope616_003E;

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

		public _003C_003Ec__CompilerGenerated150(int _0024PC, cnAvatarAnimation parent)
		{
			this._0024PC = _0024PC;
			_003C151_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C151_003Arh_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad("wear/item_broom_01.nif", typeof(GameObject), _003C151_003Arh_003E);
					_0024PC = 1;
					return true;
				case 1:
					if (_003C151_003Arh_003E.result == null)
					{
						_0024PC = -1;
						break;
					}
					_ = 606;
					_003C151_003Ascope613_003E = new _003C_003Ec__CompilerGenerated732();
					_003C151_003Ascope613_003E._003C613_003AGO_003E = (GameObject)_003C151_003Arh_003E.result;
					_ = 607;
					_003C151_003Ascope614_003E = new _003C_003Ec__CompilerGenerated733();
					_003C151_003Ascope614_003E._003C614_003ApLink_003E = AvatarUtil.FindObjectByName(_003C151_003A_003C_003ETHIS_003E.actor.transform, "Bip01 Broomstick");
					if ((bool)_003C151_003Ascope614_003E._003C614_003ApLink_003E)
					{
						_003C151_003A_003C_003ETHIS_003E.BroomStickObject = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)_003C151_003Ascope613_003E._003C613_003AGO_003E, _003C151_003Ascope614_003E._003C614_003ApLink_003E.position, _003C151_003Ascope614_003E._003C614_003ApLink_003E.rotation * Quaternion.Euler(90f, 0f, 0f));
						_003C151_003A_003C_003ETHIS_003E.BroomStickObject.transform.parent = _003C151_003Ascope614_003E._003C614_003ApLink_003E;
					}
					else
					{
						_003C151_003A_003C_003ETHIS_003E.BroomStickObject = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)_003C151_003Ascope613_003E._003C613_003AGO_003E, _003C151_003A_003C_003ETHIS_003E.actor.transform.position, _003C151_003A_003C_003ETHIS_003E.actor.transform.rotation);
						_003C151_003A_003C_003ETHIS_003E.BroomStickObject.transform.parent = _003C151_003Ascope614_003E._003C614_003ApLink_003E;
					}
					_ = 608;
					_003C151_003Ascope615_003E = new _003C_003Ec__CompilerGenerated734();
					_003C151_003Ascope615_003E._003C615_003Arenders_003E = _003C151_003A_003C_003ETHIS_003E.BroomStickObject.GetComponentsInChildren(typeof(Renderer));
					_ = 609;
					_003C151_003Ascope616_003E = new _003C_003Ec__CompilerGenerated735();
					_003C151_003Ascope616_003E._003C616_003Amain_003E = UserContainer.GetMainSpec();
					_ = 610;
					_003C151_003Ascope617_003E = new _003C_003Ec__CompilerGenerated736();
					_003C151_003Ascope617_003E._003C617_003Asub_003E = UserContainer.GetSubSpec();
					_ = 611;
					_003C151_003Ascope618_003E = new _003C_003Ec__CompilerGenerated737();
					_003C151_003Ascope618_003E._003C618_003A_0024s_349_003E = _003C151_003Ascope615_003E._003C615_003Arenders_003E;
					_003C151_003Ascope618_003E._003C618_003A_0024s_351_003E = _003C151_003Ascope618_003E._003C618_003A_0024s_349_003E.Length;
					_003C151_003Ascope618_003E._003C618_003A_0024s_350_003E = 0;
					while (_003C151_003Ascope618_003E._003C618_003A_0024s_350_003E < _003C151_003Ascope618_003E._003C618_003A_0024s_351_003E)
					{
						_003C151_003Ascope618_003E._003C618_003Ard_003E = (Renderer)_003C151_003Ascope618_003E._003C618_003A_0024s_349_003E[_003C151_003Ascope618_003E._003C618_003A_0024s_350_003E];
						_003C151_003Ascope618_003E._003C618_003Ard_003E.material.SetTexture("_SpecMap", _003C151_003Ascope616_003E._003C616_003Amain_003E);
						_003C151_003Ascope618_003E._003C618_003A_0024s_350_003E++;
					}
					_ = 612;
					_003C151_003Ascope619_003E = new _003C_003Ec__CompilerGenerated738();
					_003C151_003Ascope619_003E._003C619_003A_0024s_352_003E = _003C151_003A_003C_003ETHIS_003E.BroomStickObject.GetComponent<Animation>().GetEnumerator();
					try
					{
						while (_003C151_003Ascope619_003E._003C619_003A_0024s_352_003E.MoveNext())
						{
							_003C151_003Ascope619_003E._003C619_003AaniState_003E = (AnimationState)_003C151_003Ascope619_003E._003C619_003A_0024s_352_003E.Current;
							_003C151_003Ascope619_003E._003C619_003AaniState_003E.wrapMode = WrapMode.Loop;
						}
					}
					finally
					{
						(_003C151_003Ascope619_003E._003C619_003A_0024s_352_003E as IDisposable)?.Dispose();
					}
					_0024PC = -1;
					break;
				}
				return false;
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
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	private GameObject actor;

	private bool bOwnUser;

	private bool bOnlyOne;

	private bool bLayerAnimation;

	public SwordTrailController swordTrail;

	public bool bWater;

	public bool bEmote;

	public bool bBroomstick;

	public bool bInvenMode;

	public int iVehicle;

	public bool bZipLine;

	public bool bSlide;

	public bool bRope;

	private AnimationState mainAniState;

	private AnimationState upperAniState;

	private cnAvatarThirdPersonMove personMove;

	public cnAvatarStatus avatarstatus;

	private Status stat;

	private AnimationState[] ArraniLeftState = new AnimationState[6];

	private AnimationState[] ArraniRightState = new AnimationState[6];

	private float fLeftTurn;

	private float fRightTurn;

	private float fCurLeftTurn;

	private float fCurRightTurn;

	private bool bUpLeftTurn;

	private bool bUpRightTurn;

	private bool bEmoteSend;

	private bool bDash;

	private string PrevAniName = "";

	public string curMainAniname = "";

	private float fTurnTick = 2f;

	private AnimationTableScript aniscript;

	private string[] loopNames = new string[32]
	{
		"death", "stun", "luncher", "luncherfly", "slide", "ropedown", "spellomni", "readyspell", "inven", "mount1",
		"mount2", "stand1", "jump", "run", "runback", "board_stand1", "board_jump", "board_run", "board_runback", "scooter_stand1",
		"scooter_jump", "scooter_run", "scooter_runback", "ready", "sniper", "swim", "swimback", "swimback", "swimidle", "swimleft",
		"swimright", "dance"
	};

	private GameObject BroomStickObject;

	private int iOldMoveDir;

	private int iCurMoveDir;

	private int iAttackAniNum = 1;

	private bool bBroomFirst;

	private bool bDlelay;

	private float fDelayTime;

	private float fCurUpperTime;

	private float fCurMainTime;

	private bool bMainDelay;

	public bool IsSpecialAnimation()
	{
		if (bBroomstick || bZipLine || bRope)
		{
			Logger.Log("IsSpecialAnimation");
			return true;
		}
		return false;
	}

	private int Superiority(string name)
	{
		if (IndexOf(name, "die") || IndexOf(name, "death"))
		{
			return 1;
		}
		if (IndexOf(name, StrModifyForVehicle("jump")))
		{
			if (bOwnUser)
			{
				if (personMove != null && personMove.JumpFlag)
				{
					return 2;
				}
				return 5;
			}
			return 5;
		}
		if (IndexOf(name, "attack"))
		{
			return 2;
		}
		if (IndexOf(name, "stand") || IndexOf(name, "ready"))
		{
			return 3;
		}
		if (IndexOf(name, "run"))
		{
			return 4;
		}
		return 5;
	}

	private bool AnimationSuperiority(string str1, string str2)
	{
		bool flag = false;
		int num = Superiority(str1);
		int num2 = Superiority(str2);
		if (num >= num2)
		{
			return true;
		}
		return false;
	}

	private string StrModifyForVehicle(string str)
	{
		if (iVehicle == 0)
		{
			return str;
		}
		if (iVehicle == 1)
		{
			return "board_" + str;
		}
		if (iVehicle == 2)
		{
			return "scooter_" + str;
		}
		return str;
	}

	private bool IndexOf(string source, string com)
	{
		if (source.IndexOf(com) >= 0)
		{
			return true;
		}
		return false;
	}

	private void CrossFadeQueued(string AniName, float fadeLength, QueueMode mode)
	{
		if ((bool)upperAniState)
		{
			if (actor.GetComponent<Animation>().IsPlaying(upperAniState.name))
			{
				Logger.Log("++++++++++++++++++@@@@@@@@@@@@@@@@Upper Animation name : " + upperAniState.name + " stop!");
				actor.GetComponent<Animation>().Stop(upperAniState.name);
			}
			else
			{
				Logger.Log("++++++++++++++++++@@@@@@@@@@@@@@@@Upper Animation name no match : " + upperAniState.name + " stop!");
			}
		}
		if (mainAniState != null)
		{
			PrevAniName = mainAniState.name;
		}
		AnimationState animationState = actor.GetComponent<Animation>()[AniName];
		if (animationState != null)
		{
			upperAniState = animationState;
			actor.GetComponent<Animation>().CrossFade(AniName, fadeLength);
		}
	}

	private void CrossFade(string AniName, float fadeLength)
	{
		Logger.Log("Aniname " + AniName);
		if (mainAniState != null)
		{
			PrevAniName = mainAniState.name;
		}
		AnimationState animationState = actor.GetComponent<Animation>()[AniName];
		if (animationState != null)
		{
			mainAniState = animationState;
			actor.GetComponent<Animation>().CrossFade(AniName, fadeLength);
			curMainAniname = AniName;
		}
		else
		{
			curMainAniname = "";
			Logger.Log("CrossFade animation null " + AniName);
		}
	}

	public void Play(string AniName)
	{
		AnimationState animationState = actor.GetComponent<Animation>()[AniName];
		if (animationState != null)
		{
			mainAniState = animationState;
			actor.GetComponent<Animation>().Play(AniName);
			curMainAniname = AniName;
		}
		else
		{
			Logger.Log("Play animation null " + AniName);
		}
	}

	private string IsNextAnimationToLoop(string AniName)
	{
		for (int i = 0; i < loopNames.Length; i++)
		{
			if (IndexOf(AniName, loopNames[i]))
			{
				if (IndexOf(AniName, "jump") && (IndexOf(AniName, "jumpend") || IndexOf(AniName, "jumplandrun") || IndexOf(AniName, "jumpstart")))
				{
					return null;
				}
				if (IndexOf(AniName, StrModifyForVehicle("jump")) && (IndexOf(AniName, StrModifyForVehicle("jumpend")) || IndexOf(AniName, StrModifyForVehicle("jumplandrun")) || IndexOf(AniName, StrModifyForVehicle("jumpstart"))))
				{
					return null;
				}
				return AniName;
			}
		}
		return null;
	}

	private string IsNextAnimationToNext(string AniName)
	{
		if (IndexOf(AniName, StrModifyForVehicle("jumpend")))
		{
			return GetStandName();
		}
		if (IndexOf(AniName, StrModifyForVehicle("jumplandrun")))
		{
			return StrModifyForVehicle("run");
		}
		if (IndexOf(AniName, StrModifyForVehicle("jumpstart")))
		{
			return StrModifyForVehicle("jump");
		}
		if (IndexOf(AniName, "attack1"))
		{
			return "ready";
		}
		if (IndexOf(AniName, "attack2"))
		{
			return "ready";
		}
		if (IndexOf(AniName, "die"))
		{
			return "death";
		}
		if (IndexOf(AniName, "dash"))
		{
			return "run";
		}
		return null;
	}

	private string SetNextMotion(string AniName)
	{
		string text = null;
		text = IsNextAnimationToNext(AniName);
		if (text != null)
		{
			return GetAnimationName(text);
		}
		return GetAnimationName(GetStandName());
	}

	public void EndEmote()
	{
		if (bEmote)
		{
			Logger.Log("end emotion");
			bEmote = false;
			bEmoteSend = false;
			ActorSkinCombiner actorSkinCombiner = actor.GetComponent(typeof(ActorSkinCombiner)) as ActorSkinCombiner;
			if (iVehicle == 0)
			{
				actorSkinCombiner.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: true);
			}
			actor.SendMessage("emote_face_off", new AnimationEvent(), SendMessageOptions.DontRequireReceiver);
			NanoContainer nanoContainer = GetComponent(typeof(NanoContainer)) as NanoContainer;
			if ((bool)nanoContainer && (bool)nanoContainer.m_pCurNano)
			{
				nanoContainer.m_pCurNano.SendMessage("SetStandMotion", SendMessageOptions.DontRequireReceiver);
			}
		}
	}

	private void SetInvenMotion()
	{
		if (!bWater && !IsSpecialAnimation())
		{
			string text = StrModifyForVehicle("inven");
			Logger.Log("SetInvenMotion " + text);
			CrossFade(text, 0.1f);
			ActorSkinCombiner actorSkinCombiner = actor.GetComponent(typeof(ActorSkinCombiner)) as ActorSkinCombiner;
			actorSkinCombiner.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: false);
		}
	}

	public void SetInvenMode(bool bFlag)
	{
		if (bFlag == bInvenMode)
		{
			return;
		}
		bInvenMode = bFlag;
		if (bInvenMode)
		{
			SetInvenMotion();
			return;
		}
		if (IsSpecialAnimation() || bEmote || iVehicle > 0)
		{
			if (iVehicle > 0)
			{
				AvatarStand();
			}
			return;
		}
		AvatarStand_NoBlend();
		if (bOwnUser && (bool)personMove && personMove.JumpFlag)
		{
			AvatarJump_NoBlend();
		}
		ActorSkinCombiner actorSkinCombiner = actor.GetComponent(typeof(ActorSkinCombiner)) as ActorSkinCombiner;
		if (iVehicle == 0)
		{
			actorSkinCombiner.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: true);
		}
		AnimationEventHandler animationEventHandler = actor.GetComponent(typeof(AnimationEventHandler)) as AnimationEventHandler;
		Logger.Log("Set Inven false");
		animationEventHandler.DeleteCurrentObject();
	}

	private void EndAnimation(string name)
	{
		if (bEmote && bEmoteSend)
		{
			return;
		}
		if (name.Equals(PrevAniName))
		{
			PrevAniName = "";
		}
		else
		{
			if (IndexOf(name, "wound"))
			{
				return;
			}
			if ((bool)upperAniState && upperAniState.name.Equals(name))
			{
				upperAniState = null;
				bLayerAnimation = false;
			}
			if (IndexOf(name, "stickdash"))
			{
				Logger.Log("skill animation " + name);
				return;
			}
			if (IndexOf(name, "dance") && bOwnUser && bEmote && !bEmoteSend)
			{
				Logger.Log("dance loop");
				sP_CL2FE_REQ_PC_AVATAR_EMOTES_CHAT sP_CL2FE_REQ_PC_AVATAR_EMOTES_CHAT2 = default;
				int num = UnityEngine.Random.RandomRange(0, 5);
				if (num == 0)
				{
					sP_CL2FE_REQ_PC_AVATAR_EMOTES_CHAT2.iEmoteCode = 6;
				}
				else
				{
					sP_CL2FE_REQ_PC_AVATAR_EMOTES_CHAT2.iEmoteCode = 16 + num;
				}
				Status status = GetComponent(typeof(Status)) as Status;
				sP_CL2FE_REQ_PC_AVATAR_EMOTES_CHAT2.iID_From = status.iID;
				cnAvatarAnimation cnAvatarAnimation2 = GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
				if (cnAvatarAnimation2.iVehicle == 0)
				{
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_AVATAR_EMOTES_CHAT)), 318767184, sP_CL2FE_REQ_PC_AVATAR_EMOTES_CHAT2);
				}
				else
				{
					SoundUtil.Playsound("Action_Failure01");
				}
				bEmoteSend = true;
				return;
			}
			EndEmote();
			if (IndexOf(name, "upper"))
			{
				string source = mainAniState.name;
				if (IndexOf(source, "run") || IndexOf(source, "jump"))
				{
					string animationName = GetAnimationName("run");
					animationName += "poseupper";
					if (IndexOf(name, "attack1") || IndexOf(name, "attack2") || IndexOf(name, "attack3"))
					{
						CrossFadeQueued(animationName, 0.15f, QueueMode.PlayNow);
					}
					else if (UnityEngine.Random.RandomRange(0, 4) != 0)
					{
						CrossFadeQueued(animationName, 0.15f, QueueMode.PlayNow);
					}
				}
			}
			else if (IndexOf(name, "sheath"))
			{
				string source2 = mainAniState.name;
				if (IndexOf(source2, "run"))
				{
					string animationName2 = GetAnimationName("run");
					animationName2 += "poseupper";
					if (IndexOf(name, "attack1") || IndexOf(name, "attack2") || IndexOf(name, "attack3"))
					{
						CrossFadeQueued(animationName2, 0.15f, QueueMode.PlayNow);
					}
					else if (UnityEngine.Random.RandomRange(0, 4) != 0)
					{
						CrossFadeQueued(animationName2, 0.15f, QueueMode.PlayNow);
					}
				}
				else if (IndexOf(source2, StrModifyForVehicle("jump")))
				{
					string animationName3 = GetAnimationName(StrModifyForVehicle("jump"));
					CrossFade(animationName3, 0.3f);
				}
				else
				{
					string animationName4 = GetAnimationName(GetStandName());
					CrossFade(animationName4, 0.3f);
				}
			}
			else if (actor.GetComponent<Animation>()[name].wrapMode != WrapMode.Loop)
			{
				string text = SetNextMotion(name);
				Logger.Log("curName " + curMainAniname + " nextName " + text);
				if (!IndexOf(mainAniState.name, "attack") || !(upperAniState != null) || actor.GetComponent<Animation>().IsPlaying(upperAniState.name))
				{
				}
				if (text != null)
				{
					CrossFade(text, 0.3f);
				}
			}
			else
			{
				if (curMainAniname.IndexOf("jump") >= 0 || curMainAniname.IndexOf(StrModifyForVehicle("jump")) >= 0)
				{
					return;
				}
				if (bInvenMode)
				{
					SetInvenMotion();
				}
				else if (IndexOf(name, "stand1"))
				{
					string text2 = GetStandName();
					if (IndexOf(text2, "stand1"))
					{
						switch (UnityEngine.Random.RandomRange(0, 4))
						{
						case 0:
							text2 = GetAnimationName("stand2");
							break;
						case 1:
							text2 = GetAnimationName("stand3");
							break;
						case 2:
							text2 = GetAnimationName("stand4");
							break;
						}
					}
					if (iVehicle > 0)
					{
						text2 = StrModifyForVehicle("stand1");
					}
					CrossFade(text2, 0.3f);
				}
				else if (IndexOf(name, "mount"))
				{
					Logger.Log("mount end");
					if (bBroomstick)
					{
						ActorSkinCombiner actorSkinCombiner = actor.GetComponent(typeof(ActorSkinCombiner)) as ActorSkinCombiner;
						actorSkinCombiner.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: false);
						switch (UnityEngine.Random.RandomRange(0, 2))
						{
						case 0:
							CrossFade("mount1", 0.3f);
							break;
						case 1:
							CrossFade("mount2", 0.3f);
							break;
						}
					}
					else
					{
						AvatarStand();
					}
				}
				else if (IndexOf(name, "ready") && UnityEngine.Random.RandomRange(0, 7) == 0)
				{
					string animationName5 = GetAnimationName(GetStandName());
					CrossFade(animationName5, 0.3f);
				}
			}
		}
	}

	private void EndAnimation(AnimationEvent evt)
	{
		string[] array = evt.animationState.name.Split(new char[1] { ' ' });
		if (evt.animationState.name.Contains("attack"))
		{
			swordtail_off();
		}
		else if (evt.animationState.name.Contains("stickwhillwind"))
		{
			swordtail_off();
		}
		EndAnimation(array[0]);
	}

	private string RunName(string name)
	{
		string result = name;
		switch (avatarstatus.iAniStyle)
		{
		case 1:
			result = "stick" + name;
			break;
		case 2:
			result = "pistol" + name;
			break;
		case 3:
			result = "rifle" + name;
			break;
		case 6:
			result = "bomb" + name;
			break;
		case 4:
			result = "rocket" + name;
			break;
		}
		return result;
	}

	private string StandName(string name)
	{
		string result = name;
		if (!cntutorialscript.IsEvent())
		{
			switch (avatarstatus.iAniStyle)
			{
			case 1:
				result = "stick" + name;
				break;
			case 2:
				result = "pistol" + name;
				break;
			case 3:
				result = "rifle" + name;
				break;
			case 6:
				result = "bomb" + name;
				break;
			case 4:
				result = "rocket" + name;
				break;
			}
		}
		return result;
	}

	private string ReadyName(string name)
	{
		string text = name;
		switch (avatarstatus.iAniStyle)
		{
		case 1:
			text = "stick" + name;
			break;
		case 2:
			text = "pistol" + name;
			Logger.Log(text);
			break;
		case 3:
			text = "rifle" + name;
			break;
		case 6:
			text = "bomb" + name;
			break;
		case 4:
			text = "rocket" + name;
			break;
		}
		return text;
	}

	private string GetAnimationName(string name)
	{
		string result = name;
		string text = name;
		if (text != null)
		{
			text = string.IsInterned(text);
			if ((object)text == "run" || (object)text == "runback" || (object)text == "runpose" || (object)text == "runbackpose")
			{
				result = ((iVehicle <= 0) ? RunName(name) : StrModifyForVehicle(name));
			}
			else if ((object)text == "stand1" || (object)text == "stand2" || (object)text == "stand3" || (object)text == "stand4")
			{
				result = ((iVehicle <= 0) ? StandName(name) : StrModifyForVehicle("stand1"));
			}
			else if ((object)text == "ready")
			{
				result = ReadyName(name);
			}
			else if ((object)text == "attack1" || (object)text == "attack1upper" || (object)text == "attack2" || (object)text == "attack2upper" || (object)text == "attack3" || (object)text == "attack3upper")
			{
				result = RunName(name);
			}
			else if ((object)text == "jump" || (object)text == "jumpend" || (object)text == "jumplandrun" || (object)text == "jumpstart" || (object)text == "jumpstartr" || (object)text == "jumpstartl")
			{
				result = ((iVehicle <= 0) ? ReadyName(name) : StrModifyForVehicle(name));
			}
			else if ((object)text == "swim" || (object)text == "swimback" || (object)text == "swimidle" || (object)text == "swimleft" || (object)text == "swimright")
			{
				result = name;
			}
			else if ((object)text == "dodge" || (object)text == "dodgeupper")
			{
				result = ReadyName(name);
			}
			else if ((object)text == "wound" || (object)text == "woundupper")
			{
				result = ReadyName(name);
			}
			else if ((object)text == "dash" || (object)text == "dashback" || (object)text == "readyspell" || (object)text == "powershot")
			{
				result = RunName(name);
			}
		}
		return result;
	}

	private void MakeUperLayer()
	{
		foreach (AnimationState item in actor.GetComponent<Animation>())
		{
			if (item.name.IndexOf("sheath") >= 0)
			{
				item.layer = 101;
			}
			else if (item.name.IndexOf("wound", 0) >= 0)
			{
				item.blendMode = AnimationBlendMode.Additive;
				item.layer = 104;
				item.weight = 1f;
				item.wrapMode = WrapMode.Once;
			}
			else if (item.name.IndexOf("upper", 0) >= 0)
			{
				item.layer = 101;
			}
			else if (item.name.IndexOf("height", 0) >= 0 || item.name.IndexOf("shape", 0) >= 0)
			{
				item.wrapMode = WrapMode.ClampForever;
			}
			else if (item.name.IndexOf("pistolturnleft", 0) >= 0)
			{
				ArraniLeftState[2] = item;
				item.blendMode = AnimationBlendMode.Additive;
				item.wrapMode = WrapMode.ClampForever;
				item.layer = 102;
				item.weight = 1f;
				item.normalizedTime = 0f;
				item.enabled = false;
			}
			else if (item.name.IndexOf("scooter_turnleft", 0) >= 0)
			{
				ArraniLeftState[5] = item;
				item.blendMode = AnimationBlendMode.Additive;
				item.wrapMode = WrapMode.ClampForever;
				item.layer = 102;
				item.weight = 1f;
				item.normalizedTime = 0f;
				item.enabled = false;
			}
			else if (item.name.IndexOf("scooter_turnright", 0) >= 0)
			{
				ArraniRightState[5] = item;
				item.blendMode = AnimationBlendMode.Additive;
				item.wrapMode = WrapMode.ClampForever;
				item.layer = 102;
				item.weight = 1f;
				item.normalizedTime = 0f;
				item.enabled = false;
			}
			else if (item.name.IndexOf("pistolturnright", 0) >= 0)
			{
				ArraniRightState[2] = item;
				item.blendMode = AnimationBlendMode.Additive;
				item.wrapMode = WrapMode.ClampForever;
				item.layer = 102;
				item.weight = 1f;
				item.normalizedTime = 0f;
				item.enabled = false;
			}
			else if (item.name.IndexOf("rifleturnleft", 0) >= 0)
			{
				ArraniLeftState[3] = item;
				item.blendMode = AnimationBlendMode.Additive;
				item.wrapMode = WrapMode.ClampForever;
				item.layer = 102;
				item.weight = 1f;
				item.normalizedTime = 0f;
				item.enabled = false;
			}
			else if (item.name.IndexOf("rifleturnright", 0) >= 0)
			{
				ArraniRightState[3] = item;
				item.blendMode = AnimationBlendMode.Additive;
				item.wrapMode = WrapMode.ClampForever;
				item.layer = 102;
				item.weight = 1f;
				item.normalizedTime = 0f;
				item.enabled = false;
			}
			else if (item.name.IndexOf("rocketturnleft", 0) >= 0)
			{
				ArraniLeftState[4] = item;
				item.blendMode = AnimationBlendMode.Additive;
				item.wrapMode = WrapMode.ClampForever;
				item.layer = 102;
				item.weight = 1f;
				item.normalizedTime = 0f;
				item.enabled = false;
			}
			else if (item.name.IndexOf("rocketturnright", 0) >= 0)
			{
				ArraniRightState[4] = item;
				item.blendMode = AnimationBlendMode.Additive;
				item.wrapMode = WrapMode.ClampForever;
				item.layer = 102;
				item.weight = 1f;
				item.normalizedTime = 0f;
				item.enabled = false;
			}
			else if (item.name.IndexOf("stickturnleft", 0) >= 0)
			{
				ArraniLeftState[1] = item;
				item.blendMode = AnimationBlendMode.Additive;
				item.wrapMode = WrapMode.ClampForever;
				item.layer = 102;
				item.weight = 1f;
				item.normalizedTime = 0f;
				item.enabled = false;
			}
			else if (item.name.IndexOf("stickturnright", 0) >= 0)
			{
				ArraniRightState[1] = item;
				item.blendMode = AnimationBlendMode.Additive;
				item.wrapMode = WrapMode.ClampForever;
				item.layer = 102;
				item.weight = 1f;
				item.normalizedTime = 0f;
				item.enabled = false;
			}
			else if (item.name.IndexOf("turnleft", 0) >= 0)
			{
				ArraniLeftState[0] = item;
				item.blendMode = AnimationBlendMode.Additive;
				item.wrapMode = WrapMode.ClampForever;
				item.layer = 102;
				item.weight = 1f;
				item.normalizedTime = 0f;
				item.enabled = false;
			}
			else if (item.name.IndexOf("turnright", 0) >= 0)
			{
				ArraniRightState[0] = item;
				item.blendMode = AnimationBlendMode.Additive;
				item.wrapMode = WrapMode.ClampForever;
				item.layer = 102;
				item.weight = 1f;
				item.normalizedTime = 0f;
				item.enabled = false;
			}
			else if (IsNextAnimationToLoop(item.name) != null)
			{
				item.wrapMode = WrapMode.Loop;
			}
			else
			{
				item.wrapMode = WrapMode.Once;
			}
		}
	}

	private bool IsDance()
	{
		if (bEmote)
		{
			NanoContainer nanoContainer = GetComponent(typeof(NanoContainer)) as NanoContainer;
			if ((bool)nanoContainer && (bool)nanoContainer.m_pCurNano)
			{
				return true;
			}
		}
		if (bBroomstick)
		{
			if (bBroomFirst)
			{
				bBroomFirst = false;
				return false;
			}
			return UnityEngine.Random.RandomRange(0, 5) != 0;
		}
		return false;
	}

	public void SetModel(Transform trans)
	{
		if (trans != null)
		{
			actor = trans.gameObject;
			AnimationEventHandler animationEventHandler = actor.GetComponent<Animation>().GetComponent("AnimationEventHandler") as AnimationEventHandler;
			avatarstatus = GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
			personMove = GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
			stat = GetComponent(typeof(Status)) as Status;
			if (personMove != null)
			{
				bOwnUser = true;
			}
			MakeUperLayer();
			string animationName = GetAnimationName("stand1");
			CrossFade(animationName, 0.15f);
			if (animationEventHandler != null)
			{
				animationEventHandler.pEndAnimation = EndAnimation;
				animationEventHandler.pIsStand = IsDance;
			}
		}
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent2[0] = 0;
		cnEvent.SendEvent(cnEvent2);
		aniscript = (AnimationTableScript)cnEvent2[0];
	}

	public void Landing()
	{
		string animationName = GetAnimationName("jumpend");
		if (!actor.GetComponent<Animation>().IsPlaying(animationName))
		{
			CrossFade(animationName, 0.15f);
		}
	}

	public void LandRun()
	{
		string animationName = GetAnimationName(StrModifyForVehicle("jumplandrun"));
		if (!actor.GetComponent<Animation>().IsPlaying(animationName))
		{
			CrossFade(animationName, 0.15f);
		}
	}

	public void AvatarMove(int iMoveDir)
	{
		if (personMove != null && personMove.JumpVelocity > 0f)
		{
			return;
		}
		bRope = false;
		iCurMoveDir = iMoveDir;
		if (iMoveDir == 0)
		{
			AvatarStand();
			return;
		}
		EndEmote();
		string text = "";
		text = ((iMoveDir != 6 && iMoveDir != 5 && iMoveDir != 4) ? StrModifyForVehicle("run") : StrModifyForVehicle("runback"));
		if (mainAniState != null && IndexOf(mainAniState.name, "jump") && !bWater)
		{
			if (bOwnUser && !personMove.JumpFlag && !IndexOf(mainAniState.name, "jumplandrun"))
			{
				LandRun();
			}
			return;
		}
		if (bWater)
		{
			switch (iMoveDir)
			{
			case 1:
				text = "swim";
				break;
			case 2:
			case 3:
				text = "swimright";
				break;
			case 7:
			case 8:
				text = "swimleft";
				break;
			default:
				text = "swimback";
				break;
			}
			iCurMoveDir = 0;
		}
		text = GetAnimationName(text);
		if (!actor.GetComponent<Animation>().IsPlaying(text))
		{
			CrossFade(text, 0.15f);
			float num = CoordUtil.Distance_SToC(avatarstatus.CurAttrib.iRunSpeed);
			if (iMoveDir >= 4 && iMoveDir <= 6)
			{
				num *= 0.5f;
			}
		}
	}

	public void AvatarMoveForce(int iMoveDir)
	{
		if (personMove != null && personMove.JumpVelocity > 0f)
		{
			return;
		}
		bRope = false;
		iCurMoveDir = iMoveDir;
		if (iMoveDir == 0)
		{
			AvatarStandForce();
			return;
		}
		EndEmote();
		string text = "";
		text = ((iMoveDir != 6 && iMoveDir != 5 && iMoveDir != 4) ? StrModifyForVehicle("run") : StrModifyForVehicle("runback"));
		if (bWater)
		{
			switch (iMoveDir)
			{
			case 1:
				text = "swim";
				break;
			case 2:
			case 3:
				text = "swimright";
				break;
			case 7:
			case 8:
				text = "swimleft";
				break;
			default:
				text = "swimback";
				break;
			}
			iCurMoveDir = 0;
		}
		text = GetAnimationName(text);
		if (!actor.GetComponent<Animation>().IsPlaying(text))
		{
			CrossFade(text, 0.15f);
		}
	}

	public void AvatarCallAnimation(string aniName)
	{
		EndEmote();
		if (mainAniState != null)
		{
			string animationName = GetAnimationName(aniName);
			if (animationName != null)
			{
				CrossFade(animationName, 0.15f);
			}
		}
	}

	private void swordtail_on()
	{
		if (swordTrail != null)
		{
			swordTrail.StartAnimating();
		}
	}

	private void swordtail_off()
	{
		if (swordTrail != null)
		{
			swordTrail.StopAnimating();
		}
	}

	public void AvatarWater(bool retWater)
	{
		bool flag = bWater;
		if (stat.iCurHP <= 0)
		{
			bWater = false;
			return;
		}
		bWater = retWater;
		if (retWater != flag)
		{
			AvatarStand();
		}
		if (bWater && (bool)mainAniState && !IndexOf(mainAniState.name, "swim"))
		{
			AvatarStand();
		}
	}

	public void AvatarAttack(bool bUpdate)
	{
		swordtail_on();
		string text = "";
		if (!bUpdate)
		{
			iAttackAniNum = 1;
		}
		if ((bool)upperAniState && !actor.GetComponent<Animation>().IsPlaying(upperAniState.name))
		{
			bLayerAnimation = false;
		}
		if (mainAniState != null)
		{
			bool flag = false;
			if (IndexOf(mainAniState.name, "stand") || IndexOf(mainAniState.name, "ready"))
			{
				text = "attack" + iAttackAniNum;
				text = GetAnimationName(text);
				if (actor.GetComponent<Animation>()[text] == null)
				{
					text = GetAnimationName("attack1");
					iAttackAniNum = 1;
				}
				CrossFade(text, 0.15f);
				flag = true;
				SetAniTypeSpeed(eAniType.eAniType_Attack, GameCondition.GetCoolTimeMax(0), text);
			}
			if ((bool)upperAniState)
			{
			}
			text = "attack" + iAttackAniNum + "upper";
			text = GetAnimationName(text);
			if (actor.GetComponent<Animation>()[text] == null)
			{
				text = GetAnimationName("attack1upper");
				iAttackAniNum = 1;
			}
			if (flag)
			{
				CrossFadeQueued(text, 0.15f, QueueMode.PlayNow);
			}
			else
			{
				CrossFadeQueued(text, 0.15f, QueueMode.PlayNow);
			}
			Logger.Log("++++++++++++++++++@@@@@@@@@@@@@@@@Upper Animation name : " + text + " start!");
			bLayerAnimation = true;
		}
		else
		{
			Logger.Log("++++++++++++++++++@@@@@@@@@@@@@@@@AvatarAttack Skip");
		}
		if (bUpdate)
		{
			iAttackAniNum++;
		}
		else
		{
			iAttackAniNum = 1;
		}
	}

	public void LagMoveStop()
	{
		if (IndexOf(mainAniState.name, "run") && !IndexOf(mainAniState.name, "jump"))
		{
			AvatarMoveForce(0);
		}
	}

	private string GetStandName()
	{
		string result = StrModifyForVehicle("stand1");
		if (bOwnUser && iVehicle == 0 && GameCondition.IsEventCondition(eCondition.eC_Combat) && !cntutorialscript.IsEvent())
		{
			result = "ready";
		}
		if (upperAniState != null && upperAniState.enabled && IndexOf(upperAniState.name, "attack"))
		{
			result = "ready";
		}
		return result;
	}

	public void AvatarStand()
	{
		if (IsSpecialAnimation() || IndexOf(mainAniState.name, "die") || IndexOf(mainAniState.name, "dead") || IndexOf(mainAniState.name, "ready") || bEmote)
		{
			return;
		}
		string text = GetStandName();
		iCurMoveDir = 0;
		if (bWater)
		{
			text = "swimidle";
			text = GetAnimationName(text);
			if (text != null)
			{
				CrossFade(text, 0.15f);
			}
		}
		else
		{
			if ((mainAniState != null && IndexOf(mainAniState.name, StrModifyForVehicle("jump")) && !IndexOf(mainAniState.name, StrModifyForVehicle("jumplandrun"))) || bInvenMode || (!(mainAniState == null) && IndexOf(mainAniState.name, "stand")) || (mainAniState != null && !AnimationSuperiority(mainAniState.name, "stand")))
			{
				return;
			}
			if (bOwnUser)
			{
				if ((bool)personMove && personMove.JumpFlag)
				{
					return;
				}
				if (iVehicle == 0 && GameCondition.IsEventCondition(eCondition.eC_Combat) && !cntutorialscript.IsEvent())
				{
					text = "ready";
				}
			}
			if (upperAniState != null && upperAniState.enabled && IndexOf(upperAniState.name, "attack"))
			{
				text = "ready";
			}
			text = GetAnimationName(text);
			if (text != null)
			{
				CrossFade(text, 0.15f);
			}
		}
	}

	public void AvatarStand_NoBlend()
	{
		if (IndexOf(mainAniState.name, "die") || IndexOf(mainAniState.name, "dead") || IndexOf(mainAniState.name, "ready") || bEmote)
		{
			return;
		}
		string text = GetStandName();
		iCurMoveDir = 0;
		if (bWater)
		{
			text = "swimidle";
			text = GetAnimationName(text);
			if (text != null)
			{
				CrossFade(text, 0.15f);
			}
		}
		else
		{
			if ((mainAniState != null && IndexOf(mainAniState.name, "jump") && !IndexOf(mainAniState.name, "jumplandrun")) || bInvenMode || (!(mainAniState == null) && IndexOf(mainAniState.name, "stand")) || (mainAniState != null && !AnimationSuperiority(mainAniState.name, "stand")))
			{
				return;
			}
			if (bOwnUser)
			{
				if ((bool)personMove && personMove.JumpFlag)
				{
					return;
				}
				if (iVehicle == 0 && GameCondition.IsEventCondition(eCondition.eC_Combat))
				{
					text = "ready";
				}
			}
			if (upperAniState != null && upperAniState.enabled && IndexOf(upperAniState.name, "attack"))
			{
				text = "ready";
			}
			text = GetAnimationName(text);
			if (text != null)
			{
				Play(text);
			}
		}
	}

	public void AvatarStandForce()
	{
		string text = StrModifyForVehicle("stand1");
		iCurMoveDir = 0;
		if (bWater)
		{
			text = "swimidle";
			text = GetAnimationName(text);
			if (text != null)
			{
				CrossFade(text, 0.15f);
			}
			return;
		}
		if (personMove != null && personMove.JumpFlag)
		{
			text = StrModifyForVehicle("jump");
		}
		text = GetAnimationName(text);
		if (text != null)
		{
			CrossFade(text, 0.15f);
		}
	}

	public void AvatarJump()
	{
		if (bOwnUser && stat.iCurHP <= 0)
		{
			return;
		}
		bRope = false;
		EndEmote();
		string text = StrModifyForVehicle("jumpstart");
		if ((!(mainAniState != null) || !IndexOf(mainAniState.name, StrModifyForVehicle("jump")) || IndexOf(mainAniState.name, "end") || IndexOf(mainAniState.name, StrModifyForVehicle("run"))) && mainAniState != null)
		{
			text = GetAnimationName(text);
			if (text != null)
			{
				CrossFade(text, 0.15f);
			}
		}
	}

	public void AvatarJumpPad()
	{
		if (bOwnUser && stat.iCurHP <= 0)
		{
			return;
		}
		bRope = false;
		EndEmote();
		string text = "jumpstart";
		if (mainAniState != null)
		{
			text = GetAnimationName(text);
			if (text != null)
			{
				CrossFade(text, 0.15f);
			}
		}
	}

	public void Avatar_DJump()
	{
		if (!bOwnUser || stat.iCurHP > 0)
		{
			bRope = false;
			EndEmote();
			string text = "jumpstart";
			text = GetAnimationName(text);
			if (text != null)
			{
				Logger.Log("Avatar Double Jump");
				CrossFade(text, 0.15f);
			}
		}
	}

	public void Avatar_DJumpL()
	{
		if (!bOwnUser || stat.iCurHP > 0)
		{
			bRope = false;
			EndEmote();
			string text = "jumpstart_left";
			text = GetAnimationName(text);
			if (text != null)
			{
				Logger.Log("Avatar Double Left Jump");
				CrossFade(text, 0.15f);
			}
		}
	}

	public void Avatar_DJumpR()
	{
		if (!bOwnUser || stat.iCurHP > 0)
		{
			bRope = false;
			EndEmote();
			string text = "jumpstart_right";
			text = GetAnimationName(text);
			if (text != null)
			{
				Logger.Log("Avatar Double Right Jump");
				CrossFade(text, 0.15f);
			}
		}
	}

	public void AvatarJump_NoBlend()
	{
		if (bOwnUser && stat.iCurHP <= 0)
		{
			return;
		}
		bRope = false;
		EndEmote();
		string text = "jumpstart";
		if (mainAniState != null)
		{
			text = GetAnimationName(text);
			if (text != null)
			{
				Play(text);
			}
		}
	}

	public void AvatarSlope(int iFlag)
	{
		bRope = false;
		Logger.Log("AvatarSlope " + iFlag);
		switch (iFlag)
		{
		case 0:
			bSlide = false;
			return;
		case 1:
			bSlide = true;
			break;
		}
		EndEmote();
		string text = "slide";
		if (mainAniState != null)
		{
			text = GetAnimationName(text);
			if (text != null)
			{
				CrossFade(text, 0.35f);
				iCurMoveDir = 0;
			}
		}
	}

	public void AvatarDash(int iFlag)
	{
		bRope = false;
		if (iFlag == 0)
		{
			bDash = false;
			return;
		}
		if (iFlag > 0)
		{
			bDash = true;
		}
		EndEmote();
		string text = GetAnimationName("dash");
		switch (iFlag)
		{
		case 2:
			text = GetAnimationName("readyspell");
			break;
		case 3:
			text = "rifletumbling";
			break;
		case 4:
			text = "stickwhillwind";
			swordtail_on();
			break;
		case 5:
			text = GetAnimationName("dashback");
			break;
		case 6:
			text = "pistoltrifleshot";
			break;
		case 7:
			text = GetAnimationName("powershot");
			break;
		case 8:
			text = "bomesomersault";
			break;
		case 9:
			text = "rocktesomersault";
			break;
		}
		if (text != null)
		{
			Logger.Log("AvatarDash " + text);
			CrossFade(text, 0.1f);
			iCurMoveDir = 0;
		}
	}

	public void AvatarZipline(int iFlag)
	{
		switch (iFlag)
		{
		case 0:
			bZipLine = false;
			Logger.Log("zipline false");
			return;
		case 1:
			bZipLine = true;
			break;
		}
		EndEmote();
		string text = "ropedown";
		if (mainAniState != null)
		{
			HidePistol();
			text = GetAnimationName(text);
			if (text != null)
			{
				Play(text);
				iCurMoveDir = 0;
			}
		}
	}

	public void HidePistol()
	{
		ActorSkinCombiner actorSkinCombiner = actor.GetComponent(typeof(ActorSkinCombiner)) as ActorSkinCombiner;
		actorSkinCombiner.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: false);
	}

	public void ShowPistol()
	{
		ActorSkinCombiner actorSkinCombiner = actor.GetComponent(typeof(ActorSkinCombiner)) as ActorSkinCombiner;
		if (iVehicle == 0)
		{
			actorSkinCombiner.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: true);
		}
		actorSkinCombiner.LinkObjectActive(ActorSkinCombiner.AttachName.Zipline, bActive: false);
	}

	public void AvatarLauncher(bool bUp)
	{
		EndEmote();
		string text = ((!bUp) ? "luncherfly" : "luncher");
		if (mainAniState != null)
		{
			HidePistol();
			text = GetAnimationName(text);
			if (text != null)
			{
				Play(text);
				iCurMoveDir = 0;
			}
		}
	}

	public void AvatarDead()
	{
		bRope = false;
		EndEmote();
		string text = "die";
		text = GetAnimationName(text);
		if (text != null && (!(mainAniState != null) || !IndexOf(mainAniState.name, "die")) && !IndexOf(mainAniState.name, "dead"))
		{
			CrossFade(text, 0.15f);
		}
	}

	public void AvatarEmote(int iEmote)
	{
		if (!IsSpecialAnimation())
		{
			if (bEmoteSend)
			{
				bEmoteSend = false;
			}
			bEmote = true;
			ActorSkinCombiner actorSkinCombiner = actor.GetComponent(typeof(ActorSkinCombiner)) as ActorSkinCombiner;
			actorSkinCombiner.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: false);
			cnEvent cnEvent2 = new cnEvent(1, 1);
			cnEvent2[0] = 3;
			cnEvent2[1] = 0;
			cnEvent2[2] = iEmote;
			cnEvent.SendEvent(cnEvent2);
			EmoteAnimationElement emoteAnimationElement = (EmoteAnimationElement)cnEvent2[0];
			CrossFade(aniscript.m_pAvatarData[emoteAnimationElement.m_iAvatarAnimation].m_szSequenceName, 0.15f);
			NanoContainer nanoContainer = GetComponent(typeof(NanoContainer)) as NanoContainer;
			if ((bool)nanoContainer)
			{
				nanoContainer.SetEmote(emoteAnimationElement.m_iNanoAnimation);
			}
		}
	}

	public void AvatarEmote(string name)
	{
		bEmote = true;
		ActorSkinCombiner actorSkinCombiner = actor.GetComponent(typeof(ActorSkinCombiner)) as ActorSkinCombiner;
		actorSkinCombiner.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: false);
		Play(name);
	}

	public void AvatarBroomStick(bool bFlag)
	{
		bRope = false;
		EndEmote();
		if (bFlag == bBroomstick)
		{
			return;
		}
		bBroomstick = bFlag;
		if (bFlag)
		{
			bBroomFirst = true;
			string aniName = "mount1";
			if ((bool)actor)
			{
				ActorSkinCombiner actorSkinCombiner = actor.GetComponent(typeof(ActorSkinCombiner)) as ActorSkinCombiner;
				actorSkinCombiner.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: false);
			}
			Play(aniName);
			iCurMoveDir = 0;
			StartCoroutine("LoadBroomMonkey");
			return;
		}
		bBroomFirst = false;
		if ((bool)BroomStickObject)
		{
			UnityEngine.Object.Destroy(BroomStickObject);
		}
		else
		{
			StopCoroutine("LoadBroomMonkey");
		}
		ActorSkinCombiner actorSkinCombiner2 = actor.GetComponent(typeof(ActorSkinCombiner)) as ActorSkinCombiner;
		if (iVehicle == 0)
		{
			actorSkinCombiner2.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: true);
		}
		AvatarStand();
		Logger.Log("Broomstick End!!!");
	}

	private IEnumerator LoadBroomMonkey()
	{
		_ = 605;
		_003C_003Ec__CompilerGenerated150 obj = new _003C_003Ec__CompilerGenerated150(0, this);
		return obj;
	}

	public void DamageMotion()
	{
		string text = "woundupper";
		text = GetAnimationName(text);
		if (text != null && (!(mainAniState != null) || !IndexOf(mainAniState.name, "die")) && !IndexOf(mainAniState.name, "dead"))
		{
			actor.GetComponent<Animation>().Play(text);
		}
	}

	public void AvatarOnlyOne()
	{
		bOnlyOne = true;
	}

	private void UpdateTurn()
	{
		if (iCurMoveDir != iOldMoveDir)
		{
			if (iCurMoveDir == 0 || iCurMoveDir == 5 || iCurMoveDir == 1)
			{
				fLeftTurn = 0f;
				fRightTurn = 0f;
			}
			else if (iCurMoveDir == 7)
			{
				fLeftTurn = 1f;
				fRightTurn = 0f;
			}
			else if (iCurMoveDir == 3)
			{
				fLeftTurn = 0f;
				fRightTurn = 1f;
			}
			else if (iCurMoveDir == 8 || iCurMoveDir == 4)
			{
				fLeftTurn = 0.5f;
				fRightTurn = 0f;
			}
			else if (iCurMoveDir == 2 || iCurMoveDir == 6)
			{
				fLeftTurn = 0f;
				fRightTurn = 0.5f;
			}
			if (fCurLeftTurn > fLeftTurn)
			{
				bUpLeftTurn = false;
			}
			else
			{
				bUpLeftTurn = true;
			}
			if (fCurRightTurn > fRightTurn)
			{
				bUpRightTurn = false;
			}
			else
			{
				bUpRightTurn = true;
			}
		}
		if (bUpLeftTurn)
		{
			fCurLeftTurn += Time.deltaTime * fTurnTick;
			if (fCurLeftTurn > fLeftTurn)
			{
				fCurLeftTurn = fLeftTurn;
			}
		}
		else
		{
			fCurLeftTurn -= Time.deltaTime * fTurnTick;
			if (fCurLeftTurn < fLeftTurn)
			{
				fCurLeftTurn = fLeftTurn;
			}
		}
		if (bUpRightTurn)
		{
			fCurRightTurn += Time.deltaTime * fTurnTick;
			if (fCurRightTurn > fRightTurn)
			{
				fCurRightTurn = fRightTurn;
			}
		}
		else
		{
			fCurRightTurn -= Time.deltaTime * fTurnTick;
			if (fCurRightTurn < fRightTurn)
			{
				fCurRightTurn = fRightTurn;
			}
		}
	}

	public void Delay(float fTime)
	{
		bDlelay = true;
		fDelayTime = fTime;
		if ((bool)upperAniState)
		{
			upperAniState.normalizedSpeed = 0f;
			fCurUpperTime = upperAniState.time;
			Logger.Log("!!!!!" + upperAniState.name + " upper Attack Delay : " + fCurUpperTime + " Cur Time : " + Time.time);
		}
		bMainDelay = false;
		if ((bool)mainAniState && IndexOf(mainAniState.name, "attack"))
		{
			bMainDelay = true;
			fCurMainTime = mainAniState.time;
			mainAniState.normalizedSpeed = 0f;
			Logger.Log("!!!!!!!! main Attack Delay : " + fCurMainTime + " Cur Time : " + Time.time);
		}
	}

	public void AvatarRope(int iFlag, int iDir)
	{
		if (iFlag == -1)
		{
			bRope = false;
			return;
		}
		EndEmote();
		bRope = true;
		string text = ((iFlag == 2) ? (iDir switch
		{
			1 => "ropeup", 
			2 => "ropedrop", 
			3 => "ropesturn", 
			_ => "ropestand2", 
		}) : (iDir switch
		{
			1 => "ropeleft", 
			2 => "roperight", 
			_ => "ropestand1", 
		}));
		if (mainAniState != null)
		{
			HidePistol();
			text = GetAnimationName(text);
			if (text != null)
			{
				Play(text);
				iCurMoveDir = 0;
			}
		}
	}

	private void Update()
	{
		UpdateTurn();
		if (iVehicle > 0)
		{
			avatarstatus.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: false);
		}
		if (personMove != null && !bRope && personMove.JumpVelocity > 0f && (curMainAniname.IndexOf("jump") < 0 || curMainAniname.IndexOf("jumpend") >= 0 || curMainAniname.IndexOf("jumpland") >= 0) && curMainAniname.IndexOf("luncher") < 0)
		{
			Logger.Log("ani name " + curMainAniname);
			string animationName = GetAnimationName("jump");
			if (animationName != null)
			{
				CrossFade(animationName, 0.15f);
			}
		}
		if ((bool)mainAniState && !actor.GetComponent<Animation>().IsPlaying(mainAniState.name))
		{
			EndAnimation(mainAniState.name);
		}
		if (bDlelay)
		{
			fDelayTime -= Time.deltaTime;
			if (fDelayTime < 0f)
			{
				if ((bool)upperAniState)
				{
					upperAniState.normalizedSpeed = 1f;
				}
				if ((bool)mainAniState && bMainDelay)
				{
					mainAniState.normalizedSpeed = 1f;
				}
				bDlelay = false;
				Logger.Log("Delay End : " + Time.time);
			}
			else
			{
				if ((bool)upperAniState)
				{
					upperAniState.time = fCurUpperTime;
				}
				if ((bool)mainAniState && bMainDelay)
				{
					mainAniState.time = fCurMainTime;
				}
			}
		}
		int num = avatarstatus.iAniStyle;
		if (avatarstatus.iAniStyle == 6)
		{
			Logger.Log("avatarstatus.iAniStyle == (int)eUserAniSta.eAniSta_bomb ");
			num = 0;
		}
		if (iVehicle == 2)
		{
			num = 5;
		}
		if (ArraniLeftState[num] == null || ArraniRightState[num] == null)
		{
			num = 0;
		}
		ArraniRightState[num].enabled = true;
		ArraniLeftState[num].enabled = true;
		ArraniLeftState[num].normalizedTime = fCurLeftTurn;
		ArraniRightState[num].normalizedTime = fCurRightTurn;
		for (int i = 0; i < 6; i++)
		{
			if (i != num)
			{
				if (ArraniLeftState[i] != null)
				{
					ArraniLeftState[i].enabled = false;
				}
				if (ArraniRightState[i] != null)
				{
					ArraniRightState[i].enabled = false;
				}
			}
		}
		iOldMoveDir = iCurMoveDir;
	}

	public void ChangeWpn(int n)
	{
		Logger.Log("ChangeWpn");
		if (!IsSpecialAnimation())
		{
			CrossFadeQueued("sheath", 0.15f, QueueMode.PlayNow);
		}
	}

	public void AvatarSkill(string name, float fMaxPlayTime)
	{
		SetAniTypeSpeed(eAniType.eAniType_Attack, fMaxPlayTime, name);
		CrossFade(name, 0.15f);
	}

	public void SetAniTypeSpeed(eAniType type, float fMaxPlayTime, string name)
	{
		if (type != eAniType.eAniType_Move && type == eAniType.eAniType_Attack)
		{
			AnimationState animationState = actor.GetComponent<Animation>()[name];
			if (fMaxPlayTime < animationState.length)
			{
				animationState.speed = fMaxPlayTime / animationState.length;
			}
		}
	}

	public void ChangeAniSpeed()
	{
		string text = "";
		bool flag = true;
		int num = 1;
		if (iVehicle > 0)
		{
			return;
		}
		while (flag)
		{
			text = "attack" + num;
			text = GetAnimationName(text);
			if (actor.GetComponent<Animation>()[text] == null)
			{
				text = GetAnimationName("attack1");
				flag = false;
				if (actor.GetComponent<Animation>()[text] != null)
				{
					AnimationState animationState = actor.GetComponent<Animation>()[text];
					if ((float)avatarstatus.CurAttrib.iDelayTime * 0.1f < animationState.length)
					{
						animationState.speed = (float)avatarstatus.CurAttrib.iDelayTime * 0.1f / animationState.length * 0.9f;
					}
					else
					{
						animationState.speed = 1f;
					}
				}
			}
			else
			{
				AnimationState animationState2 = actor.GetComponent<Animation>()[text];
				if ((float)avatarstatus.CurAttrib.iDelayTime * 0.1f < animationState2.length)
				{
					animationState2.speed = (float)avatarstatus.CurAttrib.iDelayTime * 0.1f / animationState2.length * 0.9f;
				}
				else
				{
					animationState2.speed = 1f;
				}
			}
			text = "attack" + num + "upper";
			text = GetAnimationName(text);
			if (actor.GetComponent<Animation>()[text] == null)
			{
				text = GetAnimationName("attack1upper");
				flag = false;
				if (actor.GetComponent<Animation>()[text] != null)
				{
					AnimationState animationState3 = actor.GetComponent<Animation>()[text];
					if ((float)avatarstatus.CurAttrib.iDelayTime * 0.1f < animationState3.length)
					{
						animationState3.speed = (float)avatarstatus.CurAttrib.iDelayTime * 0.1f / animationState3.length * 0.9f;
					}
					else
					{
						animationState3.speed = 1f;
					}
				}
			}
			else
			{
				AnimationState animationState4 = actor.GetComponent<Animation>()[text];
				if ((float)avatarstatus.CurAttrib.iDelayTime * 0.1f < animationState4.length)
				{
					animationState4.speed = (float)avatarstatus.CurAttrib.iDelayTime * 0.1f / animationState4.length * 0.9f;
				}
				else
				{
					animationState4.speed = 1f;
				}
			}
			num++;
		}
		text = "run";
		text = GetAnimationName(text);
		if (actor.GetComponent<Animation>()[text] != null)
		{
			AnimationState animationState5 = actor.GetComponent<Animation>()[text];
			if (CoordUtil.Distance_SToC(avatarstatus.CurAttrib.iRunSpeed) < CoordUtil.Distance_SToC(localized.DefaultSpeed))
			{
				animationState5.speed = CoordUtil.Distance_SToC(avatarstatus.CurAttrib.iRunSpeed) / CoordUtil.Distance_SToC(localized.DefaultSpeed);
			}
			else
			{
				animationState5.speed = 1f;
			}
		}
	}
}

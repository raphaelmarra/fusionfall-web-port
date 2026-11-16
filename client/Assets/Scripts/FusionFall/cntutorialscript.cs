using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

public class cntutorialscript : MonoBehaviour
{
	public enum eCheckEvent
	{
		CameraAngle,
		MoveEvent,
		TurnEvent,
		JumpEvent,
		UseSkill,
		DeadNpc,
		DamageNpc,
		DamageUser,
		EquipWpn,
		ChangeWpn,
		FreeChat,
		NnanoEquip,
		NanoUnequip,
		NanoActive,
		NanoEquipcount,
		NanoCharge,
		VendorStart,
		VendorBuy,
		UseJumpPad,
		UseLauncher,
		UseZipLine,
		UseMoveplatform,
		UseSlide,
		QuestEnd,
		EquipHat,
		ItemChange,
		OpenInventory,
		BuffShiny,
		TaskStart,
		ActiveNanoID,
		OpenNanoManager,
		EquipWpn2,
		NpcWarp,
		NpcIconClose,
		Max
	}

	public enum eControlUI
	{
		None,
		NanoCom,
		NanoComMenu,
		MenuChat,
		Inventory,
		NanoManager,
		NPC_Info,
		NanoWheel,
		Mob_Info,
		WorldMap,
		NpcInteraction,
		MissionAccept,
		MissionReward,
		MissionJournal,
		Max
	}

	public enum eSceneNumber
	{
		None,
		BasicMoveEvent,
		BasicCombatEvent_A,
		BasicCombatEvent_B,
		BasicCombatEvent_C,
		Infection_Event_A,
		Infection_Event_B,
		Infection_Event_C,
		Infection_Event_D,
		NanoPower_Event_A,
		NanoPower_Event_A2,
		NanoPower_Event_B
	}

	public enum eLock
	{
		Front,
		Back,
		Side,
		Turn,
		Jump,
		Attack,
		NanoPower,
		WpnChange,
		Menu,
		Inventory,
		Option,
		Journal,
		Social,
		WorldMap,
		EMail,
		Quit,
		ModeChange,
		Mouse,
		NanoActive,
		Max
	}

	private enum eFlagType
	{
		None,
		StepNum,
		ChapterNum
	}

	private enum eAnidirection
	{
		None,
		Left,
		Right,
		Up,
		Down
	}

	private class TutDisplay
	{
		public Texture ShowTexture;

		public Rect TexRect;

		public eAnidirection dir;

		public Vector3 vPos;

		public bool b3DPos;
	}

	private class StringDisplay
	{
		public string strSubText;

		public Vector2 TextPos;

		public Color subColor;
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated123 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated585
		{
			internal float _003C466_003AfVolume_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated586
		{
			internal float _003C467_003AcurrentVolumeModifier_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated587
		{
			internal float _003C468_003AfModifier_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated588
		{
			internal int _003C469_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated589
		{
			internal AudioClip _003C470_003Abgm_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated590
		{
			internal AssetLoader.ResultHolder _003C471_003Arh_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated591
		{
			internal int _003C472_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated592
		{
			internal int _003C473_003Ai_003E;
		}

		internal AudioSource _003C124_003AaudioSource_003E;

		internal string _003C124_003AsongName_003E;

		internal cntutorialscript _003C124_003A_003C_003ETHIS_003E;

		internal bool _003C124_003AbLoop_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated589 _003C124_003Ascope470_003E;

		internal _003C_003Ec__CompilerGenerated592 _003C124_003Ascope473_003E;

		internal _003C_003Ec__CompilerGenerated587 _003C124_003Ascope468_003E;

		internal _003C_003Ec__CompilerGenerated586 _003C124_003Ascope467_003E;

		internal _003C_003Ec__CompilerGenerated590 _003C124_003Ascope471_003E;

		internal _003C_003Ec__CompilerGenerated585 _003C124_003Ascope466_003E;

		internal _003C_003Ec__CompilerGenerated588 _003C124_003Ascope469_003E;

		internal _003C_003Ec__CompilerGenerated591 _003C124_003Ascope472_003E;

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

		public _003C_003Ec__CompilerGenerated123(int _0024PC, cntutorialscript parent)
		{
			this._0024PC = _0024PC;
			_003C124_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					if ((bool)_003C124_003AaudioSource_003E && (bool)_003C124_003AaudioSource_003E.clip && _003C124_003AaudioSource_003E.clip.name == _003C124_003AsongName_003E)
					{
						_0024PC = -1;
						goto default;
					}
					_ = 452;
					_003C124_003Ascope466_003E = new _003C_003Ec__CompilerGenerated585();
					_003C124_003Ascope466_003E._003C466_003AfVolume_003E = 1f;
					if (_003C124_003AaudioSource_003E == _003C124_003A_003C_003ETHIS_003E.MusicAudio)
					{
						_003C124_003Ascope466_003E._003C466_003AfVolume_003E = cnOption.soundOption.GetMusicVolume();
					}
					if (_003C124_003AaudioSource_003E == _003C124_003A_003C_003ETHIS_003E.AmbientAudio)
					{
						_003C124_003Ascope466_003E._003C466_003AfVolume_003E = cnOption.soundOption.GetAmbientVolume();
					}
					_ = 453;
					_003C124_003Ascope467_003E = new _003C_003Ec__CompilerGenerated586();
					_003C124_003Ascope467_003E._003C467_003AcurrentVolumeModifier_003E = 1f;
					if (_003C124_003AsongName_003E.Contains("none"))
					{
						if ((bool)_003C124_003AaudioSource_003E.clip && _003C124_003AaudioSource_003E.isPlaying)
						{
							_ = 454;
							_003C124_003Ascope468_003E = new _003C_003Ec__CompilerGenerated587();
							_003C124_003Ascope468_003E._003C468_003AfModifier_003E = 1f;
							_ = 455;
							_003C124_003Ascope469_003E = new _003C_003Ec__CompilerGenerated588();
							_003C124_003Ascope469_003E._003C469_003Ai_003E = 0;
							goto IL_01e5;
						}
						goto IL_04c7;
					}
					_ = 456;
					_003C124_003Ascope470_003E = new _003C_003Ec__CompilerGenerated589();
					_003C124_003Ascope470_003E._003C470_003Abgm_003E = _003C124_003AaudioSource_003E.clip;
					_ = 457;
					_003C124_003Ascope471_003E = new _003C_003Ec__CompilerGenerated590();
					_003C124_003Ascope471_003E._003C471_003Arh_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad("Tut Sound/" + _003C124_003AsongName_003E + ".mp3", typeof(AudioClip), _003C124_003Ascope471_003E._003C471_003Arh_003E);
					_0024PC = 2;
					break;
				case 1:
					_003C124_003Ascope469_003E._003C469_003Ai_003E++;
					goto IL_01e5;
				case 2:
					if (_003C124_003Ascope471_003E._003C471_003Arh_003E.result == null)
					{
						Debug.LogError("Failed Loading music");
					}
					_003C124_003Ascope470_003E._003C470_003Abgm_003E = _003C124_003Ascope471_003E._003C471_003Arh_003E.result as AudioClip;
					if (_003C124_003Ascope470_003E._003C470_003Abgm_003E == null)
					{
						_0024current = 0;
						_0024PC = 3;
						break;
					}
					goto case 3;
				case 3:
					_ = 458;
					_003C124_003Ascope472_003E = new _003C_003Ec__CompilerGenerated591();
					_003C124_003Ascope472_003E._003C472_003Ai_003E = 0;
					goto IL_039f;
				case 4:
					_003C124_003Ascope472_003E._003C472_003Ai_003E++;
					goto IL_039f;
				case 5:
					_003C124_003Ascope473_003E._003C473_003Ai_003E++;
					goto IL_049f;
				default:
					{
						return false;
					}
					IL_01e5:
					if (_003C124_003Ascope469_003E._003C469_003Ai_003E < 10)
					{
						_003C124_003Ascope468_003E._003C468_003AfModifier_003E -= 0.1f;
						_003C124_003AaudioSource_003E.volume = _003C124_003Ascope466_003E._003C466_003AfVolume_003E * _003C124_003Ascope468_003E._003C468_003AfModifier_003E;
						_0024current = new WaitForSeconds(0.05f);
						_0024PC = 1;
						break;
					}
					_003C124_003AaudioSource_003E.Stop();
					_003C124_003AaudioSource_003E.clip = null;
					goto IL_04c7;
					IL_04b1:
					_003C124_003AaudioSource_003E.volume = _003C124_003Ascope466_003E._003C466_003AfVolume_003E;
					goto IL_04c7;
					IL_039f:
					if (_003C124_003Ascope472_003E._003C472_003Ai_003E < 10)
					{
						_003C124_003Ascope467_003E._003C467_003AcurrentVolumeModifier_003E -= 0.1f;
						_003C124_003AaudioSource_003E.volume = _003C124_003Ascope466_003E._003C466_003AfVolume_003E * _003C124_003Ascope467_003E._003C467_003AcurrentVolumeModifier_003E;
						_0024current = new WaitForSeconds(0.05f);
						_0024PC = 4;
						break;
					}
					_003C124_003AaudioSource_003E.volume = 0f;
					_003C124_003AaudioSource_003E.Stop();
					_003C124_003AaudioSource_003E.clip = _003C124_003Ascope470_003E._003C470_003Abgm_003E;
					if ((bool)_003C124_003Ascope470_003E._003C470_003Abgm_003E)
					{
						_003C124_003AaudioSource_003E.loop = _003C124_003AbLoop_003E;
						_003C124_003AaudioSource_003E.Play();
						_ = 459;
						_003C124_003Ascope473_003E = new _003C_003Ec__CompilerGenerated592();
						_003C124_003Ascope473_003E._003C473_003Ai_003E = 0;
						goto IL_049f;
					}
					goto IL_04b1;
					IL_049f:
					if (_003C124_003Ascope473_003E._003C473_003Ai_003E < 10)
					{
						_003C124_003Ascope467_003E._003C467_003AcurrentVolumeModifier_003E += 0.1f;
						_003C124_003AaudioSource_003E.volume = _003C124_003Ascope466_003E._003C466_003AfVolume_003E * _003C124_003Ascope467_003E._003C467_003AcurrentVolumeModifier_003E;
						_0024current = new WaitForSeconds(0.05f);
						_0024PC = 5;
						break;
					}
					goto IL_04b1;
					IL_04c7:
					if (_003C124_003AaudioSource_003E == _003C124_003A_003C_003ETHIS_003E.MusicAudio)
					{
						_003C124_003Ascope466_003E._003C466_003AfVolume_003E = cnOption.soundOption.GetMusicVolume();
					}
					if (_003C124_003AaudioSource_003E == _003C124_003A_003C_003ETHIS_003E.AmbientAudio)
					{
						_003C124_003Ascope466_003E._003C466_003AfVolume_003E = cnOption.soundOption.GetAmbientVolume();
					}
					_003C124_003AaudioSource_003E.volume = _003C124_003Ascope466_003E._003C466_003AfVolume_003E;
					_0024PC = -1;
					goto default;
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
			case 4:
			case 5:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated124 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated593
		{
			internal cnMainGame _003C474_003Agame_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated594
		{
			internal GameObject _003C475_003Aambient_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated595
		{
			internal GameObject _003C476_003Amusic_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated596
		{
			internal sNanoInfo _003C477_003Ainfo_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated597
		{
			internal EventNanoController _003C478_003Acon_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated598
		{
			internal Transform _003C479_003Aprefab_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated599
		{
			internal cnAvatarStatus _003C480_003Aavstatus_003E;
		}

		internal cntutorialscript _003C125_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated594 _003C125_003Ascope475_003E;

		internal _003C_003Ec__CompilerGenerated593 _003C125_003Ascope474_003E;

		internal _003C_003Ec__CompilerGenerated599 _003C125_003Ascope480_003E;

		internal _003C_003Ec__CompilerGenerated597 _003C125_003Ascope478_003E;

		internal _003C_003Ec__CompilerGenerated598 _003C125_003Ascope479_003E;

		internal _003C_003Ec__CompilerGenerated596 _003C125_003Ascope477_003E;

		internal _003C_003Ec__CompilerGenerated595 _003C125_003Ascope476_003E;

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

		public _003C_003Ec__CompilerGenerated124(int _0024PC, cntutorialscript parent)
		{
			this._0024PC = _0024PC;
			_003C125_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				Transform transform;
				Vector3 position;
				switch (_0024PC)
				{
				case 0:
					if (AssetLoader.UseWWW())
					{
						goto case 1;
					}
					goto IL_0067;
				case 1:
					if (!AssetLoader.IsWWWLoaded("Tutorial.resourceFile"))
					{
						_0024current = 0;
						_0024PC = 1;
						break;
					}
					goto case 2;
				case 2:
					if (!AssetLoader.IsWWWLoaded("NpcTexture.resourceFile"))
					{
						_0024current = 0;
						_0024PC = 2;
						break;
					}
					goto IL_0067;
				default:
					{
						return false;
					}
					IL_0067:
					_ = 460;
					_003C125_003Ascope474_003E = new _003C_003Ec__CompilerGenerated593();
					_003C125_003Ascope474_003E._003C474_003Agame_003E = _003C125_003A_003C_003ETHIS_003E.GetComponent(typeof(cnMainGame)) as cnMainGame;
					if ((bool)_003C125_003Ascope474_003E._003C474_003Agame_003E)
					{
						_003C125_003Ascope474_003E._003C474_003Agame_003E.HUD.SendMessage("ForceSetViewMenu", false);
					}
					_ = 461;
					_003C125_003Ascope475_003E = new _003C_003Ec__CompilerGenerated594();
					_003C125_003Ascope475_003E._003C475_003Aambient_003E = new GameObject();
					_003C125_003A_003C_003ETHIS_003E.AmbientAudio = _003C125_003Ascope475_003E._003C475_003Aambient_003E.AddComponent<AudioSource>() as AudioSource;
					_003C125_003A_003C_003ETHIS_003E.AmbientAudio.loop = true;
					_ = 462;
					_003C125_003Ascope476_003E = new _003C_003Ec__CompilerGenerated595();
					_003C125_003Ascope476_003E._003C476_003Amusic_003E = new GameObject();
					_003C125_003A_003C_003ETHIS_003E.MusicAudio = _003C125_003Ascope476_003E._003C476_003Amusic_003E.AddComponent<AudioSource>() as AudioSource;
					_003C125_003A_003C_003ETHIS_003E.MusicAudio.loop = true;
					_003C125_003A_003C_003ETHIS_003E.ClearFlag();
					_003C125_003A_003C_003ETHIS_003E.ClearVar();
					bDontKill = false;
					bMyPointEvent = false;
					bWayPointEvent = false;
					_003C125_003A_003C_003ETHIS_003E.pNewNano = new GameObject("newNano");
					_003C125_003A_003C_003ETHIS_003E.pNewNano.AddComponent(typeof(EventNanoAnimation));
					_003C125_003A_003C_003ETHIS_003E.pNewNano.AddComponent(typeof(EventNanoController));
					_ = 463;
					_003C125_003Ascope477_003E = new _003C_003Ec__CompilerGenerated596();
					_003C125_003Ascope477_003E._003C477_003Ainfo_003E = default;
					_003C125_003Ascope477_003E._003C477_003Ainfo_003E.iNanoID = 1;
					_ = 464;
					_003C125_003Ascope478_003E = new _003C_003Ec__CompilerGenerated597();
					_003C125_003Ascope478_003E._003C478_003Acon_003E = _003C125_003A_003C_003ETHIS_003E.pNewNano.GetComponent(typeof(EventNanoController)) as EventNanoController;
					_003C125_003Ascope478_003E._003C478_003Acon_003E.SetType(_003C125_003Ascope477_003E._003C477_003Ainfo_003E);
					transform = _003C125_003A_003C_003ETHIS_003E.pNewNano.transform;
					position = new Vector3(-1000f, 0f, -3000f);
					transform.position = position;
					_ = 465;
					_003C125_003Ascope479_003E = new _003C_003Ec__CompilerGenerated598();
					_003C125_003Ascope479_003E._003C479_003Aprefab_003E = (Transform)AssetLoader.Load("Mob/etc_domeglass_04.kfm", typeof(Transform));
					if ((bool)_003C125_003Ascope479_003E._003C479_003Aprefab_003E)
					{
						cntutorialscript cntutorialscript2 = _003C125_003A_003C_003ETHIS_003E;
						Transform original = _003C125_003Ascope479_003E._003C479_003Aprefab_003E;
						Vector3 position2 = new Vector3(-1000f, 0f, -3000f);
						cntutorialscript2.Dome = (Transform)UnityEngine.Object.Instantiate((UnityEngine.Object)original, position2, Quaternion.Euler(0f, 0f, 0f));
					}
					_003C125_003A_003C_003ETHIS_003E.TextureList.Clear();
					_003C125_003A_003C_003ETHIS_003E.StringList.Clear();
					_003C125_003A_003C_003ETHIS_003E.CinematicScreenFalg = false;
					_003C125_003A_003C_003ETHIS_003E.SubTitle = "";
					_003C125_003A_003C_003ETHIS_003E.VOSubTitle = "";
					_003C125_003A_003C_003ETHIS_003E.AddNpc(973f, 702f, -76f, 2968, 2);
					_003C125_003A_003C_003ETHIS_003E.AngleNpc(88, 2);
					_003C125_003A_003C_003ETHIS_003E.PlayAmbient("TutorialMain_wAmbient_Loop");
					_003C125_003A_003C_003ETHIS_003E.PlayBGM("none", bLoop: false);
					if (!Application.isEditor)
					{
						_003C125_003A_003C_003ETHIS_003E.AllLockInput();
						_003C125_003A_003C_003ETHIS_003E.bFadeIn = true;
						_003C125_003A_003C_003ETHIS_003E.fFadeAlpha = 1f;
						_003C125_003A_003C_003ETHIS_003E.scriptmain = _003C125_003A_003C_003ETHIS_003E.Chapter_02;
					}
					else
					{
						if (localized.local == eLocal.US)
						{
							_003C125_003A_003C_003ETHIS_003E.EquipItem(0, 328, 0);
						}
						else
						{
							_ = 466;
							_003C125_003Ascope480_003E = new _003C_003Ec__CompilerGenerated599();
							_003C125_003Ascope480_003E._003C480_003Aavstatus_003E = _003C125_003A_003C_003ETHIS_003E.myuser.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
							if (_003C125_003Ascope480_003E._003C480_003Aavstatus_003E.iClass == 2)
							{
								_003C125_003A_003C_003ETHIS_003E.EquipItem(0, 43, 0);
							}
							if (_003C125_003Ascope480_003E._003C480_003Aavstatus_003E.iClass == 3)
							{
								_003C125_003A_003C_003ETHIS_003E.EquipItem(0, 328, 0);
							}
							if (_003C125_003Ascope480_003E._003C480_003Aavstatus_003E.iClass == 4)
							{
								_003C125_003A_003C_003ETHIS_003E.EquipItem(0, 197, 0);
							}
						}
						_003C125_003A_003C_003ETHIS_003E.scriptmain = _003C125_003A_003C_003ETHIS_003E.Chapter_06;
						_003C125_003A_003C_003ETHIS_003E.AddNpc(597f, 789f, -82f, 2672, 1007);
						_003C125_003A_003C_003ETHIS_003E.AngleNpc(275, 1007);
						_003C125_003A_003C_003ETHIS_003E.AddNpc(596f, 784f, -82f, 2375, 1008);
						_003C125_003A_003C_003ETHIS_003E.StartTask(2250);
						Transform transform2 = _003C125_003A_003C_003ETHIS_003E.myuser.transform;
						Vector3 position3 = new Vector3(607f, -82f, 775f);
						transform2.position = position3;
					}
					_003C125_003A_003C_003ETHIS_003E.bInit = true;
					_0024PC = -1;
					goto default;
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
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated125 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated600
		{
			internal Transform _003C481_003An1_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated601
		{
			internal Transform _003C482_003Adex_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated602
		{
			internal Transform _003C483_003Abloosom_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated603
		{
			internal Transform _003C484_003Abubbles_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated604
		{
			internal Transform _003C485_003Abcup_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated605
		{
			internal int _003C486_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated606
		{
			internal string _003C487_003Atitle_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated607
		{
			internal int _003C488_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated608
		{
			internal int _003C489_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated609
		{
			internal int _003C490_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated610
		{
			internal Vector3 _003C491_003Apos_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated611
		{
			internal int _003C492_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated612
		{
			internal Vector3 _003C493_003Apos_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated613
		{
			internal Transform _003C494_003Ajack_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated614
		{
			internal int _003C495_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated615
		{
			internal int _003C496_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated616
		{
			internal Transform _003C497_003Adeadmob_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated617
		{
			internal Transform _003C498_003Amob_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated618
		{
			internal Vector3 _003C499_003AkTo_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated619
		{
			internal Transform _003C500_003An5_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated620
		{
			internal Transform _003C501_003Aben_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated621
		{
			internal int _003C502_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated622
		{
			internal int _003C503_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated623
		{
			internal int _003C504_003Ai_003E;
		}

		internal cntutorialscript _003C126_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated607 _003C126_003Ascope488_003E;

		internal _003C_003Ec__CompilerGenerated613 _003C126_003Ascope494_003E;

		internal _003C_003Ec__CompilerGenerated605 _003C126_003Ascope486_003E;

		internal _003C_003Ec__CompilerGenerated616 _003C126_003Ascope497_003E;

		internal _003C_003Ec__CompilerGenerated622 _003C126_003Ascope503_003E;

		internal _003C_003Ec__CompilerGenerated604 _003C126_003Ascope485_003E;

		internal _003C_003Ec__CompilerGenerated611 _003C126_003Ascope492_003E;

		internal _003C_003Ec__CompilerGenerated619 _003C126_003Ascope500_003E;

		internal _003C_003Ec__CompilerGenerated602 _003C126_003Ascope483_003E;

		internal _003C_003Ec__CompilerGenerated608 _003C126_003Ascope489_003E;

		internal _003C_003Ec__CompilerGenerated617 _003C126_003Ascope498_003E;

		internal _003C_003Ec__CompilerGenerated610 _003C126_003Ascope491_003E;

		internal _003C_003Ec__CompilerGenerated606 _003C126_003Ascope487_003E;

		internal _003C_003Ec__CompilerGenerated612 _003C126_003Ascope493_003E;

		internal _003C_003Ec__CompilerGenerated623 _003C126_003Ascope504_003E;

		internal _003C_003Ec__CompilerGenerated614 _003C126_003Ascope495_003E;

		internal _003C_003Ec__CompilerGenerated621 _003C126_003Ascope502_003E;

		internal _003C_003Ec__CompilerGenerated603 _003C126_003Ascope484_003E;

		internal _003C_003Ec__CompilerGenerated609 _003C126_003Ascope490_003E;

		internal _003C_003Ec__CompilerGenerated615 _003C126_003Ascope496_003E;

		internal _003C_003Ec__CompilerGenerated600 _003C126_003Ascope481_003E;

		internal _003C_003Ec__CompilerGenerated620 _003C126_003Ascope501_003E;

		internal _003C_003Ec__CompilerGenerated618 _003C126_003Ascope499_003E;

		internal _003C_003Ec__CompilerGenerated601 _003C126_003Ascope482_003E;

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

		public _003C_003Ec__CompilerGenerated125(int _0024PC, cntutorialscript parent)
		{
			this._0024PC = _0024PC;
			_003C126_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				ref Vector3 kCTargetPosition = ref RefVazio<Vector3>.Valor;
				cntutorialscript cntutorialscript6;
				Vector3 kCTargetPosition2;
				Vector3 vector;
				cntutorialscript cntutorialscript7;
				Vector3 kCTargetPosition3;
				Vector3 vector2;
				Transform transform2;
				Vector3 position;
				Transform transform3;
				Vector3 position2;
				Transform transform4;
				Vector3 position3;
				Transform transform5;
				Vector3 position4;
				Transform transform6;
				Vector3 position5;
				ref Vector3 kCTargetPosition6 = ref RefVazio<Vector3>.Valor;
				switch (_0024PC)
				{
				case 0:
					EffectController.PreloadEffect(767);
					SoundUtil.SetPlayer(null);
					_003C126_003A_003C_003ETHIS_003E.Push_HideHUD();
					bEventScene = true;
					_003C126_003A_003C_003ETHIS_003E.userani.AvatarEmote("staying");
					_003C126_003A_003C_003ETHIS_003E.VoiceOff();
					_003C126_003A_003C_003ETHIS_003E.AddNpc(541f, 657f, -105f, 2669, 100);
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(270, 100);
					_003C126_003A_003C_003ETHIS_003E.AnimationNpc("run", 100);
					_003C126_003A_003C_003ETHIS_003E.AddNpc(541f, 653f, -105f, 2670, 101);
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(270, 101);
					_003C126_003A_003C_003ETHIS_003E.AnimationNpc("run", 101);
					_003C126_003A_003C_003ETHIS_003E.AddNpc(883f, 693f, -34f, 2666, 203);
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(194, 203);
					_ = 467;
					_003C126_003Ascope481_003E = new _003C_003Ec__CompilerGenerated600();
					_003C126_003Ascope481_003E._003C481_003An1_003E = _003C126_003A_003C_003ETHIS_003E.AddNpc(903f, 724f, 11f, 2667, 204);
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(175, 204);
					_003C126_003A_003C_003ETHIS_003E.AnimationNpc("melee1", 204);
					_ = 468;
					_003C126_003Ascope482_003E = new _003C_003Ec__CompilerGenerated601();
					_003C126_003Ascope482_003E._003C482_003Adex_003E = _003C126_003A_003C_003ETHIS_003E.AddNpc(903f, 723f, 11f, 2668, 205);
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(1, 205);
					_003C126_003A_003C_003ETHIS_003E.AddNpc(908f, 745f, -14f, 2674, 305);
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(127, 305);
					_003C126_003A_003C_003ETHIS_003E.AddNpc(884f, 694f, -34f, 2674, 314);
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(59, 314);
					_003C126_003A_003C_003ETHIS_003E.AddNpc(883f, 694f, -34f, 2674, 315);
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(347, 315);
					_003C126_003A_003C_003ETHIS_003E.AddNpc(883f, 709f, -34f, 2674, 316);
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(24, 316);
					_003C126_003A_003C_003ETHIS_003E.AddNpc(885f, 692f, -34f, 2674, 317);
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(86, 317);
					_003C126_003A_003C_003ETHIS_003E.AddNpc(905f, 727f, 11f, 2674, 321);
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(7, 321);
					_003C126_003A_003C_003ETHIS_003E.AddNpc(902f, 726f, 11f, 2674, 322);
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(324, 322);
					_003C126_003A_003C_003ETHIS_003E.AddNpc(904f, 726f, 11f, 2674, 323);
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(1, 323);
					_003C126_003A_003C_003ETHIS_003E.AddNpc(904f, 719f, 11f, 2674, 324);
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(191, 324);
					_003C126_003A_003C_003ETHIS_003E.AddNpc(906f, 719f, 11f, 2674, 325);
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(125, 325);
					_003C126_003A_003C_003ETHIS_003E.AddNpc(903f, 716f, 11f, 2674, 326);
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(180, 326);
					_ = 469;
					_003C126_003Ascope483_003E = new _003C_003Ec__CompilerGenerated602();
					_003C126_003Ascope483_003E._003C483_003Abloosom_003E = _003C126_003A_003C_003ETHIS_003E.AddNpc(908f, 745f, -15f, 2663, 200);
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(354, 200);
					_ = 470;
					_003C126_003Ascope484_003E = new _003C_003Ec__CompilerGenerated603();
					_003C126_003Ascope484_003E._003C484_003Abubbles_003E = _003C126_003A_003C_003ETHIS_003E.AddNpc(912f, 742f, -15f, 2664, 201);
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(500, 201);
					_ = 471;
					_003C126_003Ascope485_003E = new _003C_003Ec__CompilerGenerated604();
					_003C126_003Ascope485_003E._003C485_003Abcup_003E = _003C126_003A_003C_003ETHIS_003E.AddNpc(906f, 747f, -15f, 2665, 202);
					_003C126_003Ascope485_003E._003C485_003Abcup_003E.SendMessage("SetForceUpdate", true);
					_003C126_003Ascope483_003E._003C483_003Abloosom_003E.SendMessage("SetForceUpdate", true);
					_003C126_003Ascope484_003E._003C484_003Abubbles_003E.SendMessage("SetForceUpdate", true);
					_003C126_003A_003C_003ETHIS_003E.AnimationNpc("run", 202);
					_003C126_003A_003C_003ETHIS_003E.CinematicScreenFalg = true;
					_003C126_003A_003C_003ETHIS_003E.bFadeIn = true;
					_003C126_003A_003C_003ETHIS_003E.userani.AvatarEmote("staying");
					_ = 472;
					_003C126_003Ascope486_003E = new _003C_003Ec__CompilerGenerated605();
					_003C126_003Ascope486_003E._003C486_003Ai_003E = 0;
					goto IL_0649;
				case 1:
					_003C126_003Ascope486_003E._003C486_003Ai_003E++;
					goto IL_0649;
				case 2:
					_003C126_003A_003C_003ETHIS_003E.fSubTitleAlpha = 1f;
					_ = 473;
					_003C126_003Ascope487_003E = new _003C_003Ec__CompilerGenerated606();
					_003C126_003Ascope487_003E._003C487_003Atitle_003E = TextManager.GetStr("TECH SQUARE.%sTHE FUTURE.", "\n");
					_003C126_003A_003C_003ETHIS_003E.UISFXOut("TechSquareText_Typed");
					_ = 474;
					_003C126_003Ascope488_003E = new _003C_003Ec__CompilerGenerated607();
					_003C126_003Ascope488_003E._003C488_003Ai_003E = 1;
					goto IL_0784;
				case 3:
					_003C126_003Ascope488_003E._003C488_003Ai_003E++;
					goto IL_0784;
				case 4:
					_ = 475;
					_003C126_003Ascope489_003E = new _003C_003Ec__CompilerGenerated608();
					_003C126_003Ascope489_003E._003C489_003Ai_003E = 0;
					goto IL_0836;
				case 5:
					_003C126_003Ascope489_003E._003C489_003Ai_003E++;
					goto IL_0836;
				case 6:
				{
					_003C126_003A_003C_003ETHIS_003E.UISFXOut("Explosion_01");
					cntutorialscript cntutorialscript2 = _003C126_003A_003C_003ETHIS_003E;
					Vector3 kPos = new Vector3(907f, 11f, 699f);
					cntutorialscript2.AddEffect(kPos, 767, 1f);
					cntutorialscript cntutorialscript3 = _003C126_003A_003C_003ETHIS_003E;
					Vector3 kPos2 = new Vector3(904f, 10f, 722f);
					cntutorialscript3.AddEffect(kPos2, 767, 1f);
					cntutorialscript cntutorialscript4 = _003C126_003A_003C_003ETHIS_003E;
					Vector3 kPos3 = new Vector3(904f, -8f, 699f);
					cntutorialscript4.AddEffect(kPos3, 767, 1f);
					cntutorialscript cntutorialscript5 = _003C126_003A_003C_003ETHIS_003E;
					Vector3 kPos4 = new Vector3(884f, -33f, 701f);
					cntutorialscript5.AddEffect(kPos4, 767, 1f);
					ref Vector3 kNewTargetPosition = ref _003C126_003A_003C_003ETHIS_003E.kNewTargetPosition;
					kNewTargetPosition = new Vector3(856f, -20f, 719f);
					_0024current = new WaitForSeconds(0.1f);
					_0024PC = 7;
					break;
				}
				case 7:
					_003C126_003A_003C_003ETHIS_003E.UISFXOut("Explosion_01");
					_0024current = new WaitForSeconds(0.3f);
					_0024PC = 8;
					break;
				case 8:
					_003C126_003A_003C_003ETHIS_003E.UISFXOut("Explosion_02");
					_0024current = new WaitForSeconds(0.3f);
					_0024PC = 9;
					break;
				case 9:
					_003C126_003A_003C_003ETHIS_003E.UISFXOut("Explosion_03");
					_0024current = new WaitForSeconds(0.3f);
					_0024PC = 10;
					break;
				case 10:
					_003C126_003A_003C_003ETHIS_003E.UISFXOut("Explosion_04");
					_0024current = new WaitForSeconds(1f);
					_0024PC = 11;
					break;
				case 11:
				{
					_003C126_003A_003C_003ETHIS_003E.UISFXOut("Buttercup_Flyby_Whoosh");
					_003C126_003A_003C_003ETHIS_003E.kNewStartPosition = _003C126_003A_003C_003ETHIS_003E.TempPosition;
					_003C126_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C126_003A_003C_003ETHIS_003E.kCTargetPosition;
					Transform transform = _003C126_003Ascope485_003E._003C485_003Abcup_003E;
					Vector3 vector3 = _003C126_003A_003C_003ETHIS_003E.PlayerCamera.transform.position + _003C126_003A_003C_003ETHIS_003E.PlayerCamera.transform.forward * 2f;
					Vector3 vector4 = new Vector3(0f, -1f, 2f);
					transform.position = vector3 + vector4;
					_003C126_003A_003C_003ETHIS_003E.VoiceOut("Btrcup_Tut01", TextManager.GetSceneText(2, 2), 2f);
					_ = 476;
					_003C126_003Ascope490_003E = new _003C_003Ec__CompilerGenerated609();
					_003C126_003Ascope490_003E._003C490_003Ai_003E = 0;
					goto IL_0caf;
				}
				case 12:
					_003C126_003Ascope490_003E._003C490_003Ai_003E++;
					goto IL_0caf;
				case 13:
					_003C126_003A_003C_003ETHIS_003E.ClearEffect();
					_ = 478;
					_003C126_003Ascope492_003E = new _003C_003Ec__CompilerGenerated611();
					_003C126_003Ascope492_003E._003C492_003Ai_003E = 0;
					goto IL_1050;
				case 14:
					_003C126_003Ascope492_003E._003C492_003Ai_003E++;
					goto IL_1050;
				case 15:
				{
					_003C126_003A_003C_003ETHIS_003E.DeleteNpc(200);
					_003C126_003A_003C_003ETHIS_003E.DeleteNpc(201);
					_003C126_003A_003C_003ETHIS_003E.DeleteNpc(202);
					ref Vector3 kCTargetPosition5 = ref _003C126_003A_003C_003ETHIS_003E.kCTargetPosition;
					kCTargetPosition5 = new Vector3(903f, 11.5f, 723.5f);
					_003C126_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C126_003A_003C_003ETHIS_003E.kCTargetPosition;
					_003C126_003A_003C_003ETHIS_003E.kCTargetRotation = Quaternion.Euler(10f, 45f, 0f);
					_003C126_003A_003C_003ETHIS_003E.fCameraDist = 3f;
					_003C126_003A_003C_003ETHIS_003E.TempPosition = _003C126_003A_003C_003ETHIS_003E.kCTargetPosition - _003C126_003A_003C_003ETHIS_003E.kCTargetRotation * Vector3.forward * _003C126_003A_003C_003ETHIS_003E.fCameraDist;
					_003C126_003A_003C_003ETHIS_003E.kNewStartPosition = _003C126_003A_003C_003ETHIS_003E.TempPosition;
					_003C126_003Ascope481_003E._003C481_003An1_003E.SendMessage("SetForceUpdate", true);
					_003C126_003Ascope481_003E._003C481_003An1_003E.rotation = Quaternion.Euler(0f, 1f, 0f);
					_003C126_003Ascope482_003E._003C482_003Adex_003E.SendMessage("SetForceUpdate", true);
					_003C126_003Ascope482_003E._003C482_003Adex_003E.rotation = Quaternion.Euler(0f, 175f, 0f);
					_003C126_003A_003C_003ETHIS_003E.AnimationNpc("melee1", 205);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 16;
					break;
				}
				case 16:
					_003C126_003A_003C_003ETHIS_003E.kCTargetRotation = Quaternion.Euler(10f, 135f, 0f);
					_003C126_003A_003C_003ETHIS_003E.kNewStartPosition = _003C126_003A_003C_003ETHIS_003E.kCTargetPosition - _003C126_003A_003C_003ETHIS_003E.kCTargetRotation * Vector3.forward * _003C126_003A_003C_003ETHIS_003E.fCameraDist;
					_0024current = new WaitForSeconds(2f);
					_0024PC = 17;
					break;
				case 17:
				{
					ref Vector3 kCTargetPosition4 = ref _003C126_003A_003C_003ETHIS_003E.kCTargetPosition;
					kCTargetPosition4 = new Vector3(883f, -32f, 693f);
					_003C126_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C126_003A_003C_003ETHIS_003E.kCTargetPosition;
					_003C126_003A_003C_003ETHIS_003E.kCTargetRotation = Quaternion.Euler(-10f, 194f, 0f);
					_003C126_003A_003C_003ETHIS_003E.fCameraDist = 4f;
					_003C126_003A_003C_003ETHIS_003E.TempPosition = _003C126_003A_003C_003ETHIS_003E.kCTargetPosition - Quaternion.Euler(10f, 194f, 0f) * Vector3.forward * _003C126_003A_003C_003ETHIS_003E.fCameraDist;
					_003C126_003A_003C_003ETHIS_003E.kNewStartPosition = _003C126_003A_003C_003ETHIS_003E.TempPosition;
					_003C126_003A_003C_003ETHIS_003E.AnimationNpc("melee1event", 203);
					_ = 480;
					_003C126_003Ascope494_003E = new _003C_003Ec__CompilerGenerated613();
					_003C126_003Ascope494_003E._003C494_003Ajack_003E = _003C126_003A_003C_003ETHIS_003E.GetNpc(203);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 18;
					break;
				}
				case 18:
					_003C126_003A_003C_003ETHIS_003E.kNewStartPosition = _003C126_003A_003C_003ETHIS_003E.kCTargetPosition - _003C126_003A_003C_003ETHIS_003E.kCTargetRotation * Vector3.forward * _003C126_003A_003C_003ETHIS_003E.fCameraDist;
					_0024current = new WaitForSeconds(2f);
					_0024PC = 19;
					break;
				case 19:
					_ = 481;
					_003C126_003Ascope495_003E = new _003C_003Ec__CompilerGenerated614();
					_003C126_003Ascope495_003E._003C495_003Ai_003E = 314;
					while (_003C126_003Ascope495_003E._003C495_003Ai_003E < 321)
					{
						_003C126_003A_003C_003ETHIS_003E.AnimationNpc("death", _003C126_003Ascope495_003E._003C495_003Ai_003E);
						_003C126_003Ascope495_003E._003C495_003Ai_003E++;
					}
					_003C126_003A_003C_003ETHIS_003E.AnimationNpc("ready", 203);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 20;
					break;
				case 20:
					_ = 482;
					_003C126_003Ascope496_003E = new _003C_003Ec__CompilerGenerated615();
					_003C126_003Ascope496_003E._003C496_003Ai_003E = 314;
					while (_003C126_003Ascope496_003E._003C496_003Ai_003E < 321)
					{
						_ = 483;
						_003C126_003Ascope497_003E = new _003C_003Ec__CompilerGenerated616();
						_003C126_003Ascope497_003E._003C497_003Adeadmob_003E = _003C126_003A_003C_003ETHIS_003E.GetNpc(_003C126_003Ascope496_003E._003C496_003Ai_003E);
						if ((bool)_003C126_003Ascope497_003E._003C497_003Adeadmob_003E)
						{
							_003C126_003A_003C_003ETHIS_003E.AddEffect(_003C126_003Ascope497_003E._003C497_003Adeadmob_003E.position, 372, 2f);
						}
						_003C126_003A_003C_003ETHIS_003E.DeleteNpc(_003C126_003Ascope496_003E._003C496_003Ai_003E);
						_003C126_003Ascope496_003E._003C496_003Ai_003E++;
					}
					_ = 484;
					_003C126_003Ascope498_003E = new _003C_003Ec__CompilerGenerated617();
					_003C126_003Ascope498_003E._003C498_003Amob_003E = _003C126_003A_003C_003ETHIS_003E.AddNpc(882f, 690f, -34f, 2676, 330);
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(216, 330);
					_003C126_003A_003C_003ETHIS_003E.AnimationNpc("standup", 330);
					_0024current = new WaitForSeconds(2f);
					_0024PC = 21;
					break;
				case 21:
					_003C126_003A_003C_003ETHIS_003E.AnimationNpc("turn", 203);
					_0024current = new WaitForSeconds(0.5f);
					_0024PC = 22;
					break;
				case 22:
					_003C126_003Ascope494_003E._003C494_003Ajack_003E.SendMessage("Pause");
					_003C126_003Ascope498_003E._003C498_003Amob_003E.SendMessage("Pause");
					_0024current = new WaitForSeconds(1f);
					_0024PC = 23;
					break;
				case 23:
					_003C126_003A_003C_003ETHIS_003E.kCTargetPosition = _003C126_003A_003C_003ETHIS_003E.StartPos + Vector3.up;
					_003C126_003A_003C_003ETHIS_003E.kCTargetRotation = Quaternion.Euler(10f, 270f, 0f);
					_003C126_003A_003C_003ETHIS_003E.bForawrd = true;
					_003C126_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C126_003A_003C_003ETHIS_003E.kCTargetPosition;
					_003C126_003A_003C_003ETHIS_003E.kNewStartPosition = _003C126_003A_003C_003ETHIS_003E.kCTargetPosition - _003C126_003A_003C_003ETHIS_003E.kCTargetRotation * Vector3.forward * 7f;
					_003C126_003A_003C_003ETHIS_003E.TempPosition = _003C126_003A_003C_003ETHIS_003E.kCTargetPosition - _003C126_003A_003C_003ETHIS_003E.kCTargetRotation * Vector3.forward * 40f;
					_ = 485;
					_003C126_003Ascope499_003E = new _003C_003Ec__CompilerGenerated618();
					_003C126_003Ascope499_003E._003C499_003AkTo_003E = _003C126_003A_003C_003ETHIS_003E.StartPos;
					_003C126_003Ascope499_003E._003C499_003AkTo_003E.z++;
					_003C126_003Ascope499_003E._003C499_003AkTo_003E.x++;
					_003C126_003A_003C_003ETHIS_003E.MoveNpc(_003C126_003Ascope499_003E._003C499_003AkTo_003E, 700, 100);
					_003C126_003Ascope499_003E._003C499_003AkTo_003E = _003C126_003A_003C_003ETHIS_003E.StartPos;
					_003C126_003Ascope499_003E._003C499_003AkTo_003E.z--;
					_003C126_003Ascope499_003E._003C499_003AkTo_003E.x++;
					_003C126_003A_003C_003ETHIS_003E.MoveNpc(_003C126_003Ascope499_003E._003C499_003AkTo_003E, 700, 101);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 24;
					break;
				case 24:
					_ = 486;
					_003C126_003Ascope500_003E = new _003C_003Ec__CompilerGenerated619();
					_003C126_003Ascope500_003E._003C500_003An5_003E = _003C126_003A_003C_003ETHIS_003E.GetNpc(100);
					_ = 487;
					_003C126_003Ascope501_003E = new _003C_003Ec__CompilerGenerated620();
					_003C126_003Ascope501_003E._003C501_003Aben_003E = _003C126_003A_003C_003ETHIS_003E.GetNpc(101);
					_003C126_003Ascope500_003E._003C500_003An5_003E.SendMessage("ForceStop");
					_003C126_003Ascope501_003E._003C501_003Aben_003E.SendMessage("ForceStop");
					_003C126_003Ascope500_003E._003C500_003An5_003E.SendMessage("SetAngle", _003C126_003A_003C_003ETHIS_003E.myuser.transform);
					_003C126_003Ascope501_003E._003C501_003Aben_003E.SendMessage("SetAngle", _003C126_003A_003C_003ETHIS_003E.myuser.transform);
					_003C126_003A_003C_003ETHIS_003E.AnimationNpc("stand1", 101);
					_003C126_003A_003C_003ETHIS_003E.AnimationNpc("event1", 100);
					_003C126_003A_003C_003ETHIS_003E.VoiceOut("NumFive_TutFollowme_Rev", TextManager.GetSceneText(2, 3), 3f);
					_003C126_003A_003C_003ETHIS_003E.myuser.SendMessage("TutorialSceneAngle", _003C126_003Ascope500_003E._003C500_003An5_003E.position);
					_003C126_003A_003C_003ETHIS_003E.kCTargetPosition = _003C126_003A_003C_003ETHIS_003E.StartPos + Vector3.up;
					_003C126_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C126_003A_003C_003ETHIS_003E.kCTargetPosition;
					_003C126_003A_003C_003ETHIS_003E.kCTargetRotation = Quaternion.Euler(10f, 90f, 0f);
					_003C126_003A_003C_003ETHIS_003E.fCameraDist = 3f;
					_003C126_003A_003C_003ETHIS_003E.bForawrd = true;
					_003C126_003A_003C_003ETHIS_003E.TempPosition = _003C126_003A_003C_003ETHIS_003E.kCTargetPosition - _003C126_003A_003C_003ETHIS_003E.kCTargetRotation * Vector3.forward * _003C126_003A_003C_003ETHIS_003E.fCameraDist;
					_003C126_003A_003C_003ETHIS_003E.kNewStartPosition = _003C126_003A_003C_003ETHIS_003E.TempPosition;
					_0024current = new WaitForSeconds(2f);
					_0024PC = 25;
					break;
				case 25:
					_003C126_003A_003C_003ETHIS_003E.AnimationNpc("stand1", 100);
					_003C126_003A_003C_003ETHIS_003E.AnimationNpc("talk", 101);
					_003C126_003A_003C_003ETHIS_003E.VoiceOut("Ben_Tut01", TextManager.GetSceneText(2, 4), 3f);
					_003C126_003A_003C_003ETHIS_003E.myuser.SendMessage("TutorialSceneAngle", _003C126_003Ascope501_003E._003C501_003Aben_003E.position);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 26;
					break;
				case 26:
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(270, 101);
					_003C126_003A_003C_003ETHIS_003E.AnimationNpc("point", 101);
					_0024current = new WaitForSeconds(2f);
					_0024PC = 27;
					break;
				case 27:
					_003C126_003Ascope499_003E._003C499_003AkTo_003E = _003C126_003A_003C_003ETHIS_003E.StartPos;
					_003C126_003Ascope499_003E._003C499_003AkTo_003E.x += 10f;
					_003C126_003A_003C_003ETHIS_003E.myuser.SendMessage("TutorialSceneAngle", _003C126_003Ascope499_003E._003C499_003AkTo_003E);
					_003C126_003Ascope499_003E._003C499_003AkTo_003E = _003C126_003A_003C_003ETHIS_003E.StartPos;
					_003C126_003Ascope499_003E._003C499_003AkTo_003E.z++;
					_003C126_003Ascope499_003E._003C499_003AkTo_003E.x += 30f;
					_003C126_003A_003C_003ETHIS_003E.MoveNpc(_003C126_003Ascope499_003E._003C499_003AkTo_003E, 500, 100);
					_003C126_003A_003C_003ETHIS_003E.AnimationNpc("run", 100);
					_003C126_003Ascope499_003E._003C499_003AkTo_003E = _003C126_003A_003C_003ETHIS_003E.StartPos;
					_003C126_003Ascope499_003E._003C499_003AkTo_003E.z--;
					_003C126_003Ascope499_003E._003C499_003AkTo_003E.x += 30f;
					_003C126_003A_003C_003ETHIS_003E.MoveNpc(_003C126_003Ascope499_003E._003C499_003AkTo_003E, 500, 101);
					_003C126_003A_003C_003ETHIS_003E.AnimationNpc("run", 101);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 28;
					break;
				case 28:
					_003C126_003A_003C_003ETHIS_003E.AnimationNpc("jump", 100);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 29;
					break;
				case 29:
					_003C126_003A_003C_003ETHIS_003E.AnimationNpc("jump", 101);
					_003C126_003A_003C_003ETHIS_003E.CinematicScreenFalg = false;
					_003C126_003A_003C_003ETHIS_003E.bFadeIn = true;
					_003C126_003A_003C_003ETHIS_003E.fFadeAlpha = 1f;
					_003C126_003A_003C_003ETHIS_003E.WarpNpc(565, 666, -101, 100);
					_003C126_003A_003C_003ETHIS_003E.WarpNpc(567, 664, -101, 101);
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(230, 100);
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(230, 101);
					_003C126_003A_003C_003ETHIS_003E.AnimationNpc("ready", 100);
					_003C126_003A_003C_003ETHIS_003E.AnimationNpc("ready", 101);
					_ = 488;
					_003C126_003Ascope502_003E = new _003C_003Ec__CompilerGenerated621();
					_003C126_003Ascope502_003E._003C502_003Ai_003E = 0;
					goto IL_1e0e;
				case 30:
					_003C126_003Ascope502_003E._003C502_003Ai_003E++;
					goto IL_1e0e;
				default:
					{
						return false;
					}
					IL_1e0e:
					if (_003C126_003Ascope502_003E._003C502_003Ai_003E < 10)
					{
						_003C126_003A_003C_003ETHIS_003E.fFadeAlpha = 1f - (float)_003C126_003Ascope502_003E._003C502_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 30;
						break;
					}
					_003C126_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = null;
					_003C126_003A_003C_003ETHIS_003E.Pop_ShowHUD();
					_ = 489;
					_003C126_003Ascope503_003E = new _003C_003Ec__CompilerGenerated622();
					_003C126_003Ascope503_003E._003C503_003Ai_003E = 304;
					while (_003C126_003Ascope503_003E._003C503_003Ai_003E < 331)
					{
						_003C126_003A_003C_003ETHIS_003E.DeleteNpc(_003C126_003Ascope503_003E._003C503_003Ai_003E);
						_003C126_003Ascope503_003E._003C503_003Ai_003E++;
					}
					_ = 490;
					_003C126_003Ascope504_003E = new _003C_003Ec__CompilerGenerated623();
					_003C126_003Ascope504_003E._003C504_003Ai_003E = 200;
					while (_003C126_003Ascope504_003E._003C504_003Ai_003E < 206)
					{
						_003C126_003A_003C_003ETHIS_003E.DeleteNpc(_003C126_003Ascope504_003E._003C504_003Ai_003E);
						_003C126_003Ascope504_003E._003C504_003Ai_003E++;
					}
					SoundUtil.SetPlayer(_003C126_003A_003C_003ETHIS_003E.myuser.transform);
					bEventScene = false;
					_0024PC = -1;
					goto default;
					IL_0784:
					if (_003C126_003Ascope488_003E._003C488_003Ai_003E < _003C126_003Ascope487_003E._003C487_003Atitle_003E.Length)
					{
						_003C126_003A_003C_003ETHIS_003E.SubTitle = _003C126_003Ascope487_003E._003C487_003Atitle_003E.Substring(0, _003C126_003Ascope488_003E._003C488_003Ai_003E);
						_0024current = new WaitForSeconds(0.05f);
						_0024PC = 3;
					}
					else
					{
						_0024current = new WaitForSeconds(1f);
						_0024PC = 4;
					}
					break;
					IL_0836:
					if (_003C126_003Ascope489_003E._003C489_003Ai_003E < 10)
					{
						_003C126_003A_003C_003ETHIS_003E.fSubTitleAlpha = 1f - (float)_003C126_003Ascope489_003E._003C489_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 5;
						break;
					}
					_003C126_003A_003C_003ETHIS_003E.SubTitle = "";
					_003C126_003A_003C_003ETHIS_003E.PlayBGM("Flythru_Sting", bLoop: false);
					_003C126_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = _003C126_003A_003C_003ETHIS_003E.FromToCamera;
					kCTargetPosition = ref _003C126_003A_003C_003ETHIS_003E.kCTargetPosition;
					kCTargetPosition = new Vector3(856f, -40f, 719f);
					_003C126_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C126_003A_003C_003ETHIS_003E.kCTargetPosition;
					cntutorialscript6 = _003C126_003A_003C_003ETHIS_003E;
					kCTargetPosition2 = _003C126_003A_003C_003ETHIS_003E.kCTargetPosition;
					vector = new Vector3(-30f, 0f, 0f);
					cntutorialscript6.kNewStartPosition = kCTargetPosition2 + vector;
					cntutorialscript7 = _003C126_003A_003C_003ETHIS_003E;
					kCTargetPosition3 = _003C126_003A_003C_003ETHIS_003E.kCTargetPosition;
					vector2 = new Vector3(-100f, 0f, 0f);
					cntutorialscript7.TempPosition = kCTargetPosition3 + vector2;
					_003C126_003A_003C_003ETHIS_003E.PlayerCamera.transform.position = _003C126_003A_003C_003ETHIS_003E.TempPosition;
					_003C126_003A_003C_003ETHIS_003E.bForawrd = true;
					_0024current = new WaitForSeconds(1f);
					_0024PC = 6;
					break;
					IL_1050:
					if (_003C126_003Ascope492_003E._003C492_003Ai_003E < 200)
					{
						_ = 479;
						_003C126_003Ascope493_003E = new _003C_003Ec__CompilerGenerated612();
						_003C126_003Ascope493_003E._003C493_003Apos_003E = _003C126_003Ascope485_003E._003C485_003Abcup_003E.position;
						_003C126_003Ascope493_003E._003C493_003Apos_003E.z += 0.22500001f;
						_003C126_003Ascope485_003E._003C485_003Abcup_003E.position = _003C126_003Ascope493_003E._003C493_003Apos_003E;
						if (_003C126_003Ascope492_003E._003C492_003Ai_003E == 50)
						{
							_003C126_003A_003C_003ETHIS_003E.UISFXOut("Buttercup_Flyby_Whoosh");
						}
						_003C126_003Ascope485_003E._003C485_003Abcup_003E.rotation = Quaternion.Euler(0f, 0f, -90f);
						_0024current = new WaitForSeconds(0.01f);
						_0024PC = 14;
					}
					else
					{
						_0024current = new WaitForSeconds(0.5f);
						_0024PC = 15;
					}
					break;
					IL_0649:
					if (_003C126_003Ascope486_003E._003C486_003Ai_003E < 10)
					{
						_003C126_003A_003C_003ETHIS_003E.fFadeAlpha = 1f - (float)_003C126_003Ascope486_003E._003C486_003Ai_003E / 9f;
						_003C126_003A_003C_003ETHIS_003E.fScreenAlpha = (float)_003C126_003Ascope486_003E._003C486_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 1;
					}
					else
					{
						_003C126_003A_003C_003ETHIS_003E.bFadeIn = false;
						_003C126_003A_003C_003ETHIS_003E.userani.AvatarEmote("standup");
						_003C126_003A_003C_003ETHIS_003E.VoiceOut("Computress_tut01", TextManager.GetSceneText(2, 1), 5f);
						_0024current = new WaitForSeconds(1f);
						_0024PC = 2;
					}
					break;
					IL_0caf:
					if (_003C126_003Ascope490_003E._003C490_003Ai_003E < 50)
					{
						_ = 477;
						_003C126_003Ascope491_003E = new _003C_003Ec__CompilerGenerated610();
						_003C126_003Ascope491_003E._003C491_003Apos_003E = _003C126_003Ascope485_003E._003C485_003Abcup_003E.position;
						_003C126_003Ascope491_003E._003C491_003Apos_003E.z -= 0.15f;
						_003C126_003Ascope491_003E._003C491_003Apos_003E.y += 0.075f;
						_003C126_003Ascope485_003E._003C485_003Abcup_003E.position = _003C126_003Ascope491_003E._003C491_003Apos_003E;
						_0024current = new WaitForSeconds(0.01f);
						_0024PC = 12;
						break;
					}
					transform2 = _003C126_003Ascope481_003E._003C481_003An1_003E;
					position = new Vector3(903f, 11f, 723.5f);
					transform2.position = position;
					transform3 = _003C126_003Ascope482_003E._003C482_003Adex_003E;
					position2 = new Vector3(903f, 11f, 723f);
					transform3.position = position2;
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(175, 204);
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(1, 205);
					transform4 = _003C126_003Ascope485_003E._003C485_003Abcup_003E;
					position3 = new Vector3(913f, -13.5f, 735f);
					transform4.position = position3;
					_003C126_003Ascope485_003E._003C485_003Abcup_003E.rotation = Quaternion.Euler(0f, 0f, 0f);
					transform5 = _003C126_003Ascope483_003E._003C483_003Abloosom_003E;
					position4 = new Vector3(909f, -14f, 746f);
					transform5.position = position4;
					_003C126_003Ascope483_003E._003C483_003Abloosom_003E.rotation = Quaternion.Euler(0f, 180f, 0f);
					transform6 = _003C126_003Ascope484_003E._003C484_003Abubbles_003E;
					position5 = new Vector3(911f, -14f, 741.5f);
					transform6.position = position5;
					_003C126_003Ascope484_003E._003C484_003Abubbles_003E.rotation = Quaternion.Euler(25f, -45f, 0f);
					kCTargetPosition6 = ref _003C126_003A_003C_003ETHIS_003E.kCTargetPosition;
					kCTargetPosition6 = new Vector3(910f, -13f, 744.5f);
					_003C126_003A_003C_003ETHIS_003E.kCTargetRotation = Quaternion.Euler(0f, 90f, 0f);
					_003C126_003A_003C_003ETHIS_003E.fCameraDist = 5f;
					_003C126_003A_003C_003ETHIS_003E.TempPosition = _003C126_003A_003C_003ETHIS_003E.kCTargetPosition - _003C126_003A_003C_003ETHIS_003E.kCTargetRotation * Vector3.forward * _003C126_003A_003C_003ETHIS_003E.fCameraDist;
					_003C126_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C126_003A_003C_003ETHIS_003E.kCTargetPosition;
					_003C126_003A_003C_003ETHIS_003E.kNewStartPosition = _003C126_003A_003C_003ETHIS_003E.TempPosition;
					_003C126_003A_003C_003ETHIS_003E.AngleNpc(274, 202);
					_003C126_003A_003C_003ETHIS_003E.AnimationNpc("melee1", 200);
					_003C126_003A_003C_003ETHIS_003E.AnimationNpc("melee1", 201);
					_003C126_003A_003C_003ETHIS_003E.AnimationNpc("flying", 202);
					_0024current = new WaitForSeconds(0.5f);
					_0024PC = 13;
					break;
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
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
			case 28:
			case 29:
			case 30:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated126 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal cntutorialscript _003C127_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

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

		public _003C_003Ec__CompilerGenerated126(int _0024PC, cntutorialscript parent)
		{
			this._0024PC = _0024PC;
			_003C127_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C127_003A_003C_003ETHIS_003E.VoiceOut("Computress_Tut07", TextManager.GetSceneText(2, 5), 7f);
					_003C127_003A_003C_003ETHIS_003E.ShowPic(80, Screen.height - 200 - 130, "tut_move");
					_003C127_003A_003C_003ETHIS_003E.SubText(TextManager.GetStr("Press and hold the \"W\" key to move forward."));
					_0024current = new WaitForSeconds(6f);
					_0024PC = 1;
					return true;
				case 1:
					_003C127_003A_003C_003ETHIS_003E.VoiceOut("Computress_Tut08", TextManager.GetSceneText(2, 6), 5f);
					_003C127_003A_003C_003ETHIS_003E.ShowPic(80, Screen.height - 200 - 130, "tut_move_w");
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

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated127 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated624
		{
			internal Transform _003C505_003Amob_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated625
		{
			internal Transform _003C506_003Aben_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated626
		{
			internal int _003C507_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated627
		{
			internal Transform _003C508_003An5_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated628
		{
			internal AssetBundleRequest _003C509_003Arequest_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated629
		{
			internal Transform _003C510_003ApRoot_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated630
		{
			internal GameObject _003C511_003AEffect_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated631
		{
			internal cnAvatarStatus _003C512_003Aavstatus_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated632
		{
			internal int _003C513_003Ai_003E;
		}

		internal cntutorialscript _003C128_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated630 _003C128_003Ascope511_003E;

		internal _003C_003Ec__CompilerGenerated628 _003C128_003Ascope509_003E;

		internal _003C_003Ec__CompilerGenerated626 _003C128_003Ascope507_003E;

		internal _003C_003Ec__CompilerGenerated632 _003C128_003Ascope513_003E;

		internal _003C_003Ec__CompilerGenerated625 _003C128_003Ascope506_003E;

		internal _003C_003Ec__CompilerGenerated629 _003C128_003Ascope510_003E;

		internal _003C_003Ec__CompilerGenerated627 _003C128_003Ascope508_003E;

		internal _003C_003Ec__CompilerGenerated631 _003C128_003Ascope512_003E;

		internal _003C_003Ec__CompilerGenerated624 _003C128_003Ascope505_003E;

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

		public _003C_003Ec__CompilerGenerated127(int _0024PC, cntutorialscript parent)
		{
			this._0024PC = _0024PC;
			_003C128_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				cnPlayerCamera playerCamera;
				Vector3 kPos;
				switch (_0024PC)
				{
				case 0:
				{
					_003C128_003A_003C_003ETHIS_003E.PlayBGM("FusionSpawns_Sting", bLoop: false);
					EffectController.PreloadEffect(742);
					_003C128_003A_003C_003ETHIS_003E.Push_HideHUD();
					_003C128_003A_003C_003ETHIS_003E.VoiceOff();
					SoundUtil.SetPlayer(null);
					bEventScene = true;
					_003C128_003A_003C_003ETHIS_003E.userani.AvatarStandForce();
					_003C128_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = _003C128_003A_003C_003ETHIS_003E.EventCameraControll;
					ref Vector3 kCTargetPosition = ref _003C128_003A_003C_003ETHIS_003E.kCTargetPosition;
					kCTargetPosition = new Vector3(573f, -100f, 677f);
					_003C128_003A_003C_003ETHIS_003E.kCTargetRotation = Quaternion.Euler(10f, 60f, 0f);
					_003C128_003A_003C_003ETHIS_003E.fCameraDist = 12f;
					_003C128_003A_003C_003ETHIS_003E.bForawrd = true;
					_003C128_003A_003C_003ETHIS_003E.AddNpc(573f, 677f, -101f, 2674, 1001);
					_003C128_003A_003C_003ETHIS_003E.AddNpc(573f, 676f, -101f, 2674, 1002);
					_003C128_003A_003C_003ETHIS_003E.AddNpc(574f, 677f, -101f, 2674, 1003);
					_ = 491;
					_003C128_003Ascope505_003E = new _003C_003Ec__CompilerGenerated624();
					_003C128_003Ascope505_003E._003C505_003Amob_003E = _003C128_003A_003C_003ETHIS_003E.AddNpc(574f, 677f, -101f, 2897, 1004);
					cntutorialscript cntutorialscript4 = _003C128_003A_003C_003ETHIS_003E;
					Vector3 kTo3 = new Vector3(569f, -101f, 675f);
					cntutorialscript4.MoveNpc(kTo3, 300, 1001);
					cntutorialscript cntutorialscript5 = _003C128_003A_003C_003ETHIS_003E;
					Vector3 kTo4 = new Vector3(570f, -101f, 672f);
					cntutorialscript5.MoveNpc(kTo4, 300, 1002);
					cntutorialscript cntutorialscript6 = _003C128_003A_003C_003ETHIS_003E;
					Vector3 kTo5 = new Vector3(571f, -101f, 672f);
					cntutorialscript6.MoveNpc(kTo5, 300, 1003);
					cntutorialscript cntutorialscript7 = _003C128_003A_003C_003ETHIS_003E;
					Vector3 kTo6 = new Vector3(564f, -101f, 680f);
					cntutorialscript7.MoveNpc(kTo6, 300, 1004);
					_003C128_003A_003C_003ETHIS_003E.AngleNpc(230, 100);
					_003C128_003A_003C_003ETHIS_003E.AngleNpc(230, 101);
					_ = 492;
					_003C128_003Ascope506_003E = new _003C_003Ec__CompilerGenerated625();
					_003C128_003Ascope506_003E._003C506_003Aben_003E = _003C128_003A_003C_003ETHIS_003E.GetNpc(101);
					_003C128_003Ascope506_003E._003C506_003Aben_003E.SendMessage("SetAngle", _003C128_003Ascope505_003E._003C505_003Amob_003E);
					_003C128_003A_003C_003ETHIS_003E.CinematicScreenFalg = true;
					_ = 493;
					_003C128_003Ascope507_003E = new _003C_003Ec__CompilerGenerated626();
					_003C128_003Ascope507_003E._003C507_003Ai_003E = 0;
					goto IL_031b;
				}
				case 1:
					_003C128_003Ascope507_003E._003C507_003Ai_003E++;
					goto IL_031b;
				case 2:
				{
					Transform transform = _003C128_003A_003C_003ETHIS_003E.myuser.transform;
					Vector3 position = new Vector3(566f, -100f, 665f);
					transform.position = position;
					_003C128_003A_003C_003ETHIS_003E.myuser.SendMessage("TutorialSceneAngle", 50);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 3;
					break;
				}
				case 3:
					_003C128_003A_003C_003ETHIS_003E.AnimationNpc("point", 101);
					_003C128_003A_003C_003ETHIS_003E.AnimationNpc("ready", 100);
					_003C128_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = _003C128_003A_003C_003ETHIS_003E.FromToCamera;
					_003C128_003A_003C_003ETHIS_003E.TempPosition = _003C128_003A_003C_003ETHIS_003E.PlayerCamera.transform.position;
					_003C128_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C128_003A_003C_003ETHIS_003E.myuser.transform.position + Vector3.up;
					_003C128_003A_003C_003ETHIS_003E.kNewStartPosition = _003C128_003A_003C_003ETHIS_003E.kNewTargetPosition - Quaternion.Euler(10f, 30f, 0f) * Vector3.forward * 5f;
					_003C128_003A_003C_003ETHIS_003E.bForawrd = true;
					_0024current = new WaitForSeconds(3f);
					_0024PC = 4;
					break;
				case 4:
					_003C128_003A_003C_003ETHIS_003E.AnimationNpc("ready", 101);
					_ = 494;
					_003C128_003Ascope508_003E = new _003C_003Ec__CompilerGenerated627();
					_003C128_003Ascope508_003E._003C508_003An5_003E = _003C128_003A_003C_003ETHIS_003E.GetNpc(100);
					_003C128_003Ascope508_003E._003C508_003An5_003E.SendMessage("SetAngle", _003C128_003A_003C_003ETHIS_003E.myuser.transform);
					_003C128_003A_003C_003ETHIS_003E.AngleNpc(20, 1001);
					_003C128_003A_003C_003ETHIS_003E.AngleNpc(20, 1002);
					_003C128_003A_003C_003ETHIS_003E.AngleNpc(20, 1003);
					_003C128_003A_003C_003ETHIS_003E.AngleNpc(20, 1004);
					_ = 495;
					_003C128_003Ascope509_003E = new _003C_003Ec__CompilerGenerated628();
					_003C128_003Ascope509_003E._003C509_003Arequest_003E = EffectController.PreloadEffect(742);
					if (_003C128_003Ascope509_003E._003C509_003Arequest_003E != null)
					{
						goto case 5;
					}
					goto IL_05da;
				case 5:
					if (!((AsynchronousOperation)_003C128_003Ascope509_003E._003C509_003Arequest_003E).isDone)
					{
						_0024current = 0;
						_0024PC = 5;
						break;
					}
					goto IL_05da;
				case 6:
					if (localized.local == eLocal.US)
					{
						_003C128_003A_003C_003ETHIS_003E.EquipItem(0, 328, 0);
						UnityEngine.Object.DestroyImmediate(_003C128_003Ascope511_003E._003C511_003AEffect_003E);
					}
					else
					{
						_ = 498;
						_003C128_003Ascope512_003E = new _003C_003Ec__CompilerGenerated631();
						_003C128_003Ascope512_003E._003C512_003Aavstatus_003E = _003C128_003A_003C_003ETHIS_003E.myuser.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
						if (_003C128_003Ascope512_003E._003C512_003Aavstatus_003E.iClass == 2)
						{
							_003C128_003A_003C_003ETHIS_003E.EquipItem(0, 43, 0);
						}
						if (_003C128_003Ascope512_003E._003C512_003Aavstatus_003E.iClass == 3)
						{
							_003C128_003A_003C_003ETHIS_003E.EquipItem(0, 328, 0);
						}
						if (_003C128_003Ascope512_003E._003C512_003Aavstatus_003E.iClass == 4)
						{
							_003C128_003A_003C_003ETHIS_003E.EquipItem(0, 197, 0);
						}
					}
					_0024current = new WaitForSeconds(0.7f);
					_0024PC = 7;
					break;
				case 7:
				{
					_003C128_003A_003C_003ETHIS_003E.AngleNpc(230, 100);
					_003C128_003A_003C_003ETHIS_003E.myuser.SendMessage("TutorialSceneAngle", 40);
					_003C128_003A_003C_003ETHIS_003E.AngleNpc(250, 101);
					cntutorialscript cntutorialscript2 = _003C128_003A_003C_003ETHIS_003E;
					Vector3 kTo = new Vector3(565.6f, -101f, 679.8f);
					cntutorialscript2.MoveNpc(kTo, 600, 101);
					cntutorialscript cntutorialscript3 = _003C128_003A_003C_003ETHIS_003E;
					Vector3 kTo2 = new Vector3(563.8f, -101f, 674.9f);
					cntutorialscript3.MoveNpc(kTo2, 600, 100);
					_003C128_003A_003C_003ETHIS_003E.AnimationNpc("run", 101);
					_003C128_003A_003C_003ETHIS_003E.AnimationNpc("run", 100);
					_0024current = new WaitForSeconds(1.5f);
					_0024PC = 8;
					break;
				}
				case 8:
				{
					ref Vector3 kNewTargetPosition = ref _003C128_003A_003C_003ETHIS_003E.kNewTargetPosition;
					kNewTargetPosition = new Vector3(567.3f, -98.5f, 676.9f);
					_0024current = new WaitForSeconds(0.5f);
					_0024PC = 9;
					break;
				}
				case 9:
					_003C128_003Ascope508_003E._003C508_003An5_003E.SendMessage("ForceStop");
					_003C128_003A_003C_003ETHIS_003E.AnimationNpc("melee1", 100);
					_003C128_003A_003C_003ETHIS_003E.AngleNpc(180, 100);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 10;
					break;
				case 10:
					_003C128_003Ascope506_003E._003C506_003Aben_003E.SendMessage("ForceStop");
					_003C128_003A_003C_003ETHIS_003E.AnimationNpc("melee1event", 101);
					_003C128_003A_003C_003ETHIS_003E.AngleNpc(90, 101);
					_ = 499;
					_003C128_003Ascope513_003E = new _003C_003Ec__CompilerGenerated632();
					_003C128_003Ascope513_003E._003C513_003Ai_003E = 0;
					goto IL_0a3f;
				case 11:
					_003C128_003Ascope513_003E._003C513_003Ai_003E++;
					goto IL_0a3f;
				default:
					{
						return false;
					}
					IL_0a3f:
					if (_003C128_003Ascope513_003E._003C513_003Ai_003E < 10)
					{
						_003C128_003A_003C_003ETHIS_003E.fScreenAlpha = 1f - (float)_003C128_003Ascope513_003E._003C513_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 11;
						break;
					}
					_003C128_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = null;
					playerCamera = _003C128_003A_003C_003ETHIS_003E.PlayerCamera;
					kPos = new Vector3(567f, -98f, 678f);
					playerCamera.LookAtPosition(kPos);
					_003C128_003A_003C_003ETHIS_003E.CinematicScreenFalg = false;
					_003C128_003A_003C_003ETHIS_003E.userani.AvatarStandForce();
					_003C128_003A_003C_003ETHIS_003E.Pop_ShowHUD();
					SoundUtil.SetPlayer(_003C128_003A_003C_003ETHIS_003E.myuser.transform);
					bEventScene = false;
					_0024PC = -1;
					goto default;
					IL_031b:
					if (_003C128_003Ascope507_003E._003C507_003Ai_003E < 10)
					{
						_003C128_003A_003C_003ETHIS_003E.fScreenAlpha = (float)_003C128_003Ascope507_003E._003C507_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 1;
					}
					else
					{
						_003C128_003A_003C_003ETHIS_003E.VoiceOut("Ben_Tut02", TextManager.GetSceneText(2, 16), 5f);
						_0024current = new WaitForSeconds(1f);
						_0024PC = 2;
					}
					break;
					IL_05da:
					_003C128_003A_003C_003ETHIS_003E.AnimationNpc("pass", 100);
					_ = 496;
					_003C128_003Ascope510_003E = new _003C_003Ec__CompilerGenerated629();
					_003C128_003Ascope510_003E._003C510_003ApRoot_003E = AvatarUtil.FindObjectByName(_003C128_003Ascope508_003E._003C508_003An5_003E, "Bip01 L Hand");
					_ = 497;
					_003C128_003Ascope511_003E = new _003C_003Ec__CompilerGenerated630();
					_003C128_003Ascope511_003E._003C511_003AEffect_003E = null;
					if (localized.local == eLocal.US)
					{
						_003C128_003Ascope511_003E._003C511_003AEffect_003E = EffectController.InstantiateParticle(742, _003C128_003Ascope510_003E._003C510_003ApRoot_003E.position, Quaternion.Euler(90f, 0f, 0f));
						_003C128_003Ascope511_003E._003C511_003AEffect_003E.transform.parent = _003C128_003Ascope510_003E._003C510_003ApRoot_003E;
						_003C128_003Ascope511_003E._003C511_003AEffect_003E.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
					}
					_003C128_003A_003C_003ETHIS_003E.VoiceOut("NumFive_TutHoldthem_Rev", TextManager.GetSceneText(2, 17), 2f);
					_003C128_003A_003C_003ETHIS_003E.myuser.SendMessage("TutorialSceneAngle", _003C128_003Ascope508_003E._003C508_003An5_003E.position);
					_0024current = new WaitForSeconds(1.3f);
					_0024PC = 6;
					break;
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
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated128 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated633
		{
			internal Transform _003C514_003Amob_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated634
		{
			internal int _003C515_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated635
		{
			internal Transform _003C516_003Aben_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated636
		{
			internal Transform _003C517_003An5_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated637
		{
			internal GameObject _003C518_003ApTemp_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated638
		{
			internal BulletContainer _003C519_003Abcontainer_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated639
		{
			internal BulletGenData _003C520_003AData_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated640
		{
			internal int _003C521_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated641
		{
			internal int _003C522_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated642
		{
			internal Vector3 _003C523_003AkT1_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated643
		{
			internal Vector3 _003C524_003AkT2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated644
		{
			internal int _003C525_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated645
		{
			internal int _003C526_003Ai_003E;
		}

		internal cntutorialscript _003C129_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated644 _003C129_003Ascope525_003E;

		internal _003C_003Ec__CompilerGenerated634 _003C129_003Ascope515_003E;

		internal _003C_003Ec__CompilerGenerated641 _003C129_003Ascope522_003E;

		internal _003C_003Ec__CompilerGenerated638 _003C129_003Ascope519_003E;

		internal _003C_003Ec__CompilerGenerated639 _003C129_003Ascope520_003E;

		internal _003C_003Ec__CompilerGenerated645 _003C129_003Ascope526_003E;

		internal _003C_003Ec__CompilerGenerated636 _003C129_003Ascope517_003E;

		internal _003C_003Ec__CompilerGenerated642 _003C129_003Ascope523_003E;

		internal _003C_003Ec__CompilerGenerated633 _003C129_003Ascope514_003E;

		internal _003C_003Ec__CompilerGenerated635 _003C129_003Ascope516_003E;

		internal _003C_003Ec__CompilerGenerated640 _003C129_003Ascope521_003E;

		internal _003C_003Ec__CompilerGenerated643 _003C129_003Ascope524_003E;

		internal _003C_003Ec__CompilerGenerated637 _003C129_003Ascope518_003E;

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

		public _003C_003Ec__CompilerGenerated128(int _0024PC, cntutorialscript parent)
		{
			this._0024PC = _0024PC;
			_003C129_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					SoundUtil.SetPlayer(null);
					_003C129_003A_003C_003ETHIS_003E.Push_HideHUD();
					_003C129_003A_003C_003ETHIS_003E.VoiceOff();
					bEventScene = true;
					_003C129_003A_003C_003ETHIS_003E.userani.AvatarStandForce();
					_ = 500;
					_003C129_003Ascope514_003E = new _003C_003Ec__CompilerGenerated633();
					_003C129_003Ascope514_003E._003C514_003Amob_003E = _003C129_003A_003C_003ETHIS_003E.GetNpc(1004);
					_003C129_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = _003C129_003A_003C_003ETHIS_003E.EventCameraControll;
					_003C129_003A_003C_003ETHIS_003E.kCTargetPosition = _003C129_003Ascope514_003E._003C514_003Amob_003E.position + Vector3.up;
					_003C129_003A_003C_003ETHIS_003E.kCTargetRotation = Quaternion.Euler(10f, 90f, 0f);
					_003C129_003A_003C_003ETHIS_003E.fCameraDist = 5f;
					_003C129_003A_003C_003ETHIS_003E.bForawrd = true;
					_003C129_003A_003C_003ETHIS_003E.CinematicScreenFalg = true;
					_ = 501;
					_003C129_003Ascope515_003E = new _003C_003Ec__CompilerGenerated634();
					_003C129_003Ascope515_003E._003C515_003Ai_003E = 0;
					goto IL_0162;
				case 1:
					_003C129_003Ascope515_003E._003C515_003Ai_003E++;
					goto IL_0162;
				case 2:
					_003C129_003A_003C_003ETHIS_003E.AnimationNpc("death", 1004);
					_0024current = new WaitForSeconds(0.5f);
					_0024PC = 3;
					break;
				case 3:
					_003C129_003A_003C_003ETHIS_003E.AnimationNpc("stand1", 100);
					_003C129_003A_003C_003ETHIS_003E.AnimationNpc("ready", 101);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 4;
					break;
				case 4:
				{
					_003C129_003A_003C_003ETHIS_003E.VoiceOut("Ben_Tut03", TextManager.GetSceneText(2, 18), 3f);
					_003C129_003A_003C_003ETHIS_003E.AnimationNpc("wipe", 101);
					Transform transform = _003C129_003A_003C_003ETHIS_003E.myuser.transform;
					Vector3 position = new Vector3(566f, -101f, 665f);
					transform.position = position;
					_003C129_003A_003C_003ETHIS_003E.myuser.SendMessage("TutorialSceneAngle", 50);
					_0024current = new WaitForSeconds(1.5f);
					_0024PC = 5;
					break;
				}
				case 5:
					_003C129_003A_003C_003ETHIS_003E.AnimationNpc("stand2", 101);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 6;
					break;
				case 6:
				{
					cntutorialscript cntutorialscript2 = _003C129_003A_003C_003ETHIS_003E;
					Vector3 kTo = new Vector3(567f, -101f, 664f);
					cntutorialscript2.MoveNpc(kTo, 600, 101);
					cntutorialscript cntutorialscript3 = _003C129_003A_003C_003ETHIS_003E;
					Vector3 kTo2 = new Vector3(565f, -101f, 666f);
					cntutorialscript3.MoveNpc(kTo2, 600, 100);
					_003C129_003A_003C_003ETHIS_003E.AnimationNpc("run", 101);
					_003C129_003A_003C_003ETHIS_003E.AnimationNpc("run", 100);
					_003C129_003A_003C_003ETHIS_003E.AddEffect(_003C129_003Ascope514_003E._003C514_003Amob_003E.position, 372, 2f);
					_003C129_003Ascope514_003E._003C514_003Amob_003E.SendMessage("Dead", _003C129_003Ascope514_003E._003C514_003Amob_003E);
					_0024current = new WaitForSeconds(0.5f);
					_0024PC = 7;
					break;
				}
				case 7:
					_ = 504;
					_003C129_003Ascope518_003E = new _003C_003Ec__CompilerGenerated637();
					_003C129_003Ascope518_003E._003C518_003ApTemp_003E = GlobalManager.GetManager(8);
					_ = 505;
					_003C129_003Ascope519_003E = new _003C_003Ec__CompilerGenerated638();
					_003C129_003Ascope519_003E._003C519_003Abcontainer_003E = _003C129_003Ascope518_003E._003C518_003ApTemp_003E.GetComponent(typeof(BulletContainer)) as BulletContainer;
					_ = 506;
					_003C129_003Ascope520_003E = new _003C_003Ec__CompilerGenerated639();
					_003C129_003Ascope520_003E._003C520_003AData_003E = new BulletGenData();
					_003C129_003Ascope520_003E._003C520_003AData_003E.iBulletType = 76;
					_003C129_003Ascope520_003E._003C520_003AData_003E.pSrcObject = _003C129_003Ascope514_003E._003C514_003Amob_003E;
					_003C129_003Ascope520_003E._003C520_003AData_003E.pDstObject = _003C129_003A_003C_003ETHIS_003E.myuser.transform;
					_003C129_003Ascope520_003E._003C520_003AData_003E.m_bOniFlag = true;
					_003C129_003Ascope520_003E._003C520_003AData_003E.m_iPriority = 0;
					_003C129_003Ascope519_003E._003C519_003Abcontainer_003E.AddBullet(_003C129_003Ascope520_003E._003C520_003AData_003E);
					_003C129_003Ascope520_003E._003C520_003AData_003E = new BulletGenData();
					_003C129_003Ascope520_003E._003C520_003AData_003E.iBulletType = 77;
					_003C129_003Ascope520_003E._003C520_003AData_003E.pSrcObject = _003C129_003Ascope514_003E._003C514_003Amob_003E;
					_003C129_003Ascope520_003E._003C520_003AData_003E.pDstObject = _003C129_003A_003C_003ETHIS_003E.myuser.transform;
					_003C129_003Ascope520_003E._003C520_003AData_003E.m_bOniFlag = true;
					_003C129_003Ascope520_003E._003C520_003AData_003E.m_iPriority = 0;
					_003C129_003Ascope519_003E._003C519_003Abcontainer_003E.AddBullet(_003C129_003Ascope520_003E._003C520_003AData_003E);
					_0024current = new WaitForSeconds(0.5f);
					_0024PC = 8;
					break;
				case 8:
				{
					cntutorialscript cntutorialscript9 = _003C129_003A_003C_003ETHIS_003E;
					Vector3 vector5 = new Vector3(566.5f, -101f, 664.5f);
					cntutorialscript9.WarpNpc(vector5 + _003C129_003A_003C_003ETHIS_003E.myuser.transform.forward * 1f, 101);
					cntutorialscript cntutorialscript10 = _003C129_003A_003C_003ETHIS_003E;
					Vector3 vector6 = new Vector3(565.5f, -101f, 665.5f);
					cntutorialscript10.WarpNpc(vector6 + _003C129_003A_003C_003ETHIS_003E.myuser.transform.forward * 1f, 100);
					_003C129_003A_003C_003ETHIS_003E.AnimationNpc("stand1", 101);
					_003C129_003A_003C_003ETHIS_003E.AnimationNpc("stand1", 100);
					_003C129_003Ascope517_003E._003C517_003An5_003E.SendMessage("SetAngle", _003C129_003A_003C_003ETHIS_003E.myuser.transform);
					_003C129_003Ascope516_003E._003C516_003Aben_003E.SendMessage("SetAngle", _003C129_003A_003C_003ETHIS_003E.myuser.transform);
					_003C129_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = _003C129_003A_003C_003ETHIS_003E.FromToCamera;
					_003C129_003A_003C_003ETHIS_003E.bForawrd = true;
					_003C129_003A_003C_003ETHIS_003E.TempPosition = _003C129_003A_003C_003ETHIS_003E.PlayerCamera.transform.position;
					_003C129_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C129_003A_003C_003ETHIS_003E.myuser.transform.position + Vector3.up;
					_003C129_003A_003C_003ETHIS_003E.kCTargetRotation = Quaternion.Euler(10f, 45f, 0f);
					_003C129_003A_003C_003ETHIS_003E.kNewStartPosition = _003C129_003A_003C_003ETHIS_003E.kNewTargetPosition - _003C129_003A_003C_003ETHIS_003E.kCTargetRotation * Vector3.forward * 4f;
					_0024current = new WaitForSeconds(2f);
					_0024PC = 9;
					break;
				}
				case 9:
					_003C129_003A_003C_003ETHIS_003E.ClearEffect();
					_003C129_003A_003C_003ETHIS_003E.DeleteNpc(1004);
					_003C129_003A_003C_003ETHIS_003E.VoiceOut("Ben_Tut04", TextManager.GetSceneText(2, 19), 7f);
					_003C129_003A_003C_003ETHIS_003E.AnimationNpc("talk", 101);
					_003C129_003Ascope516_003E._003C516_003Aben_003E.SendMessage("SetAngle", _003C129_003A_003C_003ETHIS_003E.myuser.transform);
					_0024current = new WaitForSeconds(6.1f);
					_0024PC = 10;
					break;
				case 10:
					_003C129_003A_003C_003ETHIS_003E.AnimationNpc("stand1", 101);
					_003C129_003A_003C_003ETHIS_003E.Pop_ShowHUD();
					_ = 507;
					_003C129_003Ascope521_003E = new _003C_003Ec__CompilerGenerated640();
					_003C129_003Ascope521_003E._003C521_003Ai_003E = 0;
					goto IL_08d4;
				case 11:
					_003C129_003Ascope521_003E._003C521_003Ai_003E++;
					goto IL_08d4;
				case 12:
					_003C129_003A_003C_003ETHIS_003E.HidePic();
					_003C129_003A_003C_003ETHIS_003E.Push_HideHUD();
					_003C129_003A_003C_003ETHIS_003E.CinematicScreenFalg = true;
					_ = 508;
					_003C129_003Ascope522_003E = new _003C_003Ec__CompilerGenerated641();
					_003C129_003Ascope522_003E._003C522_003Ai_003E = 0;
					goto IL_09db;
				case 13:
					_003C129_003Ascope522_003E._003C522_003Ai_003E++;
					goto IL_09db;
				case 14:
					_003C129_003A_003C_003ETHIS_003E.PlayBGM("Cyberus_Sting", bLoop: false);
					_003C129_003A_003C_003ETHIS_003E.VoiceOut("Ben_Tut05", TextManager.GetSceneText(2, 22), 2f);
					_003C129_003A_003C_003ETHIS_003E.AngleNpc(-10, 100);
					_003C129_003A_003C_003ETHIS_003E.AngleNpc(-10, 101);
					_003C129_003A_003C_003ETHIS_003E.myuser.SendMessage("TutorialSceneAngle", 170);
					_003C129_003A_003C_003ETHIS_003E.AnimationNpc("ready", 100);
					_003C129_003A_003C_003ETHIS_003E.AnimationNpc("ready", 101);
					_0024current = new WaitForSeconds(0.5f);
					_0024PC = 15;
					break;
				case 15:
				{
					_003C129_003A_003C_003ETHIS_003E.AddNpc(567f, 658f, -97f, 2675, 1005);
					_003C129_003A_003C_003ETHIS_003E.AnimationNpc("stand2", 1005);
					_003C129_003A_003C_003ETHIS_003E.AngleNpc(197, 1005);
					ref Vector3 kNewTargetPosition = ref _003C129_003A_003C_003ETHIS_003E.kNewTargetPosition;
					kNewTargetPosition = new Vector3(567f, -100f, 658f);
					_0024current = new WaitForSeconds(0.5f);
					_0024PC = 16;
					break;
				}
				case 16:
					_003C129_003A_003C_003ETHIS_003E.kCTargetRotation = Quaternion.Euler(0f, 210f, 0f);
					_003C129_003A_003C_003ETHIS_003E.kNewStartPosition = _003C129_003A_003C_003ETHIS_003E.kNewTargetPosition - _003C129_003A_003C_003ETHIS_003E.kCTargetRotation * Vector3.forward * 5f;
					_0024current = new WaitForSeconds(0.5f);
					_0024PC = 17;
					break;
				case 17:
				{
					cntutorialscript cntutorialscript6 = _003C129_003A_003C_003ETHIS_003E;
					Vector3 kPos = new Vector3(567f, -102f, 658f);
					cntutorialscript6.SFXOut(kPos, "Cyberus_Landing");
					_003C129_003A_003C_003ETHIS_003E.TempPosition = _003C129_003A_003C_003ETHIS_003E.PlayerCamera.transform.position;
					_003C129_003A_003C_003ETHIS_003E.kNewStartPosition = _003C129_003A_003C_003ETHIS_003E.TempPosition;
					_003C129_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C129_003A_003C_003ETHIS_003E.kCTargetPosition;
					_ = 509;
					_003C129_003Ascope523_003E = new _003C_003Ec__CompilerGenerated642();
					_003C129_003Ascope523_003E._003C523_003AkT1_003E = _003C129_003A_003C_003ETHIS_003E.kNewStartPosition;
					_ = 510;
					_003C129_003Ascope524_003E = new _003C_003Ec__CompilerGenerated643();
					_003C129_003Ascope524_003E._003C524_003AkT2_003E = _003C129_003A_003C_003ETHIS_003E.kNewTargetPosition;
					_003C129_003A_003C_003ETHIS_003E.bForawrd = false;
					_ = 511;
					_003C129_003Ascope525_003E = new _003C_003Ec__CompilerGenerated644();
					_003C129_003Ascope525_003E._003C525_003Ai_003E = 0;
					goto IL_0dd8;
				}
				case 18:
					_003C129_003Ascope525_003E._003C525_003Ai_003E++;
					goto IL_0dd8;
				case 19:
				{
					cntutorialscript cntutorialscript4 = _003C129_003A_003C_003ETHIS_003E;
					Vector3 kTo3 = new Vector3(569.3f, -100f, 659.1f);
					cntutorialscript4.MoveNpc(kTo3, 600, 101);
					cntutorialscript cntutorialscript5 = _003C129_003A_003C_003ETHIS_003E;
					Vector3 kTo4 = new Vector3(564.4f, -101f, 662.3f);
					cntutorialscript5.MoveNpc(kTo4, 600, 100);
					_003C129_003A_003C_003ETHIS_003E.AnimationNpc("run", 101);
					_003C129_003A_003C_003ETHIS_003E.AnimationNpc("run", 100);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 20;
					break;
				}
				case 20:
					_003C129_003Ascope517_003E._003C517_003An5_003E.SendMessage("ForceStop");
					_003C129_003A_003C_003ETHIS_003E.AnimationNpc("melee1", 100);
					_003C129_003A_003C_003ETHIS_003E.AngleNpc(-10, 100);
					_0024current = new WaitForSeconds(0.5f);
					_0024PC = 21;
					break;
				case 21:
					_003C129_003Ascope516_003E._003C516_003Aben_003E.SendMessage("ForceStop");
					_003C129_003A_003C_003ETHIS_003E.AngleNpc(60, 101);
					_003C129_003A_003C_003ETHIS_003E.AnimationNpc("melee1event", 101);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 22;
					break;
				case 22:
					_003C129_003A_003C_003ETHIS_003E.AngleNpc(60, 101);
					_ = 512;
					_003C129_003Ascope526_003E = new _003C_003Ec__CompilerGenerated645();
					_003C129_003Ascope526_003E._003C526_003Ai_003E = 0;
					goto IL_1089;
				case 23:
					_003C129_003Ascope526_003E._003C526_003Ai_003E++;
					goto IL_1089;
				default:
					{
						return false;
					}
					IL_1089:
					if (_003C129_003Ascope526_003E._003C526_003Ai_003E < 10)
					{
						_003C129_003A_003C_003ETHIS_003E.fScreenAlpha = 1f - (float)_003C129_003Ascope526_003E._003C526_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 23;
						break;
					}
					_003C129_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = null;
					_003C129_003A_003C_003ETHIS_003E.PlayerCamera.LookAtPosition(_003C129_003A_003C_003ETHIS_003E.kNewTargetPosition);
					_003C129_003A_003C_003ETHIS_003E.CinematicScreenFalg = false;
					_003C129_003A_003C_003ETHIS_003E.Pop_ShowHUD();
					SoundUtil.SetPlayer(_003C129_003A_003C_003ETHIS_003E.myuser.transform);
					bEventScene = false;
					_003C129_003A_003C_003ETHIS_003E.userani.AvatarStandForce();
					_0024PC = -1;
					goto default;
					IL_0dd8:
					if (_003C129_003Ascope525_003E._003C525_003Ai_003E < 100)
					{
						cntutorialscript cntutorialscript7 = _003C129_003A_003C_003ETHIS_003E;
						Vector3 vector = _003C129_003Ascope523_003E._003C523_003AkT1_003E;
						Vector3 vector2 = new Vector3(Mathf.Sin(Time.time * 18f), Mathf.Cos(Time.time * 9f), Mathf.Sin(Time.time * 9f) + Mathf.Cos(Time.time * 6f));
						cntutorialscript7.kNewStartPosition = vector + 0.1f * vector2;
						cntutorialscript cntutorialscript8 = _003C129_003A_003C_003ETHIS_003E;
						Vector3 vector3 = _003C129_003Ascope524_003E._003C524_003AkT2_003E;
						Vector3 vector4 = new Vector3(Mathf.Sin(Time.time * 20f), Mathf.Cos(Time.time * 6f), Mathf.Sin(Time.time * 6f) + Mathf.Cos(Time.time * 12f));
						cntutorialscript8.kNewTargetPosition = vector3 + 0.1f * vector4;
						_0024current = new WaitForSeconds(0.01f);
						_0024PC = 18;
					}
					else
					{
						_003C129_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C129_003A_003C_003ETHIS_003E.myuser.transform.position + Vector3.up;
						_003C129_003A_003C_003ETHIS_003E.kCTargetRotation = Quaternion.Euler(10f, 180f, 0f);
						_003C129_003A_003C_003ETHIS_003E.kNewStartPosition = _003C129_003A_003C_003ETHIS_003E.kNewTargetPosition - _003C129_003A_003C_003ETHIS_003E.kCTargetRotation * Vector3.forward * 6f;
						_003C129_003A_003C_003ETHIS_003E.bForawrd = true;
						_003C129_003A_003C_003ETHIS_003E.AnimationNpc("idle", 1005);
						_003C129_003A_003C_003ETHIS_003E.VoiceOut("Ben_Tut06", TextManager.GetSceneText(2, 23), 3f);
						_0024current = new WaitForSeconds(1f);
						_0024PC = 19;
					}
					break;
					IL_09db:
					if (_003C129_003Ascope522_003E._003C522_003Ai_003E < 10)
					{
						_003C129_003A_003C_003ETHIS_003E.fScreenAlpha = (float)_003C129_003Ascope522_003E._003C522_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 13;
					}
					else
					{
						_003C129_003A_003C_003ETHIS_003E.VoiceOut("Computress_Tut17", TextManager.GetSceneText(2, 21), 3f);
						_0024current = new WaitForSeconds(2.5f);
						_0024PC = 14;
					}
					break;
					IL_08d4:
					if (_003C129_003Ascope521_003E._003C521_003Ai_003E < 10)
					{
						_003C129_003A_003C_003ETHIS_003E.fScreenAlpha = 1f - (float)_003C129_003Ascope521_003E._003C521_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 11;
					}
					else
					{
						_003C129_003A_003C_003ETHIS_003E.CinematicScreenFalg = false;
						_003C129_003A_003C_003ETHIS_003E.ShowCursorPic(Screen.width - 120, 50, "tut_right", eAnidirection.Right);
						_003C129_003A_003C_003ETHIS_003E.VoiceOut("Computress_Tut16", TextManager.GetSceneText(2, 20), 14f);
						_0024current = new WaitForSeconds(13.2f);
						_0024PC = 12;
					}
					break;
					IL_0162:
					if (_003C129_003Ascope515_003E._003C515_003Ai_003E < 10)
					{
						_003C129_003A_003C_003ETHIS_003E.fScreenAlpha = (float)_003C129_003Ascope515_003E._003C515_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 1;
						break;
					}
					_ = 502;
					_003C129_003Ascope516_003E = new _003C_003Ec__CompilerGenerated635();
					_003C129_003Ascope516_003E._003C516_003Aben_003E = _003C129_003A_003C_003ETHIS_003E.GetNpc(101);
					_ = 503;
					_003C129_003Ascope517_003E = new _003C_003Ec__CompilerGenerated636();
					_003C129_003Ascope517_003E._003C517_003An5_003E = _003C129_003A_003C_003ETHIS_003E.GetNpc(100);
					_003C129_003A_003C_003ETHIS_003E.AnimationNpc("kick", 101);
					_0024current = new WaitForSeconds(0.8f);
					_0024PC = 2;
					break;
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
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
			case 23:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated129 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated646
		{
			internal int _003C527_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated647
		{
			internal Transform _003C528_003Amob_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated648
		{
			internal Transform _003C529_003Aben_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated649
		{
			internal Transform _003C530_003An5_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated650
		{
			internal Vector3 _003C531_003AkPos_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated651
		{
			internal int _003C532_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated652
		{
			internal int _003C533_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated653
		{
			internal int _003C534_003Ai_003E;
		}

		internal cntutorialscript _003C130_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated647 _003C130_003Ascope528_003E;

		internal _003C_003Ec__CompilerGenerated650 _003C130_003Ascope531_003E;

		internal _003C_003Ec__CompilerGenerated651 _003C130_003Ascope532_003E;

		internal _003C_003Ec__CompilerGenerated649 _003C130_003Ascope530_003E;

		internal _003C_003Ec__CompilerGenerated653 _003C130_003Ascope534_003E;

		internal _003C_003Ec__CompilerGenerated648 _003C130_003Ascope529_003E;

		internal _003C_003Ec__CompilerGenerated646 _003C130_003Ascope527_003E;

		internal _003C_003Ec__CompilerGenerated652 _003C130_003Ascope533_003E;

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

		public _003C_003Ec__CompilerGenerated129(int _0024PC, cntutorialscript parent)
		{
			this._0024PC = _0024PC;
			_003C130_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				GameObject myuser;
				Vector3 vector;
				Vector3 vector2;
				switch (_0024PC)
				{
				case 0:
				{
					_ = 513;
					_003C130_003Ascope527_003E = new _003C_003Ec__CompilerGenerated646();
					_003C130_003Ascope527_003E._003C527_003Ai_003E = 0;
					while (_003C130_003Ascope527_003E._003C527_003Ai_003E < 8)
					{
						_003C130_003A_003C_003ETHIS_003E.PanTexture[_003C130_003Ascope527_003E._003C527_003Ai_003E] = (Texture)AssetLoader.Load("TutorialAssets/TutorialPan_0" + (_003C130_003Ascope527_003E._003C527_003Ai_003E + 1) + ".png", typeof(Texture));
						_003C130_003Ascope527_003E._003C527_003Ai_003E++;
					}
					_003C130_003A_003C_003ETHIS_003E.Push_HideHUD();
					_003C130_003A_003C_003ETHIS_003E.VoiceOff();
					bEventScene = true;
					_003C130_003A_003C_003ETHIS_003E.userani.AvatarStandForce();
					_ = 514;
					_003C130_003Ascope528_003E = new _003C_003Ec__CompilerGenerated647();
					_003C130_003Ascope528_003E._003C528_003Amob_003E = _003C130_003A_003C_003ETHIS_003E.GetNpc(1005);
					_ = 515;
					_003C130_003Ascope529_003E = new _003C_003Ec__CompilerGenerated648();
					_003C130_003Ascope529_003E._003C529_003Aben_003E = _003C130_003A_003C_003ETHIS_003E.GetNpc(101);
					_ = 516;
					_003C130_003Ascope530_003E = new _003C_003Ec__CompilerGenerated649();
					_003C130_003Ascope530_003E._003C530_003An5_003E = _003C130_003A_003C_003ETHIS_003E.GetNpc(100);
					_003C130_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = _003C130_003A_003C_003ETHIS_003E.FromToCamera;
					_003C130_003A_003C_003ETHIS_003E.kCTargetPosition = (_003C130_003Ascope528_003E._003C528_003Amob_003E.position + _003C130_003Ascope529_003E._003C529_003Aben_003E.position) * 0.5f + Vector3.up;
					_003C130_003A_003C_003ETHIS_003E.kCTargetRotation = Quaternion.Euler(0f, 180f, 0f);
					_003C130_003A_003C_003ETHIS_003E.fCameraDist = 5f;
					_003C130_003A_003C_003ETHIS_003E.bForawrd = true;
					_003C130_003A_003C_003ETHIS_003E.TempPosition = _003C130_003A_003C_003ETHIS_003E.PlayerCamera.transform.position;
					_003C130_003A_003C_003ETHIS_003E.kNewTargetPosition = (_003C130_003Ascope528_003E._003C528_003Amob_003E.position + _003C130_003Ascope529_003E._003C529_003Aben_003E.position) * 0.5f + Vector3.up;
					_003C130_003A_003C_003ETHIS_003E.kNewStartPosition = _003C130_003A_003C_003ETHIS_003E.kNewTargetPosition - _003C130_003A_003C_003ETHIS_003E.kCTargetRotation * Vector3.forward * 3f;
					_ = 517;
					_003C130_003Ascope531_003E = new _003C_003Ec__CompilerGenerated650();
					ref Vector3 reference = ref _003C130_003Ascope531_003E._003C531_003AkPos_003E;
					reference = new Vector3(566f, -101f, 665f);
					_003C130_003A_003C_003ETHIS_003E.MoveNpc(_003C130_003Ascope531_003E._003C531_003AkPos_003E, 300, 100);
					_003C130_003A_003C_003ETHIS_003E.AnimationNpc("run", 100);
					_003C130_003A_003C_003ETHIS_003E.CinematicScreenFalg = true;
					_ = 518;
					_003C130_003Ascope532_003E = new _003C_003Ec__CompilerGenerated651();
					_003C130_003Ascope532_003E._003C532_003Ai_003E = 0;
					goto IL_0367;
				}
				case 1:
					_003C130_003Ascope532_003E._003C532_003Ai_003E++;
					goto IL_0367;
				case 2:
					_003C130_003A_003C_003ETHIS_003E.MoveNpc(_003C130_003Ascope531_003E._003C531_003AkPos_003E, 300, 101);
					_003C130_003A_003C_003ETHIS_003E.AnimationNpc("run", 101);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 3;
					break;
				case 3:
				{
					cntutorialscript cntutorialscript3 = _003C130_003A_003C_003ETHIS_003E;
					Vector3 vector4 = _003C130_003Ascope531_003E._003C531_003AkPos_003E;
					Vector3 vector5 = new Vector3(0.5f, -1f, -0.5f);
					cntutorialscript3.WarpNpc(vector4 + vector5 + _003C130_003A_003C_003ETHIS_003E.myuser.transform.forward * 1f, 101);
					cntutorialscript cntutorialscript4 = _003C130_003A_003C_003ETHIS_003E;
					Vector3 vector6 = _003C130_003Ascope531_003E._003C531_003AkPos_003E;
					Vector3 vector7 = new Vector3(-0.5f, -1f, 0.5f);
					cntutorialscript4.WarpNpc(vector6 + vector7 + _003C130_003A_003C_003ETHIS_003E.myuser.transform.forward * 1f, 100);
					_003C130_003Ascope529_003E._003C529_003Aben_003E.SendMessage("SetAngle", _003C130_003A_003C_003ETHIS_003E.myuser.transform);
					_003C130_003Ascope530_003E._003C530_003An5_003E.SendMessage("SetAngle", _003C130_003A_003C_003ETHIS_003E.myuser.transform);
					_003C130_003A_003C_003ETHIS_003E.AnimationNpc("stand1", 100);
					_003C130_003A_003C_003ETHIS_003E.AnimationNpc("stand1", 101);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 4;
					break;
				}
				case 4:
					_003C130_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = _003C130_003A_003C_003ETHIS_003E.FromToCamera;
					_003C130_003A_003C_003ETHIS_003E.kCTargetRotation = Quaternion.Euler(0f, _003C130_003A_003C_003ETHIS_003E.myuser.transform.rotation.eulerAngles.y, 0f);
					_003C130_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C130_003A_003C_003ETHIS_003E.myuser.transform.position + Vector3.up;
					_003C130_003A_003C_003ETHIS_003E.kCTargetPosition = _003C130_003A_003C_003ETHIS_003E.kNewTargetPosition;
					_003C130_003A_003C_003ETHIS_003E.kNewStartPosition = _003C130_003A_003C_003ETHIS_003E.kNewTargetPosition - _003C130_003A_003C_003ETHIS_003E.kCTargetRotation * Vector3.forward * 3f;
					_003C130_003A_003C_003ETHIS_003E.TempPosition = _003C130_003A_003C_003ETHIS_003E.kNewStartPosition;
					_003C130_003A_003C_003ETHIS_003E.DeleteNpc(1005);
					_003C130_003A_003C_003ETHIS_003E.VoiceOut("NumFive_TutIKnowYou", TextManager.GetSceneText(2, 25), 10f);
					_003C130_003A_003C_003ETHIS_003E.AnimationNpc("talk", 100);
					_0024current = new WaitForSeconds(3f);
					_0024PC = 5;
					break;
				case 5:
					_003C130_003A_003C_003ETHIS_003E.AnimationNpc("event1", 100);
					_0024current = new WaitForSeconds(3f);
					_0024PC = 6;
					break;
				case 6:
					_003C130_003A_003C_003ETHIS_003E.AnimationNpc("talk", 100);
					_0024current = new WaitForSeconds(3.5f);
					_0024PC = 7;
					break;
				case 7:
					_003C130_003A_003C_003ETHIS_003E.AnimationNpc("point", 100);
					_003C130_003A_003C_003ETHIS_003E.VoiceOut("NumFive_TutFuseExpl", TextManager.GetSceneText(2, 26), 12f);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 8;
					break;
				case 8:
				{
					_003C130_003A_003C_003ETHIS_003E.PlayBGM("PlanetFusion_Sting", bLoop: false);
					cntutorialscript cntutorialscript2 = _003C130_003A_003C_003ETHIS_003E;
					Vector3 position = _003C130_003A_003C_003ETHIS_003E.myuser.transform.position;
					Vector3 vector3 = new Vector3(0.3f, 0.7f, 1f);
					cntutorialscript2.kNewTargetPosition = position + vector3 * 15f;
					_0024current = new WaitForSeconds(2f);
					_0024PC = 9;
					break;
				}
				case 9:
					_003C130_003A_003C_003ETHIS_003E.bPanScene = true;
					_003C130_003A_003C_003ETHIS_003E.fPanStartTime = Time.time;
					_0024current = new WaitForSeconds(8f);
					_0024PC = 10;
					break;
				case 10:
					_003C130_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C130_003A_003C_003ETHIS_003E.myuser.transform.position + Vector3.up;
					_003C130_003A_003C_003ETHIS_003E.AnimationNpc("stand1", 100);
					_003C130_003A_003C_003ETHIS_003E.AnimationNpc("stand1", 101);
					_003C130_003A_003C_003ETHIS_003E.VoiceOut("Ben_Tut09", TextManager.GetSceneText(2, 27), 13f);
					_0024current = new WaitForSeconds(13.5f);
					_0024PC = 11;
					break;
				case 11:
					_003C130_003A_003C_003ETHIS_003E.bPanScene = false;
					_003C130_003A_003C_003ETHIS_003E.AnimationNpc("event2", 100);
					_003C130_003A_003C_003ETHIS_003E.AnimationNpc("talk", 101);
					_003C130_003A_003C_003ETHIS_003E.VoiceOut("Ben_Tut10", TextManager.GetSceneText(2, 28), 4f);
					_0024current = new WaitForSeconds(4f);
					_0024PC = 12;
					break;
				case 12:
					_003C130_003Ascope531_003E._003C531_003AkPos_003E += (_003C130_003A_003C_003ETHIS_003E.myuser.transform.forward * 0.5f - _003C130_003A_003C_003ETHIS_003E.myuser.transform.right * 2f) * 20f;
					_003C130_003A_003C_003ETHIS_003E.MoveNpc(_003C130_003Ascope531_003E._003C531_003AkPos_003E, 500, 100);
					_003C130_003A_003C_003ETHIS_003E.MoveNpc(_003C130_003Ascope531_003E._003C531_003AkPos_003E, 500, 101);
					_003C130_003A_003C_003ETHIS_003E.AnimationNpc("run", 100);
					_003C130_003A_003C_003ETHIS_003E.AnimationNpc("run", 101);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 13;
					break;
				case 13:
					_ = 519;
					_003C130_003Ascope533_003E = new _003C_003Ec__CompilerGenerated652();
					_003C130_003Ascope533_003E._003C533_003Ai_003E = 0;
					goto IL_0a94;
				case 14:
					_003C130_003Ascope533_003E._003C533_003Ai_003E++;
					goto IL_0a94;
				default:
					{
						return false;
					}
					IL_0a94:
					if (_003C130_003Ascope533_003E._003C533_003Ai_003E < 10)
					{
						_003C130_003A_003C_003ETHIS_003E.fScreenAlpha = 1f - (float)_003C130_003Ascope533_003E._003C533_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 14;
						break;
					}
					_003C130_003A_003C_003ETHIS_003E.DeleteNpc(100);
					_003C130_003A_003C_003ETHIS_003E.DeleteNpc(101);
					_003C130_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = null;
					_003C130_003A_003C_003ETHIS_003E.CinematicScreenFalg = false;
					_003C130_003A_003C_003ETHIS_003E.Pop_ShowHUD();
					_003C130_003A_003C_003ETHIS_003E.InitStep(0);
					_003C130_003A_003C_003ETHIS_003E.InitChapter(2);
					bEventScene = false;
					_003C130_003A_003C_003ETHIS_003E.userani.AvatarStandForce();
					_ = 520;
					_003C130_003Ascope534_003E = new _003C_003Ec__CompilerGenerated653();
					_003C130_003Ascope534_003E._003C534_003Ai_003E = 0;
					while (_003C130_003Ascope534_003E._003C534_003Ai_003E < 8)
					{
						_003C130_003A_003C_003ETHIS_003E.PanTexture[_003C130_003Ascope534_003E._003C534_003Ai_003E] = null;
						_003C130_003Ascope534_003E._003C534_003Ai_003E++;
					}
					_0024PC = -1;
					goto default;
					IL_0367:
					if (_003C130_003Ascope532_003E._003C532_003Ai_003E < 10)
					{
						_003C130_003A_003C_003ETHIS_003E.fScreenAlpha = (float)_003C130_003Ascope532_003E._003C532_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 1;
						break;
					}
					_003C130_003A_003C_003ETHIS_003E.myuser.transform.position = _003C130_003Ascope531_003E._003C531_003AkPos_003E;
					_003C130_003A_003C_003ETHIS_003E.AnimationNpc("cheer", 101);
					_003C130_003A_003C_003ETHIS_003E.VoiceOut("Ben_Tut08", TextManager.GetSceneText(2, 24), 2f);
					myuser = _003C130_003A_003C_003ETHIS_003E.myuser;
					vector = _003C130_003Ascope531_003E._003C531_003AkPos_003E;
					vector2 = new Vector3(0f, 0f, -1f);
					myuser.SendMessage("TutorialSceneAngle", vector + vector2);
					_0024current = new WaitForSeconds(2f);
					_0024PC = 2;
					break;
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
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated130 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated654
		{
			internal Transform _003C535_003An2_003E;
		}

		internal cntutorialscript _003C131_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated654 _003C131_003Ascope535_003E;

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

		public _003C_003Ec__CompilerGenerated130(int _0024PC, cntutorialscript parent)
		{
			this._0024PC = _0024PC;
			_003C131_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					EffectController.PreloadEffect(668);
					cnGUINanocom.SendMessageBox(_003C131_003A_003C_003ETHIS_003E.gameObject, 2671, "I need some help with a sooper important mission! Report to me right away!", 9, (object)null, "", "", (string[])null);
					_003C131_003A_003C_003ETHIS_003E.VoiceOut("NumTwo_Tut01");
					_ = 521;
					_003C131_003Ascope535_003E = new _003C_003Ec__CompilerGenerated654();
					_003C131_003Ascope535_003E._003C535_003An2_003E = _003C131_003A_003C_003ETHIS_003E.AddNpc(651f, 739f, -82f, 2671, 1005);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 1;
					break;
				case 1:
					_003C131_003A_003C_003ETHIS_003E.AddEffect(_003C131_003Ascope535_003E._003C535_003An2_003E.position - Vector3.up, 668, 1f);
					_003C131_003A_003C_003ETHIS_003E.AngleNpc(68, 1005);
					_003C131_003A_003C_003ETHIS_003E.AnimationNpc("think", 1005);
					_0024current = new WaitForSeconds(3f);
					_0024PC = 2;
					break;
				case 2:
					_003C131_003A_003C_003ETHIS_003E.ShowCursorPic(Screen.width - 280, 50, "tut_right", eAnidirection.Right);
					_003C131_003A_003C_003ETHIS_003E.VoiceOut("Computress_Tut19", TextManager.GetSceneText(2, 34), 5f);
					_0024current = new WaitForSeconds(6f);
					_0024PC = 3;
					break;
				case 3:
					bMyPointEvent = true;
					_003C131_003A_003C_003ETHIS_003E.HidePic();
					_003C131_003A_003C_003ETHIS_003E.ShowCursorPic(Screen.width - 200, 50, "tut_right", eAnidirection.Right);
					_003C131_003A_003C_003ETHIS_003E.VoiceOut("Computress_Tut20", TextManager.GetSceneText(2, 35), 3f);
					_0024current = new WaitForSeconds(3f);
					_0024PC = 4;
					break;
				case 4:
					bMyPointEvent = false;
					bWayPointEvent = true;
					_003C131_003A_003C_003ETHIS_003E.HidePic();
					_003C131_003A_003C_003ETHIS_003E.ShowCursorPic(Screen.width - 140, 0, "tut_right", eAnidirection.Right);
					_003C131_003A_003C_003ETHIS_003E.VoiceOut("Computress_Tut21", TextManager.GetSceneText(2, 36), 3f);
					_003C131_003A_003C_003ETHIS_003E.SetWayPoint(_003C131_003Ascope535_003E._003C535_003An2_003E.position, bBool: true);
					_0024current = new WaitForSeconds(3f);
					_0024PC = 5;
					break;
				case 5:
					bWayPointEvent = false;
					goto case 6;
				case 6:
					_003C131_003A_003C_003ETHIS_003E.VoiceOut("Computress_Tut22", TextManager.GetSceneText(2, 37), 10f);
					_003C131_003A_003C_003ETHIS_003E.HidePic();
					_003C131_003A_003C_003ETHIS_003E.SubText(TextManager.GetStr("Go to Numbuh Two."));
					_0024current = new WaitForSeconds(25f);
					_0024PC = 6;
					break;
				default:
					return false;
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
			case 4:
			case 5:
			case 6:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated131 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated655
		{
			internal int _003C536_003Ax_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated656
		{
			internal int _003C537_003Ay_003E;
		}

		internal cntutorialscript _003C132_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated655 _003C132_003Ascope536_003E;

		internal _003C_003Ec__CompilerGenerated656 _003C132_003Ascope537_003E;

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

		public _003C_003Ec__CompilerGenerated131(int _0024PC, cntutorialscript parent)
		{
			this._0024PC = _0024PC;
			_003C132_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C132_003A_003C_003ETHIS_003E.VoiceOut("Computress_Tut25", TextManager.GetSceneText(2, 39), 10f);
					_ = 522;
					_003C132_003Ascope536_003E = new _003C_003Ec__CompilerGenerated655();
					_003C132_003Ascope536_003E._003C536_003Ax_003E = Screen.width / 2 - 100;
					_ = 523;
					_003C132_003Ascope537_003E = new _003C_003Ec__CompilerGenerated656();
					_003C132_003Ascope537_003E._003C537_003Ay_003E = Screen.height / 4;
					_003C132_003A_003C_003ETHIS_003E.ShowCursorPic(_003C132_003Ascope536_003E._003C536_003Ax_003E, _003C132_003Ascope537_003E._003C537_003Ay_003E, "tut_right", eAnidirection.Right);
					_0024current = new WaitForSeconds(4.5f);
					_0024PC = 1;
					return true;
				case 1:
					_003C132_003A_003C_003ETHIS_003E.VoiceOut("Computress_Tut26", TextManager.GetSceneText(2, 40), 10f);
					_003C132_003A_003C_003ETHIS_003E.ClearEffect();
					_003C132_003A_003C_003ETHIS_003E.SetWayPoint(Vector3.zero, bBool: false);
					_003C132_003A_003C_003ETHIS_003E.SubText2(TextManager.GetStr("Select \"Transmitter Critters\" from mission menu."));
					_003C132_003Ascope536_003E._003C536_003Ax_003E = Screen.width * 3 / 4 - 166 - 80;
					_003C132_003Ascope537_003E._003C537_003Ay_003E = Screen.height / 2 - 67 + 91 - 35 - 30;
					_003C132_003A_003C_003ETHIS_003E.HidePic();
					_003C132_003A_003C_003ETHIS_003E.ShowCursorPic(_003C132_003Ascope536_003E._003C536_003Ax_003E, _003C132_003Ascope537_003E._003C537_003Ay_003E, "tut_right", eAnidirection.Right);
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

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated132 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated657
		{
			internal int _003C538_003Ax_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated658
		{
			internal int _003C539_003Ay_003E;
		}

		internal cntutorialscript _003C133_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated657 _003C133_003Ascope538_003E;

		internal _003C_003Ec__CompilerGenerated658 _003C133_003Ascope539_003E;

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

		public _003C_003Ec__CompilerGenerated132(int _0024PC, cntutorialscript parent)
		{
			this._0024PC = _0024PC;
			_003C133_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C133_003A_003C_003ETHIS_003E.VoiceOut("Computress_Tut38", TextManager.GetSceneText(2, 41), 10f);
					_ = 524;
					_003C133_003Ascope538_003E = new _003C_003Ec__CompilerGenerated657();
					_003C133_003Ascope538_003E._003C538_003Ax_003E = Screen.width / 2 - 100;
					_ = 525;
					_003C133_003Ascope539_003E = new _003C_003Ec__CompilerGenerated658();
					_003C133_003Ascope539_003E._003C539_003Ay_003E = Screen.height / 4;
					_003C133_003A_003C_003ETHIS_003E.ShowCursorPic(_003C133_003Ascope538_003E._003C538_003Ax_003E, _003C133_003Ascope539_003E._003C539_003Ay_003E, "tut_right", eAnidirection.Right);
					_0024current = new WaitForSeconds(4.5f);
					_0024PC = 1;
					return true;
				case 1:
					_003C133_003A_003C_003ETHIS_003E.HidePic();
					_003C133_003A_003C_003ETHIS_003E.SubText2(TextManager.GetStr("Select \"Transmitter Critters\" from mission menu."));
					_003C133_003Ascope538_003E._003C538_003Ax_003E = Screen.width * 3 / 4 - 166 - 80;
					_003C133_003Ascope539_003E._003C539_003Ay_003E = Screen.height / 2 - 67 + 91 - 35 - 30;
					_003C133_003A_003C_003ETHIS_003E.ShowCursorPic(_003C133_003Ascope538_003E._003C538_003Ax_003E, _003C133_003Ascope539_003E._003C539_003Ay_003E, "tut_right", eAnidirection.Right);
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

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated133 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated659
		{
			internal cnOwnAvatarStatus _003C540_003Aowstatus_003E;
		}

		internal cntutorialscript _003C134_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated659 _003C134_003Ascope540_003E;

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

		public _003C_003Ec__CompilerGenerated133(int _0024PC, cntutorialscript parent)
		{
			this._0024PC = _0024PC;
			_003C134_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C134_003A_003C_003ETHIS_003E.VoiceOut("Btrcup_Tut03", TextManager.GetSceneText(2, 43), 3f);
					_0024current = new WaitForSeconds(5f);
					_0024PC = 1;
					break;
				case 1:
					_003C134_003A_003C_003ETHIS_003E.VoiceOut("Computress_Tut41", TextManager.GetSceneText(2, 44), 10f);
					_003C134_003A_003C_003ETHIS_003E.ShowCursorPic(Screen.width - 280, 50, "tut_right", eAnidirection.Right);
					_0024current = new WaitForSeconds(22f);
					_0024PC = 2;
					break;
				case 2:
					_ = 526;
					_003C134_003Ascope540_003E = new _003C_003Ec__CompilerGenerated659();
					_003C134_003Ascope540_003E._003C540_003Aowstatus_003E = _003C134_003A_003C_003ETHIS_003E.myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
					_003C134_003Ascope540_003E._003C540_003Aowstatus_003E.iFusionMatter = 0;
					_003C134_003A_003C_003ETHIS_003E.HidePic();
					_003C134_003A_003C_003ETHIS_003E.ShowCursorPic(Screen.width - 180 - 79, 200, "tut_right", eAnidirection.Right);
					_003C134_003A_003C_003ETHIS_003E.SubText(TextManager.GetStr("Talk to Buttercup."));
					_0024PC = -1;
					goto default;
				default:
					return false;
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
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated134 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated660
		{
			internal int _003C541_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated661
		{
			internal int _003C542_003Ai_003E;
		}

		internal cntutorialscript _003C135_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated661 _003C135_003Ascope542_003E;

		internal _003C_003Ec__CompilerGenerated660 _003C135_003Ascope541_003E;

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

		public _003C_003Ec__CompilerGenerated134(int _0024PC, cntutorialscript parent)
		{
			this._0024PC = _0024PC;
			_003C135_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
				{
					SoundUtil.SetPlayer(null);
					_003C135_003A_003C_003ETHIS_003E.Push_HideHUD();
					_003C135_003A_003C_003ETHIS_003E.VoiceOff();
					bEventScene = true;
					_003C135_003A_003C_003ETHIS_003E.AddNpc(564.31f, 724.16f, -91f, 2695, 1012);
					_003C135_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = _003C135_003A_003C_003ETHIS_003E.FromToCamera;
					ref Vector3 kNewTargetPosition = ref _003C135_003A_003C_003ETHIS_003E.kNewTargetPosition;
					kNewTargetPosition = new Vector3(584f, -95f, 728f);
					_003C135_003A_003C_003ETHIS_003E.kCTargetPosition = _003C135_003A_003C_003ETHIS_003E.kNewTargetPosition;
					ref Vector3 tempPosition = ref _003C135_003A_003C_003ETHIS_003E.TempPosition;
					tempPosition = new Vector3(577f, -90f, 747f);
					_003C135_003A_003C_003ETHIS_003E.kNewStartPosition = _003C135_003A_003C_003ETHIS_003E.TempPosition;
					_003C135_003A_003C_003ETHIS_003E.bForawrd = true;
					_003C135_003A_003C_003ETHIS_003E.CinematicScreenFalg = true;
					_ = 527;
					_003C135_003Ascope541_003E = new _003C_003Ec__CompilerGenerated660();
					_003C135_003Ascope541_003E._003C541_003Ai_003E = 0;
					goto IL_015f;
				}
				case 1:
					_003C135_003Ascope541_003E._003C541_003Ai_003E++;
					goto IL_015f;
				case 2:
				{
					ref Vector3 kNewTargetPosition4 = ref _003C135_003A_003C_003ETHIS_003E.kNewTargetPosition;
					kNewTargetPosition4 = new Vector3(564f, -92f, 745f);
					_0024current = new WaitForSeconds(3f);
					_0024PC = 3;
					break;
				}
				case 3:
				{
					ref Vector3 kNewTargetPosition3 = ref _003C135_003A_003C_003ETHIS_003E.kNewTargetPosition;
					kNewTargetPosition3 = new Vector3(557f, -90f, 746f);
					ref Vector3 kNewStartPosition2 = ref _003C135_003A_003C_003ETHIS_003E.kNewStartPosition;
					kNewStartPosition2 = new Vector3(572f, -80f, 747f);
					_0024current = new WaitForSeconds(3f);
					_0024PC = 4;
					break;
				}
				case 4:
				{
					ref Vector3 kNewTargetPosition2 = ref _003C135_003A_003C_003ETHIS_003E.kNewTargetPosition;
					kNewTargetPosition2 = new Vector3(568f, -86f, 725f);
					ref Vector3 kNewStartPosition = ref _003C135_003A_003C_003ETHIS_003E.kNewStartPosition;
					kNewStartPosition = new Vector3(577f, -92f, 749f);
					_0024current = new WaitForSeconds(5f);
					_0024PC = 5;
					break;
				}
				case 5:
					_ = 528;
					_003C135_003Ascope542_003E = new _003C_003Ec__CompilerGenerated661();
					_003C135_003Ascope542_003E._003C542_003Ai_003E = 0;
					goto IL_0320;
				case 6:
					_003C135_003Ascope542_003E._003C542_003Ai_003E++;
					goto IL_0320;
				default:
					{
						return false;
					}
					IL_0320:
					if (_003C135_003Ascope542_003E._003C542_003Ai_003E < 10)
					{
						_003C135_003A_003C_003ETHIS_003E.fScreenAlpha = 1f - (float)_003C135_003Ascope542_003E._003C542_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 6;
						break;
					}
					_003C135_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = null;
					_003C135_003A_003C_003ETHIS_003E.CinematicScreenFalg = false;
					_003C135_003A_003C_003ETHIS_003E.Pop_ShowHUD();
					_003C135_003A_003C_003ETHIS_003E.DeleteNpc(1012);
					SoundUtil.SetPlayer(_003C135_003A_003C_003ETHIS_003E.myuser.transform);
					bEventScene = false;
					_0024PC = -1;
					goto default;
					IL_015f:
					if (_003C135_003Ascope541_003E._003C541_003Ai_003E < 10)
					{
						_003C135_003A_003C_003ETHIS_003E.fScreenAlpha = (float)_003C135_003Ascope541_003E._003C541_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 1;
					}
					else
					{
						_003C135_003A_003C_003ETHIS_003E.PlayBGM("InfectedZone_Sting", bLoop: false);
						_003C135_003A_003C_003ETHIS_003E.VoiceOut("Btrcup_Tut08", TextManager.GetSceneText(2, 61), 12f);
						_0024current = new WaitForSeconds(2f);
						_0024PC = 2;
					}
					break;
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
			case 4:
			case 5:
			case 6:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated135 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated662
		{
			internal Transform _003C543_003Adex_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated663
		{
			internal PrintName _003C544_003Aname_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated664
		{
			internal int _003C545_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated665
		{
			internal Vector3 _003C546_003AkLast_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated666
		{
			internal Transform _003C547_003Abcup_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated667
		{
			internal int _003C548_003Ai_003E;
		}

		internal cnEvent _003C136_003Asendevent_003E;

		internal cntutorialscript _003C136_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated662 _003C136_003Ascope543_003E;

		internal _003C_003Ec__CompilerGenerated667 _003C136_003Ascope548_003E;

		internal _003C_003Ec__CompilerGenerated666 _003C136_003Ascope547_003E;

		internal _003C_003Ec__CompilerGenerated663 _003C136_003Ascope544_003E;

		internal _003C_003Ec__CompilerGenerated665 _003C136_003Ascope546_003E;

		internal _003C_003Ec__CompilerGenerated664 _003C136_003Ascope545_003E;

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

		public _003C_003Ec__CompilerGenerated135(int _0024PC, cntutorialscript parent)
		{
			this._0024PC = _0024PC;
			_003C136_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
				{
					_003C136_003Asendevent_003E = new cnEvent(2, 15);
					_003C136_003Asendevent_003E[0] = eFadeType.In;
					cnEvent.SendEvent(_003C136_003Asendevent_003E);
					EffectController.PreloadEffect(740);
					_003C136_003A_003C_003ETHIS_003E.VoiceOff();
					bEventScene = true;
					_003C136_003A_003C_003ETHIS_003E.userani.AvatarStandForce();
					_003C136_003A_003C_003ETHIS_003E.Push_HideHUD();
					_003C136_003A_003C_003ETHIS_003E.AddNpc(563f, 967f, -133f, 2678, 4000);
					_003C136_003A_003C_003ETHIS_003E.AngleNpc(266, 4000);
					Transform transform = _003C136_003A_003C_003ETHIS_003E.myuser.transform;
					Vector3 position = new Vector3(588.4f, -133.5f, 983.8f);
					transform.position = position;
					_ = 529;
					_003C136_003Ascope543_003E = new _003C_003Ec__CompilerGenerated662();
					_003C136_003Ascope543_003E._003C543_003Adex_003E = _003C136_003A_003C_003ETHIS_003E.GetNpc(3000);
					_003C136_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = _003C136_003A_003C_003ETHIS_003E.FromToCamera;
					_003C136_003A_003C_003ETHIS_003E.kCTargetPosition = _003C136_003Ascope543_003E._003C543_003Adex_003E.position + Vector3.up;
					_ = 530;
					_003C136_003Ascope544_003E = new _003C_003Ec__CompilerGenerated663();
					_003C136_003Ascope544_003E._003C544_003Aname_003E = _003C136_003Ascope543_003E._003C543_003Adex_003E.GetComponent(typeof(PrintName)) as PrintName;
					_003C136_003Ascope544_003E._003C544_003Aname_003E.ClearChat();
					_003C136_003A_003C_003ETHIS_003E.kNewTargetPosition = (_003C136_003Ascope543_003E._003C543_003Adex_003E.position + _003C136_003A_003C_003ETHIS_003E.myuser.transform.position) / 2f + Vector3.up;
					_003C136_003A_003C_003ETHIS_003E.kNewStartPosition = _003C136_003A_003C_003ETHIS_003E.kNewTargetPosition - Quaternion.Euler(10f, 320f, 0f) * Vector3.forward * 3f;
					_003C136_003A_003C_003ETHIS_003E.TempPosition = _003C136_003A_003C_003ETHIS_003E.kNewStartPosition;
					_003C136_003A_003C_003ETHIS_003E.bForawrd = true;
					_003C136_003A_003C_003ETHIS_003E.myuser.SendMessage("TutorialSceneAngle", _003C136_003Ascope543_003E._003C543_003Adex_003E.transform.position);
					_003C136_003Ascope543_003E._003C543_003Adex_003E.SendMessage("SetAngle", _003C136_003A_003C_003ETHIS_003E.myuser.transform);
					_003C136_003A_003C_003ETHIS_003E.CinematicScreenFalg = true;
					_ = 531;
					_003C136_003Ascope545_003E = new _003C_003Ec__CompilerGenerated664();
					_003C136_003Ascope545_003E._003C545_003Ai_003E = 0;
					goto IL_030c;
				}
				case 1:
					_003C136_003Ascope545_003E._003C545_003Ai_003E++;
					goto IL_030c;
				case 2:
					_003C136_003A_003C_003ETHIS_003E.AnimationNpc("event2", 3000);
					_0024current = new WaitForSeconds(3f);
					_0024PC = 3;
					break;
				case 3:
					_003C136_003A_003C_003ETHIS_003E.AnimationNpc("talk", 3000);
					_0024current = new WaitForSeconds(5f);
					_0024PC = 4;
					break;
				case 4:
					_003C136_003A_003C_003ETHIS_003E.AnimationNpc("point", 3000);
					_003C136_003A_003C_003ETHIS_003E.VoiceOut("Dexter_Tut04", TextManager.GetSceneText(2, 63), 5f);
					_0024current = new WaitForSeconds(1.6f);
					_0024PC = 5;
					break;
				case 5:
					_003C136_003A_003C_003ETHIS_003E.AnimationNpc("talk", 3000);
					_0024current = new WaitForSeconds(3.5f);
					_0024PC = 6;
					break;
				case 6:
				{
					_003C136_003A_003C_003ETHIS_003E.AnimationNpc("stand1", 3000);
					_ = 532;
					_003C136_003Ascope546_003E = new _003C_003Ec__CompilerGenerated665();
					_003C136_003Ascope546_003E._003C546_003AkLast_003E = _003C136_003A_003C_003ETHIS_003E.PlayerCamera.transform.position;
					ref Vector3 kNewTargetPosition = ref _003C136_003A_003C_003ETHIS_003E.kNewTargetPosition;
					kNewTargetPosition = new Vector3(563f, -131f, 967f);
					_003C136_003A_003C_003ETHIS_003E.kCTargetPosition = _003C136_003A_003C_003ETHIS_003E.kNewTargetPosition - Quaternion.Euler(15f, 270f, 0f) * Vector3.forward * 5f;
					_003C136_003A_003C_003ETHIS_003E.TempPosition = _003C136_003A_003C_003ETHIS_003E.kNewTargetPosition - Quaternion.Euler(15f, 270f, 0f) * Vector3.forward * 15f;
					_003C136_003A_003C_003ETHIS_003E.kNewStartPosition = _003C136_003A_003C_003ETHIS_003E.kNewTargetPosition - Quaternion.Euler(15f, 270f, 0f) * Vector3.forward * 5f;
					_0024current = new WaitForSeconds(1f);
					_0024PC = 7;
					break;
				}
				case 7:
					_003C136_003A_003C_003ETHIS_003E.AnimationNpc("talk", 3000);
					_003C136_003A_003C_003ETHIS_003E.VoiceOut("Dexter_Tut08", TextManager.GetSceneText(2, 64), 5f);
					SoundUtil.SetPlayer(null);
					_003C136_003Ascope543_003E._003C543_003Adex_003E.SendMessage("SetAngle", _003C136_003A_003C_003ETHIS_003E.myuser.transform);
					_0024current = new WaitForSeconds(3f);
					_0024PC = 8;
					break;
				case 8:
					_003C136_003A_003C_003ETHIS_003E.UISFXOut("FusionButtercup_Stand1");
					_0024current = new WaitForSeconds(3f);
					_0024PC = 9;
					break;
				case 9:
					_003C136_003A_003C_003ETHIS_003E.kNewTargetPosition = (_003C136_003Ascope543_003E._003C543_003Adex_003E.position + _003C136_003A_003C_003ETHIS_003E.myuser.transform.position) / 2f + Vector3.up;
					_003C136_003A_003C_003ETHIS_003E.kNewStartPosition = _003C136_003Ascope546_003E._003C546_003AkLast_003E;
					_003C136_003A_003C_003ETHIS_003E.bForawrd = false;
					_0024current = new WaitForSeconds(0.5f);
					_0024PC = 10;
					break;
				case 10:
					SoundUtil.SetPlayer(_003C136_003A_003C_003ETHIS_003E.myuser.transform);
					_003C136_003A_003C_003ETHIS_003E.VoiceOut("Dexter_Tut09", TextManager.GetSceneText(2, 65), 6f);
					_0024current = new WaitForSeconds(5.5f);
					_0024PC = 11;
					break;
				case 11:
				{
					cntutorialscript cntutorialscript2 = _003C136_003A_003C_003ETHIS_003E;
					Vector3 kTo = new Vector3(565f, -133f, 979f);
					cntutorialscript2.MoveNpc(kTo, 300, 3000);
					_003C136_003A_003C_003ETHIS_003E.AnimationNpc("run", 3000);
					_0024current = new WaitForSeconds(2f);
					_0024PC = 12;
					break;
				}
				case 12:
					_003C136_003A_003C_003ETHIS_003E.DeleteNpc(3000);
					_ = 533;
					_003C136_003Ascope547_003E = new _003C_003Ec__CompilerGenerated666();
					_003C136_003Ascope547_003E._003C547_003Abcup_003E = _003C136_003A_003C_003ETHIS_003E.GetNpc(4000);
					_003C136_003Ascope543_003E._003C543_003Adex_003E = _003C136_003A_003C_003ETHIS_003E.AddNpc(562f, 967f, -133f, 2902, 3000);
					_003C136_003Ascope543_003E._003C543_003Adex_003E.SendMessage("SetAngle", _003C136_003Ascope547_003E._003C547_003Abcup_003E);
					_003C136_003A_003C_003ETHIS_003E.AnimationNpc("melee1event", 3000);
					_003C136_003Ascope547_003E._003C547_003Abcup_003E.SendMessage("SetAngle", _003C136_003Ascope543_003E._003C543_003Adex_003E);
					_003C136_003A_003C_003ETHIS_003E.AnimationNpc("melee1", 4000);
					_ = 534;
					_003C136_003Ascope548_003E = new _003C_003Ec__CompilerGenerated667();
					_003C136_003Ascope548_003E._003C548_003Ai_003E = 0;
					goto IL_08c2;
				case 13:
					_003C136_003Ascope548_003E._003C548_003Ai_003E++;
					goto IL_08c2;
				default:
					{
						return false;
					}
					IL_08c2:
					if (_003C136_003Ascope548_003E._003C548_003Ai_003E < 10)
					{
						_003C136_003A_003C_003ETHIS_003E.fScreenAlpha = 1f - (float)_003C136_003Ascope548_003E._003C548_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 13;
						break;
					}
					_003C136_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = null;
					_003C136_003A_003C_003ETHIS_003E.CinematicScreenFalg = false;
					_003C136_003A_003C_003ETHIS_003E.Pop_ShowHUD();
					bEventScene = false;
					_003C136_003A_003C_003ETHIS_003E.userani.AvatarStandForce();
					_0024PC = -1;
					goto default;
					IL_030c:
					if (_003C136_003Ascope545_003E._003C545_003Ai_003E < 10)
					{
						_003C136_003A_003C_003ETHIS_003E.fScreenAlpha = (float)_003C136_003Ascope545_003E._003C545_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 1;
					}
					else
					{
						_003C136_003A_003C_003ETHIS_003E.VoiceOut("Dexter_Tut03", TextManager.GetSceneText(2, 62), 11f);
						_003C136_003A_003C_003ETHIS_003E.AnimationNpc("event1", 3000);
						_0024current = new WaitForSeconds(3f);
						_0024PC = 2;
					}
					break;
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
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated136 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated668
		{
			internal Transform _003C549_003Abcup_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated669
		{
			internal Vector3 _003C550_003AkPos_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated670
		{
			internal Quaternion _003C551_003Arot_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated671
		{
			internal int _003C552_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated672
		{
			internal BulletContainer _003C553_003Abcontainer_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated673
		{
			internal BulletGenData _003C554_003AData_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated674
		{
			internal EventNanoAnimation _003C555_003Aani_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated675
		{
			internal Transform _003C556_003Adexter_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated676
		{
			internal int _003C557_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated677
		{
			internal int _003C558_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated678
		{
			internal Vector3 _003C559_003AkT1_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated679
		{
			internal Vector3 _003C560_003AkT2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated680
		{
			internal int _003C561_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated681
		{
			internal int _003C562_003Ai_003E;
		}

		internal cntutorialscript _003C137_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated676 _003C137_003Ascope557_003E;

		internal _003C_003Ec__CompilerGenerated671 _003C137_003Ascope552_003E;

		internal _003C_003Ec__CompilerGenerated677 _003C137_003Ascope558_003E;

		internal _003C_003Ec__CompilerGenerated680 _003C137_003Ascope561_003E;

		internal _003C_003Ec__CompilerGenerated668 _003C137_003Ascope549_003E;

		internal _003C_003Ec__CompilerGenerated674 _003C137_003Ascope555_003E;

		internal _003C_003Ec__CompilerGenerated678 _003C137_003Ascope559_003E;

		internal _003C_003Ec__CompilerGenerated672 _003C137_003Ascope553_003E;

		internal _003C_003Ec__CompilerGenerated670 _003C137_003Ascope551_003E;

		internal _003C_003Ec__CompilerGenerated681 _003C137_003Ascope562_003E;

		internal _003C_003Ec__CompilerGenerated669 _003C137_003Ascope550_003E;

		internal _003C_003Ec__CompilerGenerated675 _003C137_003Ascope556_003E;

		internal _003C_003Ec__CompilerGenerated679 _003C137_003Ascope560_003E;

		internal _003C_003Ec__CompilerGenerated673 _003C137_003Ascope554_003E;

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

		public _003C_003Ec__CompilerGenerated136(int _0024PC, cntutorialscript parent)
		{
			this._0024PC = _0024PC;
			_003C137_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				Vector3 position;
				ref Vector3 kNewTargetPosition2 = ref RefVazio<Vector3>.Valor;
				switch (_0024PC)
				{
				case 0:
					EffectController.PreloadEffect(705);
					EffectController.PreloadEffect(10);
					EffectController.PreloadEffect(771);
					_003C137_003A_003C_003ETHIS_003E.VoiceOff();
					SoundUtil.SetPlayer(null);
					bEventScene = true;
					_003C137_003A_003C_003ETHIS_003E.userani.AvatarStandForce();
					_003C137_003A_003C_003ETHIS_003E.Push_HideHUD();
					_ = 535;
					_003C137_003Ascope549_003E = new _003C_003Ec__CompilerGenerated668();
					_003C137_003Ascope549_003E._003C549_003Abcup_003E = _003C137_003A_003C_003ETHIS_003E.GetNpc(4000);
					_003C137_003A_003C_003ETHIS_003E.AnimationNpc("death", 4000);
					_ = 536;
					_003C137_003Ascope550_003E = new _003C_003Ec__CompilerGenerated669();
					_003C137_003Ascope550_003E._003C550_003AkPos_003E = _003C137_003Ascope549_003E._003C549_003Abcup_003E.position;
					_003C137_003Ascope550_003E._003C550_003AkPos_003E.y += 3f;
					_003C137_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = _003C137_003A_003C_003ETHIS_003E.FromToCamera;
					_003C137_003A_003C_003ETHIS_003E.TempPosition = _003C137_003A_003C_003ETHIS_003E.PlayerCamera.transform.position;
					_ = 537;
					_003C137_003Ascope551_003E = new _003C_003Ec__CompilerGenerated670();
					_003C137_003Ascope551_003E._003C551_003Arot_003E = Quaternion.Euler(0f, _003C137_003A_003C_003ETHIS_003E.PlayerCamera.transform.rotation.eulerAngles.y, 0f);
					_003C137_003A_003C_003ETHIS_003E.bForawrd = true;
					_003C137_003A_003C_003ETHIS_003E.kCTargetPosition = _003C137_003A_003C_003ETHIS_003E.myuser.transform.position + Vector3.up;
					_003C137_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C137_003Ascope549_003E._003C549_003Abcup_003E.position + Vector3.up * 2f;
					_003C137_003A_003C_003ETHIS_003E.kNewStartPosition = _003C137_003A_003C_003ETHIS_003E.kNewTargetPosition - _003C137_003Ascope551_003E._003C551_003Arot_003E * Vector3.forward * 6f;
					_003C137_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C137_003Ascope550_003E._003C550_003AkPos_003E;
					_003C137_003A_003C_003ETHIS_003E.CinematicScreenFalg = true;
					_ = 538;
					_003C137_003Ascope552_003E = new _003C_003Ec__CompilerGenerated671();
					_003C137_003Ascope552_003E._003C552_003Ai_003E = 0;
					goto IL_02a6;
				case 1:
					_003C137_003Ascope552_003E._003C552_003Ai_003E++;
					goto IL_02a6;
				case 2:
					SoundUtil.Playsound("Nano_Creation");
					EffectController.InstantiateEffect(705, _003C137_003Ascope549_003E._003C549_003Abcup_003E.position, _003C137_003Ascope551_003E._003C551_003Arot_003E);
					_0024current = new WaitForSeconds(2f);
					_0024PC = 3;
					break;
				case 3:
					_003C137_003A_003C_003ETHIS_003E.pNewNano.transform.position = _003C137_003Ascope550_003E._003C550_003AkPos_003E;
					_003C137_003A_003C_003ETHIS_003E.pNewNano.transform.rotation = Quaternion.Euler(0f, _003C137_003A_003C_003ETHIS_003E.PlayerCamera.transform.rotation.eulerAngles.y + 180f, 0f);
					_ = 541;
					_003C137_003Ascope555_003E = new _003C_003Ec__CompilerGenerated674();
					_003C137_003Ascope555_003E._003C555_003Aani_003E = _003C137_003A_003C_003ETHIS_003E.pNewNano.GetComponent(typeof(EventNanoAnimation)) as EventNanoAnimation;
					_003C137_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C137_003Ascope550_003E._003C550_003AkPos_003E + Vector3.up * 0.25f;
					_003C137_003Ascope555_003E._003C555_003Aani_003E.bVODisable = false;
					_003C137_003Ascope555_003E._003C555_003Aani_003E.SetEmote("call2");
					_003C137_003A_003C_003ETHIS_003E.kNewStartPosition = _003C137_003A_003C_003ETHIS_003E.kNewTargetPosition + _003C137_003A_003C_003ETHIS_003E.pNewNano.transform.rotation * Vector3.forward * 1.5f;
					_0024current = new WaitForSeconds(0.8f);
					_0024PC = 4;
					break;
				case 4:
					_003C137_003Ascope555_003E._003C555_003Aani_003E.Happy();
					_0024current = new WaitForSeconds(1.1f);
					_0024PC = 5;
					break;
				case 5:
				{
					_003C137_003Ascope555_003E._003C555_003Aani_003E.SetEmote("flex");
					_ = 542;
					_003C137_003Ascope556_003E = new _003C_003Ec__CompilerGenerated675();
					_003C137_003Ascope556_003E._003C556_003Adexter_003E = _003C137_003A_003C_003ETHIS_003E.AddNpc(563f, 968f, -133f, 2673, 3000);
					Transform transform = _003C137_003Ascope556_003E._003C556_003Adexter_003E;
					Vector3 position2 = new Vector3(563f, -132.8f, 968f);
					transform.position = position2;
					Transform transform2 = _003C137_003A_003C_003ETHIS_003E.myuser.transform;
					Vector3 position3 = new Vector3(563f, -132.9f, 969f);
					transform2.position = position3;
					_003C137_003Ascope556_003E._003C556_003Adexter_003E.SendMessage("SetAngle", _003C137_003A_003C_003ETHIS_003E.myuser.transform);
					_003C137_003A_003C_003ETHIS_003E.myuser.SendMessage("TutorialSceneAngle", _003C137_003Ascope556_003E._003C556_003Adexter_003E.transform.position);
					_0024current = new WaitForSeconds(2f);
					_0024PC = 6;
					break;
				}
				case 6:
				{
					Transform transform3 = _003C137_003A_003C_003ETHIS_003E.pNewNano.transform;
					Vector3 position4 = new Vector3(-300f, 0f, -3000f);
					transform3.position = position4;
					EffectController.InstantiateEffect(10, _003C137_003Ascope550_003E._003C550_003AkPos_003E, Quaternion.identity);
					_003C137_003A_003C_003ETHIS_003E.EquipNano(1, 1, 0);
					_003C137_003A_003C_003ETHIS_003E.DeleteNpc(4000);
					_003C137_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = _003C137_003A_003C_003ETHIS_003E.FromToCamera;
					_003C137_003A_003C_003ETHIS_003E.bForawrd = true;
					ref Vector3 kNewTargetPosition = ref _003C137_003A_003C_003ETHIS_003E.kNewTargetPosition;
					kNewTargetPosition = new Vector3(563f, -132f, 968.5f);
					_003C137_003A_003C_003ETHIS_003E.kNewStartPosition = _003C137_003A_003C_003ETHIS_003E.kNewTargetPosition - Quaternion.Euler(0f, -90f, 0f) * Vector3.forward * 2f;
					_003C137_003A_003C_003ETHIS_003E.AddNpc(558f, 949f, -133f, 2696, 4001);
					_003C137_003A_003C_003ETHIS_003E.AngleNpc(-132, 4001);
					_0024current = new WaitForSeconds(1.5f);
					_0024PC = 7;
					break;
				}
				case 7:
				{
					ref Vector3 reference = ref _003C137_003Ascope550_003E._003C550_003AkPos_003E;
					reference = new Vector3(562f, -131.8f, 968.5f);
					_003C137_003A_003C_003ETHIS_003E.pNewNano.transform.position = _003C137_003Ascope550_003E._003C550_003AkPos_003E;
					_003C137_003A_003C_003ETHIS_003E.pNewNano.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
					_003C137_003Ascope555_003E._003C555_003Aani_003E = _003C137_003A_003C_003ETHIS_003E.pNewNano.GetComponent(typeof(EventNanoAnimation)) as EventNanoAnimation;
					_003C137_003Ascope555_003E._003C555_003Aani_003E.bVODisable = true;
					_003C137_003Ascope555_003E._003C555_003Aani_003E.Call();
					if (localized.local == eLocal.US)
					{
						_003C137_003A_003C_003ETHIS_003E.VoiceOut("Dexter_Tut10", "DEXTER: Congratulations, you have made your first Nano. Like Fusions, Nanos are made of Fusion Matter. You have used the Fusion Matter you collected in your Fusion Matter Meter to create Nano Buttercup. Don't be discouraged by her size. She may be small, but she is powerful!", 17f);
					}
					else
					{
						_003C137_003A_003C_003ETHIS_003E.VoiceOut("Dexter_Tut10", TextManager.GetSceneText(2, 66), 17f);
					}
					_003C137_003A_003C_003ETHIS_003E.AnimationNpc("nano", 3000);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 8;
					break;
				}
				case 8:
					_003C137_003Ascope555_003E._003C555_003Aani_003E.SetEmote("hello");
					_0024current = new WaitForSeconds(2f);
					_0024PC = 9;
					break;
				case 9:
					_003C137_003Ascope555_003E._003C555_003Aani_003E.SetStandMotion();
					_0024current = new WaitForSeconds(2f);
					_0024PC = 10;
					break;
				case 10:
					_003C137_003Ascope555_003E._003C555_003Aani_003E.SetEmote("dance2");
					_0024current = new WaitForSeconds(2f);
					_0024PC = 11;
					break;
				case 11:
					_003C137_003Ascope555_003E._003C555_003Aani_003E.SetEmote("happy");
					_0024current = new WaitForSeconds(2f);
					_0024PC = 12;
					break;
				case 12:
					_003C137_003Ascope555_003E._003C555_003Aani_003E.SetEmote("dance5");
					_0024current = new WaitForSeconds(2f);
					_0024PC = 13;
					break;
				case 13:
					_003C137_003Ascope555_003E._003C555_003Aani_003E.SetEmote("flex");
					_0024current = new WaitForSeconds(2f);
					_0024PC = 14;
					break;
				case 14:
					_003C137_003Ascope555_003E._003C555_003Aani_003E.SetStandMotion();
					_0024current = new WaitForSeconds(3.5f);
					_0024PC = 15;
					break;
				case 15:
					_ = 543;
					_003C137_003Ascope557_003E = new _003C_003Ec__CompilerGenerated676();
					_003C137_003Ascope557_003E._003C557_003Ai_003E = 0;
					goto IL_0b37;
				case 16:
					_003C137_003Ascope557_003E._003C557_003Ai_003E++;
					goto IL_0b37;
				case 17:
					_003C137_003A_003C_003ETHIS_003E.kNewStartPosition = _003C137_003A_003C_003ETHIS_003E.kNewTargetPosition - Quaternion.Euler(0f, 200f, 0f) * Vector3.forward * 2f;
					_003C137_003A_003C_003ETHIS_003E.Push_HideHUD();
					_003C137_003A_003C_003ETHIS_003E.CinematicScreenFalg = true;
					_ = 544;
					_003C137_003Ascope558_003E = new _003C_003Ec__CompilerGenerated677();
					_003C137_003Ascope558_003E._003C558_003Ai_003E = 0;
					goto IL_0d04;
				case 18:
					_003C137_003Ascope558_003E._003C558_003Ai_003E++;
					goto IL_0d04;
				case 19:
					_003C137_003Ascope561_003E._003C561_003Ai_003E++;
					goto IL_0f6a;
				case 20:
					_003C137_003A_003C_003ETHIS_003E.AnimationNpc("point", 3000);
					_0024current = new WaitForSeconds(2f);
					_0024PC = 21;
					break;
				case 21:
					_003C137_003A_003C_003ETHIS_003E.AnimationNpc("talk", 3000);
					_0024current = new WaitForSeconds(6.5f);
					_0024PC = 22;
					break;
				case 22:
				{
					_003C137_003A_003C_003ETHIS_003E.AnimationNpc("run", 3000);
					cntutorialscript cntutorialscript2 = _003C137_003A_003C_003ETHIS_003E;
					Vector3 kTo = new Vector3(587f, -133f, 984f);
					cntutorialscript2.MoveNpc(kTo, 400, 3000);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 23;
					break;
				}
				case 23:
					_ = 548;
					_003C137_003Ascope562_003E = new _003C_003Ec__CompilerGenerated681();
					_003C137_003Ascope562_003E._003C562_003Ai_003E = 0;
					goto IL_1165;
				case 24:
					_003C137_003Ascope562_003E._003C562_003Ai_003E++;
					goto IL_1165;
				default:
					{
						return false;
					}
					IL_1165:
					if (_003C137_003Ascope562_003E._003C562_003Ai_003E < 10)
					{
						_003C137_003A_003C_003ETHIS_003E.fScreenAlpha = 1f - (float)_003C137_003Ascope562_003E._003C562_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 24;
						break;
					}
					_003C137_003A_003C_003ETHIS_003E.DeleteNpc(3000);
					_003C137_003A_003C_003ETHIS_003E.CinematicScreenFalg = false;
					_003C137_003A_003C_003ETHIS_003E.Pop_ShowHUD();
					bEventScene = false;
					_003C137_003A_003C_003ETHIS_003E.userani.AvatarStandForce();
					SoundUtil.SetPlayer(_003C137_003A_003C_003ETHIS_003E.myuser.transform);
					_003C137_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = null;
					_0024PC = -1;
					goto default;
					IL_02a6:
					if (_003C137_003Ascope552_003E._003C552_003Ai_003E < 10)
					{
						_003C137_003A_003C_003ETHIS_003E.fScreenAlpha = (float)_003C137_003Ascope552_003E._003C552_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 1;
						break;
					}
					_ = 539;
					_003C137_003Ascope553_003E = new _003C_003Ec__CompilerGenerated672();
					_003C137_003Ascope553_003E._003C553_003Abcontainer_003E = UnityEngine.Object.FindObjectOfType(typeof(BulletContainer)) as BulletContainer;
					_ = 540;
					_003C137_003Ascope554_003E = new _003C_003Ec__CompilerGenerated673();
					_003C137_003Ascope554_003E._003C554_003AData_003E = new BulletGenData();
					_003C137_003Ascope554_003E._003C554_003AData_003E.iBulletType = 76;
					_003C137_003Ascope554_003E._003C554_003AData_003E.m_iPriority = 0;
					_003C137_003Ascope553_003E._003C553_003Abcontainer_003E.AddBullet(_003C137_003Ascope554_003E._003C554_003AData_003E.iBulletType, _003C137_003A_003C_003ETHIS_003E.myuser.transform, null, _003C137_003Ascope550_003E._003C550_003AkPos_003E, 0, 0, -1, bDamageNumber: false, 0, 0, bOni: true, 0);
					_003C137_003Ascope554_003E._003C554_003AData_003E = new BulletGenData();
					_003C137_003Ascope554_003E._003C554_003AData_003E.iBulletType = 77;
					_003C137_003Ascope554_003E._003C554_003AData_003E.m_iPriority = 0;
					_003C137_003Ascope553_003E._003C553_003Abcontainer_003E.AddBullet(_003C137_003Ascope554_003E._003C554_003AData_003E.iBulletType, _003C137_003A_003C_003ETHIS_003E.myuser.transform, null, _003C137_003Ascope550_003E._003C550_003AkPos_003E, 0, 0, -1, bDamageNumber: false, 0, 0, bOni: true, 0);
					_0024current = new WaitForSeconds(0.5f);
					_0024PC = 2;
					break;
					IL_0d04:
					if (_003C137_003Ascope558_003E._003C558_003Ai_003E < 10)
					{
						_003C137_003A_003C_003ETHIS_003E.fScreenAlpha = (float)_003C137_003Ascope558_003E._003C558_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 18;
						break;
					}
					_003C137_003A_003C_003ETHIS_003E.HidePic();
					position = new Vector3(563f, -132.866f, 969f);
					EffectController.InstantiateEffect(771, position, Quaternion.identity);
					_003C137_003A_003C_003ETHIS_003E.LoopSnd_1 = _003C137_003A_003C_003ETHIS_003E.LoopSound("LairCollapse_Quake_LOOP");
					_003C137_003A_003C_003ETHIS_003E.AnimationNpc("stun", 3000);
					_003C137_003Ascope555_003E._003C555_003Aani_003E.SetEmote("shocked");
					_003C137_003A_003C_003ETHIS_003E.TempPosition = _003C137_003A_003C_003ETHIS_003E.PlayerCamera.transform.position;
					_003C137_003A_003C_003ETHIS_003E.kNewStartPosition = _003C137_003A_003C_003ETHIS_003E.TempPosition;
					_003C137_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C137_003A_003C_003ETHIS_003E.kCTargetPosition;
					_ = 545;
					_003C137_003Ascope559_003E = new _003C_003Ec__CompilerGenerated678();
					_003C137_003Ascope559_003E._003C559_003AkT1_003E = _003C137_003A_003C_003ETHIS_003E.kNewStartPosition;
					_ = 546;
					_003C137_003Ascope560_003E = new _003C_003Ec__CompilerGenerated679();
					_003C137_003Ascope560_003E._003C560_003AkT2_003E = _003C137_003A_003C_003ETHIS_003E.kNewTargetPosition;
					_003C137_003A_003C_003ETHIS_003E.bForawrd = false;
					_ = 547;
					_003C137_003Ascope561_003E = new _003C_003Ec__CompilerGenerated680();
					_003C137_003Ascope561_003E._003C561_003Ai_003E = 0;
					goto IL_0f6a;
					IL_0f6a:
					if (_003C137_003Ascope561_003E._003C561_003Ai_003E < 100)
					{
						cntutorialscript cntutorialscript3 = _003C137_003A_003C_003ETHIS_003E;
						Vector3 vector = _003C137_003Ascope559_003E._003C559_003AkT1_003E;
						Vector3 vector2 = new Vector3(Mathf.Sin(Time.time * 18f), Mathf.Cos(Time.time * 9f), Mathf.Sin(Time.time * 9f) + Mathf.Cos(Time.time * 6f));
						cntutorialscript3.kNewStartPosition = vector + 0.2f * vector2;
						cntutorialscript cntutorialscript4 = _003C137_003A_003C_003ETHIS_003E;
						Vector3 vector3 = _003C137_003Ascope560_003E._003C560_003AkT2_003E;
						Vector3 vector4 = new Vector3(Mathf.Sin(Time.time * 20f), Mathf.Cos(Time.time * 6f), Mathf.Sin(Time.time * 6f) + Mathf.Cos(Time.time * 12f));
						cntutorialscript4.kNewTargetPosition = vector3 + 0.2f * vector4;
						_0024current = new WaitForSeconds(0.01f);
						_0024PC = 19;
					}
					else
					{
						_003C137_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C137_003Ascope560_003E._003C560_003AkT2_003E;
						_003C137_003A_003C_003ETHIS_003E.kNewStartPosition = _003C137_003Ascope559_003E._003C559_003AkT1_003E;
						_003C137_003A_003C_003ETHIS_003E.bForawrd = true;
						EffectController.InstantiateEffect(10, _003C137_003Ascope550_003E._003C550_003AkPos_003E, Quaternion.identity);
						UnityEngine.Object.Destroy(_003C137_003A_003C_003ETHIS_003E.pNewNano);
						_003C137_003A_003C_003ETHIS_003E.VoiceOut("Dexter_Tut11", TextManager.GetSceneText(2, 68), 10f);
						_003C137_003A_003C_003ETHIS_003E.AnimationNpc("talk", 3000);
						_0024current = new WaitForSeconds(3f);
						_0024PC = 20;
					}
					break;
					IL_0b37:
					if (_003C137_003Ascope557_003E._003C557_003Ai_003E < 10)
					{
						_003C137_003A_003C_003ETHIS_003E.fScreenAlpha = 1f - (float)_003C137_003Ascope557_003E._003C557_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 16;
						break;
					}
					_003C137_003A_003C_003ETHIS_003E.CinematicScreenFalg = false;
					_003C137_003A_003C_003ETHIS_003E.Pop_ShowHUD();
					_003C137_003A_003C_003ETHIS_003E.ShowCursorPic(Screen.width - 240, Screen.height - 100 - 80, "tut_down", eAnidirection.Down);
					_003C137_003A_003C_003ETHIS_003E.AnimationNpc("stand1", 3000);
					_003C137_003A_003C_003ETHIS_003E.VoiceOut("Computress_Tut55", TextManager.GetSceneText(2, 67), 6f);
					kNewTargetPosition2 = ref _003C137_003A_003C_003ETHIS_003E.kNewTargetPosition;
					kNewTargetPosition2 = new Vector3(563f, -131.8f, 968.5f);
					_003C137_003A_003C_003ETHIS_003E.kNewStartPosition = _003C137_003A_003C_003ETHIS_003E.kNewTargetPosition - Quaternion.Euler(0f, -90f, 0f) * Vector3.forward * 2f;
					_0024current = new WaitForSeconds(6f);
					_0024PC = 17;
					break;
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
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
			case 23:
			case 24:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated137 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal cntutorialscript _003C138_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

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

		public _003C_003Ec__CompilerGenerated137(int _0024PC, cntutorialscript parent)
		{
			this._0024PC = _0024PC;
			_003C138_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C138_003A_003C_003ETHIS_003E.VoiceOut("Dexter_Tut01", TextManager.GetSceneText(2, 69), 5f);
					_0024current = new WaitForSeconds(5f);
					_0024PC = 1;
					return true;
				case 1:
					_003C138_003A_003C_003ETHIS_003E.VoiceOut("Computress_Tut49", TextManager.GetSceneText(2, 70), 10f);
					_003C138_003A_003C_003ETHIS_003E.SubText(TextManager.GetStr("Go to the Fusion Portal."));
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

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated138 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal cntutorialscript _003C139_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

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

		public _003C_003Ec__CompilerGenerated138(int _0024PC, cntutorialscript parent)
		{
			this._0024PC = _0024PC;
			_003C139_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C139_003A_003C_003ETHIS_003E.VoiceOut("Dexter_Tut02", TextManager.GetSceneText(2, 71), 5f);
					_0024current = new WaitForSeconds(5f);
					_0024PC = 1;
					return true;
				case 1:
					_003C139_003A_003C_003ETHIS_003E.SubText(TextManager.GetStr("Talk to Dexter."));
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

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated139 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal cntutorialscript _003C140_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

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

		public _003C_003Ec__CompilerGenerated139(int _0024PC, cntutorialscript parent)
		{
			this._0024PC = _0024PC;
			_003C140_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C140_003A_003C_003ETHIS_003E.VoiceOut("Computress_Tut56", TextManager.GetSceneText(2, 72), 3f);
					_003C140_003A_003C_003ETHIS_003E.SubText("Use the warp gate to exit.");
					_0024current = new WaitForSeconds(3f);
					_0024PC = 1;
					return true;
				case 1:
					_003C140_003A_003C_003ETHIS_003E.ClearSubText();
					_003C140_003A_003C_003ETHIS_003E.VoiceOut("Computress_Tut57", TextManager.GetSceneText(2, 73), 5f);
					_003C140_003A_003C_003ETHIS_003E.SubText(TextManager.GetSceneText(2, 74));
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

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated140 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated682
		{
			internal Transform _003C563_003An2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated683
		{
			internal Transform _003C564_003Ascamper_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated684
		{
			internal int _003C565_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated685
		{
			internal Vector3 _003C566_003AkT1_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated686
		{
			internal Vector3 _003C567_003AkT2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated687
		{
			internal int _003C568_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated688
		{
			internal int _003C569_003Ai_003E;
		}

		internal cntutorialscript _003C141_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated684 _003C141_003Ascope565_003E;

		internal _003C_003Ec__CompilerGenerated683 _003C141_003Ascope564_003E;

		internal _003C_003Ec__CompilerGenerated682 _003C141_003Ascope563_003E;

		internal _003C_003Ec__CompilerGenerated688 _003C141_003Ascope569_003E;

		internal _003C_003Ec__CompilerGenerated686 _003C141_003Ascope567_003E;

		internal _003C_003Ec__CompilerGenerated687 _003C141_003Ascope568_003E;

		internal _003C_003Ec__CompilerGenerated685 _003C141_003Ascope566_003E;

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

		public _003C_003Ec__CompilerGenerated140(int _0024PC, cntutorialscript parent)
		{
			this._0024PC = _0024PC;
			_003C141_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				cnPlayerCamera playerCamera;
				Vector3 kPos;
				switch (_0024PC)
				{
				case 0:
					_003C141_003A_003C_003ETHIS_003E.PlayBGM("SCAMPER_Sting", bLoop: false);
					_003C141_003A_003C_003ETHIS_003E.Push_HideHUD();
					_003C141_003A_003C_003ETHIS_003E.VoiceOff();
					SoundUtil.SetPlayer(null);
					bEventScene = true;
					_003C141_003A_003C_003ETHIS_003E.bFadeIn = true;
					_003C141_003A_003C_003ETHIS_003E.fFadeAlpha = 1f;
					_003C141_003A_003C_003ETHIS_003E.userani.AvatarStandForce();
					_003C141_003A_003C_003ETHIS_003E.AddNpc(973f, 702f, -76f, 2968, 2);
					_003C141_003A_003C_003ETHIS_003E.AngleNpc(88, 2);
					_ = 549;
					_003C141_003Ascope563_003E = new _003C_003Ec__CompilerGenerated682();
					_003C141_003Ascope563_003E._003C563_003An2_003E = _003C141_003A_003C_003ETHIS_003E.GetNpc(5100);
					_003C141_003A_003C_003ETHIS_003E.AngleNpc(270, 5100);
					_003C141_003A_003C_003ETHIS_003E.AnimationNpc("worry", 5100);
					_ = 550;
					_003C141_003Ascope564_003E = new _003C_003Ec__CompilerGenerated683();
					_003C141_003Ascope564_003E._003C564_003Ascamper_003E = _003C141_003A_003C_003ETHIS_003E.GetNpc(5101);
					_003C141_003A_003C_003ETHIS_003E.AnimationNpc("open", 5101);
					_003C141_003A_003C_003ETHIS_003E.AngleNpc(104, 5101);
					_003C141_003A_003C_003ETHIS_003E.LoopSnd_1 = _003C141_003A_003C_003ETHIS_003E.LoopSound("RumbleQuake_LOOP");
					_003C141_003A_003C_003ETHIS_003E.kCTargetPosition = _003C141_003A_003C_003ETHIS_003E.myuser.transform.position + Vector3.up;
					_003C141_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = _003C141_003A_003C_003ETHIS_003E.FromToCamera;
					_003C141_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C141_003Ascope563_003E._003C563_003An2_003E.position + Vector3.up;
					_003C141_003A_003C_003ETHIS_003E.kNewStartPosition = _003C141_003Ascope563_003E._003C563_003An2_003E.position + Vector3.up - Quaternion.Euler(0f, 180f, 0f) * Vector3.forward * 5f;
					_003C141_003A_003C_003ETHIS_003E.TempPosition = _003C141_003A_003C_003ETHIS_003E.PlayerCamera.transform.position;
					_003C141_003A_003C_003ETHIS_003E.bForawrd = true;
					_003C141_003A_003C_003ETHIS_003E.myuser.SendMessage("TutorialSceneAngle", _003C141_003Ascope563_003E._003C563_003An2_003E.position);
					_0024current = new WaitForSeconds(0.5f);
					_0024PC = 1;
					break;
				case 1:
					_003C141_003A_003C_003ETHIS_003E.CinematicScreenFalg = true;
					_ = 551;
					_003C141_003Ascope565_003E = new _003C_003Ec__CompilerGenerated684();
					_003C141_003Ascope565_003E._003C565_003Ai_003E = 0;
					goto IL_032e;
				case 2:
					_003C141_003Ascope565_003E._003C565_003Ai_003E++;
					goto IL_032e;
				case 3:
				{
					ref Vector3 kNewStartPosition = ref _003C141_003A_003C_003ETHIS_003E.kNewStartPosition;
					kNewStartPosition = new Vector3(907f, 18f, 690f);
					ref Vector3 kNewTargetPosition = ref _003C141_003A_003C_003ETHIS_003E.kNewTargetPosition;
					kNewTargetPosition = new Vector3(1024f, -50f, 720f);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 4;
					break;
				}
				case 4:
					_003C141_003A_003C_003ETHIS_003E.AngleNpc(270, 5100);
					_003C141_003A_003C_003ETHIS_003E.AnimationNpc("fall", 2);
					_003C141_003A_003C_003ETHIS_003E.UISFXOut("Explosion_01");
					_003C141_003A_003C_003ETHIS_003E.TempPosition = _003C141_003A_003C_003ETHIS_003E.PlayerCamera.transform.position;
					_003C141_003A_003C_003ETHIS_003E.kNewStartPosition = _003C141_003A_003C_003ETHIS_003E.TempPosition;
					_003C141_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C141_003A_003C_003ETHIS_003E.kCTargetPosition;
					_ = 552;
					_003C141_003Ascope566_003E = new _003C_003Ec__CompilerGenerated685();
					_003C141_003Ascope566_003E._003C566_003AkT1_003E = _003C141_003A_003C_003ETHIS_003E.kNewStartPosition;
					_ = 553;
					_003C141_003Ascope567_003E = new _003C_003Ec__CompilerGenerated686();
					_003C141_003Ascope567_003E._003C567_003AkT2_003E = _003C141_003A_003C_003ETHIS_003E.kNewTargetPosition;
					_003C141_003A_003C_003ETHIS_003E.bForawrd = false;
					_ = 554;
					_003C141_003Ascope568_003E = new _003C_003Ec__CompilerGenerated687();
					_003C141_003Ascope568_003E._003C568_003Ai_003E = 0;
					goto IL_0659;
				case 5:
					_003C141_003Ascope568_003E._003C568_003Ai_003E++;
					goto IL_0659;
				case 6:
					_003C141_003A_003C_003ETHIS_003E.kNewStartPosition = _003C141_003A_003C_003ETHIS_003E.kNewTargetPosition - Quaternion.Euler(0f, 180f, 0f) * Vector3.forward * 5f;
					_0024current = new WaitForSeconds(1f);
					_0024PC = 7;
					break;
				case 7:
					_003C141_003A_003C_003ETHIS_003E.AngleNpc(180, 5100);
					_003C141_003A_003C_003ETHIS_003E.AnimationNpc("worry", 5100);
					_003C141_003A_003C_003ETHIS_003E.VoiceOut("NumTwo_tut05", TextManager.GetSceneText(2, 84), 4f);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 8;
					break;
				case 8:
					_003C141_003A_003C_003ETHIS_003E.AnimationNpc("call", 5100);
					_0024current = new WaitForSeconds(3f);
					_0024PC = 9;
					break;
				case 9:
					_003C141_003A_003C_003ETHIS_003E.AnimationNpc("worry", 5100);
					_003C141_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C141_003A_003C_003ETHIS_003E.myuser.transform.position + Vector3.up;
					_003C141_003A_003C_003ETHIS_003E.kNewStartPosition = _003C141_003A_003C_003ETHIS_003E.kNewTargetPosition - Quaternion.Euler(0f, 180f, 0f) * Vector3.forward * 4f;
					_0024current = new WaitForSeconds(1f);
					_0024PC = 10;
					break;
				case 10:
					if ((bool)_003C141_003A_003C_003ETHIS_003E.LoopSnd_1)
					{
						UnityEngine.Object.Destroy(_003C141_003A_003C_003ETHIS_003E.LoopSnd_1);
					}
					_ = 555;
					_003C141_003Ascope569_003E = new _003C_003Ec__CompilerGenerated688();
					_003C141_003Ascope569_003E._003C569_003Ai_003E = 0;
					goto IL_0961;
				case 11:
					_003C141_003Ascope569_003E._003C569_003Ai_003E++;
					goto IL_0961;
				default:
					{
						return false;
					}
					IL_0961:
					if (_003C141_003Ascope569_003E._003C569_003Ai_003E < 10)
					{
						_003C141_003A_003C_003ETHIS_003E.fScreenAlpha = 1f - (float)_003C141_003Ascope569_003E._003C569_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 11;
						break;
					}
					_003C141_003A_003C_003ETHIS_003E.DeleteNpc(2);
					_003C141_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = null;
					playerCamera = _003C141_003A_003C_003ETHIS_003E.PlayerCamera;
					kPos = new Vector3(907f, 10f, 699f);
					playerCamera.LookAtPosition(kPos);
					_003C141_003A_003C_003ETHIS_003E.CinematicScreenFalg = false;
					_003C141_003A_003C_003ETHIS_003E.Pop_ShowHUD();
					SoundUtil.SetPlayer(_003C141_003A_003C_003ETHIS_003E.myuser.transform);
					bEventScene = false;
					_003C141_003A_003C_003ETHIS_003E.userani.AvatarStandForce();
					_0024PC = -1;
					goto default;
					IL_0659:
					if (_003C141_003Ascope568_003E._003C568_003Ai_003E < 150)
					{
						cntutorialscript cntutorialscript2 = _003C141_003A_003C_003ETHIS_003E;
						Vector3 vector = _003C141_003Ascope566_003E._003C566_003AkT1_003E;
						Vector3 vector2 = new Vector3(Mathf.Sin(Time.time * 18f), Mathf.Cos(Time.time * 9f), Mathf.Sin(Time.time * 9f) + Mathf.Cos(Time.time * 6f));
						cntutorialscript2.kNewStartPosition = vector + 0.2f * vector2;
						cntutorialscript cntutorialscript3 = _003C141_003A_003C_003ETHIS_003E;
						Vector3 vector3 = _003C141_003Ascope567_003E._003C567_003AkT2_003E;
						Vector3 vector4 = new Vector3(Mathf.Sin(Time.time * 20f), Mathf.Cos(Time.time * 6f), Mathf.Sin(Time.time * 6f) + Mathf.Cos(Time.time * 12f));
						cntutorialscript3.kNewTargetPosition = vector3 + 0.2f * vector4;
						if (_003C141_003Ascope568_003E._003C568_003Ai_003E == 30)
						{
							_003C141_003A_003C_003ETHIS_003E.UISFXOut("Explosion_02");
						}
						if (_003C141_003Ascope568_003E._003C568_003Ai_003E == 60)
						{
							_003C141_003A_003C_003ETHIS_003E.UISFXOut("Explosion_03");
						}
						if (_003C141_003Ascope568_003E._003C568_003Ai_003E == 90)
						{
							_003C141_003A_003C_003ETHIS_003E.UISFXOut("Explosion_04");
						}
						if (_003C141_003Ascope568_003E._003C568_003Ai_003E == 120)
						{
							_003C141_003A_003C_003ETHIS_003E.UISFXOut("Explosion_01");
						}
						_0024current = new WaitForSeconds(0.01f);
						_0024PC = 5;
					}
					else
					{
						_003C141_003A_003C_003ETHIS_003E.UISFXOut("Explosion_04");
						_003C141_003A_003C_003ETHIS_003E.bForawrd = true;
						_003C141_003A_003C_003ETHIS_003E.UISFXOut("Explosion_03");
						_003C141_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C141_003Ascope563_003E._003C563_003An2_003E.position + Vector3.up;
						_003C141_003A_003C_003ETHIS_003E.kNewStartPosition = _003C141_003A_003C_003ETHIS_003E.kNewTargetPosition - Quaternion.Euler(0f, 180f, 0f) * Vector3.forward * 5f + Vector3.up * 8f;
						_0024current = new WaitForSeconds(2f);
						_0024PC = 6;
					}
					break;
					IL_032e:
					if (_003C141_003Ascope565_003E._003C565_003Ai_003E < 10)
					{
						_003C141_003A_003C_003ETHIS_003E.fFadeAlpha = 1f - (float)_003C141_003Ascope565_003E._003C565_003Ai_003E / 9f;
						_003C141_003A_003C_003ETHIS_003E.fScreenAlpha = (float)_003C141_003Ascope565_003E._003C565_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 2;
					}
					else
					{
						_003C141_003A_003C_003ETHIS_003E.bFadeIn = false;
						_0024current = new WaitForSeconds(1.5f);
						_0024PC = 3;
					}
					break;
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
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated141 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated689
		{
			internal cnPlayerCamera _003C570_003Acam_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated690
		{
			internal Transform _003C571_003Amob_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated691
		{
			internal int _003C572_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated692
		{
			internal int _003C573_003Ai_003E;
		}

		internal cntutorialscript _003C142_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated690 _003C142_003Ascope571_003E;

		internal _003C_003Ec__CompilerGenerated689 _003C142_003Ascope570_003E;

		internal _003C_003Ec__CompilerGenerated692 _003C142_003Ascope573_003E;

		internal _003C_003Ec__CompilerGenerated691 _003C142_003Ascope572_003E;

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

		public _003C_003Ec__CompilerGenerated141(int _0024PC, cntutorialscript parent)
		{
			this._0024PC = _0024PC;
			_003C142_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				cnPlayerCamera playerCamera;
				Vector3 kPos;
				switch (_0024PC)
				{
				case 0:
				{
					_003C142_003A_003C_003ETHIS_003E.PlayBGM("TechWing_sting", bLoop: false);
					_003C142_003A_003C_003ETHIS_003E.Push_HideHUD();
					_003C142_003A_003C_003ETHIS_003E.VoiceOff();
					SoundUtil.SetPlayer(null);
					bEventScene = true;
					Transform transform = _003C142_003A_003C_003ETHIS_003E.myuser.transform;
					Vector3 position = new Vector3(907f, 11f, 713f);
					transform.position = position;
					_ = 556;
					_003C142_003Ascope570_003E = new _003C_003Ec__CompilerGenerated689();
					_003C142_003Ascope570_003E._003C570_003Acam_003E = Camera.main.GetComponent(typeof(cnPlayerCamera)) as cnPlayerCamera;
					_003C142_003Ascope570_003E._003C570_003Acam_003E.HideOwnTarget();
					ref Vector3 kCTargetPosition = ref _003C142_003A_003C_003ETHIS_003E.kCTargetPosition;
					kCTargetPosition = new Vector3(907f, 12f, 710f);
					_003C142_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = _003C142_003A_003C_003ETHIS_003E.FromToCamera;
					_003C142_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C142_003A_003C_003ETHIS_003E.kCTargetPosition;
					_003C142_003A_003C_003ETHIS_003E.kNewStartPosition = _003C142_003A_003C_003ETHIS_003E.kNewTargetPosition - Quaternion.Euler(0f, 180f, 0f) * Vector3.forward * 2.5f;
					_003C142_003A_003C_003ETHIS_003E.TempPosition = _003C142_003A_003C_003ETHIS_003E.kNewStartPosition;
					_ = 557;
					_003C142_003Ascope571_003E = new _003C_003Ec__CompilerGenerated690();
					_003C142_003Ascope571_003E._003C571_003Amob_003E = _003C142_003A_003C_003ETHIS_003E.AddNpc(907f, 710f, 17f, 2677, 5000);
					_003C142_003A_003C_003ETHIS_003E.AngleNpc(183, 5000);
					_003C142_003A_003C_003ETHIS_003E.bForawrd = true;
					_003C142_003A_003C_003ETHIS_003E.CinematicScreenFalg = true;
					_ = 558;
					_003C142_003Ascope572_003E = new _003C_003Ec__CompilerGenerated691();
					_003C142_003Ascope572_003E._003C572_003Ai_003E = 0;
					goto IL_0239;
				}
				case 1:
					_003C142_003Ascope572_003E._003C572_003Ai_003E++;
					goto IL_0239;
				case 2:
					_003C142_003A_003C_003ETHIS_003E.AnimationNpcOnce("skill0", 5000);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 3;
					break;
				case 3:
					_003C142_003A_003C_003ETHIS_003E.AnimationNpcOnce("idle", 5000);
					_ = 559;
					_003C142_003Ascope573_003E = new _003C_003Ec__CompilerGenerated692();
					_003C142_003Ascope573_003E._003C573_003Ai_003E = 0;
					goto IL_036c;
				case 4:
					_003C142_003Ascope573_003E._003C573_003Ai_003E++;
					goto IL_036c;
				default:
					{
						return false;
					}
					IL_036c:
					if (_003C142_003Ascope573_003E._003C573_003Ai_003E < 10)
					{
						_003C142_003A_003C_003ETHIS_003E.fScreenAlpha = 1f - (float)_003C142_003Ascope573_003E._003C573_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 4;
						break;
					}
					_003C142_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = null;
					playerCamera = _003C142_003A_003C_003ETHIS_003E.PlayerCamera;
					kPos = new Vector3(907f, 10f, 699f);
					playerCamera.LookAtPosition(kPos);
					_003C142_003A_003C_003ETHIS_003E.CinematicScreenFalg = false;
					_003C142_003A_003C_003ETHIS_003E.Pop_ShowHUD();
					SoundUtil.SetPlayer(_003C142_003A_003C_003ETHIS_003E.myuser.transform);
					bEventScene = false;
					_003C142_003Ascope570_003E._003C570_003Acam_003E.ShowOwnTarget();
					_0024PC = -1;
					goto default;
					IL_0239:
					if (_003C142_003Ascope572_003E._003C572_003Ai_003E < 10)
					{
						_003C142_003A_003C_003ETHIS_003E.fScreenAlpha = (float)_003C142_003Ascope572_003E._003C572_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 1;
					}
					else
					{
						ref Vector3 kNewTargetPosition = ref _003C142_003A_003C_003ETHIS_003E.kNewTargetPosition;
						kNewTargetPosition = new Vector3(907f, 14f, 710f);
						_003C142_003A_003C_003ETHIS_003E.myuser.SendMessage("TutorialSceneAngle", _003C142_003Ascope571_003E._003C571_003Amob_003E.position);
						_0024current = new WaitForSeconds(2f);
						_0024PC = 2;
					}
					break;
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
			case 4:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated142 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated693
		{
			internal cnEvent _003C574_003Asendevent_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated694
		{
			internal Transform _003C575_003An2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated695
		{
			internal float _003C576_003Ay_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated696
		{
			internal int _003C577_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated697
		{
			internal Transform _003C578_003Ascamper_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated698
		{
			internal int _003C579_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated699
		{
			internal Vector3 _003C580_003AkLastPos_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated700
		{
			internal Vector3 _003C581_003AkTargetPos_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated701
		{
			internal Transform _003C582_003Abcup_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated702
		{
			internal Transform _003C583_003An5_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated703
		{
			internal Transform _003C584_003Ajack_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated704
		{
			internal GameObject _003C585_003ADexEffect_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated705
		{
			internal int _003C586_003Aicount_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated706
		{
			internal GameObject _003C587_003ADexEffect2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated707
		{
			internal Quaternion _003C588_003AqR_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated708
		{
			internal NanoContainer _003C589_003Ananocon_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated709
		{
			internal sNanoInfo _003C590_003AInfo_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated710
		{
			internal int _003C591_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated711
		{
			internal int _003C592_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated712
		{
			internal Vector3 _003C593_003AkDexPos_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated713
		{
			internal int _003C594_003Ai_003E;
		}

		internal cntutorialscript _003C143_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated700 _003C143_003Ascope581_003E;

		internal _003C_003Ec__CompilerGenerated699 _003C143_003Ascope580_003E;

		internal _003C_003Ec__CompilerGenerated710 _003C143_003Ascope591_003E;

		internal _003C_003Ec__CompilerGenerated697 _003C143_003Ascope578_003E;

		internal _003C_003Ec__CompilerGenerated703 _003C143_003Ascope584_003E;

		internal _003C_003Ec__CompilerGenerated707 _003C143_003Ascope588_003E;

		internal _003C_003Ec__CompilerGenerated713 _003C143_003Ascope594_003E;

		internal _003C_003Ec__CompilerGenerated698 _003C143_003Ascope579_003E;

		internal _003C_003Ec__CompilerGenerated695 _003C143_003Ascope576_003E;

		internal _003C_003Ec__CompilerGenerated701 _003C143_003Ascope582_003E;

		internal _003C_003Ec__CompilerGenerated704 _003C143_003Ascope585_003E;

		internal _003C_003Ec__CompilerGenerated711 _003C143_003Ascope592_003E;

		internal _003C_003Ec__CompilerGenerated694 _003C143_003Ascope575_003E;

		internal _003C_003Ec__CompilerGenerated708 _003C143_003Ascope589_003E;

		internal _003C_003Ec__CompilerGenerated709 _003C143_003Ascope590_003E;

		internal _003C_003Ec__CompilerGenerated696 _003C143_003Ascope577_003E;

		internal _003C_003Ec__CompilerGenerated702 _003C143_003Ascope583_003E;

		internal _003C_003Ec__CompilerGenerated706 _003C143_003Ascope587_003E;

		internal _003C_003Ec__CompilerGenerated705 _003C143_003Ascope586_003E;

		internal _003C_003Ec__CompilerGenerated712 _003C143_003Ascope593_003E;

		internal _003C_003Ec__CompilerGenerated693 _003C143_003Ascope574_003E;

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

		public _003C_003Ec__CompilerGenerated142(int _0024PC, cntutorialscript parent)
		{
			this._0024PC = _0024PC;
			_003C143_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				Transform transform;
				Vector3 position;
				Transform transform2;
				Vector3 position2;
				GameObject myuser;
				Vector3 vector;
				ref Vector3 reference = ref RefVazio<Vector3>.Valor;
				cntutorialscript cntutorialscript2;
				Vector3 kPos;
				cntutorialscript cntutorialscript3;
				Vector3 kPos2;
				cntutorialscript cntutorialscript4;
				Vector3 kPos3;
				cntutorialscript cntutorialscript5;
				Vector3 kPos4;
				ref Vector3 reference2 = ref RefVazio<Vector3>.Valor;
				ref Vector3 reference3 = ref RefVazio<Vector3>.Valor;
				_003C_003Ec__CompilerGenerated704 obj2;
				Vector3 position6;
				_003C_003Ec__CompilerGenerated706 obj3;
				Vector3 position7;
				switch (_0024PC)
				{
				case 0:
				{
					EffectController.PreloadEffect(767);
					_003C143_003A_003C_003ETHIS_003E.PlayAmbient("none");
					_003C143_003A_003C_003ETHIS_003E.PlayBGM("DexCarrier_sting", bLoop: false);
					_ = 560;
					_003C143_003Ascope574_003E = new _003C_003Ec__CompilerGenerated693();
					_003C143_003Ascope574_003E._003C574_003Asendevent_003E = new cnEvent(2, 15);
					_003C143_003Ascope574_003E._003C574_003Asendevent_003E[0] = eFadeType.In;
					cnEvent.SendEvent(_003C143_003Ascope574_003E._003C574_003Asendevent_003E);
					SoundUtil.SetPlayer(null);
					_003C143_003A_003C_003ETHIS_003E.Push_HideHUD();
					_003C143_003A_003C_003ETHIS_003E.VoiceOff();
					bEventScene = true;
					_003C143_003A_003C_003ETHIS_003E.userani.AvatarStandForce();
					EffectController.PreloadEffect(739);
					EffectController.PreloadEffect(741);
					_ = 561;
					_003C143_003Ascope575_003E = new _003C_003Ec__CompilerGenerated694();
					_003C143_003Ascope575_003E._003C575_003An2_003E = _003C143_003A_003C_003ETHIS_003E.GetNpc(5100);
					_003C143_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = _003C143_003A_003C_003ETHIS_003E.FromToCamera;
					_003C143_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C143_003Ascope575_003E._003C575_003An2_003E.position + Vector3.up;
					_003C143_003A_003C_003ETHIS_003E.kNewStartPosition = _003C143_003A_003C_003ETHIS_003E.kNewTargetPosition - Quaternion.Euler(0f, 180f, 0f) * Vector3.forward * 3f;
					_003C143_003A_003C_003ETHIS_003E.TempPosition = _003C143_003A_003C_003ETHIS_003E.kNewStartPosition;
					_003C143_003A_003C_003ETHIS_003E.kCTargetPosition = _003C143_003A_003C_003ETHIS_003E.kNewTargetPosition;
					_003C143_003A_003C_003ETHIS_003E.bForawrd = true;
					_ = 562;
					_003C143_003Ascope576_003E = new _003C_003Ec__CompilerGenerated695();
					_003C143_003Ascope576_003E._003C576_003Ay_003E = 11.119f;
					Transform transform3 = _003C143_003A_003C_003ETHIS_003E.myuser.transform;
					Vector3 position3 = new Vector3(907f, _003C143_003Ascope576_003E._003C576_003Ay_003E, 687f);
					transform3.position = position3;
					_003C143_003Ascope575_003E._003C575_003An2_003E.SendMessage("SetAngle", _003C143_003A_003C_003ETHIS_003E.myuser.transform);
					_003C143_003A_003C_003ETHIS_003E.myuser.SendMessage("TutorialSceneAngle", _003C143_003Ascope575_003E._003C575_003An2_003E.position);
					_003C143_003A_003C_003ETHIS_003E.CinematicScreenFalg = true;
					_ = 563;
					_003C143_003Ascope577_003E = new _003C_003Ec__CompilerGenerated696();
					_003C143_003Ascope577_003E._003C577_003Ai_003E = 0;
					goto IL_02d5;
				}
				case 1:
					_003C143_003Ascope577_003E._003C577_003Ai_003E++;
					goto IL_02d5;
				case 2:
					_003C143_003A_003C_003ETHIS_003E.AnimationNpc("admiration", 5100);
					_003C143_003A_003C_003ETHIS_003E.VoiceOut("NumTwo_Tut06", TextManager.GetSceneText(2, 85), 11f);
					_0024current = new WaitForSeconds(4f);
					_0024PC = 3;
					break;
				case 3:
					_003C143_003A_003C_003ETHIS_003E.AnimationNpc("talk", 5100);
					_0024current = new WaitForSeconds(7f);
					_0024PC = 4;
					break;
				case 4:
					_003C143_003A_003C_003ETHIS_003E.kNewStartPosition = _003C143_003A_003C_003ETHIS_003E.kNewTargetPosition - Quaternion.Euler(0f, 180f, 0f) * Vector3.forward * 5f;
					_003C143_003A_003C_003ETHIS_003E.MoveNpc(_003C143_003Ascope578_003E._003C578_003Ascamper_003E.position, 200, 5100);
					_003C143_003A_003C_003ETHIS_003E.AnimationNpc("run", 5100);
					_003C143_003A_003C_003ETHIS_003E.userani.AvatarEmote("run");
					_003C143_003A_003C_003ETHIS_003E.bFadeIn = true;
					_ = 565;
					_003C143_003Ascope579_003E = new _003C_003Ec__CompilerGenerated698();
					_003C143_003Ascope579_003E._003C579_003Ai_003E = 0;
					goto IL_0561;
				case 5:
					_003C143_003Ascope579_003E._003C579_003Ai_003E++;
					goto IL_0561;
				case 6:
				{
					if (_003C143_003Ascope587_003E._003C587_003ADexEffect2_003E == null)
					{
						_003C143_003Ascope586_003E._003C586_003Aicount_003E++;
						if (_003C143_003Ascope586_003E._003C586_003Aicount_003E <= 10)
						{
							_003C_003Ec__CompilerGenerated706 obj = _003C143_003Ascope587_003E;
							Vector3 position4 = new Vector3(987.1f, 111.3f, 546.8f);
							obj._003C587_003ADexEffect2_003E = EffectController.InstantiateEffect(741, position4, Quaternion.identity);
							_0024current = new WaitForSeconds(0.1f);
							_0024PC = 6;
							break;
						}
					}
					_003C143_003Ascope578_003E._003C578_003Ascamper_003E.LookAt(_003C143_003Ascope581_003E._003C581_003AkTargetPos_003E);
					_ = 574;
					_003C143_003Ascope588_003E = new _003C_003Ec__CompilerGenerated707();
					_003C143_003Ascope588_003E._003C588_003AqR_003E = _003C143_003Ascope578_003E._003C578_003Ascamper_003E.rotation;
					_003C143_003Ascope588_003E._003C588_003AqR_003E = Quaternion.Euler(-10f, _003C143_003Ascope588_003E._003C588_003AqR_003E.eulerAngles.y, 0f);
					_003C143_003Ascope578_003E._003C578_003Ascamper_003E.rotation = Quaternion.Euler(-30f, _003C143_003Ascope588_003E._003C588_003AqR_003E.eulerAngles.y, 0f);
					_003C143_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C143_003Ascope578_003E._003C578_003Ascamper_003E.position;
					_003C143_003A_003C_003ETHIS_003E.kNewStartPosition = _003C143_003Ascope578_003E._003C578_003Ascamper_003E.position + Quaternion.Euler(-30f, _003C143_003Ascope588_003E._003C588_003AqR_003E.eulerAngles.y, 0f) * Vector3.forward * 50f;
					_003C143_003A_003C_003ETHIS_003E.TempPosition = _003C143_003A_003C_003ETHIS_003E.kNewStartPosition;
					_003C143_003A_003C_003ETHIS_003E.kCTargetPosition = _003C143_003A_003C_003ETHIS_003E.kNewTargetPosition;
					_ = 575;
					_003C143_003Ascope589_003E = new _003C_003Ec__CompilerGenerated708();
					_003C143_003Ascope589_003E._003C589_003Ananocon_003E = _003C143_003A_003C_003ETHIS_003E.myuser.GetComponent(typeof(NanoContainer)) as NanoContainer;
					if ((bool)_003C143_003Ascope589_003E._003C589_003Ananocon_003E)
					{
						_ = 576;
						_003C143_003Ascope590_003E = new _003C_003Ec__CompilerGenerated709();
						_003C143_003Ascope590_003E._003C590_003AInfo_003E = default;
						_003C143_003Ascope590_003E._003C590_003AInfo_003E.iNanoID = -1;
						_003C143_003Ascope589_003E._003C589_003Ananocon_003E.AddNano(_003C143_003Ascope590_003E._003C590_003AInfo_003E);
					}
					_003C143_003A_003C_003ETHIS_003E.AnimationNpc("fly", 5101);
					cntutorialscript cntutorialscript6 = _003C143_003A_003C_003ETHIS_003E;
					Vector3 kPos5 = new Vector3(907f, 11f, 699f);
					cntutorialscript6.AddEffect(kPos5, 767, 1f);
					cntutorialscript cntutorialscript7 = _003C143_003A_003C_003ETHIS_003E;
					Vector3 kPos6 = new Vector3(904f, 10f, 722f);
					cntutorialscript7.AddEffect(kPos6, 767, 1f);
					cntutorialscript cntutorialscript8 = _003C143_003A_003C_003ETHIS_003E;
					Vector3 kPos7 = new Vector3(904f, -8f, 699f);
					cntutorialscript8.AddEffect(kPos7, 767, 1f);
					cntutorialscript cntutorialscript9 = _003C143_003A_003C_003ETHIS_003E;
					Vector3 kPos8 = new Vector3(884f, -33f, 701f);
					cntutorialscript9.AddEffect(kPos8, 767, 1f);
					_003C143_003A_003C_003ETHIS_003E.UISFXOut("Explosion_01");
					_0024current = new WaitForSeconds(0.2f);
					_0024PC = 7;
					break;
				}
				case 7:
					_003C143_003A_003C_003ETHIS_003E.UISFXOut("Explosion_02");
					_003C143_003A_003C_003ETHIS_003E.bFadeIn = false;
					_003C143_003A_003C_003ETHIS_003E.UISFXOut("SCAMPER_Jet");
					_ = 577;
					_003C143_003Ascope591_003E = new _003C_003Ec__CompilerGenerated710();
					_003C143_003Ascope591_003E._003C591_003Ai_003E = 0;
					goto IL_0d25;
				case 8:
					_003C143_003Ascope591_003E._003C591_003Ai_003E++;
					goto IL_0d25;
				case 9:
					_003C143_003Ascope592_003E._003C592_003Ai_003E++;
					goto IL_0e93;
				case 10:
					_003C143_003A_003C_003ETHIS_003E.bFadeIn = false;
					_003C143_003A_003C_003ETHIS_003E.AnimationNpc("worry", 6000);
					_003C143_003A_003C_003ETHIS_003E.AnimationNpc("worry", 6001);
					_003C143_003A_003C_003ETHIS_003E.AnimationNpc("worry", 6002);
					_003C143_003A_003C_003ETHIS_003E.AnimationNpc("worry", 6003);
					_003C143_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C143_003Ascope583_003E._003C583_003An5_003E.transform.position + Vector3.up * 1.2f;
					_003C143_003A_003C_003ETHIS_003E.kNewStartPosition = _003C143_003A_003C_003ETHIS_003E.kNewTargetPosition + Quaternion.Euler(0f, 310f, 0f) * Vector3.forward * 3f;
					_0024current = new WaitForSeconds(1f);
					_0024PC = 11;
					break;
				case 11:
				case 12:
					if (_003C143_003Ascope585_003E._003C585_003ADexEffect_003E == null)
					{
						_003C143_003Ascope586_003E._003C586_003Aicount_003E++;
						if (_003C143_003Ascope586_003E._003C586_003Aicount_003E <= 10)
						{
							_003C143_003Ascope585_003E._003C585_003ADexEffect_003E = EffectController.InstantiateEffect(739, _003C143_003Ascope593_003E._003C593_003AkDexPos_003E, Quaternion.identity);
							_0024current = new WaitForSeconds(0.1f);
							_0024PC = 12;
							break;
						}
					}
					_003C143_003A_003C_003ETHIS_003E.LoopSnd_1 = _003C143_003A_003C_003ETHIS_003E.LoopSound("DexterHologram_LOOP");
					if (localized.local == eLocal.US)
					{
						_003C143_003A_003C_003ETHIS_003E.VoiceOut("Dexter_Tut12", "DEXTER: Despite our best efforts, Tech Square has been lost. But this war is not over yet. Not by a long shot. Our time-traveling friend here is just the hero we need. Between Mandark and Numbuh Two, I am sure you will be able to rebuild my time capsule. Don't worry about me. I will be fine. Get back to Sector V and to safety. Dexter, out.", 24f);
					}
					else
					{
						_003C143_003A_003C_003ETHIS_003E.VoiceOut("Dexter_Tut12", TextManager.GetSceneText(2, 86), 24f);
					}
					_0024current = new WaitForSeconds(3f);
					_0024PC = 13;
					break;
				case 13:
					_003C143_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C143_003Ascope582_003E._003C582_003Abcup_003E.transform.position + Vector3.up * 1.2f;
					_003C143_003A_003C_003ETHIS_003E.kNewStartPosition = _003C143_003A_003C_003ETHIS_003E.kNewTargetPosition + _003C143_003Ascope582_003E._003C582_003Abcup_003E.transform.rotation * Vector3.forward * 3f;
					_0024current = new WaitForSeconds(3f);
					_0024PC = 14;
					break;
				case 14:
					_003C143_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C143_003Ascope584_003E._003C584_003Ajack_003E.transform.position + Vector3.up * 1.2f;
					_003C143_003A_003C_003ETHIS_003E.kNewStartPosition = _003C143_003A_003C_003ETHIS_003E.kNewTargetPosition + _003C143_003Ascope584_003E._003C584_003Ajack_003E.transform.rotation * Vector3.forward * 3f;
					_0024current = new WaitForSeconds(3f);
					_0024PC = 15;
					break;
				case 15:
					_003C143_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C143_003A_003C_003ETHIS_003E.myuser.transform.position + Vector3.up * 1.2f;
					_003C143_003A_003C_003ETHIS_003E.kNewStartPosition = _003C143_003A_003C_003ETHIS_003E.kNewTargetPosition + _003C143_003A_003C_003ETHIS_003E.myuser.transform.rotation * Vector3.forward * 3f;
					_0024current = new WaitForSeconds(2f);
					_0024PC = 16;
					break;
				case 16:
					_003C143_003A_003C_003ETHIS_003E.kNewStartPosition = _003C143_003A_003C_003ETHIS_003E.kNewTargetPosition + _003C143_003A_003C_003ETHIS_003E.myuser.transform.rotation * Vector3.forward * 2f;
					_0024current = new WaitForSeconds(5f);
					_0024PC = 17;
					break;
				case 17:
					_0024current = new WaitForSeconds(8f);
					_0024PC = 18;
					break;
				case 18:
					_003C143_003Ascope586_003E._003C586_003Aicount_003E = 0;
					UnityEngine.Object.Destroy(_003C143_003Ascope585_003E._003C585_003ADexEffect_003E);
					if ((bool)_003C143_003A_003C_003ETHIS_003E.LoopSnd_1)
					{
						UnityEngine.Object.Destroy(_003C143_003A_003C_003ETHIS_003E.LoopSnd_1);
					}
					_003C143_003A_003C_003ETHIS_003E.UISFXOut("HologramOff");
					_0024current = new WaitForSeconds(0.5f);
					_0024PC = 19;
					break;
				case 19:
					_003C143_003A_003C_003ETHIS_003E.AnimationNpc("admiration", 6003);
					_003C143_003A_003C_003ETHIS_003E.VoiceOut("NumTwo_Tut07", TextManager.GetSceneText(2, 87), 4f);
					_003C143_003Ascope575_003E._003C575_003An2_003E.SendMessage("SetAngle", _003C143_003A_003C_003ETHIS_003E.myuser.transform);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 20;
					break;
				case 20:
					_003C143_003A_003C_003ETHIS_003E.kNewStartPosition = _003C143_003A_003C_003ETHIS_003E.kNewTargetPosition + _003C143_003A_003C_003ETHIS_003E.myuser.transform.rotation * Vector3.forward * 2f;
					_0024current = new WaitForSeconds(3f);
					_0024PC = 21;
					break;
				case 21:
					_003C143_003A_003C_003ETHIS_003E.bFadeIn = true;
					_ = 580;
					_003C143_003Ascope594_003E = new _003C_003Ec__CompilerGenerated713();
					_003C143_003Ascope594_003E._003C594_003Ai_003E = 0;
					goto IL_180c;
				case 22:
					_003C143_003Ascope594_003E._003C594_003Ai_003E++;
					goto IL_180c;
				default:
					{
						return false;
					}
					IL_180c:
					if (_003C143_003Ascope594_003E._003C594_003Ai_003E < 10)
					{
						_003C143_003A_003C_003ETHIS_003E.fFadeAlpha = (float)_003C143_003Ascope594_003E._003C594_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 22;
						break;
					}
					_003C143_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = null;
					_003C143_003A_003C_003ETHIS_003E.CinematicScreenFalg = false;
					_003C143_003A_003C_003ETHIS_003E.Pop_ShowHUD();
					_003C143_003A_003C_003ETHIS_003E.ClearEffect();
					UnityEngine.Object.Destroy(_003C143_003Ascope587_003E._003C587_003ADexEffect2_003E);
					SoundUtil.SetPlayer(_003C143_003A_003C_003ETHIS_003E.myuser.transform);
					bEventScene = false;
					_0024PC = -1;
					goto default;
					IL_0e93:
					if (_003C143_003Ascope592_003E._003C592_003Ai_003E < 100)
					{
						_003C143_003Ascope578_003E._003C578_003Ascamper_003E.position = Vector3.Lerp(_003C143_003Ascope580_003E._003C580_003AkLastPos_003E, _003C143_003Ascope581_003E._003C581_003AkTargetPos_003E, (float)(_003C143_003Ascope592_003E._003C592_003Ai_003E + 300) / 500f);
						_0024current = new WaitForSeconds(0.01f);
						_0024PC = 9;
						break;
					}
					_003C143_003A_003C_003ETHIS_003E.bFadeIn = true;
					_003C143_003A_003C_003ETHIS_003E.fFadeAlpha = 1f;
					_003C143_003A_003C_003ETHIS_003E.fDelta = 1f;
					transform = _003C143_003Ascope578_003E._003C578_003Ascamper_003E;
					position = new Vector3(993.2f, 111.4f, 548.4f);
					transform.position = position;
					_003C143_003Ascope578_003E._003C578_003Ascamper_003E.rotation = Quaternion.Euler(0f, 180f, 0f);
					_003C143_003Ascope578_003E._003C578_003Ascamper_003E.SendMessage("ForceAnimation", "open");
					transform2 = _003C143_003A_003C_003ETHIS_003E.myuser.transform;
					position2 = new Vector3(987.9f, 111.2f, 547.3f);
					transform2.position = position2;
					myuser = _003C143_003A_003C_003ETHIS_003E.myuser;
					vector = new Vector3(987.1f, 111.3f, 546.8f);
					myuser.SendMessage("TutorialSceneAngle", vector);
					_003C143_003A_003C_003ETHIS_003E.PlayerCamera.pCustomControll = _003C143_003A_003C_003ETHIS_003E.FromToCamera;
					_003C143_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C143_003A_003C_003ETHIS_003E.myuser.transform.position + Vector3.up;
					_003C143_003A_003C_003ETHIS_003E.kCTargetPosition = _003C143_003A_003C_003ETHIS_003E.kNewTargetPosition;
					_003C143_003A_003C_003ETHIS_003E.kNewStartPosition = _003C143_003A_003C_003ETHIS_003E.kNewTargetPosition - Quaternion.Euler(10f, 122f, 0f) * Vector3.forward * 8f;
					_003C143_003A_003C_003ETHIS_003E.TempPosition = _003C143_003A_003C_003ETHIS_003E.kNewStartPosition;
					_003C143_003A_003C_003ETHIS_003E.kNewStartPosition = _003C143_003A_003C_003ETHIS_003E.kNewTargetPosition - Quaternion.Euler(10f, 122f, 0f) * Vector3.forward * 5f;
					_ = 579;
					_003C143_003Ascope593_003E = new _003C_003Ec__CompilerGenerated712();
					reference = ref _003C143_003Ascope593_003E._003C593_003AkDexPos_003E;
					reference = new Vector3(987.1f, 111.3f, 546.8f);
					cntutorialscript2 = _003C143_003A_003C_003ETHIS_003E;
					kPos = new Vector3(987.5f, 111.2f, 545.5f);
					cntutorialscript2.WarpNpc(kPos, 6001);
					_003C143_003Ascope583_003E._003C583_003An5_003E.SendMessage("SetAngle", _003C143_003Ascope593_003E._003C593_003AkDexPos_003E);
					cntutorialscript3 = _003C143_003A_003C_003ETHIS_003E;
					kPos2 = new Vector3(988f, 111.2f, 546f);
					cntutorialscript3.WarpNpc(kPos2, 6000);
					_003C143_003Ascope582_003E._003C582_003Abcup_003E.SendMessage("SetAngle", _003C143_003Ascope593_003E._003C593_003AkDexPos_003E);
					cntutorialscript4 = _003C143_003A_003C_003ETHIS_003E;
					kPos3 = new Vector3(988.2f, 111.2f, 546.6f);
					cntutorialscript4.WarpNpc(kPos3, 6002);
					_003C143_003Ascope584_003E._003C584_003Ajack_003E.SendMessage("SetAngle", _003C143_003Ascope593_003E._003C593_003AkDexPos_003E);
					cntutorialscript5 = _003C143_003A_003C_003ETHIS_003E;
					kPos4 = new Vector3(987.5f, 111.2f, 547.9f);
					cntutorialscript5.WarpNpc(kPos4, 6003);
					_003C143_003Ascope575_003E._003C575_003An2_003E.SendMessage("SetAngle", _003C143_003Ascope593_003E._003C593_003AkDexPos_003E);
					_0024current = new WaitForSeconds(0.2f);
					_0024PC = 10;
					break;
					IL_02d5:
					if (_003C143_003Ascope577_003E._003C577_003Ai_003E < 10)
					{
						_003C143_003A_003C_003ETHIS_003E.fScreenAlpha = (float)_003C143_003Ascope577_003E._003C577_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 1;
						break;
					}
					_ = 564;
					_003C143_003Ascope578_003E = new _003C_003Ec__CompilerGenerated697();
					_003C143_003Ascope578_003E._003C578_003Ascamper_003E = _003C143_003A_003C_003ETHIS_003E.GetNpc(5101);
					_003C143_003Ascope578_003E._003C578_003Ascamper_003E.SendMessage("SetForceUpdate", true);
					_003C143_003A_003C_003ETHIS_003E.kNewStartPosition = _003C143_003A_003C_003ETHIS_003E.kNewTargetPosition - Quaternion.Euler(0f, 120f, 0f) * Vector3.forward * 5f;
					_0024current = new WaitForSeconds(1f);
					_0024PC = 2;
					break;
					IL_0561:
					if (_003C143_003Ascope579_003E._003C579_003Ai_003E < 25)
					{
						_003C143_003A_003C_003ETHIS_003E.fFadeAlpha = (float)_003C143_003Ascope579_003E._003C579_003Ai_003E / 26f;
						Transform transform4 = _003C143_003A_003C_003ETHIS_003E.myuser.transform;
						Vector3 position5 = new Vector3(907f, _003C143_003Ascope576_003E._003C576_003Ay_003E, 686f - (float)_003C143_003Ascope579_003E._003C579_003Ai_003E * 0.02f);
						transform4.position = position5;
						_0024current = new WaitForSeconds(0.01f);
						_0024PC = 5;
						break;
					}
					_003C143_003A_003C_003ETHIS_003E.myuser.transform.position = _003C143_003A_003C_003ETHIS_003E.StartPos;
					_003C143_003A_003C_003ETHIS_003E.DeleteNpc(5100);
					_003C143_003A_003C_003ETHIS_003E.DeleteNpc(5000);
					_ = 566;
					_003C143_003Ascope580_003E = new _003C_003Ec__CompilerGenerated699();
					reference2 = ref _003C143_003Ascope580_003E._003C580_003AkLastPos_003E;
					reference2 = new Vector3(928f, 40f, 682f);
					_ = 567;
					_003C143_003Ascope581_003E = new _003C_003Ec__CompilerGenerated700();
					reference3 = ref _003C143_003Ascope581_003E._003C581_003AkTargetPos_003E;
					reference3 = new Vector3(994f, 100f, 554f);
					_003C143_003Ascope578_003E._003C578_003Ascamper_003E.position = _003C143_003Ascope580_003E._003C580_003AkLastPos_003E;
					_003C143_003Ascope578_003E._003C578_003Ascamper_003E.rotation = Quaternion.Euler(0f, 180f, 0f);
					_ = 568;
					_003C143_003Ascope582_003E = new _003C_003Ec__CompilerGenerated701();
					_003C143_003Ascope582_003E._003C582_003Abcup_003E = _003C143_003A_003C_003ETHIS_003E.AddNpc(990f, 548f, 111f, 2665, 6000);
					_003C143_003A_003C_003ETHIS_003E.AngleNpc(53, 6000);
					_ = 569;
					_003C143_003Ascope583_003E = new _003C_003Ec__CompilerGenerated702();
					_003C143_003Ascope583_003E._003C583_003An5_003E = _003C143_003A_003C_003ETHIS_003E.AddNpc(986f, 544f, 111f, 2669, 6001);
					_003C143_003A_003C_003ETHIS_003E.AngleNpc(231, 6001);
					_ = 570;
					_003C143_003Ascope584_003E = new _003C_003Ec__CompilerGenerated703();
					_003C143_003Ascope584_003E._003C584_003Ajack_003E = _003C143_003A_003C_003ETHIS_003E.AddNpc(990f, 544f, 111f, 2666, 6002);
					_003C143_003A_003C_003ETHIS_003E.AngleNpc(184, 6002);
					_003C143_003Ascope575_003E._003C575_003An2_003E = _003C143_003A_003C_003ETHIS_003E.AddNpc(986f, 548f, 111f, 2903, 6003);
					_003C143_003A_003C_003ETHIS_003E.AngleNpc(331, 6003);
					_003C143_003A_003C_003ETHIS_003E.userani.AvatarStandForce();
					_ = 571;
					_003C143_003Ascope585_003E = new _003C_003Ec__CompilerGenerated704();
					obj2 = _003C143_003Ascope585_003E;
					position6 = new Vector3(987.1f, 111.3f, 546.8f);
					obj2._003C585_003ADexEffect_003E = EffectController.InstantiateEffect(739, position6, Quaternion.identity);
					_ = 572;
					_003C143_003Ascope586_003E = new _003C_003Ec__CompilerGenerated705();
					_003C143_003Ascope586_003E._003C586_003Aicount_003E = 0;
					_003C143_003Ascope586_003E._003C586_003Aicount_003E = 0;
					_ = 573;
					_003C143_003Ascope587_003E = new _003C_003Ec__CompilerGenerated706();
					obj3 = _003C143_003Ascope587_003E;
					position7 = new Vector3(987.1f, 111.3f, 546.8f);
					obj3._003C587_003ADexEffect2_003E = EffectController.InstantiateEffect(741, position7, Quaternion.identity);
					goto case 6;
					IL_0d25:
					if (_003C143_003Ascope591_003E._003C591_003Ai_003E < 100)
					{
						_003C143_003Ascope578_003E._003C578_003Ascamper_003E.position = Vector3.Lerp(_003C143_003Ascope580_003E._003C580_003AkLastPos_003E, _003C143_003Ascope581_003E._003C581_003AkTargetPos_003E, (float)_003C143_003Ascope591_003E._003C591_003Ai_003E / 500f);
						if (_003C143_003Ascope591_003E._003C591_003Ai_003E == 30)
						{
							_003C143_003A_003C_003ETHIS_003E.UISFXOut("Explosion_03");
						}
						if (_003C143_003Ascope591_003E._003C591_003Ai_003E == 50)
						{
							_003C143_003A_003C_003ETHIS_003E.UISFXOut("Explosion_04");
						}
						if (_003C143_003Ascope591_003E._003C591_003Ai_003E == 70)
						{
							_003C143_003A_003C_003ETHIS_003E.UISFXOut("Explosion_01");
						}
						if (_003C143_003Ascope591_003E._003C591_003Ai_003E == 90)
						{
							_003C143_003A_003C_003ETHIS_003E.UISFXOut("Explosion_02");
						}
						_0024current = new WaitForSeconds(0.01f);
						_0024PC = 8;
						break;
					}
					_003C143_003A_003C_003ETHIS_003E.UISFXOut("Explosion_03");
					_003C143_003A_003C_003ETHIS_003E.bFadeIn = false;
					_003C143_003A_003C_003ETHIS_003E.kNewTargetPosition = _003C143_003Ascope580_003E._003C580_003AkLastPos_003E * 0.2f + _003C143_003Ascope581_003E._003C581_003AkTargetPos_003E * 0.8f;
					_003C143_003A_003C_003ETHIS_003E.kNewStartPosition = _003C143_003A_003C_003ETHIS_003E.kNewTargetPosition - Quaternion.Euler(0f, 120f, 0f) * Vector3.forward * 40f;
					_003C143_003A_003C_003ETHIS_003E.TempPosition = _003C143_003A_003C_003ETHIS_003E.kNewStartPosition;
					_003C143_003A_003C_003ETHIS_003E.kCTargetPosition = _003C143_003A_003C_003ETHIS_003E.kNewTargetPosition;
					_ = 578;
					_003C143_003Ascope592_003E = new _003C_003Ec__CompilerGenerated711();
					_003C143_003Ascope592_003E._003C592_003Ai_003E = 0;
					goto IL_0e93;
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
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated143 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal cntutorialscript _003C144_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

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

		public _003C_003Ec__CompilerGenerated143(int _0024PC, cntutorialscript parent)
		{
			this._0024PC = _0024PC;
			_003C144_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C144_003A_003C_003ETHIS_003E.VoiceOut("Computress_Tut60", TextManager.GetSceneText(2, 88), 8f);
					_003C144_003A_003C_003ETHIS_003E.ShowPic(80, Screen.height - 150 - 200, "tut_rmouse");
					_0024current = new WaitForSeconds(8f);
					_0024PC = 1;
					break;
				case 1:
				case 2:
					_003C144_003A_003C_003ETHIS_003E.VoiceOut("Computress_Tut61", TextManager.GetSceneText(2, 89), 10f);
					_003C144_003A_003C_003ETHIS_003E.SubText(TextManager.GetStr("Stun the monster."));
					_0024current = new WaitForSeconds(25f);
					_0024PC = 2;
					break;
				default:
					return false;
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
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	private delegate void ScriptFunc();

	public static cntutorialscript ms_Script;

	private Vector3 StartPos;

	private int iStartAngle;

	private Rect ScreenRect;

	private readonly bool bMovieTutorial;

	public GUISkin pTextSkin;

	public Texture pBlackTex;

	private bool bOldEventScene;

	private eSceneNumber CurSceneNumber;

	public static bool[] bInputLock = new bool[19];

	public static bool[] bInputLockTemp = new bool[19];

	public static bool bTutorial = false;

	private static bool bBackground = false;

	private static bool bEventScene = false;

	public static bool bWayPointEvent = false;

	public static bool bMyPointEvent = false;

	public static bool bDontKill = false;

	private bool bTimer;

	private float fStartTime;

	private int iTimerFlag;

	private bool bDelay;

	private bool bCancleKey;

	private float fDelayTimer;

	private string VOSubTitle;

	private float VOSubTitleStartTime;

	private float SubTitleMaxTime;

	private string VOName;

	private string VODialog;

	private Transform CameraTarget;

	private float fCameraDist;

	private Vector3 kCTargetPosition;

	private Quaternion kCTargetRotation;

	private ArrayList TextureList;

	private ArrayList StringList;

	private string SubTitle;

	private float fSubTitleAlpha;

	private int iMobAttack;

	private int[] pFlag;

	private int[] pEventFlag;

	private cnPlayerCamera PlayerCamera;

	private GameObject pSoundObject;

	private ArrayList arrEffect;

	private GameObject myuser;

	private Vector3 kPosition;

	private Quaternion kRotation;

	private CnGuiChat pGUIChat;

	private cnGUINanocom pGUINanocom;

	private cnNanoWheel pNanoWheel;

	private CnGuiMonster_info pMobInfo;

	private CnGuiCharacter_info pCharInfo;

	private CnGuiNano_info pNanoInfo;

	private cnMissionJournal journal;

	private Texture[] PanTexture;

	private AudioSource AmbientAudio;

	private AudioSource MusicAudio;

	private ScriptFunc scriptmain;

	private ScriptFunc[] arrayFunc;

	public bool bPlayMovie;

	private cnMoviePlayer Player;

	private cnAvatarAnimation userani;

	private long iUniqueID;

	private bool bInit;

	private float cameraCull;

	private cnMainGame maingame;

	private GameObject pNewNano;

	private Transform Dome;

	private bool bCharInfo;

	private bool bMobInfo;

	private bool bNanoWheel;

	private bool bNanoCom;

	private bool bChat;

	private bool bNanoInfo;

	private bool CinematicScreenFalg;

	private bool bFadeIn;

	private float fFadeAlpha;

	private float fScreenAlpha;

	private GameObject LoopSnd_1;

	private GameObject LoopSnd_2;

	private bool bForawrd;

	private Vector3 TempPosition;

	private Vector3 kNewStartPosition;

	private Vector3 kNewTargetPosition;

	private float fDelta;

	private Vector3 kViewTarget;

	private bool bPanScene;

	private float fPanStartTime;

	public cntutorialscript()
	{
		ref Vector3 startPos = ref StartPos;
		startPos = new Vector3(547f, -105.4f, 655f);
		StartPos = StartPos;
		iStartAngle = 270;
		ref Rect screenRect = ref ScreenRect;
		screenRect = new Rect(0f, 0f, 100f, 100f);
		ScreenRect = ScreenRect;
		TextureList = new ArrayList();
		StringList = new ArrayList();
		SubTitle = "";
		iMobAttack = 50;
		pFlag = new int[1024];
		pEventFlag = new int[34];
		arrEffect = new ArrayList();
		PanTexture = new Texture[8];
		arrayFunc = new ScriptFunc[6];
		fDelta = 1f;
	}

	public static bool IsLock(eLock elock)
	{
		return (bInputLock[(int)elock] || bBackground) && bTutorial;
	}

	public static bool IsEvent()
	{
		if (bTutorial && bEventScene)
		{
			return true;
		}
		return false;
	}

	public static bool IsSceneEvent()
	{
		if (bTutorial && bEventScene && ms_Script.CurSceneNumber != eSceneNumber.None)
		{
			return true;
		}
		return false;
	}

	public static void FilterInput(ref Vector3 KeyMove)
	{
		if (!bTutorial)
		{
			return;
		}
		if (bBackground)
		{
			KeyMove = Vector3.zero;
			return;
		}
		if (bInputLock[0] && KeyMove.z > 0f)
		{
			KeyMove.z = 0f;
		}
		if (bInputLock[1] && KeyMove.z < 0f)
		{
			KeyMove.z = 0f;
		}
		if (bInputLock[2])
		{
			KeyMove.x = 0f;
		}
	}

	public static void PushInputFilter()
	{
		for (int i = 0; i < 19; i++)
		{
			bInputLockTemp[i] = bInputLock[i];
		}
	}

	public static void PopInputFilter()
	{
		for (int i = 0; i < 19; i++)
		{
			bInputLock[i] = bInputLockTemp[i];
		}
	}

	private void Start()
	{
		pGUIChat = UnityEngine.Object.FindObjectOfType(typeof(CnGuiChat)) as CnGuiChat;
		pGUINanocom = UnityEngine.Object.FindObjectOfType(typeof(cnGUINanocom)) as cnGUINanocom;
		pNanoWheel = UnityEngine.Object.FindObjectOfType(typeof(cnNanoWheel)) as cnNanoWheel;
		pMobInfo = UnityEngine.Object.FindObjectOfType(typeof(CnGuiMonster_info)) as CnGuiMonster_info;
		pCharInfo = UnityEngine.Object.FindObjectOfType(typeof(CnGuiCharacter_info)) as CnGuiCharacter_info;
		pNanoInfo = UnityEngine.Object.FindObjectOfType(typeof(CnGuiNano_info)) as CnGuiNano_info;
		journal = UnityEngine.Object.FindObjectOfType(typeof(cnMissionJournal)) as cnMissionJournal;
		PlayerCamera = Camera.main.GetComponent(typeof(cnPlayerCamera)) as cnPlayerCamera;
	}

	private void PlayBGM(string name, bool bLoop)
	{
		StartCoroutine(FadeInNewAudio(MusicAudio, name, bLoop));
	}

	private void PlayAmbient(string name)
	{
		StartCoroutine(FadeInNewAudio(AmbientAudio, name, bLoop: true));
	}

	private IEnumerator FadeInNewAudio(AudioSource audioSource, string songName, bool bLoop)
	{
		_ = 431;
		_003C_003Ec__CompilerGenerated123 obj = new _003C_003Ec__CompilerGenerated123(0, this);
		obj._003C124_003AbLoop_003E = bLoop;
		obj._003C124_003AaudioSource_003E = audioSource;
		obj._003C124_003AsongName_003E = songName;
		return obj;
	}

	private void Awake()
	{
		ms_Script = this;
		arrayFunc[0] = Chapter_02;
		arrayFunc[1] = Chapter_03;
		arrayFunc[2] = Chapter_04;
		arrayFunc[3] = Chapter_05;
		arrayFunc[4] = Chapter_06;
		arrayFunc[5] = Chapter_07;
		scriptmain = arrayFunc[0];
		pSoundObject = new GameObject();
		pSoundObject.AddComponent<AudioSource>();
		pSoundObject.transform.parent = Camera.main.transform;
	}

	private void Update()
	{
		if ((bool)pSoundObject && (bool)pSoundObject.GetComponent<AudioSource>() && (bool)pSoundObject.GetComponent<AudioSource>().clip && !pSoundObject.GetComponent<AudioSource>().isPlaying)
		{
			pSoundObject.GetComponent<AudioSource>().clip = null;
			SoundUtil.DecSndCount(pSoundObject);
		}
		enabled = bTutorial;
		if (!bTutorial || !bInit)
		{
			return;
		}
		if (bPlayMovie)
		{
			if (Input.anyKeyDown)
			{
				bPlayMovie = false;
				UnityEngine.Object.Destroy(Player.gameObject);
				ExitTutorial();
			}
			if (Player.IsDone())
			{
				bPlayMovie = false;
				UnityEngine.Object.Destroy(Player.gameObject);
				ExitTutorial();
			}
			return;
		}
		if (bMovieTutorial)
		{
			if (Player == null || !bPlayMovie)
			{
				ExitTutorial();
			}
			return;
		}
		if (myuser == null)
		{
			myuser = GameObject.FindGameObjectWithTag("Player");
		}
		if (Time.time - VOSubTitleStartTime > SubTitleMaxTime)
		{
			VOSubtitleOff();
		}
		if (bDelay || cnSystemMessageManager.IsSysPopUp() || !DongLoader.IsReadyForPlay() || bEventScene)
		{
			if (fDelayTimer < Time.time)
			{
				bDelay = false;
			}
			bBackground = true;
			if (bCancleKey && Input.anyKeyDown)
			{
				bDelay = false;
			}
			SkipEventScene();
		}
		else
		{
			bBackground = false;
			if (scriptmain != null)
			{
				scriptmain();
			}
		}
		if (!bBackground && !bDelay && !cnSystemMessageManager.IsSysPopUp() && DongLoader.IsReadyForPlay())
		{
			if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Esc) && !cnSystemMessageManager.IsSysPopUp() && GameFrame.myGameFrame.IsGameMode(eGameMode.MainGame))
			{
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 47, "ExitTutorial", "", (string[])null);
			}
			if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Menu) && !pGUIChat.enabled && !IsLock(eLock.Menu) && GameFrame.myGameFrame.IsGameMode(eGameMode.MainGame))
			{
				if (!pGUINanocom.bViewMenu)
				{
					SendMessage("ShowNanoMenu", true);
				}
				else
				{
					SendMessage("ShowNanoMenu", false);
				}
			}
		}
		if (bTimer)
		{
			float num = Time.time - fStartTime;
			pFlag[iTimerFlag] = (int)num;
		}
		if (bEventScene && bEventScene != bOldEventScene)
		{
			cameraCull = cnOption.graphicOption.fVisibility;
			cnOption.graphicOption.fVisibility = 1f;
			cnOption.graphicOption.Apply();
			Logger.Log("bEventScene == true && bEventScene != bOldEventScene");
			bOldEventScene = bEventScene;
		}
		if (!bEventScene && bEventScene != bOldEventScene)
		{
			cnOption.graphicOption.fVisibility = cameraCull;
			cnOption.graphicOption.Apply();
			Logger.Log("bEventScene == false && bEventScene != bOldEventScene");
			bOldEventScene = bEventScene;
		}
	}

	private void ExitTutorial()
	{
		cnSystemMessageManager.SetFocusOUt(focus: true);
		if ((bool)Dome)
		{
			UnityEngine.Object.Destroy(Dome);
		}
		if ((bool)pNewNano)
		{
			UnityEngine.Object.Destroy(pNewNano);
		}
		StopAllCoroutines();
		if ((bool)AmbientAudio && (bool)AmbientAudio.clip && AmbientAudio.isPlaying)
		{
			AmbientAudio.Stop();
		}
		if ((bool)MusicAudio && (bool)MusicAudio.clip && MusicAudio.isPlaying)
		{
			MusicAudio.Stop();
		}
		cnOwnAvatarStatus cnOwnAvatarStatus2 = myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		cnOwnAvatarStatus2.bInsMap = false;
		bBackground = true;
		cnEvent cnEvent2 = new cnEvent(3, 3);
		cnEvent2[0] = false;
		cnEvent.SendEvent(cnEvent2);
		cnEvent.SendPacket(Packet: new sP_CL2LS_REQ_SAVE_CHAR_TUTOR
		{
			iPC_UID = iUniqueID,
			iTutorialFlag = 1
		}, iSize: Marshal.SizeOf(typeof(sP_CL2LS_REQ_SAVE_CHAR_TUTOR)), iPackID: 301989898);
		cnEvent.SendPacket(Packet: new sP_CL2LS_REQ_CHAR_SELECT
		{
			iPC_UID = iUniqueID
		}, iSize: Marshal.SizeOf(typeof(sP_CL2LS_REQ_CHAR_SELECT)), iPackID: 301989893);
		cnEvent2 = new cnEvent(12, 32);
		cnEvent.SendEvent(cnEvent2);
		cnOption.graphicOption.fVisibility = cameraCull;
		cnOption.graphicOption.Apply();
	}

	public void ReceivePacket(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		switch (csSocketData2.GetPacketType())
		{
		case 553648139u:
		{
			int num2 = 0;
			if (localized.local == eLocal.US)
			{
				cnEvent cnEvent3 = new cnEvent(2, 4, 10);
				cnEvent3[0] = 1;
				cnEvent.SendEvent(cnEvent3);
				num2 = (int)cnEvent3[0];
			}
			else if (localized.local == eLocal.KOREA)
			{
				cnEvent cnEvent4 = new cnEvent(2, 4, 2);
				cnEvent4[0] = 26;
				cnEvent.SendEvent(cnEvent4);
				num2 = (int)cnEvent4[0];
			}
			Logger.Log("P_LS2CL_REP_CHAR_SELECT_SUCC");
			cnEvent.SendPacket(Packet: new sP_CL2LS_REQ_SHARD_SELECT
			{
				ShardNum = (sbyte)num2
			}, iSize: Marshal.SizeOf(typeof(sP_CL2LS_REQ_SHARD_SELECT)), iPackID: 301989895);
			break;
		}
		case 553648143u:
		{
			Logger.Log("sP_LS2CL_REP_SHARD_SELECT_SUCC");
			sP_LS2CL_REP_SHARD_SELECT_SUCC structT2 = csSocketData2.GetStructT<sP_LS2CL_REP_SHARD_SELECT_SUCC>(0);
			long iEnterSerialKey = structT2.iEnterSerialKey;
			cnEvent cnEvent2 = new cnEvent(2, 7);
			cnEvent2[0] = iEnterSerialKey;
			cnEvent.SendEvent(cnEvent2);
			cnEvent2 = new cnEvent(2, 11);
			cnEvent.SendEvent(cnEvent2);
			int num = (int)cnEvent2[0];
			cnEvent2 = new cnEvent(3, 0);
			Encoding encoding = Encoding.Default;
			string value = encoding.GetString(structT2.g_FE_ServerIP);
			cnEvent2[0] = value;
			cnEvent2[1] = structT2.g_FE_ServerPort + num;
			cnEvent.SendEvent(cnEvent2);
			if (cnEvent2.iReturn == 0)
			{
				cnEvent2 = new cnEvent(2, 9);
				cnEvent.SendEvent(cnEvent2);
				string szID = (string)cnEvent2[0];
				cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_ENTER
				{
					szID = szID,
					iEnterSerialKey = iEnterSerialKey
				}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ENTER)), iPackID: 318767105);
			}
			myEvent.iReturn = 1;
			break;
		}
		case 822083586u:
		{
			cnSystemMessageManager.SetFocusOUt(focus: false);
			VoiceOff();
			cnEvent sendevent = new cnEvent(5, 7);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(4, 9);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(7, 3);
			cnEvent.SendEvent(sendevent);
			sendevent = new cnEvent(6, 3);
			cnEvent.SendEvent(sendevent);
			Logger.Log("P_FE2CL_REP_PC_ENTER_SUCC");
			cnEvent sendevent2 = new cnEvent(2, 1);
			cnEvent.SendEvent(sendevent2);
			sP_FE2CL_REP_PC_ENTER_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_REP_PC_ENTER_SUCC>(0);
			PlayerCamera.pCustomControll = null;
			bTutorial = false;
			sendevent2 = new cnEvent(2, 3, 4);
			sendevent2[0] = structT;
			cnEvent.SendEvent(sendevent2);
			break;
		}
		}
	}

	public void InitTutorial(cnEvent myEvent)
	{
		ClearEffect();
		maingame = GetComponent(typeof(cnMainGame)) as cnMainGame;
		cameraCull = cnOption.graphicOption.cameraCull;
		bInit = false;
		if (bMovieTutorial)
		{
			bTutorial = true;
			Player = cnMoviePlayer.Play("intro.ogv");
			if (Player != null)
			{
				bPlayMovie = true;
				bBackground = true;
			}
			iUniqueID = (long)myEvent[1];
		}
		else
		{
			GameObject gameObject = (GameObject)myEvent[0];
			iUniqueID = (long)myEvent[1];
			cnAvatarStatus cnAvatarStatus2 = (cnAvatarStatus)gameObject.GetComponent(typeof(cnAvatarStatus));
			bTutorial = true;
			cnEvent cnEvent2 = new cnEvent(3, 3);
			cnEvent2[0] = true;
			cnEvent.SendEvent(cnEvent2);
			cnEvent2 = new cnEvent(1, 1);
			cnEvent2[0] = 1;
			cnEvent2[1] = 1;
			cnEvent2[2] = 1;
			cnEvent.SendEvent(cnEvent2);
			AvatarGrowElement avatarGrowElement = (AvatarGrowElement)cnEvent2[0];
			sP_FE2CL_REP_PC_ENTER_SUCC sP_FE2CL_REP_PC_ENTER_SUCC2 = new sP_FE2CL_REP_PC_ENTER_SUCC
			{
				iID = 1,
				uiSvrTime = 0uL,
				PCLoadData2CL = 
				{
					iHP = avatarGrowElement.m_iMaxHP,
					iCandy = 0,
					iBatteryN = 0,
					iBatteryW = 0,
					iLevel = 1,
					iAngle = iStartAngle,
					iX = Mathf.FloorToInt(StartPos.x * 100f),
					iY = Mathf.FloorToInt(StartPos.z * 100f),
					iZ = Mathf.FloorToInt(StartPos.y * 100f),
					PCStyle = 
					{
						iPC_UID = (long)myEvent[1],
						iBody = (sbyte)cnAvatarStatus2.iShapeType,
						iHeight = (sbyte)cnAvatarStatus2.iHeightType,
						iEyeColor = (sbyte)cnAvatarStatus2.iEyeColor,
						iFaceStyle = (sbyte)cnAvatarStatus2.iSkinFaceStyle,
						iGender = (sbyte)cnAvatarStatus2.iGender,
						iHairColor = (sbyte)cnAvatarStatus2.iHairColor,
						iHairStyle = (sbyte)cnAvatarStatus2.iHairStyle,
						iSkinColor = (sbyte)cnAvatarStatus2.iSkinColor,
						szFirstName = cnAvatarStatus2.szFirstName,
						szLastName = cnAvatarStatus2.szLastName,
						iNameCheck = 1
					},
					iActiveNanoSlotNum = -1,
					iFatigue_Level = 1,
					iMentor = 5
				}
			};
			if (localized.weapon == eJobMatchedWeapon.eUseJob)
			{
				sP_FE2CL_REP_PC_ENTER_SUCC2.PCLoadData2CL.PCStyle.iClass = cnAvatarStatus2.iClass;
			}
			sP_FE2CL_REP_PC_ENTER_SUCC2.PCLoadData2CL.aEquip = new sItemBase[9];
			sP_FE2CL_REP_PC_ENTER_SUCC2.PCLoadData2CL.aNanoBank = new sNano[37];
			sP_FE2CL_REP_PC_ENTER_SUCC2.PCLoadData2CL.aNanoSlots = new short[3];
			sP_FE2CL_REP_PC_ENTER_SUCC2.PCLoadData2CL.aInven = new sItemBase[50];
			sP_FE2CL_REP_PC_ENTER_SUCC2.PCLoadData2CL.aQInven = new sItemBase[50];
			sP_FE2CL_REP_PC_ENTER_SUCC2.PCLoadData2CL.aQuestFlag = new long[32];
			sP_FE2CL_REP_PC_ENTER_SUCC2.PCLoadData2CL.aRunningQuest = new sRunningQuest[9];
			sP_FE2CL_REP_PC_ENTER_SUCC2.PCLoadData2CL.aWyvernLocationFlag = new long[2];
			for (uint num = 0u; num < 8; num++)
			{
				Logger.Log("csDefines.SIZEOF_EQUIP_SLOT " + num);
				sP_FE2CL_REP_PC_ENTER_SUCC2.PCLoadData2CL.aEquip[num].iType = (short)(num % 8);
				sP_FE2CL_REP_PC_ENTER_SUCC2.PCLoadData2CL.aEquip[num].iID = (short)cnAvatarStatus2.iEquipSlot[num];
			}
			bDelay = false;
			bCancleKey = false;
			bTimer = false;
			cnEvent2 = new cnEvent();
			cnEvent2[0] = sP_FE2CL_REP_PC_ENTER_SUCC2;
			SendMessage("ReceiveCreatePlayer", cnEvent2);
			myuser = GameObject.FindGameObjectWithTag("Player");
			userani = myuser.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
			StartCoroutine("InitStartChapter");
			AssetLoader.bLoadBGM = true;
		}
		AssetLoader.ms_LoadFreezone = true;
	}

	private IEnumerator InitStartChapter()
	{
		_ = 432;
		_003C_003Ec__CompilerGenerated124 obj = new _003C_003Ec__CompilerGenerated124(0, this);
		return obj;
	}

	public void RecieveEvent(cnEvent myevent)
	{
		int num = (int)myevent[0];
		switch (num)
		{
		case 1:
		{
			Vector3 vector = myuser.transform.position - kPosition;
			cnAvatarThirdPersonMove cnAvatarThirdPersonMove2 = myuser.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
			if (cnAvatarThirdPersonMove2.iMoveDirNum != 0)
			{
				vector.y = 0f;
				if (vector.magnitude > 5f)
				{
					pEventFlag[1] = cnAvatarThirdPersonMove2.iMoveDirNum;
					kPosition = myuser.transform.position;
				}
			}
			break;
		}
		case 5:
			pEventFlag[5]++;
			break;
		case 23:
		case 28:
			pEventFlag[num] = 1;
			UnlockUI();
			break;
		default:
			pEventFlag[num] = 1;
			break;
		}
	}

	public void ReceiveProcessPacket(cnEvent myEvent)
	{
	}

	private void SendPacket(int iSize, int iPackID, object Packet)
	{
		csSocketData csSocketData2 = new csSocketData();
		csSocketData2.InitPacket(iSize, iPackID);
		csSocketData2.SetStruct(Packet, 0);
		cnEvent cnEvent2 = new cnEvent(2, 5);
		cnEvent2[0] = csSocketData2;
		cnEvent.SendEvent(cnEvent2);
	}

	public void OnGUI()
	{
		if (!bTutorial)
		{
			return;
		}
		GUI.depth = 5;
		GUI.skin = pTextSkin;
		foreach (TutDisplay texture in TextureList)
		{
			if (texture.b3DPos)
			{
				Vector3 vector = Camera.main.WorldToScreenPoint(texture.vPos);
				if (vector.z < 0f)
				{
					continue;
				}
				texture.TexRect.x = vector.x - texture.TexRect.width / 2f;
				texture.TexRect.y = (float)Screen.height - vector.y - texture.TexRect.height / 2f;
				if (texture.dir == eAnidirection.Up)
				{
					texture.TexRect.y += texture.TexRect.height / 2f;
				}
				else if (texture.dir == eAnidirection.Down)
				{
					texture.TexRect.y -= texture.TexRect.height / 2f;
				}
				else if (texture.dir == eAnidirection.Left)
				{
					texture.TexRect.x += texture.TexRect.width / 2f;
				}
				else if (texture.dir == eAnidirection.Right)
				{
					texture.TexRect.x -= texture.TexRect.width / 2f;
				}
			}
			if (texture.dir == eAnidirection.None)
			{
				GUI.DrawTexture(texture.TexRect, texture.ShowTexture, ScaleMode.ScaleToFit);
				continue;
			}
			float num = -10f + Mathf.Sin(Time.time * (float)Math.PI * 4f) * 10f;
			Rect texRect = texture.TexRect;
			if (texture.dir == eAnidirection.Up)
			{
				texRect.y -= num;
			}
			else if (texture.dir == eAnidirection.Down)
			{
				texRect.y += num;
			}
			else if (texture.dir == eAnidirection.Left)
			{
				texRect.x -= num;
			}
			else if (texture.dir == eAnidirection.Right)
			{
				texRect.x += num;
			}
			GUI.DrawTexture(texRect, texture.ShowTexture, ScaleMode.ScaleToFit);
		}
		foreach (StringDisplay @string in StringList)
		{
			Rect position = new Rect(0f, @string.TextPos.y, 0f, 0f);
			position.width = Screen.width;
			position.height = 60f;
			GUI.color = Color.black;
			Rect position2 = new Rect(position.x + 1f, position.y + 1f, position.width, position.height);
			GUI.Label(position2, @string.strSubText, GUI.skin.GetStyle("BigFont16"));
			GUI.color = @string.subColor;
			GUI.Label(position, @string.strSubText, GUI.skin.GetStyle("BigFont16"));
			GUI.color = Color.white;
		}
		if (CinematicScreenFalg)
		{
			Color white = Color.white;
			white.a = fScreenAlpha;
			GUI.color = white;
			Rect position3 = new Rect(0f, 0f, Screen.width, 0.15673982f * (float)Screen.height);
			GUI.DrawTexture(position3, pBlackTex);
			Rect position4 = new Rect(0f, (float)Screen.height - 0.15673982f * (float)Screen.height, Screen.width, 0.15673982f * (float)Screen.height);
			GUI.DrawTexture(position4, pBlackTex);
		}
		if (bPanScene)
		{
			float num2 = (Time.time - fPanStartTime) / 23f;
			float height = Screen.height;
			float num3 = Screen.height;
			float num4 = num3 * 8f - (float)Screen.width;
			float num5 = num4 * num2;
			for (int i = 0; i < 8; i++)
			{
				if ((bool)PanTexture[i])
				{
					Rect position5 = new Rect(0f - num5 + (float)i * num3, 0f, num3, height);
					GUI.DrawTexture(position5, PanTexture[i]);
				}
			}
		}
		if (bFadeIn && DongLoader.IsReadyForPlay())
		{
			Color white2 = Color.white;
			white2.a = fFadeAlpha;
			GUI.color = white2;
			Rect position6 = new Rect(0f, 0f, Screen.width, Screen.height);
			GUI.DrawTexture(position6, pBlackTex);
		}
		if (SubTitle != null && SubTitle.Length > 0)
		{
			float num6 = (float)Screen.height - 0.15673982f * (float)Screen.height - 100f;
			if (fSubTitleAlpha > 0.9f)
			{
				GUI.color = Color.black;
				Rect position7 = new Rect(51f, num6 + 1f, 200f, 100f);
				GUI.Label(position7, SubTitle, GUI.skin.GetStyle("LeftBigFont16"));
				GUI.color = Color.white;
				Rect position8 = new Rect(50f, num6, 200f, 100f);
				GUI.Label(position8, SubTitle, GUI.skin.GetStyle("LeftBigFont16"));
			}
			else
			{
				Color white3 = Color.white;
				white3.a = fSubTitleAlpha;
				GUI.color = white3;
				Rect position9 = new Rect(50f, num6, Screen.width, Screen.height);
				GUI.Label(position9, SubTitle, GUI.skin.GetStyle("LeftBigFont16"));
			}
		}
		if (VOSubTitle != null && VOSubTitle.Length > 0 && bEventScene && CurSceneNumber != eSceneNumber.None && CinematicScreenFalg && fScreenAlpha > 0.9f)
		{
			GUI.color = Color.white;
			float num7 = 0.15673982f * (float)Screen.height;
			float num8 = 250f;
			Rect screenRect = new Rect(num8, (float)Screen.height - num7, (float)Screen.width - num8 * 2f, num7);
			GUILayout.BeginArea(screenRect);
			GUILayout.Label(VOName, GUI.skin.GetStyle("centerbox"));
			GUILayout.Label(VODialog, GUI.skin.GetStyle("smallfont2"));
			GUILayout.EndArea();
		}
		else if (VOSubTitle != null && VOSubTitle.Length > 0 && !bEventScene && localized.local != eLocal.US)
		{
			GUI.color = Color.white;
			float num9 = 0.15673982f * (float)Screen.height;
			float num10 = 250f;
			Rect screenRect2 = new Rect(num10, (float)Screen.height - num9, (float)Screen.width - num10 * 2f, num9);
			GUILayout.BeginArea(screenRect2);
			GUILayout.Label(VOName, GUI.skin.GetStyle("centerbox"));
			GUILayout.Label(VODialog, GUI.skin.GetStyle("smallfont2"));
			GUILayout.EndArea();
		}
		if (bEventScene && CurSceneNumber != eSceneNumber.None && CinematicScreenFalg)
		{
			Rect position10 = new Rect(0f, 0f, Screen.width, 30f);
			GUI.Label(position10, TextManager.GetStr("Press SPACE BAR to skip."), GUI.skin.GetStyle("smallfont"));
		}
	}

	private void ClearVar()
	{
		for (int i = 0; i < 34; i++)
		{
			pEventFlag[i] = 0;
		}
		kPosition = myuser.transform.position;
		kRotation = myuser.transform.rotation;
	}

	private void ClearFlag()
	{
		for (int i = 0; i < 1024; i++)
		{
			pFlag[i] = 0;
		}
	}

	private bool CheckPosition(Vector3 kPos, float radius)
	{
		Vector3 vector = kPos - myuser.transform.position;
		bool result = false;
		if (radius > vector.magnitude)
		{
			result = true;
		}
		return result;
	}

	private bool CheckNpcDistance(int iID, float radius)
	{
		bool result = false;
		Transform transform = NpcContainer.SearchNpc(iID);
		if ((bool)transform)
		{
			Status status = transform.GetComponent(typeof(Status)) as Status;
			if (status.iCurHP < status.iMaxHP)
			{
				result = true;
			}
			if (radius > (transform.position - myuser.transform.position).magnitude)
			{
				result = true;
			}
		}
		return result;
	}

	private bool CheckDistance(float fDistance)
	{
		Vector3 vector = myuser.transform.position - kPosition;
		vector.y = 0f;
		if (vector.magnitude > fDistance)
		{
			return true;
		}
		return false;
	}

	private bool CheckEvent(int iEvent, int iValue)
	{
		bool result = false;
		switch (iEvent)
		{
		case 14:
		{
			int num = 0;
			cnOwnAvatarStatus cnOwnAvatarStatus2 = myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			for (uint num2 = 0u; num2 < 3; num2++)
			{
				if (cnOwnAvatarStatus2.iNanoSlot[num2] > 0)
				{
					num++;
				}
			}
			if (iValue == num)
			{
				result = true;
			}
			break;
		}
		case 29:
		{
			NanoContainer nanoContainer = myuser.GetComponent(typeof(NanoContainer)) as NanoContainer;
			if (nanoContainer.m_pCurNano != null && nanoContainer.m_iNanoID == iValue)
			{
				result = true;
			}
			break;
		}
		default:
			if (iValue == pEventFlag[iEvent])
			{
				result = true;
			}
			break;
		case 0:
			break;
		}
		return result;
	}

	private void ShowUI(int iUInum)
	{
		switch (iUInum)
		{
		case 1:
			pGUINanocom.enabled = true;
			break;
		case 2:
			SendMessage("ShowNanoMenu", true);
			break;
		case 3:
			pGUIChat.enabled = true;
			break;
		case 4:
			break;
		case 7:
			pNanoWheel.bRender = true;
			break;
		case 5:
		case 6:
			break;
		}
	}

	private void HideUI(int iUInum)
	{
		switch (iUInum)
		{
		case 1:
			pGUINanocom.enabled = false;
			break;
		case 2:
			SendMessage("ShowNanoMenu", false);
			break;
		case 3:
			pGUIChat.enabled = false;
			break;
		case 4:
			ExitUI();
			break;
		case 5:
			ExitUI();
			break;
		case 7:
			pNanoWheel.bRender = false;
			break;
		case 6:
			break;
		}
	}

	private void Push_HideHUD()
	{
		bCharInfo = pCharInfo.enabled;
		bMobInfo = pMobInfo.enabled;
		bNanoWheel = pNanoWheel.enabled;
		bNanoCom = pGUINanocom.enabled;
		bChat = pGUIChat.enabled;
		bNanoInfo = pNanoInfo.enabled;
		pCharInfo.enabled = false;
		pMobInfo.enabled = false;
		pNanoWheel.enabled = false;
		pGUINanocom.enabled = false;
		pGUIChat.enabled = false;
		pNanoInfo.enabled = false;
	}

	private void Pop_ShowHUD()
	{
		pCharInfo.enabled = bCharInfo;
		pMobInfo.enabled = bMobInfo;
		pNanoWheel.enabled = bNanoWheel;
		pGUINanocom.enabled = bNanoCom;
		pGUIChat.enabled = bChat;
		pNanoInfo.enabled = bNanoInfo;
	}

	private void SFXOut(Vector3 kPos, string str)
	{
		SoundUtil.PlaySoundAtPoint("tut sound/" + str + ".wav", kPos, "SFXSound", loop: false, cnOption.soundOption.GetSFXVolume());
	}

	private void UISFXOut(string str)
	{
		SoundUtil.PlayUISoundAtPoint("tut sound/" + str + ".wav", Camera.main.transform.position, "SFXSound", loop: false, cnOption.soundOption.GetSFXVolume());
	}

	private GameObject LoopSound(string str)
	{
		GameObject gameObject = new GameObject();
		gameObject.transform.position = Camera.main.transform.position + Camera.main.transform.forward;
		SoundUtil.PlaySoundAtPoint(gameObject.transform, "tut sound/" + str + ".wav", gameObject.transform.position, "SFXSound", loop: true, cnOption.soundOption.GetSFXVolume());
		return gameObject;
	}

	private void VoiceOut(string str)
	{
		VoiceOff();
		pSoundObject.transform.position = Camera.main.transform.position + Camera.main.transform.forward;
		SoundUtil.PlaySoundAtPoint(pSoundObject.transform, "tut sound/" + str + ".wav", pSoundObject.transform.position, "VoiceSound", loop: false, cnOption.soundOption.GetVOVolume());
	}

	private void VoiceOut(string str, string chat, float max)
	{
		VoiceOff();
		pSoundObject.transform.position = Camera.main.transform.position + Camera.main.transform.forward;
		SoundUtil.PlayUIsound(pSoundObject.transform, "tut sound/" + str + ".wav", cnOption.soundOption.GetVOVolume());
		CnGuiChat.AddEventString(4, chat);
		VOSubTitle = chat;
		string[] array = VOSubTitle.Split(new char[1] { ':' });
		VOName = array[0] + ":";
		VODialog = array[1];
		VOSubTitleStartTime = Time.time;
		SubTitleMaxTime = max;
	}

	private void VOSubtitleOut(string chat)
	{
		CnGuiChat.AddEventString(4, chat);
		VOSubTitle = chat;
		string[] array = VOSubTitle.Split(new char[1] { ':' });
		VOName = array[0] + ":";
		VODialog = array[1];
	}

	private void VOSubtitleOff()
	{
		VOSubTitle = "";
		VOName = "";
		VODialog = "";
	}

	private void VoiceOff()
	{
		if (pSoundObject.GetComponent<AudioSource>().isPlaying)
		{
			pSoundObject.GetComponent<AudioSource>().Stop();
			pSoundObject.GetComponent<AudioSource>().clip = null;
			SoundUtil.DecSndCount(pSoundObject);
		}
		VOSubTitle = "";
	}

	private StringDisplay SubText(string str)
	{
		return SubText(0, Screen.height / 4, 255, 255, 255, str);
	}

	private StringDisplay SubText2(string str)
	{
		return SubText(0, 0, 255, 255, 255, str);
	}

	private StringDisplay SubText(int x, int y, int r, int g, int b, string str)
	{
		pGUIChat.AddChatString(1, str);
		Logger.Log("sub text : " + str);
		StringDisplay stringDisplay = new StringDisplay();
		stringDisplay.strSubText = str;
		ref Vector2 textPos = ref stringDisplay.TextPos;
		textPos = new Vector2(x, y);
		ref Color subColor = ref stringDisplay.subColor;
		subColor = new Color((float)r / 255f, (float)g / 255f, (float)b / 255f);
		StringList.Add(stringDisplay);
		return stringDisplay;
	}

	private void ClearSubText()
	{
		StringList.Clear();
	}

	private void TimerOn(int iFlag)
	{
		bTimer = true;
		fStartTime = Time.time;
		iTimerFlag = iFlag;
	}

	private void TimerOff()
	{
		bTimer = false;
	}

	private void Delay(float iTime)
	{
		bDelay = true;
		fDelayTimer = Time.time + iTime;
		bCancleKey = false;
	}

	private void KeyDelay(int iTime)
	{
		bDelay = true;
		fDelayTimer = Time.time + (float)iTime;
		bCancleKey = true;
	}

	private Transform AddNpc(float x, float y, float z, int itype, int iID)
	{
		cnEvent cnEvent2 = new cnEvent(1, 1);
		cnEvent2[0] = 10;
		cnEvent2[1] = 0;
		cnEvent2[2] = itype;
		cnEvent.SendEvent(cnEvent2);
		NpcTableElement npcTableElement = (NpcTableElement)cnEvent2[0];
		NpcContainer.AddNpc(new sNPCAppearanceData
		{
			iNPC_ID = iID,
			iNPCType = itype,
			iX = (int)(x * 100f),
			iY = (int)(y * 100f),
			iZ = (int)(z * 100f),
			iHP = npcTableElement.m_iHP,
			iConditionBitFlag = 0
		});
		return NpcContainer.SearchNpc(iID);
	}

	private Transform GetNpc(int iID)
	{
		return NpcContainer.SearchNpc(iID);
	}

	private void MoveNpc(Vector3 kTo, int iSpeed, int iID)
	{
		sP_FE2CL_NPC_MOVE sP_FE2CL_NPC_MOVE2 = new sP_FE2CL_NPC_MOVE
		{
			iNPC_ID = iID,
			iSpeed = iSpeed
		};
		CoordUtil.ClientToServer(ref sP_FE2CL_NPC_MOVE2.iToX, ref sP_FE2CL_NPC_MOVE2.iToY, ref sP_FE2CL_NPC_MOVE2.iToZ, ref kTo);
		if (iSpeed > 400)
		{
			sP_FE2CL_NPC_MOVE2.iMoveStyle = 1;
		}
		else
		{
			sP_FE2CL_NPC_MOVE2.iMoveStyle = 0;
		}
		cnEvent cnEvent2 = new cnEvent(4, 10, 0);
		cnEvent2[0] = iID;
		cnEvent2[1] = sP_FE2CL_NPC_MOVE2;
		cnEvent.SendEvent(cnEvent2);
	}

	private void StopNpc(int iID)
	{
		Transform transform = NpcContainer.SearchNpc(iID);
		NpcMoveController npcMoveController = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
		if (npcMoveController != null)
		{
			npcMoveController.ForceStop();
		}
	}

	private void AngleNpc(int iAngle, int iID)
	{
		Logger.Log(" AngleNpc iAngle, " + iAngle + " iID " + iID);
		cnEvent cnEvent2 = new cnEvent(4, 2);
		cnEvent2[0] = iID;
		cnEvent.SendEvent(cnEvent2);
		Transform transform = (Transform)cnEvent2[0];
		NpcMoveController npcMoveController = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
		npcMoveController.SetAngle((float)iAngle + 180f);
	}

	private void AnimationNpc(string name, int iID)
	{
		cnEvent cnEvent2 = new cnEvent(4, 2);
		cnEvent2[0] = iID;
		cnEvent.SendEvent(cnEvent2);
		Transform transform = (Transform)cnEvent2[0];
		if ((bool)transform)
		{
			NpcAnimation npcAnimation = transform.GetComponent(typeof(NpcAnimation)) as NpcAnimation;
			if (name == "idle")
			{
				npcAnimation.ForceStandMotion();
			}
			else if (name == "death")
			{
				npcAnimation.DeadMotion();
			}
			else
			{
				npcAnimation.ForceAnimation(name);
			}
		}
	}

	private void AnimationNpcOnce(string name, int iID)
	{
		cnEvent cnEvent2 = new cnEvent(4, 2);
		cnEvent2[0] = iID;
		cnEvent.SendEvent(cnEvent2);
		Transform transform = (Transform)cnEvent2[0];
		if ((bool)transform)
		{
			NpcAnimation npcAnimation = transform.GetComponent(typeof(NpcAnimation)) as NpcAnimation;
			if (name == "idle")
			{
				npcAnimation.ForceStandMotion();
			}
			else if (name == "death")
			{
				npcAnimation.DeadMotion();
			}
			else
			{
				npcAnimation.ForceAnimationOnce(name);
			}
		}
	}

	private void AttackNpc(int iID)
	{
		cnEvent cnEvent2 = new cnEvent(4, 2);
		cnEvent2[0] = iID;
		cnEvent.SendEvent(cnEvent2);
		Transform transform = (Transform)cnEvent2[0];
		if (transform == null)
		{
			return;
		}
		Status status = transform.GetComponent(typeof(Status)) as Status;
		if (status == null || status.iCurHP <= 0)
		{
			return;
		}
		NpcMoveController npcMoveController = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
		Vector3 vector = myuser.transform.position - transform.position;
		NpcAnimation npcAnimation = transform.GetComponent(typeof(NpcAnimation)) as NpcAnimation;
		npcAnimation.MakeUperLayer();
		if (!((float)npcMoveController.pTable.m_iAtkRange * 0.01f < vector.magnitude))
		{
			sP_FE2CL_NPC_ATTACK_PCs sP_FE2CL_NPC_ATTACK_PCs2 = new sP_FE2CL_NPC_ATTACK_PCs
			{
				iNPC_ID = iID,
				iPCCnt = 1
			};
			Status status2 = myuser.GetComponent(typeof(Status)) as Status;
			sAttackResult sAttackResult2 = new sAttackResult
			{
				iID = status2.iID,
				iDamage = iMobAttack,
				iHitFlag = 1,
				iHP = Mathf.Max(100, status2.iCurHP - iMobAttack)
			};
			cnEvent2 = new cnEvent(4, 10, 2);
			cnEvent2[0] = sP_FE2CL_NPC_ATTACK_PCs2.iNPC_ID;
			cnEvent2[1] = sP_FE2CL_NPC_ATTACK_PCs2;
			cnEvent2[2] = 2;
			cnEvent2[3] = sAttackResult2;
			cnEvent.SendEvent(cnEvent2);
			transform = (Transform)cnEvent2[0];
			int iBulletType = (int)cnEvent2[1];
			BulletGenData bulletGenData = new BulletGenData();
			bulletGenData.iBulletType = iBulletType;
			bulletGenData.pSrcObject = transform;
			bulletGenData.pDstObject = myuser.transform;
			bulletGenData.m_bDamageNumber = true;
			bulletGenData.m_iDamageEvent = 0;
			bulletGenData.m_iPriority = 0;
			if ((sAttackResult2.iHitFlag & 2) == 2)
			{
				bulletGenData.m_iDamageType = 7;
			}
			else
			{
				bulletGenData.m_iDamageType = 0;
			}
			bulletGenData.m_iDamageValue = sAttackResult2.iDamage;
			cnEvent2 = new cnEvent(8, 2);
			cnEvent2[0] = bulletGenData;
			cnEvent.SendEvent(cnEvent2);
			cnEvent2 = new cnEvent(5, 9, 11);
			cnEvent2[0] = sAttackResult2;
			cnEvent.SendEvent(cnEvent2);
			pEventFlag[7] = 1;
		}
	}

	private void DeleteNpc(int iID)
	{
		cnEvent cnEvent2 = new cnEvent(4, 0);
		cnEvent2[0] = iID;
		cnEvent.SendEvent(cnEvent2);
	}

	private void AddEffect(int x, int y, int z, int type)
	{
		Vector3 position = new Vector3(x, z, y);
		GameObject gameObject = EffectController.InstantiateEffect(type, position, Quaternion.identity);
		if ((bool)gameObject)
		{
			arrEffect.Add(gameObject);
		}
	}

	private void AddEffect(Vector3 kPos, int type, float fScale)
	{
		GameObject gameObject = EffectController.InstantiateEffect(type, kPos, Quaternion.identity);
		if ((bool)gameObject)
		{
			(gameObject.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).SetParticleScale(fScale);
			arrEffect.Add(gameObject);
		}
	}

	private void ClearEffect()
	{
		foreach (GameObject item in arrEffect)
		{
			if (item != null)
			{
				UnityEngine.Object.DestroyImmediate(item);
			}
		}
		arrEffect.Clear();
	}

	private void EquipItem(int type, int id, int slot)
	{
		sItemBase sItemBase2 = new sItemBase
		{
			iType = (short)type,
			iID = (short)id,
			iOpt = 0
		};
		cnEvent cnEvent2 = new cnEvent(5, 9, 14);
		cnEvent2[0] = slot;
		cnEvent2[1] = sItemBase2;
		cnEvent.SendEvent(cnEvent2);
	}

	private void WarpNpc(int x, int y, int z, int id)
	{
		Vector3 position = new Vector3(x, z, y);
		cnEvent cnEvent2 = new cnEvent(4, 2);
		cnEvent2[0] = id;
		cnEvent.SendEvent(cnEvent2);
		Transform transform = (Transform)cnEvent2[0];
		transform.position = position;
		sP_FE2CL_NPC_MOVE sP_FE2CL_NPC_MOVE2 = new sP_FE2CL_NPC_MOVE
		{
			iNPC_ID = id,
			iSpeed = 400,
			iToX = x * 100,
			iToY = y * 100,
			iToZ = z * 100,
			iMoveStyle = 1
		};
		cnEvent2 = new cnEvent(4, 10, 0);
		cnEvent2[0] = id;
		cnEvent2[1] = sP_FE2CL_NPC_MOVE2;
		cnEvent.SendEvent(cnEvent2);
	}

	private void WarpNpc(Vector3 kPos, int id)
	{
		Transform transform = NpcContainer.SearchNpc(id);
		transform.position = kPos;
		sP_FE2CL_NPC_MOVE sP_FE2CL_NPC_MOVE2 = new sP_FE2CL_NPC_MOVE
		{
			iNPC_ID = id,
			iSpeed = 400,
			iToX = Mathf.FloorToInt(kPos.x * 100f),
			iToY = Mathf.FloorToInt(kPos.z * 100f),
			iToZ = Mathf.FloorToInt(kPos.y * 100f),
			iMoveStyle = 1
		};
		cnEvent cnEvent2 = new cnEvent(4, 10, 0);
		cnEvent2[0] = id;
		cnEvent2[1] = sP_FE2CL_NPC_MOVE2;
		cnEvent.SendEvent(cnEvent2);
	}

	private void SetNpcAnimation(int id, string str, float fTime, int iFlag, int iNum)
	{
		if (Time.time - fStartTime > fTime && bTimer && pFlag[iFlag] == iNum)
		{
			pFlag[iFlag] = iNum + 1;
			Transform transform = NpcContainer.SearchNpc(id);
			transform.SendMessage("SetEventAni", str);
		}
	}

	private void SetTargetCamera(int iFlag, int id, int dist)
	{
		if (iFlag != 0)
		{
			PlayerCamera.pCustomControll = CameraCustumControll;
			cnEvent cnEvent2 = new cnEvent(4, 2);
			cnEvent2[0] = id;
			cnEvent.SendEvent(cnEvent2);
			CameraTarget = (Transform)cnEvent2[0];
			kCTargetRotation = CameraTarget.rotation * Quaternion.Euler(10f, 180f, 0f);
			fCameraDist = dist;
		}
		else
		{
			PlayerCamera.pCustomControll = null;
		}
	}

	private void SetTargetPositionCamera(int iFlag, Vector3 vTargetPos, float fAngle, float fDist)
	{
		if (iFlag != 0)
		{
			PlayerCamera.pCustomControll = CameraCustumControll;
			CameraTarget = null;
			kCTargetPosition.x = vTargetPos.x;
			kCTargetPosition.y = vTargetPos.z;
			kCTargetPosition.z = vTargetPos.y;
			kCTargetRotation = Quaternion.Euler(10f, fAngle, 0f);
			fCameraDist = fDist;
		}
		else
		{
			PlayerCamera.pCustomControll = null;
		}
	}

	private void SetWayPoint(Vector3 kPos, bool bBool)
	{
		cnEvent cnEvent2 = new cnEvent();
		cnEvent2[0] = bBool;
		cnEvent2[1] = kPos;
		SendMessage("ReceiveMinimapWayPoint", cnEvent2);
	}

	private void ExitUI()
	{
		cnEvent sendevent = new cnEvent(2, 1);
		cnEvent.SendEvent(sendevent);
	}

	private void LockUI()
	{
		bInputLock[16] = true;
		bInputLock[8] = true;
	}

	private void UnlockUI()
	{
		bInputLock[16] = false;
		bInputLock[8] = false;
	}

	private TutDisplay ShowPic(int x, int y, string str)
	{
		TutDisplay tutDisplay = new TutDisplay();
		tutDisplay.dir = eAnidirection.None;
		tutDisplay.b3DPos = false;
		tutDisplay.ShowTexture = (Texture)AssetLoader.Load("TutorialAssets/" + str + ".png", typeof(Texture));
		if (tutDisplay.ShowTexture != null)
		{
			ref Rect texRect = ref tutDisplay.TexRect;
			texRect = new Rect(x, y, tutDisplay.ShowTexture.width, tutDisplay.ShowTexture.height);
			TextureList.Add(tutDisplay);
		}
		return tutDisplay;
	}

	private TutDisplay ShowCursorPic(int x, int y, string str, eAnidirection dir)
	{
		TutDisplay tutDisplay = new TutDisplay();
		tutDisplay.b3DPos = false;
		tutDisplay.dir = dir;
		tutDisplay.ShowTexture = (Texture)AssetLoader.Load("TutorialAssets/" + str + ".png", typeof(Texture));
		if (tutDisplay.ShowTexture != null)
		{
			ref Rect texRect = ref tutDisplay.TexRect;
			texRect = new Rect(x, y, tutDisplay.ShowTexture.width, tutDisplay.ShowTexture.height);
			TextureList.Add(tutDisplay);
		}
		return tutDisplay;
	}

	private TutDisplay ShowCursorPic(Vector3 kPos, string str, eAnidirection dir)
	{
		TutDisplay tutDisplay = new TutDisplay();
		tutDisplay.b3DPos = true;
		tutDisplay.dir = dir;
		tutDisplay.vPos = kPos;
		tutDisplay.ShowTexture = (Texture)AssetLoader.Load("TutorialAssets/" + str + ".png", typeof(Texture));
		if (tutDisplay.ShowTexture != null)
		{
			ref Rect texRect = ref tutDisplay.TexRect;
			texRect = new Rect(0f, 0f, tutDisplay.ShowTexture.width, tutDisplay.ShowTexture.height);
			TextureList.Add(tutDisplay);
		}
		return tutDisplay;
	}

	private TutDisplay ShowMenuPic(int x, int y, string str)
	{
		TutDisplay tutDisplay = new TutDisplay();
		tutDisplay.b3DPos = false;
		tutDisplay.dir = eAnidirection.None;
		tutDisplay.ShowTexture = (Texture)AssetLoader.Load("TutorialAssets/" + str + ".png", typeof(Texture));
		if (tutDisplay.ShowTexture != null)
		{
			ref Rect texRect = ref tutDisplay.TexRect;
			texRect = new Rect(x, y, tutDisplay.ShowTexture.width, tutDisplay.ShowTexture.height);
			tutDisplay.TexRect.x += (Screen.width - 1020) / 2;
			tutDisplay.TexRect.y += (Screen.height - 638) / 2;
			TextureList.Add(tutDisplay);
		}
		return tutDisplay;
	}

	private TutDisplay ShowMenuPic(string str)
	{
		TutDisplay tutDisplay = new TutDisplay();
		tutDisplay.b3DPos = false;
		tutDisplay.dir = eAnidirection.None;
		tutDisplay.ShowTexture = (Texture)AssetLoader.Load("TutorialAssets/" + str + ".png", typeof(Texture));
		if (tutDisplay.ShowTexture != null)
		{
			ref Rect texRect = ref tutDisplay.TexRect;
			texRect = new Rect(0f, 0f, tutDisplay.ShowTexture.width, tutDisplay.ShowTexture.height);
			tutDisplay.TexRect.x = (Screen.width - 1020) / 2 + 510 - tutDisplay.ShowTexture.width / 2;
			tutDisplay.TexRect.y = (Screen.height - 638) / 2 + 250 - tutDisplay.ShowTexture.height / 2;
			TextureList.Add(tutDisplay);
		}
		return tutDisplay;
	}

	private void HidePic()
	{
		TextureList.Clear();
	}

	private void EquipNano(int id, int skill, int slot)
	{
		Status status = myuser.GetComponent(typeof(Status)) as Status;
		sP_FE2CL_REP_PC_NANO_CREATE_SUCC sP_FE2CL_REP_PC_NANO_CREATE_SUCC2 = new sP_FE2CL_REP_PC_NANO_CREATE_SUCC
		{
			iQuestItemSlotNum = -1,
			Nano = 
			{
				iID = (short)id,
				iSkillID = (short)skill,
				iStamina = 100
			},
			iPC_Level = 1
		};
		cnEvent cnEvent2 = new cnEvent(5, 9, 20);
		cnEvent2[0] = sP_FE2CL_REP_PC_NANO_CREATE_SUCC2;
		cnEvent.SendEvent(cnEvent2);
		sP_FE2CL_REP_NANO_EQUIP_SUCC sP_FE2CL_REP_NANO_EQUIP_SUCC2 = new sP_FE2CL_REP_NANO_EQUIP_SUCC
		{
			iNanoID = (short)id,
			iNanoSlotNum = (short)slot
		};
		NanoContainer nanoContainer = myuser.GetComponent(typeof(NanoContainer)) as NanoContainer;
		if ((bool)nanoContainer.m_pCurNano)
		{
			cnAvatarStatus cnAvatarStatus2 = myuser.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
			if (cnAvatarStatus2.iCurActiveNanoSlot == sP_FE2CL_REP_NANO_EQUIP_SUCC2.iNanoSlotNum)
			{
				sP_FE2CL_REP_NANO_EQUIP_SUCC2.bNanoDeactive = 1;
			}
		}
		else
		{
			sP_FE2CL_REP_NANO_EQUIP_SUCC2.bNanoDeactive = 0;
		}
		cnEvent2 = new cnEvent(5, 9, 3);
		cnEvent2[0] = sP_FE2CL_REP_NANO_EQUIP_SUCC2;
		cnEvent.SendEvent(cnEvent2);
	}

	private void TuneNano(int id, int skill)
	{
		cnOwnAvatarStatus cnOwnAvatarStatus2 = myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		cnOwnAvatarStatus2.aNanoBank[id].iSkillID = (short)skill;
		cnOwnAvatarStatus2.aNanoBank[id].iStamina = 200;
	}

	private void LockInput(int uinum, bool flag)
	{
		bInputLock[uinum] = flag;
	}

	private void AllLockInput()
	{
		for (int i = 0; i < 19; i++)
		{
			bInputLock[i] = true;
		}
	}

	private bool CheckNpcScreenCenter(int iNpcID)
	{
		bool result = false;
		cnEvent cnEvent2 = new cnEvent(4, 2);
		cnEvent2[0] = iNpcID;
		cnEvent.SendEvent(cnEvent2);
		Transform transform = (Transform)cnEvent2[0];
		Vector3 position = transform.position;
		Vector3 point = Camera.main.WorldToScreenPoint(position);
		Rect screenRect = ScreenRect;
		screenRect.x += ((float)Screen.width - ScreenRect.width) / 2f;
		screenRect.y += ((float)Screen.height - ScreenRect.height) / 2f;
		if (screenRect.Contains(point) && point.z > 0f)
		{
			result = true;
		}
		return result;
	}

	private bool CheckPositionScreenCenter(Vector3 kPt)
	{
		bool result = false;
		Vector3 point = Camera.main.WorldToScreenPoint(kPt);
		Rect screenRect = ScreenRect;
		screenRect.x += ((float)Screen.width - ScreenRect.width) / 2f;
		screenRect.y += ((float)Screen.height - ScreenRect.height) / 2f;
		if (screenRect.Contains(point) && point.z > 0f)
		{
			result = true;
		}
		return result;
	}

	private void EmoteAnimation(string str)
	{
		myuser.SendMessage("AvatarEmote", str);
	}

	private bool CheckUI(int UInum)
	{
		bool result = false;
		switch (UInum)
		{
		case 2:
			if (pGUINanocom != null && pGUINanocom.enabled && pGUINanocom.bViewMenu)
			{
				result = true;
			}
			break;
		case 4:
		{
			cnEvent cnEvent7 = new cnEvent(2, 2);
			cnEvent.SendEvent(cnEvent7);
			int num6 = (int)cnEvent7[0];
			if (num6 == 6)
			{
				result = true;
			}
			break;
		}
		case 9:
		{
			cnEvent cnEvent3 = new cnEvent(2, 2);
			cnEvent.SendEvent(cnEvent3);
			int num2 = (int)cnEvent3[0];
			if (num2 == 15)
			{
				result = true;
			}
			break;
		}
		case 10:
		{
			cnEvent cnEvent5 = new cnEvent(2, 2);
			cnEvent.SendEvent(cnEvent5);
			int num4 = (int)cnEvent5[0];
			if (num4 == 10)
			{
				result = true;
			}
			break;
		}
		case 11:
		{
			cnEvent cnEvent6 = new cnEvent(2, 2);
			cnEvent.SendEvent(cnEvent6);
			int num5 = (int)cnEvent6[0];
			if (num5 == 7 && journal != null && journal.CurrentMode == eJournalMode.eJM_Allow)
			{
				result = true;
			}
			break;
		}
		case 12:
		{
			cnEvent cnEvent2 = new cnEvent(2, 2);
			cnEvent.SendEvent(cnEvent2);
			int num = (int)cnEvent2[0];
			if (num == 7 && journal != null && journal.CurrentMode == eJournalMode.eJM_Reward)
			{
				result = true;
			}
			break;
		}
		case 13:
		{
			cnEvent cnEvent4 = new cnEvent(2, 2);
			cnEvent.SendEvent(cnEvent4);
			int num3 = (int)cnEvent4[0];
			if (num3 == 7 && journal != null && journal.CurrentMode != eJournalMode.eJM_Allow && journal.CurrentMode != eJournalMode.eJM_Reward)
			{
				result = true;
			}
			break;
		}
		case 6:
			if (pMobInfo.enabled && pMobInfo.InfoAvatar != null)
			{
				NpcMoveController npcMoveController2 = pMobInfo.InfoAvatar.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
				if ((bool)npcMoveController2 && npcMoveController2.pTable.m_iTeam == 1)
				{
					result = true;
				}
			}
			break;
		case 8:
		{
			if (!pMobInfo.enabled || !(pMobInfo.InfoAvatar != null))
			{
				break;
			}
			NpcMoveController npcMoveController = pMobInfo.InfoAvatar.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if ((bool)npcMoveController)
			{
				PrintName printName = pMobInfo.InfoAvatar.GetComponent(typeof(PrintName)) as PrintName;
				if (npcMoveController.pTable.m_iTeam != 1 && printName.iRenderCombatIcon >= 0)
				{
					result = true;
				}
			}
			break;
		}
		}
		return result;
	}

	private bool IsInteractNpc(int id)
	{
		cnEvent cnEvent2 = new cnEvent(2, 2);
		cnEvent.SendEvent(cnEvent2);
		int num = (int)cnEvent2[0];
		if (num == 10)
		{
			NpcIconMode npcIconMode = UnityEngine.Object.FindObjectOfType(typeof(NpcIconMode)) as NpcIconMode;
			if ((bool)npcIconMode && (bool)npcIconMode.pTarget)
			{
				Status status = npcIconMode.pTarget.GetComponent(typeof(Status)) as Status;
				if ((bool)status && status.iID == id)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void StartTask(int iTaskNum)
	{
		SendPacket(Packet: new sP_FE2CL_REP_PC_TASK_START_SUCC
		{
			iTaskNum = iTaskNum
		}, iSize: Marshal.SizeOf(typeof(sP_FE2CL_REP_PC_TASK_START_SUCC)), iPackID: 822083612);
		pEventFlag[28] = 1;
	}

	private void EndTask(int iTaskNum)
	{
		SendPacket(Packet: new sP_FE2CL_REP_PC_TASK_END_SUCC
		{
			iTaskNum = iTaskNum
		}, iSize: Marshal.SizeOf(typeof(sP_FE2CL_REP_PC_TASK_END_SUCC)), iPackID: 822083614);
		pEventFlag[23] = 1;
	}

	private void CameraCustumControll()
	{
		if (CameraTarget != null)
		{
			kCTargetPosition = CameraTarget.position;
			kCTargetPosition.y++;
		}
		Vector3 position = kCTargetPosition - kCTargetRotation * Vector3.forward * fCameraDist;
		PlayerCamera.transform.position = position;
		PlayerCamera.transform.LookAt(kCTargetPosition);
	}

	private void EventCameraControll()
	{
		if (bForawrd)
		{
			TempPosition = kCTargetPosition;
			Vector3 vector = kCTargetPosition - kCTargetRotation * Vector3.forward * fCameraDist;
			PlayerCamera.transform.position = (1f - Time.deltaTime) * PlayerCamera.transform.position + Time.deltaTime * vector;
			PlayerCamera.transform.LookAt(kCTargetPosition);
		}
		else
		{
			TempPosition = (1f - Time.deltaTime) * TempPosition + kCTargetPosition * Time.deltaTime;
			Vector3 position = TempPosition - kCTargetRotation * Vector3.forward * fCameraDist;
			PlayerCamera.transform.position = position;
			PlayerCamera.transform.LookAt(TempPosition);
		}
	}

	private void FromToCamera()
	{
		if (bForawrd)
		{
			float num = Mathf.Min(1f, Time.deltaTime * fDelta);
			TempPosition = (1f - num) * TempPosition + num * kNewStartPosition;
			kCTargetPosition = (1f - num) * kCTargetPosition + num * kNewTargetPosition;
			PlayerCamera.transform.position = TempPosition;
			PlayerCamera.transform.LookAt(kCTargetPosition);
		}
		else
		{
			PlayerCamera.transform.position = kNewStartPosition;
			PlayerCamera.transform.LookAt(kNewTargetPosition);
		}
	}

	private void InitStep(int iStep)
	{
		pFlag[1] = iStep;
		ClearVar();
		ClearSubText();
		HidePic();
	}

	private void InitChapter(int iChapter)
	{
		pFlag[2] = iChapter;
		scriptmain = arrayFunc[iChapter];
		ClearVar();
		ClearSubText();
		HidePic();
		TimerOff();
	}

	private IEnumerator BasicMoveEvent()
	{
		_ = 433;
		_003C_003Ec__CompilerGenerated125 obj = new _003C_003Ec__CompilerGenerated125(0, this);
		return obj;
	}

	private IEnumerator BasicArrowKey()
	{
		_ = 434;
		_003C_003Ec__CompilerGenerated126 obj = new _003C_003Ec__CompilerGenerated126(0, this);
		return obj;
	}

	private void Chapter_02()
	{
		Reporter.Instance().sendTutorialProgress(2, 1);
		if (pFlag[1] == 0)
		{
			InitStep(1);
			StartCoroutine("BasicMoveEvent");
			CurSceneNumber = eSceneNumber.BasicMoveEvent;
		}
		else if (pFlag[1] == 1)
		{
			EffectController.PreloadEffect(750);
			InitStep(2);
			VoiceOut("Computress_Tut02", TextManager.GetSceneText(2, 7), 2f);
			if ((bool)Dome)
			{
				Transform dome = Dome;
				Vector3 position = new Vector3(550f, -110f, 650f);
				dome.position = position;
				Transform dome2 = Dome;
				Vector3 localScale = new Vector3(1f, 2f, 1f);
				dome2.localScale = localScale;
			}
			Delay(1.5f);
		}
		else if (pFlag[1] < 3 || (pFlag[1] == 3 && pFlag[6] > 25))
		{
			pFlag[1] = 3;
			ClearSubText();
			HidePic();
			ScreenRect.width = 300f;
			ScreenRect.height = Screen.height;
			VoiceOut("Computress_Tut03", TextManager.GetSceneText(2, 8), 3f);
			LockInput(17, flag: false);
			kViewTarget = StartPos;
			kViewTarget.y++;
			kViewTarget.z -= 8f;
			ShowPic(80, Screen.height - 150 - 200, "tut_mouse");
			ShowCursorPic(186, Screen.height - 70 - 35 - 200, "tut_right", eAnidirection.Right);
			SubText(TextManager.GetStr("Move your mouse to the right and find the marker."));
			ClearEffect();
			AddEffect(kViewTarget + Vector3.up, 750, 2f);
			TimerOn(6);
		}
		else if ((CheckPositionScreenCenter(kViewTarget) && pFlag[1] == 3) || (pFlag[6] > 25 && pFlag[1] == 4))
		{
			VoiceOut("Computress_Tut04", TextManager.GetSceneText(2, 9), 3f);
			ScreenRect.height = Screen.height;
			InitStep(4);
			SubText(TextManager.GetStr("Move your mouse to the left and find the marker."));
			kViewTarget = StartPos;
			kViewTarget.y++;
			kViewTarget.x += 8f;
			ShowPic(80, Screen.height - 150 - 200, "tut_mouse");
			ShowCursorPic(0, Screen.height - 70 - 35 - 200, "tut_left", eAnidirection.Left);
			ClearEffect();
			AddEffect(kViewTarget + Vector3.up, 750, 2f);
			TimerOn(6);
		}
		else if ((CheckPositionScreenCenter(kViewTarget) && pFlag[1] == 4) || (pFlag[6] > 25 && pFlag[1] == 5))
		{
			VoiceOut("Computress_Tut05", TextManager.GetSceneText(2, 10), 3f);
			ScreenRect.height = 150f;
			ScreenRect.width = Screen.width / 2;
			InitStep(5);
			SubText(TextManager.GetStr("Push your mouse forward and find the marker."));
			kViewTarget = StartPos;
			kViewTarget.y += 5f;
			kViewTarget.x += 7f;
			ShowPic(80, Screen.height - 150 - 200, "tut_mouse");
			ShowCursorPic(107, Screen.height - 150 - 200 - 70, "tut_up", eAnidirection.Up);
			ClearEffect();
			AddEffect(kViewTarget, 750, 2f);
			TimerOn(6);
		}
		else if ((CheckPositionScreenCenter(kViewTarget) && pFlag[1] == 5) || (pFlag[6] > 25 && pFlag[1] == 6))
		{
			VoiceOut("Computress_Tut06", TextManager.GetSceneText(2, 11), 3f);
			InitStep(6);
			ScreenRect.height = 50f;
			ScreenRect.width = Screen.width / 2;
			SubText(TextManager.GetStr("Pull your mouse back and find the marker."));
			kViewTarget = StartPos;
			kViewTarget.x += 4f;
			ShowPic(80, Screen.height - 150 - 200, "tut_mouse");
			ShowCursorPic(107, Screen.height - 200, "tut_down", eAnidirection.Down);
			ClearEffect();
			AddEffect(kViewTarget + Vector3.up, 750, 2f);
			TimerOn(6);
		}
		else if ((CheckPositionScreenCenter(kViewTarget) && pFlag[1] == 6) || (pFlag[6] > 25 && pFlag[1] == 7))
		{
			InitStep(7);
			StartCoroutine("BasicArrowKey");
			LockInput(0, flag: false);
			kViewTarget = StartPos;
			kViewTarget.y++;
			kViewTarget.x += 9f;
			ClearEffect();
			AddEffect(kViewTarget, 750, 2f);
			PlayerCamera.LookAtPosition(kViewTarget);
			TimerOn(6);
		}
		else if ((CheckPosition(kViewTarget, 3f) && pFlag[1] == 7) || (pFlag[6] > 25 && pFlag[1] == 8))
		{
			StopCoroutine("BasicArrowKey");
			VoiceOut("Computress_Tut09", TextManager.GetSceneText(2, 12), 3f);
			InitStep(8);
			LockInput(0, flag: true);
			LockInput(1, flag: false);
			SubText(TextManager.GetStr("Press the \"S\" key to move backwards."));
			ShowPic(80, Screen.height - 200 - 130, "tut_move_s");
			ClearEffect();
			TimerOn(6);
		}
		else if ((CheckDistance(5f) && pFlag[1] == 8) || (pFlag[6] > 25 && pFlag[1] == 9))
		{
			VoiceOut("Computress_Tut10", TextManager.GetSceneText(2, 13), 5f);
			InitStep(9);
			LockInput(3, flag: false);
			LockInput(0, flag: false);
			LockInput(1, flag: true);
			SubText(TextManager.GetStr("Press and hold the \"W\" key to move forward while steering with the mouse."));
			ShowPic(80, Screen.height - 200 - 130, "tut_move_w");
			ClearEffect();
			TimerOn(6);
		}
		else if ((CheckDistance(5f) && Quaternion.Angle(kRotation, myuser.transform.rotation) > 40f && pFlag[1] == 9) || (pFlag[6] > 25 && pFlag[1] == 10))
		{
			VoiceOut("Computress_Tut11", TextManager.GetSceneText(2, 14), 5f);
			InitStep(10);
			ClearEffect();
			LockInput(2, flag: false);
			LockInput(1, flag: false);
			ref Vector3 reference = ref kViewTarget;
			reference = new Vector3(555.82f, -105f, 654.2f);
			AddEffect(kViewTarget + Vector3.up, 750, 2f);
			SubText(TextManager.GetStr("Move to the marker near the ledge."));
			TimerOn(6);
		}
		else if ((CheckPosition(kViewTarget, 3f) && pFlag[1] == 10) || (pFlag[6] > 25 && pFlag[1] == 11))
		{
			VoiceOut("Computress_Tut12", TextManager.GetSceneText(2, 15), 10f);
			InitStep(11);
			LockInput(4, flag: false);
			ShowPic(0, Screen.height - 200 - 90, "tut_jump");
			SubText(TextManager.GetStr("Jump onto the ledge by pressing the Space Bar."));
			ClearEffect();
			ref Vector3 reference2 = ref kViewTarget;
			reference2 = new Vector3(566f, -99f, 665f);
			AddEffect(kViewTarget, 750, 2f);
			PlayerCamera.LookAtPosition(kViewTarget);
			TimerOn(6);
		}
		else if (CheckPosition(kViewTarget, 3f) && pFlag[1] == 11 && pEventFlag[3] == 1)
		{
			cnAvatarThirdPersonMove cnAvatarThirdPersonMove2 = myuser.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
			if (!cnAvatarThirdPersonMove2.JumpFlag)
			{
				InitStep(0);
				InitChapter(1);
				ClearEffect();
			}
		}
	}

	private IEnumerator BasicCombatEvent_A()
	{
		_ = 435;
		_003C_003Ec__CompilerGenerated127 obj = new _003C_003Ec__CompilerGenerated127(0, this);
		return obj;
	}

	private IEnumerator BasicCombatEvent_B()
	{
		_ = 436;
		_003C_003Ec__CompilerGenerated128 obj = new _003C_003Ec__CompilerGenerated128(0, this);
		return obj;
	}

	private IEnumerator BasicCombatEvent_C()
	{
		_ = 437;
		_003C_003Ec__CompilerGenerated129 obj = new _003C_003Ec__CompilerGenerated129(0, this);
		return obj;
	}

	private void Chapter_03()
	{
		Reporter.Instance().sendTutorialProgress(3, 1);
		if (pFlag[1] == 0)
		{
			InitStep(1);
			StartCoroutine("BasicCombatEvent_A");
			CurSceneNumber = eSceneNumber.BasicCombatEvent_A;
			return;
		}
		if (pFlag[1] == 1 || (pFlag[6] > 10 && pFlag[1] == 2))
		{
			LockInput(5, flag: false);
			LockInput(17, flag: false);
			VoiceOut("Computress_Tut13", TextManager.GetSceneText(2, 29), 10f);
			InitStep(2);
			ShowPic(80, Screen.height - 150 - 200, "tut_mouse");
			SubText(TextManager.GetStr("Use your mouse to target a monster."));
			TimerOn(6);
			return;
		}
		if (pFlag[1] == 2 && CheckUI(8))
		{
			VoiceOut("Computress_Tut14", TextManager.GetSceneText(2, 30), 10f);
			InitStep(3);
			SubText(TextManager.GetStr("Click the Left Mouse button to attack. Hold the button down for continuous fire."));
			ShowPic(80, Screen.height - 150 - 200, "tut_lmouse");
			return;
		}
		if (pFlag[1] == 3 && !CheckEvent(6, 0))
		{
			VoiceOut("Computress_Tut15", TextManager.GetSceneText(2, 32), 10f);
			InitStep(4);
			ShowCursorPic(Screen.width / 2 - 35, 40, "tut_up", eAnidirection.Up);
			SubText(TextManager.GetStr("Click the Left Mouse button to attack. Hold the button down for continuous fire."));
			return;
		}
		if (pFlag[1] == 4 && CheckEvent(5, 3))
		{
			DeleteNpc(1001);
			DeleteNpc(1002);
			DeleteNpc(1003);
			InitStep(5);
			StartCoroutine("BasicCombatEvent_B");
			CurSceneNumber = eSceneNumber.BasicCombatEvent_B;
			return;
		}
		if (pFlag[1] == 5)
		{
			InitStep(6);
			SubText(TextManager.GetStr("Defeat the monster."));
			TimerOn(6);
			return;
		}
		if (pFlag[1] >= 6 && pFlag[6] > 1)
		{
			AttackNpc(1005);
			TimerOn(6);
		}
		if (pFlag[1] == 6 && CheckEvent(7, 1))
		{
			VoiceOut("Computress_Tut18", TextManager.GetSceneText(2, 33), 10f);
			ClearSubText();
			HidePic();
			pFlag[1] = 7;
			SubText(TextManager.GetStr("Defeat the monster."));
			ShowCursorPic(150, 40, "tut_up", eAnidirection.Up);
		}
		else if (pFlag[1] == 7 && CheckEvent(5, 1))
		{
			InitStep(8);
			if ((bool)Dome)
			{
				UnityEngine.Object.Destroy(Dome);
			}
			StartCoroutine("BasicCombatEvent_C");
			CurSceneNumber = eSceneNumber.BasicCombatEvent_C;
		}
	}

	private IEnumerator MinimapEvent()
	{
		_ = 438;
		_003C_003Ec__CompilerGenerated130 obj = new _003C_003Ec__CompilerGenerated130(0, this);
		return obj;
	}

	private void Chapter_04()
	{
		Reporter.Instance().sendTutorialProgress(4, 1);
		if (pFlag[1] == 0)
		{
			InitStep(5);
			StartCoroutine("MinimapEvent");
		}
		else if ((pFlag[1] == 5 && CheckNpcDistance(1005, 50f)) || (pFlag[6] > 25 && pFlag[1] == 6))
		{
			StopCoroutine("MinimapEvent");
			Transform npc = GetNpc(1005);
			SetWayPoint(npc.position, bBool: true);
			bMyPointEvent = false;
			bWayPointEvent = false;
			VoiceOut("Computress_Tut23", TextManager.GetSceneText(2, 38), 5f);
			InitStep(6);
			SubText(TextManager.GetStr("Go to Numbuh Two."));
			TimerOn(6);
			LockInput(5, flag: true);
		}
		else if (pFlag[1] == 6 && CheckNpcDistance(1005, 25f))
		{
			InitStep(0);
			InitChapter(3);
			LockInput(5, flag: true);
			SubText(TextManager.GetStr("Go to Numbuh Two."));
		}
	}

	private IEnumerator TalkNumTwo_1()
	{
		_ = 439;
		_003C_003Ec__CompilerGenerated131 obj = new _003C_003Ec__CompilerGenerated131(0, this);
		return obj;
	}

	private IEnumerator TalkNumTwo_2()
	{
		_ = 440;
		_003C_003Ec__CompilerGenerated132 obj = new _003C_003Ec__CompilerGenerated132(0, this);
		return obj;
	}

	private IEnumerator TalkBCup_1()
	{
		_ = 441;
		_003C_003Ec__CompilerGenerated133 obj = new _003C_003Ec__CompilerGenerated133(0, this);
		return obj;
	}

	private void Chapter_05()
	{
		Reporter.Instance().sendTutorialProgress(5, 1);
		if ((pFlag[1] == 0 && CheckNpcDistance(1005, 5f)) || (pFlag[6] > 25 && pFlag[1] == 1))
		{
			LockInput(5, flag: false);
			PushInputFilter();
			LockInput(0, flag: true);
			LockInput(1, flag: true);
			LockInput(2, flag: true);
			LockInput(4, flag: true);
			VoiceOut("Computress_Tut24", TextManager.GetSceneText(2, 45), 10f);
			InitStep(1);
			SubText(TextManager.GetStr("Target Numbuh Two and click the Left Mouse button to talk."));
			ShowPic(80, Screen.height - 150 - 200, "tut_lmouse");
			TimerOn(6);
			return;
		}
		if (pFlag[1] == 1 && IsInteractNpc(1005))
		{
			LockUI();
			ClearEffect();
			InitStep(3);
			StartCoroutine("TalkNumTwo_1");
			return;
		}
		if (pFlag[1] == 3 && CheckUI(11))
		{
			StopCoroutine("TalkNumTwo_1");
			SetWayPoint(Vector3.zero, bBool: false);
			VoiceOut("NumTwo_Tut02", TextManager.GetSceneText(2, 46), 3f);
			InitStep(100);
			LockUI();
			Delay(9f);
			return;
		}
		if (pFlag[1] == 100 || (pFlag[1] == 101 && pFlag[6] > 25))
		{
			VoiceOut("Computress_Tut27", TextManager.GetSceneText(2, 47), 10f);
			InitStep(101);
			int x = (Screen.width - 1036) / 2 + 300 + 120;
			int y = (Screen.height - 654) / 2 + 570 - 80;
			ShowCursorPic(x, y, "tut_down", eAnidirection.Down);
			TimerOn(6);
			return;
		}
		if ((pFlag[1] == 101 && CheckEvent(28, 1)) || (pFlag[1] == 102 && pFlag[6] > 25))
		{
			Logger.Log("Computress_Tut28");
			UnlockUI();
			bInputLock[17] = false;
			VoiceOut("Computress_Tut28", TextManager.GetSceneText(2, 48), 5f);
			InitStep(102);
			int x2 = Screen.width * 3 / 4 + 166 - 20;
			int y2 = Screen.height / 2 - 67 + 91 - 50;
			ShowCursorPic(x2, y2, "tut_Left", eAnidirection.Left);
			SubText2(TextManager.GetStr("Click the \"Close\" button."));
			TimerOn(6);
			Logger.Log("PopInputFilter ");
			return;
		}
		if ((pFlag[1] == 102 && !IsInteractNpc(1005)) || (pFlag[1] == 4 && pFlag[6] > 25))
		{
			Debug.Log("Computress_Tut29");
			VoiceOut("Computress_Tut29", TextManager.GetSceneText(2, 49), 10f);
			InitStep(4);
			ShowCursorPic(Screen.width - 180 - 79, 200, "tut_right", eAnidirection.Right);
			PopInputFilter();
			UnlockUI();
			AddNpc(697f, 794f, -82f, 2374, 2000);
			AddNpc(697f, 794f, -82f, 2676, 1100);
			AngleNpc(90, 1100);
			TimerOn(6);
			return;
		}
		if (pFlag[1] == 4 && pFlag[6] > 1)
		{
			if (CheckNpcDistance(2000, 30f))
			{
				AttackNpc(1100);
			}
			TimerOn(6);
		}
		if (pFlag[1] == 4 && CheckEvent(28, 1))
		{
			VoiceOut("NumTwo_Tut03", TextManager.GetSceneText(2, 50), 3f);
			InitStep(5);
			Delay(3.5f);
		}
		else if (pFlag[1] == 5 || (pFlag[6] > 25 && pFlag[1] == 7))
		{
			VoiceOut("Computress_Tut30", TextManager.GetSceneText(2, 51), 10f);
			if (pFlag[1] == 5)
			{
				PushInputFilter();
				AllLockInput();
			}
			InitStep(6);
			SubText(TextManager.GetStr("Press \"Enter\" key to access the main menu. Then select \"Journal\"."));
			LockInput(8, flag: false);
			LockInput(11, flag: false);
			TimerOn(6);
		}
		else if (pFlag[1] == 6 && CheckUI(2))
		{
			DeleteNpc(1100);
			InitStep(7);
			SubText(TextManager.GetStr("Press \"Enter\" key to access the main menu. Then select \"Journal\"."));
			ShowCursorPic(Screen.width - 180 - 79, 190, "tut_right", eAnidirection.Right);
		}
		else if (pFlag[1] == 7 && CheckUI(13))
		{
			LockUI();
			VoiceOut("Computress_Tut31", TextManager.GetSceneText(2, 52), 5f);
			InitStep(8);
			int x3 = (Screen.width - 1036) / 2 + 740;
			int y3 = (Screen.height - 654) / 2 + 280;
			ShowCursorPic(x3, y3, "tut_up", eAnidirection.Up);
			Delay(4f);
		}
		else if (pFlag[1] == 8 && CheckUI(13))
		{
			VoiceOut("Computress_Tut32", TextManager.GetSceneText(2, 53), 5f);
			InitStep(9);
			int x4 = (Screen.width - 1036) / 2 + 300;
			int y4 = (Screen.height - 654) / 2 + 120 - 20;
			ShowCursorPic(x4, y4, "tut_left", eAnidirection.Left);
			Delay(2.5f);
		}
		else if (pFlag[1] == 9 && CheckUI(13))
		{
			VoiceOut("Computress_Tut33", TextManager.GetSceneText(2, 54), 5f);
			InitStep(10);
			int x5 = (Screen.width - 1036) / 2 + 545;
			int y5 = (Screen.height - 654) / 2 + 200;
			ShowCursorPic(x5, y5, "tut_left", eAnidirection.Left);
			Delay(2.5f);
		}
		else if (pFlag[1] == 10 && CheckUI(13))
		{
			VoiceOut("Computress_Tut34", TextManager.GetSceneText(2, 55), 5f);
			InitStep(11);
			int x6 = (Screen.width - 1036) / 2 + 545 - 250;
			int y6 = (Screen.height - 654) / 2 + 420 - 40;
			ShowCursorPic(x6, y6, "tut_left", eAnidirection.Left);
			Delay(4.2f);
		}
		else if ((pFlag[1] == 11 && CheckUI(13)) || (pFlag[6] > 12 && pFlag[1] == 12))
		{
			PopInputFilter();
			LockInput(8, flag: false);
			LockInput(11, flag: false);
			UnlockUI();
			VoiceOut("Computress_Tut35", TextManager.GetSceneText(2, 56), 10f);
			InitStep(12);
			int x7 = (Screen.width - 1036) / 2 + 1036 - 90 - 50;
			int y7 = (Screen.height - 654) / 2;
			ShowCursorPic(x7, y7, "tut_right", eAnidirection.Right);
			TimerOn(6);
		}
		else if ((pFlag[1] == 12 && !CheckUI(13)) || (pFlag[6] > 25 && pFlag[1] == 13))
		{
			VoiceOut("Computress_Tut36", TextManager.GetSceneText(2, 57), 10f);
			InitStep(13);
			ShowCursorPic(Screen.width - 180 - 79, 200, "tut_right", eAnidirection.Right);
			TimerOn(6);
		}
		else if ((pFlag[1] == 13 && CheckNpcDistance(1005, 15f)) || (pFlag[6] > 25 && pFlag[1] == 14))
		{
			VoiceOut("Computress_Tut37", TextManager.GetSceneText(2, 58), 5f);
			InitStep(14);
			TimerOn(6);
		}
		else if (pFlag[1] == 14 && IsInteractNpc(1005))
		{
			LockUI();
			InitStep(16);
			StartCoroutine("TalkNumTwo_2");
		}
		else if (pFlag[1] == 16 && CheckUI(12))
		{
			StopCoroutine("TalkNumTwo_2");
			LockUI();
			VoiceOut("Computress_Tut39", TextManager.GetSceneText(2, 59), 10f);
			InitStep(17);
			int x8 = (Screen.width - 1036) / 2 + 300 + 120 - 35 + 15;
			int y8 = (Screen.height - 654) / 2 + 570 - 80;
			ShowCursorPic(x8, y8, "tut_down", eAnidirection.Down);
		}
		else if ((pFlag[1] == 17 && CheckEvent(23, 1)) || (pFlag[1] == 18 && pFlag[6] > 25))
		{
			UnlockUI();
			VoiceOut("Computress_Tut40", TextManager.GetSceneText(2, 60), 5f);
			InitStep(18);
			int x9 = Screen.width * 3 / 4 + 166 - 20;
			int y9 = Screen.height / 2 - 67 + 91 - 50;
			ShowCursorPic(x9, y9, "tut_Left", eAnidirection.Left);
			SubText2(TextManager.GetStr("Click the \"Close\" button."));
			TimerOn(6);
		}
		else if (pFlag[1] == 18 && !IsInteractNpc(1005))
		{
			InitStep(19);
			AddNpc(624f, 772f, -82f, 2672, 1007);
			AngleNpc(275, 1007);
			AddNpc(596f, 784f, -82f, 2375, 1008);
			cnOwnAvatarStatus cnOwnAvatarStatus2 = myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			cnOwnAvatarStatus2.iFusionMatter = 220;
			cnOwnAvatarStatus2.iFatigureLevel = 1;
			StartTask(2250);
			InitStep(0);
			InitChapter(4);
			StartCoroutine("TalkBCup_1");
		}
	}

	private IEnumerator Infection_Event_A()
	{
		_ = 442;
		_003C_003Ec__CompilerGenerated134 obj = new _003C_003Ec__CompilerGenerated134(0, this);
		return obj;
	}

	private IEnumerator Infection_Event_B()
	{
		_ = 443;
		_003C_003Ec__CompilerGenerated135 obj = new _003C_003Ec__CompilerGenerated135(0, this);
		return obj;
	}

	private IEnumerator Infection_Event_C()
	{
		_ = 444;
		_003C_003Ec__CompilerGenerated136 obj = new _003C_003Ec__CompilerGenerated136(0, this);
		return obj;
	}

	private IEnumerator Talk_Dexter_1()
	{
		_ = 445;
		_003C_003Ec__CompilerGenerated137 obj = new _003C_003Ec__CompilerGenerated137(0, this);
		return obj;
	}

	private IEnumerator Talk_Dexter_2()
	{
		_ = 446;
		_003C_003Ec__CompilerGenerated138 obj = new _003C_003Ec__CompilerGenerated138(0, this);
		return obj;
	}

	private IEnumerator Talk_Dexter_3()
	{
		_ = 447;
		_003C_003Ec__CompilerGenerated139 obj = new _003C_003Ec__CompilerGenerated139(0, this);
		return obj;
	}

	private void Chapter_06()
	{
		Reporter.Instance().sendTutorialProgress(6, 1);
		if (pFlag[1] == 0 && CheckNpcDistance(1007, 10f))
		{
			cnOwnAvatarStatus cnOwnAvatarStatus2 = myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			cnOwnAvatarStatus2.iFusionMatter = 0;
			StopCoroutine("TalkBCup_1");
			InitStep(1);
			SubText(TextManager.GetStr("Talk to Buttercup."));
			ShowCursorPic(Screen.width - 180 - 79, 200, "tut_right", eAnidirection.Right);
			return;
		}
		if (pFlag[1] == 1 && IsInteractNpc(1007))
		{
			LockUI();
			VoiceOut("Computress_Tut44", TextManager.GetSceneText(2, 75), 5f);
			InitStep(2);
			SubText2(TextManager.GetStr("Select \"A Fusion Matter\" from mission menu."));
			int x = Screen.width * 3 / 4 - 166 - 80;
			int y = Screen.height / 2 - 67 + 91 - 35 - 30;
			ShowCursorPic(x, y, "tut_right", eAnidirection.Right);
			return;
		}
		if (pFlag[1] == 2 && CheckEvent(28, 1))
		{
			UnlockUI();
			VoiceOut("Btrcup_Tut07", TextManager.GetSceneText(2, 76), 10f);
			InitStep(101);
			Delay(6.3f);
			return;
		}
		if (pFlag[1] == 101 || (pFlag[1] == 102 && pFlag[6] > 25))
		{
			VoiceOut("Computress_Tut45", TextManager.GetSceneText(2, 77), 5f);
			InitStep(102);
			int x2 = Screen.width * 3 / 4 + 166 - 20;
			int y2 = Screen.height / 2 - 67 + 91 - 50;
			ShowCursorPic(x2, y2, "tut_Left", eAnidirection.Left);
			SubText2(TextManager.GetStr("Click the \"Close\" button."));
			TimerOn(6);
			return;
		}
		if (pFlag[1] == 102 && !IsInteractNpc(1007))
		{
			InitStep(3);
			AddNpc(596f, 784f, -82f, 2694, 1009);
			AngleNpc(291, 1009);
			CurSceneNumber = eSceneNumber.Infection_Event_A;
			StartCoroutine("Infection_Event_A");
			return;
		}
		if (pFlag[1] == 3)
		{
			VoiceOut("Computress_Tut46", TextManager.GetSceneText(2, 78), 10f);
			InitStep(4);
			ShowCursorPic(Screen.width - 180 - 79, 200, "tut_right", eAnidirection.Right);
			return;
		}
		if ((pFlag[1] == 4 && CheckNpcDistance(1009, 20f)) || (pFlag[1] == 5 && pFlag[6] > 25))
		{
			VoiceOut("Computress_Tut47", TextManager.GetSceneText(2, 79), 5f);
			InitStep(5);
			SubText(TextManager.GetStr("Select the Dexbot attendant to use the warp gate."));
			Transform npc = GetNpc(1009);
			TimerOn(6);
			return;
		}
		if (((pFlag[1] == 5 || pFlag[1] == 4) && IsInteractNpc(1009)) || (pFlag[1] == 6 && pFlag[6] > 25))
		{
			InitStep(6);
			VoiceOff();
			int x3 = Screen.width * 3 / 4 - 121 - 80;
			int y3 = Screen.height / 2 - 57 + 50 - 30;
			ShowCursorPic(x3, y3, "tut_right", eAnidirection.Right);
			TimerOn(6);
			SubText2(TextManager.GetStr("Click the \"Warp\" button to enter Fusion Buttercup's lair.") + " ");
			return;
		}
		if (pFlag[1] == 6 && CheckEvent(33, 1))
		{
			HidePic();
		}
		else if (pFlag[1] == 6 && GameFrame.myGameFrame.IsGameMode(eGameMode.NpcIcon))
		{
			int num = Screen.width * 3 / 4 - 121 - 80;
			int num2 = Screen.height / 2 - 57 + 50 - 30;
		}
		if (pFlag[1] == 6 && CheckEvent(32, 1))
		{
			InitStep(8);
			AddNpc(595f, 745f, -92f, 2376, 1010);
			AddNpc(564.5f, 724f, -91f, 2377, 1011);
			AddNpc(564.31f, 724.16f, -91f, 2695, 1012);
			DeleteNpc(1005);
			StartCoroutine("Talk_Dexter_1");
			return;
		}
		if ((pFlag[1] == 8 && CheckNpcDistance(1012, 15f)) || (pFlag[1] == 200 && pFlag[6] > 25))
		{
			StopCoroutine("Talk_Dexter_1");
			VoiceOut("Computress_Tut50", TextManager.GetSceneText(2, 81), 10f);
			InitStep(200);
			SubText(TextManager.GetStr("Select the tentacles to use the Fusion Portal."));
			Transform npc2 = GetNpc(1012);
			TimerOn(6);
			return;
		}
		if ((pFlag[1] == 200 && IsInteractNpc(1012)) || (pFlag[1] == 201 && pFlag[6] > 25))
		{
			VoiceOut("Computress_Tut51", TextManager.GetSceneText(2, 82), 5f);
			InitStep(201);
			SubText2(TextManager.GetStr("Click the \"Warp\" button to enter Fusion Buttercup's lair."));
			int x4 = Screen.width * 3 / 4 - 121 - 80;
			int y4 = Screen.height / 2 - 57 + 50 - 30;
			ShowCursorPic(x4, y4, "tut_right", eAnidirection.Right);
			TimerOn(6);
			return;
		}
		if (pFlag[1] == 201 && CheckEvent(33, 1))
		{
			HidePic();
		}
		if (pFlag[1] == 201 && CheckEvent(32, 1))
		{
			PlayAmbient("ButtercupLair_wAmbient_Loop");
			cnOwnAvatarStatus cnOwnAvatarStatus3 = myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			cnOwnAvatarStatus3.bInsMap = true;
			cnOwnAvatarStatus3.iEp_ID = 0;
			InitStep(9);
			AddNpc(587f, 984f, -133f, 2378, 3001);
			AddNpc(587f, 984f, -133f, 2673, 3000);
			AngleNpc(262, 3000);
			StartCoroutine("Talk_Dexter_2");
			Vector3 kPos = new Vector3(587f, -133f, 984f);
			SetWayPoint(kPos, bBool: true);
			return;
		}
		if (pFlag[1] == 9 && IsInteractNpc(3000))
		{
			StopCoroutine("Talk_Dexter_2");
			LockUI();
			VoiceOut("Computress_Tut53", TextManager.GetSceneText(2, 83), 3f);
			InitStep(109);
			SubText2(TextManager.GetStr("Select \"A Fusion Matter\" from mission menu."));
			int x5 = Screen.width * 3 / 4 - 166 - 80;
			int y5 = Screen.height / 2 - 67 + 91 - 35 - 30;
			ShowCursorPic(x5, y5, "tut_right", eAnidirection.Right);
			return;
		}
		if (pFlag[1] == 109 && CheckEvent(28, 1))
		{
			UnlockUI();
			ExitUI();
			InitStep(210);
			StartCoroutine("Infection_Event_B");
			CurSceneNumber = eSceneNumber.Infection_Event_B;
			return;
		}
		if (pFlag[1] == 210)
		{
			InitStep(10);
		}
		if (pFlag[1] == 10 && CheckNpcDistance(4000, 20f))
		{
			InitStep(11);
			TimerOn(6);
			return;
		}
		if (pFlag[1] == 11 && pFlag[6] > 1)
		{
			if (CheckNpcDistance(4000, 10f))
			{
				AnimationNpc("idle", 4000);
				AttackNpc(4000);
			}
			TimerOn(6);
		}
		if (pFlag[1] >= 10 && CheckEvent(5, 1))
		{
			EndTask(2254);
			InitStep(13);
			AnimationNpc("stand1", 3000);
			StartCoroutine("Infection_Event_C");
			CurSceneNumber = eSceneNumber.Infection_Event_C;
			return;
		}
		if (pFlag[1] == 13)
		{
			cnOwnAvatarStatus cnOwnAvatarStatus4 = myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			cnOwnAvatarStatus4.iFusionMatter = 0;
			InitStep(15);
			StartCoroutine("Talk_Dexter_3");
			return;
		}
		if (pFlag[1] == 15 && IsInteractNpc(4001))
		{
			StopCoroutine("Talk_Dexter_3");
			VoiceOff();
			InitStep(16);
			SubText2(TextManager.GetStr("Click the \"Warp\" button to exit the lair."));
			int x6 = Screen.width * 3 / 4 - 121 - 80;
			int y6 = Screen.height / 2 - 57 + 50 - 30;
			ShowCursorPic(x6, y6, "tut_right", eAnidirection.Right);
			return;
		}
		if (pFlag[1] == 16 && CheckEvent(33, 1))
		{
			HidePic();
		}
		if (pFlag[1] == 16 && CheckEvent(32, 1))
		{
			cnOwnAvatarStatus cnOwnAvatarStatus5 = myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			cnOwnAvatarStatus5.bInsMap = false;
			InitStep(0);
			InitChapter(5);
			if ((bool)LoopSnd_1)
			{
				UnityEngine.Object.Destroy(LoopSnd_1);
			}
		}
	}

	private IEnumerator NanoPower_Event_A()
	{
		_ = 448;
		_003C_003Ec__CompilerGenerated140 obj = new _003C_003Ec__CompilerGenerated140(0, this);
		return obj;
	}

	private IEnumerator NanoPower_Event_A2()
	{
		_ = 449;
		_003C_003Ec__CompilerGenerated141 obj = new _003C_003Ec__CompilerGenerated141(0, this);
		return obj;
	}

	private IEnumerator NanoPower_Event_B()
	{
		_ = 450;
		_003C_003Ec__CompilerGenerated142 obj = new _003C_003Ec__CompilerGenerated142(0, this);
		return obj;
	}

	private IEnumerator NanoPowerTalk_1()
	{
		_ = 451;
		_003C_003Ec__CompilerGenerated143 obj = new _003C_003Ec__CompilerGenerated143(0, this);
		return obj;
	}

	private void Chapter_07()
	{
		Reporter.Instance().sendTutorialProgress(7, 1);
		if (pFlag[1] == 0)
		{
			AddNpc(907f, 685f, 11f, 2671, 5100);
			AngleNpc(180, 5100);
			AddNpc(908f, 682f, 11f, 2800, 5101);
			AnimationNpc("open", 5101);
			AngleNpc(104, 5101);
			if (localized.local == eLocal.US)
			{
				bDontKill = true;
			}
			else
			{
				bDontKill = false;
			}
			PlayAmbient("TutorialMain_wAmbient_Loop");
			EffectController.PreloadEffect(366);
			InitStep(1);
			StartCoroutine("NanoPower_Event_A");
			CurSceneNumber = eSceneNumber.NanoPower_Event_A;
			return;
		}
		if (pFlag[1] == 1 || (pFlag[1] == 2 && pFlag[6] > 25))
		{
			InitStep(2);
			SubText(TextManager.GetStr("Cross the bridge to escape."));
			TimerOn(6);
			return;
		}
		if (pFlag[1] == 2 && CheckNpcDistance(5100, 28f))
		{
			InitStep(3);
			StartCoroutine("NanoPower_Event_A2");
			CurSceneNumber = eSceneNumber.NanoPower_Event_A2;
			return;
		}
		if (pFlag[1] >= 2 && pFlag[1] < 7 && pFlag[6] > 1)
		{
			AttackNpc(5000);
			TimerOn(6);
		}
		if (pFlag[1] == 3)
		{
			VoiceOut("Computress_Tut59", TextManager.GetSceneText(2, 90), 10f);
			InitStep(4);
			ShowPic(80, Screen.height - 50 - 200, "tut_one");
			ShowCursorPic(Screen.width - 240, Screen.height - 100 - 80, "tut_down", eAnidirection.Down);
			SubText(TextManager.GetStr("Press \"1\" to summon your Buttercup Nano."));
			PushInputFilter();
			AllLockInput();
			LockInput(18, flag: false);
		}
		else if (pFlag[1] == 4 && CheckEvent(13, 1))
		{
			PopInputFilter();
			LockInput(18, flag: false);
			if (localized.local == eLocal.US)
			{
				LockInput(5, flag: false);
			}
			InitStep(6);
			LockInput(6, flag: false);
			TimerOn(6);
			StartCoroutine("NanoPowerTalk_1");
		}
		else if (localized.local != eLocal.US && pFlag[1] == 4 && CheckEvent(5, 1))
		{
			VoiceOut("Computress_Tut62", TextManager.GetSceneText(2, 91), 3f);
			InitStep(7);
			SubText(TextManager.GetStr("Talk to Numbuh Two."));
			LockInput(5, flag: false);
			Transform npc = GetNpc(5100);
			AddEffect(npc.position - Vector3.up, 668, 1f);
			SetWayPoint(npc.position, bBool: true);
		}
		else if (pFlag[1] == 6 && (CheckEvent(5, 1) || CheckEvent(4, 1)))
		{
			if (CheckEvent(4, 1))
			{
				StopCoroutine("NanoPowerTalk_1");
				AnimationNpc("wound", 5000);
			}
			Transform npc2 = GetNpc(5000);
			if (!CheckEvent(5, 1))
			{
				AddEffect(npc2.position + Vector3.up * 3f, 366, 2f);
			}
			VoiceOut("Computress_Tut62", TextManager.GetSceneText(2, 91), 3f);
			InitStep(7);
			SubText(TextManager.GetStr("Talk to Numbuh Two."));
			LockInput(5, flag: false);
			Transform npc3 = GetNpc(5100);
			AddEffect(npc3.position - Vector3.up, 668, 1f);
			SetWayPoint(npc3.position, bBool: true);
		}
		else if (pFlag[1] == 7 && IsInteractNpc(5100))
		{
			ClearEffect();
			SetWayPoint(Vector3.zero, bBool: false);
			ExitUI();
			InitStep(8);
			StartCoroutine("NanoPower_Event_B");
			CurSceneNumber = eSceneNumber.NanoPower_Event_B;
		}
		else if (pFlag[1] == 8)
		{
			InitStep(9);
			ExitTutorial();
		}
	}

	private void SkipEventScene()
	{
		if (CurSceneNumber == eSceneNumber.None || !bEventScene || !ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Jump) || cnSystemMessageManager.IsSysPopUp())
		{
			return;
		}
		switch (CurSceneNumber)
		{
		default:
			return;
		case eSceneNumber.BasicMoveEvent:
		{
			StopCoroutine("BasicMoveEvent");
			AddNpc(541f, 657f, -104f, 2669, 100);
			AddNpc(541f, 653f, -104f, 2670, 101);
			WarpNpc(565, 666, -101, 100);
			WarpNpc(567, 664, -101, 101);
			AngleNpc(230, 100);
			AngleNpc(230, 101);
			AnimationNpc("ready", 100);
			AnimationNpc("ready", 101);
			for (int j = 314; j < 321; j++)
			{
				DeleteNpc(j);
			}
			for (int k = 304; k < 331; k++)
			{
				DeleteNpc(k);
			}
			for (int l = 200; l < 206; l++)
			{
				DeleteNpc(l);
			}
			SubTitle = "";
			break;
		}
		case eSceneNumber.BasicCombatEvent_A:
		{
			StopCoroutine("BasicCombatEvent_A");
			if (localized.local == eLocal.US)
			{
				EquipItem(0, 328, 0);
			}
			else
			{
				cnAvatarStatus cnAvatarStatus2 = myuser.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				if (cnAvatarStatus2.iClass == 2)
				{
					EquipItem(0, 43, 0);
				}
				if (cnAvatarStatus2.iClass == 3)
				{
					EquipItem(0, 328, 0);
				}
				if (cnAvatarStatus2.iClass == 4)
				{
					EquipItem(0, 197, 0);
				}
			}
			AddNpc(569f, 675f, -101f, 2674, 1001);
			AddNpc(570f, 672f, -101f, 2674, 1002);
			AddNpc(571f, 672f, -101f, 2674, 1003);
			AddNpc(564f, 680f, -101f, 2897, 1004);
			AngleNpc(20, 1001);
			AngleNpc(20, 1002);
			AngleNpc(20, 1003);
			AngleNpc(20, 1004);
			Vector3 kPos3 = new Vector3(565.6f, -101f, 679.8f);
			WarpNpc(kPos3, 101);
			Vector3 kPos4 = new Vector3(563.8f, -101f, 674.9f);
			WarpNpc(kPos4, 100);
			AnimationNpc("melee1", 100);
			AnimationNpc("melee1event", 101);
			AngleNpc(180, 100);
			AngleNpc(90, 101);
			cnPlayerCamera playerCamera = PlayerCamera;
			Vector3 kPos5 = new Vector3(575.6f, -98f, 668.2f);
			playerCamera.LookAtPosition(kPos5);
			break;
		}
		case eSceneNumber.BasicCombatEvent_B:
		{
			StopCoroutine("BasicCombatEvent_B");
			DeleteNpc(1004);
			Vector3 kPos = new Vector3(569.3f, -100f, 659.1f);
			WarpNpc(kPos, 101);
			Vector3 kPos2 = new Vector3(564.4f, -101f, 662.3f);
			WarpNpc(kPos2, 100);
			AnimationNpc("melee1", 100);
			AngleNpc(-25, 100);
			AngleNpc(60, 101);
			AnimationNpc("melee1event", 101);
			AddNpc(567f, 658f, -101f, 2675, 1005);
			AngleNpc(197, 1005);
			break;
		}
		case eSceneNumber.BasicCombatEvent_C:
		{
			StopCoroutine("BasicCombatEvent_C");
			bPanScene = false;
			DeleteNpc(1005);
			DeleteNpc(100);
			DeleteNpc(101);
			Transform transform3 = myuser.transform;
			Vector3 position2 = new Vector3(566f, -101f, 665f);
			transform3.position = position2;
			InitStep(0);
			InitChapter(2);
			for (int i = 0; i < 8; i++)
			{
				PanTexture[i] = null;
			}
			break;
		}
		case eSceneNumber.Infection_Event_A:
			StopCoroutine("Infection_Event_A");
			DeleteNpc(1012);
			break;
		case eSceneNumber.Infection_Event_B:
		{
			StopCoroutine("Infection_Event_B");
			DeleteNpc(3000);
			AddNpc(563f, 967f, -133f, 2678, 4000);
			AngleNpc(266, 4000);
			Transform npc = GetNpc(4000);
			Transform transform = AddNpc(562f, 967f, -133f, 2902, 3000);
			transform.SendMessage("SetAngle", npc);
			AnimationNpc("melee1event", 3000);
			npc.SendMessage("SetAngle", transform);
			AnimationNpc("melee1", 4000);
			Transform transform2 = myuser.transform;
			Vector3 position = new Vector3(588.4f, -133.5f, 983.8f);
			transform2.position = position;
			break;
		}
		case eSceneNumber.Infection_Event_C:
			StopCoroutine("Infection_Event_C");
			EquipNano(1, 1, 0);
			AddNpc(558f, 949f, -133f, 2696, 4001);
			AngleNpc(-132, 4001);
			DeleteNpc(3000);
			DeleteNpc(4000);
			if ((bool)pNewNano)
			{
				UnityEngine.Object.Destroy(pNewNano);
			}
			if (LoopSnd_1 == null)
			{
				LoopSnd_1 = LoopSound("LairCollapse_Quake_LOOP");
			}
			break;
		case eSceneNumber.NanoPower_Event_A:
			StopCoroutine("NanoPower_Event_A");
			AngleNpc(180, 5100);
			AnimationNpc("worry", 5100);
			DeleteNpc(2);
			if ((bool)LoopSnd_1)
			{
				UnityEngine.Object.Destroy(LoopSnd_1);
			}
			break;
		case eSceneNumber.NanoPower_Event_A2:
		{
			StopCoroutine("NanoPower_Event_A2");
			AddNpc(907f, 710f, 12f, 2677, 5000);
			AngleNpc(183, 5000);
			cnPlayerCamera cnPlayerCamera2 = Camera.main.GetComponent(typeof(cnPlayerCamera)) as cnPlayerCamera;
			cnPlayerCamera2.ShowOwnTarget();
			break;
		}
		case eSceneNumber.NanoPower_Event_B:
			StopCoroutine("NanoPower_Event_B");
			if ((bool)LoopSnd_1)
			{
				UnityEngine.Object.Destroy(LoopSnd_1);
			}
			bFadeIn = true;
			fFadeAlpha = 1f;
			DeleteNpc(5100);
			DeleteNpc(5101);
			break;
		case eSceneNumber.Infection_Event_D:
			return;
		}
		ClearEffect();
		VoiceOff();
		Pop_ShowHUD();
		PlayBGM("none", bLoop: false);
		SoundUtil.SetPlayer(myuser.transform);
		bEventScene = false;
		userani.AvatarStandForce();
		PlayerCamera.pCustomControll = null;
		bFadeIn = false;
		CinematicScreenFalg = false;
		if (CurSceneNumber != eSceneNumber.NanoPower_Event_B)
		{
			cnEvent cnEvent2 = new cnEvent(2, 15);
			cnEvent2[0] = eFadeType.In;
			cnEvent.SendEvent(cnEvent2);
		}
		else
		{
			bFadeIn = true;
			fFadeAlpha = 1f;
		}
	}
}

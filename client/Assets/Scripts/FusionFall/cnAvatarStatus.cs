using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class cnAvatarStatus : MonoBehaviour
{
	public enum MoveType
	{
		None,
		EpZipline,
		EpLauncher,
		BroomStick,
		EpSlope,
		Dash,
		Skill,
		EpRope
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated151 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated739
		{
			internal GameObject _003C620_003Ago_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated740
		{
			internal SoundShotManager _003C621_003Asm_003E;
		}

		internal AssetLoader.ResultHolder _003C152_003Arh_003E;

		internal string _003C152_003Aname_003E;

		internal cnAvatarStatus _003C152_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated740 _003C152_003Ascope621_003E;

		internal _003C_003Ec__CompilerGenerated739 _003C152_003Ascope620_003E;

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

		public _003C_003Ec__CompilerGenerated151(int _0024PC, cnAvatarStatus parent)
		{
			this._0024PC = _0024PC;
			_003C152_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C152_003Arh_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad(_003C152_003Aname_003E, typeof(AudioClip), _003C152_003Arh_003E);
					_0024PC = 1;
					return true;
				case 1:
					if (_003C152_003Arh_003E.result == null)
					{
						_0024PC = -1;
						break;
					}
					if (_003C152_003A_003C_003ETHIS_003E.gameObject == null)
					{
						_0024PC = -1;
						break;
					}
					_ = 616;
					_003C152_003Ascope620_003E = new _003C_003Ec__CompilerGenerated739();
					_003C152_003Ascope620_003E._003C620_003Ago_003E = new GameObject("SFXSound " + _003C152_003Aname_003E);
					_003C152_003Ascope620_003E._003C620_003Ago_003E.AddComponent(typeof(AudioSource));
					_003C152_003Ascope620_003E._003C620_003Ago_003E.tag = "SFXSound";
					_003C152_003Ascope620_003E._003C620_003Ago_003E.GetComponent<AudioSource>().playOnAwake = false;
					_003C152_003Ascope620_003E._003C620_003Ago_003E.GetComponent<AudioSource>().loop = false;
					_003C152_003Ascope620_003E._003C620_003Ago_003E.AddComponent(typeof(SoundShotManager));
					_003C152_003Ascope620_003E._003C620_003Ago_003E.transform.position = _003C152_003A_003C_003ETHIS_003E.transform.position;
					_003C152_003Ascope620_003E._003C620_003Ago_003E.GetComponent<AudioSource>().volume = cnOption.soundOption.GetSFXVolume();
					Compat25.SetRolloffFactor(_003C152_003Ascope620_003E._003C620_003Ago_003E.GetComponent<AudioSource>(), 0.1f);
					_003C152_003Ascope620_003E._003C620_003Ago_003E.transform.parent = _003C152_003A_003C_003ETHIS_003E.transform;
					_003C152_003Ascope620_003E._003C620_003Ago_003E.GetComponent<AudioSource>().clip = (AudioClip)_003C152_003Arh_003E.result;
					_003C152_003Ascope620_003E._003C620_003Ago_003E.GetComponent<AudioSource>().Play();
					_ = 617;
					_003C152_003Ascope621_003E = new _003C_003Ec__CompilerGenerated740();
					_003C152_003Ascope621_003E._003C621_003Asm_003E = _003C152_003Ascope620_003E._003C620_003Ago_003E.GetComponent(typeof(SoundShotManager)) as SoundShotManager;
					if ((bool)_003C152_003Ascope621_003E._003C621_003Asm_003E)
					{
						_003C152_003Ascope621_003E._003C621_003Asm_003E.bPlay = true;
					}
					SoundUtil.IncSndCount(_003C152_003Ascope620_003E._003C620_003Ago_003E);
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
	private class _003C_003Ec__CompilerGenerated152 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated741
		{
			internal int _003C622_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated742
		{
			internal int _003C623_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated743
		{
			internal AssetLoader.ResultHolder _003C624_003Arh1_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated744
		{
			internal AssetLoader.ResultHolder _003C625_003Arh2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated745
		{
			internal AssetLoader.ResultHolder _003C626_003Arh4_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated746
		{
			internal int _003C627_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated747
		{
			internal int _003C628_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated748
		{
			internal Transform _003C629_003At_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated749
		{
			internal ActorShadowCaster _003C630_003Ashadow_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated750
		{
			internal cnAvatarThirdPersonMove _003C631_003Amove_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated751
		{
			internal UserMoveController _003C632_003Aumv_003E;
		}

		internal cnAvatarStatus _003C153_003A_003C_003ETHIS_003E;

		internal cnAvatarAttack _003C153_003Aattack_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated750 _003C153_003Ascope631_003E;

		internal _003C_003Ec__CompilerGenerated741 _003C153_003Ascope622_003E;

		internal _003C_003Ec__CompilerGenerated748 _003C153_003Ascope629_003E;

		internal _003C_003Ec__CompilerGenerated745 _003C153_003Ascope626_003E;

		internal _003C_003Ec__CompilerGenerated751 _003C153_003Ascope632_003E;

		internal _003C_003Ec__CompilerGenerated743 _003C153_003Ascope624_003E;

		internal _003C_003Ec__CompilerGenerated749 _003C153_003Ascope630_003E;

		internal _003C_003Ec__CompilerGenerated746 _003C153_003Ascope627_003E;

		internal _003C_003Ec__CompilerGenerated747 _003C153_003Ascope628_003E;

		internal _003C_003Ec__CompilerGenerated742 _003C153_003Ascope623_003E;

		internal _003C_003Ec__CompilerGenerated744 _003C153_003Ascope625_003E;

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

		public _003C_003Ec__CompilerGenerated152(int _0024PC, cnAvatarStatus parent)
		{
			this._0024PC = _0024PC;
			_003C153_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C153_003Aattack_003E = _003C153_003A_003C_003ETHIS_003E.GetComponent(typeof(cnAvatarAttack)) as cnAvatarAttack;
					if (localized.WpnOverheat == eWpnOverheat.eUse && _003C153_003Aattack_003E != null)
					{
						_003C153_003Aattack_003E.ClearColor();
					}
					_003C153_003A_003C_003ETHIS_003E.bLoadComplete = false;
					goto case 1;
				case 1:
					if (_003C153_003A_003C_003ETHIS_003E.bSetAvatarLook)
					{
						_0024current = new WaitForSeconds(1f);
						_0024PC = 1;
						break;
					}
					_003C153_003A_003C_003ETHIS_003E.bSetAvatarLook = true;
					if (_003C153_003A_003C_003ETHIS_003E.actorSkin != null)
					{
						_003C153_003A_003C_003ETHIS_003E.actorSkin.clothes = new GameObject[11];
						_003C153_003A_003C_003ETHIS_003E.actorSkin.primaryTextures = new Texture[11];
						_003C153_003A_003C_003ETHIS_003E.actorSkin.secondaryTextures = new Texture[11];
						if (_003C153_003A_003C_003ETHIS_003E.iGender == 1)
						{
							_003C153_003A_003C_003ETHIS_003E.actorSkin.female = false;
						}
						else if (_003C153_003A_003C_003ETHIS_003E.iGender == 2)
						{
							_003C153_003A_003C_003ETHIS_003E.actorSkin.female = true;
						}
					}
					_003C153_003A_003C_003ETHIS_003E.actorSkin.mMainTexture = UserContainer.GetMainSpec();
					_003C153_003A_003C_003ETHIS_003E.actorSkin.mSubTexture = UserContainer.GetSubSpec();
					_ = 618;
					_003C153_003Ascope622_003E = new _003C_003Ec__CompilerGenerated741();
					_003C153_003Ascope622_003E._003C622_003Ai_003E = 0;
					while (_003C153_003Ascope622_003E._003C622_003Ai_003E < 11)
					{
						_003C153_003A_003C_003ETHIS_003E.clothname[_003C153_003Ascope622_003E._003C622_003Ai_003E] = "";
						_003C153_003A_003C_003ETHIS_003E.primaryname[_003C153_003Ascope622_003E._003C622_003Ai_003E] = "";
						_003C153_003A_003C_003ETHIS_003E.secondname[_003C153_003Ascope622_003E._003C622_003Ai_003E] = "";
						_003C153_003Ascope622_003E._003C622_003Ai_003E++;
					}
					_ = 619;
					_003C153_003Ascope623_003E = new _003C_003Ec__CompilerGenerated742();
					_003C153_003Ascope623_003E._003C623_003Ai_003E = 0;
					while (_003C153_003Ascope623_003E._003C623_003Ai_003E < 6)
					{
						_003C153_003A_003C_003ETHIS_003E.partname[_003C153_003Ascope623_003E._003C623_003Ai_003E] = "";
						_003C153_003A_003C_003ETHIS_003E.mainname[_003C153_003Ascope623_003E._003C623_003Ai_003E] = "";
						_003C153_003A_003C_003ETHIS_003E.subname[_003C153_003Ascope623_003E._003C623_003Ai_003E] = "";
						_003C153_003Ascope623_003E._003C623_003Ai_003E++;
					}
					_003C153_003A_003C_003ETHIS_003E.SetAvatarLookLoad(3, _003C153_003A_003C_003ETHIS_003E.iSkinFaceStyle, 1, bLoad: false);
					_003C153_003A_003C_003ETHIS_003E.SetAvatarLookLoad(0, _003C153_003A_003C_003ETHIS_003E.iHairStyle, 1, bLoad: false);
					_003C153_003A_003C_003ETHIS_003E.SetAvatarLookLoad(6, _003C153_003A_003C_003ETHIS_003E.iEquipSlot[2], 1, bLoad: false);
					_003C153_003A_003C_003ETHIS_003E.SetAvatarLookLoad(5, _003C153_003A_003C_003ETHIS_003E.iEquipSlot[1], 1, bLoad: false);
					_003C153_003A_003C_003ETHIS_003E.SetAvatarLookLoad(7, _003C153_003A_003C_003ETHIS_003E.iEquipSlot[3], 1, bLoad: false);
					_003C153_003A_003C_003ETHIS_003E.SetAvatarLookLoad(11, _003C153_003A_003C_003ETHIS_003E.iEquipSlot[0], 1, bLoad: false);
					_003C153_003A_003C_003ETHIS_003E.SetAvatarLookLoad(9, _003C153_003A_003C_003ETHIS_003E.iEquipSlot[6], 1, bLoad: false);
					_003C153_003A_003C_003ETHIS_003E.SetAvatarLookLoad(8, _003C153_003A_003C_003ETHIS_003E.iEquipSlot[5], 1, bLoad: false);
					_003C153_003A_003C_003ETHIS_003E.SetAvatarLookLoad(10, _003C153_003A_003C_003ETHIS_003E.iEquipSlot[4], 1, bLoad: false);
					_003C153_003A_003C_003ETHIS_003E.LoadZiplineObject();
					if (_003C153_003A_003C_003ETHIS_003E == null)
					{
						_0024PC = -1;
						goto default;
					}
					_ = 620;
					_003C153_003Ascope624_003E = new _003C_003Ec__CompilerGenerated743();
					_003C153_003Ascope624_003E._003C624_003Arh1_003E = new AssetLoader.ResultHolder();
					_ = 621;
					_003C153_003Ascope625_003E = new _003C_003Ec__CompilerGenerated744();
					_003C153_003Ascope625_003E._003C625_003Arh2_003E = new AssetLoader.ResultHolder();
					_ = 622;
					_003C153_003Ascope626_003E = new _003C_003Ec__CompilerGenerated745();
					_003C153_003Ascope626_003E._003C626_003Arh4_003E = new AssetLoader.ResultHolder();
					_ = 623;
					_003C153_003Ascope627_003E = new _003C_003Ec__CompilerGenerated746();
					_003C153_003Ascope627_003E._003C627_003Ai_003E = 0;
					goto IL_06ce;
				case 2:
					if (_003C153_003A_003C_003ETHIS_003E.primaryname[_003C153_003Ascope627_003E._003C627_003Ai_003E].Length > 0)
					{
						_0024current = AssetLoader.RequestLoad(_003C153_003A_003C_003ETHIS_003E.primaryname[_003C153_003Ascope627_003E._003C627_003Ai_003E], typeof(Texture), _003C153_003Ascope625_003E._003C625_003Arh2_003E);
						_0024PC = 3;
						break;
					}
					goto case 3;
				case 3:
					if (_003C153_003A_003C_003ETHIS_003E.secondname[_003C153_003Ascope627_003E._003C627_003Ai_003E].Length > 0)
					{
						_0024current = AssetLoader.RequestLoad(_003C153_003A_003C_003ETHIS_003E.secondname[_003C153_003Ascope627_003E._003C627_003Ai_003E], typeof(Texture), _003C153_003Ascope626_003E._003C626_003Arh4_003E);
						_0024PC = 4;
						break;
					}
					goto case 4;
				case 4:
					if (_003C153_003A_003C_003ETHIS_003E == null)
					{
						_0024PC = -1;
						goto default;
					}
					if (_003C153_003A_003C_003ETHIS_003E.clothname[_003C153_003Ascope627_003E._003C627_003Ai_003E].Length > 0)
					{
						_003C153_003A_003C_003ETHIS_003E.actorSkin.clothes[_003C153_003Ascope627_003E._003C627_003Ai_003E] = _003C153_003Ascope624_003E._003C624_003Arh1_003E.result as GameObject;
					}
					if (_003C153_003A_003C_003ETHIS_003E.primaryname[_003C153_003Ascope627_003E._003C627_003Ai_003E].Length > 0)
					{
						_003C153_003A_003C_003ETHIS_003E.actorSkin.primaryTextures[_003C153_003Ascope627_003E._003C627_003Ai_003E] = _003C153_003Ascope625_003E._003C625_003Arh2_003E.result as Texture;
					}
					if (_003C153_003A_003C_003ETHIS_003E.secondname[_003C153_003Ascope627_003E._003C627_003Ai_003E].Length > 0)
					{
						_003C153_003A_003C_003ETHIS_003E.actorSkin.secondaryTextures[_003C153_003Ascope627_003E._003C627_003Ai_003E] = _003C153_003Ascope626_003E._003C626_003Arh4_003E.result as Texture;
					}
					_003C153_003Ascope627_003E._003C627_003Ai_003E++;
					goto IL_06ce;
				case 5:
					if (_003C153_003A_003C_003ETHIS_003E.mainname[_003C153_003Ascope628_003E._003C628_003Ai_003E].Length > 0)
					{
						_0024current = AssetLoader.RequestLoad(_003C153_003A_003C_003ETHIS_003E.mainname[_003C153_003Ascope628_003E._003C628_003Ai_003E], typeof(Texture), _003C153_003Ascope625_003E._003C625_003Arh2_003E);
						_0024PC = 6;
						break;
					}
					goto case 6;
				case 6:
					if (_003C153_003A_003C_003ETHIS_003E.subname[_003C153_003Ascope628_003E._003C628_003Ai_003E].Length > 0)
					{
						_0024current = AssetLoader.RequestLoad(_003C153_003A_003C_003ETHIS_003E.subname[_003C153_003Ascope628_003E._003C628_003Ai_003E], typeof(Texture), _003C153_003Ascope626_003E._003C626_003Arh4_003E);
						_0024PC = 7;
						break;
					}
					goto case 7;
				case 7:
					if (_003C153_003A_003C_003ETHIS_003E == null)
					{
						_0024PC = -1;
						goto default;
					}
					if (_003C153_003A_003C_003ETHIS_003E.partname[_003C153_003Ascope628_003E._003C628_003Ai_003E].Length > 0)
					{
						_003C153_003A_003C_003ETHIS_003E.actorSkin.AttachObject[_003C153_003Ascope628_003E._003C628_003Ai_003E] = _003C153_003Ascope624_003E._003C624_003Arh1_003E.result as GameObject;
					}
					if (_003C153_003A_003C_003ETHIS_003E.mainname[_003C153_003Ascope628_003E._003C628_003Ai_003E].Length > 0)
					{
						_003C153_003A_003C_003ETHIS_003E.actorSkin.Mains[_003C153_003Ascope628_003E._003C628_003Ai_003E] = _003C153_003Ascope625_003E._003C625_003Arh2_003E.result as Texture;
					}
					if (_003C153_003A_003C_003ETHIS_003E.subname[_003C153_003Ascope628_003E._003C628_003Ai_003E].Length > 0)
					{
						_003C153_003A_003C_003ETHIS_003E.actorSkin.Subs[_003C153_003Ascope628_003E._003C628_003Ai_003E] = _003C153_003Ascope626_003E._003C626_003Arh4_003E.result as Texture;
					}
					_003C153_003Ascope628_003E._003C628_003Ai_003E++;
					goto IL_0994;
				default:
					{
						return false;
					}
					IL_06ce:
					if (_003C153_003Ascope627_003E._003C627_003Ai_003E < 11)
					{
						_003C153_003Ascope624_003E._003C624_003Arh1_003E.result = null;
						_003C153_003Ascope625_003E._003C625_003Arh2_003E.result = null;
						_003C153_003Ascope626_003E._003C626_003Arh4_003E.result = null;
						if (_003C153_003A_003C_003ETHIS_003E.clothname[_003C153_003Ascope627_003E._003C627_003Ai_003E].Length > 0)
						{
							_0024current = AssetLoader.RequestLoad(_003C153_003A_003C_003ETHIS_003E.clothname[_003C153_003Ascope627_003E._003C627_003Ai_003E], typeof(GameObject), _003C153_003Ascope624_003E._003C624_003Arh1_003E);
							_0024PC = 2;
							break;
						}
						goto case 2;
					}
					_ = 624;
					_003C153_003Ascope628_003E = new _003C_003Ec__CompilerGenerated747();
					_003C153_003Ascope628_003E._003C628_003Ai_003E = 0;
					goto IL_0994;
					IL_0994:
					if (_003C153_003Ascope628_003E._003C628_003Ai_003E < 6)
					{
						_003C153_003Ascope624_003E._003C624_003Arh1_003E.result = null;
						_003C153_003Ascope625_003E._003C625_003Arh2_003E.result = null;
						_003C153_003Ascope626_003E._003C626_003Arh4_003E.result = null;
						if (_003C153_003A_003C_003ETHIS_003E.partname[_003C153_003Ascope628_003E._003C628_003Ai_003E].Length > 0)
						{
							_0024current = AssetLoader.RequestLoad(_003C153_003A_003C_003ETHIS_003E.partname[_003C153_003Ascope628_003E._003C628_003Ai_003E], typeof(GameObject), _003C153_003Ascope624_003E._003C624_003Arh1_003E);
							_0024PC = 5;
							break;
						}
						goto case 5;
					}
					if (_003C153_003A_003C_003ETHIS_003E == null)
					{
						_0024PC = -1;
					}
					else
					{
						_003C153_003A_003C_003ETHIS_003E.actorSkin.Generate();
						_003C153_003A_003C_003ETHIS_003E.actorSkin.height = 1f - (float)_003C153_003A_003C_003ETHIS_003E.iHeightType / 4f;
						_003C153_003A_003C_003ETHIS_003E.actorSkin.shape = (float)_003C153_003A_003C_003ETHIS_003E.iShapeType / 2f;
						_003C153_003A_003C_003ETHIS_003E.actorSkin.SetNewShape();
						_003C153_003A_003C_003ETHIS_003E.bLoadComplete = true;
						_003C153_003A_003C_003ETHIS_003E.bFirstSetting = true;
						SwordTrailUtility.SetSwordTrails(_003C153_003A_003C_003ETHIS_003E.transform, "Stag", emitFromStart: false);
						_003C153_003A_003C_003ETHIS_003E.bSetAvatarLook = false;
						_ = 625;
						_003C153_003Ascope629_003E = new _003C_003Ec__CompilerGenerated748();
						_003C153_003Ascope629_003E._003C629_003At_003E = _003C153_003A_003C_003ETHIS_003E.transform.Find("shadow");
						_ = 626;
						_003C153_003Ascope630_003E = new _003C_003Ec__CompilerGenerated749();
						_003C153_003Ascope630_003E._003C630_003Ashadow_003E = null;
						if (_003C153_003Ascope629_003E._003C629_003At_003E != null)
						{
							_003C153_003Ascope630_003E._003C630_003Ashadow_003E = _003C153_003A_003C_003ETHIS_003E.transform.Find("shadow").GetComponent(typeof(ActorShadowCaster)) as ActorShadowCaster;
						}
						if ((bool)_003C153_003Ascope630_003E._003C630_003Ashadow_003E)
						{
							_003C153_003Ascope630_003E._003C630_003Ashadow_003E.RegisterModelReady();
							_003C153_003Ascope630_003E._003C630_003Ashadow_003E.bAutoUpdate = false;
							_ = 627;
							_003C153_003Ascope631_003E = new _003C_003Ec__CompilerGenerated750();
							_003C153_003Ascope631_003E._003C631_003Amove_003E = _003C153_003A_003C_003ETHIS_003E.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
							if ((bool)_003C153_003Ascope631_003E._003C631_003Amove_003E)
							{
								_003C153_003Ascope630_003E._003C630_003Ashadow_003E.maxDistance = 15f;
								_003C153_003Ascope631_003E._003C631_003Amove_003E.shadow = _003C153_003Ascope630_003E._003C630_003Ashadow_003E;
							}
							_ = 628;
							_003C153_003Ascope632_003E = new _003C_003Ec__CompilerGenerated751();
							_003C153_003Ascope632_003E._003C632_003Aumv_003E = _003C153_003A_003C_003ETHIS_003E.GetComponent(typeof(UserMoveController)) as UserMoveController;
							if ((bool)_003C153_003Ascope632_003E._003C632_003Aumv_003E)
							{
								_003C153_003Ascope632_003E._003C632_003Aumv_003E.shadow = _003C153_003Ascope630_003E._003C630_003Ashadow_003E;
							}
						}
						_003C153_003A_003C_003ETHIS_003E.container = null;
						_0024PC = -1;
					}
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
			case 6:
			case 7:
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
	private class _003C_003Ec__CompilerGenerated153 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated752
		{
			internal int _003C633_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated753
		{
			internal int _003C634_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated754
		{
			internal AssetLoader.ResultHolder _003C635_003Arh1_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated755
		{
			internal AssetLoader.ResultHolder _003C636_003Arh2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated756
		{
			internal AssetLoader.ResultHolder _003C637_003Arh4_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated757
		{
			internal int _003C638_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated758
		{
			internal int _003C639_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated759
		{
			internal Transform _003C640_003At_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated760
		{
			internal ActorShadowCaster _003C641_003Ashadow_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated761
		{
			internal Status _003C642_003Ast_003E;
		}

		internal cnAvatarStatus _003C154_003A_003C_003ETHIS_003E;

		internal cnAvatarAttack _003C154_003Aattack_003E;

		internal int _003C154_003AiPart_003E;

		internal int _003C154_003AiItemID_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated757 _003C154_003Ascope638_003E;

		internal _003C_003Ec__CompilerGenerated756 _003C154_003Ascope637_003E;

		internal _003C_003Ec__CompilerGenerated754 _003C154_003Ascope635_003E;

		internal _003C_003Ec__CompilerGenerated760 _003C154_003Ascope641_003E;

		internal _003C_003Ec__CompilerGenerated752 _003C154_003Ascope633_003E;

		internal _003C_003Ec__CompilerGenerated758 _003C154_003Ascope639_003E;

		internal _003C_003Ec__CompilerGenerated755 _003C154_003Ascope636_003E;

		internal _003C_003Ec__CompilerGenerated761 _003C154_003Ascope642_003E;

		internal _003C_003Ec__CompilerGenerated753 _003C154_003Ascope634_003E;

		internal _003C_003Ec__CompilerGenerated759 _003C154_003Ascope640_003E;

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

		public _003C_003Ec__CompilerGenerated153(int _0024PC, cnAvatarStatus parent)
		{
			this._0024PC = _0024PC;
			_003C154_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C154_003Aattack_003E = _003C154_003A_003C_003ETHIS_003E.GetComponent(typeof(cnAvatarAttack)) as cnAvatarAttack;
					if (localized.WpnOverheat == eWpnOverheat.eUse && _003C154_003Aattack_003E != null)
					{
						_003C154_003Aattack_003E.ClearColor();
					}
					goto case 1;
				case 1:
					if (_003C154_003A_003C_003ETHIS_003E.bSetAvatarLook && !_003C154_003A_003C_003ETHIS_003E.bFirstSetting)
					{
						_0024current = new WaitForSeconds(1f);
						_0024PC = 1;
						break;
					}
					_ = 629;
					_003C154_003Ascope633_003E = new _003C_003Ec__CompilerGenerated752();
					_003C154_003Ascope633_003E._003C633_003Ai_003E = 0;
					while (_003C154_003Ascope633_003E._003C633_003Ai_003E < 11)
					{
						_003C154_003A_003C_003ETHIS_003E.ClearCloth(_003C154_003Ascope633_003E._003C633_003Ai_003E);
						_003C154_003Ascope633_003E._003C633_003Ai_003E++;
					}
					_ = 630;
					_003C154_003Ascope634_003E = new _003C_003Ec__CompilerGenerated753();
					_003C154_003Ascope634_003E._003C634_003Ai_003E = 0;
					while (_003C154_003Ascope634_003E._003C634_003Ai_003E < 6)
					{
						_003C154_003A_003C_003ETHIS_003E.ClearAttach(_003C154_003Ascope634_003E._003C634_003Ai_003E);
						_003C154_003Ascope634_003E._003C634_003Ai_003E++;
					}
					_003C154_003A_003C_003ETHIS_003E.bSetAvatarLook = true;
					_003C154_003A_003C_003ETHIS_003E.SetAvatarLookLoad(_003C154_003AiPart_003E, _003C154_003AiItemID_003E, 1, bLoad: false);
					_ = 631;
					_003C154_003Ascope635_003E = new _003C_003Ec__CompilerGenerated754();
					_003C154_003Ascope635_003E._003C635_003Arh1_003E = new AssetLoader.ResultHolder();
					_ = 632;
					_003C154_003Ascope636_003E = new _003C_003Ec__CompilerGenerated755();
					_003C154_003Ascope636_003E._003C636_003Arh2_003E = new AssetLoader.ResultHolder();
					_ = 633;
					_003C154_003Ascope637_003E = new _003C_003Ec__CompilerGenerated756();
					_003C154_003Ascope637_003E._003C637_003Arh4_003E = new AssetLoader.ResultHolder();
					_ = 634;
					_003C154_003Ascope638_003E = new _003C_003Ec__CompilerGenerated757();
					_003C154_003Ascope638_003E._003C638_003Ai_003E = 0;
					goto IL_0487;
				case 2:
					if (_003C154_003A_003C_003ETHIS_003E.primaryname[_003C154_003Ascope638_003E._003C638_003Ai_003E].Length > 0)
					{
						_0024current = AssetLoader.RequestLoad(_003C154_003A_003C_003ETHIS_003E.primaryname[_003C154_003Ascope638_003E._003C638_003Ai_003E], typeof(Texture), _003C154_003Ascope636_003E._003C636_003Arh2_003E);
						_0024PC = 3;
						break;
					}
					goto case 3;
				case 3:
					if (_003C154_003A_003C_003ETHIS_003E.secondname[_003C154_003Ascope638_003E._003C638_003Ai_003E].Length > 0)
					{
						_0024current = AssetLoader.RequestLoad(_003C154_003A_003C_003ETHIS_003E.secondname[_003C154_003Ascope638_003E._003C638_003Ai_003E], typeof(Texture), _003C154_003Ascope637_003E._003C637_003Arh4_003E);
						_0024PC = 4;
						break;
					}
					goto case 4;
				case 4:
					if (_003C154_003A_003C_003ETHIS_003E == null)
					{
						_0024PC = -1;
						goto default;
					}
					if (_003C154_003A_003C_003ETHIS_003E.clothname[_003C154_003Ascope638_003E._003C638_003Ai_003E].Length > 0)
					{
						_003C154_003A_003C_003ETHIS_003E.actorSkin.clothes[_003C154_003Ascope638_003E._003C638_003Ai_003E] = _003C154_003Ascope635_003E._003C635_003Arh1_003E.result as GameObject;
					}
					if (_003C154_003A_003C_003ETHIS_003E.primaryname[_003C154_003Ascope638_003E._003C638_003Ai_003E].Length > 0)
					{
						_003C154_003A_003C_003ETHIS_003E.actorSkin.primaryTextures[_003C154_003Ascope638_003E._003C638_003Ai_003E] = _003C154_003Ascope636_003E._003C636_003Arh2_003E.result as Texture;
					}
					if (_003C154_003A_003C_003ETHIS_003E.secondname[_003C154_003Ascope638_003E._003C638_003Ai_003E].Length > 0)
					{
						_003C154_003A_003C_003ETHIS_003E.actorSkin.secondaryTextures[_003C154_003Ascope638_003E._003C638_003Ai_003E] = _003C154_003Ascope637_003E._003C637_003Arh4_003E.result as Texture;
					}
					_003C154_003Ascope638_003E._003C638_003Ai_003E++;
					goto IL_0487;
				case 5:
					if (_003C154_003A_003C_003ETHIS_003E.mainname[_003C154_003Ascope639_003E._003C639_003Ai_003E].Length > 0)
					{
						_0024current = AssetLoader.RequestLoad(_003C154_003A_003C_003ETHIS_003E.mainname[_003C154_003Ascope639_003E._003C639_003Ai_003E], typeof(Texture), _003C154_003Ascope636_003E._003C636_003Arh2_003E);
						_0024PC = 6;
						break;
					}
					goto case 6;
				case 6:
					if (_003C154_003A_003C_003ETHIS_003E.subname[_003C154_003Ascope639_003E._003C639_003Ai_003E].Length > 0)
					{
						_0024current = AssetLoader.RequestLoad(_003C154_003A_003C_003ETHIS_003E.subname[_003C154_003Ascope639_003E._003C639_003Ai_003E], typeof(Texture), _003C154_003Ascope637_003E._003C637_003Arh4_003E);
						_0024PC = 7;
						break;
					}
					goto case 7;
				case 7:
					if (_003C154_003A_003C_003ETHIS_003E == null)
					{
						_0024PC = -1;
						goto default;
					}
					if (_003C154_003A_003C_003ETHIS_003E.partname[_003C154_003Ascope639_003E._003C639_003Ai_003E].Length > 0)
					{
						_003C154_003A_003C_003ETHIS_003E.actorSkin.AttachObject[_003C154_003Ascope639_003E._003C639_003Ai_003E] = _003C154_003Ascope635_003E._003C635_003Arh1_003E.result as GameObject;
					}
					if (_003C154_003A_003C_003ETHIS_003E.mainname[_003C154_003Ascope639_003E._003C639_003Ai_003E].Length > 0)
					{
						_003C154_003A_003C_003ETHIS_003E.actorSkin.Mains[_003C154_003Ascope639_003E._003C639_003Ai_003E] = _003C154_003Ascope636_003E._003C636_003Arh2_003E.result as Texture;
					}
					if (_003C154_003A_003C_003ETHIS_003E.subname[_003C154_003Ascope639_003E._003C639_003Ai_003E].Length > 0)
					{
						_003C154_003A_003C_003ETHIS_003E.actorSkin.Subs[_003C154_003Ascope639_003E._003C639_003Ai_003E] = _003C154_003Ascope637_003E._003C637_003Arh4_003E.result as Texture;
					}
					_003C154_003Ascope639_003E._003C639_003Ai_003E++;
					goto IL_074d;
				default:
					{
						return false;
					}
					IL_0487:
					if (_003C154_003Ascope638_003E._003C638_003Ai_003E < 11)
					{
						_003C154_003Ascope635_003E._003C635_003Arh1_003E.result = null;
						_003C154_003Ascope636_003E._003C636_003Arh2_003E.result = null;
						_003C154_003Ascope637_003E._003C637_003Arh4_003E.result = null;
						if (_003C154_003A_003C_003ETHIS_003E.clothname[_003C154_003Ascope638_003E._003C638_003Ai_003E].Length > 0)
						{
							_0024current = AssetLoader.RequestLoad(_003C154_003A_003C_003ETHIS_003E.clothname[_003C154_003Ascope638_003E._003C638_003Ai_003E], typeof(GameObject), _003C154_003Ascope635_003E._003C635_003Arh1_003E);
							_0024PC = 2;
							break;
						}
						goto case 2;
					}
					_ = 635;
					_003C154_003Ascope639_003E = new _003C_003Ec__CompilerGenerated758();
					_003C154_003Ascope639_003E._003C639_003Ai_003E = 0;
					goto IL_074d;
					IL_074d:
					if (_003C154_003Ascope639_003E._003C639_003Ai_003E < 6)
					{
						_003C154_003Ascope635_003E._003C635_003Arh1_003E.result = null;
						_003C154_003Ascope636_003E._003C636_003Arh2_003E.result = null;
						_003C154_003Ascope637_003E._003C637_003Arh4_003E.result = null;
						if (_003C154_003A_003C_003ETHIS_003E.partname[_003C154_003Ascope639_003E._003C639_003Ai_003E].Length > 0)
						{
							_0024current = AssetLoader.RequestLoad(_003C154_003A_003C_003ETHIS_003E.partname[_003C154_003Ascope639_003E._003C639_003Ai_003E], typeof(GameObject), _003C154_003Ascope635_003E._003C635_003Arh1_003E);
							_0024PC = 5;
							break;
						}
						goto case 5;
					}
					if (_003C154_003A_003C_003ETHIS_003E == null)
					{
						_0024PC = -1;
					}
					else
					{
						_003C154_003A_003C_003ETHIS_003E.actorSkin.Generate();
						SwordTrailUtility.SetSwordTrails(_003C154_003A_003C_003ETHIS_003E.transform, "Stag", emitFromStart: false);
						_003C154_003A_003C_003ETHIS_003E.bSetAvatarLook = false;
						_ = 636;
						_003C154_003Ascope640_003E = new _003C_003Ec__CompilerGenerated759();
						_003C154_003Ascope640_003E._003C640_003At_003E = _003C154_003A_003C_003ETHIS_003E.transform.Find("shadow");
						_ = 637;
						_003C154_003Ascope641_003E = new _003C_003Ec__CompilerGenerated760();
						_003C154_003Ascope641_003E._003C641_003Ashadow_003E = null;
						if (_003C154_003Ascope640_003E._003C640_003At_003E != null)
						{
							_003C154_003Ascope641_003E._003C641_003Ashadow_003E = _003C154_003A_003C_003ETHIS_003E.transform.Find("shadow").GetComponent(typeof(ActorShadowCaster)) as ActorShadowCaster;
						}
						if ((bool)_003C154_003Ascope641_003E._003C641_003Ashadow_003E)
						{
							_003C154_003Ascope641_003E._003C641_003Ashadow_003E.RegisterModelReady();
						}
						Logger.Log("Equip Change Succ");
						_ = 638;
						_003C154_003Ascope642_003E = new _003C_003Ec__CompilerGenerated761();
						_003C154_003Ascope642_003E._003C642_003Ast_003E = _003C154_003A_003C_003ETHIS_003E.GetComponent(typeof(Status)) as Status;
						if ((bool)_003C154_003Ascope642_003E._003C642_003Ast_003E && (_003C154_003Ascope642_003E._003C642_003Ast_003E.iSpecialState & 2) != 0)
						{
							Logger.Log("GM invisible");
							_003C154_003A_003C_003ETHIS_003E.SendMessage("SetVisible", false);
						}
						_0024PC = -1;
					}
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
			case 6:
			case 7:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	public UserContainer container;

	public int iStatus;

	public int[] iEquipSlot;

	public int[] iEquipAttri;

	public int iCurActiveNanoSlot;

	public int iViewAnge;

	public int iViewDistance;

	public AvatarAttrib BaseAttrib;

	public AvatarAttrib CurAttrib;

	public AvatarAttrib BaseCopy;

	public string szFirstName;

	public string szLastName;

	public Transform Model;

	public GameObject VehicleObj;

	public ActorSkinCombiner actorSkin;

	public int iHairStyle;

	public int iHairColor;

	public int iSkinColor;

	public int iEyeColor;

	public int iSkinFaceStyle;

	public int iHeightType;

	public int iShapeType;

	public int iGender;

	public int iAniStyle;

	private bool bSetAvatarLook;

	private bool bFirstSetting;

	public sbyte iNameCheck;

	public string m_szSkinTextureName;

	public int iBulletNum;

	public int iClass;

	private ItemElement WpnItemElement;

	private SoundElement WpnSoundElement;

	private SoundElement WpnSoundElement2;

	public int iWeaponType;

	private string[] clothname;

	private string[] primaryname;

	private string[] secondname;

	private string[] partname;

	private string[] mainname;

	private string[] subname;

	private ArrayList EquipItemSlotQList;

	private ArrayList EquipItemQList;

	public bool bLoadComplete;

	public cnAvatarStatus()
	{
		iEquipSlot = new int[9];
		iEquipAttri = new int[9];
		iViewAnge = 90;
		iViewDistance = 1500;
		BaseAttrib = default;
		BaseAttrib = BaseAttrib;
		CurAttrib = default;
		CurAttrib = CurAttrib;
		BaseCopy = default;
		BaseCopy = BaseCopy;
		clothname = new string[11];
		primaryname = new string[11];
		secondname = new string[11];
		partname = new string[6];
		mainname = new string[6];
		subname = new string[6];
		EquipItemSlotQList = new ArrayList();
		EquipItemQList = new ArrayList();
	}

	public void SetModel(Transform tr)
	{
		Model = tr;
		actorSkin = (ActorSkinCombiner)Model.gameObject.GetComponent(typeof(ActorSkinCombiner));
		AnimationEventHandler animationEventHandler = tr.GetComponent(typeof(AnimationEventHandler)) as AnimationEventHandler;
		if (animationEventHandler != null)
		{
			animationEventHandler.pAttackSound = AttackSound;
		}
		AppearEffect appearEffect = GetComponent(typeof(AppearEffect)) as AppearEffect;
		if ((bool)appearEffect)
		{
			appearEffect.Appear();
		}
	}

	public void Damage(cnEvent myevent)
	{
		string text = "";
		int num = (int)myevent[0];
		text = ((iGender == 1) ? (num switch
		{
			7 => "M_Avatar_Critical0", 
			1 => "M_Avatar_GooDmg0", 
			_ => "M_Avatar_Hurt0", 
		}) : (num switch
		{
			7 => "F_Avatar_Critical0", 
			1 => "F_Avatar_GooDmg0", 
			_ => "F_Avatar_Hurt0", 
		}));
		text += UnityEngine.Random.Range(0, 2) + 1;
		StartCoroutine(SFXLoad("sound/" + text + ".wav"));
		cnAvatarAnimation cnAvatarAnimation2 = GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
		if ((bool)cnAvatarAnimation2)
		{
			cnAvatarAnimation2.DamageMotion();
		}
	}

	private IEnumerator SFXLoad(string name)
	{
		_ = 613;
		_003C_003Ec__CompilerGenerated151 obj = new _003C_003Ec__CompilerGenerated151(0, this);
		obj._003C152_003Aname_003E = name;
		return obj;
	}

	private void AttackSound(AnimationEvent evt)
	{
		if (!SoundUtil.IsPlayable(transform.position))
		{
			return;
		}
		cnOwnAvatarStatus cnOwnAvatarStatus2 = GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		if (cnOwnAvatarStatus2 != null)
		{
			if (cnOwnAvatarStatus2.iBatteryWpn > 0)
			{
				if (WpnSoundElement2 != null)
				{
					string pstrSoundString = WpnSoundElement2.m_pstrSoundString1;
					if (pstrSoundString.IndexOf("null") == -1 && pstrSoundString.IndexOf("...") == -1)
					{
						StartCoroutine(SFXLoad("sound/" + pstrSoundString));
						Logger.Log("Attack sound/" + pstrSoundString);
					}
				}
			}
			else if (WpnSoundElement != null)
			{
				int num = UnityEngine.Random.Range(0, 100);
				string text;
				if (num < 70)
				{
					text = WpnSoundElement.m_pstrSoundString1;
				}
				else
				{
					text = ((num >= 85) ? WpnSoundElement.m_pstrSoundString3 : WpnSoundElement.m_pstrSoundString2);
				}
				if (text.Equals("null") || text.IndexOf("...") != -1)
				{
					text = WpnSoundElement.m_pstrSoundString1;
				}
				if (text.IndexOf("null") == -1 && text.IndexOf("...") == -1)
				{
					StartCoroutine(SFXLoad("sound/" + text));
				}
			}
		}
		else if (WpnSoundElement != null)
		{
			int num2 = UnityEngine.Random.Range(0, 100);
			string text2;
			if (num2 < 70)
			{
				text2 = WpnSoundElement.m_pstrSoundString1;
			}
			else
			{
				text2 = ((num2 >= 85) ? WpnSoundElement.m_pstrSoundString3 : WpnSoundElement.m_pstrSoundString2);
			}
			if (text2.Equals("null") || text2.IndexOf("...") != -1)
			{
				text2 = WpnSoundElement.m_pstrSoundString1;
			}
			if (text2.IndexOf("null") == -1 && text2.IndexOf("...") == -1)
			{
				StartCoroutine(SFXLoad("sound/" + text2));
			}
		}
	}

	public void SetAppearanceData(sPCAppearanceData data)
	{
		for (int i = 0; (long)i < 9L; i++)
		{
			if (localized.combine == eCombine.eUse && ((data.ItemEquip[i].iOpt >> 16) & 0xFFFF) > 0)
			{
				iEquipSlot[i] = (data.ItemEquip[i].iOpt >> 16) & 0xFFFF;
			}
			else
			{
				iEquipSlot[i] = data.ItemEquip[i].iID;
			}
			iEquipAttri[i] = data.ItemEquip[i].iID;
		}
		iCurActiveNanoSlot = data.Nano.iID;
		InitAvatarAttrib();
		SetLook(data.PCStyle, bLoad: false);
		SetBaseAttrib();
		if (iCurActiveNanoSlot >= 0)
		{
			sNanoInfo info = new sNanoInfo
			{
				iNanoID = iCurActiveNanoSlot,
				iNanoStamina = data.Nano.iStamina,
				iNanoSkillID = data.Nano.iSkillID
			};
			NanoContainer nanoContainer = GetComponent(typeof(NanoContainer)) as NanoContainer;
			nanoContainer.AddNano(info);
			nanoContainer.SetPassiveSkill(bPassive: false);
		}
	}

	public void SetLoadData(sPCLoadData2CL data)
	{
		Logger.Log("sizeof : " + iEquipSlot.Length + " data.aEquip " + data.aEquip.Length + " iEquipAttri " + iEquipAttri.Length);
		for (int i = 0; (long)i < 9L; i++)
		{
			if (localized.combine == eCombine.eUse && ((data.aEquip[i].iOpt >> 16) & 0xFFFF) > 0)
			{
				iEquipSlot[i] = (data.aEquip[i].iOpt >> 16) & 0xFFFF;
			}
			else
			{
				iEquipSlot[i] = data.aEquip[i].iID;
			}
			iEquipAttri[i] = data.aEquip[i].iID;
			Logger.Log("SetLoadData : " + i + " iEquipSlot " + iEquipSlot[i] + " iEquipAttri " + iEquipAttri[i]);
		}
		iCurActiveNanoSlot = data.iActiveNanoSlotNum;
		InitAvatarAttrib();
		SetLook(data.PCStyle, bLoad: false);
	}

	public void SetLook(sPCStyle data)
	{
		SetLook(data, bLoad: true);
	}

	public void SetLook(sPCStyle data, bool bLoad)
	{
		iGender = data.iGender;
		iSkinFaceStyle = data.iFaceStyle;
		iHairStyle = data.iHairStyle;
		iHairColor = data.iHairColor;
		iSkinColor = data.iSkinColor;
		iEyeColor = data.iEyeColor;
		iHeightType = data.iHeight;
		iShapeType = data.iBody;
		iNameCheck = data.iNameCheck;
		iClass = data.iClass;
		Logger.Log("Class type : " + data.iClass);
		if (data.iNameCheck == 1)
		{
			szFirstName = data.szFirstName;
			szLastName = data.szLastName;
		}
		else
		{
			szFirstName = "Player";
			szLastName = data.iPC_UID.ToString();
		}
		PrintName printName = base.gameObject.GetComponent(typeof(PrintName)) as PrintName;
		if (printName != null)
		{
			printName.SetName(szFirstName + " " + szLastName, 1);
		}
		cnEvent cnEvent2 = new cnEvent(13, 16);
		cnEvent2[0] = data.iPC_UID;
		cnEvent.SendEvent(cnEvent2);
		if (cnEvent2[0] != null && printName != null)
		{
			printName.ChangeColor(2);
		}
		if (Model == null)
		{
			GameObject gameObject = null;
			GameObject gameObject2 = null;
			if (data.iGender == 1)
			{
				gameObject = AssetLoader.Load("Actor/m.kfm", typeof(GameObject)) as GameObject;
			}
			else if (data.iGender == 2)
			{
				gameObject = AssetLoader.Load("Actor/w.kfm", typeof(GameObject)) as GameObject;
			}
			if ((bool)gameObject.GetComponent<Animation>())
			{
				gameObject.GetComponent<Animation>().playAutomatically = false;
			}
			gameObject2 = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)gameObject, transform.position, transform.rotation);
			gameObject2.layer = base.gameObject.layer;
			gameObject2.transform.parent = transform;
			gameObject2.transform.localScale = Vector3.one;
			gameObject2.transform.localPosition = Vector3.zero;
			SendMessage("SetModel", gameObject2.transform, SendMessageOptions.DontRequireReceiver);
		}
		if (bLoad)
		{
			SetAvatarLook();
		}
		else if ((bool)container)
		{
			container.AddLoadList(this);
		}
		else
		{
			StartCoroutine(SetLook());
		}
	}

	public void SetAvatarLook()
	{
		if (actorSkin != null)
		{
			actorSkin.clothes = new GameObject[11];
			actorSkin.primaryTextures = new Texture[11];
			actorSkin.secondaryTextures = new Texture[11];
			if (iGender == 1)
			{
				actorSkin.female = false;
			}
			else if (iGender == 2)
			{
				actorSkin.female = true;
			}
		}
		actorSkin.mMainTexture = UserContainer.GetMainSpec();
		actorSkin.mSubTexture = UserContainer.GetSubSpec();
		bSetAvatarLook = true;
		SetAvatarLookType(3, iSkinFaceStyle, 1);
		SetAvatarLookType(0, iHairStyle, 1);
		SetAvatarLookType(6, iEquipSlot[2], 1);
		SetAvatarLookType(5, iEquipSlot[1], 1);
		SetAvatarLookType(7, iEquipSlot[3], 1);
		SetAvatarLookType(11, iEquipSlot[0], 1);
		SetAvatarLookType(9, iEquipSlot[6], 1);
		SetAvatarLookType(8, iEquipSlot[5], 1);
		SetAvatarLookType(10, iEquipSlot[4], 1);
		LoadZiplineObject();
		if (GetComponent(typeof(cnAvatarAnimation)) == null)
		{
			foreach (AnimationState item in ((Component)Model).GetComponent<Animation>())
			{
				if (item.name.IndexOf("stand") >= 0)
				{
					item.wrapMode = WrapMode.Loop;
				}
			}
		}
		actorSkin.Generate();
		actorSkin.height = 1f - (float)iHeightType / 4f;
		actorSkin.shape = (float)iShapeType / 2f;
		actorSkin.SetNewShape();
		SwordTrailUtility.SetSwordTrails(transform, "Stag", emitFromStart: false);
		bSetAvatarLook = false;
		bFirstSetting = true;
	}

	public IEnumerator SetLook()
	{
		_ = 614;
		_003C_003Ec__CompilerGenerated152 obj = new _003C_003Ec__CompilerGenerated152(0, this);
		return obj;
	}

	private void RemoveParts(int iClothesIndex)
	{
		if (!(actorSkin == null) && actorSkin.clothes != null)
		{
			actorSkin.clothes[iClothesIndex] = null;
			actorSkin.primaryTextures[iClothesIndex] = null;
			actorSkin.secondaryTextures[iClothesIndex] = null;
		}
	}

	private void RemoveObject(int iClothesIndex)
	{
		if (!(actorSkin == null) && actorSkin.AttachObject != null)
		{
			actorSkin.AttachObject[iClothesIndex] = null;
			actorSkin.Mains[iClothesIndex] = null;
			actorSkin.Subs[iClothesIndex] = null;
		}
	}

	private void SetFace(int iType, int iChoice, int iEquipType)
	{
		SetFace(iType, iChoice, iEquipType, bLoad: true);
	}

	private void ClearCloth(int iClothesIndex)
	{
		clothname[iClothesIndex] = "";
		primaryname[iClothesIndex] = "";
		secondname[iClothesIndex] = "";
	}

	private void ClearAttach(int iPart)
	{
		partname[iPart] = "";
		mainname[iPart] = "";
		subname[iPart] = "";
	}

	private void SetFace(int iType, int iChoice, int iEquipType, bool bLoad)
	{
		string text = "";
		iSkinFaceStyle = iChoice;
		int num = 3;
		ClearCloth(num);
		if (iChoice == 0)
		{
			RemoveParts(3);
			return;
		}
		ItemElement itemElement = (ItemElement)TableContainer.GetTableData(18, 0, iChoice);
		MeshNameElement meshNameElement = (MeshNameElement)TableContainer.GetTableData(18, 3, itemElement.m_iMesh);
		if (meshNameElement == null)
		{
			Logger.Log("eAvatarLookType_SkinFaceStyle Load Faile");
			return;
		}
		if (iGender == 1)
		{
			text = meshNameElement.m_pstrMMeshModelString + "_type0" + iEquipType + ".nif";
		}
		else if (iGender == 2)
		{
			text = meshNameElement.m_pstrFMeshModelString + "_type0" + iEquipType + ".nif";
		}
		if (bLoad)
		{
			actorSkin.clothes[num] = (GameObject)AssetLoader.Load("wear/" + text, typeof(GameObject));
		}
		clothname[num] = "wear/" + text;
		text = GetEyeTexture(meshNameElement, iEyeColor);
		if (!(actorSkin == null))
		{
			actorSkin.skinColor = UserContainer.GetSkinColor(iSkinColor - 1);
			if (bLoad)
			{
				actorSkin.primaryTextures[num] = (Texture)AssetLoader.Load("Texture/" + text, typeof(Texture));
				actorSkin.secondaryTextures[num] = (Texture)AssetLoader.Load("Texture/" + m_szSkinTextureName, typeof(Texture));
			}
			primaryname[num] = "Texture/" + text;
			secondname[num] = "Texture/" + m_szSkinTextureName;
		}
	}

	private void SetHead(int iType, int iChoice, int iEquipType)
	{
		SetHead(iType, iChoice, iEquipType, bLoad: true);
	}

	private void SetHead(int iType, int iChoice, int iEquipType, bool bLoad)
	{
		int num = 4;
		switch (iType)
		{
		case 0:
			iHairStyle = iChoice;
			break;
		case 1:
			iHairColor = iChoice;
			break;
		}
		ClearCloth(num);
		if (iChoice == 0)
		{
			RemoveParts(num);
			return;
		}
		switch (iType)
		{
		case 0:
		{
			ItemElement itemElement = (ItemElement)TableContainer.GetTableData(21, 0, iChoice);
			MeshNameElement meshNameElement = (MeshNameElement)TableContainer.GetTableData(21, 3, itemElement.m_iMesh);
			ItemElement itemElement2 = null;
			if (iEquipSlot[4] > 0)
			{
				itemElement2 = (ItemElement)TableContainer.GetTableData(20, 0, iEquipSlot[4]);
			}
			if (itemElement2 == null || (itemElement2 != null && itemElement2.m_iEquipType != 2))
			{
				string text = "";
				string text2 = "";
				if (iGender == 1)
				{
					text = meshNameElement.m_pstrMMeshModelString + "_type0" + iEquipType + ".nif";
				}
				else if (iGender == 2)
				{
					text = meshNameElement.m_pstrFMeshModelString + "_type0" + iEquipType + ".nif";
				}
				if (bLoad)
				{
					actorSkin.clothes[num] = (GameObject)AssetLoader.Load("wear/" + text, typeof(GameObject));
				}
				clothname[num] = "wear/" + text;
				text = GetEyeTexture(meshNameElement, 0);
				if (bLoad)
				{
					actorSkin.primaryTextures[num] = (Texture)AssetLoader.Load("texture/" + text, typeof(Texture));
				}
				primaryname[num] = "Texture/" + text;
				if (!(actorSkin == null))
				{
					actorSkin.hairColor = UserContainer.GetHairColor(iHairColor - 1);
				}
			}
			break;
		}
		case 1:
			if (!(actorSkin == null))
			{
				actorSkin.hairColor = UserContainer.GetHairColor(iHairColor - 1);
			}
			break;
		}
	}

	private void SetEyeColor(int iType, int iChoice, int iEquipType)
	{
		SetEyeColor(iType, iChoice, iEquipType);
	}

	private string GetMeshName(MeshNameElement element)
	{
		string result = "";
		if (iGender == 1)
		{
			result = element.m_pstrMMeshModelString + ".nif";
		}
		else if (iGender == 2)
		{
			result = element.m_pstrFMeshModelString + ".nif";
		}
		return result;
	}

	private string GetTextureName(MeshNameElement element)
	{
		string result = "";
		if (iGender == 1)
		{
			result = element.m_pstrMTextureString + ".dds";
		}
		else if (iGender == 2)
		{
			result = element.m_pstrFTextureString + ".dds";
		}
		return result;
	}

	private string GetTextureName2(MeshNameElement element)
	{
		string result = "";
		if (iGender == 1)
		{
			result = element.m_pstrMTextureString2 + ".dds";
		}
		else if (iGender == 2)
		{
			result = element.m_pstrFTextureString2 + ".dds";
		}
		return result;
	}

	private string GetEyeTexture(MeshNameElement element, int iEyeColor)
	{
		string result = "";
		if (iGender == 1)
		{
			switch (iEyeColor)
			{
			case 0:
			case 1:
				result = element.m_pstrMTextureString + "_a.dds";
				break;
			case 2:
				result = element.m_pstrMTextureString + "_b.dds";
				break;
			case 3:
				result = element.m_pstrMTextureString + "_c.dds";
				break;
			case 4:
				result = element.m_pstrMTextureString + "_d.dds";
				break;
			case 5:
				result = element.m_pstrMTextureString + "_e.dds";
				break;
			}
			m_szSkinTextureName = "m_skin.dds";
		}
		else if (iGender == 2)
		{
			switch (iEyeColor)
			{
			case 0:
			case 1:
				result = element.m_pstrFTextureString + "_a.dds";
				break;
			case 2:
				result = element.m_pstrFTextureString + "_b.dds";
				break;
			case 3:
				result = element.m_pstrFTextureString + "_c.dds";
				break;
			case 4:
				result = element.m_pstrFTextureString + "_d.dds";
				break;
			case 5:
				result = element.m_pstrFTextureString + "_e.dds";
				break;
			}
			m_szSkinTextureName = "f_skin.dds";
		}
		return result;
	}

	private void SetEyeColor(int iType, int iChoice, int iEquipType, bool bLoad)
	{
		string text = "";
		iEyeColor = iChoice;
		ItemElement itemElement = (ItemElement)TableContainer.GetTableData(18, 0, iSkinFaceStyle);
		MeshNameElement element = (MeshNameElement)TableContainer.GetTableData(18, 3, itemElement.m_iMesh);
		ClearCloth(3);
		text = GetEyeTexture(element, iEyeColor);
		if (bLoad)
		{
			actorSkin.primaryTextures[3] = (Texture)AssetLoader.Load("texture/" + text, typeof(Texture));
		}
		primaryname[3] = "Texture/" + text;
	}

	private void SetBody(int iType, int iChoice, int iEquipType)
	{
		SetBody(iType, iChoice, iEquipType, bLoad: true);
	}

	private void SetBody(int iType, int iChoice, int iEquipType, bool bLoad)
	{
		string text = "";
		string text2 = "";
		string text3 = "";
		int ojectidx = 0;
		int num = 0;
		switch (iType)
		{
		case 6:
		{
			int num2 = 2;
			iEquipSlot[num2] = iChoice;
			ojectidx = 22;
			num = 1;
			if (iChoice == 0)
			{
				if (iGender == 1)
				{
					text2 = "m_pants_naked.nif";
					text3 = "m_naked.dds";
				}
				else if (iGender == 2)
				{
					text2 = "f_pants_naked.nif";
					text3 = "f_naked.dds";
				}
			}
			break;
		}
		case 5:
		{
			int num2 = 1;
			ojectidx = 23;
			iEquipSlot[num2] = iChoice;
			num = 2;
			if (iChoice == 0)
			{
				if (iGender == 1)
				{
					text2 = "m_shirt_naked.nif";
					text3 = "m_naked.dds";
				}
				else if (iGender == 2)
				{
					text2 = "f_shirt_naked.nif";
					text3 = "f_naked.dds";
				}
			}
			break;
		}
		case 7:
		{
			int num2 = 3;
			ojectidx = 24;
			iEquipSlot[num2] = iChoice;
			num = 0;
			if (iChoice == 0)
			{
				if (iGender == 1)
				{
					text2 = "m_shoes_naked.nif";
					text3 = "m_naked.dds";
				}
				else if (iGender == 2)
				{
					text2 = "f_shoes_naked.nif";
					text3 = "boysrollertee_a.dds";
				}
			}
			break;
		}
		}
		if (iChoice != 0)
		{
			ClearCloth(num);
			ItemElement itemElement = (ItemElement)TableContainer.GetTableData(ojectidx, 0, iChoice);
			MeshNameElement element = (MeshNameElement)TableContainer.GetTableData(ojectidx, 3, itemElement.m_iMesh);
			text2 = GetMeshName(element);
			text3 = GetTextureName(element);
		}
		if (bLoad)
		{
			actorSkin.clothes[num] = (GameObject)AssetLoader.Load("wear/" + text2, typeof(GameObject));
		}
		clothname[num] = "wear/" + text2;
		if (bLoad)
		{
			actorSkin.primaryTextures[num] = (Texture)AssetLoader.Load("texture/" + text3, typeof(Texture));
			actorSkin.secondaryTextures[num] = (Texture)AssetLoader.Load("texture/" + m_szSkinTextureName, typeof(Texture));
		}
		primaryname[num] = "texture/" + text3;
		secondname[num] = "texture/" + m_szSkinTextureName;
	}

	private void SetHat(int iType, int iChoice, int iEquipType)
	{
		SetHat(iType, iChoice, iEquipType, bLoad: true);
	}

	private void SetHat(int iType, int iChoice, int iEquipType, bool bLoad)
	{
		string text = "";
		iEquipSlot[4] = iChoice;
		ItemElement itemElement = (ItemElement)TableContainer.GetTableData(20, 0, iChoice);
		MeshNameElement meshNameElement = (MeshNameElement)TableContainer.GetTableData(20, 3, itemElement.m_iMesh);
		ClearAttach(0);
		if (iChoice == 0)
		{
			RemoveObject(0);
			SetAvatarLookLoad(0, iHairStyle, 1, bLoad);
			SetAvatarLookLoad(3, iSkinFaceStyle, 1, bLoad);
			SetAvatarLookLoad(8, iEquipSlot[5], 1, bLoad);
			return;
		}
		if (meshNameElement == null)
		{
			Logger.Log("funcSetHet Table null");
			return;
		}
		text = GetMeshName(meshNameElement);
		if (bLoad)
		{
			actorSkin.AttachObject[0] = (GameObject)AssetLoader.Load("wear/" + text, typeof(GameObject));
		}
		partname[0] = "wear/" + text;
		text = GetTextureName(meshNameElement);
		string textureName = GetTextureName2(meshNameElement);
		if (bLoad)
		{
			actorSkin.Mains[0] = (Texture)AssetLoader.Load("texture/" + text, typeof(Texture));
			if (textureName.Length > 1 && !textureName.Equals("null"))
			{
				actorSkin.Subs[0] = (Texture)AssetLoader.Load("texture/" + textureName, typeof(Texture));
			}
			else
			{
				actorSkin.Subs[0] = null;
			}
		}
		mainname[0] = "texture/" + text;
		if (textureName.Length > 1 && !textureName.Equals("null"))
		{
			subname[0] = "texture/" + textureName;
		}
		if (itemElement.m_iEquipType == 1)
		{
			iEquipSlot[4] = 0;
			SetAvatarLookLoad(8, iEquipSlot[5], 1, bLoad);
			iEquipSlot[4] = iChoice;
			SetAvatarLookLoad(0, iHairStyle, 2, bLoad);
		}
		else if (itemElement.m_iEquipType == 2)
		{
			RemoveParts(4);
			clothname[4] = "";
			iEquipSlot[4] = 0;
			SetAvatarLookLoad(8, iEquipSlot[5], 1, bLoad);
			iEquipSlot[4] = iChoice;
			SetAvatarLookLoad(3, iSkinFaceStyle, 2, bLoad);
		}
		else if (itemElement.m_iEquipType == 0)
		{
			iEquipSlot[4] = 0;
			SetAvatarLookLoad(8, iEquipSlot[5], 1, bLoad);
			iEquipSlot[4] = iChoice;
			SetAvatarLookLoad(0, iHairStyle, 1, bLoad);
		}
		else if (itemElement.m_iEquipType == 3)
		{
			RemoveParts(4);
			clothname[4] = "";
			SetAvatarLookLoad(3, iSkinFaceStyle, 2, bLoad);
			actorSkin.AttachObject[1] = null;
			partname[1] = "";
		}
		else if (itemElement.m_iEquipType == 4)
		{
			SetAvatarLookLoad(0, iHairStyle, 1, bLoad);
			actorSkin.AttachObject[1] = null;
			partname[1] = "";
		}
		else if (itemElement.m_iEquipType == 5)
		{
			iEquipSlot[4] = 0;
			SetAvatarLookLoad(8, iEquipSlot[5], 1, bLoad);
			iEquipSlot[4] = iChoice;
			SetAvatarLookLoad(0, iHairStyle, 2, bLoad);
			actorSkin.AttachObject[1] = null;
			partname[1] = "";
		}
	}

	private void SetFaceHand(int iType, int iChoice, int iEquipType)
	{
		SetFaceHand(iType, iChoice, iEquipType, bLoad: true);
	}

	private void SetFaceHand(int iType, int iChoice, int iEquipType, bool bLoad)
	{
		string text = "";
		int ojectidx = 0;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		switch (iType)
		{
		case 8:
			ClearAttach(1);
			num2 = 6;
			num = 5;
			iEquipSlot[num] = iChoice;
			if (iChoice == 0)
			{
				RemoveObject(1);
				return;
			}
			ojectidx = 19;
			num3 = 1;
			break;
		case 11:
		{
			cnOwnAvatarStatus cnOwnAvatarStatus2 = GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			if (cnOwnAvatarStatus2 != null)
			{
				Logger.Log("SetFaceHand iType " + iType + " iChoice " + iChoice + " iEquipType " + iEquipType);
			}
			ClearAttach(3);
			WpnItemElement = null;
			WpnSoundElement = null;
			WpnSoundElement2 = null;
			num2 = 8;
			num = 0;
			iEquipSlot[num] = iChoice;
			if (iChoice == 0)
			{
				iAniStyle = 0;
				RemoveObject(3);
				return;
			}
			ojectidx = 25;
			ItemElement itemElement = (WpnItemElement = (ItemElement)TableContainer.GetTableData(ojectidx, 0, iChoice));
			WpnSoundElement = (SoundElement)TableContainer.GetTableData(ojectidx, 4, itemElement.m_iSound1);
			WpnSoundElement2 = (SoundElement)TableContainer.GetTableData(ojectidx, 4, itemElement.m_iSound2);
			num3 = 3;
			iBulletNum = itemElement.m_iEffect1;
			if (itemElement != null)
			{
				iWeaponType = itemElement.m_iEquipType;
				switch (itemElement.m_iEquipType)
				{
				case 0:
					iAniStyle = 0;
					break;
				case 1:
					iAniStyle = 1;
					break;
				case 2:
					iAniStyle = 1;
					break;
				case 3:
					iAniStyle = 2;
					break;
				case 4:
					iAniStyle = 3;
					break;
				case 5:
					iAniStyle = 0;
					break;
				case 6:
					iAniStyle = 0;
					break;
				case 7:
					iAniStyle = 0;
					break;
				case 8:
					iAniStyle = 0;
					break;
				case 9:
					iAniStyle = 0;
					break;
				case 10:
					iAniStyle = 6;
					break;
				case 11:
					iAniStyle = 4;
					break;
				}
			}
			else
			{
				iWeaponType = 0;
				iAniStyle = 0;
			}
			break;
		}
		}
		ItemElement itemElement2 = (ItemElement)TableContainer.GetTableData(ojectidx, 0, iChoice);
		MeshNameElement element = (MeshNameElement)TableContainer.GetTableData(ojectidx, 3, itemElement2.m_iMesh);
		text = GetMeshName(element);
		if (bLoad)
		{
			actorSkin.AttachObject[num3] = (GameObject)AssetLoader.Load("wear/" + text, typeof(GameObject));
		}
		partname[num3] = "wear/" + text;
		text = GetTextureName(element);
		string textureName = GetTextureName2(element);
		if (bLoad)
		{
			actorSkin.Mains[num3] = (Texture)AssetLoader.Load("texture/" + text, typeof(Texture));
			if (textureName.Length > 0 && !textureName.Equals("null"))
			{
				actorSkin.Subs[num3] = (Texture)AssetLoader.Load("texture/" + textureName, typeof(Texture));
			}
			else
			{
				actorSkin.Subs[num3] = null;
			}
		}
		mainname[num3] = "texture/" + text;
		if (textureName.Length > 0 && !textureName.Equals("null"))
		{
			subname[num3] = "texture/" + textureName;
		}
		if (iEquipSlot[4] != 0)
		{
			SetHat(10, iEquipSlot[4], 1, bLoad);
		}
	}

	private void SetBackFack(int iType, int iChoice, int iEquipType)
	{
		SetBackFack(iType, iChoice, iEquipType, bLoad: true);
	}

	private void SetBackFack(int iType, int iChoice, int iEquipType, bool bLoad)
	{
		string text = "";
		string text2 = "";
		string text3 = "";
		int num = 7;
		ClearCloth(num);
		ClearAttach(4);
		if (iChoice == 0)
		{
			RemoveParts(num);
			RemoveObject(4);
			return;
		}
		iEquipSlot[6] = iChoice;
		ItemElement itemElement = (ItemElement)TableContainer.GetTableData(17, 0, iChoice);
		MeshNameElement element = (MeshNameElement)TableContainer.GetTableData(17, 3, itemElement.m_iMesh);
		text = GetMeshName(element);
		text2 = GetTextureName(element);
		string textureName = GetTextureName2(element);
		if (itemElement.m_iEquipType == 1)
		{
			actorSkin.AttachObject[4] = null;
			actorSkin.Mains[4] = null;
			actorSkin.Subs[4] = null;
			if (bLoad)
			{
				actorSkin.clothes[num] = (GameObject)AssetLoader.Load("wear/" + text, typeof(GameObject));
				actorSkin.primaryTextures[num] = (Texture)AssetLoader.Load("texture/" + text2, typeof(Texture));
				if (textureName.Length > 0 && !textureName.Equals("null"))
				{
					actorSkin.secondaryTextures[num] = (Texture)AssetLoader.Load("texture/" + textureName, typeof(Texture));
				}
				else
				{
					actorSkin.secondaryTextures[num] = null;
				}
			}
			clothname[num] = "wear/" + text;
			primaryname[num] = "texture/" + text2;
			if (textureName.Length > 0 && !textureName.Equals("null"))
			{
				secondname[num] = "texture/" + textureName;
			}
			return;
		}
		actorSkin.clothes[num] = null;
		actorSkin.primaryTextures[num] = null;
		actorSkin.secondaryTextures[num] = null;
		if (bLoad)
		{
			actorSkin.AttachObject[4] = (GameObject)AssetLoader.Load("wear/" + text, typeof(GameObject));
			actorSkin.Mains[4] = (Texture)AssetLoader.Load("texture/" + text2, typeof(Texture));
			if (textureName.Length > 0 && !textureName.Equals("null"))
			{
				actorSkin.Subs[4] = (Texture)AssetLoader.Load("texture/" + textureName, typeof(Texture));
			}
			else
			{
				actorSkin.Subs[4] = null;
			}
		}
		partname[4] = "wear/" + text;
		mainname[4] = "texture/" + text2;
		if (textureName.Length > 0 && !textureName.Equals("null"))
		{
			subname[4] = "texture/" + textureName;
		}
	}

	public void SetAvatarLookType(int iType, int iChoice, int iEquipType)
	{
		SetAvatarLookLoad(iType, iChoice, iEquipType, bLoad: true);
	}

	public void SetAvatarLookLoad(int iType, int iChoice, int iEquipType, bool bLoad)
	{
		if (Model != null)
		{
			switch (iType)
			{
			case 3:
				SetFace(iType, iChoice, iEquipType, bLoad);
				break;
			case 4:
				iSkinColor = iChoice;
				SetSkinColor();
				break;
			case 0:
			case 1:
				SetHead(iType, iChoice, iEquipType, bLoad);
				break;
			case 2:
				SetEyeColor(iType, iChoice, iEquipType, bLoad);
				break;
			case 5:
			case 6:
			case 7:
				SetBody(iType, iChoice, iEquipType, bLoad);
				break;
			case 10:
				SetHat(iType, iChoice, iEquipType, bLoad);
				break;
			case 8:
			case 11:
				SetFaceHand(iType, iChoice, iEquipType, bLoad);
				break;
			case 9:
				SetBackFack(iType, iChoice, iEquipType, bLoad);
				break;
			}
		}
	}

	private void InitAvatarAttrib()
	{
		AvatarElement avatarElement = (AvatarElement)TableContainer.GetTableData(1, 0, 1);
		BaseAttrib.iAccuracy = avatarElement.m_iAccuracy;
		BaseAttrib.iAttackAngle = avatarElement.m_iAtkAngle;
		BaseAttrib.iAttackRange = avatarElement.m_iAtkRange;
		BaseAttrib.iDelayTime = avatarElement.m_iDelayTime;
		BaseAttrib.iDeliverTime = avatarElement.m_iDeliverTime;
		BaseAttrib.iDodge = avatarElement.m_iDodge;
		BaseAttrib.iDurationTime = avatarElement.m_iDurationTime;
		BaseAttrib.iEffectArea = avatarElement.m_iEffectArea;
		BaseAttrib.iInitialTime = avatarElement.m_iInitialTime;
		BaseAttrib.iJumpDistance = avatarElement.m_iJumpDistance;
		BaseAttrib.iJumpHeight = avatarElement.m_iJumpHeight;
		BaseAttrib.iPower = avatarElement.m_iPower;
		BaseAttrib.iProtection = avatarElement.m_iProtection;
		BaseAttrib.iRunSpeed = avatarElement.m_iRunSpeed;
		BaseAttrib.iSwimSpeed = avatarElement.m_iSwimSpeed;
		BaseAttrib.iTargetMode = avatarElement.m_iTargetMode;
		BaseAttrib.iTargetNumber = avatarElement.m_iTargetNumber;
		BaseAttrib.iDefenseRat = avatarElement.m_iDodge + avatarElement.m_iProtection;
		CurAttrib = BaseAttrib;
		BaseCopy = BaseAttrib;
		iViewDistance = avatarElement.m_iViewDistance;
		iViewAnge = avatarElement.m_iViewAngle;
	}

	private void SetBaseAttrib()
	{
		Status status = GetComponent(typeof(Status)) as Status;
		PrintName printName = GetComponent(typeof(PrintName)) as PrintName;
		AvatarGrowElement avatarGrowElement = (AvatarGrowElement)TableContainer.GetTableData(1, 1, status.iLevel);
		status.iMaxHP = avatarGrowElement.m_iMaxHP;
		BaseAttrib.iAccuracy = avatarGrowElement.m_iAccuracy;
		BaseAttrib.iDodge = avatarGrowElement.m_iDodge;
		BaseAttrib.iPower = avatarGrowElement.m_iPower;
		BaseAttrib.iProtection = avatarGrowElement.m_iProtection;
		BaseAttrib.iPointRat = (avatarGrowElement.m_iAccuracy + avatarGrowElement.m_iPower) / 2;
		BaseAttrib.iGroupRat = (avatarGrowElement.m_iAccuracy + avatarGrowElement.m_iPower) / 2;
		BaseAttrib.iDefenseRat = avatarGrowElement.m_iDodge + avatarGrowElement.m_iProtection;
		BaseCopy.iAccuracy = avatarGrowElement.m_iAccuracy;
		BaseCopy.iDodge = avatarGrowElement.m_iDodge;
		BaseCopy.iPower = avatarGrowElement.m_iPower;
		BaseCopy.iProtection = avatarGrowElement.m_iProtection;
		BaseCopy.iPointRat = (avatarGrowElement.m_iAccuracy + avatarGrowElement.m_iPower) / 2;
		BaseCopy.iGroupRat = (avatarGrowElement.m_iAccuracy + avatarGrowElement.m_iPower) / 2;
		BaseCopy.iDefenseRat = avatarGrowElement.m_iDodge + avatarGrowElement.m_iProtection;
		if (iClass <= 1)
		{
			return;
		}
		ClassTypeElement classTypeElement = (ClassTypeElement)TableContainer.GetTableData(37, 0, iClass);
		if (classTypeElement != null)
		{
			float num = 1f + (float)classTypeElement.m_iBonusHP * 0.01f;
			status.iMaxHP = (int)((float)status.iMaxHP * num);
			if ((bool)printName)
			{
				printName.SetMaxHP(status.iMaxHP);
			}
			BaseAttrib.iPower += classTypeElement.m_iBonusPow;
			BaseAttrib.iAccuracy += classTypeElement.m_iBonusAcc;
			BaseAttrib.iProtection += classTypeElement.m_iBonusPro;
			BaseAttrib.iDodge += classTypeElement.m_iBonusDod;
			BaseAttrib.iPointRat = (BaseAttrib.iAccuracy + BaseAttrib.iPower) / 2;
			BaseAttrib.iGroupRat = (BaseAttrib.iAccuracy + BaseAttrib.iPower) / 2;
			BaseAttrib.iDefenseRat = BaseAttrib.iDodge + BaseAttrib.iProtection;
			BaseCopy.iPower = BaseAttrib.iPower;
			BaseCopy.iAccuracy = BaseAttrib.iAccuracy;
			BaseCopy.iProtection = BaseAttrib.iProtection;
			BaseCopy.iDodge = BaseAttrib.iDodge;
			BaseCopy.iPointRat = BaseAttrib.iPointRat;
			BaseCopy.iGroupRat = BaseAttrib.iGroupRat;
			BaseCopy.iDefenseRat = BaseAttrib.iDefenseRat;
		}
	}

	public void UpdateAttribute()
	{
		SetBaseAttrib();
		CurAttrib = BaseAttrib;
		int ojectidx = 0;
		CurAttrib.iTargetMode = 0;
		for (uint num = 0u; num < 7; num++)
		{
			if (iEquipAttri[num] > 0)
			{
				switch (num)
				{
				case 0u:
					ojectidx = 25;
					break;
				case 1u:
					ojectidx = 23;
					break;
				case 2u:
					ojectidx = 22;
					break;
				case 3u:
					ojectidx = 24;
					break;
				case 4u:
					ojectidx = 20;
					break;
				case 5u:
					ojectidx = 19;
					break;
				case 6u:
					ojectidx = 17;
					break;
				}
				ItemElement itemElement = (ItemElement)TableContainer.GetTableData(ojectidx, 0, iEquipAttri[num]);
				switch (num)
				{
				case 0u:
					CurAttrib.iBatteryDrain = itemElement.m_iBatteryDrain;
					CurAttrib.iAttackAngle = itemElement.m_iAtkAngle;
					CurAttrib.iAttackRange = itemElement.m_iAtkRange;
					CurAttrib.iEffectArea = itemElement.m_iEffectArea;
					CurAttrib.iTargetMode = itemElement.m_iTargetMode;
					CurAttrib.iTargetNumber = itemElement.m_iTargetNumber;
					CurAttrib.iInitialTime = itemElement.m_iInitalTime;
					CurAttrib.iDelayTime = itemElement.m_iDelayTime;
					CurAttrib.iDeliverTime = itemElement.m_iDeliverTime;
					CurAttrib.iDurationTime = itemElement.m_iDurationTime;
					CurAttrib.iPower += itemElement.m_iUp_power;
					CurAttrib.iAccuracy += itemElement.m_iUp_accuracy;
					CurAttrib.iProtection += itemElement.m_iUp_protection;
					CurAttrib.iDodge += itemElement.m_iUp_dodge;
					CurAttrib.iRunSpeed += itemElement.m_iUp_runSpeed;
					CurAttrib.iSwimSpeed += itemElement.m_iUp_swimSpeed;
					CurAttrib.iJumpHeight += itemElement.m_iUp_jumpHeight;
					CurAttrib.iJumpDistance += itemElement.m_iUp_jumpDistance;
					CurAttrib.iPointRat += itemElement.m_iPointRat;
					CurAttrib.iGroupRat += itemElement.m_iGroupRat;
					CurAttrib.iDefenseRat += itemElement.m_iDefenseRat;
					CurAttrib.iTargetMode = itemElement.m_iTargetMode;
					break;
				case 1u:
				case 2u:
				case 3u:
				case 4u:
				case 5u:
				case 6u:
					CurAttrib.iPower += itemElement.m_iUp_power;
					CurAttrib.iAccuracy += itemElement.m_iUp_accuracy;
					CurAttrib.iProtection += itemElement.m_iUp_protection;
					CurAttrib.iDodge += itemElement.m_iUp_dodge;
					CurAttrib.iRunSpeed += itemElement.m_iUp_runSpeed;
					CurAttrib.iSwimSpeed += itemElement.m_iUp_swimSpeed;
					CurAttrib.iJumpHeight += itemElement.m_iUp_jumpHeight;
					CurAttrib.iJumpDistance += itemElement.m_iUp_jumpDistance;
					CurAttrib.iPointRat += itemElement.m_iPointRat;
					CurAttrib.iGroupRat += itemElement.m_iGroupRat;
					CurAttrib.iDefenseRat += itemElement.m_iDefenseRat;
					break;
				}
			}
		}
	}

	public void EquipItem(int iEquipSlotNum, sItemBase itemBase)
	{
		if (localized.combine == eCombine.eUse && ((itemBase.iOpt >> 16) & 0xFFFF) > 0)
		{
			iEquipSlot[iEquipSlotNum] = (itemBase.iOpt >> 16) & 0xFFFF;
		}
		else
		{
			iEquipSlot[iEquipSlotNum] = itemBase.iID;
		}
		iEquipAttri[iEquipSlotNum] = itemBase.iID;
		if ((long)iEquipSlotNum == 7)
		{
			return;
		}
		int num = -1;
		switch ((uint)iEquipSlotNum)
		{
		case 2u:
			num = 6;
			break;
		case 1u:
			num = 5;
			break;
		case 3u:
			num = 7;
			break;
		case 0u:
			num = 11;
			break;
		case 6u:
			num = 9;
			break;
		case 5u:
			num = 8;
			break;
		case 4u:
			num = 10;
			break;
		case 7u:
			num = 11;
			iEquipSlot[7] = itemBase.iID;
			break;
		}
		if (num >= 0)
		{
			if (localized.combine == eCombine.eUse && ((itemBase.iOpt >> 16) & 0xFFFF) > 0)
			{
				StartCoroutine(EquipItem(num, (itemBase.iOpt >> 16) & 0xFFFF));
			}
			else
			{
				StartCoroutine(EquipItem(num, itemBase.iID));
			}
		}
	}

	private IEnumerator EquipItem(int iPart, int iItemID)
	{
		_ = 615;
		_003C_003Ec__CompilerGenerated153 obj = new _003C_003Ec__CompilerGenerated153(0, this);
		obj._003C154_003AiItemID_003E = iItemID;
		obj._003C154_003AiPart_003E = iPart;
		return obj;
	}

	private void SetSkinColor()
	{
		if (!(actorSkin == null))
		{
			actorSkin.skinColor = UserContainer.GetSkinColor(iSkinColor - 1);
		}
	}

	public sPCStyle GetStyle()
	{
		return new sPCStyle
		{
			iGender = (sbyte)iGender,
			iFaceStyle = (sbyte)iSkinFaceStyle,
			iHairStyle = (sbyte)iHairStyle,
			iHairColor = (sbyte)iHairColor,
			iSkinColor = (sbyte)iSkinColor,
			iEyeColor = (sbyte)iEyeColor,
			iHeight = (sbyte)iHeightType,
			iBody = (sbyte)iShapeType
		};
	}

	public void NanoSkillUseSucc(cnEvent myevent)
	{
		sP_FE2CL_NANO_SKILL_USE_SUCC sP_FE2CL_NANO_SKILL_USE_SUCC2 = (sP_FE2CL_NANO_SKILL_USE_SUCC)myevent[0];
		NanoContainer nanoContainer = GetComponent(typeof(NanoContainer)) as NanoContainer;
		cnOwnAvatarStatus cnOwnAvatarStatus2 = GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		if ((bool)nanoContainer.m_pCurNano)
		{
			nanoContainer.SetCurrentStamina(sP_FE2CL_NANO_SKILL_USE_SUCC2.iNanoStamina);
			if (sP_FE2CL_NANO_SKILL_USE_SUCC2.iNanoStamina <= 0)
			{
				iCurActiveNanoSlot = -1;
				nanoContainer.AddNano(new sNanoInfo
				{
					iNanoID = 0
				});
			}
			else if (cnOwnAvatarStatus2 == null)
			{
				nanoContainer.SkillAnimation();
			}
		}
		if ((bool)cnOwnAvatarStatus2)
		{
			cnOwnAvatarStatus2.aNanoBank[sP_FE2CL_NANO_SKILL_USE_SUCC2.iNanoID].iStamina = sP_FE2CL_NANO_SKILL_USE_SUCC2.iNanoStamina;
			cnOwnAvatarStatus2.UpdateAttrib(myevent);
		}
		else
		{
			UpdateAttribute();
		}
	}

	private void LoadZiplineObject()
	{
		actorSkin.AttachObject[5] = (GameObject)AssetLoader.Load("wear/pistol_trolley.nif", typeof(GameObject));
		partname[5] = "wear/pistol_trolley.nif";
		actorSkin.Subs[5] = null;
	}
}

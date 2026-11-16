using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using UnityEngine;

public class GameFrame : MonoBehaviour
{
	public enum FuncType
	{
		CreateGameMode,
		ChangeGameMode,
		GetCurrentGameMode,
		SendToElement,
		SendToMode,
		ReceivePacket,
		SetId,
		SetSerialKey,
		SetServerPortNum,
		GetId,
		GetSerialKey,
		GetServerPortNum,
		LoadScreen,
		ReceiveSetCombatMode,
		SetMyAvatar,
		FadeInOut,
		AddFirstUse,
		ClearFirstUse,
		GameGuidePressed,
		InitHelp,
		InitHelp2,
		InitHelp3,
		DisableHelp,
		GetHelpOnOff,
		CloseFirstUseComputress,
		NanoUp,
		SendToElementCallFunc,
		GetExitType,
		SetExitType,
		Max
	}

	public enum ExitType
	{
		ET_GameExit,
		ET_BuddyWarpOtherShard,
		ET_Max
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated19 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated234
		{
			internal WWW _003C224_003Awww_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated235
		{
			internal int _003C225_003AiCount_003E;
		}

		internal string _003C20_003AourURL_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated234 _003C20_003Ascope224_003E;

		internal _003C_003Ec__CompilerGenerated235 _003C20_003Ascope225_003E;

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

		public _003C_003Ec__CompilerGenerated19(int _0024PC)
		{
			this._0024PC = _0024PC;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					if (Application.platform == RuntimePlatform.WebGLPlayer)
					{
						_003C20_003AourURL_003E = "local.php";
						Logger.Log("Connecting to " + _003C20_003AourURL_003E);
						_ = 89;
						_003C20_003Ascope224_003E = new _003C_003Ec__CompilerGenerated234();
						_003C20_003Ascope224_003E._003C224_003Awww_003E = new WWW(_003C20_003AourURL_003E);
						_0024current = _003C20_003Ascope224_003E._003C224_003Awww_003E;
						_0024PC = 1;
						return true;
					}
					bSetLocalState = true;
					AssetLoader.bSetLocalState = true;
					if (!AssetLoader.UseWWW())
					{
						localized.SetEditerMode();
					}
					_0024PC = -1;
					break;
				case 1:
					_ = 90;
					_003C20_003Ascope225_003E = new _003C_003Ec__CompilerGenerated235();
					_003C20_003Ascope225_003E._003C225_003AiCount_003E = 0;
					while (_003C20_003Ascope224_003E._003C224_003Awww_003E.error != null)
					{
						Debug.LogError("Error loading loginInfo.txt from " + _003C20_003AourURL_003E + ": " + _003C20_003Ascope224_003E._003C224_003Awww_003E.error);
						_003C20_003Ascope225_003E._003C225_003AiCount_003E++;
						_003C20_003Ascope224_003E._003C224_003Awww_003E = new WWW(_003C20_003AourURL_003E);
						if (_003C20_003Ascope225_003E._003C225_003AiCount_003E > 5)
						{
							break;
						}
					}
					if (_003C20_003Ascope224_003E._003C224_003Awww_003E.text.Length == 0)
					{
						Debug.LogError("local.php has a zero length.  Using default login server info");
						bSetLocalState = true;
						AssetLoader.bSetLocalState = true;
						_0024PC = -1;
					}
					else
					{
						Debug.Log("local data " + _003C20_003Ascope224_003E._003C224_003Awww_003E.text);
						localized.SetLocalState(_003C20_003Ascope224_003E._003C224_003Awww_003E.text);
						bSetLocalState = true;
						AssetLoader.bSetLocalState = true;
						_0024PC = -1;
					}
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
	private class _003C_003Ec__CompilerGenerated20 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal AssetBundleRequest _003C21_003Arequest_003E;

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

		public _003C_003Ec__CompilerGenerated20(int _0024PC)
		{
			this._0024PC = _0024PC;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C21_003Arequest_003E = EffectController.PreloadEffect(832);
					if (_003C21_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_004e;
				case 1:
					{
						if (!((AsynchronousOperation)_003C21_003Arequest_003E).isDone)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_004e;
					}
					IL_004e:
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
	private class _003C_003Ec__CompilerGenerated21 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated236
		{
			internal cnAvatarAnimation _003C226_003Aani_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated237
		{
			internal ItemElement _003C227_003Aelement_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated238
		{
			internal MeshNameElement _003C228_003Aielement_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated239
		{
			internal SoundElement _003C229_003Aselement_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated240
		{
			internal AssetLoader.ResultHolder _003C230_003Arh_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated241
		{
			internal AssetLoader.ResultHolder _003C231_003Atexture1_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated242
		{
			internal Transform _003C232_003ApLink_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated243
		{
			internal GameObject _003C233_003AGO_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated244
		{
			internal Texture _003C234_003Aappear_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated245
		{
			internal Component[] _003C235_003Arenders_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated246
		{
			internal Texture _003C236_003Amain_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated247
		{
			internal Texture _003C237_003Asub_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated248
		{
			internal Component[] _003C238_003A_0024s_26_003E;

			internal int _003C238_003A_0024s_27_003E;

			internal int _003C238_003A_0024s_28_003E;

			internal Renderer _003C238_003Ard_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated249
		{
			internal int _003C239_003AiTagIndex_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated250
		{
			internal AssetBundleRequest _003C240_003Arequest_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated251
		{
			internal Transform _003C241_003Atag1_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated252
		{
			internal GameObject _003C242_003AGoTag1_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated253
		{
			internal Transform _003C243_003Atag2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated254
		{
			internal GameObject _003C244_003AGoTag2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated255
		{
			internal IEnumerator _003C245_003A_0024s_29_003E;

			internal AnimationState _003C245_003AaniState_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated256
		{
			internal Status _003C246_003AOwnerSt_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated257
		{
			internal Status _003C247_003Ast1_003E;
		}

		internal Transform _003C22_003Auser_003E;

		internal cnAvatarStatus _003C22_003Ast_003E;

		internal GameFrame _003C22_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated255 _003C22_003Ascope245_003E;

		internal _003C_003Ec__CompilerGenerated252 _003C22_003Ascope242_003E;

		internal _003C_003Ec__CompilerGenerated240 _003C22_003Ascope230_003E;

		internal _003C_003Ec__CompilerGenerated245 _003C22_003Ascope235_003E;

		internal _003C_003Ec__CompilerGenerated244 _003C22_003Ascope234_003E;

		internal _003C_003Ec__CompilerGenerated237 _003C22_003Ascope227_003E;

		internal _003C_003Ec__CompilerGenerated250 _003C22_003Ascope240_003E;

		internal _003C_003Ec__CompilerGenerated242 _003C22_003Ascope232_003E;

		internal _003C_003Ec__CompilerGenerated254 _003C22_003Ascope244_003E;

		internal _003C_003Ec__CompilerGenerated239 _003C22_003Ascope229_003E;

		internal _003C_003Ec__CompilerGenerated241 _003C22_003Ascope231_003E;

		internal _003C_003Ec__CompilerGenerated253 _003C22_003Ascope243_003E;

		internal _003C_003Ec__CompilerGenerated251 _003C22_003Ascope241_003E;

		internal _003C_003Ec__CompilerGenerated249 _003C22_003Ascope239_003E;

		internal _003C_003Ec__CompilerGenerated238 _003C22_003Ascope228_003E;

		internal _003C_003Ec__CompilerGenerated246 _003C22_003Ascope236_003E;

		internal _003C_003Ec__CompilerGenerated256 _003C22_003Ascope246_003E;

		internal _003C_003Ec__CompilerGenerated257 _003C22_003Ascope247_003E;

		internal _003C_003Ec__CompilerGenerated236 _003C22_003Ascope226_003E;

		internal _003C_003Ec__CompilerGenerated243 _003C22_003Ascope233_003E;

		internal _003C_003Ec__CompilerGenerated247 _003C22_003Ascope237_003E;

		internal _003C_003Ec__CompilerGenerated248 _003C22_003Ascope238_003E;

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

		public _003C_003Ec__CompilerGenerated21(int _0024PC, GameFrame parent)
		{
			this._0024PC = _0024PC;
			_003C22_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C22_003Ast_003E = _003C22_003Auser_003E.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
					_ = 91;
					_003C22_003Ascope226_003E = new _003C_003Ec__CompilerGenerated236();
					_003C22_003Ascope226_003E._003C226_003Aani_003E = _003C22_003Auser_003E.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
					_ = 92;
					_003C22_003Ascope227_003E = new _003C_003Ec__CompilerGenerated237();
					_003C22_003Ascope227_003E._003C227_003Aelement_003E = (ItemElement)TableContainer.GetTableData(26, 0, _003C22_003Ast_003E.iEquipSlot[8]);
					_ = 93;
					_003C22_003Ascope228_003E = new _003C_003Ec__CompilerGenerated238();
					_003C22_003Ascope228_003E._003C228_003Aielement_003E = (MeshNameElement)TableContainer.GetTableData(26, 3, _003C22_003Ascope227_003E._003C227_003Aelement_003E.m_iMesh);
					_ = 94;
					_003C22_003Ascope229_003E = new _003C_003Ec__CompilerGenerated239();
					_003C22_003Ascope229_003E._003C229_003Aselement_003E = (SoundElement)TableContainer.GetTableData(26, 4, _003C22_003Ascope227_003E._003C227_003Aelement_003E.m_iSound1);
					_0024current = new WaitForSeconds(0.3f);
					_0024PC = 1;
					break;
				case 1:
					_ = 95;
					_003C22_003Ascope230_003E = new _003C_003Ec__CompilerGenerated240();
					_003C22_003Ascope230_003E._003C230_003Arh_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad("wear/" + _003C22_003Ascope228_003E._003C228_003Aielement_003E.m_pstrMMeshModelString + ".nif", typeof(GameObject), _003C22_003Ascope230_003E._003C230_003Arh_003E);
					_0024PC = 2;
					break;
				case 2:
					if (_003C22_003Ascope230_003E._003C230_003Arh_003E.result == null || _003C22_003Ascope226_003E._003C226_003Aani_003E.iVehicle == 0)
					{
						_0024PC = -1;
						goto default;
					}
					_ = 96;
					_003C22_003Ascope231_003E = new _003C_003Ec__CompilerGenerated241();
					_003C22_003Ascope231_003E._003C231_003Atexture1_003E = new AssetLoader.ResultHolder();
					if (!_003C22_003Ascope228_003E._003C228_003Aielement_003E.m_pstrMTextureString.Equals("null"))
					{
						_0024current = AssetLoader.RequestLoad("texture/" + _003C22_003Ascope228_003E._003C228_003Aielement_003E.m_pstrMTextureString + ".dds", typeof(Texture), _003C22_003Ascope231_003E._003C231_003Atexture1_003E);
						_0024PC = 3;
						break;
					}
					goto case 3;
				case 3:
					_ = 97;
					_003C22_003Ascope232_003E = new _003C_003Ec__CompilerGenerated242();
					_003C22_003Ascope232_003E._003C232_003ApLink_003E = AvatarUtil.FindObjectByName(_003C22_003Auser_003E, "vehicle");
					_ = 98;
					_003C22_003Ascope233_003E = new _003C_003Ec__CompilerGenerated243();
					_003C22_003Ascope233_003E._003C233_003AGO_003E = (GameObject)_003C22_003Ascope230_003E._003C230_003Arh_003E.result;
					_ = 99;
					_003C22_003Ascope234_003E = new _003C_003Ec__CompilerGenerated244();
					_003C22_003Ascope234_003E._003C234_003Aappear_003E = (Texture)_003C22_003Ascope231_003E._003C231_003Atexture1_003E.result;
					if ((bool)_003C22_003Ascope232_003E._003C232_003ApLink_003E)
					{
						if ((bool)_003C22_003Ast_003E.VehicleObj)
						{
							_003C22_003Ast_003E.VehicleObj.transform.parent = null;
							UnityEngine.Object.DestroyImmediate(_003C22_003Ast_003E.VehicleObj);
							_003C22_003Ast_003E.VehicleObj = null;
						}
						_003C22_003Ast_003E.VehicleObj = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)_003C22_003Ascope233_003E._003C233_003AGO_003E, _003C22_003Ascope232_003E._003C232_003ApLink_003E.position, _003C22_003Ascope232_003E._003C232_003ApLink_003E.rotation * Quaternion.Euler(90f, 0f, 0f));
						_003C22_003Ast_003E.VehicleObj.transform.parent = _003C22_003Ascope232_003E._003C232_003ApLink_003E;
						_ = 100;
						_003C22_003Ascope235_003E = new _003C_003Ec__CompilerGenerated245();
						_003C22_003Ascope235_003E._003C235_003Arenders_003E = _003C22_003Ast_003E.VehicleObj.GetComponentsInChildren(typeof(Renderer));
						_ = 101;
						_003C22_003Ascope236_003E = new _003C_003Ec__CompilerGenerated246();
						_003C22_003Ascope236_003E._003C236_003Amain_003E = UserContainer.GetMainSpec();
						_ = 102;
						_003C22_003Ascope237_003E = new _003C_003Ec__CompilerGenerated247();
						_003C22_003Ascope237_003E._003C237_003Asub_003E = UserContainer.GetSubSpec();
						_ = 103;
						_003C22_003Ascope238_003E = new _003C_003Ec__CompilerGenerated248();
						_003C22_003Ascope238_003E._003C238_003A_0024s_26_003E = _003C22_003Ascope235_003E._003C235_003Arenders_003E;
						_003C22_003Ascope238_003E._003C238_003A_0024s_28_003E = _003C22_003Ascope238_003E._003C238_003A_0024s_26_003E.Length;
						_003C22_003Ascope238_003E._003C238_003A_0024s_27_003E = 0;
						while (_003C22_003Ascope238_003E._003C238_003A_0024s_27_003E < _003C22_003Ascope238_003E._003C238_003A_0024s_28_003E)
						{
							_003C22_003Ascope238_003E._003C238_003Ard_003E = (Renderer)_003C22_003Ascope238_003E._003C238_003A_0024s_26_003E[_003C22_003Ascope238_003E._003C238_003A_0024s_27_003E];
							if (_003C22_003Ascope238_003E._003C238_003Ard_003E.material.name.Contains("main") && _003C22_003Ascope236_003E._003C236_003Amain_003E != null)
							{
								_003C22_003Ascope238_003E._003C238_003Ard_003E.material.SetTexture("_MainTex", _003C22_003Ascope234_003E._003C234_003Aappear_003E);
								_003C22_003Ascope238_003E._003C238_003Ard_003E.material.SetTexture("_SpecMap", _003C22_003Ascope236_003E._003C236_003Amain_003E);
							}
							else if (_003C22_003Ascope238_003E._003C238_003Ard_003E.material.name.Contains("sub") && _003C22_003Ascope237_003E._003C237_003Asub_003E != null)
							{
								_003C22_003Ascope238_003E._003C238_003Ard_003E.material.SetTexture("_MainTex", _003C22_003Ascope234_003E._003C234_003Aappear_003E);
								_003C22_003Ascope238_003E._003C238_003Ard_003E.material.SetTexture("_SpecMap", _003C22_003Ascope237_003E._003C237_003Asub_003E);
							}
							_003C22_003Ascope238_003E._003C238_003A_0024s_27_003E++;
						}
						_ = 104;
						_003C22_003Ascope239_003E = new _003C_003Ec__CompilerGenerated249();
						_003C22_003Ascope239_003E._003C239_003AiTagIndex_003E = 15;
						if (_003C22_003Ascope228_003E._003C228_003Aielement_003E.m_pstrMMeshModelString.Equals("vehicle_hoverboard"))
						{
							_003C22_003Ascope239_003E._003C239_003AiTagIndex_003E = 835;
						}
						else if (_003C22_003Ascope228_003E._003C228_003Aielement_003E.m_pstrMMeshModelString.Equals("vehicle_cloud"))
						{
							_003C22_003Ascope239_003E._003C239_003AiTagIndex_003E = 836;
						}
						else if (_003C22_003Ascope228_003E._003C228_003Aielement_003E.m_pstrMMeshModelString.Equals("vehicle_jetbike"))
						{
							_003C22_003Ascope239_003E._003C239_003AiTagIndex_003E = 15;
						}
						_ = 105;
						_003C22_003Ascope240_003E = new _003C_003Ec__CompilerGenerated250();
						_003C22_003Ascope240_003E._003C240_003Arequest_003E = EffectController.PreloadEffect(_003C22_003Ascope239_003E._003C239_003AiTagIndex_003E);
						if (_003C22_003Ascope240_003E._003C240_003Arequest_003E != null)
						{
							goto case 4;
						}
						goto IL_0723;
					}
					goto IL_08eb;
				case 4:
					if (!((AsynchronousOperation)_003C22_003Ascope240_003E._003C240_003Arequest_003E).isDone)
					{
						_0024current = 0;
						_0024PC = 4;
						break;
					}
					goto IL_0723;
				case 5:
					if ((bool)_003C22_003A_003C_003ETHIS_003E.SoundObj)
					{
						UnityEngine.Object.Destroy(_003C22_003A_003C_003ETHIS_003E.SoundObj);
					}
					_003C22_003A_003C_003ETHIS_003E.SoundObj = null;
					_003C22_003A_003C_003ETHIS_003E.SoundObj = new GameObject("FirstUseSoundObj");
					_003C22_003A_003C_003ETHIS_003E.SoundObj.transform.parent = _003C22_003Ascope232_003E._003C232_003ApLink_003E;
					_003C22_003A_003C_003ETHIS_003E.SoundObj.AddComponent(typeof(AudioSource));
					_003C22_003A_003C_003ETHIS_003E.SoundObj.GetComponent<AudioSource>().playOnAwake = false;
					_003C22_003A_003C_003ETHIS_003E.SoundObj.GetComponent<AudioSource>().loop = true;
					_003C22_003A_003C_003ETHIS_003E.SoundObj.GetComponent<AudioSource>().volume = cnOption.soundOption.GetMasterVolume();
					Compat25.SetRolloffFactor(_003C22_003A_003C_003ETHIS_003E.SoundObj.GetComponent<AudioSource>(), 0f);
					_003C22_003A_003C_003ETHIS_003E.SoundObj.GetComponent<AudioSource>().clip = (AudioClip)_003C22_003Ascope230_003E._003C230_003Arh_003E.result;
					_003C22_003A_003C_003ETHIS_003E.SoundObj.GetComponent<AudioSource>().Play();
					goto IL_0b8c;
				default:
					{
						return false;
					}
					IL_0b8c:
					_0024PC = -1;
					goto default;
					IL_08eb:
					_ = 110;
					_003C22_003Ascope245_003E = new _003C_003Ec__CompilerGenerated255();
					_003C22_003Ascope245_003E._003C245_003A_0024s_29_003E = _003C22_003Ast_003E.VehicleObj.GetComponent<Animation>().GetEnumerator();
					try
					{
						while (_003C22_003Ascope245_003E._003C245_003A_0024s_29_003E.MoveNext())
						{
							_003C22_003Ascope245_003E._003C245_003AaniState_003E = (AnimationState)_003C22_003Ascope245_003E._003C245_003A_0024s_29_003E.Current;
							_003C22_003Ascope245_003E._003C245_003AaniState_003E.wrapMode = WrapMode.Loop;
						}
					}
					finally
					{
						(_003C22_003Ascope245_003E._003C245_003A_0024s_29_003E as IDisposable)?.Dispose();
					}
					_ = 111;
					_003C22_003Ascope246_003E = new _003C_003Ec__CompilerGenerated256();
					_003C22_003Ascope246_003E._003C246_003AOwnerSt_003E = UserContainer.GetPlayer().GetComponent(typeof(Status)) as Status;
					_ = 112;
					_003C22_003Ascope247_003E = new _003C_003Ec__CompilerGenerated257();
					_003C22_003Ascope247_003E._003C247_003Ast1_003E = _003C22_003Auser_003E.GetComponent(typeof(Status)) as Status;
					if (_003C22_003Ascope247_003E._003C247_003Ast1_003E.iID == _003C22_003Ascope246_003E._003C246_003AOwnerSt_003E.iID)
					{
						_0024current = AssetLoader.RequestLoad("UI sound/" + _003C22_003Ascope229_003E._003C229_003Aselement_003E.m_pstrSoundString1, typeof(AudioClip), _003C22_003Ascope230_003E._003C230_003Arh_003E);
						_0024PC = 5;
						break;
					}
					goto IL_0b8c;
					IL_0723:
					_ = 106;
					_003C22_003Ascope241_003E = new _003C_003Ec__CompilerGenerated251();
					_003C22_003Ascope241_003E._003C241_003Atag1_003E = AvatarUtil.FindObjectByName(_003C22_003Ast_003E.VehicleObj.transform, "tag01");
					if ((bool)_003C22_003Ascope241_003E._003C241_003Atag1_003E)
					{
						_ = 107;
						_003C22_003Ascope242_003E = new _003C_003Ec__CompilerGenerated252();
						_003C22_003Ascope242_003E._003C242_003AGoTag1_003E = EffectController.InstantiateEffect(_003C22_003Ascope239_003E._003C239_003AiTagIndex_003E, _003C22_003Ascope241_003E._003C241_003Atag1_003E.position, _003C22_003Ascope241_003E._003C241_003Atag1_003E.rotation);
						(_003C22_003Ascope242_003E._003C242_003AGoTag1_003E.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).TrailTimes = 1.5f;
						_003C22_003Ascope242_003E._003C242_003AGoTag1_003E.transform.parent = _003C22_003Ascope241_003E._003C241_003Atag1_003E;
					}
					_ = 108;
					_003C22_003Ascope243_003E = new _003C_003Ec__CompilerGenerated253();
					_003C22_003Ascope243_003E._003C243_003Atag2_003E = AvatarUtil.FindObjectByName(_003C22_003Ast_003E.VehicleObj.transform, "tag02");
					if ((bool)_003C22_003Ascope243_003E._003C243_003Atag2_003E)
					{
						_ = 109;
						_003C22_003Ascope244_003E = new _003C_003Ec__CompilerGenerated254();
						_003C22_003Ascope244_003E._003C244_003AGoTag2_003E = EffectController.InstantiateEffect(_003C22_003Ascope239_003E._003C239_003AiTagIndex_003E, _003C22_003Ascope243_003E._003C243_003Atag2_003E.position, _003C22_003Ascope243_003E._003C243_003Atag2_003E.rotation);
						(_003C22_003Ascope244_003E._003C244_003AGoTag2_003E.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).TrailTimes = 1.5f;
						_003C22_003Ascope244_003E._003C244_003AGoTag2_003E.transform.parent = _003C22_003Ascope243_003E._003C243_003Atag2_003E;
					}
					goto IL_08eb;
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
	private class _003C_003Ec__CompilerGenerated22 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated258
		{
			internal sP_CL2FE_REQ_PC_GIVE_NANO _003C248_003Anano_003E;
		}

		internal GameFrame _003C23_003A_003C_003ETHIS_003E;

		internal int _003C23_003AiCurLevel_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated258 _003C23_003Ascope248_003E;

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

		public _003C_003Ec__CompilerGenerated22(int _0024PC, GameFrame parent)
		{
			this._0024PC = _0024PC;
			_003C23_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C23_003AiCurLevel_003E = _003C23_003A_003C_003ETHIS_003E.mystatus.iLevel;
					goto case 1;
				case 1:
					if (_003C23_003A_003C_003ETHIS_003E.mystatus.iLevel < iMaxNano)
					{
						if (_003C23_003AiCurLevel_003E == _003C23_003A_003C_003ETHIS_003E.mystatus.iLevel)
						{
							_003C23_003AiCurLevel_003E++;
							_ = 113;
							_003C23_003Ascope248_003E = new _003C_003Ec__CompilerGenerated258();
							_003C23_003Ascope248_003E._003C248_003Anano_003E = default;
							_003C23_003Ascope248_003E._003C248_003Anano_003E.iNanoID = (short)(_003C23_003A_003C_003ETHIS_003E.mystatus.iLevel + 1);
							cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_GIVE_NANO)), 318767172, _003C23_003Ascope248_003E._003C248_003Anano_003E);
						}
						_0024current = new WaitForSeconds(0.5f);
						_0024PC = 1;
						return true;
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

	public delegate void ManagerFunc(cnEvent myevent);

	public const int MAX_LEVEL = 120;

	public static ePVPMode iPVPMode;

	public int iExitType;

	public static ulong uiServerTime;

	public static GameFrame myGameFrame;

	public static bool bSaveResolution;

	public GameObject LoginMode;

	public GameObject CharacterSelection;

	public GameObject CharacterCreation;

	public GameObject NameCreation;

	public GameObject MainGame;

	public GameObject UserEquip;

	public GameObject Mission;

	public GameObject Vendor;

	public GameObject Pc2Pc;

	public GameObject NpcIcon;

	public GameObject Bank;

	public GameObject Option;

	public GameObject Launcher;

	public GameObject Resurrect;

	public GameObject WorldMap;

	public GameObject RaceMode;

	public GameObject RaceRankMode;

	public GameObject Email;

	public GameObject Transportation;

	public GameObject Guide;

	public GameObject DexterScene;

	public GameObject NanoFreeTuning;

	public GameObject QuitMenu;

	public GameObject Upsell;

	public GameObject Combi;

	public GameObject ServerSelection;

	public GameObject Cashmall;

	public GameObject UserStore;

	public GameObject Enchant;

	public GameObject Rule;

	public GameObject FirstUse;

	public cnGuiFirstUse guiFirstUse;

	public Texture CombatTexture;

	public Texture LoadTexture;

	public Texture BackTexture;

	public Texture WhiteTexture;

	private cnOwnAvatarStatus myowstatus;

	private cnAvatarStatus myavstatus;

	private Status mystatus;

	private cnAvatarThirdPersonMove mymove;

	private NanoContainer nanoContainer;

	private cnAvatarAnimation myani;

	private Transform myuser;

	private float fFadeTimer;

	private eFadeType FadeType;

	private GameObject[] GameModes = new GameObject[31];

	private ManagerFunc[] arrayModeCallFunc = new ManagerFunc[31];

	private ManagerFunc[] arrayReceiveCallFunc = new ManagerFunc[31];

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[29];

	public float fMaxCombatTime = 5f;

	private GameObject CurrentMode;

	private GameObject LinkGameMode;

	private int iCurMode = -1;

	private int iLinkMode = -1;

	public static string OwnName = "GameFrame";

	private long iSerialKey;

	private int iServerPortNum;

	private string strID;

	public bool Loading;

	private bool bHelpKeyDown;

	public cnHelpMode helpMode;

	public static bool bHelp;

	public static bool bNanoUp;

	public static int iMaxNano;

	private bool bTradeComnfirmCancel;

	private float fNoInputTime;

	private float _NoInputTimeOut = 900f;

	private float fGabageTime = 350f;

	private float fTime;

	private bool bTimeOut;

	public static bool bHack;

	public static ulong enterTime;

	public static long localTime;

	private static bool bSetLocalState;

	private cnGUINanocom pGUINanocom;

	private bool bVehicleExpirationFirstuse;

	private bool bDongReady;

	private static bool bDongReadySucc;

	public GameObject SoundObj;

	public Texture vExpireTex;

	private void Awake()
	{
		StartCoroutine(SetLocalState());
		int num = 0;
		while (!bSetLocalState)
		{
			num++;
			Thread.Sleep(1000);
			if (num > 0)
			{
				break;
			}
		}
		transform.name = OwnName;
		arrayCallFunc[0] = CreateGameMode;
		arrayCallFunc[1] = ChangeGameMode;
		arrayCallFunc[2] = GetCurrentMode;
		arrayCallFunc[3] = SendToElement;
		arrayCallFunc[4] = SendToMode;
		arrayCallFunc[5] = ReceivePacket;
		arrayCallFunc[6] = SetId;
		arrayCallFunc[7] = SetSerialKey;
		arrayCallFunc[8] = SetServerPortNum;
		arrayCallFunc[9] = GetId;
		arrayCallFunc[10] = GetSerialKey;
		arrayCallFunc[11] = GetServerPortNum;
		arrayCallFunc[12] = LoadScreen;
		arrayCallFunc[13] = ReceiveSetCombatMode;
		arrayCallFunc[14] = SetAvatar;
		arrayCallFunc[15] = ReceiveFadeInOut;
		arrayCallFunc[16] = ReceiveAddFirstUse;
		arrayCallFunc[17] = ReceiveClearFirstUse;
		arrayCallFunc[18] = ReceiveGameGuidePressed;
		arrayCallFunc[19] = ReceiveInitHelp;
		arrayCallFunc[22] = ReceiveDisableHelp;
		arrayCallFunc[20] = ReceiveInitHelp2;
		arrayCallFunc[21] = ReceiveInitHelp3;
		arrayCallFunc[23] = ReceiveGetHelpOnOff;
		arrayCallFunc[24] = RecieveCloseFirstUseComputress;
		arrayCallFunc[25] = RecieveNanoUP;
		arrayCallFunc[26] = ReceiveSendToElementCallFunc;
		arrayCallFunc[27] = RecieveGetExitType;
		arrayCallFunc[28] = RecieveSetExitType;
		GameModes[5] = MainGame;
		GameModes[1] = LoginMode;
		GameModes[2] = CharacterSelection;
		GameModes[3] = CharacterCreation;
		GameModes[4] = NameCreation;
		GameModes[6] = UserEquip;
		GameModes[7] = Mission;
		GameModes[8] = Vendor;
		GameModes[9] = Pc2Pc;
		GameModes[10] = NpcIcon;
		GameModes[11] = Bank;
		GameModes[12] = Option;
		GameModes[13] = Launcher;
		GameModes[14] = Resurrect;
		GameModes[16] = RaceMode;
		GameModes[17] = RaceRankMode;
		GameModes[18] = Email;
		GameModes[19] = Transportation;
		GameModes[20] = Guide;
		GameModes[15] = WorldMap;
		GameModes[21] = DexterScene;
		GameModes[22] = NanoFreeTuning;
		GameModes[23] = QuitMenu;
		GameModes[24] = Upsell;
		GameModes[25] = Combi;
		GameModes[26] = ServerSelection;
		GameModes[27] = Cashmall;
		GameModes[28] = UserStore;
		GameModes[29] = Enchant;
		GameModes[30] = Rule;
		for (int i = 0; i < 31; i++)
		{
			if (GameModes[i] != null)
			{
				GameObject gameObject = GameObject.Find(GameModes[i].name);
				if (gameObject == null)
				{
					gameObject = UnityEngine.Object.Instantiate((UnityEngine.Object)GameModes[i]) as GameObject;
					GameModes[i] = gameObject;
				}
			}
		}
		if (FirstUse != null)
		{
			GameObject gameObject2 = GameObject.Find(FirstUse.name);
			if (gameObject2 == null)
			{
				gameObject2 = UnityEngine.Object.Instantiate((UnityEngine.Object)FirstUse) as GameObject;
				FirstUse = gameObject2;
			}
		}
		if ((bool)GameModes[5])
		{
			cnMainGame cnMainGame2 = GameModes[5].GetComponent(typeof(cnMainGame)) as cnMainGame;
			arrayModeCallFunc[5] = cnMainGame2.ReceiveEvent;
			arrayReceiveCallFunc[5] = cnMainGame2.ReceivePacket;
		}
		if ((bool)GameModes[1])
		{
			CnLoginMode cnLoginMode = GameModes[1].GetComponent(typeof(CnLoginMode)) as CnLoginMode;
			arrayModeCallFunc[1] = cnLoginMode.ReceiveEvent;
			arrayReceiveCallFunc[1] = cnLoginMode.ReceivePacket;
		}
		if ((bool)GameModes[2])
		{
			CnCharSelectionMode cnCharSelectionMode = GameModes[2].GetComponent(typeof(CnCharSelectionMode)) as CnCharSelectionMode;
			arrayModeCallFunc[2] = cnCharSelectionMode.ReceiveEvent;
			arrayReceiveCallFunc[2] = cnCharSelectionMode.ReceivePacket;
		}
		if ((bool)GameModes[3])
		{
			CnCharCreationMode cnCharCreationMode = GameModes[3].GetComponent(typeof(CnCharCreationMode)) as CnCharCreationMode;
			arrayModeCallFunc[3] = cnCharCreationMode.ReceiveEvent;
			arrayReceiveCallFunc[3] = cnCharCreationMode.ReceivePacket;
		}
		if ((bool)GameModes[4])
		{
			CnCharNameCreationMode cnCharNameCreationMode = GameModes[4].GetComponent(typeof(CnCharNameCreationMode)) as CnCharNameCreationMode;
			arrayModeCallFunc[4] = cnCharNameCreationMode.ReceiveEvent;
			arrayReceiveCallFunc[4] = cnCharNameCreationMode.ReceivePacket;
		}
		if ((bool)GameModes[6])
		{
			CnEquip cnEquip = GameModes[6].GetComponent(typeof(CnEquip)) as CnEquip;
			arrayModeCallFunc[6] = cnEquip.ReceiveEvent;
			arrayReceiveCallFunc[6] = cnEquip.ReceivePacket;
		}
		if ((bool)GameModes[7])
		{
			cnMissionJournal cnMissionJournal2 = GameModes[7].GetComponent(typeof(cnMissionJournal)) as cnMissionJournal;
			arrayModeCallFunc[7] = cnMissionJournal2.ReceiveEvent;
			arrayReceiveCallFunc[7] = cnMissionJournal2.ReceivePacket;
		}
		if ((bool)GameModes[8])
		{
			cnVendor cnVendor2 = GameModes[8].GetComponent(typeof(cnVendor)) as cnVendor;
			arrayModeCallFunc[8] = cnVendor2.ReceiveEvent;
			arrayReceiveCallFunc[8] = cnVendor2.ReceivePacket;
		}
		if ((bool)GameModes[9])
		{
			cnTrade cnTrade2 = GameModes[9].GetComponent(typeof(cnTrade)) as cnTrade;
			arrayModeCallFunc[9] = cnTrade2.ReceiveEvent;
			arrayReceiveCallFunc[9] = cnTrade2.ReceivePacket;
		}
		if ((bool)GameModes[10])
		{
			NpcIconMode npcIconMode = GameModes[10].GetComponent(typeof(NpcIconMode)) as NpcIconMode;
			arrayModeCallFunc[10] = npcIconMode.ReceiveEvent;
			arrayReceiveCallFunc[10] = npcIconMode.ReceivePacket;
		}
		if ((bool)GameModes[11])
		{
			cnBank cnBank2 = GameModes[11].GetComponent(typeof(cnBank)) as cnBank;
			arrayModeCallFunc[11] = cnBank2.ReceiveEvent;
			arrayReceiveCallFunc[11] = cnBank2.ReceivePacket;
		}
		if ((bool)GameModes[12])
		{
			cnOptionMode cnOptionMode2 = GameModes[12].GetComponent(typeof(cnOptionMode)) as cnOptionMode;
			arrayModeCallFunc[12] = cnOptionMode2.ReceiveEvent;
			arrayReceiveCallFunc[12] = cnOptionMode2.ReceivePacket;
		}
		if ((bool)GameModes[13])
		{
			cnLauncher cnLauncher2 = GameModes[13].GetComponent(typeof(cnLauncher)) as cnLauncher;
			arrayModeCallFunc[13] = cnLauncher2.ReceiveEvent;
			arrayReceiveCallFunc[13] = cnLauncher2.ReceivePacket;
		}
		if ((bool)GameModes[14])
		{
			ResurrectMode resurrectMode = GameModes[14].GetComponent(typeof(ResurrectMode)) as ResurrectMode;
			arrayModeCallFunc[14] = resurrectMode.ReceiveEvent;
			arrayReceiveCallFunc[14] = resurrectMode.ReceivePacket;
		}
		if ((bool)GameModes[16])
		{
			cnRaceMode cnRaceMode2 = GameModes[16].GetComponent(typeof(cnRaceMode)) as cnRaceMode;
			arrayModeCallFunc[16] = cnRaceMode2.ReceiveEvent;
			arrayReceiveCallFunc[16] = cnRaceMode2.ReceivePacket;
		}
		if ((bool)GameModes[17])
		{
			cnRaceRankMode cnRaceRankMode2 = GameModes[17].GetComponent(typeof(cnRaceRankMode)) as cnRaceRankMode;
			arrayModeCallFunc[17] = cnRaceRankMode2.ReceiveEvent;
			arrayReceiveCallFunc[17] = cnRaceRankMode2.ReceivePacket;
		}
		if ((bool)GameModes[18])
		{
			EmailMode emailMode = GameModes[18].GetComponent(typeof(EmailMode)) as EmailMode;
			arrayModeCallFunc[18] = emailMode.ReceiveEvent;
			arrayReceiveCallFunc[18] = emailMode.ReceivePacket;
		}
		if ((bool)GameModes[19])
		{
			cnTrans cnTrans2 = GameModes[19].GetComponent(typeof(cnTrans)) as cnTrans;
			arrayModeCallFunc[19] = cnTrans2.ReceiveEvent;
			arrayReceiveCallFunc[19] = cnTrans2.ReceivePacket;
		}
		if ((bool)GameModes[20])
		{
			cnGuideMode cnGuideMode2 = GameModes[20].GetComponent(typeof(cnGuideMode)) as cnGuideMode;
			arrayModeCallFunc[20] = cnGuideMode2.ReceiveEvent;
			arrayReceiveCallFunc[20] = cnGuideMode2.ReceivePacket;
		}
		if ((bool)GameModes[15])
		{
			WorldMapMode worldMapMode = GameModes[15].GetComponent(typeof(WorldMapMode)) as WorldMapMode;
			arrayModeCallFunc[15] = worldMapMode.ReceiveEvent;
			arrayReceiveCallFunc[15] = worldMapMode.ReceivePacket;
		}
		if ((bool)GameModes[21])
		{
			cnDexterShipEventScene cnDexterShipEventScene2 = GameModes[21].GetComponent(typeof(cnDexterShipEventScene)) as cnDexterShipEventScene;
			arrayModeCallFunc[21] = cnDexterShipEventScene2.ReceiveEvent;
			arrayReceiveCallFunc[21] = cnDexterShipEventScene2.ReceivePacket;
		}
		if ((bool)GameModes[22])
		{
			NanoFreeTuningMode nanoFreeTuningMode = GameModes[22].GetComponent(typeof(NanoFreeTuningMode)) as NanoFreeTuningMode;
			arrayModeCallFunc[22] = nanoFreeTuningMode.ReceiveEvent;
			arrayReceiveCallFunc[22] = nanoFreeTuningMode.ReceivePacket;
		}
		if ((bool)GameModes[23])
		{
			cnQuit cnQuit2 = GameModes[23].GetComponent(typeof(cnQuit)) as cnQuit;
			arrayModeCallFunc[23] = cnQuit2.ReceiveEvent;
			arrayReceiveCallFunc[23] = cnQuit2.ReceivePacket;
		}
		if ((bool)GameModes[24])
		{
			cnUpsell cnUpsell2 = GameModes[24].GetComponent(typeof(cnUpsell)) as cnUpsell;
			arrayModeCallFunc[24] = cnUpsell2.ReceiveEvent;
			arrayReceiveCallFunc[24] = cnUpsell2.ReceivePacket;
		}
		if ((bool)GameModes[25])
		{
			cnCombiMode cnCombiMode2 = GameModes[25].GetComponent(typeof(cnCombiMode)) as cnCombiMode;
			arrayModeCallFunc[25] = cnCombiMode2.ReceiveEvent;
			arrayReceiveCallFunc[25] = cnCombiMode2.ReceivePacket;
		}
		if ((bool)GameModes[26])
		{
			CnServerSelectionMode cnServerSelectionMode = GameModes[26].GetComponent(typeof(CnServerSelectionMode)) as CnServerSelectionMode;
			arrayModeCallFunc[26] = cnServerSelectionMode.ReceiveEvent;
			arrayReceiveCallFunc[26] = cnServerSelectionMode.ReceivePacket;
		}
		if ((bool)GameModes[27])
		{
			cnCashmallMode cnCashmallMode2 = GameModes[27].GetComponent(typeof(cnCashmallMode)) as cnCashmallMode;
			arrayModeCallFunc[27] = cnCashmallMode2.ReceiveEvent;
			arrayReceiveCallFunc[27] = cnCashmallMode2.ReceivePacket;
		}
		if ((bool)GameModes[28])
		{
			cnStore cnStore2 = GameModes[28].GetComponent(typeof(cnStore)) as cnStore;
			arrayModeCallFunc[28] = cnStore2.ReceiveEvent;
			arrayReceiveCallFunc[28] = cnStore2.ReceivePacket;
		}
		if ((bool)GameModes[29])
		{
			cnEnchantMode cnEnchantMode2 = GameModes[29].GetComponent(typeof(cnEnchantMode)) as cnEnchantMode;
			arrayModeCallFunc[29] = cnEnchantMode2.ReceiveEvent;
			arrayReceiveCallFunc[29] = cnEnchantMode2.ReceivePacket;
		}
		if ((bool)GameModes[30])
		{
			cnRule cnRule2 = GameModes[30].GetComponent(typeof(cnRule)) as cnRule;
			arrayModeCallFunc[30] = cnRule2.ReceiveEvent;
			arrayReceiveCallFunc[30] = cnRule2.ReceivePacket;
		}
		if (FirstUse != null)
		{
			guiFirstUse = FirstUse.GetComponent(typeof(cnGuiFirstUse)) as cnGuiFirstUse;
		}
		myGameFrame = this;
		pGUINanocom = UnityEngine.Object.FindObjectOfType(typeof(cnGUINanocom)) as cnGUINanocom;
	}

	private static IEnumerator SetLocalState()
	{
		_ = 85;
		_003C_003Ec__CompilerGenerated19 obj = new _003C_003Ec__CompilerGenerated19(0);
		return obj;
	}

	private bool LoadSetLocalState()
	{
		if (Application.platform == RuntimePlatform.WebGLPlayer)
		{
			string text = "local.php";
			Logger.Log("Connecting to " + text);
			WWW wWW = new WWW(text);
			int num = 0;
			while (wWW.error != null)
			{
				num++;
				wWW = new WWW(text);
				if (num > 5)
				{
					break;
				}
			}
			if (wWW.text.Length == 0)
			{
				Debug.LogError("local.php has a zero length.  Using default login server info");
				return false;
			}
			Debug.Log("local data " + wWW.text);
			localized.SetLocalState(wWW.text);
			return true;
		}
		if (!AssetLoader.UseWWW())
		{
			localized.SetEditerMode();
		}
		return false;
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.FuncNumber](myevent);
	}

	private void Start()
	{
		StartCoroutine(LoadEffect());
	}

	public static void DongReady()
	{
		bDongReadySucc = false;
	}

	public static bool IsReadyForPlay()
	{
		return bDongReadySucc;
	}

	private void Update()
	{
		if (Time.deltaTime > 0.1f)
		{
		}
		GameCondition.UpdateGameCondition();
		switch (FadeType)
		{
		case eFadeType.In:
			fFadeTimer -= Time.deltaTime * 2f;
			if (fFadeTimer < 0f)
			{
				FadeType = eFadeType.None;
			}
			break;
		case eFadeType.Out:
			fFadeTimer += Time.deltaTime * 2f;
			if (fFadeTimer > 1f)
			{
				FadeType = eFadeType.None;
			}
			break;
		case eFadeType.WIn:
			fFadeTimer -= Time.deltaTime * 2f;
			if (fFadeTimer < 0f)
			{
				FadeType = eFadeType.None;
			}
			break;
		case eFadeType.WOut:
			fFadeTimer += Time.deltaTime * 2f;
			if (fFadeTimer > 1f)
			{
				FadeType = eFadeType.None;
			}
			break;
		}
		if (cnOption.graphicOption.bWindow == Screen.fullScreen && iCurMode != 12 && bSaveResolution)
		{
			cnOption.graphicOption.SetResolution(Screen.width, Screen.height, !Screen.fullScreen);
			cnOption.graphicOption.Save();
		}
		if (Input.GetKeyDown(KeyCode.F9))
		{
			cnOption.ToggleScreen();
		}
		if ((bool)myani && (bool)myavstatus && myani.iVehicle == 0 && (bool)myavstatus.VehicleObj)
		{
			UnityEngine.Object.Destroy(myavstatus.VehicleObj);
		}
		if (guiFirstUse != null && iCurMode != 1 && iCurMode != 2 && iCurMode != 3 && iCurMode != 4 && iCurMode != 21 && DongLoader.IsReadyForPlay())
		{
			guiFirstUse.UpdateFirstUse();
		}
		if (bHelp)
		{
			helpMode.UpdateHelp();
		}
		else if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Help))
		{
			OnGuide();
		}
		if (DongLoader.IsReadyForPlay())
		{
			if (!bDongReady)
			{
				cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_LOADING_COMPLETE
				{
					iPC_ID = 0
				}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_LOADING_COMPLETE)), iPackID: 318767245);
				Logger.LogWarning("@@ SEND sP_CL2FE_REQ_PC_LOADING_COMPLETE  ");
				nanoContainer.MapLoadComplet();
			}
			bDongReady = true;
			if (bVehicleExpirationFirstuse)
			{
				cnFirstUseSysManager.CheckCondition(71);
				bVehicleExpirationFirstuse = false;
			}
		}
		else
		{
			bDongReady = false;
			bDongReadySucc = false;
		}
		if (GameModes[5] != null && (CurrentMode == GameModes[5] || LinkGameMode == GameModes[5]) && CurrentMode != GameModes[28])
		{
			if (IsReadyForPlay())
			{
				if (!ConfigurableInput.bInputUpdate)
				{
					fNoInputTime += Time.deltaTime;
					if (fGabageTime < fNoInputTime)
					{
						fGabageTime += fGabageTime;
						DongLoader.GabageCollect();
					}
				}
				else
				{
					fNoInputTime = 0f;
				}
				if (fNoInputTime > _NoInputTimeOut && !bTimeOut)
				{
					cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_EXIT
					{
						iID = mystatus.iID
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_EXIT)), iPackID: 318767106);
					bTimeOut = true;
					cnSystemMessageManager.SendSystemMessageBox(gameObject, 151, "InputTimeOut", "", (string[])null);
				}
				ConfigurableInput.bInputUpdate = false;
			}
			else
			{
				fNoInputTime = 0f;
				fGabageTime = 350f;
			}
		}
		if (Loading && !IsReadyForPlay())
		{
			Screen.lockCursor = false;
		}
	}

	private void ReceiveFadeInOut(cnEvent myevent)
	{
		FadeType = (eFadeType)myevent[0];
		switch (FadeType)
		{
		case eFadeType.In:
			fFadeTimer = 1f;
			break;
		case eFadeType.Out:
			fFadeTimer = 0f;
			break;
		case eFadeType.WIn:
			fFadeTimer = 1f;
			break;
		case eFadeType.WOut:
			fFadeTimer = 0f;
			break;
		}
	}

	private void SetAvatar(cnEvent myevent)
	{
		myuser = (Transform)myevent[0];
		mymove = myuser.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
		myowstatus = myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		myavstatus = myuser.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		mystatus = myuser.GetComponent(typeof(Status)) as Status;
		nanoContainer = myuser.GetComponent(typeof(NanoContainer)) as NanoContainer;
		myani = myuser.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
	}

	private void EnAbleComponent(GameObject obj, bool bEnable)
	{
		Component[] components = obj.GetComponents(typeof(Behaviour));
		Component[] array = components;
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			Behaviour behaviour = (Behaviour)array[i];
			behaviour.enabled = bEnable;
		}
		components = obj.GetComponents(typeof(Renderer));
		Component[] array2 = components;
		int num2 = array2.Length;
		for (int j = 0; j < num2; j++)
		{
			Renderer renderer = (Renderer)array2[j];
			renderer.enabled = bEnable;
		}
	}

	private void ActiveObjects(GameObject obj, bool bFlag)
	{
		EnAbleComponent(obj, bFlag);
		Transform transform = obj.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			ActiveObjects(transform.GetChild(i).gameObject, bFlag);
		}
	}

	public void CreateGameMode(cnEvent myevent)
	{
		for (int i = 0; i < 31; i++)
		{
			if ((bool)GameModes[i])
			{
				ActiveObjects(GameModes[i], bFlag: false);
			}
		}
		ActiveObjects(GameModes[(int)myevent[0]], bFlag: true);
		if ((int)myevent[0] == 1 || (int)myevent[0] == 2 || (int)myevent[0] == 3 || (int)myevent[0] == 4)
		{
			LinkGameMode = null;
			iLinkMode = -1;
		}
		else if ((CurrentMode != null && CurrentMode == GameModes[5]) || LinkGameMode == GameModes[5])
		{
			LinkGameMode = GameModes[5];
			iLinkMode = 5;
			ActiveObjects(LinkGameMode, bFlag: true);
			LinkGameMode.SendMessage("HideMenu", myevent);
			SoundUtil.Playsound("Open_Screen");
		}
		iCurMode = (int)myevent[0];
		CurrentMode = GameModes[(int)myevent[0]];
		myevent.iReturn = 1;
		Logger.Log("CreateGameMode:" + iCurMode);
		if (iCurMode == 6 || iCurMode == 7 || iCurMode == 8 || iCurMode == 9 || iCurMode == 11 || iCurMode == 12 || iCurMode == 15 || iCurMode == 18 || iCurMode == 20)
		{
			cnAvatarAnimation cnAvatarAnimation2 = myuser.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
			if (!cnAvatarAnimation2.bInvenMode && !cnAvatarAnimation2.IsSpecialAnimation())
			{
				SoundUtil.Playsound("Open_Screen");
				cnAvatarAnimation2.SetInvenMode(bFlag: true);
				cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_SPECIAL_STATE_SWITCH
				{
					iPC_ID = mystatus.iID,
					iSpecialStateFlag = 16
				}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_SPECIAL_STATE_SWITCH)), iPackID: 318767226);
			}
		}
		if (CurrentMode == GameModes[5])
		{
			CurrentMode.SendMessage("ShowMenu", myevent);
			CurrentMode.SendMessage("ForceShowNanoMenu", false);
		}
	}

	public void ChangeGameMode(cnEvent myevent)
	{
		if (cntutorialscript.IsLock(cntutorialscript.eLock.ModeChange))
		{
			Logger.Log("Tutorial Mode change lock!!!!");
		}
		else
		{
			if (CurrentMode == GameModes[5])
			{
				return;
			}
			for (int i = 0; i < 31; i++)
			{
				if ((bool)GameModes[i])
				{
					ActiveObjects(GameModes[i], bFlag: false);
				}
			}
			if (LinkGameMode != null)
			{
				iCurMode = iLinkMode;
				iLinkMode = -1;
				if (LinkGameMode == GameModes[5])
				{
					SoundUtil.Playsound("Close_Screen");
				}
				CurrentMode = LinkGameMode;
				ActiveObjects(LinkGameMode, bFlag: true);
				if (CurrentMode == GameModes[5])
				{
					CurrentMode.SendMessage("ShowMenu", myevent);
					CurrentMode.SendMessage("ForceShowNanoMenu", false);
					if (!cntutorialscript.bTutorial)
					{
						CurrentMode.SendMessage("CheckUpsell", myevent);
					}
					cnPlayerCamera cnPlayerCamera2 = Camera.main.GetComponent(typeof(cnPlayerCamera)) as cnPlayerCamera;
					cnPlayerCamera2.EndSubTarget();
					cnEvent cnEvent2 = new cnEvent(5, 9, 17);
					cnEvent2[0] = false;
					cnEvent.SendEvent(cnEvent2);
				}
			}
			if (iCurMode != 14)
			{
				cnAvatarAnimation cnAvatarAnimation2 = myuser.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
				if (cnAvatarAnimation2.bInvenMode)
				{
					SoundUtil.Playsound("Close_Screen");
					cnAvatarAnimation2.SetInvenMode(bFlag: false);
					cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_SPECIAL_STATE_SWITCH
					{
						iPC_ID = mystatus.iID,
						iSpecialStateFlag = 16
					}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_SPECIAL_STATE_SWITCH)), iPackID: 318767226);
				}
			}
			myowstatus.SetHP(mystatus.iCurHP);
			myevent.iReturn = 1;
		}
	}

	public void GetCurrentMode(cnEvent myevent)
	{
		if (CurrentMode != null)
		{
			myevent.Add(iCurMode);
		}
		if (LinkGameMode != null)
		{
			myevent.Add(iLinkMode);
		}
	}

	public void SendToElement(cnEvent myevent)
	{
		if (CurrentMode != null)
		{
			arrayModeCallFunc[iCurMode](myevent);
		}
	}

	private void SendToMode(cnEvent myevent)
	{
		int num = (int)myevent[0];
		if ((bool)GameModes[num])
		{
			myevent.ValueList.RemoveAt(0);
			if (arrayModeCallFunc[num] != null)
			{
				arrayModeCallFunc[num](myevent);
			}
		}
	}

	private void ReceiveSetCombatMode(cnEvent myevent)
	{
		SendCombatMode();
	}

	private void SendCombatMode()
	{
		if (IsReadyForPlay())
		{
			if (!GameCondition.IsEventCondition(eCondition.eC_Combat))
			{
				cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_COMBAT_BEGIN
				{
					iPC_ID = mystatus.iID
				}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_COMBAT_BEGIN)), iPackID: 318767155);
			}
			GameCondition.SetGameCondition(eCondition.eC_Combat, true, EndCombatMode, Time.time);
		}
	}

	private int EndCombatMode(sEventConditionState pState)
	{
		float num = (float)pState.ValueList[0];
		if (Time.time - num > fMaxCombatTime && GameCondition.IsEventCondition(eCondition.eC_Combat) && IsReadyForPlay())
		{
			GameCondition.SetGameCondition(eCondition.eC_Combat, Enable: false);
			cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_COMBAT_END
			{
				iPC_ID = mystatus.iID
			}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_COMBAT_END)), iPackID: 318767156);
			return 1;
		}
		return 0;
	}

	private void EndGame()
	{
		if (!Application.isEditor)
		{
			cnEvent sendevent = new cnEvent(9, 6);
			cnEvent.SendEvent(sendevent);
			WorldDataContainer.SkipUpdate(bskip: true);
			bSaveResolution = false;
			Application.ExternalCall("PageOut", gameObject);
		}
	}

	private void SyncEpElement(ulong SvrTime, bool bForce)
	{
		int num = (int)((float)(DateTime.Now.Ticks - localTime) * 1E-07f);
		int num2 = (int)((float)(SvrTime - enterTime) * 0.001f);
		num = (int)(Time.time - fTime);
		if (num2 + 15 < num && !bHack)
		{
			cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_EXIT
			{
				iID = mystatus.iID
			}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_EXIT)), iPackID: 318767106);
			bTimeOut = true;
			cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_Ok, gameObject, "InputTimeOut", "", "Some irregularities have been found with your connection to the server, so your game will be closed.2");
			Debug.Log("speed check 2");
			bHack = true;
		}
		uiServerTime = SvrTime;
		if (!GameCondition.IsCallCoolTime(11) || bForce)
		{
			GameFrameEpContainer.SyncEpElement(SvrTime);
		}
	}

	private void DuplicateOut()
	{
		if (CurrentMode == GameModes[5] || LinkGameMode == GameModes[5])
		{
			cnEvent cnEvent2 = new cnEvent(2, 4, 32);
			cnEvent2[0] = 5;
			cnEvent.SendEvent(cnEvent2);
		}
	}

	private IEnumerator LoadEffect()
	{
		_ = 86;
		_003C_003Ec__CompilerGenerated20 obj = new _003C_003Ec__CompilerGenerated20(0);
		return obj;
	}

	private IEnumerator LoadVehicle(Transform user)
	{
		_ = 87;
		_003C_003Ec__CompilerGenerated21 obj = new _003C_003Ec__CompilerGenerated21(0, this);
		obj._003C22_003Auser_003E = user;
		return obj;
	}

	private void ReceivePacket(cnEvent myEvent)
	{
		if (myEvent == null)
		{
			return;
		}
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		if (csSocketData2 == null)
		{
			return;
		}
		Logger.Log($"Packet {csSocketData2.GetPacketType():X}");
		switch (csSocketData2.GetPacketType())
		{
		case 553648149u:
		case 822083805u:
			cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_Ok, base.gameObject, "DuplicateOut", "", "This account has been logged in from another location. This connection has been ended.");
			break;
		case 822083586u:
		{
			Logger.Log(" check pcenter succ");
			sP_FE2CL_REP_PC_ENTER_SUCC structT18 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_ENTER_SUCC>(0);
			csSocketManager.EKey = csSocketManager.Creat_64Bit_Key(structT18.uiSvrTime, structT18.iID + 1, structT18.PCLoadData2CL.iFusionMatter + 1);
			bDongReady = false;
			bDongReadySucc = false;
			ReceivePacketToMode(myEvent);
			GameObject manager = GlobalManager.GetManager(14);
			cnBuddySystemManager cnBuddySystemManager2 = manager.GetComponent(typeof(cnBuddySystemManager)) as cnBuddySystemManager;
			cnBuddySystemManager2.InitList();
			cnBuddySystemManager2.m_iBuddyWarpCooltime = structT18.PCLoadData2CL.iBuddyWarpTime - (int)(structT18.uiSvrTime / 1000);
			if (cnBuddySystemManager2.m_iBuddyWarpCooltime < 0)
			{
				cnBuddySystemManager2.m_iBuddyWarpCooltime = 0;
			}
			cnBuddySystemManager2.fCooltimeChk = Time.realtimeSinceStartup;
			AssetLoader.bFullScreen = true;
			bTimeOut = false;
			enterTime = structT18.uiSvrTime;
			localTime = DateTime.Now.Ticks;
			fTime = Time.time;
			cnEvent sendevent3 = new cnEvent(11, 17);
			cnEvent.SendEvent(sendevent3);
			sendevent3 = new cnEvent(11, 6);
			cnEvent.SendEvent(sendevent3);
			break;
		}
		case 822083585u:
			Debug.Log("PC Enter fail (error code : " + csSocketData2.GetStructT<sP_FE2CL_REP_PC_ENTER_FAIL>(0).iErrorCode + ")");
			cnSystemMessageManager.SendSystemMessageBox(base.gameObject, 152, "EndGame", "", (string[])null);
			break;
		case 822083821u:
		{
			Logger.Log("sudden dead");
			sP_FE2CL_PC_SUDDEN_DEAD structT63 = csSocketData2.GetStructT<sP_FE2CL_PC_SUDDEN_DEAD>(0);
			if (mystatus.iID == structT63.iPC_ID)
			{
				myowstatus.SetHP(structT63.iHP);
				cnEvent cnEvent32 = new cnEvent(8, 3);
				cnEvent32[0] = myuser;
				cnEvent32[1] = 0;
				cnEvent32[2] = structT63.iDamage;
				cnEvent.SendEvent(cnEvent32);
			}
			else
			{
				Transform transform23 = UserContainer.SearchPlayer(structT63.iPC_ID);
				if ((bool)transform23)
				{
					transform23.SendMessage("Dead");
				}
			}
			break;
		}
		case 822083607u:
		{
			cnSystemMessageManager.SetFocusOUt(focus: false);
			sP_FE2CL_REP_PC_REGEN_SUCC structT22 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_REGEN_SUCC>(0);
			cnEvent cnEvent14 = new cnEvent(5, 9, 0);
			cnEvent14[0] = structT22;
			cnEvent.SendEvent(cnEvent14);
			Vector3 kVec = default;
			CoordUtil.ServerToClient(ref structT22.PCRegenData.iX, ref structT22.PCRegenData.iY, ref structT22.PCRegenData.iZ, ref kVec);
			SoundUtil.Playsound("Resurrectm_Warp");
			if (structT22.bMoveLocation == 1)
			{
				cnEvent14 = new cnEvent(5, 7);
				cnEvent.SendEvent(cnEvent14);
				cnEvent14 = new cnEvent(4, 9);
				cnEvent.SendEvent(cnEvent14);
				cnEvent14 = new cnEvent(7, 3);
				cnEvent.SendEvent(cnEvent14);
				cnEvent14 = new cnEvent(6, 3);
				cnEvent.SendEvent(cnEvent14);
				DongLoader.GabageCollect();
				Logger.Log("Regen Gabage Collect");
			}
			ReceivePacketToMode(myEvent);
			cnAvatarThirdPersonMove cnAvatarThirdPersonMove2 = myuser.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
			cnAvatarThirdPersonMove2.bEnableSendPacket = true;
			break;
		}
		case 553648150u:
			cnEvent.SendPacket(Packet: new sP_CL2LS_REP_LIVE_CHECK
			{
				iTempValue = 0
			}, iSize: Marshal.SizeOf(typeof(sP_CL2LS_REP_LIVE_CHECK)), iPackID: 301989900);
			break;
		case 822083792u:
		{
			sP_FE2CL_REQ_LIVE_CHECK structT135 = csSocketData2.GetStructT<sP_FE2CL_REQ_LIVE_CHECK>(0);
			cnEvent.SendPacket(Packet: new sP_CL2FE_REP_LIVE_CHECK
			{
				iTempValue = structT135.iTempValue
			}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REP_LIVE_CHECK)), iPackID: 318767221);
			break;
		}
		case 822083589u:
		{
			sP_FE2CL_REP_PC_EXIT_SUCC structT111 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_EXIT_SUCC>(0);
			csSocketManager.bConnetOut = true;
			switch ((uint)structT111.iExitCode)
			{
			case 0u:
				cnSystemMessageManager.SendSystemMessageBox(base.gameObject, 121, "EndGame", "", (string[])null);
				break;
			case 1u:
				if (iExitType == 10001)
				{
					iExitType = 11000;
				}
				else if (!bTimeOut)
				{
					EndGame();
				}
				break;
			case 2u:
				cnSystemMessageManager.SendSystemMessageBox(base.gameObject, 123, "EndGame", "", (string[])null);
				break;
			case 3u:
				cnSystemMessageManager.SendSystemMessageBox(base.gameObject, 124, "EndGame", "", (string[])null);
				break;
			case 4u:
				cnSystemMessageManager.SendSystemMessageBox(base.gameObject, 125, "EndGame", "", (string[])null);
				break;
			case 5u:
				cnSystemMessageManager.SendSystemMessageBox(base.gameObject, 126, "EndGame", "", (string[])null);
				break;
			case 6u:
				cnSystemMessageManager.SendSystemMessageBox(base.gameObject, 127, "EndGame", "", (string[])null);
				break;
			case 99u:
				cnSystemMessageManager.SendSystemMessageBox(base.gameObject, 128, "EndGame", "", (string[])null);
				break;
			}
			break;
		}
		case 822083587u:
		{
			sP_FE2CL_PC_NEW structT110 = csSocketData2.GetStructT<sP_FE2CL_PC_NEW>(0);
			UserContainer.AddPlayer(structT110.PCAppearanceData);
			sPCAppearanceData pCAppearanceData = structT110.PCAppearanceData;
			Transform transform41 = UserContainer.SearchPlayer(pCAppearanceData.iID);
			if (!transform41)
			{
				break;
			}
			cnAvatarAnimation cnAvatarAnimation6 = transform41.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
			cnAvatarStatus cnAvatarStatus11 = transform41.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
			if (pCAppearanceData.iPCState == 8)
			{
				cnAvatarStatus11.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: false);
				ItemElement itemElement3 = (ItemElement)TableContainer.GetTableData(26, 0, cnAvatarStatus11.iEquipSlot[8]);
				cnAvatarAnimation6.iVehicle = itemElement3.m_iEquipType;
				cnAvatarAnimation6.AvatarMoveForce(0);
				Debug.Log("Vehicle StartCoroutine" + pCAppearanceData.iID);
				StartCoroutine(LoadVehicle(transform41));
			}
			else if (pCAppearanceData.iPCState == 3 || pCAppearanceData.iPCState == 1 || pCAppearanceData.iPCState == 2 || pCAppearanceData.iPCState == 0)
			{
				cnAvatarStatus11.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: true);
				cnAvatarAnimation6.iVehicle = 0;
				cnAvatarAnimation6.AvatarMoveForce(0);
				if ((bool)cnAvatarStatus11.VehicleObj)
				{
					Debug.Log("Vehicle Destroy");
					UnityEngine.Object.Destroy(cnAvatarStatus11.VehicleObj);
					cnAvatarStatus11.VehicleObj = null;
				}
				else
				{
					Debug.Log("Vehicle StopCoroutine");
					StopCoroutine("LoadVehicle");
				}
			}
			Status status15 = transform41.GetComponent(typeof(Status)) as Status;
			status15.UpdateVehicleSpd();
			break;
		}
		case 822083590u:
			UserContainer.DelayDeletePlayer(csSocketData2.GetStructT<sP_FE2CL_PC_EXIT>(0).iID);
			break;
		case 822083591u:
		{
			sP_FE2CL_PC_AROUND structT85 = csSocketData2.GetStructT<sP_FE2CL_PC_AROUND>(0);
			for (int num14 = 0; num14 < structT85.iPCCnt; num14++)
			{
				sPCAppearanceData structT86 = csSocketData2.GetStructT<sPCAppearanceData>(Marshal.SizeOf(typeof(sPCAppearanceData)) * num14 + Marshal.SizeOf(typeof(sP_FE2CL_PC_AROUND)));
				UserContainer.AddPlayer(structT86);
				Transform transform32 = UserContainer.SearchPlayer(structT86.iID);
				if (!transform32)
				{
					continue;
				}
				cnAvatarAnimation cnAvatarAnimation4 = transform32.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
				cnAvatarStatus cnAvatarStatus7 = transform32.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				if (structT86.iPCState == 8)
				{
					cnAvatarStatus7.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: false);
					ItemElement itemElement2 = (ItemElement)TableContainer.GetTableData(26, 0, cnAvatarStatus7.iEquipSlot[8]);
					cnAvatarAnimation4.iVehicle = itemElement2.m_iEquipType;
					cnAvatarAnimation4.AvatarMoveForce(0);
					Debug.Log("Vehicle StartCoroutine" + structT86.iID);
					StartCoroutine(LoadVehicle(transform32));
				}
				else if (structT86.iPCState == 3 || structT86.iPCState == 1 || structT86.iPCState == 2 || structT86.iPCState == 0)
				{
					cnAvatarStatus7.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: true);
					cnAvatarAnimation4.iVehicle = 0;
					cnAvatarAnimation4.AvatarMoveForce(0);
					if ((bool)cnAvatarStatus7.VehicleObj)
					{
						Debug.Log("Vehicle Destroy");
						UnityEngine.Object.Destroy(cnAvatarStatus7.VehicleObj);
						cnAvatarStatus7.VehicleObj = null;
					}
					else
					{
						Debug.Log("Vehicle StopCoroutine");
						StopCoroutine("LoadVehicle");
					}
				}
				Status status11 = transform32.GetComponent(typeof(Status)) as Status;
				status11.UpdateVehicleSpd();
			}
			break;
		}
		case 822083600u:
		{
			sP_FE2CL_AROUND_DEL_PC structT39 = csSocketData2.GetStructT<sP_FE2CL_AROUND_DEL_PC>(0);
			for (int num2 = 0; num2 < structT39.iPCCnt; num2++)
			{
				int structT40 = csSocketData2.GetStructT<int>(4 * num2 + Marshal.SizeOf(typeof(sP_FE2CL_AROUND_DEL_PC)));
				UserContainer.DelayDeletePlayer(structT40);
			}
			break;
		}
		case 822083592u:
		{
			sP_FE2CL_PC_MOVE structT127 = csSocketData2.GetStructT<sP_FE2CL_PC_MOVE>(0);
			if (structT127.iID == mystatus.iID)
			{
				SyncEpElement(structT127.iSvrTime, bForce: false);
				break;
			}
			Transform transform43 = UserContainer.SearchPlayer(structT127.iID);
			UserMoveController userMoveController14 = transform43.GetComponent(typeof(UserMoveController)) as UserMoveController;
			if ((bool)userMoveController14)
			{
				userMoveController14.Move(structT127);
			}
			SyncEpElement(structT127.iSvrTime, bForce: false);
			break;
		}
		case 822083704u:
		{
			sP_FE2CL_PC_MOVEPLATFORM structT101 = csSocketData2.GetStructT<sP_FE2CL_PC_MOVEPLATFORM>(0);
			if (structT101.iPC_ID == mystatus.iID)
			{
				SyncEpElement(structT101.iSvrTime, bForce: false);
				break;
			}
			Transform transform37 = UserContainer.SearchPlayer(structT101.iPC_ID);
			UserMoveController userMoveController11 = transform37.GetComponent(typeof(UserMoveController)) as UserMoveController;
			if ((bool)userMoveController11)
			{
				userMoveController11.MovePlatform(structT101);
			}
			SyncEpElement(structT101.iSvrTime, bForce: false);
			break;
		}
		case 822083764u:
		{
			sP_FE2CL_PC_MOVETRANSPORTATION structT13 = csSocketData2.GetStructT<sP_FE2CL_PC_MOVETRANSPORTATION>(0);
			if (structT13.iPC_ID == mystatus.iID)
			{
				SyncEpElement(structT13.iSvrTime, bForce: false);
				break;
			}
			Transform transform5 = UserContainer.SearchPlayer(structT13.iPC_ID);
			UserMoveController userMoveController2 = transform5.GetComponent(typeof(UserMoveController)) as UserMoveController;
			if ((bool)userMoveController2)
			{
				userMoveController2.MoveTransportation(structT13);
			}
			SyncEpElement(structT13.iSvrTime, bForce: false);
			break;
		}
		case 822083705u:
		{
			sP_FE2CL_PC_SLOPE structT130 = csSocketData2.GetStructT<sP_FE2CL_PC_SLOPE>(0);
			if (structT130.iPC_ID == mystatus.iID)
			{
				SyncEpElement(structT130.iSvrTime, bForce: false);
				break;
			}
			Transform transform44 = UserContainer.SearchPlayer(structT130.iPC_ID);
			UserMoveController userMoveController15 = transform44.GetComponent(typeof(UserMoveController)) as UserMoveController;
			if ((bool)userMoveController15)
			{
				userMoveController15.MoveSlope(structT130);
			}
			SyncEpElement(structT130.iSvrTime, bForce: false);
			break;
		}
		case 822083593u:
		{
			sP_FE2CL_PC_STOP structT102 = csSocketData2.GetStructT<sP_FE2CL_PC_STOP>(0);
			if (structT102.iID == mystatus.iID)
			{
				SyncEpElement(structT102.iSvrTime, bForce: false);
				break;
			}
			Transform transform38 = UserContainer.SearchPlayer(structT102.iID);
			UserMoveController userMoveController12 = transform38.GetComponent(typeof(UserMoveController)) as UserMoveController;
			if ((bool)userMoveController12)
			{
				userMoveController12.Stop(structT102);
			}
			SyncEpElement(structT102.iSvrTime, bForce: false);
			break;
		}
		case 822083594u:
		{
			sP_FE2CL_PC_JUMP structT62 = csSocketData2.GetStructT<sP_FE2CL_PC_JUMP>(0);
			if (structT62.iID == mystatus.iID)
			{
				SyncEpElement(structT62.iSvrTime, bForce: false);
				break;
			}
			Transform transform22 = UserContainer.SearchPlayer(structT62.iID);
			UserMoveController userMoveController7 = transform22.GetComponent(typeof(UserMoveController)) as UserMoveController;
			if ((bool)userMoveController7)
			{
				userMoveController7.Jump(structT62);
			}
			SyncEpElement(structT62.iSvrTime, bForce: false);
			break;
		}
		case 822083701u:
		{
			sP_FE2CL_PC_JUMPPAD structT9 = csSocketData2.GetStructT<sP_FE2CL_PC_JUMPPAD>(0);
			if (structT9.iPC_ID == mystatus.iID)
			{
				SyncEpElement(structT9.iSvrTime, bForce: false);
				break;
			}
			Transform transform4 = UserContainer.SearchPlayer(structT9.iPC_ID);
			UserMoveController userMoveController = transform4.GetComponent(typeof(UserMoveController)) as UserMoveController;
			if ((bool)userMoveController)
			{
				userMoveController.JumpPad(structT9);
			}
			SyncEpElement(structT9.iSvrTime, bForce: false);
			break;
		}
		case 822083873u:
		{
			sP_FE2CL_PC_BELT structT132 = csSocketData2.GetStructT<sP_FE2CL_PC_BELT>(0);
			if (structT132.iPC_ID == mystatus.iID)
			{
				SyncEpElement(structT132.iSvrTime, bForce: false);
				break;
			}
			Transform transform45 = UserContainer.SearchPlayer(structT132.iPC_ID);
			UserMoveController userMoveController16 = transform45.GetComponent(typeof(UserMoveController)) as UserMoveController;
			if ((bool)userMoveController16)
			{
				userMoveController16.MoveBelt(structT132);
			}
			SyncEpElement(structT132.iSvrTime, bForce: false);
			break;
		}
		case 822083872u:
		{
			sP_FE2CL_PC_ROPE structT112 = csSocketData2.GetStructT<sP_FE2CL_PC_ROPE>(0);
			if (structT112.iPC_ID == mystatus.iID)
			{
				SyncEpElement(structT112.iSvrTime, bForce: false);
				break;
			}
			Transform transform42 = UserContainer.SearchPlayer(structT112.iPC_ID);
			UserMoveController userMoveController13 = transform42.GetComponent(typeof(UserMoveController)) as UserMoveController;
			if ((bool)userMoveController13)
			{
				userMoveController13.MoveRope(structT112);
			}
			SyncEpElement(structT112.iSvrTime, bForce: false);
			break;
		}
		case 822083737u:
		{
			sP_FE2CL_PC_REGEN structT106 = csSocketData2.GetStructT<sP_FE2CL_PC_REGEN>(0);
			cnEvent cnEvent50 = new cnEvent(5, 8, 5);
			cnEvent50[0] = structT106.PCRegenDataForOtherPC.iPC_ID;
			cnEvent50[1] = structT106;
			cnEvent.SendEvent(cnEvent50);
			break;
		}
		case 822083595u:
			NpcContainer.AddNpc(csSocketData2.GetStructT<sP_FE2CL_NPC_ENTER>(0).NPCAppearanceData);
			break;
		case 822083598u:
			NpcContainer.AddNpc(csSocketData2.GetStructT<sP_FE2CL_NPC_NEW>(0).NPCAppearanceData);
			break;
		case 822083596u:
			NpcContainer.DelayDeleteNpc(csSocketData2.GetStructT<sP_FE2CL_NPC_EXIT>(0).iNPC_ID);
			break;
		case 822083599u:
		{
			sP_FE2CL_NPC_AROUND structT93 = csSocketData2.GetStructT<sP_FE2CL_NPC_AROUND>(0);
			for (int num17 = 0; num17 < structT93.iNPCCnt; num17++)
			{
				sNPCAppearanceData structT94 = csSocketData2.GetStructT<sNPCAppearanceData>(Marshal.SizeOf(typeof(sNPCAppearanceData)) * num17 + Marshal.SizeOf(typeof(sP_FE2CL_NPC_AROUND)));
				NpcContainer.AddNpc(structT94);
			}
			break;
		}
		case 822083601u:
		{
			sP_FE2CL_AROUND_DEL_NPC structT91 = csSocketData2.GetStructT<sP_FE2CL_AROUND_DEL_NPC>(0);
			for (int num16 = 0; num16 < structT91.iNPCCnt; num16++)
			{
				int structT92 = csSocketData2.GetStructT<int>(4 * num16 + Marshal.SizeOf(typeof(sP_FE2CL_AROUND_DEL_NPC)));
				NpcContainer.DelayDeleteNpc(structT92);
			}
			break;
		}
		case 822083597u:
		{
			sP_FE2CL_NPC_MOVE structT95 = csSocketData2.GetStructT<sP_FE2CL_NPC_MOVE>(0);
			Transform transform34 = NpcContainer.SearchNpc(structT95.iNPC_ID);
			NpcMoveController npcMoveController13 = transform34.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			npcMoveController13.Move(structT95);
			break;
		}
		case 822083757u:
			cnShinyContainer.AddShiny(csSocketData2.GetStructT<sP_FE2CL_SHINY_ENTER>(0).ShinyAppearanceData);
			break;
		case 822083759u:
			cnShinyContainer.AddShiny(csSocketData2.GetStructT<sP_FE2CL_SHINY_NEW>(0).ShinyAppearanceData);
			break;
		case 822083760u:
		{
			sP_FE2CL_SHINY_AROUND structT83 = csSocketData2.GetStructT<sP_FE2CL_SHINY_AROUND>(0);
			for (int num13 = 0; num13 < structT83.iShinyCnt; num13++)
			{
				sShinyAppearanceData structT84 = csSocketData2.GetStructT<sShinyAppearanceData>(Marshal.SizeOf(typeof(sP_FE2CL_SHINY_AROUND)) + Marshal.SizeOf(typeof(sShinyAppearanceData)) * num13);
				cnShinyContainer.AddShiny(structT84);
			}
			break;
		}
		case 822083758u:
			cnShinyContainer.DeleteShiny(csSocketData2.GetStructT<sP_FE2CL_SHINY_EXIT>(0).iShinyID);
			break;
		case 822083761u:
		{
			sP_FE2CL_AROUND_DEL_SHINY structT70 = csSocketData2.GetStructT<sP_FE2CL_AROUND_DEL_SHINY>(0);
			for (int num11 = 0; num11 < structT70.iShinyCnt; num11++)
			{
				int structT71 = csSocketData2.GetStructT<int>(Marshal.SizeOf(typeof(sP_FE2CL_AROUND_DEL_SHINY)) + 4 * num11);
				cnShinyContainer.DeleteShiny(structT71);
			}
			break;
		}
		case 822083763u:
		{
			sP_FE2CL_REP_SHINY_PICKUP_SUCC structT72 = csSocketData2.GetStructT<sP_FE2CL_REP_SHINY_PICKUP_SUCC>(0);
			cnEvent cnEvent35 = new cnEvent(2, 4, 21);
			cnEvent35[0] = 5;
			cnEvent35[1] = structT72;
			cnEvent.SendEvent(cnEvent35);
			break;
		}
		case 822083739u:
		{
			sP_FE2CL_TRANSPORTATION_ENTER structT59 = csSocketData2.GetStructT<sP_FE2CL_TRANSPORTATION_ENTER>(0);
			if (structT59.AppearanceData.eTT == 3)
			{
				cnBusContainer.AddBus(structT59.AppearanceData);
			}
			break;
		}
		case 822083742u:
		{
			sP_FE2CL_TRANSPORTATION_NEW structT46 = csSocketData2.GetStructT<sP_FE2CL_TRANSPORTATION_NEW>(0);
			if (structT46.AppearanceData.eTT == 3)
			{
				cnBusContainer.AddBus(structT46.AppearanceData);
			}
			break;
		}
		case 822083740u:
		{
			sP_FE2CL_TRANSPORTATION_EXIT structT23 = csSocketData2.GetStructT<sP_FE2CL_TRANSPORTATION_EXIT>(0);
			if (structT23.eTT == 3)
			{
				cnBusContainer.DelayDeleteBus(structT23.iT_ID);
			}
			break;
		}
		case 822083743u:
		{
			sP_FE2CL_TRANSPORTATION_AROUND structT19 = csSocketData2.GetStructT<sP_FE2CL_TRANSPORTATION_AROUND>(0);
			for (int m = 0; m < structT19.iCnt; m++)
			{
				sTransportationAppearanceData structT20 = csSocketData2.GetStructT<sTransportationAppearanceData>(Marshal.SizeOf(typeof(sTransportationAppearanceData)) * m + Marshal.SizeOf(typeof(sP_FE2CL_TRANSPORTATION_AROUND)));
				if (structT20.eTT == 3)
				{
					cnBusContainer.AddBus(structT20);
				}
			}
			break;
		}
		case 822083744u:
		{
			sP_FE2CL_AROUND_DEL_TRANSPORTATION structT4 = csSocketData2.GetStructT<sP_FE2CL_AROUND_DEL_TRANSPORTATION>(0);
			if (structT4.eTT == 3 && structT4.iCnt > 0)
			{
				for (int i = 0; i < structT4.iCnt; i++)
				{
					int structT5 = csSocketData2.GetStructT<int>(Marshal.SizeOf(typeof(sP_FE2CL_AROUND_DEL_TRANSPORTATION)) + 4 * i);
					cnBusContainer.DelayDeleteBus(structT5);
				}
			}
			break;
		}
		case 822083741u:
		{
			sP_FE2CL_TRANSPORTATION_MOVE structT136 = csSocketData2.GetStructT<sP_FE2CL_TRANSPORTATION_MOVE>(0);
			if (structT136.eTT == 3)
			{
				cnBusMoveController cnBusMoveController3 = cnBusContainer.SearchBus(structT136.iT_ID);
				Vector3 kVec7 = Vector3.zero;
				CoordUtil.ServerToClient(ref structT136.iToX, ref structT136.iToY, ref structT136.iToZ, ref kVec7);
				float fSpeed = CoordUtil.Distance_SToC(structT136.iSpeed);
				cnBusMoveController3.Goto(kVec7, fSpeed);
			}
			break;
		}
		case 822083622u:
		{
			sP_FE2CL_REP_NANO_EQUIP_SUCC structT10 = csSocketData2.GetStructT<sP_FE2CL_REP_NANO_EQUIP_SUCC>(0);
			cnEvent cnEvent9 = new cnEvent(5, 9, 3);
			cnEvent9[0] = structT10;
			cnEvent.SendEvent(cnEvent9);
			SoundUtil.Playsound("Nano_Equipped");
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083623u:
		{
			sP_FE2CL_REP_NANO_UNEQUIP_SUCC structT11 = csSocketData2.GetStructT<sP_FE2CL_REP_NANO_UNEQUIP_SUCC>(0);
			cnEvent cnEvent10 = new cnEvent(5, 9, 4);
			cnEvent10[0] = structT11;
			cnEvent.SendEvent(cnEvent10);
			SoundUtil.Playsound("Nano_Unequipped");
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083625u:
		{
			sP_FE2CL_REP_NANO_TUNE_SUCC structT128 = csSocketData2.GetStructT<sP_FE2CL_REP_NANO_TUNE_SUCC>(0);
			if (myowstatus.aNanoBank[structT128.iNanoID].iSkillID == 0)
			{
				bool flag2 = true;
				for (int num21 = 0; num21 < 3; num21++)
				{
					if (myowstatus.iNanoSlot[num21] == structT128.iNanoID)
					{
						flag2 = false;
						break;
					}
				}
				if (flag2)
				{
					for (int num22 = 0; num22 < 3; num22++)
					{
						if (myowstatus.iNanoSlot[num22] <= 0)
						{
							cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_NANO_EQUIP
							{
								iNanoID = structT128.iNanoID,
								iNanoSlotNum = (short)num22
							}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_NANO_EQUIP)), iPackID: 318767117);
							break;
						}
					}
				}
			}
			cnEvent cnEvent101 = new cnEvent(5, 9, 21);
			cnEvent101[0] = structT128;
			cnEvent.SendEvent(cnEvent101);
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083624u:
		{
			sP_FE2CL_REP_NANO_ACTIVE_SUCC structT123 = csSocketData2.GetStructT<sP_FE2CL_REP_NANO_ACTIVE_SUCC>(0);
			cnEvent cnEvent65 = new cnEvent(5, 9, 5);
			cnEvent65[0] = structT123;
			cnEvent.SendEvent(cnEvent65);
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083626u:
		{
			sP_FE2CL_NANO_ACTIVE structT113 = csSocketData2.GetStructT<sP_FE2CL_NANO_ACTIVE>(0);
			cnEvent cnEvent55 = new cnEvent(5, 8, 7);
			cnEvent55[0] = structT113.iPC_ID;
			cnEvent55[1] = structT113;
			cnEvent.SendEvent(cnEvent55);
			break;
		}
		case 822083667u:
		{
			NanoFreeTuningMode nanoFreeTuningMode = GameModes[22].GetComponent(typeof(NanoFreeTuningMode)) as NanoFreeTuningMode;
			nanoFreeTuningMode.bKilledFusion = true;
			sP_FE2CL_REP_PC_NANO_CREATE_SUCC structT109 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_NANO_CREATE_SUCC>(0);
			cnEvent cnEvent53 = new cnEvent(5, 9, 20);
			cnEvent53[0] = structT109;
			cnEvent.SendEvent(cnEvent53);
			cnEvent53 = new cnEvent(5, 16, 2);
			cnEvent53[0] = 5;
			cnEvent53[1] = 0;
			cnEvent53[2] = structT109.Nano.iID - 1;
			cnEvent53[3] = structT109.Nano;
			cnEvent53[4] = 0;
			cnEvent.SendEvent(cnEvent53);
			cnEvent53 = new cnEvent(12, 19);
			cnEvent53[0] = 1;
			cnEvent.SendEvent(cnEvent53);
			if (!bNanoUp)
			{
				cnEvent sendevent9 = new cnEvent(12, 28);
				cnEvent.SendEvent(sendevent9);
			}
			else if (iMaxNano >= mystatus.iLevel)
			{
				cnNanoDisplayInfo cnNanoDisplayInfo2 = new cnNanoDisplayInfo();
				cnNanoDisplayInfo2.SetData(19, structT109.Nano.iID, 0, mystatus.iLevel, bNext: false);
				sP_CL2FE_REQ_NANO_TUNE sP_CL2FE_REQ_NANO_TUNE2 = new sP_CL2FE_REQ_NANO_TUNE
				{
					iNanoID = (short)cnNanoDisplayInfo2.iID,
					iTuneID = (short)cnNanoDisplayInfo2.arrTuneInfo[0].iTuneNum
				};
				cnEvent cnEvent54 = new cnEvent(3, 2);
				csSocketData csSocketData3 = new csSocketData();
				csSocketData3.InitPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_NANO_TUNE)), 318767120);
				csSocketData3.SetStruct(sP_CL2FE_REQ_NANO_TUNE2, 0);
				cnEvent54[0] = csSocketData3;
				cnEvent.SendEvent(cnEvent54);
				if (iMaxNano == mystatus.iLevel)
				{
					bNanoUp = false;
				}
			}
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083634u:
		{
			sP_FE2CL_REP_CHARGE_NANO_STAMINA structT105 = csSocketData2.GetStructT<sP_FE2CL_REP_CHARGE_NANO_STAMINA>(0);
			cnEvent cnEvent49 = new cnEvent(5, 9, 6);
			cnEvent49[0] = structT105;
			cnEvent.SendEvent(cnEvent49);
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083635u:
		{
			sP_FE2CL_REP_PC_TICK structT100 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_TICK>(0);
			myowstatus.PCTick(structT100);
			if (structT100.bResetMissionFlag > 0)
			{
				cnMissionManager cnMissionManager2 = GameModes[7].GetComponent(typeof(cnMissionManager)) as cnMissionManager;
				for (int num20 = 0; num20 < cnMissionManager2.m_iRepeatQuestFlag.Length; num20++)
				{
					cnMissionManager2.m_iRepeatQuestFlag[num20] = 0L;
				}
			}
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083778u:
		case 822083784u:
		{
			sP_FE2CL_ANNOUNCE_MSG structT97 = csSocketData2.GetStructT<sP_FE2CL_ANNOUNCE_MSG>(0);
			cnEvent cnEvent45 = new cnEvent(10, 1);
			cnEvent45[0] = structT97.szAnnounceMsg;
			cnEvent45[1] = (float)structT97.iDuringTime;
			cnEvent.SendEvent(cnEvent45);
			break;
		}
		case 822083633u:
		{
			cnSystemMessageManager.SetFocusOUt(focus: false);
			sP_FE2CL_REP_PC_GOTO_SUCC structT96 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_GOTO_SUCC>(0);
			Vector3 kVec6 = default;
			CoordUtil.ServerToClient(ref structT96.iX, ref structT96.iY, ref structT96.iZ, ref kVec6);
			DongLoader.LoadPosition(kVec6);
			cnEvent cnEvent44 = new cnEvent(5, 9, 8);
			cnEvent44[0] = kVec6;
			cnEvent.SendEvent(cnEvent44);
			cnEvent44 = new cnEvent(5, 7);
			cnEvent.SendEvent(cnEvent44);
			cnEvent44 = new cnEvent(4, 9);
			cnEvent.SendEvent(cnEvent44);
			cnEvent44 = new cnEvent(7, 3);
			cnEvent.SendEvent(cnEvent44);
			cnEvent44 = new cnEvent(6, 3);
			cnEvent.SendEvent(cnEvent44);
			if (!myowstatus.bRingRace)
			{
				GameFrameEpContainer.ResetRings(kVec6);
			}
			mymove.bEnableSendPacket = true;
			break;
		}
		case 822083829u:
		{
			sP_FE2CL_REP_PC_TRANSPORT_WARP_SUCC structT87 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_TRANSPORT_WARP_SUCC>(0);
			cnEvent sendevent7 = new cnEvent(5, 7);
			cnEvent.SendEvent(sendevent7);
			sendevent7 = new cnEvent(4, 9);
			cnEvent.SendEvent(sendevent7);
			sendevent7 = new cnEvent(7, 3);
			cnEvent.SendEvent(sendevent7);
			cnBusContainer.RemoveAddBus(structT87.TransportationAppearanceData);
			Vector3 kVec4 = Vector3.zero;
			CoordUtil.ServerToClient(ref structT87.iLcX, ref structT87.iLcY, ref structT87.iLcZ, ref kVec4);
			cnBusMoveController cnBusMoveController2 = cnBusContainer.SearchBus(structT87.TransportationAppearanceData.iT_ID);
			if ((bool)cnBusMoveController2)
			{
				kVec4 += cnBusMoveController2.transform.position;
				mymove.transform.position = kVec4;
				mymove.enCol.currentBus = cnBusMoveController2;
				mymove.enCol.busPosition = cnBusMoveController2.transform.position;
			}
			mymove.bEnableSendPacket = true;
			break;
		}
		case 822083777u:
		{
			sP_FE2CL_REP_PC_WARP_USE_TRANSPORTATION_SUCC structT88 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_WARP_USE_TRANSPORTATION_SUCC>(0);
			cnEvent cnEvent39 = null;
			Vector3 kVec5 = default;
			CoordUtil.ServerToClient(ref structT88.iX, ref structT88.iY, ref structT88.iZ, ref kVec5);
			if (structT88.eTT == 1)
			{
				DongLoader.LoadPosition(kVec5);
				cnEvent39 = new cnEvent(5, 9, 8);
				cnEvent39[0] = kVec5;
				cnEvent.SendEvent(cnEvent39);
				cnEvent39 = new cnEvent(5, 7);
				cnEvent.SendEvent(cnEvent39);
				cnEvent39 = new cnEvent(4, 9);
				cnEvent.SendEvent(cnEvent39);
				cnEvent39 = new cnEvent(7, 3);
				cnEvent.SendEvent(cnEvent39);
				cnEvent39 = new cnEvent(6, 3);
				cnEvent.SendEvent(cnEvent39);
			}
			mymove.bEnableSendPacket = true;
			cnEvent39 = new cnEvent(5, 9, 9);
			cnEvent39[0] = structT88.iCandy;
			cnEvent.SendEvent(cnEvent39);
			GameFrameEpContainer.ResetRings(kVec5);
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083728u:
		{
			sP_FE2CL_REP_PC_WARP_USE_NPC_SUCC structT77 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_WARP_USE_NPC_SUCC>(0);
			Vector3 kVec3 = default;
			CoordUtil.ServerToClient(ref structT77.iX, ref structT77.iY, ref structT77.iZ, ref kVec3);
			DongLoader.LoadPosition(kVec3);
			cnEvent cnEvent36 = new cnEvent(5, 9, 8);
			cnEvent36[0] = kVec3;
			cnEvent.SendEvent(cnEvent36);
			cnEvent36 = new cnEvent(5, 7);
			cnEvent.SendEvent(cnEvent36);
			cnEvent36 = new cnEvent(4, 9);
			cnEvent.SendEvent(cnEvent36);
			cnEvent36 = new cnEvent(7, 3);
			cnEvent.SendEvent(cnEvent36);
			cnEvent36 = new cnEvent(6, 3);
			cnEvent.SendEvent(cnEvent36);
			if (myowstatus.bInsMap)
			{
				cnEvent36 = new cnEvent(12, 29);
				cnEvent.SendEvent(cnEvent36);
			}
			myowstatus.iTaros = structT77.iCandy;
			myowstatus.iRXCom = 0;
			myowstatus.bInsMap = false;
			myowstatus.iInsMapNum = 0;
			myowstatus.bRingRace = false;
			if (structT77.eIL != 4)
			{
				cnEvent36 = new cnEvent(5, 16, 2);
				cnEvent36[0] = structT77.eIL;
				cnEvent36[1] = 0;
				cnEvent36[2] = structT77.iItemSlotNum;
				cnEvent36[3] = structT77.Item;
				cnEvent.SendEvent(cnEvent36);
			}
			Logger.Log("Receive Warp Npc packet");
			GameFrameEpContainer.ResetRings(myuser.position);
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083729u:
		{
			sP_FE2CL_REP_PC_WARP_USE_NPC_FAIL structT78 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_WARP_USE_NPC_FAIL>(0);
			bDongReadySucc = true;
			Logger.Log("warp fail " + structT78.iErrorCode);
			mymove.bEnableSendPacket = true;
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083604u:
		{
			sP_FE2CL_PC_ATTACK_NPCs_SUCC structT73 = csSocketData2.GetStructT<sP_FE2CL_PC_ATTACK_NPCs_SUCC>(0);
			myowstatus.iBatteryWpn = structT73.iBatteryW;
			SendCombatMode();
			for (int num12 = 0; num12 < structT73.iNPCCnt; num12++)
			{
				sAttackResult structT74 = csSocketData2.GetStructT<sAttackResult>(Marshal.SizeOf(typeof(sP_FE2CL_PC_ATTACK_NPCs_SUCC)) + Marshal.SizeOf(typeof(sAttackResult)) * num12);
				Transform transform28 = NpcContainer.SearchNpc(structT74.iID);
				if ((bool)transform28)
				{
					NpcMoveController npcMoveController12 = transform28.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
					npcMoveController12.AttackResult(structT74);
				}
				BulletGenData bulletGenData7 = new BulletGenData();
				bulletGenData7.pSrcObject = myuser;
				bulletGenData7.pDstObject = transform28;
				bulletGenData7.m_bDamageNumber = true;
				bulletGenData7.m_iPriority = 0;
				if ((structT74.iHitFlag & 2) == 2)
				{
					bulletGenData7.m_iDamageType = 7;
				}
				else
				{
					bulletGenData7.m_iDamageType = 0;
				}
				bulletGenData7.m_iDamageValue = structT74.iDamage;
				BulletContainer.SetDamage(bulletGenData7);
			}
			break;
		}
		case 822083842u:
		{
			sP_FE2CL_PC_ATTACK_CHARs_SUCC structT67 = csSocketData2.GetStructT<sP_FE2CL_PC_ATTACK_CHARs_SUCC>(0);
			myowstatus.iBatteryWpn = structT67.iBatteryW;
			SendCombatMode();
			for (int num10 = 0; num10 < structT67.iTargetCnt; num10++)
			{
				sAttackResult structT68 = csSocketData2.GetStructT<sAttackResult>(Marshal.SizeOf(typeof(sP_FE2CL_PC_ATTACK_CHARs_SUCC)) + Marshal.SizeOf(typeof(sAttackResult)) * num10);
				Transform transform27;
				if (structT68.eCT == 4)
				{
					transform27 = NpcContainer.SearchNpc(structT68.iID);
					if ((bool)transform27)
					{
						NpcMoveController npcMoveController11 = transform27.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
						npcMoveController11.AttackResult(structT68);
					}
				}
				else
				{
					transform27 = UserContainer.SearchPlayer(structT68.iID);
					if ((bool)transform27)
					{
						UserMoveController userMoveController10 = transform27.GetComponent(typeof(UserMoveController)) as UserMoveController;
						userMoveController10.AttackResult(structT68);
					}
				}
				BulletGenData bulletGenData6 = new BulletGenData();
				bulletGenData6.pSrcObject = myuser;
				bulletGenData6.pDstObject = transform27;
				bulletGenData6.m_bDamageNumber = true;
				bulletGenData6.m_iPriority = 0;
				if ((structT68.iHitFlag & 2) == 2)
				{
					bulletGenData6.m_iDamageType = 7;
				}
				else
				{
					bulletGenData6.m_iDamageType = 0;
				}
				bulletGenData6.m_iDamageValue = structT68.iDamage;
				BulletContainer.SetDamage(bulletGenData6);
			}
			break;
		}
		case 822083843u:
		{
			sP_FE2CL_PC_ATTACK_CHARs structT64 = csSocketData2.GetStructT<sP_FE2CL_PC_ATTACK_CHARs>(0);
			Transform transform24 = null;
			int iBulletType5 = 0;
			for (int num9 = 0; num9 < structT64.iTargetCnt; num9++)
			{
				sAttackResult structT65 = csSocketData2.GetStructT<sAttackResult>(Marshal.SizeOf(typeof(sP_FE2CL_PC_ATTACK_CHARs)) + Marshal.SizeOf(typeof(sAttackResult)) * num9);
				if (num9 == 0)
				{
					transform24 = UserContainer.SearchPlayer(structT64.iPC_ID);
					if ((bool)transform24)
					{
						UserMoveController userMoveController8 = transform24.GetComponent(typeof(UserMoveController)) as UserMoveController;
						iBulletType5 = userMoveController8.Attack(structT65, 3);
					}
				}
				if (structT65.eCT == 4)
				{
					Transform transform25 = NpcContainer.SearchNpc(structT65.iID);
					if ((bool)transform25)
					{
						NpcMoveController npcMoveController10 = transform25.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
						npcMoveController10.AttackResult(structT65);
						AvatarUtil.MakeBullet(transform24, transform25, iBulletType5, 2);
					}
				}
				else if (mystatus.iID == structT65.iID)
				{
					BulletGenData bulletGenData5 = new BulletGenData();
					bulletGenData5.iBulletType = iBulletType5;
					bulletGenData5.pSrcObject = transform24;
					bulletGenData5.pDstObject = myuser;
					bulletGenData5.m_bDamageNumber = true;
					bulletGenData5.m_iDamageEvent = 0;
					bulletGenData5.m_iPriority = 0;
					if ((structT65.iHitFlag & 2) == 2)
					{
						bulletGenData5.m_iDamageType = 7;
					}
					else
					{
						bulletGenData5.m_iDamageType = 0;
					}
					bulletGenData5.m_iDamageValue = structT65.iDamage;
					BulletContainer.Add(bulletGenData5);
					SendCombatMode();
					cnEvent cnEvent33 = new cnEvent(5, 9, 11);
					cnEvent33[0] = structT65;
					cnEvent.SendEvent(cnEvent33);
				}
				else
				{
					Transform transform25 = UserContainer.SearchPlayer(structT65.iID);
					if ((bool)transform25)
					{
						UserMoveController userMoveController9 = transform24.GetComponent(typeof(UserMoveController)) as UserMoveController;
						userMoveController9.AttackResult(structT65);
						AvatarUtil.MakeBullet(transform24, transform25, iBulletType5, 3);
					}
				}
			}
			break;
		}
		case 822083605u:
		{
			sP_FE2CL_PC_ATTACK_NPCs structT60 = csSocketData2.GetStructT<sP_FE2CL_PC_ATTACK_NPCs>(0);
			Transform transform20 = null;
			int iBulletType4 = 0;
			for (int num8 = 0; num8 < structT60.iNPCCnt; num8++)
			{
				sAttackResult structT61 = csSocketData2.GetStructT<sAttackResult>(Marshal.SizeOf(typeof(sP_FE2CL_PC_ATTACK_NPCs)) + Marshal.SizeOf(typeof(sAttackResult)) * num8);
				if (num8 == 0)
				{
					transform20 = UserContainer.SearchPlayer(structT60.iPC_ID);
					if ((bool)transform20)
					{
						UserMoveController userMoveController6 = transform20.GetComponent(typeof(UserMoveController)) as UserMoveController;
						iBulletType4 = userMoveController6.Attack(structT61, 3);
					}
				}
				Transform transform21 = NpcContainer.SearchNpc(structT61.iID);
				if ((bool)transform21)
				{
					NpcMoveController npcMoveController9 = transform21.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
					npcMoveController9.AttackResult(structT61);
					AvatarUtil.MakeBullet(transform20, transform21, iBulletType4, 2);
				}
			}
			break;
		}
		case 822083606u:
		{
			int iID5 = mystatus.iID;
			sP_FE2CL_NPC_ATTACK_PCs structT52 = csSocketData2.GetStructT<sP_FE2CL_NPC_ATTACK_PCs>(0);
			cnEvent cnEvent27 = null;
			Transform transform16 = null;
			int iBulletType3 = 0;
			for (int num6 = 0; num6 < structT52.iPCCnt; num6++)
			{
				sAttackResult structT53 = csSocketData2.GetStructT<sAttackResult>(Marshal.SizeOf(typeof(sP_FE2CL_NPC_ATTACK_PCs)) + Marshal.SizeOf(typeof(sAttackResult)) * num6);
				if (num6 == 0)
				{
					transform16 = NpcContainer.SearchNpc(structT52.iNPC_ID);
					if ((bool)transform16)
					{
						NpcMoveController npcMoveController8 = transform16.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
						iBulletType3 = npcMoveController8.Attack(structT53, 2);
					}
				}
				if (iID5 == structT53.iID)
				{
					BulletGenData bulletGenData4 = new BulletGenData();
					bulletGenData4.iBulletType = iBulletType3;
					bulletGenData4.pSrcObject = transform16;
					bulletGenData4.pDstObject = myuser;
					bulletGenData4.m_bDamageNumber = true;
					bulletGenData4.m_iDamageEvent = 0;
					bulletGenData4.m_iPriority = 0;
					if ((structT53.iHitFlag & 2) == 2)
					{
						bulletGenData4.m_iDamageType = 7;
					}
					else
					{
						bulletGenData4.m_iDamageType = 0;
					}
					bulletGenData4.m_iDamageValue = structT53.iDamage;
					BulletContainer.Add(bulletGenData4);
					SendCombatMode();
					cnEvent27 = new cnEvent(5, 9, 11);
					cnEvent27[0] = structT53;
					cnEvent.SendEvent(cnEvent27);
				}
				else
				{
					Transform transform17 = UserContainer.SearchPlayer(structT53.iID);
					if ((bool)transform17)
					{
						UserMoveController userMoveController5 = transform17.GetComponent(typeof(UserMoveController)) as UserMoveController;
						userMoveController5.AttackResult(structT53);
						AvatarUtil.MakeBullet(transform16, transform17, iBulletType3, 3);
					}
				}
			}
			break;
		}
		case 822083717u:
		{
			sP_FE2CL_CHARACTER_ATTACK_CHARACTERs structT41 = csSocketData2.GetStructT<sP_FE2CL_CHARACTER_ATTACK_CHARACTERs>(0);
			Transform transform11 = null;
			int iBulletType = 0;
			for (int num3 = 0; num3 < structT41.iTargetCnt; num3++)
			{
				sAttackResult structT42 = csSocketData2.GetStructT<sAttackResult>(Marshal.SizeOf(typeof(sP_FE2CL_CHARACTER_ATTACK_CHARACTERs)) + Marshal.SizeOf(typeof(sAttackResult)) * num3);
				if (num3 == 0)
				{
					transform11 = NpcContainer.SearchNpc(structT41.iCharacterID);
					if ((bool)transform11)
					{
						NpcMoveController npcMoveController4 = transform11.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
						iBulletType = npcMoveController4.Attack(structT42, 3);
					}
				}
				Transform transform12 = NpcContainer.SearchNpc(structT42.iID);
				if ((bool)transform12)
				{
					NpcMoveController npcMoveController5 = transform12.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
					npcMoveController5.AttackResult(structT42);
					AvatarUtil.MakeBullet(transform11, transform12, iBulletType, 2);
				}
			}
			break;
		}
		case 822083844u:
		{
			sP_FE2CL_NPC_ATTACK_CHARs structT49 = csSocketData2.GetStructT<sP_FE2CL_NPC_ATTACK_CHARs>(0);
			int iID4 = mystatus.iID;
			Transform transform13 = null;
			int iBulletType2 = 0;
			for (int num4 = 0; num4 < structT49.iTargetCnt; num4++)
			{
				sAttackResult structT50 = csSocketData2.GetStructT<sAttackResult>(Marshal.SizeOf(typeof(sP_FE2CL_NPC_ATTACK_CHARs)) + Marshal.SizeOf(typeof(sAttackResult)) * num4);
				if (num4 == 0)
				{
					transform13 = NpcContainer.SearchNpc(structT49.iNPC_ID);
					if ((bool)transform13)
					{
						NpcMoveController npcMoveController6 = transform13.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
						iBulletType2 = ((structT50.eCT != 1) ? npcMoveController6.Attack(structT50, 3) : npcMoveController6.Attack(structT50, 2));
					}
				}
				if (structT50.eCT == 1)
				{
					if (structT50.iID == iID4)
					{
						BulletGenData bulletGenData3 = new BulletGenData();
						bulletGenData3.iBulletType = iBulletType2;
						bulletGenData3.pSrcObject = transform13;
						bulletGenData3.pDstObject = myuser;
						bulletGenData3.m_bDamageNumber = true;
						bulletGenData3.m_iDamageEvent = 0;
						bulletGenData3.m_iPriority = 0;
						if ((structT50.iHitFlag & 2) == 2)
						{
							bulletGenData3.m_iDamageType = 7;
						}
						else
						{
							bulletGenData3.m_iDamageType = 0;
						}
						bulletGenData3.m_iDamageValue = structT50.iDamage;
						BulletContainer.Add(bulletGenData3);
						SendCombatMode();
						cnEvent cnEvent26 = new cnEvent(5, 9, 11);
						cnEvent26[0] = structT50;
						cnEvent.SendEvent(cnEvent26);
					}
					else
					{
						Transform transform14 = UserContainer.SearchPlayer(structT50.iID);
						if ((bool)transform14)
						{
							UserMoveController userMoveController4 = transform14.GetComponent(typeof(UserMoveController)) as UserMoveController;
							userMoveController4.AttackResult(structT50);
							AvatarUtil.MakeBullet(transform13, transform14, iBulletType2, 3);
						}
					}
				}
				else
				{
					Transform transform15 = NpcContainer.SearchNpc(structT50.iID);
					if ((bool)transform15)
					{
						NpcMoveController npcMoveController7 = transform15.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
						npcMoveController7.AttackResult(structT50);
						AvatarUtil.MakeBullet(transform13, transform15, iBulletType2, 2);
					}
				}
			}
			break;
		}
		case 822083643u:
		{
			sP_FE2CL_REP_PC_ROCKET_STYLE_FIRE_SUCC structT33 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_ROCKET_STYLE_FIRE_SUCC>(0);
			cnEvent cnEvent21 = new cnEvent(5, 9, 12);
			cnEvent21[0] = structT33;
			cnEvent.SendEvent(cnEvent21);
			break;
		}
		case 822083644u:
		{
			sP_FE2CL_PC_ROCKET_STYLE_FIRE structT34 = csSocketData2.GetStructT<sP_FE2CL_PC_ROCKET_STYLE_FIRE>(0);
			cnEvent cnEvent22 = new cnEvent(5, 8, 10);
			cnEvent22[0] = structT34.iPC_ID;
			cnEvent22[1] = structT34;
			cnEvent.SendEvent(cnEvent22);
			break;
		}
		case 822083647u:
		{
			sP_FE2CL_REP_PC_GRENADE_STYLE_FIRE_SUCC structT31 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_GRENADE_STYLE_FIRE_SUCC>(0);
			cnEvent cnEvent19 = new cnEvent(5, 9, 13);
			cnEvent19[0] = structT31;
			cnEvent.SendEvent(cnEvent19);
			break;
		}
		case 822083648u:
		{
			sP_FE2CL_PC_GRENADE_STYLE_FIRE structT24 = csSocketData2.GetStructT<sP_FE2CL_PC_GRENADE_STYLE_FIRE>(0);
			cnEvent cnEvent15 = new cnEvent(5, 8, 11);
			cnEvent15[0] = structT24.iPC_ID;
			cnEvent15[1] = structT24;
			cnEvent.SendEvent(cnEvent15);
			break;
		}
		case 822083645u:
		{
			int iID2 = mystatus.iID;
			cnEvent cnEvent11 = new cnEvent(5, 8, 12);
			sP_FE2CL_PC_ROCKET_STYLE_HIT structT15 = csSocketData2.GetStructT<sP_FE2CL_PC_ROCKET_STYLE_HIT>(0);
			cnEvent11[0] = structT15.iPC_ID;
			cnEvent11[1] = (int)structT15.iBulletID;
			cnEvent11[2] = structT15.Bullet;
			for (int l = 0; l < structT15.iTargetCnt; l++)
			{
				sAttackResult structT16 = csSocketData2.GetStructT<sAttackResult>(Marshal.SizeOf(typeof(sP_FE2CL_PC_ROCKET_STYLE_HIT)) + Marshal.SizeOf(typeof(sAttackResult)) * l);
				Transform transform7 = null;
				if (structT16.eCT == 4)
				{
					transform7 = NpcContainer.SearchNpc(structT16.iID);
					if ((bool)transform7)
					{
						NpcMoveController npcMoveController2 = transform7.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
						npcMoveController2.AttackResult(structT16);
					}
				}
				else if (structT16.eCT == 1)
				{
					transform7 = UserContainer.SearchPlayer(structT16.iID);
					if ((bool)transform7)
					{
						UserMoveController userMoveController3 = transform7.GetComponent(typeof(UserMoveController)) as UserMoveController;
						userMoveController3.AttackResult(structT16);
					}
				}
				if (transform7 == null)
				{
					continue;
				}
				if (structT15.iPC_ID == iID2)
				{
					SendCombatMode();
					BulletGenData bulletGenData2 = new BulletGenData();
					bulletGenData2.pSrcObject = myuser;
					bulletGenData2.pDstObject = transform7;
					bulletGenData2.m_bDamageNumber = true;
					bulletGenData2.m_iPriority = 0;
					if ((structT16.iHitFlag & 2) == 2)
					{
						bulletGenData2.m_iDamageType = 7;
					}
					else
					{
						bulletGenData2.m_iDamageType = 0;
					}
					bulletGenData2.m_iDamageValue = structT16.iDamage;
					BulletContainer.SetDamage(bulletGenData2);
					SendCombatMode();
					cnEvent cnEvent12 = new cnEvent();
					cnEvent12[0] = bulletGenData2.m_iDamageType;
					cnEvent12[1] = bulletGenData2.m_iDamageValue;
					cnEvent12[2] = myuser;
					if (!transform7)
					{
						continue;
					}
					if (structT16.eCT == 4)
					{
						NpcMoveController npcMoveController3 = transform7.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
						if ((bool)npcMoveController3)
						{
							npcMoveController3.Damage(cnEvent12);
						}
						DamageMotion damageMotion2 = transform7.GetComponent(typeof(DamageMotion)) as DamageMotion;
						if ((bool)damageMotion2)
						{
							damageMotion2.Damage(cnEvent12);
						}
					}
					else if (structT16.eCT == 1)
					{
						cnAvatarStatus cnAvatarStatus5 = transform7.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
						if ((bool)cnAvatarStatus5)
						{
							cnAvatarStatus5.Damage(cnEvent12);
						}
					}
				}
				else
				{
					cnEvent11[3 + l] = transform7;
				}
			}
			if (structT15.iPC_ID != iID2)
			{
				cnEvent.SendEvent(cnEvent11);
			}
			break;
		}
		case 822083649u:
		{
			int iID = mystatus.iID;
			cnEvent cnEvent6 = new cnEvent(5, 8, 12);
			sP_FE2CL_PC_GRENADE_STYLE_HIT structT7 = csSocketData2.GetStructT<sP_FE2CL_PC_GRENADE_STYLE_HIT>(0);
			cnEvent6[0] = structT7.iPC_ID;
			cnEvent6[1] = (int)structT7.iBulletID;
			cnEvent6[2] = structT7.Bullet;
			for (int j = 0; j < structT7.iTargetCnt; j++)
			{
				sAttackResult structT8 = csSocketData2.GetStructT<sAttackResult>(Marshal.SizeOf(typeof(sP_FE2CL_PC_GRENADE_STYLE_HIT)) + Marshal.SizeOf(typeof(sAttackResult)) * j);
				cnEvent cnEvent7 = new cnEvent(4, 10, 3);
				cnEvent7[0] = structT8.iID;
				cnEvent7[1] = structT8;
				cnEvent.SendEvent(cnEvent7);
				if (cnEvent7.GetCount() <= 0)
				{
					continue;
				}
				Transform transform3 = (Transform)cnEvent7[0];
				if (structT7.iPC_ID == iID)
				{
					SendCombatMode();
					BulletGenData bulletGenData = new BulletGenData();
					bulletGenData.pSrcObject = myuser;
					bulletGenData.pDstObject = transform3;
					bulletGenData.m_bDamageNumber = true;
					bulletGenData.m_iPriority = 0;
					if ((structT8.iHitFlag & 2) == 2)
					{
						bulletGenData.m_iDamageType = 7;
					}
					else
					{
						bulletGenData.m_iDamageType = 0;
					}
					bulletGenData.m_iDamageValue = structT8.iDamage;
					BulletContainer.SetDamage(bulletGenData);
					SendCombatMode();
					cnEvent cnEvent8 = new cnEvent();
					cnEvent8[0] = bulletGenData.m_iDamageType;
					cnEvent8[1] = bulletGenData.m_iDamageValue;
					cnEvent8[2] = myuser;
					if ((bool)transform3)
					{
						NpcMoveController npcMoveController = transform3.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
						if ((bool)npcMoveController)
						{
							npcMoveController.Damage(cnEvent8);
						}
						DamageMotion damageMotion = transform3.GetComponent(typeof(DamageMotion)) as DamageMotion;
						if ((bool)damageMotion)
						{
							damageMotion.Damage(cnEvent8);
						}
					}
				}
				else
				{
					cnEvent6[3 + j] = transform3;
				}
			}
			if (structT7.iPC_ID != iID)
			{
				cnEvent.SendEvent(cnEvent6);
			}
			break;
		}
		case 822083610u:
		{
			sP_FE2CL_PC_ITEM_MOVE_SUCC structT133 = csSocketData2.GetStructT<sP_FE2CL_PC_ITEM_MOVE_SUCC>(0);
			cnEvent cnEvent104 = new cnEvent(5, 16, 10);
			cnEvent104[0] = structT133;
			cnEvent.SendEvent(cnEvent104);
			bool flag3 = false;
			Logger.Log("from : " + structT133.FromSlotItem.iOpt + " To: " + structT133.ToSlotItem.iOpt);
			if (structT133.eTo == 1 && structT133.eFrom == 0)
			{
				switch ((uint)structT133.iFromSlotNum)
				{
				case 0u:
				case 7u:
					SoundUtil.Playsound("Weapon_Unequipped");
					flag3 = true;
					break;
				case 1u:
				case 2u:
				case 3u:
				case 4u:
				case 5u:
				case 6u:
					SoundUtil.Playsound("Clothing_Unequipped");
					break;
				case 8u:
					SoundUtil.Playsound("Clothing_Unequipped");
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_VEHICLE_OFF)), 318767264, default(sP_CL2FE_REQ_PC_VEHICLE_OFF));
					break;
				}
			}
			if (structT133.eTo == 0 && structT133.eFrom == 1)
			{
				switch ((uint)structT133.iToSlotNum)
				{
				case 0u:
				case 7u:
					SoundUtil.Playsound("Weapon_Equipped");
					flag3 = true;
					break;
				case 1u:
				case 2u:
				case 3u:
				case 4u:
				case 5u:
				case 6u:
					SoundUtil.Playsound("Clothing_Equipped");
					Logger.Log("csDefines.EQUIP_SLOT_..");
					break;
				}
			}
			cnAvatarAnimation cnAvatarAnimation8 = UserContainer.GetPlayer().GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
			cnAvatarStatus cnAvatarStatus13 = UserContainer.GetPlayer().GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
			if (cnAvatarAnimation8.iVehicle > 0)
			{
				Debug.Log("jfkshfkjewjflewjfirwjflejfiweljfiewljfil1!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!D");
				cnAvatarStatus13.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: false);
			}
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083641u:
		{
			sP_FE2CL_REP_PC_ITEM_DELETE_SUCC structT129 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_ITEM_DELETE_SUCC>(0);
			cnEvent cnEvent102 = new cnEvent(5, 16, 0);
			cnEvent.SendEvent(cnEvent102, 1, 0, structT129.iSlotNum);
			OCSlotEntity oCSlotEntity5 = (OCSlotEntity)cnEvent102[0];
			int iItemTableID3 = oCSlotEntity5.Item.iItemTableID;
			sItemBase sItemBase4 = default;
			cnEvent cnEvent103 = new cnEvent(5, 16, 2);
			sItemBase4.iID = 0;
			if (structT129.eIL != 4)
			{
				cnEvent103[0] = structT129.eIL;
				cnEvent103[1] = 0;
				cnEvent103[2] = structT129.iSlotNum;
				cnEvent103[3] = sItemBase4;
				cnEvent.SendEvent(cnEvent103);
			}
			cnEvent103 = new cnEvent(11, 2);
			cnEvent.SendEvent(cnEvent103);
			ReceivePacketToMode(myEvent);
			InventoryManagerScript.CheckUseQuickitem(iItemTableID3);
			break;
		}
		case 822083681u:
		{
			sP_FE2CL_REP_PC_GIVE_ITEM_SUCC structT124 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_GIVE_ITEM_SUCC>(0);
			if (structT124.eIL != 4)
			{
				cnEvent cnEvent66 = new cnEvent(5, 16, 2);
				cnEvent66[0] = structT124.eIL;
				cnEvent66[1] = 0;
				cnEvent66[2] = structT124.iSlotNum;
				cnEvent66[3] = structT124.Item;
				Logger.Log("P_FE2CL_REP_PC_GIVE_ITEM_SUCC " + structT124.iSlotNum + " " + structT124.Item.iID + " " + structT124.Item.iOpt);
				cnEvent.SendEvent(cnEvent66);
			}
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083779u:
		{
			sP_FE2CL_REP_PC_SPECIAL_STATE_SWITCH_SUCC structT114 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_SPECIAL_STATE_SWITCH_SUCC>(0);
			if (mystatus.iID == structT114.iPC_ID)
			{
				mystatus.ProcessSpecialState(structT114.iSpecialState, structT114.iReqSpecialStateFlag);
			}
			break;
		}
		case 822083874u:
		{
			Transform player4 = UserContainer.GetPlayer();
			cnOwnAvatarStatus cnOwnAvatarStatus2 = player4.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			cnAvatarAnimation cnAvatarAnimation7 = player4.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
			cnAvatarStatus cnAvatarStatus12 = player4.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
			cnAvatarStatus12.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: false);
			ItemElement itemElement4 = (ItemElement)TableContainer.GetTableData(26, 0, cnAvatarStatus12.iEquipSlot[8]);
			cnAvatarAnimation7.iVehicle = itemElement4.m_iEquipType;
			cnAvatarAnimation7.AvatarMoveForce(0);
			GameObject gameObject2 = EffectController.InstantiateEffect(832, player4.position, player4.rotation);
			cnFirstUseSysManager.CheckCondition(72);
			StartCoroutine(LoadVehicle(player4));
			Status status16 = player4.GetComponent(typeof(Status)) as Status;
			status16.UpdateVehicleSpd();
			cnEvent sendevent10 = new cnEvent(11, 15);
			cnEvent.SendEvent(sendevent10);
			sP_CL2FE_REQ_NANO_ACTIVE sP_CL2FE_REQ_NANO_ACTIVE2 = new sP_CL2FE_REQ_NANO_ACTIVE
			{
				iNanoSlotNum = -1
			};
			if (cnAvatarStatus12.iCurActiveNanoSlot >= 0)
			{
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_NANO_ACTIVE)), 318767119, sP_CL2FE_REQ_NANO_ACTIVE2);
			}
			GameCondition.SetUpdateCoolTime(9);
			GameCondition.SetUpdateCoolTime(10);
			cnSystemMessageManager.SetFocusOUt(focus: false);
			SoundUtil.Playsound("Vehicle_GetOn");
			break;
		}
		case 822083875u:
			cnSystemMessageManager.SetFocusOUt(focus: false);
			break;
		case 822083876u:
		{
			Transform player2 = UserContainer.GetPlayer();
			cnAvatarAnimation cnAvatarAnimation5 = player2.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
			cnAvatarStatus cnAvatarStatus9 = player2.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
			cnAvatarAnimation5.iVehicle = 0;
			cnAvatarAnimation5.AvatarMoveForce(0);
			GameObject gameObject = EffectController.InstantiateEffect(832, player2.position, player2.rotation);
			cnAvatarStatus9.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: true);
			if ((bool)cnAvatarStatus9.VehicleObj)
			{
				Debug.Log("Vehicle Destroy");
				UnityEngine.Object.Destroy(cnAvatarStatus9.VehicleObj);
				cnAvatarStatus9.VehicleObj = null;
			}
			else
			{
				Debug.Log("Vehicle StopCoroutine");
				StopCoroutine("LoadVehicle");
			}
			if ((bool)SoundObj)
			{
				SoundObj.GetComponent<AudioSource>().Stop();
				UnityEngine.Object.Destroy(SoundObj);
				SoundObj = null;
			}
			Status status14 = player2.GetComponent(typeof(Status)) as Status;
			status14.UpdateVehicleSpd();
			cnEvent sendevent8 = new cnEvent(11, 15);
			cnEvent.SendEvent(sendevent8);
			cnSystemMessageManager.SetFocusOUt(focus: false);
			SoundUtil.Playsound("Vehicle_GetOff");
			break;
		}
		case 822083877u:
			cnSystemMessageManager.SetFocusOUt(focus: false);
			break;
		case 822083706u:
		{
			sP_FE2CL_PC_STATE_CHANGE structT82 = csSocketData2.GetStructT<sP_FE2CL_PC_STATE_CHANGE>(0);
			Transform transform31 = UserContainer.SearchPlayer(structT82.iPC_ID);
			if (!transform31)
			{
				break;
			}
			if (CurrentMode == GameModes[28])
			{
				cnEvent sendevent6 = new cnEvent(2, 3, 7);
				cnEvent.SendEvent(sendevent6, structT82.iPC_ID, (int)structT82.iState);
			}
			Status status9 = transform31.GetComponent(typeof(Status)) as Status;
			cnAvatarAnimation cnAvatarAnimation3 = transform31.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
			cnAvatarStatus cnAvatarStatus6 = transform31.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
			if (structT82.iState == 6)
			{
				cnAvatarAnimation3.SetInvenMode(bFlag: true);
			}
			else
			{
				cnAvatarAnimation3.SetInvenMode(bFlag: false);
			}
			status9.SetStreetStore(structT82.iState);
			if (structT82.iState == 8)
			{
				Transform player = UserContainer.GetPlayer();
				Status status10 = player.GetComponent(typeof(Status)) as Status;
				if (status10.iID != structT82.iPC_ID)
				{
					cnAvatarStatus6.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: false);
					ItemElement itemElement = (ItemElement)TableContainer.GetTableData(26, 0, cnAvatarStatus6.iEquipSlot[8]);
					cnAvatarAnimation3.iVehicle = itemElement.m_iEquipType;
					Debug.Log("Vehicle StartCoroutine" + structT82.iPC_ID);
					cnAvatarAnimation3.AvatarMoveForce(0);
					StartCoroutine(LoadVehicle(transform31));
					status9.UpdateVehicleSpd();
				}
			}
			else if (structT82.iState == 3 || structT82.iState == 1 || structT82.iState == 2 || structT82.iState == 0)
			{
				cnAvatarStatus6.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: true);
				cnAvatarAnimation3.iVehicle = 0;
				cnAvatarAnimation3.AvatarMoveForce(0);
				if ((bool)cnAvatarStatus6.VehicleObj)
				{
					Debug.Log("Vehicle Destroy");
					UnityEngine.Object.Destroy(cnAvatarStatus6.VehicleObj);
					cnAvatarStatus6.VehicleObj = null;
				}
				else
				{
					Debug.Log("Vehicle StopCoroutine");
					StopCoroutine("LoadVehicle");
				}
				status9.UpdateVehicleSpd();
			}
			break;
		}
		case 822083780u:
		{
			sP_FE2CL_PC_SPECIAL_STATE_CHANGE structT79 = csSocketData2.GetStructT<sP_FE2CL_PC_SPECIAL_STATE_CHANGE>(0);
			Transform transform30 = UserContainer.SearchPlayer(structT79.iPC_ID);
			if ((bool)transform30)
			{
				Status status8 = transform30.GetComponent(typeof(Status)) as Status;
				status8.ProcessSpecialState(structT79.iSpecialState, structT79.iReqSpecialStateFlag);
				cnAvatarAnimation cnAvatarAnimation2 = transform30.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
				if (((ulong)structT79.iSpecialState & 0x10uL) != 0L)
				{
					cnAvatarAnimation2.SetInvenMode(bFlag: true);
				}
				else
				{
					cnAvatarAnimation2.SetInvenMode(bFlag: false);
				}
			}
			break;
		}
		case 822083781u:
		{
			sP_FE2CL_GM_REP_PC_SET_VALUE structT80 = csSocketData2.GetStructT<sP_FE2CL_GM_REP_PC_SET_VALUE>(0);
			cnEvent cnEvent37 = new cnEvent(5, 9, 15);
			cnEvent37[0] = structT80;
			cnEvent.SendEvent(cnEvent37);
			break;
		}
		case 822083782u:
		{
			sP_FE2CL_GM_PC_CHANGE_VALUE structT75 = csSocketData2.GetStructT<sP_FE2CL_GM_PC_CHANGE_VALUE>(0);
			Transform transform29 = UserContainer.SearchPlayer(structT75.iPC_ID);
			if ((bool)transform29)
			{
				Status status7 = transform29.GetComponent(typeof(Status)) as Status;
				if (structT75.iSetValueType == 1)
				{
					status7.iCurHP = structT75.iSetValue;
				}
			}
			break;
		}
		case 822083783u:
		{
			sP_FE2CL_GM_REP_PC_LOCATION structT76 = csSocketData2.GetStructT<sP_FE2CL_GM_REP_PC_LOCATION>(0);
			string outstring = "UID: " + structT76.iTargetPC_UID + " ID: " + structT76.iTargetPC_ID + " Name: " + structT76.szTargetPC_FirstName + " " + structT76.szTargetPC_LastName + " Shard: " + structT76.iShardID + " MapType: " + structT76.iMapType + " MapID: " + structT76.iMapID + " MapNum: " + structT76.iMapNum + " Pos: " + ((float)structT76.iX * 0.01f).ToString() + "," + ((float)structT76.iY * 0.01f).ToString() + "," + ((float)structT76.iZ * 0.01f).ToString();
			cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_Ok, base.gameObject, "", "", outstring);
			break;
		}
		case 822083786u:
		{
			sP_FE2CL_REP_PC_CHANGE_LEVEL structT66 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_CHANGE_LEVEL>(0);
			Transform transform26 = UserContainer.SearchPlayer(structT66.iPC_ID);
			if ((bool)transform26)
			{
				Status status6 = transform26.GetComponent(typeof(Status)) as Status;
				status6.iLevel = structT66.iPC_Level;
				sP_FE2CL_PC_EVENT sP_FE2CL_PC_EVENT3 = new sP_FE2CL_PC_EVENT
				{
					iPC_ID = structT66.iPC_ID
				};
				if (localized.local == eLocal.US)
				{
					sP_FE2CL_PC_EVENT3.iEventID = 2;
				}
				else
				{
					sP_FE2CL_PC_EVENT3.iEventID = 1;
				}
				cnEvent sendevent5 = new cnEvent(5, 8, 19);
				cnEvent.SendEvent(sendevent5, sP_FE2CL_PC_EVENT3.iPC_ID, sP_FE2CL_PC_EVENT3);
			}
			break;
		}
		case 822083611u:
		{
			sP_FE2CL_PC_EQUIP_CHANGE structT69 = csSocketData2.GetStructT<sP_FE2CL_PC_EQUIP_CHANGE>(0);
			cnEvent cnEvent34 = new cnEvent(5, 8, 13);
			cnEvent34[0] = structT69.iPC_ID;
			cnEvent34[1] = structT69;
			cnEvent.SendEvent(cnEvent34);
			break;
		}
		case 822083680u:
		{
			sP_FE2CL_CHAR_TIME_BUFF_TIME_OUT structT58 = csSocketData2.GetStructT<sP_FE2CL_CHAR_TIME_BUFF_TIME_OUT>(0);
			if (structT58.eCT == 1)
			{
				Transform transform18 = UserContainer.SearchPlayer(structT58.iID);
				if ((bool)transform18)
				{
					Status status4 = transform18.GetComponent(typeof(Status)) as Status;
					status4.iSkillconditionBitFlag = structT58.iConditionBitFlag;
					status4.UpdateSkillBuff();
				}
			}
			else if (structT58.eCT == 2)
			{
				Transform transform19 = NpcContainer.SearchNpc(structT58.iID);
				if ((bool)transform19)
				{
					Status status5 = transform19.GetComponent(typeof(Status)) as Status;
					status5.iSkillconditionBitFlag = structT58.iConditionBitFlag;
					status5.UpdateSkillBuff();
				}
			}
			break;
		}
		case 822083807u:
		{
			sP_FE2CL_PC_BUFF_UPDATE structT57 = csSocketData2.GetStructT<sP_FE2CL_PC_BUFF_UPDATE>(0);
			cnEvent cnEvent31 = new cnEvent(5, 9, 16);
			cnEvent31[0] = structT57;
			cnEvent.SendEvent(cnEvent31);
			break;
		}
		case 822083864u:
		{
			sP_FE2CL_PC_CASH_BUFF_UPDATE structT54 = csSocketData2.GetStructT<sP_FE2CL_PC_CASH_BUFF_UPDATE>(0);
			cnEvent cnEvent28 = new cnEvent(5, 9, 22);
			cnEvent28[0] = structT54;
			cnEvent.SendEvent(cnEvent28);
			break;
		}
		case 822083711u:
		{
			sP_FE2CL_CHAR_TIME_BUFF_TIME_TICK structT35 = csSocketData2.GetStructT<sP_FE2CL_CHAR_TIME_BUFF_TIME_TICK>(0);
			cnEvent cnEvent23 = new cnEvent();
			cnEvent23[0] = structT35;
			int eCT = structT35.eCT;
			int iID3 = structT35.iID;
			if (structT35.iTB_ID == 17)
			{
				sSkillResult_DotDamage structT36 = csSocketData2.GetStructT<sSkillResult_DotDamage>(Marshal.SizeOf(typeof(sP_FE2CL_CHAR_TIME_BUFF_TIME_TICK)));
				cnEvent23[1] = structT36;
			}
			if (structT35.iTB_ID == 19)
			{
				sSkillResult_Damage structT37 = csSocketData2.GetStructT<sSkillResult_Damage>(Marshal.SizeOf(typeof(sP_FE2CL_CHAR_TIME_BUFF_TIME_TICK)));
				cnEvent23[1] = structT37;
			}
			else if (structT35.iTB_ID == 24)
			{
				sSkillResult_Heal_HP structT38 = csSocketData2.GetStructT<sSkillResult_Heal_HP>(Marshal.SizeOf(typeof(sP_FE2CL_CHAR_TIME_BUFF_TIME_TICK)));
				cnEvent23[1] = structT38;
			}
			switch (eCT)
			{
			case 1:
			{
				Transform transform10 = UserContainer.SearchPlayer(iID3);
				if ((bool)transform10)
				{
					Status status3 = transform10.GetComponent(typeof(Status)) as Status;
					if (status3 != null)
					{
						status3.BuffTimeTick(cnEvent23);
					}
				}
				break;
			}
			case 2:
			case 4:
			{
				Transform transform9 = NpcContainer.SearchNpc(iID3);
				if ((bool)transform9)
				{
					Status status2 = transform9.GetComponent(typeof(Status)) as Status;
					if (status2 != null)
					{
						status2.BuffTimeTick(cnEvent23);
					}
				}
				break;
			}
			}
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083769u:
		{
			sP_FE2CL_REP_BARKER structT30 = csSocketData2.GetStructT<sP_FE2CL_REP_BARKER>(0);
			Transform transform8 = NpcContainer.SearchNpc(structT30.iNPC_ID);
			if (!(transform8 == null))
			{
				NameStringElement nameStringElement = (NameStringElement)TableContainer.GetTableData(7, 1, structT30.iMissionStringID);
				PrintName printName = transform8.GetComponent(typeof(PrintName)) as PrintName;
				printName.SetChatBubble(nameStringElement.m_pstrNameString, eChatbubbleType.Barker);
			}
			break;
		}
		case 822083789u:
		{
			sP_FE2CL_REP_REGIST_RXCOM structT26 = csSocketData2.GetStructT<sP_FE2CL_REP_REGIST_RXCOM>(0);
			int iRXCom = myowstatus.iRXCom;
			myowstatus.iRXCom = structT26.iMapNum;
			cnEvent cnEvent17 = new cnEvent(4, 10, 8);
			cnEvent17[0] = iRXCom;
			cnEvent.SendEvent(cnEvent17);
			cnEvent17 = new cnEvent(4, 10, 8);
			cnEvent17[0] = structT26.iMapNum;
			cnEvent.SendEvent(cnEvent17);
			break;
		}
		case 822083775u:
		{
			sP_FE2CL_REP_PC_REGIST_TRANSPORTATION_LOCATION_SUCC structT21 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_REGIST_TRANSPORTATION_LOCATION_SUCC>(0);
			myowstatus.iWarpLocationFlag = structT21.iWarpLocationFlag;
			for (int n = 0; (long)n < 2L; n++)
			{
				myowstatus.aWyvernLocationFlag[n] = structT21.aWyvernLocationFlag[n];
			}
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083588u:
		case 822083642u:
		case 822083646u:
		case 822083682u:
		case 822083762u:
		case 822083774u:
		case 822083790u:
			break;
		case 822083650u:
		{
			sP_FE2CL_REP_PC_TRADE_OFFER structT6 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_TRADE_OFFER>(0);
			cnEvent cnEvent5 = new cnEvent(5, 2);
			cnEvent5[0] = structT6.iID_From;
			cnEvent.SendEvent(cnEvent5);
			if (!cnOption.socialOption.bTrade || IsBlocked(structT6.iID_From))
			{
				cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_TRADE_OFFER_REFUSAL
				{
					iID_From = structT6.iID_From,
					iID_To = structT6.iID_To,
					iID_Request = mystatus.iID
				}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TRADE_OFFER_REFUSAL)), iPackID: 318767141);
			}
			else if (cnEvent5[0] == null || iCurMode != 5)
			{
				cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_TRADE_OFFER_CANCEL
				{
					iID_From = structT6.iID_From,
					iID_To = structT6.iID_To,
					iID_Request = mystatus.iID
				}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TRADE_OFFER_CANCEL)), iPackID: 318767139);
			}
			else if (GameCondition.IsEventCondition(eCondition.eC_Combat))
			{
				Transform transform = (Transform)cnEvent5[0];
				cnAvatarStatus cnAvatarStatus3 = transform.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_TRADE_OFFER_CANCEL
				{
					iID_From = structT6.iID_From,
					iID_To = structT6.iID_To,
					iID_Request = mystatus.iID
				}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TRADE_OFFER_CANCEL)), iPackID: 318767139);
				cnGUINanocom.SendMessageBox(base.gameObject, 0, "%s wanted to trade with you, but you could not accept because you are in combat.", 1, null, "", "", cnAvatarStatus3.szFirstName + " " + cnAvatarStatus3.szLastName);
			}
			else
			{
				Transform transform2 = (Transform)cnEvent5[0];
				cnAvatarStatus cnAvatarStatus4 = transform2.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				cnGUINanocom.SendMessageBox(base.gameObject, 0, 26, 12, structT6, "TradeOffer_OK", "TradeOffer_Refusal", cnAvatarStatus4.szFirstName + " " + cnAvatarStatus4.szLastName);
			}
			break;
		}
		case 822083653u:
			Logger.Log("P_FE2CL_REP_PC_TRADE_OFFER_REFUSAL: " + iCurMode);
			if (iCurMode == 5)
			{
				sP_FE2CL_REP_PC_TRADE_OFFER_REFUSAL structT134 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_TRADE_OFFER_REFUSAL>(0);
				if (structT134.iID_Request != mystatus.iID)
				{
					Transform transform46 = UserContainer.SearchPlayer(structT134.iID_To);
					if ((bool)transform46)
					{
						cnAvatarStatus cnAvatarStatus14 = transform46.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
						cnGUINanocom.SendMessageBox(base.gameObject, 0, 27, 1, null, "", "", cnAvatarStatus14.szFirstName + " " + cnAvatarStatus14.szLastName);
					}
					else
					{
						cnGUINanocom.SendMessageBox(base.gameObject, 0, 27, 1, null, "", "", "unknown");
					}
				}
			}
			else
			{
				ReceivePacketToMode(myEvent);
			}
			break;
		case 822083656u:
			if (iCurMode == 5)
			{
				Logger.Log("P_FE2CL_REP_PC_TRADE_CONFIRM_CANCEL");
				cnGUINanocom.SendMessageBox(base.gameObject, 0, "Trade cancelled.", 1, (object)null, "", "", (string[])null);
			}
			else
			{
				ReceivePacketToMode(myEvent);
			}
			break;
		case 822083659u:
			if (iCurMode == 5)
			{
				Logger.Log("P_FE2CL_REP_PC_TRADE_CONFIRM_CANCEL");
			}
			else
			{
				ReceivePacketToMode(myEvent);
			}
			break;
		case 822083654u:
		{
			sP_FE2CL_REP_PC_TRADE_OFFER_ABORT structT131 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_TRADE_OFFER_ABORT>(0);
			Logger.Log("P_FE2CL_REP_PC_TRADE_OFFER_ABORT: " + structT131.iErrorCode);
			cnGUINanocom.SendMessageBox(base.gameObject, 0, "Trade cancelled.", 1, (object)null, "", "", (string[])null);
			switch (structT131.iErrorCode)
			{
			default:
				if (iCurMode != 5)
				{
					ReceivePacketToMode(myEvent);
				}
				break;
			}
			break;
		}
		case 822083652u:
			if (iCurMode == 5)
			{
				sP_FE2CL_REP_PC_TRADE_OFFER_SUCC structT125 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_TRADE_OFFER_SUCC>(0);
				cnEvent cnEvent100 = new cnEvent(2, 0);
				cnEvent100[0] = 9;
				cnEvent.SendEvent(cnEvent100);
				Logger.Log("P_FE2CL_REP_PC_TRADE_OFFER_SUCC");
				cnEvent100 = new cnEvent(2, 3, 1);
				cnEvent.SendEvent(cnEvent100, 822083652, structT125);
			}
			else if (iCurMode == 9)
			{
				ReceivePacketToMode(myEvent);
			}
			else
			{
				sP_FE2CL_REP_PC_TRADE_OFFER_SUCC structT126 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_TRADE_OFFER_SUCC>(0);
				Logger.Log("csDefines.P_FE2CL_REP_PC_TRADE_OFFER: " + structT126.iID_From + " " + structT126.iID_To);
				sP_CL2FE_REQ_PC_TRADE_OFFER_CANCEL sP_CL2FE_REQ_PC_TRADE_OFFER_CANCEL2 = default;
				sP_CL2FE_REQ_PC_TRADE_OFFER_CANCEL2.iID_From = structT126.iID_From;
				sP_CL2FE_REQ_PC_TRADE_OFFER_CANCEL2.iID_To = structT126.iID_To;
				sP_CL2FE_REQ_PC_TRADE_OFFER_CANCEL2.iID_Request = mystatus.iID;
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TRADE_OFFER_CANCEL)), 318767139, sP_CL2FE_REQ_PC_TRADE_OFFER_CANCEL2);
			}
			break;
		case 822083803u:
		{
			cnEvent cnEvent99 = new cnEvent(14, 0);
			cnEvent99[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent99);
			break;
		}
		case 822083683u:
		{
			cnEvent cnEvent98 = new cnEvent(14, 1);
			cnEvent98[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent98);
			break;
		}
		case 822083691u:
		{
			cnEvent cnEvent97 = new cnEvent(14, 2);
			cnEvent97[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent97);
			break;
		}
		case 822083689u:
		{
			cnEvent cnEvent96 = new cnEvent(14, 3);
			cnEvent96[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent96);
			break;
		}
		case 822083690u:
		{
			cnEvent cnEvent95 = new cnEvent(14, 4);
			cnEvent95[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent95);
			break;
		}
		case 822083697u:
		{
			cnEvent cnEvent94 = new cnEvent(14, 5);
			cnEvent94[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent94);
			break;
		}
		case 822083699u:
		{
			cnEvent cnEvent93 = new cnEvent(14, 6);
			cnEvent93[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent93);
			break;
		}
		case 822083693u:
		{
			cnEvent cnEvent92 = new cnEvent(14, 7);
			cnEvent92[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent92);
			break;
		}
		case 822083695u:
		{
			cnEvent cnEvent91 = new cnEvent(14, 8);
			cnEvent91[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent91);
			break;
		}
		case 2197815397u:
		{
			cnEvent cnEvent90 = new cnEvent(14, 9);
			cnEvent90[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent90);
			break;
		}
		case 822083687u:
		{
			cnEvent cnEvent89 = new cnEvent(14, 10);
			cnEvent89[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent89);
			break;
		}
		case 822083838u:
		{
			cnEvent cnEvent88 = new cnEvent(14, 26);
			cnEvent88[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent88);
			break;
		}
		case 822083839u:
		{
			cnEvent cnEvent87 = new cnEvent(14, 27);
			cnEvent87[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent87);
			break;
		}
		case 822083840u:
		{
			cnEvent cnEvent86 = new cnEvent(14, 28);
			cnEvent86[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent86);
			break;
		}
		case 822083841u:
		{
			cnEvent cnEvent85 = new cnEvent(14, 29);
			cnEvent85[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent85);
			break;
		}
		case 822083688u:
		{
			cnEvent cnEvent84 = new cnEvent(14, 11);
			cnEvent84[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent84);
			break;
		}
		case 822083707u:
		{
			cnEvent cnEvent83 = new cnEvent(14, 12);
			cnEvent83[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent83);
			break;
		}
		case 822083686u:
		{
			cnEvent cnEvent82 = new cnEvent(14, 13);
			cnEvent82[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent82);
			break;
		}
		case 822083696u:
		{
			cnEvent cnEvent81 = new cnEvent(14, 14);
			cnEvent81[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent81);
			break;
		}
		case 822083700u:
		{
			cnEvent cnEvent80 = new cnEvent(14, 15);
			cnEvent80[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent80);
			break;
		}
		case 822083787u:
		{
			cnEvent cnEvent79 = new cnEvent(14, 16);
			cnEvent79[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent79);
			break;
		}
		case 822083785u:
		{
			cnEvent cnEvent78 = new cnEvent(14, 17);
			cnEvent78[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent78);
			GameObject manager3 = GlobalManager.GetManager(14);
			cnBuddySystemManager cnBuddySystemManager4 = manager3.GetComponent(typeof(cnBuddySystemManager)) as cnBuddySystemManager;
			cnBuddySystemManager4.m_iBuddyWarpCooltime = 0;
			cnBuddySystemManager4.fCooltimeChk = 0f;
			break;
		}
		case 822083770u:
		{
			cnEvent cnEvent77 = new cnEvent(14, 18);
			cnEvent77[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent77);
			break;
		}
		case 822083765u:
		{
			cnEvent cnEvent76 = new cnEvent(14, 19);
			cnEvent76[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent76);
			break;
		}
		case 822083771u:
		{
			cnEvent cnEvent75 = new cnEvent(14, 20);
			cnEvent75[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent75);
			break;
		}
		case 822083766u:
		{
			cnEvent cnEvent74 = new cnEvent(14, 21);
			cnEvent74[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent74);
			break;
		}
		case 822083772u:
		{
			cnEvent cnEvent73 = new cnEvent(14, 22);
			cnEvent73[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent73);
			break;
		}
		case 822083767u:
		{
			cnEvent cnEvent72 = new cnEvent(14, 23);
			cnEvent72[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent72);
			break;
		}
		case 822083773u:
		{
			cnEvent cnEvent71 = new cnEvent(14, 24);
			cnEvent71[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent71);
			break;
		}
		case 822083768u:
		{
			cnEvent cnEvent70 = new cnEvent(14, 25);
			cnEvent70[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent70);
			break;
		}
		case 822083718u:
		case 822083719u:
		case 822083720u:
		case 822083721u:
		case 822083722u:
		case 822083723u:
		case 822083724u:
		case 822083725u:
		case 822083726u:
		case 822083727u:
		{
			Logger.Log("Group packet " + (int)(csSocketData2.GetPacketType() - 822083718));
			cnEvent cnEvent69 = new cnEvent(13, (int)(4 + csSocketData2.GetPacketType() - 822083718));
			cnEvent69[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent69);
			break;
		}
		case 822083825u:
		{
			cnEvent cnEvent68 = new cnEvent(13, 14);
			cnEvent68[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent68);
			break;
		}
		case 822083827u:
		{
			cnEvent cnEvent67 = new cnEvent(13, 15);
			cnEvent67[0] = myEvent[0];
			cnEvent.SendEvent(cnEvent67);
			break;
		}
		case 822083730u:
		{
			sP_FE2CL_REP_PC_AVATAR_EMOTES_CHAT structT122 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_AVATAR_EMOTES_CHAT>(0);
			Logger.Log("sP_FE2CL_REP_PC_AVATAR_EMOTES_CHAT");
			if (structT122.iID_From == mystatus.iID)
			{
				cnEvent cnEvent63 = new cnEvent(5, 9, 19);
				cnEvent63[0] = structT122;
				cnEvent.SendEvent(cnEvent63);
			}
			else
			{
				cnEvent cnEvent64 = new cnEvent(5, 8, 14);
				cnEvent64[0] = structT122.iID_From;
				cnEvent64[1] = structT122;
				cnEvent.SendEvent(cnEvent64);
			}
			break;
		}
		case 822083612u:
		{
			sP_FE2CL_REP_PC_TASK_START_SUCC structT121 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_TASK_START_SUCC>(0);
			cnEvent cnEvent62 = new cnEvent(12, 21);
			cnEvent62[0] = structT121;
			cnEvent.SendEvent(cnEvent62);
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083613u:
		{
			sP_FE2CL_REP_PC_TASK_START_FAIL structT120 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_TASK_START_FAIL>(0);
			cnEvent cnEvent61 = new cnEvent(12, 22);
			cnEvent61[0] = structT120;
			cnEvent.SendEvent(cnEvent61);
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083614u:
		{
			sP_FE2CL_REP_PC_TASK_END_SUCC structT119 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_TASK_END_SUCC>(0);
			cnEvent cnEvent60 = new cnEvent(12, 23);
			cnEvent60[0] = structT119;
			cnEvent.SendEvent(cnEvent60);
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083615u:
		{
			sP_FE2CL_REP_PC_TASK_END_FAIL structT118 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_TASK_END_FAIL>(0);
			cnEvent cnEvent59 = new cnEvent(12, 24);
			cnEvent59[0] = structT118;
			cnEvent.SendEvent(cnEvent59);
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083629u:
		{
			sP_FE2CL_REP_PC_TASK_STOP_SUCC structT117 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_TASK_STOP_SUCC>(0);
			cnEvent cnEvent58 = new cnEvent(12, 26);
			cnEvent58[0] = structT117;
			cnEvent.SendEvent(cnEvent58);
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083630u:
		{
			sP_FE2CL_REP_PC_TASK_STOP_FAIL structT116 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_TASK_STOP_FAIL>(0);
			cnEvent cnEvent57 = new cnEvent(12, 27);
			cnEvent57[0] = structT116;
			cnEvent.SendEvent(cnEvent57);
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083636u:
		{
			sP_FE2CL_REP_PC_KILL_QUEST_NPCs_SUCC structT115 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_KILL_QUEST_NPCs_SUCC>(0);
			cnEvent cnEvent56 = new cnEvent(12, 4);
			cnEvent56[0] = structT115.iNPCID;
			cnEvent.SendEvent(cnEvent56);
			break;
		}
		case 822083804u:
		{
			Transform player5 = UserContainer.GetPlayer();
			if ((bool)player5)
			{
				Status status17 = player5.GetComponent(typeof(Status)) as Status;
				cnOwnAvatarStatus cnOwnAvatarStatus3 = player5.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
				cnOwnAvatarStatus3.bRecallLock = false;
				cnAvatarThirdPersonMove cnAvatarThirdPersonMove3 = player5.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
				cnAvatarThirdPersonMove3.bEnableSendPacket = true;
			}
			break;
		}
		case 822083627u:
		case 822083628u:
		{
			sP_FE2CL_NANO_SKILL_USE_SUCC structT108 = csSocketData2.GetStructT<sP_FE2CL_NANO_SKILL_USE_SUCC>(0);
			Transform transform40 = UserContainer.SearchPlayer(structT108.iPC_ID);
			if ((bool)transform40)
			{
				Transform player3 = UserContainer.GetPlayer();
				if ((transform40 != player3 && csSocketData2.GetPacketType() == 822083628) || csSocketData2.GetPacketType() == 822083627)
				{
					cnEvent cnEvent52 = new cnEvent();
					cnEvent52[0] = structT108;
					cnAvatarStatus cnAvatarStatus10 = transform40.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
					cnAvatarStatus10.NanoSkillUseSucc(cnEvent52);
				}
			}
			if (csSocketData2.GetPacketType() == 822083627)
			{
				ReceivePacketToMode(myEvent);
			}
			if (structT108.iTargetCnt > 0)
			{
				SkillResultDistributor((int)csSocketData2.GetPacketType(), csSocketData2);
			}
			break;
		}
		case 822083616u:
		{
			sP_FE2CL_NPC_SKILL_READY structT107 = csSocketData2.GetStructT<sP_FE2CL_NPC_SKILL_READY>(0);
			cnEvent cnEvent51 = new cnEvent(4, 10, 5);
			cnEvent51[0] = structT107.iNPC_ID;
			cnEvent51[1] = structT107;
			cnEvent.SendEvent(cnEvent51);
			break;
		}
		case 822083618u:
		{
			sP_FE2CL_NPC_SKILL_HIT structT104 = csSocketData2.GetStructT<sP_FE2CL_NPC_SKILL_HIT>(0);
			Transform transform39 = NpcContainer.SearchNpc(structT104.iNPC_ID);
			if ((bool)transform39)
			{
				NpcMoveController npcMoveController14 = transform39.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
				if ((bool)npcMoveController14)
				{
					npcMoveController14.SkillHit(structT104);
				}
			}
			if (structT104.iTargetCnt > 0)
			{
				SkillResultDistributor((int)csSocketData2.GetPacketType(), csSocketData2);
			}
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083619u:
		{
			sP_FE2CL_NPC_SKILL_CORRUPTION_READY structT103 = csSocketData2.GetStructT<sP_FE2CL_NPC_SKILL_CORRUPTION_READY>(0);
			cnEvent cnEvent48 = new cnEvent(4, 10, 6);
			cnEvent48[0] = structT103.iNPC_ID;
			cnEvent48[1] = structT103;
			cnEvent.SendEvent(cnEvent48);
			break;
		}
		case 822083620u:
		{
			sP_FE2CL_NPC_SKILL_CORRUPTION_HIT structT98 = csSocketData2.GetStructT<sP_FE2CL_NPC_SKILL_CORRUPTION_HIT>(0);
			Transform transform35 = NpcContainer.SearchNpc(structT98.iNPC_ID);
			Transform transform36 = base.transform;
			int iSkillID = structT98.iSkillID;
			int priority = 2;
			if ((bool)transform35)
			{
				cnEvent cnEvent46 = new cnEvent(4, 10, 7);
				cnEvent46[0] = structT98.iNPC_ID;
				cnEvent46[1] = structT98;
				cnEvent.SendEvent(cnEvent46);
			}
			int num18 = Marshal.SizeOf(typeof(sP_FE2CL_NPC_SKILL_CORRUPTION_HIT));
			for (int num19 = 0; num19 < structT98.iTargetCnt; num19++)
			{
				sCAttackResult structT99 = csSocketData2.GetStructT<sCAttackResult>(num18 + num19 * Marshal.SizeOf(typeof(sCAttackResult)));
				cnEvent cnEvent47 = new cnEvent();
				cnEvent47[0] = structT99;
				if (structT99.eCT == 1)
				{
					transform36 = UserContainer.SearchPlayer(structT99.iID);
					if (transform36 == null)
					{
						continue;
					}
					Status status12 = transform36.GetComponent(typeof(Status)) as Status;
					status12.ProcessCorruptionSkillResult(cnEvent47);
					if (status12.iUniqueID == mystatus.iUniqueID)
					{
						priority = 0;
					}
					cnAvatarStatus cnAvatarStatus8 = transform36.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
					if (!cnAvatarStatus8)
					{
						continue;
					}
					if (cnAvatarStatus8.iCurActiveNanoSlot >= 0)
					{
						if ((structT99.iHitFlag & 4) != 0)
						{
							MakeCorruptionSkillBullet(transform35, transform36, iSkillID, 38, structT99.eCT, structT98.iNPC_ID, structT99.iID, structT99.iDamage, priority, structT98.iStyle);
						}
						else if ((structT99.iHitFlag & 0x10) != 0)
						{
							MakeCorruptionSkillBullet(transform35, transform36, iSkillID, 39, structT99.eCT, structT98.iNPC_ID, structT99.iID, structT99.iDamage, priority, structT98.iStyle);
						}
						else if ((structT99.iHitFlag & 8) != 0)
						{
							MakeCorruptionSkillBullet(transform35, transform36, iSkillID, 22, structT99.eCT, structT98.iNPC_ID, structT99.iID, structT99.iDamage, priority, structT98.iStyle);
						}
					}
					else
					{
						MakeCorruptionSkillBullet(transform35, transform36, iSkillID, 39, structT99.eCT, structT98.iNPC_ID, structT99.iID, structT99.iDamage, priority, structT98.iStyle);
					}
				}
				else if (structT99.eCT == 2 || structT99.eCT == 4)
				{
					transform36 = NpcContainer.SearchNpc(structT99.iID);
					if ((bool)transform36)
					{
						Status status13 = transform36.GetComponent(typeof(Status)) as Status;
						status13.ProcessCorruptionSkillResult(cnEvent47);
						MakeSkillBullet(transform35, transform36, iSkillID, 22, structT99.eCT, structT98.iNPC_ID, structT99.iID, structT99.iDamage, priority);
					}
				}
			}
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083716u:
		{
			sP_FE2CL_NPC_BULLET_STYLE_HIT structT89 = csSocketData2.GetStructT<sP_FE2CL_NPC_BULLET_STYLE_HIT>(0);
			int iID6 = mystatus.iID;
			Transform transform33 = NpcContainer.SearchNpc(structT89.iNPC_ID);
			if (transform33 == null)
			{
				break;
			}
			cnEvent cnEvent40 = new cnEvent(4, 10, 4);
			cnEvent40[0] = structT89.iNPC_ID;
			cnEvent40[1] = (int)structT89.iBulletID;
			cnEvent40[2] = structT89.Bullet;
			if (structT89.Bullet.eAT == 1)
			{
				for (int num15 = 0; num15 < structT89.iTargetCnt; num15++)
				{
					sAttackResult structT90 = csSocketData2.GetStructT<sAttackResult>(Marshal.SizeOf(typeof(sP_FE2CL_NPC_BULLET_STYLE_HIT)) + Marshal.SizeOf(typeof(sAttackResult)) * num15);
					if (structT90.eCT == 1)
					{
						if (iID6 == structT90.iID)
						{
							cnEvent cnEvent41 = new cnEvent(5, 9, 11);
							cnEvent41[0] = structT90;
							cnEvent.SendEvent(cnEvent41);
							BulletGenData bulletGenData8 = new BulletGenData();
							bulletGenData8.pSrcObject = myuser;
							bulletGenData8.pDstObject = transform33;
							bulletGenData8.m_bDamageNumber = true;
							bulletGenData8.m_iPriority = 0;
							if ((structT90.iHitFlag & 2) == 2)
							{
								bulletGenData8.m_iDamageType = 7;
							}
							else
							{
								bulletGenData8.m_iDamageType = 0;
							}
							bulletGenData8.m_iDamageValue = structT90.iDamage;
							BulletContainer.SetDamage(bulletGenData8);
							SendCombatMode();
							cnEvent40[3 + num15] = myuser;
						}
						else
						{
							cnEvent cnEvent42 = new cnEvent(5, 8, 9);
							cnEvent42[0] = structT90;
							cnEvent.SendEvent(cnEvent42);
							if (cnEvent42.GetCount() > 0)
							{
								Transform value = (Transform)cnEvent42[0];
								cnEvent40[3 + num15] = value;
							}
						}
					}
					else if (structT90.eCT == 2 || structT90.eCT == 4)
					{
						cnEvent cnEvent43 = new cnEvent(4, 10, 3);
						cnEvent43[0] = structT90.iID;
						cnEvent43[1] = structT90;
						cnEvent.SendEvent(cnEvent43);
						if (cnEvent43.GetCount() > 0)
						{
							Transform value2 = (Transform)cnEvent43[0];
							cnEvent40[3 + num15] = value2;
						}
					}
					cnEvent.SendEvent(cnEvent40);
				}
			}
			else if (structT89.Bullet.eAT == 2)
			{
				cnEvent.SendEvent(cnEvent40);
				if (structT89.iTargetCnt > 0)
				{
					SkillResultDistributor((int)csSocketData2.GetPacketType(), csSocketData2);
				}
			}
			break;
		}
		case 822083795u:
		{
			sP_FE2CL_REP_PC_ITEM_USE_SUCC structT81 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_ITEM_USE_SUCC>(0);
			cnEvent cnEvent38 = new cnEvent(5, 16, 0);
			cnEvent.SendEvent(cnEvent38, 1, 0, structT81.iSlotNum);
			OCSlotEntity oCSlotEntity3 = (OCSlotEntity)cnEvent38[0];
			int iItemTableID2 = oCSlotEntity3.Item.iItemTableID;
			if (localized.cashitem == eUseCashItem.eUse)
			{
				cnEvent38 = new cnEvent(5, 16, 0);
				cnEvent.SendEvent(cnEvent38, 1, 0, structT81.iSlotNum);
				OCSlotEntity oCSlotEntity4 = (OCSlotEntity)cnEvent38[0];
				cnEvent38 = new cnEvent(1, 0);
				cnEvent.SendEvent(cnEvent38, TableContainer.TableObject.MessageTable);
				MessageTableScript messageTableScript = (MessageTableScript)cnEvent38[0];
				cnItemDisplayInfo cnItemDisplayInfo3 = new cnItemDisplayInfo();
				cnItemDisplayInfo3.SetData(oCSlotEntity4.Item.iItemType, oCSlotEntity4.Item.iItemTableID, oCSlotEntity4.Item.iItemOpt);
				string str = AvatarUtil.PrintF(((MessageElement)messageTableScript.GetAt(0, 235)).m_szString, new string[1] { cnItemDisplayInfo3.Name });
				CnGuiChat.AddEventString(4, str);
				cnEvent38 = new cnEvent(1, 0);
				cnEvent.SendEvent(cnEvent38, TableContainer.TableObject.GeneralItemTable);
				GeneralItemTableScript generalItemTableScript = (GeneralItemTableScript)cnEvent38[0];
				GeneralItemElement generalItemElement = (GeneralItemElement)generalItemTableScript.GetAt(0, oCSlotEntity4.Item.iItemTableID);
				GameCondition.IsItemCoolTime(generalItemElement.m_iLinkSkill);
				if (generalItemElement.m_iItemType == 7)
				{
					if (CurrentMode == GameModes[6])
					{
						cnEvent38 = new cnEvent(2, 3, 4);
						cnEvent.SendEvent(cnEvent38);
					}
					cnEvent38 = new cnEvent(2, 0);
					cnEvent.SendEvent(cnEvent38, 6);
					cnEvent38 = new cnEvent(2, 3, 0);
					cnEvent.SendEvent(cnEvent38, 0, null);
				}
			}
			cnEvent38 = new cnEvent(5, 16, 2);
			cnEvent38[0] = structT81.eIL;
			cnEvent38[1] = 0;
			cnEvent38[2] = structT81.iSlotNum;
			cnEvent38[3] = structT81.RemainItem;
			cnEvent.SendEvent(cnEvent38);
			if (structT81.iTargetCnt > 0)
			{
				SkillResultDistributor((int)csSocketData2.GetPacketType(), csSocketData2);
			}
			ReceivePacketToMode(myEvent);
			InventoryManagerScript.CheckUseQuickitem(iItemTableID2);
			break;
		}
		case 822083796u:
			if (csSocketData2.GetStructT<sP_FE2CL_PC_ITEM_USE>(0).iTargetCnt > 0)
			{
				SkillResultDistributor((int)csSocketData2.GetPacketType(), csSocketData2);
			}
			break;
		case 822083708u:
		{
			cnEvent cnEvent30 = null;
			sP_FE2CL_REP_REWARD_ITEM structT55 = csSocketData2.GetStructT<sP_FE2CL_REP_REWARD_ITEM>(0);
			bool flag = false;
			for (int num7 = 0; num7 < structT55.iItemCnt; num7++)
			{
				sItemReward structT56 = csSocketData2.GetStructT<sItemReward>(Marshal.SizeOf(typeof(sP_FE2CL_REP_REWARD_ITEM)) + Marshal.SizeOf(typeof(sItemReward)) * num7);
				Logger.Log("item reward : " + structT56.sItem.iType + " id: " + structT56.sItem.iID);
				cnEvent30 = new cnEvent(5, 16, 2);
				cnEvent30[0] = structT56.eIL;
				cnEvent30[1] = 0;
				cnEvent30[2] = structT56.iSlotNum;
				cnEvent30[3] = structT56.sItem;
				cnEvent.SendEvent(cnEvent30);
				if (structT56.sItem.iType == 8)
				{
					Logger.Log("Quest item receive : " + structT56.sItem.iID + ",npc id " + structT55.iNPC_TypeID + ",Task id " + structT55.iTaskID);
					cnEvent30 = new cnEvent(12, 3);
					cnEvent30[0] = structT56.sItem.iID;
					cnEvent.SendEvent(cnEvent30);
					if (structT55.iNPC_TypeID > 0)
					{
						cnEvent30 = new cnEvent(2, 4, 22);
						cnEvent30[0] = 5;
						cnEvent30[1] = structT55.iNPC_TypeID;
						cnEvent30[2] = (int)structT56.sItem.iID;
						cnEvent30[3] = structT55.iTaskID;
						cnEvent.SendEvent(cnEvent30);
					}
					flag = true;
				}
				else
				{
					cnEvent30 = new cnEvent(2, 4, 14);
					cnEvent30[0] = 5;
					cnEvent30[1] = structT56;
					cnEvent.SendEvent(cnEvent30);
					cnFirstUseSysManager.CheckCondition(2);
					if (structT56.sItem.iType == 0)
					{
						SoundUtil.Playsound("Weapon_Unequipped");
					}
					else if (structT56.sItem.iType <= 3)
					{
						SoundUtil.Playsound("Clothing_Unequipped");
					}
				}
			}
			if (!flag && structT55.iNPC_TypeID > 0)
			{
				cnEvent30 = new cnEvent(2, 4, 22);
				cnEvent30[0] = 5;
				cnEvent30[1] = structT55.iNPC_TypeID;
				cnEvent30[2] = -1;
				cnEvent30[3] = structT55.iTaskID;
				cnEvent.SendEvent(cnEvent30);
			}
			if (structT55.m_iCandy > 0)
			{
				cnFirstUseSysManager.CheckCondition(26);
			}
			if (myowstatus.iFatigureLevel != structT55.iFatigue_Level && structT55.iFatigue_Level == 2)
			{
				cnGUINanocom.SendMessageBox(base.gameObject, 730, "Warning: your NanoCom is low on energy. You will begin to collect less Fusion Matter and fewer Taros. Take a break from playing to recharge your NanoCom.", 9, (object)null, "", "", (string[])null);
			}
			if (myowstatus.iFatigureValue > 0 && structT55.iFatigue == 0)
			{
				cnGUINanocom.SendMessageBox(base.gameObject, 730, "Warning: your NanoCom is about to lose its charge. You will no longer be able to collect Fusion Matter and Taros. Take abreak from playing to recharge your NanoCom.", 9, (object)null, "", "", (string[])null);
			}
			myowstatus.iFatigureLevel = structT55.iFatigue_Level;
			myowstatus.iFatigureValue = structT55.iFatigue;
			if (myowstatus.iFatigureLevel == 2)
			{
				cnFirstUseSysManager.CheckCondition(13);
			}
			cnEvent30 = new cnEvent(2, 4, 15);
			cnEvent30[0] = 5;
			cnEvent30[1] = structT55;
			cnEvent.SendEvent(cnEvent30);
			myowstatus.iTaros = structT55.m_iCandy;
			myowstatus.iFusionMatter = structT55.m_iFusionMatter;
			myowstatus.iBatteryNano = structT55.m_iBatteryN;
			myowstatus.iBatteryWpn = structT55.m_iBatteryW;
			if (structT55.m_iBatteryN > 0)
			{
				cnFirstUseSysManager.CheckCondition(19);
			}
			if (structT55.m_iBatteryW > 0)
			{
				cnFirstUseSysManager.CheckCondition(20);
			}
			cnEvent30 = new cnEvent(11, 2);
			cnEvent.SendEvent(cnEvent30);
			break;
		}
		case 822083791u:
		{
			SoundUtil.Playsound("Inventory_Full_Alert");
			cnEvent cnEvent29 = new cnEvent(2, 4, 14);
			cnEvent29[0] = 5;
			cnEvent.SendEvent(cnEvent29);
			break;
		}
		case 822083738u:
		{
			sP_FE2CL_INSTANCE_MAP_INFO structT51 = csSocketData2.GetStructT<sP_FE2CL_INSTANCE_MAP_INFO>(0);
			Rect area = new Rect
			{
				xMin = CoordUtil.Distance_SToC(structT51.iMapCoordX_Min),
				xMax = CoordUtil.Distance_SToC(structT51.iMapCoordX_Max),
				yMin = CoordUtil.Distance_SToC(structT51.iMapCoordY_Min),
				yMax = CoordUtil.Distance_SToC(structT51.iMapCoordY_Max)
			};
			myowstatus.bInsMap = true;
			myowstatus.iInsMapNum = structT51.iInstanceMapNum;
			myowstatus.iEp_ID = structT51.iEP_ID;
			int[] array = new int[structT51.iEPSwitch_StatusON_Cnt];
			for (int num5 = 0; num5 < structT51.iEPSwitch_StatusON_Cnt; num5++)
			{
				array[num5] = csSocketData2.GetStructT<int>(Marshal.SizeOf(typeof(sP_FE2CL_INSTANCE_MAP_INFO)) + 4 * num5);
			}
			GameFrameEpContainer.InitRings(area, array);
			break;
		}
		case 822083756u:
		{
			sP_FE2CL_REP_IM_CHANGE_SWITCH_STATUS structT48 = csSocketData2.GetStructT<sP_FE2CL_REP_IM_CHANGE_SWITCH_STATUS>(0);
			EpTrigger epTrigger = GameFrameEpContainer.SearchEpElement(myuser.position, EpTrigger.TriggerType.Switch, structT48.iSwitchGID);
			if ((bool)epTrigger)
			{
				epTrigger.SwitchOn();
			}
			break;
		}
		case 822083748u:
		{
			sP_FE2CL_REP_EP_RACE_START_SUCC structT47 = csSocketData2.GetStructT<sP_FE2CL_REP_EP_RACE_START_SUCC>(0);
			myowstatus.bRingRace = true;
			myowstatus.iInsRaceMode = 1;
			myowstatus.iRingNum = 0;
			myowstatus.fStartTime = Time.time;
			myowstatus.fRaceLimitTime = structT47.iLimitTime;
			GameFrameEpContainer.ActivateRings(myuser.position);
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083749u:
			GameFrameEpContainer.DeactivateRings(myuser.position);
			ReceivePacketToMode(myEvent);
			if (csSocketData2.GetStructT<sP_FE2CL_REP_EP_RACE_START_FAIL>(0).iErrorCode == 8)
			{
				cnSystemMessageManager.SendSystemMessageBox(base.gameObject, 150, "", "", (string[])null);
			}
			break;
		case 822083750u:
			myowstatus.bRingRace = false;
			GameFrameEpContainer.DeactivateRings(myuser.position);
			ReceivePacketToMode(myEvent);
			break;
		case 822083751u:
			myowstatus.bRingRace = false;
			GameFrameEpContainer.DeactivateRings(myuser.position);
			ReceivePacketToMode(myEvent);
			break;
		case 822083752u:
			myowstatus.bRingRace = false;
			GameFrameEpContainer.DeactivateRings(myuser.position);
			ReceivePacketToMode(myEvent);
			break;
		case 822083754u:
		{
			sP_FE2CL_REP_EP_GET_RING_SUCC structT45 = csSocketData2.GetStructT<sP_FE2CL_REP_EP_GET_RING_SUCC>(0);
			myowstatus.iRingNum = structT45.iRingCount_Get;
			SoundUtil.Playsound(myuser, "Ring");
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083755u:
			Logger.Log("ring fail");
			break;
		case 822083703u:
		{
			sP_FE2CL_PC_ZIPLINE structT44 = csSocketData2.GetStructT<sP_FE2CL_PC_ZIPLINE>(0);
			cnEvent cnEvent25 = new cnEvent(5, 8, 15);
			cnEvent25[0] = structT44.iPC_ID;
			cnEvent25[1] = structT44;
			cnEvent.SendEvent(cnEvent25);
			SyncEpElement(structT44.iSvrTime, bForce: false);
			break;
		}
		case 822083702u:
		{
			sP_FE2CL_PC_LAUNCHER structT43 = csSocketData2.GetStructT<sP_FE2CL_PC_LAUNCHER>(0);
			cnEvent cnEvent24 = new cnEvent(5, 8, 17);
			cnEvent24[0] = structT43.iPC_ID;
			cnEvent24[1] = structT43;
			cnEvent.SendEvent(cnEvent24);
			SyncEpElement(structT43.iSvrTime, bForce: false);
			break;
		}
		case 822083800u:
			if (csSocketData2.GetStructT<sP_FE2CL_REP_PC_RIDING_SUCC>(0).eRT == 1)
			{
				mymove.SetBroomStick(bFlag: true, myuser.position, 0f);
			}
			else
			{
				mymove.SetBroomStick(bFlag: false, myuser.position, 0f);
			}
			break;
		case 822083801u:
		{
			sP_FE2CL_PC_RIDING structT32 = csSocketData2.GetStructT<sP_FE2CL_PC_RIDING>(0);
			cnEvent cnEvent20 = new cnEvent(5, 8, 16);
			cnEvent20[0] = structT32.iPC_ID;
			if (structT32.eRT == 1)
			{
				cnEvent20[1] = true;
			}
			else
			{
				cnEvent20[1] = false;
			}
			cnEvent20[2] = Vector3.zero;
			cnEvent20[3] = 0f;
			cnEvent.SendEvent(cnEvent20);
			break;
		}
		case 822083802u:
		{
			sP_FE2CL_PC_BROOMSTICK_MOVE structT29 = csSocketData2.GetStructT<sP_FE2CL_PC_BROOMSTICK_MOVE>(0);
			Vector3 kVec2 = default;
			CoordUtil.ServerToClient(ref structT29.iToX, ref structT29.iToY, ref structT29.iToZ, ref kVec2);
			float num = CoordUtil.Distance_SToC(structT29.iSpeed);
			if (structT29.iPC_ID == mystatus.iID)
			{
				mymove.SetBroomStick(bFlag: true, kVec2, num);
				break;
			}
			cnEvent cnEvent18 = new cnEvent(5, 8, 16);
			cnEvent18[0] = structT29.iPC_ID;
			cnEvent18[1] = true;
			cnEvent18[2] = kVec2;
			cnEvent18[3] = num;
			cnEvent.SendEvent(cnEvent18);
			break;
		}
		case 822083731u:
		{
			sP_FE2CL_REP_PC_CHANGE_MENTOR_SUCC structT28 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_CHANGE_MENTOR_SUCC>(0);
			myowstatus.iFusionMatter = structT28.iFusionMatter;
			myowstatus.iChangeGuideCount = structT28.iMentorCnt;
			myowstatus.iGuide = structT28.iMentor;
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083732u:
			ReceivePacketToMode(myEvent);
			break;
		case 822083828u:
		{
			sP_FE2CL_PC_EVENT structT27 = csSocketData2.GetStructT<sP_FE2CL_PC_EVENT>(0);
			Logger.Log("csDefines.P_FE2CL_PC_EVENT");
			cnEvent sendevent4 = new cnEvent(5, 8, 19);
			cnEvent.SendEvent(sendevent4, structT27.iPC_ID, structT27);
			break;
		}
		case 822083808u:
		{
			sP_FE2CL_REP_PC_NEW_EMAIL structT25 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_NEW_EMAIL>(0);
			if (structT25.iNewEmailCnt > 0)
			{
				Logger.Log("csDefines.P_FE2CL_REP_PC_NEW_EMAIL:");
				cnEvent cnEvent16 = new cnEvent(2, 4, 19);
				cnEvent16[0] = 5;
				cnEvent16[1] = structT25.iNewEmailCnt;
				cnEvent.SendEvent(cnEvent16);
			}
			break;
		}
		case 822083819u:
			ReceivePacketToMode(myEvent);
			break;
		case 822083833u:
		{
			bDongReadySucc = true;
			mymove.bEnableSendPacket = true;
			Logger.LogWarning("@@ RECEIVE sP_FE2CL_REP_PC_LOADING_COMPLETE_SUCC  ");
			GameObject manager2 = GlobalManager.GetManager(14);
			cnBuddySystemManager cnBuddySystemManager3 = manager2.GetComponent(typeof(cnBuddySystemManager)) as cnBuddySystemManager;
			if (cnBuddySystemManager3.m_iChannelNum > 0)
			{
				cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_WARP_CHANNEL
				{
					iChannelNum = cnBuddySystemManager3.m_iChannelNum,
					iWarpType = 1
				}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_WARP_CHANNEL)), iPackID: 318767244);
				cnBuddySystemManager3.m_iChannelNum = 0;
			}
			break;
		}
		case 822083845u:
		{
			sP_FE2CL_REP_PC_CHANGE_LEVEL_SUCC structT17 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_CHANGE_LEVEL_SUCC>(0);
			mystatus.iLevel = structT17.iLevel;
			cnEvent cnEvent13 = new cnEvent(1, 1);
			cnEvent13[0] = TableContainer.TableObject.AvatarTable;
			cnEvent13[1] = AvatarTableScript.Type.Grow;
			if (mystatus.iLevel == 0)
			{
				cnEvent13[2] = Mathf.Min(120, mystatus.iLevel + 1);
			}
			else
			{
				cnEvent13[2] = Mathf.Min(120, mystatus.iLevel);
			}
			if (cntutorialscript.bTutorial)
			{
				cnEvent13[2] = 1;
			}
			cnEvent.SendEvent(cnEvent13);
			AvatarGrowElement avatarGrowElement = (AvatarGrowElement)cnEvent13[0];
			myowstatus.iMaxFusionMatter = avatarGrowElement.m_iBonusFM;
			myowstatus.iFusionMatter = structT17.iFusionMatter;
			myavstatus.UpdateAttribute();
			Logger.Log("csDefines.P_FE2CL_REP_PC_CHANGE_LEVEL_SUCC iLevel " + mystatus.iLevel + " HP " + avatarGrowElement.m_iMaxHP);
			if (localized.LevelExpansion == eLevelExpansion.eUse)
			{
				myowstatus.StartCoroutine(myowstatus.NanoTimeEffect());
			}
			break;
		}
		case 822083846u:
		{
			sP_FE2CL_REP_PC_NANO_CREATE structT14 = csSocketData2.GetStructT<sP_FE2CL_REP_PC_NANO_CREATE>(0);
			Transform transform6 = UserContainer.SearchPlayer(structT14.iPC_ID);
			if ((bool)transform6)
			{
				Status status = transform6.GetComponent(typeof(Status)) as Status;
				sP_FE2CL_PC_EVENT sP_FE2CL_PC_EVENT2 = new sP_FE2CL_PC_EVENT
				{
					iPC_ID = structT14.iPC_ID,
					iEventID = 2
				};
				cnEvent sendevent2 = new cnEvent(5, 8, 19);
				cnEvent.SendEvent(sendevent2, sP_FE2CL_PC_EVENT2.iPC_ID, sP_FE2CL_PC_EVENT2);
			}
			break;
		}
		case 822083878u:
		{
			sP_FE2CL_PC_QUICK_SLOT_INFO structT12 = csSocketData2.GetStructT<sP_FE2CL_PC_QUICK_SLOT_INFO>(0);
			for (int k = 0; (long)k < 8L; k++)
			{
				ref sQuickSlot reference = ref myowstatus.quickSlot[k];
				reference = structT12.aQuickSlot[k];
				InventoryManagerScript.SetQuickitem(k, structT12.aQuickSlot[k].iID);
			}
			break;
		}
		case 822083881u:
		{
			ReceivePacketToMode(myEvent);
			sP_FE2CL_PC_DELETE_TIME_LIMIT_ITEM structT2 = csSocketData2.GetStructT<sP_FE2CL_PC_DELETE_TIME_LIMIT_ITEM>(0);
			sItemBase sItemBase3 = default;
			sItemBase3.iID = 0;
			sItemBase3.iOpt = 0;
			sItemBase3.iTimeLimit = 0;
			sItemBase3.iType = 0;
			sTimeLimitItemDeleteInfo2CL structT3 = csSocketData2.GetStructT<sTimeLimitItemDeleteInfo2CL>(Marshal.SizeOf(typeof(sP_FE2CL_PC_DELETE_TIME_LIMIT_ITEM)));
			cnEvent cnEvent4 = new cnEvent(5, 16, 0);
			cnEvent.SendEvent(cnEvent4, structT3.eIL, 0, structT3.iSlotNum);
			OCSlotEntity oCSlotEntity2 = (OCSlotEntity)cnEvent4[0];
			Logger.Log("delete " + structT3.iSlotNum);
			if (oCSlotEntity2 != null)
			{
				cnItemDisplayInfo cnItemDisplayInfo2 = new cnItemDisplayInfo();
				cnItemDisplayInfo2.SetData(oCSlotEntity2.Item.iItemType, oCSlotEntity2.Item.iItemTableID, oCSlotEntity2.Item.iItemOpt);
				cnGUINanocom.SendMessageBox("Vehicle Update", vExpireTex, base.gameObject, 0, 257, 8, null, "", "", cnItemDisplayInfo2.Name);
				CnGuiChat.AddEventString(7, cnItemDisplayInfo2.Name);
				if (structT3.eIL == 0 && oCSlotEntity2.Item.iItemType == 10)
				{
					cnAvatarStatus cnAvatarStatus2 = UserContainer.GetPlayer().GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
					cnAvatarStatus2.iEquipSlot[8] = 0;
					if ((bool)SoundObj)
					{
						SoundObj.GetComponent<AudioSource>().Stop();
						UnityEngine.Object.Destroy(SoundObj);
						SoundObj = null;
					}
				}
				bVehicleExpirationFirstuse = true;
			}
			cnEvent4 = new cnEvent(5, 16, 2);
			cnEvent.SendEvent(cnEvent4, structT3.eIL, 0, structT3.iSlotNum, sItemBase3);
			cnEvent4 = new cnEvent(11, 2);
			cnEvent.SendEvent(cnEvent4);
			cnEvent sendevent = new cnEvent(2, 4, 3);
			cnEvent.SendEvent(sendevent);
			break;
		}
		case 822083882u:
		{
			sP_FE2CL_REP_PC_DISASSEMBLE_ITEM_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_REP_PC_DISASSEMBLE_ITEM_SUCC>(0);
			cnEvent cnEvent2 = new cnEvent(5, 16, 0);
			cnEvent.SendEvent(cnEvent2, 1, 0, structT.iNewItemSlot);
			OCSlotEntity oCSlotEntity = (OCSlotEntity)cnEvent2[0];
			int iItemTableID = oCSlotEntity.Item.iItemTableID;
			sItemBase sItemBase2 = default;
			cnEvent cnEvent3 = new cnEvent(5, 16, 2);
			sItemBase2.iID = 0;
			cnEvent3[0] = 1;
			cnEvent3[1] = 0;
			cnEvent3[2] = structT.iNewItemSlot;
			cnEvent3[3] = sItemBase2;
			cnEvent.SendEvent(cnEvent3);
			cnEvent3 = new cnEvent(5, 16, 2);
			cnEvent3[0] = 1;
			cnEvent3[1] = 0;
			cnEvent3[2] = structT.iNewItemSlot;
			cnEvent3[3] = structT.sNewItem;
			Logger.Log("sP_FE2CL_REP_PC_DISASSEMBLE_ITEM_SUCC " + structT.iNewItemSlot + " " + structT.sNewItem.iID + " " + structT.sNewItem.iOpt);
			cnEvent.SendEvent(cnEvent3);
			cnEvent3 = new cnEvent(11, 2);
			cnEvent.SendEvent(cnEvent3);
			InventoryManagerScript.CheckUseQuickitem(iItemTableID);
			ReceivePacketToMode(myEvent);
			break;
		}
		case 822083883u:
			Debug.Log("sP_FE2CL_REP_PC_DISASSEMBLE_ITEM_FAIL: " + csSocketData2.GetStructT<sP_FE2CL_REP_PC_DISASSEMBLE_ITEM_FAIL>(0).iErrorCode);
			ReceivePacketToMode(myEvent);
			break;
		default:
			ReceivePacketToMode(myEvent);
			break;
		}
	}

	private void GroupAccept(object obj)
	{
		sP_CL2FE_REQ_PC_GROUP_JOIN sP_CL2FE_REQ_PC_GROUP_JOIN2 = (sP_CL2FE_REQ_PC_GROUP_JOIN)obj;
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_GROUP_JOIN)), 318767182, sP_CL2FE_REQ_PC_GROUP_JOIN2);
	}

	private void BuddyAccept(object obj)
	{
		sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY2 = (sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY)obj;
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY)), 318767158, sP_CL2FE_REQ_ACCEPT_MAKE_BUDDY2);
	}

	private void TradeOffer_OK(object obj)
	{
		Logger.Log("TradeOffer_OK");
		if (bTradeComnfirmCancel)
		{
			bTradeComnfirmCancel = false;
			return;
		}
		sP_FE2CL_REP_PC_TRADE_OFFER sP_FE2CL_REP_PC_TRADE_OFFER2 = (sP_FE2CL_REP_PC_TRADE_OFFER)obj;
		Transform player = UserContainer.GetPlayer();
		Status status = player.GetComponent(typeof(Status)) as Status;
		Transform transform = UserContainer.SearchPlayer(sP_FE2CL_REP_PC_TRADE_OFFER2.iID_From);
		if (transform == null)
		{
			cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_TRADE_OFFER_ABORT
			{
				iID_From = sP_FE2CL_REP_PC_TRADE_OFFER2.iID_From,
				iID_To = sP_FE2CL_REP_PC_TRADE_OFFER2.iID_To,
				iID_Request = status.iID
			}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TRADE_OFFER_ABORT)), iPackID: 318767142);
			return;
		}
		cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_TRADE_OFFER_ACCEPT
		{
			iID_From = sP_FE2CL_REP_PC_TRADE_OFFER2.iID_From,
			iID_To = sP_FE2CL_REP_PC_TRADE_OFFER2.iID_To,
			iID_Request = status.iID
		}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TRADE_OFFER_ACCEPT)), iPackID: 318767140);
		cnEvent cnEvent2 = new cnEvent(2, 0);
		cnEvent2[0] = 9;
		cnEvent.SendEvent(cnEvent2);
		cnEvent2 = new cnEvent(2, 3, 1);
		cnEvent.SendEvent(cnEvent2, 822083650, sP_FE2CL_REP_PC_TRADE_OFFER2);
	}

	private void TradeOffer_Refusal(object obj)
	{
		if (bTradeComnfirmCancel)
		{
			bTradeComnfirmCancel = false;
			return;
		}
		sP_FE2CL_REP_PC_TRADE_OFFER sP_FE2CL_REP_PC_TRADE_OFFER2 = (sP_FE2CL_REP_PC_TRADE_OFFER)obj;
		cnEvent cnEvent2 = new cnEvent(5, 10);
		cnEvent.SendEvent(cnEvent2);
		Transform transform = (Transform)cnEvent2[0];
		Status status = transform.GetComponent(typeof(Status)) as Status;
		cnEvent.SendPacket(Packet: new sP_CL2FE_REQ_PC_TRADE_OFFER_REFUSAL
		{
			iID_From = sP_FE2CL_REP_PC_TRADE_OFFER2.iID_From,
			iID_To = sP_FE2CL_REP_PC_TRADE_OFFER2.iID_To,
			iID_Request = status.iID
		}, iSize: Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TRADE_OFFER_REFUSAL)), iPackID: 318767141);
		Logger.Log("TradeOffer_Refusal");
	}

	private void ReceivePacketToMode(cnEvent myEvent)
	{
		int num = iCurMode;
		int num2 = iLinkMode;
		if (arrayReceiveCallFunc[num] != null)
		{
			arrayReceiveCallFunc[num](myEvent);
		}
		if (myEvent.iReturn == 0 && num2 > 0 && arrayReceiveCallFunc[num2] != null)
		{
			arrayReceiveCallFunc[num2](myEvent);
		}
	}

	private void SetId(cnEvent myEvent)
	{
		strID = (string)myEvent[0];
	}

	private void SetSerialKey(cnEvent myEvent)
	{
		iSerialKey = (long)myEvent[0];
	}

	private void SetServerPortNum(cnEvent myEvent)
	{
		iServerPortNum = (int)myEvent[0];
	}

	private void GetId(cnEvent myEvent)
	{
		myEvent[0] = strID;
	}

	private void GetSerialKey(cnEvent myEvent)
	{
		myEvent[0] = iSerialKey;
	}

	private void GetServerPortNum(cnEvent myEvent)
	{
		myEvent[0] = iServerPortNum;
	}

	private void GetIdSerialkeyPortnum(cnEvent myEvent)
	{
		myEvent[0] = strID;
		myEvent[1] = iSerialKey;
		myEvent[2] = iServerPortNum;
	}

	private void LoadScreen(cnEvent myevent)
	{
		Loading = true;
		if (LoadTexture == null)
		{
			LoadTexture = AssetLoader.Load("CharacterCreationAssets/load.png", typeof(Texture)) as Texture;
		}
	}

	private void OnGUI()
	{
		if (Loading && !IsReadyForPlay())
		{
			AssetLoader.bLoadingFromGameframe = true;
		}
		else if (GameCondition.IsEventCondition(eCondition.eC_Combat) && !cntutorialscript.IsEvent())
		{
			if (localized.alarmtype == eAlarm.eFullScreen || (localized.alarmtype == eAlarm.eMinimap && iCurMode != 5))
			{
				GUI.depth = 2;
				Rect position = new Rect(0f, 0f, Screen.width, Screen.height);
				Color white = Color.white;
				float num = (Mathf.Sin(Time.time * (float)Math.PI * 2f) + 1f) * 0.5f;
				white.a *= num;
				GUI.color = white;
				GUI.DrawTexture(position, CombatTexture);
				GUI.color = Color.white;
			}
			AssetLoader.bLoadingFromGameframe = false;
		}
		else
		{
			AssetLoader.bLoadingFromGameframe = false;
		}
		if (FadeType != eFadeType.None)
		{
			GUI.depth = 2;
			Color white2 = Color.white;
			white2.a = fFadeTimer;
			GUI.color = white2;
			Rect position2 = new Rect(0f, 0f, Screen.width, Screen.height);
			if (FadeType == eFadeType.In || FadeType == eFadeType.Out)
			{
				GUI.DrawTexture(position2, BackTexture);
			}
			else
			{
				GUI.DrawTexture(position2, WhiteTexture);
			}
			GUI.color = Color.white;
		}
		if (bHelp)
		{
			Screen.lockCursor = false;
			helpMode.OnHelpGUI();
		}
		if (guiFirstUse != null && iCurMode != 1 && iCurMode != 2 && iCurMode != 3 && iCurMode != 4 && iCurMode != 21 && IsReadyForPlay() && !cntutorialscript.bTutorial)
		{
			guiFirstUse.OnFirstUseGUI();
		}
		GUI.enabled = true;
		GUI.color = Color.white;
		GUI.enabled = true;
		GUI.color = Color.white;
		cnSystemMessageManager.OnOwnGUI();
	}

	private void SkillResultDistributor(int iPacketType, csSocketData data)
	{
		int num = 0;
		int iSkillID = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		cnEvent cnEvent2 = new cnEvent();
		Transform transform = base.transform;
		Transform src = base.transform;
		Transform transform2 = base.transform;
		int iCharType = 0;
		int priority = 1;
		switch (iPacketType)
		{
		case 822083627:
		case 822083628:
		{
			sP_FE2CL_NANO_SKILL_USE_SUCC structT2 = data.GetStructT<sP_FE2CL_NANO_SKILL_USE_SUCC>(0);
			num = Marshal.SizeOf(typeof(sP_FE2CL_NANO_SKILL_USE_SUCC));
			iSkillID = structT2.iSkillID;
			num2 = structT2.iTargetCnt;
			num3 = structT2.eST;
			num4 = structT2.iPC_ID;
			priority = ((mystatus.iID != structT2.iPC_ID) ? 2 : 0);
			iCharType = 1;
			transform = UserContainer.SearchPlayer(num4);
			if ((bool)transform)
			{
				NanoContainer nanoContainer = transform.GetComponent(typeof(NanoContainer)) as NanoContainer;
				if (nanoContainer.m_pCurNano != null)
				{
					src = nanoContainer.m_pCurNano;
				}
			}
			break;
		}
		case 822083618:
		{
			sP_FE2CL_NPC_SKILL_HIT structT4 = data.GetStructT<sP_FE2CL_NPC_SKILL_HIT>(0);
			num = Marshal.SizeOf(typeof(sP_FE2CL_NPC_SKILL_HIT));
			iSkillID = structT4.iSkillID;
			num2 = structT4.iTargetCnt;
			num3 = structT4.eST;
			num4 = structT4.iNPC_ID;
			iCharType = 2;
			priority = 2;
			transform = NpcContainer.SearchNpc(num4);
			if (transform == null)
			{
				transform = base.transform;
				Vector3 kVec = Vector3.zero;
				CoordUtil.ClientToServer(ref structT4.iValue1, ref structT4.iValue2, ref structT4.iValue3, ref kVec);
				transform.position = kVec;
			}
			src = transform;
			break;
		}
		case 822083716:
		{
			sP_FE2CL_NPC_BULLET_STYLE_HIT structT3 = data.GetStructT<sP_FE2CL_NPC_BULLET_STYLE_HIT>(0);
			num = Marshal.SizeOf(typeof(sP_FE2CL_NPC_BULLET_STYLE_HIT));
			iSkillID = structT3.Bullet.iID;
			num2 = structT3.iTargetCnt;
			num3 = structT3.Bullet.eST;
			num4 = structT3.iNPC_ID;
			iCharType = 2;
			priority = 2;
			transform = NpcContainer.SearchNpc(num4);
			src = transform;
			break;
		}
		case 822083795:
		{
			sP_FE2CL_REP_PC_ITEM_USE_SUCC structT5 = data.GetStructT<sP_FE2CL_REP_PC_ITEM_USE_SUCC>(0);
			num = Marshal.SizeOf(typeof(sP_FE2CL_REP_PC_ITEM_USE_SUCC));
			iSkillID = structT5.iSkillID;
			num2 = structT5.iTargetCnt;
			num3 = structT5.eST;
			num4 = structT5.iPC_ID;
			priority = ((mystatus.iID != structT5.iPC_ID) ? 2 : 0);
			iCharType = 1;
			transform = UserContainer.SearchPlayer(num4);
			src = transform;
			break;
		}
		case 822083796:
		{
			sP_FE2CL_PC_ITEM_USE structT = data.GetStructT<sP_FE2CL_PC_ITEM_USE>(0);
			num = Marshal.SizeOf(typeof(sP_FE2CL_PC_ITEM_USE));
			iSkillID = structT.iSkillID;
			num2 = structT.iTargetCnt;
			num3 = structT.eST;
			num4 = structT.iPC_ID;
			priority = ((mystatus.iID != structT.iPC_ID) ? 2 : 0);
			iCharType = 1;
			cnEvent2 = new cnEvent(5, 2);
			cnEvent2[0] = num4;
			cnEvent.SendEvent(cnEvent2);
			transform = (Transform)cnEvent2[0];
			src = transform;
			break;
		}
		}
		switch (num3)
		{
		case 1:
		{
			for (int l = 0; l < num2; l++)
			{
				sSkillResult_Damage structT9 = data.GetStructT<sSkillResult_Damage>(num + l * Marshal.SizeOf(typeof(sSkillResult_Damage)));
				cnEvent2.Clear();
				cnEvent2[0] = structT9;
				cnEvent2[1] = transform;
				cnEvent2[2] = num3;
				if (structT9.eCT == 1)
				{
					if (mystatus.iID == structT9.iID)
					{
						priority = 0;
					}
					transform2 = UserContainer.SearchPlayer(structT9.iID);
					if ((bool)transform2)
					{
						Status status5 = transform2.GetComponent(typeof(Status)) as Status;
						status5.ProcessSkillResult(cnEvent2);
					}
				}
				else if (structT9.eCT == 2 || structT9.eCT == 4)
				{
					transform2 = NpcContainer.SearchNpc(structT9.iID);
					if ((bool)transform2)
					{
						Status status6 = transform2.GetComponent(typeof(Status)) as Status;
						status6.ProcessSkillResult(cnEvent2);
					}
				}
				MakeSkillBullet(src, transform2, iSkillID, num3, structT9.eCT, num4, structT9.iID, structT9.iDamage, priority);
			}
			break;
		}
		case 2:
		case 34:
		{
			for (int num6 = 0; num6 < num2; num6++)
			{
				sSkillResult_Heal_HP structT13 = data.GetStructT<sSkillResult_Heal_HP>(num + num6 * Marshal.SizeOf(typeof(sSkillResult_Heal_HP)));
				cnEvent2.Clear();
				cnEvent2[0] = structT13;
				cnEvent2[1] = transform;
				cnEvent2[2] = num3;
				if (structT13.eCT == 1)
				{
					transform2 = UserContainer.SearchPlayer(structT13.iID);
					if ((bool)transform2)
					{
						Status status11 = transform2.GetComponent(typeof(Status)) as Status;
						status11.ProcessSkillResult(cnEvent2);
					}
					if (mystatus.iID == structT13.iID)
					{
						priority = 0;
					}
				}
				else if (structT13.eCT == 2 || structT13.eCT == 4)
				{
					transform2 = NpcContainer.SearchNpc(structT13.iID);
					if ((bool)transform2)
					{
						Status status12 = transform2.GetComponent(typeof(Status)) as Status;
						status12.ProcessSkillResult(cnEvent2);
					}
				}
				MakeSkillBullet(src, transform2, iSkillID, num3, structT13.eCT, num4, structT13.iID, structT13.iHealHP, priority);
			}
			break;
		}
		case 6:
		{
			for (int num8 = 0; num8 < num2; num8++)
			{
				sSkillResult_Heal_Stamina structT16 = data.GetStructT<sSkillResult_Heal_Stamina>(num + num8 * Marshal.SizeOf(typeof(sSkillResult_Heal_Stamina)));
				cnEvent2.Clear();
				cnEvent2[0] = structT16;
				cnEvent2[1] = transform;
				cnEvent2[2] = num3;
				if (structT16.eCT == 1)
				{
					transform2 = UserContainer.SearchPlayer(structT16.iID);
					if ((bool)transform2)
					{
						Status status15 = transform2.GetComponent(typeof(Status)) as Status;
						status15.ProcessSkillResult(cnEvent2);
					}
					if (mystatus.iID == structT16.iID)
					{
						priority = 0;
					}
				}
				MakeSkillBullet(src, transform2, iSkillID, num3, structT16.eCT, num4, structT16.iID, structT16.iHealNanoStamina, priority);
			}
			break;
		}
		case 3:
		case 4:
		case 5:
		case 8:
		{
			for (int n = 0; n < num2; n++)
			{
				sSkillResult_Damage_N_Debuff structT11 = data.GetStructT<sSkillResult_Damage_N_Debuff>(num + n * Marshal.SizeOf(typeof(sSkillResult_Damage_N_Debuff)));
				cnEvent2.Clear();
				cnEvent2[0] = structT11;
				cnEvent2[1] = transform;
				cnEvent2[2] = num3;
				if (structT11.eCT == 1)
				{
					transform2 = UserContainer.SearchPlayer(structT11.iID);
					if ((bool)transform2)
					{
						Status status8 = transform2.GetComponent(typeof(Status)) as Status;
						status8.ProcessSkillResult(cnEvent2);
					}
					if (mystatus.iID == structT11.iID)
					{
						priority = 0;
					}
				}
				else if (structT11.eCT == 2 || structT11.eCT == 4)
				{
					transform2 = NpcContainer.SearchNpc(structT11.iID);
					if ((bool)transform2)
					{
						Status status9 = transform2.GetComponent(typeof(Status)) as Status;
						status9.ProcessSkillResult(cnEvent2);
					}
				}
				MakeSkillBullet(src, transform2, iSkillID, num3, structT11.eCT, num4, structT11.iID, structT11.iDamage, priority);
			}
			break;
		}
		case 10:
		case 11:
		case 12:
		case 14:
		case 15:
		case 16:
		case 17:
		case 18:
		case 19:
		case 20:
		case 23:
		case 25:
		case 31:
		case 32:
		case 33:
		case 35:
		{
			for (int j = 0; j < num2; j++)
			{
				sSkillResult_Buff structT7 = data.GetStructT<sSkillResult_Buff>(num + j * Marshal.SizeOf(typeof(sSkillResult_Buff)));
				cnEvent2.Clear();
				cnEvent2[0] = structT7;
				cnEvent2[1] = transform;
				cnEvent2[2] = num3;
				if (structT7.eCT == 1)
				{
					transform2 = UserContainer.SearchPlayer(structT7.iID);
					if ((bool)transform2)
					{
						Status status2 = transform2.GetComponent(typeof(Status)) as Status;
						status2.ProcessSkillResult(cnEvent2);
					}
					if (mystatus.iID == structT7.iID)
					{
						priority = 0;
					}
				}
				else if (structT7.eCT == 2 || structT7.eCT == 4)
				{
					transform2 = NpcContainer.SearchNpc(structT7.iID);
					if ((bool)transform2)
					{
						Status status3 = transform2.GetComponent(typeof(Status)) as Status;
						status3.ProcessSkillResult(cnEvent2);
					}
				}
				MakeSkillBullet(src, transform2, iSkillID, num3, structT7.eCT, num4, structT7.iID, 0, priority);
			}
			break;
		}
		case 30:
		{
			sSkillResult_Heal_HP structT14 = data.GetStructT<sSkillResult_Heal_HP>(num);
			cnEvent2.Clear();
			cnEvent2[0] = structT14;
			cnEvent2[1] = transform;
			cnEvent2[2] = num3;
			Status status14 = transform.GetComponent(typeof(Status)) as Status;
			status14.ProcessSkillResult(cnEvent2);
			MakeSkillBullet(src, transform, 10, 2, iCharType, num4, num4, structT14.iHealHP, priority);
			num += Marshal.SizeOf(typeof(sSkillResult_Heal_HP));
			for (int num7 = 0; num7 < num2; num7++)
			{
				sSkillResult_Damage structT15 = data.GetStructT<sSkillResult_Damage>(num + num7 * Marshal.SizeOf(typeof(sSkillResult_Damage)));
				cnEvent2.Clear();
				cnEvent2[0] = structT15;
				cnEvent2[1] = transform;
				cnEvent2[2] = num3;
				if (structT15.eCT == 1)
				{
					transform2 = UserContainer.SearchPlayer(structT15.iID);
					if ((bool)transform2)
					{
						status14 = transform2.GetComponent(typeof(Status)) as Status;
						status14.ProcessSkillResult(cnEvent2);
					}
					if (mystatus.iID == structT15.iID)
					{
						priority = 0;
					}
				}
				else if (structT15.eCT == 2 || structT15.eCT == 4)
				{
					transform2 = NpcContainer.SearchNpc(structT15.iID);
					if ((bool)transform2)
					{
						status14 = transform2.GetComponent(typeof(Status)) as Status;
						status14.ProcessSkillResult(cnEvent2);
					}
				}
				MakeSkillBullet(src, transform2, iSkillID, num3, structT15.eCT, num4, structT15.iID, structT15.iDamage, priority);
			}
			break;
		}
		case 29:
		{
			cnEvent2.Clear();
			cnEvent2[0] = 0;
			cnEvent2[1] = transform;
			cnEvent2[2] = num3;
			Status status13 = transform.GetComponent(typeof(Status)) as Status;
			status13.ProcessSkillResult(cnEvent2);
			MakeSkillBullet(src, transform, iSkillID, num3, iCharType, num4, num4, 0, priority);
			break;
		}
		case 27:
		{
			for (int num5 = 0; num5 < num2; num5++)
			{
				sSkillResult_Move structT12 = data.GetStructT<sSkillResult_Move>(num + num5 * Marshal.SizeOf(typeof(sSkillResult_Move)));
				cnEvent2.Clear();
				cnEvent2[0] = structT12;
				cnEvent2[1] = transform;
				cnEvent2[2] = num3;
				if (structT12.eCT == 1)
				{
					transform2 = UserContainer.SearchPlayer(structT12.iID);
					if ((bool)transform2)
					{
						Status status10 = transform2.GetComponent(typeof(Status)) as Status;
						status10.ProcessSkillResult(cnEvent2);
					}
					if (mystatus.iID == structT12.iID)
					{
						priority = 0;
						MakeSkillBullet(src, transform2, iSkillID, num3, structT12.eCT, num4, structT12.iID, 0, priority);
					}
				}
			}
			break;
		}
		case 28:
		{
			for (int m = 0; m < num2; m++)
			{
				sSkillResult_Move structT10 = data.GetStructT<sSkillResult_Move>(num + m * Marshal.SizeOf(typeof(sSkillResult_Move)));
				cnEvent2.Clear();
				cnEvent2[0] = structT10;
				cnEvent2[1] = transform;
				cnEvent2[2] = num3;
				cnEvent2[3] = num4;
				if (structT10.eCT == 1)
				{
					transform2 = UserContainer.SearchPlayer(structT10.iID);
					if ((bool)transform2)
					{
						Status status7 = transform2.GetComponent(typeof(Status)) as Status;
						status7.ProcessSkillResult(cnEvent2);
					}
					if (mystatus.iID == structT10.iID)
					{
						priority = 0;
						MakeSkillBullet(src, transform2, iSkillID, num3, structT10.eCT, num4, structT10.iID, 0, priority);
					}
				}
			}
			break;
		}
		case 26:
		{
			for (int k = 0; k < num2; k++)
			{
				sSkillResult_Resurrect structT8 = data.GetStructT<sSkillResult_Resurrect>(num + k * Marshal.SizeOf(typeof(sSkillResult_Resurrect)));
				cnEvent2.Clear();
				cnEvent2[0] = structT8;
				cnEvent2[1] = transform;
				cnEvent2[2] = num3;
				if (structT8.eCT == 1)
				{
					transform2 = UserContainer.SearchPlayer(structT8.iID);
					if ((bool)transform2)
					{
						Status status4 = transform2.GetComponent(typeof(Status)) as Status;
						status4.ProcessSkillResult(cnEvent2);
					}
					if (mystatus.iID == structT8.iID)
					{
						priority = 0;
					}
				}
			}
			break;
		}
		case 21:
		{
			for (int i = 0; i < num2; i++)
			{
				sSkillResult_BatteryDrain structT6 = data.GetStructT<sSkillResult_BatteryDrain>(num + i * Marshal.SizeOf(typeof(sSkillResult_BatteryDrain)));
				cnEvent2.Clear();
				cnEvent2[0] = structT6;
				cnEvent2[1] = transform;
				cnEvent2[2] = num3;
				if (structT6.eCT == 1)
				{
					transform2 = UserContainer.SearchPlayer(structT6.iID);
					if ((bool)transform2)
					{
						Status status = transform2.GetComponent(typeof(Status)) as Status;
						status.ProcessSkillResult(cnEvent2);
					}
					if (mystatus.iID == structT6.iID)
					{
						priority = 0;
					}
				}
				MakeSkillBullet(src, transform2, iSkillID, num3, structT6.eCT, num4, structT6.iID, structT6.iDrainN, priority);
			}
			break;
		}
		}
	}

	private void MakeSkillBullet(Transform src, Transform target, int iSkillID, int iSkillType, int iCharType, int iUserID, int iTargetID, int iNum, int priority)
	{
		SkillElement skillElement = (SkillElement)TableContainer.GetTableData(12, 0, iSkillID);
		Transform player = UserContainer.GetPlayer();
		int iID = ((Status)player.GetComponent(typeof(Status))).iID;
		int iTargetEffect = skillElement.m_iTargetEffect;
		int num = -1;
		switch (iSkillType)
		{
		case 1:
		case 3:
		case 4:
		case 5:
		case 8:
		case 21:
		case 30:
			num = 3;
			break;
		case 2:
		case 10:
		case 11:
		case 12:
		case 14:
		case 15:
		case 17:
		case 18:
		case 19:
		case 20:
		case 25:
		case 32:
		case 33:
		case 35:
			num = 2;
			break;
		case 22:
			num = 3;
			break;
		case 38:
			num = 4;
			break;
		case 39:
			num = 5;
			break;
		}
		if ((bool)src)
		{
			NanoContainer nanoContainer = src.GetComponent(typeof(NanoContainer)) as NanoContainer;
			if ((bool)nanoContainer && (bool)nanoContainer.m_pCurNano)
			{
				src = nanoContainer.m_pCurNano;
			}
		}
		if (((iCharType == 1 && iTargetID == iID) || iID == iUserID) && num != -1)
		{
			AvatarUtil.MakeBullet(src, target, iTargetEffect, num, iNum, priority);
			if ((bool)src)
			{
				NpcMoveController npcMoveController = src.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
				if ((bool)npcMoveController)
				{
					npcMoveController.iUseSkill = iSkillID;
				}
			}
		}
		else
		{
			AvatarUtil.MakeBullet(src, target, iTargetEffect, priority);
		}
		if (iID == iUserID && iCharType != 1 && num != 2)
		{
			NanoContainer nanoContainer2 = player.GetComponent(typeof(NanoContainer)) as NanoContainer;
			CnGuiChat.AddEventString(7, "You have attacked MOB with <" + nanoContainer2.SkillName + ">.");
		}
	}

	private void MakeCorruptionSkillBullet(Transform src, Transform target, int iSkillID, int iSkillType, int iCharType, int iUserID, int iTargetID, int iNum, int priority, int iStyle)
	{
		SkillElement skillElement = (SkillElement)TableContainer.GetTableData(12, 0, iSkillID);
		int iBulletType = skillElement.m_iTargetEffect + iStyle;
		Transform player = UserContainer.GetPlayer();
		int iID = ((Status)player.GetComponent(typeof(Status))).iID;
		int num = -1;
		switch (iSkillType)
		{
		case 22:
			num = 3;
			break;
		case 38:
			num = 4;
			break;
		case 39:
			num = 5;
			break;
		}
		if ((bool)src)
		{
			NanoContainer nanoContainer = src.GetComponent(typeof(NanoContainer)) as NanoContainer;
			if ((bool)nanoContainer && (bool)nanoContainer.m_pCurNano)
			{
				src = nanoContainer.m_pCurNano;
			}
		}
		if (((iCharType == 1 && iTargetID == iID) || iID == iUserID) && num != -1)
		{
			AvatarUtil.MakeBullet(src, target, iBulletType, num, iNum, priority);
			if ((bool)src)
			{
				NpcMoveController npcMoveController = src.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
				if ((bool)npcMoveController)
				{
					npcMoveController.iUseSkill = iSkillID;
				}
			}
		}
		else
		{
			AvatarUtil.MakeBullet(src, target, iBulletType, priority);
		}
	}

	public GameObject GetGameObject(int iGameMode)
	{
		return GameModes[iGameMode];
	}

	public void ReceiveAddFirstUse(cnEvent myevent)
	{
		if (guiFirstUse != null)
		{
			int iTableID = (int)myevent[0];
			guiFirstUse.AddToIconArray(iTableID);
		}
	}

	public void ReceiveClearFirstUse(cnEvent myevent)
	{
		if (guiFirstUse != null)
		{
			guiFirstUse.ClearFirstUse();
		}
	}

	public void ReceiveGameGuidePressed(cnEvent myevent)
	{
		if (guiFirstUse != null)
		{
			guiFirstUse.OnGameGuidePressed();
		}
	}

	public void ReceiveInitHelp(cnEvent myevent)
	{
		helpMode.InitMode(myevent);
		bHelp = true;
		if (CurrentMode == GameModes[5])
		{
			CurrentMode.SendMessage("SetAvatarInputEnable", false);
		}
	}

	public void ReceiveInitHelp2(cnEvent myevent)
	{
		helpMode.InitMode2(myevent);
		if (CurrentMode == GameModes[5])
		{
			CurrentMode.SendMessage("SetAvatarInputEnable", false);
		}
		bHelp = true;
	}

	public void ReceiveInitHelp3(cnEvent myevent)
	{
		helpMode.InitMode3(myevent);
		bHelp = true;
		if (CurrentMode == GameModes[5])
		{
			CurrentMode.SendMessage("SetAvatarInputEnable", false);
		}
	}

	public void ReceiveDisableHelp(cnEvent myevent)
	{
		if ((int)myevent[0] == 19)
		{
			bHelpKeyDown = true;
		}
		bHelp = false;
		if (CurrentMode == GameModes[5])
		{
			CurrentMode.SendMessage("SetAvatarInputEnable", true);
		}
	}

	public void ReceiveGetHelpOnOff(cnEvent myevent)
	{
		myevent.Add(bHelp);
	}

	public void RecieveCloseFirstUseComputress(cnEvent myevent)
	{
		if (!guiFirstUse.OnComputressExitPressed())
		{
			myevent.iReturn = 1;
		}
		else
		{
			myevent.iReturn = 0;
		}
	}

	private void RecieveNanoUP(cnEvent myevent)
	{
		StartCoroutine(NanoUP());
	}

	private void RecieveGetExitType(cnEvent myevent)
	{
		myevent[0] = iExitType;
	}

	private void RecieveSetExitType(cnEvent myevent)
	{
		iExitType = (int)myevent[0];
	}

	private IEnumerator NanoUP()
	{
		_ = 88;
		_003C_003Ec__CompilerGenerated22 obj = new _003C_003Ec__CompilerGenerated22(0, this);
		return obj;
	}

	private void ReceiveSendToElementCallFunc(cnEvent myevent)
	{
		if ((bool)CurrentMode)
		{
			CurrentMode.SendMessage((string)myevent[0], myevent);
		}
	}

	private void SocketCloseOut()
	{
		if (!Application.isEditor)
		{
			cnEvent sendevent = new cnEvent(9, 6);
			cnEvent.SendEvent(sendevent);
			WorldDataContainer.SkipUpdate(bskip: true);
			bSaveResolution = false;
			Application.ExternalCall("HomePage", gameObject);
		}
	}

	public bool IsGameMode(eGameMode mode)
	{
		if (CurrentMode == GameModes[(int)mode])
		{
			return true;
		}
		return false;
	}

	private void InputTimeOut()
	{
		cnEvent cnEvent2 = new cnEvent(2, 4, 31);
		cnEvent2[0] = 5;
		cnEvent.SendEvent(cnEvent2);
	}

	private bool IsBlocked(int iTargetID)
	{
		GameObject manager = GlobalManager.GetManager(14);
		cnBuddySystemManager cnBuddySystemManager2 = manager.GetComponent(typeof(cnBuddySystemManager)) as cnBuddySystemManager;
		for (int i = 0; i < 50; i++)
		{
			if (cnBuddySystemManager2.m_sBuddyList[i].iID != 0 && iTargetID == cnBuddySystemManager2.m_sBuddyList[i].iID)
			{
				return 0 != cnBuddySystemManager2.m_sBuddyList[i].bBlocked;
			}
		}
		return false;
	}

	private void OnGuide()
	{
		if (!(CurrentMode != GameModes[5]) && !cntutorialscript.IsLock(cntutorialscript.eLock.Inventory) && (bool)pGUINanocom && pGUINanocom.fSlideMenu <= 0f && !pGUINanocom.bViewMenu && !cnSystemMessageManager.IsSysPopUp() && !cntutorialscript.bTutorial)
		{
			cnEvent myevent = new cnEvent(2, 18);
			ReceiveGameGuidePressed(myevent);
		}
	}
}

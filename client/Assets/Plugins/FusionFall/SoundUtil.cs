using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class SoundUtil : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated33 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated181
		{
			internal UnityEngine.Object[] _003C182_003Asrcs_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated182
		{
			internal int _003C183_003AiSoundCount_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated183
		{
			internal int _003C184_003APlayCount_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated184
		{
			internal UnityEngine.Object[] _003C185_003A_0024s_144_003E;

			internal int _003C185_003A_0024s_145_003E;

			internal int _003C185_003A_0024s_146_003E;

			internal AudioSource _003C185_003AAS_003E;
		}

		internal SoundUtil _003C34_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated183 _003C34_003Ascope184_003E;

		internal _003C_003Ec__CompilerGenerated182 _003C34_003Ascope183_003E;

		internal _003C_003Ec__CompilerGenerated181 _003C34_003Ascope182_003E;

		internal _003C_003Ec__CompilerGenerated184 _003C34_003Ascope185_003E;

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

		public _003C_003Ec__CompilerGenerated33(int _0024PC, SoundUtil parent)
		{
			this._0024PC = _0024PC;
			_003C34_003A_003C_003ETHIS_003E = parent;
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
					while (!(Time.time - _003C34_003A_003C_003ETHIS_003E.fLastCheckTime < 300f) || _003C34_003A_003C_003ETHIS_003E.bCheckCount)
					{
						SoundList.Clear();
						_ = 182;
						_003C34_003Ascope182_003E = new _003C_003Ec__CompilerGenerated181();
						_003C34_003Ascope182_003E._003C182_003Asrcs_003E = UnityEngine.Object.FindObjectsOfType(typeof(AudioSource));
						_ = 183;
						_003C34_003Ascope183_003E = new _003C_003Ec__CompilerGenerated182();
						_003C34_003Ascope183_003E._003C183_003AiSoundCount_003E = 0;
						_ = 184;
						_003C34_003Ascope184_003E = new _003C_003Ec__CompilerGenerated183();
						_003C34_003Ascope184_003E._003C184_003APlayCount_003E = 0;
						_ = 185;
						_003C34_003Ascope185_003E = new _003C_003Ec__CompilerGenerated184();
						_003C34_003Ascope185_003E._003C185_003A_0024s_144_003E = _003C34_003Ascope182_003E._003C182_003Asrcs_003E;
						_003C34_003Ascope185_003E._003C185_003A_0024s_146_003E = _003C34_003Ascope185_003E._003C185_003A_0024s_144_003E.Length;
						_003C34_003Ascope185_003E._003C185_003A_0024s_145_003E = 0;
						while (_003C34_003Ascope185_003E._003C185_003A_0024s_145_003E < _003C34_003Ascope185_003E._003C185_003A_0024s_146_003E)
						{
							_003C34_003Ascope185_003E._003C185_003AAS_003E = (AudioSource)_003C34_003Ascope185_003E._003C185_003A_0024s_144_003E[_003C34_003Ascope185_003E._003C185_003A_0024s_145_003E];
							if (!(_003C34_003Ascope185_003E._003C185_003AAS_003E.name == "MusicSource") && !(_003C34_003Ascope185_003E._003C185_003AAS_003E.name == "AmbientSource"))
							{
								if ((bool)_003C34_003Ascope185_003E._003C185_003AAS_003E.clip)
								{
									_003C34_003Ascope183_003E._003C183_003AiSoundCount_003E++;
								}
								if (_003C34_003Ascope185_003E._003C185_003AAS_003E.isPlaying)
								{
									_003C34_003Ascope184_003E._003C184_003APlayCount_003E++;
								}
								SoundList.Add(_003C34_003Ascope185_003E._003C185_003AAS_003E.gameObject);
							}
							_003C34_003Ascope185_003E._003C185_003A_0024s_145_003E++;
						}
						Logger.Log("Sound Clip is : " + _003C34_003Ascope183_003E._003C183_003AiSoundCount_003E + ", Play Sound count : " + _003C34_003Ascope184_003E._003C184_003APlayCount_003E + ", Sound Count : " + GetSndCount());
						_003C34_003A_003C_003ETHIS_003E.fLastCheckTime = Time.time;
						_003C34_003A_003C_003ETHIS_003E.bCheckCount = false;
					}
					_0024current = 0;
					_0024PC = 1;
					return true;
				default:
					return false;
				}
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
	private class _003C_003Ec__CompilerGenerated34 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated185
		{
			internal GameObject _003C186_003Ago_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated186
		{
			internal SoundShotManager _003C187_003Asm_003E;
		}

		internal AssetLoader.ResultHolder _003C35_003Arh_003E;

		internal string _003C35_003Asound_003E;

		internal string _003C35_003Atag_003E;

		internal bool _003C35_003Aloop_003E;

		internal Vector3 _003C35_003Ap_003E;

		internal float _003C35_003Avolume_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated186 _003C35_003Ascope187_003E;

		internal _003C_003Ec__CompilerGenerated185 _003C35_003Ascope186_003E;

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

		public _003C_003Ec__CompilerGenerated34(int _0024PC)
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
					_003C35_003Arh_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad(_003C35_003Asound_003E, typeof(AudioClip), _003C35_003Arh_003E);
					_0024PC = 1;
					return true;
				case 1:
					if (_003C35_003Arh_003E.result == null)
					{
						_0024PC = -1;
						break;
					}
					_ = 186;
					_003C35_003Ascope186_003E = new _003C_003Ec__CompilerGenerated185();
					_003C35_003Ascope186_003E._003C186_003Ago_003E = new GameObject(_003C35_003Atag_003E + " " + _003C35_003Asound_003E);
					_003C35_003Ascope186_003E._003C186_003Ago_003E.AddComponent(typeof(AudioSource));
					_003C35_003Ascope186_003E._003C186_003Ago_003E.tag = _003C35_003Atag_003E;
					_003C35_003Ascope186_003E._003C186_003Ago_003E.GetComponent<AudioSource>().loop = _003C35_003Aloop_003E;
					if (!_003C35_003Aloop_003E)
					{
						_003C35_003Ascope186_003E._003C186_003Ago_003E.AddComponent(typeof(SoundShotManager));
					}
					_003C35_003Ascope186_003E._003C186_003Ago_003E.transform.position = _003C35_003Ap_003E;
					_003C35_003Ascope186_003E._003C186_003Ago_003E.GetComponent<AudioSource>().playOnAwake = false;
					_003C35_003Ascope186_003E._003C186_003Ago_003E.GetComponent<AudioSource>().volume = _003C35_003Avolume_003E;
					Compat25.SetMaxVolume(_003C35_003Ascope186_003E._003C186_003Ago_003E.GetComponent<AudioSource>(), _003C35_003Avolume_003E);
					Compat25.SetRolloffFactor(_003C35_003Ascope186_003E._003C186_003Ago_003E.GetComponent<AudioSource>(), 0.1f);
					_003C35_003Ascope186_003E._003C186_003Ago_003E.transform.parent = Camera.main.transform;
					_003C35_003Ascope186_003E._003C186_003Ago_003E.GetComponent<AudioSource>().clip = (AudioClip)_003C35_003Arh_003E.result;
					_003C35_003Ascope186_003E._003C186_003Ago_003E.GetComponent<AudioSource>().Play();
					_ = 187;
					_003C35_003Ascope187_003E = new _003C_003Ec__CompilerGenerated186();
					_003C35_003Ascope187_003E._003C187_003Asm_003E = _003C35_003Ascope186_003E._003C186_003Ago_003E.GetComponent(typeof(SoundShotManager)) as SoundShotManager;
					if ((bool)_003C35_003Ascope187_003E._003C187_003Asm_003E)
					{
						_003C35_003Ascope187_003E._003C187_003Asm_003E.bPlay = true;
					}
					IncSndCount(_003C35_003Ascope186_003E._003C186_003Ago_003E);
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
	private class _003C_003Ec__CompilerGenerated35 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated187
		{
			internal GameObject _003C188_003Ago_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated188
		{
			internal SoundShotManager _003C189_003Amanager_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated189
		{
			internal SoundShotManager _003C190_003Asm_003E;
		}

		internal AssetLoader.ResultHolder _003C36_003Arh_003E;

		internal string _003C36_003Asound_003E;

		internal string _003C36_003Atag_003E;

		internal bool _003C36_003Aloop_003E;

		internal Vector3 _003C36_003Ap_003E;

		internal float _003C36_003Avolume_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated189 _003C36_003Ascope190_003E;

		internal _003C_003Ec__CompilerGenerated188 _003C36_003Ascope189_003E;

		internal _003C_003Ec__CompilerGenerated187 _003C36_003Ascope188_003E;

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

		public _003C_003Ec__CompilerGenerated35(int _0024PC)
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
					_003C36_003Arh_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad(_003C36_003Asound_003E, typeof(AudioClip), _003C36_003Arh_003E);
					_0024PC = 1;
					return true;
				case 1:
					if (_003C36_003Arh_003E.result == null)
					{
						_0024PC = -1;
						break;
					}
					_ = 188;
					_003C36_003Ascope188_003E = new _003C_003Ec__CompilerGenerated187();
					_003C36_003Ascope188_003E._003C188_003Ago_003E = new GameObject(_003C36_003Atag_003E + " " + _003C36_003Asound_003E);
					_003C36_003Ascope188_003E._003C188_003Ago_003E.AddComponent(typeof(AudioSource));
					_003C36_003Ascope188_003E._003C188_003Ago_003E.tag = _003C36_003Atag_003E;
					_003C36_003Ascope188_003E._003C188_003Ago_003E.GetComponent<AudioSource>().loop = _003C36_003Aloop_003E;
					if (!_003C36_003Aloop_003E)
					{
						_ = 189;
						_003C36_003Ascope189_003E = new _003C_003Ec__CompilerGenerated188();
						_003C36_003Ascope189_003E._003C189_003Amanager_003E = _003C36_003Ascope188_003E._003C188_003Ago_003E.AddComponent(typeof(SoundShotManager)) as SoundShotManager;
						_003C36_003Ascope189_003E._003C189_003Amanager_003E.bUISound = true;
					}
					_003C36_003Ascope188_003E._003C188_003Ago_003E.GetComponent<AudioSource>().playOnAwake = false;
					_003C36_003Ascope188_003E._003C188_003Ago_003E.transform.position = _003C36_003Ap_003E;
					_003C36_003Ascope188_003E._003C188_003Ago_003E.GetComponent<AudioSource>().volume = _003C36_003Avolume_003E;
					Compat25.SetMaxVolume(_003C36_003Ascope188_003E._003C188_003Ago_003E.GetComponent<AudioSource>(), _003C36_003Avolume_003E);
					Compat25.SetRolloffFactor(_003C36_003Ascope188_003E._003C188_003Ago_003E.GetComponent<AudioSource>(), 0f);
					_003C36_003Ascope188_003E._003C188_003Ago_003E.GetComponent<AudioSource>().clip = (AudioClip)_003C36_003Arh_003E.result;
					_003C36_003Ascope188_003E._003C188_003Ago_003E.GetComponent<AudioSource>().Play();
					_ = 190;
					_003C36_003Ascope190_003E = new _003C_003Ec__CompilerGenerated189();
					_003C36_003Ascope190_003E._003C190_003Asm_003E = _003C36_003Ascope188_003E._003C188_003Ago_003E.GetComponent(typeof(SoundShotManager)) as SoundShotManager;
					if ((bool)_003C36_003Ascope190_003E._003C190_003Asm_003E)
					{
						_003C36_003Ascope190_003E._003C190_003Asm_003E.bPlay = true;
					}
					IncSndCount(_003C36_003Ascope188_003E._003C188_003Ago_003E);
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
	private class _003C_003Ec__CompilerGenerated36 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated190
		{
			internal GameObject _003C191_003Ago_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated191
		{
			internal SoundShotManager _003C192_003Amanager_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated192
		{
			internal SoundShotManager _003C193_003Asm_003E;
		}

		internal AssetLoader.ResultHolder _003C37_003Arh_003E;

		internal string _003C37_003Asound_003E;

		internal string _003C37_003Atag_003E;

		internal bool _003C37_003Aloop_003E;

		internal Vector3 _003C37_003Ap_003E;

		internal float _003C37_003Avolume_003E;

		internal Transform _003C37_003Aparents_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated191 _003C37_003Ascope192_003E;

		internal _003C_003Ec__CompilerGenerated190 _003C37_003Ascope191_003E;

		internal _003C_003Ec__CompilerGenerated192 _003C37_003Ascope193_003E;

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

		public _003C_003Ec__CompilerGenerated36(int _0024PC)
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
					_003C37_003Arh_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad(_003C37_003Asound_003E, typeof(AudioClip), _003C37_003Arh_003E);
					_0024PC = 1;
					return true;
				case 1:
					if (_003C37_003Arh_003E.result == null)
					{
						_0024PC = -1;
						break;
					}
					_ = 191;
					_003C37_003Ascope191_003E = new _003C_003Ec__CompilerGenerated190();
					_003C37_003Ascope191_003E._003C191_003Ago_003E = new GameObject(_003C37_003Atag_003E + " " + _003C37_003Asound_003E);
					_003C37_003Ascope191_003E._003C191_003Ago_003E.AddComponent(typeof(AudioSource));
					_003C37_003Ascope191_003E._003C191_003Ago_003E.tag = _003C37_003Atag_003E;
					_003C37_003Ascope191_003E._003C191_003Ago_003E.GetComponent<AudioSource>().loop = _003C37_003Aloop_003E;
					if (!_003C37_003Aloop_003E)
					{
						_ = 192;
						_003C37_003Ascope192_003E = new _003C_003Ec__CompilerGenerated191();
						_003C37_003Ascope192_003E._003C192_003Amanager_003E = _003C37_003Ascope191_003E._003C191_003Ago_003E.AddComponent(typeof(SoundShotManager)) as SoundShotManager;
						_003C37_003Ascope192_003E._003C192_003Amanager_003E.bUISound = true;
					}
					else if (_003C37_003Atag_003E == "EnviroSound")
					{
						_003C37_003Ascope191_003E._003C191_003Ago_003E.AddComponent(typeof(SoundLoopManager));
					}
					_003C37_003Ascope191_003E._003C191_003Ago_003E.GetComponent<AudioSource>().playOnAwake = false;
					_003C37_003Ascope191_003E._003C191_003Ago_003E.transform.position = _003C37_003Ap_003E;
					_003C37_003Ascope191_003E._003C191_003Ago_003E.GetComponent<AudioSource>().volume = _003C37_003Avolume_003E;
					Compat25.SetMaxVolume(_003C37_003Ascope191_003E._003C191_003Ago_003E.GetComponent<AudioSource>(), _003C37_003Avolume_003E);
					Compat25.SetRolloffFactor(_003C37_003Ascope191_003E._003C191_003Ago_003E.GetComponent<AudioSource>(), 0.1f);
					_003C37_003Ascope191_003E._003C191_003Ago_003E.GetComponent<AudioSource>().clip = (AudioClip)_003C37_003Arh_003E.result;
					if (_003C37_003Aparents_003E == null)
					{
						Logger.LogWarning(" Sound Parent is null !!!!!!!! Sound Play Error !!!!!!");
						UnityEngine.Object.Destroy(_003C37_003Ascope191_003E._003C191_003Ago_003E);
						_0024PC = -1;
						break;
					}
					_003C37_003Ascope191_003E._003C191_003Ago_003E.transform.parent = _003C37_003Aparents_003E;
					if (_003C37_003Atag_003E != "EnviroSound")
					{
						if ((bool)_003C37_003Ascope191_003E._003C191_003Ago_003E && (bool)_003C37_003Ascope191_003E._003C191_003Ago_003E.GetComponent<AudioSource>() && (bool)_003C37_003Ascope191_003E._003C191_003Ago_003E.GetComponent<AudioSource>().clip)
						{
							_003C37_003Ascope191_003E._003C191_003Ago_003E.GetComponent<AudioSource>().Play();
							IncSndCount(_003C37_003Ascope191_003E._003C191_003Ago_003E);
							if ((bool)_003C37_003Ascope191_003E._003C191_003Ago_003E)
							{
								_ = 193;
								_003C37_003Ascope193_003E = new _003C_003Ec__CompilerGenerated192();
								_003C37_003Ascope193_003E._003C193_003Asm_003E = _003C37_003Ascope191_003E._003C191_003Ago_003E.GetComponent(typeof(SoundShotManager)) as SoundShotManager;
								if ((bool)_003C37_003Ascope193_003E._003C193_003Asm_003E)
								{
									_003C37_003Ascope193_003E._003C193_003Asm_003E.bPlay = true;
								}
							}
						}
						else
						{
							Logger.LogWarning("!!!!!!!! Sound Play Error !!!!!!");
							if ((bool)_003C37_003Ascope191_003E._003C191_003Ago_003E)
							{
								UnityEngine.Object.Destroy(_003C37_003Ascope191_003E._003C191_003Ago_003E);
							}
						}
					}
					else if ((bool)_003C37_003Ascope191_003E._003C191_003Ago_003E)
					{
						_003C37_003Ascope191_003E._003C191_003Ago_003E.GetComponent<AudioSource>().playOnAwake = false;
						Compat25.SetRolloffFactor(_003C37_003Ascope191_003E._003C191_003Ago_003E.GetComponent<AudioSource>(), 0.4f);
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

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated37 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal AssetLoader.ResultHolder _003C38_003Arh_003E;

		internal string _003C38_003Asound_003E;

		internal Transform _003C38_003Atr_003E;

		internal float _003C38_003Avolume_003E;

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

		public _003C_003Ec__CompilerGenerated37(int _0024PC)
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
					_003C38_003Arh_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad(_003C38_003Asound_003E, typeof(AudioClip), _003C38_003Arh_003E);
					_0024PC = 1;
					return true;
				case 1:
					if (_003C38_003Arh_003E.result == null)
					{
						_0024PC = -1;
						break;
					}
					if (_003C38_003Atr_003E == null)
					{
						_0024PC = -1;
						break;
					}
					if (((Component)_003C38_003Atr_003E).GetComponent<AudioSource>().isPlaying)
					{
						((Component)_003C38_003Atr_003E).GetComponent<AudioSource>().Stop();
						DecSndCount(_003C38_003Atr_003E.gameObject);
					}
					((Component)_003C38_003Atr_003E).GetComponent<AudioSource>().playOnAwake = false;
					((Component)_003C38_003Atr_003E).GetComponent<AudioSource>().clip = (AudioClip)_003C38_003Arh_003E.result;
					Compat25.SetRolloffFactor(((Component)_003C38_003Atr_003E).GetComponent<AudioSource>(), 0.1f);
					((Component)_003C38_003Atr_003E).GetComponent<AudioSource>().volume = _003C38_003Avolume_003E;
					((Component)_003C38_003Atr_003E).GetComponent<AudioSource>().Play();
					IncSndCount(_003C38_003Atr_003E.gameObject);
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
	private class _003C_003Ec__CompilerGenerated38 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal AssetLoader.ResultHolder _003C39_003Arh_003E;

		internal string _003C39_003Asound_003E;

		internal Transform _003C39_003Atr_003E;

		internal float _003C39_003Avolume_003E;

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

		public _003C_003Ec__CompilerGenerated38(int _0024PC)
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
					_003C39_003Arh_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad(_003C39_003Asound_003E, typeof(AudioClip), _003C39_003Arh_003E);
					_0024PC = 1;
					return true;
				case 1:
					if (_003C39_003Arh_003E.result == null)
					{
						_0024PC = -1;
						break;
					}
					if (_003C39_003Atr_003E == null)
					{
						_0024PC = -1;
						break;
					}
					if (((Component)_003C39_003Atr_003E).GetComponent<AudioSource>() == null)
					{
						_0024PC = -1;
						break;
					}
					if (((Component)_003C39_003Atr_003E).GetComponent<AudioSource>().isPlaying)
					{
						((Component)_003C39_003Atr_003E).GetComponent<AudioSource>().Stop();
						DecSndCount(_003C39_003Atr_003E.gameObject);
					}
					((Component)_003C39_003Atr_003E).GetComponent<AudioSource>().playOnAwake = false;
					((Component)_003C39_003Atr_003E).GetComponent<AudioSource>().clip = (AudioClip)_003C39_003Arh_003E.result;
					Compat25.SetRolloffFactor(((Component)_003C39_003Atr_003E).GetComponent<AudioSource>(), 0f);
					((Component)_003C39_003Atr_003E).GetComponent<AudioSource>().volume = _003C39_003Avolume_003E;
					((Component)_003C39_003Atr_003E).GetComponent<AudioSource>().Play();
					IncSndCount(_003C39_003Atr_003E.gameObject);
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

	private static SoundUtil ms_this;

	private static GameObject uiSound;

	private static GameObject repeatSound;

	public static Transform ListenPlayer;

	public static int iMaxCount = 12;

	private static ArrayList SoundList = new ArrayList();

	private bool bCheckCount;

	private float fLastCheckTime;

	public static void IncSndCount(GameObject kSndObject)
	{
		SoundList.Add(kSndObject);
	}

	public static void StopAllSound()
	{
		UnityEngine.Object[] array = UnityEngine.Object.FindObjectsOfType(typeof(AudioSource));
		UnityEngine.Object[] array2 = array;
		int num = array2.Length;
		for (int i = 0; i < num; i++)
		{
			AudioSource audioSource = (AudioSource)array2[i];
			if (audioSource.isPlaying)
			{
				audioSource.Stop();
			}
		}
		SoundList.Clear();
	}

	public static void LogSoundCount()
	{
		if (!Application.isEditor)
		{
			return;
		}
		UnityEngine.Object[] array = UnityEngine.Object.FindObjectsOfType(typeof(AudioSource));
		int num = 0;
		int num2 = 0;
		UnityEngine.Object[] array2 = array;
		int num3 = array2.Length;
		for (int i = 0; i < num3; i++)
		{
			AudioSource audioSource = (AudioSource)array2[i];
			if (!(audioSource.name == "MusicSource") && !(audioSource.name == "AmbientSource"))
			{
				if ((bool)audioSource.clip)
				{
					num++;
				}
				if (audioSource.isPlaying)
				{
					num2++;
				}
			}
		}
		Logger.Log("Sound Clip is : " + num + ", Play Sound count : " + num2 + ", Sound Count : " + GetSndCount());
	}

	private IEnumerator CountReset()
	{
		_ = 176;
		_003C_003Ec__CompilerGenerated33 obj = new _003C_003Ec__CompilerGenerated33(0, this);
		return obj;
	}

	private void Start()
	{
		StartCoroutine("CountReset");
	}

	public static void DecSndCount(GameObject kSndObject)
	{
		SoundList.Remove(kSndObject);
	}

	public static void ClearSndCount()
	{
	}

	public static int GetSndCount()
	{
		for (int i = 0; i < SoundList.Count; i++)
		{
			GameObject gameObject = (GameObject)SoundList[i];
			if (gameObject == null)
			{
				SoundList.RemoveAt(i);
				i--;
				continue;
			}
			AudioSource audioSource = gameObject.GetComponent(typeof(AudioSource)) as AudioSource;
			if ((bool)audioSource)
			{
				if (!audioSource.isPlaying)
				{
					SoundList.RemoveAt(i);
					i--;
				}
			}
			else
			{
				SoundList.RemoveAt(i);
				i--;
			}
		}
		return SoundList.Count;
	}

	public static void SetPlayer(Transform tr)
	{
		ListenPlayer = tr;
	}

	public static Vector3 GListenerPosition()
	{
		if ((bool)ListenPlayer)
		{
			return ListenPlayer.position;
		}
		return Camera.main.transform.position;
	}

	public static bool IsPlayable(Vector3 pos)
	{
		int sndCount = GetSndCount();
		if (sndCount > iMaxCount)
		{
			ms_this.bCheckCount = true;
			Debug.Log("Sound Counter is Overflow !! " + sndCount + " position : " + pos.ToString());
			return false;
		}
		if ((bool)ListenPlayer)
		{
			if (sndCount < iMaxCount / 2)
			{
				return (pos - ListenPlayer.position).magnitude < 18f;
			}
			return (pos - ListenPlayer.position).magnitude < 16f;
		}
		if (sndCount < iMaxCount / 2)
		{
			return (pos - Camera.main.transform.position).magnitude < 40f;
		}
		return (pos - Camera.main.transform.position).magnitude < 30f;
	}

	public static void StopSound(string name)
	{
		for (int i = 0; i < SoundList.Count; i++)
		{
			GameObject gameObject = (GameObject)SoundList[i];
			if (gameObject == null)
			{
				SoundList.RemoveAt(i);
				i--;
				continue;
			}
			AudioSource audioSource = gameObject.GetComponent(typeof(AudioSource)) as AudioSource;
			if ((bool)audioSource)
			{
				if (!audioSource.isPlaying)
				{
					SoundList.RemoveAt(i);
					i--;
				}
				else if ((bool)audioSource.clip && audioSource.clip.name == name)
				{
					audioSource.Stop();
					SoundList.RemoveAt(i);
					i--;
					Logger.Log(name + "sound dupplicate delete");
				}
			}
			else
			{
				SoundList.RemoveAt(i);
				i--;
			}
		}
	}

	public static bool IsPlayable()
	{
		int sndCount = GetSndCount();
		if (sndCount > iMaxCount)
		{
			ms_this.bCheckCount = true;
			Debug.Log("UI Sound Counter is Overflow !! " + sndCount);
			return false;
		}
		return true;
	}

	private void Awake()
	{
		ms_this = this;
	}

	private void Update()
	{
		if ((bool)repeatSound && (bool)repeatSound.GetComponent<AudioSource>() && (bool)repeatSound.GetComponent<AudioSource>().clip && !repeatSound.GetComponent<AudioSource>().isPlaying)
		{
			repeatSound.GetComponent<AudioSource>().clip = null;
			DecSndCount(repeatSound);
		}
	}

	public static void ButtonSound()
	{
		if (IsPlayable())
		{
			int num = UnityEngine.Random.Range(0, 5) + 1;
			PlayUISoundAtPoint("ui sound/mouse_click0" + num + ".wav", Camera.main.transform.position + Camera.main.transform.forward, "SFXSound", loop: false, cnOption.soundOption.GetSFXVolume() * 0.7f);
		}
	}

	public static void MoneySound()
	{
		if (IsPlayable())
		{
			int num = UnityEngine.Random.Range(0, 3) + 1;
			PlayUISoundAtPoint("ui sound/Money_Misc0" + num + ".wav", Camera.main.transform.position + Camera.main.transform.forward, "SFXSound", loop: false, cnOption.soundOption.GetSFXVolume() * 0.7f);
		}
	}

	public static void RepeatSound(string name)
	{
		if (!IsPlayable())
		{
			return;
		}
		if (repeatSound == null)
		{
			repeatSound = new GameObject();
			repeatSound.AddComponent(typeof(AudioSource));
		}
		if ((bool)repeatSound)
		{
			repeatSound.transform.position = Camera.main.transform.position + Camera.main.transform.forward;
			if (!repeatSound.GetComponent<AudioSource>().isPlaying)
			{
				PlayUIsound(repeatSound.transform, "ui sound/" + name + ".wav", cnOption.soundOption.GetSFXVolume());
				IncSndCount(repeatSound);
			}
		}
	}

	public static void Playsound(Transform tr, string name)
	{
		PlayUISoundAtPoint("ui sound/" + name + ".wav", tr.position, "SFXSound", loop: false, cnOption.soundOption.GetSFXVolume() * 0.7f);
	}

	public static void Playsound(string name)
	{
		PlayUISoundAtPoint("ui sound/" + name + ".wav", Camera.main.transform.position + Camera.main.transform.forward, "SFXSound", loop: false, cnOption.soundOption.GetSFXVolume() * 0.7f);
	}

	public static void PlaySoundAtPoint(string sound, Vector3 p, string tag, bool loop, float volume)
	{
		if (IsPlayable(p))
		{
			ms_this.StartCoroutine(ms_this.PlaySountAt(sound, p, tag, loop, volume));
		}
	}

	public static void PlayUIModeSound()
	{
		if (IsPlayable())
		{
			if ((bool)uiSound)
			{
				UnityEngine.Object.Destroy(uiSound);
			}
			uiSound = null;
			uiSound = new GameObject();
			ms_this.StartCoroutine(ms_this.PlaySountAtChild(uiSound.transform, "ui sound/InvenLooping.wav", Camera.main.transform.position + Camera.main.transform.forward, "SFXSound", loop: true, cnOption.soundOption.GetSFXVolume() * 0.7f));
		}
	}

	public static void PlayLoopSound(string name)
	{
		if (!IsPlayable())
		{
			return;
		}
		if ((bool)uiSound)
		{
			Component[] componentsInChildren = uiSound.GetComponentsInChildren(typeof(AudioSource));
			Component[] array = componentsInChildren;
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				AudioSource audioSource = (AudioSource)array[i];
				if ((bool)audioSource.clip && audioSource.isPlaying && name.Contains(audioSource.clip.name))
				{
					return;
				}
			}
			UnityEngine.Object.Destroy(uiSound);
		}
		uiSound = null;
		uiSound = new GameObject();
		ms_this.StartCoroutine(ms_this.PlaySountAtChild(uiSound.transform, name, Camera.main.transform.position + Camera.main.transform.forward, "SFXSound", loop: true, cnOption.soundOption.GetSFXVolume() * 0.7f));
	}

	public static void StopUIModeSound()
	{
		if (uiSound != null)
		{
			UnityEngine.Object.Destroy(uiSound);
			uiSound = null;
		}
	}

	public static void PlayUISoundAtPoint(string sound, Vector3 p, string tag, bool loop, float volume)
	{
		if (IsPlayable())
		{
			ms_this.StartCoroutine(ms_this.PlayUISountAt(sound, p, tag, loop, volume));
		}
	}

	private IEnumerator PlaySountAt(string sound, Vector3 p, string tag, bool loop, float volume)
	{
		_ = 177;
		_003C_003Ec__CompilerGenerated34 obj = new _003C_003Ec__CompilerGenerated34(0);
		obj._003C35_003Avolume_003E = volume;
		obj._003C35_003Atag_003E = tag;
		obj._003C35_003Asound_003E = sound;
		obj._003C35_003Aloop_003E = loop;
		obj._003C35_003Ap_003E = p;
		return obj;
	}

	private IEnumerator PlayUISountAt(string sound, Vector3 p, string tag, bool loop, float volume)
	{
		_ = 178;
		_003C_003Ec__CompilerGenerated35 obj = new _003C_003Ec__CompilerGenerated35(0);
		obj._003C36_003Aloop_003E = loop;
		obj._003C36_003Ap_003E = p;
		obj._003C36_003Avolume_003E = volume;
		obj._003C36_003Atag_003E = tag;
		obj._003C36_003Asound_003E = sound;
		return obj;
	}

	public static void PlaySoundAtPoint(Transform parents, string sound, Vector3 p, string tag, bool loop, float volume)
	{
		if (IsPlayable())
		{
			ms_this.StartCoroutine(ms_this.PlaySountAtChild(parents, sound, p, tag, loop, volume));
		}
	}

	private IEnumerator PlaySountAtChild(Transform parents, string sound, Vector3 p, string tag, bool loop, float volume)
	{
		_ = 179;
		_003C_003Ec__CompilerGenerated36 obj = new _003C_003Ec__CompilerGenerated36(0);
		obj._003C37_003Asound_003E = sound;
		obj._003C37_003Aloop_003E = loop;
		obj._003C37_003Ap_003E = p;
		obj._003C37_003Aparents_003E = parents;
		obj._003C37_003Avolume_003E = volume;
		obj._003C37_003Atag_003E = tag;
		return obj;
	}

	public static void PlayUIsound(Transform tr, string sound, float volume)
	{
		if (((Component)tr).GetComponent<AudioSource>() == null)
		{
			PlayUISoundAtPoint(sound, tr.position, "SFXSound", loop: false, volume);
		}
		else if (IsPlayable())
		{
			ms_this.StartCoroutine(ms_this.PlayUISoundObject(tr, sound, volume));
		}
	}

	private IEnumerator PlaySoundObject(Transform tr, string sound, float volume)
	{
		_ = 180;
		_003C_003Ec__CompilerGenerated37 obj = new _003C_003Ec__CompilerGenerated37(0);
		obj._003C38_003Asound_003E = sound;
		obj._003C38_003Avolume_003E = volume;
		obj._003C38_003Atr_003E = tr;
		return obj;
	}

	private IEnumerator PlayUISoundObject(Transform tr, string sound, float volume)
	{
		_ = 181;
		_003C_003Ec__CompilerGenerated38 obj = new _003C_003Ec__CompilerGenerated38(0);
		obj._003C39_003Avolume_003E = volume;
		obj._003C39_003Atr_003E = tr;
		obj._003C39_003Asound_003E = sound;
		return obj;
	}
}

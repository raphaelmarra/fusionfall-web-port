using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MusicController : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated29 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated164
		{
			internal float _003C165_003AfModifier_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated165
		{
			internal int _003C166_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated166
		{
			internal AudioClip _003C167_003Abgm_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated167
		{
			internal AssetLoader.ResultHolder _003C168_003Arh_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated168
		{
			internal bool _003C169_003AbFadeOut_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated169
		{
			internal int _003C170_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated170
		{
			internal int _003C171_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated171
		{
			internal int _003C172_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated172
		{
			internal int _003C173_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated173
		{
			internal int _003C174_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated174
		{
			internal int _003C175_003Ai_003E;
		}

		internal float _003C30_003AfVolume_003E;

		internal AudioSource _003C30_003AaudioSource_003E;

		internal MusicController _003C30_003A_003C_003ETHIS_003E;

		internal string _003C30_003AsongName_003E;

		internal int _003C30_003Aindex_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated170 _003C30_003Ascope171_003E;

		internal _003C_003Ec__CompilerGenerated169 _003C30_003Ascope170_003E;

		internal _003C_003Ec__CompilerGenerated167 _003C30_003Ascope168_003E;

		internal _003C_003Ec__CompilerGenerated173 _003C30_003Ascope174_003E;

		internal _003C_003Ec__CompilerGenerated165 _003C30_003Ascope166_003E;

		internal _003C_003Ec__CompilerGenerated164 _003C30_003Ascope165_003E;

		internal _003C_003Ec__CompilerGenerated171 _003C30_003Ascope172_003E;

		internal _003C_003Ec__CompilerGenerated174 _003C30_003Ascope175_003E;

		internal _003C_003Ec__CompilerGenerated168 _003C30_003Ascope169_003E;

		internal _003C_003Ec__CompilerGenerated166 _003C30_003Ascope167_003E;

		internal _003C_003Ec__CompilerGenerated172 _003C30_003Ascope173_003E;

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

		public _003C_003Ec__CompilerGenerated29(int _0024PC, MusicController parent)
		{
			this._0024PC = _0024PC;
			_003C30_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C30_003AfVolume_003E = 1f;
					if (_003C30_003AaudioSource_003E == _003C30_003A_003C_003ETHIS_003E.musicAudio)
					{
						musicRunning = true;
						_003C30_003AfVolume_003E = cnOption.soundOption.GetMusicVolume();
					}
					if (_003C30_003AaudioSource_003E == _003C30_003A_003C_003ETHIS_003E.ambientAudio)
					{
						ambientRunning = true;
						_003C30_003AfVolume_003E = cnOption.soundOption.GetAmbientVolume();
					}
					if (_003C30_003AsongName_003E.Contains("none") || _003C30_003AsongName_003E == "none.ogg")
					{
						if ((bool)_003C30_003AaudioSource_003E.clip && _003C30_003AaudioSource_003E.isPlaying)
						{
							_ = 156;
							_003C30_003Ascope165_003E = new _003C_003Ec__CompilerGenerated164();
							_003C30_003Ascope165_003E._003C165_003AfModifier_003E = 1f;
							_ = 157;
							_003C30_003Ascope166_003E = new _003C_003Ec__CompilerGenerated165();
							_003C30_003Ascope166_003E._003C166_003Ai_003E = 0;
							goto IL_016b;
						}
						goto IL_080f;
					}
					_ = 158;
					_003C30_003Ascope167_003E = new _003C_003Ec__CompilerGenerated166();
					_003C30_003Ascope167_003E._003C167_003Abgm_003E = _003C30_003AaudioSource_003E.clip;
					if (AssetLoader.UseWWW())
					{
						_ = 159;
						_003C30_003Ascope168_003E = new _003C_003Ec__CompilerGenerated167();
						_003C30_003Ascope168_003E._003C168_003Arh_003E = new AssetLoader.ResultHolder();
						_0024current = AssetLoader.RequestLoad("bgm/" + _003C30_003AsongName_003E, typeof(AudioClip), _003C30_003Ascope168_003E._003C168_003Arh_003E);
						_0024PC = 2;
						break;
					}
					_003C30_003Ascope167_003E._003C167_003Abgm_003E = AssetLoader.Load("bgm/" + _003C30_003AsongName_003E, typeof(AudioClip)) as AudioClip;
					goto IL_027f;
				case 1:
					_003C30_003Ascope166_003E._003C166_003Ai_003E++;
					goto IL_016b;
				case 2:
					_003C30_003Ascope167_003E._003C167_003Abgm_003E = (AudioClip)_003C30_003Ascope168_003E._003C168_003Arh_003E.result;
					goto IL_027f;
				case 3:
					_ = 160;
					_003C30_003Ascope169_003E = new _003C_003Ec__CompilerGenerated168();
					_003C30_003Ascope169_003E._003C169_003AbFadeOut_003E = false;
					if ((bool)_003C30_003AaudioSource_003E && (bool)_003C30_003AaudioSource_003E.clip && _003C30_003AaudioSource_003E == _003C30_003A_003C_003ETHIS_003E.ambientAudio && _003C30_003AsongName_003E.Contains(_003C30_003AaudioSource_003E.clip.name))
					{
						goto IL_03e6;
					}
					_003C30_003Ascope169_003E._003C169_003AbFadeOut_003E = true;
					_ = 161;
					_003C30_003Ascope170_003E = new _003C_003Ec__CompilerGenerated169();
					_003C30_003Ascope170_003E._003C170_003Ai_003E = 0;
					goto IL_03c4;
				case 4:
					_003C30_003Ascope170_003E._003C170_003Ai_003E++;
					goto IL_03c4;
				case 5:
					_003C30_003Ascope175_003E._003C175_003Ai_003E++;
					goto IL_07ec;
				default:
					{
						return false;
					}
					IL_016b:
					if (_003C30_003Ascope166_003E._003C166_003Ai_003E < 10)
					{
						_003C30_003Ascope165_003E._003C165_003AfModifier_003E -= 0.1f;
						_003C30_003AaudioSource_003E.volume = _003C30_003AfVolume_003E * _003C30_003Ascope165_003E._003C165_003AfModifier_003E;
						_0024current = new WaitForSeconds(0.05f);
						_0024PC = 1;
						break;
					}
					_003C30_003AaudioSource_003E.Stop();
					_003C30_003AaudioSource_003E.clip = null;
					goto IL_080f;
					IL_07ec:
					if (_003C30_003Ascope175_003E._003C175_003Ai_003E < 10)
					{
						_003C30_003A_003C_003ETHIS_003E.currentVolumeModifier += 0.1f;
						_003C30_003AaudioSource_003E.volume = _003C30_003AfVolume_003E * _003C30_003A_003C_003ETHIS_003E.currentVolumeModifier;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 5;
						break;
					}
					goto IL_07fe;
					IL_080f:
					if (_003C30_003AaudioSource_003E == _003C30_003A_003C_003ETHIS_003E.musicAudio)
					{
						musicRunning = false;
						_003C30_003AfVolume_003E = cnOption.soundOption.GetMusicVolume();
					}
					if (_003C30_003AaudioSource_003E == _003C30_003A_003C_003ETHIS_003E.ambientAudio)
					{
						ambientRunning = false;
						_003C30_003AfVolume_003E = cnOption.soundOption.GetAmbientVolume();
					}
					_003C30_003AaudioSource_003E.volume = _003C30_003AfVolume_003E;
					_0024PC = -1;
					goto default;
					IL_07fe:
					_003C30_003AaudioSource_003E.volume = _003C30_003AfVolume_003E;
					goto IL_080f;
					IL_03c4:
					if (_003C30_003Ascope170_003E._003C170_003Ai_003E < 10)
					{
						_003C30_003A_003C_003ETHIS_003E.currentVolumeModifier -= 0.1f;
						_003C30_003AaudioSource_003E.volume = _003C30_003AfVolume_003E * _003C30_003A_003C_003ETHIS_003E.currentVolumeModifier;
						_0024current = new WaitForSeconds(0.05f);
						_0024PC = 4;
						break;
					}
					_003C30_003AaudioSource_003E.volume = 0f;
					goto IL_03e6;
					IL_03e6:
					_003C30_003AaudioSource_003E.Stop();
					_003C30_003AaudioSource_003E.clip = _003C30_003Ascope167_003E._003C167_003Abgm_003E;
					if ((bool)_003C30_003Ascope167_003E._003C167_003Abgm_003E)
					{
						_003C30_003AaudioSource_003E.Play();
					}
					if (_003C30_003AaudioSource_003E == _003C30_003A_003C_003ETHIS_003E.musicAudio && _003C30_003Ascope167_003E._003C167_003Abgm_003E != null)
					{
						_ = 162;
						_003C30_003Ascope171_003E = new _003C_003Ec__CompilerGenerated170();
						_003C30_003Ascope171_003E._003C171_003Ai_003E = 0;
						while (_003C30_003Ascope171_003E._003C171_003Ai_003E < _003C30_003A_003C_003ETHIS_003E.musicDataStorage.musicDatas.Length)
						{
							_003C30_003A_003C_003ETHIS_003E.musicPlayTimes[_003C30_003Ascope171_003E._003C171_003Ai_003E] = float.NegativeInfinity;
							_003C30_003Ascope171_003E._003C171_003Ai_003E++;
						}
						_003C30_003A_003C_003ETHIS_003E.musicPlayTimes[_003C30_003Aindex_003E] = Time.time + _003C30_003Ascope167_003E._003C167_003Abgm_003E.length;
						_ = 163;
						_003C30_003Ascope172_003E = new _003C_003Ec__CompilerGenerated171();
						_003C30_003Ascope172_003E._003C172_003Ai_003E = 0;
						while (_003C30_003Ascope172_003E._003C172_003Ai_003E < _003C30_003A_003C_003ETHIS_003E.musicDataStorage.musicDatas.Length)
						{
							if (_003C30_003A_003C_003ETHIS_003E.musicDataStorage.musicDatas[_003C30_003Ascope172_003E._003C172_003Ai_003E].fileName.Contains(_003C30_003AsongName_003E))
							{
								_003C30_003A_003C_003ETHIS_003E.musicPlayTimes[_003C30_003A_003C_003ETHIS_003E.musicDataStorage.ambientDatas[_003C30_003Ascope172_003E._003C172_003Ai_003E].index] = _003C30_003A_003C_003ETHIS_003E.musicPlayTimes[_003C30_003Aindex_003E];
							}
							_003C30_003Ascope172_003E._003C172_003Ai_003E++;
						}
					}
					if (_003C30_003AaudioSource_003E == _003C30_003A_003C_003ETHIS_003E.ambientAudio && _003C30_003Ascope167_003E._003C167_003Abgm_003E != null)
					{
						_ = 164;
						_003C30_003Ascope173_003E = new _003C_003Ec__CompilerGenerated172();
						_003C30_003Ascope173_003E._003C173_003Ai_003E = 0;
						while (_003C30_003Ascope173_003E._003C173_003Ai_003E < _003C30_003A_003C_003ETHIS_003E.musicDataStorage.ambientDatas.Length)
						{
							_003C30_003A_003C_003ETHIS_003E.ambientPlayTimes[_003C30_003Ascope173_003E._003C173_003Ai_003E] = float.NegativeInfinity;
							_003C30_003Ascope173_003E._003C173_003Ai_003E++;
						}
						_003C30_003A_003C_003ETHIS_003E.ambientPlayTimes[_003C30_003Aindex_003E] = Time.time + _003C30_003Ascope167_003E._003C167_003Abgm_003E.length;
						_ = 165;
						_003C30_003Ascope174_003E = new _003C_003Ec__CompilerGenerated173();
						_003C30_003Ascope174_003E._003C174_003Ai_003E = 0;
						while (_003C30_003Ascope174_003E._003C174_003Ai_003E < _003C30_003A_003C_003ETHIS_003E.musicDataStorage.ambientDatas.Length)
						{
							if (_003C30_003A_003C_003ETHIS_003E.musicDataStorage.ambientDatas[_003C30_003Ascope174_003E._003C174_003Ai_003E].fileName.Contains(_003C30_003AsongName_003E))
							{
								_003C30_003A_003C_003ETHIS_003E.ambientPlayTimes[_003C30_003A_003C_003ETHIS_003E.musicDataStorage.ambientDatas[_003C30_003Ascope174_003E._003C174_003Ai_003E].index] = _003C30_003A_003C_003ETHIS_003E.ambientPlayTimes[_003C30_003Aindex_003E];
							}
							_003C30_003Ascope174_003E._003C174_003Ai_003E++;
						}
					}
					if (_003C30_003Ascope169_003E._003C169_003AbFadeOut_003E)
					{
						_ = 166;
						_003C30_003Ascope175_003E = new _003C_003Ec__CompilerGenerated174();
						_003C30_003Ascope175_003E._003C175_003Ai_003E = 0;
						goto IL_07ec;
					}
					goto IL_07fe;
					IL_027f:
					if (_003C30_003Ascope167_003E._003C167_003Abgm_003E == null)
					{
						_0024current = 0;
						_0024PC = 3;
						break;
					}
					goto case 3;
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

	public static MusicController mc;

	private static bool musicRunning;

	private static bool ambientRunning;

	private float currentVolumeModifier = 1f;

	public MusicDataStorage musicDataStorage;

	private float[] musicPlayTimes;

	private float[] ambientPlayTimes;

	private static bool debugMode = true;

	private AudioSource ambientAudio;

	private AudioSource musicAudio;

	private string musicName = "none";

	private string ambientName = "none";

	private Rect FutureZoneRect;

	public MusicController()
	{
		ref Rect futureZoneRect = ref FutureZoneRect;
		futureZoneRect = new Rect(5632f, 512f, 2048f, 2048f);
		FutureZoneRect = FutureZoneRect;
	}

	private static void PrintDebugMessage(string message)
	{
		if (debugMode)
		{
			Debug.Log(message);
		}
	}

	public void SetMusicVolume(float v)
	{
		musicAudio.volume = v;
	}

	public float GetMusicVolume()
	{
		return musicAudio.volume;
	}

	public void SetAmbientVolume(float v)
	{
		ambientAudio.volume = v;
	}

	private void Awake()
	{
		if (mc != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			mc = this;
		}
		musicPlayTimes = new float[musicDataStorage.musicDatas.Length];
		ambientPlayTimes = new float[musicDataStorage.ambientDatas.Length];
		for (int i = 0; i < musicPlayTimes.Length; i++)
		{
			musicPlayTimes[i] = float.NegativeInfinity;
		}
		for (int j = 0; j < ambientPlayTimes.Length; j++)
		{
			ambientPlayTimes[j] = float.NegativeInfinity;
		}
		GameObject gameObject = new GameObject("MusicSource");
		gameObject.transform.parent = transform;
		musicAudio = gameObject.AddComponent(typeof(AudioSource)) as AudioSource;
		musicAudio.loop = false;
		Compat25.SetRolloffFactor(musicAudio, 0f);
		GameObject gameObject2 = new GameObject("AmbientSource");
		gameObject2.transform.parent = transform;
		ambientAudio = gameObject2.AddComponent(typeof(AudioSource)) as AudioSource;
		ambientAudio.loop = true;
		Compat25.SetRolloffFactor(ambientAudio, 0f);
	}

	public void ResetAmbientSound()
	{
		for (int i = 0; i < musicPlayTimes.Length; i++)
		{
			musicPlayTimes[i] = float.NegativeInfinity;
		}
		for (int j = 0; j < ambientPlayTimes.Length; j++)
		{
			ambientPlayTimes[j] = float.NegativeInfinity;
		}
		if ((bool)musicAudio.clip && musicAudio.isPlaying)
		{
			musicAudio.Stop();
		}
		if ((bool)ambientAudio.clip && ambientAudio.isPlaying)
		{
			ambientAudio.Stop();
		}
		musicAudio.clip = null;
		ambientAudio.clip = null;
		ambientName = "none";
		musicName = "none";
	}

	private bool IsPaidZone(Vector2 pt)
	{
		return !FutureZoneRect.Contains(pt) && (pt.x != 1f || pt.y != 1f);
	}

	public void LoadSoundByCoordinate(Vector2 point, bool bInstanceFlag)
	{
		if (!AssetLoader.bLoadMainMusic || (!AssetLoader.bLoadBGM && (point.x != 1f || point.y != 1f)))
		{
			return;
		}
		if (musicDataStorage != null)
		{
			string text = "";
			int num = -1;
			bool flag = false;
			if (cnOption.soundOption.bMusicVolume)
			{
				for (int i = 0; i < musicDataStorage.musicDatas.Length; i++)
				{
					if (musicDataStorage.musicDatas[i].Contains(point, bInstanceFlag) && musicPlayTimes[musicDataStorage.musicDatas[i].index] + (float)musicDataStorage.musicDatas[i].delay < Time.time)
					{
						num = musicDataStorage.musicDatas[i].index;
						text = musicDataStorage.musicDatas[i].fileName;
						flag = true;
						break;
					}
					if (musicDataStorage.musicDatas[i].Contains(point, bInstanceFlag))
					{
						text = "";
						flag = true;
						break;
					}
				}
				if (text.Length > 0 && (musicAudio.clip == null || !text.Contains(musicName) || !musicAudio.isPlaying) && !musicRunning)
				{
					musicName = text;
					musicPlayTimes[num] = Time.time;
					StartCoroutine(FadeInNewAudio(musicAudio, text, num));
				}
			}
			flag = false;
			if (!cnOption.soundOption.bAmbientVolume)
			{
				return;
			}
			text = "";
			for (int j = 0; j < musicDataStorage.ambientDatas.Length; j++)
			{
				if (musicDataStorage.ambientDatas[j].Contains(point, bInstanceFlag) && ambientPlayTimes[musicDataStorage.ambientDatas[j].index] + (float)musicDataStorage.ambientDatas[j].delay < Time.time)
				{
					num = musicDataStorage.ambientDatas[j].index;
					text = musicDataStorage.ambientDatas[j].fileName;
					flag = true;
					break;
				}
				if (musicDataStorage.ambientDatas[j].Contains(point, bInstanceFlag))
				{
					text = "";
					flag = true;
					break;
				}
			}
			if (text.Length > 0 && (ambientAudio.clip == null || !text.Contains(ambientName)))
			{
				if (text == musicName && text != "none.ogg")
				{
					Debug.Log("ambientName == musicName --> return. " + musicName);
					return;
				}
				ambientName = text;
				ambientPlayTimes[num] = Time.time;
				StartCoroutine(FadeInNewAudio(ambientAudio, text, num));
			}
		}
		else
		{
			musicDataStorage = (MusicDataStorage)AssetLoader.Load("MusicDataStorage.asset", typeof(MusicDataStorage));
		}
	}

	private IEnumerator FadeInNewAudio(AudioSource audioSource, string songName, int index)
	{
		_ = 155;
		_003C_003Ec__CompilerGenerated29 obj = new _003C_003Ec__CompilerGenerated29(0, this);
		obj._003C30_003AsongName_003E = songName;
		obj._003C30_003Aindex_003E = index;
		obj._003C30_003AaudioSource_003E = audioSource;
		return obj;
	}
}

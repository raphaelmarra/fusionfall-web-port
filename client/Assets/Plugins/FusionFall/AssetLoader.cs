using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;

public class AssetLoader : MonoBehaviour
{
	public enum Mode
	{
		Unused = -1,
		CharacterCreation,
		Tutorial,
		CharacterSelection,
		FreeZone,
		FreeZoneComplete,
		PaidZone,
		PaidZoneComplete,
		NumberOfModes
	}

	public enum eStep
	{
		Preload,
		Tutorial,
		Future,
		Past,
		Max
	}

	public class ResultHolder
	{
		public UnityEngine.Object result;
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated45
		{
			internal string _003C46_003AwwwName_003E;

			internal string _003C46_003AresourceName_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated46
		{
			internal AssetBundle _003C47_003Afile_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated47
		{
			internal UnityEngine.Object _003C48_003Aobj_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated48
		{
			internal AssetBundleRequest _003C49_003Arequest_003E;
		}

		internal string _003C5_003Apath_003E;

		internal ResultHolder _003C5_003Arh_003E;

		internal Type _003C5_003At_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated48 _003C5_003Ascope49_003E;

		internal _003C_003Ec__CompilerGenerated47 _003C5_003Ascope48_003E;

		internal _003C_003Ec__CompilerGenerated46 _003C5_003Ascope47_003E;

		internal _003C_003Ec__CompilerGenerated45 _003C5_003Ascope46_003E;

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

		public _003C_003Ec__CompilerGenerated4(int _0024PC)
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
					if (!Application.isPlaying)
					{
						throw new Exception("Must not use AssetLoader.Load during building process ");
					}
					if (_003C5_003Apath_003E.Contains("null"))
					{
						_003C5_003Arh_003E.result = null;
						_0024PC = -1;
						goto default;
					}
					if (!UseWWW())
					{
						_003C5_003Arh_003E.result = Load(_003C5_003Apath_003E, _003C5_003At_003E);
						_0024current = 0;
						_0024PC = 1;
						break;
					}
					_ = 18;
					_003C5_003Ascope46_003E = new _003C_003Ec__CompilerGenerated45();
					ResourceLocator.LocateWWWResource(_003C5_003Apath_003E, out _003C5_003Ascope46_003E._003C46_003AwwwName_003E, out _003C5_003Ascope46_003E._003C46_003AresourceName_003E);
					_ = 19;
					_003C5_003Ascope47_003E = new _003C_003Ec__CompilerGenerated46();
					_003C5_003Ascope47_003E._003C47_003Afile_003E = (AssetBundle)m_LoadWWWClasses[_003C5_003Ascope46_003E._003C46_003AwwwName_003E];
					if (_003C5_003Ascope47_003E._003C47_003Afile_003E != null)
					{
						_ = 20;
						_003C5_003Ascope48_003E = new _003C_003Ec__CompilerGenerated47();
						_003C5_003Ascope48_003E._003C48_003Aobj_003E = null;
						if (kThreadedLoading)
						{
							_ = 21;
							_003C5_003Ascope49_003E = new _003C_003Ec__CompilerGenerated48();
							_003C5_003Ascope49_003E._003C49_003Arequest_003E = _003C5_003Ascope47_003E._003C47_003Afile_003E.LoadAsynchronous(_003C5_003Ascope46_003E._003C46_003AresourceName_003E, _003C5_003At_003E, 0);
							goto case 2;
						}
						_003C5_003Ascope48_003E._003C48_003Aobj_003E = _003C5_003Ascope47_003E._003C47_003Afile_003E.Load(_003C5_003Ascope46_003E._003C46_003AresourceName_003E, _003C5_003At_003E);
						goto IL_01f4;
					}
					Logger.LogError("Failed to load " + _003C5_003Apath_003E + " - URL Asset bundle has not been loaded WAS: " + _003C5_003Ascope46_003E._003C46_003AwwwName_003E);
					goto case 1;
				case 2:
					if (!((AsynchronousOperation)_003C5_003Ascope49_003E._003C49_003Arequest_003E).isDone)
					{
						_0024current = 0;
						_0024PC = 2;
						break;
					}
					_003C5_003Ascope48_003E._003C48_003Aobj_003E = _003C5_003Ascope49_003E._003C49_003Arequest_003E.asset;
					goto IL_01f4;
				case 1:
					_0024PC = -1;
					goto default;
				default:
					{
						return false;
					}
					IL_01f4:
					if (_003C5_003Ascope48_003E._003C48_003Aobj_003E != null)
					{
						_003C5_003Arh_003E.result = _003C5_003Ascope48_003E._003C48_003Aobj_003E;
					}
					else
					{
						Logger.LogError("Failed to load " + _003C5_003Apath_003E + " - OBJECT WAS: " + _003C5_003Ascope46_003E._003C46_003AresourceName_003E + " in " + _003C5_003Ascope46_003E._003C46_003AwwwName_003E + " type " + _003C5_003At_003E.ToString());
					}
					goto case 1;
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
	private class _003C_003Ec__CompilerGenerated5 : IEnumerator, IDisposable, IEnumerator<object>
	{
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

		public _003C_003Ec__CompilerGenerated5(int _0024PC)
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
					_0024current = 0;
					_0024PC = 1;
					return true;
				case 1:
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
	private class _003C_003Ec__CompilerGenerated6 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated49
		{
			internal string _003C50_003AstrTemp_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated50
		{
			internal string _003C51_003Aurl_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated51
		{
			internal int _003C52_003Aattempt_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated52
		{
			internal float _003C53_003AfStartTime_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated53
		{
			internal WWWCached _003C54_003Awww_003E;
		}

		internal bool _003C7_003AbCheckProgress_003E;

		internal string _003C7_003Aname_003E;

		internal AssetLoader _003C7_003A_003C_003ETHIS_003E;

		internal int _003C7_003Aversion_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated49 _003C7_003Ascope50_003E;

		internal _003C_003Ec__CompilerGenerated52 _003C7_003Ascope53_003E;

		internal _003C_003Ec__CompilerGenerated53 _003C7_003Ascope54_003E;

		internal _003C_003Ec__CompilerGenerated51 _003C7_003Ascope52_003E;

		internal _003C_003Ec__CompilerGenerated50 _003C7_003Ascope51_003E;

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

		public _003C_003Ec__CompilerGenerated6(int _0024PC, AssetLoader parent)
		{
			this._0024PC = _0024PC;
			_003C7_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Expected Obj, but got Unknown
			try
			{
				switch (_0024PC)
				{
				case 0:
					if (_003C7_003AbCheckProgress_003E)
					{
						_003C7_003A_003C_003ETHIS_003E.strFilenameForLoadingScreen = _003C7_003Aname_003E;
						_ = 22;
						_003C7_003Ascope50_003E = new _003C_003Ec__CompilerGenerated49();
						_003C7_003Ascope50_003E._003C50_003AstrTemp_003E = _003C7_003A_003C_003ETHIS_003E.strFilenameForLoadingScreen;
						if (_003C7_003A_003C_003ETHIS_003E.dicDownloadFilename.TryGetValue(_003C7_003A_003C_003ETHIS_003E.strFilenameForLoadingScreen, out _003C7_003Ascope50_003E._003C50_003AstrTemp_003E))
						{
							_003C7_003A_003C_003ETHIS_003E.strFilenameForLoadingScreen = _003C7_003Ascope50_003E._003C50_003AstrTemp_003E;
						}
					}
					_ = 23;
					_003C7_003Ascope51_003E = new _003C_003Ec__CompilerGenerated50();
					_003C7_003Ascope51_003E._003C51_003Aurl_003E = GetFullUrl(_003C7_003Aname_003E);
					_ = 24;
					_003C7_003Ascope52_003E = new _003C_003Ec__CompilerGenerated51();
					_003C7_003Ascope52_003E._003C52_003Aattempt_003E = 0;
					goto IL_03a8;
				case 1:
					{
						if (!_003C7_003Ascope54_003E._003C54_003Awww_003E.isDone)
						{
							if (_003C7_003AbCheckProgress_003E)
							{
								bReadProgress = !_003C7_003Ascope54_003E._003C54_003Awww_003E.isDownloading;
								if (_003C7_003Ascope54_003E._003C54_003Awww_003E.isDownloading)
								{
									fReadProgress = _003C7_003Ascope54_003E._003C54_003Awww_003E.progress;
								}
								else
								{
									fReadProgress = Mathf.Max(fReadProgress, Mathf.Min(1f, Time.time - _003C7_003Ascope53_003E._003C53_003AfStartTime_003E));
								}
							}
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						m_LoadWWWClasses[_003C7_003Aname_003E] = _003C7_003Ascope54_003E._003C54_003Awww_003E.assetBundle;
						Logger.Log("m_LoadWWWClasses[name] = www.assetBundle " + _003C7_003Aname_003E);
						_003C7_003Ascope52_003E._003C52_003Aattempt_003E++;
						if (m_LoadWWWClasses[_003C7_003Aname_003E] == null)
						{
							Debug.Log("Try:" + _003C7_003Ascope52_003E._003C52_003Aattempt_003E + " " + _003C7_003Ascope51_003E._003C51_003Aurl_003E);
							if (_003C7_003Aname_003E.Contains(".ogg"))
							{
								_0024PC = -1;
								break;
							}
							if (_003C7_003Ascope52_003E._003C52_003Aattempt_003E > 20)
							{
								if (localized.local != eLocal.US && _003C7_003Ascope51_003E._003C51_003Aurl_003E.IndexOf(localized.attachFolderNameStr[(int)localized.local]) > 0)
								{
									goto IL_03bd;
								}
								if (_003C7_003Ascope54_003E._003C54_003Awww_003E.error != null)
								{
									_003C7_003A_003C_003ETHIS_003E.m_StreamingError = _003C7_003Ascope54_003E._003C54_003Awww_003E.error + ", please retry in a few minutes.";
								}
								else
								{
									_003C7_003A_003C_003ETHIS_003E.m_StreamingError = "All connections busy, please retry in a few minutes.";
								}
								_0024PC = -1;
								break;
							}
						}
						goto IL_03a8;
					}
					IL_03bd:
					if (m_LoadWWWClasses[_003C7_003Aname_003E] != null)
					{
						Logger.Log("loaded m_LoadWWWClasses[name] = www.assetBundle " + _003C7_003Aname_003E);
					}
					_0024PC = -1;
					break;
					IL_03a8:
					if (m_LoadWWWClasses[_003C7_003Aname_003E] == null)
					{
						_ = 25;
						_003C7_003Ascope53_003E = new _003C_003Ec__CompilerGenerated52();
						_003C7_003Ascope53_003E._003C53_003AfStartTime_003E = Time.time;
						fReadProgress = 0f;
						if (_003C7_003Ascope51_003E._003C51_003Aurl_003E.IndexOf("Map") >= 0 || _003C7_003Ascope51_003E._003C51_003Aurl_003E.IndexOf("DongResources") >= 0)
						{
							Debug.Log("LoadWWW " + _003C7_003Ascope51_003E._003C51_003Aurl_003E);
						}
						_ = 26;
						_003C7_003Ascope54_003E = new _003C_003Ec__CompilerGenerated53();
						_003C7_003Ascope54_003E._003C54_003Awww_003E = new WWWCached(_003C7_003Ascope51_003E._003C51_003Aurl_003E, _003C7_003Aversion_003E);
						_003C7_003Ascope54_003E._003C54_003Awww_003E.useLowPriorityDecompression = DongLoader.IsReadyForPlay();
						goto case 1;
					}
					goto IL_03bd;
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
	private class _003C_003Ec__CompilerGenerated7 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated54
		{
			internal int _003C55_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated55
		{
			internal CachingManifest.Data _003C56_003Amanifest_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated56
		{
			internal string _003C57_003AlocalName_003E;
		}

		internal CachingManifest.Data[] _003C8_003Amanifests_003E;

		internal AssetLoader _003C8_003A_003C_003ETHIS_003E;

		internal Mode _003C8_003Amode_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated56 _003C8_003Ascope57_003E;

		internal _003C_003Ec__CompilerGenerated55 _003C8_003Ascope56_003E;

		internal _003C_003Ec__CompilerGenerated54 _003C8_003Ascope55_003E;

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

		public _003C_003Ec__CompilerGenerated7(int _0024PC, AssetLoader parent)
		{
			this._0024PC = _0024PC;
			_003C8_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_ = 27;
					_003C8_003Ascope55_003E = new _003C_003Ec__CompilerGenerated54();
					_003C8_003Ascope55_003E._003C55_003Ai_003E = 0;
					goto IL_023a;
				case 1:
					Reporter.Instance().sendDownloadProgress((int)_003C8_003A_003C_003ETHIS_003E.GetCurrentStep(), GetProgress(_003C8_003A_003C_003ETHIS_003E.GetCurrentStep()), _003C8_003Ascope56_003E._003C56_003Amanifest_003E.fileName, 1f);
					goto IL_0227;
				case 2:
					_0024current = 0;
					_0024PC = 2;
					break;
				default:
					{
						return false;
					}
					IL_023a:
					if (_003C8_003Ascope55_003E._003C55_003Ai_003E < _003C8_003Amanifests_003E.Length)
					{
						_ = 28;
						_003C8_003Ascope56_003E = new _003C_003Ec__CompilerGenerated55();
						_003C8_003Ascope56_003E._003C56_003Amanifest_003E = _003C8_003Amanifests_003E[_003C8_003Ascope55_003E._003C55_003Ai_003E];
						if (localized.local != eLocal.US)
						{
							if (_003C8_003Ascope56_003E._003C56_003Amanifest_003E.fileName.IndexOf("Map_") >= 0 || _003C8_003Ascope56_003E._003C56_003Amanifest_003E.fileName.IndexOf("DongResources_") >= 0)
							{
								_ = 29;
								_003C8_003Ascope57_003E = new _003C_003Ec__CompilerGenerated56();
								_003C8_003Ascope57_003E._003C57_003AlocalName_003E = GetLocalMapWWWName(_003C8_003A_003C_003ETHIS_003E.name);
								if (_003C8_003Ascope57_003E._003C57_003AlocalName_003E == null)
								{
									goto IL_0185;
								}
							}
							else if (_003C8_003Ascope56_003E._003C56_003Amanifest_003E.fileName.IndexOf("Font_") < 0 || _003C8_003Ascope56_003E._003C56_003Amanifest_003E.fileName.IndexOf(localized.attachStr[(int)localized.local]) >= 0)
							{
								goto IL_0185;
							}
						}
						else if (_003C8_003Ascope56_003E._003C56_003Amanifest_003E.fileName.IndexOf("2kor") < 0 && _003C8_003Ascope56_003E._003C56_003Amanifest_003E.fileName.IndexOf("Font_") < 0)
						{
							goto IL_0185;
						}
						goto IL_0227;
					}
					if (_003C8_003A_003C_003ETHIS_003E.m_StreamingError != null)
					{
						goto case 2;
					}
					if (_003C8_003Amode_003E != Mode.Unused)
					{
						m_CurrentStreamCompleted[(int)_003C8_003Amode_003E] = true;
					}
					_0024PC = -1;
					goto default;
					IL_0227:
					_003C8_003Ascope55_003E._003C55_003Ai_003E++;
					goto IL_023a;
					IL_0185:
					Logger.Log("load manifest " + _003C8_003Ascope56_003E._003C56_003Amanifest_003E.fileName);
					_0024current = _003C8_003A_003C_003ETHIS_003E.StartCoroutine(_003C8_003A_003C_003ETHIS_003E.LoadWWW(_003C8_003Ascope56_003E._003C56_003Amanifest_003E.fileName, _003C8_003Ascope56_003E._003C56_003Amanifest_003E.version, bCheckProgress: true));
					_0024PC = 1;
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
	private class _003C_003Ec__CompilerGenerated8 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated57
		{
			internal string _003C58_003Aurl_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated58
		{
			internal CachingManifest.Data[] _003C59_003A_0024s_19_003E;

			internal int _003C59_003A_0024s_20_003E;

			internal int _003C59_003A_0024s_21_003E;

			internal CachingManifest.Data _003C59_003Aresource_003E;
		}

		internal int[] _003C9_003AallDongs_003E;

		internal string _003C9_003AloadNow_003E;

		internal AssetLoader _003C9_003A_003C_003ETHIS_003E;

		internal CachingManifest.Data[] _003C9_003Amanifests_003E;

		internal Mode _003C9_003Amode_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated58 _003C9_003Ascope59_003E;

		internal _003C_003Ec__CompilerGenerated57 _003C9_003Ascope58_003E;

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

		public _003C_003Ec__CompilerGenerated8(int _0024PC, AssetLoader parent)
		{
			this._0024PC = _0024PC;
			_003C9_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C9_003AloadNow_003E = DongLoader.GetBestWWWDownloadDong(_003C9_003AallDongs_003E);
					goto IL_0157;
				case 1:
					Reporter.Instance().sendDownloadProgress((int)_003C9_003A_003C_003ETHIS_003E.GetCurrentStep(), GetProgress(_003C9_003A_003C_003ETHIS_003E.GetCurrentStep()), _003C9_003Ascope58_003E._003C58_003Aurl_003E, 1f);
					_003C9_003Ascope58_003E._003C58_003Aurl_003E = _003C9_003AloadNow_003E + ".unity3d";
					_0024current = _003C9_003A_003C_003ETHIS_003E.StartCoroutine(_003C9_003A_003C_003ETHIS_003E.LoadWWW(_003C9_003Ascope58_003E._003C58_003Aurl_003E, _003C9_003A_003C_003ETHIS_003E.m_AssetBundleManifest.GetVersion(_003C9_003Ascope58_003E._003C58_003Aurl_003E), bCheckProgress: true));
					_0024PC = 2;
					break;
				case 2:
					_003C9_003AloadNow_003E = DongLoader.GetBestWWWDownloadDong(_003C9_003AallDongs_003E);
					goto IL_0157;
				case 3:
					_0024current = 0;
					_0024PC = 3;
					break;
				default:
					{
						return false;
					}
					IL_0157:
					if (_003C9_003AloadNow_003E != null)
					{
						_ = 30;
						_003C9_003Ascope58_003E = new _003C_003Ec__CompilerGenerated57();
						_003C9_003Ascope58_003E._003C58_003Aurl_003E = _003C9_003AloadNow_003E.Replace("Map", "DongResources") + ".resourceFile";
						_0024current = _003C9_003A_003C_003ETHIS_003E.StartCoroutine(_003C9_003A_003C_003ETHIS_003E.LoadWWW(_003C9_003Ascope58_003E._003C58_003Aurl_003E, _003C9_003A_003C_003ETHIS_003E.m_AssetBundleManifest.GetVersion(_003C9_003Ascope58_003E._003C58_003Aurl_003E), bCheckProgress: true));
						_0024PC = 1;
						break;
					}
					if (_003C9_003A_003C_003ETHIS_003E.m_StreamingError == null)
					{
						_ = 31;
						_003C9_003Ascope59_003E = new _003C_003Ec__CompilerGenerated58();
						_003C9_003Ascope59_003E._003C59_003A_0024s_19_003E = _003C9_003Amanifests_003E;
						_003C9_003Ascope59_003E._003C59_003A_0024s_21_003E = _003C9_003Ascope59_003E._003C59_003A_0024s_19_003E.Length;
						_003C9_003Ascope59_003E._003C59_003A_0024s_20_003E = 0;
						for (; _003C9_003Ascope59_003E._003C59_003A_0024s_20_003E < _003C9_003Ascope59_003E._003C59_003A_0024s_21_003E; _003C9_003Ascope59_003E._003C59_003A_0024s_20_003E++)
						{
							_003C9_003Ascope59_003E._003C59_003Aresource_003E = _003C9_003Ascope59_003E._003C59_003A_0024s_19_003E[_003C9_003Ascope59_003E._003C59_003A_0024s_20_003E];
							if (localized.local != eLocal.US)
							{
								if (_003C9_003Ascope59_003E._003C59_003Aresource_003E.fileName.IndexOf("Map_") >= 0 || _003C9_003Ascope59_003E._003C59_003Aresource_003E.fileName.IndexOf("DongResources_") >= 0)
								{
									continue;
								}
							}
							else if (_003C9_003Ascope59_003E._003C59_003Aresource_003E.fileName.IndexOf("2kor") >= 0)
							{
								continue;
							}
							if (!m_LoadWWWClasses.Contains(_003C9_003Ascope59_003E._003C59_003Aresource_003E.fileName))
							{
								_003C9_003A_003C_003ETHIS_003E.m_StreamingError = "Streaming failed: zone didn't complete download correctly " + _003C9_003Ascope59_003E._003C59_003Aresource_003E.fileName;
								Debug.LogError(_003C9_003A_003C_003ETHIS_003E.m_StreamingError);
							}
						}
					}
					if (_003C9_003A_003C_003ETHIS_003E.m_StreamingError != null)
					{
						goto case 3;
					}
					m_CurrentStreamCompleted[(int)_003C9_003Amode_003E] = true;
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
	private class _003C_003Ec__CompilerGenerated9 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal AssetLoader _003C10_003A_003C_003ETHIS_003E;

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

		public _003C_003Ec__CompilerGenerated9(int _0024PC, AssetLoader parent)
		{
			this._0024PC = _0024PC;
			_003C10_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					PreloadShaders();
					_003C10_003A_003C_003ETHIS_003E.cso = GameObject.Find("CharSelectionMode");
					goto case 1;
				case 1:
					if (!HasBaseUrl)
					{
						_0024current = new WaitForSeconds(0.01f);
						_0024PC = 1;
						break;
					}
					if (!UseWWW())
					{
						ActorShadowCaster.PreloadAssets();
						bLoadMainMusic = true;
						bLoadBGM = true;
						bPastBGMLoad = true;
						_0024PC = -1;
						goto default;
					}
					_0024current = _003C10_003A_003C_003ETHIS_003E.StartCoroutine(_003C10_003A_003C_003ETHIS_003E.DownloadGroup(_003C10_003A_003C_003ETHIS_003E.m_AssetBundleManifest.m_CharacterCreation, Mode.CharacterCreation));
					_0024PC = 2;
					break;
				case 2:
					bLoadMainMusic = true;
					_0024current = 0;
					_0024PC = 3;
					break;
				case 3:
					_0024current = _003C10_003A_003C_003ETHIS_003E.StartCoroutine(_003C10_003A_003C_003ETHIS_003E.DownloadGroup(_003C10_003A_003C_003ETHIS_003E.m_AssetBundleManifest.m_CharacterSelection, Mode.CharacterSelection));
					_0024PC = 4;
					break;
				case 4:
					_0024current = 0;
					_0024PC = 5;
					break;
				case 5:
					ActorShadowCaster.PreloadAssets();
					_0024current = 0;
					_0024PC = 6;
					break;
				case 6:
					Application.PreloadAndGarbageCollect();
					_0024current = 0;
					_0024PC = 7;
					break;
				case 7:
					m_CurrentStreamCompleted[2] = true;
					_0024current = _003C10_003A_003C_003ETHIS_003E.StartCoroutine(_003C10_003A_003C_003ETHIS_003E.DownloadGroup(_003C10_003A_003C_003ETHIS_003E.m_AssetBundleManifest.m_Tutorial, Mode.Tutorial));
					_0024PC = 8;
					break;
				case 8:
					_0024current = 0;
					_0024PC = 9;
					break;
				case 9:
					ActorShadowCaster.PreloadAssets();
					_0024current = 0;
					_0024PC = 10;
					break;
				case 10:
					Application.PreloadAndGarbageCollect();
					_0024current = 0;
					_0024PC = 11;
					break;
				case 11:
					_0024current = 0;
					_0024PC = 12;
					break;
				case 12:
				case 13:
					if (!ms_LoadFreezone)
					{
						_0024current = 0;
						_0024PC = 13;
					}
					else
					{
						_0024current = _003C10_003A_003C_003ETHIS_003E.StartCoroutine(_003C10_003A_003C_003ETHIS_003E.DownloadGroup(_003C10_003A_003C_003ETHIS_003E.m_AssetBundleManifest.m_FreeZone, Mode.FreeZone));
						_0024PC = 14;
					}
					break;
				case 14:
					bLoadBGM = true;
					_0024current = 0;
					_0024PC = 15;
					break;
				case 15:
					_0024current = _003C10_003A_003C_003ETHIS_003E.StartCoroutine(_003C10_003A_003C_003ETHIS_003E.DownloadDongs(_003C10_003A_003C_003ETHIS_003E.m_AssetBundleManifest.m_FreeZoneCoordinates, _003C10_003A_003C_003ETHIS_003E.m_AssetBundleManifest.m_FreeZoneComplete, Mode.FreeZoneComplete));
					_0024PC = 16;
					break;
				case 16:
				case 17:
					if (!ms_LoadPayzone)
					{
						_0024current = 0;
						_0024PC = 17;
					}
					else
					{
						_0024current = _003C10_003A_003C_003ETHIS_003E.StartCoroutine(_003C10_003A_003C_003ETHIS_003E.DownloadGroup(_003C10_003A_003C_003ETHIS_003E.m_AssetBundleManifest.m_PaidZone, Mode.PaidZone));
						_0024PC = 18;
					}
					break;
				case 18:
					bPastBGMLoad = true;
					_0024current = _003C10_003A_003C_003ETHIS_003E.StartCoroutine(_003C10_003A_003C_003ETHIS_003E.DownloadDongs(_003C10_003A_003C_003ETHIS_003E.m_AssetBundleManifest.m_PaidZoneCoordinates, _003C10_003A_003C_003ETHIS_003E.m_AssetBundleManifest.m_PaidZoneComplete, Mode.PaidZoneComplete));
					_0024PC = 19;
					break;
				case 19:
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
	private class _003C_003Ec__CompilerGenerated10 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated59
		{
			internal string _003C60_003AtheUrl_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated60
		{
			internal WWW _003C61_003Awww_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated61
		{
			internal int _003C62_003AiCount_003E;
		}

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated60 _003C11_003Ascope61_003E;

		internal _003C_003Ec__CompilerGenerated59 _003C11_003Ascope60_003E;

		internal _003C_003Ec__CompilerGenerated61 _003C11_003Ascope62_003E;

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

		public _003C_003Ec__CompilerGenerated10(int _0024PC)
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
					if (HasBaseUrl)
					{
						_0024PC = -1;
					}
					else
					{
						_ = 32;
						_003C11_003Ascope60_003E = new _003C_003Ec__CompilerGenerated59();
						if (Application.platform == RuntimePlatform.WindowsWebPlayer || Application.platform == RuntimePlatform.OSXWebPlayer)
						{
							_003C11_003Ascope60_003E._003C60_003AtheUrl_003E = "assetInfo.php";
							Logger.Log("Requesting to " + _003C11_003Ascope60_003E._003C60_003AtheUrl_003E + "");
							_ = 33;
							_003C11_003Ascope61_003E = new _003C_003Ec__CompilerGenerated60();
							_003C11_003Ascope61_003E._003C61_003Awww_003E = new WWW(_003C11_003Ascope60_003E._003C60_003AtheUrl_003E);
							_0024current = _003C11_003Ascope61_003E._003C61_003Awww_003E;
							_0024PC = 1;
							break;
						}
						hasBaseUrl_ = true;
						_0024PC = -1;
					}
					goto default;
				case 1:
					_ = 34;
					_003C11_003Ascope62_003E = new _003C_003Ec__CompilerGenerated61();
					_003C11_003Ascope62_003E._003C62_003AiCount_003E = 0;
					goto case 2;
				case 2:
					if (_003C11_003Ascope61_003E._003C61_003Awww_003E.error != null)
					{
						_003C11_003Ascope62_003E._003C62_003AiCount_003E++;
						_003C11_003Ascope61_003E._003C61_003Awww_003E = new WWW(_003C11_003Ascope60_003E._003C60_003AtheUrl_003E);
						if (_003C11_003Ascope62_003E._003C62_003AiCount_003E <= 5)
						{
							_0024current = new WaitForSeconds(0.5f);
							_0024PC = 2;
							break;
						}
						hasBaseUrl_ = true;
						_0024PC = -1;
					}
					else if (_003C11_003Ascope61_003E._003C61_003Awww_003E.text.Length == 0 || _003C11_003Ascope61_003E._003C61_003Awww_003E.error != null)
					{
						Debug.LogError("*** assetInfo.txt has a zero length.  Using default (relative) pathing.");
						hasBaseUrl_ = true;
						baseUrl_ = Application.dataPath + "/";
						_0024PC = -1;
					}
					else
					{
						baseUrl_ = _003C11_003Ascope61_003E._003C61_003Awww_003E.text;
						hasBaseUrl_ = true;
						Logger.Log("Resources base url is: '" + baseUrl_ + "'.");
						_0024PC = -1;
					}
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

	public const bool kForceWWWTest = false;

	public static bool kThreadedLoading = UseWWW();

	public static bool kDisplayProgress = true;

	public static bool bLoadMainMusic = false;

	public static bool bLoadBGM = false;

	public static bool bPastBGMLoad = false;

	public static bool bFullScreen = true;

	public static Hashtable m_LoadWWWClasses = new Hashtable();

	private string m_StreamingError;

	public static AssetLoader m_Singleton;

	public static bool ms_LoadPayzone = false;

	public static bool ms_LoadFreezone = true;

	public static int m_DebugLevel = 0;

	public CachingManifest m_AssetBundleManifest;

	public static bool[] m_CurrentStreamCompleted = new bool[7];

	private static string baseUrl_ = "";

	private static bool hasBaseUrl_ = false;

	private static float fReadProgress = 0f;

	private static bool bReadProgress = false;

	private string strFilenameForLoadingScreen = "";

	private string strStepnameForLoadingScreen = "";

	private string strGameTips = "";

	public static bool bSetLocalState = false;

	public bool bMusic = true;

	public static bool bLoadingFromGameframe = false;

	private GameObject cso;

	public Texture LoadTexture;

	public Texture BackTexture;

	public Dictionary<string, string> dicDownloadFilename = new Dictionary<string, string>(5);

	private static Shader[] ms_PreloadedShaders;

	public GUISkin pMenuSkin;

	private GUIStyle MenuFrame;

	private GUIStyle MenuBar;

	private GUIStyle MenuGameTips;

	private GUIStyle MenuSLabel;

	private GUIStyle MenuSBar;

	private GUIStyle MenuSBox;

	public static string BaseUrl => baseUrl_;

	public static bool HasBaseUrl => hasBaseUrl_;

	private static float CalculateProgress(CachingManifest.Data[] manifests)
	{
		float num = 0f;
		for (int i = 0; i < manifests.Length; i++)
		{
			string fileName = manifests[i].fileName;
			if (m_LoadWWWClasses[fileName] != null)
			{
				num++;
			}
		}
		num += fReadProgress;
		if (manifests.Length != 0)
		{
			return num / (float)manifests.Length;
		}
		return 0f;
	}

	public static float GetProgressFor(Mode mode)
	{
		if (!UseWWW())
		{
			return 1f;
		}
		if (m_CurrentStreamCompleted[(int)mode])
		{
			return 1f;
		}
		switch (mode)
		{
		case Mode.CharacterCreation:
			return CalculateProgress(m_Singleton.m_AssetBundleManifest.m_CharacterCreation);
		case Mode.Tutorial:
			return CalculateProgress(m_Singleton.m_AssetBundleManifest.m_Tutorial);
		case Mode.CharacterSelection:
			return CalculateProgress(m_Singleton.m_AssetBundleManifest.m_CharacterSelection);
		case Mode.FreeZone:
			return CalculateProgress(m_Singleton.m_AssetBundleManifest.m_FreeZone);
		case Mode.FreeZoneComplete:
			return CalculateProgress(m_Singleton.m_AssetBundleManifest.m_FreeZoneComplete);
		case Mode.PaidZone:
			return CalculateProgress(m_Singleton.m_AssetBundleManifest.m_PaidZone);
		case Mode.PaidZoneComplete:
			return CalculateProgress(m_Singleton.m_AssetBundleManifest.m_PaidZoneComplete);
		default:
			Debug.LogError("Unknown is ready mode");
			return 0f;
		}
	}

	public static float GetProgress(eStep step)
	{
		if (!UseWWW())
		{
			return 1f;
		}
		switch (step)
		{
		case eStep.Preload:
		{
			float num4 = 0f;
			int num5 = 0;
			num5 += m_Singleton.m_AssetBundleManifest.m_CharacterCreation.Length;
			for (int num6 = 0; num6 < m_Singleton.m_AssetBundleManifest.m_CharacterCreation.Length; num6++)
			{
				string fileName8 = m_Singleton.m_AssetBundleManifest.m_CharacterCreation[num6].fileName;
				if (m_LoadWWWClasses[fileName8] != null)
				{
					num4++;
				}
			}
			num5 += m_Singleton.m_AssetBundleManifest.m_CharacterSelection.Length;
			for (int num7 = 0; num7 < m_Singleton.m_AssetBundleManifest.m_CharacterSelection.Length; num7++)
			{
				string fileName9 = m_Singleton.m_AssetBundleManifest.m_CharacterSelection[num7].fileName;
				if (m_LoadWWWClasses[fileName9] != null)
				{
					num4++;
				}
			}
			num4 += fReadProgress;
			if (num5 != 0)
			{
				return num4 / (float)num5;
			}
			return 0f;
		}
		case eStep.Tutorial:
		{
			float num15 = 0f;
			int num16 = 0;
			num16 += m_Singleton.m_AssetBundleManifest.m_CharacterCreation.Length;
			for (int num17 = 0; num17 < m_Singleton.m_AssetBundleManifest.m_CharacterCreation.Length; num17++)
			{
				string fileName15 = m_Singleton.m_AssetBundleManifest.m_CharacterCreation[num17].fileName;
				if (m_LoadWWWClasses[fileName15] != null)
				{
					num15++;
				}
			}
			num16 += m_Singleton.m_AssetBundleManifest.m_CharacterSelection.Length;
			for (int num18 = 0; num18 < m_Singleton.m_AssetBundleManifest.m_CharacterSelection.Length; num18++)
			{
				string fileName16 = m_Singleton.m_AssetBundleManifest.m_CharacterSelection[num18].fileName;
				if (m_LoadWWWClasses[fileName16] != null)
				{
					num15++;
				}
			}
			num16 += m_Singleton.m_AssetBundleManifest.m_Tutorial.Length;
			for (int num19 = 0; num19 < m_Singleton.m_AssetBundleManifest.m_Tutorial.Length; num19++)
			{
				string fileName17 = m_Singleton.m_AssetBundleManifest.m_Tutorial[num19].fileName;
				if (m_LoadWWWClasses[fileName17] != null)
				{
					num15++;
				}
			}
			num15 += fReadProgress;
			if (num16 != 0)
			{
				return num15 / (float)num16;
			}
			return 0f;
		}
		case eStep.Future:
		{
			float num8 = 0f;
			int num9 = 0;
			num9 += m_Singleton.m_AssetBundleManifest.m_CharacterCreation.Length;
			for (int num10 = 0; num10 < m_Singleton.m_AssetBundleManifest.m_CharacterCreation.Length; num10++)
			{
				string fileName10 = m_Singleton.m_AssetBundleManifest.m_CharacterCreation[num10].fileName;
				if (m_LoadWWWClasses[fileName10] != null)
				{
					num8++;
				}
			}
			num9 += m_Singleton.m_AssetBundleManifest.m_CharacterSelection.Length;
			for (int num11 = 0; num11 < m_Singleton.m_AssetBundleManifest.m_CharacterSelection.Length; num11++)
			{
				string fileName11 = m_Singleton.m_AssetBundleManifest.m_CharacterSelection[num11].fileName;
				if (m_LoadWWWClasses[fileName11] != null)
				{
					num8++;
				}
			}
			num9 += m_Singleton.m_AssetBundleManifest.m_Tutorial.Length;
			for (int num12 = 0; num12 < m_Singleton.m_AssetBundleManifest.m_Tutorial.Length; num12++)
			{
				string fileName12 = m_Singleton.m_AssetBundleManifest.m_Tutorial[num12].fileName;
				if (m_LoadWWWClasses[fileName12] != null)
				{
					num8++;
				}
			}
			num9 += m_Singleton.m_AssetBundleManifest.m_FreeZone.Length;
			for (int num13 = 0; num13 < m_Singleton.m_AssetBundleManifest.m_FreeZone.Length; num13++)
			{
				string fileName13 = m_Singleton.m_AssetBundleManifest.m_FreeZone[num13].fileName;
				if (m_LoadWWWClasses[fileName13] != null)
				{
					num8++;
				}
			}
			num9 += m_Singleton.m_AssetBundleManifest.m_FreeZoneComplete.Length;
			for (int num14 = 0; num14 < m_Singleton.m_AssetBundleManifest.m_FreeZoneComplete.Length; num14++)
			{
				string fileName14 = m_Singleton.m_AssetBundleManifest.m_FreeZoneComplete[num14].fileName;
				if (m_LoadWWWClasses[fileName14] != null)
				{
					num8++;
				}
			}
			num8 += fReadProgress;
			if (num9 != 0)
			{
				return num8 / (float)num9;
			}
			return 0f;
		}
		case eStep.Past:
		{
			float num = 0f;
			int num2 = 0;
			num2 += m_Singleton.m_AssetBundleManifest.m_CharacterCreation.Length;
			for (int i = 0; i < m_Singleton.m_AssetBundleManifest.m_CharacterCreation.Length; i++)
			{
				string fileName = m_Singleton.m_AssetBundleManifest.m_CharacterCreation[i].fileName;
				if (m_LoadWWWClasses[fileName] != null)
				{
					num++;
				}
			}
			num2 += m_Singleton.m_AssetBundleManifest.m_CharacterSelection.Length;
			for (int j = 0; j < m_Singleton.m_AssetBundleManifest.m_CharacterSelection.Length; j++)
			{
				string fileName2 = m_Singleton.m_AssetBundleManifest.m_CharacterSelection[j].fileName;
				if (m_LoadWWWClasses[fileName2] != null)
				{
					num++;
				}
			}
			num2 += m_Singleton.m_AssetBundleManifest.m_Tutorial.Length;
			for (int k = 0; k < m_Singleton.m_AssetBundleManifest.m_Tutorial.Length; k++)
			{
				string fileName3 = m_Singleton.m_AssetBundleManifest.m_Tutorial[k].fileName;
				if (m_LoadWWWClasses[fileName3] != null)
				{
					num++;
				}
			}
			num2 += m_Singleton.m_AssetBundleManifest.m_FreeZone.Length;
			for (int l = 0; l < m_Singleton.m_AssetBundleManifest.m_FreeZone.Length; l++)
			{
				string fileName4 = m_Singleton.m_AssetBundleManifest.m_FreeZone[l].fileName;
				if (m_LoadWWWClasses[fileName4] != null)
				{
					num++;
				}
			}
			num2 += m_Singleton.m_AssetBundleManifest.m_FreeZoneComplete.Length;
			for (int m = 0; m < m_Singleton.m_AssetBundleManifest.m_FreeZoneComplete.Length; m++)
			{
				string fileName5 = m_Singleton.m_AssetBundleManifest.m_FreeZoneComplete[m].fileName;
				if (m_LoadWWWClasses[fileName5] != null)
				{
					num++;
				}
			}
			num2 += m_Singleton.m_AssetBundleManifest.m_PaidZone.Length;
			for (int n = 0; n < m_Singleton.m_AssetBundleManifest.m_PaidZone.Length; n++)
			{
				string fileName6 = m_Singleton.m_AssetBundleManifest.m_PaidZone[n].fileName;
				if (m_LoadWWWClasses[fileName6] != null)
				{
					num++;
				}
			}
			num2 += m_Singleton.m_AssetBundleManifest.m_PaidZoneComplete.Length;
			for (int num3 = 0; num3 < m_Singleton.m_AssetBundleManifest.m_PaidZoneComplete.Length; num3++)
			{
				string fileName7 = m_Singleton.m_AssetBundleManifest.m_PaidZoneComplete[num3].fileName;
				if (m_LoadWWWClasses[fileName7] != null)
				{
					num++;
				}
			}
			num += fReadProgress;
			if (num2 != 0)
			{
				return num / (float)num2;
			}
			return 0f;
		}
		default:
			return 0f;
		}
	}

	public static bool IsFullLoaded()
	{
		return true;
	}

	public static bool IsWWWLoaded(string url)
	{
		bool flag = m_LoadWWWClasses.Contains(url);
		if (flag)
		{
			Logger.Log("IsWWWLoaded null " + url);
		}
		return flag;
	}

	public static bool IsReadyFor(Mode mode)
	{
		if (!UseWWW())
		{
			return true;
		}
		return m_CurrentStreamCompleted[(int)mode];
	}

	public static Coroutine RequestLoadWWW(string path, int version)
	{
		return m_Singleton.StartCoroutine(m_Singleton.LoadWWW(path, version, bCheckProgress: false));
	}

	public static Coroutine RequestLoad(string path, Type t, ResultHolder rh)
	{
		return m_Singleton.StartCoroutine(m_Singleton.RequestedLoadHandler(path, t, rh));
	}

	public static UnityEngine.Object RequestImmediateLoad(string path, Type t)
	{
		if (!Application.isPlaying)
		{
			throw new Exception("Must not use AssetLoader.Load during building process ");
		}
		if (path.Contains("null"))
		{
			return null;
		}
		if (!UseWWW())
		{
			return Load(path, t);
		}
		ResourceLocator.LocateWWWResource(path, out var wwwName, out var resourceName);
		AssetBundle assetBundle = (AssetBundle)m_LoadWWWClasses[wwwName];
		if (assetBundle != null)
		{
			UnityEngine.Object obj = null;
			if (kThreadedLoading)
			{
				AssetBundleRequest assetBundleRequest = assetBundle.LoadAsynchronous(resourceName, t, 0);
				if (((AsynchronousOperation)assetBundleRequest).isDone)
				{
					return assetBundleRequest.asset;
				}
				Logger.LogError("Thread Failed to load " + path + " - OBJECT WAS: " + resourceName + " in " + wwwName);
				return null;
			}
			obj = assetBundle.Load(resourceName, t);
			if (obj != null)
			{
				return obj;
			}
			Logger.LogError("Obj Failed to load " + path + " - OBJECT WAS: " + resourceName + " in " + wwwName);
			return null;
		}
		Logger.LogError("AssetBundel Failed to load " + path + " - URL Asset bundle has not been loaded WAS: " + wwwName);
		return null;
	}

	public static UnityEngine.Object LoadIfAvailable(string path, Type type)
	{
		if (Application.isEditor)
		{
			if (File.Exists(path))
			{
				return Load(path, type);
			}
			Logger.LogWarning("Could not find asset at path " + path);
			return null;
		}
		ResourceLocator.LocateWWWResource(path, out var wwwName, out var _);
		if (wwwName != "invalid.resourceFile")
		{
			return Load(path, type);
		}
		Logger.LogWarning("Could not find " + path + " in any asset bundle");
		return null;
	}

	public static UnityEngine.Object Load(string path, Type type)
	{
		if (!Application.isPlaying)
		{
			throw new Exception("Must not use AssetLoader.Load during building process ");
		}
		if (path.Contains("null"))
		{
			return null;
		}
		if (UseWWW())
		{
			ResourceLocator.LocateWWWResource(path, out var wwwName, out var resourceName);
			AssetBundle assetBundle = (AssetBundle)m_LoadWWWClasses[wwwName];
			if (assetBundle != null)
			{
				UnityEngine.Object obj = assetBundle.Load(resourceName, type);
				if (obj != null)
				{
					return obj;
				}
				Logger.LogError("Failed to load " + path + " - OBJECT WAS: " + resourceName + " in " + wwwName);
			}
			else
			{
				Logger.LogError("Failed to load " + path + " - AssetBundle could not be loaded : " + wwwName);
			}
		}
		else
		{
			UnityEngine.Object obj2 = UnityEditor.AssetDatabase.LoadAssetAtPath("Assets/cnGUISkin/" + path, type);
			if (obj2 != null)
			{
				return obj2;
			}
			UnityEngine.Object obj3 = UnityEditor.AssetDatabase.LoadAssetAtPath("Assets/_ExternalAssets/" + path, type);
			if (obj3 != null)
			{
				return obj3;
			}
			UnityEngine.Object obj4 = UnityEditor.AssetDatabase.LoadAssetAtPath("Assets/_BuildProducts/" + path, type);
			if (obj4 != null)
			{
				return obj4;
			}
			UnityEngine.Object obj5 = UnityEditor.AssetDatabase.LoadAssetAtPath("Assets/_BuildProducts/Player/" + path, type);
			if (obj5 != null)
			{
				return obj5;
			}
			if (path.IndexOf("FreezoneSharedAssets") == 0 || path.IndexOf("TutorialAssets") == 0 || path.IndexOf("CharacterCreationAssets") == 0 || path.IndexOf("CharacterSelectionAssets") == 0)
			{
				UnityEngine.Object obj6 = UnityEditor.AssetDatabase.LoadAssetAtPath("Assets/" + path, type);
				if (obj6 != null)
				{
					return obj6;
				}
			}
			if (path.IndexOf("FreezoneSharedAssets") == 0)
			{
				UnityEngine.Object obj7 = UnityEditor.AssetDatabase.LoadAssetAtPath("Assets/" + path, type);
				if (obj7 != null)
				{
					return obj7;
				}
			}
			Logger.LogError("Failed to load " + path);
		}
		return null;
	}

	public static AssetBundleRequest RequestPreload(string path, Type t)
	{
		if (UseWWW())
		{
			ResourceLocator.LocateWWWResource(path, out var wwwName, out var resourceName);
			AssetBundle assetBundle = (AssetBundle)m_LoadWWWClasses[wwwName];
			if (assetBundle != null && kThreadedLoading)
			{
				return assetBundle.LoadAsynchronous(resourceName, t, -1);
			}
		}
		return null;
	}

	private IEnumerator RequestedLoadHandler(string path, Type t, ResultHolder rh)
	{
		_ = 11;
		_003C_003Ec__CompilerGenerated4 obj = new _003C_003Ec__CompilerGenerated4(0);
		obj._003C5_003At_003E = t;
		obj._003C5_003Arh_003E = rh;
		obj._003C5_003Apath_003E = path;
		return obj;
	}

	public static bool UseWWW()
	{
		if (Application.isEditor)
		{
			return false;
		}
		return true;
	}

	public static string GetFullUrl(string url)
	{
		if (Application.isEditor)
		{
			string text = "http://fusionfall.turner.com/unity/unstable/";
			return text + url;
		}
		if (Application.platform == RuntimePlatform.OSXPlayer)
		{
			string text2 = "file:///Users/build/Autobuild-FusionFall-WIP/Assets/_BuildProducts/Player/";
			return text2 + url;
		}
		return BaseUrl + url;
	}

	private static void PreloadShaders()
	{
		ms_PreloadedShaders = new Shader[40];
		ms_PreloadedShaders[0] = Shader.Find("Hidden/TerrainEngine/Splatmap/Lightmap-BaseMap");
		ms_PreloadedShaders[1] = Shader.Find("Hidden/TerrainEngine/Splatmap/Lightmap-FirstPass");
		ms_PreloadedShaders[2] = Shader.Find("Hidden/TerrainEngine/Splatmap/Lightmap-AddPass");
		ms_PreloadedShaders[3] = Shader.Find("Hidden/TerrainEngine/Splatmap/Lightmap-BlendPass");
		ms_PreloadedShaders[5] = Shader.Find("Hidden/TerrainEngine/Details/BillboardWavingDoublePass");
		ms_PreloadedShaders[6] = Shader.Find("Hidden/TerrainEngine/Details/Vertexlit");
		ms_PreloadedShaders[7] = Shader.Find("Hidden/TerrainEngine/Details/WavingDoublePass");
		ms_PreloadedShaders[8] = Shader.Find("Hidden/TerrainEngine/Details/BillboardWavingDoublePass");
		ms_PreloadedShaders[9] = Shader.Find("Hidden/TerrainEngine/Details/Vertexlit");
		ms_PreloadedShaders[10] = Shader.Find("Hidden/TerrainEngine/Details/WavingDoublePass");
		ms_PreloadedShaders[11] = Shader.Find("Skin_DirLight_AmbLight");
		ms_PreloadedShaders[12] = Shader.Find("Skin_DirLight_AmbLight_blendOneOne");
		ms_PreloadedShaders[13] = Shader.Find("Skin_DirLight_AmbLight_blendSrcalphaInvsrcalpha");
		ms_PreloadedShaders[14] = Shader.Find("Skin_DirLight_AmbLight_blendSrcalphaInvsrcalphaTest");
		ms_PreloadedShaders[15] = Shader.Find("Skin_DirLight_AmbLight_cullOff");
		ms_PreloadedShaders[16] = Shader.Find("Skin_DirLight_AmbLight_blendSrcalphaInvsrcalpha_cullOff");
		ms_PreloadedShaders[17] = Shader.Find("Skin_DirLight_AmbLight_blendSrcalphaInvsrcalpha_zwriteOff");
		ms_PreloadedShaders[18] = Shader.Find("Skin_DirLight_AmbLight_blendSrcalphaInvsrcalphaTest_cullOff");
		ms_PreloadedShaders[19] = Shader.Find("ToonShading");
		ms_PreloadedShaders[20] = Shader.Find("ToonShading_blendOneOne");
		ms_PreloadedShaders[21] = Shader.Find("ToonShading_blendSrcalphaInvsrcalpha");
		ms_PreloadedShaders[22] = Shader.Find("ToonShading_blendSrcalphaInvsrcalphaTest");
		ms_PreloadedShaders[23] = Shader.Find("shadow");
		ms_PreloadedShaders[24] = Shader.Find("SkinnedToonShading");
		ms_PreloadedShaders[25] = Shader.Find("SkinnedToonShading_blendOneOne");
		ms_PreloadedShaders[26] = Shader.Find("SkinnedToonShading_blendSrcalphaInvsrcalpha");
		ms_PreloadedShaders[27] = Shader.Find("SkinnedToonShading_blendSrcalphaInvsrcalphaTest");
		ms_PreloadedShaders[28] = Shader.Find("SkinnedToonShading_blendSrcalphaInvsrcalphaTest_cullOff");
		ms_PreloadedShaders[29] = Shader.Find("SkinnedToonShading_cullOff");
		ms_PreloadedShaders[30] = Shader.Find("SkinnedToonShading_vertexColorAD");
		ms_PreloadedShaders[31] = Shader.Find("SkinnedToonShadingWithOutline");
		cnOption.Apply();
	}

	private IEnumerator PreloadEffects()
	{
		_ = 12;
		_003C_003Ec__CompilerGenerated5 obj = new _003C_003Ec__CompilerGenerated5(0);
		return obj;
	}

	public static WWW DownloadMusicWWW(string musicName)
	{
		string fullUrl = GetFullUrl("bgm/" + musicName);
		return new WWW(fullUrl);
	}

	private string LoadLocalWWW(string name, int version)
	{
		string text = string.Copy(name);
		if (name.IndexOf("DongResources_") >= 0)
		{
			text = text.Replace("DongResources_", "DongResources" + localized.attachFolderNameStr[(int)localized.local]);
			WWW wWW = new WWW(text);
			if (wWW.error == null && (bool)wWW.assetBundle)
			{
				Debug.Log("LoadLoacalWWW " + text);
				return text;
			}
		}
		else if (name.IndexOf("Map_") >= 0)
		{
			text = text.Replace("Map_", "Map" + localized.attachFolderNameStr[(int)localized.local]);
			WWW wWW2 = new WWW(text);
			if (wWW2.error == null && (bool)wWW2.assetBundle)
			{
				Debug.Log("LoadLoacalWWW " + text);
				return text;
			}
		}
		return name;
	}

	private IEnumerator LoadWWW(string name, int version, bool bCheckProgress)
	{
		_ = 13;
		_003C_003Ec__CompilerGenerated6 obj = new _003C_003Ec__CompilerGenerated6(0, this);
		obj._003C7_003Aversion_003E = version;
		obj._003C7_003AbCheckProgress_003E = bCheckProgress;
		obj._003C7_003Aname_003E = name;
		return obj;
	}

	private static string GetPercent(float percent)
	{
		int num = Mathf.RoundToInt(percent * 100f);
		return num + "%";
	}

	private eStep GetCurrentStep()
	{
		eStep result = eStep.Max;
		if (!IsReadyFor(Mode.CharacterCreation) || !IsReadyFor(Mode.CharacterSelection))
		{
			result = eStep.Preload;
		}
		else if (!IsReadyFor(Mode.Tutorial))
		{
			result = eStep.Tutorial;
		}
		else if (!IsReadyFor(Mode.FreeZone) || !IsReadyFor(Mode.FreeZoneComplete))
		{
			result = eStep.Future;
		}
		else if (!IsReadyFor(Mode.PaidZone) || !IsReadyFor(Mode.PaidZoneComplete))
		{
			result = eStep.Past;
		}
		return result;
	}

	private void FullScreen()
	{
		Rect position = new Rect(Screen.width / 2 - 254, Screen.height / 2 - 154, 509f, 309f);
		GUI.BeginGroup(position);
		float num = 0f;
		if (ms_LoadPayzone)
		{
			if (!IsReadyFor(Mode.CharacterCreation))
			{
				strStepnameForLoadingScreen = "LOADING CHARACTER CREATION ASSETS";
				num = GetProgress(eStep.Past);
				DrawPercent(num);
				return;
			}
			if (!IsReadyFor(Mode.CharacterSelection))
			{
				strStepnameForLoadingScreen = "LOADING CHARACTER SELECTION ASSETS";
				num = GetProgress(eStep.Past);
				DrawPercent(num);
				return;
			}
			if (!IsReadyFor(Mode.Tutorial))
			{
				strStepnameForLoadingScreen = "LOADING TUTORIAL ASSETS";
				num = GetProgress(eStep.Past);
				DrawPercent(num);
				return;
			}
			if (!IsReadyFor(Mode.FreeZone))
			{
				strStepnameForLoadingScreen = "LOADING FUTURE ZONE ASSETS";
				num = GetProgress(eStep.Past);
				DrawPercent(num);
				return;
			}
			if (!IsReadyFor(Mode.FreeZoneComplete))
			{
				strStepnameForLoadingScreen = "LOADING FUTURE ZONE AREA";
				num = GetProgress(eStep.Past);
				DrawPercent(num);
				return;
			}
			if (!IsReadyFor(Mode.PaidZone))
			{
				strStepnameForLoadingScreen = "LOADING PAST ZONE ASSETS";
				num = GetProgress(eStep.Past);
				DrawPercent(num);
				return;
			}
			if (!IsReadyFor(Mode.PaidZoneComplete))
			{
				strStepnameForLoadingScreen = "LOADING PAST ZONE AREA";
				num = GetProgress(eStep.Past);
				DrawPercent(num);
				return;
			}
		}
		if (ms_LoadFreezone)
		{
			if (!IsReadyFor(Mode.CharacterCreation))
			{
				strStepnameForLoadingScreen = "LOADING CHARACTER CREATION ASSETS";
				num = GetProgress(eStep.Future);
				DrawPercent(num);
				return;
			}
			if (!IsReadyFor(Mode.CharacterSelection))
			{
				strStepnameForLoadingScreen = "LOADING CHARACTER SELECTION ASSETS";
				num = GetProgress(eStep.Future);
				DrawPercent(num);
				return;
			}
			if (!IsReadyFor(Mode.Tutorial))
			{
				strStepnameForLoadingScreen = "LOADING TUTORIAL ASSETS";
				num = GetProgress(eStep.Future);
				DrawPercent(num);
				return;
			}
			if (!IsReadyFor(Mode.FreeZone))
			{
				strStepnameForLoadingScreen = "LOADING FUTURE ZONE ASSETS";
				num = GetProgress(eStep.Future);
				DrawPercent(num);
				return;
			}
			if (!IsReadyFor(Mode.FreeZoneComplete))
			{
				strStepnameForLoadingScreen = "LOADING FUTURE ZONE AREA";
				num = GetProgress(eStep.Future);
				DrawPercent(num);
				return;
			}
		}
		if (!IsReadyFor(Mode.CharacterCreation))
		{
			strStepnameForLoadingScreen = "LOADING CHARACTER CREATION ASSETS";
			num = GetProgress(eStep.Preload);
			DrawPercent(num);
		}
		else if (!IsReadyFor(Mode.CharacterSelection))
		{
			strStepnameForLoadingScreen = "LOADING CHARACTER SELECTION ASSETS";
			num = GetProgress(eStep.Preload);
			DrawPercent(num);
		}
		else if (!IsReadyFor(Mode.Tutorial))
		{
			strStepnameForLoadingScreen = "LOADING TUTORIAL ASSETS";
			num = GetProgress(eStep.Tutorial);
			DrawPercent(num);
		}
		else
		{
			strStepnameForLoadingScreen = "";
			GUI.EndGroup();
		}
	}

	private void MiniScreen()
	{
		Rect position = new Rect(Screen.width - 160, 361f, 150f, 30f);
		GUI.BeginGroup(position);
		float num = 0f;
		if (ms_LoadPayzone)
		{
			if (!IsReadyFor(Mode.CharacterCreation))
			{
				strStepnameForLoadingScreen = "LOADING CHAR CREATION ASSETS";
				num = GetProgress(eStep.Past);
				DrawPercentMini(num);
				return;
			}
			if (!IsReadyFor(Mode.CharacterSelection))
			{
				strStepnameForLoadingScreen = "LOADING CHAR SELECTION ASSETS";
				num = GetProgress(eStep.Past);
				DrawPercentMini(num);
				return;
			}
			if (!IsReadyFor(Mode.Tutorial))
			{
				strStepnameForLoadingScreen = "LOADING TUTORIAL ASSETS";
				num = GetProgress(eStep.Past);
				DrawPercentMini(num);
				return;
			}
			if (!IsReadyFor(Mode.FreeZone))
			{
				strStepnameForLoadingScreen = "LOADING FUTURE ZONE ASSETS";
				num = GetProgress(eStep.Past);
				DrawPercentMini(num);
				return;
			}
			if (!IsReadyFor(Mode.FreeZoneComplete))
			{
				strStepnameForLoadingScreen = "LOADING FUTURE ZONE AREA";
				num = GetProgress(eStep.Past);
				DrawPercentMini(num);
				return;
			}
			if (!IsReadyFor(Mode.PaidZone))
			{
				strStepnameForLoadingScreen = "LOADING PAST ZONE ASSETS";
				num = GetProgress(eStep.Past);
				DrawPercentMini(num);
				return;
			}
			if (!IsReadyFor(Mode.PaidZoneComplete))
			{
				strStepnameForLoadingScreen = "LOADING PAST ZONE AREA";
				num = GetProgress(eStep.Past);
				DrawPercentMini(num);
				return;
			}
		}
		if (ms_LoadFreezone)
		{
			if (!IsReadyFor(Mode.CharacterCreation))
			{
				strStepnameForLoadingScreen = "LOADING CHAR CREATION ASSETS";
				num = GetProgress(eStep.Future);
				DrawPercentMini(num);
				return;
			}
			if (!IsReadyFor(Mode.CharacterSelection))
			{
				strStepnameForLoadingScreen = "LOADING CHAR SELECTION ASSETS";
				num = GetProgress(eStep.Future);
				DrawPercentMini(num);
				return;
			}
			if (!IsReadyFor(Mode.Tutorial))
			{
				strStepnameForLoadingScreen = "LOADING TUTORIAL ASSETS";
				num = GetProgress(eStep.Future);
				DrawPercentMini(num);
				return;
			}
			if (!IsReadyFor(Mode.FreeZone))
			{
				strStepnameForLoadingScreen = "LOADING FUTURE ZONE ASSETS";
				num = GetProgress(eStep.Future);
				DrawPercentMini(num);
				return;
			}
			if (!IsReadyFor(Mode.FreeZoneComplete))
			{
				strStepnameForLoadingScreen = "LOADING FUTURE ZONE AREA";
				num = GetProgress(eStep.Future);
				DrawPercentMini(num);
				return;
			}
		}
		if (!IsReadyFor(Mode.CharacterCreation))
		{
			strStepnameForLoadingScreen = "LOADING CHAR CREATION ASSETS";
			num = GetProgress(eStep.Preload);
			DrawPercentMini(num);
		}
		else if (!IsReadyFor(Mode.CharacterSelection))
		{
			strStepnameForLoadingScreen = "LOADING CHAR SELECTION ASSETS";
			num = GetProgress(eStep.Preload);
			DrawPercentMini(num);
		}
		else if (!IsReadyFor(Mode.Tutorial))
		{
			strStepnameForLoadingScreen = "LOADING TUTORIAL ASSETS";
			num = GetProgress(eStep.Tutorial);
			DrawPercentMini(num);
		}
		else
		{
			strStepnameForLoadingScreen = "";
			GUI.EndGroup();
		}
	}

	private void OnGUI()
	{
		DrawAll();
	}

	private void DrawAll()
	{
		GUI.skin = pMenuSkin;
		if (m_StreamingError != null)
		{
			Rect clientRect = new Rect(Screen.width / 2 - 100, Screen.height / 2 - 50, 300f, 120f);
			clientRect = GUI.Window(0, clientRect, ErrorPopup, "Could not load all assets.");
		}
		if (!kDisplayProgress || !UseWWW())
		{
			return;
		}
		if (bLoadingFromGameframe)
		{
			GUI.depth = 5;
			Rect position = new Rect(0f, 0f, Screen.width, Screen.height);
			if ((bool)LoadTexture)
			{
				GUI.DrawTexture(position, BackTexture);
				GUI.DrawTexture(position, LoadTexture, ScaleMode.ScaleToFit);
			}
			else
			{
				Debug.Log("!!!!!!!!!!!!!!!!!!LoadTexture Not Loaded");
			}
		}
		if (bFullScreen && !DongLoader.IsReadyForPlay())
		{
			FullScreen();
		}
		else
		{
			MiniScreen();
		}
	}

	private void DrawPercent(float percent)
	{
		Rect position = new Rect(0f, 0f, 509f, 309f);
		GUI.Box(position, "", MenuFrame);
		if (bSetLocalState && strGameTips.Equals("") && ((localized.bIsFontLoad && localized.local != eLocal.US) || localized.local == eLocal.US))
		{
			CnGuiLoadingScreenTips cnGuiLoadingScreenTips = GetComponent(typeof(CnGuiLoadingScreenTips)) as CnGuiLoadingScreenTips;
			if ((bool)cnGuiLoadingScreenTips)
			{
				Debug.Log("Load GameTips Text : " + localized.local);
				strGameTips = cnGuiLoadingScreenTips.RandomPickTips();
			}
		}
		Rect position2 = new Rect(120f, 62f, 350f, 112f);
		GUI.TextArea(position2, strGameTips, MenuGameTips);
		string text = strFilenameForLoadingScreen;
		if (bReadProgress)
		{
			Rect position3 = new Rect(29f, 196f, 450f, 19f);
			GUI.Label(position3, "VERIFYING " + text);
		}
		else
		{
			Rect position4 = new Rect(29f, 196f, 450f, 19f);
			GUI.Label(position4, "DOWNLOADING " + text);
		}
		Rect position5 = new Rect(30f, 217f, 448f, 17f);
		GUI.BeginGroup(position5);
		Rect position6 = new Rect(0f, 0f, 15f + 448f * fReadProgress, 17f);
		GUI.Box(position6, "", MenuBar);
		GUI.EndGroup();
		Rect position7 = new Rect(29f, 236f, 450f, 19f);
		GUI.Label(position7, strStepnameForLoadingScreen);
		Rect position8 = new Rect(30f, 257f, 448f, 17f);
		GUI.BeginGroup(position8);
		Rect position9 = new Rect(0f, 0f, 15f + 448f * percent, 17f);
		GUI.Box(position9, "", MenuBar);
		GUI.EndGroup();
		GUI.EndGroup();
	}

	private void DrawPercentMini(float percent)
	{
		GUI.depth = 30;
		string text = strStepnameForLoadingScreen + " " + GetPercent(percent);
		Rect position = new Rect(0f, 0f, 150f, 10f);
		GUI.Label(position, text, MenuSLabel);
		Rect position2 = new Rect(10f, 15f, 130f, 8f);
		GUI.BeginGroup(position2);
		Rect position3 = new Rect(0f, 0f, 130f, 8f);
		GUI.Box(position3, "", MenuSBox);
		Rect position4 = new Rect(1f, 1f, 128f * percent, 6f);
		GUI.Box(position4, "", MenuSBar);
		GUI.EndGroup();
		GUI.EndGroup();
	}

	private void Awake()
	{
		Reporter.Init(gameObject.AddComponent(typeof(Reporter)) as Reporter);
		Application.ExternalCall("MarkProgress", 1);
		m_Singleton = this;
		CachingManifest.singleton = m_AssetBundleManifest;
		MenuFrame = pMenuSkin.GetStyle("frame");
		MenuBar = pMenuSkin.GetStyle("bar");
		MenuGameTips = pMenuSkin.GetStyle("GameTips");
		MenuSLabel = pMenuSkin.GetStyle("SLabel");
		MenuSBar = pMenuSkin.GetStyle("sbar");
		MenuSBox = pMenuSkin.GetStyle("SBox");
		dicDownloadFilename.Add("LobbyMusic.resourceFile", "Background Music - Lobby");
		dicDownloadFilename.Add("CharacterCreation.resourceFile", "Character Gear");
		dicDownloadFilename.Add("TableData.resourceFile", "NPC Data Tables");
		dicDownloadFilename.Add("Font_kor.resourceFile", "Font Data");
		dicDownloadFilename.Add("CharacterSelection.resourceFile", "Character Selection Data");
		dicDownloadFilename.Add("CharTexture.resourceFile", "Character Textures");
		dicDownloadFilename.Add("Icons.resourceFile", "Icons");
		dicDownloadFilename.Add("Effects.resourceFile", "Particle Effects");
		dicDownloadFilename.Add("Tutorial.resourceFile", "Tutorial Data");
		dicDownloadFilename.Add("NpcTexture.resourceFile", "NPC Textures");
		dicDownloadFilename.Add("Map_00_00.unity3d", "Tech Square (Future) SW Border Map");
		dicDownloadFilename.Add("Map_01_00.unity3d", "Tech Square (Future) S Border Map");
		dicDownloadFilename.Add("Map_02_00.unity3d", "Tech Square (Future) SE Border Map");
		dicDownloadFilename.Add("Map_00_01.unity3d", "Tech Square (Future) W Border Map");
		dicDownloadFilename.Add("Map_01_01.unity3d", "Tech Square (Future) Map");
		dicDownloadFilename.Add("Map_02_01.unity3d", "Tech Square (Future) E Border Map");
		dicDownloadFilename.Add("Map_00_02.unity3d", "Tech Square (Future) NW Border Map");
		dicDownloadFilename.Add("Map_01_02.unity3d", "Tech Square (Future) N Border Map");
		dicDownloadFilename.Add("Map_02_02.unity3d", "Tech Square (Future) NE Border Map");
		dicDownloadFilename.Add("FutureMusic.resourceFile", "Background Music - Future");
		dicDownloadFilename.Add("Freearea_shared.resourceFile", "Shared Data");
		dicDownloadFilename.Add("FutureNano.resourceFile", "Nano Data");
		dicDownloadFilename.Add("FUSound.resourceFile", "Computress Voice Data");
		dicDownloadFilename.Add("DongResources_10_00.resourceFile", "Genius Grove (Future) SW Border Data");
		dicDownloadFilename.Add("Map_10_00.unity3d", "Genius Grove (Future) SW Border Map");
		dicDownloadFilename.Add("DongResources_10_01.resourceFile", "Genius Grove (Future) W Border Data");
		dicDownloadFilename.Add("Map_10_01.unity3d", "Genius Grove (Future) W Border Map");
		dicDownloadFilename.Add("DongResources_10_02.resourceFile", "Genius Grove (Future) NW Border Data");
		dicDownloadFilename.Add("Map_10_02.unity3d", "Genius Grove (Future) NW Border Map");
		dicDownloadFilename.Add("DongResources_11_00.resourceFile", "Genius Grove (Future)  S Border Data");
		dicDownloadFilename.Add("Map_11_00.unity3d", "Genius Grove (Future) S Border Map");
		dicDownloadFilename.Add("DongResources_11_01.resourceFile", "Genius Grove  (Future) Data");
		dicDownloadFilename.Add("Map_11_01.unity3d", "Genius Grove  (Future) Map");
		dicDownloadFilename.Add("DongResources_11_02.resourceFile", "Pokey Oaks North (Future) Border Data");
		dicDownloadFilename.Add("Map_11_02.unity3d", "Pokey Oaks North (Future) Border Map");
		dicDownloadFilename.Add("DongResources_11_03.resourceFile", "Sector V (Future) W Border Data");
		dicDownloadFilename.Add("Map_11_03.unity3d", "Sector V (Future) W Border Map");
		dicDownloadFilename.Add("DongResources_11_04.resourceFile", "Sector V (Future) NW Border Data");
		dicDownloadFilename.Add("Map_11_04.unity3d", "Sector V (Future) NW Border Map");
		dicDownloadFilename.Add("DongResources_12_00.resourceFile", "Pokey Oaks S. (Future) S Border Data");
		dicDownloadFilename.Add("Map_12_00.unity3d", "Pokey Oaks S. (Future) S Border Map");
		dicDownloadFilename.Add("DongResources_12_01.resourceFile", "Pokey Oaks S. (Future) Data");
		dicDownloadFilename.Add("Map_12_01.unity3d", "Pokey Oaks S. (Future) Map");
		dicDownloadFilename.Add("DongResources_12_02.resourceFile", "Pokey Oaks N.  (Future) Data");
		dicDownloadFilename.Add("Map_12_02.unity3d", "Pokey Oaks N. (Future) Map");
		dicDownloadFilename.Add("DongResources_12_03.resourceFile", "Sector V (Future) Data");
		dicDownloadFilename.Add("Map_12_03.unity3d", "Sector V  (Future) Map");
		dicDownloadFilename.Add("DongResources_12_04.resourceFile", "Sector V (Future) N Border Data");
		dicDownloadFilename.Add("Map_12_04.unity3d", "Sector V (Future) N Border Map");
		dicDownloadFilename.Add("DongResources_13_00.resourceFile", "Candy Cove S(Future) Border Data");
		dicDownloadFilename.Add("Map_13_00.unity3d", "Candy Cove S(Future) Border Map");
		dicDownloadFilename.Add("DongResources_13_01.resourceFile", "Candy Cove  (Future) Data");
		dicDownloadFilename.Add("Map_13_01.unity3d", "Candy Cove  (The Future) Map");
		dicDownloadFilename.Add("DongResources_13_02.resourceFile", "Peach Creek Commons (Future) Data");
		dicDownloadFilename.Add("Map_13_02.unity3d", "Peach Creek Commons (Future) Map");
		dicDownloadFilename.Add("DongResources_13_03.resourceFile", "Sector V (Future) E Border Data");
		dicDownloadFilename.Add("Map_13_03.unity3d", "Sector V (Future) E Border Map");
		dicDownloadFilename.Add("DongResources_13_04.resourceFile", "Sector V (Future) NE Border Data");
		dicDownloadFilename.Add("Map_13_04.unity3d", "Sector V (Future) NE Border Map");
		dicDownloadFilename.Add("DongResources_14_00.resourceFile", "Goat's Junk Yard (Future) S Border Data");
		dicDownloadFilename.Add("Map_14_00.unity3d", "Goat's Junk Yard (Future) S Border Map");
		dicDownloadFilename.Add("DongResources_14_01.resourceFile", "Goat's Junk Yard  (Future) Data");
		dicDownloadFilename.Add("Map_14_01.unity3d", "Goat's Junk Yard  (Future) Map");
		dicDownloadFilename.Add("DongResources_14_02.resourceFile", "Peach Creek Est. (Future) Data");
		dicDownloadFilename.Add("Map_14_02.unity3d", "Peach Creek Est. (Future) Map");
		dicDownloadFilename.Add("DongResources_14_03.resourceFile", "Peach Creek Est. (Future) Border Data");
		dicDownloadFilename.Add("Map_14_03.unity3d", "Peach Creek Est. (Future) Border Map");
		dicDownloadFilename.Add("DongResources_15_00.resourceFile", "Goat's Junk Yard (Future) SE Border Data");
		dicDownloadFilename.Add("Map_15_00.unity3d", "Goat's Junk Yard (Future) SE Border Map");
		dicDownloadFilename.Add("DongResources_15_01.resourceFile", "Goat's Junk Yard (Future) E Border Data");
		dicDownloadFilename.Add("Map_15_01.unity3d", "Goat's Junk Yard (Future) E Border Map");
		dicDownloadFilename.Add("DongResources_15_02.resourceFile", "Peach Creek Est. (Future) E Border Data");
		dicDownloadFilename.Add("Map_15_02.unity3d", "Peach Creek Est. (Future) E Border Map");
		dicDownloadFilename.Add("DongResources_15_03.resourceFile", "Peach Creek Est. (Future) NE Border Data");
		dicDownloadFilename.Add("Map_15_03.unity3d", "Peach Creek Est. (Future) NE Border Map");
		dicDownloadFilename.Add("DongResources_14_14.resourceFile", "Instanced Data 1414");
		dicDownloadFilename.Add("Map_14_14.unity3d", "Instanced Map 1414");
		dicDownloadFilename.Add("DongResources_14_12.resourceFile", "Instanced Data 1412");
		dicDownloadFilename.Add("Map_14_12.unity3d", "Instanced Map 1412");
		dicDownloadFilename.Add("PastMusic.resourceFile", "Background Music - Past");
		dicDownloadFilename.Add("Nano.resourceFile", "Nano Data");
		dicDownloadFilename.Add("World_shared_part1.resourceFile", "Shared World Data 5");
		dicDownloadFilename.Add("World_shared_part2.resourceFile", "Shared World Data 4");
		dicDownloadFilename.Add("World_shared_part3.resourceFile", "Shared World Data 3");
		dicDownloadFilename.Add("World_shared_part4.resourceFile", "Shared World Data 2");
		dicDownloadFilename.Add("World_shared_part5.resourceFile", "Shared World Data 1");
		dicDownloadFilename.Add("DongResources_03_01.resourceFile", "Orchid Bay SW Border Data");
		dicDownloadFilename.Add("Map_03_01.unity3d", "Orchid Bay SW Border Map");
		dicDownloadFilename.Add("DongResources_04_01.resourceFile", "Orchid Bay W Border Data");
		dicDownloadFilename.Add("Map_04_01.unity3d", "Orchid Bay W Border Map");
		dicDownloadFilename.Add("DongResources_05_01.resourceFile", "Bravo Beach S Border Data");
		dicDownloadFilename.Add("Map_05_01.unity3d", "Bravo Beach S Border Map");
		dicDownloadFilename.Add("DongResources_06_01.resourceFile", "Bravo Beach SE Border Data");
		dicDownloadFilename.Add("Map_06_01.unity3d", "Bravo Beach SE Border Map");
		dicDownloadFilename.Add("DongResources_03_02.resourceFile", "Orchid Bay Border Data");
		dicDownloadFilename.Add("Map_03_02.unity3d", "Orchid Bay Border Map");
		dicDownloadFilename.Add("DongResources_04_02.resourceFile", "Orchid Bay Data");
		dicDownloadFilename.Add("Map_04_02.unity3d", "Orchid Bay Map");
		dicDownloadFilename.Add("DongResources_05_02.resourceFile", "Bravo Beach Data");
		dicDownloadFilename.Add("Map_05_02.unity3d", "Bravo Beach Map");
		dicDownloadFilename.Add("DongResources_06_02.resourceFile", "Bravo Beach E Border Data");
		dicDownloadFilename.Add("Map_06_02.unity3d", "Bravo Beach E Border Map");
		dicDownloadFilename.Add("DongResources_01_03.resourceFile", "Townsville Park SW Border Data");
		dicDownloadFilename.Add("Map_01_03.unity3d", "Townsville Park SW Border Map");
		dicDownloadFilename.Add("DongResources_02_03.resourceFile", "Townsville Park S Border Data");
		dicDownloadFilename.Add("Map_02_03.unity3d", "Townsville Park S Border Map");
		dicDownloadFilename.Add("DongResources_03_03.resourceFile", "Townsville Center S Border Data");
		dicDownloadFilename.Add("Map_03_03.unity3d", "Townsville Center S Border Map");
		dicDownloadFilename.Add("DongResources_04_03.resourceFile", "Marquee Row Data");
		dicDownloadFilename.Add("Map_04_03.unity3d", "Marquee Row Map");
		dicDownloadFilename.Add("DongResources_05_03.resourceFile", "Morbucks Towers Data");
		dicDownloadFilename.Add("Map_05_03.unity3d", "Morbucks Towers Map");
		dicDownloadFilename.Add("DongResources_06_03.resourceFile", "Offworld Plaza Data");
		dicDownloadFilename.Add("Map_06_03.unity3d", "Offworld Plaza Map");
		dicDownloadFilename.Add("DongResources_07_03.resourceFile", "Offworld Plaza E Border Data");
		dicDownloadFilename.Add("Map_07_03.unity3d", "Offworld Plaza E Border Data");
		dicDownloadFilename.Add("DongResources_01_04.resourceFile", "Townsville Park Border Data");
		dicDownloadFilename.Add("Map_01_04.unity3d", "Townsville Park Border Map");
		dicDownloadFilename.Add("DongResources_02_04.resourceFile", "Townsville Park Data");
		dicDownloadFilename.Add("Map_02_04.unity3d", "Townsville Park Map");
		dicDownloadFilename.Add("DongResources_03_04.resourceFile", "Townsville Center Data");
		dicDownloadFilename.Add("Map_03_04.unity3d", "Townsville Center Map");
		dicDownloadFilename.Add("DongResources_04_04.resourceFile", "City Station Data");
		dicDownloadFilename.Add("Map_04_04.unity3d", "City Station Map");
		dicDownloadFilename.Add("DongResources_05_04.resourceFile", "Mojo's Volcano Data");
		dicDownloadFilename.Add("Map_05_04.unity3d", "Mojo's Volcano Map");
		dicDownloadFilename.Add("DongResources_06_04.resourceFile", "Steam Alley Data");
		dicDownloadFilename.Add("Map_06_04.unity3d", "Steam Alleys Map");
		dicDownloadFilename.Add("DongResources_07_04.resourceFile", "Steam Alley E Border Data");
		dicDownloadFilename.Add("Map_07_04.unity3d", "Steam Alley E Border Map");
		dicDownloadFilename.Add("DongResources_02_05.resourceFile", "City Hall W Border Data");
		dicDownloadFilename.Add("Map_02_05.unity3d", "City Hall W Border Map");
		dicDownloadFilename.Add("DongResources_03_05.resourceFile", "City Hall Data");
		dicDownloadFilename.Add("Map_03_05.unity3d", "City Hall Map");
		dicDownloadFilename.Add("DongResources_04_05.resourceFile", "City Point Data");
		dicDownloadFilename.Add("Map_04_05.unity3d", "City Point Map");
		dicDownloadFilename.Add("DongResources_05_05.resourceFile", "Galaxy Gardens Data");
		dicDownloadFilename.Add("Map_05_05.unity3d", "Galaxy Gardens Map");
		dicDownloadFilename.Add("DongResources_06_05.resourceFile", "Tech Square Data");
		dicDownloadFilename.Add("Map_06_05.unity3d", "Tech Square Map");
		dicDownloadFilename.Add("DongResources_07_05.resourceFile", "Tech Square E Border Data");
		dicDownloadFilename.Add("Map_07_05.unity3d", "Tech Square E Border Map");
		dicDownloadFilename.Add("DongResources_08_05.resourceFile", "Candy Cove S Border Data");
		dicDownloadFilename.Add("Map_08_05.unity3d", "Candy Cove S Border Map");
		dicDownloadFilename.Add("DongResources_03_06.resourceFile", "Habitat Homes Data");
		dicDownloadFilename.Add("Map_03_06.unity3d", "Habitat Homes Map");
		dicDownloadFilename.Add("DongResources_04_06.resourceFile", "Endsville Data");
		dicDownloadFilename.Add("Map_04_06.unity3d", "Endsville Map");
		dicDownloadFilename.Add("DongResources_05_06.resourceFile", "Eternal Vistas Data");
		dicDownloadFilename.Add("Map_05_06.unity3d", "Eternal Vistas Map");
		dicDownloadFilename.Add("DongResources_06_06.resourceFile", "Genius Grove Data");
		dicDownloadFilename.Add("Map_06_06.unity3d", "Genius Grove Map");
		dicDownloadFilename.Add("DongResources_07_06.resourceFile", "Pokey Oaks South Data");
		dicDownloadFilename.Add("Map_07_06.unity3d", "Pokey Oaks South Map");
		dicDownloadFilename.Add("DongResources_08_06.resourceFile", "Candy Cove Data");
		dicDownloadFilename.Add("Map_08_06.unity3d", "Candy Cove Map");
		dicDownloadFilename.Add("DongResources_09_06.resourceFile", "Goat's Junk Yard Data");
		dicDownloadFilename.Add("Map_09_06.unity3d", "Goat's Junk Yard Map");
		dicDownloadFilename.Add("DongResources_11_06.resourceFile", "Haunted Ridge S Border Data");
		dicDownloadFilename.Add("Map_11_06.unity3d", "Haunted Ridge S Border Map");
		dicDownloadFilename.Add("DongResources_04_07.resourceFile", "Nuclear Plant Data");
		dicDownloadFilename.Add("Map_04_07.unity3d", "Nuclear Plant Map\t");
		dicDownloadFilename.Add("DongResources_05_07.resourceFile", "Eternal Meadows Data");
		dicDownloadFilename.Add("Map_05_07.unity3d", "Eternal Meadows Map");
		dicDownloadFilename.Add("DongResources_07_07.resourceFile", "Pokey Oaks North Data");
		dicDownloadFilename.Add("Map_07_07.unity3d", "Pokey Oaks North Map");
		dicDownloadFilename.Add("DongResources_08_07.resourceFile", "Peach Creek Commons Data\t");
		dicDownloadFilename.Add("Map_08_07.unity3d", "Peach Creek Commons Map");
		dicDownloadFilename.Add("DongResources_09_07.resourceFile", "Peach Creek Estates Data");
		dicDownloadFilename.Add("Map_09_07.unity3d", "Peach Creek Estates Map");
		dicDownloadFilename.Add("DongResources_10_07.resourceFile", "Acorn Flats S Border Data");
		dicDownloadFilename.Add("Map_10_07.unity3d", "Acorn Flats S Border Map");
		dicDownloadFilename.Add("DongResources_11_07.resourceFile", "Haunted Ridge Data");
		dicDownloadFilename.Add("Map_11_07.unity3d", "Haunted Ridge Map");
		dicDownloadFilename.Add("DongResources_12_07.resourceFile", "Haunted Ridge E Border Data");
		dicDownloadFilename.Add("Map_12_07.unity3d", "Haunted Ridge E Border Map");
		dicDownloadFilename.Add("DongResources_14_07.resourceFile", "Haunted Ridge E Border Data");
		dicDownloadFilename.Add("Map_14_07.unity3d", "Haunted Ridge E Border Map");
		dicDownloadFilename.Add("DongResources_04_08.resourceFile", "Nuclear Plant N Border Data");
		dicDownloadFilename.Add("Map_04_08.unity3d", "Nuclear Plant N Border Map");
		dicDownloadFilename.Add("DongResources_07_08.resourceFile", "Sector V Data");
		dicDownloadFilename.Add("Map_07_08.unity3d", "Sector V Map");
		dicDownloadFilename.Add("DongResources_08_08.resourceFile", "Peach Creek Commons N Border Data");
		dicDownloadFilename.Add("Map_08_08.unity3d", "Peach Creek Commons N Border Map");
		dicDownloadFilename.Add("DongResources_09_08.resourceFile", "Foster's Home Data");
		dicDownloadFilename.Add("Map_09_08.unity3d", "Foster's Home Map");
		dicDownloadFilename.Add("DongResources_10_08.resourceFile", "Acorn Flats Data");
		dicDownloadFilename.Add("Map_10_08.unity3d", "Acorn Flats Map");
		dicDownloadFilename.Add("DongResources_11_08.resourceFile", "Pimpleback Mountains Data");
		dicDownloadFilename.Add("Map_11_08.unity3d", "Pimpleback Mountains Map");
		dicDownloadFilename.Add("DongResources_12_08.resourceFile", "Nowhere S Border Data");
		dicDownloadFilename.Add("Map_12_08.unity3d", "Nowhere S Border Map");
		dicDownloadFilename.Add("DongResources_13_08.resourceFile", "Nowhere SE Border Data");
		dicDownloadFilename.Add("Map_13_08.unity3d", "Nowhere SE Border Map");
		dicDownloadFilename.Add("DongResources_04_09.resourceFile", "Dinosaur Pass S Border Data");
		dicDownloadFilename.Add("Map_04_09.unity3d", "Dinosaur Pass S Border Map");
		dicDownloadFilename.Add("DongResources_05_09.resourceFile", "Dinosaur Pass S Border Data");
		dicDownloadFilename.Add("Map_05_09.unity3d", "Dinosaur Pass S Border Map");
		dicDownloadFilename.Add("DongResources_06_09.resourceFile", "Forsaken Valley S Border Data");
		dicDownloadFilename.Add("Map_06_09.unity3d", "Forsaken Valley S Border Map");
		dicDownloadFilename.Add("DongResources_07_09.resourceFile", "Sector V N Border Data");
		dicDownloadFilename.Add("Map_07_09.unity3d", "Sector V N Border Map");
		dicDownloadFilename.Add("DongResources_08_09.resourceFile", "Camp Kidney W Border Data");
		dicDownloadFilename.Add("Map_08_09.unity3d", "Camp Kidney W Border Map");
		dicDownloadFilename.Add("DongResources_09_09.resourceFile", "Camp Kidney Data");
		dicDownloadFilename.Add("Map_09_09.unity3d", "Camp Kidney Map");
		dicDownloadFilename.Add("DongResources_10_09.resourceFile", "Leakey Lake Data");
		dicDownloadFilename.Add("Map_10_09.unity3d", "Leakey Lake Map");
		dicDownloadFilename.Add("DongResources_11_09.resourceFile", "Devil's Canyon Data");
		dicDownloadFilename.Add("Map_11_09.unity3d", "Devil's Canyon Map");
		dicDownloadFilename.Add("DongResources_12_09.resourceFile", "Nowhere Data");
		dicDownloadFilename.Add("Map_12_09.unity3d", "Nowhere Map");
		dicDownloadFilename.Add("DongResources_13_09.resourceFile", "Nowhere E Border Data");
		dicDownloadFilename.Add("Map_13_09.unity3d", "Nowhere E Border Map");
		dicDownloadFilename.Add("DongResources_15_09.resourceFile", "Fuse's Lair Data");
		dicDownloadFilename.Add("Map_15_09.unity3d", "Fuse's Lair Map");
		dicDownloadFilename.Add("DongResources_04_10.resourceFile", "Dinosaur Pass Border Data");
		dicDownloadFilename.Add("Map_04_10.unity3d", "Dinosaur Pass Border Map");
		dicDownloadFilename.Add("DongResources_05_10.resourceFile", "Dinosaur Pass Data");
		dicDownloadFilename.Add("Map_05_10.unity3d", "Dinosaur Pass Map");
		dicDownloadFilename.Add("DongResources_06_10.resourceFile", "Forsaken Valley Data");
		dicDownloadFilename.Add("Map_06_10.unity3d", "Forsaken Valley Map");
		dicDownloadFilename.Add("DongResources_07_10.resourceFile", "Forsaken Valley E Border Data");
		dicDownloadFilename.Add("Map_07_10.unity3d", "Forsaken Valley E Border Map");
		dicDownloadFilename.Add("DongResources_08_10.resourceFile", "Prickly Pines W Border Data");
		dicDownloadFilename.Add("Map_08_10.unity3d", "Prickly Pines W Border Map");
		dicDownloadFilename.Add("DongResources_09_10.resourceFile", "Prickly Pines Data");
		dicDownloadFilename.Add("Map_09_10.unity3d", "Prickly Pines Map");
		dicDownloadFilename.Add("DongResources_10_10.resourceFile", "Mt. Blackhead Data");
		dicDownloadFilename.Add("Map_10_10.unity3d", "Mt. Blackhead Map");
		dicDownloadFilename.Add("DongResources_11_10.resourceFile", "Devil's Bluff Data");
		dicDownloadFilename.Add("Map_11_10.unity3d", "Devil's Bluff Map");
		dicDownloadFilename.Add("DongResources_12_10.resourceFile", "Area 51.5 Data");
		dicDownloadFilename.Add("Map_12_10.unity3d", "Area 51.5 Map");
		dicDownloadFilename.Add("DongResources_13_10.resourceFile", "Area 51.5 E Border Data");
		dicDownloadFilename.Add("Map_13_10.unity3d", "Area 51.5 E Border Map");
		dicDownloadFilename.Add("DongResources_15_10.resourceFile", "Lower Catacombs Data");
		dicDownloadFilename.Add("Map_15_10.unity3d", "Lower Catacombs Map");
		dicDownloadFilename.Add("DongResources_01_11.resourceFile", "Green Maw SW Border Data");
		dicDownloadFilename.Add("Map_01_11.unity3d", "Green Maw SW Border Map");
		dicDownloadFilename.Add("DongResources_02_11.resourceFile", "Green Maw S Border Data");
		dicDownloadFilename.Add("Map_02_11.unity3d", "Green Maw S Border Map");
		dicDownloadFilename.Add("DongResources_03_11.resourceFile", "Hero's Hollow S Border Data");
		dicDownloadFilename.Add("Map_03_11.unity3d", "Hero's Hollow S Border Map");
		dicDownloadFilename.Add("DongResources_04_11.resourceFile", "Huntor's Crest S Border Data");
		dicDownloadFilename.Add("Map_04_11.unity3d", "Huntor's Crest S Border Map");
		dicDownloadFilename.Add("DongResources_05_11.resourceFile", "Fireswamps Data");
		dicDownloadFilename.Add("Map_05_11.unity3d", "Fireswamps Map");
		dicDownloadFilename.Add("DongResources_06_11.resourceFile", "Forsaken Valley N Border Data");
		dicDownloadFilename.Add("Map_06_11.unity3d", "Forsaken Valley N Border Map");
		dicDownloadFilename.Add("DongResources_08_11.resourceFile", "Really Twisted Forest W Border Data");
		dicDownloadFilename.Add("Map_08_11.unity3d", "Really Twisted Forest W Border Map");
		dicDownloadFilename.Add("DongResources_09_11.resourceFile", "Forgotten Falls Data");
		dicDownloadFilename.Add("Map_09_11.unity3d", "Forgotten Falls Map");
		dicDownloadFilename.Add("DongResources_10_11.resourceFile", "Twisted Forest Data");
		dicDownloadFilename.Add("Map_10_11.unity3d", "Twisted Forest Map");
		dicDownloadFilename.Add("DongResources_11_11.resourceFile", "The Ruins Data");
		dicDownloadFilename.Add("Map_11_11.unity3d", "The Ruins Map");
		dicDownloadFilename.Add("DongResources_12_11.resourceFile", "Area 51.5 N Border Data");
		dicDownloadFilename.Add("Map_12_11.unity3d", "Area 51.5 N Border Map");
		dicDownloadFilename.Add("DongResources_13_11.resourceFile", "Area 51.5 NE Border Data");
		dicDownloadFilename.Add("Map_13_11.unity3d", "Area 51.5 NE Border Map");
		dicDownloadFilename.Add("DongResources_15_11.resourceFile", "Upper Catacombs Data");
		dicDownloadFilename.Add("Map_15_11.unity3d", "Upper Catacombs Map");
		dicDownloadFilename.Add("DongResources_01_12.resourceFile", "Green Maw W Border Data");
		dicDownloadFilename.Add("Map_01_12.unity3d", "Green Maw W Border Map");
		dicDownloadFilename.Add("DongResources_02_12.resourceFile", "Green Maw Data");
		dicDownloadFilename.Add("Map_02_12.unity3d", "Green Maw Map");
		dicDownloadFilename.Add("DongResources_03_12.resourceFile", "Hero's Hollow Data");
		dicDownloadFilename.Add("Map_03_12.unity3d", "Hero's Hollow Map");
		dicDownloadFilename.Add("DongResources_04_12.resourceFile", "Huntor's Crest Data");
		dicDownloadFilename.Add("Map_04_12.unity3d", "Huntor's Crest Map");
		dicDownloadFilename.Add("DongResources_05_12.resourceFile", "Firepits Data");
		dicDownloadFilename.Add("Map_05_12.unity3d", "Firepits Map");
		dicDownloadFilename.Add("DongResources_06_12.resourceFile", "Firepits E Border Data");
		dicDownloadFilename.Add("Map_06_12.unity3d", "Firepits E Border Map");
		dicDownloadFilename.Add("DongResources_08_12.resourceFile", "Forgotten Falls W Border Data");
		dicDownloadFilename.Add("Map_08_12.unity3d", "Forgotten Falls W Border Map");
		dicDownloadFilename.Add("DongResources_09_12.resourceFile", "Forgotten Falls Data");
		dicDownloadFilename.Add("Map_09_12.unity3d", "Forgotten Falls Map");
		dicDownloadFilename.Add("DongResources_10_12.resourceFile", "Twisted Forest N Border Data");
		dicDownloadFilename.Add("Map_10_12.unity3d", "Twisted Forest N Border Map");
		dicDownloadFilename.Add("DongResources_11_12.resourceFile", "The Ruins N Border Data");
		dicDownloadFilename.Add("Map_11_12.unity3d", "The Ruins N Border Map");
		dicDownloadFilename.Add("DongResources_12_12.resourceFile", "Instanced Data 1212");
		dicDownloadFilename.Add("Map_12_12.unity3d", "Instanced Map 1212");
		dicDownloadFilename.Add("DongResources_15_12.resourceFile", "Instanced Data 1512");
		dicDownloadFilename.Add("Map_15_12.unity3d", "Instanced Map 1512");
		dicDownloadFilename.Add("DongResources_01_13.resourceFile", "Fuse's Lair W Border Data");
		dicDownloadFilename.Add("Map_01_13.unity3d", "Fuse's Lair W Border Map");
		dicDownloadFilename.Add("DongResources_02_13.resourceFile", "Fuse's Lair Data");
		dicDownloadFilename.Add("Map_02_13.unity3d", "Fuse's Lair Map");
		dicDownloadFilename.Add("DongResources_03_13.resourceFile", "The Precipice Data");
		dicDownloadFilename.Add("Map_03_13.unity3d", "The Precipice Map");
		dicDownloadFilename.Add("DongResources_04_13.resourceFile", "Dark Glade Data");
		dicDownloadFilename.Add("Map_04_13.unity3d", "Dark Glade Map");
		dicDownloadFilename.Add("DongResources_05_13.resourceFile", "Dark Glade E Border Data");
		dicDownloadFilename.Add("Map_05_13.unity3d", "Dark Glade E Border Map");
		dicDownloadFilename.Add("DongResources_06_13.resourceFile", "Firepits NE Border Data");
		dicDownloadFilename.Add("Map_06_13.unity3d", "Firepits NE Border Map");
		dicDownloadFilename.Add("DongResources_07_13.resourceFile", "Monkey Mountain W Border Data");
		dicDownloadFilename.Add("Map_07_13.unity3d", "Monkey Mountain W Border Map");
		dicDownloadFilename.Add("DongResources_08_13.resourceFile", "Monkey Mountain Data");
		dicDownloadFilename.Add("Map_08_13.unity3d", "Monkey Mountain Map");
		dicDownloadFilename.Add("DongResources_09_13.resourceFile", "Monkey Foothills Data");
		dicDownloadFilename.Add("Map_09_13.unity3d", "Monkey Foothills Map");
		dicDownloadFilename.Add("DongResources_10_13.resourceFile", "Monkey Foothills E Border Data");
		dicDownloadFilename.Add("Map_10_13.unity3d", "Monkey Foothills E Border Map");
		dicDownloadFilename.Add("DongResources_12_13.resourceFile", "Instanced Data 1213");
		dicDownloadFilename.Add("Map_12_13.unity3d", "Instanced Map 1213");
		dicDownloadFilename.Add("DongResources_13_13.resourceFile", "Peach Creek Commons (Future) Border Data");
		dicDownloadFilename.Add("Map_13_13.unity3d", "Peach Creek Commons (Future) Border Map");
		dicDownloadFilename.Add("DongResources_14_13.resourceFile", "Instanced Data 1413");
		dicDownloadFilename.Add("Map_14_13.unity3d", "Instanced Map 1413");
		dicDownloadFilename.Add("DongResources_15_13.resourceFile", "Instanced Data 1513");
		dicDownloadFilename.Add("Map_15_13.unity3d", "Instanced Map");
		dicDownloadFilename.Add("DongResources_01_14.resourceFile", "Fuse's Lair NW Border Data");
		dicDownloadFilename.Add("Map_01_14.unity3d", "Fuse's Lair NW Border Map");
		dicDownloadFilename.Add("DongResources_02_14.resourceFile", "Fuse's Lair N Border Data");
		dicDownloadFilename.Add("Map_02_14.unity3d", "Fuse's Lair N Border Map");
		dicDownloadFilename.Add("DongResources_03_14.resourceFile", "The Precipice N Border Data");
		dicDownloadFilename.Add("Map_03_14.unity3d", "The Precipice N Border Map");
		dicDownloadFilename.Add("DongResources_04_14.resourceFile", "Dark Glade N Border Data");
		dicDownloadFilename.Add("Map_04_14.unity3d", "Dark Glade N Border Map");
		dicDownloadFilename.Add("DongResources_05_14.resourceFile", "Dark Glade NE Border Data");
		dicDownloadFilename.Add("Map_05_14.unity3d", "Dark Glade NE Border Map");
		dicDownloadFilename.Add("DongResources_07_14.resourceFile", "Monkey Mountain NW Border Data");
		dicDownloadFilename.Add("Map_07_14.unity3d", "Monkey Mountain NW Border Map");
		dicDownloadFilename.Add("DongResources_08_14.resourceFile", "Monkey Mountain N Border Data");
		dicDownloadFilename.Add("Map_08_14.unity3d", "Monkey Mountain N Border Map");
		dicDownloadFilename.Add("DongResources_09_14.resourceFile", "Monkey Foothills N Border Data");
		dicDownloadFilename.Add("Map_09_14.unity3d", "Monkey Foothills N Border Map");
		dicDownloadFilename.Add("DongResources_10_14.resourceFile", "Monkey Foothills NE Border Data");
		dicDownloadFilename.Add("Map_10_14.unity3d", "Monkey Foothills NE Border Map");
		dicDownloadFilename.Add("DongResources_12_14.resourceFile", "Instanced Data 1214");
		dicDownloadFilename.Add("Map_12_14.unity3d", "Instanced Map 1214");
		dicDownloadFilename.Add("DongResources_13_14.resourceFile", "Instanced Data 1314");
		dicDownloadFilename.Add("Map_13_14.unity3d", "Instanced Map 1314");
		dicDownloadFilename.Add("DongResources_15_14.resourceFile", "Instanced Data 1514");
		dicDownloadFilename.Add("Map_15_14.unity3d", "Instanced  Map 1514");
		dicDownloadFilename.Add("DongResources_12_15.resourceFile", "Instanced Data 1215");
		dicDownloadFilename.Add("Map_12_15.unity3d", "Instanced Map 1215");
		dicDownloadFilename.Add("DongResources_13_15.resourceFile", "Instanced Data 1315");
		dicDownloadFilename.Add("Map_13_15.unity3d", "Instanced Map 1315");
		dicDownloadFilename.Add("DongResources_14_15.resourceFile", "Instanced Data 1415");
		dicDownloadFilename.Add("Map_14_15.unity3d", "Instanced Map 1415");
		dicDownloadFilename.Add("DongResources_15_15.resourceFile", "Instanced Data 1515");
		dicDownloadFilename.Add("Map_15_15.unity3d", "Instanced Map 1515");
	}

	private IEnumerator DownloadGroup(CachingManifest.Data[] manifests, Mode mode)
	{
		_ = 14;
		_003C_003Ec__CompilerGenerated7 obj = new _003C_003Ec__CompilerGenerated7(0, this);
		obj._003C8_003Amanifests_003E = manifests;
		obj._003C8_003Amode_003E = mode;
		return obj;
	}

	private IEnumerator DownloadDongs(int[] allDongs, CachingManifest.Data[] manifests, Mode mode)
	{
		_ = 15;
		_003C_003Ec__CompilerGenerated8 obj = new _003C_003Ec__CompilerGenerated8(0, this);
		obj._003C9_003Amanifests_003E = manifests;
		obj._003C9_003Amode_003E = mode;
		obj._003C9_003AallDongs_003E = allDongs;
		return obj;
	}

	private IEnumerator Start()
	{
		_ = 16;
		_003C_003Ec__CompilerGenerated9 obj = new _003C_003Ec__CompilerGenerated9(0, this);
		return obj;
	}

	public static UnityEngine.Object LoadSourceAsset(string path, Type type)
	{
		if (Application.isPlaying)
		{
			Debug.LogError("LoadSourceAsset cant be called in playmode");
			return null;
		}
		UnityEngine.Object obj = UnityEditor.AssetDatabase.LoadAssetAtPath("Assets/_ExternalAssets/" + path, type);
		if (obj != null)
		{
			return obj;
		}
		return null;
	}

	private void ErrorPopup(int windowID)
	{
		GUILayout.Label(m_StreamingError);
		GUILayout.FlexibleSpace();
		if (GUILayout.Button("OK", GUILayout.MaxWidth(50f)))
		{
			m_StreamingError = null;
			if (!Application.isEditor)
			{
				Application.ExternalCall("HomePage", gameObject);
			}
		}
	}

	public static IEnumerator DoBaseUrlLookup()
	{
		_ = 17;
		_003C_003Ec__CompilerGenerated10 obj = new _003C_003Ec__CompilerGenerated10(0);
		return obj;
	}

	private static string FindName(CachingManifest.Data[] manifests, string name)
	{
		string text = ((name.IndexOf("Map") < 0) ? name.Replace("DongResources_", "DongResources" + localized.attachFolderNameStr[(int)localized.local]) : name.Replace("Map_", "Map" + localized.attachFolderNameStr[(int)localized.local]));
		int num = manifests.Length;
		for (int i = 0; i < num; i++)
		{
			CachingManifest.Data data = manifests[i];
			if (data.fileName.IndexOf(text) >= 0)
			{
				return text;
			}
		}
		return null;
	}

	public static string GetLocalMapWWWName(string name)
	{
		string text = null;
		text = FindName(m_Singleton.m_AssetBundleManifest.m_Tutorial, name);
		if (text == null)
		{
			text = FindName(m_Singleton.m_AssetBundleManifest.m_FreeZoneComplete, name);
		}
		if (text == null)
		{
			text = FindName(m_Singleton.m_AssetBundleManifest.m_PaidZoneComplete, name);
		}
		return text;
	}
}

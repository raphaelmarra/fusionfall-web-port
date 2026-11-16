using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

public class Reporter : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated30 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated175
		{
			internal WWWForm _003C176_003Aform_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated176
		{
			internal WWW _003C177_003Awww_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated177
		{
			internal Reporter _003C178_003A_0024s_112_003E;
		}

		internal Reporter _003C31_003A_003C_003ETHIS_003E;

		internal string _003C31_003AfileName_003E;

		internal float _003C31_003AstepProgress_003E;

		internal int _003C31_003Astep_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated177 _003C31_003Ascope178_003E;

		internal _003C_003Ec__CompilerGenerated176 _003C31_003Ascope177_003E;

		internal _003C_003Ec__CompilerGenerated175 _003C31_003Ascope176_003E;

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

		public _003C_003Ec__CompilerGenerated30(int _0024PC, Reporter parent)
		{
			this._0024PC = _0024PC;
			_003C31_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_ = 171;
					_003C31_003Ascope178_003E = new _003C_003Ec__CompilerGenerated177();
					_003C31_003Ascope178_003E._003C178_003A_0024s_112_003E = _003C31_003A_003C_003ETHIS_003E;
					Monitor.Enter(_003C31_003Ascope178_003E._003C178_003A_0024s_112_003E);
					if (_003C31_003AfileName_003E != _003C31_003A_003C_003ETHIS_003E.lastManifestName && _003C31_003AstepProgress_003E < 1.1f)
					{
						_003C31_003AfileName_003E = _003C31_003AfileName_003E.Replace(" ", "_");
						_ = 169;
						_003C31_003Ascope176_003E = new _003C_003Ec__CompilerGenerated175();
						_003C31_003Ascope176_003E._003C176_003Aform_003E = new WWWForm();
						_003C31_003Ascope176_003E._003C176_003Aform_003E.AddField("TEGid", _003C31_003A_003C_003ETHIS_003E.tegid);
						_003C31_003Ascope176_003E._003C176_003Aform_003E.AddField("ts", _003C31_003A_003C_003ETHIS_003E.GetEpoch());
						_003C31_003Ascope176_003E._003C176_003Aform_003E.AddField("state", "downloading");
						_003C31_003Ascope176_003E._003C176_003Aform_003E.AddField("dlStep", _003C31_003Astep_003E);
						_003C31_003Ascope176_003E._003C176_003Aform_003E.AddField("dlStepProgress", ((int)(_003C31_003AstepProgress_003E * 100f)).ToString());
						_003C31_003Ascope176_003E._003C176_003Aform_003E.AddField("fileName", _003C31_003AfileName_003E);
						_ = 170;
						_003C31_003Ascope177_003E = new _003C_003Ec__CompilerGenerated176();
						_003C31_003Ascope177_003E._003C177_003Awww_003E = new WWW(_003C31_003A_003C_003ETHIS_003E.webAddress, _003C31_003Ascope176_003E._003C176_003Aform_003E);
						_0024current = _003C31_003Ascope177_003E._003C177_003Awww_003E;
						_0024PC = 1;
						break;
					}
					goto IL_01c3;
				case 1:
					_003C31_003A_003C_003ETHIS_003E.lastManifestName = _003C31_003AfileName_003E;
					goto IL_01c3;
				case 2:
					_0024PC = 3;
					goto case 3;
				case 3:
					Monitor.Exit(_003C31_003Ascope178_003E._003C178_003A_0024s_112_003E);
					_0024PC = -1;
					goto default;
				default:
					{
						return false;
					}
					IL_01c3:
					_0024current = 0;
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
			case 1:
				try
				{
					break;
				}
				finally
				{
					Monitor.Exit(_003C31_003Ascope178_003E._003C178_003A_0024s_112_003E);
				}
			case 2:
				try
				{
					break;
				}
				finally
				{
					Monitor.Exit(_003C31_003Ascope178_003E._003C178_003A_0024s_112_003E);
				}
			default:
				_0024PC = -1;
				break;
			case 0:
			case 3:
				break;
			}
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated31 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated178
		{
			internal WWWForm _003C179_003Aform_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated179
		{
			internal WWW _003C180_003Awww_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated180
		{
			internal Reporter _003C181_003A_0024s_113_003E;
		}

		internal Reporter _003C32_003A_003C_003ETHIS_003E;

		internal int _003C32_003Achapter_003E;

		internal int _003C32_003Asection_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated178 _003C32_003Ascope179_003E;

		internal _003C_003Ec__CompilerGenerated179 _003C32_003Ascope180_003E;

		internal _003C_003Ec__CompilerGenerated180 _003C32_003Ascope181_003E;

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

		public _003C_003Ec__CompilerGenerated31(int _0024PC, Reporter parent)
		{
			this._0024PC = _0024PC;
			_003C32_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_ = 174;
					_003C32_003Ascope181_003E = new _003C_003Ec__CompilerGenerated180();
					_003C32_003Ascope181_003E._003C181_003A_0024s_113_003E = _003C32_003A_003C_003ETHIS_003E;
					Monitor.Enter(_003C32_003Ascope181_003E._003C181_003A_0024s_113_003E);
					if (_003C32_003A_003C_003ETHIS_003E.tutorialChapter != _003C32_003Achapter_003E || _003C32_003A_003C_003ETHIS_003E.tutorialSection < _003C32_003Asection_003E)
					{
						_003C32_003A_003C_003ETHIS_003E.tutorialChapter = _003C32_003Achapter_003E;
						_003C32_003A_003C_003ETHIS_003E.tutorialSection = _003C32_003Asection_003E;
						_ = 172;
						_003C32_003Ascope179_003E = new _003C_003Ec__CompilerGenerated178();
						_003C32_003Ascope179_003E._003C179_003Aform_003E = new WWWForm();
						_003C32_003Ascope179_003E._003C179_003Aform_003E.AddField("TEGid", _003C32_003A_003C_003ETHIS_003E.tegid);
						_003C32_003Ascope179_003E._003C179_003Aform_003E.AddField("ts", _003C32_003A_003C_003ETHIS_003E.GetEpoch());
						_003C32_003Ascope179_003E._003C179_003Aform_003E.AddField("state", "tutorial");
						_003C32_003Ascope179_003E._003C179_003Aform_003E.AddField("chapter", _003C32_003Achapter_003E);
						_003C32_003Ascope179_003E._003C179_003Aform_003E.AddField("section", _003C32_003Asection_003E);
						_ = 173;
						_003C32_003Ascope180_003E = new _003C_003Ec__CompilerGenerated179();
						_003C32_003Ascope180_003E._003C180_003Awww_003E = new WWW(_003C32_003A_003C_003ETHIS_003E.webAddress, _003C32_003Ascope179_003E._003C179_003Aform_003E);
						_0024current = _003C32_003Ascope180_003E._003C180_003Awww_003E;
						_0024PC = 1;
						break;
					}
					goto case 1;
				case 1:
					_0024current = 0;
					_0024PC = 2;
					break;
				case 2:
					_0024PC = 3;
					goto case 3;
				case 3:
					Monitor.Exit(_003C32_003Ascope181_003E._003C181_003A_0024s_113_003E);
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
			case 1:
				try
				{
					break;
				}
				finally
				{
					Monitor.Exit(_003C32_003Ascope181_003E._003C181_003A_0024s_113_003E);
				}
			case 2:
				try
				{
					break;
				}
				finally
				{
					Monitor.Exit(_003C32_003Ascope181_003E._003C181_003A_0024s_113_003E);
				}
			default:
				_0024PC = -1;
				break;
			case 0:
			case 3:
				break;
			}
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	public string webAddress = "http://www.fusionfall.com/tools/scripts/track_relay.php";

	public bool isTracking;

	public string tegid = "null";

	private string lastManifestName = "";

	private int tutorialChapter;

	private int tutorialSection = 1;

	private static Reporter instance;

	public static void Init(Reporter r)
	{
		if (r.isTracking)
		{
			r.sendDownloadProgress(-1, 1f, "DownloadStarted", 1f);
		}
		instance = r;
	}

	public static Reporter Instance()
	{
		return instance;
	}

	private void setWebAddress(string url)
	{
		webAddress = url;
	}

	private void startDownloadTracking(string TEGid)
	{
		isTracking = true;
		tegid = TEGid;
		Application.ExternalCall("downloadTrackingStarted", 1);
	}

	private int GetEpoch()
	{
		DateTime utcNow = DateTime.UtcNow;
		DateTime dateTime = new DateTime(1970, 1, 1);
		return (int)(utcNow - dateTime).TotalSeconds;
	}

	private void Awake()
	{
	}

	private void Update()
	{
	}

	public void sendDownloadProgress(int step, float stepProgress, string fileName, float fDownloadProgress)
	{
		if (isTracking)
		{
			StartCoroutine(sendDownloadProgressCoroutine(step, stepProgress, fileName, fDownloadProgress));
		}
	}

	private IEnumerator sendDownloadProgressCoroutine(int step, float stepProgress, string fileName, float fDownloadProgress)
	{
		_ = 167;
		_003C_003Ec__CompilerGenerated30 obj = new _003C_003Ec__CompilerGenerated30(0, this);
		obj._003C31_003AstepProgress_003E = stepProgress;
		obj._003C31_003AfileName_003E = fileName;
		obj._003C31_003Astep_003E = step;
		return obj;
	}

	public void sendTutorialProgress(int chapter, int section)
	{
		if (isTracking)
		{
			StartCoroutine(sendTutorialProgressCoroutine(chapter, section));
		}
	}

	private IEnumerator sendTutorialProgressCoroutine(int chapter, int section)
	{
		_ = 168;
		_003C_003Ec__CompilerGenerated31 obj = new _003C_003Ec__CompilerGenerated31(0, this);
		obj._003C32_003Asection_003E = section;
		obj._003C32_003Achapter_003E = chapter;
		return obj;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class cnMoviePlayer : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated8 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated193
		{
			internal string _003C194_003Aurl_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated194
		{
			internal Rect _003C195_003AnRect_003E;
		}

		internal cnMoviePlayer _003C9_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated194 _003C9_003Ascope195_003E;

		internal _003C_003Ec__CompilerGenerated193 _003C9_003Ascope194_003E;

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

		public _003C_003Ec__CompilerGenerated8(int _0024PC, cnMoviePlayer parent)
		{
			this._0024PC = _0024PC;
			_003C9_003A_003C_003ETHIS_003E = parent;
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
						_ = 45;
						_003C9_003Ascope194_003E = new _003C_003Ec__CompilerGenerated193();
						_003C9_003Ascope194_003E._003C194_003Aurl_003E = AssetLoader.GetFullUrl("movie/" + _003C9_003A_003C_003ETHIS_003E.m_FileName);
						_003C9_003A_003C_003ETHIS_003E.m_Download = new WWW(_003C9_003Ascope194_003E._003C194_003Aurl_003E);
						_003C9_003A_003C_003ETHIS_003E.m_Movie = Compat25.MovieDeWWW(_003C9_003A_003C_003ETHIS_003E.m_Download);
						goto case 1;
					}
					_003C9_003A_003C_003ETHIS_003E.m_Movie = AssetLoader.Load("movie/" + _003C9_003A_003C_003ETHIS_003E.m_FileName, typeof(MovieTexture)) as MovieTexture;
					goto IL_00e8;
				case 1:
					{
						if (!_003C9_003A_003C_003ETHIS_003E.m_Movie.isReadyToPlay)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_00e8;
					}
					IL_00e8:
					((Component)_003C9_003A_003C_003ETHIS_003E).GetComponent<GUITexture>().texture = _003C9_003A_003C_003ETHIS_003E.m_Movie;
					_003C9_003A_003C_003ETHIS_003E.transform.localScale = Vector3.zero;
					transform = _003C9_003A_003C_003ETHIS_003E.transform;
					position = new Vector3(0.5f, 0.5f, 0f);
					transform.position = position;
					_ = 46;
					_003C9_003Ascope195_003E = new _003C_003Ec__CompilerGenerated194();
					_003C9_003Ascope195_003E._003C195_003AnRect_003E = default;
					_003C9_003Ascope195_003E._003C195_003AnRect_003E.xMin = -((Component)_003C9_003A_003C_003ETHIS_003E).GetComponent<GUITexture>().texture.width;
					_003C9_003Ascope195_003E._003C195_003AnRect_003E.xMax = ((Component)_003C9_003A_003C_003ETHIS_003E).GetComponent<GUITexture>().texture.width;
					_003C9_003Ascope195_003E._003C195_003AnRect_003E.yMin = -((Component)_003C9_003A_003C_003ETHIS_003E).GetComponent<GUITexture>().texture.height;
					_003C9_003Ascope195_003E._003C195_003AnRect_003E.yMax = ((Component)_003C9_003A_003C_003ETHIS_003E).GetComponent<GUITexture>().texture.height;
					((Component)_003C9_003A_003C_003ETHIS_003E).GetComponent<GUITexture>().pixelInset = _003C9_003Ascope195_003E._003C195_003AnRect_003E;
					((Component)_003C9_003A_003C_003ETHIS_003E).GetComponent<AudioSource>().clip = _003C9_003A_003C_003ETHIS_003E.m_Movie.audioClip;
					_003C9_003A_003C_003ETHIS_003E.hasStartedPlayback = true;
					_003C9_003A_003C_003ETHIS_003E.m_Movie.Play();
					((Component)_003C9_003A_003C_003ETHIS_003E).GetComponent<AudioSource>().Play();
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

	private MovieTexture m_Movie;

	private WWW m_Download;

	private string m_FileName;

	private bool hasStartedPlayback;

	private static readonly bool bPlay;

	public bool IsDone()
	{
		if (m_Movie == null)
		{
			return false;
		}
		if (!hasStartedPlayback)
		{
			return false;
		}
		return !m_Movie.isPlaying;
	}

	public static cnMoviePlayer Play(string name)
	{
		if (!bPlay)
		{
			return null;
		}
		GameObject gameObject = new GameObject(name + "play", typeof(AudioSource), typeof(cnMoviePlayer), typeof(GUITexture));
		cnMoviePlayer cnMoviePlayer2 = gameObject.GetComponent(typeof(cnMoviePlayer)) as cnMoviePlayer;
		cnMoviePlayer2.m_FileName = name;
		cnMoviePlayer2.StartCoroutine(cnMoviePlayer2.Run());
		return cnMoviePlayer2;
	}

	private void OnDisable()
	{
		if ((bool)m_Movie)
		{
			m_Movie.Stop();
		}
		if (AssetLoader.UseWWW())
		{
			UnityEngine.Object.DestroyImmediate(m_Movie);
		}
		if (m_Download != null)
		{
			m_Download.Dispose();
		}
	}

	private IEnumerator Run()
	{
		_ = 44;
		_003C_003Ec__CompilerGenerated8 obj = new _003C_003Ec__CompilerGenerated8(0, this);
		return obj;
	}

	public void Stop()
	{
		if ((bool)m_Movie)
		{
			m_Movie.Play();
		}
		if ((bool)((Component)this).GetComponent<AudioSource>())
		{
			((Component)this).GetComponent<AudioSource>().Play();
		}
	}
}

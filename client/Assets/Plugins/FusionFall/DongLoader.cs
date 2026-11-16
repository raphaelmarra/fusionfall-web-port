using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DongLoader : MonoBehaviour
{
	public class Dong
	{
		public bool m_Loaded;

		public bool m_IsLoadable = true;

		public bool m_DidSetupColors;

		public Terrain m_Terrain;

		public float m_FogDepth;

		public Color m_Fog;

		public Color m_Sky;

		public Color m_Light;

		public string m_DongName = "";
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated13 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated89
		{
			internal Dong _003C90_003Adong_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated90
		{
			internal string _003C91_003Aprefix_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated91
		{
			internal AsynchronousOperation _003C92_003Aasync_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated92
		{
			internal GameObject _003C93_003AterrainGO_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated93
		{
			internal int _003C94_003Ayi_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated94
		{
			internal int _003C95_003Axi_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated95
		{
			internal Dong _003C96_003Ad_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated96
		{
			internal Terrain _003C97_003Aleft_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated97
		{
			internal Terrain _003C98_003Aright_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated98
		{
			internal Terrain _003C99_003Atop_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated99
		{
			internal Terrain _003C100_003Abottom_003E;
		}

		internal int _003C14_003Ay_003E;

		internal int _003C14_003Ax_003E;

		internal DongLoader _003C14_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated89 _003C14_003Ascope90_003E;

		internal _003C_003Ec__CompilerGenerated96 _003C14_003Ascope97_003E;

		internal _003C_003Ec__CompilerGenerated94 _003C14_003Ascope95_003E;

		internal _003C_003Ec__CompilerGenerated93 _003C14_003Ascope94_003E;

		internal _003C_003Ec__CompilerGenerated90 _003C14_003Ascope91_003E;

		internal _003C_003Ec__CompilerGenerated91 _003C14_003Ascope92_003E;

		internal _003C_003Ec__CompilerGenerated97 _003C14_003Ascope98_003E;

		internal _003C_003Ec__CompilerGenerated95 _003C14_003Ascope96_003E;

		internal _003C_003Ec__CompilerGenerated92 _003C14_003Ascope93_003E;

		internal _003C_003Ec__CompilerGenerated98 _003C14_003Ascope99_003E;

		internal _003C_003Ec__CompilerGenerated99 _003C14_003Ascope100_003E;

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

		public _003C_003Ec__CompilerGenerated13(int _0024PC, DongLoader parent)
		{
			this._0024PC = _0024PC;
			_003C14_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					ms_IsLoading = true;
					_ = 70;
					_003C14_003Ascope90_003E = new _003C_003Ec__CompilerGenerated89();
					_003C14_003Ascope90_003E._003C90_003Adong_003E = m_Dongs[16 * _003C14_003Ay_003E + _003C14_003Ax_003E];
					_ = 71;
					_003C14_003Ascope91_003E = new _003C_003Ec__CompilerGenerated90();
					_003C14_003Ascope91_003E._003C91_003Aprefix_003E = GetPrefix(_003C14_003Ax_003E, _003C14_003Ay_003E);
					Logger.Log("Begin Loading" + _003C14_003Ax_003E + " x " + _003C14_003Ay_003E);
					if (AssetLoader.UseWWW())
					{
						if (AssetLoader.kThreadedLoading)
						{
							_ = 72;
							_003C14_003Ascope92_003E = new _003C_003Ec__CompilerGenerated91();
							_003C14_003Ascope92_003E._003C92_003Aasync_003E = Compat25.LoadLevelAdditiveAsynchronous(_003C14_003Ascope91_003E._003C91_003Aprefix_003E, 0, m_LateAwakeDelay);
							goto case 1;
						}
						Application.LoadLevelAdditive(_003C14_003Ascope91_003E._003C91_003Aprefix_003E);
						goto IL_0139;
					}
					Logger.Log("Application.LoadLevelAdditive " + _003C14_003Ascope91_003E._003C91_003Aprefix_003E);
					Application.LoadLevelAdditive(_003C14_003Ascope91_003E._003C91_003Aprefix_003E);
					_0024current = 0;
					_0024PC = 3;
					break;
				case 1:
					if (!_003C14_003Ascope92_003E._003C92_003Aasync_003E.isDone)
					{
						_0024current = 0;
						_0024PC = 1;
						break;
					}
					goto IL_0139;
				case 2:
					_003C14_003Ascope90_003E._003C90_003Adong_003E.m_Loaded = true;
					goto IL_01ba;
				case 3:
					_003C14_003Ascope90_003E._003C90_003Adong_003E.m_Loaded = true;
					goto IL_01ba;
				case 4:
					ms_IsLoading = false;
					_ = 73;
					_003C14_003Ascope93_003E = new _003C_003Ec__CompilerGenerated92();
					_003C14_003Ascope93_003E._003C93_003AterrainGO_003E = GameObject.Find(GetPrefix(_003C14_003Ax_003E, _003C14_003Ay_003E) + "/" + GetPrefix("Terrain_", _003C14_003Ax_003E, _003C14_003Ay_003E));
					if ((bool)_003C14_003Ascope93_003E._003C93_003AterrainGO_003E)
					{
						_003C14_003Ascope90_003E._003C90_003Adong_003E.m_Terrain = (Terrain)_003C14_003Ascope93_003E._003C93_003AterrainGO_003E.GetComponent(typeof(Terrain));
					}
					_ = 74;
					_003C14_003Ascope94_003E = new _003C_003Ec__CompilerGenerated93();
					_003C14_003Ascope94_003E._003C94_003Ayi_003E = Mathf.Max(_003C14_003Ay_003E - 1, 0);
					while (_003C14_003Ascope94_003E._003C94_003Ayi_003E < Mathf.Min(_003C14_003Ay_003E + 2, 16))
					{
						_ = 75;
						_003C14_003Ascope95_003E = new _003C_003Ec__CompilerGenerated94();
						_003C14_003Ascope95_003E._003C95_003Axi_003E = Mathf.Max(_003C14_003Ax_003E - 1, 0);
						while (_003C14_003Ascope95_003E._003C95_003Axi_003E < Mathf.Min(_003C14_003Ax_003E + 2, 16))
						{
							_ = 76;
							_003C14_003Ascope96_003E = new _003C_003Ec__CompilerGenerated95();
							_003C14_003Ascope96_003E._003C96_003Ad_003E = m_Dongs[16 * _003C14_003Ascope94_003E._003C94_003Ayi_003E + _003C14_003Ascope95_003E._003C95_003Axi_003E];
							if ((bool)_003C14_003Ascope96_003E._003C96_003Ad_003E.m_Terrain)
							{
								_ = 77;
								_003C14_003Ascope97_003E = new _003C_003Ec__CompilerGenerated96();
								_003C14_003Ascope97_003E._003C97_003Aleft_003E = _003C14_003A_003C_003ETHIS_003E.GetLoadedTerrain(_003C14_003Ascope95_003E._003C95_003Axi_003E - 1, _003C14_003Ascope94_003E._003C94_003Ayi_003E);
								_ = 78;
								_003C14_003Ascope98_003E = new _003C_003Ec__CompilerGenerated97();
								_003C14_003Ascope98_003E._003C98_003Aright_003E = _003C14_003A_003C_003ETHIS_003E.GetLoadedTerrain(_003C14_003Ascope95_003E._003C95_003Axi_003E + 1, _003C14_003Ascope94_003E._003C94_003Ayi_003E);
								_ = 79;
								_003C14_003Ascope99_003E = new _003C_003Ec__CompilerGenerated98();
								_003C14_003Ascope99_003E._003C99_003Atop_003E = _003C14_003A_003C_003ETHIS_003E.GetLoadedTerrain(_003C14_003Ascope95_003E._003C95_003Axi_003E, _003C14_003Ascope94_003E._003C94_003Ayi_003E + 1);
								_ = 80;
								_003C14_003Ascope100_003E = new _003C_003Ec__CompilerGenerated99();
								_003C14_003Ascope100_003E._003C100_003Abottom_003E = _003C14_003A_003C_003ETHIS_003E.GetLoadedTerrain(_003C14_003Ascope95_003E._003C95_003Axi_003E, _003C14_003Ascope94_003E._003C94_003Ayi_003E - 1);
								_003C14_003Ascope96_003E._003C96_003Ad_003E.m_Terrain.SetNeighbors(_003C14_003Ascope97_003E._003C97_003Aleft_003E, _003C14_003Ascope99_003E._003C99_003Atop_003E, _003C14_003Ascope98_003E._003C98_003Aright_003E, _003C14_003Ascope100_003E._003C100_003Abottom_003E);
							}
							_003C14_003Ascope95_003E._003C95_003Axi_003E++;
						}
						_003C14_003Ascope94_003E._003C94_003Ayi_003E++;
					}
					Logger.Log("End Loading" + _003C14_003Ax_003E + " x " + _003C14_003Ay_003E);
					_0024PC = -1;
					goto default;
				default:
					{
						return false;
					}
					IL_01ba:
					_0024current = _003C14_003A_003C_003ETHIS_003E.StartCoroutine(_003C14_003A_003C_003ETHIS_003E.LoadEnvSound(_003C14_003Ax_003E, _003C14_003Ay_003E));
					_0024PC = 4;
					break;
					IL_0139:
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
	private class _003C_003Ec__CompilerGenerated14 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated100
		{
			internal Dong _003C101_003Adong_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated101
		{
			internal string _003C102_003Aprefix_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated102
		{
			internal string _003C103_003AlocalName_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated103
		{
			internal AsynchronousOperation _003C104_003Aasync_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated104
		{
			internal GameObject _003C105_003AterrainGO_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated105
		{
			internal int _003C106_003Ayi_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated106
		{
			internal int _003C107_003Axi_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated107
		{
			internal Dong _003C108_003Ad_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated108
		{
			internal Terrain _003C109_003Aleft_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated109
		{
			internal Terrain _003C110_003Aright_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated110
		{
			internal Terrain _003C111_003Atop_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated111
		{
			internal Terrain _003C112_003Abottom_003E;
		}

		internal string _003C15_003AaddName_003E;

		internal int _003C15_003Ay_003E;

		internal int _003C15_003Ax_003E;

		internal DongLoader _003C15_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated102 _003C15_003Ascope103_003E;

		internal _003C_003Ec__CompilerGenerated109 _003C15_003Ascope110_003E;

		internal _003C_003Ec__CompilerGenerated103 _003C15_003Ascope104_003E;

		internal _003C_003Ec__CompilerGenerated100 _003C15_003Ascope101_003E;

		internal _003C_003Ec__CompilerGenerated106 _003C15_003Ascope107_003E;

		internal _003C_003Ec__CompilerGenerated104 _003C15_003Ascope105_003E;

		internal _003C_003Ec__CompilerGenerated110 _003C15_003Ascope111_003E;

		internal _003C_003Ec__CompilerGenerated108 _003C15_003Ascope109_003E;

		internal _003C_003Ec__CompilerGenerated101 _003C15_003Ascope102_003E;

		internal _003C_003Ec__CompilerGenerated107 _003C15_003Ascope108_003E;

		internal _003C_003Ec__CompilerGenerated105 _003C15_003Ascope106_003E;

		internal _003C_003Ec__CompilerGenerated111 _003C15_003Ascope112_003E;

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

		public _003C_003Ec__CompilerGenerated14(int _0024PC, DongLoader parent)
		{
			this._0024PC = _0024PC;
			_003C15_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C15_003AaddName_003E = string.Copy(localized.attachFolderNameStr[(int)localized.local]);
					ms_IsLoading = true;
					_ = 81;
					_003C15_003Ascope101_003E = new _003C_003Ec__CompilerGenerated100();
					_003C15_003Ascope101_003E._003C101_003Adong_003E = m_Dongs[16 * _003C15_003Ay_003E + _003C15_003Ax_003E];
					_ = 82;
					_003C15_003Ascope102_003E = new _003C_003Ec__CompilerGenerated101();
					_003C15_003Ascope102_003E._003C102_003Aprefix_003E = GetPrefix("Map" + _003C15_003AaddName_003E, _003C15_003Ax_003E, _003C15_003Ay_003E);
					if (AssetLoader.UseWWW())
					{
						_ = 83;
						_003C15_003Ascope103_003E = new _003C_003Ec__CompilerGenerated102();
						_003C15_003Ascope103_003E._003C103_003AlocalName_003E = AssetLoader.GetLocalMapWWWName(GetPrefix(_003C15_003Ax_003E, _003C15_003Ay_003E));
						if (_003C15_003Ascope103_003E._003C103_003AlocalName_003E == null)
						{
							_003C15_003Ascope102_003E._003C102_003Aprefix_003E = GetPrefix(_003C15_003Ax_003E, _003C15_003Ay_003E);
							_003C15_003AaddName_003E = "_";
						}
					}
					Debug.Log("Begin Loading " + _003C15_003Ascope102_003E._003C102_003Aprefix_003E);
					if (AssetLoader.UseWWW())
					{
						if (AssetLoader.kThreadedLoading)
						{
							_ = 84;
							_003C15_003Ascope104_003E = new _003C_003Ec__CompilerGenerated103();
							_003C15_003Ascope104_003E._003C104_003Aasync_003E = Compat25.LoadLevelAdditiveAsynchronous(_003C15_003Ascope102_003E._003C102_003Aprefix_003E, 0, m_LateAwakeDelay);
							goto case 1;
						}
						Application.LoadLevelAdditive(_003C15_003Ascope102_003E._003C102_003Aprefix_003E);
						goto IL_01b2;
					}
					Logger.Log("Application.LoadLevelAdditive " + _003C15_003Ascope102_003E._003C102_003Aprefix_003E);
					Application.LoadLevelAdditive(_003C15_003Ascope102_003E._003C102_003Aprefix_003E);
					_0024current = 0;
					_0024PC = 3;
					break;
				case 1:
					if (!_003C15_003Ascope104_003E._003C104_003Aasync_003E.isDone)
					{
						_0024current = 0;
						_0024PC = 1;
						break;
					}
					goto IL_01b2;
				case 2:
					_003C15_003Ascope101_003E._003C101_003Adong_003E.m_Loaded = true;
					goto IL_0233;
				case 3:
					_003C15_003Ascope101_003E._003C101_003Adong_003E.m_Loaded = true;
					goto IL_0233;
				case 4:
					ms_IsLoading = false;
					_ = 85;
					_003C15_003Ascope105_003E = new _003C_003Ec__CompilerGenerated104();
					_003C15_003Ascope105_003E._003C105_003AterrainGO_003E = GameObject.Find(GetPrefix("Map" + _003C15_003AaddName_003E, _003C15_003Ax_003E, _003C15_003Ay_003E) + "/" + GetPrefix("Terrain" + _003C15_003AaddName_003E, _003C15_003Ax_003E, _003C15_003Ay_003E));
					if ((bool)_003C15_003Ascope105_003E._003C105_003AterrainGO_003E)
					{
						_003C15_003Ascope101_003E._003C101_003Adong_003E.m_Terrain = (Terrain)_003C15_003Ascope105_003E._003C105_003AterrainGO_003E.GetComponent(typeof(Terrain));
					}
					_ = 86;
					_003C15_003Ascope106_003E = new _003C_003Ec__CompilerGenerated105();
					_003C15_003Ascope106_003E._003C106_003Ayi_003E = Mathf.Max(_003C15_003Ay_003E - 1, 0);
					while (_003C15_003Ascope106_003E._003C106_003Ayi_003E < Mathf.Min(_003C15_003Ay_003E + 2, 16))
					{
						_ = 87;
						_003C15_003Ascope107_003E = new _003C_003Ec__CompilerGenerated106();
						_003C15_003Ascope107_003E._003C107_003Axi_003E = Mathf.Max(_003C15_003Ax_003E - 1, 0);
						while (_003C15_003Ascope107_003E._003C107_003Axi_003E < Mathf.Min(_003C15_003Ax_003E + 2, 16))
						{
							_ = 88;
							_003C15_003Ascope108_003E = new _003C_003Ec__CompilerGenerated107();
							_003C15_003Ascope108_003E._003C108_003Ad_003E = m_Dongs[16 * _003C15_003Ascope106_003E._003C106_003Ayi_003E + _003C15_003Ascope107_003E._003C107_003Axi_003E];
							if ((bool)_003C15_003Ascope108_003E._003C108_003Ad_003E.m_Terrain)
							{
								_ = 89;
								_003C15_003Ascope109_003E = new _003C_003Ec__CompilerGenerated108();
								_003C15_003Ascope109_003E._003C109_003Aleft_003E = _003C15_003A_003C_003ETHIS_003E.GetLoadedTerrain(_003C15_003Ascope107_003E._003C107_003Axi_003E - 1, _003C15_003Ascope106_003E._003C106_003Ayi_003E);
								_ = 90;
								_003C15_003Ascope110_003E = new _003C_003Ec__CompilerGenerated109();
								_003C15_003Ascope110_003E._003C110_003Aright_003E = _003C15_003A_003C_003ETHIS_003E.GetLoadedTerrain(_003C15_003Ascope107_003E._003C107_003Axi_003E + 1, _003C15_003Ascope106_003E._003C106_003Ayi_003E);
								_ = 91;
								_003C15_003Ascope111_003E = new _003C_003Ec__CompilerGenerated110();
								_003C15_003Ascope111_003E._003C111_003Atop_003E = _003C15_003A_003C_003ETHIS_003E.GetLoadedTerrain(_003C15_003Ascope107_003E._003C107_003Axi_003E, _003C15_003Ascope106_003E._003C106_003Ayi_003E + 1);
								_ = 92;
								_003C15_003Ascope112_003E = new _003C_003Ec__CompilerGenerated111();
								_003C15_003Ascope112_003E._003C112_003Abottom_003E = _003C15_003A_003C_003ETHIS_003E.GetLoadedTerrain(_003C15_003Ascope107_003E._003C107_003Axi_003E, _003C15_003Ascope106_003E._003C106_003Ayi_003E - 1);
								_003C15_003Ascope108_003E._003C108_003Ad_003E.m_Terrain.SetNeighbors(_003C15_003Ascope109_003E._003C109_003Aleft_003E, _003C15_003Ascope111_003E._003C111_003Atop_003E, _003C15_003Ascope110_003E._003C110_003Aright_003E, _003C15_003Ascope112_003E._003C112_003Abottom_003E);
							}
							_003C15_003Ascope107_003E._003C107_003Axi_003E++;
						}
						_003C15_003Ascope106_003E._003C106_003Ayi_003E++;
					}
					Logger.Log("End Loading" + _003C15_003Ax_003E + " x " + _003C15_003Ay_003E);
					_0024PC = -1;
					goto default;
				default:
					{
						return false;
					}
					IL_0233:
					_0024current = _003C15_003A_003C_003ETHIS_003E.StartCoroutine(_003C15_003A_003C_003ETHIS_003E.LoadEnvSound(_003C15_003Ax_003E, _003C15_003Ay_003E));
					_0024PC = 4;
					break;
					IL_01b2:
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
	private class _003C_003Ec__CompilerGenerated15 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated112
		{
			internal AssetLoader.ResultHolder _003C113_003Arh_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated113
		{
			internal EnviroSoundScript _003C114_003Ascript_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated114
		{
			internal GameObject _003C115_003Asound_root_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated115
		{
			internal GameObject _003C116_003Adong_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated116
		{
			internal AssetLoader.ResultHolder _003C117_003Arhsound_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated117
		{
			internal EvSound[] _003C118_003A_0024s_32_003E;

			internal int _003C118_003A_0024s_33_003E;

			internal int _003C118_003A_0024s_34_003E;

			internal EvSound _003C118_003Asnd_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated118
		{
			internal GameObject _003C119_003Ago_003E;
		}

		internal int _003C16_003Ax_003E;

		internal int _003C16_003Ay_003E;

		internal string _003C16_003Aname_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated118 _003C16_003Ascope119_003E;

		internal _003C_003Ec__CompilerGenerated117 _003C16_003Ascope118_003E;

		internal _003C_003Ec__CompilerGenerated116 _003C16_003Ascope117_003E;

		internal _003C_003Ec__CompilerGenerated112 _003C16_003Ascope113_003E;

		internal _003C_003Ec__CompilerGenerated115 _003C16_003Ascope116_003E;

		internal _003C_003Ec__CompilerGenerated114 _003C16_003Ascope115_003E;

		internal _003C_003Ec__CompilerGenerated113 _003C16_003Ascope114_003E;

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

		public _003C_003Ec__CompilerGenerated15(int _0024PC)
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
					_003C16_003Aname_003E = "EvSound/" + localized.attachStr[(int)localized.local] + "Sound_" + _003C16_003Ax_003E.ToString("00") + "_" + _003C16_003Ay_003E.ToString("00") + ".asset";
					_ = 93;
					_003C16_003Ascope113_003E = new _003C_003Ec__CompilerGenerated112();
					_003C16_003Ascope113_003E._003C113_003Arh_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad(_003C16_003Aname_003E, typeof(EnviroSoundScript), _003C16_003Ascope113_003E._003C113_003Arh_003E);
					_0024PC = 1;
					break;
				case 1:
					if (!_003C16_003Ascope113_003E._003C113_003Arh_003E.result)
					{
						goto IL_04c6;
					}
					_ = 94;
					_003C16_003Ascope114_003E = new _003C_003Ec__CompilerGenerated113();
					_003C16_003Ascope114_003E._003C114_003Ascript_003E = (EnviroSoundScript)_003C16_003Ascope113_003E._003C113_003Arh_003E.result;
					_ = 95;
					_003C16_003Ascope115_003E = new _003C_003Ec__CompilerGenerated114();
					_003C16_003Ascope115_003E._003C115_003Asound_root_003E = new GameObject("EvSoundRoot");
					_ = 96;
					_003C16_003Ascope116_003E = new _003C_003Ec__CompilerGenerated115();
					_003C16_003Ascope116_003E._003C116_003Adong_003E = GameObject.Find(GetPrefix(_003C16_003Ax_003E, _003C16_003Ay_003E));
					if (_003C16_003Ascope116_003E._003C116_003Adong_003E == null)
					{
						Debug.Log("Dong Object Sound SFX Load Error : " + _003C16_003Ax_003E + "x" + _003C16_003Ay_003E);
						UnityEngine.Object.Destroy(_003C16_003Ascope115_003E._003C115_003Asound_root_003E);
						_0024PC = -1;
						goto default;
					}
					_003C16_003Ascope115_003E._003C115_003Asound_root_003E.transform.parent = _003C16_003Ascope116_003E._003C116_003Adong_003E.transform;
					_ = 97;
					_003C16_003Ascope117_003E = new _003C_003Ec__CompilerGenerated116();
					_003C16_003Ascope117_003E._003C117_003Arhsound_003E = new AssetLoader.ResultHolder();
					_ = 98;
					_003C16_003Ascope118_003E = new _003C_003Ec__CompilerGenerated117();
					_003C16_003Ascope118_003E._003C118_003A_0024s_32_003E = _003C16_003Ascope114_003E._003C114_003Ascript_003E.EvSoundArray;
					_003C16_003Ascope118_003E._003C118_003A_0024s_34_003E = _003C16_003Ascope118_003E._003C118_003A_0024s_32_003E.Length;
					_003C16_003Ascope118_003E._003C118_003A_0024s_33_003E = 0;
					goto IL_04ab;
				case 2:
					if ((bool)_003C16_003Ascope117_003E._003C117_003Arhsound_003E.result)
					{
						if (_003C16_003Ascope115_003E._003C115_003Asound_root_003E == null)
						{
							_0024PC = -1;
							goto default;
						}
						_ = 99;
						_003C16_003Ascope119_003E = new _003C_003Ec__CompilerGenerated118();
						_003C16_003Ascope119_003E._003C119_003Ago_003E = new GameObject("EnviroSound " + _003C16_003Ascope118_003E._003C118_003Asnd_003E.FileName);
						_003C16_003Ascope119_003E._003C119_003Ago_003E.tag = "EnviroSound";
						_003C16_003Ascope119_003E._003C119_003Ago_003E.AddComponent(typeof(AudioSource));
						_003C16_003Ascope119_003E._003C119_003Ago_003E.GetComponent<AudioSource>().playOnAwake = false;
						_003C16_003Ascope119_003E._003C119_003Ago_003E.GetComponent<AudioSource>().loop = true;
						_003C16_003Ascope119_003E._003C119_003Ago_003E.AddComponent(typeof(SoundLoopManager));
						_003C16_003Ascope119_003E._003C119_003Ago_003E.transform.position = _003C16_003Ascope118_003E._003C118_003Asnd_003E.Position;
						_003C16_003Ascope119_003E._003C119_003Ago_003E.GetComponent<AudioSource>().volume = cnOption.soundOption.GetAmbientVolume();
						Compat25.SetRolloffFactor(_003C16_003Ascope119_003E._003C119_003Ago_003E.GetComponent<AudioSource>(), 0.4f);
						_003C16_003Ascope119_003E._003C119_003Ago_003E.GetComponent<AudioSource>().clip = (AudioClip)_003C16_003Ascope117_003E._003C117_003Arhsound_003E.result;
						_003C16_003Ascope119_003E._003C119_003Ago_003E.transform.parent = _003C16_003Ascope115_003E._003C115_003Asound_root_003E.transform;
						Compat25.SetRolloffFactor(_003C16_003Ascope119_003E._003C119_003Ago_003E.GetComponent<AudioSource>(), 0.4f);
					}
					_003C16_003Ascope118_003E._003C118_003A_0024s_33_003E++;
					goto IL_04ab;
				default:
					{
						return false;
					}
					IL_04c6:
					_0024PC = -1;
					goto default;
					IL_04ab:
					if (_003C16_003Ascope118_003E._003C118_003A_0024s_33_003E < _003C16_003Ascope118_003E._003C118_003A_0024s_34_003E)
					{
						_003C16_003Ascope118_003E._003C118_003Asnd_003E = _003C16_003Ascope118_003E._003C118_003A_0024s_32_003E[_003C16_003Ascope118_003E._003C118_003A_0024s_33_003E];
						_003C16_003Ascope117_003E._003C117_003Arhsound_003E.result = null;
						_0024current = AssetLoader.RequestLoad("Enviro Sound/" + _003C16_003Ascope118_003E._003C118_003Asnd_003E.FileName, typeof(AudioClip), _003C16_003Ascope117_003E._003C117_003Arhsound_003E);
						_0024PC = 2;
						break;
					}
					goto IL_04c6;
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
	private class _003C_003Ec__CompilerGenerated16 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated119
		{
			internal Dong _003C120_003Adong_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated120
		{
			internal GameObject _003C121_003Aroot_003E;
		}

		internal int _003C17_003Ay_003E;

		internal int _003C17_003Ax_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated120 _003C17_003Ascope121_003E;

		internal _003C_003Ec__CompilerGenerated119 _003C17_003Ascope120_003E;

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

		public _003C_003Ec__CompilerGenerated16(int _0024PC)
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
					m_IsUnloading++;
					_ = 100;
					_003C17_003Ascope120_003E = new _003C_003Ec__CompilerGenerated119();
					_003C17_003Ascope120_003E._003C120_003Adong_003E = m_Dongs[16 * _003C17_003Ay_003E + _003C17_003Ax_003E];
					_003C17_003Ascope120_003E._003C120_003Adong_003E.m_Loaded = false;
					_003C17_003Ascope120_003E._003C120_003Adong_003E.m_Terrain = null;
					_ = 101;
					_003C17_003Ascope121_003E = new _003C_003Ec__CompilerGenerated120();
					_003C17_003Ascope121_003E._003C121_003Aroot_003E = GameObject.Find(GetPrefix(_003C17_003Ax_003E, _003C17_003Ay_003E));
					if (_003C17_003Ascope121_003E._003C121_003Aroot_003E != null)
					{
						UnityEngine.Object.Destroy(_003C17_003Ascope121_003E._003C121_003Aroot_003E);
					}
					else
					{
						Debug.Log("Didn't find:" + GetPrefix(_003C17_003Ax_003E, _003C17_003Ay_003E));
					}
					_0024current = 0;
					_0024PC = 1;
					return true;
				case 1:
					m_DongsUnloadedSinceLastAssetUnload++;
					m_IsUnloading--;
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
	private class _003C_003Ec__CompilerGenerated17 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated121
		{
			internal AsynchronousOperation _003C122_003Aop_003E;
		}

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated121 _003C18_003Ascope122_003E;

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

		public _003C_003Ec__CompilerGenerated17(int _0024PC)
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
					if (!AssetLoader.UseWWW())
					{
						_0024PC = -1;
						break;
					}
					m_IsUnloading++;
					_ = 102;
					_003C18_003Ascope122_003E = new _003C_003Ec__CompilerGenerated121();
					_003C18_003Ascope122_003E._003C122_003Aop_003E = Compat25.GarbageCollectAssets(-1);
					goto case 1;
				case 1:
					if (!_003C18_003Ascope122_003E._003C122_003Aop_003E.isDone)
					{
						_0024current = 0;
						_0024PC = 1;
						return true;
					}
					m_DongsUnloadedSinceLastAssetUnload = 0;
					m_IsUnloading--;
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
	private class _003C_003Ec__CompilerGenerated18 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated122
		{
			internal AsynchronousOperation _003C123_003Aop_003E;
		}

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated122 _003C19_003Ascope123_003E;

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

		public _003C_003Ec__CompilerGenerated18(int _0024PC)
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
					if (!AssetLoader.UseWWW() || m_IsUnloading != 0)
					{
						_0024PC = -1;
						break;
					}
					_ = 103;
					_003C19_003Ascope123_003E = new _003C_003Ec__CompilerGenerated122();
					_003C19_003Ascope123_003E._003C123_003Aop_003E = Compat25.GarbageCollectAssets(-1);
					goto case 1;
				case 1:
					if (!_003C19_003Ascope123_003E._003C123_003Aop_003E.isDone)
					{
						_0024current = 0;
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

	private const float m_LoadDistance = 280f;

	private const float m_UnloadDistance = 340f;

	private const float m_GridSize = 512f;

	private const int m_DongCountX = 16;

	private const int m_DongCountY = 16;

	public static DongLoader ms_Singleton;

	private static bool ms_IsLoading;

	private static int m_IsUnloading;

	private static int m_LateAwakeDelay;

	private static int m_LastGridPositionX;

	private static int m_LastGridPositionY;

	private static int m_DongsUnloadedSinceLastAssetUnload;

	private static ZoneType ms_ZoneType;

	private static Vector3 m_PreloadPosition;

	private static Dong[] m_Dongs;

	private static int m_IsReadyForPlay;

	public static float GridSize => 512f;

	public static int DongCountX => 16;

	public static int DongCountY => 16;

	static DongLoader()
	{
		ms_IsLoading = false;
		m_IsUnloading = 0;
		m_LateAwakeDelay = 5;
		m_LastGridPositionX = 0;
		m_LastGridPositionY = 0;
		m_DongsUnloadedSinceLastAssetUnload = 0;
		ms_ZoneType = ZoneType.TutorialZone;
		m_PreloadPosition = new Vector3(6912f, 1792f);
		m_PreloadPosition = m_PreloadPosition;
		m_Dongs = new Dong[256];
		m_IsReadyForPlay = -1;
	}

	public static void SetDongColors(int x, int y, Color fogIn, Color skyIn, Color lightIn, float fogDepthIn)
	{
		if (x >= 0 && y >= 0 && x < 16 && y < 16)
		{
			Dong dong = m_Dongs[x + 16 * y];
			dong.m_Fog = fogIn;
			dong.m_Sky = skyIn;
			dong.m_Light = lightIn;
			dong.m_FogDepth = fogDepthIn;
			dong.m_DidSetupColors = true;
		}
	}

	public static void GabageCollect()
	{
		ms_Singleton.StartCoroutine(ms_Singleton.PerformGarbageCollect2());
	}

	private static bool HasDongColors(int x, int y)
	{
		if (x >= 0 && y >= 0 && x < 16 && y < 16)
		{
			return m_Dongs[x + 16 * y].m_DidSetupColors;
		}
		return false;
	}

	public static void GetPositionColor(Vector3 pos, out Color fogOut, out Color skyOut, out Color lightOut, out float fogDepthOut)
	{
		float num = pos.x / 512f - 0.5f;
		float num2 = pos.z / 512f - 0.5f;
		int num3 = (int)Mathf.Floor(num);
		int num4 = num3 + 1;
		int num5 = (int)Mathf.Floor(num2);
		int num6 = num5 + 1;
		float num7 = Mathf.Clamp01((num - (float)num3 - 0.25f) * 2f);
		float num8 = Mathf.Clamp01((num2 - (float)num5 - 0.25f) * 2f);
		fogDepthOut = 0f;
		fogOut = Color.black;
		skyOut = Color.black;
		lightOut = Color.black;
		float num9 = 0f;
		if (HasDongColors(num3, num5))
		{
			float num10 = (1f - num7) * (1f - num8);
			Dong dong = m_Dongs[num3 + 16 * num5];
			fogOut += num10 * dong.m_Fog;
			skyOut += num10 * dong.m_Sky;
			lightOut += num10 * dong.m_Light;
			fogDepthOut += num10 * dong.m_FogDepth;
			num9 += num10;
		}
		if (HasDongColors(num4, num5))
		{
			float num11 = num7 * (1f - num8);
			Dong dong2 = m_Dongs[num4 + 16 * num5];
			fogOut += num11 * dong2.m_Fog;
			skyOut += num11 * dong2.m_Sky;
			lightOut += num11 * dong2.m_Light;
			fogDepthOut += num11 * dong2.m_FogDepth;
			num9 += num11;
		}
		if (HasDongColors(num3, num6))
		{
			float num12 = (1f - num7) * num8;
			Dong dong3 = m_Dongs[num3 + 16 * num6];
			fogOut += num12 * dong3.m_Fog;
			skyOut += num12 * dong3.m_Sky;
			lightOut += num12 * dong3.m_Light;
			fogDepthOut += num12 * dong3.m_FogDepth;
			num9 += num12;
		}
		if (HasDongColors(num4, num6))
		{
			float num13 = num7 * num8;
			Dong dong4 = m_Dongs[num4 + 16 * num6];
			fogOut += num13 * dong4.m_Fog;
			skyOut += num13 * dong4.m_Sky;
			lightOut += num13 * dong4.m_Light;
			fogDepthOut += num13 * dong4.m_FogDepth;
			num9 += num13;
		}
		if (num9 > 0f)
		{
			fogOut *= 1f / num9;
			skyOut *= 1f / num9;
			lightOut *= 1f / num9;
			fogDepthOut *= 1f / num9;
			fogDepthOut = Mathf.Max(0.5f, fogDepthOut);
		}
		else
		{
			fogDepthOut = 0f;
			skyOut = Color.white;
			lightOut = Color.white;
		}
	}

	public static string GetPrefix(string prefix, int x, int y)
	{
		string text = prefix;
		if (x < 10)
		{
			text += "0";
		}
		text += x;
		text += "_";
		if (y < 10)
		{
			text += "0";
		}
		return text + y;
	}

	public static string GetPrefix(int x, int y)
	{
		return GetPrefix("Map_", x, y);
	}

	private IEnumerator PreloadDong(int x, int y)
	{
		_ = 64;
		_003C_003Ec__CompilerGenerated13 obj = new _003C_003Ec__CompilerGenerated13(0, this);
		obj._003C14_003Ax_003E = x;
		obj._003C14_003Ay_003E = y;
		return obj;
	}

	private IEnumerator PreloadDongLocal(int x, int y)
	{
		_ = 65;
		_003C_003Ec__CompilerGenerated14 obj = new _003C_003Ec__CompilerGenerated14(0, this);
		obj._003C15_003Ay_003E = y;
		obj._003C15_003Ax_003E = x;
		return obj;
	}

	private IEnumerator LoadEnvSound(int x, int y)
	{
		_ = 66;
		_003C_003Ec__CompilerGenerated15 obj = new _003C_003Ec__CompilerGenerated15(0);
		obj._003C16_003Ax_003E = x;
		obj._003C16_003Ay_003E = y;
		return obj;
	}

	private bool TryPreloadDong(int x, int y)
	{
		bool flag = false;
		if (ms_IsLoading)
		{
			Debug.Log("TryPreloadDong ms_IsLoading " + ms_IsLoading);
			return false;
		}
		Dong dong = m_Dongs[16 * y + x];
		if (!dong.m_IsLoadable)
		{
			Debug.Log("TryPreloadDong m_IsLoadable " + dong.m_IsLoadable);
			return false;
		}
		if (AssetLoader.UseWWW() ? true : false)
		{
			if (!AssetLoader.IsFullLoaded())
			{
				Debug.Log("AssetLoader.IsFullLoaded() faile " + GetPrefix("Map_", x, y));
				return false;
			}
			for (int i = Mathf.Max(y - 1, 0); i < Mathf.Min(y + 2, 16); i++)
			{
				for (int j = Mathf.Max(x - 1, 0); j < Mathf.Min(x + 2, 16); j++)
				{
					if (m_Dongs[16 * i + j].m_IsLoadable && !AssetLoader.IsWWWLoaded(GetPrefix(j, i) + ".unity3d"))
					{
						return false;
					}
				}
			}
		}
		else if (!Application.CanStreamedLevelBeLoaded(GetPrefix(x, y)))
		{
			Debug.LogError("Can't load " + GetPrefix(x, y));
			return false;
		}
		Logger.Log("Start load coroutine2 " + x + " " + y);
		StartCoroutine(PreloadDong(x, y));
		return true;
	}

	private IEnumerator UnloadDong(int x, int y)
	{
		_ = 67;
		_003C_003Ec__CompilerGenerated16 obj = new _003C_003Ec__CompilerGenerated16(0);
		obj._003C17_003Ay_003E = y;
		obj._003C17_003Ax_003E = x;
		return obj;
	}

	private IEnumerator PerformGarbageCollect()
	{
		_ = 68;
		_003C_003Ec__CompilerGenerated17 obj = new _003C_003Ec__CompilerGenerated17(0);
		return obj;
	}

	private IEnumerator PerformGarbageCollect2()
	{
		_ = 69;
		_003C_003Ec__CompilerGenerated18 obj = new _003C_003Ec__CompilerGenerated18(0);
		return obj;
	}

	private void Awake()
	{
		m_Dongs = new Dong[256];
		for (int i = 0; i < m_Dongs.Length; i++)
		{
			m_Dongs[i] = new Dong();
		}
		ms_Singleton = this;
	}

	public static bool IsReadyForPlay()
	{
		return m_IsReadyForPlay == 1;
	}

	public static void LoadPosition(Vector3 position)
	{
		Debug.Log("LoadPosition :" + position);
		int num = Mathf.FloorToInt(position.x / 512f);
		int num2 = Mathf.FloorToInt(position.z / 512f);
		if (CachingManifest.singleton.IsTutorialZone(num, num2))
		{
			ms_ZoneType = ZoneType.TutorialZone;
		}
		else if (CachingManifest.singleton.IsFreeZone(num, num2))
		{
			AssetLoader.ms_LoadFreezone = true;
			ms_ZoneType = ZoneType.FreeZone;
		}
		else if (CachingManifest.singleton.IsPaidZone(num, num2))
		{
			AssetLoader.ms_LoadFreezone = true;
			AssetLoader.ms_LoadPayzone = true;
			ms_ZoneType = ZoneType.PaidZone;
		}
		else
		{
			Logger.LogError("Dong " + num + " x " + num2 + " not found in manifest");
		}
		for (int i = 0; i < 16; i++)
		{
			for (int j = 0; j < 16; j++)
			{
				Dong dong = m_Dongs[16 * i + j];
				dong.m_IsLoadable = CachingManifest.singleton.HasDongInZoneType(j, i, ms_ZoneType);
			}
		}
		m_IsReadyForPlay = 0;
		ResourceLocator.SetPosition(position);
		ms_Singleton.UpdatePosition(position);
	}

	private float GetSqrDistance(Vector3 position, int x, int y)
	{
		float num = (float)x * 512f;
		float num2 = (float)(x + 1) * 512f;
		float num3 = (float)y * 512f;
		float num4 = (float)(y + 1) * 512f;
		float num5 = 0f;
		float num6 = 0f;
		if (position.x < num)
		{
			num5 = Mathf.Abs(num - position.x);
		}
		else if (position.x > num2)
		{
			num5 = Mathf.Abs(num2 - position.x);
		}
		if (position.z < num3)
		{
			num6 = Mathf.Abs(num3 - position.z);
		}
		else if (position.z > num4)
		{
			num6 = Mathf.Abs(num4 - position.z);
		}
		return num5 * num5 + num6 * num6;
	}

	private void Update()
	{
		Combiner.ms_CombineMeshesTime = 0f;
		int num = Mathf.FloorToInt(m_PreloadPosition.x / 512f);
		int num2 = Mathf.FloorToInt(m_PreloadPosition.z / 512f);
		if (m_IsReadyForPlay == 1)
		{
			GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
			if (gameObject != null)
			{
				Vector3 position = gameObject.transform.position;
				num = Mathf.FloorToInt(position.x / 512f);
				num2 = Mathf.FloorToInt(position.z / 512f);
				ResourceLocator.SetPosition(position);
				UpdatePosition(position);
				if ((m_LastGridPositionX != num || m_LastGridPositionY != num2) && m_DongsUnloadedSinceLastAssetUnload != 0)
				{
					StartCoroutine(PerformGarbageCollect());
				}
			}
			else
			{
				UnloadAllDongs();
				if (m_DongsUnloadedSinceLastAssetUnload != 0 && m_IsUnloading == 0)
				{
					StartCoroutine(PerformGarbageCollect());
				}
			}
		}
		else if (m_IsReadyForPlay == 0)
		{
			UpdatePosition(m_PreloadPosition);
			bool flag = true;
			float num3 = 78400f;
			for (int i = Mathf.Max(num2 - 1, 0); i < Mathf.Min(num2 + 2, 16); i++)
			{
				for (int j = Mathf.Max(num - 1, 0); j < Mathf.Min(num + 2, 16); j++)
				{
					Dong dong = m_Dongs[16 * i + j];
					if (!dong.m_Loaded && dong.m_IsLoadable)
					{
						float sqrDistance = GetSqrDistance(m_PreloadPosition, j, i);
						if (sqrDistance < num3)
						{
							flag = false;
						}
					}
				}
			}
			if (flag)
			{
				StartCoroutine(PerformGarbageCollect());
				m_IsReadyForPlay = 2;
			}
		}
		else if (m_IsReadyForPlay == 2 && m_IsUnloading == 0)
		{
			m_IsReadyForPlay = 1;
		}
		m_LastGridPositionX = num;
		m_LastGridPositionY = num2;
	}

	public static string GetBestWWWDownloadDong(int[] dongs)
	{
		string text = "";
		float num = float.PositiveInfinity;
		int num2 = -1;
		int y = -1;
		for (int i = 0; i < dongs.Length; i += 2)
		{
			int num3 = dongs[i];
			int num4 = dongs[i + 1];
			float sqrDistance = ms_Singleton.GetSqrDistance(m_PreloadPosition, num3, num4);
			if (sqrDistance < num && !AssetLoader.IsWWWLoaded(GetPrefix(num3, num4) + ".unity3d"))
			{
				num = sqrDistance;
				num2 = num3;
				y = num4;
			}
		}
		if (num2 == -1)
		{
			return null;
		}
		return GetPrefix(num2, y);
	}

	public void UnloadAllDongs()
	{
		if (ms_IsLoading || m_IsUnloading != 0)
		{
			return;
		}
		for (int i = 0; i < 16; i++)
		{
			for (int j = 0; j < 16; j++)
			{
				Dong dong = m_Dongs[16 * i + j];
				if (dong.m_Loaded)
				{
					StartCoroutine(UnloadDong(j, i));
					return;
				}
			}
		}
	}

	public void UpdatePosition(Vector3 position)
	{
		m_PreloadPosition = position;
		if (ms_IsLoading || m_IsUnloading != 0)
		{
			return;
		}
		for (int i = 0; i < 16; i++)
		{
			for (int j = 0; j < 16; j++)
			{
				Dong dong = m_Dongs[16 * i + j];
				if (dong.m_Loaded)
				{
					float sqrDistance = GetSqrDistance(position, j, i);
					if (sqrDistance > 115600f)
					{
						StartCoroutine(UnloadDong(j, i));
						return;
					}
				}
			}
		}
		int num = Mathf.FloorToInt(position.x / 512f);
		int num2 = Mathf.FloorToInt(position.z / 512f);
		float num3 = 78400f;
		int num4 = -1;
		int y = -1;
		for (int k = Mathf.Max(num2 - 1, 0); k < Mathf.Min(num2 + 2, 16); k++)
		{
			for (int l = Mathf.Max(num - 1, 0); l < Mathf.Min(num + 2, 16); l++)
			{
				Dong dong2 = m_Dongs[16 * k + l];
				if (!dong2.m_Loaded && dong2.m_IsLoadable)
				{
					float sqrDistance2 = GetSqrDistance(position, l, k);
					if (sqrDistance2 < num3)
					{
						num3 = sqrDistance2;
						num4 = l;
						y = k;
					}
				}
			}
		}
		if (num4 != -1)
		{
			TryPreloadDong(num4, y);
		}
	}

	private Terrain GetLoadedTerrain(int x, int y)
	{
		if (x >= 0 && x < 16 && y >= 0 && y < 16)
		{
			Dong dong = m_Dongs[16 * y + x];
			if (dong.m_Loaded)
			{
				return dong.m_Terrain;
			}
		}
		return null;
	}
}

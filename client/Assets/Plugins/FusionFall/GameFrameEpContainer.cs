using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class GameFrameEpContainer : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated23 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated135
		{
			internal int _003C136_003AiSize_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated136
		{
			internal int _003C137_003Ai_003E;
		}

		internal ulong _003C24_003ASvrTime_003E;

		internal GameFrameEpContainer _003C24_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated136 _003C24_003Ascope137_003E;

		internal _003C_003Ec__CompilerGenerated135 _003C24_003Ascope136_003E;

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

		public _003C_003Ec__CompilerGenerated23(int _0024PC, GameFrameEpContainer parent)
		{
			this._0024PC = _0024PC;
			_003C24_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C24_003A_003C_003ETHIS_003E.uiServerTime = _003C24_003ASvrTime_003E;
					_ = 125;
					_003C24_003Ascope136_003E = new _003C_003Ec__CompilerGenerated135();
					_003C24_003Ascope136_003E._003C136_003AiSize_003E = _003C24_003A_003C_003ETHIS_003E.epSynchronizers.Count;
					_ = 126;
					_003C24_003Ascope137_003E = new _003C_003Ec__CompilerGenerated136();
					_003C24_003Ascope137_003E._003C137_003Ai_003E = 0;
					goto IL_00de;
				case 1:
					_003C24_003Ascope137_003E._003C137_003Ai_003E++;
					goto IL_00de;
				case 2:
					{
						_0024PC = -1;
						break;
					}
					IL_00de:
					if (_003C24_003Ascope137_003E._003C137_003Ai_003E < _003C24_003Ascope136_003E._003C136_003AiSize_003E)
					{
						if (_003C24_003Ascope137_003E._003C137_003Ai_003E < _003C24_003A_003C_003ETHIS_003E.epSynchronizers.Count)
						{
							((EpSynchronizer)_003C24_003A_003C_003ETHIS_003E.epSynchronizers[_003C24_003Ascope137_003E._003C137_003Ai_003E]).SyncEpElements(_003C24_003ASvrTime_003E);
						}
						_0024current = 0;
						_0024PC = 1;
					}
					else
					{
						_0024current = 0;
						_0024PC = 2;
					}
					return true;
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
	private class _003C_003Ec__CompilerGenerated24 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated137
		{
			internal int _003C138_003AcurrentSwitchIndex_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated138
		{
			internal string _003C139_003Aname_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated139
		{
			internal Transform _003C140_003AepParent_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated140
		{
			internal IEnumerator _003C141_003A_0024s_50_003E;

			internal Transform _003C141_003At_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated141
		{
			internal EpTrigger _003C142_003Aet_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated142
		{
			internal int[] _003C143_003A_0024s_51_003E;

			internal int _003C143_003A_0024s_52_003E;

			internal int _003C143_003A_0024s_53_003E;

			internal int _003C143_003Ai_003E;
		}

		internal int _003C25_003AcurrentRingIndex_003E;

		internal Rect _003C25_003Aarea_003E;

		internal GameFrameEpContainer _003C25_003A_003C_003ETHIS_003E;

		internal int[] _003C25_003ASwitchs_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated139 _003C25_003Ascope140_003E;

		internal _003C_003Ec__CompilerGenerated138 _003C25_003Ascope139_003E;

		internal _003C_003Ec__CompilerGenerated137 _003C25_003Ascope138_003E;

		internal _003C_003Ec__CompilerGenerated142 _003C25_003Ascope143_003E;

		internal _003C_003Ec__CompilerGenerated141 _003C25_003Ascope142_003E;

		internal _003C_003Ec__CompilerGenerated140 _003C25_003Ascope141_003E;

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

		public _003C_003Ec__CompilerGenerated24(int _0024PC, GameFrameEpContainer parent)
		{
			this._0024PC = _0024PC;
			_003C25_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C25_003AcurrentRingIndex_003E = 1;
					_ = 127;
					_003C25_003Ascope138_003E = new _003C_003Ec__CompilerGenerated137();
					_003C25_003Ascope138_003E._003C138_003AcurrentSwitchIndex_003E = 1;
					goto case 1;
				case 1:
					if (!DongLoader.IsReadyForPlay())
					{
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 1;
						break;
					}
					_ = 128;
					_003C25_003Ascope139_003E = new _003C_003Ec__CompilerGenerated138();
					_003C25_003Ascope139_003E._003C139_003Aname_003E = null;
					if (localized.local == eLocal.US)
					{
						_003C25_003Ascope139_003E._003C139_003Aname_003E = DongLoader.GetPrefix((int)((_003C25_003Aarea_003E.xMin + _003C25_003Aarea_003E.xMax) / 1024f), (int)((_003C25_003Aarea_003E.yMin + _003C25_003Aarea_003E.yMax) / 1024f));
					}
					else
					{
						_003C25_003Ascope139_003E._003C139_003Aname_003E = DongLoader.GetPrefix("Map" + localized.attachFolderNameStr[(int)localized.local], (int)((_003C25_003Aarea_003E.xMin + _003C25_003Aarea_003E.xMax) / 1024f), (int)((_003C25_003Aarea_003E.yMin + _003C25_003Aarea_003E.yMax) / 1024f));
					}
					_ = 129;
					_003C25_003Ascope140_003E = new _003C_003Ec__CompilerGenerated139();
					_003C25_003Ascope140_003E._003C140_003AepParent_003E = _003C25_003A_003C_003ETHIS_003E.SearchEpRoot(_003C25_003Ascope139_003E._003C139_003Aname_003E);
					if (_003C25_003Ascope140_003E._003C140_003AepParent_003E == null)
					{
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 2;
						break;
					}
					goto IL_01da;
				case 2:
					_003C25_003Ascope140_003E._003C140_003AepParent_003E = _003C25_003A_003C_003ETHIS_003E.SearchEpRoot(_003C25_003Ascope139_003E._003C139_003Aname_003E);
					if (!(_003C25_003Ascope140_003E._003C140_003AepParent_003E == null))
					{
						goto IL_01da;
					}
					_0024PC = -1;
					goto default;
				case 3:
					_0024PC = -1;
					goto default;
				default:
					{
						return false;
					}
					IL_01da:
					_ = 130;
					_003C25_003Ascope141_003E = new _003C_003Ec__CompilerGenerated140();
					_003C25_003Ascope141_003E._003C141_003A_0024s_50_003E = _003C25_003Ascope140_003E._003C140_003AepParent_003E.GetEnumerator();
					try
					{
						while (_003C25_003Ascope141_003E._003C141_003A_0024s_50_003E.MoveNext())
						{
							_003C25_003Ascope141_003E._003C141_003At_003E = (Transform)_003C25_003Ascope141_003E._003C141_003A_0024s_50_003E.Current;
							if (_003C25_003Ascope140_003E._003C140_003AepParent_003E == null || _003C25_003Ascope141_003E._003C141_003At_003E == null)
							{
								_0024PC = -1;
								goto default;
							}
							_ = 131;
							_003C25_003Ascope142_003E = new _003C_003Ec__CompilerGenerated141();
							_003C25_003Ascope142_003E._003C142_003Aet_003E = _003C25_003Ascope141_003E._003C141_003At_003E.GetComponent(typeof(EpTrigger)) as EpTrigger;
							if ((bool)_003C25_003Ascope142_003E._003C142_003Aet_003E && _003C25_003Ascope142_003E._003C142_003Aet_003E.triggerType == EpTrigger.TriggerType.Ring)
							{
								ref Rect reference = ref _003C25_003Aarea_003E;
								Vector2 point = new Vector2(_003C25_003Ascope142_003E._003C142_003Aet_003E.transform.position.x, _003C25_003Ascope142_003E._003C142_003Aet_003E.transform.position.z);
								if (reference.Contains(point))
								{
									_003C25_003Ascope142_003E._003C142_003Aet_003E.Deactive();
									_003C25_003Ascope142_003E._003C142_003Aet_003E.serverId = _003C25_003AcurrentRingIndex_003E;
									_003C25_003AcurrentRingIndex_003E++;
								}
							}
							if ((bool)_003C25_003Ascope142_003E._003C142_003Aet_003E && _003C25_003Ascope142_003E._003C142_003Aet_003E.triggerType == EpTrigger.TriggerType.Switch)
							{
								ref Rect reference2 = ref _003C25_003Aarea_003E;
								Vector2 point2 = new Vector2(_003C25_003Ascope142_003E._003C142_003Aet_003E.transform.position.x, _003C25_003Ascope142_003E._003C142_003Aet_003E.transform.position.z);
								if (reference2.Contains(point2))
								{
									_003C25_003Ascope142_003E._003C142_003Aet_003E.SwitchOff();
									_003C25_003Ascope142_003E._003C142_003Aet_003E.serverId = _003C25_003Ascope138_003E._003C138_003AcurrentSwitchIndex_003E;
									_003C25_003Ascope138_003E._003C138_003AcurrentSwitchIndex_003E++;
									if (_003C25_003ASwitchs_003E != null)
									{
										_ = 132;
										_003C25_003Ascope143_003E = new _003C_003Ec__CompilerGenerated142();
										_003C25_003Ascope143_003E._003C143_003A_0024s_51_003E = _003C25_003ASwitchs_003E;
										_003C25_003Ascope143_003E._003C143_003A_0024s_53_003E = _003C25_003Ascope143_003E._003C143_003A_0024s_51_003E.Length;
										_003C25_003Ascope143_003E._003C143_003A_0024s_52_003E = 0;
										while (_003C25_003Ascope143_003E._003C143_003A_0024s_52_003E < _003C25_003Ascope143_003E._003C143_003A_0024s_53_003E)
										{
											_003C25_003Ascope143_003E._003C143_003Ai_003E = _003C25_003Ascope143_003E._003C143_003A_0024s_51_003E[_003C25_003Ascope143_003E._003C143_003A_0024s_52_003E];
											if (_003C25_003Ascope143_003E._003C143_003Ai_003E == _003C25_003Ascope142_003E._003C142_003Aet_003E.serverId)
											{
												_003C25_003Ascope142_003E._003C142_003Aet_003E.SwitchOn();
												break;
											}
											_003C25_003Ascope143_003E._003C143_003A_0024s_52_003E++;
										}
									}
									goto IL_0543;
								}
							}
							if ((bool)_003C25_003Ascope142_003E._003C142_003Aet_003E && _003C25_003Ascope142_003E._003C142_003Aet_003E.triggerType == EpTrigger.TriggerType.Platform)
							{
								_003C25_003Ascope142_003E._003C142_003Aet_003E.InitTime(_003C25_003A_003C_003ETHIS_003E.uiServerTime);
							}
							goto IL_0543;
							IL_0543:
							if (!(_003C25_003Ascope140_003E._003C140_003AepParent_003E == null))
							{
								continue;
							}
							_0024PC = -1;
							goto default;
						}
					}
					finally
					{
						(_003C25_003Ascope141_003E._003C141_003A_0024s_50_003E as IDisposable)?.Dispose();
					}
					_0024current = 0;
					_0024PC = 3;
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
	private class _003C_003Ec__CompilerGenerated25 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated143
		{
			internal string _003C144_003Aname_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated144
		{
			internal Transform _003C145_003AepParent_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated145
		{
			internal int _003C146_003AcurrentSwitchIndex_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated146
		{
			internal int _003C147_003AcurrentRingIndex_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated147
		{
			internal IEnumerator _003C148_003A_0024s_54_003E;

			internal Transform _003C148_003At_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated148
		{
			internal EpTrigger _003C149_003Aet_003E;
		}

		internal Vector3 _003C26_003AvPos_003E;

		internal GameFrameEpContainer _003C26_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated148 _003C26_003Ascope149_003E;

		internal _003C_003Ec__CompilerGenerated147 _003C26_003Ascope148_003E;

		internal _003C_003Ec__CompilerGenerated146 _003C26_003Ascope147_003E;

		internal _003C_003Ec__CompilerGenerated144 _003C26_003Ascope145_003E;

		internal _003C_003Ec__CompilerGenerated145 _003C26_003Ascope146_003E;

		internal _003C_003Ec__CompilerGenerated143 _003C26_003Ascope144_003E;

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

		public _003C_003Ec__CompilerGenerated25(int _0024PC, GameFrameEpContainer parent)
		{
			this._0024PC = _0024PC;
			_003C26_003A_003C_003ETHIS_003E = parent;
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
					if (!DongLoader.IsReadyForPlay())
					{
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 1;
						break;
					}
					_ = 133;
					_003C26_003Ascope144_003E = new _003C_003Ec__CompilerGenerated143();
					_003C26_003Ascope144_003E._003C144_003Aname_003E = null;
					if (localized.local == eLocal.US)
					{
						DongLoader.GetPrefix((int)_003C26_003AvPos_003E.x / 512, (int)_003C26_003AvPos_003E.z / 512);
					}
					else
					{
						DongLoader.GetPrefix("Map" + localized.attachFolderNameStr[(int)localized.local], (int)_003C26_003AvPos_003E.x / 512, (int)_003C26_003AvPos_003E.z / 512);
					}
					_ = 134;
					_003C26_003Ascope145_003E = new _003C_003Ec__CompilerGenerated144();
					_003C26_003Ascope145_003E._003C145_003AepParent_003E = _003C26_003A_003C_003ETHIS_003E.SearchEpRoot(_003C26_003Ascope144_003E._003C144_003Aname_003E);
					if (_003C26_003Ascope145_003E._003C145_003AepParent_003E == null)
					{
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 2;
						break;
					}
					goto IL_0170;
				case 2:
					_003C26_003Ascope145_003E._003C145_003AepParent_003E = _003C26_003A_003C_003ETHIS_003E.SearchEpRoot(_003C26_003Ascope144_003E._003C144_003Aname_003E);
					if (!(_003C26_003Ascope145_003E._003C145_003AepParent_003E == null))
					{
						goto IL_0170;
					}
					_0024PC = -1;
					goto default;
				case 3:
					if (!(_003C26_003Ascope145_003E._003C145_003AepParent_003E == null))
					{
						goto IL_0330;
					}
					_0024PC = -1;
					goto default;
				case 4:
					(_003C26_003Ascope148_003E._003C148_003A_0024s_54_003E as IDisposable)?.Dispose();
					_0024PC = -1;
					goto default;
				default:
					{
						return false;
					}
					IL_0330:
					if (_003C26_003Ascope148_003E._003C148_003A_0024s_54_003E.MoveNext())
					{
						_003C26_003Ascope148_003E._003C148_003At_003E = (Transform)_003C26_003Ascope148_003E._003C148_003A_0024s_54_003E.Current;
						if (_003C26_003Ascope145_003E._003C145_003AepParent_003E == null || _003C26_003Ascope148_003E._003C148_003At_003E == null)
						{
							_0024PC = -1;
							goto default;
						}
						_ = 138;
						_003C26_003Ascope149_003E = new _003C_003Ec__CompilerGenerated148();
						_003C26_003Ascope149_003E._003C149_003Aet_003E = _003C26_003Ascope148_003E._003C148_003At_003E.GetComponent(typeof(EpTrigger)) as EpTrigger;
						if ((bool)_003C26_003Ascope149_003E._003C149_003Aet_003E && _003C26_003Ascope149_003E._003C149_003Aet_003E.triggerType == EpTrigger.TriggerType.Ring && ((Component)_003C26_003Ascope149_003E._003C149_003Aet_003E).gameObject.activeSelf)
						{
							_003C26_003Ascope149_003E._003C149_003Aet_003E.Deactive();
							_003C26_003Ascope149_003E._003C149_003Aet_003E.serverId = _003C26_003Ascope147_003E._003C147_003AcurrentRingIndex_003E;
							_003C26_003Ascope147_003E._003C147_003AcurrentRingIndex_003E++;
						}
						_0024current = 0;
						_0024PC = 3;
						break;
					}
					_0024PC = 4;
					goto case 4;
					IL_0170:
					_ = 135;
					_003C26_003Ascope146_003E = new _003C_003Ec__CompilerGenerated145();
					_003C26_003Ascope146_003E._003C146_003AcurrentSwitchIndex_003E = 1;
					_ = 136;
					_003C26_003Ascope147_003E = new _003C_003Ec__CompilerGenerated146();
					_003C26_003Ascope147_003E._003C147_003AcurrentRingIndex_003E = 1;
					_ = 137;
					_003C26_003Ascope148_003E = new _003C_003Ec__CompilerGenerated147();
					_003C26_003Ascope148_003E._003C148_003A_0024s_54_003E = _003C26_003Ascope145_003E._003C145_003AepParent_003E.GetEnumerator();
					goto IL_0330;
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
			case 3:
				try
				{
					break;
				}
				finally
				{
					(_003C26_003Ascope148_003E._003C148_003A_0024s_54_003E as IDisposable)?.Dispose();
				}
			default:
				_0024PC = -1;
				break;
			case 0:
			case 1:
			case 2:
			case 4:
				break;
			}
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated26 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated149
		{
			internal IEnumerator _003C150_003A_0024s_55_003E;

			internal Transform _003C150_003At_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated150
		{
			internal EpTrigger _003C151_003Aet_003E;
		}

		internal Transform _003C27_003AepParent_003E;

		internal GameFrameEpContainer _003C27_003A_003C_003ETHIS_003E;

		internal Vector3 _003C27_003AvPos_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated149 _003C27_003Ascope150_003E;

		internal _003C_003Ec__CompilerGenerated150 _003C27_003Ascope151_003E;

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

		public _003C_003Ec__CompilerGenerated26(int _0024PC, GameFrameEpContainer parent)
		{
			this._0024PC = _0024PC;
			_003C27_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C27_003AepParent_003E = null;
					if (localized.local == eLocal.US)
					{
						_003C27_003AepParent_003E = _003C27_003A_003C_003ETHIS_003E.SearchEpRoot(DongLoader.GetPrefix((int)_003C27_003AvPos_003E.x / 512, (int)_003C27_003AvPos_003E.z / 512));
					}
					else
					{
						_003C27_003AepParent_003E = _003C27_003A_003C_003ETHIS_003E.SearchEpRoot(DongLoader.GetPrefix("Map" + localized.attachFolderNameStr[(int)localized.local], (int)_003C27_003AvPos_003E.x / 512, (int)_003C27_003AvPos_003E.z / 512));
					}
					_ = 139;
					_003C27_003Ascope150_003E = new _003C_003Ec__CompilerGenerated149();
					_003C27_003Ascope150_003E._003C150_003A_0024s_55_003E = _003C27_003AepParent_003E.GetEnumerator();
					goto IL_01ea;
				case 1:
					if (_003C27_003AepParent_003E == null)
					{
						_0024PC = -1;
						break;
					}
					goto IL_01ea;
				case 2:
					{
						(_003C27_003Ascope150_003E._003C150_003A_0024s_55_003E as IDisposable)?.Dispose();
						_0024PC = -1;
						break;
					}
					IL_01ea:
					if (_003C27_003Ascope150_003E._003C150_003A_0024s_55_003E.MoveNext())
					{
						_003C27_003Ascope150_003E._003C150_003At_003E = (Transform)_003C27_003Ascope150_003E._003C150_003A_0024s_55_003E.Current;
						if (_003C27_003AepParent_003E == null || _003C27_003Ascope150_003E._003C150_003At_003E == null)
						{
							_0024PC = -1;
							break;
						}
						_ = 140;
						_003C27_003Ascope151_003E = new _003C_003Ec__CompilerGenerated150();
						_003C27_003Ascope151_003E._003C151_003Aet_003E = _003C27_003Ascope150_003E._003C150_003At_003E.GetComponent(typeof(EpTrigger)) as EpTrigger;
						if ((bool)_003C27_003Ascope151_003E._003C151_003Aet_003E && _003C27_003Ascope151_003E._003C151_003Aet_003E.triggerType == EpTrigger.TriggerType.Ring && _003C27_003Ascope151_003E._003C151_003Aet_003E.serverId > 0)
						{
							_003C27_003Ascope151_003E._003C151_003Aet_003E.Active();
						}
						_0024current = 0;
						_0024PC = 1;
						return true;
					}
					_0024PC = 2;
					goto case 2;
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
			case 1:
				try
				{
					break;
				}
				finally
				{
					(_003C27_003Ascope150_003E._003C150_003A_0024s_55_003E as IDisposable)?.Dispose();
				}
			default:
				_0024PC = -1;
				break;
			case 0:
			case 2:
				break;
			}
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated27 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated151
		{
			internal IEnumerator _003C152_003A_0024s_56_003E;

			internal Transform _003C152_003At_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated152
		{
			internal EpTrigger _003C153_003Aet_003E;
		}

		internal Transform _003C28_003AepParent_003E;

		internal GameFrameEpContainer _003C28_003A_003C_003ETHIS_003E;

		internal Vector3 _003C28_003AvPos_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated152 _003C28_003Ascope153_003E;

		internal _003C_003Ec__CompilerGenerated151 _003C28_003Ascope152_003E;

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

		public _003C_003Ec__CompilerGenerated27(int _0024PC, GameFrameEpContainer parent)
		{
			this._0024PC = _0024PC;
			_003C28_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C28_003AepParent_003E = null;
					if (localized.local == eLocal.US)
					{
						_003C28_003AepParent_003E = _003C28_003A_003C_003ETHIS_003E.SearchEpRoot(DongLoader.GetPrefix((int)_003C28_003AvPos_003E.x / 512, (int)_003C28_003AvPos_003E.z / 512));
					}
					else
					{
						_003C28_003AepParent_003E = _003C28_003A_003C_003ETHIS_003E.SearchEpRoot(DongLoader.GetPrefix("Map" + localized.attachFolderNameStr[(int)localized.local], (int)_003C28_003AvPos_003E.x / 512, (int)_003C28_003AvPos_003E.z / 512));
					}
					_ = 141;
					_003C28_003Ascope152_003E = new _003C_003Ec__CompilerGenerated151();
					_003C28_003Ascope152_003E._003C152_003A_0024s_56_003E = _003C28_003AepParent_003E.GetEnumerator();
					goto IL_01ea;
				case 1:
					if (_003C28_003AepParent_003E == null)
					{
						_0024PC = -1;
						break;
					}
					goto IL_01ea;
				case 2:
					{
						(_003C28_003Ascope152_003E._003C152_003A_0024s_56_003E as IDisposable)?.Dispose();
						_0024PC = -1;
						break;
					}
					IL_01ea:
					if (_003C28_003Ascope152_003E._003C152_003A_0024s_56_003E.MoveNext())
					{
						_003C28_003Ascope152_003E._003C152_003At_003E = (Transform)_003C28_003Ascope152_003E._003C152_003A_0024s_56_003E.Current;
						if (_003C28_003AepParent_003E == null || _003C28_003Ascope152_003E._003C152_003At_003E == null)
						{
							_0024PC = -1;
							break;
						}
						_ = 142;
						_003C28_003Ascope153_003E = new _003C_003Ec__CompilerGenerated152();
						_003C28_003Ascope153_003E._003C153_003Aet_003E = _003C28_003Ascope152_003E._003C152_003At_003E.GetComponent(typeof(EpTrigger)) as EpTrigger;
						if ((bool)_003C28_003Ascope153_003E._003C153_003Aet_003E && _003C28_003Ascope153_003E._003C153_003Aet_003E.triggerType == EpTrigger.TriggerType.Ring && _003C28_003Ascope153_003E._003C153_003Aet_003E.serverId > 0)
						{
							_003C28_003Ascope153_003E._003C153_003Aet_003E.Deactive();
						}
						_0024current = 0;
						_0024PC = 1;
						return true;
					}
					_0024PC = 2;
					goto case 2;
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
			case 1:
				try
				{
					break;
				}
				finally
				{
					(_003C28_003Ascope152_003E._003C152_003A_0024s_56_003E as IDisposable)?.Dispose();
				}
			default:
				_0024PC = -1;
				break;
			case 0:
			case 2:
				break;
			}
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	private static GameFrameEpContainer ms_pEpContainer;

	private ulong uiServerTime;

	private ArrayList epSynchronizers = new ArrayList();

	private void Awake()
	{
		ms_pEpContainer = this;
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public static void RegisterEpSynchronizer(EpSynchronizer et)
	{
		ms_pEpContainer.Register(et);
	}

	public static void UnregisterEpSynchronizer(EpSynchronizer et)
	{
		ms_pEpContainer.Unregister(et);
	}

	public static void SyncEpElement(ulong SvrTime)
	{
		ms_pEpContainer.StartCoroutine(ms_pEpContainer.Sync(SvrTime));
	}

	public static void InitRings(Rect area, int[] Switchs)
	{
		ms_pEpContainer.StartCoroutine(ms_pEpContainer.InitRingThread(area, Switchs));
	}

	public static void ResetRings(Vector3 vPos)
	{
		ms_pEpContainer.StartCoroutine(ms_pEpContainer.ResetRingsThread(vPos));
	}

	public static void ActivateRings(Vector3 vPos)
	{
		ms_pEpContainer.StartCoroutine(ms_pEpContainer.ActivateRingsThread(vPos));
	}

	public static void DeactivateRings(Vector3 vPos)
	{
		ms_pEpContainer.StartCoroutine(ms_pEpContainer.DeactivateRingsThread(vPos));
	}

	public static EpTrigger SearchEpElement(Vector3 vPos, EpTrigger.TriggerType type, int iObjID)
	{
		return ms_pEpContainer.Search(vPos, type, iObjID);
	}

	private void Register(EpSynchronizer et)
	{
		epSynchronizers.Add(et);
		et.SyncEpElements(uiServerTime);
	}

	private void Unregister(EpSynchronizer et)
	{
		epSynchronizers.Remove(et);
	}

	private IEnumerator Sync(ulong SvrTime)
	{
		_ = 120;
		_003C_003Ec__CompilerGenerated23 obj = new _003C_003Ec__CompilerGenerated23(0, this);
		obj._003C24_003ASvrTime_003E = SvrTime;
		return obj;
	}

	private Transform SearchEpRoot(string name)
	{
		int count = epSynchronizers.Count;
		for (int i = 0; i < count; i++)
		{
			if (i < epSynchronizers.Count && (bool)((EpSynchronizer)epSynchronizers[i]).transform.parent && ((EpSynchronizer)epSynchronizers[i]).transform.parent.name == name)
			{
				return ((EpSynchronizer)epSynchronizers[i]).transform;
			}
		}
		return null;
	}

	private IEnumerator InitRingThread(Rect area, int[] Switchs)
	{
		_ = 121;
		_003C_003Ec__CompilerGenerated24 obj = new _003C_003Ec__CompilerGenerated24(0, this);
		obj._003C25_003Aarea_003E = area;
		obj._003C25_003ASwitchs_003E = Switchs;
		return obj;
	}

	private IEnumerator ResetRingsThread(Vector3 vPos)
	{
		_ = 122;
		_003C_003Ec__CompilerGenerated25 obj = new _003C_003Ec__CompilerGenerated25(0, this);
		obj._003C26_003AvPos_003E = vPos;
		return obj;
	}

	private IEnumerator ActivateRingsThread(Vector3 vPos)
	{
		_ = 123;
		_003C_003Ec__CompilerGenerated26 obj = new _003C_003Ec__CompilerGenerated26(0, this);
		obj._003C27_003AvPos_003E = vPos;
		return obj;
	}

	private IEnumerator DeactivateRingsThread(Vector3 vPos)
	{
		_ = 124;
		_003C_003Ec__CompilerGenerated27 obj = new _003C_003Ec__CompilerGenerated27(0, this);
		obj._003C28_003AvPos_003E = vPos;
		return obj;
	}

	private EpTrigger Search(Vector3 vPos, EpTrigger.TriggerType type, int iObjID)
	{
		Transform transform = null;
		if (localized.local == eLocal.US)
		{
			SearchEpRoot(DongLoader.GetPrefix((int)vPos.x / 512, (int)vPos.z / 512));
		}
		else
		{
			SearchEpRoot(DongLoader.GetPrefix("Map" + localized.attachFolderNameStr[(int)localized.local], (int)vPos.x / 512, (int)vPos.z / 512));
		}
		foreach (Transform item in transform)
		{
			EpTrigger epTrigger = item.GetComponent(typeof(EpTrigger)) as EpTrigger;
			if ((bool)epTrigger && epTrigger.triggerType == type && epTrigger.objectId == iObjID)
			{
				return epTrigger;
			}
		}
		return null;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class EpSynchronizer : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated22 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated129
		{
			internal int _003C130_003AcurrentSwitchIndex_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated130
		{
			internal GameObject _003C131_003Aroot_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated131
		{
			internal Transform _003C132_003AepParent_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated132
		{
			internal IEnumerator _003C133_003A_0024s_42_003E;

			internal Transform _003C133_003At_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated133
		{
			internal EpTrigger _003C134_003Aet_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated134
		{
			internal int[] _003C135_003A_0024s_43_003E;

			internal int _003C135_003A_0024s_44_003E;

			internal int _003C135_003A_0024s_45_003E;

			internal int _003C135_003Ai_003E;
		}

		internal int _003C23_003AcurrentRingIndex_003E;

		internal Rect _003C23_003Aarea_003E;

		internal int[] _003C23_003ASwitchs_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated132 _003C23_003Ascope133_003E;

		internal _003C_003Ec__CompilerGenerated131 _003C23_003Ascope132_003E;

		internal _003C_003Ec__CompilerGenerated130 _003C23_003Ascope131_003E;

		internal _003C_003Ec__CompilerGenerated129 _003C23_003Ascope130_003E;

		internal _003C_003Ec__CompilerGenerated133 _003C23_003Ascope134_003E;

		internal _003C_003Ec__CompilerGenerated134 _003C23_003Ascope135_003E;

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

		public _003C_003Ec__CompilerGenerated22(int _0024PC)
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
					_003C23_003AcurrentRingIndex_003E = 1;
					_ = 114;
					_003C23_003Ascope130_003E = new _003C_003Ec__CompilerGenerated129();
					_003C23_003Ascope130_003E._003C130_003AcurrentSwitchIndex_003E = 1;
					goto case 1;
				case 1:
					if (!DongLoader.IsReadyForPlay())
					{
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 1;
						break;
					}
					_ = 115;
					_003C23_003Ascope131_003E = new _003C_003Ec__CompilerGenerated130();
					_003C23_003Ascope131_003E._003C131_003Aroot_003E = null;
					if (localized.local == eLocal.US)
					{
						_003C23_003Ascope131_003E._003C131_003Aroot_003E = GameObject.Find(DongLoader.GetPrefix((int)((_003C23_003Aarea_003E.xMin + _003C23_003Aarea_003E.xMax) / 1024f), (int)((_003C23_003Aarea_003E.yMin + _003C23_003Aarea_003E.yMax) / 1024f)));
					}
					else
					{
						_003C23_003Ascope131_003E._003C131_003Aroot_003E = GameObject.Find(DongLoader.GetPrefix("Map" + localized.attachFolderNameStr[(int)localized.local], (int)((_003C23_003Aarea_003E.xMin + _003C23_003Aarea_003E.xMax) / 1024f), (int)((_003C23_003Aarea_003E.yMin + _003C23_003Aarea_003E.yMax) / 1024f)));
					}
					if (_003C23_003Ascope131_003E._003C131_003Aroot_003E == null)
					{
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 2;
						break;
					}
					goto IL_0255;
				case 2:
					if (localized.local == eLocal.US)
					{
						_003C23_003Ascope131_003E._003C131_003Aroot_003E = GameObject.Find(DongLoader.GetPrefix((int)((_003C23_003Aarea_003E.xMin + _003C23_003Aarea_003E.xMax) / 1024f), (int)((_003C23_003Aarea_003E.yMin + _003C23_003Aarea_003E.yMax) / 1024f)));
					}
					else
					{
						_003C23_003Ascope131_003E._003C131_003Aroot_003E = GameObject.Find(DongLoader.GetPrefix("Map" + localized.attachFolderNameStr[(int)localized.local], (int)((_003C23_003Aarea_003E.xMin + _003C23_003Aarea_003E.xMax) / 1024f), (int)((_003C23_003Aarea_003E.yMin + _003C23_003Aarea_003E.yMax) / 1024f)));
					}
					if (!(_003C23_003Ascope131_003E._003C131_003Aroot_003E == null))
					{
						goto IL_0255;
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
					IL_0255:
					_ = 116;
					_003C23_003Ascope132_003E = new _003C_003Ec__CompilerGenerated131();
					_003C23_003Ascope132_003E._003C132_003AepParent_003E = _003C23_003Ascope131_003E._003C131_003Aroot_003E.transform.Find("_EpElements");
					_ = 117;
					_003C23_003Ascope133_003E = new _003C_003Ec__CompilerGenerated132();
					_003C23_003Ascope133_003E._003C133_003A_0024s_42_003E = _003C23_003Ascope132_003E._003C132_003AepParent_003E.GetEnumerator();
					try
					{
						while (_003C23_003Ascope133_003E._003C133_003A_0024s_42_003E.MoveNext())
						{
							_003C23_003Ascope133_003E._003C133_003At_003E = (Transform)_003C23_003Ascope133_003E._003C133_003A_0024s_42_003E.Current;
							_ = 118;
							_003C23_003Ascope134_003E = new _003C_003Ec__CompilerGenerated133();
							_003C23_003Ascope134_003E._003C134_003Aet_003E = _003C23_003Ascope133_003E._003C133_003At_003E.GetComponent(typeof(EpTrigger)) as EpTrigger;
							if ((bool)_003C23_003Ascope134_003E._003C134_003Aet_003E && _003C23_003Ascope134_003E._003C134_003Aet_003E.triggerType == EpTrigger.TriggerType.Ring)
							{
								ref Rect reference = ref _003C23_003Aarea_003E;
								Vector2 point = new Vector2(_003C23_003Ascope134_003E._003C134_003Aet_003E.transform.position.x, _003C23_003Ascope134_003E._003C134_003Aet_003E.transform.position.z);
								if (reference.Contains(point))
								{
									_003C23_003Ascope134_003E._003C134_003Aet_003E.Deactive();
									_003C23_003Ascope134_003E._003C134_003Aet_003E.serverId = _003C23_003AcurrentRingIndex_003E;
									_003C23_003AcurrentRingIndex_003E++;
									continue;
								}
							}
							if (!_003C23_003Ascope134_003E._003C134_003Aet_003E || _003C23_003Ascope134_003E._003C134_003Aet_003E.triggerType != EpTrigger.TriggerType.Switch)
							{
								continue;
							}
							ref Rect reference2 = ref _003C23_003Aarea_003E;
							Vector2 point2 = new Vector2(_003C23_003Ascope134_003E._003C134_003Aet_003E.transform.position.x, _003C23_003Ascope134_003E._003C134_003Aet_003E.transform.position.z);
							if (!reference2.Contains(point2))
							{
								continue;
							}
							_003C23_003Ascope134_003E._003C134_003Aet_003E.SwitchOff();
							_003C23_003Ascope134_003E._003C134_003Aet_003E.serverId = _003C23_003Ascope130_003E._003C130_003AcurrentSwitchIndex_003E;
							_003C23_003Ascope130_003E._003C130_003AcurrentSwitchIndex_003E++;
							if (_003C23_003ASwitchs_003E == null)
							{
								continue;
							}
							_ = 119;
							_003C23_003Ascope135_003E = new _003C_003Ec__CompilerGenerated134();
							_003C23_003Ascope135_003E._003C135_003A_0024s_43_003E = _003C23_003ASwitchs_003E;
							_003C23_003Ascope135_003E._003C135_003A_0024s_45_003E = _003C23_003Ascope135_003E._003C135_003A_0024s_43_003E.Length;
							_003C23_003Ascope135_003E._003C135_003A_0024s_44_003E = 0;
							while (_003C23_003Ascope135_003E._003C135_003A_0024s_44_003E < _003C23_003Ascope135_003E._003C135_003A_0024s_45_003E)
							{
								_003C23_003Ascope135_003E._003C135_003Ai_003E = _003C23_003Ascope135_003E._003C135_003A_0024s_43_003E[_003C23_003Ascope135_003E._003C135_003A_0024s_44_003E];
								if (_003C23_003Ascope135_003E._003C135_003Ai_003E == _003C23_003Ascope134_003E._003C134_003Aet_003E.serverId)
								{
									_003C23_003Ascope134_003E._003C134_003Aet_003E.SwitchOn();
									break;
								}
								_003C23_003Ascope135_003E._003C135_003A_0024s_44_003E++;
							}
						}
					}
					finally
					{
						(_003C23_003Ascope133_003E._003C133_003A_0024s_42_003E as IDisposable)?.Dispose();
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

	private ArrayList epTriggers = new ArrayList();

	private ulong uiTime;

	private void Awake()
	{
		GameFrameEpContainer.RegisterEpSynchronizer(this);
	}

	private void OnDisable()
	{
		GameFrameEpContainer.UnregisterEpSynchronizer(this);
	}

	public void AddEpTrigger(EpTrigger et)
	{
		if (et.triggerType == EpTrigger.TriggerType.Platform || et.triggerType == EpTrigger.TriggerType.Door)
		{
			Add(et);
		}
	}

	public bool CheckEpTrigger(EpTrigger et)
	{
		foreach (EpTrigger epTrigger in epTriggers)
		{
			if (epTrigger == et)
			{
				return true;
			}
		}
		return false;
	}

	private void Add(EpTrigger et)
	{
		Logger.Log("Add Ep Trigger");
		epTriggers.Add(et);
		et.InitTime(uiTime);
	}

	public void SyncEpElements(ulong time)
	{
		uiTime = time;
		int count = epTriggers.Count;
		for (int i = 0; i < count && i < epTriggers.Count; i++)
		{
			((EpTrigger)epTriggers[i]).InitTime(uiTime);
		}
	}

	public static void InitRings(MonoBehaviour gf, Rect area, int[] Switchs)
	{
		gf.StartCoroutine(InitRingThread(area, Switchs));
	}

	private static IEnumerator InitRingThread(Rect area, int[] Switchs)
	{
		_ = 113;
		_003C_003Ec__CompilerGenerated22 obj = new _003C_003Ec__CompilerGenerated22(0);
		obj._003C23_003Aarea_003E = area;
		obj._003C23_003ASwitchs_003E = Switchs;
		return obj;
	}

	public static void ResetRings(Vector3 vPos)
	{
		GameObject gameObject = null;
		gameObject = ((localized.local != eLocal.US) ? GameObject.Find(DongLoader.GetPrefix("Map" + localized.attachFolderNameStr[(int)localized.local], (int)vPos.x / 512, (int)vPos.z / 512)) : GameObject.Find(DongLoader.GetPrefix((int)vPos.x / 512, (int)vPos.z / 512)));
		if (gameObject == null)
		{
			return;
		}
		Transform transform = gameObject.transform.Find("_EpElements");
		foreach (Transform item in transform)
		{
			EpTrigger epTrigger = item.GetComponent(typeof(EpTrigger)) as EpTrigger;
			if ((bool)epTrigger && epTrigger.triggerType == EpTrigger.TriggerType.Ring && ((Component)epTrigger).gameObject.activeSelf)
			{
				epTrigger.serverId = -1;
				epTrigger.Deactive();
			}
			if ((bool)epTrigger && epTrigger.triggerType == EpTrigger.TriggerType.Switch && ((Component)epTrigger).gameObject.activeSelf)
			{
				epTrigger.serverId = -1;
				epTrigger.SwitchOff();
			}
		}
	}

	public static void ActivateRings(Vector3 vPos)
	{
		GameObject gameObject = null;
		gameObject = ((localized.local != eLocal.US) ? GameObject.Find(DongLoader.GetPrefix("Map" + localized.attachFolderNameStr[(int)localized.local], (int)vPos.x / 512, (int)vPos.z / 512)) : GameObject.Find(DongLoader.GetPrefix((int)vPos.x / 512, (int)vPos.z / 512)));
		Transform transform = gameObject.transform.Find("_EpElements");
		foreach (Transform item in transform)
		{
			EpTrigger epTrigger = item.GetComponent(typeof(EpTrigger)) as EpTrigger;
			if ((bool)epTrigger && epTrigger.triggerType == EpTrigger.TriggerType.Ring && epTrigger.serverId > 0)
			{
				epTrigger.Active();
			}
		}
	}

	public static void DeactivateRings(Vector3 vPos)
	{
		GameObject gameObject = null;
		gameObject = ((localized.local != eLocal.US) ? GameObject.Find(DongLoader.GetPrefix("Map" + localized.attachFolderNameStr[(int)localized.local], (int)vPos.x / 512, (int)vPos.z / 512)) : GameObject.Find(DongLoader.GetPrefix((int)vPos.x / 512, (int)vPos.z / 512)));
		Transform transform = gameObject.transform.Find("_EpElements");
		foreach (Transform item in transform)
		{
			EpTrigger epTrigger = item.GetComponent(typeof(EpTrigger)) as EpTrigger;
			if ((bool)epTrigger && epTrigger.triggerType == EpTrigger.TriggerType.Ring && epTrigger.serverId > 0)
			{
				epTrigger.Deactive();
			}
		}
	}

	public static EpTrigger SearchEpElement(Vector3 vPos, EpTrigger.TriggerType type, int iObjID)
	{
		GameObject gameObject = null;
		gameObject = ((localized.local != eLocal.US) ? GameObject.Find(DongLoader.GetPrefix("Map" + localized.attachFolderNameStr[(int)localized.local], (int)vPos.x / 512, (int)vPos.z / 512)) : GameObject.Find(DongLoader.GetPrefix((int)vPos.x / 512, (int)vPos.z / 512)));
		Transform transform = gameObject.transform.Find("_EpElements");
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

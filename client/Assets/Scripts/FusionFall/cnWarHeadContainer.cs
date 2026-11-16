using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class cnWarHeadContainer : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated157 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated766
		{
			internal GameObject _003C645_003AGO_003E;
		}

		internal int _003C158_003AiNum_003E;

		internal AssetBundleRequest _003C158_003Arequest_003E;

		internal Vector3 _003C158_003Apos_003E;

		internal float _003C158_003Ascale_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated766 _003C158_003Ascope645_003E;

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

		public _003C_003Ec__CompilerGenerated157(int _0024PC)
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
					_003C158_003Arequest_003E = EffectController.PreloadEffect(_003C158_003AiNum_003E);
					if (_003C158_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_004f;
				case 1:
					{
						if (!((AsynchronousOperation)_003C158_003Arequest_003E).isDone)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_004f;
					}
					IL_004f:
					_ = 645;
					_003C158_003Ascope645_003E = new _003C_003Ec__CompilerGenerated766();
					_003C158_003Ascope645_003E._003C645_003AGO_003E = EffectController.InstantiateEffect(_003C158_003AiNum_003E, _003C158_003Apos_003E, Quaternion.identity);
					if ((bool)_003C158_003Ascope645_003E._003C645_003AGO_003E)
					{
						(_003C158_003Ascope645_003E._003C645_003AGO_003E.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).SetParticleScale(_003C158_003Ascale_003E);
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

	public GameObject pWarHeadPrefab;

	public GameObject[] pWarHead = new GameObject[3];

	private void Start()
	{
	}

	private void Update()
	{
	}

	public int IsShootable()
	{
		int result = -1;
		for (int i = 0; i < 3; i++)
		{
			if (pWarHead[i] == null)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public void AddWarHead(sWarheadInfo info)
	{
		if ((bool)pWarHead[info.iID])
		{
			UnityEngine.Object.Destroy(pWarHead[info.iID]);
		}
		pWarHead[info.iID] = UnityEngine.Object.Instantiate((UnityEngine.Object)pWarHeadPrefab, info.kStartPos, Quaternion.identity) as GameObject;
		cnWarHead cnWarHead2 = pWarHead[info.iID].GetComponent(typeof(cnWarHead)) as cnWarHead;
		cnWarHead2.pParent = this;
		cnWarHead2.InitInfo(info);
	}

	public void ReceiveWarHeadAdd(cnEvent myevent)
	{
		sWarheadInfo info = (sWarheadInfo)myevent[1];
		AddWarHead(info);
	}

	public IEnumerator LoadEffect(int iNum, Vector3 pos, float scale)
	{
		_ = 644;
		_003C_003Ec__CompilerGenerated157 obj = new _003C_003Ec__CompilerGenerated157(0);
		obj._003C158_003Ascale_003E = scale;
		obj._003C158_003AiNum_003E = iNum;
		obj._003C158_003Apos_003E = pos;
		return obj;
	}
}

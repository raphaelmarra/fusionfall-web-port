using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class TestDongLoader : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated19 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal TestDongLoader _003C20_003A_003C_003ETHIS_003E;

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

		public _003C_003Ec__CompilerGenerated19(int _0024PC, TestDongLoader parent)
		{
			this._0024PC = _0024PC;
			_003C20_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					AssetLoader.ms_LoadFreezone = true;
					SoundUtil.ListenPlayer = GameObject.FindWithTag("Player").transform;
					_003C20_003A_003C_003ETHIS_003E.StartCoroutine(AssetLoader.DoBaseUrlLookup());
					goto case 1;
				case 1:
					if (!AssetLoader.IsReadyFor(AssetLoader.Mode.FreeZoneComplete))
					{
						_0024current = 0;
						_0024PC = 1;
						return true;
					}
					DongLoader.LoadPosition(_003C20_003A_003C_003ETHIS_003E.transform.position);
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

	private IEnumerator Start()
	{
		_ = 104;
		_003C_003Ec__CompilerGenerated19 obj = new _003C_003Ec__CompilerGenerated19(0, this);
		return obj;
	}

	private void Update()
	{
		if (DongLoader.IsReadyForPlay())
		{
			transform.position += transform.forward * Time.deltaTime * 30f;
		}
	}
}

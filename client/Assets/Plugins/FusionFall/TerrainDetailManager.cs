using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class TerrainDetailManager : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated32 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal TerrainDetailManager _003C33_003A_003C_003ETHIS_003E;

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

		public _003C_003Ec__CompilerGenerated32(int _0024PC, TerrainDetailManager parent)
		{
			this._0024PC = _0024PC;
			_003C33_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					OptionObserver.RegisterForNotifications(_003C33_003A_003C_003ETHIS_003E.gameObject);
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

	private IEnumerator Start()
	{
		_ = 175;
		_003C_003Ec__CompilerGenerated32 obj = new _003C_003Ec__CompilerGenerated32(0, this);
		return obj;
	}

	public void SetupRenderOptions()
	{
		Terrain terrain = gameObject.GetComponent(typeof(Terrain)) as Terrain;
		if ((bool)terrain)
		{
			terrain.detailObjectDistance = cnOption.graphicOption.GetDetailObjectCull();
			terrain.basemapDistance = cnOption.graphicOption.GetBasemapDistance();
			terrain.heightmapPixelError = cnOption.graphicOption.GetHeightMapPixelError();
		}
		else
		{
			Debug.LogError("TerrainData not found -");
		}
	}
}

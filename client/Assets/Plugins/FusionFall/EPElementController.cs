using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class EPElementController : MonoBehaviour
{
	[Serializable]
	public class EPParticle
	{
		public int particleIndex;

		public Vector3 position;

		public Quaternion rotation;

		public float scale;

		public EPParticle(int _particleIndex, Vector3 _position, Quaternion _rotation, float _scale)
		{
			particleIndex = _particleIndex;
			position = _position;
			rotation = _rotation;
			scale = _scale;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated20 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated123
		{
			internal int _003C124_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated124
		{
			internal AssetBundleRequest _003C125_003Arequest_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated125
		{
			internal GameObject _003C126_003Ago_003E;
		}

		internal EPElementController _003C21_003A_003C_003ETHIS_003E;

		internal int _003C21_003AiSize_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated125 _003C21_003Ascope126_003E;

		internal _003C_003Ec__CompilerGenerated124 _003C21_003Ascope125_003E;

		internal _003C_003Ec__CompilerGenerated123 _003C21_003Ascope124_003E;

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

		public _003C_003Ec__CompilerGenerated20(int _0024PC, EPElementController parent)
		{
			this._0024PC = _0024PC;
			_003C21_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C21_003AiSize_003E = _003C21_003A_003C_003ETHIS_003E.particleElements.Length;
					_ = 106;
					_003C21_003Ascope124_003E = new _003C_003Ec__CompilerGenerated123();
					_003C21_003Ascope124_003E._003C124_003Ai_003E = 0;
					goto IL_025a;
				case 1:
					if (!(Combiner.ms_CombineMeshesTime <= Combiner.kMaximumCombinerTimePerFrame))
					{
						_0024current = 0;
						_0024PC = 1;
						break;
					}
					_ = 107;
					_003C21_003Ascope125_003E = new _003C_003Ec__CompilerGenerated124();
					_003C21_003Ascope125_003E._003C125_003Arequest_003E = EffectController.PreloadEffect(_003C21_003A_003C_003ETHIS_003E.particleElements[_003C21_003Ascope124_003E._003C124_003Ai_003E].particleIndex);
					if (_003C21_003Ascope125_003E._003C125_003Arequest_003E != null)
					{
						goto case 2;
					}
					goto IL_00ea;
				case 2:
					if (!((AsynchronousOperation)_003C21_003Ascope125_003E._003C125_003Arequest_003E).isDone)
					{
						_0024current = 0;
						_0024PC = 2;
						break;
					}
					goto IL_00ea;
				default:
					{
						return false;
					}
					IL_025a:
					if (_003C21_003Ascope124_003E._003C124_003Ai_003E < _003C21_003AiSize_003E)
					{
						goto case 1;
					}
					_0024PC = -1;
					goto default;
					IL_00ea:
					_ = 108;
					_003C21_003Ascope126_003E = new _003C_003Ec__CompilerGenerated125();
					_003C21_003Ascope126_003E._003C126_003Ago_003E = EffectController.InstantiateEffect(_003C21_003A_003C_003ETHIS_003E.particleElements[_003C21_003Ascope124_003E._003C124_003Ai_003E].particleIndex, _003C21_003A_003C_003ETHIS_003E.transform.position + _003C21_003A_003C_003ETHIS_003E.particleElements[_003C21_003Ascope124_003E._003C124_003Ai_003E].position * _003C21_003A_003C_003ETHIS_003E.transform.localScale.x, _003C21_003A_003C_003ETHIS_003E.particleElements[_003C21_003Ascope124_003E._003C124_003Ai_003E].rotation);
					if ((bool)_003C21_003Ascope126_003E._003C126_003Ago_003E)
					{
						if (_003C21_003A_003C_003ETHIS_003E.particleElements[_003C21_003Ascope124_003E._003C124_003Ai_003E].scale != 1f)
						{
							(_003C21_003Ascope126_003E._003C126_003Ago_003E.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).SetParticleScale(_003C21_003A_003C_003ETHIS_003E.particleElements[_003C21_003Ascope124_003E._003C124_003Ai_003E].scale * _003C21_003A_003C_003ETHIS_003E.transform.localScale.x);
						}
						_003C21_003Ascope126_003E._003C126_003Ago_003E.transform.parent = _003C21_003A_003C_003ETHIS_003E.transform;
					}
					_003C21_003Ascope124_003E._003C124_003Ai_003E++;
					goto IL_025a;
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

	public EPParticle[] particleElements;

	public void AddParticle(int _particleIndex, Vector3 _position, Quaternion _rotation, float _scale)
	{
		EPParticle[] array = new EPParticle[particleElements.Length + 1];
		for (int i = 0; i < particleElements.Length; i++)
		{
			array[i] = particleElements[i];
		}
		array[^1] = new EPParticle(_particleIndex, _position, _rotation, _scale);
		particleElements = array;
	}

	private IEnumerator Start()
	{
		_ = 105;
		_003C_003Ec__CompilerGenerated20 obj = new _003C_003Ec__CompilerGenerated20(0, this);
		return obj;
	}
}

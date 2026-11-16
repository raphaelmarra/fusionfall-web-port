using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Combiner : MonoBehaviour
{
	[Serializable]
	public class CombineGroup
	{
		public MeshFilter[] meshes;

		public int[] subMeshIndices;
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated12 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated80
		{
			internal int _003C81_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated81
		{
			internal int _003C82_003Aj_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated82
		{
			internal int _003C83_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated83
		{
			internal Matrix4x4 _003C84_003AmyTransform_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated84
		{
			internal float _003C85_003Astart_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated85
		{
			internal CombineInstance[] _003C86_003Ainstances_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated86
		{
			internal int _003C87_003Aj_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated87
		{
			internal Mesh _003C88_003Amesh_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated88
		{
			internal int _003C89_003Ai_003E;
		}

		internal Combiner _003C13_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated81 _003C13_003Ascope82_003E;

		internal _003C_003Ec__CompilerGenerated87 _003C13_003Ascope88_003E;

		internal _003C_003Ec__CompilerGenerated85 _003C13_003Ascope86_003E;

		internal _003C_003Ec__CompilerGenerated82 _003C13_003Ascope83_003E;

		internal _003C_003Ec__CompilerGenerated84 _003C13_003Ascope85_003E;

		internal _003C_003Ec__CompilerGenerated88 _003C13_003Ascope89_003E;

		internal _003C_003Ec__CompilerGenerated80 _003C13_003Ascope81_003E;

		internal _003C_003Ec__CompilerGenerated86 _003C13_003Ascope87_003E;

		internal _003C_003Ec__CompilerGenerated83 _003C13_003Ascope84_003E;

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

		public _003C_003Ec__CompilerGenerated12(int _0024PC, Combiner parent)
		{
			this._0024PC = _0024PC;
			_003C13_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					if (_003C13_003A_003C_003ETHIS_003E.combine == null)
					{
						_0024PC = -1;
						goto default;
					}
					_ = 55;
					_003C13_003Ascope81_003E = new _003C_003Ec__CompilerGenerated80();
					_003C13_003Ascope81_003E._003C81_003Ai_003E = 0;
					while (_003C13_003Ascope81_003E._003C81_003Ai_003E < _003C13_003A_003C_003ETHIS_003E.combine.Length)
					{
						if (_003C13_003A_003C_003ETHIS_003E.combine[_003C13_003Ascope81_003E._003C81_003Ai_003E].meshes.Length > 1)
						{
							_ = 56;
							_003C13_003Ascope82_003E = new _003C_003Ec__CompilerGenerated81();
							_003C13_003Ascope82_003E._003C82_003Aj_003E = 0;
							while (_003C13_003Ascope82_003E._003C82_003Aj_003E < _003C13_003A_003C_003ETHIS_003E.combine[_003C13_003Ascope81_003E._003C81_003Ai_003E].meshes.Length)
							{
								((Component)_003C13_003A_003C_003ETHIS_003E.combine[_003C13_003Ascope81_003E._003C81_003Ai_003E].meshes[_003C13_003Ascope82_003E._003C82_003Aj_003E]).GetComponent<Renderer>().enabled = false;
								_003C13_003Ascope82_003E._003C82_003Aj_003E++;
							}
						}
						_003C13_003Ascope81_003E._003C81_003Ai_003E++;
					}
					currentCombiner = _003C13_003A_003C_003ETHIS_003E;
					_003C13_003A_003C_003ETHIS_003E.bCombining = true;
					iCombineCount++;
					_0024current = 0;
					_0024PC = 1;
					break;
				case 1:
					_ = 57;
					_003C13_003Ascope85_003E = new _003C_003Ec__CompilerGenerated84();
					_ = 58;
					_003C13_003Ascope83_003E = new _003C_003Ec__CompilerGenerated82();
					_003C13_003Ascope83_003E._003C83_003Ai_003E = 0;
					goto IL_0498;
				case 2:
					if (!(ms_CombineMeshesTime <= kMaximumCombinerTimePerFrame))
					{
						_0024current = 0;
						_0024PC = 2;
						break;
					}
					_ = 59;
					_003C13_003Ascope84_003E = new _003C_003Ec__CompilerGenerated83();
					_003C13_003Ascope84_003E._003C84_003AmyTransform_003E = _003C13_003A_003C_003ETHIS_003E.combine[_003C13_003Ascope83_003E._003C83_003Ai_003E].meshes[0].transform.worldToLocalMatrix;
					_003C13_003Ascope85_003E._003C85_003Astart_003E = Time.realtimeSinceStartup;
					_ = 60;
					_003C13_003Ascope86_003E = new _003C_003Ec__CompilerGenerated85();
					_003C13_003Ascope86_003E._003C86_003Ainstances_003E = new CombineInstance[_003C13_003A_003C_003ETHIS_003E.combine[_003C13_003Ascope83_003E._003C83_003Ai_003E].meshes.Length];
					_ = 61;
					_003C13_003Ascope87_003E = new _003C_003Ec__CompilerGenerated86();
					_003C13_003Ascope87_003E._003C87_003Aj_003E = 0;
					while (_003C13_003Ascope87_003E._003C87_003Aj_003E < _003C13_003A_003C_003ETHIS_003E.combine[_003C13_003Ascope83_003E._003C83_003Ai_003E].meshes.Length)
					{
						_003C13_003Ascope86_003E._003C86_003Ainstances_003E[_003C13_003Ascope87_003E._003C87_003Aj_003E].mesh = _003C13_003A_003C_003ETHIS_003E.combine[_003C13_003Ascope83_003E._003C83_003Ai_003E].meshes[_003C13_003Ascope87_003E._003C87_003Aj_003E].sharedMesh;
						_003C13_003Ascope86_003E._003C86_003Ainstances_003E[_003C13_003Ascope87_003E._003C87_003Aj_003E].subMeshIndex = _003C13_003A_003C_003ETHIS_003E.combine[_003C13_003Ascope83_003E._003C83_003Ai_003E].subMeshIndices[_003C13_003Ascope87_003E._003C87_003Aj_003E];
						_003C13_003Ascope86_003E._003C86_003Ainstances_003E[_003C13_003Ascope87_003E._003C87_003Aj_003E].transform = _003C13_003Ascope84_003E._003C84_003AmyTransform_003E * _003C13_003A_003C_003ETHIS_003E.combine[_003C13_003Ascope83_003E._003C83_003Ai_003E].meshes[_003C13_003Ascope87_003E._003C87_003Aj_003E].transform.localToWorldMatrix;
						_003C13_003Ascope87_003E._003C87_003Aj_003E++;
					}
					_ = 62;
					_003C13_003Ascope88_003E = new _003C_003Ec__CompilerGenerated87();
					_003C13_003Ascope88_003E._003C88_003Amesh_003E = new Mesh();
					_003C13_003Ascope88_003E._003C88_003Amesh_003E.CombineMeshes(_003C13_003Ascope86_003E._003C86_003Ainstances_003E);
					_003C13_003A_003C_003ETHIS_003E.combine[_003C13_003Ascope83_003E._003C83_003Ai_003E].meshes[0].sharedMesh = _003C13_003Ascope88_003E._003C88_003Amesh_003E;
					_003C13_003Ascope85_003E._003C85_003Astart_003E = Time.realtimeSinceStartup - _003C13_003Ascope85_003E._003C85_003Astart_003E;
					ms_CombineMeshesTime += _003C13_003Ascope85_003E._003C85_003Astart_003E;
					goto IL_0485;
				case 3:
					if (!(ms_CombineMeshesTime <= kMaximumCombinerTimePerFrame))
					{
						_0024current = 0;
						_0024PC = 3;
						break;
					}
					_003C13_003Ascope85_003E._003C85_003Astart_003E = Time.realtimeSinceStartup;
					_ = 63;
					_003C13_003Ascope89_003E = new _003C_003Ec__CompilerGenerated88();
					_003C13_003Ascope89_003E._003C89_003Ai_003E = 0;
					while (_003C13_003Ascope89_003E._003C89_003Ai_003E < _003C13_003A_003C_003ETHIS_003E.combine.Length)
					{
						if (_003C13_003A_003C_003ETHIS_003E.combine[_003C13_003Ascope89_003E._003C89_003Ai_003E].meshes.Length > 1)
						{
							((Component)_003C13_003A_003C_003ETHIS_003E.combine[_003C13_003Ascope89_003E._003C89_003Ai_003E].meshes[0]).GetComponent<Renderer>().enabled = true;
						}
						_003C13_003Ascope89_003E._003C89_003Ai_003E++;
					}
					_003C13_003Ascope85_003E._003C85_003Astart_003E = Time.realtimeSinceStartup - _003C13_003Ascope85_003E._003C85_003Astart_003E;
					ms_CombineMeshesTime += _003C13_003Ascope85_003E._003C85_003Astart_003E;
					_003C13_003A_003C_003ETHIS_003E.bCombining = false;
					iCombineCount--;
					currentCombiner = null;
					_0024PC = -1;
					goto default;
				default:
					{
						return false;
					}
					IL_0498:
					if (_003C13_003Ascope83_003E._003C83_003Ai_003E < _003C13_003A_003C_003ETHIS_003E.combine.Length)
					{
						if (_003C13_003A_003C_003ETHIS_003E.combine[_003C13_003Ascope83_003E._003C83_003Ai_003E].meshes.Length > 1)
						{
							goto case 2;
						}
						goto IL_0485;
					}
					goto case 3;
					IL_0485:
					_003C13_003Ascope83_003E._003C83_003Ai_003E++;
					goto IL_0498;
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

	public const bool kSpreadCombining = true;

	private static Combiner currentCombiner;

	public CombineGroup[] combine;

	public static float ms_CombineMeshesTime;

	public static float kMaximumCombinerTimePerFrame = 1f / 150f;

	public static int iCombineCount;

	private bool bCombining;

	private IEnumerator Start()
	{
		_ = 54;
		_003C_003Ec__CompilerGenerated12 obj = new _003C_003Ec__CompilerGenerated12(0, this);
		return obj;
	}

	private void OnDisable()
	{
		if (bCombining)
		{
			iCombineCount--;
		}
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[AddComponentMenu("Mesh/Combine Children")]
public class CombineChildren : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated11 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated62
		{
			internal Matrix4x4 _003C63_003AmyTransform_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated63
		{
			internal Hashtable _003C64_003AmaterialToMesh_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated64
		{
			internal int _003C65_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated65
		{
			internal MeshFilter _003C66_003Afilter_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated66
		{
			internal Renderer _003C67_003AcurRenderer_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated67
		{
			internal CombineInstance _003C68_003Ainstance_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated68
		{
			internal Material[] _003C69_003Amaterials_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated69
		{
			internal int _003C70_003Am_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated70
		{
			internal ArrayList _003C71_003Aobjects_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated71
		{
			internal IDictionaryEnumerator _003C72_003A_0024s_31_003E;

			internal DictionaryEntry _003C72_003Ade_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated72
		{
			internal float _003C73_003Astart_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated73
		{
			internal ArrayList _003C74_003Aelements_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated74
		{
			internal CombineInstance[] _003C75_003Ainstances_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated75
		{
			internal MeshFilter _003C76_003Afilter_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated76
		{
			internal Mesh _003C77_003Amesh_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated77
		{
			internal GameObject _003C78_003Ago_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated78
		{
			internal MeshFilter _003C79_003Afilter_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated79
		{
			internal Mesh _003C80_003Amesh_003E;
		}

		internal CombineChildren _003C12_003A_003C_003ETHIS_003E;

		internal Component[] _003C12_003Afilters_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated62 _003C12_003Ascope63_003E;

		internal _003C_003Ec__CompilerGenerated63 _003C12_003Ascope64_003E;

		internal _003C_003Ec__CompilerGenerated74 _003C12_003Ascope75_003E;

		internal _003C_003Ec__CompilerGenerated69 _003C12_003Ascope70_003E;

		internal _003C_003Ec__CompilerGenerated73 _003C12_003Ascope74_003E;

		internal _003C_003Ec__CompilerGenerated72 _003C12_003Ascope73_003E;

		internal _003C_003Ec__CompilerGenerated78 _003C12_003Ascope79_003E;

		internal _003C_003Ec__CompilerGenerated67 _003C12_003Ascope68_003E;

		internal _003C_003Ec__CompilerGenerated70 _003C12_003Ascope71_003E;

		internal _003C_003Ec__CompilerGenerated75 _003C12_003Ascope76_003E;

		internal _003C_003Ec__CompilerGenerated64 _003C12_003Ascope65_003E;

		internal _003C_003Ec__CompilerGenerated79 _003C12_003Ascope80_003E;

		internal _003C_003Ec__CompilerGenerated76 _003C12_003Ascope77_003E;

		internal _003C_003Ec__CompilerGenerated68 _003C12_003Ascope69_003E;

		internal _003C_003Ec__CompilerGenerated71 _003C12_003Ascope72_003E;

		internal _003C_003Ec__CompilerGenerated77 _003C12_003Ascope78_003E;

		internal _003C_003Ec__CompilerGenerated65 _003C12_003Ascope66_003E;

		internal _003C_003Ec__CompilerGenerated66 _003C12_003Ascope67_003E;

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

		public _003C_003Ec__CompilerGenerated11(int _0024PC, CombineChildren parent)
		{
			this._0024PC = _0024PC;
			_003C12_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C12_003Afilters_003E = _003C12_003A_003C_003ETHIS_003E.GetComponentsInChildren(typeof(MeshFilter));
					_ = 36;
					_003C12_003Ascope63_003E = new _003C_003Ec__CompilerGenerated62();
					_003C12_003Ascope63_003E._003C63_003AmyTransform_003E = _003C12_003A_003C_003ETHIS_003E.transform.worldToLocalMatrix;
					_ = 37;
					_003C12_003Ascope64_003E = new _003C_003Ec__CompilerGenerated63();
					_003C12_003Ascope64_003E._003C64_003AmaterialToMesh_003E = new Hashtable();
					_ = 38;
					_003C12_003Ascope65_003E = new _003C_003Ec__CompilerGenerated64();
					_003C12_003Ascope65_003E._003C65_003Ai_003E = 0;
					while (_003C12_003Ascope65_003E._003C65_003Ai_003E < _003C12_003Afilters_003E.Length)
					{
						_ = 39;
						_003C12_003Ascope66_003E = new _003C_003Ec__CompilerGenerated65();
						_003C12_003Ascope66_003E._003C66_003Afilter_003E = (MeshFilter)_003C12_003Afilters_003E[_003C12_003Ascope65_003E._003C65_003Ai_003E];
						_ = 40;
						_003C12_003Ascope67_003E = new _003C_003Ec__CompilerGenerated66();
						_003C12_003Ascope67_003E._003C67_003AcurRenderer_003E = _003C12_003Afilters_003E[_003C12_003Ascope65_003E._003C65_003Ai_003E].GetComponent<Renderer>();
						_ = 41;
						_003C12_003Ascope68_003E = new _003C_003Ec__CompilerGenerated67();
						_003C12_003Ascope68_003E._003C68_003Ainstance_003E = default;
						_003C12_003Ascope68_003E._003C68_003Ainstance_003E.mesh = _003C12_003Ascope66_003E._003C66_003Afilter_003E.sharedMesh;
						if (_003C12_003Ascope67_003E._003C67_003AcurRenderer_003E != null && _003C12_003Ascope67_003E._003C67_003AcurRenderer_003E.enabled && _003C12_003Ascope68_003E._003C68_003Ainstance_003E.mesh != null)
						{
							_003C12_003Ascope68_003E._003C68_003Ainstance_003E.transform = _003C12_003Ascope63_003E._003C63_003AmyTransform_003E * _003C12_003Ascope66_003E._003C66_003Afilter_003E.transform.localToWorldMatrix;
							_ = 42;
							_003C12_003Ascope69_003E = new _003C_003Ec__CompilerGenerated68();
							_003C12_003Ascope69_003E._003C69_003Amaterials_003E = _003C12_003Ascope67_003E._003C67_003AcurRenderer_003E.sharedMaterials;
							_ = 43;
							_003C12_003Ascope70_003E = new _003C_003Ec__CompilerGenerated69();
							_003C12_003Ascope70_003E._003C70_003Am_003E = 0;
							while (_003C12_003Ascope70_003E._003C70_003Am_003E < _003C12_003Ascope69_003E._003C69_003Amaterials_003E.Length)
							{
								_003C12_003Ascope68_003E._003C68_003Ainstance_003E.subMeshIndex = Math.Min(_003C12_003Ascope70_003E._003C70_003Am_003E, _003C12_003Ascope68_003E._003C68_003Ainstance_003E.mesh.subMeshCount - 1);
								_ = 44;
								_003C12_003Ascope71_003E = new _003C_003Ec__CompilerGenerated70();
								_003C12_003Ascope71_003E._003C71_003Aobjects_003E = (ArrayList)_003C12_003Ascope64_003E._003C64_003AmaterialToMesh_003E[_003C12_003Ascope69_003E._003C69_003Amaterials_003E[_003C12_003Ascope70_003E._003C70_003Am_003E]];
								if (_003C12_003Ascope71_003E._003C71_003Aobjects_003E != null)
								{
									_003C12_003Ascope71_003E._003C71_003Aobjects_003E.Add(_003C12_003Ascope68_003E._003C68_003Ainstance_003E);
								}
								else
								{
									_003C12_003Ascope71_003E._003C71_003Aobjects_003E = new ArrayList();
									_003C12_003Ascope71_003E._003C71_003Aobjects_003E.Add(_003C12_003Ascope68_003E._003C68_003Ainstance_003E);
									_003C12_003Ascope64_003E._003C64_003AmaterialToMesh_003E.Add(_003C12_003Ascope69_003E._003C69_003Amaterials_003E[_003C12_003Ascope70_003E._003C70_003Am_003E], _003C12_003Ascope71_003E._003C71_003Aobjects_003E);
								}
								_003C12_003Ascope70_003E._003C70_003Am_003E++;
							}
							_003C12_003Ascope67_003E._003C67_003AcurRenderer_003E.enabled = false;
						}
						_003C12_003Ascope65_003E._003C65_003Ai_003E++;
					}
					_0024current = 0;
					_0024PC = 1;
					break;
				case 1:
					_ = 45;
					_003C12_003Ascope72_003E = new _003C_003Ec__CompilerGenerated71();
					_003C12_003Ascope72_003E._003C72_003A_0024s_31_003E = _003C12_003Ascope64_003E._003C64_003AmaterialToMesh_003E.GetEnumerator();
					goto IL_07f6;
				case 2:
					if (!(Combiner.ms_CombineMeshesTime <= Combiner.kMaximumCombinerTimePerFrame))
					{
						_0024current = 0;
						_0024PC = 2;
						break;
					}
					_ = 46;
					_003C12_003Ascope73_003E = new _003C_003Ec__CompilerGenerated72();
					_003C12_003Ascope73_003E._003C73_003Astart_003E = Time.realtimeSinceStartup;
					_ = 47;
					_003C12_003Ascope74_003E = new _003C_003Ec__CompilerGenerated73();
					_003C12_003Ascope74_003E._003C74_003Aelements_003E = (ArrayList)_003C12_003Ascope72_003E._003C72_003Ade_003E.Value;
					_ = 48;
					_003C12_003Ascope75_003E = new _003C_003Ec__CompilerGenerated74();
					_003C12_003Ascope75_003E._003C75_003Ainstances_003E = (CombineInstance[])_003C12_003Ascope74_003E._003C74_003Aelements_003E.ToArray(typeof(CombineInstance));
					if (_003C12_003Ascope64_003E._003C64_003AmaterialToMesh_003E.Count == 1)
					{
						if (_003C12_003A_003C_003ETHIS_003E.GetComponent(typeof(MeshFilter)) == null)
						{
							_003C12_003A_003C_003ETHIS_003E.gameObject.AddComponent(typeof(MeshFilter));
						}
						if (!_003C12_003A_003C_003ETHIS_003E.GetComponent(typeof(MeshRenderer)))
						{
							_003C12_003A_003C_003ETHIS_003E.gameObject.AddComponent(typeof(MeshRenderer));
						}
						_ = 49;
						_003C12_003Ascope76_003E = new _003C_003Ec__CompilerGenerated75();
						_003C12_003Ascope76_003E._003C76_003Afilter_003E = (MeshFilter)_003C12_003A_003C_003ETHIS_003E.GetComponent(typeof(MeshFilter));
						_ = 50;
						_003C12_003Ascope77_003E = new _003C_003Ec__CompilerGenerated76();
						_003C12_003Ascope77_003E._003C77_003Amesh_003E = new Mesh();
						_003C12_003Ascope77_003E._003C77_003Amesh_003E.CombineMeshes(_003C12_003Ascope75_003E._003C75_003Ainstances_003E);
						_003C12_003Ascope76_003E._003C76_003Afilter_003E.sharedMesh = _003C12_003Ascope77_003E._003C77_003Amesh_003E;
						((Component)_003C12_003A_003C_003ETHIS_003E).GetComponent<Renderer>().material = (Material)_003C12_003Ascope72_003E._003C72_003Ade_003E.Key;
						((Component)_003C12_003A_003C_003ETHIS_003E).GetComponent<Renderer>().enabled = true;
					}
					else
					{
						_ = 51;
						_003C12_003Ascope78_003E = new _003C_003Ec__CompilerGenerated77();
						_003C12_003Ascope78_003E._003C78_003Ago_003E = new GameObject("Combined mesh");
						_003C12_003Ascope78_003E._003C78_003Ago_003E.transform.parent = _003C12_003A_003C_003ETHIS_003E.transform;
						_003C12_003Ascope78_003E._003C78_003Ago_003E.layer = _003C12_003A_003C_003ETHIS_003E.gameObject.layer;
						_003C12_003Ascope78_003E._003C78_003Ago_003E.transform.localScale = Vector3.one;
						_003C12_003Ascope78_003E._003C78_003Ago_003E.transform.localRotation = Quaternion.identity;
						_003C12_003Ascope78_003E._003C78_003Ago_003E.transform.localPosition = Vector3.zero;
						_003C12_003Ascope78_003E._003C78_003Ago_003E.AddComponent(typeof(MeshFilter));
						_003C12_003Ascope78_003E._003C78_003Ago_003E.AddComponent<MeshRenderer>();
						_003C12_003Ascope78_003E._003C78_003Ago_003E.GetComponent<Renderer>().material = (Material)_003C12_003Ascope72_003E._003C72_003Ade_003E.Key;
						_ = 52;
						_003C12_003Ascope79_003E = new _003C_003Ec__CompilerGenerated78();
						_003C12_003Ascope79_003E._003C79_003Afilter_003E = (MeshFilter)_003C12_003Ascope78_003E._003C78_003Ago_003E.GetComponent(typeof(MeshFilter));
						_ = 53;
						_003C12_003Ascope80_003E = new _003C_003Ec__CompilerGenerated79();
						_003C12_003Ascope80_003E._003C80_003Amesh_003E = new Mesh();
						_003C12_003Ascope80_003E._003C80_003Amesh_003E.CombineMeshes(_003C12_003Ascope75_003E._003C75_003Ainstances_003E);
						_003C12_003Ascope79_003E._003C79_003Afilter_003E.sharedMesh = _003C12_003Ascope80_003E._003C80_003Amesh_003E;
					}
					_003C12_003Ascope73_003E._003C73_003Astart_003E = Time.realtimeSinceStartup - _003C12_003Ascope73_003E._003C73_003Astart_003E;
					Combiner.ms_CombineMeshesTime += _003C12_003Ascope73_003E._003C73_003Astart_003E;
					goto IL_07f6;
				case 3:
					(_003C12_003Ascope72_003E._003C72_003A_0024s_31_003E as IDisposable)?.Dispose();
					_0024PC = -1;
					goto default;
				default:
					{
						return false;
					}
					IL_07f6:
					if (_003C12_003Ascope72_003E._003C72_003A_0024s_31_003E.MoveNext())
					{
						_003C12_003Ascope72_003E._003C72_003Ade_003E = (DictionaryEntry)_003C12_003Ascope72_003E._003C72_003A_0024s_31_003E.Current;
						goto case 2;
					}
					_0024PC = 3;
					goto case 3;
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
			case 2:
				try
				{
					break;
				}
				finally
				{
					(_003C12_003Ascope72_003E._003C72_003A_0024s_31_003E as IDisposable)?.Dispose();
				}
			default:
				_0024PC = -1;
				break;
			case 0:
			case 1:
			case 3:
				break;
			}
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	public MeshFilter[] filters;

	private IEnumerator Start()
	{
		_ = 35;
		_003C_003Ec__CompilerGenerated11 obj = new _003C_003Ec__CompilerGenerated11(0, this);
		return obj;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class cnShinyController : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated122 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated578
		{
			internal AssetLoader.ResultHolder _003C459_003Arh_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated579
		{
			internal AssetLoader.ResultHolder _003C460_003Atexture2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated580
		{
			internal AssetLoader.ResultHolder _003C461_003Atexture1_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated581
		{
			internal UnityEngine.Object _003C462_003Aprefab_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated582
		{
			internal Transform _003C463_003Amodel_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated583
		{
			internal Component[] _003C464_003Arenders_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated584
		{
			internal Component[] _003C465_003A_0024s_306_003E;

			internal int _003C465_003A_0024s_307_003E;

			internal int _003C465_003A_0024s_308_003E;

			internal Renderer _003C465_003Ard_003E;
		}

		internal MeshNameElement _003C123_003Ameshtable_003E;

		internal cnShinyController _003C123_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated582 _003C123_003Ascope463_003E;

		internal _003C_003Ec__CompilerGenerated581 _003C123_003Ascope462_003E;

		internal _003C_003Ec__CompilerGenerated580 _003C123_003Ascope461_003E;

		internal _003C_003Ec__CompilerGenerated583 _003C123_003Ascope464_003E;

		internal _003C_003Ec__CompilerGenerated579 _003C123_003Ascope460_003E;

		internal _003C_003Ec__CompilerGenerated578 _003C123_003Ascope459_003E;

		internal _003C_003Ec__CompilerGenerated584 _003C123_003Ascope465_003E;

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

		public _003C_003Ec__CompilerGenerated122(int _0024PC, cnShinyController parent)
		{
			this._0024PC = _0024PC;
			_003C123_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					if (_003C123_003Ameshtable_003E == null)
					{
						Logger.LogError("Failed to load asset Mob/ because mesh table doesn't exist");
						_0024PC = -1;
						goto default;
					}
					_ = 424;
					_003C123_003Ascope459_003E = new _003C_003Ec__CompilerGenerated578();
					_003C123_003Ascope459_003E._003C459_003Arh_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad("Mob/" + _003C123_003Ameshtable_003E.m_pstrMMeshModelString + ".kfm", typeof(Transform), _003C123_003Ascope459_003E._003C459_003Arh_003E);
					_0024PC = 1;
					break;
				case 1:
					_ = 425;
					_003C123_003Ascope460_003E = new _003C_003Ec__CompilerGenerated579();
					_003C123_003Ascope460_003E._003C460_003Atexture2_003E = new AssetLoader.ResultHolder();
					if (!_003C123_003Ameshtable_003E.m_pstrMTextureString2.Equals("null"))
					{
						_0024current = AssetLoader.RequestLoad("texture/" + _003C123_003Ameshtable_003E.m_pstrMTextureString2 + ".dds", typeof(Texture), _003C123_003Ascope460_003E._003C460_003Atexture2_003E);
						_0024PC = 2;
						break;
					}
					goto case 2;
				case 2:
					_ = 426;
					_003C123_003Ascope461_003E = new _003C_003Ec__CompilerGenerated580();
					_003C123_003Ascope461_003E._003C461_003Atexture1_003E = new AssetLoader.ResultHolder();
					if (!_003C123_003Ameshtable_003E.m_pstrMTextureString.Equals("null"))
					{
						_0024current = AssetLoader.RequestLoad("texture/" + _003C123_003Ameshtable_003E.m_pstrMTextureString + ".dds", typeof(Texture), _003C123_003Ascope461_003E._003C461_003Atexture1_003E);
						_0024PC = 3;
						break;
					}
					goto case 3;
				case 3:
					_ = 427;
					_003C123_003Ascope462_003E = new _003C_003Ec__CompilerGenerated581();
					_003C123_003Ascope462_003E._003C462_003Aprefab_003E = _003C123_003Ascope459_003E._003C459_003Arh_003E.result as Transform;
					if (_003C123_003Ascope462_003E._003C462_003Aprefab_003E == null)
					{
						Logger.LogError("Failed to load asset Mob/" + _003C123_003Ameshtable_003E.m_pstrMMeshModelString + ".kfm");
						_0024PC = -1;
					}
					else if (_003C123_003A_003C_003ETHIS_003E == null)
					{
						Logger.Log("container npc became null during load operation" + _003C123_003Ameshtable_003E.m_pstrMMeshModelString + ".kfm");
						_0024PC = -1;
					}
					else
					{
						_ = 428;
						_003C123_003Ascope463_003E = new _003C_003Ec__CompilerGenerated582();
						_003C123_003Ascope463_003E._003C463_003Amodel_003E = (Transform)UnityEngine.Object.Instantiate(_003C123_003Ascope462_003E._003C462_003Aprefab_003E, _003C123_003A_003C_003ETHIS_003E.transform.position, _003C123_003A_003C_003ETHIS_003E.transform.rotation);
						_003C123_003Ascope463_003E._003C463_003Amodel_003E.parent = _003C123_003A_003C_003ETHIS_003E.transform;
						_ = 429;
						_003C123_003Ascope464_003E = new _003C_003Ec__CompilerGenerated583();
						_003C123_003Ascope464_003E._003C464_003Arenders_003E = _003C123_003Ascope463_003E._003C463_003Amodel_003E.GetComponentsInChildren(typeof(Renderer));
						_ = 430;
						_003C123_003Ascope465_003E = new _003C_003Ec__CompilerGenerated584();
						_003C123_003Ascope465_003E._003C465_003A_0024s_306_003E = _003C123_003Ascope464_003E._003C464_003Arenders_003E;
						_003C123_003Ascope465_003E._003C465_003A_0024s_308_003E = _003C123_003Ascope465_003E._003C465_003A_0024s_306_003E.Length;
						_003C123_003Ascope465_003E._003C465_003A_0024s_307_003E = 0;
						while (_003C123_003Ascope465_003E._003C465_003A_0024s_307_003E < _003C123_003Ascope465_003E._003C465_003A_0024s_308_003E)
						{
							_003C123_003Ascope465_003E._003C465_003Ard_003E = (Renderer)_003C123_003Ascope465_003E._003C465_003A_0024s_306_003E[_003C123_003Ascope465_003E._003C465_003A_0024s_307_003E];
							if ((bool)_003C123_003Ascope465_003E._003C465_003Ard_003E && _003C123_003Ascope465_003E._003C465_003Ard_003E.material.name.Contains("sub") && !_003C123_003Ameshtable_003E.m_pstrMTextureString2.Equals("null") && (bool)_003C123_003Ascope465_003E._003C465_003Ard_003E && _003C123_003Ascope460_003E._003C460_003Atexture2_003E.result != null)
							{
								_003C123_003Ascope465_003E._003C465_003Ard_003E.material.SetTexture("_MainTex", _003C123_003Ascope460_003E._003C460_003Atexture2_003E.result as Texture);
								if (_003C123_003Ascope465_003E._003C465_003Ard_003E.material.HasProperty("_SpecMap"))
								{
									_003C123_003Ascope465_003E._003C465_003Ard_003E.material.SetTexture("_SpecMap", UserContainer.GetSubSpec());
								}
							}
							if ((bool)_003C123_003Ascope465_003E._003C465_003Ard_003E && _003C123_003Ascope465_003E._003C465_003Ard_003E.material.name.Contains("main") && !_003C123_003Ameshtable_003E.m_pstrMTextureString.Equals("null") && (bool)_003C123_003Ascope465_003E._003C465_003Ard_003E && _003C123_003Ascope461_003E._003C461_003Atexture1_003E.result != null)
							{
								_003C123_003Ascope465_003E._003C465_003Ard_003E.material.SetTexture("_MainTex", _003C123_003Ascope461_003E._003C461_003Atexture1_003E.result as Texture);
								if (_003C123_003Ascope465_003E._003C465_003Ard_003E.material.HasProperty("_SpecMap"))
								{
									_003C123_003Ascope465_003E._003C465_003Ard_003E.material.SetTexture("_SpecMap", UserContainer.GetMainSpec());
								}
							}
							_003C123_003Ascope465_003E._003C465_003A_0024s_307_003E++;
						}
						_003C123_003A_003C_003ETHIS_003E.SetModel(_003C123_003Ascope463_003E._003C463_003Amodel_003E);
						_0024PC = -1;
					}
					goto default;
				default:
					return false;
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

	public ShinyElement pTableData;

	public MeshNameElement pMeshName;

	public int iD;

	private Transform pModel;

	public void SetModel(Transform tr)
	{
		pModel = tr;
		pModel.tag = gameObject.tag;
		AppearEffect appearEffect = GetComponent(typeof(AppearEffect)) as AppearEffect;
		if ((bool)appearEffect)
		{
			appearEffect.Appear();
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public IEnumerator SetupShiny(MeshNameElement meshtable)
	{
		_ = 423;
		_003C_003Ec__CompilerGenerated122 obj = new _003C_003Ec__CompilerGenerated122(0, this);
		obj._003C123_003Ameshtable_003E = meshtable;
		return obj;
	}
}

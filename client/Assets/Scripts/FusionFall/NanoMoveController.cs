using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class NanoMoveController : MonoBehaviour
{
	private enum Pattern
	{
		NR = 1,
		CWR = 2,
		CCWR = 4,
		NP = 8,
		SP = 0x10,
		CP = 0x20,
		NT = 0x40,
		CWT = 0x80,
		CCWT = 0x100
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated117 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated556
		{
			internal GameObject _003C437_003AGO_003E;
		}

		internal int _003C118_003AiNum_003E;

		internal AssetBundleRequest _003C118_003Arequest_003E;

		internal Vector3 _003C118_003Apos_003E;

		internal Quaternion _003C118_003AqR_003E;

		internal float _003C118_003Ascale_003E;

		internal Transform _003C118_003ApRoot_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated556 _003C118_003Ascope437_003E;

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

		public _003C_003Ec__CompilerGenerated117(int _0024PC)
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
					_003C118_003Arequest_003E = EffectController.PreloadEffect(_003C118_003AiNum_003E);
					if (_003C118_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_004f;
				case 1:
					{
						if (!((AsynchronousOperation)_003C118_003Arequest_003E).isDone)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_004f;
					}
					IL_004f:
					_ = 399;
					_003C118_003Ascope437_003E = new _003C_003Ec__CompilerGenerated556();
					_003C118_003Ascope437_003E._003C437_003AGO_003E = EffectController.InstantiateEffect(_003C118_003AiNum_003E, _003C118_003Apos_003E, _003C118_003AqR_003E);
					if ((bool)_003C118_003Ascope437_003E._003C437_003AGO_003E)
					{
						(_003C118_003Ascope437_003E._003C437_003AGO_003E.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).SetParticleScale(_003C118_003Ascale_003E);
						if ((bool)_003C118_003ApRoot_003E)
						{
							_003C118_003Ascope437_003E._003C437_003AGO_003E.transform.parent = _003C118_003ApRoot_003E;
						}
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

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated118 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated557
		{
			internal GameObject _003C438_003AGO_003E;
		}

		internal int _003C119_003AiNum_003E;

		internal AssetBundleRequest _003C119_003Arequest_003E;

		internal Vector3 _003C119_003Apos_003E;

		internal Quaternion _003C119_003AqR_003E;

		internal int _003C119_003AiPriority_003E;

		internal float _003C119_003Ascale_003E;

		internal Transform _003C119_003ApRoot_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated557 _003C119_003Ascope438_003E;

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

		public _003C_003Ec__CompilerGenerated118(int _0024PC)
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
					_003C119_003Arequest_003E = EffectController.PreloadEffect(_003C119_003AiNum_003E);
					if (_003C119_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_004f;
				case 1:
					{
						if (!((AsynchronousOperation)_003C119_003Arequest_003E).isDone)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_004f;
					}
					IL_004f:
					_ = 400;
					_003C119_003Ascope438_003E = new _003C_003Ec__CompilerGenerated557();
					_003C119_003Ascope438_003E._003C438_003AGO_003E = EffectController.InstantiateEffectPriority(_003C119_003AiNum_003E, _003C119_003Apos_003E, _003C119_003AqR_003E, _003C119_003AiPriority_003E);
					if ((bool)_003C119_003Ascope438_003E._003C438_003AGO_003E)
					{
						(_003C119_003Ascope438_003E._003C438_003AGO_003E.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).SetParticleScale(_003C119_003Ascale_003E);
						if ((bool)_003C119_003ApRoot_003E)
						{
							_003C119_003Ascope438_003E._003C438_003AGO_003E.transform.parent = _003C119_003ApRoot_003E;
						}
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

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated119 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated558
		{
			internal AssetLoader.ResultHolder _003C439_003Arh_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated559
		{
			internal AssetLoader.ResultHolder _003C440_003Atexture2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated560
		{
			internal AssetLoader.ResultHolder _003C441_003Atexture1_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated561
		{
			internal Transform _003C442_003Aprefab_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated562
		{
			internal Transform _003C443_003Amodel_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated563
		{
			internal Component[] _003C444_003Arenders_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated564
		{
			internal Component[] _003C445_003A_0024s_295_003E;

			internal int _003C445_003A_0024s_296_003E;

			internal int _003C445_003A_0024s_297_003E;

			internal Renderer _003C445_003Ard_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated565
		{
			internal NanoAnimation _003C446_003Aani_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated566
		{
			internal Status _003C447_003Ast_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated567
		{
			internal Transform _003C448_003At_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated568
		{
			internal GameObject _003C449_003Aobjshadow_003E;
		}

		internal NanoMoveController _003C120_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated558 _003C120_003Ascope439_003E;

		internal _003C_003Ec__CompilerGenerated568 _003C120_003Ascope449_003E;

		internal _003C_003Ec__CompilerGenerated564 _003C120_003Ascope445_003E;

		internal _003C_003Ec__CompilerGenerated559 _003C120_003Ascope440_003E;

		internal _003C_003Ec__CompilerGenerated566 _003C120_003Ascope447_003E;

		internal _003C_003Ec__CompilerGenerated562 _003C120_003Ascope443_003E;

		internal _003C_003Ec__CompilerGenerated560 _003C120_003Ascope441_003E;

		internal _003C_003Ec__CompilerGenerated565 _003C120_003Ascope446_003E;

		internal _003C_003Ec__CompilerGenerated567 _003C120_003Ascope448_003E;

		internal _003C_003Ec__CompilerGenerated563 _003C120_003Ascope444_003E;

		internal _003C_003Ec__CompilerGenerated561 _003C120_003Ascope442_003E;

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

		public _003C_003Ec__CompilerGenerated119(int _0024PC, NanoMoveController parent)
		{
			this._0024PC = _0024PC;
			_003C120_003A_003C_003ETHIS_003E = parent;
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
					if (!AssetLoader.IsReadyFor(AssetLoader.Mode.FreeZone))
					{
						_0024current = 0;
						_0024PC = 1;
						break;
					}
					_ = 401;
					_003C120_003Ascope439_003E = new _003C_003Ec__CompilerGenerated558();
					_003C120_003Ascope439_003E._003C439_003Arh_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad("nano/" + _003C120_003A_003C_003ETHIS_003E.m_pMeshData.m_pstrMMeshModelString + ".kfm", typeof(Transform), _003C120_003Ascope439_003E._003C439_003Arh_003E);
					_0024PC = 2;
					break;
				case 2:
					_ = 402;
					_003C120_003Ascope440_003E = new _003C_003Ec__CompilerGenerated559();
					_003C120_003Ascope440_003E._003C440_003Atexture2_003E = new AssetLoader.ResultHolder();
					if (!_003C120_003A_003C_003ETHIS_003E.m_pMeshData.m_pstrMTextureString2.Equals("null"))
					{
						_0024current = AssetLoader.RequestLoad("texture/" + _003C120_003A_003C_003ETHIS_003E.m_pMeshData.m_pstrMTextureString2 + ".dds", typeof(Texture), _003C120_003Ascope440_003E._003C440_003Atexture2_003E);
						_0024PC = 3;
						break;
					}
					goto case 3;
				case 3:
					_ = 403;
					_003C120_003Ascope441_003E = new _003C_003Ec__CompilerGenerated560();
					_003C120_003Ascope441_003E._003C441_003Atexture1_003E = new AssetLoader.ResultHolder();
					if (!_003C120_003A_003C_003ETHIS_003E.m_pMeshData.m_pstrMTextureString.Equals("null"))
					{
						_0024current = AssetLoader.RequestLoad("texture/" + _003C120_003A_003C_003ETHIS_003E.m_pMeshData.m_pstrMTextureString + ".dds", typeof(Texture), _003C120_003Ascope441_003E._003C441_003Atexture1_003E);
						_0024PC = 4;
						break;
					}
					goto case 4;
				case 4:
					_ = 404;
					_003C120_003Ascope442_003E = new _003C_003Ec__CompilerGenerated561();
					_003C120_003Ascope442_003E._003C442_003Aprefab_003E = _003C120_003Ascope439_003E._003C439_003Arh_003E.result as Transform;
					if (_003C120_003Ascope442_003E._003C442_003Aprefab_003E == null)
					{
						Logger.LogError("Failed to load asset Mob/" + _003C120_003A_003C_003ETHIS_003E.m_pMeshData.m_pstrMMeshModelString + ".kfm");
						_0024PC = -1;
					}
					else if (_003C120_003A_003C_003ETHIS_003E == null)
					{
						Logger.Log("container npc became null during load operation" + _003C120_003A_003C_003ETHIS_003E.m_pMeshData.m_pstrMMeshModelString + ".kfm");
						_0024PC = -1;
					}
					else
					{
						if ((bool)((Component)_003C120_003Ascope442_003E._003C442_003Aprefab_003E).GetComponent<Animation>())
						{
							((Component)_003C120_003Ascope442_003E._003C442_003Aprefab_003E).GetComponent<Animation>().playAutomatically = false;
						}
						_ = 405;
						_003C120_003Ascope443_003E = new _003C_003Ec__CompilerGenerated562();
						_003C120_003Ascope443_003E._003C443_003Amodel_003E = (Transform)UnityEngine.Object.Instantiate((UnityEngine.Object)_003C120_003Ascope442_003E._003C442_003Aprefab_003E, _003C120_003A_003C_003ETHIS_003E.transform.position, _003C120_003A_003C_003ETHIS_003E.transform.rotation);
						_003C120_003Ascope443_003E._003C443_003Amodel_003E.parent = _003C120_003A_003C_003ETHIS_003E.transform;
						_ = 406;
						_003C120_003Ascope444_003E = new _003C_003Ec__CompilerGenerated563();
						_003C120_003Ascope444_003E._003C444_003Arenders_003E = _003C120_003Ascope443_003E._003C443_003Amodel_003E.GetComponentsInChildren(typeof(Renderer));
						_ = 407;
						_003C120_003Ascope445_003E = new _003C_003Ec__CompilerGenerated564();
						_003C120_003Ascope445_003E._003C445_003A_0024s_295_003E = _003C120_003Ascope444_003E._003C444_003Arenders_003E;
						_003C120_003Ascope445_003E._003C445_003A_0024s_297_003E = _003C120_003Ascope445_003E._003C445_003A_0024s_295_003E.Length;
						_003C120_003Ascope445_003E._003C445_003A_0024s_296_003E = 0;
						while (_003C120_003Ascope445_003E._003C445_003A_0024s_296_003E < _003C120_003Ascope445_003E._003C445_003A_0024s_297_003E)
						{
							_003C120_003Ascope445_003E._003C445_003Ard_003E = (Renderer)_003C120_003Ascope445_003E._003C445_003A_0024s_295_003E[_003C120_003Ascope445_003E._003C445_003A_0024s_296_003E];
							if ((bool)_003C120_003Ascope445_003E._003C445_003Ard_003E && _003C120_003Ascope445_003E._003C445_003Ard_003E.material.name.Contains("sub") && !_003C120_003A_003C_003ETHIS_003E.m_pMeshData.m_pstrMTextureString2.Equals("null") && (bool)_003C120_003Ascope445_003E._003C445_003Ard_003E && _003C120_003Ascope440_003E._003C440_003Atexture2_003E.result != null)
							{
								_003C120_003Ascope445_003E._003C445_003Ard_003E.material.SetTexture("_MainTex", _003C120_003Ascope440_003E._003C440_003Atexture2_003E.result as Texture);
								_003C120_003Ascope445_003E._003C445_003Ard_003E.material.SetTexture("_SpecMap", UserContainer.GetSubSpec());
								_003C120_003A_003C_003ETHIS_003E.SetMatterial(_003C120_003Ascope445_003E._003C445_003Ard_003E);
							}
							if ((bool)_003C120_003Ascope445_003E._003C445_003Ard_003E && _003C120_003Ascope445_003E._003C445_003Ard_003E.material.name.Contains("main") && (bool)_003C120_003Ascope445_003E._003C445_003Ard_003E && _003C120_003Ascope441_003E._003C441_003Atexture1_003E.result != null)
							{
								_003C120_003Ascope445_003E._003C445_003Ard_003E.material.SetTexture("_MainTex", _003C120_003Ascope441_003E._003C441_003Atexture1_003E.result as Texture);
								_003C120_003Ascope445_003E._003C445_003Ard_003E.material.SetTexture("_SpecMap", UserContainer.GetSubSpec());
								_003C120_003A_003C_003ETHIS_003E.SetMatterial(_003C120_003Ascope445_003E._003C445_003Ard_003E);
							}
							_003C120_003Ascope445_003E._003C445_003A_0024s_296_003E++;
						}
						_ = 408;
						_003C120_003Ascope446_003E = new _003C_003Ec__CompilerGenerated565();
						_003C120_003Ascope446_003E._003C446_003Aani_003E = _003C120_003A_003C_003ETHIS_003E.GetComponent(typeof(NanoAnimation)) as NanoAnimation;
						if ((bool)_003C120_003Ascope446_003E._003C446_003Aani_003E)
						{
							_003C120_003Ascope446_003E._003C446_003Aani_003E.SetModel(_003C120_003Ascope443_003E._003C443_003Amodel_003E);
							_003C120_003Ascope446_003E._003C446_003Aani_003E.Call();
						}
						_ = 409;
						_003C120_003Ascope447_003E = new _003C_003Ec__CompilerGenerated566();
						_003C120_003Ascope447_003E._003C447_003Ast_003E = _003C120_003A_003C_003ETHIS_003E.GetComponent(typeof(Status)) as Status;
						if ((bool)_003C120_003Ascope447_003E._003C447_003Ast_003E)
						{
							_003C120_003Ascope447_003E._003C447_003Ast_003E.SetModel(_003C120_003Ascope443_003E._003C443_003Amodel_003E);
						}
						_ = 410;
						_003C120_003Ascope448_003E = new _003C_003Ec__CompilerGenerated567();
						_003C120_003Ascope448_003E._003C448_003At_003E = _003C120_003A_003C_003ETHIS_003E.transform.Find("shadow");
						if ((bool)_003C120_003Ascope448_003E._003C448_003At_003E)
						{
							_003C120_003A_003C_003ETHIS_003E.shadow = _003C120_003A_003C_003ETHIS_003E.transform.Find("shadow").GetComponent(typeof(ActorShadowCaster)) as ActorShadowCaster;
						}
						else
						{
							_ = 411;
							_003C120_003Ascope449_003E = new _003C_003Ec__CompilerGenerated568();
							_003C120_003Ascope449_003E._003C449_003Aobjshadow_003E = new GameObject("shadow");
							_003C120_003Ascope449_003E._003C449_003Aobjshadow_003E.transform.parent = _003C120_003A_003C_003ETHIS_003E.transform;
							((ActorShadowCaster)_003C120_003Ascope449_003E._003C449_003Aobjshadow_003E.AddComponent(typeof(ActorShadowCaster))).scale = 1f;
							_003C120_003A_003C_003ETHIS_003E.shadow = _003C120_003A_003C_003ETHIS_003E.transform.Find("shadow").GetComponent(typeof(ActorShadowCaster)) as ActorShadowCaster;
						}
						if ((bool)_003C120_003A_003C_003ETHIS_003E.shadow)
						{
							_003C120_003A_003C_003ETHIS_003E.shadow.RegisterModelReady();
							_003C120_003A_003C_003ETHIS_003E.shadow.bAutoUpdate = false;
							_003C120_003A_003C_003ETHIS_003E.shadow.maxDistance = 1f;
						}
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

	public NanoElement m_pTable;

	public StringTableElement m_pStringData;

	public MeshNameElement m_pMeshData;

	public IconElement m_pIconData;

	private NanoAnimation nanoani;

	public Transform m_pUser;

	private float fPatternTime;

	private int iPattern;

	private float fRotateSpeed;

	private float fTurnSpeed;

	private float fPulseHeight;

	private float fPulsHz;

	private float fCurRotAngle;

	public int m_iPriority;

	private ActorShadowCaster shadow;

	public IEnumerator LoadEffect(int iNum, Vector3 pos, Quaternion qR, float scale, Transform pRoot)
	{
		_ = 396;
		_003C_003Ec__CompilerGenerated117 obj = new _003C_003Ec__CompilerGenerated117(0);
		obj._003C118_003AqR_003E = qR;
		obj._003C118_003AiNum_003E = iNum;
		obj._003C118_003Ascale_003E = scale;
		obj._003C118_003Apos_003E = pos;
		obj._003C118_003ApRoot_003E = pRoot;
		return obj;
	}

	public IEnumerator LoadEffectPriority(int iNum, Vector3 pos, Quaternion qR, float scale, Transform pRoot, int iPriority)
	{
		_ = 397;
		_003C_003Ec__CompilerGenerated118 obj = new _003C_003Ec__CompilerGenerated118(0);
		obj._003C119_003Apos_003E = pos;
		obj._003C119_003ApRoot_003E = pRoot;
		obj._003C119_003AqR_003E = qR;
		obj._003C119_003AiNum_003E = iNum;
		obj._003C119_003AiPriority_003E = iPriority;
		obj._003C119_003Ascale_003E = scale;
		return obj;
	}

	public void Call()
	{
		StartCoroutine(LoadEffectPriority(m_pTable.m_iStyle + 527, transform.position, transform.rotation, 1f, null, m_iPriority));
	}

	public void SetType(sNanoInfo Info)
	{
		int iNanoID = Info.iNanoID;
		NanoTableScript nanoTableScript = (NanoTableScript)TableContainer.GetTable(9);
		m_pTable = (NanoElement)nanoTableScript.GetAt(0, iNanoID);
		m_pStringData = (StringTableElement)nanoTableScript.GetAt(1, m_pTable.m_iNanoName);
		m_pMeshData = (MeshNameElement)nanoTableScript.GetAt(2, m_pTable.m_iMesh);
		m_pIconData = (IconElement)nanoTableScript.GetAt(3, m_pTable.m_iIcon1);
		Status status = gameObject.GetComponent(typeof(Status)) as Status;
		if (status != null)
		{
			status.iType = 4;
			status.iStyle = m_pTable.m_iStyle;
			status.iTableID = Info.iNanoID;
			status.iID = Info.iNanoID;
			status.iCurHP = Info.iNanoStamina;
			status.iMaxHP = m_pTable.m_iNanoBattery1;
		}
		StartCoroutine(SetupModel());
	}

	private IEnumerator SetupModel()
	{
		_ = 398;
		_003C_003Ec__CompilerGenerated119 obj = new _003C_003Ec__CompilerGenerated119(0, this);
		return obj;
	}

	private void SetMatterial(Renderer rd)
	{
		Color color = rd.material.GetColor("_Emission");
		if ((double)color.r == 0.0 && (double)color.g == 0.0 && (double)color.b == 0.0)
		{
			Material material = rd.material;
			Color value = new Color(0.25f, 0.25f, 0.25f, 0f);
			material.SetColor("_Emission", value);
		}
	}

	public void RePos()
	{
		fCurRotAngle = m_pUser.rotation.eulerAngles.y;
		Matrix4x4 identity = Matrix4x4.identity;
		identity.SetTRS(Vector3.zero, Quaternion.Euler(0f, fCurRotAngle, 0f), Vector3.one);
		Vector3 point = new Vector3(0.7f, 0f, 0f);
		Vector3 position = identity.MultiplyPoint3x4(point);
		position += m_pUser.position;
		position.y += 1.12f;
		transform.position = position;
		transform.rotation = m_pUser.rotation;
		Logger.Log("RePos Nano");
	}

	public void SetParent(Transform tr, int iPriority)
	{
		m_pUser = tr;
		fCurRotAngle = m_pUser.rotation.eulerAngles.y;
		Matrix4x4 identity = Matrix4x4.identity;
		identity.SetTRS(Vector3.zero, Quaternion.Euler(0f, fCurRotAngle, 0f), Vector3.one);
		Vector3 point = new Vector3(0.7f, 0f, 0f);
		Vector3 position = identity.MultiplyPoint3x4(point);
		position += m_pUser.position;
		position.y += 1.12f;
		transform.position = position;
		transform.rotation = m_pUser.rotation;
		m_iPriority = iPriority;
	}

	private void Awake()
	{
		nanoani = GetComponent(typeof(NanoAnimation)) as NanoAnimation;
	}

	private void Start()
	{
		SetNewPattern();
	}

	private void SetNewPattern()
	{
		fPatternTime = Time.time;
		int num = 1;
		switch (UnityEngine.Random.Range(0, 10))
		{
		case 0:
			num = 2;
			break;
		case 1:
			num = 4;
			break;
		}
		int num2 = 8;
		switch (UnityEngine.Random.Range(0, 3))
		{
		case 0:
			num2 = 16;
			break;
		case 1:
			num2 = 32;
			break;
		}
		int num3 = 64;
		switch (UnityEngine.Random.Range(0, 10))
		{
		case 0:
			num3 = 256;
			break;
		case 1:
			num3 = 128;
			break;
		}
		iPattern = num | num2 | num3;
		fRotateSpeed = UnityEngine.Random.Range(1f, 2f) * 180f / 3.14f;
		fTurnSpeed = UnityEngine.Random.Range(0.5f, 2f) * 180f / 3.14f;
		fPulseHeight = UnityEngine.Random.Range(0.1f, 0.3f);
		fPulsHz = UnityEngine.Random.Range(0.5f, 1.5f);
	}

	public void ForceUpdate()
	{
		if (m_pUser == null)
		{
			return;
		}
		bool flag = false;
		float num = Time.deltaTime;
		if (nanoani.iCurMode == 11 || nanoani.iCurMode == 12 || nanoani.iCurMode == 13 || nanoani.iCurMode == 2 || nanoani.iCurMode == 3 || nanoani.iCurMode == 4)
		{
			flag = true;
		}
		else if (Time.time - fPatternTime > 10f)
		{
			if (UnityEngine.Random.Range(0, 3) == 0)
			{
				SetNewPattern();
			}
			else
			{
				fPatternTime = Time.time;
			}
		}
		if (flag)
		{
			if (nanoani.iCurMode == 11 || nanoani.iCurMode == 12 || nanoani.iCurMode == 13)
			{
				transform.rotation = m_pUser.rotation;
			}
			num = 0f;
		}
		if ((iPattern & 0x80) == 128)
		{
			transform.Rotate(0f, num * fTurnSpeed, 0f);
		}
		else if ((iPattern & 0x100) == 256)
		{
			transform.Rotate(0f, (0f - num) * fTurnSpeed, 0f);
		}
		if ((iPattern & 2) == 2)
		{
			fCurRotAngle += num * fRotateSpeed;
		}
		if ((iPattern & 4) == 4)
		{
			fCurRotAngle -= num * fRotateSpeed;
		}
		Matrix4x4 identity = Matrix4x4.identity;
		identity.SetTRS(Vector3.zero, Quaternion.Euler(0f, fCurRotAngle, 0f), Vector3.one);
		Vector3 vector = new Vector3(0.7f, 0f, 0f);
		Vector3 vector2 = identity.MultiplyVector(vector);
		vector2 += m_pUser.position;
		float num2 = 1.12f;
		if ((iPattern & 0x10) == 16)
		{
			num2 += Mathf.Sin(fPulsHz * fPatternTime * 3.14f) * fPulseHeight;
		}
		if ((iPattern & 0x20) == 32)
		{
			num2 += Mathf.Cos(fPulsHz * fPatternTime * 3.14f) * fPulseHeight;
		}
		vector2.y += num2;
		Vector3 position = transform.position;
		transform.position = (1f - Time.deltaTime * 3f) * position + Time.deltaTime * 3f * vector2;
		if ((bool)shadow)
		{
			shadow.OnUpdateNano();
		}
	}
}

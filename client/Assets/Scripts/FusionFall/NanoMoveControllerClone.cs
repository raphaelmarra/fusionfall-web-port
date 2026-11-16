using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class NanoMoveControllerClone : MonoBehaviour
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
	private class _003C_003Ec__CompilerGenerated120 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated569
		{
			internal AssetLoader.ResultHolder _003C450_003Arh_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated570
		{
			internal AssetLoader.ResultHolder _003C451_003Atexture2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated571
		{
			internal AssetLoader.ResultHolder _003C452_003Atexture1_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated572
		{
			internal Transform _003C453_003Aprefab_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated573
		{
			internal Transform _003C454_003Amodel_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated574
		{
			internal Component[] _003C455_003Arenders_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated575
		{
			internal Component[] _003C456_003A_0024s_298_003E;

			internal int _003C456_003A_0024s_299_003E;

			internal int _003C456_003A_0024s_300_003E;

			internal Renderer _003C456_003Ard_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated576
		{
			internal NanoAnimation _003C457_003Aani_003E;
		}

		internal NanoMoveControllerClone _003C121_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated576 _003C121_003Ascope457_003E;

		internal _003C_003Ec__CompilerGenerated572 _003C121_003Ascope453_003E;

		internal _003C_003Ec__CompilerGenerated575 _003C121_003Ascope456_003E;

		internal _003C_003Ec__CompilerGenerated571 _003C121_003Ascope452_003E;

		internal _003C_003Ec__CompilerGenerated574 _003C121_003Ascope455_003E;

		internal _003C_003Ec__CompilerGenerated570 _003C121_003Ascope451_003E;

		internal _003C_003Ec__CompilerGenerated573 _003C121_003Ascope454_003E;

		internal _003C_003Ec__CompilerGenerated569 _003C121_003Ascope450_003E;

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

		public _003C_003Ec__CompilerGenerated120(int _0024PC, NanoMoveControllerClone parent)
		{
			this._0024PC = _0024PC;
			_003C121_003A_003C_003ETHIS_003E = parent;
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
					_ = 413;
					_003C121_003Ascope450_003E = new _003C_003Ec__CompilerGenerated569();
					_003C121_003Ascope450_003E._003C450_003Arh_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad("nano/" + _003C121_003A_003C_003ETHIS_003E.m_pMeshData.m_pstrMMeshModelString + ".kfm", typeof(Transform), _003C121_003Ascope450_003E._003C450_003Arh_003E);
					_0024PC = 2;
					break;
				case 2:
					_ = 414;
					_003C121_003Ascope451_003E = new _003C_003Ec__CompilerGenerated570();
					_003C121_003Ascope451_003E._003C451_003Atexture2_003E = new AssetLoader.ResultHolder();
					if (!_003C121_003A_003C_003ETHIS_003E.m_pMeshData.m_pstrMTextureString2.Equals("null"))
					{
						_0024current = AssetLoader.RequestLoad("texture/" + _003C121_003A_003C_003ETHIS_003E.m_pMeshData.m_pstrMTextureString2 + ".dds", typeof(Texture), _003C121_003Ascope451_003E._003C451_003Atexture2_003E);
						_0024PC = 3;
						break;
					}
					goto case 3;
				case 3:
					_ = 415;
					_003C121_003Ascope452_003E = new _003C_003Ec__CompilerGenerated571();
					_003C121_003Ascope452_003E._003C452_003Atexture1_003E = new AssetLoader.ResultHolder();
					if (!_003C121_003A_003C_003ETHIS_003E.m_pMeshData.m_pstrMTextureString.Equals("null"))
					{
						_0024current = AssetLoader.RequestLoad("texture/" + _003C121_003A_003C_003ETHIS_003E.m_pMeshData.m_pstrMTextureString + ".dds", typeof(Texture), _003C121_003Ascope452_003E._003C452_003Atexture1_003E);
						_0024PC = 4;
						break;
					}
					goto case 4;
				case 4:
					_ = 416;
					_003C121_003Ascope453_003E = new _003C_003Ec__CompilerGenerated572();
					_003C121_003Ascope453_003E._003C453_003Aprefab_003E = _003C121_003Ascope450_003E._003C450_003Arh_003E.result as Transform;
					if (_003C121_003Ascope453_003E._003C453_003Aprefab_003E == null)
					{
						Logger.LogError("Failed to load asset Mob/" + _003C121_003A_003C_003ETHIS_003E.m_pMeshData.m_pstrMMeshModelString + ".kfm");
						_0024PC = -1;
					}
					else if (_003C121_003A_003C_003ETHIS_003E == null)
					{
						Logger.Log("container npc became null during load operation" + _003C121_003A_003C_003ETHIS_003E.m_pMeshData.m_pstrMMeshModelString + ".kfm");
						_0024PC = -1;
					}
					else
					{
						if ((bool)((Component)_003C121_003Ascope453_003E._003C453_003Aprefab_003E).GetComponent<Animation>())
						{
							((Component)_003C121_003Ascope453_003E._003C453_003Aprefab_003E).GetComponent<Animation>().playAutomatically = false;
						}
						_ = 417;
						_003C121_003Ascope454_003E = new _003C_003Ec__CompilerGenerated573();
						_003C121_003Ascope454_003E._003C454_003Amodel_003E = (Transform)UnityEngine.Object.Instantiate((UnityEngine.Object)_003C121_003Ascope453_003E._003C453_003Aprefab_003E, _003C121_003A_003C_003ETHIS_003E.transform.position, _003C121_003A_003C_003ETHIS_003E.transform.rotation);
						_003C121_003Ascope454_003E._003C454_003Amodel_003E.parent = _003C121_003A_003C_003ETHIS_003E.transform;
						_ = 418;
						_003C121_003Ascope455_003E = new _003C_003Ec__CompilerGenerated574();
						_003C121_003Ascope455_003E._003C455_003Arenders_003E = _003C121_003Ascope454_003E._003C454_003Amodel_003E.GetComponentsInChildren(typeof(Renderer));
						_ = 419;
						_003C121_003Ascope456_003E = new _003C_003Ec__CompilerGenerated575();
						_003C121_003Ascope456_003E._003C456_003A_0024s_298_003E = _003C121_003Ascope455_003E._003C455_003Arenders_003E;
						_003C121_003Ascope456_003E._003C456_003A_0024s_300_003E = _003C121_003Ascope456_003E._003C456_003A_0024s_298_003E.Length;
						_003C121_003Ascope456_003E._003C456_003A_0024s_299_003E = 0;
						while (_003C121_003Ascope456_003E._003C456_003A_0024s_299_003E < _003C121_003Ascope456_003E._003C456_003A_0024s_300_003E)
						{
							_003C121_003Ascope456_003E._003C456_003Ard_003E = (Renderer)_003C121_003Ascope456_003E._003C456_003A_0024s_298_003E[_003C121_003Ascope456_003E._003C456_003A_0024s_299_003E];
							if ((bool)_003C121_003Ascope456_003E._003C456_003Ard_003E && _003C121_003Ascope456_003E._003C456_003Ard_003E.material.name.Contains("sub") && !_003C121_003A_003C_003ETHIS_003E.m_pMeshData.m_pstrMTextureString2.Equals("null") && (bool)_003C121_003Ascope456_003E._003C456_003Ard_003E && _003C121_003Ascope451_003E._003C451_003Atexture2_003E.result != null)
							{
								_003C121_003Ascope456_003E._003C456_003Ard_003E.material.SetTexture("_MainTex", _003C121_003Ascope451_003E._003C451_003Atexture2_003E.result as Texture);
								_003C121_003Ascope456_003E._003C456_003Ard_003E.material.SetTexture("_SpecMap", UserContainer.GetSubSpec());
								_003C121_003A_003C_003ETHIS_003E.SetMatterial(_003C121_003Ascope456_003E._003C456_003Ard_003E);
							}
							if ((bool)_003C121_003Ascope456_003E._003C456_003Ard_003E && _003C121_003Ascope456_003E._003C456_003Ard_003E.material.name.Contains("main") && (bool)_003C121_003Ascope456_003E._003C456_003Ard_003E && _003C121_003Ascope452_003E._003C452_003Atexture1_003E.result != null)
							{
								_003C121_003Ascope456_003E._003C456_003Ard_003E.material.SetTexture("_MainTex", _003C121_003Ascope452_003E._003C452_003Atexture1_003E.result as Texture);
								_003C121_003Ascope456_003E._003C456_003Ard_003E.material.SetTexture("_SpecMap", UserContainer.GetSubSpec());
								_003C121_003A_003C_003ETHIS_003E.SetMatterial(_003C121_003Ascope456_003E._003C456_003Ard_003E);
							}
							_003C121_003Ascope456_003E._003C456_003A_0024s_299_003E++;
						}
						_ = 420;
						_003C121_003Ascope457_003E = new _003C_003Ec__CompilerGenerated576();
						_003C121_003Ascope457_003E._003C457_003Aani_003E = _003C121_003A_003C_003ETHIS_003E.GetComponent(typeof(NanoAnimation)) as NanoAnimation;
						if ((bool)_003C121_003Ascope457_003E._003C457_003Aani_003E)
						{
							_003C121_003Ascope457_003E._003C457_003Aani_003E.SetModel(_003C121_003Ascope454_003E._003C454_003Amodel_003E);
							_003C121_003Ascope457_003E._003C457_003Aani_003E.SetStandMotion();
							if (_003C121_003A_003C_003ETHIS_003E.iStartSkillAni > 0)
							{
								_003C121_003Ascope457_003E._003C457_003Aani_003E.SkillSpecial(_003C121_003A_003C_003ETHIS_003E.iStartSkillAni);
							}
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

	public int iStartSkillAni;

	public void Call()
	{
		EffectController.InstantiateEffect(m_pTable.m_iStyle + 527, transform.position, transform.rotation);
	}

	public void SetType(sNanoInfo Info)
	{
		int iNanoID = Info.iNanoID;
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent2[0] = 9;
		cnEvent.SendEvent(cnEvent2);
		NanoTableScript nanoTableScript = (NanoTableScript)cnEvent2[0];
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
		_ = 412;
		_003C_003Ec__CompilerGenerated120 obj = new _003C_003Ec__CompilerGenerated120(0, this);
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

	private void Update()
	{
		bool flag = false;
	}
}

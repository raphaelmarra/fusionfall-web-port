using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class EventNanoController : MonoBehaviour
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
	private class _003C_003Ec__CompilerGenerated116 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated550
		{
			internal AssetLoader.ResultHolder _003C431_003Atexture2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated551
		{
			internal AssetLoader.ResultHolder _003C432_003Atexture1_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated552
		{
			internal Transform _003C433_003Aprefab_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated553
		{
			internal Transform _003C434_003Amodel_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated554
		{
			internal Component[] _003C435_003Arenders_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated555
		{
			internal Component[] _003C436_003A_0024s_291_003E;

			internal int _003C436_003A_0024s_292_003E;

			internal int _003C436_003A_0024s_293_003E;

			internal Renderer _003C436_003Ard_003E;
		}

		internal AssetLoader.ResultHolder _003C117_003Arh_003E;

		internal EventNanoController _003C117_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated551 _003C117_003Ascope432_003E;

		internal _003C_003Ec__CompilerGenerated550 _003C117_003Ascope431_003E;

		internal _003C_003Ec__CompilerGenerated555 _003C117_003Ascope436_003E;

		internal _003C_003Ec__CompilerGenerated554 _003C117_003Ascope435_003E;

		internal _003C_003Ec__CompilerGenerated553 _003C117_003Ascope434_003E;

		internal _003C_003Ec__CompilerGenerated552 _003C117_003Ascope433_003E;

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

		public _003C_003Ec__CompilerGenerated116(int _0024PC, EventNanoController parent)
		{
			this._0024PC = _0024PC;
			_003C117_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C117_003Arh_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad("nano/" + _003C117_003A_003C_003ETHIS_003E.m_pMeshData.m_pstrMMeshModelString + ".kfm", typeof(Transform), _003C117_003Arh_003E);
					_0024PC = 1;
					break;
				case 1:
					_ = 390;
					_003C117_003Ascope431_003E = new _003C_003Ec__CompilerGenerated550();
					_003C117_003Ascope431_003E._003C431_003Atexture2_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad("texture/" + _003C117_003A_003C_003ETHIS_003E.m_pMeshData.m_pstrMTextureString2 + ".dds", typeof(Texture), _003C117_003Ascope431_003E._003C431_003Atexture2_003E);
					_0024PC = 2;
					break;
				case 2:
					_ = 391;
					_003C117_003Ascope432_003E = new _003C_003Ec__CompilerGenerated551();
					_003C117_003Ascope432_003E._003C432_003Atexture1_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad("texture/" + _003C117_003A_003C_003ETHIS_003E.m_pMeshData.m_pstrMTextureString + ".dds", typeof(Texture), _003C117_003Ascope432_003E._003C432_003Atexture1_003E);
					_0024PC = 3;
					break;
				case 3:
					_ = 392;
					_003C117_003Ascope433_003E = new _003C_003Ec__CompilerGenerated552();
					_003C117_003Ascope433_003E._003C433_003Aprefab_003E = _003C117_003Arh_003E.result as Transform;
					if (_003C117_003Ascope433_003E._003C433_003Aprefab_003E == null)
					{
						Logger.LogError("Failed to load asset Mob/" + _003C117_003A_003C_003ETHIS_003E.m_pMeshData.m_pstrMMeshModelString + ".kfm");
						_0024PC = -1;
					}
					else
					{
						if ((bool)((Component)_003C117_003Ascope433_003E._003C433_003Aprefab_003E).GetComponent<Animation>())
						{
							((Component)_003C117_003Ascope433_003E._003C433_003Aprefab_003E).GetComponent<Animation>().playAutomatically = false;
						}
						if (_003C117_003A_003C_003ETHIS_003E == null)
						{
							Logger.Log("container npc became null during load operation" + _003C117_003A_003C_003ETHIS_003E.m_pMeshData.m_pstrMMeshModelString + ".kfm");
							_0024PC = -1;
						}
						else
						{
							_ = 393;
							_003C117_003Ascope434_003E = new _003C_003Ec__CompilerGenerated553();
							_003C117_003Ascope434_003E._003C434_003Amodel_003E = (Transform)UnityEngine.Object.Instantiate((UnityEngine.Object)_003C117_003Ascope433_003E._003C433_003Aprefab_003E, _003C117_003A_003C_003ETHIS_003E.transform.position, _003C117_003A_003C_003ETHIS_003E.transform.rotation);
							_003C117_003Ascope434_003E._003C434_003Amodel_003E.parent = _003C117_003A_003C_003ETHIS_003E.transform;
							_ = 394;
							_003C117_003Ascope435_003E = new _003C_003Ec__CompilerGenerated554();
							_003C117_003Ascope435_003E._003C435_003Arenders_003E = _003C117_003Ascope434_003E._003C434_003Amodel_003E.GetComponentsInChildren(typeof(Renderer));
							_ = 395;
							_003C117_003Ascope436_003E = new _003C_003Ec__CompilerGenerated555();
							_003C117_003Ascope436_003E._003C436_003A_0024s_291_003E = _003C117_003Ascope435_003E._003C435_003Arenders_003E;
							_003C117_003Ascope436_003E._003C436_003A_0024s_293_003E = _003C117_003Ascope436_003E._003C436_003A_0024s_291_003E.Length;
							_003C117_003Ascope436_003E._003C436_003A_0024s_292_003E = 0;
							while (_003C117_003Ascope436_003E._003C436_003A_0024s_292_003E < _003C117_003Ascope436_003E._003C436_003A_0024s_293_003E)
							{
								_003C117_003Ascope436_003E._003C436_003Ard_003E = (Renderer)_003C117_003Ascope436_003E._003C436_003A_0024s_291_003E[_003C117_003Ascope436_003E._003C436_003A_0024s_292_003E];
								if ((bool)_003C117_003Ascope436_003E._003C436_003Ard_003E && _003C117_003Ascope436_003E._003C436_003Ard_003E.material.name.Contains("sub") && !_003C117_003A_003C_003ETHIS_003E.m_pMeshData.m_pstrMTextureString2.Equals("null") && (bool)_003C117_003Ascope436_003E._003C436_003Ard_003E && _003C117_003Ascope431_003E._003C431_003Atexture2_003E.result != null)
								{
									_003C117_003Ascope436_003E._003C436_003Ard_003E.material.SetTexture("_MainTex", _003C117_003Ascope431_003E._003C431_003Atexture2_003E.result as Texture);
									_003C117_003Ascope436_003E._003C436_003Ard_003E.material.SetTexture("_SpecMap", UserContainer.GetSubSpec());
									_003C117_003A_003C_003ETHIS_003E.SetMatterial(_003C117_003Ascope436_003E._003C436_003Ard_003E);
								}
								if ((bool)_003C117_003Ascope436_003E._003C436_003Ard_003E && _003C117_003Ascope436_003E._003C436_003Ard_003E.material.name.Contains("main") && (bool)_003C117_003Ascope436_003E._003C436_003Ard_003E && _003C117_003Ascope432_003E._003C432_003Atexture1_003E.result != null)
								{
									_003C117_003Ascope436_003E._003C436_003Ard_003E.material.SetTexture("_MainTex", _003C117_003Ascope432_003E._003C432_003Atexture1_003E.result as Texture);
									_003C117_003Ascope436_003E._003C436_003Ard_003E.material.SetTexture("_SpecMap", UserContainer.GetSubSpec());
									_003C117_003A_003C_003ETHIS_003E.SetMatterial(_003C117_003Ascope436_003E._003C436_003Ard_003E);
								}
								_003C117_003Ascope436_003E._003C436_003A_0024s_292_003E++;
							}
							_003C117_003A_003C_003ETHIS_003E.SendMessage("SetModel", _003C117_003Ascope434_003E._003C434_003Amodel_003E);
							_0024PC = -1;
						}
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
		_ = 389;
		_003C_003Ec__CompilerGenerated116 obj = new _003C_003Ec__CompilerGenerated116(0, this);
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

	public void SetParent(Transform tr)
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
		if (m_pUser == null)
		{
			return;
		}
		bool flag = false;
		float num = Time.deltaTime;
		if (nanoani.iCurMode == 11 || nanoani.iCurMode == 12 || nanoani.iCurMode == 11 || nanoani.iCurMode == 2 || nanoani.iCurMode == 3 || nanoani.iCurMode == 4)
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
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class cnBusMoveController : MonoBehaviour
{
	public enum FuncType
	{
		Move,
		Goto,
		GetMovement,
		Max
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated13 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated214
		{
			internal Transform _003C215_003Atmodel_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated215
		{
			internal AssetLoader.ResultHolder _003C216_003Arh_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated216
		{
			internal AssetLoader.ResultHolder _003C217_003Atexture2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated217
		{
			internal AssetLoader.ResultHolder _003C218_003Atexture1_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated218
		{
			internal UnityEngine.Object _003C219_003Aprefab_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated219
		{
			internal Transform _003C220_003Amodel_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated220
		{
			internal Component[] _003C221_003Arenders_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated221
		{
			internal Component[] _003C222_003A_0024s_17_003E;

			internal int _003C222_003A_0024s_18_003E;

			internal int _003C222_003A_0024s_19_003E;

			internal Renderer _003C222_003Ard_003E;
		}

		internal cnBusContainer _003C14_003Acontainer_003E;

		internal cnBusMoveController _003C14_003A_003C_003ETHIS_003E;

		internal MeshNameElement _003C14_003Ameshtable_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated218 _003C14_003Ascope219_003E;

		internal _003C_003Ec__CompilerGenerated221 _003C14_003Ascope222_003E;

		internal _003C_003Ec__CompilerGenerated217 _003C14_003Ascope218_003E;

		internal _003C_003Ec__CompilerGenerated215 _003C14_003Ascope216_003E;

		internal _003C_003Ec__CompilerGenerated214 _003C14_003Ascope215_003E;

		internal _003C_003Ec__CompilerGenerated220 _003C14_003Ascope221_003E;

		internal _003C_003Ec__CompilerGenerated216 _003C14_003Ascope217_003E;

		internal _003C_003Ec__CompilerGenerated219 _003C14_003Ascope220_003E;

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

		public _003C_003Ec__CompilerGenerated13(int _0024PC, cnBusMoveController parent)
		{
			this._0024PC = _0024PC;
			_003C14_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					if ((bool)_003C14_003Acontainer_003E.BusModel)
					{
						_ = 71;
						_003C14_003Ascope215_003E = new _003C_003Ec__CompilerGenerated214();
						_003C14_003Ascope215_003E._003C215_003Atmodel_003E = (Transform)UnityEngine.Object.Instantiate((UnityEngine.Object)_003C14_003Acontainer_003E.BusModel, _003C14_003A_003C_003ETHIS_003E.transform.position, _003C14_003A_003C_003ETHIS_003E.transform.rotation);
						_003C14_003Ascope215_003E._003C215_003Atmodel_003E.parent = _003C14_003A_003C_003ETHIS_003E.transform;
						_003C14_003A_003C_003ETHIS_003E.SetModel(_003C14_003Ascope215_003E._003C215_003Atmodel_003E);
						_0024PC = -1;
					}
					else
					{
						if (_003C14_003Ameshtable_003E != null)
						{
							_ = 72;
							_003C14_003Ascope216_003E = new _003C_003Ec__CompilerGenerated215();
							_003C14_003Ascope216_003E._003C216_003Arh_003E = new AssetLoader.ResultHolder();
							_0024current = AssetLoader.RequestLoad("Mob/" + _003C14_003Ameshtable_003E.m_pstrMMeshModelString + ".kfm", typeof(Transform), _003C14_003Ascope216_003E._003C216_003Arh_003E);
							_0024PC = 1;
							break;
						}
						Logger.LogError("Failed to load asset Mob/ because mesh table doesn't exist");
						_0024PC = -1;
					}
					goto default;
				case 1:
					_ = 73;
					_003C14_003Ascope217_003E = new _003C_003Ec__CompilerGenerated216();
					_003C14_003Ascope217_003E._003C217_003Atexture2_003E = new AssetLoader.ResultHolder();
					if (!_003C14_003Ameshtable_003E.m_pstrMTextureString2.Equals("null"))
					{
						_0024current = AssetLoader.RequestLoad("texture/" + _003C14_003Ameshtable_003E.m_pstrMTextureString2 + ".dds", typeof(Texture), _003C14_003Ascope217_003E._003C217_003Atexture2_003E);
						_0024PC = 2;
						break;
					}
					goto case 2;
				case 2:
					_ = 74;
					_003C14_003Ascope218_003E = new _003C_003Ec__CompilerGenerated217();
					_003C14_003Ascope218_003E._003C218_003Atexture1_003E = new AssetLoader.ResultHolder();
					if (!_003C14_003Ameshtable_003E.m_pstrMTextureString.Equals("null"))
					{
						_0024current = AssetLoader.RequestLoad("texture/" + _003C14_003Ameshtable_003E.m_pstrMTextureString + ".dds", typeof(Texture), _003C14_003Ascope218_003E._003C218_003Atexture1_003E);
						_0024PC = 3;
						break;
					}
					goto case 3;
				case 3:
					_ = 75;
					_003C14_003Ascope219_003E = new _003C_003Ec__CompilerGenerated218();
					_003C14_003Ascope219_003E._003C219_003Aprefab_003E = _003C14_003Ascope216_003E._003C216_003Arh_003E.result as Transform;
					if (_003C14_003Ascope219_003E._003C219_003Aprefab_003E == null)
					{
						Logger.LogError("Failed to load asset Mob/" + _003C14_003Ameshtable_003E.m_pstrMMeshModelString + ".kfm");
						_0024PC = -1;
					}
					else if (_003C14_003A_003C_003ETHIS_003E == null)
					{
						Logger.Log("container npc became null during load operation" + _003C14_003Ameshtable_003E.m_pstrMMeshModelString + ".kfm");
						_0024PC = -1;
					}
					else
					{
						_ = 76;
						_003C14_003Ascope220_003E = new _003C_003Ec__CompilerGenerated219();
						_003C14_003Ascope220_003E._003C220_003Amodel_003E = (Transform)UnityEngine.Object.Instantiate(_003C14_003Ascope219_003E._003C219_003Aprefab_003E, _003C14_003A_003C_003ETHIS_003E.transform.position, _003C14_003A_003C_003ETHIS_003E.transform.rotation);
						_003C14_003Ascope220_003E._003C220_003Amodel_003E.parent = _003C14_003A_003C_003ETHIS_003E.transform;
						_ = 77;
						_003C14_003Ascope221_003E = new _003C_003Ec__CompilerGenerated220();
						_003C14_003Ascope221_003E._003C221_003Arenders_003E = _003C14_003Ascope220_003E._003C220_003Amodel_003E.GetComponentsInChildren(typeof(Renderer));
						_ = 78;
						_003C14_003Ascope222_003E = new _003C_003Ec__CompilerGenerated221();
						_003C14_003Ascope222_003E._003C222_003A_0024s_17_003E = _003C14_003Ascope221_003E._003C221_003Arenders_003E;
						_003C14_003Ascope222_003E._003C222_003A_0024s_19_003E = _003C14_003Ascope222_003E._003C222_003A_0024s_17_003E.Length;
						_003C14_003Ascope222_003E._003C222_003A_0024s_18_003E = 0;
						while (_003C14_003Ascope222_003E._003C222_003A_0024s_18_003E < _003C14_003Ascope222_003E._003C222_003A_0024s_19_003E)
						{
							_003C14_003Ascope222_003E._003C222_003Ard_003E = (Renderer)_003C14_003Ascope222_003E._003C222_003A_0024s_17_003E[_003C14_003Ascope222_003E._003C222_003A_0024s_18_003E];
							if ((bool)_003C14_003Ascope222_003E._003C222_003Ard_003E && _003C14_003Ascope222_003E._003C222_003Ard_003E.material.name.Contains("sub") && !_003C14_003Ameshtable_003E.m_pstrMTextureString2.Equals("null") && (bool)_003C14_003Ascope222_003E._003C222_003Ard_003E && _003C14_003Ascope217_003E._003C217_003Atexture2_003E.result != null)
							{
								_003C14_003Ascope222_003E._003C222_003Ard_003E.material.SetTexture("_MainTex", _003C14_003Ascope217_003E._003C217_003Atexture2_003E.result as Texture);
								_003C14_003Ascope222_003E._003C222_003Ard_003E.material.SetTexture("_SpecMap", UserContainer.GetSubSpec());
							}
							if ((bool)_003C14_003Ascope222_003E._003C222_003Ard_003E && _003C14_003Ascope222_003E._003C222_003Ard_003E.material.name.Contains("main") && !_003C14_003Ameshtable_003E.m_pstrMTextureString.Equals("null") && (bool)_003C14_003Ascope222_003E._003C222_003Ard_003E && _003C14_003Ascope218_003E._003C218_003Atexture1_003E.result != null)
							{
								_003C14_003Ascope222_003E._003C222_003Ard_003E.material.SetTexture("_MainTex", _003C14_003Ascope218_003E._003C218_003Atexture1_003E.result as Texture);
								_003C14_003Ascope222_003E._003C222_003Ard_003E.material.SetTexture("_SpecMap", UserContainer.GetMainSpec());
							}
							_003C14_003Ascope222_003E._003C222_003A_0024s_18_003E++;
						}
						_003C14_003A_003C_003ETHIS_003E.SetModel(_003C14_003Ascope220_003E._003C220_003Amodel_003E);
						cnBusContainer cnBusContainer2 = _003C14_003Acontainer_003E;
						Transform original = _003C14_003Ascope220_003E._003C220_003Amodel_003E;
						Vector3 position = new Vector3(-1000f, -1000f, -10000f);
						cnBusContainer2.BusModel = (Transform)UnityEngine.Object.Instantiate((UnityEngine.Object)original, position, Quaternion.identity);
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

	public delegate void ManagerFunc(cnEvent myevent);

	public TransportationElement pTableData;

	public MeshNameElement pMeshName;

	public int iD;

	private Transform pModel;

	public Vector3 kTargetPosition;

	private float fMoveSpeed = 6f;

	public Vector3 kMovement;

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[3];

	private float GotoTime;

	private void Awake()
	{
		arrayCallFunc[0] = ReceiveMove;
		arrayCallFunc[1] = ReceiveGoto;
		arrayCallFunc[2] = ReceiveGetMovement;
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
	}

	public void SetModel(Transform tr)
	{
		pModel = tr;
		AvatarUtil.SetChildTag(pModel, gameObject.tag);
		((Component)tr).GetComponent<Animation>()["stand1"].wrapMode = WrapMode.Loop;
		((Component)tr).GetComponent<Animation>().Play("stand1");
		AppearEffect appearEffect = GetComponent(typeof(AppearEffect)) as AppearEffect;
		if ((bool)appearEffect)
		{
			appearEffect.Appear();
		}
	}

	public void Goto(Vector3 Target, float fSpeed)
	{
		if ((Target - kTargetPosition).magnitude < 0.1f && Mathf.Abs(fSpeed - fMoveSpeed) < 0.01f)
		{
			return;
		}
		Vector3 vector = kTargetPosition - transform.position;
		if (vector.magnitude > 1f)
		{
			transform.position = kTargetPosition;
			Transform player = UserContainer.GetPlayer();
			if ((bool)player)
			{
				cnAvatarThirdPersonMove cnAvatarThirdPersonMove2 = player.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
				if (cnAvatarThirdPersonMove2 != null && cnAvatarThirdPersonMove2.enCol != null && cnAvatarThirdPersonMove2.enCol.currentBus != null && iD == cnAvatarThirdPersonMove2.enCol.currentBus.iD)
				{
					GotoTime = Time.time;
					player.position += vector;
					cnAvatarThirdPersonMove2.enCol.busPosition = kTargetPosition;
				}
			}
		}
		fMoveSpeed = fSpeed;
		kTargetPosition = Target;
	}

	private void Start()
	{
	}

	private void ReceiveMove(cnEvent myevent)
	{
		sP_FE2CL_TRANSPORTATION_MOVE sP_FE2CL_TRANSPORTATION_MOVE2 = (sP_FE2CL_TRANSPORTATION_MOVE)myevent[1];
		Vector3 kVec = Vector3.zero;
		CoordUtil.ServerToClient(ref sP_FE2CL_TRANSPORTATION_MOVE2.iToX, ref sP_FE2CL_TRANSPORTATION_MOVE2.iToY, ref sP_FE2CL_TRANSPORTATION_MOVE2.iToZ, ref kVec);
		float fSpeed = CoordUtil.Distance_SToC(sP_FE2CL_TRANSPORTATION_MOVE2.iSpeed);
		Goto(kVec, fSpeed);
	}

	private void ReceiveGoto(cnEvent myevent)
	{
		transform.position = kTargetPosition;
		kTargetPosition = (Vector3)myevent[0];
		fMoveSpeed = (float)myevent[1];
	}

	private void ReceiveGetMovement(cnEvent myevent)
	{
		myevent[0] = kMovement;
	}

	public void ForceUpdate()
	{
		kMovement = kTargetPosition - transform.position;
		if (kMovement.magnitude >= 0.1f)
		{
			float magnitude = kMovement.magnitude;
			kMovement.Normalize();
			kMovement *= Mathf.Min(fMoveSpeed * Time.deltaTime, magnitude);
		}
		else
		{
			kMovement = Vector3.zero;
		}
		transform.position += kMovement;
	}

	public IEnumerator SetupBus(cnBusContainer container, MeshNameElement meshtable)
	{
		_ = 70;
		_003C_003Ec__CompilerGenerated13 obj = new _003C_003Ec__CompilerGenerated13(0, this);
		obj._003C14_003Acontainer_003E = container;
		obj._003C14_003Ameshtable_003E = meshtable;
		return obj;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class OniMoveScript : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated12 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated213
		{
			internal GameObject _003C214_003AGO_003E;
		}

		internal OniMoveScript _003C13_003A_003C_003ETHIS_003E;

		internal AssetBundleRequest _003C13_003Arequest_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated213 _003C13_003Ascope214_003E;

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

		public _003C_003Ec__CompilerGenerated12(int _0024PC, OniMoveScript parent)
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
					_003C13_003Arequest_003E = EffectController.PreloadEffect(_003C13_003A_003C_003ETHIS_003E.pTable.m_iParticleScript);
					if (_003C13_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_0059;
				case 1:
					{
						if (!((AsynchronousOperation)_003C13_003Arequest_003E).isDone)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_0059;
					}
					IL_0059:
					_ = 69;
					_003C13_003Ascope214_003E = new _003C_003Ec__CompilerGenerated213();
					_003C13_003Ascope214_003E._003C214_003AGO_003E = EffectController.InstantiateEffect(_003C13_003A_003C_003ETHIS_003E.pTable.m_iParticleScript, _003C13_003A_003C_003ETHIS_003E.transform.position, _003C13_003A_003C_003ETHIS_003E.transform.rotation);
					if (_003C13_003A_003C_003ETHIS_003E.gameObject == null)
					{
						_0024PC = -1;
						break;
					}
					if ((bool)_003C13_003Ascope214_003E._003C214_003AGO_003E)
					{
						(_003C13_003Ascope214_003E._003C214_003AGO_003E.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).SetParticleScale(_003C13_003A_003C_003ETHIS_003E.pTable.m_fBulletModelScale);
						(_003C13_003Ascope214_003E._003C214_003AGO_003E.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).TrailTimes = 1f;
						_003C13_003Ascope214_003E._003C214_003AGO_003E.transform.parent = _003C13_003A_003C_003ETHIS_003E.transform;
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

	public BulletElement pTable;

	public Transform pTargetObject;

	public Vector3 vTargetPos;

	public float fSpeed = 2f;

	public bool bReverse;

	private Vector3 vVelocity;

	private float m_fStartTime;

	private bool bDestroy;

	private float fMoveSpeed;

	public void InitVelocity()
	{
		vVelocity.x = UnityEngine.Random.Range(0f, 20f) - 10f;
		vVelocity.z = UnityEngine.Random.Range(0f, 20f) - 10f;
		if (!bReverse)
		{
			vVelocity.y = UnityEngine.Random.Range(0f, 5f) + 5f;
		}
		else
		{
			vVelocity.y = 0f;
		}
		fMoveSpeed = 1f;
		StartCoroutine(EffectLoad());
	}

	private IEnumerator EffectLoad()
	{
		_ = 68;
		_003C_003Ec__CompilerGenerated12 obj = new _003C_003Ec__CompilerGenerated12(0, this);
		return obj;
	}

	public Vector3 GetTargetPosition()
	{
		if (pTargetObject != null)
		{
			vTargetPos = pTargetObject.position;
			CharacterController characterController = pTargetObject.GetComponent(typeof(CharacterController)) as CharacterController;
			if (characterController != null)
			{
				vTargetPos += characterController.center;
			}
			else
			{
				NpcMoveController npcMoveController = pTargetObject.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
				if ((bool)npcMoveController)
				{
					vTargetPos.y += npcMoveController.fHeight * 0.5f;
				}
			}
		}
		return vTargetPos;
	}

	private void Start()
	{
		m_fStartTime = Time.time;
		bDestroy = false;
	}

	private void Update()
	{
		if (bDestroy)
		{
			if (Time.time - m_fStartTime > 0.5f)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
			return;
		}
		Vector3 vector = GetTargetPosition() - transform.position;
		if (!(vector.magnitude > Time.deltaTime * (fMoveSpeed + Time.deltaTime * 5f)) || vector.magnitude < 0.3f)
		{
			transform.position = GetTargetPosition();
			bDestroy = true;
			m_fStartTime = Time.time;
			Component componentInChildren = gameObject.GetComponentInChildren(typeof(ParticleEmitter));
			ParticleEmitter val = (ParticleEmitter)(object)((componentInChildren is ParticleEmitter) ? componentInChildren : null);
			if ((UnityEngine.Object)(object)val != null)
			{
				val.emit = false;
			}
			return;
		}
		if (!(vector.magnitude <= 50f) || Time.time - m_fStartTime > 5f)
		{
			bDestroy = true;
			m_fStartTime = Time.time;
			Component componentInChildren2 = gameObject.GetComponentInChildren(typeof(ParticleEmitter));
			ParticleEmitter val2 = (ParticleEmitter)(object)((componentInChildren2 is ParticleEmitter) ? componentInChildren2 : null);
			if ((UnityEngine.Object)(object)val2 != null)
			{
				val2.emit = false;
			}
			return;
		}
		if (bReverse)
		{
			vVelocity *= 1f - Time.deltaTime * 2f;
			vVelocity += vector * Time.deltaTime * fSpeed;
			Vector3 position = transform.position;
			position += vVelocity * Time.deltaTime;
			transform.position = position;
			return;
		}
		vector.y = 0f;
		fMoveSpeed += Time.deltaTime * 5f;
		vVelocity.x *= 1f - Time.deltaTime * 2f;
		vVelocity.z *= 1f - Time.deltaTime * 2f;
		vVelocity += vector * Time.deltaTime * fSpeed;
		vVelocity.y += -9.8f * Time.deltaTime;
		float y = vVelocity.y;
		Vector3 vector2 = vVelocity;
		vector2.y = 0f;
		vector2.Normalize();
		vector2 *= fMoveSpeed;
		vector2.y = y;
		Vector3 position2 = transform.position;
		position2 += vector2 * Time.deltaTime;
		if (position2.y < vTargetPos.y)
		{
			position2.y = vTargetPos.y;
			vVelocity.y *= -0.5f;
		}
		transform.position = position2;
	}
}

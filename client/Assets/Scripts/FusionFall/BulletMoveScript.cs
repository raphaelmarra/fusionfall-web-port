using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BulletMoveScript : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated9 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated195
		{
			internal GameObject _003C196_003Aclone_003E;
		}

		internal int _003C10_003Aid_003E;

		internal AssetBundleRequest _003C10_003Arequest_003E;

		internal Vector3 _003C10_003AvPos_003E;

		internal Quaternion _003C10_003AqR_003E;

		internal int _003C10_003Apriority_003E;

		internal float _003C10_003AfScale_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated195 _003C10_003Ascope196_003E;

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

		public _003C_003Ec__CompilerGenerated9(int _0024PC)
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
					_003C10_003Arequest_003E = EffectController.PreloadEffect(_003C10_003Aid_003E);
					if (_003C10_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_004f;
				case 1:
					{
						if (!((AsynchronousOperation)_003C10_003Arequest_003E).isDone)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_004f;
					}
					IL_004f:
					_ = 49;
					_003C10_003Ascope196_003E = new _003C_003Ec__CompilerGenerated195();
					_003C10_003Ascope196_003E._003C196_003Aclone_003E = EffectController.InstantiateEffect(_003C10_003Aid_003E, _003C10_003AvPos_003E, _003C10_003AqR_003E, _003C10_003Apriority_003E);
					if ((bool)_003C10_003Ascope196_003E._003C196_003Aclone_003E)
					{
						(_003C10_003Ascope196_003E._003C196_003Aclone_003E.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).SetParticleScale(_003C10_003AfScale_003E);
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
	private class _003C_003Ec__CompilerGenerated10 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated196
		{
			internal GameObject _003C197_003Aclone_003E;
		}

		internal int _003C11_003Aid_003E;

		internal AssetBundleRequest _003C11_003Arequest_003E;

		internal Transform _003C11_003ApRoot_003E;

		internal int _003C11_003Apriority_003E;

		internal float _003C11_003AfScale_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated196 _003C11_003Ascope197_003E;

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

		public _003C_003Ec__CompilerGenerated10(int _0024PC)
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
					_003C11_003Arequest_003E = EffectController.PreloadEffect(_003C11_003Aid_003E);
					if (_003C11_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_004f;
				case 1:
					{
						if (!((AsynchronousOperation)_003C11_003Arequest_003E).isDone)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_004f;
					}
					IL_004f:
					_ = 50;
					_003C11_003Ascope197_003E = new _003C_003Ec__CompilerGenerated196();
					_003C11_003Ascope197_003E._003C197_003Aclone_003E = EffectController.InstantiateEffect(_003C11_003Aid_003E, _003C11_003ApRoot_003E.position, _003C11_003ApRoot_003E.rotation, _003C11_003Apriority_003E);
					if ((bool)_003C11_003Ascope197_003E._003C197_003Aclone_003E)
					{
						(_003C11_003Ascope197_003E._003C197_003Aclone_003E.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).SetParticleScale(_003C11_003AfScale_003E);
						_003C11_003Ascope197_003E._003C197_003Aclone_003E.transform.parent = _003C11_003ApRoot_003E;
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

	public Transform pSrcObject;

	public Transform pTargetObject;

	public Vector3 vTargetPos;

	public int m_iSrcStyle;

	public int m_iTargetStyle;

	public int m_iPriority;

	private GameObject pParticle;

	private GameObject pFire;

	public int m_iDamageType;

	public int m_iDamageValue;

	private Transform pTarget;

	private float m_fStartTime;

	private Bullet_Status Status;

	private void Start()
	{
		m_fStartTime = Time.time;
		Status = Bullet_Status.Hide;
	}

	public Vector3 GetTargetPosition()
	{
		if (pTarget != null)
		{
			vTargetPos = pTarget.position;
		}
		else if (pTargetObject != null)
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

	public float GetSuccScale()
	{
		return pTable.m_fSuccModelScale * 1.3f;
	}

	public void PreLoadParticle()
	{
		EffectController.PreloadEffect(pTable.m_iParticleScript);
		EffectController.PreloadEffect(pTable.m_iSuccScript);
	}

	private IEnumerator EffectLoad(int id, Vector3 vPos, Quaternion qR, float fScale, int priority)
	{
		_ = 47;
		_003C_003Ec__CompilerGenerated9 obj = new _003C_003Ec__CompilerGenerated9(0);
		obj._003C10_003Apriority_003E = priority;
		obj._003C10_003AqR_003E = qR;
		obj._003C10_003Aid_003E = id;
		obj._003C10_003AfScale_003E = fScale;
		obj._003C10_003AvPos_003E = vPos;
		return obj;
	}

	private IEnumerator EffectLoad(int id, Transform pRoot, float fScale, int priority)
	{
		_ = 48;
		_003C_003Ec__CompilerGenerated10 obj = new _003C_003Ec__CompilerGenerated10(0);
		obj._003C11_003Aid_003E = id;
		obj._003C11_003Apriority_003E = priority;
		obj._003C11_003ApRoot_003E = pRoot;
		obj._003C11_003AfScale_003E = fScale;
		return obj;
	}

	public void Crash(cnEvent myEvent)
	{
		if ((bool)pParticle)
		{
			UnityEngine.Object.Destroy(pParticle);
		}
		if ((bool)pFire)
		{
			UnityEngine.Object.Destroy(pFire);
		}
		if (pTargetObject == null && m_iDamageType != 2)
		{
			return;
		}
		Vector3 targetPosition = GetTargetPosition();
		if (pTable.m_fSuccModelScale > 0f)
		{
			float num = GetSuccScale();
			switch (m_iSrcStyle)
			{
			case 0:
				if (m_iTargetStyle == 0)
				{
					num *= 1f;
				}
				else if (m_iTargetStyle == 1)
				{
					num *= 1.2f;
				}
				else if (m_iTargetStyle == 2)
				{
					num *= 0.7f;
				}
				break;
			case 1:
				if (m_iTargetStyle == 0)
				{
					num *= 0.7f;
				}
				else if (m_iTargetStyle == 1)
				{
					num *= 1f;
				}
				else if (m_iTargetStyle == 2)
				{
					num *= 1.2f;
				}
				break;
			case 2:
				if (m_iTargetStyle == 0)
				{
					num *= 1.2f;
				}
				else if (m_iTargetStyle == 1)
				{
					num *= 0.7f;
				}
				else if (m_iTargetStyle == 2)
				{
					num *= 1f;
				}
				break;
			}
			bool flag = true;
			if ((bool)pTargetObject)
			{
				NpcMoveController npcMoveController = pTargetObject.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
				if ((bool)npcMoveController && npcMoveController.bCorruptionReady)
				{
					flag = false;
					num *= 0.3f;
				}
			}
			if (flag)
			{
				StartCoroutine(EffectLoad(pTable.m_iSuccScript, targetPosition, transform.rotation, num, m_iPriority));
			}
		}
		if (pTargetObject != null && m_iDamageType != 2)
		{
			cnEvent cnEvent2 = new cnEvent();
			cnEvent2[0] = m_iDamageType;
			cnEvent2[1] = m_iDamageValue;
			cnEvent2[2] = pSrcObject;
			NpcMoveController npcMoveController2 = pTargetObject.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if ((bool)npcMoveController2)
			{
				npcMoveController2.Damage(cnEvent2);
			}
			else
			{
				cnAvatarStatus cnAvatarStatus2 = pTargetObject.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
				if ((bool)cnAvatarStatus2)
				{
					cnAvatarStatus2.Damage(cnEvent2);
				}
				cnOwnAvatarStatus cnOwnAvatarStatus2 = pTargetObject.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
				if ((bool)cnOwnAvatarStatus2)
				{
					cnOwnAvatarStatus2.Damage(cnEvent2);
				}
			}
			DamageMotion damageMotion = pTargetObject.GetComponent(typeof(DamageMotion)) as DamageMotion;
			if ((bool)damageMotion)
			{
				damageMotion.Damage(cnEvent2);
			}
		}
		if (pTable.m_strSuccSound.Length > 0 && pTable.m_strSuccSound.IndexOf("...") == -1 && pTable.m_strSuccSound.IndexOf("\"") == -1)
		{
			SoundUtil.PlaySoundAtPoint("sound/" + pTable.m_strSuccSound + ".wav", transform.position, "SFXSound", loop: false, cnOption.soundOption.GetSFXVolume());
		}
	}

	private void Update()
	{
		switch (Status)
		{
		case Bullet_Status.Hide:
			if (Time.time - m_fStartTime > pTable.m_fHideTime)
			{
				m_fStartTime = Time.time;
				Status = Bullet_Status.Start;
			}
			break;
		case Bullet_Status.Move:
		{
			if (Time.time - m_fStartTime >= pTable.m_fMaxTimer)
			{
				cnEvent cnEvent2 = new cnEvent();
				cnEvent2[0] = pTargetObject;
				Crash(cnEvent2);
				BulletRPSData bulletRPSData = GetComponent(typeof(BulletRPSData)) as BulletRPSData;
				if ((bool)bulletRPSData)
				{
					bulletRPSData.Crash(cnEvent2);
				}
				BulletDamageData bulletDamageData = GetComponent(typeof(BulletDamageData)) as BulletDamageData;
				if ((bool)bulletDamageData)
				{
					bulletDamageData.Crash(cnEvent2);
				}
				BulletContainer.Remove(gameObject);
				UnityEngine.Object.Destroy(gameObject);
				break;
			}
			float num = Time.time - m_fStartTime;
			float num2 = Time.deltaTime / (pTable.m_fMaxTimer - num);
			if (num2 > 1f)
			{
				num2 = 1f;
			}
			Vector3 targetPosition = GetTargetPosition();
			Vector3 vector2 = targetPosition - base.transform.position;
			if (!(vector2.magnitude <= 0.001f))
			{
				vector2.Normalize();
				if (vector2 != Vector3.zero)
				{
					base.transform.rotation = Quaternion.LookRotation(vector2, Vector3.up);
				}
				Vector3 vector3 = targetPosition - base.transform.position;
				base.transform.position += vector3 * num2;
			}
			break;
		}
		case Bullet_Status.Start:
		{
			Status = Bullet_Status.Move;
			Vector3 position = base.transform.position;
			if ((bool)pSrcObject)
			{
				Transform transform = AvatarUtil.FindObjectByName(pSrcObject, pTable.m_strFireLink);
				if (transform == null)
				{
					position = pSrcObject.position;
					CharacterController characterController = pSrcObject.GetComponent(typeof(CharacterController)) as CharacterController;
					if (characterController != null)
					{
						position += characterController.center;
					}
					else
					{
						NpcMoveController npcMoveController = pSrcObject.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
						if ((bool)npcMoveController)
						{
							position.y += npcMoveController.fHeight * 0.5f;
						}
					}
				}
				else
				{
					position = transform.position;
				}
			}
			base.transform.position = position;
			if (pTargetObject != null)
			{
				pTarget = AvatarUtil.FindObjectByName(pTargetObject.transform, pTable.m_strSuccLink);
			}
			Vector3 vector = GetTargetPosition() - position;
			vector.Normalize();
			if (vector != Vector3.zero)
			{
				base.transform.rotation = Quaternion.LookRotation(vector, Vector3.up);
			}
			StartCoroutine(EffectLoad(pTable.m_iParticleScript, base.transform, pTable.m_fBulletModelScale, m_iPriority));
			if (pTable.m_iFireScript >= 0)
			{
				Transform transform2 = AvatarUtil.FindObjectByName(pSrcObject, pTable.m_strFireLink);
				if (transform2 == null)
				{
					StartCoroutine(EffectLoad(pTable.m_iFireScript, base.transform.position, base.transform.rotation, pTable.m_fFireModelScale, m_iPriority));
				}
				else
				{
					StartCoroutine(EffectLoad(pTable.m_iFireScript, transform2.position, transform2.rotation, pTable.m_fFireModelScale, m_iPriority));
				}
			}
			break;
		}
		case Bullet_Status.End:
			break;
		}
	}
}

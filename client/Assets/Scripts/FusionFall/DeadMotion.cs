using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DeadMotion : MonoBehaviour
{
	public enum Bullet
	{
		Candy = 76,
		Blob = 77,
		DeathEffect = 372
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated91 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated437
		{
			internal GameObject _003C331_003AGO_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated438
		{
			internal CharacterController _003C332_003Acontroller_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated439
		{
			internal NpcMoveController _003C333_003Anc_003E;
		}

		internal int _003C92_003AiNum_003E;

		internal AssetBundleRequest _003C92_003Arequest_003E;

		internal Transform _003C92_003Atr_003E;

		internal DeadMotion _003C92_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated437 _003C92_003Ascope331_003E;

		internal _003C_003Ec__CompilerGenerated439 _003C92_003Ascope333_003E;

		internal _003C_003Ec__CompilerGenerated438 _003C92_003Ascope332_003E;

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

		public _003C_003Ec__CompilerGenerated91(int _0024PC, DeadMotion parent)
		{
			this._0024PC = _0024PC;
			_003C92_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C92_003Arequest_003E = EffectController.PreloadEffect(_003C92_003AiNum_003E);
					if (_003C92_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_004f;
				case 1:
					{
						if (!((AsynchronousOperation)_003C92_003Arequest_003E).isDone)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_004f;
					}
					IL_004f:
					_ = 265;
					_003C92_003Ascope331_003E = new _003C_003Ec__CompilerGenerated437();
					_003C92_003Ascope331_003E._003C331_003AGO_003E = EffectController.InstantiateEffect(_003C92_003AiNum_003E, _003C92_003Atr_003E.position, _003C92_003Atr_003E.rotation);
					_ = 266;
					_003C92_003Ascope332_003E = new _003C_003Ec__CompilerGenerated438();
					_003C92_003Ascope332_003E._003C332_003Acontroller_003E = _003C92_003A_003C_003ETHIS_003E.GetComponent(typeof(CharacterController)) as CharacterController;
					if ((bool)_003C92_003Ascope332_003E._003C332_003Acontroller_003E && (bool)_003C92_003Ascope331_003E._003C331_003AGO_003E)
					{
						(_003C92_003Ascope331_003E._003C331_003AGO_003E.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).SetParticleScale(_003C92_003Ascope332_003E._003C332_003Acontroller_003E.radius * 2f);
					}
					else
					{
						_ = 267;
						_003C92_003Ascope333_003E = new _003C_003Ec__CompilerGenerated439();
						_003C92_003Ascope333_003E._003C333_003Anc_003E = _003C92_003A_003C_003ETHIS_003E.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
						if ((bool)_003C92_003Ascope333_003E._003C333_003Anc_003E && (bool)_003C92_003Ascope331_003E._003C331_003AGO_003E)
						{
							(_003C92_003Ascope331_003E._003C331_003AGO_003E.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).SetParticleScale(_003C92_003Ascope333_003E._003C333_003Anc_003E.fRadius * 2f);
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

	private Transform pModel;

	private float fDeadTimer;

	private bool bDeadFlag;

	private bool bGenFlag;

	private Transform pFrom;

	public void SetModel(Transform tr)
	{
		pModel = tr;
	}

	public void Dead(Transform from)
	{
		if (!bDeadFlag && (bool)pModel)
		{
			fDeadTimer = 0f - ((Component)pModel).GetComponent<Animation>()["death"].length + 1f;
			bDeadFlag = true;
			if (from != null && from.CompareTag("Player"))
			{
				pFrom = from;
				bGenFlag = true;
			}
		}
	}

	private void Start()
	{
		fDeadTimer = 0f;
		bDeadFlag = false;
	}

	private IEnumerator LoadEffect(int iNum, Transform tr)
	{
		_ = 264;
		_003C_003Ec__CompilerGenerated91 obj = new _003C_003Ec__CompilerGenerated91(0, this);
		obj._003C92_003AiNum_003E = iNum;
		obj._003C92_003Atr_003E = tr;
		return obj;
	}

	private void Update()
	{
		if (!bDeadFlag)
		{
			return;
		}
		fDeadTimer += Time.deltaTime;
		if (!(fDeadTimer > 0f) || !(fDeadTimer < 10f))
		{
			return;
		}
		if (bGenFlag)
		{
			StartCoroutine(LoadEffect(372, transform));
			GameObject manager = GlobalManager.GetManager(8);
			if (manager == null)
			{
				return;
			}
			BulletContainer bulletContainer = manager.GetComponent(typeof(BulletContainer)) as BulletContainer;
			if (bulletContainer == null)
			{
				return;
			}
			BulletGenData bulletGenData = new BulletGenData();
			bulletGenData.iBulletType = 76;
			bulletGenData.pSrcObject = transform;
			bulletGenData.pDstObject = pFrom;
			bulletGenData.m_iPriority = 0;
			bulletGenData.m_bOniFlag = true;
			bulletContainer.AddBullet(bulletGenData);
			bulletGenData = new BulletGenData();
			bulletGenData.iBulletType = 77;
			bulletGenData.pSrcObject = transform;
			bulletGenData.pDstObject = pFrom;
			bulletGenData.m_iPriority = 0;
			bulletGenData.m_bOniFlag = true;
			bulletContainer.AddBullet(bulletGenData);
			bGenFlag = false;
		}
		Vector3 position = pModel.position;
		position.y -= Time.deltaTime;
		pModel.position = position;
	}
}

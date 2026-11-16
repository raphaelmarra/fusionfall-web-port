using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class EpPlatformTrigger : EpTrigger
{
	public enum MoveType
	{
		Line,
		xCurve,
		zCurve,
		yCurve,
		xRotate,
		zRotate,
		xRotate_Move,
		zRotate_Move,
		Line_Path,
		xRotate_Path,
		zRotate_Path
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated21 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated126
		{
			internal EpSynchronizer _003C127_003Async_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated127
		{
			internal UnityEngine.Object[] _003C128_003Aobjects_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated128
		{
			internal UnityEngine.Object[] _003C129_003A_0024s_35_003E;

			internal int _003C129_003A_0024s_36_003E;

			internal int _003C129_003A_0024s_37_003E;

			internal EpTrigger _003C129_003Ao_003E;
		}

		internal EpPlatformTrigger _003C22_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated128 _003C22_003Ascope129_003E;

		internal _003C_003Ec__CompilerGenerated127 _003C22_003Ascope128_003E;

		internal _003C_003Ec__CompilerGenerated126 _003C22_003Ascope127_003E;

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

		public _003C_003Ec__CompilerGenerated21(int _0024PC, EpPlatformTrigger parent)
		{
			this._0024PC = _0024PC;
			_003C22_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					if ((bool)_003C22_003A_003C_003ETHIS_003E.transform.parent)
					{
						_ = 110;
						_003C22_003Ascope127_003E = new _003C_003Ec__CompilerGenerated126();
						_003C22_003Ascope127_003E._003C127_003Async_003E = _003C22_003A_003C_003ETHIS_003E.transform.parent.GetComponent(typeof(EpSynchronizer)) as EpSynchronizer;
						if (!_003C22_003Ascope127_003E._003C127_003Async_003E.CheckEpTrigger(_003C22_003A_003C_003ETHIS_003E))
						{
							_003C22_003Ascope127_003E._003C127_003Async_003E.AddEpTrigger(_003C22_003A_003C_003ETHIS_003E);
						}
					}
					if (_003C22_003A_003C_003ETHIS_003E.targetElementId != 0)
					{
						_ = 111;
						_003C22_003Ascope128_003E = new _003C_003Ec__CompilerGenerated127();
						_003C22_003Ascope128_003E._003C128_003Aobjects_003E = UnityEngine.Object.FindObjectsOfType(typeof(EpTrigger));
						_ = 112;
						_003C22_003Ascope129_003E = new _003C_003Ec__CompilerGenerated128();
						_003C22_003Ascope129_003E._003C129_003A_0024s_35_003E = _003C22_003Ascope128_003E._003C128_003Aobjects_003E;
						_003C22_003Ascope129_003E._003C129_003A_0024s_37_003E = _003C22_003Ascope129_003E._003C129_003A_0024s_35_003E.Length;
						_003C22_003Ascope129_003E._003C129_003A_0024s_36_003E = 0;
						while (_003C22_003Ascope129_003E._003C129_003A_0024s_36_003E < _003C22_003Ascope129_003E._003C129_003A_0024s_37_003E)
						{
							_003C22_003Ascope129_003E._003C129_003Ao_003E = (EpTrigger)_003C22_003Ascope129_003E._003C129_003A_0024s_35_003E[_003C22_003Ascope129_003E._003C129_003A_0024s_36_003E];
							if (_003C22_003Ascope129_003E._003C129_003Ao_003E.objectId == _003C22_003A_003C_003ETHIS_003E.targetElementId)
							{
								_003C22_003A_003C_003ETHIS_003E.targetElementTrigger = _003C22_003Ascope129_003E._003C129_003Ao_003E;
								break;
							}
							_003C22_003Ascope129_003E._003C129_003A_0024s_36_003E++;
						}
					}
					goto case 1;
				case 1:
					if (Player == null)
					{
						_0024current = new WaitForSeconds(1f);
						_0024PC = 1;
						break;
					}
					_003C22_003A_003C_003ETHIS_003E.playerTransform = Player;
					goto case 2;
				case 2:
					if (_003C22_003A_003C_003ETHIS_003E == null)
					{
						_0024PC = -1;
						goto default;
					}
					if (_003C22_003A_003C_003ETHIS_003E.playerTransform != null)
					{
						_003C22_003A_003C_003ETHIS_003E.updateTransformPosition = Vector3.Distance(_003C22_003A_003C_003ETHIS_003E.transform.position, _003C22_003A_003C_003ETHIS_003E.playerTransform.position) < Mathf.Min(cnOption.graphicOption.GetDefaultObjectCull(), updateTransformDistance) + _003C22_003A_003C_003ETHIS_003E.moveLength;
					}
					else
					{
						_003C22_003A_003C_003ETHIS_003E.playerTransform = Player;
					}
					_0024current = new WaitForSeconds(2f);
					_0024PC = 2;
					break;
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
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	private static int updateTransformDistance = 80;

	public Vector3 from;

	private Vector3 worldFrom;

	public Vector3 to;

	private Vector3 worldTo;

	public float velocity;

	public float spinvelocity;

	public MoveType moveType;

	private Vector3 initialPosition;

	private Quaternion initialRotation;

	private Vector3 center;

	public EpTrigger targetElementTrigger;

	public int targetElementId;

	public int waypointCount;

	public Waypoint head;

	public Waypoint tail;

	private float moveLength;

	private Transform playerTransform;

	private static Transform Player;

	private bool bInitPosition;

	public static void SetPlayer(Transform tr)
	{
		Player = tr;
	}

	private void Awake()
	{
	}

	private void Start()
	{
		updateTransformPosition = true;
		bInitPosition = true;
		initialPosition = transform.position;
		initialRotation = transform.rotation;
		center = (to - from) * 0.5f;
		moveLength = Vector3.Distance(to, from);
		Vector3 vector = to - from;
		worldTo = initialRotation * vector;
		if (moveLength < 0.01f && moveType == MoveType.Line)
		{
			activated = false;
		}
		else
		{
			StartCoroutine("LocatePlayerCharacter");
		}
	}

	private IEnumerator LocatePlayerCharacter()
	{
		_ = 109;
		_003C_003Ec__CompilerGenerated21 obj = new _003C_003Ec__CompilerGenerated21(0, this);
		return obj;
	}

	private void Update()
	{
		if (activated)
		{
			if (moveType == MoveType.Line_Path || moveType == MoveType.xRotate_Path || moveType == MoveType.zRotate_Path)
			{
				MovePath(Time.deltaTime);
			}
			else if (firstStep)
			{
				MoveToTo(Time.deltaTime);
			}
			else
			{
				MoveToFrom(Time.deltaTime);
			}
			if ((bool)targetElementTrigger)
			{
				targetElementTrigger.transform.position = transform.position;
				targetElementTrigger.transform.rotation = transform.rotation;
			}
		}
	}

	private Waypoint GetWayPoint(int idx)
	{
		Waypoint next = head;
		for (int i = 0; i < idx; i++)
		{
			next = next.next;
		}
		return next;
	}

	private Vector3 GetLerpPosition(float fTime)
	{
		float num = 1f / (float)waypointCount;
		int num2 = (int)(fTime / num);
		float num3 = (fTime - num * (float)num2) / num;
		Waypoint wayPoint = GetWayPoint(num2);
		Vector3 vector = wayPoint.point;
		if ((bool)wayPoint.next)
		{
			vector = vector * (1f - num3) + wayPoint.next.point * num3;
		}
		return vector;
	}

	public void MovePath(float fTime)
	{
		if (!bInitPosition)
		{
			return;
		}
		timer += fTime * velocity;
		if (timer > 1f)
		{
			timer--;
		}
		if (updateTransformPosition)
		{
			if (moveType == MoveType.xRotate_Path)
			{
				float num = timer * 2f;
				float x = num * (float)Math.PI * 57.29578f * spinvelocity;
				transform.rotation = initialRotation * Quaternion.Euler(x, 0f, 0f);
			}
			else if (moveType == MoveType.zRotate_Path)
			{
				float num2 = timer * 2f;
				float z = num2 * (float)Math.PI * 57.29578f * spinvelocity;
				transform.rotation = initialRotation * Quaternion.Euler(0f, 0f, z);
			}
			Vector3 lerpPosition = GetLerpPosition(timer);
			worldTo = initialRotation * (lerpPosition * transform.localScale.x);
			Vector3 position = initialPosition + worldTo;
			((Component)this).GetComponent<Rigidbody>().MovePosition(position);
		}
	}

	public void MoveToTo(float fTime)
	{
		if (!bInitPosition)
		{
			return;
		}
		timer += fTime * velocity;
		if (timer >= 1f)
		{
			timer = 2f - timer;
			firstStep = false;
			MoveToFrom(0f);
		}
		else
		{
			if (!updateTransformPosition)
			{
				return;
			}
			Vector3 vector = transform.position;
			if (moveType == MoveType.xCurve)
			{
				vector.x = 0f;
				vector.y = Mathf.Sin(timer * (float)Math.PI + (float)Math.PI / 2f);
				vector.z = Mathf.Cos(timer * (float)Math.PI + (float)Math.PI / 2f);
				float num = moveLength * 0.5f;
				vector *= num;
				vector += center;
				vector = initialRotation * (vector * transform.localScale.x) + initialPosition;
			}
			else if (moveType == MoveType.yCurve)
			{
				vector.y = 0f;
				vector.x = Mathf.Sin(timer * (float)Math.PI + (float)Math.PI / 2f);
				vector.z = Mathf.Cos(timer * (float)Math.PI + (float)Math.PI / 2f);
				float num2 = moveLength * 0.5f;
				vector *= num2;
				vector += center;
				vector = initialRotation * (vector * transform.localScale.x) + initialPosition;
			}
			else if (moveType == MoveType.zCurve)
			{
				vector.z = 0f;
				vector.x = Mathf.Sin(timer * (float)Math.PI + (float)Math.PI / 2f);
				vector.y = Mathf.Cos(timer * (float)Math.PI + (float)Math.PI / 2f);
				float num3 = moveLength * 0.5f;
				vector *= num3;
				vector += center;
				vector = initialRotation * (vector * transform.localScale.x) + initialPosition;
			}
			else if (moveType == MoveType.xRotate || moveType == MoveType.xRotate_Move)
			{
				float num4 = Mathf.Max(0f, Mathf.Min(1f, timer - Mathf.Sin(timer * 2f * (float)Math.PI) * 0.15f));
				float x = num4 * (float)Math.PI * 57.29578f * spinvelocity;
				transform.rotation = initialRotation * Quaternion.Euler(x, 0f, 0f);
				if (moveType == MoveType.xRotate_Move)
				{
					vector = new Vector3(initialPosition.x + worldTo.x * num4, initialPosition.y + worldTo.y * num4, initialPosition.z + worldTo.z * num4);
				}
			}
			else if (moveType == MoveType.zRotate || moveType == MoveType.zRotate_Move)
			{
				float num5 = Mathf.Max(0f, Mathf.Min(1f, timer - Mathf.Sin(timer * 2f * (float)Math.PI) * 0.15f));
				float z = num5 * (float)Math.PI * 57.29578f * spinvelocity;
				transform.rotation = initialRotation * Quaternion.Euler(0f, 0f, z);
				if (moveType == MoveType.zRotate_Move)
				{
					vector = new Vector3(initialPosition.x + worldTo.x * num5, initialPosition.y + worldTo.y * num5, initialPosition.z + worldTo.z * num5);
				}
			}
			else
			{
				float num6 = Mathf.Max(0f, Mathf.Min(1f, timer - Mathf.Sin(timer * 2f * (float)Math.PI) * 0.15f));
				vector = new Vector3(initialPosition.x + worldTo.x * num6, initialPosition.y + worldTo.y * num6, initialPosition.z + worldTo.z * num6);
			}
			((Component)this).GetComponent<Rigidbody>().MovePosition(vector);
		}
	}

	public void MoveToFrom(float fTime)
	{
		if (!bInitPosition)
		{
			return;
		}
		timer -= fTime * velocity;
		if (timer <= 0f)
		{
			timer = 0f - timer;
			firstStep = true;
			MoveToTo(0f);
		}
		else
		{
			if (!updateTransformPosition)
			{
				return;
			}
			Vector3 vector = transform.position;
			if (moveType == MoveType.xCurve)
			{
				vector.x = 0f;
				vector.y = Mathf.Sin((float)Math.PI * 2f - timer * (float)Math.PI + (float)Math.PI / 2f);
				vector.z = Mathf.Cos((float)Math.PI * 2f - timer * (float)Math.PI + (float)Math.PI / 2f);
				float num = moveLength * 0.5f;
				vector *= num;
				vector += center;
				vector = initialRotation * (vector * transform.localScale.x) + initialPosition;
			}
			else if (moveType == MoveType.yCurve)
			{
				vector.y = 0f;
				vector.x = Mathf.Sin((float)Math.PI * 2f - timer * (float)Math.PI + (float)Math.PI / 2f);
				vector.z = Mathf.Cos((float)Math.PI * 2f - timer * (float)Math.PI + (float)Math.PI / 2f);
				float num2 = moveLength * 0.5f;
				vector *= num2;
				vector += center;
				vector = initialRotation * (vector * transform.localScale.x) + initialPosition;
			}
			else if (moveType == MoveType.zCurve)
			{
				vector.z = 0f;
				vector.x = Mathf.Sin((float)Math.PI * 2f - timer * (float)Math.PI + (float)Math.PI / 2f);
				vector.y = Mathf.Cos((float)Math.PI * 2f - timer * (float)Math.PI + (float)Math.PI / 2f);
				float num3 = moveLength * 0.5f;
				vector *= num3;
				vector += center;
				vector = initialRotation * (vector * transform.localScale.x) + initialPosition;
			}
			else if (moveType == MoveType.xRotate || moveType == MoveType.xRotate_Move)
			{
				float num4 = Mathf.Max(0f, Mathf.Min(1f, timer - Mathf.Sin(timer * 2f * (float)Math.PI) * 0.15f));
				float x = (0f - num4) * (float)Math.PI * 57.29578f * spinvelocity;
				transform.rotation = initialRotation * Quaternion.Euler(x, 0f, 0f);
				if (moveType == MoveType.xRotate_Move)
				{
					vector = new Vector3(initialPosition.x + worldTo.x * num4, initialPosition.y + worldTo.y * num4, initialPosition.z + worldTo.z * num4);
				}
			}
			else if (moveType == MoveType.zRotate || moveType == MoveType.zRotate_Move)
			{
				float num5 = Mathf.Max(0f, Mathf.Min(1f, timer - Mathf.Sin(timer * 2f * (float)Math.PI) * 0.15f));
				float z = (0f - num5) * (float)Math.PI * 57.29578f * spinvelocity;
				transform.rotation = initialRotation * Quaternion.Euler(0f, 0f, z);
				if (moveType == MoveType.zRotate_Move)
				{
					vector = new Vector3(initialPosition.x + worldTo.x * num5, initialPosition.y + worldTo.y * num5, initialPosition.z + worldTo.z * num5);
				}
			}
			else
			{
				float num6 = Mathf.Max(0f, Mathf.Min(1f, timer - Mathf.Sin(timer * 2f * (float)Math.PI) * 0.15f));
				vector = new Vector3(initialPosition.x + worldTo.x * num6, initialPosition.y + worldTo.y * num6, initialPosition.z + worldTo.z * num6);
			}
			((Component)this).GetComponent<Rigidbody>().MovePosition(vector);
		}
	}
}

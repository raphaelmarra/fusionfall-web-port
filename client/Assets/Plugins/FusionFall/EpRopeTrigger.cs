using UnityEngine;

public class EpRopeTrigger : EpTrigger
{
	public enum eMove
	{
		eLeft,
		eRight,
		eUpDown
	}

	public float speed;

	public int waypointCount;

	public int moveType;

	public Waypoint head;

	public Waypoint tail;

	public float GetTotalLength()
	{
		Waypoint next = head;
		float num = 0f;
		while (next != null)
		{
			if (next.next != null)
			{
				num += (next.transform.position - next.next.transform.position).magnitude;
			}
			next = next.next;
		}
		return num;
	}

	public bool GetLengthPosition(float fCurPos, float fMaxLength, ref Vector3 vRet, ref Vector3 vAngle)
	{
		Waypoint next = head;
		float num = 0f;
		while (next != null)
		{
			vRet = next.transform.position;
			if (next.next != null)
			{
				num = (next.transform.position - next.next.transform.position).magnitude;
				if (fCurPos - num <= 0f)
				{
					vAngle = (next.next.transform.position - next.transform.position).normalized;
					vRet = vAngle * fCurPos + next.transform.position;
					return true;
				}
				fCurPos -= num;
			}
			next = next.next;
		}
		return false;
	}

	public bool GetNearPosition(Vector3 vPos, ref Vector3 vDirect, ref Vector3 vOutPos, ref float fLength)
	{
		Waypoint next = head;
		float num = float.MaxValue;
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = Vector3.zero;
		bool flag = false;
		fLength = 0f;
		Vector3 lhs;
		Vector3 vector3;
		float num2;
		float num3;
		while (next != null)
		{
			float magnitude = (next.transform.position - vPos).magnitude;
			if (num > magnitude && next.next != null)
			{
				Vector3 position = next.transform.position;
				Vector3 position2 = next.next.transform.position;
				lhs = vPos - position;
				vector3 = position2 - position;
				num2 = Vector3.Dot(lhs, vector3);
				num3 = Vector3.Dot(vector3, vector3);
				if (num2 >= 0f && num2 <= num3)
				{
					num = magnitude;
					vector = position;
					vector2 = position2;
					flag = true;
					break;
				}
				fLength += vector3.magnitude;
			}
			next = next.next;
		}
		if (!flag)
		{
			return false;
		}
		vDirect = (vector2 - vector).normalized;
		lhs = vPos - vector;
		vector3 = vector2 - vector;
		num2 = Vector3.Dot(lhs, vector3);
		num3 = Vector3.Dot(vector3, vector3);
		if (num2 <= 0f)
		{
			num3 = (vPos - vector).magnitude;
			if (num3 < 1f)
			{
				vOutPos = vector;
				Logger.Log("@@@@ Prev Rope Crush point Check!" + vOutPos);
				return true;
			}
		}
		else
		{
			if (num2 < num3)
			{
				vOutPos = Mathf.Abs(Vector3.Dot(lhs, vDirect)) * vDirect + vector;
				fLength += (vOutPos - vector).magnitude;
				return true;
			}
			if (num2 >= num3)
			{
				num3 = (vPos - vector2).magnitude;
				if (num3 < 1f)
				{
					vOutPos = vector2;
					fLength += (vOutPos - vector).magnitude;
					Logger.Log("@@@@Next Rope Crush point Check!" + vOutPos);
					return true;
				}
			}
		}
		return false;
	}
}

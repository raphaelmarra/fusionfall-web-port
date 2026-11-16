using System;
using UnityEngine;

[Serializable]
public class Waypoint : MonoBehaviour
{
	public Vector3 point;

	public Waypoint prev;

	public Waypoint next;

	public void SetPosition(Vector3 kPt)
	{
		transform.localPosition = kPt;
		point = kPt;
	}
}

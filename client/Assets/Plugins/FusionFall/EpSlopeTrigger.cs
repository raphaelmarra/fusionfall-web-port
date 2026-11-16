using UnityEngine;

public class EpSlopeTrigger : EpTrigger
{
	public float speed;

	public int waypointCount;

	public Waypoint head;

	public Waypoint tail;

	private void OnTriggerEnter(Collider hit)
	{
		if (hit.gameObject.tag == "Player")
		{
			UseTriggerEnter(hit);
		}
	}
}

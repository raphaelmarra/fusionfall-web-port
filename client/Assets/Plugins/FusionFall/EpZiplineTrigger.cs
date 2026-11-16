using UnityEngine;

public class EpZiplineTrigger : EpTrigger
{
	public Vector3 from;

	public Vector3 to;

	public float velocity;

	private void OnTriggerEnter(Collider hit)
	{
		if (hit.gameObject.tag == "Player")
		{
			UseTriggerEnter(hit);
		}
	}

	private void OnTriggerExit(Collider hit)
	{
		if (hit.gameObject.tag == "Player")
		{
			UseTriggerExit(hit);
		}
	}
}

using UnityEngine;

public class EpLauncherTrigger : EpTrigger
{
	public float minPower;

	public float maxPower;

	public Vector3 initRotate;

	public Vector3 maxRotate;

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

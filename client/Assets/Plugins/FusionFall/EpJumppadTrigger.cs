using UnityEngine;

public class EpJumppadTrigger : EpTrigger
{
	public float addPower;

	private void OnTriggerEnter(Collider hit)
	{
		CrashUse(hit.gameObject);
	}
}

using UnityEngine;

public class EpRingTrigger : EpTrigger
{
	public enum FCEType
	{
		Cristal,
		Energy,
		Fluid,
		None
	}

	public FCEType fceType;

	private void OnTriggerEnter(Collider hit)
	{
		CrashUse(hit.gameObject);
	}
}

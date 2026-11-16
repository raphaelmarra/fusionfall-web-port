using UnityEngine;

public class VisibleSwitch : MonoBehaviour
{
	public MonoBehaviour switchable;

	private void OnBecameVisible()
	{
		if ((bool)switchable)
		{
			switchable.enabled = true;
		}
	}

	private void OnBecameInvisible()
	{
		if ((bool)switchable)
		{
			switchable.enabled = false;
		}
	}
}

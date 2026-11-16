using UnityEngine;

public class EpSwitchTrigger : EpTrigger
{
	public EpTrigger targetElementTrigger;

	public int targetElementId;

	private void Start()
	{
		if (targetElementId != 0)
		{
			Object[] array = Object.FindObjectsOfType(typeof(EpTrigger));
			Object[] array2 = array;
			int num = array2.Length;
			for (int i = 0; i < num; i++)
			{
				EpTrigger epTrigger = (EpTrigger)array2[i];
				if (epTrigger.objectId == targetElementId)
				{
					targetElementTrigger = epTrigger;
					break;
				}
			}
		}
		CheckSwitch();
	}

	public void CheckSwitch()
	{
		if (switchedOn)
		{
			SwitchOn();
		}
		else
		{
			SwitchOff();
		}
	}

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

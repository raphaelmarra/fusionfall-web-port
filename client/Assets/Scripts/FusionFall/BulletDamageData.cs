using UnityEngine;

public class BulletDamageData : MonoBehaviour
{
	public int m_iDamageType;

	public int m_iDamageValue;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Crash(cnEvent myEvent)
	{
		if (enabled && cnOption.displayOption.bFloatNumber)
		{
			cnEvent cnEvent2 = new cnEvent(8, 3);
			Transform transform = (Transform)myEvent[0];
			if (transform != null)
			{
				cnEvent2[0] = transform;
				cnEvent2[1] = m_iDamageType;
				cnEvent2[2] = m_iDamageValue;
				cnEvent.SendEvent(cnEvent2);
			}
		}
	}
}

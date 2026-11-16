using UnityEngine;

public class BulletRPSData : MonoBehaviour
{
	public int m_iSrcStyle;

	public int m_iTargetStyle;

	public int m_iDamageEvent;

	public Transform pParticlePrefab;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Crash(cnEvent myevent)
	{
		if (!enabled)
		{
			return;
		}
		if (m_iSrcStyle == m_iTargetStyle)
		{
			m_iDamageEvent = 1;
		}
		else if (m_iTargetStyle - m_iSrcStyle == 1 || m_iTargetStyle - m_iSrcStyle == -2)
		{
			m_iDamageEvent = 3;
		}
		else
		{
			m_iDamageEvent = 2;
		}
		if (myevent[0] == null)
		{
			return;
		}
		Transform transform = (Transform)myevent[0];
		if (transform != null)
		{
			NanoContainer nanoContainer = transform.GetComponent(typeof(NanoContainer)) as NanoContainer;
			if ((bool)nanoContainer)
			{
				nanoContainer.RPSDamage(m_iDamageEvent);
			}
		}
	}
}

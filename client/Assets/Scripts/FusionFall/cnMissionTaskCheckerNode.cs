using System;
using UnityEngine;

public class cnMissionTaskCheckerNode
{
	public int m_iTaskID;

	public float m_fRemainTime;

	public float m_fLifeTime;

	public float m_fStartedTime;

	public long m_lStartedTime;

	public void SetTaskID(int iTaskID, float fLifeTime)
	{
		m_iTaskID = iTaskID;
		m_fRemainTime = fLifeTime;
		m_fLifeTime = fLifeTime;
		m_fStartedTime = Time.time;
		m_lStartedTime = DateTime.Now.Ticks;
	}

	public int GetTaskID()
	{
		return m_iTaskID;
	}
}

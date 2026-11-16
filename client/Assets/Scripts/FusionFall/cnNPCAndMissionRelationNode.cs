using System.Collections;

public class cnNPCAndMissionRelationNode
{
	public int m_iNPCTableID;

	public ArrayList m_GrantTaskList = new ArrayList();

	public ArrayList m_TerminateTaskList = new ArrayList();

	public void Init()
	{
		m_iNPCTableID = -1;
		m_GrantTaskList.Clear();
		m_TerminateTaskList.Clear();
	}

	public void SetNPCID(int iNPCTableID)
	{
		m_iNPCTableID = iNPCTableID;
	}

	public int GetNPCID()
	{
		return m_iNPCTableID;
	}

	public void AddGrantTaskID(MissionElement me)
	{
		if (!IsExistGrantTask(me))
		{
			m_GrantTaskList.Add(me);
		}
	}

	public void AddTerminateTaskID(MissionElement me)
	{
		if (!IsExistTerminateTask(me))
		{
			m_TerminateTaskList.Add(me);
		}
	}

	public bool IsExistGrantTask(MissionElement me)
	{
		for (int i = 0; i < m_GrantTaskList.Count; i++)
		{
			if (((MissionElement)m_GrantTaskList[i]).m_iHTaskID == me.m_iHTaskID)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsExistTerminateTask(MissionElement me)
	{
		for (int i = 0; i < m_TerminateTaskList.Count; i++)
		{
			if (((MissionElement)m_TerminateTaskList[i]).m_iHTaskID == me.m_iHTaskID)
			{
				return true;
			}
		}
		return false;
	}
}

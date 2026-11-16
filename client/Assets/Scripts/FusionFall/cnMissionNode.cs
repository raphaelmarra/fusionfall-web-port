using System;
using System.Collections;
using UnityEngine;

public class cnMissionNode
{
	public cnMissionNode m_ParentMissionNode;

	public MissionElement m_MissionElement;

	private ArrayList m_ChildMissionList = new ArrayList();

	public int[] m_aiCurrentRemainEnemyNum = new int[3];

	public int[] m_aiCurrentRemainItemNum = new int[3];

	public float m_fRemainTime;

	public float m_fStartedSystemTime;

	public long m_lStartedSystemTime;

	public float m_fLifeTime;

	public int m_iMissionState;

	public cnMissionNode()
	{
		Init();
	}

	private void Update()
	{
		m_fRemainTime = m_fLifeTime - (float)(DateTime.Now.Ticks - m_lStartedSystemTime) * 1E-07f;
	}

	public void Init()
	{
		if (m_MissionElement != null)
		{
			Logger.Log("Task num : " + m_MissionElement.m_iHTaskID + " init");
			for (int i = 0; i < 3; i++)
			{
				m_aiCurrentRemainEnemyNum[i] = m_MissionElement.m_iCSUNumToKill[i];
			}
			for (int i = 0; i < 3; i++)
			{
				m_aiCurrentRemainItemNum[i] = m_MissionElement.m_iCSUItemNumNeeded[i];
			}
		}
		else
		{
			for (int i = 0; i < 3; i++)
			{
				m_aiCurrentRemainEnemyNum[i] = 0;
			}
			for (int i = 0; i < 3; i++)
			{
				m_aiCurrentRemainItemNum[i] = 0;
			}
		}
		m_fRemainTime = -1f;
		m_fStartedSystemTime = 0f;
		m_fLifeTime = 0f;
		m_lStartedSystemTime = 0L;
		m_iMissionState = 0;
	}

	public void InitializeBeforeStart()
	{
		Init();
	}

	public void SetRemainTime(float fLifeTime)
	{
		m_fRemainTime = fLifeTime;
		m_fLifeTime = fLifeTime;
		m_fStartedSystemTime = Time.time;
		m_lStartedSystemTime = DateTime.Now.Ticks;
	}

	public void UpdateRemainTime()
	{
		m_fRemainTime = m_fLifeTime - (float)(DateTime.Now.Ticks - m_lStartedSystemTime) * 1E-07f;
	}

	public int GetMissionState()
	{
		return m_iMissionState;
	}

	public void SetMissionState(int iState)
	{
		m_iMissionState = iState;
	}

	public int GetMissionGroupState()
	{
		if (0 >= GetChildSize())
		{
			return -1;
		}
		cnMissionNode childByIndex = GetChildByIndex(0);
		if (null == childByIndex)
		{
			return -1;
		}
		if (null == childByIndex.GetMe())
		{
			return -1;
		}
		return childByIndex.GetMissionState();
	}

	public void SetMissionGroupState(int iState)
	{
		int childSize = GetChildSize();
		for (int i = 0; i < childSize; i++)
		{
			cnMissionNode childByIndex = GetChildByIndex(i);
			if (null != childByIndex && null != childByIndex.GetMe())
			{
				childByIndex.SetMissionState(iState);
			}
		}
	}

	public int GetMissionID()
	{
		if (m_MissionElement == null)
		{
			if (0 >= m_ChildMissionList.Count)
			{
				return -1;
			}
			return ((cnMissionNode)m_ChildMissionList[0]).GetMissionID();
		}
		return m_MissionElement.m_iHMissionID;
	}

	public void SetParents(cnMissionNode Node)
	{
		m_ParentMissionNode = Node;
	}

	public cnMissionNode GetParents()
	{
		return m_ParentMissionNode;
	}

	public void SetMe(MissionElement Mission)
	{
		m_MissionElement = Mission;
	}

	public MissionElement GetMe()
	{
		return m_MissionElement;
	}

	public void AddChild(cnMissionNode Node)
	{
		m_ChildMissionList.Add(Node);
	}

	public void AddChild(MissionElement Node)
	{
		cnMissionNode cnMissionNode2 = new cnMissionNode();
		cnMissionNode2.Init();
		cnMissionNode2.SetMe(Node);
		cnMissionNode2.SetParents(this);
		AddChild(cnMissionNode2);
	}

	public cnMissionNode GetChildByIndex(int iIndex)
	{
		if (0 > iIndex || m_ChildMissionList.Count <= iIndex)
		{
			return null;
		}
		return (cnMissionNode)m_ChildMissionList[iIndex];
	}

	public cnMissionNode GetChildByTaskID(int iTaskID)
	{
		int count = m_ChildMissionList.Count;
		while (0 < count--)
		{
			if (((cnMissionNode)m_ChildMissionList[count]).m_MissionElement.m_iHTaskID.Equals(iTaskID))
			{
				return (cnMissionNode)m_ChildMissionList[count];
			}
		}
		return null;
	}

	public int GetChildSize()
	{
		return m_ChildMissionList.Count;
	}

	public bool IsFinalTask()
	{
		cnMissionNode parents = GetParents();
		if (null == parents)
		{
			return false;
		}
		cnMissionNode childByIndex = parents.GetChildByIndex(parents.GetChildSize() - 1);
		if (null == childByIndex)
		{
			return false;
		}
		if (null == childByIndex.GetMe())
		{
			return false;
		}
		if (childByIndex.GetMe().m_iHTaskID.Equals(m_MissionElement.m_iHTaskID))
		{
			return true;
		}
		return false;
	}

	public cnMissionNode GetFinalTask()
	{
		cnMissionNode parents = GetParents();
		if (parents != null)
		{
			return parents.GetChildByIndex(parents.GetChildSize() - 1);
		}
		return GetChildByIndex(GetChildSize() - 1);
	}
}

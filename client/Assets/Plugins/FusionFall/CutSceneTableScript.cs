using System;

[Serializable]
public class CutSceneTableScript : BaseTableObject
{
	public CutSceneElement[] m_SceneData;

	public string GetText(int eventCode, int LineNum)
	{
		string result = "";
		CutSceneElement eventElement = GetEventElement(eventCode);
		for (int i = 0; i < eventElement.m_iElementCnt; i++)
		{
			if (eventCode != eventElement.m_iEvent)
			{
				continue;
			}
			for (int j = 0; j < eventElement.m_TextElement.Length; j++)
			{
				if (eventElement.m_TextElement[j].m_iLine == LineNum)
				{
					return eventElement.m_TextElement[j].m_strText;
				}
			}
		}
		return result;
	}

	public CutSceneElement GetEventElement(int EventNum)
	{
		try
		{
			for (int i = 0; i < m_SceneData.Length; i++)
			{
				if (m_SceneData[i].m_iEvent == EventNum)
				{
					return m_SceneData[i];
				}
			}
		}
		catch (Exception)
		{
			return null;
		}
		return null;
	}

	public bool AddSceneTableElement(int eventNum, CutSceneTableElement ele)
	{
		for (int i = 0; i < m_SceneData.Length; i++)
		{
			if (m_SceneData[i].m_iEvent == eventNum)
			{
				m_SceneData[i].m_TextElement[m_SceneData[i].m_iElementCnt] = ele;
				m_SceneData[i].m_iElementCnt++;
				return true;
			}
		}
		return false;
	}
}

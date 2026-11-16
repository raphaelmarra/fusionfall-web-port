using System;
using System.Collections.Generic;

[Serializable]
public class GUILanguageTableScript
{
	private Dictionary<string, int> m_KeyData = new Dictionary<string, int>();

	public GUILanguageElement[] m_pGUILanguageData;

	public void AddKey(string key, int val)
	{
		m_KeyData.Add(key, val);
	}

	public void Makedictionary()
	{
		for (int i = 0; i < m_pGUILanguageData.GetLength(0); i++)
		{
			AddKey(m_pGUILanguageData[i].m_String[0], i);
		}
	}

	public string GetStr(int index)
	{
		return m_pGUILanguageData[index].m_String[(int)localized.local];
	}

	public string GetStr(string str)
	{
		if (m_KeyData.ContainsKey(str))
		{
			int num = m_KeyData[str];
			return m_pGUILanguageData[num].m_String[(int)localized.local];
		}
		return str;
	}
}

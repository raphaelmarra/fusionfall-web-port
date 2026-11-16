using System;
using UnityEngine;

public class SlangChecker : MonoBehaviour
{
	private class WordNode
	{
		public bool bTerminate;

		public WordNode[] pNext;
	}

	private const int Max_Word_Value = 65535;

	private int iSkipCharacter;

	private ushort[] pSkipCharacters;

	private ushort[] pTerminateChatacter;

	private WordNode pBlackRoot;

	private WordNode pWhiteRoot;

	private WordNode pNameRoot;

	private void Awake()
	{
	}

	public void Init()
	{
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent.SendEvent(cnEvent2, TableContainer.TableObject.FilterTable);
		FilterTableScript filterTableScript = (FilterTableScript)cnEvent2[0];
		pTerminateChatacter = new ushort[3];
		string text = "\0";
		string text2 = "\n";
		pTerminateChatacter[0] = text[0];
		pTerminateChatacter[1] = text2[0];
		pTerminateChatacter[2] = 13;
		pBlackRoot = new WordNode();
		pWhiteRoot = new WordNode();
		pNameRoot = new WordNode();
		FilterElement[] pWhiteFilterData = filterTableScript.m_pWhiteFilterData;
		int num = pWhiteFilterData.Length;
		for (int i = 0; i < num; i++)
		{
			FilterElement filterElement = pWhiteFilterData[i];
			if (filterElement.m_strText.Length > 0)
			{
				AddWord(filterElement.m_strText + "\0", pWhiteRoot);
			}
		}
		FilterElement[] pBlackFilterData = filterTableScript.m_pBlackFilterData;
		int num2 = pBlackFilterData.Length;
		for (int j = 0; j < num2; j++)
		{
			FilterElement filterElement2 = pBlackFilterData[j];
			if (filterElement2.m_strText.Length > 0)
			{
				AddWord(filterElement2.m_strText + "\0", pBlackRoot);
			}
		}
		FilterElement[] pNameFilterData = filterTableScript.m_pNameFilterData;
		int num3 = pNameFilterData.Length;
		for (int k = 0; k < num3; k++)
		{
			FilterElement filterElement3 = pNameFilterData[k];
			if (filterElement3.m_strText.Length > 0)
			{
				AddWord(filterElement3.m_strText + "\0", pNameRoot);
			}
		}
		InitLanguage();
	}

	public void InitLanguage()
	{
		if (localized.local == eLocal.KOREA)
		{
			iSkipCharacter = 2;
			pSkipCharacters = new ushort[2];
			string text = ".";
			string text2 = " ";
			pSkipCharacters[0] = text[0];
			pSkipCharacters[1] = text2[0];
		}
		else
		{
			iSkipCharacter = 1;
			pSkipCharacters = new ushort[1];
			string text3 = ".";
			pSkipCharacters[0] = text3[0];
		}
	}

	private bool IsSkipCharacter(ushort wChar)
	{
		for (int i = 0; i < iSkipCharacter; i++)
		{
			if (pSkipCharacters[i] == wChar)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsTerminateCharacter(ushort wChar)
	{
		for (int i = 0; i < 3; i++)
		{
			if (pTerminateChatacter[i] == wChar)
			{
				return true;
			}
		}
		return false;
	}

	private bool AddWord(string str, WordNode pRoot)
	{
		WordNode wordNode = pRoot;
		for (int i = 0; i < str.Length; i++)
		{
			string text = str.Substring(i);
			if (IsTerminateCharacter(text[0]))
			{
				break;
			}
			if (!IsSkipCharacter(text[0]))
			{
				string text2 = text.ToLower();
				ushort num = text2[0];
				if (wordNode.pNext == null)
				{
					wordNode.pNext = new WordNode[65535];
				}
				WordNode wordNode2 = wordNode;
				wordNode = wordNode2.pNext[num];
				if (wordNode == null)
				{
					wordNode = new WordNode();
				}
				wordNode2.pNext[num] = wordNode;
			}
		}
		wordNode.bTerminate = true;
		return true;
	}

	private void ReceiveStringCheck(cnEvent myevent)
	{
		string str = (string)myevent[0];
		CheckStringIgnoreBlank(ref str);
		myevent[0] = str;
	}

	public bool CheckStringIgnoreBlank(ref string str)
	{
		bool result = false;
		for (int i = 0; i < str.Length; i++)
		{
			ushort wChar = str[i];
			if (IsSkipCharacter(wChar))
			{
				continue;
			}
			string str2 = str.Substring(i);
			int num = SearchString(str2);
			if (0 < num)
			{
				result = true;
				string text = "*";
				for (int j = 0; j < num - 1; j++)
				{
					text += "*";
				}
				string text2 = str.Substring(0, i);
				text2 += text;
				string text3 = str.Substring(i + num);
				text2 += text3;
				str = text2;
			}
			else
			{
				i -= num;
				if (i >= str.Length)
				{
					break;
				}
			}
		}
		return result;
	}

	private int SearchString(string str)
	{
		WordNode wordNode = pBlackRoot;
		WordNode wordNode2 = pWhiteRoot;
		int num = 0;
		int result = 0;
		int num2 = 0;
		for (int i = 0; i < str.Length; i++)
		{
			string text = str.Substring(i);
			ushort wChar = text[0];
			if (IsTerminateCharacter(wChar))
			{
				break;
			}
			if (IsSkipCharacter(wChar))
			{
				num++;
				num2++;
				continue;
			}
			string text2 = text.ToLower();
			text2.Replace("4", "a");
			text2.Replace("5", "s");
			text2.Replace("@", "a");
			text2.Replace("1", "i");
			text2.Replace("&", "a");
			text2.Replace("7", "t");
			text2.Replace("3", "e");
			wChar = text2[0];
			if (wordNode != null)
			{
				num++;
				wordNode = ((wordNode.pNext == null) ? null : wordNode.pNext[wChar]);
			}
			if (wordNode2 != null)
			{
				num2++;
				wordNode2 = ((wordNode2.pNext == null) ? null : wordNode2.pNext[wChar]);
			}
			if (wordNode != null)
			{
				if (wordNode.bTerminate || wordNode.pNext == null)
				{
					result = num;
				}
				continue;
			}
			if (wordNode2 == null)
			{
				break;
			}
			result = 0;
			if (wordNode2.bTerminate || wordNode2.pNext == null)
			{
				result = -num2;
				break;
			}
		}
		return result;
	}

	public bool NameCheck(string userName)
	{
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent2[0] = 9;
		string[] array = userName.Split(new char[1] { ' ' });
		if (array.Length > 1)
		{
			return false;
		}
		NanoTableScript nanoTableScript = new NanoTableScript();
		cnEvent.SendEvent(cnEvent2);
		nanoTableScript = (NanoTableScript)cnEvent2[0];
		StringTableElement[] pNanoStringData = nanoTableScript.m_pNanoStringData;
		int num = pNanoStringData.Length;
		for (int i = 0; i < num; i++)
		{
			StringTableElement stringTableElement = pNanoStringData[i];
			if (stringTableElement.m_strName.Equals(userName))
			{
				return false;
			}
		}
		for (int j = 0; j < userName.Length; j++)
		{
			ushort wChar = userName[j];
			if (!IsSkipCharacter(wChar))
			{
				string text = userName.Substring(j);
				int num2 = SearchString(text);
				if (num2 > 0)
				{
					return false;
				}
				if (SearchNameFilter(text))
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool SearchNameFilter(string userName)
	{
		WordNode wordNode = pNameRoot;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < userName.Length; i++)
		{
			string text = userName.Substring(i);
			ushort wChar = text[0];
			if (IsTerminateCharacter(wChar))
			{
				break;
			}
			if (IsSkipCharacter(wChar))
			{
				num++;
				num3++;
				continue;
			}
			string text2 = text.ToLower();
			if (!UniCodeChecker(text2[0]))
			{
				return true;
			}
			wChar = text2[0];
			if (wordNode != null)
			{
				num++;
				wordNode = ((wordNode.pNext == null) ? null : wordNode.pNext[wChar]);
			}
			if (wordNode != null)
			{
				if (wordNode.bTerminate || wordNode.pNext == null)
				{
					num2 = num;
					return true;
				}
				continue;
			}
			return false;
		}
		return false;
	}

	private string ChangeSpclChar(char ch)
	{
		if (ChangeUnicode(ref ch, '①', '⑨', '1'))
		{
			return ch.ToString();
		}
		if (ChangeUnicode(ref ch, '⑩', '⑩', '0'))
		{
			return "10";
		}
		if (ChangeUnicode(ref ch, '⑪', '⑮', '1'))
		{
			return "1" + ch;
		}
		if (ChangeUnicode(ref ch, '⑴', '⑼', '1'))
		{
			return ch.ToString();
		}
		if (ChangeUnicode(ref ch, '⑽', '⑽', '0'))
		{
			return "10";
		}
		if (ChangeUnicode(ref ch, '⑾', '⒂', '1'))
		{
			return "1" + ch;
		}
		if (ChangeUnicode(ref ch, '⒜', '⒵', 'a'))
		{
			return ch.ToString();
		}
		if (ChangeUnicode(ref ch, 'ⓐ', 'ⓩ', 'a'))
		{
			return ch.ToString();
		}
		return ch.ToString();
	}

	private bool ChangeUnicode(ref char ch, char range1, char range2, char begin)
	{
		int num = Convert.ToInt32(ch);
		if (range1 <= ch && range2 >= ch)
		{
			num -= Convert.ToInt32(range1) - Convert.ToInt32(begin);
			ch = Convert.ToChar(num);
			return true;
		}
		return false;
	}

	private bool UniCodeChecker(char ch)
	{
		if ('A' <= ch && 'Z' >= ch)
		{
			return true;
		}
		if ('a' <= ch && 'z' >= ch)
		{
			return true;
		}
		if ('0' <= ch && '9' >= ch)
		{
			return true;
		}
		if (localized.local == eLocal.KOREA && '가' <= ch && '힣' >= ch)
		{
			return true;
		}
		return false;
	}
}

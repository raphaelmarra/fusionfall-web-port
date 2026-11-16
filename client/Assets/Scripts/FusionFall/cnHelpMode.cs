using UnityEngine;

public class cnHelpMode : MonoBehaviour
{
	public enum FuncType
	{
		InitMode,
		InitMode2,
		ReceivePacket,
		ReceiveEvent,
		Max
	}

	public delegate void ManagerFunc(cnEvent myevent);

	public int iSelectedBigTitle;

	public int iSelectedSmallTitle;

	public int iSmallTitleMax;

	public int iBigTitleMax;

	public cnGuiHelp guiHelp;

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[4];

	private void Start()
	{
		guiHelp = GetComponent(typeof(cnGuiHelp)) as cnGuiHelp;
	}

	public void UpdateHelp()
	{
		if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Esc) || ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Help))
		{
			if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Help))
			{
				EndMode(ConfigurableInput.Key.Help);
			}
			else
			{
				EndMode(ConfigurableInput.Key.Esc);
			}
		}
	}

	public void OnHelpGUI()
	{
		if ((bool)guiHelp)
		{
			guiHelp.OnHelpGUI();
		}
	}

	public void ReceivePacket(cnEvent myevent)
	{
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
	}

	public void InitMode(cnEvent myevent)
	{
		guiHelp = GetComponent(typeof(cnGuiHelp)) as cnGuiHelp;
		guiHelp.helpMode = GetComponent(typeof(cnHelpMode)) as cnHelpMode;
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent.SendEvent(cnEvent2, 33);
		HelpTableScript helpTableScript = (HelpTableScript)cnEvent2[0];
		if (helpTableScript == null)
		{
		}
		guiHelp.iBigTitleHeight = helpTableScript.m_pHelpData.Length * (int)guiHelp.rectBigTitleButton.height + 100;
		guiHelp.iNumBigTitle = helpTableScript.m_pHelpData.Length;
		guiHelp.arrBigTitile = new string[guiHelp.iNumBigTitle];
		cnEvent2 = new cnEvent(1, 1);
		for (int i = 1; i < guiHelp.iNumBigTitle; i++)
		{
			cnEvent2[0] = 33;
			cnEvent2[1] = 4;
			cnEvent2[2] = helpTableScript.m_pHelpData[i].m_iTitleStartString;
			cnEvent.SendEvent(cnEvent2);
			StringTableElement stringTableElement = (StringTableElement)cnEvent2[0];
			guiHelp.arrBigTitile[i] = "  " + stringTableElement.m_strName;
		}
		iSelectedBigTitle = (int)myevent[0];
		iSelectedSmallTitle = (int)myevent[1];
		iBigTitleMax = guiHelp.iNumBigTitle;
		BigTitleSelected(iSelectedBigTitle);
		SmallTitleSelected(iSelectedSmallTitle);
		cnEvent2 = new cnEvent(2, 2);
		cnEvent.SendEvent(cnEvent2);
		int num = (int)cnEvent2[0];
		if (num == 5)
		{
			cnEvent2 = new cnEvent(2, 4, 1);
			cnEvent2[0] = 5;
			cnEvent.SendEvent(cnEvent2);
			cnEvent2 = new cnEvent(2, 4, 23);
			cnEvent2[0] = 5;
			cnEvent2[1] = false;
			cnEvent.SendEvent(cnEvent2);
		}
	}

	public void InitMode2(cnEvent myevent)
	{
		guiHelp = GetComponent(typeof(cnGuiHelp)) as cnGuiHelp;
		guiHelp.helpMode = GetComponent(typeof(cnHelpMode)) as cnHelpMode;
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent.SendEvent(cnEvent2, 33);
		HelpTableScript helpTableScript = (HelpTableScript)cnEvent2[0];
		if (helpTableScript == null)
		{
		}
		guiHelp.iBigTitleHeight = helpTableScript.m_pHelpData.Length * (int)guiHelp.rectBigTitleButton.height + 100;
		guiHelp.iNumBigTitle = helpTableScript.m_pHelpData.Length;
		guiHelp.arrBigTitile = new string[guiHelp.iNumBigTitle];
		cnEvent2 = new cnEvent(1, 1);
		for (int i = 1; i < guiHelp.iNumBigTitle; i++)
		{
			cnEvent2[0] = 33;
			cnEvent2[1] = 4;
			cnEvent2[2] = helpTableScript.m_pHelpData[i].m_iTitleStartString;
			cnEvent.SendEvent(cnEvent2);
			StringTableElement stringTableElement = (StringTableElement)cnEvent2[0];
			guiHelp.arrBigTitile[i] = "  " + stringTableElement.m_strName;
		}
		iSelectedBigTitle = (int)myevent[0];
		int num = (int)myevent[1];
		iSelectedSmallTitle = num - helpTableScript.m_pHelpData[iSelectedBigTitle].m_iTitleStartString;
		iBigTitleMax = guiHelp.iNumBigTitle;
		BigTitleSelected(iSelectedBigTitle);
		SmallTitleSelected(iSelectedSmallTitle);
		cnEvent2 = new cnEvent(2, 2);
		cnEvent.SendEvent(cnEvent2);
		int num2 = (int)cnEvent2[0];
		if (num2 == 5)
		{
			cnEvent2 = new cnEvent(2, 4, 1);
			cnEvent2[0] = 5;
			cnEvent.SendEvent(cnEvent2);
			cnEvent2 = new cnEvent(2, 4, 23);
			cnEvent2[0] = 5;
			cnEvent2[1] = false;
			cnEvent.SendEvent(cnEvent2);
		}
	}

	public void InitMode3(cnEvent myevent)
	{
		guiHelp = GetComponent(typeof(cnGuiHelp)) as cnGuiHelp;
		guiHelp.helpMode = GetComponent(typeof(cnHelpMode)) as cnHelpMode;
		cnEvent cnEvent2 = new cnEvent(1, 1);
		cnEvent2[0] = 31;
		cnEvent2[1] = 0;
		cnEvent2[2] = (int)myevent[0];
		cnEvent.SendEvent(cnEvent2);
		FirstUseTableElement firstUseTableElement = (FirstUseTableElement)cnEvent2[0];
		iSelectedBigTitle = firstUseTableElement.m_iHelpMain;
		int iHelpSub = firstUseTableElement.m_iHelpSub;
		cnEvent2.Clear();
		cnEvent2 = new cnEvent(1, 0);
		cnEvent.SendEvent(cnEvent2, 33);
		HelpTableScript helpTableScript = (HelpTableScript)cnEvent2[0];
		if (helpTableScript == null)
		{
		}
		guiHelp.iBigTitleHeight = helpTableScript.m_pHelpData.Length * (int)guiHelp.rectBigTitleButton.height + 100;
		guiHelp.iNumBigTitle = helpTableScript.m_pHelpData.Length;
		guiHelp.arrBigTitile = new string[guiHelp.iNumBigTitle];
		cnEvent2 = new cnEvent(1, 1);
		for (int i = 1; i < guiHelp.iNumBigTitle; i++)
		{
			cnEvent2[0] = 33;
			cnEvent2[1] = 4;
			cnEvent2[2] = helpTableScript.m_pHelpData[i].m_iTitleStartString;
			cnEvent.SendEvent(cnEvent2);
			StringTableElement stringTableElement = (StringTableElement)cnEvent2[0];
			guiHelp.arrBigTitile[i] = "  " + stringTableElement.m_strName;
		}
		iSelectedSmallTitle = iHelpSub - helpTableScript.m_pHelpData[iSelectedBigTitle].m_iTitleStartString;
		iBigTitleMax = guiHelp.iNumBigTitle;
		BigTitleSelected(iSelectedBigTitle);
		SmallTitleSelected(iSelectedSmallTitle);
		cnEvent2 = new cnEvent(2, 2);
		cnEvent.SendEvent(cnEvent2);
		int num = (int)cnEvent2[0];
		if (num == 5)
		{
			cnEvent2 = new cnEvent(2, 4, 1);
			cnEvent2[0] = 5;
			cnEvent.SendEvent(cnEvent2);
			cnEvent2 = new cnEvent(2, 4, 23);
			cnEvent2[0] = 5;
			cnEvent2[1] = false;
			cnEvent.SendEvent(cnEvent2);
		}
	}

	public void EndMode(ConfigurableInput.Key keyVal)
	{
		cnEvent sendevent = new cnEvent(2, 22);
		cnEvent.SendEvent(sendevent, (int)keyVal);
	}

	public void BigTitleSelected(int iBigTitle)
	{
		cnEvent cnEvent2 = new cnEvent(1, 1);
		cnEvent2[0] = 33;
		cnEvent2[1] = 0;
		cnEvent2[2] = iBigTitle;
		cnEvent.SendEvent(cnEvent2);
		HelpTableElement helpTableElement = (HelpTableElement)cnEvent2[0];
		int num = helpTableElement.m_iSubEndString - helpTableElement.m_iTitleStartString + 1;
		guiHelp.arrSmallTitle = new string[num];
		iSmallTitleMax = num;
		iSelectedBigTitle = iBigTitle;
		guiHelp.scrollpos = Vector2.zero;
		for (int i = 0; i < num; i++)
		{
			cnEvent2[0] = 33;
			cnEvent2[1] = 4;
			cnEvent2[2] = helpTableElement.m_iTitleStartString + i;
			cnEvent.SendEvent(cnEvent2);
			StringTableElement stringTableElement = (StringTableElement)cnEvent2[0];
			guiHelp.arrSmallTitle[i] = "  " + stringTableElement.m_strComment;
		}
	}

	public void SmallTitleSelected(int iSmallTitle)
	{
		iSelectedSmallTitle = iSmallTitle;
		cnEvent cnEvent2 = new cnEvent(1, 1);
		cnEvent2[0] = 33;
		cnEvent2[1] = 0;
		cnEvent2[2] = iSelectedBigTitle;
		cnEvent.SendEvent(cnEvent2);
		HelpTableElement helpTableElement = (HelpTableElement)cnEvent2[0];
		cnEvent2[0] = 33;
		cnEvent2[1] = 1;
		cnEvent2[2] = helpTableElement.m_iTitleStartString + iSelectedSmallTitle;
		cnEvent.SendEvent(cnEvent2);
		HelpPageTableElement helpPageTableElement = (HelpPageTableElement)cnEvent2[0];
		int num = helpPageTableElement.m_iEndContent - helpPageTableElement.m_iStartContent + 1;
		guiHelp.iScrollHeight = 0;
		guiHelp.scrollpos2 = Vector2.zero;
		guiHelp.arrHelpPageElement.Clear();
		for (int i = 0; i < num; i++)
		{
			cnEvent2[0] = 33;
			cnEvent2[1] = 2;
			cnEvent2[2] = helpPageTableElement.m_iStartContent + i;
			cnEvent.SendEvent(cnEvent2);
			HelpPageDescTableElement helpPageDescTableElement = (HelpPageDescTableElement)cnEvent2[0];
			sHelpPageElement sHelpPageElement2 = default;
			cnEvent2[0] = 33;
			cnEvent2[1] = 3;
			cnEvent2[2] = helpPageDescTableElement.m_iString;
			cnEvent.SendEvent(cnEvent2);
			StringTableElement stringTableElement = (StringTableElement)cnEvent2[0];
			if (helpPageDescTableElement.m_iType == 3)
			{
				sHelpPageElement2.iType = 3;
				sHelpPageElement2.strDescOrFilename = "  " + stringTableElement.m_strName;
				sHelpPageElement2.strStylename = "Title";
				guiHelp.iScrollHeight += 22;
			}
			else if (helpPageDescTableElement.m_iType == 4)
			{
				sHelpPageElement2.iType = 4;
				sHelpPageElement2.strDescOrFilename = "  " + stringTableElement.m_strName;
				sHelpPageElement2.strStylename = "Title2";
				guiHelp.iScrollHeight += 22;
			}
			else if (helpPageDescTableElement.m_iType == 1)
			{
				sHelpPageElement2.iType = 1;
				sHelpPageElement2.strDescOrFilename = stringTableElement.m_strName;
				if (helpPageDescTableElement.m_iSize == 1)
				{
					sHelpPageElement2.strStylename = "HelpTextLeftSmall";
				}
				else if (helpPageDescTableElement.m_iSize == 4)
				{
					sHelpPageElement2.strStylename = "HelpTextMiddleSmall";
				}
				GUIStyle gUIStyle = new GUIStyle(guiHelp.skinCurSkin.FindStyle(sHelpPageElement2.strStylename));
				sHelpPageElement2.iUIHeight = (int)gUIStyle.CalcHeight(new GUIContent(sHelpPageElement2.strDescOrFilename), 795f);
				guiHelp.iScrollHeight += sHelpPageElement2.iUIHeight;
			}
			else if (helpPageDescTableElement.m_iType == 2)
			{
				sHelpPageElement2.iType = 2;
				sHelpPageElement2.strDescOrFilename = stringTableElement.m_strComment;
				sHelpPageElement2.texScreenShot = (Texture)AssetLoader.Load("Help/" + sHelpPageElement2.strDescOrFilename, typeof(Texture));
				guiHelp.iScrollHeight += 262;
			}
			guiHelp.iScrollHeight += 25;
			guiHelp.arrHelpPageElement.Add(sHelpPageElement2);
		}
	}

	public void PrevSection()
	{
		iSelectedSmallTitle--;
		if (iSelectedSmallTitle < 0)
		{
			iSelectedBigTitle--;
			if (iSelectedBigTitle == 0)
			{
				iSelectedBigTitle = iBigTitleMax - 1;
				cnEvent cnEvent2 = new cnEvent(1, 1);
				cnEvent2[0] = 33;
				cnEvent2[1] = 0;
				cnEvent2[2] = iSelectedBigTitle;
				cnEvent.SendEvent(cnEvent2);
				HelpTableElement helpTableElement = (HelpTableElement)cnEvent2[0];
				int num = helpTableElement.m_iSubEndString - helpTableElement.m_iTitleStartString + 1;
				iSmallTitleMax = num;
			}
			iSelectedSmallTitle = iSmallTitleMax - 1;
			BigTitleSelected(iSelectedBigTitle);
		}
		SmallTitleSelected(iSelectedSmallTitle);
	}

	public void NextSection()
	{
		iSelectedSmallTitle++;
		if (iSelectedSmallTitle == iSmallTitleMax)
		{
			iSelectedBigTitle++;
			if (iSelectedBigTitle == iBigTitleMax)
			{
				iSelectedBigTitle = 1;
			}
			iSelectedSmallTitle = 0;
			BigTitleSelected(iSelectedBigTitle);
		}
		SmallTitleSelected(iSelectedSmallTitle);
	}
}

using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class cnEmailSystemManager : MonoBehaviour
{
	public enum FuncType
	{
		AddEmail,
		DelEmail,
		DelEmailByIndex,
		SearchEmail,
		GetEmailInfo,
		ClearEmail,
		ClearMisionEmail,
		RefreshEmailInfo,
		Max
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated23
	{
		internal cnEmailSystemManager _003C24_003A_003C_003ETHIS_003E;

		internal int _003C24_003AiTaskID_003E;

		public _003C_003Ec__CompilerGenerated23(cnEmailSystemManager parent)
		{
			_003C24_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CDelEmail_003Ec__259<T>(sEmailNode node)
		{
			return node.iMode == 1 && node.Mission != null && node.Mission.m_iHTaskID == _003C24_003AiTaskID_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated24
	{
		internal cnEmailSystemManager _003C25_003A_003C_003ETHIS_003E;

		internal string _003C25_003AstrName_003E;

		internal string _003C25_003AstrCon_003E;

		public _003C_003Ec__CompilerGenerated24(cnEmailSystemManager parent)
		{
			_003C25_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CDelEmail_003Ec__260<T>(sEmailNode node)
		{
			return node.iMode == 2 && node.strName == _003C25_003AstrName_003E && node.strContents == _003C25_003AstrCon_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated25
	{
		internal cnEmailSystemManager _003C26_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated25(cnEmailSystemManager parent)
		{
			_003C26_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CClearMissionEmail_003Ec__261<T>(sEmailNode node)
		{
			return node.iMode == 1 || node.iMode == 2;
		}
	}

	public delegate void ManagerFunc(cnEvent myevent);

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[8];

	public List<sEmailNode> EmailNodeList = new List<sEmailNode>();

	public static string OwnName = "EmailManager";

	private void Awake()
	{
		arrayCallFunc[0] = ReceiveAddEmail;
		arrayCallFunc[1] = ReceiveDelEmail;
		arrayCallFunc[2] = ReceiveDelEmailByIndex;
		arrayCallFunc[3] = ReceiveSearchEmail;
		arrayCallFunc[4] = ReceiveGetEmailInfo;
		arrayCallFunc[5] = ReceiveClearEmail;
		arrayCallFunc[6] = ReceiveClearMissionemail;
		arrayCallFunc[7] = ReceiveRefreshEmailInfo;
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.FuncNumber](myevent);
	}

	private bool AddEmail(MissionElement ele)
	{
		if (ele != null)
		{
			int num = 0;
			num = SearchMissionEmail(ele.m_iHTaskID);
			if (ele.m_iSTMessageType != 4 && ele.m_iSTMessageType != 6)
			{
				return false;
			}
			if (0 <= num)
			{
				return false;
			}
			sEmailNode sEmailNode2 = new sEmailNode();
			sEmailNode2.iMode = 1;
			sEmailNode2.Mission = ele;
			EmailNodeList.Add(sEmailNode2);
			return true;
		}
		return false;
	}

	private bool AddEmail(MissionElement ele, int iMode)
	{
		if (ele != null)
		{
			int num = 0;
			num = SearchMissionEmail(ele.m_iHTaskID);
			if (0 <= num)
			{
				return false;
			}
			sEmailNode sEmailNode2 = new sEmailNode();
			sEmailNode2.iMode = iMode;
			sEmailNode2.Mission = ele;
			EmailNodeList.Add(sEmailNode2);
			return true;
		}
		return false;
	}

	private void AddEmail(string strName, string strContents)
	{
		if (strName != null && strName.Length > 0 && strContents != null && strContents.Length > 0)
		{
			sEmailNode sEmailNode2 = new sEmailNode();
			sEmailNode2.iMode = 2;
			sEmailNode2.strName = strName;
			sEmailNode2.strContents = strContents;
			EmailNodeList.Add(sEmailNode2);
		}
	}

	private void ReceiveAddEmail(cnEvent recEvent)
	{
		bool flag = true;
		sEmailNode sEmailNode2 = (sEmailNode)recEvent[0];
		switch (sEmailNode2.iMode)
		{
		case 1:
			AddEmail(sEmailNode2.Mission);
			break;
		case 2:
			AddEmail(sEmailNode2.strName, sEmailNode2.strContents);
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			SetIncomingEmail(bIncom: true);
		}
		recEvent.iReturn = 1;
	}

	private void DelEmail(int iTaskID)
	{
		_ = 114;
		_003C_003Ec__CompilerGenerated23 obj = new _003C_003Ec__CompilerGenerated23(this);
		obj._003C24_003AiTaskID_003E = iTaskID;
		sEmailNode sEmailNode2 = obj._003C24_003A_003C_003ETHIS_003E.EmailNodeList.Find(obj._003CDelEmail_003Ec__259<sEmailNode>);
		if (sEmailNode2 != null)
		{
			obj._003C24_003A_003C_003ETHIS_003E.EmailNodeList.Remove(sEmailNode2);
		}
	}

	private void DelEmail(string strName, string strCon)
	{
		_ = 115;
		_003C_003Ec__CompilerGenerated24 obj = new _003C_003Ec__CompilerGenerated24(this);
		obj._003C25_003AstrCon_003E = strCon;
		obj._003C25_003AstrName_003E = strName;
		sEmailNode sEmailNode2 = obj._003C25_003A_003C_003ETHIS_003E.EmailNodeList.Find(obj._003CDelEmail_003Ec__260<sEmailNode>);
		if (sEmailNode2 != null)
		{
			obj._003C25_003A_003C_003ETHIS_003E.EmailNodeList.Remove(sEmailNode2);
		}
	}

	private void ReceiveDelEmail(cnEvent recEvent)
	{
		sEmailNode sEmailNode2 = (sEmailNode)recEvent[0];
		switch (sEmailNode2.iMode)
		{
		case 1:
			DelEmail(sEmailNode2.Mission.m_iHTaskID);
			break;
		case 2:
			DelEmail(sEmailNode2.strName, sEmailNode2.strContents);
			break;
		}
		recEvent.iReturn = 1;
	}

	private void ReceiveDelEmailByIndex(cnEvent recEvent)
	{
		EmailNodeList.RemoveAt((int)recEvent[0]);
		recEvent.iReturn = 1;
	}

	private int SearchMissionEmail(int iTaskID)
	{
		int num = 0;
		List<sEmailNode>.Enumerator enumerator = EmailNodeList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				sEmailNode current = enumerator.Current;
				if (current.iMode == 1 && current.Mission.m_iHTaskID == iTaskID)
				{
					return num;
				}
				num++;
			}
		}
		finally
		{
			enumerator.Dispose();
		}
		return -1;
	}

	private int SearchEmail(string strName, string strContents)
	{
		int num = 0;
		List<sEmailNode>.Enumerator enumerator = EmailNodeList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				sEmailNode current = enumerator.Current;
				if (current.iMode == 2 && current.strName == strName && current.strContents == strContents)
				{
					return num;
				}
				num++;
			}
		}
		finally
		{
			enumerator.Dispose();
		}
		return -1;
	}

	private void ReceiveSearchEmail(cnEvent recEvent)
	{
		sEmailNode sEmailNode2 = (sEmailNode)recEvent[0];
		switch (sEmailNode2.iMode)
		{
		case 1:
			recEvent[0] = SearchMissionEmail(sEmailNode2.Mission.m_iHTaskID);
			break;
		case 2:
			recEvent[0] = SearchEmail(sEmailNode2.strName, sEmailNode2.strContents);
			break;
		}
		recEvent.iReturn = 1;
	}

	private void ReceiveGetEmailInfo(cnEvent recEvent)
	{
		recEvent[0] = this;
		recEvent.iReturn = 1;
	}

	private void ReceiveClearEmail(cnEvent recEvent)
	{
		EmailNodeList.Clear();
		recEvent.iReturn = 1;
	}

	private void ClearMissionEmail()
	{
		_ = 116;
		_003C_003Ec__CompilerGenerated25 obj = new _003C_003Ec__CompilerGenerated25(this);
		obj._003C26_003A_003C_003ETHIS_003E.EmailNodeList.RemoveAll(obj._003CClearMissionEmail_003Ec__261<sEmailNode>);
	}

	private void ReceiveClearMissionemail(cnEvent recEvent)
	{
		ClearMissionEmail();
		recEvent.iReturn = 1;
	}

	private void ReceiveRefreshEmailInfo(cnEvent recEvent)
	{
		int num = 0;
		int num2 = 0;
		ClearMissionEmail();
		MissionTableScript missionTableScript = (MissionTableScript)TableContainer.GetTable(7);
		cnEvent cnEvent2 = new cnEvent(12, 0);
		cnEvent.SendEvent(cnEvent2);
		ArrayList arrayList = (ArrayList)cnEvent2[0];
		cnEvent2 = new cnEvent(12, 1);
		cnEvent.SendEvent(cnEvent2);
		ArrayList arrayList2 = (ArrayList)cnEvent2[0];
		foreach (cnMissionNode item in arrayList)
		{
			MissionElement me = item.GetMe();
			AddEmail(me);
			switch ((eMissionTypeProperty)me.m_iHMissionType)
			{
			case eMissionTypeProperty.Guide:
				num++;
				break;
			case eMissionTypeProperty.Nano:
				num2++;
				break;
			}
		}
		int num3 = 0;
		num2 = 0;
		num = 0;
		MissionElement[] pMissionData = missionTableScript.m_pMissionData;
		int num4 = pMissionData.Length;
		for (int i = 0; i < num4; i++)
		{
			MissionElement missionElement = pMissionData[i];
			foreach (cnMissionNode item2 in arrayList)
			{
				MissionElement me = item2.GetMe();
				if (me.m_iHMissionID == missionElement.m_iHMissionID)
				{
					break;
				}
				num3++;
			}
			if (arrayList.Count > num3)
			{
				continue;
			}
			num3 = 0;
			foreach (cnMissionNode item3 in arrayList2)
			{
				MissionElement me = item3.GetMe();
				if (me.m_iHMissionID == missionElement.m_iHMissionID)
				{
					break;
				}
				num3++;
			}
			if (arrayList2.Count > num3)
			{
				continue;
			}
			if (missionElement.m_iHMissionType == 1)
			{
				if (1 <= num)
				{
					continue;
				}
			}
			else if (missionElement.m_iHMissionType != 2 || 1 <= num2)
			{
				continue;
			}
			int num5 = 0;
			for (int j = 0; j < 5; j++)
			{
				num5 += missionElement.m_iMentorEmailID[j];
			}
			if (0 >= num5)
			{
				continue;
			}
			cnEvent2 = new cnEvent(12, 12);
			cnEvent.SendEvent(cnEvent2, missionElement.m_iHTaskID);
			if ((int)cnEvent2[0] == 0 && AddEmail(missionElement, 2))
			{
				if (missionElement.m_iHMissionType == 1)
				{
					num++;
				}
				else if (missionElement.m_iHMissionType == 2)
				{
					num2++;
				}
			}
		}
		recEvent.iReturn = 1;
	}

	private void SetIncomingEmail(bool bIncom)
	{
	}
}

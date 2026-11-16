using System.Collections;
using UnityEngine;

public class cnEvent
{
	public int iManager;

	public int FuncNumber;

	public int ElementFuncNumber;

	public ArrayList ValueList = new ArrayList();

	public int iReturn;

	private static GlobalManager pGManager;

	public object this[int index]
	{
		get
		{
			return ValueList[index];
		}
		set
		{
			if (ValueList.Count <= index)
			{
				ValueList.Add(value);
			}
			else
			{
				ValueList[index] = value;
			}
		}
	}

	public cnEvent(int iM, int Func1, int Func2)
	{
		iManager = iM;
		FuncNumber = Func1;
		ElementFuncNumber = Func2;
	}

	public cnEvent(int iM, int Func1)
	{
		iManager = iM;
		FuncNumber = Func1;
	}

	public cnEvent()
	{
	}

	public void Add(object value)
	{
		ValueList.Add(value);
	}

	public int GetCount()
	{
		return ValueList.Count;
	}

	public void Clear()
	{
		ValueList.Clear();
	}

	public static void SendEvent(cnEvent sendevent)
	{
		if (pGManager == null)
		{
			GameObject gameObject = GameObject.FindGameObjectWithTag("GlobalManager");
			if ((bool)gameObject)
			{
				pGManager = gameObject.GetComponent(typeof(GlobalManager)) as GlobalManager;
			}
		}
		if ((bool)pGManager)
		{
			pGManager.ReceiveEvent(sendevent);
		}
	}

	public static void SendEvent(cnEvent sendevent, params object[] o)
	{
		if (pGManager == null)
		{
			GameObject gameObject = GameObject.FindGameObjectWithTag("GlobalManager");
			if ((bool)gameObject)
			{
				pGManager = gameObject.GetComponent(typeof(GlobalManager)) as GlobalManager;
			}
		}
		for (int i = 0; i < o.Length; i++)
		{
			sendevent[i] = o[i];
		}
		if ((bool)pGManager)
		{
			pGManager.ReceiveEvent(sendevent);
		}
	}

	public static void SendPacket(int iSize, int iPackID, object Packet)
	{
		csSocketData csSocketData2 = new csSocketData();
		csSocketData2.InitPacket(iSize, iPackID);
		csSocketData2.SetStruct(Packet, 0);
		cnEvent cnEvent2 = new cnEvent(3, 2);
		cnEvent2[0] = csSocketData2;
		if (!GameFrame.bHack)
		{
			SendEvent(cnEvent2);
		}
	}
}

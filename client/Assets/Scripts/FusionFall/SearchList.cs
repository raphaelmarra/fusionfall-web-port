using UnityEngine;

public class SearchList
{
	public Transform[] SearchedList = new Transform[100];

	public int iMaxList = 100;

	public int iCount;

	public void Insert(Transform first)
	{
		if (iCount + 1 >= iMaxList)
		{
			Expand();
		}
		Transform[] array = new Transform[iMaxList];
		array[0] = first;
		int num = 1;
		bool flag = true;
		for (int i = 0; i < iCount; i++)
		{
			if (SearchedList[i] == first)
			{
				flag = false;
			}
			else
			{
				array[num++] = SearchedList[i];
			}
		}
		SearchedList = array;
		if (flag)
		{
			iCount++;
		}
	}

	public void Expand()
	{
		Transform[] array = new Transform[iMaxList * 2];
		for (int i = 0; i < iMaxList; i++)
		{
			array[i] = SearchedList[i];
		}
		iMaxList *= 2;
		SearchedList = array;
	}

	public void Add(Transform obj)
	{
		SearchedList[iCount] = obj;
		iCount++;
		if (iCount >= iMaxList)
		{
			Expand();
		}
	}

	public void Init()
	{
		iCount = 0;
	}

	public void Clear()
	{
		iCount = 0;
	}

	public void Sort()
	{
		for (int i = 0; i < iCount - 1; i++)
		{
			Transform transform = SearchedList[i];
			Status status = transform.GetComponent(typeof(Status)) as Status;
			for (int j = i + 1; j < iCount; j++)
			{
				Transform transform2 = SearchedList[j];
				Status status2 = transform2.GetComponent(typeof(Status)) as Status;
				if (status.fDistance > status2.fDistance)
				{
					Transform transform3 = SearchedList[i];
					SearchedList[i] = SearchedList[j];
					SearchedList[j] = transform3;
				}
			}
		}
	}

	public bool IsMember(Transform tr)
	{
		for (int i = 0; i < iCount; i++)
		{
			if (SearchedList[i] == tr)
			{
				return true;
			}
		}
		return false;
	}
}

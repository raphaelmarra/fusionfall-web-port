using System;
using UnityEngine;

public class CachingManifest : ScriptableObject
{
	[Serializable]
	public class Data
	{
		public int version;

		public string fileName;
	}

	public static CachingManifest singleton;

	public Data[] m_CharacterCreation;

	public Data[] m_Tutorial;

	public Data[] m_CharacterSelection;

	public Data[] m_FreeZone;

	public Data[] m_FreeZoneComplete;

	public Data[] m_PaidZone;

	public Data[] m_PaidZoneComplete;

	[NonSerialized]
	public int[] m_FreeZoneCoordinates = new int[58]
	{
		10, 0, 10, 1, 10, 2, 11, 0, 11, 1,
		11, 2, 11, 3, 11, 4, 12, 0, 12, 1,
		12, 2, 12, 3, 12, 4, 13, 0, 13, 1,
		13, 2, 13, 3, 13, 4, 14, 0, 14, 1,
		14, 2, 14, 3, 15, 0, 15, 1, 15, 2,
		15, 3, 14, 14, 14, 12, 15, 12
	};

	public int[] m_PaidZoneCoordinates;

	public bool HasDongInZoneType(int x, int y, ZoneType type)
	{
		return type switch
		{
			ZoneType.TutorialZone => IsTutorialZone(x, y), 
			ZoneType.FreeZone => IsFreeZone(x, y), 
			ZoneType.PaidZone => IsPaidZone(x, y), 
			_ => false, 
		};
	}

	public bool IsPaidZone(int x, int y)
	{
		for (int i = 0; i < m_PaidZoneCoordinates.Length; i += 2)
		{
			if (m_PaidZoneCoordinates[i + 0] == x && m_PaidZoneCoordinates[i + 1] == y)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsFreeZone(int x, int y)
	{
		for (int i = 0; i < m_FreeZoneCoordinates.Length; i += 2)
		{
			if (m_FreeZoneCoordinates[i + 0] == x && m_FreeZoneCoordinates[i + 1] == y)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsTutorialZone(int x, int y)
	{
		return x <= 2 && y <= 2;
	}

	public int GetVersion(string fileName)
	{
		int num = 0;
		num = GetVersionInternal(m_CharacterCreation, fileName);
		if (num != 0)
		{
			return num;
		}
		num = GetVersionInternal(m_Tutorial, fileName);
		if (num != 0)
		{
			return num;
		}
		num = GetVersionInternal(m_CharacterSelection, fileName);
		if (num != 0)
		{
			return num;
		}
		num = GetVersionInternal(m_FreeZone, fileName);
		if (num != 0)
		{
			return num;
		}
		num = GetVersionInternal(m_FreeZoneComplete, fileName);
		if (num != 0)
		{
			return num;
		}
		num = GetVersionInternal(m_PaidZone, fileName);
		if (num != 0)
		{
			return num;
		}
		num = GetVersionInternal(m_PaidZoneComplete, fileName);
		if (num != 0)
		{
			return num;
		}
		return num;
	}

	private int GetVersionInternal(Data[] arr, string fileName)
	{
		for (int i = 0; i < arr.Length; i++)
		{
			if (arr[i].fileName == fileName)
			{
				return arr[i].version;
			}
		}
		return 0;
	}
}

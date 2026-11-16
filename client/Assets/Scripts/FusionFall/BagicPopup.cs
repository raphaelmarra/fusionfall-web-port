using System;
using UnityEngine;

public class BagicPopup
{
	public int uiMode;

	public int popupType;

	public eInout mInout;

	public int depth;

	public InventoryManagerScript.PlayerInventoryItem mClickItem;

	public bool bSecondPopup;

	public GameObject OwnAvatar;

	public Rect rectPrice;

	public Rect rectTaros;

	public BagicPopup()
	{
		ref Rect reference = ref rectPrice;
		reference = new Rect(0f, 0f, 100f, 25f);
		rectPrice = rectPrice;
		ref Rect reference2 = ref rectTaros;
		reference2 = new Rect(0f, 0f, 100f, 25f);
		rectTaros = rectTaros;
		base._002Ector();
	}

	public string TimeZoneName(DateTime dt)
	{
		string standardName = TimeZone.CurrentTimeZone.StandardName;
		string text = "";
		string[] array = standardName.Split(" ".ToCharArray());
		if (array.Length == 1)
		{
			return standardName;
		}
		string[] array2 = array;
		int num = array2.Length;
		for (int i = 0; i < num; i++)
		{
			string text2 = array2[i];
			if (text2.Length >= 1)
			{
				text += text2[0];
			}
		}
		return text;
	}

	public virtual void DrawPopup()
	{
	}

	public virtual void RemoveTry()
	{
		if (OwnAvatar != null)
		{
			UnityEngine.Object.Destroy(OwnAvatar);
		}
	}
}

using System;
using UnityEngine;

public class MusicDataStorage : ScriptableObject
{
	[Serializable]
	public class SoundData
	{
		public int index;

		public string name;

		public Vector2[] points;

		public string fileName;

		public int delay;

		public bool bInstanceFlag;

		public bool Contains(Vector2 point, bool bIns)
		{
			if (bIns != bInstanceFlag)
			{
				return false;
			}
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < points.Length; i++)
			{
				float num3 = -30000f;
				float y = point.y;
				float num4 = 30000f;
				float y2 = point.y;
				float x = points[i].x;
				float y3 = points[i].y;
				float x2 = points[(i + 1 != points.Length) ? (i + 1) : 0].x;
				float y4 = points[(i + 1 != points.Length) ? (i + 1) : 0].y;
				if ((y2 - y) / (num4 - num3) == (y4 - y3) / (x2 - x))
				{
					continue;
				}
				float num5 = (num4 - num3) * (y4 - y3) - (y2 - y) * (x2 - x);
				if (num5 == 0f)
				{
					continue;
				}
				float num6 = ((y - y3) * (x2 - x) - (num3 - x) * (y4 - y3)) / num5;
				float num7 = ((y - y3) * (num4 - num3) - (num3 - x) * (y2 - y)) / num5;
				if (num6 >= 0f && num6 <= 1f && num7 >= 0f && num7 <= 1f)
				{
					if (new Vector2(num3 + num6 * (num4 - num3), y + num6 * (y2 - y)).x < point.x)
					{
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			return num % 2 == 1 && num2 % 2 == 1;
		}
	}

	public SoundData[] musicDatas = new SoundData[0];

	public SoundData[] ambientDatas = new SoundData[0];
}

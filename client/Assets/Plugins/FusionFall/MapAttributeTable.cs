using System.Collections;
using UnityEngine;

public class MapAttributeTable : MonoBehaviour
{
	private struct DongLookup
	{
		public MapAttributeTable table;

		public Rect area;

		public DongLookup(MapAttributeTable t, Rect a)
		{
			table = t;
			area = a;
		}
	}

	public byte[] attributes;

	private static ArrayList dongLookups = new ArrayList();

	private DongLookup lookup;

	private Terrain terrain;

	private TerrainData t;

	private byte GetAttributesFromTable(Vector3 pos)
	{
		if (terrain == null)
		{
			terrain = (Terrain)GetComponent(typeof(Terrain));
		}
		if (t == null)
		{
			t = terrain.terrainData;
		}
		float num = t.size.x / (float)(t.heightmapResolution - 1);
		float num2 = t.size.z / (float)(t.heightmapResolution - 1);
		float num3 = pos.x - transform.position.x;
		float num4 = pos.z - transform.position.z;
		int num5 = (int)Mathf.Floor(num3 / num);
		int num6 = (int)Mathf.Floor(num4 / num2);
		if (num5 < 0 || num6 < 0 || num5 > t.heightmapResolution - 1 || num6 > t.heightmapResolution - 1)
		{
			Debug.LogError("Trying to access out-of-bounds terrain (" + num5 + "," + num6 + ").");
			return 0;
		}
		return attributes[num5 + num6 * t.heightmapResolution];
	}

	private float GetSampleHeight(Vector3 pos)
	{
		if (terrain == null)
		{
			terrain = (Terrain)GetComponent(typeof(Terrain));
		}
		return terrain.SampleHeight(pos) + transform.position.y;
	}

	private void OnEnable()
	{
		if (terrain == null)
		{
			terrain = (Terrain)GetComponent(typeof(Terrain));
		}
		if (t == null)
		{
			t = terrain.terrainData;
		}
		Rect a = new Rect(transform.position.x, transform.position.z, t.size.x, t.size.z);
		ref DongLookup reference = ref lookup;
		reference = new DongLookup(this, a);
		dongLookups.Add(lookup);
	}

	private void OnDisable()
	{
		dongLookups.Remove(lookup);
	}

	public static byte GetAttributes(Vector3 pos)
	{
		Vector2 point = new Vector2(pos.x, pos.z);
		int count = dongLookups.Count;
		for (int i = 0; i < count; i++)
		{
			if (i < dongLookups.Count)
			{
				DongLookup dongLookup = (DongLookup)dongLookups[i];
				if (dongLookup.area.Contains(point))
				{
					DongLookup dongLookup2 = (DongLookup)dongLookups[i];
					return dongLookup2.table.GetAttributesFromTable(pos);
				}
			}
		}
		return 0;
	}

	public static float GetHeight(Vector3 pos)
	{
		Vector2 point = new Vector2(pos.x, pos.z);
		int count = dongLookups.Count;
		for (int i = 0; i < count; i++)
		{
			if (i < dongLookups.Count)
			{
				DongLookup dongLookup = (DongLookup)dongLookups[i];
				if (dongLookup.area.Contains(point))
				{
					DongLookup dongLookup2 = (DongLookup)dongLookups[i];
					return dongLookup2.table.GetSampleHeight(pos);
				}
			}
		}
		return -300f;
	}
}

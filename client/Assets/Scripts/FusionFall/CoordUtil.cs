using UnityEngine;

public class CoordUtil
{
	public static void ServerToClient(ref int x, ref int y, ref int z, ref Vector3 kVec)
	{
		kVec.x = (float)x * 0.01f;
		kVec.y = (float)z * 0.01f;
		kVec.z = (float)y * 0.01f;
	}

	public static void ClientToServer(ref int x, ref int y, ref int z, ref Vector3 kVec)
	{
		x = (int)(kVec.x * 100f);
		y = (int)(kVec.z * 100f);
		z = (int)(kVec.y * 100f);
	}

	public static void ServerToClientF(ref float x, ref float y, ref float z, ref Vector3 kVec)
	{
		kVec.x = x;
		kVec.y = z;
		kVec.z = y;
	}

	public static void ClientToServerF(ref float x, ref float y, ref float z, ref Vector3 kVec)
	{
		x = kVec.x;
		y = kVec.z;
		z = kVec.y;
	}

	public static float ClampAngle(float angle, float min, float max)
	{
		if (angle < -360f)
		{
			angle += 360f;
		}
		if (angle > 360f)
		{
			angle -= 360f;
		}
		return Mathf.Clamp(angle, min, max);
	}

	public static float DegreeToRad(int iAngle)
	{
		return (float)iAngle * 3.14f / 180f;
	}

	public static float Distance_SToC(int iDist)
	{
		return (float)iDist * 0.01f;
	}

	public static string StringSplit(string source, char cha)
	{
		string[] array = source.Split(new char[1] { cha });
		string text = "";
		string[] array2 = array;
		int num = array2.Length;
		for (int i = 0; i < num; i++)
		{
			string text2 = array2[i];
			text += text2;
		}
		return text;
	}
}

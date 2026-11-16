using UnityEngine;

public class DongColorSetup : MonoBehaviour
{
	public float fogDepth;

	public Color fogColor;

	public Color skyColor;

	public Color lightColor;

	public int x;

	public int y;

	private void Start()
	{
		DongLoader.SetDongColors(x, y, fogColor, skyColor, lightColor, fogDepth);
	}
}

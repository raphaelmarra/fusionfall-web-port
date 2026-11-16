using System;
using UnityEngine;

[Serializable]
public class FrameRateCounter : MonoBehaviour
{
	public float updateInterval;

	public bool bAutoQuality;

	private float accum;

	private int frames;

	private float timeleft;

	public FrameRateCounter()
	{
		updateInterval = 1f;
		bAutoQuality = false;
		accum = 0f;
		frames = 0;
	}

	public void Start()
	{
		if (!(UnityEngine.Object)(object)((Component)this).GetComponent<GUIText>())
		{
			MonoBehaviour.print("FramesPerSecond needs a GUIText component!");
			enabled = false;
		}
		else
		{
			timeleft = updateInterval;
		}
	}

	public void Update()
	{
		timeleft -= Time.deltaTime;
		accum += Time.timeScale / Time.deltaTime;
		checked
		{
			frames++;
			if (!(timeleft > 0f))
			{
				((Component)this).GetComponent<GUIText>().text = "quality : " + QualitySettings.currentLevel.ToString() + " screen size : " + Screen.width.ToString() + "x" + Screen.height.ToString() + "  fps: " + (accum / (float)frames).ToString("f0");
				if (bAutoQuality)
				{
					float num = accum / (float)frames;
					if (num < 20f)
					{
						QualitySettings.DecreaseLevel();
					}
					else if (num > 40f)
					{
						QualitySettings.IncreaseLevel();
					}
				}
				timeleft = updateInterval;
				accum = 0f;
				frames = 0;
			}
			if (!bAutoQuality)
			{
				if (Input.GetKeyDown("["))
				{
					QualitySettings.DecreaseLevel();
				}
				else if (Input.GetKeyDown("]"))
				{
					QualitySettings.IncreaseLevel();
				}
			}
		}
	}

	public void Main()
	{
	}
}

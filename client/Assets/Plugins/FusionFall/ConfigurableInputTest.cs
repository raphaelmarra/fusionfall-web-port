using UnityEngine;

public class ConfigurableInputTest : MonoBehaviour
{
	private float winX = 10f;

	private float winY = 10f;

	private int config = -1;

	private void InputTestFunc(int id)
	{
		int num = ConfigurableInput.NumKeys();
		string[] array = new string[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = ConfigurableInput.GetPadKeyName((ConfigurableInput.Key)i);
		}
		Rect position = new Rect(10f, 30f, 100f, (float)num * 20f);
		config = GUI.SelectionGrid(position, config, array, 1);
	}

	private void OnGUI()
	{
		Rect clientRect = new Rect(winX, winY, 150f, 550f);
		GUI.Window(0, clientRect, InputTestFunc, "Input Setup");
	}

	private void Update()
	{
		if (config != -1)
		{
			int num = ConfigurableInput.NumKeys();
			if (config < num && ConfigurableInput.RemapPadKey((ConfigurableInput.Key)config))
			{
				config = -1;
			}
		}
	}
}

using UnityEngine;

public class HUDFPS : MonoBehaviour
{
	public bool m_Show;

	public bool m_SoundShow;

	private float m_LastTime;

	private int m_Counter;

	private float[] m_FPSHistory = new float[100];

	private string SoundOut;

	private void Show(int i, int batch)
	{
		float num = m_FPSHistory[i];
		float a = m_FPSHistory[i];
		float num2 = 0f;
		for (int j = 0; j < batch; j++)
		{
			num = Mathf.Min(num, m_FPSHistory[i + j]);
			a = Mathf.Max(a, m_FPSHistory[i + j]);
			num2 += m_FPSHistory[i + j];
		}
		num2 /= (float)batch;
		if (num < 15f)
		{
			GUI.color = Color.red;
		}
		else if (num < 20f)
		{
			GUI.color = Color.yellow;
		}
		else if (num < 30f)
		{
			GUI.color = Color.blue;
		}
		else
		{
			GUI.color = Color.green;
		}
		string text = $"{num:F2} min FPS";
		GUILayout.Label(text);
	}
}

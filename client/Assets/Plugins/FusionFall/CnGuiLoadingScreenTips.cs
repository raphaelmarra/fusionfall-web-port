using UnityEngine;

public class CnGuiLoadingScreenTips : MonoBehaviour
{
	public TextAsset taTips;

	private string[] arrTips;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	public string RandomPickTips()
	{
		taTips = (TextAsset)Resources.Load("GameTips" + localized.attachStr[(int)localized.local]);
		arrTips = taTips.text.Split(new char[1] { '\n' });
		int num = Random.Range(0, arrTips.Length - 1);
		return arrTips[num];
	}
}

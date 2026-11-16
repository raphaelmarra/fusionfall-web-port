using UnityEngine;

public class MusicTester : MonoBehaviour
{
	private Vector2 pos;

	private MusicController musicController;

	private void Start()
	{
		musicController = Object.FindObjectOfType(typeof(MusicController)) as MusicController;
	}

	private void Update()
	{
		Vector2 vector = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
		pos = vector * 11.5f;
		musicController.LoadSoundByCoordinate(pos, bInstanceFlag: false);
	}

	private void OnGUI()
	{
		Rect position = new Rect(20f, 20f, 200f, 20f);
		GUI.Label(position, "" + Input.mousePosition.x + " " + Input.mousePosition.y);
		Rect position2 = new Rect(Input.mousePosition.x, 0f - Input.mousePosition.y, 200f, 20f);
		GUI.Label(position2, "" + pos);
	}
}

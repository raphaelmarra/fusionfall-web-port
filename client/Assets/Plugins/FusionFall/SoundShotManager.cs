using UnityEngine;

public class SoundShotManager : MonoBehaviour
{
	public bool bUISound;

	private AudioSource sound;

	private float fCheckTimer;

	public bool bPlay;

	private void Start()
	{
		sound = ((Component)transform).GetComponent<AudioSource>();
		fCheckTimer = Time.time;
	}

	private void Update()
	{
		if (!sound || !sound.clip || !bPlay)
		{
			return;
		}
		if (!sound.isPlaying)
		{
			SoundUtil.DecSndCount(gameObject);
			Object.Destroy(gameObject);
		}
		else if (!(Time.time - fCheckTimer < 2f))
		{
			fCheckTimer = Time.time;
			if (!bUISound && !SoundUtil.IsPlayable(transform.position))
			{
				sound.Stop();
				SoundUtil.DecSndCount(gameObject);
				Object.Destroy(gameObject);
			}
		}
	}

	private void OnDisable()
	{
		if ((bool)sound && (bool)sound.clip && sound.isPlaying)
		{
			SoundUtil.DecSndCount(gameObject);
		}
	}
}

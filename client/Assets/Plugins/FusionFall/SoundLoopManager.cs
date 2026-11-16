using UnityEngine;

public class SoundLoopManager : MonoBehaviour
{
	private AudioSource sound;

	private float fCheckTimer;

	private void Start()
	{
		sound = ((Component)transform).GetComponent<AudioSource>();
		fCheckTimer = Time.time;
	}

	private void Update()
	{
		if ((bool)sound && (bool)sound.clip && !(Time.time - fCheckTimer < 2f))
		{
			fCheckTimer = Time.time;
			float num = Vector3.Distance(transform.position, SoundUtil.GListenerPosition());
			if (num > 40f && sound.isPlaying)
			{
				sound.Stop();
				SoundUtil.DecSndCount(gameObject);
			}
			else if (num < 30f && !sound.isPlaying && SoundUtil.GetSndCount() < SoundUtil.iMaxCount - 2)
			{
				sound.Play();
				SoundUtil.IncSndCount(gameObject);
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

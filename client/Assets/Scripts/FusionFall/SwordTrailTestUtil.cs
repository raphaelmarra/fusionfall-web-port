using UnityEngine;

public class SwordTrailTestUtil : MonoBehaviour
{
	private GameObject sword;

	private void Start()
	{
		(GetComponent(typeof(SwordTrailController)) as SwordTrailController).Init(emitFromStart: true);
		sword = GameObject.Find("SwordObject");
	}

	private void Update()
	{
		sword.transform.position = Mathf.Sin(Time.time * 40f) * Vector3.right * 1.5f + Mathf.Cos(Time.time * 40f) * Vector3.forward * 1.5f;
	}
}
